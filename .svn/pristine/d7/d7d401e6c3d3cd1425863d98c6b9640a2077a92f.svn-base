using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Data;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Core.Services
{
    public class CaptchaService : ICaptchaService
    {
        public static readonly string TYPE_LOGIN = "login";
        public static readonly string TYPE_REGISTER = "register";
        public static readonly string TYPE_REMOVE_ACCOUNT = "rmAccount";
        public static readonly string TYPE_CS_ADD_CASE = "csAddCase";
        public static readonly string TYPE_USER_ADD = "userAdd";
        private readonly List<string> TypeList = new() { TYPE_LOGIN, TYPE_REGISTER, TYPE_REMOVE_ACCOUNT, TYPE_CS_ADD_CASE, TYPE_USER_ADD };

        private readonly ILogger _logger;

        private readonly IRepository<Captcha> _captchaRepository;
        private readonly SimplDbContext _dbContext;

        public CaptchaService(IRepository<Captcha> captchaRepository, SimplDbContext dbContext, ILoggerFactory loggerFactory)
        {
            _captchaRepository = captchaRepository;
            _dbContext = dbContext;
            _logger = loggerFactory.CreateLogger<CaptchaService>();
        }

        public string GenerateCheckCode(string type)
        {
            RemoveExpired();
            if (TypeList.Contains(type))
            {
                string RandomCode = GenerateCode(6);
                string SessId = Guid.NewGuid().ToString();
                _captchaRepository.Add(new Captcha()
                {
                    SessId = SessId,
                    Type = type,
                    CheckCode = RandomCode,
                    CreateDate = DateTime.Now,
                    ExpiredDate = DateTime.Now.AddMinutes(30)
                });
                _captchaRepository.SaveChanges();
                return SessId;
            }
            else
            {
                return null;
            }
        }

        public bool VerifyCheckCode(string sessId, string type, string checkCode)
        {
            if (string.IsNullOrWhiteSpace(sessId) || string.IsNullOrWhiteSpace(checkCode)) return false;
            sessId = sessId.Trim();
            checkCode = checkCode.Trim().ToUpper();
            Captcha captcha = _captchaRepository.Query().Where(x => x.SessId == sessId && x.Type == type && x.ExpiredDate > DateTime.Now).FirstOrDefault();
            if (captcha == null) return false;
            if (string.IsNullOrWhiteSpace(captcha.CheckCode) || !checkCode.Equals(captcha.CheckCode.Trim().ToUpper())) return false;
            return true;
        }

        public Captcha GetCaptcha(string sessId)
        {
            return _captchaRepository.Query().Where(x => x.SessId == sessId && x.ExpiredDate > DateTime.Now).FirstOrDefault();
        }

        private void RemoveExpired()
        {
            try
            {
                string sql = "delete from Core_Captcha where ExpiredDate < @date";
                object[] paramItems = new object[]
                {
                    new SqlParameter("@date", DateTime.Now),
                };
                int execResult = _dbContext.Database.ExecuteSqlRaw(sql, paramItems);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "RemoveExpired has error.");
            }
        }

        private string GenerateCode(int length)
        {
            string RandomCode = string.Empty;
            byte[] num = new byte[100];
            RandomNumberGenerator rng = RandomNumberGenerator.Create();
            rng.GetBytes(num);
            //"2","3","4","5","6","7","8",
            string[] alphaNumericChars = {
                "A","B","C","D","E","H","K","M","N","P","S","U","V","W","X","Y","Z",
                "a","b","c","d","e","h","k","m","n","p","s","u","v","w","x","y","z"
            };

            for (int i = 0; i < 100; i++)
            {
                int rnd = Convert.ToInt32(num[i]);
                for (int j = 0; j < alphaNumericChars.Length; j++)
                {
                    string str = ((char)rnd).ToString();
                    if (str.Equals(alphaNumericChars[j]))
                    {
                        RandomCode += str;
                        break;
                    }
                }
                if (RandomCode.Length == length)
                {
                    break;
                }
            }

            return RandomCode;
        }
    }
}
