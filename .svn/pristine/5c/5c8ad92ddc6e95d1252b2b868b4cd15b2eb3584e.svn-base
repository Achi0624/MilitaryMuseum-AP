using System.Linq;
using System.Threading.Tasks;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Services;

namespace SimplCommerce.Module.Case.Services
{
    public class CaseCategoryService : ICaseCategoryService
    {
        private const string EntityTypeId = "CaseCategory";

        private readonly IRepository<Core.Models.CaseCategory> _repository;
        private readonly IEntityService _entityService;

        public CaseCategoryService(IRepository<Core.Models.CaseCategory> repository, IEntityService entityService)
        {
            _repository = repository;
            _entityService = entityService;
        }

        public async Task Create(Core.Models.CaseCategory message)
        {
            using (var transaction = _repository.BeginTransaction())
            {
                _repository.Add(message);
                await _repository.SaveChangesAsync();
                transaction.Commit();
            }
        }

        public async Task Update(Core.Models.CaseCategory message)
        {
            await _repository.SaveChangesAsync();
        }

        public async Task Delete(long id)
        {
            var category = _repository.Query().First(x => x.Id == id);
            await Delete(category);
        }

        public async Task Delete(Core.Models.CaseCategory category)
        {
            category.IsDeleted = true;
            await _entityService.Remove(category.Id, EntityTypeId);
            _repository.SaveChanges();
        }

        public string queryCaseCategoryName(long Id)
        {
            return _repository.Query().Where(x => x.Id == Id).Select(x => x.Name).FirstOrDefault();
        }
    }
}
