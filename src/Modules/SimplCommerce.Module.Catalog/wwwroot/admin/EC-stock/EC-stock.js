(function () {
    angular
        .module('simplAdmin.catalog')
        .controller('EcStockCtrl', ['ECstockService', 'authService', EcStockCtrl]);

    function EcStockCtrl(ECstockService, authService) {
        var vm = this;
        vm.ecStock = [];
        vm.pageSize = 10; 
        //vm.currentPage = 1; 
        //vm.resetPageOnSearch = false;
        vm.totalRecords = 0
        vm.totalPages = 1
        vm.currentPage = 1
        //vm.itemsPerPage = 10
        vm.page = 1;
        vm.isShowExport = false;

        var currentParam = {
            ProductName: '',
            Barcode: '',
            //Page: vm.resetPageOnSearch ? 1 : vm.currentPage,  // 根據 flag 決定是否重置頁碼
            PageSize: vm.pageSize,
            CurrentPage:  1,
        };

        vm.query = function (page) {

            var param = {
                ProductName: $("#ProductName").val(),
                Barcode: $("#Barcode").val(),                
                //Page: vm.resetPageOnSearch ? 1 : vm.currentPage,  // 根據 flag 決定是否重置頁碼
                PageSize: vm.pageSize,
                CurrentPage: page || 1,
            };
            //if (vm.resetPageOnSearch) {
            //    vm.currentPage = 1;
            //    vm.resetPageOnSearch = false; // 重置後恢復為 false
            //}
            ECstockService.QueryECSaleableQuantityList(param).then(function (result) {
                vm.ecStock = result.data.list;
                vm.totalPages = result.data.totalPages;
                vm.totalRecords = result.data.totalRecords;
                currentParam = param;
                if (vm.totalRecords > 0) {
                    vm.isShowExport = true;
                } else {
                    vm.isShowExport = false
                }
            });
            //vm.resetPageOnSearch = false;

        };
        vm.pageChanged = function () {
            vm.query(vm.currentPage);
        };
        vm.export = function () {
            ECstockService.exportEcQuantityData(currentParam)
                .then(function (response) {
                    toastr.success('等待檔案下載');
                    if (response.headers('Content-Type') === 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet') {
                        var blob = new Blob([response.data], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
                        var downloadLink = angular.element('<a></a>');
                        downloadLink.attr('href', window.URL.createObjectURL(blob));
                        downloadLink.attr('download', 'EC庫存資料匯出.xlsx');
                        downloadLink[0].click();
                        toastr.success("庫存異動紀錄資料匯出成功");
                    }  else  {
                        toastr.error("查詢結果無資料匯出");
                    }
                })
                .catch(function () {
                    toastr.error('EC庫存資料匯出，發生錯誤');
                })
        }

        function init() {
            vm.functionId = 6;
            authService.checkPermission(vm.functionId);
        }
        init();

    }
})();
