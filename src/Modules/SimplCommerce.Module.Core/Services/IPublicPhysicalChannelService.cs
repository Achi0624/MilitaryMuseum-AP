using System.Collections.Generic;
using System.Threading.Tasks;

namespace SimplCommerce.Module.Core.Services
{
    public interface IPublicPhysicalChannelService
    {
        PhysicalChannel.Models.PhysicalChannel GetPhysicalChannel(string storeNo);
    }
}
