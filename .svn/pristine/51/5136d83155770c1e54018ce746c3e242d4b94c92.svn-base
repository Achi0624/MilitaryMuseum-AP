using System.Linq;
using System.Threading.Tasks;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Services;

namespace SimplCommerce.Module.Case.Services
{
    public class CaseReplyService : ICaseReplyService
    {
        private const string EntityTypeId = "CaseReplyList";

        private readonly IRepository<Core.Models.CaseReply> _repository;
        private readonly IEntityService _entityService;

        public CaseReplyService(IRepository<Core.Models.CaseReply> repository, IEntityService entityService)
        {
            _repository = repository;
            _entityService = entityService;
        }

        public async Task Create(Core.Models.CaseReply caseReply)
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
