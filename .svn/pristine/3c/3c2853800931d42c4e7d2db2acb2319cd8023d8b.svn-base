/*global angular, confirm*/
(function () {
    angular
        .module('simplAdmin.physicalChannel')
        .controller('PhysicalChannelFormCtrl', ['$stateParams', 'physicalChannelService', PhysicalChannelFormCtrl]); 
    function PhysicalChannelFormCtrl($stateParams, physicalChannelService) {
        var vm = this;
        vm.id = $stateParams.id;
        vm.title = vm.id == null ? '新增實體通路' : '編輯實體通路';
        vm.pcTypes = [];
        vm.areas = [];
        vm.serviceItems = [];
        vm.data = {};
        vm.measureData = {};
        vm.locations = [];
        vm.opens = [];
        vm.measureDataShow = false;

        vm.queryPhysicalChannel = () => {
            vm.querySystemValue();
            if (vm.id != null) {
                physicalChannelService.queryPhysicalChannel(vm.id).then(function (result) {
                    vm.data = result.data;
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
                    vm.measureData = result.data.measureData;
                });
                vm.initOpens();
            }
        };

        vm.save = () => {
            var errMsg = "";
            var emailReg = /^([\w-\.]+@([\w-]+\.)+[\w-]{2,4})?$/;
            var mobileReg = /^09[0-8]{1}[0-9]{1}[0-9]{1}\d{5}$/;
            var phoneReg = /^\d{2,3}\d{3,4}\d{4}$/;
            var openTimeReg = /[0-9]{2}:[0-9]{2}$/;
            if (vm.data.pC_Name == "") {
                errMsg += '請輸入通路名稱\n';
            }
            if (vm.data.pC_Type == "") {
                errMsg += '請選擇通路類型\n';
            }
            if (vm.data.area == "") {
                errMsg += '請選擇地區\n';
            }

            if (vm.data.phone != null && vm.data.phone.length > 0 && !phoneReg.test(vm.data.phone)) {
                errMsg += '市話格式錯誤\n';
            }

            if (vm.data.contactEmail != null && vm.data.contactEmail.length > 0 && !emailReg.test(vm.data.contactEmail)) {
                errMsg += 'Email格式錯誤\n';
            }


            if (vm.data.contactCellPhone != null && vm.data.contactCellPhone.length > 0 && !mobileReg.test(vm.data.contactCellPhone)) {
                errMsg += '聯絡人電話格式錯誤\n';
            }
            
            $("#serviceItems").find('input[type=checkbox]').each(function () {
                vm.data[$(this).attr('id')] = $(this).prop('checked');
            })
          
            if (vm.data.serviceItem2) {
                if (vm.measureData.contactPerson == null || vm.measureData.contactPerson == "") {
                    errMsg += '請輸入量身資訊-聯絡人姓名\n';
                }
                console.log("量身資訊-聯絡人手機:" + vm.measureData.contactCellPhone);
                if (vm.measureData.contactCellPhone == null || vm.measureData.contactCellPhone == "") {
                    errMsg += '請輸入量身資訊-聯絡人手機\n';
                } else {
                    vm.measureData.contactCellPhone = String(vm.measureData.contactCellPhone);
                    if (!mobileReg.test(vm.measureData.contactCellPhone)) {
                        errMsg += '量身資訊-聯絡人手機格式錯誤\n';
                    }
                }
                if (vm.measureData.contactEmail == null || vm.measureData.contactEmail == "") {
                    errMsg += '請輸入量身資訊-聯絡人Email\n';
                } else {
                    if (!emailReg.test(vm.measureData.contactEmail)) {
                        errMsg += '量身資訊-聯絡人Email格式錯誤\n';
                    }
                }
                if (vm.locations.length > 0) {
                    var idx = 1;
                    vm.locations.forEach(loc => {
                        if (loc.name == '') {
                            errMsg += '請輸入項次' + idx + '量身地點別名\n';
                        }
                        if (loc.address == '') {
                            errMsg += '請輸入項次' + idx + '量身地點聯絡地址\n';
                        }
                        idx++;
                    });
                }
            }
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
            fromObj['measureData'] = vm.measureData;
            fromObj['locations'] = vm.locations;
            fromObj['opens'] = vm.opens;
            physicalChannelService.edit(fromObj).then(function (result) {
                alert(result.data.message)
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

        vm.querySystemValue =  ()=> {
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
        vm.queryPhysicalChannel();
    }
})();
