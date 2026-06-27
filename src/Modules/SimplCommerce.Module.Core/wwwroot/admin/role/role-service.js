/*global angular*/
(function () {
    angular
        .module('simplAdmin.core')
        .factory('roleService', ['$http', roleService]);

    function roleService($http) {
        var service = {
            getRoles: getRoles,
            editRole: editRole,
            getPrivileges: getPrivileges,
            editRolePrivilege: editRolePrivilege,
            getPrivilegeDetail: getPrivilegeDetail,
            queryAllFunction: queryAllFunction,
        };
        return service;

        function getRoles() {
            return $http.get('api/roles');
        }
        function editRole(role) {
            return $http.put('api/roles',role);
        }
        function getPrivileges(id) {
            return $http.post('api/roles/queryPrivilege/'+id);
        }
        function getPrivilegeDetail(id) {
            return $http.post('api/roles/queryPrivilegeDetail/' + id);
        }

        function editRolePrivilege(obj) {
            return $http.put('api/roles/editRolePrivilege', obj );
        }

        function queryAllFunction() {
            return $http.get('api/roles/queryAllFunction');
        }
    }
})();
