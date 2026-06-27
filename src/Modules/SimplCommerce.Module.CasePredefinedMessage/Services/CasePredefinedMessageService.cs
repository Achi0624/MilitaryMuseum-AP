using System.Linq;
using System.Threading.Tasks;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Services;

namespace SimplCommerce.Module.CasePredefinedMessage.Services
{
    public class CasePredefinedMessageService : ICasePredefinedMessageService
    {
        private const string CasePredefinedMessageEntityTypeId = "CasePredefinedMessage";

        private readonly IRepository<Models.CasePredefinedMessage> _messageRepository;
        private readonly IEntityService _entityService;

        public CasePredefinedMessageService(IRepository<Models.CasePredefinedMessage> messageRepository, IEntityService entityService)
        {
            _messageRepository = messageRepository;
            _entityService = entityService;
        }

        public async Task Create(Models.CasePredefinedMessage message)
        {
            using (var transaction = _messageRepository.BeginTransaction())
            {
                _messageRepository.Add(message);
                await _messageRepository.SaveChangesAsync();
                transaction.Commit();
            }
        }

        public async Task Update(Models.CasePredefinedMessage message)
        {
            await _messageRepository.SaveChangesAsync();
        }

        public async Task Delete(long id)
        {
            var message = _messageRepository.Query().First(x => x.Id == id);
            await Delete(message);
        }

        public async Task Delete(Models.CasePredefinedMessage message)
        {
            message.IsDeleted = true;
            await _entityService.Remove(message.Id, CasePredefinedMessageEntityTypeId);
            _messageRepository.SaveChanges();
        }
    }
}
