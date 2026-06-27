/*global angular*/
(function () {
    angular
        .module('simplAdmin.core')
        .controller('UserProductAllowedCtrl', ['authService', 'userService', 'userConverter', 'productService', UserProductAllowedCtrl]);

    function UserProductAllowedCtrl(authService, userService, userConverter, productService) {
        var vm = this;
        vm.uspatList = [];
        vm.userConverter = userConverter;
        vm.allAllowedSaleTypes = [];
        vm.editingGroup = [];
        vm.isShowEditButton = false;

        vm.getUserProductAllowedTypeList = function () {
            userService.getUserProductAllowedType().then(function (result) {
                vm.uspatList = result.data.data;
                let groupedData = vm.uspatList.reduce((acc, item) => {
                    let existingGroup = acc.find(group => group.memberType === item.memberType);

                    if (existingGroup) {
                        existingGroup.allowedSaleTypes.push(item.allowedSaleType);
                        existingGroup.names.push(item.name);
                        existingGroup.allowedSaleTypeName.push(item.allowedSaleTypeNameString);
                    } else {
                        acc.push({
                            memberType: item.memberType,
                            allowedSaleTypes: [item.allowedSaleType],
                            names: [item.name],
                            allowedSaleTypeName: [item.allowedSaleTypeNameString]
                        });
                    }
                    return acc;
                }, []);
                vm.uspatList = groupedData;
            });
        };

        vm.editGroup = function (group) {
            vm.editingGroup = angular.copy(group);
            $("#messageModal").modal('show');
        };
            
        vm.getAllowedSaleTypeList = function () {
            productService.getProductAllowedSaleTypeList().then(function (result) {
                vm.allowedSaleType = result.data.data;
            });
        }

        vm.toggleAllowedSaleType = function (type) {
            const idx = vm.editingGroup.allowedSaleTypes.indexOf(type);
            if (idx > -1) {
                vm.editingGroup.allowedSaleTypes.splice(idx, 1);
            } else {
                vm.editingGroup.allowedSaleTypes.push(type);
            }
                console.log(vm.editingGroup);
        };

        vm.cancelEdit = function () {
            vm.editingGroup = null;
        };

        vm.saveChanges = function () {
            const originalGroup = vm.uspatList.find(group => group.memberType === vm.editingGroup.memberType);

            if (originalGroup) {
                originalGroup.allowedSaleTypes = vm.editingGroup.allowedSaleTypes;
            }
            var param = {
                MemberType: originalGroup.memberType,
                AllowedSaleTypes: originalGroup.allowedSaleTypes
            }
            userService.updateUserProductAllowed(param).then(function (result) {
                if (result.data.success == false) {
                    toastr.error(result.data.message);
                } else {
                    toastr.success(result.data.message);
                    init();
                }
            });
            $("#messageModal").modal('hide');
            vm.editingGroup = null;

        }; 

        vm.queryUserPrivilegeDetail = function () {
            userService.queryUserPrivilegeDetail()
                .then(function (result) {
                    if (result.data.success) {
                        vm.isShowEditButton = result.data.data.some(function (item) {
                            return item.functionDetailId === 6;
                        })
                    } else {
                        alert(result.data.message);
                    }
                })
                .catch(function (response) {
                    toastr.error('後台;取得使用者權限明細，發生錯誤');
                });
        }
        
        async function init() {

            vm.functionId = 30;
            await authService.checkPermission(vm.functionId).then(function (hasPermission) {
                vm.isPrivileged = hasPermission;
                if (vm.isPrivileged) {
                    vm.queryUserPrivilegeDetail();
                    vm.getUserProductAllowedTypeList();
                    vm.getAllowedSaleTypeList();
                }
            });
        }
        init();

    }
})();
