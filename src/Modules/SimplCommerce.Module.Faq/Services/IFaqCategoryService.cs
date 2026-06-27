using System.Threading.Tasks;
using SimplCommerce.Module.Faq.Models;

namespace SimplCommerce.Module.Faq.Services
{
    public interface IFaqCategoryService
    {
        Task Create(FaqCategory category);

        Task Update(FaqCategory category);

        Task Delete(long id);

        Task Delete(FaqCategory category);
    }
}
