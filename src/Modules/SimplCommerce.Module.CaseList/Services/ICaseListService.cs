using System.Threading.Tasks;

namespace SimplCommerce.Module.CaseList.Services
{
    public interface ICaseListService
    {
        Task Create(Models.CaseItem caseItem);

        Task Update(Models.CaseItem caseItem);

        Task Delete(long id);

        Task Delete(Models.CaseItem caseItem);
    }
}
