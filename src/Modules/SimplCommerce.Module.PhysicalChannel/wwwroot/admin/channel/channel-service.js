/*global angular*/
(function () {
    angular
        .module('simplAdmin.physicalChannel')
        .factory('physicalChannelService', ['$http', physicalChannelService]);

    function physicalChannelService($http) {
        var service = {
            query: query,
            edit: edit,
            create: create,
            getPhysicalChannels: getPhysicalChannels,
            querySystemValue: querySystemValue,
            queryPhysicalChannel: queryPhysicalChannel,
            getCityList: getCityList
        };

        var cityListPromise;

        return service;

        function querySystemValue() {
            return $http.post('api/physical-channel/querySystemValue');
        }

        function getPhysicalChannels() {
            return $http.get('api/physical-channel');
        }

        function query(queryObj) {
            return $http.post('api/physical-channel/query', queryObj);
        }

        function getCityList() {
            if (!cityListPromise || cityListPromise?.$$state?.value?.data) {
                cityListPromise = $http.get('api/physical-channel/city-list');
                return cityListPromise;
            }

            return cityListPromise;
        }

        function queryPhysicalChannel(id) {
            return $http.post('api/physical-channel/queryPhysicalChannel/' + id);
        }

        function create() {
            return $http.post('api/physical-channel/create');
        }

        function edit(obj) {
            return $http.put('api/physical-channel', obj);
        }
    
        function deleteCasePredefinedMessage(message) {
            return $http.delete('api/physical-channe/' + message.id, null);
        }
    }
})();
