using System.Linq;
using System.Threading.Tasks;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Orders.Models;

namespace SimplCommerce.Module.Core.Services
{
    public class PublicPhysicalChannelService : IPublicPhysicalChannelService
    {
        private readonly IRepository<PhysicalChannel.Models.PhysicalChannel> _physicalChannelRepository;

        public PublicPhysicalChannelService(IRepository<PhysicalChannel.Models.PhysicalChannel> physicalChannelRepository)
        {
            _physicalChannelRepository = physicalChannelRepository;
        }

        public PhysicalChannel.Models.PhysicalChannel GetPhysicalChannel(string storeNo)
        {
            var physicalChannel = _physicalChannelRepository.Query().Where(x => x.StoreNo.Equals(storeNo)).FirstOrDefault();

            return physicalChannel;
        }
    }
}
