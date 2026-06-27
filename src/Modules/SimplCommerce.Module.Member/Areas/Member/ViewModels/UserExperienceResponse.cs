using System;
using System.Collections.Generic;

namespace SimplCommerce.Module.Member.Areas.Member.ViewModels
{
    public class UserExperienceResponse
    {
        public int Code { get; set; }

        public string Message { get; set; }
    }

    public class UserExperienceQueryResponse : UserExperienceResponse
    {
        public List<UserExperienceItem> data { get; set; }
    }

    public class UserExperienceItem
    {
        public string Nickname { get; set; }

        public int Score { get; set; }

        public string ScoreReason { get; set; }

        public DateTime CreateOn { get; set; }

        public string PC_Name { get; set; }
    }

    public class UserExperienceQueryByBgResponse : UserExperienceResponse
    {
        public List<UserExperienceByBgItem> data { get; set; }

        public int TotalPages { get; set; }

        public int TotalRecords { get; set; }

        public int CurrentPage { get; set; }
    }

    public class UserExperienceByBgItem
    {
        public string Nickname { get; set; }

        public int Score { get; set; }

        public string ScoreReason { get; set; }

        public DateTime CreateOn { get; set; }

        public string PC_Name { get; set; }

        public string MilitaryNumber { get; set; }

        public int MemberType { get; set; }

        public bool IsVip { get; set; }
    }

    public class UserExperienceQueryByReportResponse : UserExperienceResponse
    {
        public List<UserExperienceByReportItem> data { get; set; }

        public int TotalPages { get; set; }

        public int TotalRecords { get; set; }

        public int CurrentPage { get; set; }
    }

    public class UserExperienceByReportItem
    {
        public long PC_Id { get; set; }

        public long? CityId { get; set; }

        public string City { get; set; }

        public string PC_Name { get; set; }

        public int ScoreCount { get; set; }

        public decimal ScoreAverage { get; set; }

        public int OneCount { get; set; }

        public int TwoCount { get; set; }

        public int ThreeCount { get; set; }

        public int FourCount { get; set; }

        public int FiveCount { get; set; }
    }
}
