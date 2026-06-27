/*global angular*/
(function () {
    angular
        .module('simplAdmin.core')
        .factory('userService', ['$http', userService]);

    function userService($http) {
        var service = {
            query: query,
            getMemberTypeList: getMemberTypeList,
            getAccountTypeList: getAccountTypeList,
            getCommissioningSeniorityList: getCommissioningSeniorityList,
            getUsers: getUsers,
            getUser: getUser,
            quickSearchUsers: quickSearchUsers,
            createUser: createUser,
            editUser: editUser,
            deleteUser: deleteUser,
            getRoles: getRoles,
            getVendors: getVendors,
            getCustomerGroups: getCustomerGroups,
            getUserDetail: getUserDetail,
            getUserMilitaryPonit: getUserMilitaryPonit,
            getUserPaymentMethod: getUserPaymentMethod,
            getUserFamily: getUserFamily,
            getCommonAddress: getCommonAddress,
            getAgentList: getAgentList,
            getAgentRequestList: getAgentRequestList,
            getCaseList: getCaseList,
            getUserClothingSize: getUserClothingSize,
            exportData: exportData,
            getUserIp: getUserIp,
            getUserBonusList: getUserBonusList,
            queryUserPrivilegeDetail: queryUserPrivilegeDetail,
            uploadAddFile: uploadAddFile,
            uploadEditFile: uploadEditFile,
            uploadChangeFile: uploadChangeFile,
            uploadVIPFile: uploadVIPFile,
            saveBonusAdjustment: saveBonusAdjustment,
            changePhoneNumber: changePhoneNumber,
            getUserProductAllowedType: getUserProductAllowedType,
            updateUserProductAllowed: updateUserProductAllowed,
            getUserPurchaseQuantityList: getUserPurchaseQuantityList,
            getOrderListBySN: getOrderListBySN,
            getUserExperienceList: getUserExperienceList,
            getUserExperiencePCReportList: getUserExperiencePCReportList,
            getUserWishList: getUserWishList,
            exportUserExperienceList: exportUserExperienceList,
            exportUserExperiencePcList: exportUserExperiencePcList,
            exportUserExperiencePcReportList: exportUserExperiencePcReportList,
            exportWishList: exportWishList,
            getUserRemark: getUserRemark,
            getUserSpecialAdj: getUserSpecialAdj,
            exportWeekendReport: exportWeekendReport,
            getUserVoucherList: getUserVoucherList,
            saveVoucherAdjustment: saveVoucherAdjustment,
            uploadSpecialFile: uploadSpecialFile

        };

        var memberTypeListPromise;
        var accountTypeListPromise;
        var commissioningSeniorityListPromise;

        return service;

        /**
         * 會員類型(下拉選單)
         * @returns
         */
        function getMemberTypeList() {
            if (!memberTypeListPromise || memberTypeListPromise?.$$state?.value?.data) {
                memberTypeListPromise = $http.get('api/users/member-type-list');
            }

            return memberTypeListPromise;
        }

        /**
         * 帳號類型(下拉選單)
         * @returns
         */
        function getAccountTypeList() {
            if (!accountTypeListPromise || accountTypeListPromise?.$$state?.value?.data) {
                accountTypeListPromise = $http.get('api/users/account-type-list');
            }

            return accountTypeListPromise;
        }

        /**
         * 任官年資(下拉選單)
         * @returns
         */
        function getCommissioningSeniorityList() {
            if (!commissioningSeniorityListPromise || commissioningSeniorityListPromise?.$$state?.value?.data) {
                commissioningSeniorityListPromise = $http.get('api/users/commissioning-seniority-list');
            }

            return commissioningSeniorityListPromise;
        }

        function query(params) {
            return $http.post('api/users/query', params);
        }

        function getUsers(params) {
            return $http.post('api/users/grid', params);
        }

        function getUser(id) {
            return $http.get('api/users/' + id);
        }

        function quickSearchUsers(name) {
            return $http.get('api/users/quick-search/?name=' + name);
        }

        function createUser(user) {
            return $http.post('api/users', user);
        }

        function editUser(user) {
            return $http.put('api/users/' + user.id, user);
        }

        function deleteUser(user) {
            return $http.delete('api/users/' + user.id, null);
        }

        function getRoles() {
            return $http.get('api/roles');
        }

        function getVendors() {
            return $http.get('api/vendors');
        }

        function getCustomerGroups() {
            return $http.get('api/customergroups');
        }

        function getUserDetail(userId) {
            return $http.get(`api/users/detail/${userId}`);
        }

        function getUserMilitaryPonit(queryObj) {
            return $http.post(`api/orders/query/pointsRecordList`, queryObj);
        }

        function getUserPaymentMethod(queryObj) {
            return $http.post(`api/orders/query/paymentRecordList`, queryObj);
        }

        function getUserBonusList(queryObj) {
            return $http.post(`api/users/bonus/detail`, queryObj);
        }

        function getUserVoucherList(queryObj) {
            return $http.post(`api/users/voucher/detail`, queryObj);
        }

        function getUserFamily(queryObj) {
            return $http.post(`api/public/member/bg/user/family/get`, queryObj);
        }

        function getCommonAddress(userId) {
            return $http.get(`api/public/member/bg/userAddress?UserId=${userId}`);
        }

        function getAgentList(queryObj) {
            return $http.post(`api/public/member/bg/user/agent/get`, queryObj);
        }
        
        function getAgentRequestList(queryObj) {
            return $http.post(`api/public/member/bg/user/agent/Query`, queryObj);
        }
        
        function getCaseList(userId) {
            return $http.get(`api/public/case/bg/getCaseList?UserId=${userId}`);
        }

        function getUserClothingSize(userId) {
            return $http.get(`api/public/member/bg/user/clothingSize?UserId=${userId}`);
        }
        
        function exportData(params) {
            return $http.post(`api/users/bg/user/exportUsers`, params, { responseType: 'arraybuffer' });
        }

        function getUserIp() {
            return $http.get('https://api64.ipify.org?format=json');
        };

        function queryUserPrivilegeDetail() {
            return $http.get('api/roles/queryUserPrivilegeDetail');
        }

        function uploadAddFile(file) {
            var formData = new FormData();
            formData.append('file', file);

            return $http.post('api/bgApi/member/importAddExcel', formData, {
                transformRequest: angular.identity,
                headers: { 'Content-Type': undefined },
                responseType: 'arraybuffer'
            });
        }

        function uploadEditFile(file) {
            var formData = new FormData();
            formData.append('file', file);

            return $http.post('api/bgApi/member/importEditExcel', formData, {
                transformRequest: angular.identity,
                headers: { 'Content-Type': undefined },
                responseType: 'arraybuffer'
            });
        }

        function uploadChangeFile(file) {
            var formData = new FormData();
            formData.append('file', file);

            return $http.post('api/bgApi/member/importChangeExcel', formData, {
                transformRequest: angular.identity,
                headers: { 'Content-Type': undefined },
                responseType: 'arraybuffer'
            });
        }

        function uploadVIPFile(file) {
            var formData = new FormData();
            formData.append('file', file);

            return $http.post('api/bgApi/member/importVIPExcel', formData, {
                transformRequest: angular.identity,
                headers: { 'Content-Type': undefined },
                responseType: 'arraybuffer'
            });
        }

        function uploadSpecialFile(file) {
            var formData = new FormData();
            formData.append('file', file);

            return $http.post('api/bgApi/member/importSpecialExcel', formData, {
                transformRequest: angular.identity,
                headers: { 'Content-Type': undefined },
                responseType: 'arraybuffer'
            });
        }
        

        function saveBonusAdjustment(param) {
            return $http.post('api/users/bg/SaveBonusAdjustment', param);
        }

        function saveVoucherAdjustment(param) {
            return $http.post('api/users/bg/SaveVoucherAdjustment', param);
        }

        function changePhoneNumber(param) {
            return $http.post('api/users/bg/ChangePhoneNumber', param);
        }

        function getUserProductAllowedType() {
            return $http.get('api/users/bg/userProductAllowed');
        }
        function updateUserProductAllowed(param) {
            return $http.post('api/users/bg/updateUserProductAllowed', param);
        }

        function getUserPurchaseQuantityList(queryObj) {
            return $http.post(`api/users/purchaseQuantity/detail`, queryObj);
        }
        function getOrderListBySN(queryObj) {
            return $http.post(`api/users/sn/orderList`, queryObj);
        }
        
        function getUserExperienceList(queryObj) {
            return $http.post(`api/public/member/experience/bg/query`, queryObj);
        }

        function getUserExperiencePCReportList(queryObj) {
            return $http.post(`api/public/member/experience/bg/queryReport`, queryObj);
        }

        function getUserWishList(queryObj) {
            return $http.post(`api/public/member/wishList/bg/query`, queryObj);
        }

        function exportUserExperienceList(params) {
            return $http.post(`api/public/member/experience/bg/export`, params, { responseType: 'arraybuffer' });
        }

        function exportUserExperiencePcList(params) {
            return $http.post(`api/public/member/experience/bg/exportpc`, params, { responseType: 'arraybuffer' });
        }

        function exportUserExperiencePcReportList(params) {
            return $http.post(`api/public/member/experience/bg/exportReport`, params, { responseType: 'arraybuffer' });
        }
        function exportWishList(params) {
            return $http.post(`api/public/member/wishList/bg/export`, params, { responseType: 'arraybuffer' });
        }

        function getUserRemark(queryObj) {
            return $http.post(`api/users/remark/query`, queryObj);
        }

        function exportWeekendReport(params) {
            return $http.post(`api/bgApi/member/exportWeekendRepost`, params, { responseType: 'arraybuffer' });
        }

        function getUserSpecialAdj(queryObj) {
            return $http.post(`api/users/specialAdj/query`, queryObj);
        }
    }
})();
