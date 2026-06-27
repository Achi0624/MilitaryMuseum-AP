/*global angular*/
(function () {
    'use strict';

    angular.module('simplAdmin.faq', [])
        .config(['$stateProvider', function ($stateProvider) {
            $stateProvider
                .state('faq-categories', {
                    url: '/faq-categories',
                    templateUrl: '_content/SimplCommerce.Module.faq/admin/faq-categories/faq-category-list.html',
                    controller: 'FaqCategoryListCtrl as vm'
                })
                //.state('faq-categories-sort', {
                //    url: '/faq-categories/sort',
                //    templateUrl: '_content/SimplCommerce.Module.faq/admin/faq-categories/faq-category-list.html',
                //    controller: 'FaqCategoryListCtrl as vm'
                //})
                .state('faq-categories-create', {
                    url: '/faq-categories/create',
                    templateUrl: '_content/SimplCommerce.Module.faq/admin/faq-categories/faq-category-form.html',
                    controller: 'FaqCategoryFormCtrl as vm'
                })
                .state('faq-categories-edit', {
                    url: '/faq-categories/edit/:id',
                    templateUrl: '_content/SimplCommerce.Module.faq/admin/faq-categories/faq-category-form.html',
                    controller: 'FaqCategoryFormCtrl as vm'
                })
                .state('faq-items', {
                    url: '/faq-items',
                    templateUrl: '_content/SimplCommerce.Module.faq/admin/faq-items/faq-item-list.html',
                    controller: 'FaqItemListCtrl as vm'
                })
                .state('faq-items-create', {
                    url: '/faq-items/create',
                    templateUrl: '_content/SimplCommerce.Module.faq/admin/faq-items/faq-item-form.html',
                    controller: 'FaqItemFormCtrl as vm'
                })
                .state('faq-items-edit', {
                    url: '/faq-items/edit/:id',
                    templateUrl: '_content/SimplCommerce.Module.faq/admin/faq-items/faq-item-form.html',
                    controller: 'FaqItemFormCtrl as vm'
                })
                //.state('faq-items-sort', {
                //    url: '/faq-items/sort',
                //    templateUrl: '_content/SimplCommerce.Module.faq/admin/faq-items/faq-item-list.html',
                //    controller: 'FaqItemListCtrl as vm'
                //});
        }]);
})();
