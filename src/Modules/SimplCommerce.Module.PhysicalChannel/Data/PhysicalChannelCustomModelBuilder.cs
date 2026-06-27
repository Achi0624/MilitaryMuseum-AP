using System.Security.Cryptography.X509Certificates;
using Microsoft.EntityFrameworkCore;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.PhysicalChannel.Models;

namespace SimplCommerce.Module.PhysicalChannel.Data
{
    public class PhysicalChannelCustomModelBuilder : ICustomModelBuilder
    {
        public void Build(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SystemValue>().ToTable("System_Value");

            //modelBuilder.Entity<Models.PhysicalChannel>().ToTable("PhysicalChannel");

            modelBuilder.Entity<Models.PhysicalChannel>(p => 
            {
                p.HasOne(x => x.CreatedBy).WithMany() .HasForeignKey(x => x.CreatedById);
                p.HasOne(x => x.LatestUpdatedBy).WithMany().HasForeignKey(x => x.LatestUpdatedById);
                p.HasOne(x => x.measureData).WithOne().HasForeignKey<PhysicalChannelMeasureData>(x=>x.PC_Id);
                p.HasMany(x => x.opens).WithOne().HasForeignKey(x=>x.PC_Id);
                p.HasMany(x => x.locations).WithOne().HasForeignKey(x => x.PC_Id);
                p.ToTable("PhysicalChannel");
            });

            modelBuilder.Entity<Models.PhysicalChannelStoreOpeningSetting>(d => {
                d.ToTable("PhysicalChannel_StoreOpeningSetting");
            });

            modelBuilder.Entity<Models.PhysicalChannelMeasureData>(d => {
                d.ToTable("PhysicalChannel_MeasureData");
            });

            modelBuilder.Entity<Models.PhysicalChannelMultipleMeasureLocation>(d => {
                d.ToTable("PhysicalChannel_MultipleMeasureLocation");
            });

        }
    }
}
