/*global angular*/
(function () {
    angular
        .module('simplAdmin.core')
        .controller('UserExperiencePCReportCtrl', ['$scope', 'userService', 'userConverter', 'authService', 'physicalChannelService', UserExperiencePCReportCtrl]);

    function UserExperiencePCReportCtrl($scope, userService, userConverter, authService, physicalChannelService) {
        var vm = this;
        vm.userConverter = userConverter;
        vm.memberTypeList = [];
        vm.cityList = [];
        vm.users = [];
        vm.totalRecords = 0
        vm.totalPages = 1
        vm.currentPage = 1
        vm.itemsPerPage = 10
        vm.isShowExport = false;
        vm.currentParam = {};
        vm.query = function (page) {
            vm.isLoading = true;

            var queryObj = {
                CityId: parseInt($("#city").val()),
                PC_Name: $("#pc_Name").val().trim(),
                ScoreOptions: parseInt($("#ScoreOptions").val()),

                CurrentPage: page || 1,
                ItemsPerPage: vm.itemsPerPage
            }
            userService.getUserExperiencePCReportList(queryObj)
                .then(function (result) {
                    console.log(result.data.data)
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
                    toastr.error('門市體驗滿意度查詢，發生錯誤');
                });
        }

        vm.export = function () {
            toastr.success('等待檔案下載');

            userService.exportUserExperiencePcReportList(vm.currentParam).then(function (response) {
                var blob = new Blob([response.data], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
                var downloadLink = angular.element('<a></a>');
                downloadLink.attr('href', window.URL.createObjectURL(blob));
                downloadLink.attr('download', '門市體驗統計匯出.xlsx');
                downloadLink[0].click();
            })
            .catch(function (response) {
                toastr.error('門市體驗統計匯出，發生錯誤');
            });
        }

        vm.pageChanged = function () {
            vm.query(vm.currentPage);
        };

        function init() {

            vm.functionId = 35;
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

            if (vm.cityList.length === 0) {
                physicalChannelService.getCityList()
                    .then(function (result) {
                        vm.cityList = result.data;
                    })
                    .catch(function (response) {
                        toastr.error('取得縣市列表資訊，發生錯誤');
                    });
            }

            vm.query();
        }

        vm.cityIdToName = function (cityId) {
            var result = vm.cityList.find(function (item) {
                return item.id == cityId;
            });

            return result ? result.name : cityId
        }
        
        init();
    }
})();
