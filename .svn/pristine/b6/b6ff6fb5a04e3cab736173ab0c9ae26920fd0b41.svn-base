/*global angular*/
(function () {
    angular
        .module('simplAdmin.core')
        .controller('ApiLogDetailCtrl', ['$stateParams', '$state', 'ApiLogService', 'authService', ApiLogDetailCtrl]);
    function ApiLogDetailCtrl($stateParams, $state, ApiLogService, authService) {
        var vm = this;


        vm.apiLogDetail = {}
        
        vm.apiLogId = $stateParams.id;
        vm.query = function () {
            vm.isLoading = true;
            var apiLogListParams = {
                ApiId : $stateParams.id
            }
            ApiLogService.queryApiLogDetail(apiLogListParams).then(function (result) {
                console.log(result.data);
                if (result.data.success) {
                    vm.apiLogDetail = result.data.apiLogDetail;
                }
                
            })
            .catch(function (response) {
                toastr.error('取得apiLog詳細資訊，發生錯誤');
            });
        }

        async function init() {
            vm.functionId = 15;
            await authService.checkPermission(vm.functionId).then(function (hasPermission) {
                vm.isPrivileged = hasPermission;
                if (vm.isPrivileged) {
                    vm.query();
                }
            });
        }
        init();

    }
})();
