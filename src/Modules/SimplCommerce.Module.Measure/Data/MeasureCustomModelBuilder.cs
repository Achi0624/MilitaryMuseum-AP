using Microsoft.EntityFrameworkCore;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Measure.Models;

namespace SimplCommerce.Module.Measure.Data
{
    public class MeasureCustomModelBuilder : ICustomModelBuilder
    {
        public void Build(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ReservationSetting>(d => {
                d.HasOne(x => x.PC).WithMany().HasForeignKey(x => x.PC_Id);
                d.HasOne(x => x.PCMML).WithMany().HasForeignKey(x => x.PC_MMLId);
                d.ToTable("PhysicalChannel_ReservationSetting");
            });
        }
    }
}
