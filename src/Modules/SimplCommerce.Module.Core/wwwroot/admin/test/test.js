 /*global angular*/
(function () {
    angular
        .module('simplAdmin.core')
        .controller('TestCtrl', ['testService', 'authService', TestCtrl]);

    function TestCtrl(testService, authService) {
        var vm = this;
        vm.changecode = function () {
            var orderno = $('#codeorderNo').val();
            var code = $("input[name='code']:checked").val();
            if (orderno == "" || code == "" || orderno == undefined || code == undefined) {
                toastr.error("請輸入訂單編號，選擇物流狀態");
                return;
            }
            testService.changecode(orderno, code).then(function (result) {
                if (result.data.success == false) {
                    toastr.error(result.data.message);
                } else {
                    toastr.success(result.data.message);
                }
                //console.log(result);
            })
        };

        vm.updatemeasure = function () {
            var orderno = $('#orderNo').val();
            var type = $("input[name='data']:checked").val();
            if (orderno == "" || type == "" || orderno == undefined || type == undefined) {
                toastr.error("請輸入訂單編號，選擇身型資料");
                return;
            }
            //console.log(orderno +","+ type);
            testService.updatemeasure(orderno, type).then(function (result) {
                if (result.data.success == false) {
                    toastr.error(result.data.message);
                } else {
                    toastr.success(result.data.message);
                }
                //console.log(result);
            })
        };

        vm.sendNotice = function () {
            var orderno = $('#noticeorderNo').val();
            var type = $("input[name='notice']:checked").val();
            //console.log(orderno +","+ type);
            if (orderno == "" || type == "" || orderno == undefined || type == undefined) {
                toastr.error("請輸入訂單編號，選擇身型資料");
                return;
            }
            testService.sendNotice(orderno, type).then(function (result) {
                if (result.data.success == false) {
                    toastr.error(result.data.message);
                } else {
                    toastr.success(result.data.message);
                }
                //console.log(result);
            })
        };
        vm.updatesss = function () {

            var id = $("#messageSendLogId").val();
            if (id == "" || id  == undefined ) {
                toastr.error("請輸入messageSendLogId");
                return;
            }
            var queryObj = {};
            queryObj['messageSendLogId'] = $("#messageSendLogId").val();

            testService.updatesss(queryObj).then(function (result) {
                if (result.data.success == false) {
                    toastr.error(result.data.message);
                } else {
                    toastr.success(result.data.message);
                }
                //console.log(result);
            })
        };


        vm.testInvoice = function () {
            var queryObj = {};
            queryObj['orderno'] = $("#invoiceorderNo").val();
            console.log('invoiceorderNo = ' + $("#invoiceorderNo").val())
            testService.testInvoice(queryObj).then(function (result) {
                if (result.data.success == false) {
                    toastr.error(result.data.message);
                } else {
                    toastr.success(result.data.message);
                }
            })
        };

        function init() {
            vm.functionId = 25;
            authService.checkPermission(vm.functionId);
        }
        init();
    }
})();
