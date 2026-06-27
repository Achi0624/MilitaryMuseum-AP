using System.Threading.Tasks;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Core.Services
{
    public interface IMessageSendLogService
    {
        object GetMessageSendLogList(MessageSendLogForm form);

        object GetMessageBatchList(MessageSendBatchForm form);

        MessageSendBatch GetMessageSendBatch(long id);

        Task<int> CreateMessageSendBatch(PostMessageSendBatchForm form);

        Task<int> EditMessageSendBatch(PostMessageSendBatchForm form);

        int QueryNonReadCount(long userId);
    }
}
