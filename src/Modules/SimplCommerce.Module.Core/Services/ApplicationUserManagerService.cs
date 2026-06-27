using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class ApplicationUserManagerService : UserManager<User>, IApplicationUserManagerService
{
    private const int PASSWORD_HISTORY_LIMIT = 3;
    private readonly IRepository<UserHashHistory> _userHashHistoryRepository;
    private readonly IRepository<SystemValue> _systemValueRepository;
    private readonly IPasswordHasher<User> _passwordHasher;

    public ApplicationUserManagerService(
        IUserStore<User> store
        , IOptions<IdentityOptions> optionsAccessor
        , IPasswordHasher<User> passwordHasher
        , IEnumerable<IUserValidator<User>> userValidators
        , IEnumerable<IPasswordValidator<User>> passwordValidators, ILookupNormalizer keyNormalizer
        , IdentityErrorDescriber errors, IServiceProvider services, ILogger<UserManager<User>> logger
        , IRepository<UserHashHistory> userHashHistoryRepository
        , IRepository<SystemValue> systemValueRepository)
        : base(store, optionsAccessor, passwordHasher, userValidators, passwordValidators, keyNormalizer, errors, services, logger)
    {
        _userHashHistoryRepository = userHashHistoryRepository;
        _passwordHasher = passwordHasher;
        _systemValueRepository = systemValueRepository;
    }

    public async Task<IdentityResult> ChangePasswordAsync(User user, string currentPassword, string newPassword, int source)
    {
        if (await IsPreviousPassword(user.Id, newPassword))
        {
            return IdentityResult.Failed(new IdentityError { Description = "新密碼不可與前3次密碼相同" });
        }

        var result = await base.ChangePasswordAsync(user, currentPassword, newPassword);
        if (result.Succeeded)
        {
            var isUsedHash = _userHashHistoryRepository.Query().Where(x => x.UserId == user.Id && x.IsUsed == true).FirstOrDefault();
            if (isUsedHash != null)
            {
                isUsedHash.IsUsed = false;
            }

            var sysValue = await _systemValueRepository.Query().FirstOrDefaultAsync(x => x.Type == (source == 1 ? SimplConstants.APP_PASSWORD_EXPIRY : SimplConstants.BACKEND_PASSWORD_EXPIRY));
            UserHashHistory userHashHistory = new UserHashHistory()
            {
                UserId = user.Id,
                PasswordHash = user.PasswordHash,
                IsUsed = true,
                CreatedOn = DateTime.Now,
                ExpiredDate = DateTime.Now.AddDays(Convert.ToDouble(sysValue.Value))
            };

            _userHashHistoryRepository.Add(userHashHistory);
            await _userHashHistoryRepository.SaveChangesAsync();
        }
        return result;
    }

    public async Task<IdentityResult> ResetPasswordHashAsync(User user, string newPassword)
    {
        if (await IsPreviousPassword(user.Id, newPassword))
        {
            return IdentityResult.Failed(new IdentityError { Description = "新密碼不可與前3次密碼相同" });
        }

        var result = await ResetPasswordAsync(user, newPassword);
        if (!result.Succeeded)
        {
            System.Diagnostics.Debug.WriteLine("Password reset failed:");
            foreach (var error in result.Errors)
            {
                System.Diagnostics.Debug.WriteLine($"Error: {error.Description}");
            }
            return result;
        }

        //var hash = _passwordHasher.HashPassword(user, newPassword);
        //user.PasswordHash = hash;
        //user.LatestUpdatedOn = DateTime.Now;


        var isUsedHash = _userHashHistoryRepository.Query().Where(x => x.UserId == user.Id && x.IsUsed == true).FirstOrDefault();
        if (isUsedHash != null)
        {
            isUsedHash.IsUsed = false;
        }

        UserHashHistory userHashHistory = new UserHashHistory()
        {
            UserId = user.Id,
            PasswordHash = user.PasswordHash,
            IsUsed = true,
            CreatedOn = DateTime.Now,
            ExpiredDate = DateTime.Now.AddDays(90)
        };

        _userHashHistoryRepository.Add(userHashHistory);
        await _userHashHistoryRepository.SaveChangesAsync();
        
        return result;
    }

    public async Task<IdentityResult> ResetPasswordAsync(User user, string newPassword)
    {
        //ThrowIfDisposed();
        if (user == null)
        {
            throw new ArgumentNullException(nameof(user));
        }

        var result = await base.UpdatePasswordHash(user, newPassword, validatePassword: true);
        if (!result.Succeeded)
        {
            return result;
        }
        return await UpdateUserAsync(user);
    }

    protected virtual async Task<IdentityResult> UpdateUserAsync(User user)
    {
        await UpdateNormalizedUserNameAsync(user);
        await UpdateNormalizedEmailAsync(user);
        return await Store.UpdateAsync(user, CancellationToken);
    }

    public async Task<bool> IsPreviousPassword(long userId, string newPassword)
    {
        var user = await FindByIdAsync(userId.ToString());
        if (user == null)
        {
            throw new ArgumentException("Invalid userId", nameof(userId));
        }

        return user.UserHashHistories
            .OrderByDescending(x => x.CreatedOn)
            .Select(x => x.PasswordHash)
            .Take(PASSWORD_HISTORY_LIMIT)
            .Any(hash => _passwordHasher.VerifyHashedPassword(user, hash, newPassword) == PasswordVerificationResult.Success);
    }

}
