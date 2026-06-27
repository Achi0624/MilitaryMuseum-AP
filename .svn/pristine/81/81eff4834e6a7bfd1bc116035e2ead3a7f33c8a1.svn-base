using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using static SimplCommerce.Module.Core.Services.EcOrderReturnService;
using System.Threading.Tasks;
using static SimplCommerce.Module.Core.Services.MilitaryPointsService;
using System.Collections.Generic;
using System;
using SimplCommerce.Module.Member.Models;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Catalog.Models;

namespace SimplCommerce.Module.Core.Services
{
    public interface IUserPointsSummaryService
    {
        UserPointsSummary GetById(long id);

        UserPointsSummary GetByValid(long userId, DateTime now);

        Task insert(long userId, int memberType, DateTime validFrom, DateTime validTo, int issuedPoints, int redeemedPoints, int modificationPoints, int specialPoints, int availablePoints, DateTime now);

        Task CreateAndUpdateUserPointSummary(int year);

        bool CheckVersion(UserPointsSummary userPointsSummary);

        Task<UserPointsSummary> UpdateUserPointSummary(UserPointsSummary ups, DateTime currentDate, User user, int availablePoints, long? editorId, DateTime validTo);
    }
}
