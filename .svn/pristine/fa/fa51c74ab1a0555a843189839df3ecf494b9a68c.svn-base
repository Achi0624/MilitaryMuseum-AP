using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using static SimplCommerce.Module.Core.Services.EcOrderReturnService;
using System.Threading.Tasks;
using static SimplCommerce.Module.Core.Services.MilitaryPointsService;
using System.Collections.Generic;
using System;
using SimplCommerce.Module.Member.Models;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Core.Services
{
    public interface IMilitaryPointsService
    {
        Task<DailyUpdateMilitaryPointsForm> MilitaryPointsCalculate(bool isFirstDayOfYear);

        List<Dictionary<string, object>> GetMilitaryPointsList();

        DailyUpdateMilitaryPointsForm ImMilitaryMemberData(string fileInfo);

        int CalculateUserSpecialAdjustment(long userId, int pointsYear, bool isCommissioning, long updateUserId, ref List<MilitaryPoints_SpecialAdjustment> adjList);

        void UpdateUserSpecialAdjustment(long userId, int remainPoints, long updateUserId, List<MilitaryPoints_SpecialAdjustment> adjList);

        (bool, int, MilitaryPoints_AdjustmentRecord) ExecuteMilitaryPointsSpecialAdjustment(ref User target, DateTime now, int rocYear, int points, string type, string orderNo);

        Task<DailyUpdateMilitaryPointsForm> CadetMilitaryPointsCalculate(bool isFirstDayOfAugust);

        (int, int) CaculateSeniorityYearAndPoints(int memberType, DateTime verifySeniorityDate, DateTime basic, Dictionary<string, Dictionary<int, int>> memberTypePointsDict);
    }
}
