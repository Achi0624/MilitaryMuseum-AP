using System.Linq;
using System.Threading.Tasks;
using SimplCommerce.Module.Faq.Models;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Services;

namespace SimplCommerce.Module.Faq.Services
{
    public class FaqItemService : IFaqItemService
    {
        private const string FaqItemEntityTypeId = "FaqItem";

        private readonly IRepository<FaqItem> _faqItemRepository;
        private readonly IEntityService _entityService;

        public FaqItemService(IRepository<FaqItem> faqItemRepository, IEntityService entityService)
        {
            _faqItemRepository = faqItemRepository;
            _entityService = entityService;
        }

        public void Create(FaqItem FaqItem)
        {
            if( FaqItem != null)
            {
                using (var transaction = _faqItemRepository.BeginTransaction())
                {
                    _faqItemRepository.Add(FaqItem);
                    _faqItemRepository.SaveChanges();

                    transaction.Commit();
                }
            }
        }

        public void Update(FaqItem FaqItem)
        {
            if (FaqItem != null)
            {
                _faqItemRepository.SaveChanges();
            }
        }

        public async Task Delete(long id)
        {
            var FaqItem = _faqItemRepository.Query().First(x => x.Id == id);
            await Delete(FaqItem);
        }

        public async Task Delete(FaqItem FaqItem)
        {
            if (FaqItem != null)
            {
                FaqItem.IsDeleted = true;
                await _entityService.Remove(FaqItem.Id, FaqItemEntityTypeId);
                _faqItemRepository.SaveChanges();
            }
        }
    }
}
