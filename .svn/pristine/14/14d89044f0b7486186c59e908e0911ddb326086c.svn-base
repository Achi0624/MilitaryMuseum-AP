 /*global angular*/
(function () {
    angular
        .module('simplAdmin.faq')
        .controller('FaqCategoryFormCtrl', ['$state', '$stateParams', 'faqCategoryService', 'authService', FaqCategoryFormCtrl]);

    function FaqCategoryFormCtrl($state, $stateParams, faqCategoryService, authService) {
        var vm = this;
        vm.faqCategory = {};
        vm.faqCategoryId = $stateParams.id;
        vm.isEditMode = vm.faqCategoryId > 0;

        vm.save = function save() {
            if ($('#name').val() == '')
            {
                alert('請輸入常見問題類別名稱');
                return;
            }
            var promise;
            if (vm.isEditMode) {
                promise = faqCategoryService.editFaqCategory(vm.faqCategory);
            } else {
                promise = faqCategoryService.createFaqCategory(vm.faqCategory);
            }

            promise
                .then(function (result) {
                    $state.go('faq-categories');
                })
                .catch(function (response) {
                    var error = response.data;
                    vm.validationErrors = [];
                    if (error && angular.isObject(error)) {
                        for (var key in error) {
                            vm.validationErrors.push(error[key][0]);
                        }
                    } else {
                        vm.validationErrors.push('無法新增常見問題類別');
                    }
                });
        };

        async function init() {
            vm.functionId = 12;
            await authService.checkPermission(vm.functionId).then(function (hasPermission) {
                vm.isPrivileged = hasPermission;
                if (vm.isPrivileged) {
                    if (vm.isEditMode) {
                        faqCategoryService.getFaqCategory(vm.faqCategoryId).then(function (result) {
                            vm.faqCategory = result.data;
                        });
                    }
                }
            });
        }

        init();
    }
})();
