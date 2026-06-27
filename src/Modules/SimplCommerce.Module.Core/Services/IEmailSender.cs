using System.Threading.Tasks;

namespace SimplCommerce.Module.Core.Services
{
    public interface IEmailSender
    {
        Task SendEmailAsync(string email, string subject, string message, bool isHtml = false);

        Task SendEmailWithFileAsync(string email, string subject, string message, byte[] fileContent, string fileName, string contentType, bool isHtml = false);
    }
}
