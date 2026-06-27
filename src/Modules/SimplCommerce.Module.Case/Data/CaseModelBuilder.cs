using Microsoft.EntityFrameworkCore;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Case.Models;

namespace SimplCommerce.Module.Case.Data
{
    public class CaseModelBuilder : ICustomModelBuilder
    {
        public void Build(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Models.CasePredefinedMessage>(
                u =>
                {
                    u.HasOne(x => x.CreatedBy)
                   .WithMany()
                   .HasForeignKey(x => x.CreatedById);
                    u.HasOne(x => x.LatestUpdatedBy)
                  .WithMany()
                  .HasForeignKey(x => x.LatestUpdatedById);
                    u.ToTable("CS_CasePredefinedMessage");
                });

            //modelBuilder.Entity<Models.CaseCategory>(
            //    u =>
            //    {
            //        u.HasOne(x => x.CreatedBy)
            //       .WithMany()
            //       .HasForeignKey(x => x.CreatedById);
            //        u.HasOne(x => x.LatestUpdatedBy)
            //      .WithMany()
            //      .HasForeignKey(x => x.LatestUpdatedById);
            //        u.ToTable("CS_CaseCategory");
            //    });

            //modelBuilder.Entity<Case>(
            //     u =>
            //     {
            //         u.HasOne(x => x.CreatedBy)
            //        .WithMany()
            //        .HasForeignKey(x => x.CreatedById);
            //         u.HasOne(x => x.LatestUpdatedBy)
            //       .WithMany()
            //       .HasForeignKey(x => x.LatestUpdatedById);
            //         u.HasOne(x => x.ClosedBy)
            //       .WithMany()
            //       .HasForeignKey(x => x.ClosedById);
            //         //  u.HasOne(x => x.CaseCategory)
            //         //.WithMany()
            //         //.HasForeignKey(x => x.CS_CCId);
            //         u.ToTable("CS_Case");
            //         //多筆 CS_CaseReply
            //         //一筆 CS_CaseReply 又對應多筆 CS_CaseAttachFile
            //         //多筆 CS_NonEcSource
            //         //一筆 CS_CCId 對應一筆 CS_CaseCategory
            //     });

            modelBuilder.Entity<NonEcSource>(
                u =>
                {
                    u.HasOne(x => x.CreatedBy)
                   .WithMany()
                   .HasForeignKey(x => x.CreatedById);
                    u.HasOne(x => x.LatestUpdatedBy)
                  .WithMany()
                  .HasForeignKey(x => x.LatestUpdatedById);
                    //  u.HasOne(x => x.CaseItem)
                    //.WithMany()
                    //.HasForeignKey(x => x.Id);
                    u.ToTable("CS_NonEcSource");
                });

            //modelBuilder.Entity<Core.Models.CaseReply>(
            //    u =>
            //    {
            //        u.HasOne(x => x.CreatedBy)
            //       .WithMany()
            //       .HasForeignKey(x => x.CreatedById);
            //        //  u.HasOne(x => x.CaseItem)
            //        //.WithMany()
            //        //.HasForeignKey(x => x.Id);
            //        u.ToTable("CS_CaseReply");
            //    });


            // Fluent API for CaseAttachFile model class
            modelBuilder.Entity<CaseAttachFile>(
                u =>
                {
                    //u.HasOne(c => c.CreatedBy).WithMany() .HasForeignKey(c => c.CreatedById);
                    //u.HasOne(c => c.CaseReply).WithMany().HasForeignKey(c => c.CS_CRId);
                    //u.Property(c => c.CreatedOn)
                    //.HasColumnType("datetime2");
                    u.ToTable("CS_CaseAttachFile");
                });
        }
    }
}
