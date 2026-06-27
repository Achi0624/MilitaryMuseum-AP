(function () {
    angular
        .module('simplAdmin.measure')
        .factory('measureService', ['$http', measureService]);

    function measureService($http) {
        var service = {
            getMeasures: getMeasures,
            getMeasure: getMeasure,
            query: query,
            deleteMeasure: deleteMeasure,
            queryRs: queryRs,
            editMeasure: editMeasure,
            saveMeasure: saveMeasure,
            batchDeleteMeasure: batchDeleteMeasure 
        };
        return service;

        function getMeasures() {
            return $http.get('api/measure');
        }
        function getMeasure(id) {
            return $http.get('api/measure/cal/' + id);
        }
        function query(queryObj) {
            return $http.post('api/measure/query', queryObj);
        }
        function deleteMeasure(id) {
            return $http.delete('api/measure/' + id, null);
        }
        function queryRs(id) {
            return $http.get('api/measure/cal/detail/' + id);
        }
        function editMeasure(item) {
            return $http.put('api/measure/' + item.id, item);
        }
        function saveMeasure(item) {
            return $http.post('api/measure/', item);
        }
        function batchDeleteMeasure(item) {
            return $http.post('api/measure/batchDelete', item);
        }
    }
})();
