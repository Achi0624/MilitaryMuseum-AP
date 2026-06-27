/*global angular, confirm*/
(function () {
    angular
        .module('simplAdmin.caseList')
        .controller('CaseListCtrl', ['$stateParams', 'caseListService', CaseListCtrl]);

    function CaseListCtrl($stateParams, service) {
        var vm = this;
        vm.caselist = [];
        vm.caseitem = {};
        vm.isCreate = true;

        vm.getCaseList = function () {
            service.getCaseList().then(function (result) {
                vm.caselist = result.data;
            });
        };

        vm.queryCaseItem = function (id) {
            service.queryCaseItem(id).then(function (result) {
                vm.caseitem = result.data;
                vm.isCreate = false;
                $("#messageModal").modal('show');
            });
        };

        vm.create = function () {
            vm.caseitem = {};
            vm.isCreate = true;
            $("#messageModal").modal('show');
        };

        vm.edit = function (Id) {
            var caseitem = {};
            caseitem['Customer'] = $("#caseItemCustomer").val();
            caseitem['CellPhone'] = $("#caseItemCellPhone").val();
            var err = "";
            if (!category['CellPhone']) {
                err += "請輸入訊息名稱\n";
            }
            if (err.length != 0) {
                alert(err);
                return;
            }
            if (Id) {
                caseitem['Id'] = Id;
            }
            service.editCaseItem(caseitem).then(function (result) {
                if (result.data.success) {
                    $("#messageModal").modal('hide');
                    vm.getCaseList();
                }
            })
             .catch(function (response) {
                 toastr.error(response.data);
            });
        };

        vm.delete = function (caseItem) {
            bootbox.confirm('確定要刪除: ' + simplUtil.escapeHtml(caseItem.customer), function (result) {
                if (result) {
                    service.deleteCaseItem(caseItem)
                       .then(function (result) {
                           vm.getCaseList();
                           toastr.success(caseItem.customer + ' has been deleted');
                       })
                       .catch(function (response) {
                           toastr.error(response.data.error);
                       });
                }
            });
        };
        vm.getCaseList();
    }
})();
