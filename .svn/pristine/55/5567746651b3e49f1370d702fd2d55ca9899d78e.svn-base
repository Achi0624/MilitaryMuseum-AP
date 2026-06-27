using SimplCommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using SimplCommerce.Module.Faq.Models;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Faq.Data
{
    public class FaqCustomModelBuilder : ICustomModelBuilder
    {
        public void Build(ModelBuilder modelBuilder)
        {
          modelBuilder.Entity<EntityType>().HasData(
                new EntityType("FaqCategory") { AreaName = "Faq", RoutingController = "FaqCategory", RoutingAction = "FaqCategoryDetail", IsMenuable = true },
                new EntityType("FaqItem") { AreaName = "Faq", RoutingController = "FaqItem", RoutingAction = "FaqItemDetail", IsMenuable = false }
            );
        }
    }
}
