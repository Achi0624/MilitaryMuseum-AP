using System.Threading.Tasks;
using System.Collections.Generic;
using SimplCommerce.Module.Member.Areas.Member.ViewModels;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Core.Models;
using NPOI.SS.UserModel;

namespace SimplCommerce.Module.Member.Services
{
    public interface IUserExperienceService
    {
        Task<UserExperienceQueryResponse> Query(UserExperienceQueryForm form, long userId);

        Task<UserExperienceResponse> Save(UserExperienceSaveForm form, User user);

        Task<UserExperienceQueryByBgResponse> QueryByBg(UserExperienceQueryByBgForm form);

        Task<UserExperienceQueryByReportResponse> QueryByReport(UserExperienceQueryByReportForm form);

        IWorkbook BgExportAPP(List<UserExperienceByBgItem> data);
        
        IWorkbook BgExportPc(List<UserExperienceByBgItem> data);
        
        IWorkbook BgExportPcReport(List<UserExperienceByReportItem> data);
    }
}
