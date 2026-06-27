/*global angular*/
(function () {
    angular
        .module('simplAdmin.core')
        .factory('widgetService', ['$http', widgetService]);

    function widgetService($http) {
        var service = {
            getWidgets: getWidgets,
            getWidgetInstances: getWidgetInstances,
            deleteWidgetFile: deleteWidgetFile,
            getWidgetFile: getWidgetFile,
            updateWidgetFile: updateWidgetFile,
            updateWidgetInstances: updateWidgetInstances,
            addWidgetFile: addWidgetFile,
            getWidgetFileByWidgetId: getWidgetFileByWidgetId,
            SaveWidgetFileSort: SaveWidgetFileSort,
        };
        return service;

        function getWidgets() {
            return $http.get('api/widgets');
        }

        function getWidgetInstances() {
            return $http.get('api/widget-instances');
        }

        function getWidgetFile() {
            return $http.get('api/widget-instances/getWidgetFile');
        }

        function updateWidgetFile(id, Reply) {
            return $http.post('api/widget-instances/updateWidgetFile/' + id, Reply, {
                headers: {
                    'Content-Type': undefined
                }
            });
        }

        function addWidgetFile(Reply) {
            return $http.post('api/widget-instances/addWidgetFile', Reply, {
                headers: {
                    'Content-Type': undefined
                }
            });
        }

        function updateWidgetInstances(id) {
            return $http.post('api/widget-instances/updateWidgetInstances/' + id, {
                headers: {
                    'Content-Type': undefined
                }
            });
        }

        function deleteWidgetFile(id) {
            return $http.delete('api/widget-instances/widget-file/' + id);
        }

        function getWidgetFileByWidgetId(widgetId) {
            return $http.get('api/widget-instances/GetWidgetFileByWidgetId?widgetId=' + widgetId);
        }

        function SaveWidgetFileSort(data) {
            return $http.post('api/widget-instances/SaveWidgetFileSort', data)
        }
    }
})();
