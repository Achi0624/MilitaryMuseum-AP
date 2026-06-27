(function () {
    angular
        .module('simplAdmin.catalog')
        .controller('EcStockMovementCtrl', ['ECstockService', 'authService', EcStockMovementCtrl]);

    function EcStockMovementCtrl(ECstockService, authService) {
        var vm = this;
        vm.ecStockMovement = [];
        vm.pageSize = 10;
        vm.currentPage = 1;
        //vm.resetPageOnSearch = false;
        vm.totalRecords = 0
        vm.totalPages = 1
        vm.isLoading = false;

        var currentParam = {
            ProductName: '',
            Barcode: '',
            MovmentNo: '',
            OrderNo: '',
            QuantityAdjustment: '',
            StartTime: '',
            EndTime: '',
        }

        vm.query = function (page) {
            vm.isLoading = true;
            var param = {
                ProductName: $("#ProductName").val(),
                Barcode: $("#Barcode").val(),
                MovmentNo: $("#MovmentNo").val(),
                OrderNo: $("#OrderNo").val(),
                QuantityAdjustment: $("#QuantityAdjustment").val(),
                StartTime: $("#StartTime").val(),
                EndTime: $("#EndTime").val(),
                Page: page || 1,
                PageSize: vm.pageSize
            };
            ECstockService.QueryECSaleableQuantityMovmentList(param).then(function (result) {
                //console.log("Query", result.data);
                if (result.data.success) {
                    toastr.success(result.data.message);
                    vm.ecStockMovement = result.data.list.Data;
                    vm.totalRecords = result.data.list.TotalRecords;
                    vm.totalPages = result.data.list.TotalPages;
                    vm.currentPage = page;

                    currentParam = {
                        ProductName: param.ProductName,
                        Barcode: param.Barcode,
                        MovmentNo: param.MovmentNo,
                        OrderNo: param.OrderNo,
                        QuantityAdjustment: param.QuantityAdjustment,
                        StartTime: param.StartTime,
                        EndTime: param.EndTime
                    }
                } else {
                    toastr.error(result.data.message);
                }
                vm.isLoading = false;
            });
            vm.resetPageOnSearch = false;

        };

        vm.pageChanged = function () {
            //console.log("TEST1-PAGE=" + vm.currentPage);
            vm.query(vm.currentPage);
        };

        vm.export = function () {
            toastr.success('等待檔案下載');

            ECstockService.exportData(currentParam)
                .then(function (response) {
                    if (response.headers('Content-Type') === 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet') {
                        var blob = new Blob([response.data], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
                        var downloadLink = angular.element('<a></a>');
                        downloadLink.attr('href', window.URL.createObjectURL(blob));
                        downloadLink.attr('download', 'EC庫存異動紀錄資料匯出.xlsx');
                        downloadLink[0].click();
                        toastr.success("庫存異動紀錄資料匯出成功");
                    } else {
                        toastr.error("查詢結果無資料匯出");
                    }
                    
                })
                .catch(function () {
                    toastr.error('EC庫存異動紀錄資料匯出，發生錯誤');
                })

        }

        async function init() {
            vm.functionId = 9;
            await authService.checkPermission(vm.functionId).then(function (hasPermission) {
                vm.isPrivileged = hasPermission;
                if (vm.isPrivileged) {
                    vm.query();
                }
            });
        }
        init()
    }
})();
