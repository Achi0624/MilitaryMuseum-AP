(function () {
    angular
        .module('simplAdmin.catalog')
        .controller('PcStockCtrl', ['ECstockService', 'authService', PcStockCtrl]);

    function PcStockCtrl(ECstockService, authService) {
        var vm = this;
        vm.pcStock = [];
        vm.pageSize = 10;
        vm.currentPage = 1;
        //vm.resetPageOnSearch = false;
        vm.totalRecords = 0
        vm.totalPages = 1


        vm.query = function (page) {

            var param = {
                ProductName: $("#ProductName").val(),
                Barcode: $("#Barcode").val(),
                StoreNo: $("#StoreNo").val(),
                //Page: vm.resetPageOnSearch ? 1 : vm.currentPage,  // 根據 flag 決定是否重置頁碼
                PageSize: vm.pageSize,
                CurrentPage: page || 1,
            };
            //if (vm.resetPageOnSearch) {
            //    vm.currentPage = 1;
            //    vm.resetPageOnSearch = false; // 重置後恢復為 false
            //}
            ECstockService.QueryPCSaleableQuantityList(param).then(function (result) {
                vm.pcStock = result.data.list;
                vm.totalRecords = result.data.totalRecords;
                vm.totalPages = result.data.totalPages;
            });
            //vm.resetPageOnSearch = false;

        };
        vm.pageChanged = function () {
            vm.query(vm.currentPage);
        };
        //vm.previousPage = function () {
        //    if (vm.currentPage > 1) {
        //        vm.currentPage--;
        //        vm.QueryPCSaleableQuantityList();
        //    }
        //};

        //// 下一頁按鈕的點擊事件處理函數
        //vm.nextPage = function () {
        //    vm.currentPage++;
        //    vm.QueryPCSaleableQuantityList();
        //};
        //vm.get = function () {
        //    // 點擊查詢按鈕時設置 flag，表示需要重置頁碼
        //    vm.resetPageOnSearch = true;
        //    vm.QueryPCSaleableQuantityList();
        //};
        //vm.QueryPCSaleableQuantityList();

        function init() {
            vm.functionId = 10;
            authService.checkPermission(vm.functionId);
        }
        init();
    }
})();
