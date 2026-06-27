using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Services;

namespace SimplCommerce.Module.CaseList.Services
{
    public class CaseAttachFileService : ICaseAttachFileService
    {
        private const string EntityTypeId = "CaseAttachFile";

        private readonly IRepository<Models.CaseAttachFile> _repository;
        private readonly IEntityService _entityService;

        public CaseAttachFileService(IRepository<Models.CaseAttachFile> repository, IEntityService entityService)
        {
            _repository = repository;
            _entityService = entityService;
        }

        public async Task Create(Models.CaseAttachFile caseAttachFile)
        {
            using (var transaction = _repository.BeginTransaction())
            {
                _repository.Add(caseAttachFile);
                await _repository.SaveChangesAsync();
                transaction.Commit();
            }
        }
        public async Task CreateRange(List<Models.CaseAttachFile> caseAttachFile)
        {
            using (var transaction = _repository.BeginTransaction())
            {
                _repository.AddRange(caseAttachFile);
                await _repository.SaveChangesAsync();
                transaction.Commit();
            }
        }
    }
}
