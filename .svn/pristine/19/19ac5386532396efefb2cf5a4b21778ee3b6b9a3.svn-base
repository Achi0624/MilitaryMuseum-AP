/*global angular, confirm*/

(function () {
    angular
        .module('simplAdmin.measure')
        .controller('MeasureCalCtrl', ['$stateParams', 'measureService', 'authService', MeasureCalCtrl]);

    function MeasureCalCtrl($stateParams, measureService, authService) {
        var vm = this;
        vm.pcId = $stateParams.id;
        vm.pcmml = [];
        vm.locations = [];
        vm.pcTypes = [];
        isCreate = true;
        vm.datePickerPublishStart = {};
        vm.datePickerPublishEnd = {};
        vm.timePickerPublishStart = {};
        vm.timePickerPublishEnd = {};
        vm.timeLocation = [];
        vm.temp = {};


        var calendarEl = document.getElementById('calendar');
        var calendar = new FullCalendar.Calendar(calendarEl, {
            initialView: 'dayGridMonth',
            locale: 'zh-tw',
            customButtons: {
                createButton: {
                    text: '批次新增',
                    click: function () {
                        vm.temp = {};
                        vm.timeLocation = [];
                        vm.temp.startTime = new Date('1911/01/01 08:00:00')
                        vm.temp.endTime = new Date('1911/01/01 08:00:00')

                        $("#createModal").modal('show');
                    }
                },
                deleteButton: {
                    text: '批次刪除',
                    click: function () {
                        vm.temp = {};
                        vm.timeLocation = [];
                        vm.temp.startTime = new Date('1911/01/01 08:00:00')
                        vm.temp.endTime = new Date('1911/01/01 08:00:00')

                        $("#deleteModal").modal('show');
                    }
                },
            },
            headerToolbar: {
                left: 'prev,next today',
                center: 'title',
                right: 'createButton deleteButton'
            },
            buttonText: {
                today: '今天',
            },
            timeFormat: 'HH:mm',
            events: function (info, successCallback, failureCallback) {
                vm.getMeasure = function () {
                    measureService.getMeasure(vm.pcId).then(function (result) {
                        vm.dataList = result.data.rsList;
                        vm.pc = result.data.pc;
                        vm.locations = result.data.pc.locations;
                        //vm.pcmml = result.data.pcmmlList;
                        vm.pcTypes = result.data.pcTypes;
                        if (vm.pc.pC_Type != 3) {
                            $('#location').css('display', 'none');
                        }
                        vm.pcTypes.forEach(type => {
                            if (type.value == vm.pc.pC_Type) {
                                vm.pc.pC_TypeName = type.name;
                                return;
                            }
                        })
                        var events = [];
                        vm.dataList.forEach(item => {
                            var startDate = new Date(item.date);
                            var year = startDate.getFullYear();
                            var month = startDate.getMonth() + 1;
                            var day = startDate.getDate();
                            var rsDate = year + '/' + month + '/' + day;
                            var startTime = new Date(item.startTime);
                            var sHour = startTime.getHours();
                            var sMinute = startTime.getMinutes();
                            var sTime = sHour.toString().padStart(2, '0') + ':' + sMinute.toString().padStart(2, '0');
                            var endTime = new Date(item.endTime);
                            var eHour = endTime.getHours();
                            var eMinute = endTime.getMinutes();
                            var eTime = eHour.toString().padStart(2, '0') + ':' + eMinute.toString().padStart(2, '0');
                            events.push({
                                id: item.id,
                                title: sTime + ' - ' + eTime + '  ( ' +item.reservationQty+' / '+ item.maximumQty + '人 )',
                                start: new Date(rsDate),
                                allDay: true,
                                backgroundColor: item.reservationQty !== 0 ? '#F64662' : ' #32C5FF',
                                borderColor: item.reservationQty !== 0 ? '#F64662' : ' #32C5FF'

                            });
                        });
                        successCallback(events);
                    });
                }
                vm.getMeasure();
            },
            eventClick: function (info) {
                var id = info.event.id;
                measureService.queryRs(id)
                    .then(function (result) {
                        vm.item = result.data.rsList[0];
                        var startDate = new Date(vm.item.date);
                        var year = startDate.getFullYear();
                        var month = startDate.getMonth() + 1;
                        var day = startDate.getDate();
                        var rsDate = year + '/' + month.toString().padStart(2, '0') + '/' + day.toString().padStart(2, '0');
                        var startTime = new Date(vm.item.startTime);
                        var sHour = startTime.getHours();
                        var sMinute = startTime.getMinutes();
                        var sTime = sHour.toString().padStart(2, '0') + ':' + sMinute.toString().padStart(2, '0');
                        var endTime = new Date(vm.item.endTime);
                        var eHour = endTime.getHours();
                        var eMinute = endTime.getMinutes();
                        var eTime = eHour.toString().padStart(2, '0') + ':' + eMinute.toString().padStart(2, '0');
                        var sDateTime = new Date(rsDate + ' ' + sTime);
                        var eDateTime = new Date(rsDate + ' ' + eTime);
                        //vm.pmml = result.data.pcmmlList;
                        $('#StartDate1').html(rsDate);
                        $('#ReservationQty').html(vm.item.reservationQty + ' 人');
                        vm.item.startTime = sDateTime;
                        vm.item.endTime = eDateTime;
                        vm.orderNoList = result.data.orderNoList;

                        $("#editModal").modal('show');
                    })
                    .catch(function (response) {
                        toastr.error(response.data.error);
                    });
            }
        });
        calendar.render();

        vm.timePickerPublishStart = {
            buttonBar: {
                show: true,
                now: {
                    show: true,
                    text: '現在'
                },
                today: { show: false },
                clear: { show: false },
                date: { show: false },
                time: { show: false },
                close: {
                    show: true,
                    text: '關閉'
                },
                cancel: { show: false },
            }
        };

        vm.timePickerPublishEnd = {
            buttonBar: {
                show: true,
                now: {
                    show: true,
                    text: '現在'
                },
                today: { show: false },
                clear: { show: false },
                date: { show: false },
                time: { show: false },
                close: {
                    show: true,
                    text: '關閉'
                },
                cancel: { show: false },
            }
        };

        vm.datePickerPublishStart = {
            buttonBar: {
                show: true,
                today: {
                    show: true,
                    text: '今天'
                },
                now: { show: false },
                clear: { show: false },
                date: { show: false },
                time: { show: false },
                close: {
                    show: true,
                    text: '關閉'
                },
                cancel: { show: false },
            }
        };
        vm.datePickerPublishEnd = {
            buttonBar: {
                show: true,
                today: {
                    show: true,
                    text: '今天'
                },
                now: { show: false },
                clear: { show: false },
                date: { show: false },
                time: { show: false },
                close: {
                    show: true,
                    text: '關閉'
                },
                cancel: { show: false },
            }
        };

        vm.openCalendar = function (e, picker) {
            vm[picker].open = true;
        };

        vm.deleteMeasure = function () {
            bootbox.confirm('請確認是否要刪除此時段', function (result) {
                var id = $('#rsId').val();
                if (result) {
                    
                    measureService.deleteMeasure(id)
                        .then(function (result) {
                            if (result.data.success) {
                                $("#editModal").modal('hide');
                                toastr.success('已刪除量身時段');
                                calendar.refetchEvents();
                            } else {
                                toastr.error(result.data.message);
                            }
                            
                        })
                        .catch(function (response) {
                            toastr.error(response.data.error);
                        });
                }
            });
        };

        vm.batchDeleteMeasure = function () {
            if ($('#StartDate2').val() == "") {
                alert("請選擇開始日期");
                return;
            }
            var startDate = $('#StartDate2').val();
            if ($('#EndDate2').val() == "") {
                alert("請選擇結束日期");
                return;
            }
            var endDate = $('#EndDate2').val();

            if (startDate > endDate) {
                alert("請重新選擇日期，結束日期必須大於開始日期");
                return;
            }

            var dow = $("input[name='dayOfWeek2']:checked").map(function () { return $(this).val(); }).get();
            if (dow.length === 0) {
                alert("請至少選擇一個星期幾");
                return ; 
            }

            var item = {};
            item['PC_Id'] = vm.pc.id;
            item['StartDate'] = $('#StartDate2').val();
            item['EndDate'] = $('#EndDate2').val();
            item['WeekDay'] = dow.join();
            bootbox.confirm('請確認是否要刪除時段', function (result) {
                if (result) {
                    measureService.batchDeleteMeasure(item)
                        .then(function (result) {
                            if (result.data.success) {
                                toastr.success(result.data.message);
                                $("#deleteModal").modal('hide');
                                calendar.refetchEvents();
                            } else {
                                toastr.error(result.data.message);
                            }
                        })
                        .catch(function (response) {
                            toastr.error(response.data.error);
                        });
                }
            });
        };

        vm.saveMeasure = function () {

            if ($('#StartDate').val() == "") {
                alert("請選擇開始日期");
                return;
            }
            if ($('#EndDate').val() == "") {
                alert("請選擇結束日期");
                return;
            }
            if (vm.item.Startdate <= new Date()) {
                alert("請設定今日(含)以後的時間");
                return;
            }
            if (vm.item.Startdate > vm.item.Enddate) {
                alert("請重新選擇日期，結束日期必須大於開始日期");
                return;
            }
            if ($("input[name='dayOfWeek[]']:checked").length == 0) {
                alert("請至少勾選一個星期");
                return;
            }

            if (vm.timeLocation.length == 0) {
                alert("請新增量身時段");
                return;
            }
            var dow = $("input[name='dayOfWeek[]']:checked").map(function () { return $(this).val(); }).get();
            var item = {};
            item['PC_Id'] = vm.pc.id;
            item['StartDate'] = $('#StartDate').val();
            item['EndDate'] = $('#EndDate').val();
            item['WeekDay'] = dow.join();
            item['TimeLocations'] = vm.timeLocation;

            measureService.saveMeasure(item)
                .then(function (result) {
                    if (result.data.success) {
                        if (result.data.count == 0) {
                            toastr.error("量身時段重複");
                        } else {
                            toastr.success(result.data.message);
                            $("#createModal").modal('hide');
                            calendar.refetchEvents();
                        }
                    } else {
                        toastr.error(result.data.message);
                    }
                })
                .catch(function (response) {
                    toastr.error(response.data.error);
                });
        };

        vm.editMeasure = function () {
            if (vm.item.maximumQty == "")
            {
                vm.item.maximumQty = 0;
            }
            else if (vm.item.maximumQty < 0)
            {
                alert("預約人數上限不可小於0");
                return;
            }
            if ($('#StartTime1').val() == "") {
                alert("請選擇開始時間");
                return;
            }
            if ($('#EndTime1').val() == '') {
                alert("請選擇結束時間");
                return;
            }
            var sTime = new Date($('#StartDate1').html() + ' ' + $('#StartTime1').val());
            var eTime = new Date($('#StartDate1').html() + ' ' + $('#EndTime1').val());
            if (sTime > eTime) {
                alert("請重新選擇，結束時間必須晚於開始時間")
            }
            var item = {};
            item['id'] = $('#rsId').val();
            item['MaximumQty'] = vm.item.maximumQty;
            item['PC_MMLId'] = vm.item.pC_MMLId;
            item['StartTime'] = $('#StartTime1').val();
            item['EndTime'] = $('#EndTime1').val();
            item['Date'] = $('#StartDate1').html();
            item['PC_ID'] = vm.pcId;

            measureService.editMeasure(item)
                .then(function (result) {
                    if (result.data.success) {
                        $("#editModal").modal('hide');
                        toastr.success(result.data.message);
                        calendar.refetchEvents();
                    }
                    else {
                        toastr.error(result.data.message);
                    }
                })
                .catch(function (response) {
                    toastr.error(response.data.message);
                });
        }

        vm.addTimeLocation = function () {
            if ($('#StartTime').val() == "") {
                alert("請選擇開始時間");
                return;
            }
            if ($('#EndTime').val() == "") {
                alert("請選擇結束時間");
                return;
            }
            var sTime = new Date('1911/01/01' + ' ' + $('#StartTime').val());
            var eTime = new Date('1911/01/01' + ' ' + $('#EndTime').val());

            if (sTime > eTime) {
                alert("請重新選擇，結束時間必須晚於開始時間")
                return;
            }
            if (vm.pc.pC_Type == 3) {
                if ($('#pC_MMId').val() == "") {
                    alert("請選擇服務地點");
                    return;
                }
            }
            if ($('#maximumQty').val() == "") {
                vm.temp.maximumQty = 0;
            }
            vm.timeLocation.push({
                StartTime: $('#StartTime').val(),
                EndTime: $('#EndTime').val(),
                Location: vm.temp.location,
                MaximumQty: vm.temp.maximumQty
            });

            if (vm.pc.pC_Type == 3) {
                if (vm.timeLocation.length > 0) {
                    vm.timeLocation.forEach(tl => {
                        vm.locations.forEach(location => {
                            if (location.id == tl.Location) {
                                tl.LocationName = location.name;
                                return;
                            }
                        })
                    })
                }
            }
            //vm.temp = {};
            //vm.temp.startTime = new Date('1911/01/01 08:00:00')
            //vm.temp.endTime = new Date('1911/01/01 08:00:00')
        }

        vm.goBack = function () {
            window.history.back();
        }

        vm.deleteTimeLocation = function (index) {
            vm.timeLocation.splice(index, 1);
        }

        function init() {
            vm.functionId = 21;
            authService.checkPermission(vm.functionId);
        }
        init();
    }
})();
