using System;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Models;
using System.Net.Http.Headers;
using Microsoft.Extensions.Logging;
using SimplCommerce.Module.Core.Areas.Core.Controllers;
using System.Globalization;

namespace SimplCommerce.Module.Core.Services
{
    public class WidgetInstanceService : IWidgetInstanceService
    {
        private readonly ILogger _logger;
        private IRepository<WidgetInstance> _widgetInstanceRepository;
        private readonly IMediaService _mediaService;

        public WidgetInstanceService(IRepository<WidgetInstance> widgetInstanceRepository
            , IMediaService mediaService
            , ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<ExternalApiController>();
            _widgetInstanceRepository = widgetInstanceRepository;
            _mediaService = mediaService;
        }

        public IQueryable<WidgetInstance> GetPublished()
        {
            var now = DateTimeOffset.Now;
            return _widgetInstanceRepository.Query().Where(x =>
                x.PublishStart.HasValue && x.PublishStart < now
                && (!x.PublishEnd.HasValue || x.PublishEnd > now));
        }

        public async Task<string> SaveFile(IFormFile file)
        {
            var originalFileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
            string newFileName = GetNewFileName(file);
            await _mediaService.SaveMediaAsync(file.OpenReadStream(), newFileName, file.ContentType);
            return newFileName;
        }

        public string GetNewFileName(IFormFile file)
        {
            // 解析原始檔案名稱
            var originalFileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');

            // 取得副檔名
            var fileExtension = System.IO.Path.GetExtension(originalFileName);

            // 去除副檔名的原始檔案名稱
            var fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(originalFileName);

            // 取得當前時間並格式化為所需的時間戳記
            var timeStamp = DateTime.Now.ToString("yyyyMMddHHmm", CultureInfo.InvariantCulture);

            // 結合原始檔案名稱與時間戳記
            var newFileName = $"{fileNameWithoutExtension}_{timeStamp}{fileExtension}";

            return newFileName;
        }
    }
}
