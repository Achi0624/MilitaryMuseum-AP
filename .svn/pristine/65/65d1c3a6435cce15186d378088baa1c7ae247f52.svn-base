using System.Collections.Generic;
using System.Threading.Tasks;
using SimplCommerce.Module.PhysicalChannel.Models;

namespace SimplCommerce.Module.PhysicalChannel.Services
{
    public interface IPhysicalChannelService
    {
        Task Create(Models.PhysicalChannel physicalChannel, PhysicalChannelMeasureData data, List<PhysicalChannelStoreOpeningSetting> opens, List<PhysicalChannelMultipleMeasureLocation> locations);

        Task Update(Models.PhysicalChannel physicalChannel, PhysicalChannelMeasureData data, List<PhysicalChannelStoreOpeningSetting> opens, List<PhysicalChannelMultipleMeasureLocation> locations);

        Task Delete(long id);

        Task Delete(Models.PhysicalChannel channel);
    }
}
