using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SimplCommerce.Infrastructure;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Pricing.Services;
using SimplCommerce.Module.ShoppingCart.Areas.ShoppingCart.ViewModels;
using SimplCommerce.Module.ShoppingCart.Models;

namespace SimplCommerce.Module.ShoppingCart.Services
{
    public interface ICartApiService
    {
        Task<AddToCartResult> AddToCart(long customerId, long productId, int quantity, int orderType);

        Task<AddToCartResult> AddToCart(long customerId, long createdById, long productId, int quantity, int orderType);

        Task<AddToCartResult> UpdateToCart(long customerId, long productId, int quantity, int orderType);

        Task<AddToCartResult> UpdateToCart(long customerId, long createdById, long productId, int quantity, int orderType);

        IQueryable<Cart> Query();

        Task<Cart> GetActiveCart(long customerId);

        Task<Cart> GetActiveCart(long customerId, long createdById);

        Task<Cart> GetActiveCartQuantity(long customerId);

        Task<Cart> GetActiveCartQuantity(long customerId, long createdById);

        Task<Cart> GetActiveCartPre(long customerId);

        Task<Cart> GetActiveCartPre(long customerId, long createdById);

        Task<Cart> GetActiveCartCommon(long customerId);

        Task<Cart> GetActiveCartCommon(long customerId, long createdById);

        Task<Cart> GetActiveCartCommonQuantity(long customerId);

        Task<Cart> GetActiveCartCommonQuantity(long customerId, long createdById);

        Task<Cart> GetActiveCartCommonPre(long customerId);

        Task<Cart> GetActiveCartCommonPre(long customerId, long createdById);

        List<Cart> GetActiveCartList(long customerId, int orderType);

        List<Cart> GetActiveCartList(long customerId, long createdById, int orderType);

        Task<CartVm> GetActiveCartDetails(long customerId, int orderType);

        Task<CartVm> GetActiveCartDetails(long customerId, long createdById, int orderType);

        Task<CartForm> GetCartDetails(long customerId, int orderType);

        Task<CouponValidationResult> ApplyCoupon(long cartId, string couponCode);

        Task MigrateCart(long fromUserId, long toUserId);

        Task UnlockCart(Cart cart);

        Task DeleteFromCart(long cartId, long productId);

        Task<CartItem> GetProductInCart(long cartId, long productId);

        List<CartItem> CheckCartItemList(long cartId);

        CartForm GetCartItemList(long cartId);

        CartForm GetCartSelectedItemList(long cartId, List<long> productIdList);

        Task<bool> UpdateProductPreOrderShippingDate(Product p);

        Task<Dictionary<string, object>> AttributeCheck(AttributeCheckForm form);
    }
}
