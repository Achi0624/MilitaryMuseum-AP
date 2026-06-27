/*global angular*/
(function () {
    angular
        .module('simplAdmin.core')
        .controller('RoleListCtrl', ['roleService', 'authService', RoleListCtrl]);

    function RoleListCtrl(roleService, authService) {
        var vm = this;
        vm.roles = [];
        vm.role = {};
        vm.isCreate = false;
        vm.getRoles = ()=> {
            roleService.getRoles().then(function (result) {
                vm.roles = result.data
            });
        };
        vm.edit = (item) => {
            vm.isCreate = false;
            vm.role = item;
            $("#roleModal").modal('show');
        };
        vm.create = () => {
            vm.isCreate = true;
            vm.role = { "name": '', 'normalizedName': '' };
            $("#roleModal").modal('show');
        };
        vm.editRole = () => {
            var errMsg = "";
            if (vm.role.name == "") {
                errMsg += "請輸入角色代碼\n";

            }
            if (vm.role.normalizedName == "") {
                errMsg += "請輸入角色名稱\n";
            }
            if (errMsg.length > 0) {
                alert(errMsg);
                return null;
            }
            roleService.editRole(vm.role).then(function (result) {
                alert(result.data.message)
                if (result.data.success) {
                    $("#roleModal").modal('hide');
                    vm.getRoles();
                }
            })
                .catch(function (response) {
                    toastr.error(response.data.message);
                });
        };

        async function init() {
            vm.functionId = 26;
            await authService.checkPermission(vm.functionId).then(function (hasPermission) {
                vm.isPrivileged = hasPermission;
                if (vm.isPrivileged) {
                    vm.getRoles();
                }
            });
        }
        init();
    }
})();
