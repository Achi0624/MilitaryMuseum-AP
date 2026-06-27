/*global angular, confirm*/
(function () {
    angular
        .module('simplAdmin.faq')
        .controller('FaqCategoryListCtrl', ['faqCategoryService', 'authService', FaqCategoryListCtrl]);

    function FaqCategoryListCtrl(faqCategoryService, authService) {
        var vm = this;
        vm.faqCategorys = [];

        vm.getFaqCategories = function getFaqCategories() {
            faqCategoryService.getFaqCategories().then(function (result) {
                vm.faqCategorys = result.data;
            });
        };

        vm.deleteFaqCategory = function deleteFaqCategory(faqCategory) {
            bootbox.confirm('請確認使否要刪除此FAQ類別：' + simplUtil.escapeHtml(faqCategory.name), function (result) {
                if (result) {
                    faqCategoryService.deleteFaqCategory(faqCategory)
                       .then(function (result) {
                           vm.getFaqCategories();
                           toastr.success('已刪除');
                       })
                       .catch(function (response) {
                           toastr.error(response.data.error);
                       });
                }
            });
        };

        vm.sortable = function sortable() {
            $('.fa-sort').css('display', 'none');
            $('.function-button-group').css('display', 'none');
            $('.sort-button-group').css('display', 'revert');
            $('.mask').css('cursor', 'move');
            $('#query-list tbody').sortable({
                items: "tr",
                cursor: "move",
                placeholder: "sortable-placeholder",
                helper: function (e, tr) {
                    var $originals = tr.children();
                    var $helper = tr.clone();
                    $helper.children().each(function (index) {
                        $(this).width($originals.eq(index).width());

                    });
                    return $helper;
                },
                update: function (e, ui) {
                    var trs = $('#query-list tbody tr');
                    trs.each(function (index) {
                        var td = $(this).find('td');
                        td.eq(1).html(index + 1);
                        td.eq(4).html(index + 1);
                    });

                }
            }).disableSelection();
        }

        vm.cancelSortable = function cancelSortable() {
            $('.sort-button-group').css('display', 'none');
            $('.function-button-group').css('display', 'revert');
            $('.fa-sort').css('display', 'revert');
            vm.getFaqCategories(); 
        }

        vm.saveSortable = function () {
            var Ids = [], Sorts = [];
            var trs = $('#query-list tbody tr');
            trs.each(function (index) {
                var td = $(this).find('td');
                Ids.push( td.eq(0).html());
                Sorts.push(td.eq(1).html() );
            });
            var obj = {};
            obj['Ids'] = Ids.join();
            obj['Sorts'] = Sorts.join();
            faqCategoryService.saveSortable(obj)
                .then(function (result) {
                    $('.sort-button-group').css('display', 'none');
                    $('.fa-sort').css('display', 'revert');
                    toastr.success("已儲存!");
                    vm.getFaqCategories(); 

                }).catch(function (response) {
                    toastr.error("儲存失敗!");
                })
        }

        async function init() {
            vm.functionId = 12;
            await authService.checkPermission(vm.functionId).then(function (hasPermission) {
                vm.isPrivileged = hasPermission;
                if (vm.isPrivileged) {
                    vm.getFaqCategories();
                }
            });
        }
        init();
        
    }
})();
