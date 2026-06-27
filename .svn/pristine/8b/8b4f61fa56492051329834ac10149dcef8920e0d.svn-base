/*global angular, confirm*/
(function () {
    angular
        .module('simplAdmin.faq')
        .controller('FaqItemListCtrl', ['faqItemService', 'authService', FaqItemListCtrl]);

    function FaqItemListCtrl(faqItemService, authService) {
        var vm = this;
        vm.tableStateRef = {
            pagination: {
                number: 0
            }
        };
        vm.faqItems = [];

        vm.getFaqItems = function getFaqItems(tableState) {
            tableState.pagination.number = 100000;
            vm.tableStateRef = tableState;
            vm.isLoading = true;
            faqItemService.getFaqItems(tableState).then(function (result) {
                vm.faqItems = result.data.items;
                tableState.pagination.numberOfPages = result.data.numberOfPages;
                tableState.pagination.totalItemCount = result.data.totalRecord;
                vm.isLoading = false;
            });
        };

        vm.deleteFaqItem = function deleteFaqItem(faqItem) {
            bootbox.confirm('請確認使否要刪除此FAQ：' + simplUtil.escapeHtml(faqItem.name), function (result) {
                if (result) {
                    faqItemService.deleteFaqItem(faqItem)
                       .then(function (result) {
                           vm.getFaqItems(vm.tableStateRef);
                           toastr.success(faqItem.name + '已經刪除');
                       })
                        .catch(function (response) {
                            toastr.error(response.data.error);
                       });
                }
            });
        };
        vm.sortable = function sortable() {
            $('.sort-button-group').css('display', 'revert');
            $('.function-button-group').css('display', 'none');
            $('.fa-sort').css('display', 'none');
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
                        console.log("index=" + index);
                        var td = $(this).find('td');
                        td.eq(1).html(index + 1);
                        td.eq(7).html(index + 1);
                    });

                }
            }).disableSelection();
        }

        vm.cancelSortable =function cancelSortable() {
            $('.sort-button-group').css('display', 'none');
            $('.function-button-group').css('display', 'revert');
            $('.fa-sort').css('display', 'revert');
            vm.getFaqItems(vm.tableStateRef);
        }

        vm.saveSortable = function () {
            var Ids = [], Sorts = [];
            var trs = $('#query-list tbody tr');
            trs.each(function (index) {
                var td = $(this).find('td');
                Ids.push(td.eq(0).html());
                Sorts.push(td.eq(7).html());
            });
            var obj = {};
            obj['Ids'] = Ids.join();
            obj['Sorts'] = Sorts.join();
            faqItemService.saveSortable(obj)
                .then(function (result) {
                    $('.sort-button-group').css('display', 'none');
                    $('.fa-sort').css('display', 'revert');
                    toastr.success("已儲存!");
                    vm.getFaqItems(vm.tableStateRef);
                }).catch(function (response) {
                    toastr.error("儲存失敗!");
                })
        }

        function init() {
            vm.functionId = 13;
            authService.checkPermission(vm.functionId);
        }
        init();
    }
})();
