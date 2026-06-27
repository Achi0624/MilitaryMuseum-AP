/*global angular*/
(function () {
    angular
        .module('simplAdmin.core')
        .controller('ApiLogCtrl', ['ApiLogService', 'authService', ApiLogCtrl]);

    function ApiLogCtrl(ApiLogService, authService) {
        var vm = this;
        vm.totalRecords = 0;
        vm.totalPages = 1;
        vm.page = 1;  // 修正為小寫的 page
        vm.pageArray = [];
        vm.ApiLogList = [];  
        vm.pageSize = 10;  // 預設每頁顯示的數據量


        vm.get = function (page) {
            //if (vm.page === page) {
            //    return;
            //}

            vm.isLoading = true;

            var apiLogListParams = {
                ApiId: $("#ApiId").val(),
                ResponseStatusCode: $("#ResponseStatusCode").val(),
                RequestBodykeyWord: $("#RequestBodykeyWord").val(),
                ResponseBodykeyWord: $("#ResponseBodykeyWord").val(),
                StartTime: $("#StartTime").val(),
                EndTime: $("#EndTime").val(),
                Page: page || 1,
                PageSize: vm.pageSize
            };

            ApiLogService.QueryApiLogList(apiLogListParams).then(function (result) {
                vm.ApiLogList = result.data.data;
                vm.totalRecords = result.data.totalRecords;
                vm.totalPages = result.data.totalPages;
                vm.page = result.data.page;  // 修正成小寫的 page


                startPage = result.data.page - 10
                if ((result.data.page - 10) <= 0) {
                    startPage = 1
                }

                endPage = result.data.page + 10
                if ((result.data.page + 10) >= result.data.totalPages) {
                    endPage = result.data.totalPages
                }

                vm.pageArray = generateNumberArray(startPage, endPage);
                vm.isLoading = false;
                toastr.success("查詢成功");
            });
        };
      
        vm.pageChanged = function () {
            vm.get(vm.page);
        };

        function generateNumberArray(startNumber, endNumber) {
            var numberArray = [];
            for (var i = startNumber; i <= endNumber; i++) {
                numberArray.push(i);
            }
            return numberArray;
        }

        function init() {
            vm.functionId = 15;
            authService.checkPermission(vm.functionId);
        }
        init();

    }
})();
