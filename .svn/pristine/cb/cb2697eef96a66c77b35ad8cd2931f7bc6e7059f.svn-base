/*global angular*/
(function () {
    angular
        .module('simplAdmin.catalog')
        .factory('ProductPreOrderService', ['$http', ProductPreOrderService]);

    function ProductPreOrderService($http) {
        var service = {
            uploadFile: uploadFile,
            get: get,
            queryPreOrder: queryPreOrder,
            editPreOrder: editPreOrder,
            sampleFile: sampleFile,
            exportData: exportData
        };
        return service;

        function uploadFile(file) {
            var formData = new FormData();
            formData.append('file', file);

            //return $http.post('/api/Catalog/uploadFile', formData, {transformRequest: angular.identity, headers: { 'Content-Type': undefined }
            //},{ responseType: 'arraybuffer' });
            return $http.post('/api/Catalog/uploadFile', formData, {
                transformRequest: angular.identity,
                headers: { 'Content-Type': undefined },
                responseType: 'arraybuffer'
            });
        }

        function get(preOrderParams) {
            return $http.post('/api/Catalog/getPreOrderProduct', preOrderParams);
        }

        function queryPreOrder(id) {
            return $http.post('api/Catalog/queryPreOrder/' + id);
        }

        function editPreOrder(preOrder) {
            return $http.post('api/Catalog/editPreOrder', preOrder);
        }

        function sampleFile() {
            return $http.post('api/Catalog/sampleFile')
        }
        function exportData(params) {
            return $http.post('api/Catalog/exportPreOrderProduct', params, { responseType: 'arraybuffer' });
        }
    }
})();
