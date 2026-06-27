/*global angular, confirm*/
(function () {
    angular
        .module('simplAdmin.case')
        .controller('CaseCategoryListCtrl', ['$stateParams', 'caseCategoryService', 'authService', CaseCategoryListCtrl]);

    function CaseCategoryListCtrl($stateParams, service, authService) {
        var vm = this;
        vm.categories = [];
        vm.category = {};
        vm.isCreate = true;

        vm.getCaseCategories = function () {
            service.getCaseCategories().then(function (result) {
                vm.categories = result.data;
            });
        };

        vm.queryCaseCategory = function (id) {
            service.queryCaseCategory(id).then(function (result) {
                vm.category = result.data;
                vm.isCreate = false;
                $("#messageModal").modal('show');

            });
        };

        vm.create = function () {
            vm.category = {};
            vm.isCreate = true;
            $("#messageModal").modal('show');
        };

        vm.edit = function (Id) {
            var category = {};
            category['Name'] = $("#categoryName").val();
            category['isPublished'] = vm.category.isPublished;
            var err = "";
            if (!category['Name']) {
                err += "請輸入訊息名稱\n";
            }
            if (err.length != 0) {
                alert(err);
                return;
            }
            if (Id) {
                category['Id'] = Id;
            }
            service.editCaseCategory(category).then(function (result) {
                if (result.data.success) {
                    $("#messageModal").modal('hide');
                    toastr.success(result.data.message);
                    vm.getCaseCategories();
                }
            })
             .catch(function (response) {
                 toastr.error(response.data);
            });
        };

        vm.delete = function (category) {
            bootbox.confirm('確定要刪除: ' + simplUtil.escapeHtml(category.name), function (result) {
                if (result) {
                    service.deleteCaseCategory(category)
                       .then(function (result) {
                           vm.getCaseCategories();
                           toastr.success(category.name + ' has been deleted');
                       })
                       .catch(function (response) {
                           toastr.error(response.data.error);
                       });
                }
            });
        };

        async function init() {
            vm.functionId = 19;
            await authService.checkPermission(vm.functionId).then(function (hasPermission) {
                vm.isPrivileged = hasPermission;
                if (vm.isPrivileged) {
                    vm.getCaseCategories();
                }
            });
        }
        init();
    }
})();
