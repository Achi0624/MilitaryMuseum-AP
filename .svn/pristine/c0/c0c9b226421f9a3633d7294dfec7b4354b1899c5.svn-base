/*global angular*/
(function () {
    angular
        .module('simplAdmin.core')
        .factory('ApiLogService', ['$http', ApiLogService]);

    function ApiLogService($http) {
        var service = {
            QueryApiLogList: QueryApiLogList,
            queryApiLogDetail: queryApiLogDetail
            
        };
        return service;

        

        function QueryApiLogList(ApiLogList) {
            return $http.post('api/apiLog/query/apiLogList', ApiLogList)
        }  
        function queryApiLogDetail(apiLogId) {
            return $http.post('api/apiLog/query/apiLogId', apiLogId)
        }  
    }
})();
