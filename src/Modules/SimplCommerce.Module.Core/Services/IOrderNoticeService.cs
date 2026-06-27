using System.Globalization;
using System.Threading.Tasks;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Core.Services
{
    public interface IOrderNoticeService
    {
        public GetUserForm GetUser(string token);

        Task<bool> OrderNotice(OrderNoticeForm form);

        Task<bool> MeasureOrderNotice(OrderNoticeForm form);

        public Task<bool> OrderNotPickedUp();
    }

}
