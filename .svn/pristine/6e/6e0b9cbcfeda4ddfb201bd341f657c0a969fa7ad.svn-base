using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using SimplCommerce.Infrastructure;
using SimplCommerce.Module.Core.Services;
using EzSmb;
using System.Collections.Generic;
using System.Linq;

namespace SimplCommerce.Module.StorageLocal
{
    public class LocalStorageService : IStorageService
    {
        private const string MediaRootFoler = "user-content";
        private IConfiguration _configuration;

        public LocalStorageService(IConfiguration configuration)
        {
            this._configuration = configuration;
        }

        public string GetMediaUrl(string fileName)
        {
            string mediaPath = _configuration["config:mediaPath"];
            if (mediaPath.StartsWith("http://") || mediaPath.StartsWith("https://"))
            {
                return $"{mediaPath}/{fileName}";
            }
            else
            {
                return $"/{MediaRootFoler}/{fileName}";
            }
        }

        public async Task SaveMediaAsync(Stream mediaBinaryStream, string fileName, string mimeType = null, string folderName = null)
        {
            folderName = folderName?.Trim();
            folderName = string.IsNullOrEmpty(folderName) ? MediaRootFoler : folderName;

            bool mediaAuth = _configuration["config:MediaPathNeedAuth"].Equals("true", StringComparison.OrdinalIgnoreCase);
            if (mediaAuth)
            {
                string folderPath = _configuration["config:mediaPath"];
                string pathAcc = _configuration["config:MediaPathAcc"];
                string pathMima = _configuration["config:MediaPathMima"];
                var rootPath = await Node.GetNode(folderPath, pathAcc, pathMima, true);

                List<string> folderList = folderName.Split("\\").ToList();
                for (int i = 0; i < folderList.Count(); i++)
                {
                    var targetFolder = await rootPath.GetNode(folderName);
                    targetFolder ??= await rootPath.CreateFolder(folderName);
                    if (i + 1 == folderList.Count())
                    {
                        await targetFolder.Write(mediaBinaryStream, fileName);
                    }
                }
            }
            else
            {
                string folderPath = Path.Combine(_configuration["config:mediaPath"], folderName);
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
                var filePath = Path.Combine(_configuration["config:mediaPath"], folderName, fileName);
                using var output = new FileStream(filePath, FileMode.Create);
                await mediaBinaryStream.CopyToAsync(output);
            }
        }

        public async Task DeleteMediaAsync(string fileName)
        {
            var filePath = Path.Combine(GlobalConfiguration.WebRootPath, MediaRootFoler, fileName);
            if (File.Exists(filePath))
            {
                await Task.Run(() => File.Delete(filePath));
            }
        }
    }
}
