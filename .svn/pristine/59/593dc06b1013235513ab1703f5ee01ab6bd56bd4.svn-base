using Microsoft.EntityFrameworkCore;
using SimplCommerce.Infrastructure.Data;

namespace SimplCommerce.Module.CaseCategory.Data
{
    public class CaseCategoryCustomModelBuilder : ICustomModelBuilder
    {
        public void Build(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Models.CaseCategory>(
                u =>
                {
                    u.HasOne(x => x.CreatedBy)
                   .WithMany()
                   .HasForeignKey(x => x.CreatedById);
                    u.HasOne(x => x.LatestUpdatedBy)
                  .WithMany()
                  .HasForeignKey(x => x.LatestUpdatedById);
                    u.ToTable("CS_CaseCategory");
                });
        }
    }
}
