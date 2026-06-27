/*global angular*/
(function () {
    angular
        .module('simplAdmin.core')
        .controller('UserListCtrl', ['$scope', 'userService', 'userConverter', 'authService', UserListCtrl]);

    function UserListCtrl($scope, userService, userConverter, authService) {
        var vm = this;
        vm.tableStateRef = {};
        vm.userConverter = userConverter;
        vm.memberTypeList = [];
        vm.accountTypeList = [];
        vm.commissioningSeniorityList = [];
        vm.users = [];
        vm.totalRecords = 0
        vm.totalPages = 1
        vm.currentPage = 1
        vm.itemsPerPage = 10
        vm.isShowExport = false;
        vm.isShowPsersonDetail = false;
        vm.isShowSpecialAdjustment = false;
        vm.currentParam = {};
        vm.selectedYear = 0;
        vm.years = [];
        vm.query = function (page) {
            vm.isLoading = true;
            console.log(parseInt($("#isVip").val().trim()));

            var queryObj = {
                PersonalCode: $("#personalCode").val().trim(),
                PhoneNumber: $("#phoneNumber").val().trim(),
                IdNumber: $("#idNumber").val().trim(),
                Username: $("#username").val().trim(),
                Email: $("#email").val().trim(),
                Identity: parseInt($("#identity").val().trim()),
                Identity2: parseInt($("#identity2").val().trim()),
                CommissioningSeniority: parseInt($("#commissioningSeniority").val().trim()),
                IsRegistration: parseInt($("#isRegistration").val().trim()),
                IsInstructor: parseInt($("#isInstructor").val().trim()),
                IsVip: parseInt($("#isVip").val().trim()),
                Sex: parseInt($("#sex").val().trim()),

                CurrentPage: page || 1,
                ItemsPerPage: vm.itemsPerPage
            }
            userService.query(queryObj)
                .then(function (result) {
                                       
                    vm.users = result.data.list;
                    vm.totalRecords = result.data.totalRecords;
                    vm.totalPages = result.data.totalPages;
                    vm.currentPage = result.data.currentPage;
                    vm.isLoading = false;
                    vm.currentParam = queryObj;
                    vm.isShowExport = false;
                    if (vm.totalRecords > 0) {
                        vm.isShowExport = true;
                    }
                })
                .catch(function (response) {
                    toastr.error('會員查詢，發生錯誤');
                });
        }

        vm.export = function () {
            toastr.success('等待檔案下載');

            userService.exportData(vm.currentParam).then(function (response) {
                var blob = new Blob([response.data], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
                var downloadLink = angular.element('<a></a>');
                downloadLink.attr('href', window.URL.createObjectURL(blob));
                downloadLink.attr('download', '後臺會員資料匯出.xlsx');
                downloadLink[0].click();
            })
            .catch(function (response) {
                toastr.error('會員資料匯出，發生錯誤');
            });
        }

        vm.ShowRemarks = function (userInfo) {
            vm.currentUserInfo = userInfo;
            $("#remarksModal").modal('show');
        };

        vm.pageChanged = function () {
            vm.query(vm.currentPage);
        };
        vm.getYearRange = function () {
            const currentYear = new Date().getFullYear();
            vm.selectedYear = currentYear;
            const startYear = 2024;
            for (let year = startYear; year <= currentYear; year++) {
                vm.years.push(year); 
            }
        };


        function init() {
            vm.functionId = 1;
            authService.checkPermission(vm.functionId);

            vm.memberTypeList = userConverter.resultMemberTypeListData_GLOBAL;
            vm.queryUserPrivilegeDetail();
            if (vm.memberTypeList.length === 0) {
                userService.getMemberTypeList()
                    .then(function (result) {
                        vm.memberTypeList = result.data;
                    })
                    .catch(function (response) {
                        toastr.error('取得會員類型資訊，發生錯誤');
                    });
            }

            if (vm.accountTypeList.length === 0) {
                userService.getAccountTypeList()
                    .then(function (result) {
                        vm.accountTypeList = result.data;
                    })
                    .catch(function (response) {
                        toastr.error('取得帳號類型資訊，發生錯誤');
                    });
            }

            if (vm.commissioningSeniorityList.length === 0) {
                userService.getCommissioningSeniorityList()
                    .then(function (result) {
                        vm.commissioningSeniorityList = result.data;
                    })
                    .catch(function (response) {
                        toastr.error('取得任官年資資訊，發生錯誤');
                    });
            }
            vm.getYearRange();
        }
        vm.queryUserPrivilegeDetail = function () {
            userService.queryUserPrivilegeDetail()
                .then(function (result) {
                    if (result.data.success) {
                        vm.isShowPsersonDetail = result.data.data.some(function (item) {
                            return item.functionDetailId === 1;
                        });
                        vm.isShowSpecialAdjustment = result.data.data.some(function (item) {
                            return item.functionDetailId === 9;
                        });
                    } else {
                        alert(result.data.message);
                    }
                })
                .catch(function (response) {
                    toastr.error('後台;取得使用者權限明細，發生錯誤');
                });
        }
        
        init();

        vm.ShowImportDialog = function () {
            $("#importModal").modal('show');
        }
        vm.ShowExportReportDialog = function () {
            $("#exportReportModal").modal('show');
        }
        vm.SelectImportType = function (selectedImportType) {
            if (selectedImportType == "ADD") {
                $("#importDesc").html("將依據匯入檔案內官士兵個人資料，新增人員相關資料");
                $("#addExample").removeAttr('hidden');
                $("#addDirections").removeAttr('hidden');
                $("#editExample").attr('hidden', 'hidden');
                $("#retireExample").attr('hidden', 'hidden');
                $("#vipExample").attr('hidden', 'hidden');
                $("#sepecialExample").attr('hidden', 'hidden');
                $("#editDirections").attr('hidden', 'hidden');
                $("#changeExample").attr('hidden', 'hidden');
            } else if (selectedImportType == "EDIT") {
                $("#importDesc").html("將依據匯入檔案內官士兵個人代碼，更新相關日期資料，並執行收回、補發、暫停或歸還點數");
                $("#addExample").attr('hidden', 'hidden');
                $("#editExample").removeAttr('hidden');
                $("#retireExample").attr('hidden', 'hidden');
                $("#vipExample").attr('hidden', 'hidden');
                $("#sepecialExample").attr('hidden', 'hidden');
                $("#addDirections").attr('hidden', 'hidden');
                $("#editDirections").removeAttr('hidden');
                $("#changeExample").attr('hidden', 'hidden');
            //} else if (selectedImportType == "RETIRE") {
            //    $("#importDesc").html("將依據匯入檔案內官士兵個人代碼，更新退伍日期資料，並依據退伍日期進行判斷是否需要執行退伍凍結");                
            //    //$("#importDesc").html("將依據匯入檔案內官士兵個人代碼，更新退伍日期資料，並依據退伍日期進行判斷是否需要執行退伍凍結。<br>注意：教育部教官取消退伍，退伍日期欄位");
            //    $("#addExample").attr('hidden', 'hidden');
            //    $("#editExample").attr('hidden', 'hidden');
            //    $("#retireExample").removeAttr('hidden');
            //    $("#vipExample").attr('hidden', 'hidden');
            //    $("#sepecialExample").attr('hidden', 'hidden');
            //    $("#addDirections").attr('hidden', 'hidden');
            //    $("#editDirections").attr('hidden', 'hidden');
            } else if (selectedImportType == "VIP") {
                $("#importDesc").html("將依據匯入檔案內官士兵個人代碼，更新會員是否為VIP狀態");
                $("#addExample").attr('hidden', 'hidden');
                $("#editExample").attr('hidden', 'hidden');
                $("#retireExample").attr('hidden', 'hidden');
                $("#vipExample").removeAttr('hidden');
                $("#sepecialExample").attr('hidden', 'hidden');
                $("#addDirections").attr('hidden', 'hidden');
                $("#editDirections").attr('hidden', 'hidden');
                $("#changeExample").attr('hidden', 'hidden');
            } else if (selectedImportType == "SPECIAL") {
                $("#importDesc").html("將依據匯入檔案內官士兵個人代碼做專案異動，異動點數不列入任官期滿補發/補扣點數");
                $("#addExample").attr('hidden', 'hidden');
                $("#editExample").attr('hidden', 'hidden');
                $("#retireExample").attr('hidden', 'hidden');
                $("#vipExample").attr('hidden', 'hidden');
                $("#sepecialExample").removeAttr('hidden');
                $("#addDirections").attr('hidden', 'hidden');
                $("#editDirections").attr('hidden', 'hidden');
                $("#changeExample").attr('hidden', 'hidden');
            } else if (selectedImportType == "CHANGE") {
                $("#importDesc").html("將依據匯入檔案內官士兵個人代碼做軍校生轉現役軍人，軍校生的會員身分別會「立刻」轉為現役軍人，且核配點數沿用到年底");
                $("#addExample").attr('hidden', 'hidden');
                $("#editExample").attr('hidden', 'hidden');
                $("#retireExample").attr('hidden', 'hidden');
                $("#vipExample").attr('hidden', 'hidden');
                $("#sepecialExample").attr('hidden', 'hidden');
                $("#addDirections").attr('hidden', 'hidden');
                $("#editDirections").attr('hidden', 'hidden');
                $("#changeExample").removeAttr('hidden');
            } else {
                $("#importDesc").html("請選擇匯入檔案類型");
                $("#addExample").attr('hidden', 'hidden');
                $("#editExample").attr('hidden', 'hidden');
                $("#retireExample").attr('hidden', 'hidden');
                $("#vipExample").attr('hidden', 'hidden');
                $("#sepecialExample").attr('hidden', 'hidden');
                $("#addDirections").attr('hidden', 'hidden');
                $("#editDirections").attr('hidden', 'hidden');
                $("#changeExample").attr('hidden', 'hidden');
            }
        }

        vm.DownlaodAddExample = function () {
            console.log("DownlaodAddExample");
        }

        vm.DownlaodEditExample = function () {
            console.log("DownlaodEditExample");
        }

        vm.DownlaoRetireExample = function () {
            console.log("DownlaoRetireExample");
        }

        vm.DownlaoVIPExample = function () {
            console.log("DownlaoVIPExample");
        }
        vm.DownlaoSpecialExample = function () {
            console.log("DownlaoSpecialExample");
        }


        vm.ExportWeekendRepost = function () {
            console.log("ExportWeekendRepost");
            $("#exportWeekendReport").submit();
        }
        vm.ExportWeekendReport = function () {
            toastr.success('等待檔案下載');

            var queryObj = {
                Year : vm.selectedYear
            }

            userService.exportWeekendReport(queryObj).then(function (response) {
                $("#exportReportModal").modal('hide');
                const currentYear = new Date().getFullYear();
                vm.selectedYear = currentYear;
                var blob = new Blob([response.data], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
                var downloadLink = angular.element('<a></a>');
                downloadLink.attr('href', window.URL.createObjectURL(blob));
                downloadLink.attr('download', '匯出週報.xlsx');
                downloadLink[0].click();
            })
            .catch(function (response) {
                toastr.error('匯出週報，發生錯誤');
            });
        }
        vm.UploadFile = function () {
            var importType = $("#importType").val().trim();
            if (importType == null || importType == "") {
                toastr.error("請選擇匯入檔案類型");
                return;
            }

            var fileInput = $("#importFile")[0]
            var file = fileInput.files[0];
            if (file == null) {
                toastr.error("請選擇匯入的檔案");
                return;
            }

            if (importType == "ADD") {
                userService.uploadAddFile(file).then(function (response) {
                    if (response.headers('Content-Type') === 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet') {
                        toastr.success("上傳成功");
                        var blob = new Blob([response.data], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
                        var downloadLink = angular.element('<a></a>');

                        var date = new Date();
                        var rocYear = date.getFullYear() - 1911;
                        var rocDate = rocYear + (date.getMonth() + 1).toString().padStart(2, '0') + date.getDate().toString().padStart(2, '0') + '_' + date.getHours().toString().padStart(2, '0') + date.getMinutes().toString().padStart(2, '0') + date.getSeconds().toString().padStart(2, '0');
                        var fileName = "匯入名單上傳結果_" + rocDate + ".xlsx"
                        downloadLink.attr('href', window.URL.createObjectURL(blob));
                        downloadLink.attr('download', fileName);
                        downloadLink[0].click();
                    }
                    else {
                        var enc = new TextDecoder("utf-8");
                        var resultJson = JSON.parse(enc.decode(new Uint8Array(response.data)));
                        toastr.error(resultJson.error);
                    }
                    $("#importType").val('');
                    $("#importFile").val('');
                    $("#importModal").modal('hide');
                    vm.SelectImportType('');
                }).catch(function (error) {
                    toastr.error(error.data.message);
                });
            } else if (importType == "EDIT") {
                userService.uploadEditFile(file).then(function (response) {
                    if (response.headers('Content-Type') === 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet') {
                        toastr.success("上傳成功");
                        var blob = new Blob([response.data], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
                        var downloadLink = angular.element('<a></a>');

                        var date = new Date();
                        var rocYear = date.getFullYear() - 1911;
                        var rocDate = rocYear + (date.getMonth() + 1).toString().padStart(2, '0') + date.getDate().toString().padStart(2, '0') + '_' + date.getHours().toString().padStart(2, '0') + date.getMinutes().toString().padStart(2, '0') + date.getSeconds().toString().padStart(2, '0');
                        var fileName = "匯入異動名單上傳結果_" + rocDate + ".xlsx"
                        downloadLink.attr('href', window.URL.createObjectURL(blob));
                        downloadLink.attr('download', fileName);
                        downloadLink[0].click();
                    }
                    else {
                        var enc = new TextDecoder("utf-8");
                        var resultJson = JSON.parse(enc.decode(new Uint8Array(response.data)));
                        toastr.error(resultJson.error);
                    }
                    $("#importType").val('');
                    $("#importFile").val('');
                    $("#importModal").modal('hide');
                    vm.SelectImportType('');
                }).catch(function (error) {
                    toastr.error(error.data.message);
                });
            } else if (importType == "CHANGE") {
                userService.uploadChangeFile(file).then(function (response) {
                    if (response.headers('Content-Type') === 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet') {
                        toastr.success("上傳成功");
                        var blob = new Blob([response.data], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
                        var downloadLink = angular.element('<a></a>');

                        var date = new Date();
                        var rocYear = date.getFullYear() - 1911;
                        var rocDate = rocYear + (date.getMonth() + 1).toString().padStart(2, '0') + date.getDate().toString().padStart(2, '0') + '_' + date.getHours().toString().padStart(2, '0') + date.getMinutes().toString().padStart(2, '0') + date.getSeconds().toString().padStart(2, '0');
                        var fileName = "匯入軍校生轉現役軍人上傳結果_" + rocDate + ".xlsx"
                        downloadLink.attr('href', window.URL.createObjectURL(blob));
                        downloadLink.attr('download', fileName);
                        downloadLink[0].click();
                    }
                    else {
                        var enc = new TextDecoder("utf-8");
                        var resultJson = JSON.parse(enc.decode(new Uint8Array(response.data)));
                        toastr.error(resultJson.error);
                    }
                    $("#importType").val('');
                    $("#importFile").val('');
                    $("#importModal").modal('hide');
                    vm.SelectImportType('');
                }).catch(function (error) {
                    toastr.error(error.data.message);
                });
            } else if (importType == "VIP") {
                userService.uploadVIPFile(file).then(function (response) {
                    if (response.headers('Content-Type') === 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet') {
                        toastr.success("上傳成功");
                        var blob = new Blob([response.data], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
                        var downloadLink = angular.element('<a></a>');

                        var date = new Date();
                        var rocYear = date.getFullYear() - 1911;
                        var rocDate = rocYear + (date.getMonth() + 1).toString().padStart(2, '0') + date.getDate().toString().padStart(2, '0') + '_' + date.getHours().toString().padStart(2, '0') + date.getMinutes().toString().padStart(2, '0') + date.getSeconds().toString().padStart(2, '0');
                        var fileName = "匯入VIP人員名單上傳結果_" + rocDate + ".xlsx"
                        downloadLink.attr('href', window.URL.createObjectURL(blob));
                        downloadLink.attr('download', fileName);
                        downloadLink[0].click();
                    }
                    else {
                        var enc = new TextDecoder("utf-8");
                        var resultJson = JSON.parse(enc.decode(new Uint8Array(response.data)));
                        toastr.error(resultJson.error);
                    }
                    $("#importType").val('');
                    $("#importFile").val('');
                    $("#importModal").modal('hide');
                    vm.SelectImportType('');
                }).catch(function (error) {
                    toastr.error(error.data.message);
                });
            } else if (importType == "SPECIAL") {
                userService.uploadSpecialFile(file).then(function (response) {
                    if (response.headers('Content-Type') === 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet') {
                        toastr.success("上傳成功");
                        var blob = new Blob([response.data], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
                        var downloadLink = angular.element('<a></a>');

                        var date = new Date();
                        var rocYear = date.getFullYear() - 1911;
                        var rocDate = rocYear + (date.getMonth() + 1).toString().padStart(2, '0') + date.getDate().toString().padStart(2, '0') + '_' + date.getHours().toString().padStart(2, '0') + date.getMinutes().toString().padStart(2, '0') + date.getSeconds().toString().padStart(2, '0');
                        var fileName = "匯入專案點數異動人員名單上傳結果_" + rocDate + ".xlsx"
                        downloadLink.attr('href', window.URL.createObjectURL(blob));
                        downloadLink.attr('download', fileName);
                        downloadLink[0].click();
                    }
                    else {
                        var enc = new TextDecoder("utf-8");
                        var resultJson = JSON.parse(enc.decode(new Uint8Array(response.data)));
                        toastr.error(resultJson.error);
                    }
                    $("#importType").val('');
                    $("#importFile").val('');
                    $("#importModal").modal('hide');
                    vm.SelectImportType('');
                }).catch(function (error) {
                    toastr.error(error.data.message);
                });
            } else {
                toastr.error("匯入檔案類型有誤");
                return;
            }
        }
    }
})();
