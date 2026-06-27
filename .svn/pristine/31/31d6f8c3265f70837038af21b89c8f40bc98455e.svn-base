/*global angular*/
(function () {
    angular
        .module('simplAdmin.core')
        .controller('UserExperienceAPPCtrl', ['$scope', 'userService', 'userConverter', 'authService', UserExperienceAPPCtrl]);

    function UserExperienceAPPCtrl($scope, userService, userConverter, authService) {
        var vm = this;
        vm.userConverter = userConverter;
        vm.memberTypeList = [];
        vm.data = [];
        vm.totalRecords = 0
        vm.totalPages = 1
        vm.currentPage = 1
        vm.itemsPerPage = 10
        vm.isShowExport = false;
        vm.currentParam = {};
        vm.query = function (page) {
            vm.isLoading = true;
            console.log(parseInt($("#isVip").val().trim()));

            var queryObj = {
                MilitaryNumber: $("#militaryNumber").val().trim(),
                Nickname: $("#nickname").val().trim(),
                MemberType: parseInt($("#memberType").val().trim()),
                IsVip: parseInt($("#isVip").val().trim()),
                StartTime: $("#StartTime").val(),
                EndTime: $("#EndTime").val(),
                Score: parseInt($("#score").val().trim()),

                UserExperienceType: "1",
                CurrentPage: page || 1,
                ItemsPerPage: vm.itemsPerPage
            }
            userService.getUserExperienceList(queryObj)
                .then(function (result) {
                    vm.data = result.data.data;
                    vm.totalRecords = result.data.totalRecords;
                    vm.totalPages = result.data.totalPages;
                    vm.currentPage = result.data.currentPage;
                    vm.isLoading = false;
                    vm.isShowExport = false;
                    if (vm.totalRecords > 0) {

                        vm.isShowExport = true;

                        vm.currentParam = queryObj;
                    }
                })
                .catch(function (response) {
                    toastr.error('會員查詢，發生錯誤');
                });
        }

        vm.export = function () {
            toastr.success('等待檔案下載');

            userService.exportUserExperienceList(vm.currentParam).then(function (response) {
                var blob = new Blob([response.data], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
                var downloadLink = angular.element('<a></a>');
                downloadLink.attr('href', window.URL.createObjectURL(blob));
                downloadLink.attr('download', 'APP體驗意見匯出.xlsx');
                downloadLink[0].click();
            })
            .catch(function (response) {
                toastr.error('APP體驗意見匯出，發生錯誤');
            });
        }

        vm.pageChanged = function () {
            vm.query(vm.currentPage);
        };

        function init() {

            vm.functionId = 33;
            authService.checkPermission(vm.functionId);

            vm.memberTypeList = userConverter.resultMemberTypeListData_GLOBAL;
            if (vm.memberTypeList.length === 0) {
                userService.getMemberTypeList()
                    .then(function (result) {
                        vm.memberTypeList = result.data;
                    })
                    .catch(function (response) {
                        toastr.error('取得會員類型資訊，發生錯誤');
                    });
            }

            vm.query();
        }
        init();
    }
})();
