/*global angular*/
(function () {
    angular
        .module('simplAdmin.caseList')
        .controller('CaseDetailCtrl', ['$stateParams', 'caseListService', CaseDetailCtrl]);

    function CaseDetailCtrl($stateParams, service) {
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
                    init();
                })
                .catch(function (response) {
                    toastr.error(response.data.error);
                });
        };

        function queryCaseItem() {
            service.queryCaseItem(vm.caseId).then(function (result) {
                //console.log('queryCaseItem'); 
                //console.log(result.data);
                vm.caseItem = result.data;
            });
        }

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

        function init() {
            queryCaseItem();
            getCaseReplyList();
            getCaseCategories();
            vm.pMessages = [];
        }

        init();
    }
})();
