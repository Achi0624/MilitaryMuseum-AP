using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Infrastructure;
using SimplCommerce.Module.Core.Models;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;

namespace SimplCommerce.Module.Core.Extensions
{
    public class WorkContext : IWorkContext
    {
        private const string UserGuidCookiesName = "SimplUserGuid";
        private const long GuestRoleId = 3;

        private User _currentUser;
        private UserManager<User> _userManager;
        private HttpContext _httpContext;
        private IRepository<User> _userRepository;
        private readonly IConfiguration _configuration;
        private readonly IRepository<Function> _functionRepository;
        private readonly IRepository<Privilege> _privilegeRepository;

        public WorkContext(UserManager<User> userManager,
                           IHttpContextAccessor contextAccessor,
                           IRepository<User> userRepository,
                           IConfiguration configuration,
                           IRepository<Function> functionRepository,
                           IRepository<Privilege> privilegeRepository)
        {
            _userManager = userManager;
            _httpContext = contextAccessor.HttpContext;
            _userRepository = userRepository;
            _configuration = configuration;
            _functionRepository = functionRepository;
            _privilegeRepository = privilegeRepository;
        }

        public async Task<User> GetCurrentUser()
        {
            if (_currentUser != null)
            {
                return _currentUser;
            }

            var contextUser = _httpContext.User;
            _currentUser = await _userManager.GetUserAsync(contextUser);

            if (_currentUser != null)
            {
                return _currentUser;
            }

            var userGuid = GetUserGuidFromCookies();
            if (userGuid.HasValue)
            {
                _currentUser = _userRepository.Query().Include(x => x.Roles).FirstOrDefault(x => x.UserGuid == userGuid);
            }

            if (_currentUser != null && _currentUser.Roles.Count == 1 && _currentUser.Roles.First().RoleId == GuestRoleId)
            {
                return _currentUser;
            }

            userGuid = Guid.NewGuid();
            var dummyEmail = string.Format("{0}@guest.simplcommerce.com", userGuid);
            _currentUser = new User
            {
                FullName = "Guest",
                UserGuid = userGuid.Value,
                Email = dummyEmail,
                UserName = dummyEmail,
                Culture = _configuration.GetValue<string>("Global.DefaultCultureUI") ?? GlobalConfiguration.DefaultCulture
            };
            //var abc = await _userManager.CreateAsync(_currentUser, "is&^*#YQOiH091huaskjdahs");
            //await _userManager.AddToRoleAsync(_currentUser, "guest");
            SetUserGuidCookies();
            return _currentUser;
        }

        private Guid? GetUserGuidFromCookies()
        {
            if (_httpContext.Request.Cookies.ContainsKey(UserGuidCookiesName))
            {
                return Guid.Parse(_httpContext.Request.Cookies[UserGuidCookiesName]);
            }

            return null;
        }

        private void SetUserGuidCookies()
        {
            _httpContext.Response.Cookies.Append(UserGuidCookiesName, _currentUser.UserGuid.ToString(), new CookieOptions
            {
                Expires = DateTime.UtcNow.AddYears(5),
                HttpOnly = true,
                IsEssential = true,
                SameSite = SameSiteMode.Strict
            });
        }

        public string GetUserIp()
        {
            string ipAddress = _httpContext.Request.Headers["X-Forwarded-For"];

            if (string.IsNullOrEmpty(ipAddress))
            {
                ipAddress = _httpContext.Connection.RemoteIpAddress?.ToString();
            }

            return ipAddress;
        }


        public List<Function> GetFunctions()
        {
            var userDetail = _userRepository.Query().Include(x => x.Roles).Where(x => x.Id == _currentUser.Id).FirstOrDefault();
            if (userDetail == null || userDetail.Roles == null || userDetail.Roles.Count == 0)
            {
                return new List<Function>();
            }
            long roleId = userDetail.Roles[0].RoleId;
            var functionIdList = _privilegeRepository.Query().Include(x => x.Function).Where(x => x.RoleId == roleId).Select(x=>x.FunctionId).ToList();
            List<Function> funcList = _functionRepository.Query().Where(x => functionIdList.Contains(x.Id)).ToList();
            if (funcList.Count > 0)
            {
                return funcList;
            }
            else
            {
                //throw new InvalidOperationException("No functions found.");
                return new List<Function>();
            }
        }
    }
}
