using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Member.Models;
using SimplCommerce.Module.Member.Services;
using SimplCommerce.Module.WishList.Areas.WishList.ViewModels;
using SimplCommerce.Module.WishList.Models;
using SimplCommerce.Module.WishList.Services;

namespace SimplCommerce.Module.WishList.Areas.WishList.Controllers
{
    [Area("WishList")]
    [Route("api/public/wishList")]
    public class WishListApiPublicController : Controller
    {
        private readonly IRepository<Models.WishList> _wishListRepository;
        private readonly IRepository<WishListItem> _wishListItemRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly IWishListService _wishListService;
        private readonly IMediaService _mediaService;
        private readonly IMemberService _memberService;
        private readonly IRepository<ProductPrice> _productPriceRepository;
        private readonly IRepository<MilitaryProduct> _militaryProductRepository;
        private readonly ILogger _logger;
        private readonly IExternalApiService _externalApiService;

        public WishListApiPublicController(
            IRepository<Models.WishList> wishListRepository,
            IRepository<WishListItem> wishListItemRepository,
            IRepository<Product> productRepository,
            IWishListService wishListService,
            IMediaService mediaService,
            IMemberService memberService,
            IRepository<ProductPrice> productPriceRepository,
            IRepository<MilitaryProduct> militaryProductRepository,
            ILoggerFactory loggerFactory,
            IExternalApiService externalApiService)
        {
            _wishListRepository = wishListRepository;
            _wishListItemRepository = wishListItemRepository;
            _productRepository = productRepository;
            _wishListService = wishListService;
            _mediaService = mediaService;
            _memberService = memberService;
            _productPriceRepository = productPriceRepository;
            _militaryProductRepository = militaryProductRepository;
            _logger = loggerFactory.CreateLogger<WishListApiPublicController>();
            _externalApiService = externalApiService;
        }

        /// <summary>
        /// 商品加入/刪除願望清單
        /// </summary>
        /// <param name="productId"></param>
        /// <param name="isRemoved"></param>
        /// <param name="apitoken"></param>
        /// <returns></returns>
        [HttpPost("addOrRemoveItem")]
        public async Task<IActionResult> AddOrRemoveItem([FromBody] AddOrRemoveWishList form)
        {
            string execDesc = "商品加入/刪除願望清單";
            try
            {
                _logger.LogInformation($"{execDesc}開始, input: {JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                var u = _memberService.GetUser(form.ApiToken);
                if (u != null && u.Success && u.User != null)
                {
                    long pId;
                    if (long.TryParse(form.ProductId, out pId))
                    {
                        var product = _productRepository.Query().Where(x => x.Id == pId && x.IsPublished).FirstOrDefault();

                        if (product != null)
                        {
                            if (!form.IsRemoved)
                            {
                                var wishList = await _wishListRepository.Query().Include(x => x.Items).Where(x => x.UserId == u.User.Id).FirstOrDefaultAsync();
                                if (wishList == null)
                                {
                                    wishList = new Models.WishList
                                    {
                                        UserId = u.User.Id,
                                        CreatedOn = DateTime.Now,
                                        LatestUpdatedOn = DateTime.Now
                                    };
                                    _wishListRepository.Add(wishList);
                                    await _wishListRepository.SaveChangesAsync();
                                }

                                var wishItem = wishList.Items.Where(x => x.ProductId == pId).FirstOrDefault();
                                if (wishItem != null)
                                {
                                    success = false;
                                    message = "願望清單裡已經有此商品。";
                                }
                                else
                                {
                                    var wishListItem = new WishListItem
                                    {
                                        WishListId = wishList.Id,
                                        ProductId = pId,
                                        Quantity = 1,
                                        CreatedOn = DateTime.Now,
                                        LatestUpdatedOn = DateTime.Now
                                    };
                                    _wishListItemRepository.Add(wishListItem);

                                    wishList.LatestUpdatedOn = DateTime.Now;
                                    await _wishListRepository.SaveChangesAsync();

                                    message = "已加入願望清單";
                                }
                            }
                            else
                            {
                                var wishList = await _wishListRepository.Query().Include(x => x.Items).Where(x => x.UserId == u.User.Id).FirstOrDefaultAsync();
                                if (wishList == null)
                                {
                                    success = false;
                                    message = "查詢不到願望清單。";
                                }
                                else
                                {
                                    var wishItem = wishList.Items.Where(x => x.ProductId == pId).FirstOrDefault();
                                    if (wishItem != null)
                                    {
                                        _wishListItemRepository.Remove(wishItem);

                                        wishList.LatestUpdatedOn = DateTime.Now;
                                        await _wishListRepository.SaveChangesAsync();
                                    }
                                    else
                                    {
                                        success = false;
                                        message = "願望清單無此商品。";
                                    }
                                }
                            }
                        }
                        else
                        {
                            success = false;
                            message = "查詢不到商品。";
                        }
                    }
                    else
                    {
                        success = false;
                        message = "格式錯誤。";
                    }
                }
                else
                {
                    message = SimplConstants.NO_USER_MESSAGE;
                    success = false;
                }

                res.Add("message", message);
                res.Add("success", success);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 願望清單商品列表
        /// </summary>
        /// <param name="apitoken"></param>
        /// <returns></returns>
        [HttpPost("list")]
        public async Task<IActionResult> GetWishList([FromBody] GetWishList form)
        {
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                var u = _memberService.GetUser(form.ApiToken);
                if (u != null && u.Success && u.User != null)
                {
                    var wishList = await _wishListRepository.Query()
                            .Include(x => x.Items).ThenInclude(x => x.Product)
                            .Where(x => x.UserId == u.User.Id)
                            .FirstOrDefaultAsync();
                    if (wishList == null)
                    {
                        success = true;
                        message = "願望清單尚未加入商品。";
                    }
                    else
                    {
                        if (wishList.Items.Count > 0l)
                        {
                            var wishForm = wishList.Items.Select(item => new WishListItemForm
                            {
                                WishListItemId = item.Id,
                                ProductId = item.ProductId,
                                ProductName = item.Product.Name,
                                MetaTitle = item.Product.MetaTitle,
                                Quantity = item.Quantity,
                                ProductImage = _mediaService.GetProductThumbnailUrl(item.Product.Id),
                                ItemLatestUpdatedOn = item.LatestUpdatedOn,
                                MilitaryPointsYealyQuantity = _militaryProductRepository.Query()
                                    .Where(x => x.SN.Equals(_productRepository.Query()
                                        .Where(y => y.Id == item.ProductId)
                                        .Select(y => y.SN).FirstOrDefault()))
                                    .Select(x => x.MilitaryPointsYealyQuantity).FirstOrDefault()
                            }).OrderByDescending(item => item.ItemLatestUpdatedOn).ToList();
                            foreach (WishListItemForm item in wishForm)
                            {
                                var product = _productRepository.Query().Where(x => x.Id == item.ProductId && x.IsPublished).FirstOrDefault();

                                if (product != null)
                                {
                                    item.ProductSalePrice = (_externalApiService.GetActualPrice(product) ?? default).ToString();
                                    item.ProductOriginalPrice = (product.OriginalPrice ?? default).ToString();
                                    item.MilitaryPointsYealyQuantity = _militaryProductRepository.Query()
                                    .Where(x => x.SN.Equals(product.SN))
                                    .Select(x => x.MilitaryPointsYealyQuantity).FirstOrDefault();
                                }
                            }

                            wishForm = wishForm.Where(item => item.ProductOriginalPrice != null && item.ProductSalePrice != null).ToList();

                            if (wishForm.Count() > 0)
                            {
                                res.Add("wishList", wishForm);
                            }
                            else
                            {
                                success = true;
                                message = "願望清單尚未加入商品。";
                            }
                        }
                        else
                        {
                            success = true;
                            message = "願望清單尚未加入商品。";
                        }
                    }
                }
                else
                {
                    success = false;
                    message = SimplConstants.NO_USER_MESSAGE;
                }
                res.Add("message", message);
                res.Add("success", success);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "願望清單商品列表發生錯誤");
                return BadRequest();
            }
        }
    }
}
