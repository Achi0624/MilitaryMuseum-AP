using System;
using System.Linq;
using System.Threading.Tasks;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Faq.Models;

namespace SimplCommerce.Module.Faq.Services
{
    public class FaqCategoryService : IFaqCategoryService
    {
        private const string FaqCategoryEntityTypeId = "FaqCategory";

        private readonly IRepository<FaqCategory> _categoryRepository;
        private readonly IEntityService _entityService;

        public FaqCategoryService(IRepository<FaqCategory> categoryRepository, IEntityService entityService)
        {
            _categoryRepository = categoryRepository;
            _entityService = entityService;
        }

        public async Task Create(FaqCategory category)
        {
            using (var transaction = _categoryRepository.BeginTransaction())
            {
                _categoryRepository.Add(category);
                await _categoryRepository.SaveChangesAsync();

                transaction.Commit();
            }
        }

        public async Task Update(FaqCategory category)
        {
            await _categoryRepository.SaveChangesAsync();
        }

        public async Task Delete(long id)
        {
            var category = _categoryRepository.Query().First(x => x.Id == id);
            await Delete(category);
        }

        public async Task Delete(FaqCategory category)
        {
            category.IsDeleted = true;
            await _entityService.Remove(category.Id, FaqCategoryEntityTypeId);
            _categoryRepository.SaveChanges();
        }
    }
}
