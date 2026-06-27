/*global angular*/
(function () {
    angular
        .module('simplAdmin.core')
        .controller('RolePrivilegeListCtrl', ['$stateParams', 'roleService', 'authService', RolePrivilegeListCtrl]);

    function RolePrivilegeListCtrl($stateParams, roleService, authService) {
        var vm = this;
        vm.name = "";
        vm.normalizedName = "";
        vm.checkAll = false;
        vm.checkDetailAll = false;
        vm.id = $stateParams.roleId;
        vm.privilegeList = [];
        vm.privilegeDetailList = [];
        vm.functionIdMap = {};

        vm.getPrivileges = ()=> {
            roleService.getPrivileges(vm.id).then(function (result) {
                vm.privilegeList = result.data.privilegeList;
                vm.name = result.data.name;
                vm.normalizedName = result.data.normalizedName;
            });
        };
        
        vm.getPrivilegeDetail = () => {
            roleService.getPrivilegeDetail(vm.id).then(function (result) {
                //console.log(result.data);
                vm.privilegeDetailList = result.data.list;
            });
        };

        vm.checkBoxAll = () => {
            //$("#functionCheckBox").find('input[type=checkbox]').each(function () {
            //    $(this).prop('checked', vm.checkAll);
            //})
            vm.privilegeList.forEach(item => {
                item.isVisble = vm.checkAll;
            });
        }

        vm.checkBoxDetailAll = () => {
            vm.privilegeDetailList.forEach(item => {
                item.isVisble = vm.checkDetailAll;
            });
        }

        vm.goBack = () => {
            history.go(-1);
        };
        vm.edit = () => {
            var obj = {};
            obj['Id'] = vm.id;
            obj['PrivilegeList'] = vm.privilegeList;
            obj['PrivilegeDetailList'] = vm.privilegeDetailList;
            roleService.editRolePrivilege(obj).then(function (result) {
                alert(result.data.message)
                if (result.data.success) {
                    if (vm.id != null) {
                        location.reload();
                    } else {
                        vm.goBack();
                    }
                }
            })
            .catch(function (response) {
                toastr.error(response.data.message);
            });
        }
        vm.queryAllFunction = () => {
            roleService.queryAllFunction()
                .then(function (result) {
                    vm.functionIdMap = result.data.data;
                }).catch(function (response) {
                    toastr.error(response.data.message);
                });
        }

        async function init() {
            vm.functionId = 26;
            await authService.checkPermission(vm.functionId).then(function (hasPermission) {
                vm.isPrivileged = hasPermission;
                if (vm.isPrivileged) {
                    vm.getPrivileges();
                    vm.getPrivilegeDetail();
                    vm.queryAllFunction();
                }
            });
        }
        init();

    }
})();
