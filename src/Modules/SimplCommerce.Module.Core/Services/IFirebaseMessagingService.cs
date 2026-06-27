using System.Threading.Tasks;

namespace SimplCommerce.Module.Core.Services
{
    public interface IFirebaseMessagingService
    {
        Task<string> SendMessageAsync(string receiverToken, string title, string body, int nonReadCount = 0);
    }
}
