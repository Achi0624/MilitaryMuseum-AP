/*global angular, confirm*/
(function () {
    angular
        .module('simplAdmin.core')
        .controller('WidgetInstanceListCtrl', ['$scope', '$sce', 'widgetService', 'productService', 'CatalogmenuService', 'authService', WidgetInstanceListCtrl]);

    function WidgetInstanceListCtrl($scope, $sce, widgetService, productService, CatalogmenuService, authService) {
        var vm = this;
        vm.widgets = [];
        vm.widgetInstances = [];
        vm.widgetFiles = [];
        vm.widgetFilesSort = [];
        vm.data = {};
        vm.ReplyModel = new FormData();
        /*類別、圖片、開始時間、結束時間*/
        vm.widgetId = "";
        vm.imageFile = null;
        vm.publishStart = new Date();
        vm.publishEnd = new Date();
        vm.isPublicShow = false;
        vm.widgetFileId = 0;
        vm.linkUrl = "";
        //vm.sort = 0;
        vm.fileWidth = 0;
        vm.fileHeight = 0;

        vm.allProductList = [];
        vm.releasedProductList = [];

        vm.allCatalogMenuList = [];
        vm.releasedCatalogMenuList = [];

        vm.pickPublishStart = {};
        vm.pickPublishEnd = {};

        vm.functionId = 11;
        vm.isChangeImg = false;

        vm.deleteWidgetFile = function deleteWidgetFile(widgetFile) {
            var obj = {
                message: `確定要刪除 ${widgetFile.image} ?`,
                buttons: {
                    confirm: {
                        label: '確定',
                        className: 'btn-success'
                    },
                    cancel: {
                        label: '取消',
                        className: 'btn-danger'
                    }
                },
                callback: function (result) {
                    if (result) {
                        widgetService.deleteWidgetFile(widgetFile.id)
                            .then(function (result) {
                                widgetService.updateWidgetInstances(widgetFile.widgetId)
                                    .then(function () {
                                        getWidgetFiles();
                                        toastr.success(`${widgetFile.image} 已刪除`);
                                    })
                                    .catch(function (response) {
                                        toastr.error("updateWidgetInstances 更新失敗");
                                    })
                            })
                            .catch(function (response) {
                                toastr.error(response.data.error);
                            });
                    }
                }
            };

            bootbox.confirm(obj);
        };

        vm.openEditModal = function openEditModal(file) {
            var widgetType = vm.widgetInstances[$scope.activeTab - 1].widgetType;

            vm.widgetFileId = file.id;
            //vm.sort = file.sort;
            vm.widgetId = widgetType;
            vm.publishStart = new Date(file.publishStartTime);
            vm.publishEnd = new Date(file.publishEndTime);
            vm.linkUrl = file.linkUrl;
            vm.imageFile = null;
            vm.isPublicShow = file.isPublicShow;
            fileSizeDefault(widgetType);

            $('#editModal').modal('show');
        }

        vm.openAddModal = function openAddModal() {
            var widgetType = vm.widgetInstances[$scope.activeTab - 1].widgetType;

            var now = new Date();

            vm.publishStart = now;
            vm.publishEnd = now;
            vm.publishStartTime = now;
            vm.publishEndTime = now;
            vm.widgetId = widgetType;
            vm.linkUrl = '';
            //vm.sort = 0;
            vm.imageFile = null;
            fileSizeDefault(widgetType);

            $('#AddModal').modal('show');
        }

        vm.openInternalLinkModal = function openInternalLinkModal() {
            initProductList();
            initCatalogMenuList();

            $scope.selectedTargetType = 'product'
        }

        vm.getSelectedTargetItem = function getSelectedTargetItem() {
            var targetUrl = `#/${$scope.selectedTargetType}/${$scope.selectedTargetItem}`;

            vm.linkUrl = targetUrl;

            $('#pickInternalLinkModal').modal('hide');
        }

        vm.openCalendar = function (e, picker) {
            vm[picker].open = true;
        };

        vm.editWidgetFile = function editWidgetFile() {
            vm.ReplyModel = new FormData();

            vm.ReplyModel.append('WidgetId', vm.widgetId);
            vm.ReplyModel.append('LinkUrl', vm.linkUrl);
            //vm.ReplyModel.append('Sort', vm.sort);
            if (vm.isChangeImg &&vm.imageFile == null) {
                alert('圖片未上傳。');
                return;
            }

            if (vm.imageFile) {
                vm.ReplyModel.append('WidgetFile', vm.imageFile);
            }
            if (vm.publishStart) {
                vm.ReplyModel.append('PublishStartTime', vm.publishStart.toISOString());
            }
            if (vm.publishEnd) {
                vm.ReplyModel.append('PublishEndTime', vm.publishEnd.toISOString());
            }
            if (vm.isPublicShow) {
                vm.ReplyModel.append('IsPublicShow', vm.isPublicShow);
            }

            widgetService.updateWidgetFile(vm.widgetFileId, vm.ReplyModel)
                .then(function (response) {
                    if (response.data.Success) {
                        widgetService.updateWidgetInstances(vm.widgetId)
                            .then(function () {
                                toastr.success("更新成功");
                                getWidgetFiles();
                            })
                            .catch(function (response) {
                                toastr.error("updateWidgetInstances 更新失敗");
                            })
                    } else {
                        toastr.error(response.data.Message, "更新失敗");
                    }
                    
                })
                .catch(function (response) {
                    toastr.error("updateWidgetFile 更新失敗");
                })

            $('#editModal').modal('hide');
        }

        vm.AddWidgetFile = function AddWidgetFile() {
            vm.ReplyModel = new FormData();

            vm.ReplyModel.append('WidgetId', vm.widgetId);
            vm.ReplyModel.append('LinkUrl', vm.linkUrl);
            //vm.ReplyModel.append('Sort', vm.sort);
            if (vm.imageFile == null) {
                alert('圖片未上傳。');
                return;
            }
            if (vm.imageFile) {
                vm.ReplyModel.append('WidgetFile', vm.imageFile);
            }
            if (vm.publishStart) {
                vm.ReplyModel.append('PublishStartTime', vm.publishStart.toISOString());
            }
            if (vm.publishEnd) {
                vm.ReplyModel.append('PublishEndTime', vm.publishEnd.toISOString());
            }
            if (vm.isPublicShow) {
                vm.ReplyModel.append('IsPublicShow', vm.isPublicShow);
            }

            widgetService.addWidgetFile(vm.ReplyModel)
                .then(function (response) {
                    if (response.data.Success) {
                        widgetService.updateWidgetInstances(vm.widgetId)
                            .then(function () {
                                toastr.success("新增成功");
                                getWidgetFiles();
                            })
                            .catch(function (response) {
                                toastr.error("updateWidgetInstances 新增失敗");
                            })
                    } else {
                        toastr.error("AddWidgetFile 新增失敗", response.data.Message);
                    }
                })
                .catch(function (response) {
                    toastr.error("AddWidgetFile 新增失敗", response.data.Message);
                })

            $('#AddModal').modal('hide');
        }

        function getWidgets() {
            widgetService.getWidgets().then(function (result) {
                vm.widgets = result.data;
            });
        }

        function getWidgetInstances() {
            widgetService.getWidgetInstances().then(function (result) {
                var widgetIdList = ['FirstContent',
                    'FirstCarousel',
                    'SecondContent',
                    'SecondCarousel',
                    'ContentBeforeFooter',
                    'FirstAds',
                    'BrandSale',
                    'FrontContent',
                    'LoginLogo',
                    'SearchBarLogo']

                vm.widgetInstances = result.data.filter(function (data) {
                    var isMatch = widgetIdList.includes(data.widgetType)
                    return isMatch;
                });
            });
        }

        function getWidgetFiles() {
            widgetService.getWidgetFile().then(function (result) {
                vm.widgetFiles = result.data.WidgetFile;
                console.log("getWidgetFiles:", vm.widgetFiles);
            })
        }

        function initProductList() {
            productService.getAllProductList().then(function (result) {
                vm.allProductList = result.data;
                vm.releasedProductList = result.data.filter((value) => (value.isPublished == true && value.isVisibleIndividually == true));
            })
        }

        function initCatalogMenuList() {
            CatalogmenuService.getAllCatalogMenu().then(function (result) {
                vm.allCatalogMenuList = result.data;
                vm.releasedCatalogMenuList = result.data.filter((value) => (value.isPublished == true));
            })
        }

        $scope.convertToInternalLinkDescription = function (linkUrl) {
            var p = '/product/';
            var c = '/category/';

            if (linkUrl.startsWith(p)) {
                var id = linkUrl.replace(p, '')
                var result = vm.allProductList.find(item => item.id == id);
                var theName = (result?.metaTitle || result?.name);

                if (theName) {
                    linkUrl =`${linkUrl}<br>(${theName})`
                }
            } else if (linkUrl.startsWith(c)) {
                var id = linkUrl.replace(c, '')
                var result = vm.allCatalogMenuList.find(item => item.menuId == id);
                var theName = (result?.menuName);

                if (theName) {
                    linkUrl = `${linkUrl}<br>(${theName})`
                }
            }

            return linkUrl;
        }

        $scope.productFilter = function (item) {
            var keywordLower = ($scope.filterKeyword || '').toLowerCase();

            if ($scope.filterKeyword != undefined) {
                return (item?.name?.toLowerCase().includes(keywordLower)
                    || item?.metaTitle?.toLowerCase().includes(keywordLower)
                    || item?.barCode?.toLowerCase().includes(keywordLower));
            }

            return true;
        };

        $scope.catalogMenuFilter = function (item) {
            var keywordLower = ($scope.filterKeyword || '').toLowerCase();

            if ($scope.filterKeyword != undefined) {
                return item?.menuName?.toLowerCase().includes(keywordLower);
            }

            return true;
        };

        $scope.placeholder = function () {
            if ($scope.selectedTargetType == 'product') {
                return '篩選 (BarCode, 產品名稱)';
            } else if ($scope.selectedTargetType == 'category') {
                return '篩選 (館別名稱)';
            }
        };

        $scope.htmlContent = function (value) {
            return $sce.trustAsHtml(value);
        }; 

        function disallowMultipleSelections() {
            $('#target-data').on('change', function () {
                // 阻止多選
                if ($(this).val() && $(this).val().length > 1) {
                    $(this).val([$(this).val().pop()]);
                }
            });
        }

        function fileSizeDefault(id) {
            switch (id) {
                case "FirstContent":
                    vm.fileWidth = 1024;
                    vm.fileHeight = 157;
                    break;
                case "FirstCarousel":
                    vm.fileWidth = 900;
                    vm.fileHeight = 400;
                    break;
                case "SecondContent":
                    vm.fileWidth = 1024;
                    vm.fileHeight = 157;
                    break;
                case "SecondCarousel":
                    vm.fileWidth = 900;
                    vm.fileHeight = 400;
                    break;
                case "ContentBeforeFooter":
                    vm.fileWidth = 392;
                    vm.fileHeight = 190;
                    break;
                case "FirstAds":
                    vm.fileWidth = 240;
                    vm.fileHeight = 240;
                    break;
                case "BrandSale":
                    vm.fileWidth = 406;
                    vm.fileHeight = 175;
                    break;
                case "FrontContent":
                    vm.fileWidth = 800;
                    vm.fileHeight = 1200;
                    break;
            }
        }

        // #region 排序

        function getWidgetFileByWidgetId() {
            vm.widgetId = vm.widgetInstances[$scope.activeTab - 1].widgetType;

            widgetService.getWidgetFileByWidgetId(vm.widgetId).then(function (result) {
                vm.widgetFilesSort = result.data.WidgetFile;
                //console.log("widgetFilesSort:", vm.widgetFilesSort);
            })
        }

        vm.openWidgetFilesSortModal = function () {
            vm.widgetId = vm.widgetInstances[$scope.activeTab - 1].widgetType;

            widgetService.getWidgetFileByWidgetId(vm.widgetId).then(function (result) {
                vm.widgetFilesSort = result.data.WidgetFile;
                //console.log("widgetFilesSort:", vm.widgetFilesSort);

                vm.originalAllCatalogMenuItemTree = menuArrayToMenuTree(vm.widgetFilesSort);
                //console.log("widgetFileSortModal", vm.originalAllCatalogMenuItemTree);
                $("#widgetFileSortModal").modal('show');
            })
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
            }
            return roots;
        }

        function menuTreeToMenuArray(tree) {
            var items = [];
            function readNodes(nodes) {
                nodes.forEach(function (node, i) {
                    var displayOrder = i + 1;
                    var item = { widgetFileId: node.id, sort: displayOrder };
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

            widgetService.SaveWidgetFileSort(menuArray)
                .then(function (result) {
                    if (result.data.success) {
                        console.log("SaveWidgetFileSort", result.data);

                        widgetService.updateWidgetInstances(vm.widgetId)
                            .then(function (res) {
                                console.log("updateWidgetInstances", res.data);    
                                //toastr.success(result.data.message);
                                toastr.success("更新成功");
                            })
                            .catch(function (response) {
                                toastr.error("updateWidgetInstances 更新失敗");
                            })

                        getWidgetFiles();
                        getWidgetFileByWidgetId();
                        $("#widgetFileSortModal").modal('hide');
                        
                    }
                }).catch(function (response) {
                    toastr.error(response.data.message);
                });
        };

        // #endregion

        async function init() {
            await authService.checkPermission(vm.functionId).then(function (hasPermission) {
                vm.isPrivileged = hasPermission;
                if (vm.isPrivileged) {
                    getWidgets();
                    getWidgetInstances();
                    getWidgetFiles();
                    initProductList();
                    initCatalogMenuList();
                    disallowMultipleSelections();
                }
            });
        }

        init();
    }
})();
