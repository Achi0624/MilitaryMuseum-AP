using System.Threading.Tasks;
using SimplCommerce.Module.Faq.Models;

namespace SimplCommerce.Module.Faq.Services
{
    public interface IFaqItemService
    {
        void Create(FaqItem FaqItem);

        void Update(FaqItem FaqItem);

        Task Delete(long id);

        Task Delete(FaqItem FaqItem);
    }
}
