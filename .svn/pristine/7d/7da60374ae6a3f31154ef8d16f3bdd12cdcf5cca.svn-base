/*global angular*/
(function () {
    angular
        .module('simplAdmin.core')
        .controller('UserWishListCtrl', ['$scope', 'userService', 'userConverter', 'authService', UserWishListCtrl]);

    function UserWishListCtrl($scope, userService, userConverter, authService) {
        var vm = this;
        vm.userConverter = userConverter;
        vm.memberTypeList = [];
        vm.totalRecords = 0
        vm.totalPages = 1
        vm.currentPage = 1
        vm.itemsPerPage = 10
        vm.isShowExport = false;
        vm.currentParam = {};
        vm.query = function (page) {
            vm.isLoading = true;

            var queryObj = {
                MilitaryNumber: $("#militaryNumber").val().trim(),
                Nickname: $("#nickname").val().trim(),
                MemberType: parseInt($("#memberType").val().trim()),
                IsVip: parseInt($("#isVip").val().trim()),
                StartTime: $("#StartTime").val(),
                EndTime: $("#EndTime").val(),

                CurrentPage: page || 1,
                ItemsPerPage: vm.itemsPerPage
            }
            userService.getUserWishList(queryObj)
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
                    toastr.error('心願商品意見列表查詢，發生錯誤');
                });
        }

        vm.export = function () {
            toastr.success('等待檔案下載');
            userService.exportWishList(vm.currentParam).then(function (response) {
                var blob = new Blob([response.data], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
                var downloadLink = angular.element('<a></a>');
                downloadLink.attr('href', window.URL.createObjectURL(blob));
                downloadLink.attr('download', '心願商品意見列表匯出.xlsx');
                downloadLink[0].click();
            })
            .catch(function (response) {
                toastr.error('心願商品意見列表匯出，發生錯誤');
            });
        }

        vm.pageChanged = function () {
            vm.query(vm.currentPage);
        };

        function init() {

            vm.functionId = 36;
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
