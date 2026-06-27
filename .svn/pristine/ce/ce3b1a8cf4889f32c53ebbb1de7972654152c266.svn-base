using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Orders.Models;
using static SimplCommerce.Module.Core.Services.EcOrderReturnService;
using static SimplCommerce.Module.Core.Services.MeasurementsOrderService;

namespace SimplCommerce.Module.Core.Services
{
    public interface IMeasurementsOrderService
    {
        GetReservationMeasurementsOrder API27(GetReservationMeasurementsOrderViewModel form);

        Task<GetMeasurementsOrderResponse> API28(GetMeasuredResult form, Order order);

        void OrderUpdateIsLocked(Order order, bool isLocked);
    }
}
