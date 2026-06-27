using System;
using System.Collections.Generic;
using System.Drawing;

namespace SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels
{
    public class ProductScoreResponse
    {
        public int Code { get; set; }

        public string Message { get; set; }
    }

    public class ProductScoreQueryResponse : ProductScoreResponse
    {
       public List<ProductScoreQueryResult> Data { get; set; }
    }

    public class ProductScoreQueryResult
    {
        public string Nickname { get; set; }

        public int Score { get; set; }

        public string OptionName { get; set; }

        public string OptionValue { get; set; }

        public string ScoreReason { get; set; }

        public DateTime CreatedOn { get; set; }
    }
    public class OrderProductDetailQueryResponse : ProductScoreResponse
    {
        public bool? IsProductScore { get; set; }

        public long OrderId { get; set; }

        public  List<OrderProductDetailQuery> Data { get; set; } = new List<OrderProductDetailQuery>(); 
    }

    public class OrderProductDetailQuery
    {
        public long ProductId { get; set; }

        public string ProductName { get; set; }
        
        public string OptionName { get; set; }
        
        public string OptionValue { get; set; }

        public string ThumbnailUrl { get; set; }

    }


    public class ProductScoreReportData
    {
        public long Id { get; set; }
        
        public string ProductName { get; set; }
        
        public string BarCode { get; set; }
        
        public string SnCode { get; set; }

        public int ScoreCount { get; set; }

        public decimal AvgScore{ get; set; }

        public int OneCount { get; set; } = 0;
        
        public int TwoCount{ get; set; } = 0;

        public int ThreeCount{ get; set; } = 0;

        public int FourCount{ get; set; } = 0;

        public int FiveCount{ get; set; } = 0;
    }


    public class ProductScoreBgResponse
    {
        public int Code { get; set; }

        public string Message { get; set; }

        public int TotalPages { get; set; } = 0;

        public int TotalRecords { get; set; } = 0;

        public int CurrentPage { get; set; } = 0;
    }
    
    public class ProductScoreReportResponse: ProductScoreBgResponse
    {
        public List<ProductScoreReportData> Data { get; set; } = new List<ProductScoreReportData>();
    }

    public class ProductScoreBgQueryResponse : ProductScoreBgResponse
    {
        public List<ProductScoreQueryData> Data { get; set; } = new List<ProductScoreQueryData>();
    }

    public class ProductScoreQueryData
    {
        public long Id { get; set; }

        public DateTime CreatedOn { get; set; }

        public string OrdeNo { get; set; }

        public string Name { get; set; }

        public string BarCode { get; set; }

        public string OptionName { get; set; }

        public string OptionValue { get; set; }

        public string SnCode { get; set; }

        public int Score { get; set; }

        public string ProductScoreReason { get; set; }
    }
}
