(function () {
    angular
        .module('simplAdmin.core')
        .controller('NoticeCtrl', ['$stateParams', 'NoticeService', 'authService', NoticeCtrl]);

    function NoticeCtrl($stateParams, NoticeService, authService) {
        var vm = this;
        vm.getNotice = [];
        vm.get = function () {

            NoticeService.GetNotices().then(function (result) {
                vm.getNotice = result.data;

            })
        }

        async function init() {
            vm.functionId = 14;
            await authService.checkPermission(vm.functionId).then(function (hasPermission) {
                vm.isPrivileged = hasPermission;
                if (vm.isPrivileged) {
                    vm.get();
                }
            });
        }
        init();
    }
})();
