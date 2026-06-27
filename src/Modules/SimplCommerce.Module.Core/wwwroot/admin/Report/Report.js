/*global angular*/
(function () {
    angular
        .module('simplAdmin.core')
        .controller('ReportCtrl', ['ReportService', '$http', 'authService', ReportCtrl]);

    function ReportCtrl(ReportService, $http, authService) {
        var vm = this;

        vm.DLclick = function () {
            console.log('使用onclick ');
            toastr.success('等待檔案下載');
        };

        function init() {
            vm.functionId = 22;
            authService.checkPermission(vm.functionId);
        }
        init();
    }
})();

//vm.getDLPointsError = function () {
        //    ReportService.DLPointsError().then(function (response) {
        //        var file = new File([response], '點數異常報表.xlsx', { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });

        //        if (typeof window.navigator.msSaveBlob !== 'undefined') {
        //            // IE workaround
        //            window.navigator.msSaveBlob(file, file.name);
        //        } else {
        //            // 其他瀏覽器
        //            const url = window.URL.createObjectURL(file);
        //            var link = document.createElement('a');
        //            link.href = url;
        //            link.download = file.name;
        //            document.body.appendChild(link);
        //            link.click();
        //            window.URL.revokeObjectURL(url);
        //            document.body.removeChild(link);
        //        }
        //    });
        //};
