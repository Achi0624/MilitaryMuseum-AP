(function () {
    angular
        .module('simplAdmin.catalog')
        .controller('EcStockDailyCloseCtrl', ['ECstockService', 'authService', EcStockDailyCloseCtrl]);

    function EcStockDailyCloseCtrl(ECstockService, authService) {
        var vm = this;
        vm.ecStockDailyClose = [];
        vm.pageSize = 10;
        vm.currentPage = 1;
        vm.totalRecords = 0
        vm.totalPages = 1
        //vm.resetPageOnSearch = false;


        vm.query = function (page) {

            var param = {
                ProductName: $("#ProductName").val(),
                Barcode: $("#Barcode").val(),               
                StartTime: $("#StartTime").val(),
                EndTime: $("#EndTime").val(),
                CurrentPage: page || 1,
                //Page: vm.resetPageOnSearch ? 1 : vm.currentPage,  // 根據 flag 決定是否重置頁碼
                PageSize: vm.pageSize
            };
            //if (vm.resetPageOnSearch) {
            //    vm.currentPage = 1;
            //    vm.resetPageOnSearch = false; // 重置後恢復為 false
            //}
            ECstockService.QueryECSaleableQuantityDailyCloseList(param).then(function (result) {
                console.log(result.data);
                if (result.data.success) {
                    toastr.success(result.data.message);
                    vm.ecStockDailyClose = result.data.list;
                    vm.totalRecords = result.data.totalRecords;
                    vm.totalPages = result.data.totalPages;
                } else {
                    toastr.error(result.data.message);
                }
                
            });
            //vm.resetPageOnSearch = false;

        };

        vm.pageChanged = function () {
            vm.query(vm.currentPage);
        };
        //vm.previousPage = function () {
        //    if (vm.currentPage > 1) {
        //        vm.currentPage--;
        //        vm.QueryECSaleableQuantityDailyCloseList();
        //    }
        //};

        // 下一頁按鈕的點擊事件處理函數
        //vm.nextPage = function () {
        //    vm.currentPage++;
        //    vm.QueryECSaleableQuantityDailyCloseList();
        //};
        //vm.get = function () {
        //    // 點擊查詢按鈕時設置 flag，表示需要重置頁碼
        //    vm.resetPageOnSearch = true;
        //    vm.QueryECSaleableQuantityDailyCloseList();
        //};
        //vm.QueryECSaleableQuantityDailyCloseList();

        function init() {
            vm.functionId = 7;
            authService.checkPermission(vm.functionId);
        }
        init();
    }
})();
