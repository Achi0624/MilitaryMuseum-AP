using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Orders.Models;
using SimplCommerce.Module.Member.Models;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.PhysicalChannel.Models;
using SimplCommerce.Module.Measure.Models;

namespace SimplCommerce.Module.Core.Data
{
    public class CoreCustomModelBuilder : ICustomModelBuilder
    {
        public void Build(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AppSetting>().ToTable("Core_AppSetting");

            modelBuilder.Entity<User>()
                .ToTable("Core_User");

            modelBuilder.Entity<Role>()
                .ToTable("Core_Role");

            modelBuilder.Entity<IdentityUserClaim<long>>(b =>
            {
                b.HasKey(uc => uc.Id);
                b.ToTable("Core_UserClaim");
            });

            modelBuilder.Entity<UserClothingSize>(b =>
            {
                b.HasKey(uc => uc.Id);
                b.ToTable("Core_UserClothingSize");
            });

            modelBuilder.Entity<IdentityRoleClaim<long>>(b =>
            {
                b.HasKey(rc => rc.Id);
                b.ToTable("Core_RoleClaim");
            });

            modelBuilder.Entity<UserRole>(b =>
            {
                b.HasKey(ur => new { ur.UserId, ur.RoleId });
                b.HasOne(ur => ur.Role).WithMany(x => x.Users).HasForeignKey(r => r.RoleId);
                b.HasOne(ur => ur.User).WithMany(x => x.Roles).HasForeignKey(u => u.UserId);
                b.ToTable("Core_UserRole");
            });

            modelBuilder.Entity<IdentityUserLogin<long>>(b =>
            {
                b.ToTable("Core_UserLogin");
            });

            modelBuilder.Entity<IdentityUserToken<long>>(b =>
            {
                b.ToTable("Core_UserToken");
            });

            modelBuilder.Entity<Entity>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.EntityId);
            });

            modelBuilder.Entity<User>(u =>
            {
                u.HasOne(x => x.DefaultShippingAddress)
                   .WithMany()
                   .HasForeignKey(x => x.DefaultShippingAddressId)
                   .OnDelete(DeleteBehavior.Restrict);

                u.HasOne(x => x.DefaultBillingAddress)
                    .WithMany()
                    .HasForeignKey(x => x.DefaultBillingAddressId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<UserAddress>()
                .HasOne(x => x.User)
                .WithMany(a => a.UserAddresses)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Address>(x =>
            {
                x.HasOne(d => d.DistrictName)
                   .WithMany()
                   .OnDelete(DeleteBehavior.Restrict);

                x.HasOne(d => d.StateOrProvince)
                    .WithMany()
                    .OnDelete(DeleteBehavior.Restrict);

                x.HasOne(d => d.Country)
                    .WithMany()
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<CustomerGroup>()
                .HasIndex(d => d.Name)
                .IsUnique();

            modelBuilder.Entity<CustomerGroupUser>(b =>
            {
                b.HasKey(ur => new { ur.UserId, ur.CustomerGroupId });
                b.HasOne(ur => ur.User).WithMany(r => r.CustomerGroups).HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Cascade);
                b.HasOne(ur => ur.CustomerGroup).WithMany(u => u.Users).HasForeignKey(u => u.CustomerGroupId).OnDelete(DeleteBehavior.Cascade);
                b.ToTable("Core_CustomerGroupUser");
            });

            modelBuilder.Entity<Function>(f =>
            {
                f.ToTable("Core_Function");
            });
            modelBuilder.Entity<Privilege>(p =>
            {
                p.HasOne(rp => rp.Function).WithMany().HasForeignKey(x => x.FunctionId);
                p.HasOne(x => x.Role).WithMany().HasForeignKey(x => x.RoleId);
                p.ToTable("Core_Privilege");
            });

            modelBuilder.Entity<PlatformInfo>(i =>
            {
                i.ToTable("Core_PlatformInfo");
            });

            modelBuilder.Entity<PlatformAllowedIP>(i =>
            {
                i.HasOne(x => x.PlatformInfo).WithMany().HasForeignKey(x => x.PlatformInfoId);
                i.ToTable("Core_PlatformAllowedIP");
            });

            modelBuilder.Entity<PlatformAuth>(i =>
            {
                i.HasOne(x => x.PlatformInfo).WithMany().HasForeignKey(x => x.PlatformInfoId);
                i.ToTable("Core_PlatformAuth");
            });

            CoreSeedData.SeedData(modelBuilder);

            modelBuilder.Entity<PosToken>(i =>
            {
                i.ToTable("Core_UserPosToken");
            });

            modelBuilder.Entity<Order>(o =>
            {
                o.ToTable("Orders_Order");
            });

            modelBuilder.Entity<Catalog_Menu>(o =>
            {
                o.ToTable("Catalog_Menu");
            });

            modelBuilder.Entity<OrderProductDetail>(o =>
            {
                o.ToTable("Orders_OrderProductDetail");
            });

            modelBuilder.Entity<OrderAuthorization>(o =>
            {
                o.ToTable("Orders_OrderAuthorization");
            });

            modelBuilder.Entity<MilitaryPoints_AdjustmentRecord>(o =>
            {
                o.ToTable("MilitaryPoints_AdjustmentRecord");
            });

            modelBuilder.Entity<Product>(o =>
            {
                o.ToTable("Catalog_Product");
            });

            modelBuilder.Entity<Category>(o =>
            {
                o.ToTable("Catalog_Category");
            });

            modelBuilder.Entity<ProductLink>(o =>
            {
                o.ToTable("Catalog_ProductLink");
            });

            modelBuilder.Entity<ECSaleableQuantity>(o =>
            {
                o.ToTable("Saleable_ECSaleableQuantity");
            });

            modelBuilder.Entity<EcSaleableQuantityDailyClose>(o =>
            {
                o.ToTable("Saleable_EcSaleableQuantityDailyClose");
            });

            modelBuilder.Entity<EcSaleableQuantityMovment>(o =>
            {
                o.ToTable("Saleable_EcSaleableQuantityMovment");
            });

            modelBuilder.Entity<EcSaleableQuantityMovmentDetail>(o =>
            {
                o.ToTable("Saleable_EcSaleableQuantityMovmentDetail");
            });

            modelBuilder.Entity<ProductAttributeValue>(o =>
            {
                o.ToTable("Catalog_ProductAttributeValue");
            });

            modelBuilder.Entity<PosOrderPermission>(o =>
            {
                o.ToTable("Orders_PosOrderPermission");
            });

            modelBuilder.Entity<SystemValue>(o =>
            {
                o.ToTable("System_Value");
            });

            modelBuilder.Entity<SystemOperationLog>(o =>
            {
                o.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
                o.HasOne(x => x.Function).WithMany().HasForeignKey(x => x.FunctionId);
                o.ToTable("System_OperationLog");
            });

            modelBuilder.Entity<FunctionDetail>(o =>
            {
                o.ToTable("Core_FunctionDetail");
            });

            modelBuilder.Entity<PrivilegeDetail>(p =>
            {
                p.HasOne(rp => rp.FunctionDetail).WithMany().HasForeignKey(x => x.FunctionDetailId);
                p.HasOne(x => x.Role).WithMany().HasForeignKey(x => x.RoleId);
                p.ToTable("Core_PrivilegeDetail");
            });

            modelBuilder.Entity<EcPreOrderQuantity>(o =>
            {
                o.ToTable("Saleable_EcPreOrderQuantity");
            });

            modelBuilder.Entity<EcPreOrderQuantityMovment>(o =>
            {
                o.ToTable("Saleable_EcPreOrderQuantityMovment");
            });

            modelBuilder.Entity<EcPreOrderQuantityMovmentDetail>(o =>
            {
                o.ToTable("Saleable_EcPreOrderQuantityMovmentDetail");
            });

            modelBuilder.Entity<OrderNumber>(o =>
            {
                o.ToTable("Orders_OrderNumber");
            });

            modelBuilder.Entity<OrderReason>(o =>
            {
                o.ToTable("Orders_OrderReason");
            });

            modelBuilder.Entity<OrderLogisticsDetail>(o =>
            {
                o.ToTable("Orders_OrderLogisticsDetail");
            });

            modelBuilder.Entity<UserAgent>(o =>
            {
                o.ToTable("Core_UserAgent");
            });

            modelBuilder.Entity<OrderAgent>(o =>
            {
                o.ToTable("Orders_OrderAgent");
            });
            modelBuilder.Entity<InvoiceDonation>(o =>
            {
                o.ToTable("Payment_InvoiceDonation");
            });

            modelBuilder.Entity<MessageSendLog>(o =>
            {
                o.ToTable("System_MessageSendLog");
            });

            modelBuilder.Entity<MessageSendBatch>(o =>
            {
                o.ToTable("System_MessageSendBatch");
            });

            modelBuilder.Entity<MenuProductCombination>(o =>
            {
                o.ToTable("Catalog_MenuProductCombination");
            });

            modelBuilder.Entity<MenuCategoryCombination>(o =>
            {
                o.ToTable("Catalog_MenuCategoryCombination");
            });

            modelBuilder.Entity<ProductFile>(o =>
            {
                o.ToTable("Catalog_ProductFile");
            });

            modelBuilder.Entity<Case>(o =>
            {
                o.HasOne(x => x.CreatedBy).WithMany().HasForeignKey(x => x.CreatedById);
                o.HasOne(x => x.LatestUpdatedBy).WithMany().HasForeignKey(x => x.LatestUpdatedById);
                o.HasOne(x => x.ClosedBy).WithMany().HasForeignKey(x => x.ClosedById);
                o.HasOne(x => x.CS_CC).WithMany().HasForeignKey(x => x.CS_CCId);
                o.ToTable("CS_Case");
            });

            modelBuilder.Entity<CaseCategory>(o =>
            {
                o.ToTable("CS_CaseCategory");
            });

            modelBuilder.Entity<CaseReply>(o =>
            {
                o.ToTable("CS_CaseReply");
            });

            modelBuilder.Entity<ReservationSetting>(o =>
            {
                o.ToTable("PhysicalChannel_ReservationSetting");
            });

            modelBuilder.Entity<ProductPrice>(o =>
            {
                o.ToTable("Catalog_ProductPrice");
            });

            modelBuilder.Entity<UserExClothingSize>(o =>
            {
                o.ToTable("Core_UserExClothingSize");
            });

            modelBuilder.Entity<OrdersClothingSize>(o =>
            {
                o.ToTable("Orders_ClothingSize");
            });

            modelBuilder.Entity<OrderPurchaseQuantity>(o =>
            {
                o.ToTable("Orders_PurchaseQuantity");
            });

            modelBuilder.Entity<ApiLog>(o =>
            {
                o.ToTable("System_ApiLog");
            });

            modelBuilder.Entity<OrderInvoice>(o =>
            {
                o.ToTable("Orders_OrderInvoice");
            });

            modelBuilder.Entity<PaymentAdjustmentRecord>(o =>
            {
                o.ToTable("Payment_AdjustmentRecord");
            });

            modelBuilder.Entity<Captcha>(o =>
            {
                o.ToTable("Core_Captcha");
            });

            modelBuilder.Entity<UserMilitaryPointsDailyClose>(o =>
            {
                o.ToTable("Core_UserMilitaryPointsDailyClose");
            });

            modelBuilder.Entity<MilitaryProduct>(o =>
            {
                o.ToTable("Catalog_MilitaryProduct");
            });

            modelBuilder.Entity<UserSubData>(u =>
            {
                u.ToTable("Core_UserSubData");
            });
            modelBuilder.Entity<WidgetFile>(o =>
            {
                o.ToTable("Core_WidgetFile");
            });
            modelBuilder.Entity<SendMessageConfig>(u =>
            {
                u.ToTable("Core_SendMessageConfig");
            });

            modelBuilder.Entity<UserFamily>(u =>
            {
                u.ToTable("Core_UserFamily");
            });

            modelBuilder.Entity<OrderEcpay>(o =>
            {
                o.ToTable("Orders_OrderEcpay");
            });

            modelBuilder.Entity<OrderLinePay>(o =>
            {
                o.ToTable("Orders_OrderLinePay");
            });

            modelBuilder.Entity<EcpayCreditDoAction>(o =>
            {
                o.ToTable("Orders_EcpayCreditDoAction");
            });

            modelBuilder.Entity<EcpayPartialRefundQueue>(o =>
            {
                o.ToTable("Orders_EcpayPartialRefundQueue");
            });

            modelBuilder.Entity<ProductRecord>(o =>
            {
                o.ToTable("Catalog_ProductRecord");
            });

            modelBuilder.Entity<ProductAttributeValueRecord>(o =>
            {
                o.ToTable("Catalog_ProductAttributeValueRecord");
            });

            modelBuilder.Entity<ProductFileRecord>(o =>
            {
                o.ToTable("Catalog_ProductFileRecord");
            });

            modelBuilder.Entity<OrderRecord>(o =>
            {
                o.ToTable("Orders_OrderRecord");
            });

            modelBuilder.Entity<ProductBonus>(o =>
            {
                o.ToTable("Catalog_ProductBonus");
            });

            modelBuilder.Entity<Bonus_AdjustmentRecord>(o =>
            {
                o.ToTable("Bonus_AdjustmentRecord");
            });

            modelBuilder.Entity<OrderDiscountDetail>(o =>
            {
                o.ToTable("Orders_OrderDiscountDetail");
            });

            modelBuilder.Entity<OrderICashPay>(o =>
            {
                o.ToTable("Orders_OrderICashPay");
            });
            modelBuilder.Entity<OrderICashPayRefund>(o =>
            {
                o.ToTable("Orders_OrderICashPayRefund");
            });

            modelBuilder.Entity<PCSaleableQuantityRecord>(d => {
                d.ToTable("Saleable_PCSaleableQuantityRecord");
            });

            modelBuilder.Entity<UserCurrentTradeStatus>(d => {
                d.ToTable("Core_UserCurrentTradeStatus");
            });

            modelBuilder.Entity<UserCurrentTradeStatusHis>(d => {
                d.ToTable("Core_UserCurrentTradeStatusHis");
            });

            modelBuilder.Entity<UserHashHistory>(d => {
                d.ToTable("Core_UserHashHistory");
            });

            modelBuilder.Entity<UserProductAllowed>(d => {
                d.ToTable("Core_UserProductAllowed ");
            });

            modelBuilder.Entity<ProductAllowedSaleType>(d => {
                d.ToTable("Catalog_ProductAllowedSaleType");
            });

            modelBuilder.Entity<Voucher_AdjustmentRecord>(o =>
            {
                o.ToTable("Voucher_AdjustmentRecord");
            });

            modelBuilder.Entity<ProductScore>(o =>
            {
                o.HasOne(x => x.CreateBy).WithMany().HasForeignKey(x => x.CreatedById);
                o.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId);
                o.HasOne(x => x.Order).WithMany().HasForeignKey(x => x.OrderId);
                o.ToTable("Catalog_ProductScore");
            });

            modelBuilder.Entity<UserExperience>(o =>
            {
                o.HasOne(x => x.CreateBy).WithMany().HasForeignKey(x => x.CreatedById);
                o.HasOne(x => x.PhysicalChannel).WithMany().HasForeignKey(x => x.PC_Id);
                o.ToTable("Core_UserExperience");
            });

            modelBuilder.Entity<UserWishList>(o =>
            {
                o.HasOne(x => x.CreateBy).WithMany().HasForeignKey(x => x.CreatedById);
                o.ToTable("Core_UserWishList");
            });

            modelBuilder.Entity<UserRemark>(o =>
            {
                o.HasOne(x => x.CreatedBy).WithMany().HasForeignKey(x => x.CreatedById);
                o.ToTable("Core_UserRemark");
            });

            modelBuilder.Entity<MilitaryPoints_SpecialAdjustment>(o =>
            {
                o.HasOne(x => x.CreatedBy).WithMany().HasForeignKey(x => x.CreatedById);
                o.HasOne(x => x.LatestUpdatedBy).WithMany().HasForeignKey(x => x.LatestUpdatedById);
                o.ToTable("MilitaryPoints_SpecialAdjustment");
            });

            modelBuilder.Entity<SendSmsStatus>(o =>
            {
                o.ToTable("System_SendSmsStatus");
            });

            modelBuilder.Entity<UserPointsSummary>(o =>
            {
                o.ToTable("Core_UserPointsSummary");
            });

        }
    }
}


