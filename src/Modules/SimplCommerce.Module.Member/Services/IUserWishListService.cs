using System.Threading.Tasks;
using SimplCommerce.Module.Member.Areas.Member.ViewModels;
using SimplCommerce.Module.Core.Models;
using NPOI.SS.UserModel;
using System.Collections.Generic;

namespace SimplCommerce.Module.Member.Services
{
    public interface IUserWishListService
    {
        Task<UserWishListQueryResponse> Query(UserWishListRequest form, long userId);

        Task<UserWishListResponse> Save(UserWishListSaveForm form, User user);

        Task<UserWishListQueryByBgResponse> QueryByBg(UserWishListQueryForm form);

        IWorkbook BgExport(List<UserWishListByBgItem> data);

    }
}
