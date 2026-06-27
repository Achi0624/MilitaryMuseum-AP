(function () {
    angular
        .module('simplAdmin.core')
        .controller('ResetPasswordCtrl', ['$stateParams', 'AccountService', 'authService', ResetPasswordCtrl]);


    function ResetPasswordCtrl($stateParams, AccountService, authService) {

        var vm = this;

        vm.Clean = function () {
            $("#password").val('');
            $("#newPassword").val('');
            $("#checkNewPassword").val('');
        }

        vm.Edit = function () {
            var user = {
                OldPassword: $("#password").val(),
                NewPassword: $("#newPassword").val(),
                ConfirmPassword: $("#checkNewPassword").val(),
            }
            console.log("Edit user", user);

            if (user.OldPassword === null || user.OldPassword.trim() === '') {
                toastr.error("請輸入舊密碼");
                return;
            } else if (user.NewPassword === null || user.NewPassword.trim() === '') {
                toastr.error("請輸入新密碼");
                return;
            } else if (user.ConfirmPassword === null || user.ConfirmPassword.trim() === '') {
                toastr.error("請輸入確認密碼");
                return;
            }

            if (user.NewPassword !== user.ConfirmPassword) {
                toastr.error("新密碼與確認密碼不相同");
                return;
            }

            AccountService.ChangePassword(user)
                .then(function (result) {
                    //console.log(result.data)
                    if (result.data.succeeded) {
                        toastr.success('密碼變更成功');
                        //location.reload();
                        vm.Clean();
                    } else {
                        if (Array.isArray(result.data.errors)) {
                            result.data.errors.forEach(error => {
                                if (error.code == "PasswordMismatch") {
                                    toastr.error('舊密碼輸入錯誤');
                                } else {
                                    toastr.error(error.description)
                                }
                            });
                        } else {
                            toastr.error(result.data.message);
                        }
                    }
                })
                .catch(function (response) {
                    toastr.error('後臺變更密碼，發生錯誤');
                });
        }

        function init() {
            vm.functionId = 28;
            authService.checkPermission(vm.functionId);
        }
        init();
    }
}) ();
