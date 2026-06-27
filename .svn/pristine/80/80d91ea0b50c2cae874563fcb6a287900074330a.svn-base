(function () {
    angular
        .module('simplAdmin.core')
        .controller('SysLogCtrl', ['$stateParams', 'SysLogService', 'authService', SysLogCtrl]);


    function SysLogCtrl($stateParams, SysLogService, authService) {
        var vm = this;
        vm.logList = [];
        vm.totalRecords = 0;
        vm.totalPages = 1;
        vm.currentPage = 1;
        vm.itemsPerPage = 10;
        vm.functionList = [];
        vm.operationTypeConvert = operationTypeConvert;
        vm.sysLog = {};
        vm.get = function (page) {
            vm.isLoading = true;

            var queryObj = {
                UserName: $("#userName").val(),
                FunctionId: parseInt($("#functionId").val()),
                StartTime: $("#StartTime").val(),
                EndTime: $("#EndTime").val(),
                CurrentPage: page || 1,
                ItemsPerPage: vm.itemsPerPage
            }

            SysLogService.QuerySysLogList(queryObj)
                .then(function (result) {
                    console.log("查詢後台系統操作紀錄",result.data);
                    vm.logList = result.data.data;


                    //vm.users = result.data.list;
                    vm.totalRecords = result.data.totalRecords;
                    vm.totalPages = result.data.totalPages;
                    vm.currentPage = result.data.page;
                    vm.isLoading = false;
                })
                .catch(function (response) {
                    toastr.error('後臺系統操作紀錄，發生錯誤');
                });
        }

        vm.getFunctionList = function () {
            SysLogService.GetFunctionList().then(function (result) {
                vm.functionList = result.data.data;
            })
            .catch(function (response) {
                toastr.error('讀取FunctionList，發生錯誤');
            });
        }

        vm.pageChanged = function () {
            vm.get(vm.currentPage);
        };

        async function init() {
            vm.functionId = 24;
            await authService.checkPermission(vm.functionId).then(function (hasPermission) {
                vm.isPrivileged = hasPermission;
                if (vm.isPrivileged) {
                    vm.getFunctionList();
                }
            });   
        }
        init();

        function operationTypeConvert(operationTyppe) {
            switch (operationTyppe) {
                case 1:
                    return '新增';
                case 2:
                    return '刪除';
                case 3:
                    return '修改';
                case 4:
                    return '查詢';
                default:
                    return '匯入';
            }
        }

        vm.openSysLogDetail = function (log) {
            vm.sysLog = log;
            console.log(vm.sysLog);
            $('#SysLogDetailModal').modal('show');
        }
    }
})();
