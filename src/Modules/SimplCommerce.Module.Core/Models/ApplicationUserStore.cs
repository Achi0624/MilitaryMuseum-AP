using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SimplCommerce.Infrastructure.Models;
using System.Threading;
using SimplCommerce.Module.Core.Data;

namespace SimplCommerce.Module.Core.Models
{
    public class ApplicationUserStore : UserStore<User, IdentityRole<long>, SimplDbContext, long>
    {
        public ApplicationUserStore(SimplDbContext context) : base(context) { }

        public override async Task<IdentityResult> CreateAsync(User user, CancellationToken cancellationToken = default)
        {
            var result = await base.CreateAsync(user, cancellationToken);
            if (result.Succeeded)
            {
                await AddToPreviousPasswordsAsync(user, user.PasswordHash);
            }
            return result;
        }

        public Task AddToPreviousPasswordsAsync(User user, string password)
        {
            user.UserHashHistories.Add(new UserHashHistory() { 
                UserId = user.Id, 
                PasswordHash = password,
                CreatedOn = DateTime.Now,
                ExpiredDate = DateTime.Now,
                IsUsed = true,
            });
            return UpdateAsync(user);
        }

    }
}
