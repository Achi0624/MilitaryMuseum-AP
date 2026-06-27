/*global angular*/
(function () {
    angular
        .module('simplAdmin.catalog')
        .factory('productService', ['$http', 'Upload', productService]);

    function productService($http, Upload) {
        var service = {
            quickSearchProducts: quickSearchProducts,
            getProducts: getProducts,
            createProduct: createProduct,
            editProduct: editProduct,
            getProductAttrs: getProductAttrs,
            getProductTemplates: getProductTemplates,
            getProductTemplate: getProductTemplate,
            getProductOptions: getProductOptions,
            getProduct: getProduct,
            changeStatus: changeStatus,
            deleteProduct: deleteProduct,
            getTaxClasses: getTaxClasses,
            getDefaultTaxClass: getDefaultTaxClass,
            getProductTranslation: getProductTranslation,
            editProductTranslation: editProductTranslation,
            productQueryList: productQueryList,
            getAllProductList: getAllProductList,
            getCategoryList: getCategoryList,
            editProductFile: editProductFile,
            addProductFile: addProductFile,
            deleteFile: deleteFile,
            getProductAllowedSaleTypeList: getProductAllowedSaleTypeList,
            uploadPriceFile: uploadPriceFile,
            uploadMenuFile: uploadMenuFile,
            getLowerMenu: getLowerMenu,
            updateProductMainMenuId: updateProductMainMenuId,
            exportProductList: exportProductList

        };
        return service;

        function quickSearchProducts(name) {
            return $http.get('api/products/quick-search?name=' + name);
        }

        function getProduct(id) {
            return $http.get('api/products/' + id);
        }

        function getProductAttrs() {
            return $http.get('api/product-attributes');
        }

        function getProductTemplates() {
            return $http.get('api/product-templates');
        }

        function getProductTemplate(id) {
            return $http.get('api/product-templates/' + id);
        }

        function getProductOptions() {
            return $http.get('api/product-options');
        }

        function getProducts(params) {
            return $http.post('api/products/grid', params);
        }

        function createProduct(product, thumbnailImage, productImages, productDocuments, productHistoryDocuments) {
            return Upload.upload({
                url: 'api/products',
                data: {
                    product: product,
                    thumbnailImage: thumbnailImage,
                    productImages: productImages,
                    productDocuments: productDocuments,
                    productHistoryDocuments: productHistoryDocuments
                }
            });
        }

        function editProduct(product, thumbnailImage, productImages, productDocuments, productHistoryDocuments) {
            return Upload.upload({
                url: 'api/products/' + product.id,
                method: 'PUT',
                data: {
                    product: product,
                    thumbnailImage: thumbnailImage,
                    productImages: productImages,
                    productDocuments: productDocuments,
                    productHistoryDocuments: productHistoryDocuments
                }
            });
        }

        function changeStatus(product) {
            return $http.post('api/products/change-status/' + product.id, null);
        }

        function deleteProduct(product) {
            return $http.delete('api/products/' + product.id, null);
        }

        function getTaxClasses() {
            return $http.get('api/tax-classes');
        }

        function getDefaultTaxClass() {
            return $http.get('api/tax-classes/default');
        }

        function getProductTranslation(id, culture) {
            return $http.get('api/product-translations/' + id + '?culture=' + culture);
        }

        function editProductTranslation(id, culture, model) {
            return $http.put('api/product-translations/' + id + '?culture=' + culture, model);
        }
        function productQueryList(params) {
            return $http.post('api/products/product/queryList', params);
        }

        function getAllProductList() {
            return $http.get('api/products/all-product-list');
        }

        function getCategoryList() {
            return $http.get('api/products/getCategoryList');
        } 

        function editProductFile(params) {
            return $http.post('api/products/EditProductFile', params, {
                headers: {
                    'Content-Type': undefined
                }
            });
        }

        function addProductFile(params) {
            return $http.post('api/products/AddProductFile', params, {
                headers: {
                    'Content-Type': undefined
                }
            });
        }

        function deleteFile(fileId) {
            return $http.post('api/products/DeleteProductFile/' + fileId);
        }
        function getProductAllowedSaleTypeList() {
            return $http.get('api/products/productAllowedSaletypeList');
        } 

        function uploadPriceFile(file) {
            var formData = new FormData();
            formData.append('file', file);

            return $http.post('api/products/importPriceExcel', formData, {
                transformRequest: angular.identity,
                headers: { 'Content-Type': undefined },
                responseType: 'arraybuffer'
            });
        }

        function uploadMenuFile(file) {
            var formData = new FormData();
            formData.append('file', file);

            return $http.post('api/products/importMenuExcel', formData, {
                transformRequest: angular.identity,
                headers: { 'Content-Type': undefined },
                responseType: 'arraybuffer'
            });
        }

        function getLowerMenu() {
            return $http.get('api/products/lowerMenuList');
        } 

        function updateProductMainMenuId(params) {
            return $http.post('api/products/updateProductMainMenuId', params);
        }

        function exportProductList(params) {
            return $http.post('api/products/exportProductList', params, { responseType: 'arraybuffer' });
        }
    }
})();
