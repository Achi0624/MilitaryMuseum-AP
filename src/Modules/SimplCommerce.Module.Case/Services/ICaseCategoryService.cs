using System.Threading.Tasks;

namespace SimplCommerce.Module.Case.Services
{
    public interface ICaseCategoryService
    {
        Task Create(Core.Models.CaseCategory message);

        Task Update(Core.Models.CaseCategory message);

        Task Delete(long id);

        Task Delete(Core.Models.CaseCategory message);

        string queryCaseCategoryName(long Id);
    }
}
