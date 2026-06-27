/*global angular*/
(function () {
    'use strict';

    angular.module('simplAdmin.measure', [])
        .config(['$stateProvider', function ($stateProvider) {
            $stateProvider
                .state('measure', {
                    url: '/measure',
                    templateUrl: '_content/SimplCommerce.Module.measure/admin/measure/measure-list.html',
                    controller: 'MeasureListCtrl as vm'
                })
                .state('measure-cal', {
                    url: '/measure/cal/:id',
                    templateUrl: '_content/SimplCommerce.Module.measure/admin/measure/measure-cal.html',
                    controller: 'MeasureCalCtrl as vm'
                })
                
        }]);
})();
