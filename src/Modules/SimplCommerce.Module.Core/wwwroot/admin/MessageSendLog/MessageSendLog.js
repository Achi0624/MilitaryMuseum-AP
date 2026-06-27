(function () {
    angular
        .module('simplAdmin.core')
        .controller('MessageSendLogCtrl', ['MessageSendLogService', 'authService', MessageSendLogCtrl]);

    function MessageSendLogCtrl(MessageSendLogService, authService) {
        var vm = this;
       
        vm.MessageSendLogList = [];
        vm.totalRecords = 0;
        vm.totalPages = 1;
        vm.page = 1;  
        vm.pageArray = [];
        vm.pageSize = 20;  
        vm.selectedMessage = null;



        vm.get = function (page) {         
            //if (vm.page === page) {
            //    console.log(test);
            //    return;
            //}

            vm.isLoading = true;


            var MessageSendLogListParams = {
                CreatedOnStart: $("#CreatedOnStart").val(),
                CreatedOnEnd: $("#CreatedOnEnd").val(),
                Type: $("#Type").val(),
                MilitaryNumber: $("#UserId").val(),
                PhoneNumber: $("#PhoneNumber").val(),
                Nickname: $("#Nickname").val(),
                page: page || 1,
                PageSize: vm.pageSize
               
            };

            MessageSendLogService.QueryMessageSendLogList(MessageSendLogListParams).then(function (result) {
                vm.MessageSendLogList = result.data.list;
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
        vm.toggleFullContent = function (message) {
            vm.selectedMessage = vm.selectedMessage === message ? null : message;
        };

        function init() {
            vm.functionId = 16;
            authService.checkPermission(vm.functionId);
        }
        init();

    }
})();
