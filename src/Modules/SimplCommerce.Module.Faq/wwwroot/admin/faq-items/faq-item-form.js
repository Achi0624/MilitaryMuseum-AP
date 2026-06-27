/*global angular, jQuery*/
(function ($) {
    angular
        .module('simplAdmin.faq')
        .controller('FaqItemFormCtrl', ['$state', '$stateParams', 'faqItemService', 'faqCategoryService', 'authService', FaqItemFormCtrl]);

    function FaqItemFormCtrl($state, $stateParams, faqItemService, faqCategoryService, authService) {
        var vm = this;
        vm.faqItem = { isPublished: true };
        vm.faqCategories = [];
        vm.faqItem.faqCategoryIds = [];
        vm.faqItemId = $stateParams.id;
        vm.isEditMode = vm.faqItemId > 0;

        $('#summernote').summernote({
            height: 250,   //set editable area's height

            callbacks: {
                onChange: function (contents, $editable) {
                    // Update the content of getNotice when summernote content changes
                    vm.faqItem.content = contents;
                }
            }
        });

        vm.save = function save() {
            if ($('#name').val() == '') {
                alert('請輸入常見問題標題');
                return;
            }
            if ($('#content').val() == '') {
                alert('請輸入常見問題內容');
                return;
            }
            if ($('#categoryId').val() == '') {
                alert('請輸入常見問題類別');
                return;
            }
            
            var promise;
            // ng-upload will post null as text
            vm.faqItem.metaTitle = vm.faqItem.metaTitle === null ? '' : vm.faqItem.metaTitle;
            vm.faqItem.metaKeywords = vm.faqItem.metaKeywords === null ? '' : vm.faqItem.metaKeywords;
            vm.faqItem.metaDescription = vm.faqItem.metaDescription === null ? '' : vm.faqItem.metaDescription;

            if (vm.isEditMode) {
                promise = faqItemService.editFaqItem(vm.faqItem);
            } else {
                promise = faqItemService.createFaqItem(vm.faqItem);
            }

            promise
                .then(function (result) {
                    $state.go('faq-items');
                })
                .catch(function (response) {
                    var error = response.data;
                    vm.validationErrors = [];
                    if (error && angular.isObject(error)) {
                        for (var key in error) {
                            vm.validationErrors.push(error[key][0]);
                        }
                    } else {
                        vm.validationErrors.push('無法新增常見問題');
                    }
                });
        };

        function getFaqCategories() {
            faqCategoryService.getFaqCategories().then(function (result) {
                vm.faqCategories = result.data;
            });
        }

        vm.changeCategoryId = function changeCategoryId(faqCategoryId) {
            vm.faqItem.faqCategoryId = faqCategoryId;
        };

        function init() {
            vm.functionId = 13;
            authService.checkPermission(vm.functionId);

            if (vm.isEditMode) {
                faqItemService.getFaqItem(vm.faqItemId).then(function (result) {
                    vm.faqItem = result.data;
                });
            }
            getFaqCategories();
        }

        init();
    }
})(jQuery);
