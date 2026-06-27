/*global angular*/
(function () {
    angular
        .module('simplAdmin.core')
        .factory('AccountService', ['$http', AccountService]);

    function AccountService($http) {
        var service = {
            bgAddAccount: bgAddAccount,
            GetAccountList: GetAccountList,
            EditAccount: EditAccount,
            ChangePassword: ChangePassword,
            ResetPassword: ResetPassword,
        };
        return service;

        function bgAddAccount(user) {
            return $http.post('api/users/bg/register', user)
        }

        function GetAccountList(params) {
            return $http.post('api/users/bg/GetAccountList', params)
        }

        function EditAccount(params) {
            return $http.post('api/users/bg/EditAccount', params)
        }

        function ChangePassword(params) {
            return $http.post('api/users/bg/ChangePassword', params)
        }

        function ResetPassword(params) {
            return $http.post('api/users/bg/ResetPassword', params)
        }
    }
})();
