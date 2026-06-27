/*global angular, jQuery*/
(function ($) {
    angular
        .module('simplAdmin.catalog')
        .controller('ProductFormCtrl', ['$sce', '$state', '$timeout', '$stateParams', '$http', '$scope', 'categoryService', 'productService', 'summerNoteService', 'brandService', 'orderConverter', 'authService', 'userService', ProductFormCtrl]);

    function ProductFormCtrl($sce, $state, $timeout, $stateParams, $http, $scope, categoryService, productService, summerNoteService, brandService, orderConverter, authService, userService) {
        var vm = this;

        vm.orderConverter = orderConverter;
        // declare shoreDescription and description for summernote
        vm.product = { shortDescription: '', description: '', specification: '', isPublished: true, price: 0, isCallForPricing: false, isAllowToOrder: true };
        vm.product.categoryIds = [];
        vm.product.options = [];
        vm.product.variations = [];
        vm.product.attributes = [];
        vm.product.relatedProducts = [];
        vm.product.crossSellProducts = [];
        vm.categories = [];
        vm.thumbnailImage = null;
        vm.productImages = [];
        vm.productDocuments = [];
        vm.options = [];
        vm.productTemplates = [];
        vm.addingOption = null;
        vm.attributes = [];
        vm.addingAttribute = null;
        vm.productId = $stateParams.id;
        vm.isEditMode = vm.productId > 0;
        vm.addingVariation = { price: 0 };
        vm.brands = [];
        vm.taxClasses = [];
        vm.productHistoryDocuments = [];//20230807 生產履歷
        vm.productFileViewModels = [];
        vm.imageFile = null;
        vm.editImage = {};
        vm.previewImageUrl = null;
        vm.fileDisplayPlace = 0;
        vm.isShowUpdateMenuButton = false;
        vm.isDeleting = false;

        vm.datePickerSpecialPriceStart = {};
        vm.datePickerSpecialPriceEnd = {};

        vm.lowerMenuList = [];
        vm.mainMenuId = 0;

        vm.updateSlug = function () {
            vm.product.slug = slugify(vm.product.name);
        };

        vm.openCalendar = function (e, picker) {
            vm[picker].open = true;
        };

        vm.shortDescUpload = function (files) {
            summerNoteService.upload(files[0])
                .then(function (response) {
                    $(vm.shortDescEditor).summernote('insertImage', response.data);
                });
        };

        vm.descUpload = function (files) {
            summerNoteService.upload(files[0])
                .then(function (response) {
                    $(vm.descEditor).summernote('insertImage', response.data);
                });
        };

        vm.specUpload = function (files) {
            summerNoteService.upload(files[0])
                .then(function (response) {
                    $(vm.specEditor).summernote('insertImage', response.data);
                });
        };

        vm.addOption = function addOption() {
            onModifyOption(function() {
                vm.addingOption.values = [];
                vm.addingOption.displayType = "text";
                var index = vm.options.indexOf(vm.addingOption);
                vm.product.options.push(vm.addingOption);
                vm.options.splice(index, 1);
                vm.addingOption = null;
            });
        };

        vm.deleteOption = function deleteOption(option) {
            onModifyOption(function() {
                var index = vm.product.options.indexOf(option);
                vm.product.options.splice(index, 1);
                vm.options.push(option);
            });
        };

        function onModifyOption(callback) {
            if (vm.product.variations.length === 0) {
                callback();
                return;
            }

            bootbox.confirm('Add or remove option will clear all existing variations. Are you sure you want to do this?', function (result) {
                if (result) {
                    $timeout(function () {
                        vm.product.variations = [];
                        callback();
                    }, 1);
                }
            });
        }

        vm.newOptionValue = function (chip) {
            return {
                key: chip,
                value: ''
            };
        };

        vm.generateOptionCombination = function generateOptionCombination() {
            var maxIndexOption = vm.product.options.length - 1;
            vm.product.variations = [];

            function getItemValue(item) {
                return item.value;
            }

            function helper(arr, optionIndex) {
                var j, l, variation, optionCombinations, optionValue;

                for (j = 0, l = vm.product.options[optionIndex].values.length; j < l; j = j + 1) {
                    optionCombinations = arr.slice(0);
                    optionValue = {
                        optionName: vm.product.options[optionIndex].name,
                        optionId: vm.product.options[optionIndex].id,
                        value: vm.product.options[optionIndex].values[j].key,
                        sortIndex : optionIndex
                    };
                    optionCombinations.push(optionValue);

                    if (optionIndex === maxIndexOption) {
                        variation = {
                            name: vm.product.name + ' ' + optionCombinations.map(getItemValue).join(' '),
                            normalizedName : optionCombinations.map(getItemValue).join('-'),
                            optionCombinations: optionCombinations,
                            price: vm.product.price,
                            oldPrice: vm.product.oldPrice
                        };
                        vm.product.variations.push(variation);
                    } else {
                        helper(optionCombinations, optionIndex + 1);
                    }
                }
            }

            helper([], 0);
        };

        vm.deleteVariation = function deleteVariation(variation) {
            var index = vm.product.variations.indexOf(variation);
            vm.product.variations.splice(index, 1);
        };

        vm.removeImage = function removeImage(media) {
            var index = vm.product.productImages.indexOf(media);
            vm.product.productImages.splice(index, 1);
            vm.product.deletedMediaIds.push(media.id);
        };

        vm.removeDocument = function removeDocument(media) {
            var index = vm.product.productDocuments.indexOf(media);
            vm.product.productDocuments.splice(index, 1);
            vm.product.deletedMediaIds.push(media.id);
        };

        vm.removeProductHistoryDocument = function removeProductHistoryDocument(media) {
            var index = vm.product.productHistoryDocuments.indexOf(media);
            vm.product.productHistoryDocuments.splice(index, 1);
            vm.product.deletedMediaIds.push(media.id);
        };

        vm.isAddVariationFormValid = function () {
            var i;
            if (isNaN(vm.addingVariation.price) || vm.addingVariation.price === '') {
                return false;
            }

            for (i = 0; i < vm.product.options.length; i = i + 1) {
                if (!vm.addingVariation[vm.product.options[i].name]) {
                    return false;
                }
            }

            return true;
        };

        vm.addVariation = function addVariation() {
            var variation,
                optionCombinations = [];

            vm.product.options.forEach(function (option, index) {
                var optionValue = {
                    optionName: option.name,
                    optionId: option.id,
                    value: vm.addingVariation[option.name],
                    sortIndex: index
                };
                optionCombinations.push(optionValue);
            });

            variation = {
                name: vm.product.name + ' ' + optionCombinations.map(function (item) {
                    return item.value;
                }).join(' '),
                normalizedName : optionCombinations.map(function (item) {
                    return item.value;
                }).join('-'),
                optionCombinations: optionCombinations,
                price: vm.addingVariation.price || vm.product.price,
                oldPrice: vm.addingVariation.oldPrice || vm.product.oldPrice,
                sku: vm.addingVariation.sku,
                gtin: vm.addingVariation.gtin
            };

            if (!vm.product.variations.find(function (item) { return item.name === variation.name; })) {
                vm.product.variations.push(variation);
                vm.addingVariation = { price: vm.product.price, oldPrice: vm.product.oldPrice };
            } else {
                toastr.error('The ' + variation.name + ' has been existing');
            }
        };

        // TODO look for a more concise way
        vm.applyTemplate = function applyTemplate() {
            var template, i, index, workingAttr,
                nonTemplateAttrs = [];

            productService.getProductTemplate(vm.product.template.id).then(function (response) {
                template = response.data;

                for (i = 0; i < template.attributes.length; i = i + 1) {
                    workingAttr = vm.product.attributes.find(function (item) { return item && item.id === template.attributes[i].id; });
                    if (workingAttr) {
                        continue;
                    }
                    workingAttr = vm.attributes.find(function (item) { return item && item.id === template.attributes[i].id; });
                    index = vm.attributes.indexOf(workingAttr);
                    vm.attributes.splice(index, 1);
                    vm.product.attributes.push(workingAttr);
                }

                for (i = 0; i < vm.product.attributes.length; i = i + 1) {
                    workingAttr = template.attributes.find(function (item) { return item && item.id === vm.product.attributes[i].id; });
                    if (!workingAttr) {
                        nonTemplateAttrs.push(vm.product.attributes[i]);
                    }
                }

                for (i = 0; i < nonTemplateAttrs.length; i = i + 1) {
                    workingAttr = vm.product.attributes.find(function (item) { return item && item.id === nonTemplateAttrs[i].id; });
                    index = vm.product.attributes.indexOf(workingAttr);
                    vm.product.attributes.splice(index, 1);
                    vm.attributes.push(workingAttr);
                }
            });
        };

        vm.addAttribute = function addAttribute() {
            var index = vm.attributes.indexOf(vm.addingAttribute);
            vm.product.attributes.push(vm.addingAttribute);
            vm.attributes.splice(index, 1);
            vm.addingAttribute = null;
        };

        vm.deleteAttribute = function deleteAttribute(attribute) {
            var index = vm.product.attributes.indexOf(attribute);
            vm.product.attributes.splice(index, 1);
            vm.attributes.push(attribute);
        };

        vm.toggleCategories = function toggleCategories(categoryId) {
            var index = vm.product.categoryIds.indexOf(categoryId);
            if (index > -1) {
                vm.product.categoryIds.splice(index, 1);
                var childCategoryIds = getChildCategoryIds(categoryId);
                childCategoryIds.forEach(function spliceChildCategory(childCategoryId) {
                    index = vm.product.categoryIds.indexOf(childCategoryId);
                    if (index > -1) {
                        vm.product.categoryIds.splice(index, 1);
                    }
                });
            } else {
                vm.product.categoryIds.push(categoryId);
                var category = vm.categories.find(function (item) { return item.id === categoryId; });
                if (category) {
                    var parentCategoryIds = getParentCategoryIds(category.parentId);
                    parentCategoryIds.forEach(function pushParentCategory(parentCategoryId) {
                        if (vm.product.categoryIds.indexOf(parentCategoryId) < 0) {
                            vm.product.categoryIds.push(parentCategoryId);
                        }
                    });
                }
            }
        };

        vm.filterAddedOptionValue = function filterAddedOptionValue(item) {
            if (vm.product.options.length > 1) {
                return true;
            }
            var optionValueAdded = false;
            vm.product.variations.forEach(function (variation) {
                var optionValues = variation.optionCombinations.map(function (item) {
                    return item.value;
                });
                if (optionValues.indexOf(item) > -1) {
                    optionValueAdded = true;
                }
            });

            return !optionValueAdded;
        };

        vm.save = function save() {
            var promise;

            // ng-upload will post null as text
            vm.product.taxClassId = vm.product.taxClassId === null ? '' : vm.product.taxClassId;
            vm.product.brandId = vm.product.brandId === null ? '' : vm.product.brandId;
            vm.product.oldPrice = vm.product.oldPrice === null ? '' : vm.product.oldPrice;
            vm.product.specialPrice = vm.product.specialPrice === null ? '' : vm.product.specialPrice;
            vm.product.specialPriceStart = vm.product.specialPriceStart === null ? '' : vm.product.specialPriceStart;
            vm.product.specialPriceEnd = vm.product.specialPriceEnd === null ? '' : vm.product.specialPriceEnd;
            vm.product.sku = vm.product.sku === null ? '' : vm.product.sku;
            vm.product.gtin = vm.product.gtin === null ? '' : vm.product.gtin;
            vm.product.metaTitle = vm.product.metaTitle === null ? '' : vm.product.metaTitle;
            vm.product.metaKeywords = vm.product.metaKeywords === null ? '' : vm.product.metaKeywords;
            vm.product.metaDescription = vm.product.metaDescription === null ? '' : vm.product.metaDescription;
            vm.product.materialNumber = vm.product.materialNumber === null ? '' : vm.product.materialNumber;

            vm.product.variations.forEach(function (item) {
                item.oldPrice = item.oldPrice === null ? '' : item.oldPrice;
                item.sku = item.sku === null ? '' : item.sku;
                item.gtin = item.gtin === null ? '' : item.gtin;
            });

            vm.product.options.forEach(function (item) {
                item.values.forEach(function (val) {
                    val.display = val.display === null ? '' : val.display;
                });
            });

            if (vm.isEditMode) { //判斷編輯模式與否，並傳值到productService
                promise = productService.editProduct(vm.product, vm.thumbnailImage, vm.productImages, vm.productDocuments, vm.productHistoryDocuments);
            } else {
                promise = productService.createProduct(vm.product, vm.thumbnailImage, vm.productImages, vm.productDocuments, vm.productHistoryDocuments);
            }

            promise.then(function (result) {
                    $state.go('product');
                })
                .catch(function (response) {
                    var error = response.data;
                    vm.validationErrors = [];
                    if (error && angular.isObject(error)) {
                        for (var key in error) {
                            vm.validationErrors.push(error[key][0]);
                        }
                    } else {
                        vm.validationErrors.push('Could not add product.');
                    }
                });
        };

        function getProduct() {
            productService.getProduct($stateParams.id).then(function (result) {
                var i, index, optionIds, attributeIds;
                vm.product = result.data;
                console.log("getProduct", vm.product);
                vm.mainMenuId = vm.product.mainMenuId;
                vm.productFileViewModels = vm.product.productFileViewModels;
                optionIds = vm.options.map(function (item) { return item.id; });
                for (i = 0; i < vm.product.options.length; i = i + 1) {
                    index = optionIds.indexOf(vm.product.options[i].id);
                    optionIds.splice(index, 1);
                    vm.options.splice(index, 1);
                }

                attributeIds = vm.attributes.map(function (item) { return item.id; });
                for (i = 0; i < vm.product.attributes.length; i = i + 1) {
                    index = attributeIds.indexOf(vm.product.attributes[i].id);
                    attributeIds.splice(index, 1);
                    vm.attributes.splice(index, 1);
                }

                if (vm.product.specialPriceStart) {
                    vm.product.specialPriceStart = new Date(vm.product.specialPriceStart);
                }
                if (vm.product.specialPriceEnd) {
                    vm.product.specialPriceEnd = new Date(vm.product.specialPriceEnd);
                }
                vm.mainMenuId = vm.product.mainMenuId;

            });
        }

        function getCategories() {
            categoryService.getCategories().then(function (result) {
                vm.categories = result.data;
            });
        }

        function getProductOptions() {
            productService.getProductOptions().then(function (result) {
                vm.options = result.data;
            });
        }

        function getProductTemplates() {
            productService.getProductTemplates().then(function (result) {
                vm.productTemplates = result.data;
            });
        }

        function getAttributes() {
            productService.getProductAttrs().then(function (result) {
                vm.attributes = result.data;
            });
        }

        function getBrands() {
            brandService.getBrands().then(function (result) {
                vm.brands = result.data;
            });
        }

        function getTaxClasses() {
            productService.getTaxClasses().then(function (result) {
                vm.taxClasses = result.data;
            });
        }

        function getDefaultTaxClass() {
            productService.getDefaultTaxClass().then(function (result) {
                if (result.data) {
                    vm.product.taxClassId = result.data.id;
                }
            });
        }

        vm.queryUserPrivilegeDetail = function () {
            userService.queryUserPrivilegeDetail()
                .then(function (result) {
                    if (result.data.success) {
                        vm.isShowUpdateMenuButton = result.data.data.some(function (item) {
                            return item.functionDetailId === 8
                        })
                    } else {
                        alert(result.data.message);
                    }
                })
                .catch(function (response) {
                    toastr.error('後台取得使用者權限明細，發生錯誤');
                });
        }

        async function init() {
            vm.functionId = 3;
            await authService.checkPermission(vm.functionId).then(function (hasPermission) {
                vm.isPrivileged = hasPermission;
                if (vm.isPrivileged) {
                    if (vm.isEditMode) {
                        getProduct();
                    }
                    else {
                        getDefaultTaxClass();
                    }
                    vm.queryUserPrivilegeDetail();
                    vm.getLowerMenuList();
                    getProductOptions();
                    getProductTemplates();
                    getAttributes();
                    getCategories();
                    getBrands();
                    getTaxClasses();
                }
            });
        }

        function getParentCategoryIds(categoryId) {
            if (!categoryId) {
                return [];
            }
            var category = vm.categories.find(function (item) { return item.id === categoryId; });

            return category ? [category.id].concat(getParentCategoryIds(category.parentId)) : []; 
        }

        function getChildCategoryIds(categoryId) {
            if (!categoryId) {
                return [];
            }
            var result = [];
            var queue = [];
            queue.push(categoryId);
            while (queue.length > 0) {
                var current = queue.shift();
                result.push(current);
                var childCategories = vm.categories.filter(function (item) { return item.parentId === current; });
                childCategories.forEach(function pushChildCategoryToTheQueue(childCategory) {
                    queue.push(childCategory.id);
                });
            }

            return result;
        }
        vm.trustedHtml = function (html) {
            return $sce.trustAsHtml(html);
        };

        $scope.triggerFileInput = function () {
            document.getElementById('catalog-image-file').click();
        };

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

        vm.openEdit = function (image) {
            vm.editImage = image;
            vm.previewImageUrl = image.fileName;
            vm.imageFile = null;
            $("#ImageModal").modal('show');
        };

        vm.openAdd = function (fileDisplayPlace) {
            vm.fileDisplayPlace = fileDisplayPlace;
            vm.imageFile = null;
            vm.previewImageUrl = null;
            $("#ImageAddModal").modal('show');
        };

        vm.SaveFile = function SaveFile(fileId) {
            vm.param = new FormData();

            vm.param.append('FileId', fileId);

            if (vm.imageFile) {
                vm.param.append('ProductFile', vm.imageFile);
            }

            productService.editProductFile(vm.param)
                .then(function (response) {
                    if (response.data.success) {
                        toastr.success(response.data.message)
                    } else {
                        toastr.error(response.data.message)
                    }

                    getProduct();
                    $("#ImageModal").modal('hide');
                })
        }

        vm.DeleteFile = function DeleteFile(fileId) {
            vm.isDeleting = true; 
            bootbox.confirm('請確認是否要刪除此圖片', function (result) {
                if (result) {
                    productService.deleteFile(fileId)
                        .then(function (response) {
                            if (response.data.success) {
                                toastr.success(response.data.message)
                            } else {
                                toastr.error(response.data.message)
                            }

                            getProduct();
                            $("#ImageModal").modal('hide');
                        })
                        .finally(function () {
                            $timeout(function () {
                                vm.isDeleting = false; 
                            }, 0);
                        });
                } else {
                    $timeout(function () {
                        vm.isDeleting = false;
                    }, 0);                }
            });
        }

        vm.SaveAddFile = function SaveAddFile() {
            vm.param = new FormData();

            vm.param.append('ProductId', vm.productId);
            vm.param.append('FileDisplayPlace', vm.fileDisplayPlace);
            if (vm.imageFile) vm.param.append('ProductFile', vm.imageFile);

            productService.addProductFile(vm.param)
                .then(function (response) {
                    if (response.data.success) {
                        toastr.success(response.data.message)
                    } else {
                        toastr.error(response.data.message)
                    }

                    getProduct();
                    $("#ImageAddModal").modal('hide');
                });
        }

        $scope.previewImage = function (index) {
            var fileInput = null;

            if (index == 0) {
                fileInput = document.getElementById('edit-image-file');
            } else {
                fileInput = document.getElementById('add-image-file');
            }
            
            var file = fileInput.files[0];
            
            if (file) {
                var reader = new FileReader();

                reader.onload = function (e) {
                    $timeout(function () {
                        vm.previewImageUrl = e.target.result;
                    });
                };

                reader.readAsDataURL(file);
            } else {
                $timeout(function () {
                    vm.previewImageUrl = null;
                });
            }
        };

        vm.openUpdateMenu = function () {
            vm.mainMenuId = vm.product.mainMenuId;
            $("#updateMenuModal").modal('show');
        };

        vm.getLowerMenuList = function () {
            productService.getLowerMenu().then(function (result) {
                vm.lowerMenuList = result.data;
            });
        }

        vm.SaveMenu = function ()
        {
            var param = {
                BarCode: vm.product.barCode,
                MenuId: vm.mainMenuId 
            };
            productService.updateProductMainMenuId(param)
                .then(function (response) {
                    if (response.data.success) {
                        toastr.success(response.data.message)
                    } else {
                        toastr.error(response.data.message)
                    }

                    $("#updateMenuModal").modal('hide');
                    getProduct();
                });
        }

        init();
    }
})(jQuery);
