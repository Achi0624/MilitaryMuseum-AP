using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Orders.Models;

namespace SimplCommerce.Module.Core.Services
{
    public interface IApplicationUserManagerService
    {
        Task<IdentityResult> ChangePasswordAsync(User user, string currentPassword, string newPassword, int source);
        
        Task<IdentityResult> ResetPasswordHashAsync(User user, string newPassword);

        Task<bool> IsPreviousPassword(long userId, string newPassword);
    }
}
