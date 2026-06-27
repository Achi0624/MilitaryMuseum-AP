(function () {
    angular
        .module('simplAdmin.catalog')
        .controller('CatalogMenuNoticeCtrl', ['$scope', '$stateParams', 'CatalogmenuService', 'productService', 'authService', CatalogMenuNoticeCtrl]);

    function CatalogMenuNoticeCtrl($scope, $stateParams, CatalogmenuService, productService, authService) {
        var vm = this;
        vm.id = $stateParams.id;
        vm.catalogID = {};
        //vm.Category = [];
        vm.Product = [];
        vm.ProductFilterResult = [];
        vm.selectedItems = [];

        vm.Query = function () {
            var queryParam = {
                isPublished: parseInt($('#isPublished').val().trim())
            };

            var isPublished = null;
            switch (queryParam.isPublished) {
                case 1:
                    isPublished = true;
                    break;
                case 2:
                    isPublished = false;
                    break;
                default:
                    isPublished = null;
                    break;
            }

            vm.FilterCatalogDetail(isPublished);
        };

        vm.QueryMenuName = function () {
            CatalogmenuService.QueryMenuName(vm.id).then(function (result) {
                vm.catalogID = result.data;
            });
        };

        vm.GetCatalogDetail = function () {

        }

        vm.FilterCatalogDetail = function (isPublished) {
            var queryParam = {
                menuId: vm.id
            };

            CatalogmenuService.GetCatalogDetail(queryParam).then(function (result) {
                //vm.Category = result.data.data.categoryList;
                vm.Product = result.data.data.productList;
                vm.ProductFilterResult = vm.Product.filter(function (item) {
                    if (item.isVisibleIndividually) {
                        if ((isPublished == null)
                            || (item.isPublished == isPublished)) {
                            return true;
                        }
                    }
                });
            });
        }

        vm.Remove = function (product) {
            bootbox.confirm('確定要刪除: ' + simplUtil.escapeHtml(product.name), function (result) {
                if (result) {
                    var param = {
                        menuId: vm.id,
                        productId: product.id
                    }

                    CatalogmenuService.Remove(param)
                        .then(function (result) {
                            console.log(result.data);
                            vm.Query();
                            toastr.success(product.name + ' has been deleted');
                        })
                        .catch(function (response) {
                            toastr.error(response.data.error);
                        });
                }
            });
        };

        // #region 新增商品
        vm.openInternalLinkModal = function openInternalLinkModal() {
            initProductList();
            //initCatalogMenuList();

            $scope.selectedTargetType = 'product'
        }

        function initProductList() {
            productService.getAllProductList().then(function (result) {
                vm.allProductList = result.data;
                vm.releasedProductList = result.data.filter((value) => (value.isPublished == true && value.isVisibleIndividually == true));
            })
        }

        vm.AddMenuProductCombination = function AddMenuProductCombination() {
            console.log(vm.selectedItems);
            //$('#pickInternalLinkModal').modal('hide');
            var param = {
                menuId: vm.id,
                productIds: vm.selectedItems
            }

            CatalogmenuService.Add(param)
                .then(function (result) {
                    console.log(result.data);
                    vm.Query();
                    toastr.success('新增商品成功');
                })
                .catch(function (response) {
                    toastr.error(response.data.error);
                });
        }

        vm.updateSelectedItems = function (item) {
            if (item.selected) {
                vm.selectedItems.push(item.id);
            } else {
                var index = vm.selectedItems.indexOf(item.id);
                if (index > -1) {
                    vm.selectedItems.splice(index, 1);
                }
            }
        };
        // #endregion

        // #region 排序
        
        vm.openMenuSortModal = function () {
            vm.Query();

            //vm.Product.forEach(function (item) {
            //    item.children = [];
            //    // 使用 split 分割字符串
            //    const parts = item.menuName.split(" >> ");
            //    // 獲取最後資料
            //    const lastPart = parts[parts.length - 1];

            //    item.menuName = lastPart;
            //});

            vm.originalAllCatalogMenuItemTree = menuArrayToMenuTree(vm.Product);
            console.log("openMenuSortModal", vm.originalAllCatalogMenuItemTree);
            $("#menuSortModal").modal('show');
        };

        function menuArrayToMenuTree(arr) {
            var i, node,
                map = {}, roots = [];

            for (i = 0; i < arr.length; i += 1) {
                map[arr[i].productId] = i;
            }

            for (i = 0; i < arr.length; i += 1) {
                node = arr[i];
                roots.push(node);
                //if (node.parentId) {
                //    arr[map[node.parentId]].children.push(node);
                //} else {
                //    roots.push(node);
                //}
            }
            return roots;
        }

        function menuTreeToMenuArray(tree) {
            var items = [];
            function readNodes(nodes) {
                nodes.forEach(function (node, i) {
                    var displayOrder = i + 1;
                    var item = { productId: node.id, sort: displayOrder };
                    items.push(item);
                });
            }
            readNodes(tree);
            return items;
        }

        vm.toggle = function (scope) {
            scope.toggle();
        };

        vm.saveMenuSort = function () {
            var menuArray = menuTreeToMenuArray(vm.originalAllCatalogMenuItemTree);
            var queryParam = {
                menuId: vm.id,
                updateMenuProductSorts: menuArray
            };

            CatalogmenuService.UpdateMenuProductSort(queryParam)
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

        // #endregion

        $scope.productFilter = function (item) {
            var keywordLower = ($scope.filterKeyword || '').toLowerCase();

            if ($scope.filterKeyword != undefined) {
                return (item?.name?.toLowerCase().includes(keywordLower)
                    || item?.metaTitle?.toLowerCase().includes(keywordLower)
                    || item?.barCode?.toLowerCase().includes(keywordLower));
            }

            return true;
        };

        async function init() {
            vm.functionId = 4;
            await authService.checkPermission(vm.functionId).then(function (hasPermission) {
                vm.isPrivileged = hasPermission;
                if (vm.isPrivileged) {
                    vm.QueryMenuName();
                    vm.Query();
                }
            });
        }
        init();
            }
})();
