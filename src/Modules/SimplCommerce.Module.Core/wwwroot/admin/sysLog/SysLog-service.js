/*global angular*/
(function () {
    angular
        .module('simplAdmin.core')
        .factory('SysLogService', ['$http', SysLogService]);

    function SysLogService($http) {
        var service = {
            QuerySysLogList: QuerySysLogList,
            GetFunctionList: GetFunctionList

        };
        return service;

        function QuerySysLogList(SysLogList) {
            return $http.post('api/apiLog/query/sysLogList', SysLogList)
        }

        function GetFunctionList() {
            return $http.post('api/apiLog/query/functionList')
        }
        
    }

})();
