/*global angular*/
(function () {
    angular
        .module('simplAdmin.case')
        .controller('CaseDetailCtrl', ['$stateParams', 'caseListService', 'userService', 'authService', CaseDetailCtrl]);

    function CaseDetailCtrl($stateParams, service, userService, authService) {
        var vm = this;
        vm.caseId = $stateParams.caseId;
        vm.caseItem = {};
        vm.caseReplies = [];
        vm.caseCategories = [];
        vm.caseCategory = {};
        vm.pMessages = [];
        vm.pMessage = {};
        vm.AttachFiles = [];
        vm.ReplyModel = new FormData();
        vm.CC_Name = "";
        vm.Contetnt = "";

        //回覆訊息
        vm.sendCaseReply = function () {
            vm.ReplyModel.append('role', 2);
            vm.ReplyModel.append('content', vm.Contetnt);

            if (vm.AttachFiles) {
                for (let file of vm.AttachFiles) {
                    vm.ReplyModel.append('attachFiles', file)
                }
            }
            service.sendCaseReply(vm.caseId, vm.ReplyModel)
                .then(function () {
                    toastr.success('回覆已送出，回覆內容： ' + vm.Contetnt);
                    vm.Contetnt = '';
                    vm.AttachFiles = [];
                    vm.ReplyModel = new FormData();
                    init();
                })
                .catch(function (response) {
                    toastr.error(response.data.error);
                });
        };

        //取得客服案件資訊
        function queryCaseItem() {
            service.queryCaseItem(vm.caseId).then(function (result) {
                //console.log('queryCaseItem'); 
                console.log(result.data);
                vm.caseItem = result.data;
                vm.caseItem.sex = vm.caseItem.sex == 1 ? "男" : "女";
                vm.caseItem.isVip = vm.caseItem.isVip ? "是" : "否";
                vm.caseItem.isInstructor = vm.caseItem.isInstructor ? "是" : "否";
                vm.getCaseCategoriesById(vm.caseItem.cS_CCId);

            });
        }

        //取得客服案件回覆明細
        function getCaseReplyList() {
            service.getCaseReplyList(vm.caseId).then(function (result) {
                console.log('getCaseReplyList');
                console.log(result.data);
                vm.caseReplies = result.data;
            });
        }

        function getCaseCategories() {
            service.getCaseCategories().then(function (result) {
                //console.log('getCaseCategories');
                //console.log(result.data);
                vm.caseCategories = result.data;
            })
        }

        vm.getPreMessages = function () {
            //console.log('getPreMessages');
            //console.log(vm.caseCategory);
            if (vm.caseCategory === null || vm.caseCategory === undefined) {
                vm.pMessages = [];
            } else {
                service.getPreMessages(vm.caseCategory.id).then(function (result) {
                    //console.log(result.data);
                    vm.pMessages = result.data.list;
                })
            }
        };

        vm.getContent = function () {
            vm.Contetnt = vm.pMessage.content;
        }

        vm.getCaseCategoriesById = function (cc_Id) {
            service.getCaseCategoriesById(cc_Id).then(function (result) {
                //console.log(result.data)
                vm.CC_Name = result.data.name;
            })
        }

        //結案確認
        vm.close = function () {

            var formParams = {
                Id: vm.caseId
            }
            bootbox.confirm('請確認是否結案', function (result) {
                if (result) {
                    service.closeCase(formParams)
                        .then(function (res) {
                            if (res.data.success) {
                                queryCaseItem();
                                toastr.success(res.data.message);
                            } else {
                                toastr.error(res.data.message);
                            }
                        })
                        .catch(function (response) {
                            toastr.error(response.data.error);
                        });
                }
            });
        };

        vm.queryUserPrivilegeDetail = function () {
            userService.queryUserPrivilegeDetail()
                .then(function (result) {
                    if (result.data.success) {
                        vm.isShowFunction = result.data.data.some(function (item) {
                            return item.functionDetailId === 4;
                        })
                    } else {
                        alert(result.data.message);
                    }
                })
                .catch(function (response) {
                    toastr.error('後台;取得使用者權限明細，發生錯誤');
                });
        }


        async function init() {
            vm.functionId = 18;
            await authService.checkPermission(vm.functionId).then(function (hasPermission) {
                vm.isPrivileged = hasPermission;
                if (vm.isPrivileged) {
                    queryCaseItem();
                    getCaseReplyList();
                    getCaseCategories();
                    vm.pMessages = [];
                    vm.queryUserPrivilegeDetail();
                }
            });
        }
        init();
    }
})();
