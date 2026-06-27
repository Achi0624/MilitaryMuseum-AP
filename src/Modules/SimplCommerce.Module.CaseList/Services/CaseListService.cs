using System.Linq;
using System.Threading.Tasks;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Services;

namespace SimplCommerce.Module.CaseList.Services
{
    public class CaseListService : ICaseListService
    {
        private const string EntityTypeId = "CaseList";

        private readonly IRepository<Models.CaseItem> _repository;
        private readonly IEntityService _entityService;

        public CaseListService(IRepository<Models.CaseItem> repository, IEntityService entityService)
        {
            _repository = repository;
            _entityService = entityService;
        }

        public async Task Create(Models.CaseItem caseItem)
        {
            using (var transaction = _repository.BeginTransaction())
            {
                _repository.Add(caseItem);
                await _repository.SaveChangesAsync();
                transaction.Commit();
            }
        }

        public async Task Update(Models.CaseItem caseItem)
        {
            await _repository.SaveChangesAsync();
        }

        public async Task Delete(long id)
        {
            var caseItem = _repository.Query().First(x => x.Id == id);
            await Delete(caseItem);
        }

        public async Task Delete(Models.CaseItem caseItem)
        {
            //caseItem.IsDeleted = true;
            await _entityService.Remove(caseItem.Id, EntityTypeId);
            _repository.SaveChanges();
        }
    }
}
