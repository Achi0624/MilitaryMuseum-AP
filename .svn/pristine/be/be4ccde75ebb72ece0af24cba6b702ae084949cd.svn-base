using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SimplCommerce.Module.Measure.Areas.Measure.ViewModels;
using SimplCommerce.Module.Measure.Models;

namespace SimplCommerce.Module.Measure.Services
{
    public interface IMeasureService
    {
        Task Create(ReservationSetting rs);

        Task Update(ReservationSetting rs);

        Task Delete(long id);

        Task Delete(ReservationSetting rs);

        Task<MeasureCalForm> QueryReservationSetting(long id);

        Task<Dictionary<string, object>> DeleteReservationSetting(long id);
        
        Task<Dictionary<string, object>> BatchDeleteReservationSetting(MeasureRsDeleteForm form);

        Task<Dictionary<string, object>> Edit(long id, ReservationForm form);

    }
}
