/*global angular*/
(function () {
    angular
        .module('simplAdmin.catalog')
        .factory('ECstockService', ['$http', ECstockService]);

    function ECstockService($http) {
        var service = {
            QueryECSaleableQuantityList: QueryECSaleableQuantityList,
            QueryECSaleableQuantityMovmentList: QueryECSaleableQuantityMovmentList,
            QueryECSaleableQuantityDailyCloseList: QueryECSaleableQuantityDailyCloseList,
            QueryPCSaleableQuantityList: QueryPCSaleableQuantityList,
            exportData: exportData,
            exportEcQuantityData: exportEcQuantityData
        };
        return service;
        function QueryECSaleableQuantityList(ecStock) {
            return $http.post('api/saleableQuantity/query/eCQuantityList/', ecStock );
        }
        function QueryECSaleableQuantityMovmentList(param) {
            return $http.post('api/saleableQuantity/query/eCQuantityMovmentList/', param);
        }
        function QueryECSaleableQuantityDailyCloseList(param) {
            return $http.post('api/saleableQuantity/query/eCQuantityDailyCloseList/', param);
        }
        function QueryPCSaleableQuantityList(param) {
            return $http.post('api/saleableQuantity/query/pCQuantityList/', param);
        }
        function exportData(param) {
            return $http.post('api/saleableQuantity/query/exportECSaleableQuantityMovment/', param, { responseType: 'arraybuffer' });
        }
        function exportEcQuantityData(params) {
            return $http.post('api/saleableQuantity/export/ecQuantity', params, { responseType: 'arraybuffer' });
        }
    }
})();
