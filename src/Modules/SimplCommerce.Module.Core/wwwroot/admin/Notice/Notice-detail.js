(function () {
    angular
        .module('simplAdmin.core')
        .controller('NoticeDetailCtrl', ['$stateParams', 'NoticeService', 'authService', NoticeDetailCtrl]);

    function NoticeDetailCtrl($stateParams, NoticeService, authService) {
        var vm = this;
        vm.noticeId = $stateParams.id;
        vm.getNotice = {};

        $('#summernote').summernote({
            height: 250,   //set editable area's height

            callbacks: {
                onChange: function (contents, $editable) {
                    // Update the content of getNotice when summernote content changes
                    vm.getNotice.content = contents;
                }
            }
        });

        vm.get = function () {
            NoticeService.GetNoticeById(vm.noticeId).then(function (result) {

                vm.getNotice = result.data;
            })
        }
        vm.edit = function () {
            var form = {
                Id: vm.noticeId,
                Name: vm.getNotice.name,
                Content: vm.getNotice.content,
                IsPublished: vm.getNotice.isPublished,
            };
            console.log(form);

            NoticeService.Update(form)
                .then(function (result) {
                    if (result.data.success) {
                        toastr.success(result.data.message);
                    } else {
                        toastr.error(result.data.message);
                    }
                    
                })
                .catch(function (response) {
                    toastr.error(response.data.message);
                });
        };

        async function init() {
            vm.functionId = 14;
            await authService.checkPermission(vm.functionId).then(function (hasPermission) {
                vm.isPrivileged = hasPermission;
                if (vm.isPrivileged) {
                    vm.get();
                }
            });
        }
        init();
    }
})();
