/*global angular*/
(function () {
    angular
        .module('simplAdmin.catalog')
        .factory('productScoreService', ['$http', 'Upload', productScoreService]);

    function productScoreService($http, Upload) {
        var service = {
            exportReportList: exportReportList,
            queryReportList: queryReportList,
            querytList: querytList,
            exportList: exportList,


        };
        return service;

        function queryReportList(params) {
            return $http.post('api/catalog/product/score/queryreport', params);
        }
        
        function exportReportList(params) {
            return $http.post('api/catalog/product/score/exportReport', params, { responseType: 'arraybuffer' });
        }

        function querytList(params) {
            return $http.post('api/catalog/product/score/query', params);
        }

        function exportList(params) {
            return $http.post('api/catalog/product/score/export', params, { responseType: 'arraybuffer' });
        }
    }
})();
