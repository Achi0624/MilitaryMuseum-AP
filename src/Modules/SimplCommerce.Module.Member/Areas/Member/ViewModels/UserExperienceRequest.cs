using System;

namespace SimplCommerce.Module.Member.Areas.Member.ViewModels
{
    public class UserExperienceRequest
    {
        public string ApiToken { get; set; }
    }

    public class UserExperienceQueryForm : UserExperienceRequest
    {
        public string UserExperienceType { get; set; }
    }

    public class UserExperienceSaveForm : UserExperienceRequest
    {
        public string UserExperienceType { get; set; }

        public long? PC_Id { get; set; }

        public int Score { get; set; }

        public string ScoreReason { get; set; }

        public string SessId { get; set; }

        public string CheckCode { get; set; }
    }

    public class UserExperienceQueryByBgForm
    {
        public string MilitaryNumber { get; set; }

        public string Nickname { get; set; }

        public int MemberType { get; set; }

        public int IsVip { get; set; }

        public DateTime? StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public int CurrentPage { get; set; }

        public int ItemsPerPage { get; set; }

        public string UserExperienceType { get; set; }

        public string PC_Name { get; set; }

        public int Score { set; get; }
    }

    public class UserExperienceQueryByReportForm
    {
        public int CityId { get; set; }

        public string PC_Name { get; set; }

        public int ScoreOptions { get; set; }

        public int CurrentPage { get; set; }

        public int ItemsPerPage { get; set; }
    }
}
