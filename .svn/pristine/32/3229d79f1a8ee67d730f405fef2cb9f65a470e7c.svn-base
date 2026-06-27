using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Extensions;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Member.Areas.Member.ViewModels;
using SimplCommerce.Module.Member.Models;

namespace SimplCommerce.Module.Member.Services
{
    public class GetNoticeService :IGetNoticeService
    {
        private readonly IApiLogService _apiLogServiceRepository;
        private readonly IRepository<Notice> _noticeRepository;
        private readonly IWorkContext _workContext;


        public GetNoticeService(
            IApiLogService apiLogServiceRepository,
            IRepository<Notice> noticeRepository,
            IWorkContext workContext)
        {
            _apiLogServiceRepository = apiLogServiceRepository;
            _noticeRepository = noticeRepository;
            _workContext = workContext;

        }

        public async Task<List<NoticeModel>> GetNotice()
            {
                List<NoticeModel> notices = await _noticeRepository.Query()
                    .OrderBy(x => x.Sort)
                    .Select(notice => new NoticeModel
                    {
                        Id = notice.Id,
                        Name = notice.Name,
                        Content = notice.Content,
                        IsPublished = notice.IsPublished,
                        LatestUpdatedOn = notice.LatestUpdatedOn,
                        LatestUpdatedById = notice.LatestUpdatedById
                    })
                    .ToListAsync(); 

                return notices;
            }
        public bool Update(NoticeForm form)
        {
            var success = false;
            var NoticeData = _noticeRepository.Query().Where(x => x.Id == form.Id).FirstOrDefault();
            var currentUser = _workContext.GetCurrentUser();

            //系統操作紀錄所需變數
            string userIp = _workContext.GetUserIp(); //取得使用者的IP
            DateTime now = DateTime.Now;
            var beforeData = new Dictionary<string, object>();
            var afterData = new Dictionary<string, object>();
            var operationData = new Dictionary<string, object>
            {
                { "ID", form.Id },
                { "Name", form.Name }
            };

            if (NoticeData != null)
            {
                if (NoticeData.Name != form.Name)
                {
                    beforeData.Add("Name", NoticeData.Name);
                    afterData.Add("Name", form.Name);
                    NoticeData.Name = form.Name;
                    success = true;
                }
                if (NoticeData.Content != form.Content)
                {
                    beforeData.Add("Content", NoticeData.Content);
                    afterData.Add("Content", form.Content);
                    NoticeData.Content = form.Content;
                    success = true;
                }
                if (NoticeData.IsPublished != form.IsPublished)
                {
                    beforeData.Add("IsPublished", NoticeData.IsPublished);
                    afterData.Add("IsPublished", form.IsPublished);
                    NoticeData.IsPublished = form.IsPublished;
                    success = true;
                }
                if (success)
                {
                    NoticeData.LatestUpdatedById = currentUser.Result.Id;
                    NoticeData.LatestUpdatedOn = DateTime.Now;

                    _noticeRepository.SaveChanges();

                    //系統操作紀錄
                    SystemOperationLog sol = new SystemOperationLog
                    {
                        SystemType = 2,
                        UserId = currentUser.Result.Id,
                        OperationType = OperationType.MODIFY,
                        FunctionId = FunctionConstants.NOTICE,
                        OperationTable = DataBaseConstants.NOTICE,
                        OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                        OperationDataCount = 1,
                        OperationBeforeContent = JsonConvert.SerializeObject(beforeData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                        OperationAfterContent = JsonConvert.SerializeObject(afterData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                        UserIp = userIp,
                        OperationTime = now
                    };

                    //儲存
                    _apiLogServiceRepository.AddOperationLog(sol);
                }
                success = true;
            }

            return success;
        }
    }
}
