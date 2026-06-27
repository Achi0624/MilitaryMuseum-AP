/*global angular*/
(function () {
    angular
        .module('simplAdmin.orders')
        .factory('orderService', ['$http', orderService]);

    function orderService($http) {
        var service = {
            getOrders: getOrders,
            getOrdersForGrid: getOrdersForGrid,
            getOrder: getOrder,
            getPhysicalChannelList: getPhysicalChannelList,
            getOrderStatus: getOrderStatus,
            changeOrderStatus: changeOrderStatus,
            getOrderHistory: getOrderHistory,
            getOrdersExport: getOrdersExport,
            getOrderLinesExport: getOrderLinesExport,
            getCart: getCart,
            addCartItem: addCartItem,
            updateCartItem: updateCartItem,
            removeCartItem: removeCartItem,
            getCountries: getCountries,
            getStatesOrProvinces: getStatesOrProvinces,
            getDistricts: getDistricts,
            updateTaxAndShippingPrice: updateTaxAndShippingPrice,
            createOrder: createOrder,
            getCustomerAddresses: getCustomerAddresses,
            getOrderStatusList: getOrderStatusList,
            getOrderSourceList: getOrderSourceList,
            getOrderTransactionTypeList: getOrderTransactionTypeList,
            getOrderTypeList: getOrderTypeList,
            getOrderPaymentMethodList: getOrderPaymentMethodList,
            getOrderShippingMethodList: getOrderShippingMethodList,
            getOrderInvoiceTypeList: getOrderInvoiceTypeList,
            getOrderMeasrueTypeList: getOrderMeasrueTypeList,
            getOrderMeasurementsDataConfirmStatusList: getOrderMeasurementsDataConfirmStatusList,
            getOrderInvoiceStatusList: getOrderInvoiceStatusList,
            exportData: exportData,
            cancelReturnOrder: cancelReturnOrder,
            updateShippingInfo: updateShippingInfo,
            createReturnOrder: createReturnOrder,
            updateMeasureData: updateMeasureData,
            returnConfirm: returnConfirm
        };

        var orderStatusListPromise;
        var orderSourceListPromise;
        var orderTransactionTypeListPromise;
        var orderTypeListPromise;
        var orderPaymentMethodListPromise;
        var orderShippingMethodListPromise;
        var orderInvoiceTypeListPromise;
        var orderMeasrueTypeListPromise;
        var orderMeasurementsDataConfirmStatusListPromise;
        var orderInvoiceStatusListPromise;


        return service;

        function getOrdersForGrid(params) {
            return $http.post('api/orders/grid', params);
        }

        /**
         * 查詢訂單
         * @param {any} obj
         * @returns
         */
        function getOrders(obj) {
            return $http.post('api/orders/query/list', obj);
        }

        /**
         * 查詢訂單明細
         * @param {any} orderNo
         * @returns
         */
        function getOrder(orderNo) {
            return $http.get(`api/orders/query/detail/${orderNo}`);
        }

        function getOrderStatus() {
            return $http.get('api/orders/order-status');
        }

        /**
         * 訂單狀態(下拉選單)
         * @returns
         */
        function getOrderStatusList() {
            if (!orderStatusListPromise || orderStatusListPromise?.$$state?.value?.data) {
                orderStatusListPromise = $http.get('api/orders/order-status-list');
                return orderStatusListPromise;
            }

            return orderStatusListPromise;
        }

        /**
         * 物流通路
         * @returns
         */
        function getPhysicalChannelList() {
            return $http.get('api/physical-channel');
        }

        /**
         * 訂單來源
         * @returns
         */
        function getOrderSourceList() {
            if (!orderSourceListPromise || orderSourceListPromise?.$$state?.value?.data) {
                orderSourceListPromise = $http.get('api/orders/order-source-list');
                return orderSourceListPromise;
            }

            return orderSourceListPromise;
        }

        /**
         * 訂單交易類別(下拉選單)
         * @returns
         */
        function getOrderTransactionTypeList() {
            if (!orderTransactionTypeListPromise || orderTransactionTypeListPromise?.$$state?.value?.data) {
                orderTransactionTypeListPromise = $http.get('api/orders/order-transaction-type-list');
                return orderTransactionTypeListPromise;
            }

            return orderTransactionTypeListPromise;
        }

        /**
         * 訂單類型(下拉選單)
         * @returns
         */
        function getOrderTypeList() {
            if (!orderTypeListPromise || orderTypeListPromise?.$$state?.value?.data) {
                orderTypeListPromise = $http.get('api/orders/order-type-list');
                return orderTypeListPromise;
            }

            return orderTypeListPromise;
        }

        /**
         * 支付方式(下拉選單)
         * @returns
         */
        function getOrderPaymentMethodList() {
            if (!orderPaymentMethodListPromise || orderPaymentMethodListPromise?.$$state?.value?.data) {
                orderPaymentMethodListPromise = $http.get('api/orders/order-payment-method-list');
                return orderPaymentMethodListPromise;
            }

            return orderPaymentMethodListPromise;
        }

        /**
         * 送貨方式(下拉選單)
         * @returns
         */
        function getOrderShippingMethodList() {
            if (!orderShippingMethodListPromise || orderShippingMethodListPromise?.$$state?.value?.data) {
                orderShippingMethodListPromise = $http.get('api/orders/order-shipping-method-list');
                return orderShippingMethodListPromise;
            }

            return orderShippingMethodListPromise;
        }

        /**
         * 發票類型
         * @returns
         */
        function getOrderInvoiceTypeList() {
            if (!orderInvoiceTypeListPromise || orderInvoiceTypeListPromise?.$$state?.value?.data) {
                orderInvoiceTypeListPromise = $http.get('api/orders/order-invoice-type-list');
                return orderInvoiceTypeListPromise;
            }

            return orderInvoiceTypeListPromise;
        }

        /**
         * 量制類型
         * @returns
         */
        function getOrderMeasrueTypeList() {
            if (!orderMeasrueTypeListPromise || orderMeasrueTypeListPromise?.$$state?.value?.data) {
                orderMeasrueTypeListPromise = $http.get('api/orders/order-measrue-type-list');
                return orderMeasrueTypeListPromise;
            }

            return orderMeasrueTypeListPromise;
        }

        /**
         * 量身數據確認狀態
         * @returns
         */
        function getOrderMeasurementsDataConfirmStatusList() {
            if (!orderMeasurementsDataConfirmStatusListPromise || orderMeasurementsDataConfirmStatusListPromise?.$$state?.value?.data) {
                orderMeasurementsDataConfirmStatusListPromise = $http.get('api/orders/order-measurements-data-confirm-status-list');
                return orderMeasurementsDataConfirmStatusListPromise;
            }

            return orderMeasurementsDataConfirmStatusListPromise;
        }

        /**
         * 發票狀態
         * @returns
         */
        function getOrderInvoiceStatusList() {
            if (!orderInvoiceStatusListPromise || orderInvoiceStatusListPromise?.$$state?.value?.data) {
                orderInvoiceStatusListPromise = $http.get('api/orders/order-invoice-status-list');
                return orderInvoiceStatusListPromise;
            }

            return orderInvoiceStatusListPromise;
        }

        function changeOrderStatus(orderId, statusModel) {
            return $http.post('api/orders/change-order-status/' + orderId, statusModel);
        }

        function getOrderHistory(orderId) {
            return $http.get('api/orders/' + orderId + '/history');
        }

        function getOrdersExport(params) {
            var config = { responseType: 'blob' };
            var httpPromise = $http.post('api/orders/export', params, config);

            httpPromise.then(function (response) {
                var blob = new Blob([response.data], { type: "text/csv" });
                getBlob(blob, "orders-export.csv");
            });
        }

        function getOrderLinesExport(params) {
            var config = { responseType: 'blob' };
            var httpPromise = $http.post('api/orders/lines-export', params, config);

            httpPromise.then(function (response) {
                var blob = new Blob([response.data], { type: "text/csv" });
                getBlob(blob, "order-lines-export.csv");
            });
        }

        function getBlob(blob, filename) {
            //IE11 & Edge
            if (navigator.msSaveBlob) {
                navigator.msSaveBlob(blob, filename);
            }
            else {
                var objectUrl = URL.createObjectURL(blob);
                var a = document.createElement("a");
                a.href = objectUrl;
                a.style = "display: none";
                a.download = filename; // gives it a name via an a tag
                document.body.appendChild(a);
                a.click();
                window.URL.revokeObjectURL(objectUrl);
                document.body.removeChild(a);
            }
        }

        function getCart(customerId) {
            return $http.get('api/customers/' + customerId + '/cart');
        }

        function addCartItem(customerId, cartItem) {
            return $http.post('api/customers/' + customerId + '/add-cart-item', cartItem);
        }

        function updateCartItem(cartItem) {
            return $http.put('api/carts/items/' + cartItem.id, cartItem);
        }

        function removeCartItem(cartItemId) {
            return $http.delete('api/carts/items/' + cartItemId);
        }

        function getCountries() {
            return $http.get('api/countries');
        }

        function getStatesOrProvinces(countryId) {
            return $http.get('/api/country-states-provinces/' + countryId);
        }

        function getDistricts(stateOrProvinceId) {
            return $http.get('api/states-provinces/' + stateOrProvinceId + '/districts');
        }

        function updateTaxAndShippingPrice(cartId, taxAndShippingPriceRequestVm) {
            return $http.post('api/cart/' + cartId + '/update-tax-and-shipping-prices', taxAndShippingPriceRequestVm);
        }

        function createOrder(cartId, orderInfo) {
            return $http.post('api/cart/' + cartId + '/order', orderInfo);
        }

        function getCustomerAddresses(customerId) {
            return $http.get('api/users/' + customerId + '/addresses');
        }

        function exportData(params) {
            return $http.post('api/orders/bg/order/exportOrders', params, { responseType: 'arraybuffer' });
        }
        function cancelReturnOrder(cancelOrder) {
            return $http.post("api/orders/bg/order/cancelReturnOrder", cancelOrder);
        }
        function updateShippingInfo(form) {
            return $http.post("api/orders/updateShippingInfo", form);
        }
        function createReturnOrder(form) {
            return $http.post("api/orders/bg/createReturnOrder", form);
        }
        function updateMeasureData(form) {
            return $http.post("api/orders/bg/updateMeasureData", form);
        }
        function returnConfirm(form) {
            return $http.post("api/orders/bg/returnConfirm", form);
        }
        
    }
})();
