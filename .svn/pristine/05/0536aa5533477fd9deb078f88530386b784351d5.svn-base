using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using NPOI.SS.UserModel;
using SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels;
using SimplCommerce.Module.Catalog.Models;

namespace SimplCommerce.Module.Catalog.Services
{
    public interface IProductScoreService
    {
        Task<ProductScoreQueryResponse> QueryByPage(ProductScoreQueryForm form);

        Task<OrderProductDetailQueryResponse> QueryOrderDetail(OrderProductDetailQueryForm form, long userId);

        Task<ProductScoreResponse> Save(OrderProductDetailQueryForm form, long userId);

        Task<ProductScoreReportResponse> QueryReport(ProductScoreReportRequest form);
        
        IWorkbook BgExportReport(List<ProductScoreReportData> data);

        Task<ProductScoreBgQueryResponse> Query(ProductScoreQueryRequest form);

        IWorkbook BgExport(List<ProductScoreQueryData> data);

        Task<ProductScoreResponse> CalculateAll();
    }
}
