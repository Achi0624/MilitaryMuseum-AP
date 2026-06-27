using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Areas.Core.ViewModels.Account;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Core.Areas.Core.Controllers
{
    [Area("Core")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class DashboardController : Controller
   {
        private readonly UserManager<User> _userManager;
        private readonly IRepository<UserHashHistory> _userHashHistoryRepository;

        public DashboardController(UserManager<User> userManager
            , IRepository<UserHashHistory> userHashHistoryRepository)
        {
            _userManager = userManager;
            _userHashHistoryRepository = userHashHistoryRepository;
        }

        [Route("admin/dashboard-tpl")]
        public async Task<IActionResult> HomeTemplate()
        {
            var user = await _userManager.GetUserAsync(User);
            //System.Diagnostics.Debug.WriteLine($"HomeTemplate, USER: Id:{user.Id}, fullName:{user.FullName}");
            if (user == null)
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }

            bool IsPasswordExpiry = await CheckIfPasswordExpired(user);

            return View(new DashboardViewModel { IsPasswordExpiry = IsPasswordExpiry });
        }

        private async Task<bool> CheckIfPasswordExpired(User user)
        {
            // 在這裡檢查密碼是否過期，這只是個例子
            DateTime now = DateTime.Now;

            var hashHistory = await _userHashHistoryRepository.Query().Where(x => x.UserId == user.Id && x.IsUsed).FirstOrDefaultAsync();
            if (hashHistory == null) return false;

            if (now < hashHistory.ExpiredDate) return false;

            return true;
        }


        //[Route("admin/dashboard-tpl")]
        //public IActionResult HomeTemplate()
        //{
        //    return View();
        //}
    }
}
