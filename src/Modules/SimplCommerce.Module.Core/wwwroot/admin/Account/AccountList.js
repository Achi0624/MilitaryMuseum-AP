(function () {
    angular
        .module('simplAdmin.core')
        .controller('AccountCtrl', ['$stateParams', 'AccountService', 'roleService', 'authService', AccountCtrl]);


    function AccountCtrl($stateParams, AccountService, roleService, authService) {

        var vm = this;
        vm.roles = [];
        vm.isLoading = false;
        vm.UserList = [];

        vm.totalRecords = 0;
        vm.totalPages = 1;
        vm.page = 1;  // 修正為小寫的 page
        vm.pageArray = [];
        vm.pageSize = 10;  // 預設每頁顯示的數據量

        vm.getRoles = () => {
            roleService.getRoles().then(function (result) {
                vm.roles = result.data.filter(role => role.id != 3)
                console.log(vm.roles);
            });
        };

        vm.getAccountList = function (page) {
            vm.isLoading = true;

            var params = {
                keyword: $("#Keyword").val(),
                role: $("#Role").val(),
                isDelete: $("#IsDelete").val(),
                Page: vm.page || 1,
                PageSize: vm.pageSize
            }
            console.log("params", params);

            AccountService.GetAccountList(params)
                .then(function (result) {
                    vm.UserList = result.data.List;
                    vm.totalRecords = result.data.TotalRecords;
                    vm.totalPages = result.data.TotalPages;
                    vm.page = result.data.Page;
                    vm.Index = result.data.Index;
                    console.log(vm.UserList);
                    toastr.success('查詢成功');
                    vm.isLoading = false;
                }).catch(function (response) {
                    toastr.error('查詢後臺帳號，發生錯誤');
                    vm.isLoading = false;
                });
        }

        vm.pageChanged = function () {
            vm.getAccountList(vm.page);
        };

        vm.mapRoleName = function (roleNo) {
            const adminRole = vm.roles.find(role => role.name === roleNo);
            return adminRole ? adminRole.normalizedName : undefined;
        }

        vm.openAdd = function () {
            $("#email").val('');
            $("#name").val('');
            $("#password").val('')
            $("#checkPassword").val('')
            $("#roleName").val('')

            $("#AddModal").modal('show');
        };

        vm.bgAddAccount = function () {
            var user = {
                Email:($("#email").val()),
                Name: $("#name").val(),
                Password: $("#password").val(),
                CheckPassword: $("#checkPassword").val(),
                RoleName: $("#roleName").val(),
            }

            var message = "";
            if (user.Email == "") {
                message += "請輸入信箱\n";
            } else {
                var emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
                if (!emailPattern.test(user.Email)) {
                    message += "請輸入有效的信箱格式\n";
                }
            }
            if (user.Name == "") {
                message += "請輸入名稱\n";
            }
            if (user.Password == "") {
                message += "請輸入密碼\n";
            }
            if (user.Password != user.CheckPassword) {
                message += "輸入密碼不相同\n";
            }
            if (message != "") {
                alert(message);
                return;
            }

            AccountService.bgAddAccount(user)
                .then(function (result) {

                    if (result.data.success) {
                        toastr.success(result.data.message);
                        $("#AddModal").modal('hide');

                        $("#email").val('');
                        $("#name").val('');
                        $("#password").val('')
                        $("#checkPassword").val('')
                        $("#roleName").val('')
                    } else {
                        toastr.error(result.data.message);
                    }
                })
                .catch(function (response) {
                    toastr.error('後臺新增帳號，發生錯誤');
                });
        }

        vm.openEdit = function (user) {

            vm.userDetail = user;
            console.log(vm.userDetail);
            
            $("#EditModal").modal('show');
        };

        vm.Edit = function () {
            var user = {
                userId: vm.userDetail.id,
                fullName: vm.userDetail.fullName,
                isDelete: vm.userDetail.isDeleted,
                roleId: vm.userDetail.roleId,
                //Password: $("#EditPassword").val(),
                //CheckPassword: $("#EditCheckPassword").val(),
            }
            console.log("Edit user", user);

            AccountService.EditAccount(user)
                .then(function (result) {
                    console.log(result)
                    if (result.data.success) {
                        toastr.success(result.data.message);
                        vm.getAccountList();
                        $("#EditModal").modal('hide');
                    } else {
                        toastr.error(result.data.message);
                    }
                })
                .catch(function (response) {
                    toastr.error('後臺編輯帳號，發生錯誤');
                });
        }

        vm.openResetPassword = function () {
            $("#ResetPasswordModal").modal('show');
        }

        vm.resetPassword = function () {
            var param = {
                userId: vm.userDetail.id,
                newPassword: $("#NewPassword").val(),
                checkPassword: $("#CheckPassword").val(),
            };

            if (param.newPassword == null) {
                toastr.error("請輸入新密碼");
                return;
            }

            if (param.checkPassword == null) {
                toastr.error("請輸入確認密碼");
                return;
            }

            if (param.newPassword != param.checkPassword) {
                toastr.error("新密碼與確認密碼不符合");
                return;
            }

            AccountService.ResetPassword(param)
                .then(function (result) {
                    if (result.data.succeeded) {
                        toastr.success(result.data.message);
                        $("#ResetPasswordModal").modal('hide');
                        $("#NewPassword").val("");
                        $("#CheckPassword").val("");
                    } else {
                        if (Array.isArray(result.data.errors)) {
                            result.data.errors.forEach(error => {
                                toastr.error(error.description)
                            });
                        } else {
                            toastr.error(result.data.message);
                        }
                    }
                })
                .catch(function (response) {
                    toastr.error('後台;後臺帳號變更密碼，發生錯誤');
                });
        }

        async function init() {
            vm.functionId = 23;
            await authService.checkPermission(vm.functionId).then(function (hasPermission) {
                vm.isPrivileged = hasPermission;
                if (vm.isPrivileged) {
                    vm.getRoles();
                    vm.getAccountList();
                }
            });
        }
        init();
    }
}) ();
