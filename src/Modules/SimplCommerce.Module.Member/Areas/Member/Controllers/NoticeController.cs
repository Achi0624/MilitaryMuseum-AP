using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using Microsoft.AspNetCore.Mvc;
using SimplCommerce.Module.Member.Areas.Member.ViewModels;
using SimplCommerce.Module.Member.Services;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Member.Models;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;

namespace SimplCommerce.Module.Member.Areas.Member.Controllers
{
    [ApiController]
    [Area("Member")]
    [Route("api/notice")]
    public class NoticeController : ControllerBase
    {
        private readonly IGetNoticeService _getNoticeService;
        private readonly IRepository<Notice> _noticeRepository;
        private readonly ILogger _logger;


        public NoticeController(IGetNoticeService getNoticeService,
            ILoggerFactory loggerFactory,
            IRepository<Notice> noticeRepository)
        {
            _logger = loggerFactory.CreateLogger<NoticeController>();
            _getNoticeService = getNoticeService;
            _noticeRepository = noticeRepository;
        }

        [HttpGet("getnotices")]
        public async Task<IActionResult> GetNotices()
        {
            try
            {
                List<NoticeModel> notices = await _getNoticeService.GetNotice();
                return Ok(notices);
            }
            catch (Exception ex)
            {
                // 處理例外情況並返回相應的錯誤狀態
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }
        [HttpPost("getnotices/{Id}")]
        public async Task<IActionResult> GetNoticeById(long Id)
        {
            var notice = await _noticeRepository.Query().Where(x => x.Id == Id).FirstOrDefaultAsync();
            if(notice == null)
            {
                return NotFound();
            }
            var model = new NoticeModel
            {
                Id = notice.Id,
                Name = notice.Name,
                Content = notice.Content,
                IsPublished = notice.IsPublished,
                LatestUpdatedOn = notice.LatestUpdatedOn,
                LatestUpdatedById = notice.LatestUpdatedById

            };
            return Ok(model);
        }
        /// <summary>
        /// 後臺文字內容編輯
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("update")]
        //[Authorize(Roles = "admin")]
        public async Task<IActionResult> Update([FromBody] NoticeForm model)
        {
            try
            {
                // 模型驗證
                if (!ModelState.IsValid)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "表單數據驗證失敗",
                        errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))
                    });
                }

                // 更新結果處理
                var result = _getNoticeService.Update(model);

                if (result)
                {
                    return Ok(new
                    {
                        success = true,
                        message = "更新成功"
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "更新失敗"
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "文字內容編輯更新失敗");
                return StatusCode(500, new
                {
                    success = false,
                    message = "伺服器內部錯誤"
                });
            }
        }

    }
}
