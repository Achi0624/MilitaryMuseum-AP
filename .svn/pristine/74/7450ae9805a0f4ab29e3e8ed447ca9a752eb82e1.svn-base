/*global angular*/
(function () {
    'use strict';
    angular.module('simplAdmin.physicalChannel', [])
        .config(['$stateProvider', function ($stateProvider) {
            $stateProvider
                .state('physical-channel', {
                    url: '/physical-channel',
                    templateUrl: '_content/SimplCommerce.Module.PhysicalChannel/admin/channel/channel-list.html',
                    controller: 'PhysicalChannelListCtrl as vm'
                })
                .state('physical-channel-edit', {
                    url: '/physical-channel/edit/:id',
                    templateUrl: '_content/SimplCommerce.Module.PhysicalChannel/admin/channel/channel-form.html',
                    controller: 'PhysicalChannelFormCtrl as vm'
                })
                .state('physical-channel-create', {
                    url: '/physical-channel/create',
                    templateUrl: '_content/SimplCommerce.Module.PhysicalChannel/admin/channel/channel-form.html',
                    controller: 'PhysicalChannelFormCtrl as vm'
                })
               ;
        }]);
})();
