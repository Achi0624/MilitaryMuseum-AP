/*global angular*/
(function () {
   var common = angular
        .module('simplAdmin.common', []);

   common.directive('decimal', function () {
        return {
            restrict: 'A',
            require: 'ngModel',
            link: function (scope, element, attrs, ngModelController) {
                function transform(text) {
                    if (text) {
                        var val = text.replace(/[^0-9.,]/g, '');
                        if (val !== text) {
                            ngModelController.$setViewValue(val);
                            ngModelController.$render();
                        }

                        return val.replace(",", ".");
                    }

                    return null;
                }
                ngModelController.$parsers.push(transform);
            }
        };
   });

    common.filter('toRocTimeFormat', function () {
        return function (input, type) {
            if (input) {
                var date = new Date(input);
                var rocYear = date.getFullYear() - 1911;
                var rocDate = rocYear + '-' + (date.getMonth() + 1).toString().padStart(2, '0') + '-' + date.getDate().toString().padStart(2, '0');

                if (type.toLowerCase() === 'DateTime'.toLowerCase()) {
                    rocDate += ' ' + date.getHours().toString().padStart(2, '0') + ':' + date.getMinutes().toString().padStart(2, '0') + ':' + date.getSeconds().toString().padStart(2, '0');
                }

                return rocDate;
            }

            return input;
        };
    });

    common.filter('toRocDateFormat', function () {
        return function (input, type) {
            if (input) {
                var date = new Date(input);
                var rocYear = date.getFullYear() - 1911;
                var rocDate = rocYear + '-' + (date.getMonth() + 1).toString().padStart(2, '0') + '-' + date.getDate().toString().padStart(2, '0');

                return rocDate;
            }

            return input;
        };
    });

    common.filter('toThousandSeparatorFormat', function () {
        return function (input) {
            if (!input) return input;

            // 使用正則表達式將數字轉換為千分位格式
            return input.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",");
        };
    });

    // 定義服務
    common.factory('AugService', ['$http', function ($http) {
        function queryUserPrivilegeDetail() {
            return $http.get('api/roles/queryUserPrivilege');
        }

        return {
            queryUserPrivilegeDetail: queryUserPrivilegeDetail
        };
    }]);

    // 定義權限檢查方法
    common.factory('authService', ['$state', 'AugService', function ($state, AugService) {
        function checkPermission(permissionId) {
            return AugService.queryUserPrivilegeDetail()
                .then(function (result) {
                    if (result.data.success) {
                        var hasPermission = result.data.data.some(function (item) {
                            return item.functionId === permissionId;
                        });

                        if (!hasPermission) {
                            $state.go('Unprivileged'); 
                            return false;
                        }

                        return true;
                    } else {
                        alert(result.data.message);
                        return false;
                    }
                })
                .catch(function () {
                    toastr.error('後台;取得使用者權限明細，發生錯誤');
                    return false;
                });
        }

        //function hasPermission(permissionId) {
        //    return AugService.queryUserPrivilegeDetail()
        //        .then(function (result) {
        //            if (result.data.success) {
        //                //console.log("Common authService result:", result.data.data)
        //                return result.data.data.some(function (item) {
        //                    return item.functionId === permissionId;
        //                });
        //            } else {
        //                alert(result.data.message);
        //                return false;
        //            }
        //        })
        //        .catch(function () {
        //            toastr.error('後台;取得使用者權限明細，發生錯誤');
        //            return false;
        //        });
        //}

        return {
            checkPermission: checkPermission,
            //hasPermission: hasPermission
        };
    }]);

}());
