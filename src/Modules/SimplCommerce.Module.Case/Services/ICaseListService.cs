using System.Threading.Tasks;
using NPOI.SS.UserModel;
using SimplCommerce.Module.Case.Areas.Case.ViewModels;
using SimplCommerce.Module.Core.Models;


namespace SimplCommerce.Module.Case.Services
{
    public interface ICaseListService
    {
        Task Create(Core.Models.Case caseItem);

        Task Update(Core.Models.Case caseItem);

        Task Delete(long id);

        Task Delete(Core.Models.Case caseItem);

        Task<Dictionary<string, object>> QueryCaseList(CaseListQueryForm form);

        Task<int> CloseCase(long caseId);

        List<CaseExport> QueryCaseListForExport(CaseListQueryForm form);

        IWorkbook BgExportCase(List<CaseExport> caseList);
    }
}
