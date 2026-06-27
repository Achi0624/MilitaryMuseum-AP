/*global angular*/
(function () {
    angular
        .module('simplAdmin.core')
        .factory('testService', ['$http', testService]);

    function testService($http) {
        var service = {
            changecode: changecode,
            updatemeasure: updatemeasure,
            sendNotice: sendNotice,
            testInvoice: testInvoice,
            updatesss: updatesss
        };
        return service;

        function changecode(no,code) {
            return $http.get('api/test/logistics/' + no +'/'+code);
        }
        function updatemeasure(no, type) {
            return $http.get('api/test/measure/' + no + '/' + type);
        }
        function sendNotice(no, type) {
            return $http.get('api/test/backendEmailSmsNotice/' + no + '/' + type);
        }
        function testInvoice(queryObj) {
            return $http.post('api/test/order/invoice', queryObj);
        }
        function updatesss(queryObj) {
            return $http.post('api/test/system/sss', queryObj);
        }
    }
})();
