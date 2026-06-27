using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using static SimplCommerce.Module.Core.Services.EcOrderReturnService;
using System.Threading.Tasks;
using static SimplCommerce.Module.Core.Services.MilitaryPointsService;
using System.Collections.Generic;
using System;
using SimplCommerce.Module.Member.Models;
using SimplCommerce.Module.Catalog.Models;
using NPOI.SS.UserModel;

namespace SimplCommerce.Module.Core.Services
{
    public interface ISaleableBackendService
    {
        List<ECSaleableQuantityView> QueryECSaleableQuantityList(QueryECSaleableQuantityForm form);

        int QueryECSaleabletotalRecords(QueryECSaleableQuantityForm form);

        List<ECSaleableQuantityDailyCloseView> QueryECSaleableQuantityDailyCloseList(QueryECSaleableQuantityDailyCloseForm form);

        int QueryECSaleableQuantityDailyCloseTotalRecords(QueryECSaleableQuantityDailyCloseForm form);

        Dictionary<string, object> QueryECSaleableQuantityMovmentList(QueryECSaleableQuantityMovmentForm form);

        int QueryECSaleableQuantityMovmentTotalRecords(QueryECSaleableQuantityMovmentForm form);

        List<PCSaleableQuantityView> QueryPCSaleableQuantityList(QueryPCSaleableQuantityForm form);

        int QueryPCSaleableQuantityTotalRecords(QueryPCSaleableQuantityForm form);

        List<ECSaleableQuantityMovmentView> QueryECSaleableQuantityMovmentListForExport(QueryECSaleableQuantityMovmentForm form);

        IWorkbook BgExportECSaleableQuantityMovments(List<ECSaleableQuantityMovmentView> movments);

        List<ECSaleableQuantityView> ECSaleableQuantityListForExport(QueryECSaleableQuantityForm form);

        IWorkbook BgExportECSaleableQuantity(List<ECSaleableQuantityView> ecSaleableQuantity);
    }
}
