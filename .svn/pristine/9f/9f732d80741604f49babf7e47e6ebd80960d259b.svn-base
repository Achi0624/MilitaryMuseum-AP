/*global angular, confirm*/
(function () {
    angular
        .module('simplAdmin.case')
        .controller('CaseListCtrl', ['$stateParams', 'caseListService', 'authService', 'userService', 'userConverter', CaseListCtrl]);


    function submitForm() {
        var caseTime = document.getElementById('CaseTimeStart').value;
        var caseTime = document.getElementById('CaseTimeEnd').value;
        var closedOn = document.getElementById('ClosedOnStart').value;
        var closedOn = document.getElementById('ClosedOnEnd').value;

        console.log("提出日期:", caseTime);
        console.log("結案日期:", closedOn);
    }

    function CaseListCtrl($stateParams, service, authService, userService, userConverter) {
        var vm = this;
        vm.caselist = {};
        vm.caseitem = {};
        vm.isCreate = true;
        vm.caserly = [];
        vm.totalRecords = 0;
        vm.totalPages = 1;
        vm.page = 1;  // 修正為小寫的 page
        vm.pageArray = [];
        vm.pageSize = 10;  // 預設每頁顯示的數據量
        vm.memberTypeList = [];
        vm.userConverter = userConverter;

        var currentParam = {};

        vm.getCaseList = function () {
            service.getCaseList().then(function (result) {
                vm.caselist = result.data;


            });
        };
        vm.queryList = function (page) {
            vm.isLoading = true;
            var queryParam = {
                MilitaryNumber: $("#CustomerId").val(),
                CS_CCId: $("#CS_CCId").val() || 0,
                Status: $("#Status").val() || 99,
                CaseTimeStart: $("#CaseTimeStart").val(),
                CaseTimeEnd: $("#CaseTimeEnd").val(),
                Keyword: $("#Keyword").val(),
                Customer: $("#Customer").val(),
                CellPhone: $("#CellPhone").val(),
                RelatedOrderNo: $("#RelatedOrderNo").val(),
                ClosedOnStart: $("#ClosedOnStart").val(),
                ClosedOnEnd: $("#ClosedOnEnd").val(),
                MemberType: $("#Identity").val(),
                CsNo: $("#CaseNo").val(),
                IsInstructor: parseInt($("#isInstructor").val().trim()),
                IsVip: parseInt($("#isVip").val().trim()),
                Sex: parseInt($("#sex").val().trim()),

                Page: page || 1,
                PageSize: vm.pageSize
            };
            service.queryList(queryParam).then(function (result) {
                vm.caselist = result.data.Data;
                console.log("result.data", result.data);
                //console.log("vm.caselist", vm.caselist);
                vm.totalRecords = result.data.TotalRecords;
                vm.totalPages = result.data.TotalPages;
                vm.page = result.data.Page;  // 修正成小寫的 page
                vm.Index = result.data.Index;
                vm.isLoading = false;
                currentParam = queryParam;

                toastr.success("查詢成功")
                //startPage = result.data.page - 10
                //if ((result.data.page - 10) <= 0) {
                //    startPage = 1
                //}

                //endPage = result.data.page + 10
                //if ((result.data.page + 10) >= result.data.totalPages) {
                //    endPage = result.data.totalPages
                //}

                //vm.pageArray = generateNumberArray(startPage, endPage);

            });
        };
        //function generateNumberArray(startNumber, endNumber) {
        //    var numberArray = [];
        //    for (var i = startNumber; i <= endNumber; i++) {
        //        numberArray.push(i);
        //    }
        //    return numberArray;
        //}
        vm.pageChanged = function () {
            vm.queryList(vm.page);
        };
        vm.queryCaseItem = function (id) {
            service.queryCaseItem(id).then(function (result) {
                vm.caseitem = result.data;
                vm.isCreate = false;
                $("#messageModal").modal('show');
            });
        };

        //案件結案按鈕，查詢此案件，設定變數 開啟彈跳視窗
        vm.queryCaseItem2 = function (id) {
            service.queryCaseItem(id).then(function (result) {
                vm.caseitem = result.data;
                vm.isCreate = false;
                vm.caseitem.status = '9';
                $("#messageModal2").modal('show');
            });
        };

        vm.create = function () {
            vm.caseitem = {};
            vm.isCreate = true;
            $("#messageModal").modal('show');
        };

        //vm.edit = function (Id) {
        //    var caseitem = {};
        //    caseitem['Customer'] = $("#caseItemCustomer").val();
        //    caseitem['CellPhone'] = $("#caseItemCellPhone").val();
        //    var err = "";
        //    if (!category['CellPhone']) {
        //        err += "請輸入訊息名稱\n";
        //    }
        //    if (err.length != 0) {
        //        alert(err);
        //        return;
        //    }
        //    if (Id) {
        //        caseitem['Id'] = Id;
        //    }
        //    service.editCaseItem(caseitem).then(function (result) {
        //        if (result.data.success) {
        //            $("#messageModal").modal('hide');
        //            vm.getCaseList();
        //        }
        //    })
        //     .catch(function (response) {
        //         toastr.error(response.data);
        //    });
        //};

        vm.editStatus = function () {

            var caseitem = {
                'Customer': vm.caseitem.customer,
                'CellPhone': vm.caseitem.cellPhone,
                'status': vm.caseitem.status,
                'ClosedNote': vm.caseitem.ClosedNote,
                'Id': vm.caseitem.id
            };


            var err = "";
            if (!caseitem['ClosedNote']) {
                err += "請輸入訊息名稱\n";
            }

            if (err.length !== 0) {
                console.log('Validation error:', err);
                alert(err);
                return;
            }


            service.updateStatus(caseitem).then(function (result) {
                if (result.data.success) {
                    console.log('Update successful!');
                    $("#messageModal2").modal('hide');
                    vm.getCaseList();
                }
            })
                .catch(function (response) {
                    console.error('Update failed. Error:', response.data);
                    toastr.error(response.data);
                });
        }

        //vm.delete = function (caseItem) {
        //    bootbox.confirm('確定要刪除: ' + simplUtil.escapeHtml(caseItem.customer), function (result) {
        //        if (result) {
        //            service.deleteCaseItem(caseItem)
        //               .then(function (result) {
        //                   vm.getCaseList();
        //                   toastr.success(caseItem.customer + ' has been deleted');
        //               })
        //               .catch(function (response) {
        //                   toastr.error(response.data.error);
        //               });
        //        }
        //    });
        //};

        vm.getMemberTypeList = function () {
            userService.getMemberTypeList().then(function (result) {
                vm.memberTypeList = result.data;
            });
        }

        vm.export = function () {
            toastr.success('等待檔案下載');

            service.exportData(currentParam)
                .then(function (response) {
                    if (response.headers('Content-Type') === 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet') {
                        var blob = new Blob([response.data], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
                        var downloadLink = angular.element('<a></a>');
                        downloadLink.attr('href', window.URL.createObjectURL(blob));
                        downloadLink.attr('download', '客服案件資料匯出.xlsx');
                        downloadLink[0].click();
                        toastr.success("客服案件資料匯出成功");
                    } else {
                        toastr.error("查詢結果無資料匯出");
                    }
                    
                })
                .catch(function () {
                    toastr.error('客服案件資料匯出，發生錯誤');
                })
        }

        async function init() {
            vm.functionId = 18;
            await authService.checkPermission(vm.functionId).then(function (hasPermission) {
                vm.isPrivileged = hasPermission;
                if (vm.isPrivileged) {
                    if ($stateParams.customerId) {
                        $("#CustomerId").val($stateParams.customerId);
                        $("#Status").val(0);

                    }
                    vm.queryList();
                }
            });

            vm.getMemberTypeList();
        }
        init();

        
    }
})();
