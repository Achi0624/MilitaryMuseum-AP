using System.IO;
using System.Linq;
using System.Threading.Tasks;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Core.Services
{
    public class MediaService : IMediaService
    {
        private readonly IRepository<Media> _mediaRepository;
        private readonly IStorageService _storageService;
        private readonly IRepository<ProductFile> _productFileRepository;

        public MediaService(IRepository<Media> mediaRepository, IStorageService storageService, IRepository<ProductFile> productFileRepository)
        {
            _mediaRepository = mediaRepository;
            _storageService = storageService;
            _productFileRepository = productFileRepository;
        }

        public string GetMediaUrl(Media media)
        {
            if (media == null)
            {
                return GetMediaUrl("no-image.png");
            }

            return GetMediaUrl(media.FileName);
        }

        public string GetMediaUrl(string fileName)
        {
            return _storageService.GetMediaUrl(fileName);
        }

        public string GetThumbnailUrl(Media media)
        {
            return GetMediaUrl(media);
        }

        public string GetProductThumbnailUrl(long productId)
        {
            string fileName = GetProductThumbnailFileName(productId);
            if (string.IsNullOrWhiteSpace(fileName))
            {
                return "";
            }
            else
            {
                return GetMediaUrl(fileName);
            }
        }

        public string GetProductThumbnailFileName(long productId)
        {
            ProductFile pf = _productFileRepository.Query().Where(x => x.ProductId == productId && x.FileDisplayPlace == 1).FirstOrDefault();
            if (pf != null)
            {
                return pf.FileName;
            }
            else
            {
                return "";
            }
        }

        public Task SaveMediaAsync(Stream mediaBinaryStream, string fileName, string mimeType = null, string folderName = null)
        {
            return _storageService.SaveMediaAsync(mediaBinaryStream, fileName, mimeType, folderName);
        }

        public Task DeleteMediaAsync(Media media)
        {
            _mediaRepository.Remove(media);
            return DeleteMediaAsync(media.FileName);
        }

        public Task DeleteMediaAsync(string fileName)
        {
            return _storageService.DeleteMediaAsync(fileName);
        }
    }
}
