using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using SimplCommerce.Infrastructure.Web;
using SimplCommerce.Module.Core.Areas.Core.ViewModels.Account;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using Stripe;

namespace SimplCommerce.Module.Core.Areas.Core.Controllers
{
    [Area("Host")]
    public class MediaController: Controller
    {
        private const string MediaRootFoler = "user-content";
        private readonly IConfiguration _configuration;
        private readonly FileExtensionContentTypeProvider _fileExtensionContentTypeProvider;

        public MediaController(IConfiguration configuration, FileExtensionContentTypeProvider fileExtensionContentTypeProvider)
        {
            _configuration = configuration;
            _fileExtensionContentTypeProvider = fileExtensionContentTypeProvider;
        }

        
        [HttpGet("user-content/{fileName}")]
        public IActionResult GetMedia(string fileName)
        {
            var filePath = Path.Combine(_configuration["config:mediaPath"], MediaRootFoler, fileName);
            System.Diagnostics.Debug.WriteLine("filePath:   " + filePath);
            if (!System.IO.File.Exists(filePath))
            {
                return NotFound();
            }
            else
            {
                string DefaultContentType = "application/octet-stream";
                if (!_fileExtensionContentTypeProvider.TryGetContentType(fileName, out var contentType))
                {
                    contentType = DefaultContentType;
                }
                var f = System.IO.File.ReadAllBytes(filePath);
                return File(f, contentType);
            }
        }

    }
}
