using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.PhysicalChannel.Models;

namespace SimplCommerce.Module.PhysicalChannel.Services
{
    public class PhysicalChannelService : IPhysicalChannelService
    {
        private const string PhysicalChannelEntityTypeId = "PhysicalChannel";

        private readonly IRepository<Models.PhysicalChannel> _channelRepository;
        private readonly IRepository<PhysicalChannelMeasureData> _measureDataRepository;
        private readonly IRepository<PhysicalChannelMultipleMeasureLocation> _locationRepository;
        private readonly IRepository<PhysicalChannelStoreOpeningSetting> _openRepository;
        private readonly IEntityService _entityService;

        public PhysicalChannelService(IRepository<Models.PhysicalChannel> channelRepository, IRepository<PhysicalChannelMeasureData> measureDataRepository, IRepository<PhysicalChannelMultipleMeasureLocation> locationRepository, IRepository<PhysicalChannelStoreOpeningSetting> openRepository, IEntityService entityService)
        {
            _channelRepository = channelRepository;
            _measureDataRepository = measureDataRepository;
            _locationRepository = locationRepository;
            _openRepository = openRepository;
            _entityService = entityService;
        }

        public  async Task Create(Models.PhysicalChannel physicalChannel ,PhysicalChannelMeasureData measureData, List<PhysicalChannelStoreOpeningSetting> opens, List<PhysicalChannelMultipleMeasureLocation> locations)
        {
            _channelRepository.Add(physicalChannel);
            await _channelRepository.SaveChangesAsync();
            measureData.PC_Id = physicalChannel.Id;
            //_measureDataRepository.Add(measureData);
            //_measureDataRepository.SaveChanges();
            if (locations.Count > 0)
            {
                for (int i = 0; i < locations.Count; i++)
                {
                    var loc = locations[i];
                    loc.PC_Id = physicalChannel.Id;
                }
                _locationRepository.AddRange(locations);
                _locationRepository.SaveChanges();
            }
            if (opens.Count > 0)
            {
                for (int i = 0; i < opens.Count; i++)
                {
                    var loc = opens[i];
                    loc.PC_Id = physicalChannel.Id;
                }
                _openRepository.AddRange(opens);
                _openRepository.SaveChanges();
            }
        }
      
        public async Task Update(Models.PhysicalChannel physicalChannel, PhysicalChannelMeasureData data, List<PhysicalChannelStoreOpeningSetting> opens, List<PhysicalChannelMultipleMeasureLocation> locations)
        {
            await _channelRepository.SaveChangesAsync();
            var dbMeasureData = _measureDataRepository.Query().FirstOrDefault(x => x.PC_Id == physicalChannel.Id);
            if(dbMeasureData != null)
            {
                dbMeasureData.ContactPerson = data.ContactPerson;
                dbMeasureData.ContactCellPhone = data.ContactCellPhone;
                dbMeasureData.ContactEmail = data.ContactEmail;
            }
            else
            {
                data.PC_Id = physicalChannel.Id;
                _measureDataRepository.Add(data);
            }
            _measureDataRepository.SaveChanges();
            
            var dbOpens = _openRepository.Query().Where(x=>x.PC_Id == physicalChannel.Id).ToList();
            if(dbOpens.Count > 0)
            {
                dbOpens.ForEach(O =>{
                    _openRepository.Remove(O);
                });
                _openRepository.SaveChanges();
            }

            var dbLocations = _locationRepository.Query().Where(x => x.PC_Id == physicalChannel.Id).ToList();
            if (dbLocations.Count > 0)
            {
                dbLocations.ForEach(loc => {
                    _locationRepository.Remove(loc);
                });
                _locationRepository.SaveChanges();
            }

            if (locations.Count > 0)
            {
                for (int i = 0; i < locations.Count; i++)
                {
                    var loc = locations[i];
                    loc.PC_Id = physicalChannel.Id;
                }
                _locationRepository.AddRange(locations);
                _locationRepository.SaveChanges();
            }
            if (opens.Count > 0)
            {
                for (int i = 0; i < opens.Count; i++)
                {
                    var loc = opens[i];
                    loc.PC_Id = physicalChannel.Id;
                }
                _openRepository.AddRange(opens);
                _openRepository.SaveChanges();
            }

        }

        public async Task Delete(long id)
        {
            var message = _channelRepository.Query().First(x => x.Id == id);
            await Delete(message);
        }

        public async Task Delete(Models.PhysicalChannel channel)
        {
            channel.Status = true;
            await _entityService.Remove(channel.Id, PhysicalChannelEntityTypeId);
            _channelRepository.SaveChanges();
        }
    }
}
