using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using static SimplCommerce.Module.Core.Services.EcOrderReturnService;
using System.Threading.Tasks;
using static SimplCommerce.Module.Core.Services.MilitaryPointsService;
using System.Collections.Generic;
using System;
using SimplCommerce.Module.Member.Models;
using SimplCommerce.Module.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace SimplCommerce.Module.Core.Services
{
    public interface IUserService
    {
        Task<bool> UpdateUserProductAllowed(UpateUserProductAllowed form);

        Task<Dictionary<string, object>> UserPurchaseQuantityDetail(QueryUserPurchaseQuantityList form);

        Task<Dictionary<string, object>> GetOrderListBySN(GetUserOrderBySN form);

        Task<Dictionary<string, object>> RemarkQuery(QueryRemarkRequest form);
        
        Task<Dictionary<string, object>> SpecialAdjustmentQuery(QuerySpecialAdjustmentRequest form);

        Task<Dictionary<string, object>> RemarkConvert();
    }
}
