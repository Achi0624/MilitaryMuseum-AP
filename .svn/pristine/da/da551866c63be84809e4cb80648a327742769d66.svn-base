/*global angular*/
(function () {
    angular
        .module('simplAdmin.faq')
        .factory('faqItemService', ['$http', 'Upload', faqItemService]);

    function faqItemService($http, Upload) {
        var service = {
            getFaqItem: getFaqItem,
            createFaqItem: createFaqItem,
            editFaqItem: editFaqItem,
            deleteFaqItem: deleteFaqItem,
            getFaqItems: getFaqItems,
            saveSortable: saveSortable
        };
        return service;

        function getFaqItem(id) {
            return $http.get('api/faq-items/' + id);
        }

        function getFaqItems(params) {
            return $http.post('api/faq-items/grid', params);
        }

        function createFaqItem(faqItem) {
            return Upload.upload({
                url: 'api/faq-items',
                data: faqItem
            });
        }

        function editFaqItem(faqItem) {
            return Upload.upload({
                url: 'api/faq-items/' + faqItem.id,
                method: 'PUT',
                data: faqItem
            });
        }  
        function deleteFaqItem(faqItem) {
            return $http.delete('api/faq-items/' + faqItem.id, null);
        }
        function saveSortable(obj) {
            return $http.put('api/faq-items/sort', obj);
        }  
    }
})();
