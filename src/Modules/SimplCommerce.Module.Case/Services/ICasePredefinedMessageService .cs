using System.Threading.Tasks;

namespace SimplCommerce.Module.Case.Services
{
    public interface ICasePredefinedMessageService
    {
        Task Create(Models.CasePredefinedMessage message);

        Task Update(Models.CasePredefinedMessage message);

        Task Delete(long id);

        Task Delete(Models.CasePredefinedMessage message);
    }
}
