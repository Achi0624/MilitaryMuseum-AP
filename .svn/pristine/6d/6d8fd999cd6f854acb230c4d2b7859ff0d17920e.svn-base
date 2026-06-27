/*global angular*/
(function () {
    angular
        .module('simplAdmin.casePredefinedMessage')
        .factory('casePredefinedMessageService', ['$http', casePredefinedMessageService]);

    function casePredefinedMessageService($http) {
        var service = {
            getCasePredefinedMessagies: getCasePredefinedMessagies,
            createCasePredefinedMessage: createCasePredefinedMessage,
            editCasePredefinedMessage: editCasePredefinedMessage,
            deleteCasePredefinedMessage: deleteCasePredefinedMessage,
            queryPredefinedMessage: queryPredefinedMessage
        };
        return service;

        function getCasePredefinedMessagies(categoryId) {
            return $http.get('api/case-predefinedMessagies/' + categoryId);
        }

        function queryPredefinedMessage(id) {
            return $http.post('api/case-predefinedMessagies/queryPredefinedMessage/' + id);
        }

        function createCasePredefinedMessage(message) {
            return $http.post('api/case-predefinedMessagies', message);
        }

        function editCasePredefinedMessage(message) {
            return $http.put('api/case-predefinedMessagies', message);
        }

        function deleteCasePredefinedMessage(message) {
            return $http.delete('api/case-predefinedMessagies/' + message.id, null);
        }
    }
})();
