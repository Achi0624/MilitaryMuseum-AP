using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Core.Services.Util;

namespace SimplCommerce.Module.Core.Areas.Core.Controllers
{
    [Area("Core")]
    [Route("UserPointsSummary")]
    public class UserPointsSummaryController : Controller
    {
        private readonly ILogger _logger;
        private readonly IUserPointsSummaryService _userPointsSummaryService;

        public UserPointsSummaryController(ILoggerFactory loggerFactory
            , IUserPointsSummaryService userPointsSummaryService)
        {
            _logger = loggerFactory.CreateLogger<UserPointsSummaryController>();
            _userPointsSummaryService = userPointsSummaryService;
        }

        /// <summary>
        ///  點數摘要建立&回填
        /// </summary>
        /// <returns></returns>
        [HttpPost("CreateAndUpdateUserPointSummary")]
        public async Task<IActionResult> CreateAndUpdateUserPointSummary(int year)
        {
            if (!IsAuth()) { return Forbid(); }

            DateTime currentDate = DateTime.Now;
            string execDesc = $"點數摘要建立&回填";
            try
            {
                _logger.LogInformation($"{execDesc}開始");
                await _userPointsSummaryService.CreateAndUpdateUserPointSummary(year);
                _logger.LogInformation($"{execDesc}結束");
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest();
            }
        }

        private bool IsAuth()
        {
            _logger.LogDebug("remoteIpAddress: {remoteIpAddress}", HttpContext.Connection.RemoteIpAddress);
            return new List<string> { "::1", "localhost", "127.0.0.1" }.Contains(HttpContext.Connection.RemoteIpAddress?.ToString() ?? string.Empty);
        }
    }
}
