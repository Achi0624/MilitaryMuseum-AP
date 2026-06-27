/*global angular*/
(function () {
    angular
        .module('simplAdmin.case')
        .factory('caseListService', ['$http', caseListService]);

    function caseListService($http) {
        var service = {
            getCaseList: getCaseList,
            createCaseItem: createCaseItem,
            editCaseItem: editCaseItem,
            deleteCaseItem: deleteCaseItem,
            queryCaseItem: queryCaseItem,
            getCaseReplyList: getCaseReplyList,
            sendCaseReply: sendCaseReply,
            getCaseCategories: getCaseCategories,
            getCaseCategoriesById: getCaseCategoriesById,
            getPreMessages: getPreMessages,
            closeCase: closeCase,
            queryList: queryList,
            exportData: exportData
        };
        return service;

        function getCaseList() {
            return $http.get('api/case-list');
        }

        function queryCaseItem(id) {
            return $http.post('api/case-list/queryCaseItem/' + id);
        }

        function createCaseItem(caseItem) {
            return $http.post('api/case-list', caseItem);
        }

        function editCaseItem(caseItem) {
            return $http.put('api/case-list', caseItem);
        }

        function deleteCaseItem(caseItem) {
            return $http.delete('api/case-list/' + caseItem.id, null);
        }

        function getCaseReplyList(id) {
            return $http.post('api/case-list/getCaseReplyList/' + id)
        }

        function sendCaseReply(id, ReplyModel) {
            return $http.post('api/case-list/sendCaseReply/' + id, ReplyModel, {
                headers: {
                    'Content-Type': undefined
                }
            })
        }

        function getCaseCategories() {
            return $http.get('api/case-categories');
        }

        function getCaseCategoriesById(categoryId) {
            return $http.post('api/case-categories/queryCaseCategory/' + categoryId);
        }

        function getPreMessages(categoryId) {
            return $http.get('api/case-predefinedMessagies/' + categoryId);
        }
        function closeCase(caseitem) {
            return $http.post('api/case-list/closeCase/', caseitem);
        }
        function queryList(caselist) {
            return $http.post('api/case-list/queryList/', caselist);
        }

        function exportData(caselist) {
            return $http.post('api/case-list/exportCases', caselist, { responseType: 'arraybuffer' });
        }
    }
})();
