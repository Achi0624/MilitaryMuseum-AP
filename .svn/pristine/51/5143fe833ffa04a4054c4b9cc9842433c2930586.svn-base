/*global angular*/
(function () {
    angular
        .module('simplAdmin.orders')
        .controller('OrderListCtrl', ['$stateParams', 'orderService',  'orderConverter', 'userConverter', 'userService', 'physicalChannelService', 'authService', OrderListCtrl]);

    function OrderListCtrl($stateParams, orderService,  orderConverter, userConverter, userService, physicalChannelService, authService) {
        var vm = this;
        vm.orderConverter = orderConverter;
        vm.orders = [];
        vm.tableStateRef = {};
        vm.totalRecords = 0
        vm.totalPages = 1
        vm.currentPage = 1
        vm.itemsPerPage = 10
        vm.orderStatusList = [];
        vm.orderSourceList = [];
        vm.orderTransactionTypeList = [];
        vm.orderTypeList = [];
        vm.orderPaymentMethodList = [];
        vm.orderShippingMethodList = [];
        vm.memberTypeList = [];
        vm.pcList = [];
        vm.isShowExport = false;

        var currentParam = {
            OrderNo: '',
            StartTime: '',
            EndTime: '',
            PaymentStartTime: '',
            PaymentEndTime: '',
            OrderSource: '',
            StoreNo: '',
            PosStoreNo: '',
            TransactionType: '',
            OrderType: '',
            OrderStatus: '',
            PaymentMethod: '',
            Identity: '',
            ShippingMethod: '',
            MilitaryNumber: '',
            UserMobile: '',
            ProductName: '',
            ProductBarCode: ''
        };

        function checkIsNoneConditions(obj) {
            // 取得物件的所有值
            var values = Object.values(obj);
            // 檢查是否每個值都是 "" 或 -1
            var allValuesMatch = values.every(value => value === '' || value == -1);

            if (allValuesMatch) {
                return true;
            }

            return false;
        }

        vm.getOrders = function (page) {
            var queryObj = {
                OrderNo: $("#orderNo").val(),
                StartTime: ($("#sDate").val() && `${$("#sDate").val()} 00:00:00`),
                EndTime: ($("#eDate").val() && `${$("#eDate").val()} 23:59:59.998`),
                PaymentStartTime: ($("#paymentsDate").val() && `${$("#paymentsDate").val()} 00:00:00`),
                PaymentEndTime: ($("#paymenteDate").val() && `${$("#paymenteDate").val()} 00:00:00`),
                OrderSource: parseInt($("#selectOrderSourceOption").val()),
                StoreNo: $("#storeNo").val(),
                PosStoreNo: $("#posStoreNo").val(),
                TransactionType: parseInt($("#selectOrderTransactionTypeOption").val()),
                OrderType: parseInt($("#selectOrderTypeOption").val()),
                OrderStatus: parseInt($("#selectOrderStatusOption").val()),
                PaymentMethod: parseInt($("#selectOrderPaymentMethodOption").val()),
                Identity: parseInt($("#identity").val()),
                ShippingMethod: parseInt($("#selectOrderShippingMethodOption").val()),
                MilitaryNumber: $("#militaryNumber").val(),
                UserMobile: $("#phoneNumber").val(),
                ProductName: $("#productName").val(),
                ProductBarCode: $("#productBarCode").val(),
                IsInstructor: parseInt($("#isInstructor").val().trim()),
                IsVip: parseInt($("#isVip").val().trim()),
            };

            if (checkIsNoneConditions(queryObj)) {
                toastr.error('請輸入至少一個查詢條件');
                return;
            }

            vm.isLoading = true;

            queryObj = {
                ...queryObj,
                ...{
                    CurrentPage: page || 1,
                    ItemsPerPage: vm.itemsPerPage
                }
            };

            orderService.getOrders(queryObj).then(function (result) {
                vm.orders = result.data.list;
                vm.totalRecords = result.data.totalRecords;
                vm.totalPages = result.data.totalPages;
                vm.currentPage = result.data.currentPage;
                vm.isLoading = false;
                vm.isShowExport = false;
                console.log(vm.orders);
                if (vm.totalRecords > 0) {

                    vm.isShowExport = true;

                    currentParam = queryObj;
                }
            })
        }
        //取得門市列
        vm.getPhysicalChannels = function () {
            physicalChannelService.getPhysicalChannels().then(function (result) {
                if (result.data.length > 0) {
                    vm.pcList = result.data.filter(function (item) {
                        return item.status === true;
                    });
                }
            })
        }

        vm.pageChanged = function () {
            vm.getOrders(vm.currentPage);
        };

        function init() {
            vm.functionId = 2;
            authService.checkPermission(vm.functionId);

            vm.memberTypeList = userConverter.resultMemberTypeListData_GLOBAL;
            vm.getPhysicalChannels();
            if (vm.memberTypeList.length === 0) {
                userService.getMemberTypeList()
                    .then(function (result) {
                        vm.memberTypeList = result.data;
                    })
                    .catch(function (response) {
                        toastr.error('取得會員類型資訊，發生錯誤');
                    });
            }

            if ($stateParams.militaryNumber) {
                $("#militaryNumber").val($stateParams.militaryNumber);
            }

            vm.orderStatusList = orderConverter.resultOrderStatusData_GLOBAL;
            if (vm.orderStatusList.length === 0) {
                orderService.getOrderStatusList().then(function (result) {
                    vm.orderStatusList = result.data;
                })
            }

            vm.orderSourceList = orderConverter.resultOrderSourceData_GLOBAL;
            if (vm.orderSourceList.length === 0) {
                orderService.getOrderSourceList().then(function (result) {
                    vm.orderSourceList = result.data;
                })
            }

            vm.orderTransactionTypeList = orderConverter.resultOrderTransactionTypeData_GLOBAL;
            if (vm.orderTransactionTypeList.length === 0) {
                orderService.getOrderTransactionTypeList().then(function (result) {
                    vm.orderTransactionTypeList = result.data;
                })
            }

            vm.orderTypeList = orderConverter.resultOrderTypeData_GLOBAL;
            if (vm.orderTypeList.length === 0) {
                orderService.getOrderTypeList().then(function (result) {
                    vm.orderTypeList = result.data;
                })
            }

            vm.orderPaymentMethodList = orderConverter.resultOrderPaymentMethodData_GLOBAL;
            if (vm.orderPaymentMethodList.length === 0) {
                orderService.getOrderPaymentMethodList().then(function (result) {
                    vm.orderPaymentMethodList = result.data;
                })
            }

            vm.orderShippingMethodList = orderConverter.resultOrderShippingMethodData_GLOBAL;
            if (vm.orderShippingMethodList.length === 0) {
                orderService.getOrderShippingMethodList().then(function (result) {
                    vm.orderShippingMethodList = result.data;
                })
            }
        }

        vm.export = function () {
            //if (currentParam.StartTime.trim() !== '' && currentParam.EndTime.trim() !== '') {
            //    const startDate = new Date(currentParam.StartTime);
            //    const endDate = new Date(currentParam.EndTime);

            //    if (!isNaN(startDate) && !isNaN(endDate)) {
            //        const diffDays = (endDate - startDate) / (1000 * 60 * 60 * 24);
            //        if (diffDays > 35) {
            //            toastr.error("成立日期的日期區間不可超過 35 天");
            //        } else {
                        
            //        }
            //    } else {
            //        toastr.error("成立日期的起訖非有效日期");
            //    }
            //} else {
            //    toastr.error("成立日期的起訖為必填，且日期區間不可超過35天");
            //}
            toastr.success('等待檔案下載');

            orderService.exportData(currentParam)
                .then(function (response) {
                    if (response.headers('Content-Type') === 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet') {
                        var blob = new Blob([response.data], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
                        var downloadLink = angular.element('<a></a>');
                        downloadLink.attr('href', window.URL.createObjectURL(blob));
                        downloadLink.attr('download', '訂單資料匯出.xlsx');
                        downloadLink[0].click();
                        toastr.success("訂單資料匯出成功");
                    } else {
                        toastr.error("查詢結果無資料匯出");
                    }
                })
                .catch(function () {
                    toastr.error('訂單資料匯出，發生錯誤');
                })

        }


        init();
    }
})();
