/*global angular*/
(function () {
    angular
        .module('simplAdmin.orders')
        .controller('OrderDetailCtrl', ['$stateParams', 'orderService', 'orderConverter', 'userService', 'authService', 'testService', OrderDetailCtrl]);

    function OrderDetailCtrl($stateParams, orderService, orderConverter, userService, authService, testService) {
        var vm = this;
        vm.orderConverter = orderConverter;
        vm.orderStatusList = [];
        vm.filteredOrderStatusList = [];
        vm.orderNo = $stateParams.orderNo;
        vm.selectedOrderStatus = 0;
        vm.resultData = {};
        vm.orderType = 0;
        vm.orderType = 0;
        vm.transactionType = 0;
        vm.orderstaus = 0;
        vm.userService = userService;
        vm.isShowReturnOrderCancelButton = false;
        vm.isShowMeasureOrderCancelButton = false;
        vm.fun2 = false;
        vm.fun3 = false;
        vm.fun4 = false;
        vm.fun5 = false;
        vm.fun6 = false;
        vm.fun7 = false;
        vm.fun8 = false;
        vm.returnOrderNo = "";
        vm.returnShippingMethod = 1;
        vm.returnName = "";
        vm.returnMobile = "";
        vm.returnAddress = "";
        vm.returnStoreNo = "";
        vm.returnOrderNote = "";
        vm.activeTab = 0;
        vm.isEditMeasureData = false;
        vm.measurements = {
            Height: null,
            Weight: null,
            Waist: null,
            Shoe: '',
            Head: null,
            Neck: null,
            Sleeve: null,
            Hip: null,
            Thigh: null,
            Inseam: null
        };
        vm.fixMemo = "";
        vm.measureData = {
            upper: {},     // 上身
            lower: {},  // 下身
            coat: {},    // 外套
            other: {}    // 其他
        };

        vm.upperFields = [
            "領圍", "肩寬", "胸圍", "上衣中腰", "袖長", "袖長位置", "衣長", "手臂圍",
            "套量服尺碼", "套量領圍", "套量肩寬", "套量胸圍", "套量上衣中腰", "套量袖長",
            "套量袖長位置", "套量衣長", "套量手臂圍"
        ];

        vm.lowerFields = [
            "褲腰圍", "臀圍", "直襠", "腿圍", "褲長", "褲長位置", "裙長", "裙長位置", "全襠",
            "套量褲尺碼", "套量褲腰圍", "套量臀圍", "套量直襠", "套量腿圍", "套量褲長",
            "套量褲長位置", "套量裙長", "套量裙長位置", "套量全襠"
        ];

        vm.coatFields = [
            "套量服尺碼", "肩寬", "胸圍", "上衣中腰", "袖長", "袖長位置", "衣長", "手臂圍",
            "袖衫修圓", "加領省", "口袋高度", "開衩"
        ];

        vm.otherFields = [
            "兵籍名條"
        ];
        vm.upperFields.forEach(field => vm.measureData.upper[field] = "");
        vm.lowerFields.forEach(field => vm.measureData.lower[field] = "");
        vm.coatFields.forEach(field => vm.measureData.coat[field] = "");
        vm.otherFields.forEach(field => vm.measureData.other[field] = "");
        vm.returnorderProductDetailList = [];
        vm.returnMemo = "";
        vm.returnShippingfee = 0;
        vm.isArtificial = false;
        vm.refundTime = null;
        vm.allowanceTime = null;
        vm.invalidTime = null;

        function getOrder() {
            orderService.getOrder(vm.orderNo).then(function (result) {
                vm.resultData = result.data.data;
                // console.log(" vm.resultData.orderProductDetailList", vm.resultData.orderProductDetailList)
                vm.orderType = vm.resultData.order.orderType;
                vm.transactionType = vm.resultData.order.transactionType;
                vm.orderstaus = vm.resultData.order.orderStatus;
                if (vm.transactionType == 2 && vm.orderstaus != 200 && vm.orderstaus != 290) {
                    vm.isShowReturnOrderCancelButton = vm.fun2;
                }
                vm.resultData.returnList.forEach(function (item) {
                    item.returnQuantity = item.saleQuantity; // 預設為最大值
                    item.selected = false; 
                });
                vm.returnShippingfee = vm.resultData.order.shippingFee;
                vm.returnorderProductDetailList = vm.resultData.orderProductDetailList.map(function (item) {
                    return {
                        ...item,
                        returnQuantity: item.saleQuantity, // 預設為最大值
                        returnMilitaryPoints: item.detailTotalMilitaryPoints >= 0 ? item.detailTotalMilitaryPoints : item.detailTotalMilitaryPoints * -1,
                        returnPayment: item.detailTotalPayment >= 0 ? item.detailTotalPayment : item.detailTotalPayment * -1,
                        returnBonus: item.bonus >= 0 ? item.bonus : item.bonus * -1,
                        returnVoucher: item.voucher >= 0 ? item.voucher : item.voucher * -1,
                    };
                });
                vm.filterOrderStatusList();
                //else if (vm.transactionType == 1 && (vm.orderType == 2 || vm.orderType == 5) && vm.orderstaus <= 110)
                //{
                //    vm.isShowMeasureOrderCancelButton = vm.fun3;
                //}
            }).catch(function (response) {
                toastr.error('查詢發生錯誤');
            }).finally(function () {
                updateButtonsVisibility();
            })
        };

        function updateButtonsVisibility() { };

        vm.openCalendar = function (e, picker) {
            vm[picker].open = true;
        };

        vm.filterMeasrueType = function filterMeasrueType(dataList, measrueType) {
            return dataList.filter(function (data) {
                var isMatch = (data.measrueType == measrueType)
                return isMatch;
            });
        }
        vm.cancelOrder = function () {
            $("#messageModal").modal('show');
        }
        vm.confirm = function () {
            if (vm.isShowReturnOrderCancelButton) {
                var reason = $("#cancelReason").val().trim();
                var returnorder = vm.orderNo;
                // console.log("returnorder" + returnorder)
                var length = reason.length;
                if (length == 0) {
                    alert('取消原因為必填。');
                    return;
                }
                bootbox.confirm('請確認是否要取消退貨單' + returnorder + '，取消原因：' + reason, function (result) {
                    if (result) {
                        vm.cancel(reason, returnorder);
                    }
                });
            }
        };
        vm.cancel = function (reason, returnorder) {
            $("#messageModal").modal('hide');

            var cancelRtn =
            {
                Reason: reason,
                OrderNo: returnorder
            };
            orderService.cancelReturnOrder(cancelRtn).then(function (result) {
                if (result.data.success) {
                    toastr.success(result.data.message);
                    vm.isShowReturnOrderCancelButton = false;
                    init();
                } else {
                    toastr.error(result.data.message);
                }
            }).catch(function (response) {
                toastr.error('查詢發生錯誤');
            });

        }
        vm.updateShippingInfo = function () {
            $("#shippingInfoModal").modal('show');
        }
        vm.confirmUpdate = function (shippingMethod) {
            var orderNo = vm.orderNo;
            var storeNo = "";
            var receiverName = ""; 
            var receiverMobile = "";
            var receiverAddress = "";
            if (shippingMethod == 1) {
                storeNo = $("#updateStoreNo").val();
                var length = storeNo.length;
                if (length == 0) {
                    alert('門市編號為必填。');
                    return;
                }
            } else if (shippingMethod == 2) {
                var msg = "";
                receiverName = $("#updateReceiverName").val();
                var nameLength = receiverName.length;
                if (nameLength == 0) {
                    msg += "收件人姓名為必填\n"
                }
                receiverMobile = $("#updateReceiverMobile").val();
                var mobileLength = receiverMobile.length;
                if (mobileLength == 0) {
                    msg += "收件人手機為必填\n"
                }
                receiverAddress = $("#updateReceiverAddress").val();
                var addressLength = receiverAddress.length;
                if (addressLength == 0) {
                    msg += "收件地址為必填\n"
                }
                if (msg != "") {
                    alert(msg);
                    return;
                }
            }
            var form =
            {
                EcOrderNo: orderNo,
                StoreNo: storeNo,
                ReceiverName: receiverName,
                ReceiverMobile: receiverMobile,
                ReceiverAddress: receiverAddress,
            };
            // console.log("form = ", form);
            orderService.updateShippingInfo(form).then(function (result) {
                if (result.data.success) {
                    $("#shippingInfoModal").modal('hide');
                    toastr.success(result.data.message);
                    vm.isShowReturnOrderCancelButton = false;
                    init();
                } else {
                    toastr.error(result.data.message);
                }
            }).catch(function (response) {
                toastr.error('發生錯誤');
            });

        };
        vm.returnOrder = function () {
            vm.returnOrderNo = "";
            vm.returnShippingMethod = 1;
            vm.returnName = "";
            vm.returnMobile = "";
            vm.returnAddress = "";
            vm.returnStoreNo = "";
            vm.returnOrderNote = "";
            $("#returnModal").modal('show');
        }
        vm.toggleAll = function () {
            angular.forEach(vm.resultData.returnList, function (item) {
                item.selected = vm.selectAll;
            });
        };
        vm.updateSelectAll = function () {
            var allSelected = vm.resultData.returnList.every(function (item) {
                return item.selected;
            });
            vm.selectAll = allSelected;
        };
        vm.confirmReturnOrder = function () {
            var message = "";
            if (vm.returnOrderNo.length == 0) {
                message += "退貨單編號為必填\n";
            }
            if (vm.returnOrderNote.length == 0) {
                message += "退貨原因為必填\n";
            }
            console.log("vm.returnShippingMethod=", vm.returnShippingMethod, "vm.returnStoreNo.length=", vm.returnStoreNo.length)
            if (vm.returnShippingMethod == 1) {
                if (vm.returnStoreNo.length == 0) {
                    message += "配送方式為門市取貨，門市編號為必填\n";
                }
            } else if (vm.returnShippingMethod == 2) {
                if (vm.returnName.length == 0) {
                    message += "收件人姓名為必填\n"
                }
                if (vm.returnMobile.length == 0) {
                    message += "收件人手機為必填\n"
                }
                if (vm.returnAddress.length == 0) {
                    message += "收件地址為必填\n"
                }
                vm.returnStoreNo = "0000";
               
            }
            if (message.length != "") {
                alert(message);
                return;
            }
            var returnItems = vm.resultData.returnList
                .filter(function (x) {
                    return x.selected && x.returnQuantity > 0;
                })
                .map(function (x) {
                    return {
                        originalOrderDetailNo: x.detailSortNo,
                        productBarCode: x.productBarCode,
                        returnQuantity: x.returnQuantity
                    };
                });

            if (returnItems.length == 0) {
                alert("未選擇退貨商品或商品退貨數量為0");
                return;
            }
            var form = {
                StoreNo: vm.returnStoreNo,
                OriginalOrderNo: vm.orderNo,
                EcOrderReturnNo: vm.returnOrderNo,
                OrderNote: vm.returnOrderNote,
                ReturnName: vm.returnName,
                ReturnMobile: vm.returnMobile,
                ReturnAddress: vm.returnAddress,
                EcOrderReturnProductDetailList: returnItems
            }
            orderService.createReturnOrder(form).then(function (result) {
                if (result.data.success) {
                    $("#returnModal").modal('hide');
                    toastr.success(result.data.message);
                    init();
                } else {
                    toastr.error(result.data.message);
                }
            }).catch(function (response) {
                toastr.error('發生錯誤');
            });
        };
        vm.submitMeasure = function () {
            if (vm.resultData.order.transactionType == 3 && vm.fixMemo.length == 0) {
                alert("返修單，備註為必填")
                return;
            }
            var count = 0;
            var measureItems = vm.resultData.orderProductDetailList
                .map(function (x) {
                    return {
                        orderDetailNo: ++count,
                        productBarCode: x.productBarCode,
                    };
                });
            // 建立物件
            vm.measurements = {
                Height: vm.measurements.Height || 0.0,
                Weight: vm.measurements.Weight || 0.0,
                Waist: vm.measurements.Waist || 0.0,
                Shoe: vm.measurements.Shoe || '',         
                Head: vm.measurements.Head || 0.0,
                Neck: vm.measurements.Neck || 0.0,
                Sleeve: vm.measurements.Sleeve || 0.0,
                Hip: vm.measurements.Hip || 0.0,
                Thigh: vm.measurements.Thigh || 0.0,
                Inseam: vm.measurements.Inseam || 0.0
            };

            const requestBody = {
                MeasurementsStoreNo: vm.resultData.order.measurementsStoreNo,
                EcOrderNo: vm.orderNo,
                MeasurementsTime: new Date().toISOString(),
                UpperMeasurementsData: JSON.stringify(vm.measureData.upper),
                LowerMeasurementsData: JSON.stringify(vm.measureData.lower),
                CoatMeasurementsData: JSON.stringify(vm.measureData.coat),
                OtherMeasurementsData: JSON.stringify(vm.measureData.other),
                FixMemo: vm.fixMemo,
                isAccept: null,
                MeasurementsData: {
                    LatestUpdateOn: new Date().toISOString(),
                    Height: vm.measurements.Height ,
                    Weight: vm.measurements.Weight,
                    Shoe: vm.measurements.Shoe,
                    Head: vm.measurements.Head,
                    Neck: vm.measurements.Neck,
                    Sleeve: vm.measurements.Sleeve,
                    Waist: vm.measurements.Waist,
                    Hip: vm.measurements.Hip,
                    Thigh: vm.measurements.Thigh,
                    Inseam: vm.measurements.Inseam
                },
                MeasurementsOrderProductDetailList: measureItems
            };

            orderService.updateMeasureData(requestBody).then(function (result) {
                if (result.data.success) {
                    toastr.success(result.data.message);
                    vm.isEditMeasureData = false;
                    init();
                } else {
                    toastr.error(result.data.message);
                }
            }).catch(function (response) {
                toastr.error('發生錯誤');
            });

        };
        vm.returnConfirmModal = function () {
            $("#returnConfirmModal").modal('show');
        }

        vm.returnConfirm = function () {
            if (vm.returnMemo.length == 0) {
                alert("退貨備註為必填")
                return;
            }

            function toISOStringSafe(dateValue) {
                return (dateValue instanceof Date) ? dateValue.toISOString() : null;
            }
            var form = {
                ecOrderNo: vm.orderNo,
                returnShippingfee: vm.returnShippingfee,
                returnMemo: vm.returnMemo,
                refundTime: toISOStringSafe(vm.refundTime),
                allowanceTime: toISOStringSafe(vm.allowanceTime),
                invalidTime: toISOStringSafe(vm.invalidTime),
                returnDetail: vm.returnorderProductDetailList
            }
            orderService.returnConfirm(form).then(function (result) {
                if (result.data.success) {
                    $("#returnConfirmModal").modal('hide');
                    toastr.success(result.data.message);
                    init();
                } else {
                    toastr.error(result.data.message);
                }
            }).catch(function (response) {
                toastr.error('發生錯誤');
            });

        }
        vm.enforceMaxMin = function (item, field, maxVal) {
            let value = item[field];
            const max = Math.abs(maxVal); // 最大值
            if (value === undefined || value === null) {
                item[field] = max; // 預設值
            } else {
               
                const min = 0;
                if (value > max) item[field] = max;
                if (value < min) item[field] = min;
            }
        };

        vm.updateLogisticsStatusCode = function () {
            vm.selectedOrderStatus = 0;
            $("#updateLogisticsModal").modal('show');
        }

        vm.filterOrderStatusList = function () {
            if (vm.resultData.order.transactionType === 1) {
                vm.filteredOrderStatusList = vm.orderStatusList.filter(item =>
                    [115, 120, 130, 190].includes(item.id));
            } else if (vm.resultData.order.transactionType === 2) {
                vm.filteredOrderStatusList = vm.orderStatusList.filter(item =>
                    [230].includes(item.id));
            } else if (vm.resultData.order.transactionType === 3) {
                vm.filteredOrderStatusList = vm.orderStatusList.filter(item =>
                    [315, 320, 330, 390].includes(item.id));
            } else {
                vm.filteredOrderStatusList = [];
            }
        };

        vm.changecode = function () {
            var orderno = vm.resultData.order.orderNo;
            var code = vm.selectedOrderStatus;
            if (code == 0) {
                toastr.error("請選擇物流狀態");
                return;
            }
            testService.changecode(orderno, code).then(function (result) {
                if (result.data.success == false) {
                    toastr.error(result.data.message);
                } else {
                    $("#updateLogisticsModal").modal('hide');
                    toastr.success(result.data.message);
                    init();
                }
                //console.log(result);
            })
        };
        vm.cancelEdit = function () {
            init();
        }
        function init() {
            vm.functionId = 2;
            authService.checkPermission(vm.functionId);
            vm.orderStatusList = orderConverter.resultOrderStatusData_GLOBAL;
            if (vm.orderStatusList.length === 0) {
                orderService.getOrderStatusList().then(function (result) {
                    vm.orderStatusList = result.data;
                })
            }
            getUserPrivilegeDetail();
            getOrder();
        }
        function getUserPrivilegeDetail() {
            vm.userService.queryUserPrivilegeDetail().then(function (result) {
                if (result.data.success) {
                    vm.fun2 = result.data.data.some(function (item) {
                        return item.functionDetailId === 2;
                    });

                    //vm.fun3 = result.data.data.some(function (item) {
                    //    return item.functionDetailId === 3
                    //});
                    vm.fun4 = result.data.data.some(function (item) {
                        // 更新量身資訊
                        return item.functionDetailId === 10;
                    });
                    vm.fun5 = result.data.data.some(function (item) {
                        // 補建退貨單
                        return item.functionDetailId === 11;
                    });
                    vm.fun6 = result.data.data.some(function (item) {
                        // 更新訂單配送資料
                        return item.functionDetailId === 12;
                    });
                    vm.fun7 = result.data.data.some(function (item) {
                        // 退貨金額及返還點數確認
                        return item.functionDetailId === 13;
                    });
                    vm.fun8 = result.data.data.some(function (item) {
                        // 更新物流狀態
                        return item.functionDetailId === 14;
                    });
                } else {
                    alert(result.data.message);
                }
            });
        };
        init();

    }
})();
