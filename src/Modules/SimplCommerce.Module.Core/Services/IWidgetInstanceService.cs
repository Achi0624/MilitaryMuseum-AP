using System.Linq;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Core.Services
{
    public interface IWidgetInstanceService
    {
        IQueryable<WidgetInstance> GetPublished();

        Task<string> SaveFile(IFormFile file);
    }
}
