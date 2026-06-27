using System.Linq;
using System.Threading.Tasks;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Services;

namespace SimplCommerce.Module.CaseList.Services
{
    public class CaseReplyService : ICaseReplyService
    {
        private const string EntityTypeId = "CaseReplyList";

        private readonly IRepository<Models.CaseReply> _repository;
        private readonly IEntityService _entityService;

        public CaseReplyService(IRepository<Models.CaseReply> repository, IEntityService entityService)
        {
            _repository = repository;
            _entityService = entityService;
        }

        public async Task Create(Models.CaseReply caseReply)
        {
            using (var transaction = _repository.BeginTransaction())
            {
                _repository.Add(caseReply);
                await _repository.SaveChangesAsync();
                transaction.Commit();
            }
        }
    }
}
