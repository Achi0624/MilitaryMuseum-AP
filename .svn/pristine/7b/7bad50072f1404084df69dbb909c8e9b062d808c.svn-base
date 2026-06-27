using System.Threading.Tasks;
using SimplCommerce.Infrastructure;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Core.Services
{
    public interface ICaptchaService
    {
        string GenerateCheckCode(string type);

        Captcha GetCaptcha(string sessId);

        bool VerifyCheckCode(string sessId, string type, string checkCode);
    }
}
