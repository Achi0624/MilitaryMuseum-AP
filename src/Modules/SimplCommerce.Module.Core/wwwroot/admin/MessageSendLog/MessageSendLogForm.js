(function () {
    angular
        .module('simplAdmin.core')
        .controller('MessageSendLogFormCtrl', ['MessageSendLogService', 'authService', 'userService', 'userConverter', MessageSendLogFormCtrl]);

    function MessageSendLogFormCtrl(MessageSendLogService, authService, userService, userConverter) {
        var vm = this;

        vm.userConverter = userConverter;
        vm.isPush = false;
        vm.isSms = false;
        vm.isEmail = false;
        vm.IsRightNow = true;
        vm.IsCancel = false;
        vm.pickPublishStart = {};
        vm.publishStart = new Date();
        vm.loading = false;

        vm.batchId = 0;
        vm.MessageSendBatchList = [];
        vm.detail = null;
        vm.totalRecords = 0;
        vm.totalPages = 1;
        vm.page = 1;
        vm.pageArray = [];
        vm.pageSize = 20;
        vm.selectedMessage = null;

        vm.get = function (page) {
            vm.isLoading = true;

            var MessageSendBatchListParams = {
                CreatedOnStart: $("#CreatedOnStart").val(),
                CreatedOnEnd: $("#CreatedOnEnd").val(),
                Type: $("#Type").val(),
                Keyword: $("#Keyword").val(),
                SendStatus: $("#SendStatus").val(),
                SendClass: $("#SendClass").val(),
                page: page || 1,
                PageSize: vm.pageSize
            };

            console.log("GET PAM:", MessageSendBatchListParams);

            MessageSendLogService.QueryMessageSendBatchList(MessageSendBatchListParams).then(function (result) {
                console.log("Result:", result.data);
                vm.MessageSendBatchList = result.data.list;
                console.log("MessageSendBatchList:", vm.MessageSendBatchList);
                vm.totalRecords = result.data.totalRecords;
                vm.totalPages = result.data.totalPages;
                vm.page = result.data.page;  // 修正成小寫的 page

                startPage = result.data.page - 10
                if ((result.data.page - 10) <= 0) {
                    startPage = 1
                }

                endPage = result.data.page + 10
                if ((result.data.page + 10) >= result.data.totalPages) {
                    endPage = result.data.totalPages
                }

//                vm.pageArray = generateNumberArray(startPage, endPage);
                vm.isLoading = false;
            });
        };

        vm.pageChanged = function () {
            vm.get(vm.page);
        };

        vm.openCalendar = function (e, picker) {
            vm[picker].open = true;
        };

        vm.create = function () {
            if (vm.loading) {
                return;
            }
            vm.loading = true;

            var MessageSendLogParams = {
                isPush: vm.isPush,
                isSms: vm.isSms,
                isEmail: vm.isEmail,
                MemberType: null,
                MilitaryNumber: null,
                PhoneNumber: null,
                Type: $("#MessageType").val(),
                Title: $("#title").val(),
                Content: $("#Content").val(),
                IsRightNow: vm.IsRightNow,
                ScheduledDate: vm.IsRightNow ? null : vm.publishStart,
            };

            var selectedRadio = $('input[name="createSelectionRadio"]:checked').val();
            if (selectedRadio === 'personalCode') {
                MessageSendLogParams.MilitaryNumber = $("#militaryNumber").val();
                if (MessageSendLogParams.MilitaryNumber === null || MessageSendLogParams.MilitaryNumber.trim() === "") {
                    toastr.error("請輸入個人代碼");
                    vm.loading = false;
                    return;
                }
            } else if (selectedRadio === 'customerIdentity') {
                MessageSendLogParams.MemberType = $("#Identity").val();
            } else if (selectedRadio === 'phoneNumber') {
                MessageSendLogParams.PhoneNumber = $("#phoneNumber").val();
                if (MessageSendLogParams.PhoneNumber === null || MessageSendLogParams.PhoneNumber.trim() === "") {
                    toastr.error("請輸入手機號碼");
                    vm.loading = false;
                    return;
                }
            }
            console.log("MessageSendLogParams", MessageSendLogParams);

            if (MessageSendLogParams.PhoneNumber == null && MessageSendLogParams.MemberType == null && MessageSendLogParams.MilitaryNumber == null) {
                console.log("都是NULL")
                return;
            }

            MessageSendLogService.CreateMessageSendBatch(MessageSendLogParams).then(function (result) {
                console.log(result.data);
                if (result.data.code == 200) {
                    toastr.success("系統通知批次建立完成");
                    $("#title").val('');
                    $("#Content").val('');
                    $("#MessageType").val(0);
                    $("#militaryNumber").val('');
                    $("#phoneNumber").val('');
                    $("#Identity").val(0);
                    vm.isPush = false;
                    vm.isSms = false;
                    vm.isEmail = false;
                    vm.IsRightNow = true;
                    vm.publishStart = new Date();
                    document.getElementById('selectionRadio2').checked = true;
                    document.getElementById('militaryNumber').style.width = '100%';
                    document.getElementById('militaryNumber').style.height = '100%';
                    document.getElementById('phoneNumber').style.width = '100%';
                    document.getElementById('phoneNumber').style.height = '100%';

                } else if (result.data.code == 401) {
                    toastr.error("查無會員資料");
                } else {
                    toastr.error(result.data.message, '', { "escapeHtml": false });
                }
                vm.loading = false;
            })
            
        }

        vm.openAdd = function () {
            $("#title").val('');
            $("#Content").val('');
            $("#MessageType").val(0);
            $("#militaryNumber").val('');
            $("#phoneNumber").val('');
            $("#Identity").val(0);
            vm.isPush = false;
            vm.isSms = false;
            vm.isEmail = false;
            vm.IsRightNow = true;
            vm.publishStart = new Date();
            document.getElementById('selectionRadio2').checked = true;
            document.getElementById('militaryNumber').style.width = '100%';
            document.getElementById('militaryNumber').style.height = '100%';
            document.getElementById('phoneNumber').style.width = '100%';
            document.getElementById('phoneNumber').style.height = '100%';

            $("#messageModal").modal('show');
        };

        vm.openEdit = function (batchId) {
            vm.detail = null; 
            MessageSendLogService.QueryMessageSendBatch(batchId).then(function (result){
                vm.detail = result.data.detail;
                console.log(vm.detail);

                vm.batchId = batchId;
                vm.isPush = vm.detail.isPush;
                vm.isSms = vm.detail.isSms;
                vm.isEmail = vm.detail.isEmail;
                vm.IsRightNow = vm.detail.isRightNow;
                vm.IsCancel = vm.detail.isCancel;
                vm.publishStart = new Date(vm.detail.scheduledDate);
                $("#IdentityEdit").val(vm.detail.sendClass);
                $("#MessageTypeEdit").val(vm.detail.type);
                $("#titleEdit").val(vm.detail.title);
                $("#ContentEdit").val(vm.detail.content);
                $("#militaryNumberEdit").val(vm.detail.militaryNumberList);
                $("#phoneNumberEdit").val(vm.detail.phoneNumberList);
                document.getElementById('militaryNumberEdit').style.width = '100%';
                document.getElementById('militaryNumberEdit').style.height = '100%';
                document.getElementById('phoneNumberEdit').style.width = '100%';
                document.getElementById('phoneNumberEdit').style.height = '100%';
            });
            $("#messageEditModal").modal('show');
        };

        vm.edit = function () {
            if (vm.loading) {
                return;
            }
            vm.loading = true;

            var MessageSendLogParams = {
                Title: $("#titleEdit").val(),
                Content: $("#ContentEdit").val(),
                Type: $("#MessageTypeEdit").val(),
                isPush: vm.isPush,
                isSms: vm.isSms,
                isEmail: vm.isEmail,
                IsRightNow: vm.IsRightNow,
                IsCancel: vm.IsCancel,
                ScheduledDate: vm.IsRightNow ? null : vm.publishStart,
                MilitaryNumber: null,
                MemberType: null,
                Id: vm.batchId
            };

            var selectedRadio = $('input[name="selectionRadioEdit"]:checked').val();
            if (selectedRadio === 'personalCode') {
                MessageSendLogParams.MilitaryNumber = $("#militaryNumberEdit").val();
                if (MessageSendLogParams.MilitaryNumber === null || MessageSendLogParams.MilitaryNumber.trim() === "") {
                    toastr.error("請輸入個人代碼");
                    vm.loading = false;
                    return;
                }
            } else if (selectedRadio === 'customerIdentity') {
                MessageSendLogParams.MemberType = $("#IdentityEdit").val();
            } else if (selectedRadio === 'phoneNumber') {
                MessageSendLogParams.PhoneNumber = $("#phoneNumberEdit").val();
                if (MessageSendLogParams.PhoneNumber === null || MessageSendLogParams.PhoneNumber.trim() === "") {
                    toastr.error("請輸入手機號碼");
                    vm.loading = false;
                    return;
                }
            }
            console.log("MessageSendLogParams", MessageSendLogParams);

            MessageSendLogService.EditMessageSendBatch(MessageSendLogParams).then(function (result) {
                console.log(result.data);
                if (result.data.code == 200) {
                    toastr.success("系統通知批次編輯完成");
                    $("#messageEditModal").modal('hide');
                } else if (result.data.code == 401) {
                    toastr.error("查無此個人代碼的會員資料");
                } else {
                    toastr.error(result.data.message, '', { "escapeHtml": false });
                }
                vm.loading = false;
            })
        }

        vm.getMemberTypeList = function () {
            userService.getMemberTypeList().then(function (result) {
                vm.memberTypeList = result.data;
                console.log(vm.memberTypeList);
            });
        }

        vm.mapSendClass = function (sendClass) {
            if (vm.memberTypeList.some(x => x.key === sendClass)) {
                return vm.userConverter.userMemberTypeToMsg(sendClass)
            } else {
                switch (sendClass) {
                    case 0:
                        return '全部';
                    case 101:
                        return '個人代碼';
                    case 102:
                        return '手機號碼';
                }
            }
        };

        vm.mapSendStatus = function (status) {
            switch (status) {
                case 1:
                    return '未發送';
                case 2:
                    return '已發送';
                case 3:
                    return '取消發送';
            }
        };

        vm.mapType = function (type) {
            switch (type) {
                case 1:
                    return '系統公告/活動通知';
                case 2:
                    return '個人通知';
                case 3:
                    return '訂單通知';
            }
        };

        async function init() {
            vm.functionId = 17;
            await authService.checkPermission(vm.functionId).then(function (hasPermission) {
                vm.isPrivileged = hasPermission;
                if (vm.isPrivileged) {
                    vm.get();
                }
            });

            vm.getMemberTypeList();
        }
        init();
        
    }
})();
