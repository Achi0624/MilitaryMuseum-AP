using Microsoft.EntityFrameworkCore;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Member.Models;

namespace SimplCommerce.Module.Member.Data
{
    public class MemberCustomModelBuilder : ICustomModelBuilder
    {
        public void Build(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ApiToken>(d => {
                d.ToTable("Api_Token");
            });

            modelBuilder.Entity<UserVerification>(d => {
                d.ToTable("Core_UserVerification");
            });

            modelBuilder.Entity<UserAttributeValue>(d => {
                d.ToTable("Core_UserAttributeValue");
            });

            modelBuilder.Entity<CityArea>(d => {
                d.ToTable("Core_CityArea");
            });

            modelBuilder.Entity<Notice>(d => {
                d.ToTable("Notice");
            });
        }
    }
}
