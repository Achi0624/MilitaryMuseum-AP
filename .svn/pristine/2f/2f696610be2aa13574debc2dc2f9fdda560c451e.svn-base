using Microsoft.EntityFrameworkCore;
using SimplCommerce.Infrastructure.Data;

namespace SimplCommerce.Module.CasePredefinedMessage.Data
{
    public class CasePredefinedMessageCustomModelBuilder : ICustomModelBuilder
    {
        public void Build(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Models.CasePredefinedMessage>(
                u => {
                    u.HasOne(x => x.CreatedBy)
                   .WithMany()
                   .HasForeignKey(x => x.CreatedById);
                    u.HasOne(x => x.LatestUpdatedBy)
                  .WithMany()
                  .HasForeignKey(x => x.LatestUpdatedById);
                    u.ToTable("CS_CasePredefinedMessage");
                });
        }
    }
}
