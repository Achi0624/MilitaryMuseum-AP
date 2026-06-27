/*global angular*/
(function () {
    angular
        .module('simplAdmin.core')
        .factory('ReportService', ['$http', ReportService]);

    function ReportService($http) {
        var service = {
            DLPointsError: DLPointsError,
            DLTotalRegisterUserReport: DLTotalRegisterUserReport,
            DLyNotCancelOrderReport: DLyNotCancelOrderReport,
            DLNotCancelOrderProductDetailReport: DLNotCancelOrderProductDetailReport,
            DLOrderComparePayment: DLOrderComparePayment,
            DLOrderNoInvoice: DLOrderNoInvoice,
            DLSalesAndReturnOrderReport: DLSalesAndReturnOrderReport,
            bankStatement: bankStatement
            
        };
        return service;



        function DLPointsError() {
            return $http.post('api/report/query/DLPointsError')
        }
        function DLTotalRegisterUserReport() {
            return $http.post('api/report/query/DLRegisterUser')
        }
        function DLyNotCancelOrderReport() {
            return $http.post('api/report/query/DLNotCancelOrder')
        }
        function DLNotCancelOrderProductDetailReport() {
            return $http.post('api/report/query/DLNotCancelOrderProductDetail')
        }
        function DLOrderComparePayment() {
            return $http.post('api/report/query/DLOrderComparePayment')
        }
        function DLOrderNoInvoice() {
            return $http.post('api/report/query/DLOrderNoInvoice')
        }
        function DLSalesAndReturnOrderReport() {
            return $http.post('api/report/query/DLSalesAndReturnOrderReport')
        }
        function bankStatement(dateTime) {
            var data = {
                dateTime: dateTime
            };
            return $http.post('api/public/orders/bankStatement', dateTime)
        }
    }
})();
