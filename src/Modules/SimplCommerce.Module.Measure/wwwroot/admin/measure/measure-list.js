/*global angular, confirm*/
(function () {
    angular
        .module('simplAdmin.measure')
        .controller('MeasureListCtrl', ['measureService', 'physicalChannelService', 'authService', MeasureListCtrl]);

    function MeasureListCtrl(measureService, physicalChannelService, authService) {
        var vm = this;
        vm.pcTypes = [];
        vm.areas = [];
        vm.cityList = [];
        //vm.getMeasures = function () {
        //    measureService.getMeasures().then(function (result) {
        //        vm.dataList = result.data.dataList;
        //        vm.pcTypes = result.data.pcTypes;
        //        vm.areas = result.data.areas;
        //        if (vm.dataList.length > 0) {
        //            vm.dataList.forEach(item => {
        //                vm.pcTypes.forEach(type => {
        //                    if (type.value == item.pcType) {
        //                        item.pcType = type.name;
        //                        return;
        //                    }
        //                })

        //            })
        //        }
        //    })
        //}
        vm.query = function () {
            var queryObj = {};
            queryObj['CityId'] = parseInt($("#city").val());
            queryObj['PcStoreNo'] = $("#pcStoreNo").val().trim();
            queryObj['PcName'] = $("#pcName").val().trim();
            queryObj['PcStatus'] = parseInt($("#pcStatus").val());
            queryObj['ServiceItem2'] = parseInt($("#serviceItem2").val());
            queryObj['PcType'] = $("#pcType").val().trim();

            physicalChannelService.query(queryObj).then(function (result) {
                vm.dataList = result.data;
            });
        }
        /*vm.getMeasures();*/

        vm.querySystemValue = function () {
            physicalChannelService.querySystemValue().then(function (result) {
                vm.pcTypes = result.data.pcTypes;
            });
        };

        vm.cityIdToName = function (cityId) {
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

        function getCityList() {
            physicalChannelService.getCityList()
                .then(function (result) {
                    vm.cityList = result.data;
                });
        }
        init();
        async function init() {
            vm.functionId = 21;
            vm.querySystemValue();
            await authService.checkPermission(vm.functionId).then(function (hasPermission) {
                vm.isPrivileged = hasPermission;
                if (vm.isPrivileged) {
                    getCityList();
                    vm.query();
                }
            });
        }
    }
})();
