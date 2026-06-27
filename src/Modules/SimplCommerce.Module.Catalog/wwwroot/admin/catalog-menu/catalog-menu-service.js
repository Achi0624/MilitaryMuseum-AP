/*global angular*/
(function () {
    angular
        .module('simplAdmin.catalog')
        .factory('CatalogmenuService', ['$http', CatalogmenuService]);

    function CatalogmenuService($http) {
        var service = {
            GetCatalog: GetCatalog,
            Update: Update,
            Delete: Delete,
            Query: Query,
            QueryMenuName: QueryMenuName,
            GetCatalogDetail: GetCatalogDetail,
            getAllCatalogMenu: getAllCatalogMenu,
            UpdateMenuSort: UpdateMenuSort,
            Remove: Remove,
            Add: Add,
            UpdateMenuProductSort: UpdateMenuProductSort,
            exportData, exportData
        };
        return service;

        function GetCatalog() {
            return $http.get('/api/Catalog/GetCatalog');
        }

        function Update(catalogID) {
            return $http.post('/api/Catalog/update', catalogID, {
                headers: {
                    'Content-Type': undefined
                }
            });
        }
        function Delete(form) {
            return $http.delete('/api/Catalog/Delete', form)
        }
        function Query(catalogquery) {
            return $http.post('/api/Catalog/query', catalogquery);
        }
        function QueryMenuName(id) {
            return $http.get('/api/Catalog/queryCatalogMenu/' + id)
        }
        function GetCatalogDetail(queryParam) {
            return $http.post('/api/Catalog/GetCatalogDetail', queryParam)
        }

        function getAllCatalogMenu() {
            return $http.get('api/Catalog/all-catalog-menu-list');
        }

        function UpdateMenuSort(data) {
            return $http.post('/api/Catalog/update-menu-sort', data)
        }

        function Remove(data) {
            return $http.post('/api/Catalog/Remove-Menu-Product-Combination', data)
        }

        function Add(data) {
            return $http.post('/api/Catalog/Add-Menu-Product-Combination', data)
        }

        function UpdateMenuProductSort(data) {
            return $http.post('/api/Catalog/update-menu-product-sort', data)
        }

        function exportData(param) {
            return $http.post('/api/Catalog/BgExportMenu', param, { responseType: 'arraybuffer' });
        }
    }
})();
