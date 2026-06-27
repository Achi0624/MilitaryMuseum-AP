/*global angular*/
(function () {
    angular
        .module('simplAdmin.caseCategory')
        .factory('caseCategoryService', ['$http', caseCategoryService]);

    function caseCategoryService($http) {
        var service = {
            getCaseCategories: getCaseCategories,
            createCaseCategory: createCaseCategory,
            editCaseCategory: editCaseCategory,
            deleteCaseCategory: deleteCaseCategory,
            queryCaseCategory: queryCaseCategory
        };
        return service;

        function getCaseCategories() {
            return $http.get('api/case-categories');
        }

        function queryCaseCategory(id) {
            return $http.post('api/case-categories/queryCaseCategory/' + id);
        }

        function createCaseCategory(category) {
            debugger;
            return $http.post('api/case-categories', category);
        }

        function editCaseCategory(category) {
            return $http.put('api/case-categories', category);
        }

        function deleteCaseCategory(category) {
            return $http.delete('api/case-categories/' + category.id, null);
        }
    }
})();
