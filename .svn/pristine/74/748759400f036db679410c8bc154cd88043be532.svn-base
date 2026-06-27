/*global angular*/
(function () {
    'use strict';

    angular
        .module('simplAdmin.core', [])
        .config(['$stateProvider', function ($stateProvider) {
            $stateProvider
                .state('user-list', {
                    url: '/user-list',
                    templateUrl: "_content/SimplCommerce.Module.Core/admin/user/user-list.html",
                    controller: 'UserListCtrl as vm',
                    data: {
                        pageTitle: '會員查詢'
                    }
                })
                /*.state('user-create', {
                    url: '/user/create',
                    templateUrl: '_content/SimplCommerce.Module.Core/admin/user/user-form.html',
                    controller: 'UserFormCtrl as vm'
                })
                .state('user-edit', {
                    url: '/user/edit/:id',
                    templateUrl: '_content/SimplCommerce.Module.Core/admin/user/user-form.html',
                    controller: 'UserFormCtrl as vm'
                })*/
                .state('user-detail', {
                    url: '/user/detail/:id',
                    templateUrl: '_content/SimplCommerce.Module.Core/admin/user/user-detail.html',
                    controller: 'UserDetailCtrl as vm',
                    data: {
                        pageTitle: '會員明細'
                    }
                })
                .state('widget', {
                    url: '/widget',
                    templateUrl: '_content/SimplCommerce.Module.Core/admin/widget/widget-instance-list.html',
                    controller: 'WidgetInstanceListCtrl as vm'
                })
                //.state('configuration', {
                //    url: '/configuration',
                //    templateUrl: '_content/SimplCommerce.Module.Core/admin/configuration/configuration.html',
                //    controller: 'ConfigurationCtrl as vm'
                //})
                //.state('customergroups', {
                //    url: '/customergroups',
                //    templateUrl: "_content/SimplCommerce.Module.Core/admin/customergroups/customergroup-list.html",
                //    controller: 'CustomerGroupListCtrl as vm'
                //})
                //.state('customergroup-create', {
                //    url: '/customergroups/create',
                //    templateUrl: "_content/SimplCommerce.Module.Core/admin/customergroups/customergroup-form.html",
                //    controller: 'CustomerGroupFormCtrl as vm'
                //})
                //.state('customergroup-edit', {
                //    url: '/customergroups/edit/:id',
                //    templateUrl: '_content/SimplCommerce.Module.Core/admin/customergroups/customergroup-form.html',
                //    controller: 'CustomerGroupFormCtrl as vm'
                //})
                //.state('themes', {
                //    url: '/themes',
                //    templateUrl: '_content/SimplCommerce.Module.Core/admin/themes/theme-list.html',
                //    controller: 'ThemeListCtrl as vm'
                //})
                //.state('online-themes', {
                //    url: '/online-themes',
                //    templateUrl: '_content/SimplCommerce.Module.Core/admin/themes/online-theme-list.html',
                //    controller: 'OnlineThemeListCtrl as vm'
                //})
                //.state('theme-details', {
                //    url: '/theme-details/:name',
                //    templateUrl: '_content/SimplCommerce.Module.Core/admin/themes/theme-details.html',
                //    controller: 'ThemeDetailsCtrl as vm'
                //})
                //.state('countries', {
                //    url: '/countries',
                //    templateUrl: '_content/SimplCommerce.Module.Core/admin/countries/country-list.html',
                //    controller: 'CountryListCtrl as vm'
                //})
                //.state('country-create', {
                //    url: '/countries/create',
                //    templateUrl: '_content/SimplCommerce.Module.Core/admin/countries/country-form.html',
                //    controller: 'CountryFormCtrl as vm'
                //})
                //.state('country-edit', {
                //    url: '/countries/edit/:id',
                //    templateUrl: '_content/SimplCommerce.Module.Core/admin/countries/country-form.html',
                //    controller: 'CountryFormCtrl as vm'
                //})
                //.state('states-provinces', {
                //    url: '/states-provinces',
                //    templateUrl: '_content/SimplCommerce.Module.Core/admin/stateprovince/state-province-list.html',
                //    controller: 'StateProvinceListCtrl as vm'
                //})
                //.state('country-states-provinces', {
                //    url: '/countries/:countryId/states-provinces',
                //    templateUrl: '_content/SimplCommerce.Module.Core/admin/stateprovince/state-province-list.html',
                //    controller: 'StateProvinceListCtrl as vm'
                //})
                //.state('state-province-create', {
                //    url: '/countries/:countryId/state-province/create',
                //    templateUrl: '_content/SimplCommerce.Module.Core/admin/stateprovince/state-province-form.html',
                //    controller: 'StateProvinceFormCtrl as vm'
                //})
                //.state('state-province-edit', {
                //    url: '/countries/:countryId/state-province/edit/:id',
                //    templateUrl: '_content/SimplCommerce.Module.Core/admin/stateprovince/state-province-form.html',
                //    controller: 'StateProvinceFormCtrl as vm'
                //})
                .state('roles', {
                    url: '/roles',
                    templateUrl: '_content/SimplCommerce.Module.Core/admin/role/role-list.html',
                    controller: 'RoleListCtrl as vm'
                })
                .state('roles-privilege', {
                    url: '/roles/privilege/:roleId',
                    templateUrl: '_content/SimplCommerce.Module.Core/admin/role/role-privilege-list.html',
                    controller: 'RolePrivilegeListCtrl as vm'
                })
                .state('ApiLog', {
                    url: '/ApiLog',
                    templateUrl: '_content/SimplCommerce.Module.Core/admin/ApiLog/ApiLog.html',
                    controller: 'ApiLogCtrl as vm'
                })
                .state('SysLog', {
                    url: '/SysLog',
                    templateUrl: '_content/SimplCommerce.Module.Core/admin/sysLog/SysLog.html',
                    controller: 'SysLogCtrl as vm'
                })
                .state('Account', {
                    url: '/AccountList',
                    templateUrl: '_content/SimplCommerce.Module.Core/admin/Account/AccountList.html',
                    controller: 'AccountCtrl as vm'
                })
                .state('ResetPassword', {
                    url: '/ResetPassword',
                    templateUrl: '_content/SimplCommerce.Module.Core/admin/Account/ResetPassword.html',
                    controller: 'ResetPasswordCtrl as vm'
                })
                .state('apiLog-detail', {
                    url: '/ApiLog/detail/:id',
                    templateUrl: '_content/SimplCommerce.Module.Core/admin/ApiLog/apiLog-detail.html',
                    controller: 'ApiLogDetailCtrl as vm',
                })
                .state('test', {
                    url: '/test',
                    templateUrl: '_content/SimplCommerce.Module.Core/admin/test/test.html',
                    controller: 'TestCtrl as vm'
                })
                .state('MessageSendLog', {
                    url: '/MessageSendLog',
                    templateUrl: '_content/SimplCommerce.Module.Core/admin/MessageSendLog/MessageSendLog.html',
                    controller: 'MessageSendLogCtrl as vm'
                })
                .state('MessageSendLogForm', {
                    url: '/MessageSendLog/form',
                    templateUrl: '_content/SimplCommerce.Module.Core/admin/MessageSendLog/MessageSendLogForm.html',
                    controller: 'MessageSendLogFormCtrl as vm'
                })
                .state('Report', {
                    url: '/Report',
                    templateUrl: '_content/SimplCommerce.Module.Core/admin/Report/Report.html',
                    controller: 'ReportCtrl as vm'
                })
                .state('Notice', {
                    url: '/Notice',
                    templateUrl: '_content/SimplCommerce.Module.Core/admin/Notice/Notice.html',
                    controller: 'NoticeCtrl as vm'
                })
                .state('Notice-detail', {
                    url: '/Notice-detail/:id',
                    templateUrl: '_content/SimplCommerce.Module.Core/admin/Notice/Notice-detail.html',
                    controller: 'NoticeDetailCtrl as vm'
                })
                .state('Unprivileged', {
                    url: '/Unprivileged',
                    templateUrl: '_content/SimplCommerce.Module.Core/admin/Account/Unprivileged.html',
                })
                .state('user-productallowed', {
                    url: '/user-productallowed',
                    templateUrl: '_content/SimplCommerce.Module.Core/admin/user/user-productallowed.html',
                    controller: 'UserProductAllowedCtrl as vm'
                })
                .state('user-experience-app', {
                    url: '/user-experience-app',
                    templateUrl: '_content/SimplCommerce.Module.Core/admin/user/user-experience-app.html',
                    controller: 'UserExperienceAPPCtrl as vm'
                })
                .state('user-experience-pcstore', {
                    url: '/user-experience-pcstore',
                    templateUrl: '_content/SimplCommerce.Module.Core/admin/user/user-experience-pcstore.html',
                    controller: 'UserExperiencePCCtrl as vm'
                })
                .state('user-experience-pcstore-report', {
                    url: '/user-experience-pcstore-report',
                    templateUrl: '_content/SimplCommerce.Module.Core/admin/user/user-experience-pcstore-report.html',
                    controller: 'UserExperiencePCReportCtrl as vm'
                })
                .state('user-wishlist', {
                    url: '/user-wishlist',
                    templateUrl: '_content/SimplCommerce.Module.Core/admin/user/user-wishlist.html',
                    controller: 'UserWishListCtrl as vm'
                })
                ;
        }]);
})();
