/*global angular confirm*/
(function () {
    angular
        .module('simplAdmin.catalog')
        .controller('ProductScoreReportCtrl', ['productScoreService', 'authService', ProductScoreReportCtrl]);

    function ProductScoreReportCtrl(productScoreService, authService,  $window) {
        var vm = this;
        vm.tableStateRef = {};
        vm.products = [];
        vm.pageSize = 10;
        vm.totalRecords = 0;
        vm.totalPages = 1;
        vm.currentPage = 1;
        vm.itemsPerPage = 10;
        vm.categoryList = [];
        vm.MainCategoryList = [];
        vm.SecondCategoryList = [];
        vm.allowedSaleTypeList = [];
        vm.isShowExport = false;
        vm.selectedImportType = '';
        vm.currentParam = {};


        vm.pageChanged = function () {
            vm.productScoreReportList(vm.currentPage);
        };

        vm.productScoreReportList = function (page) {
            var param = {
                Name: $("#Name").val(),
                BarCode: $("#BarCode").val(),
                SnCode: $("#SnCode").val(),
                AvgScore:  parseInt($("#AvgScore").val()),
                Page: page || 1,
                PageSize: vm.pageSize,
                ItemsPerPage: vm.itemsPerPage
            };
            vm.isLoading = true;

            productScoreService.queryReportList(param).then(function (result) {
                var res = result.data;  
                vm.products = res.data.data;
                vm.totalRecords = res.data.totalRecords;
                vm.totalPages = res.data.totalPages;
                vm.currentPage = res.data.currentPage;
                vm.isShowExport = false;
                if (vm.totalRecords > 0) {
                    vm.isShowExport = true;
                    vm.currentParam = param;
                }
                vm.isLoading = false;
            })
            .catch(function (response) {
                toastr.error('商品滿意度統計查詢，發生錯誤');
            });
        }

        vm.exportReportList = function () {
            productScoreService.exportReportList(vm.currentParam).then(function (result) {
                if (result.headers('Content-Type') === 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet') {
                    var blob = new Blob([result.data], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
                    var downloadLink = angular.element('<a></a>');
                    downloadLink.attr('href', window.URL.createObjectURL(blob));
                    downloadLink.attr('download', '商品滿意度統計匯出.xlsx');
                    downloadLink[0].click();

                    toastr.success("商品滿意度統計匯出成功");
                }
                else {
                    toastr.error("查詢結果無資料匯出");
                }
            });
        }

        vm.previousPage = function () {
            if (vm.currentPage > 1) {
                vm.currentPage--;
                vm.productScoreReportList();
            }
        };

        // 下一頁按鈕的點擊事件處理函數
        vm.nextPage = function () {
            vm.currentPage++;
            vm.productScoreReportList();
        };
        vm.get = function () {
            // 點擊查詢按鈕時設置 flag，表示需要重置頁碼
            vm.productScoreReportList();
        };

        function init() {
            vm.functionId = 31;
            authService.checkPermission(vm.functionId);
            vm.get();
        }
        init();

    }
})();
