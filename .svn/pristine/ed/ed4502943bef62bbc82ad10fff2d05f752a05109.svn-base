/*global angular, confirm*/
(function () {
    angular
        .module('simplAdmin.casePredefinedMessage')
        .controller('CasePredefinedMessageListCtrl', ['$stateParams','casePredefinedMessageService', CasePredefinedMessageListCtrl]);

    function CasePredefinedMessageListCtrl($stateParams, casePredefinedMessageService) {
        var vm = this;
        vm.categoryId = $stateParams.categoryId;
        vm.categoryName = "";
        vm.messages = [];
        vm.message = {};
        vm.isCreate = true;

        vm.getCasePredefinedMessagies = function () {
            casePredefinedMessageService.getCasePredefinedMessagies(vm.categoryId).then(function (result) {
                vm.categoryName = result.data.category.name;
                vm.messages = result.data.list;
            });
        };

        vm.queryPredefinedMessage = function (id) {
            casePredefinedMessageService.queryPredefinedMessage(id).then(function (result) {
                vm.message = result.data;
                vm.isCreate = false;
                $("#messageModal").modal('show');

            });
        };

        vm.createPredefinedMessage = function () {
            vm.message = {};
            vm.isCreate = true;
            $("#messageModal").modal('show');
        };

        vm.editCasePredefinedMessage = function (Id) {
            var message = {};
            message['CategoryId'] = vm.categoryId;
            message['Name'] = $("#messageTitle").val();
            message['Content'] = $("#messageText").val();
            var err = "";
            if (!message['Name']) {
                err += "請輸入訊息名稱\n";
            }
            if (!message['Content']) {
                err += "請輸入訊息內容\n";
            }
            if (err.length != 0) {
                alert(err);
                return;
            }
            if (Id) {
                message['Id'] = Id;
            }
            casePredefinedMessageService.editCasePredefinedMessage(message).then(function (result) {
                alert(result.data.message)
                if (result.data.success) {
                    $("#messageModal").modal('hide');
                    vm.getCasePredefinedMessagies(vm.categoryId);
                }
            })
             .catch(function (response) {
                 toastr.error(response.data.message);
            });
        };

        vm.deleteCasePredefinedMessage = function (message) {
            bootbox.confirm('確定要刪除: ' + simplUtil.escapeHtml(message.name), function (result) {
                if (result) {
                    casePredefinedMessageService.deleteCasePredefinedMessage(message)
                       .then(function (result) {
                           vm.getCasePredefinedMessagiesies();
                           toastr.success(message.name + ' has been deleted');
                           location.reload();
                       })
                       .catch(function (response) {
                           toastr.error(response.data.error);
                       });
                }
            });
        };
        vm.goBack = () => {
            history.go(-1);
        };
        vm.getCasePredefinedMessagies();
    }
})();
