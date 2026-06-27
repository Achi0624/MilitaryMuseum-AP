/*global angular*/
(function () {
    'use strict';

    angular.module('simplAdmin.case', [])
        .config(['$stateProvider', function ($stateProvider) {
            $stateProvider
                //.state('case-predefinedMessagies', {
                //    url: '/case-predefinedMessagies/:categoryId',
                //    templateUrl: '_content/SimplCommerce.Module.Case/admin/case-predefined-message/case-predefinedMessage-list.html',
                //    controller: 'CasePredefinedMessageListCtrl as vm'
                //})
                .state('case-categories', {
                    url: '/case-categories',
                    templateUrl: '_content/SimplCommerce.Module.Case/admin/case-category/case-category-list.html',
                    controller: 'CaseCategoryListCtrl as vm'
                })
                .state('case-list', {
                    url: '/case-list/:customerId',
                    templateUrl: '_content/SimplCommerce.Module.Case/admin/case-list/case-list-list.html',
                    controller: 'CaseListCtrl as vm'
                })
                .state('case-detail', {
                    url: '/case-detail/:caseId',
                    templateUrl: '_content/SimplCommerce.Module.Case/admin/case-list/case-detail.html',
                    controller: 'CaseDetailCtrl as vm'
                })
        }]);
})();
