/*global angular*/
(function () {
    'use strict';

    angular
        .module('simplAdmin.orders', [])
        .config(['$stateProvider',
            function ($stateProvider) {
                $stateProvider
                    .state('order-list', {
                        url: '/order-list/:militaryNumber',
                        templateUrl: '_content/SimplCommerce.Module.Orders/admin/order/order-list.html',
                        controller: 'OrderListCtrl as vm'
                    })
                    .state('order-detail', {
                        url: '/order/detail/:orderNo',
                        templateUrl: '_content/SimplCommerce.Module.Orders/admin/order/order-detail.html',
                        controller: 'OrderDetailCtrl as vm'
                    })
                    //.state('order-return', {
                    //    url: '/order-return',
                    //    templateUrl: '_content/SimplCommerce.Module.Orders/admin/order/order-return.html',
                    //    controller: 'OrderReturnCtrl as vm'
                    //})
                ;
            }
        ]);
})();
