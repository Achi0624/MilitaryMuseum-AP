/*global angular, confirm*/
(function () {
    angular
        .module('simplAdmin.physicalChannel')
        .controller('PhysicalChannelFormCtrl', ['$stateParams', 'physicalChannelService', 'userService', 'authService', PhysicalChannelFormCtrl]);
    function PhysicalChannelFormCtrl($stateParams, physicalChannelService, userService, authService) {
        var vm = this;
        vm.id = $stateParams.id;
        vm.title = vm.id == null ? '新增門市' : '編輯門市';
        vm.pcTypes = [];
        vm.areas = [];
        vm.serviceItems = [];
        vm.data = {};
        vm.measureData = {};
        vm.locations = [];
        vm.opens = [];
        vm.measureDataShow = false;
        vm.cityList = [];
        vm.userIp = ""
        vm.queryPhysicalChannel = () => {
            vm.querySystemValue();
            if (vm.id != null) {
                physicalChannelService.queryPhysicalChannel(vm.id).then(function (result) {
                    vm.data = result.data;
                    //console.log(vm.data)

                    vm.measureData = result.data.measureData;
                    vm.locations = result.data.locations;
                    vm.opens = result.data.opens;
                    vm.measureDataShow = vm.data.serviceItem2;
                    if (vm.opens.length == 0) {
                        vm.initOpens();
                    }
                });
            } else {
                physicalChannelService.create().then(function (result) {
                    vm.data = result.data.data;
                    //vm.data.pC_Type = 1;
                    vm.measureData = result.data.measureData;
                });
                vm.initOpens();
            }
        };

        vm.save = () => {
            var errMsg = "";
            var emailReg = /^([\w-\.]+@([\w-]+\.)+[\w-]{2,4})?$/;
            var mobileReg = /^09[0-8]{1}[0-9]{1}[0-9]{1}\d{5}$/;
            var phoneReg = /^(\(\d{2,3}\)|\d{2,3})[-]?\d{3,4}[-]?\d{4}$/;
            var telephoneReg = /^09\d{2}-?\d{3}-?\d{3}$/;
            var openTimeReg = /[0-9]{2}:[0-9]{2}$/;
            console.log(vm.data);

            if (vm.data.storeNo == "" || vm.data.storeNo == null) {
                errMsg += '請輸入門市編號\n';
            }
            if (vm.data.pC_Name == "" || vm.data.pC_Name == null) {
                errMsg += '請輸入門市名稱\n';
            }
            if (vm.data.cityId == "" || vm.data.cityId == null) {
                errMsg += '請選擇縣市\n';
            }
            if (vm.data.pC_Type == "" || vm.data.pC_Type == null) {
                errMsg += '請選擇通路類型\n';
            }
            //if (vm.data.address == "" || vm.data.address == null) {
            //    errMsg += '請輸入地址\n';
            //}
            //if (vm.data.phone == "" || vm.data.phone == null) {
            //    errMsg += '請輸入電話\n';
            //}
            if (vm.data.phone != null && vm.data.phone.length > 0 && !(phoneReg.test(vm.data.phone) || telephoneReg.test(vm.data.phone))) {
                errMsg += '電話格式錯誤\n';
            }

            $("#serviceItems").find('input[type=checkbox]').each(function () {
                vm.data[$(this).attr('id')] = $(this).prop('checked');
            })

            vm.opens.forEach(open => {
                if (open.status) {
                    if (open.openingTime == '') {
                        errMsg += '請輸入營業日' + open.openWeek + '開始時間\n';
                    }
                    if (open.closingTime == '') {
                        errMsg += '請輸入營業日' + open.openWeek + '結束時間\n';
                    }
                }
                if (open.openingTime != null && open.openingTime.length > 0 && !openTimeReg.test(open.openingTime)) {
                    errMsg += '營業日' + open.openWeek + '開始時間格式錯誤，例:09:00\n';
                }
                if (open.closingTime != null && open.closingTime.length > 0 && !openTimeReg.test(open.closingTime)) {
                    errMsg += '營業日' + open.openWeek + '結束時間格式錯誤，例:20:00\n';
                }
            });
            if (errMsg) {
                alert(errMsg);
                return;
            }
            var fromObj = {};
            vm.data.id = vm.id;
            fromObj['data'] = vm.data;
            fromObj.data.userIp = vm.userIp;
            fromObj['measureData'] = vm.measureData;
            fromObj['locations'] = vm.locations;
            fromObj['opens'] = vm.opens;

            physicalChannelService.edit(fromObj).then(function (result) {
                console.log(result);
                alert(result.data.message);
                if (result.data.success) {
                    if (vm.id != null) {
                        location.reload();
                    } else {
                        vm.goBack();
                    }
                }
            })
                .catch(function (response) {
                    toastr.error(response.data.message);
                });
        };

        vm.querySystemValue = () => {
            physicalChannelService.querySystemValue().then(function (result) {
                vm.pcTypes = result.data.pcTypes;
                vm.areas = result.data.areas;
                vm.serviceItems = result.data.serviceItems;
            });
        };

        vm.showMeasureData = (item) => {
            if (item != null && item.value == 'serviceItem2') {
                vm.measureDataShow = $("#" + item.value).prop("checked");
            }
        };
        vm.addLocation = () => {
            var location = {
                'pcId': vm.id,
                'name': '',
                'address': ''
            };
            vm.locations.push(location)
        };
        vm.initOpens = () => {
            for (var i = 0; i < 7; i++) {
                vm.opens.push({
                    'openWeek': i + 1,
                    'openingTime': '',
                    'closingTime': '',
                    'status': false
                });
            }
        };
        vm.delLocation = (idx) => {
            vm.locations.splice(idx, 1);
        };
        vm.goBack = () => {
            history.go(-1);
        };

        async function init() {
            vm.functionId = 20;
            await authService.checkPermission(vm.functionId).then(function (hasPermission) {
                vm.isPrivileged = hasPermission;
                if (vm.isPrivileged) {

                    vm.queryPhysicalChannel();
                    getCityList();
                    userService.getUserIp().then(function (response) {
                        vm.userIp = response.data.ip;
                    });
                }
            });

        }
        init();
        function getCityList() {
            physicalChannelService.getCityList()
                .then(function (result) {
                    vm.cityList = result.data;
                });
        }
    }
})();
