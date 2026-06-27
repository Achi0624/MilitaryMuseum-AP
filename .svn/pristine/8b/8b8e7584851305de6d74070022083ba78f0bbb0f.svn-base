/*global angular confirm*/
(function () {
    angular
        .module('simplAdmin.catalog')
        .controller('ProductListCtrl', ['productService', '$window', 'authService', 'userService', ProductListCtrl]);

    function ProductListCtrl(productService,  $window, authService, userService) {
        var vm = this;
        vm.tableStateRef = {};
        vm.products = [];
        vm.enableCultures = $window.Global_EnableCultures;
        vm.pageSize = 10;
        vm.totalRecords = 0;
        vm.totalPages = 1;
        vm.currentPage = 1;
        vm.itemsPerPage = 10;
        vm.categoryList = [];
        vm.MainCategoryList = [];
        vm.SecondCategoryList = [];
        vm.allowedSaleTypeList = [];
        vm.isShowImportButton = false;
        vm.selectedImportType = '';

        
        //vm.getProducts = function getProducts(tableState) {
        //    vm.tableStateRef = tableState;
        //    vm.isLoading = true;

        //    productService.getProducts(tableState).then(function (result) {
        //        vm.products = result.data.items;
        //        tableState.pagination.numberOfPages = result.data.numberOfPages;
        //        tableState.pagination.totalItemCount = result.data.totalRecord;
        //        vm.isLoading = false;
        //    });
        //};

        vm.pageChanged = function () {
            vm.productQueryList(vm.currentPage);
        };

        vm.productQueryList = function (page) {
            var param = {
                Name: $("#Name").val(),
                BarCode: $("#BarCode").val(),
                HasOptions: $("#HasOptions").val(),
                IsVisibleIndividually: $("#IsVisibleIndividually").val(),
                IsPublished: $("#IsPublished").val(),
                StartTime: $("#StartTime").val(),
                EndTime: $("#EndTime").val(),
                MainCategory: $("#MainCategory").val(),
                MediumCategory: $("#MediumCategory").val(),
                MilitaryNumber: $("#MilitaryNumber").val(),
                AllowedSaleType: $("#AllowedSaleType").val(),
                Page: page || 1,
                PageSize: vm.pageSize,
                ItemsPerPage: vm.itemsPerPage
            };

            vm.isLoading = true;

            productService.productQueryList(param).then(function (result) {
                vm.products = result.data.products;
                vm.totalRecords = result.data.totalRecords;
                vm.totalPages = result.data.totalPages;
                vm.currentPage = result.data.currentPage;

                vm.isLoading = false;
            });
        }

        vm.exportProductList = function (page) {
            var param = {
                Name: $("#Name").val(),
                BarCode: $("#BarCode").val(),
                HasOptions: $("#HasOptions").val(),
                IsVisibleIndividually: $("#IsVisibleIndividually").val(),
                IsPublished: $("#IsPublished").val(),
                StartTime: $("#StartTime").val(),
                EndTime: $("#EndTime").val(),
                MainCategory: $("#MainCategory").val(),
                MediumCategory: $("#MediumCategory").val(),
                MilitaryNumber: $("#MilitaryNumber").val(),
                AllowedSaleType: $("#AllowedSaleType").val(),
                Page: page || 1,
                PageSize: vm.pageSize,
                ItemsPerPage: vm.itemsPerPage
            };

            productService.exportProductList(param).then(function (result) {
                if (result.headers('Content-Type') === 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet') {
                    var blob = new Blob([result.data], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
                    var downloadLink = angular.element('<a></a>');
                    downloadLink.attr('href', window.URL.createObjectURL(blob));
                    downloadLink.attr('download', '商品資料匯出.xlsx');
                    downloadLink[0].click();

                    toastr.success("商品資料匯出成功");
                }
                else {
                    toastr.error("查詢結果無資料匯出");
                }
            });
        }

        vm.changeStatus = function changeStatus(product) {
            productService.changeStatus(product).then(function () {
                product.isPublished = !product.isPublished;
            });
        };

        vm.deleteProduct = function deleteProduct(product) {
            bootbox.confirm('Are you sure you want to delete this product: ' + simplUtil.escapeHtml(product.name), function (result) {
                if (result) {
                    productService.deleteProduct(product)
                        .then(function (result) {
                            vm.getProducts(vm.tableStateRef);
                            toastr.success(product.name + ' has been deleted');
                        })
                        .catch(function (response) {
                            toastr.error(response.data.error);
                        });
                }
            });
        };
        vm.previousPage = function () {
            if (vm.currentPage > 1) {
                vm.currentPage--;
                vm.productQueryList();
            }
        };

        // 下一頁按鈕的點擊事件處理函數
        vm.nextPage = function () {
            vm.currentPage++;
            vm.productQueryList();
        };
        vm.get = function () {
            // 點擊查詢按鈕時設置 flag，表示需要重置頁碼
            vm.productQueryList();
        };

        vm.getCategoryList = function () {
            productService.getCategoryList().then(function (result) {
                vm.categoryList = result.data.data;
                vm.MainCategoryList = vm.categoryList.filter((item) => { return item.parentId == null })
            });
        };

        vm.getSecondCategoryList = function (selectedMainCategory) {
            vm.SecondCategoryList = vm.categoryList.filter((item) => { return item.parentId == selectedMainCategory })
        }

        vm.getAllowedSaleTypeList = function () {
            productService.getProductAllowedSaleTypeList().then(function (result) {
                vm.allowedSaleTypeList = result.data.data;
            });
        }

        vm.SelectImportType = function (selectedImportType) {
            if (selectedImportType == "PRICE") {
                $("#importDesc").html("將依據匯入檔案內商品貨號，更新商品資料");
                $("#editPriceExample").removeAttr('hidden');
                $("#editMenuExample").attr('hidden', 'hidden');
            } else if (selectedImportType == "MENU") {
                $("#importDesc").html("將依據匯入檔案內商品貨號，更新商品與館別相關資料，可參考範例檔【最下層館別列表】頁籤填入館別ID");
                $("#editPriceExample").attr('hidden', 'hidden');
                $("#editMenuExample").removeAttr('hidden');;
            } else {
                $("#importDesc").html("請選擇匯入檔案類型");
                $("#editPriceExample").attr('hidden', 'hidden');
                $("#editMenuExample").attr('hidden', 'hidden');
            }
        }

        vm.DownlaoEditPriceExample = function () {
            console.log("DownlaoEditPriceExample");
        }

        vm.DownlaoEditMenuExample = function () {
            console.log("DownlaoEditMenuExample");
        }

        vm.ShowImportDialog = function () {
            vm.selectedImportType = '';
            vm.SelectImportType(vm.selectedImportType);
            $("#importModal").modal('show');
        }

        vm.queryUserPrivilegeDetail = function () {
            userService.queryUserPrivilegeDetail()
                .then(function (result) {
                    if (result.data.success) {
                        vm.isShowImportButton = result.data.data.some(function (item) {
                            return item.functionDetailId === 7
                        })
                    } else {
                        alert(result.data.message);
                    }
                })
                .catch(function (response) {
                    toastr.error('後台取得使用者權限明細，發生錯誤');
                });
        }

        vm.UploadFile = function () {
            var importType = $("#importType").val().trim();
            console.log("importType= " + importType);
            if (importType == null || importType == "") {
                toastr.error("請選擇匯入檔案類型");
                return;
            }

            var fileInput = $("#importFile")[0]
            var file = fileInput.files[0];
            if (file == null) {
                toastr.error("請選擇匯入的檔案");
                return;
            }

            if (importType == "PRICE") {
                 productService.uploadPriceFile(file).then(function (response) {
                    if (response.headers('Content-Type') === 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet')
                    {
                        toastr.error("上傳失敗");
                        var blob = new Blob([response.data], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
                        var downloadLink = angular.element('<a></a>');

                        var date = new Date();
                        var rocYear = date.getFullYear() - 1911;
                        var rocDate = rocYear + (date.getMonth() + 1).toString().padStart(2, '0') + date.getDate().toString().padStart(2, '0') + '_' + date.getHours().toString().padStart(2, '0') + date.getMinutes().toString().padStart(2, '0') + date.getSeconds().toString().padStart(2, '0');
                        var fileName = "匯入商品金額上傳結果_" + rocDate + ".xlsx"
                        downloadLink.attr('href', window.URL.createObjectURL(blob));
                        downloadLink.attr('download', fileName);
                        downloadLink[0].click();
                    }
                    else
                    {
                        toastr.success("上傳成功");
                    }
                    $("#importType").val('');
                    $("#importFile").val('');
                    $("#importModal").modal('hide');
                     vm.selectedImportType = '';
                     vm.SelectImportType(vm.selectedImportType);


                }).catch(function (error) {
                    toastr.error(error.data.message);
                });
            } else if (importType == "MENU") {
                productService.uploadMenuFile(file).then(function (response) {
                    console.log("uploadMenuFile response:", response);
                    if (response.headers('Content-Type') === 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet') {
                        toastr.error("上傳失敗");
                        var blob = new Blob([response.data], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
                        var downloadLink = angular.element('<a></a>');

                        var date = new Date();
                        var rocYear = date.getFullYear() - 1911;
                        var rocDate = rocYear + (date.getMonth() + 1).toString().padStart(2, '0') + date.getDate().toString().padStart(2, '0') + '_' + date.getHours().toString().padStart(2, '0') + date.getMinutes().toString().padStart(2, '0') + date.getSeconds().toString().padStart(2, '0');
                        var fileName = "匯入商品館別異動上傳結果_" + rocDate + ".xlsx"
                        downloadLink.attr('href', window.URL.createObjectURL(blob));
                        downloadLink.attr('download', fileName);
                        downloadLink[0].click();
                    }
                    else {
                        toastr.success("上傳成功");
                    }
                    $("#importType").val('');
                    $("#importFile").val('');
                    $("#importModal").modal('hide');
                    vm.selectedImportType = '';
                    vm.SelectImportType(vm.selectedImportType);


                }).catch(function (error) {
                    toastr.error(error.data.message);
                });
            } else {
                console.log("TEST");
            }
        }

        async function init() {
            vm.functionId = 3;
            await authService.checkPermission(vm.functionId).then(function (hasPermission) {
                vm.isPrivileged = hasPermission;
                if (vm.isPrivileged) {
                    vm.queryUserPrivilegeDetail();
                    vm.productQueryList();
                    vm.getCategoryList();
                    vm.getAllowedSaleTypeList();
                }
            });
        }
        init();
    }
})();
