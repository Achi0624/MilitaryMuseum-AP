using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using static SimplCommerce.Module.Core.Services.EcOrderReturnService;
using System.Threading.Tasks;
using static SimplCommerce.Module.Core.Services.MilitaryPointsService;
using System.Collections.Generic;
using System;

namespace SimplCommerce.Module.Core.Services
{
    public interface IBonusPointsService
    {
        Task<DailyUpdateMilitaryPointsForm> BonusPointsCalculate();

        Task BonusNotUsedUpRemind();
    }
}
