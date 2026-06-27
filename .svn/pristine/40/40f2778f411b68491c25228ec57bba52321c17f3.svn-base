using System.Linq;
using System.Threading.Tasks;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Services;

namespace SimplCommerce.Module.CaseCategory.Services
{
    public class CaseCategoryService : ICaseCategoryService
    {
        private const string EntityTypeId = "CaseCategory";

        private readonly IRepository<Models.CaseCategory> _repository;
        private readonly IEntityService _entityService;

        public CaseCategoryService(IRepository<Models.CaseCategory> repository, IEntityService entityService)
        {
            _repository = repository;
            _entityService = entityService;
        }

        public async Task Create(Models.CaseCategory message)
        {
            using (var transaction = _repository.BeginTransaction())
            {
                _repository.Add(message);
                await _repository.SaveChangesAsync();
                transaction.Commit();
            }
        }

        public async Task Update(Models.CaseCategory message)
        {
            await _repository.SaveChangesAsync();
        }

        public async Task Delete(long id)
        {
            var category = _repository.Query().First(x => x.Id == id);
            await Delete(category);
        }

        public async Task Delete(Models.CaseCategory category)
        {
            category.IsDeleted = true;
            await _entityService.Remove(category.Id, EntityTypeId);
            _repository.SaveChanges();
        }
    }
}
