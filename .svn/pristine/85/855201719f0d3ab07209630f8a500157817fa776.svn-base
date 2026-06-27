(function () {
    angular
        .module('simplAdmin.core')
        .factory('MessageSendLogService', ['$http', MessageSendLogService]);

    function MessageSendLogService($http) {
        var service = {
            QueryMessageSendLogList: QueryMessageSendLogList,
            QueryMessageSendBatchList: QueryMessageSendBatchList,
            QueryMessageSendBatch: QueryMessageSendBatch,
            CreateMessageSendBatch: CreateMessageSendBatch,
            EditMessageSendBatch, EditMessageSendBatch
        };
        return service;

        function QueryMessageSendLogList(MessageSendLogListParams) {
            return $http.post('api/messageSendLog/query/messageSendLogList', MessageSendLogListParams)
        }

        function QueryMessageSendBatchList(MessageSendBatchListParams) {
            return $http.post('api/messageSendLog/query/messageBatchList', MessageSendBatchListParams)
        }

        function QueryMessageSendBatch(id) {
            return $http.get('api/messageSendLog/query/messageBatch/' + id)
        }

        function CreateMessageSendBatch(MessageSendLogParams) {
            return $http.post('api/messageSendLog/query/CreateMessageSendBatch', MessageSendLogParams)
        }

        function EditMessageSendBatch(MessageSendLogParams) {
            return $http.post('api/messageSendLog/query/EditMessageSendBatch', MessageSendLogParams)
        }
    }
})();
