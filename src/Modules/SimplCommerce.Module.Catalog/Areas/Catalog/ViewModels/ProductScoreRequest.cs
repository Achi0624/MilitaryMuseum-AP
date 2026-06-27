using System;
using System.Collections.Generic;

namespace SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels
{
    public class ProductScoreRequest
    {
        public string ApiToken { get; set; }
    }

    public class ProductScoreQueryForm : ProductScoreRequest
    {
        public long ProductId { get; set; }

        public int CurrentPage { get; set; } = 1;
    }

    public class OrderProductDetailQueryForm : ProductScoreRequest
    {
        public string OrderNo { get; set; }

        public List<ProductScore> ProductScores { get; set; }

    }

    public class ProductScore
    {
        public long ProductId { get; set; }

        public int Score { get; set; }

        public string ScoreReason { get; set; }

    }

    public class ProductScoreBgRequest
    {
        public string Name { get; set; }

        public string BarCode { get; set; }

        public string SnCode { get; set; }

        public int ItemsPerPage { get; set; }

        public int Page { get; set; }
    }


    /// <summary>
    /// 後台滿意度統計
    /// </summary>
    public class ProductScoreReportRequest : ProductScoreBgRequest
    {
        public int AvgScore { get; set; }
    }

    public class ProductScoreQueryRequest : ProductScoreBgRequest
    {
        public int Score { get; set; }

        public DateTime? DateTimeStart { get; set; }

        public DateTime? DateTimeEnd { get; set; }

    }
}
