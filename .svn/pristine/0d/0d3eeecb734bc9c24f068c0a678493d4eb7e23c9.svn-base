(function () {
    angular
        .module('simplAdmin.core')
        .factory('NoticeService', ['$http', NoticeService]);

    function NoticeService($http) {
        var service = {
            GetNotices: GetNotices,
            GetNoticeById: GetNoticeById,
            Update: Update
        };
        return service;



        function GetNotices() {
            return $http.get('api/notice/getnotices')
        }
        function GetNoticeById(id) {
            return $http.post('api/notice/getnotices/' + id)
        }
        function Update(form) {
            return $http.post('api/notice/update' , form)

        }
    }
})();
