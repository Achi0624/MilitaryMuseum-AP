/*global angular*/
(function () {
    angular
        .module('simplAdmin.core')
        .factory('userConverter', ['userService', userConverter]);

    function userConverter(userService) {
        var converter = {};
        converter.resultMemberTypeListData_GLOBAL = [];
        converter.resultCommissioningSeniorityListData_GLOBAL = [];

        function init() {
            if (converter.resultMemberTypeListData_GLOBAL.length === 0) {
                userService.getMemberTypeList().then(function (result) {
                    converter.resultMemberTypeListData_GLOBAL = result.data;
                });
            }

            if (converter.resultCommissioningSeniorityListData_GLOBAL.length === 0) {
                userService.getCommissioningSeniorityList().then(function (result) {
                    converter.resultCommissioningSeniorityListData_GLOBAL = result.data;
                });
            }
        }

        init();

        converter.userSexToMsg = function (input) {
            if (input == 1) {
                return "男";
            } else if (input == 2) {
                return "女";
            } else {
                return input;
            }
        };

        converter.userMemberTypeToMsg = function (input) {
            var result = converter.resultMemberTypeListData_GLOBAL.find(function (item) {
                return item.key == input;
            });

            return result ? result.value : input
        };

        converter.userCommissioningSeniorityToMsg = function (input) {
            var result = converter.resultCommissioningSeniorityListData_GLOBAL.find(function (item) {
                return item.key == input;
            });

            return result ? result.value : input
        };

        return converter;
    }
})();
