/*global angular, confirm*/
(function () {
    angular
        .module('simplAdmin.catalog')
        .controller('ProductPreOrderCtrl', ['$stateParams', 'ProductPreOrderService', 'authService', ProductPreOrderCtrl]);

    function ProductPreOrderCtrl($stateParams, ProductPreOrderService, authService) {
        var vm = this;
        vm.preOrderProducts = [];
        vm.preOrderDate = {};
        vm.totalRecords = 0;
        vm.totalPages = 1;
        vm.page = 1;
        vm.itemsPerPage = 10;
        vm.pageArray = [];
        vm.preOrderList = [];
        vm.isShowExport = false;

        vm.uploadFile = function () {
            var fileInput = $("#upload")[0]
            var file = fileInput.files[0];
            if (file == null) {
                toastr.error("並無上傳的檔案");
                return;
            }
            ProductPreOrderService.uploadFile(file).then(function (response) {
                console.log(response);
                if (response.headers('Content-Type') === 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet') {
                    toastr.error("上傳失敗");
                    var blob = new Blob([response.data], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
                    var downloadLink = angular.element('<a></a>');
                    downloadLink.attr('href', window.URL.createObjectURL(blob));
                    downloadLink.attr('download', '預購資料上傳結果.xlsx');
                    downloadLink[0].click();
                } else {
                    toastr.success("上傳成功");
                }

            }).catch(function (error) {
                toastr.error(error.data.message);
            });
        };

        vm.DLclick = function () {
            console.log('使用onclick ');
            toastr.success('等待檔案下載');
        };

        vm.get = function (page) {
            vm.isLoading = true;
            var preOrderParams = {
                ProductBarCode: $("#Barcode").val(),
                StartTime: $("#StartTime").val(),
                EndTime: $("#EndTime").val(),
                CurrentPage: page || 1,
                ItemsPerPage: vm.itemsPerPage

            };

            ProductPreOrderService.get(preOrderParams).then(function (result) {
                console.log(result.data)
                vm.preOrderList = result.data.list;
                vm.totalRecords = result.data.totalRecords;
                vm.totalPages = result.data.totalPages;
                vm.page = result.data.currentPage;
                vm.isShowExport = false;
                vm.isLoading = false;
                if (vm.totalRecords > 0) {

                    vm.isShowExport = true;
                    //    console.log("isShowExport=" + vm.isShowExport);
                }
            });
        };
        vm.pageChanged = function () {
            vm.get(vm.currentPage);
        };

        vm.queryPreOrder = function (id) {
            vm.preOrderDate = {}
            ProductPreOrderService.queryPreOrder(id).then(function (result) {
                vm.preOrderDate = result.data;
                $("#quantity").val(vm.preOrderDate.quantity);
                $("#messageModal").modal('show');
            });
        };

        vm.edit = function (Id) {
            var preOrderDate = {};
            preOrderDate['quantity'] = $("#quantity").val();
            preOrderDate['id'] = Id;
            if (preOrderDate['quantity'] < 0) {
                alert("預購產品可預購數量必須大於等於0");
                return;
            }

            ProductPreOrderService.editPreOrder(preOrderDate).then(function (result) {
                if (result.data.success) {
                    $("#messageModal").modal('hide');
                    toastr.success(result.data.message);
                    vm.get();
                } else {
                    toastr.error(result.data.message);
                }
            })
                .catch(function (response) {
                    toastr.error(response.data.message);
                });

        };

        vm.ConvertIsFinal = function (isFinal) {
            switch (isFinal) {
                case 0:
                    return "否"
                case 1:
                    return "是"
                case 2:
                    return "停用"
            }
        }

        vm.pageChanged = function () {
            vm.get(vm.page);
        };

        vm.export = function () {
            toastr.success('等待檔案下載');
            var queryObj = {
                ProductBarCode: $("#Barcode").val(),
                StartTime: $("#StartTime").val(),
                EndTime: $("#EndTime").val(),
                CurrentPage: vm.page || 1,
                ItemsPerPage: vm.itemsPerPage
            }

            ProductPreOrderService.exportData(queryObj)
                .then(function (response) {
                    var blob = new Blob([response.data], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
                    var downloadLink = angular.element('<a></a>');
                    downloadLink.attr('href', window.URL.createObjectURL(blob));
                    downloadLink.attr('download', '預購商品資料匯出.xlsx');
                    downloadLink[0].click();
                })
                .catch(function () {
                    toastr.error('預購商品資料匯出，發生錯誤');
                })

        }


        async function init() {
            vm.functionId = 26;
            await authService.checkPermission(vm.functionId).then(function (hasPermission) {
                vm.isPrivileged = hasPermission;
                if (vm.isPrivileged) {
                    if ($stateParams.barCode != null) {
                        console.log($stateParams.barCode);
                        $("#Barcode").val($stateParams.barCode);
                    }

                    vm.get();
                }
            });
        }
        init();
    }
})();
