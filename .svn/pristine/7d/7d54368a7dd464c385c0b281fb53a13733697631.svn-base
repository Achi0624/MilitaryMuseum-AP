/*global angular*/
(function () {
    angular
        .module('simplAdmin.faq')
        .factory('faqCategoryService', ['$http', 'Upload', faqCategoryService]);

    function faqCategoryService($http, Upload) {
        var service = {
            getFaqCategory: getFaqCategory,
            createFaqCategory: createFaqCategory,
            editFaqCategory: editFaqCategory,
            deleteFaqCategory: deleteFaqCategory,
            getFaqCategories: getFaqCategories,
            saveSortable: saveSortable
        };
        return service;

        function getFaqCategory(id) {
            return $http.get('api/faq-categories/' + id);
        }

        function getFaqCategories() {
            return $http.get('api/faq-categories');
        }

        function createFaqCategory(faqCategory) {
            return $http.post('api/faq-categories', faqCategory);
        }

        function editFaqCategory(faqCategory) {
            return $http.put('api/faq-categories/' + faqCategory.id, faqCategory);
        }

        function deleteFaqCategory(faqCategory) {
            return $http.delete('api/faq-categories/' + faqCategory.id, null);
        }

        function saveSortable(obj) {
            return $http.put('api/faq-categories/sort', obj);
        }  
    }
})();
