/*global angular, confirm*/
(function () {
    angular
        .module('simplAdmin.physicalChannel')
        .controller('PhysicalChannelListCtrl', ['physicalChannelService', PhysicalChannelListCtrl]); 
    function PhysicalChannelListCtrl(physicalChannelService) {
        var vm = this;
        vm.pcTypes = [];
        vm.areas = [];
        vm.dataList = [];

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
            queryObj['PcType'] = $("#pcType").val();
            queryObj['PcName'] = $("#pcName").val();
            queryObj['Area'] = $("#area").val();
            physicalChannelService.query(queryObj).then(function (result) {
                vm.dataList = result.data;
            });
        }
        vm.querySystemValue = function () {
            physicalChannelService.querySystemValue().then(function (result) {
                vm.pcTypes = result.data.physicalChannel;
            });
        };
        vm.getPhysicalChannels();
    }
})();
