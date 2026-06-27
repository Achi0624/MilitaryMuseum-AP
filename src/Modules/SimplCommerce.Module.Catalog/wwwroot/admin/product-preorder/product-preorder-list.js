(function () {
    angular
        .module('simplAdmin.catalog')
        .controller('ProductPreOrderListCtrl', ['$stateParams', 'ProductPreOrderService', 'authService', ProductPreOrderListCtrl]);

    function ProductPreOrderListCtrl($stateParams, ProductPreOrderService, authService) {
        var vm = this;
        vm.preOrderProducts = [];
        vm.preOrderDate = {};
        vm.totalRecords = 0;
        vm.totalPages = 1;
        vm.page = 1;
        vm.itemsPerPage = 10;
        vm.pageArray = [];
        vm.preOrderList = [];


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
                vm.preOrderList = result.data.list;
                vm.totalRecords = result.data.totalRecords;
                vm.totalPages = result.data.totalPages;
                vm.page = result.data.currentPage; 
                
                vm.isLoading = false;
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
            if (preOrderDate['quantity']  <  0) {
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
        vm.pageChanged = function () {
            vm.get(vm.page);
        };
        
        function init() {
            vm.functionId = 26;
            authService.checkPermission(vm.functionId);

            vm.get();
        }
        init();
    }
})();
