/*global angular, confirm*/
(function () {
    angular
        .module('simplAdmin.catalog')
        .controller('CategoryListCtrl', ['categoryService', 'translateService', '$window', 'authService', CategoryLitsCtrl]);

    function CategoryLitsCtrl(categoryService, translateService, $window, authService) {
        var vm = this;
        vm.translate = translateService;
        vm.categories = [];
        vm.enableCultures = $window.Global_EnableCultures;

        vm.getCategories = function getCategories() {
            categoryService.getCategories().then(function (result) {
                vm.categories = result.data;
            });
        };

        vm.deleteCategory = function deleteCategory(category) {
            bootbox.confirm('Are you sure you want to delete this ' + simplUtil.escapeHtml(category.name), function (result) {
                if (result) {
                    categoryService.deleteCategory(category)
                       .then(function (result) {
                           vm.getCategories();
                           toastr.success(category.name + 'Have been deleted');
                        })
                        .catch(function (response) {
                            toastr.error(response.data.error);
                        });
                }
            });
        };

        async function init() {
            vm.functionId = 5;
            await authService.checkPermission(vm.functionId).then(function (hasPermission) {
                vm.isPrivileged = hasPermission;
                if (vm.isPrivileged) {
                    vm.getCategories();
                }
            });
        }
        init();
        
    }
})();
