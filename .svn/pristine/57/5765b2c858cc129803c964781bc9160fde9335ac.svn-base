/*global angular*/
(function () {
    angular
        .module('simplAdmin.core')
        .factory('orderConverter', ['orderService', orderConverter]);

    function orderConverter(orderService) {
        var converter = {};
        var resultPhysicalChannelData_GLOBAL = [];
        converter.resultOrderStatusData_GLOBAL = [];
        converter.resultOrderSourceData_GLOBAL = [];
        converter.resultOrderTransactionTypeData_GLOBAL = [];
        converter.resultOrderTypeData_GLOBAL = [];
        converter.resultOrderPaymentMethodData_GLOBAL = [];
        converter.resultOrderShippingMethodData_GLOBAL = [];
        converter.resultOrderInvoiceTypeData_GLOBAL = [];
        converter.resultOrderMeasrueTypeData_GLOBAL = [];
        converter.resultOrderMeasurementsDataConfirmStatus_GLOBAL = [];
        converter.resultOrderInvoiceStatusData_GLOBAL = [];

        function init() {
            if (converter.resultOrderStatusData_GLOBAL.length === 0) {
                orderService.getOrderStatusList().then(function (result) {
                    converter.resultOrderStatusData_GLOBAL = result.data;
                });
            }

            if (converter.resultOrderSourceData_GLOBAL.length === 0) {
                orderService.getOrderSourceList().then(function (result) {
                    converter.resultOrderSourceData_GLOBAL = result.data;
                });
            }

            if (converter.resultOrderTransactionTypeData_GLOBAL.length === 0) {
                orderService.getOrderTransactionTypeList().then(function (result) {
                    converter.resultOrderTransactionTypeData_GLOBAL = result.data;
                });
            }

            if (converter.resultOrderTypeData_GLOBAL.length === 0) {
                orderService.getOrderTypeList().then(function (result) {

                    converter.resultOrderTypeData_GLOBAL = result.data;
                });
            }

            if (converter.resultOrderPaymentMethodData_GLOBAL.length === 0) {
                orderService.getOrderPaymentMethodList().then(function (result) {
                    converter.resultOrderPaymentMethodData_GLOBAL = result.data;
                });
            }

            if (converter.resultOrderShippingMethodData_GLOBAL.length === 0) {
                orderService.getOrderShippingMethodList().then(function (result) {
                    converter.resultOrderShippingMethodData_GLOBAL = result.data;
                });
            }

            if (converter.resultOrderInvoiceTypeData_GLOBAL.length === 0) {
                orderService.getOrderInvoiceTypeList().then(function (result) {
                    converter.resultOrderInvoiceTypeData_GLOBAL = result.data;
                });
            }

            if (converter.resultOrderMeasrueTypeData_GLOBAL.length === 0) {
                orderService.getOrderMeasrueTypeList().then(function (result) {
                    converter.resultOrderMeasrueTypeData_GLOBAL = result.data;
                });
            }

            if (resultPhysicalChannelData_GLOBAL.length === 0) {
                orderService.getPhysicalChannelList().then(function (result) {
                    resultPhysicalChannelData_GLOBAL = result.data;
                });
            }

            if (converter.resultOrderMeasurementsDataConfirmStatus_GLOBAL.length === 0) {
                orderService.getOrderMeasurementsDataConfirmStatusList().then(function (result) {
                    converter.resultOrderMeasurementsDataConfirmStatus_GLOBAL = result.data;
                });
            }

            if (converter.resultOrderInvoiceStatusData_GLOBAL.length === 0) {
                orderService.getOrderInvoiceStatusList().then(function (result) {
                    converter.resultOrderInvoiceStatusData_GLOBAL = result.data;
                });
            }
        }

        init();

        converter.orderSourceToMsg = function (input) {
            var result = converter.resultOrderSourceData_GLOBAL.find(function (item) {
                return item.key == input;
            });

            return result ? result.value : input
        };

        converter.orderTypeToMsg = function (input) {
            var result = converter.resultOrderTypeData_GLOBAL.find(function (item) {
                return item.key == input;
            });

            return result ? result.value : (input == 0 ? '-' : input)
        };

        converter.orderTransactionTypeToMsg = function (input) {
            var result = converter.resultOrderTransactionTypeData_GLOBAL.find(function (item) {
                return item.key == input;
            });
            return result ? result.value : input
        };

        converter.orderShippingMethodToMsg = function (input) {
            var result = converter.resultOrderShippingMethodData_GLOBAL.find(function (item) {
                return item.key == input;
            });

            return result ? result.value : input
        };
        converter.orderPaymentMethodToMsg = function (input) {
            var result = converter.resultOrderPaymentMethodData_GLOBAL.find(function (item) {
                return item.key == input;
            });

            return result ? result.value : input
        };

        converter.orderInvoiceTypeToMsg = function (input) {
            var result = converter.resultOrderInvoiceTypeData_GLOBAL.find(function (item) {
                return item.key == input;
            });

            return result ? result.value : input
        };

        converter.orderMeasrueTypeToMsg = function (input) {
            var result = converter.resultOrderMeasrueTypeData_GLOBAL.find(function (item) {
                return item.key == input;
            });

            return result ? result.value : input
        };

        converter.orderPhysicalChannelToMsg = function (input) {
            var result = resultPhysicalChannelData_GLOBAL.find(function (item) {
                return item.storeNo == input;
            });

            return result ? `${result.storeNo}-${result.pC_Name}` : input
        };

        converter.orderStatusToMsg = function (input) {
            var result = converter.resultOrderStatusData_GLOBAL.find(function (item) {
                return item.id == input;
            });

            return result ? result.name : input
        };

        converter.orderMeasurementsDataConfirmStatusToMsg = function (input) {
            var result = converter.resultOrderMeasurementsDataConfirmStatus_GLOBAL.find(function (item) {
                return item.key == input;
            });

            return result ? result.value : input
        };

        converter.orderInvoiceStatusToMsg = function (input) {
            var result = converter.resultOrderInvoiceStatusData_GLOBAL.find(function (item) {
                return item.key == input;
            });

            return result ? result.value : input
        };

        /**
         * 訂單代領人 - 是否委託
         * @param {any} input
         * @returns
         */
        converter.orderAgentIsDeleteToMsg = function (input) {
            if (input == 0) {
                return "接受";
            } else if (input == 1) {
                return "等待/拒絕";
            } else {
                return input;
            }
        };

        /**
         * 訂單代領人 - 是否回覆
         * @param {any} input
         * @returns
         */
        converter.orderAgentStatusToMsg = function (input) {
            if (input == 1) {
                return "否";
            } else if (input == 2) {
                return "是";
            } else {
                return input;
            }
        };

        return converter;
    }
})();
