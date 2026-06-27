/*global angular, confirm*/
(function () {
    angular
        .module('simplAdmin.physicalChannel')
        .controller('PhysicalChannelListCtrl', ['physicalChannelService', 'authService', PhysicalChannelListCtrl]); 
    function PhysicalChannelListCtrl(physicalChannelService, authService) {
        var vm = this;
        vm.pcTypes = [];
        vm.areas = [];
        vm.dataList = [];
        vm.cityList = [];

        vm.getPhysicalChannels = function () {
            physicalChannelService.getPhysicalChannels().then(function (result) {
                vm.dataList = result.data.dataList;
                vm.pcTypes = result.data.pcTypes;
                vm.areas = result.data.areas;
                if (vm.dataList.length > 0) {
                    vm.dataList.forEach(item => {
                        vm.pcTypes.forEach(type => {
                            if (type.value == item.pC_Type) {
                                item['pC_Type'] = type.name;
                                return;
                            }
                        })
                    })
                }
            });
        };
        vm.query = function () {
            var queryObj = {};
            queryObj['CityId'] = parseInt($("#city").val());
            queryObj['PcStoreNo'] = $("#pcStoreNo").val().trim();
            queryObj['PcName'] = $("#pcName").val().trim();
            queryObj['PcStatus'] = parseInt($("#pcStatus").val());
            queryObj['ServiceItem2'] = -1;
            queryObj['PcType'] = $("#pcType").val().trim();

            physicalChannelService.query(queryObj).then(function (result) {
                vm.dataList = result.data;
            });
        }
        vm.querySystemValue = function () {
            physicalChannelService.querySystemValue().then(function (result) {
                vm.pcTypes = result.data.pcTypes;
            });
        };

        function getCityList() {
            physicalChannelService.getCityList()
                .then(function (result) {
                    vm.cityList = result.data;
            });
        }

        vm.cityIdToName =  function(cityId) {
            var result = vm.cityList.find(function (item) {
                return item.id == cityId;
            });

            return result ? result.name : cityId
        }

        vm.pcTypeToName = function (pcType) {
            var result = vm.pcTypes.find(function (item) {
                return item.value == pcType;
            });

            return result ? result.name : pcType
        }

        async function init() {
            vm.functionId = 20;

            vm.querySystemValue();
            await authService.checkPermission(vm.functionId).then(function (hasPermission) {
                vm.isPrivileged = hasPermission;
                if (vm.isPrivileged) {
                    getCityList();
                    vm.query();
                }
            });
        }
        init();
    }
})();
