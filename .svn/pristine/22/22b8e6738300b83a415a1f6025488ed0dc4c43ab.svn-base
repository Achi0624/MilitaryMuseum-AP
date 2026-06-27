/*global angular*/
(function () {
    angular
        .module('simplAdmin.core')
        .controller('UserDetailCtrl', ['userService', 'orderService', '$stateParams', '$state', 'userConverter', 'orderConverter', 'authService', UserDetailCtrl]);

    function UserDetailCtrl(userService, orderService, $stateParams, $state, userConverter, orderConverter, authService) {
        var vm = this;
        vm.userConverter = userConverter;
        vm.orderConverter = orderConverter;
        vm.userId = $stateParams.id;
        vm.isLoading = false;
        vm.userDetail = {};
        //點數
        vm.militaryPoints = [];
        vm.totalRecordsPoints = 0;
        vm.totalPagesPoints = 1;
        vm.currentPagePoints = 1;
        vm.itemsPerPagePoints = 10;

        //現金
        vm.payments = [];
        vm.totalRecordsPayments = 0;
        vm.totalPagesPayments = 1;
        vm.currentPagePayments = 1;
        vm.itemsPerPagePayments = 10;

        //紅利
        vm.bonusList = [];
        vm.totalRecordsBonus = 0;
        vm.totalPagesBonus = 1;
        vm.currentPageBonus = 1;
        vm.itemsPerPageBonus = 10;

        //購物金
        vm.voucherList = [];
        vm.totalRecordsVoucher = 0;
        vm.totalPagesVoucher = 1;
        vm.currentPageVoucher = 1;
        vm.itemsPerPageVoucher = 10;

        // 訂單
        vm.orders = [];
        vm.totalRecordsOrder = 0;
        vm.totalPagesOrder = 1;
        vm.currentPageOrder = 1;
        vm.itemsPerPageOrder = 10;
        vm.isLoadingOrder = true;

        //眷屬
        vm.userFamily = [];

        //常用地址
        vm.commonAddress = [];

        //常用代領人
        vm.agentList = [];

        //代領人待回復列表
        vm.agentRequestList = [];

        //代領人已接受列表
        vm.acceptList = [];

        //客服案件列表
        vm.caseList = [];
        vm.totalRecordsCase = 0
        vm.totalPagesCase = 1
        vm.currentPageCase = 1
        vm.itemsPerPageCase = 10

        //量身用
        vm.userClothingSize = {};
        vm.userExClothingSize = [];

        //限購
        vm.purchaseQtyList = [];
        vm.totalRecordsPurchaseQty = 0;
        vm.totalPagesPurchaseQty = 1;
        vm.currentPagePurchaseQty = 1;
        vm.itemsPerPagePurchaseQty = 10;
        vm.orderNoList = [];
        vm.sn = '';
        vm.snname = '';

        //抓現在年分
        var currentYearAD = new Date().getFullYear();
        vm.currentYear = currentYearAD - 1911;
        const startTime = new Date(currentYearAD, 0, 1);
        const endTime = new Date(currentYearAD, 11, 31);
        const formattedStartTime = `${startTime.getFullYear()}-${(startTime.getMonth() + 1).toString().padStart(2, '0')}-${startTime.getDate().toString().padStart(2, '0')} 00:00:00`;
        const formattedEndTime = `${endTime.getFullYear()}-${(endTime.getMonth() + 1).toString().padStart(2, '0')}-${endTime.getDate().toString().padStart(2, '0')} 23:59:59.998`;

        //是否顯示個人明細
        vm.isShowPsersonDetail = false;
        vm.isShowChangePhoneNumber = false;

        var mobileReg = /^09[0-8]{1}[0-9]{1}[0-9]{1}\d{5}$/;

        //備註列表
        vm.userRemarkList = [];
        vm.totalRecordsRemark = 0;
        vm.totalPagesRemark = 1;
        vm.currentPageRemark = 1;
        vm.itemsPerPageRemark = 10;

        //專案異動列表
        vm.userSpecialAdjList = [];
        vm.totalRecordsSpecialAdj = 0;
        vm.totalPagesSpecialAdj = 1;
        vm.currentPageSpecialAdj = 1;
        vm.itemsPerPageSpecialAdj = 10;

        function init() {
            vm.isLoading = true;

            vm.functionId = 1;
            authService.checkPermission(vm.functionId);

            userService.getUserDetail(vm.userId)
                .then(function (result) {
                    //console.log(result.data);
                    vm.isLoading = false;
                    vm.userDetail = result.data;
                    //console.log(vm.userDetail)
                    vm.getOrders();
                })
                .catch(function (response) {
                    toastr.error('取得會員詳細資訊，發生錯誤');
                });
        }

        init();

        vm.getOrders = function (page) {
            vm.isLoadingOrder = true;
            var queryObj = {
                MilitaryNumber: vm.userDetail.militaryNumber,
                IsOrderByCreateOn: true,
                CurrentPage: page || 1,
                ItemsPerPage: vm.itemsPerPageOrder,
                StartTime: formattedStartTime,
                EndTime: formattedEndTime
            };

            orderService.getOrders(queryObj).then(function (result) {
                //console.log('getOrders', result.data);
                vm.orders = result.data.list;
                vm.totalRecordsOrder = result.data.totalRecords;
                vm.totalPagesOrder = result.data.totalPages;
                vm.currentPageOrder = result.data.currentPage;
                vm.isLoadingOrder = false;
            })
        }

        vm.pageChangedOrder = function () {
            vm.getOrders(vm.currentPageOrder);
        };

        vm.queryPoint = function (page) {
            vm.isLoading = true;

            var queryObj = {};
            queryObj['userId'] = $stateParams.id;
            queryObj['page'] = page || 1
            //之後再新增查詢條件
            queryObj['pointsYear'] = null;
            queryObj['adjustmentSource'] = null;
            queryObj['isAdd'] = null;
            queryObj['orderNo'] = null;
            queryObj['startTime'] = null;
            queryObj['endTime'] = null;
            queryObj['itemsPerPage'] = vm.itemsPerPagePoints;
            userService.getUserMilitaryPonit(queryObj)
                .then(function (result) {
                    vm.dataList = result.data.list;

                    if (vm.dataList.length > 0) {
                        vm.militaryPoints = result.data.list;
                        vm.totalRecordsPoints = result.data.totalRecords;
                        vm.totalPagesPoints = result.data.totalPages;
                        vm.currentPagePoints = result.data.currentPage;
                        vm.isLoading = false;
                    }
                })
                .catch(function (response) {
                    toastr.error('取得點數異動紀錄，發生錯誤');
                });
        }
        vm.queryPoint();

        vm.pagePointChanged = function () {
            vm.queryPoint(vm.currentPagePoints);
        };

        vm.queryPayment = function (page) {
            vm.isLoading = true;

            var queryObj = {};
            queryObj['userId'] = $stateParams.id;
            queryObj['page'] = page || 1
            //之後再新增查詢條件
            queryObj['orderSource'] = null;
            queryObj['isAdd'] = null;
            queryObj['orderNo'] = null;
            queryObj['startTime'] = null;
            queryObj['endTime'] = null;
            queryObj['itemsPerPage'] = vm.itemsPerPagePayments;
            userService.getUserPaymentMethod(queryObj)
                .then(function (result) {
                    vm.dataList = result.data.list;

                    if (vm.dataList.length > 0) {
                        vm.payments = result.data.list;
                        vm.totalRecordsPayments = result.data.totalRecords;
                        vm.totalPagesPayments = result.data.totalPages;
                        vm.currentPagePayments = result.data.currentPage;
                        vm.isLoading = false;
                    }
                })
                .catch(function (response) {
                    toastr.error('取得現金異動紀錄，發生錯誤');
                });
        }
        vm.queryPayment();

        vm.queryBonus = function (page) {
            vm.isLoading = true;

            var queryObj = {};
            queryObj['userId'] = $stateParams.id;
            queryObj['page'] = page || 1
            //之後再新增查詢條件
            //queryObj['orderSource'] = null;
            //queryObj['isAdd'] = null;
            //queryObj['orderNo'] = null;
            //queryObj['startTime'] = null;
            //queryObj['endTime'] = null;
            queryObj['itemsPerPage'] = vm.itemsPerPageBonus;
            userService.getUserBonusList(queryObj)
                .then(function (result) {
                    //console.log(result.data);
                    if (result.data.success && result.data.list && result.data.list.length > 0) {
                        vm.bonusList = result.data.list;
                        vm.totalRecordsBonus = result.data.totalRecords;
                        vm.totalPagesBonus = result.data.totalPages;
                        vm.currentPageBonus = result.data.currentPage;
                        vm.isLoading = false;
                    } 
                })
                .catch(function (response) {
                    toastr.error('取得紅利點數異動紀錄，發生錯誤');
                });
        }
        vm.queryBonus();

        vm.pageBonusChanged = function () {
            vm.queryBonus(vm.currentPageBonus);
        };

        vm.queryVoucher = function (page) {
            vm.isLoading = true;

            var queryObj = {};
            queryObj['userId'] = $stateParams.id;
            queryObj['page'] = page || 1
            //之後再新增查詢條件
            //queryObj['orderSource'] = null;
            //queryObj['isAdd'] = null;
            //queryObj['orderNo'] = null;
            //queryObj['startTime'] = null;
            //queryObj['endTime'] = null;
            queryObj['itemsPerPage'] = vm.itemsPerPageVoucher;
            userService.getUserVoucherList(queryObj)
                .then(function (result) {
                    //console.log(result.data);
                    if (result.data.success && result.data.list && result.data.list.length > 0) {
                        vm.voucherList = result.data.list;
                        vm.totalRecordsVoucher = result.data.totalRecords;
                        vm.totalPagesVoucher = result.data.totalPages;
                        vm.currentPageVoucher = result.data.currentPage;
                        vm.isLoading = false;
                    }
                })
                .catch(function (response) {
                    toastr.error('取得購物金異動紀錄，發生錯誤');
                });
        }
        vm.queryVoucher();

        vm.pageVoucherChanged = function () {
            vm.queryVoucher(vm.currentPageVoucher);
        };

        vm.queryMilitaryDependents = function () {

            vm.isLoading = true;
            var queryObj = {};
            queryObj['userId'] = $stateParams.id;
            userService.getUserFamily(queryObj)
                .then(function (result) {
                    vm.userFamily = result.data.familyList;
                })
                .catch(function (response) {
                    toastr.error('取得軍人眷屬，發生錯誤');
                });

        }
        vm.queryMilitaryDependents();

        vm.queryCommonAddress = function () {

            vm.isLoading = true;
            userService.getCommonAddress($stateParams.id)
                .then(function (result) {
                    vm.commonAddress = result.data.userAddr;
                })
                .catch(function (response) {
                    toastr.error('後台;取得常用地址，發生錯誤');
                });

        }
        vm.queryCommonAddress();

        vm.queryAgentList = function () {
            vm.isLoading = true;
            var queryObj = {};
            queryObj['userId'] = $stateParams.id;
            userService.getAgentList(queryObj)
                .then(function (result) {
                    vm.agentList = result.data.UserAgent;
                })
                .catch(function (response) {
                    toastr.error('後台;取得代領人資料，發生錯誤');
                });
        }
        vm.queryAgentList();

        vm.queryAgentRequestList = function () {
            vm.isLoading = true;
            var queryObj = {};
            queryObj['userId'] = $stateParams.id;
            queryObj['isDelete'] = true;
            queryObj['status'] = 1;
            userService.getAgentRequestList(queryObj)
                .then(function (result) {
                    vm.agentRequestList = result.data.UserAgent;
                })
                .catch(function (response) {
                    toastr.error('後台;取得代領人待回復資料，發生錯誤');
                });
        }
        vm.queryAgentRequestList();

        vm.queryAgentAcceptList = function () {
            vm.isLoading = true;
            var queryObj = {};
            queryObj['userId'] = $stateParams.id;
            queryObj['isDelete'] = false;
            queryObj['status'] = 2;
            userService.getAgentRequestList(queryObj)
                .then(function (result) {
                    vm.acceptList = result.data.UserAgent;
                })
                .catch(function (response) {
                    toastr.error('後台;取得代領人以接收資料，發生錯誤');
                });
        }
        vm.queryAgentAcceptList();

        vm.queryCaseList = function () {

            vm.isLoading = true;
            userService.getCaseList($stateParams.id)
                .then(function (result) {
                    //console.log('getCaseList', result.data);
                    vm.caseList = result.data.reply;
                })
                .catch(function (response) {
                    toastr.error('後台;取得客服列表，發生錯誤');
                });
        }
        vm.queryCaseList();

        vm.queryUserClothingSize = function () {

            vm.isLoading = true;
            userService.getUserClothingSize($stateParams.id)
                .then(function (result) {
                    vm.userClothingSize = result.data.userClothingSize;
                    vm.userExClothingSize = result.data.userExClothingSize;
                })
                .catch(function (response) {
                    toastr.error('後台;取得客服列表，發生錯誤');
                });

        }
        vm.queryUserClothingSize();


        vm.queryUserPurchaseQuantity = function (page) {
            //console.log("限購");
            vm.isLoading = true;
            var queryObj = {};
            queryObj['userId'] = $stateParams.id;
            queryObj['page'] = page || 1
            queryObj['itemsPerPage'] = vm.itemsPerPagePurchaseQty;
            userService.getUserPurchaseQuantityList(queryObj)
                .then(function (result) {
                    //console.log(result.data);
                    if (result.data.success && result.data.data && result.data.data.length > 0) {
                        vm.purchaseQtyList = result.data.data;
                        vm.totalRecordsPurchaseQty = result.data.totalRecords;
                        vm.totalPagesPurchaseQty = result.data.totalPages;
                        vm.currentPagePurchaseQty = result.data.currentPage;
                        vm.isLoading = false;
                    }
                })
                .catch(function (response) {
                    toastr.error('取得限購紀錄，發生錯誤');
                });
        }
        vm.queryUserPurchaseQuantity();
        vm.pagePurchaseQtyChanged = function () {
            vm.queryUserPurchaseQuantity(vm.currentPagePurchaseQty);
        };


        vm.filterMeasrueType = function filterMeasrueType(dataList, measrueType) {
            return dataList.filter(function (data) {
                var isMatch = (data.measrueType == measrueType)
                return isMatch;
            });
        }


        vm.pagePaymentChanged = function () {
            vm.queryPayment(vm.currentPagePayments);
        };


        vm.queryUserPrivilegeDetail = function () {
            userService.queryUserPrivilegeDetail()
            .then(function (result) {
                if (result.data.success) {
                    vm.isShowPsersonDetail = result.data.data.some(function (item) {
                        return item.functionDetailId === 1;
                    })
                    vm.isShowChangePhoneNumber = result.data.data.some(function (item) {
                        return item.functionDetailId === 5;
                    })
                } else {
                    alert(result.data.message);
                }
            })
            .catch(function (response) {
                toastr.error('後台;取得使用者權限明細，發生錯誤');
            });
        }
        vm.queryUserPrivilegeDetail();

        vm.openEdit = function (image) {
            $("#AdjustmentBonus").val(null);
            $("#AdjustmentType").val(0);
            $("#BonusModal").modal('show');
        };

        vm.openEditVoucher = function (image) {
            $("#AdjustmentVoucher").val(null);
            $("#AdjustmentTypeVoucher").val(0);
            $("#VoucherModal").modal('show');
        };

        vm.queryGroup = function (group) {
            vm.sn = group.sn;
            vm.snname = group.details.snName;
            var queryObj = {};
            queryObj['UserId'] = $stateParams.id;
            queryObj['SN'] = group.sn;
            queryObj['Year'] = group.purchaseYear;
            userService.getOrderListBySN(queryObj)
                .then(function (result) {
                    if (result.data.success && result.data.data && result.data.data.length > 0) {
                        vm.orderNoList = result.data.data;
                        $("#OrderNoList").modal('show');

                    } else if (result.data.success && result.data.message.trim() !== '') {
                        toastr.success(result.data.message);
                    }
                })
                .catch(function (response) {
                    toastr.error('取得限購紀錄，發生錯誤');
                });
        };
        vm.saveBonusAdjustment = function () {
            var param = {
                userId: vm.userId,
                adjustmentBonus: $("#AdjustmentBonus").val(),
                adjustmentType: $("#AdjustmentType").val(),
            };

            if (param.adjustmentType == 0) {
                toastr.error("請選擇異動類別");
                return;
            }

            if (param.adjustmentBonus == null || param.adjustmentBonus == 0) {
                toastr.error("請輸入異動點數");
                return;
            }

            userService.saveBonusAdjustment(param)
                .then(function (result) {
                    if (result.data.succeeded) {
                        toastr.success(result.data.message);
                        
                    } else {
                        toastr.error(result.data.message);
                    }

                    vm.queryBonus();
                    init();
                    $("#BonusModal").modal('hide');
                })
                .catch(function (response) {
                    toastr.error('後台;會員紅利點數異動，發生錯誤');
                });
        }


        vm.saveVoucherAdjustment = function () {
            var param = {
                userId: vm.userId,
                adjustmentBonus: $("#AdjustmentVoucher").val(),
                adjustmentType: $("#AdjustmentTypeVoucher").val(),
            };

            if (param.adjustmentType == 0) {
                toastr.error("請選擇異動類別");
                return;
            }

            if (param.adjustmentBonus == null || param.adjustmentBonus == 0) {
                toastr.error("請輸入異動點數");
                return;
            }

            userService.saveVoucherAdjustment(param)
                .then(function (result) {
                    if (result.data.succeeded) {
                        toastr.success(result.data.message);

                    } else {
                        toastr.error(result.data.message);
                    }

                    vm.queryVoucher();
                    init();
                    $("#VoucherModal").modal('hide');
                })
                .catch(function (response) {
                    toastr.error('後台;會員購物金異動，發生錯誤');
                });
        }
        vm.openChangePhoneNumber = function (image) {
            $("#NewPhoneNumber").val(null);
            $("#ChagnePhoneNumberModal").modal('show');
        };

        vm.changePhoneNumber = function () {
            var param = {
                userId: vm.userId,
                phoneNumber: $("#NewPhoneNumber").val(),
            };

            if (param.phoneNumber == null) {
                toastr.error("請輸入手機號碼");
                return;
            }

            if (!mobileReg.test(param.phoneNumber)) {
                toastr.error("手機號碼格式錯誤");
                return;
            }

            userService.changePhoneNumber(param)
                .then(function (result) {
                    if (result.data.succeeded) {
                        toastr.success(result.data.message);
                        init();
                        $("#ChagnePhoneNumberModal").modal('hide');
                    } else {
                        toastr.error(result.data.message);
                    }
                })
                .catch(function (response) {
                    toastr.error('後台;會員變更手機號碼，發生錯誤');
                });
        }

        vm.queryUserRemark = function (page) {
            //console.log("限購");
            vm.isLoading = true;
            var queryObj = {};
            queryObj['userId'] = $stateParams.id;
            queryObj['page'] = page || 1
            queryObj['itemsPerPage'] = vm.itemsPerPageRemark;
            userService.getUserRemark(queryObj)
                .then(function (result) {
                    console.log(result.data);
                    if (result.data.success && result.data.data && result.data.data.length > 0) {
                        vm.userRemarkList = result.data.data;
                        vm.totalRecordsRemark = result.data.totalRecords;
                        vm.totalPagesRemark = result.data.totalPages;
                        vm.currentPageRemark = result.data.currentPage;
                        vm.isLoading = false;
                    }
                })
                .catch(function (response) {
                    toastr.error('取得備註紀錄，發生錯誤');
                });
        }
        vm.queryUserRemark();

        vm.pageChangedUserRemark = function () {
            vm.queryUserRemark(vm.currentPageRemark);
        };

        vm.queryUserSpecialAdj = function (page) {
            //console.log("限購");
            vm.isLoading = true;
            var queryObj = {};
            queryObj['userId'] = $stateParams.id;
            queryObj['page'] = page || 1
            queryObj['itemsPerPage'] = vm.itemsPerPageRemark;
            userService.getUserSpecialAdj(queryObj)
                .then(function (result) {
                    console.log(result.data);
                    if (result.data.success && result.data.data && result.data.data.length > 0) {
                        vm.userSpecialAdjList = result.data.data;
                        vm.totalRecordsSpecialAdj = result.data.totalRecords;
                        vm.totalPagesSpecialAdj = result.data.totalPages;
                        vm.currentPageSpecialAdj = result.data.currentPage;
                        vm.isLoading = false;
                    }
                })
                .catch(function (response) {
                    toastr.error('取得備註紀錄，發生錯誤');
                });
        }
        vm.queryUserSpecialAdj();

        vm.pageChangedUserSpecialAdj = function () {
            vm.queryUserSpecialAdj(vm.currentPageSpecialAdj);
        };
        
    }
})();
