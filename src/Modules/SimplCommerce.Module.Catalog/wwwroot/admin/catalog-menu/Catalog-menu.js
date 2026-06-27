(function () {
    angular
        .module('simplAdmin.catalog')
        .controller('CatalogmenuCtrl', ['$scope', '$timeout', 'CatalogmenuService', 'authService', CatalogmenuCtrl]);

    function CatalogmenuCtrl($scope, $timeout, CatalogmenuService, authService) {
        var vm = this;
        vm.allCatalogMenuList = [];
        vm.originalAllCatalogMenuList = [];
        vm.originalAllCatalogMenuItemTree = [];
        vm.catalogquery = {
            menuName: '',
        };
        vm.catalogID = {};

        var currentParam = {
            menuName: "",
            isPublished: ""
        };

        vm.Query = function () {
            // 確保 vm.catalogquery.menuName 不為 undefined 或 null
            var queryParam = {
                menuName: $('#menuName').val().trim() || "",
                isPublished: parseInt($('#isPublished').val().trim())
            };

            CatalogmenuService.Query(queryParam).then(function (result) {
                // 將結果設定回 vm.catalogquery
                vm.catalogquery = result.data;

                currentParam = {
                    menuName: queryParam.menuName,
                    isPublished: queryParam.isPublished
                }
            });

            initCatalogMenuList();
        };

        vm.goBack = () => {
            history.go(-1);
        };

        vm.create = function () {
            initCatalogMenuList();

            vm.catalogID = {};
            vm.isCreate = true;
            vm.catalogID.parentMenuId = vm.allCatalogMenuList[0].menuId;
            $("#messageModal").modal('show');
        };

        vm.openMenuSortModal = function () {
            initCatalogMenuList();

            vm.originalAllCatalogMenuList.forEach(function (item) {
                item.children = [];
                // 使用 split 分割字符串
                const parts = item.menuName.split(" >> ");
                // 獲取最後資料
                const lastPart = parts[parts.length - 1];

                item.menuName = lastPart;
            });

            vm.originalAllCatalogMenuItemTree = menuArrayToMenuTree(vm.originalAllCatalogMenuList);

            $("#menuSortModal").modal('show');
        };

        function menuArrayToMenuTree(arr) {
            var i, node,
                map = {}, roots = [];

            for (i = 0; i < arr.length; i += 1) {
                map[arr[i].menuId] = i;
            }

            for (i = 0; i < arr.length; i += 1) {
                node = arr[i];
                if (node.parentId) {
                    arr[map[node.parentId]].children.push(node);
                } else {
                    roots.push(node);
                }
            }

            return roots;
        }

        function menuTreeToMenuArray(tree) {
            var items = [];
            function readNodes(nodes, parentNode) {
                nodes.forEach(function (node, i) {
                    var parentId = (parentNode) ? parentNode.menuId : null;
                    var displayOrder = i;
                    var item = { menuId: node.menuId, menuName: node.menuName, parentMenuId: parentId, menuLevel: displayOrder };
                    items.push(item);
                    if (node.children.length > 0) {
                        readNodes(node.children, node);
                    }
                });
            }
            readNodes(tree);
            return items;
        }

        vm.toggle = function (scope) {
            scope.toggle();
        };

        vm.QueryMenuName = function (id) {
            initCatalogMenuList(id);
            CatalogmenuService.QueryMenuName(id).then(function (result) {
                vm.catalogID = result.data;

                var isValidParentMenuId = $scope.getPublishedMenuList(vm.allCatalogMenuList).some(function (item) {
                    return item.menuId === vm.catalogID.parentMenuId;
                });

                if (!isValidParentMenuId) {
                    vm.catalogID.parentMenuId = vm.allCatalogMenuList[0].menuId;
                }

                vm.isCreate = false;
                $("#messageModal").modal('show');
            });
        };

        $scope.getMenuName = function (menuId) {
            var foundMenu = vm.originalAllCatalogMenuList.find(function (item) {
                return item.menuId == menuId;
            });

            if (menuId == undefined) {
                menuName = '-';
            } else if (foundMenu == null) {
                menuName = `(無該上層資訊:${menuId})`;
            } else {
                menuName = foundMenu.menuName;
            }

            return menuName;
        }

        $scope.getPublishedMenuList = function (menuList) {
            return menuList.filter(function (item) {
                return item.isPublished == true;
            });
        };

        $scope.getIsPublishedChildrenMenuCount = function (childrenMenuList) {
            if (childrenMenuList == undefined) {
                return 0;
            }

            var validList = $scope.getPublishedMenuList(childrenMenuList);

            return validList ? validList.length : 0;
        }

        $scope.previewImage = function () {
            var fileInput = document.querySelector('input[type=file]');
            var file = fileInput.files[0];

            if (file) {
                var reader = new FileReader();

                reader.onload = function (e) {
                    $timeout(function () {
                        vm.catalogID.imageUrl = e.target.result;
                    });
                };

                reader.readAsDataURL(file);
            } else {
                $timeout(function () {
                    vm.catalogID.imageUrl = null;
                });
            }
        };

        vm.saveMenuSort = function () {
            var menuArray = menuTreeToMenuArray(vm.originalAllCatalogMenuItemTree);

            CatalogmenuService.UpdateMenuSort(menuArray)
                .then(function (result) {
                    if (result.data.success) {
                        vm.Query();
                        $("#menuSortModal").modal('hide');
                        toastr.success(result.data.message);
                    }
                }).catch(function (response) {
                    toastr.error(response.data.message);
                });
        };

        vm.edit = function (id) {
            //防呆判斷
            var err = "";

            var catalogID = {
                menuName: vm.catalogID.menuName,
                isPublished: vm.catalogID.isPublished,
                parentMenuId: vm.catalogID.parentMenuId,
                imageFile: vm.catalogID.imageFile
            };

            if (!catalogID.menuName) {
                err += "請輸入館別名稱\n";
            }

            if (!id && !catalogID.imageFile) {
                err += "請上傳圖片\n";
            }

            if (err.length !== 0) {
                toastr.error(err);
                return;
            }

            if (id) {
                catalogID.Id = id;
            }

            var formData = objectToFormData(catalogID);

            CatalogmenuService.Update(formData).then(function (result) {
                if (result.data.success) {
                    $("#messageModal").modal('hide');
                    toastr.success(result.data.message);
                    vm.Query();
                }
            }).catch(function (response) {
                toastr.error(response.data.message);
            });
        };

        function objectToFormData(obj) {
            var formData = new FormData();

            for (var key in obj) {
                if (obj.hasOwnProperty(key)) {
                    formData.append(key, obj[key]);
                }
            }

            return formData;
        }

        function initCatalogMenuList(excludeId) {
            CatalogmenuService.getAllCatalogMenu().then(function (result) {
                console.log("GetAllCatalogMenu", result.data)
                vm.originalAllCatalogMenuList = result.data;
                vm.allCatalogMenuList = vm.originalAllCatalogMenuList.filter(item => item.menuId != excludeId);
                vm.allCatalogMenuList.unshift({ menuId: null, menuName: '(無上層)', isPublished: true });
            })
        }

        vm.export = function () {
            toastr.success('等待檔案下載');

            CatalogmenuService.exportData(currentParam)
                .then(function (response) {
                    //console.log(response)
                    if (response.headers('Content-Type') === 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet') {
                        var blob = new Blob([response.data], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
                        var downloadLink = angular.element('<a></a>');
                        downloadLink.attr('href', window.URL.createObjectURL(blob));
                        downloadLink.attr('download', '館別資料匯出.xlsx');
                        downloadLink[0].click();

                        toastr.success("館別資料匯出成功");
                    }
                    else {
                        toastr.error("查詢結果無資料匯出");
                    }
                    
                })
                .catch(function () {
                    toastr.error('館別資料匯出，發生錯誤');
                })

        }

        async function init() {
            vm.functionId = 4;
            await authService.checkPermission(vm.functionId).then(function (hasPermission) {
                vm.isPrivileged = hasPermission;
                if (vm.isPrivileged) {
                    vm.Query();
                }
            });
        }
        init();
    }
})();
