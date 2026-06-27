using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NPOI.OpenXmlFormats.Dml.Chart;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Orders.Models;
using static SimplCommerce.Module.Core.Services.EcOrderReturnService;

namespace SimplCommerce.Module.Core.Services
{
    public interface ICheckEcOrderReturnService
    {
        bool CheckReturnOrder(Order returnOrder);

        bool CheckReturnAndExchangeOrderDetail(string originalOrder, long originalOPDId, long productId,string rtnOrder);

    }
}
