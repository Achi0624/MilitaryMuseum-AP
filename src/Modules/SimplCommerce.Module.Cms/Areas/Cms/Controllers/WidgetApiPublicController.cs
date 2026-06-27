using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Data;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Member.Services;
using SimplCommerce.Module.WishList.Areas.WishList.ViewModels;
using SimplCommerce.Module.WishList.Models;


namespace SimplCommerce.Module.Core.Areas.Core.Controllers
{
    [Area("Core")]
    [Route("api/public/core")]
    public class WidgetApiPublicController : Controller
    {
        private readonly IRepository<WidgetInstance> _widgetInstanceRepository;
        private readonly IMediaService _mediaService;
        private readonly ILogger _logger;
        private readonly IMemberService _memberService;
        private readonly IRepository<WishList.Models.WishList> _wishListRepository;
        private readonly IRepository<Catalog.Models.Product> _productRepository;
        private readonly IRepository<Catalog.Models.ProductPrice> _productPriceRepository;


        public WidgetApiPublicController(
            IRepository<WidgetInstance> widgetInstanceRepository, 
            IMediaService mediaService,
            ILoggerFactory loggerFactory,
            IMemberService memberService,
            IRepository<WishList.Models.WishList> wishListRepository,
            IRepository<Catalog.Models.Product> productRepository,
            IRepository<Catalog.Models.ProductPrice> productPriceRepository
            )
        {
            _widgetInstanceRepository = widgetInstanceRepository;
            _mediaService = mediaService;
            _memberService = memberService;
            _logger = loggerFactory.CreateLogger<WidgetApiPublicController>();
            _wishListRepository = wishListRepository;
            _productRepository = productRepository;
            _productPriceRepository = productPriceRepository;

        }

        /// <summary>
        /// 首頁內容
        /// </summary>
        /// <returns></returns>
        [HttpGet("widget")]
        public IActionResult GetWidget(string showWidgetState)
        {
            _logger.LogInformation($"讀取圖片內容，showWidgetState:{showWidgetState}");
            try
            {
                CarouselForm firstContent = new CarouselForm();
                CarouselForm firstCarousel = new CarouselForm();
                CarouselForm firstAds = new CarouselForm();
                CarouselForm categoryList = new CarouselForm();
                CountdownForm countdownList = new CountdownForm();
                CarouselForm secondContent = new CarouselForm();
                CarouselForm secondCarousel = new CarouselForm();
                CarouselForm brandSale = new CarouselForm();
                ContentBeforeFooterForm contentBeforeFooter = new ContentBeforeFooterForm();
                CarouselForm frontContent = new CarouselForm();

                #region 頁首靜態內容 WidgetId 為 FirstContent
                var fCt = _widgetInstanceRepository.Query().Where(x => x.WidgetId == "FirstContent" && x.IsPublish).OrderByDescending(x => x.Id).FirstOrDefault();
                if(fCt != null)
                {
                    var aContent = JsonConvert.DeserializeObject<IList<CarouselItemForm>>(fCt.Data);
                    foreach (var c in aContent)
                    {
                        c.ImageUrl = _mediaService.GetMediaUrl(c.Image);
                        firstContent.carouselItems.Add(c);
                    }
                    firstContent.carouselItems = firstContent.carouselItems.OrderBy(x => x.Sort).ToList();
                    firstContent.CarouselChangeSecond = fCt.CarouselChangeSecond;
                    firstContent.displayOrder = fCt.DisplayOrder;
                    firstContent.isPublish = fCt.IsPublish;
                }
                #endregion

                #region 頁首輪播圖 WidgetId 為 FirstCarousel
                var fCl = _widgetInstanceRepository.Query().Where(x => x.WidgetId == "FirstCarousel" && x.IsPublish).OrderByDescending(x => x.Id).FirstOrDefault();
                if (fCl != null)
                {
                    var aCarousel = JsonConvert.DeserializeObject<IList<CarouselItemForm>>(fCl.Data);
                    if (showWidgetState != null && showWidgetState.Equals("y", StringComparison.CurrentCultureIgnoreCase))
                    {
                        foreach (var c in aCarousel)
                        {
                            c.ImageUrl = _mediaService.GetMediaUrl(c.Image);
                            firstCarousel.carouselItems.Add(c);
                        }
                        firstCarousel.carouselItems = firstCarousel.carouselItems.OrderBy(x => x.Sort).ToList();
                        firstCarousel.CarouselChangeSecond = fCl.CarouselChangeSecond;
                        firstCarousel.displayOrder = fCl.DisplayOrder;
                        firstCarousel.isPublish = fCl.IsPublish;
                    }
                    else
                    {
                        aCarousel = aCarousel.Where(x => x.IsPublicShow == true).ToList();
                        if (aCarousel != null && aCarousel.Count() != 0)
                        {
                            foreach (var c in aCarousel)
                            {
                                c.ImageUrl = _mediaService.GetMediaUrl(c.Image);
                                firstCarousel.carouselItems.Add(c);
                            }
                            firstCarousel.carouselItems = firstCarousel.carouselItems.OrderBy(x => x.Sort).ToList();
                            firstCarousel.CarouselChangeSecond = fCl.CarouselChangeSecond;
                            firstCarousel.displayOrder = fCl.DisplayOrder;
                            firstCarousel.isPublish = fCl.IsPublish;
                        }
                        else
                        {
                            firstCarousel.isPublish = false;
                        }
                    }
                }
                #endregion

                #region 首頁上四格廣告 WidgetId 為 FirstAds
                var fAd = _widgetInstanceRepository.Query().Where(x => x.WidgetId == "FirstAds" && x.IsPublish).OrderByDescending(x => x.Id).FirstOrDefault();
                if (fAd != null)
                {
                    var adCarousel = JsonConvert.DeserializeObject<IList<CarouselItemForm>>(fAd.Data);
                    foreach (var c in adCarousel)
                    {
                        c.ImageUrl = _mediaService.GetMediaUrl(c.Image);
                        firstAds.carouselItems.Add(c);
                    }
                    firstAds.carouselItems = firstAds.carouselItems.OrderBy(x => x.Sort).ToList();
                    firstAds.CarouselChangeSecond = fAd.CarouselChangeSecond;
                    firstAds.displayOrder = fAd.DisplayOrder;
                    firstAds.isPublish = !fAd.IsPublish;
                }
                #endregion

                #region 精選商品分類 WidgetId 為 CategoryList
                var cL = _widgetInstanceRepository.Query().Where(x => x.WidgetId == "CategoryList" && x.IsPublish).OrderByDescending(x => x.Id).FirstOrDefault();
                if (cL != null)
                {
                    var cListCarousel = JsonConvert.DeserializeObject<IList<CarouselItemForm>>(cL.Data);
                    foreach (var c in cListCarousel)
                    {
                        c.ImageUrl = _mediaService.GetMediaUrl(c.Image);
                        categoryList.carouselItems.Add(c);
                    }
                    categoryList.carouselItems = categoryList.carouselItems.OrderBy(x => x.Sort).ToList();
                    categoryList.CarouselChangeSecond = cL.CarouselChangeSecond;
                    categoryList.displayOrder = cL.DisplayOrder;
                    categoryList.isPublish = cL.IsPublish;
                }
                #endregion

                #region 限時秒殺 WidgetId 為 CountdownList
                var cdL = _widgetInstanceRepository.Query().Where(x => x.WidgetId == "CountdownList" && x.IsPublish).OrderByDescending(x => x.Id).FirstOrDefault();
                if (cdL != null)
                {
                    countdownList.CarouselChangeSecond = cdL.CarouselChangeSecond;
                    countdownList.Countdown = cdL.Countdown;
                    countdownList.displayOrder = cdL.DisplayOrder;
                    countdownList.isPublish = cdL.IsPublish;
                    var cdListCarousel = JsonConvert.DeserializeObject<IList<CountdownItemForm>>(cdL.Data);
                    foreach (var c in cdListCarousel)
                    {
                        c.Image = _mediaService.GetProductThumbnailFileName(c.ProductId);
                        c.ImageUrl = _mediaService.GetMediaUrl(c.Image);
                        c.IsWish = 0;
                        var p = _productPriceRepository.Query()
                            .Include(x => x.Product)
                            .Where(x => x.ProductId == c.ProductId && x.EffectiveDate <= DateTime.Now)
                            .OrderByDescending(x => x.EffectiveDate).ThenByDescending(x => x.Id).FirstOrDefault();
                        if (p != null)
                        {
                            c.ProductName = p.Product.Name;
                            c.SalePrice = p.SalePrice.ToString();
                            c.OriginalPrice = p.OriginalPrice.ToString();
                        }
                        countdownList.countdownItems.Add(c);
                    }
                    countdownList.countdownItems = countdownList.countdownItems.OrderBy(x => x.Sort).ToList();

                    #region 暫時無用註解
                    //var u = _memberService.GetUser(apiToken);
                    //if (u.Success)
                    //{
                    //    var wishList = _wishListRepository.Query().Include(x => x.Items).Where(x => x.UserId == u.User.Id).FirstOrDefault();
                    //    var wishListItem = wishList.Items;
                    //    var cdListCarousel = JsonConvert.DeserializeObject<IList<CountdownItemForm>>(cdL.Data);

                    //    foreach (var c in cdListCarousel)
                    //    {
                    //        // 判斷是否在願望清單內(1 : 是; 0 : 否) 
                    //        c.IsWish = wishListItem.Any(w => w.ProductId == c.ProductId) == true ? 1 : 0;
                    //        var p = _productPriceRepository.Query()
                    //            .Include(x => x.Product)
                    //            .Where(x => x.ProductId == c.ProductId && x.EffectiveDate <= DateTime.Now)
                    //            .OrderByDescending(x => x.EffectiveDate).ThenByDescending(x => x.Id).FirstOrDefault();
                    //        if (p != null)
                    //        {
                    //            c.ProductName = p.Product.Name;
                    //            c.SalePrice = p.SalePrice.ToString();
                    //            c.OriginalPrice = p.OriginalPrice.ToString();
                    //            c.Image = _mediaService.GetProductThumbnailFileName(p.Product.Id);
                    //            c.ImageUrl = _mediaService.GetMediaUrl(c.Image);
                    //        }
                    //        countdownList.countdownItems.Add(c);
                    //    }
                    //    countdownList.countdownItems = countdownList.countdownItems.OrderBy(x => x.Sort).ToList();
                    //}
                    //else
                    //{
                    //    var cdListCarousel = JsonConvert.DeserializeObject<IList<CountdownItemForm>>(cdL.Data);
                    //    foreach (var c in cdListCarousel)
                    //    {
                    //        c.Image = _mediaService.GetProductThumbnailFileName(c.ProductId);
                    //        c.ImageUrl = _mediaService.GetMediaUrl(c.Image);
                    //        c.IsWish = 0;
                    //        var p = _productPriceRepository.Query()
                    //            .Include(x => x.Product)
                    //            .Where(x => x.ProductId == c.ProductId && x.EffectiveDate <= DateTime.Now)
                    //            .OrderByDescending(x => x.EffectiveDate).ThenByDescending(x => x.Id).FirstOrDefault();
                    //        if (p != null)
                    //        {
                    //            c.ProductName = p.Product.Name;
                    //            c.SalePrice = p.SalePrice.ToString();
                    //            c.OriginalPrice = p.OriginalPrice.ToString();
                    //        }
                    //        countdownList.countdownItems.Add(c);
                    //    }
                    //    countdownList.countdownItems = countdownList.countdownItems.OrderBy(x => x.Sort).ToList();
                    //}
                    #endregion
                }
                #endregion

                #region 頁中首靜態內容 WidgetId 為 SecondContent
                var sCt = _widgetInstanceRepository.Query().Where(x => x.WidgetId == "SecondContent" && x.IsPublish).OrderByDescending(x => x.Id).FirstOrDefault();
                if (sCt != null)
                {
                    var bContent = JsonConvert.DeserializeObject<IList<CarouselItemForm>>(sCt.Data);
                    System.Diagnostics.Debug.WriteLine(bContent.Count);
                    foreach (var c in bContent)
                    {
                        c.ImageUrl = _mediaService.GetMediaUrl(c.Image);
                        secondContent.carouselItems.Add(c);
                    }
                    secondContent.carouselItems = secondContent.carouselItems.OrderBy(x => x.Sort).ToList();
                    secondContent.CarouselChangeSecond = sCt.CarouselChangeSecond;
                    secondContent.displayOrder = sCt.DisplayOrder;
                    secondContent.isPublish = sCt.IsPublish;
                }
                #endregion

                #region 頁中輪播圖 WidgetId 為 SecondCarousel
                var sCl = _widgetInstanceRepository.Query().Where(x => x.WidgetId == "SecondCarousel" && x.IsPublish).OrderByDescending(x => x.Id).FirstOrDefault();
                if (sCl != null)
                {
                    var bCarousel = JsonConvert.DeserializeObject<IList<CarouselItemForm>>(sCl.Data);
                    if (showWidgetState != null && showWidgetState.Equals("y", StringComparison.CurrentCultureIgnoreCase))
                    {
                        foreach (var c in bCarousel)
                        {
                            c.ImageUrl = _mediaService.GetMediaUrl(c.Image);
                            secondCarousel.carouselItems.Add(c);
                        }
                        secondCarousel.carouselItems = secondCarousel.carouselItems.OrderBy(x => x.Sort).ToList();
                        secondCarousel.CarouselChangeSecond = sCl.CarouselChangeSecond;
                        secondCarousel.displayOrder = sCl.DisplayOrder;
                        secondCarousel.isPublish = sCl.IsPublish;
                    }
                    else
                    {
                        bCarousel = bCarousel.Where(x => x.IsPublicShow == true).ToList();
                        if (bCarousel != null && bCarousel.Count() != 0)
                        {
                            foreach (var c in bCarousel)
                            {
                                c.ImageUrl = _mediaService.GetMediaUrl(c.Image);
                                secondCarousel.carouselItems.Add(c);
                            }
                            secondCarousel.carouselItems = secondCarousel.carouselItems.OrderBy(x => x.Sort).ToList();
                            secondCarousel.CarouselChangeSecond = sCl.CarouselChangeSecond;
                            secondCarousel.displayOrder = sCl.DisplayOrder;
                            secondCarousel.isPublish = sCl.IsPublish;
                        }
                        else
                        {
                            secondCarousel.isPublish = false;
                        }
                    }
                }
                #endregion

                #region 品牌促銷 WidgetId 為 BrandSale
                var bS = _widgetInstanceRepository.Query().Where(x => x.WidgetId == "BrandSale" && x.IsPublish).OrderByDescending(x => x.Id).FirstOrDefault();
                if (bS != null)
                {
                    var bSCarouse = JsonConvert.DeserializeObject<IList<CarouselItemForm>>(bS.Data);
                    foreach (var c in bSCarouse)
                    {
                        c.ImageUrl = _mediaService.GetMediaUrl(c.Image);
                        brandSale.carouselItems.Add(c);
                    }
                    brandSale.carouselItems = brandSale.carouselItems.OrderBy(x => x.Sort).ToList();
                    brandSale.CarouselChangeSecond = bS.CarouselChangeSecond;
                }
                #endregion

                #region 頁尾四格靜態內容 WidgetId 為 ContentBeforeFooter
                var cBF = _widgetInstanceRepository.Query().Where(x => x.WidgetId == "ContentBeforeFooter" && x.IsPublish).OrderByDescending(x => x.Id).FirstOrDefault();
                if (cBF != null)
                {
                    var cContent = JsonConvert.DeserializeObject<IList<ContentBeforeFooterItemForm>>(cBF.Data);
                    foreach (var c in cContent)
                    {
                        c.ImageUrl = _mediaService.GetMediaUrl(c.Image);
                        contentBeforeFooter.footerItems.Add(c);
                    }
                    contentBeforeFooter.footerItems = contentBeforeFooter.footerItems.OrderBy(x => x.Sort).ToList();
                    contentBeforeFooter.displayOrder = cBF.DisplayOrder;
                    contentBeforeFooter.isPublish = cBF.IsPublish;
                }
                #endregion

                #region 蓋版 WidgetId 為 FrontContent
                var frontCt = _widgetInstanceRepository.Query().Where(x => x.WidgetId == "FrontContent" && x.IsPublish).OrderByDescending(x => x.Id).FirstOrDefault();
                _logger.LogInformation($"frontCt: {JsonConvert.SerializeObject(frontCt, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                if (frontCt != null)
                {
                    var fContent = JsonConvert.DeserializeObject<IList<CarouselItemForm>>(frontCt.Data);
                    if (showWidgetState != null && showWidgetState.Equals("y", StringComparison.CurrentCultureIgnoreCase))
                    {
                        foreach (var c in fContent)
                        {
                            c.ImageUrl = _mediaService.GetMediaUrl(c.Image);
                            frontContent.carouselItems.Add(c);
                        }
                        frontContent.carouselItems = frontContent.carouselItems.OrderBy(x => x.Sort).ToList();
                        frontContent.CarouselChangeSecond = frontCt.CarouselChangeSecond;
                        frontContent.isPublish = frontCt.IsPublish;
                    }
                    else
                    {
                        fContent = fContent.Where(x => x.IsPublicShow == true).ToList();
                        if (fContent != null && fContent.Count() != 0)
                        {
                            foreach (var c in fContent)
                            {
                                c.ImageUrl = _mediaService.GetMediaUrl(c.Image);
                                frontContent.carouselItems.Add(c);
                            }
                            frontContent.carouselItems = frontContent.carouselItems.OrderBy(x => x.Sort).ToList();
                            frontContent.CarouselChangeSecond = frontCt.CarouselChangeSecond;
                            frontContent.isPublish = frontCt.IsPublish;
                        }
                        else
                        {
                            frontContent.isPublish = false;
                        }
                    }
                }
                #endregion

                _logger.LogInformation($"frontContent: {JsonConvert.SerializeObject(frontContent, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                return Json(new { firstContent, firstCarousel, firstAds, categoryList, countdownList, secondContent, secondCarousel, brandSale, contentBeforeFooter, frontContent });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "首頁內容發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 頁首靜態內容
        /// </summary>
        /// <returns></returns>
        [HttpGet("widget/firstContent")]
        public IActionResult GetFirstContent()
        {
            try
            {
                CarouselForm firstContent = new CarouselForm();

                var fCt = _widgetInstanceRepository.Query()
                   .Where(x => x.WidgetId == "FirstContent" && x.IsPublish).OrderByDescending(x => x.Id).FirstOrDefault();
                if (fCt != null)
                {
                    var aContent = JsonConvert.DeserializeObject<IList<CarouselItemForm>>(fCt.Data);
                    foreach (var c in aContent)
                    {
                        c.ImageUrl = _mediaService.GetMediaUrl(c.Image);
                        firstContent.carouselItems.Add(c);
                    }
                    firstContent.carouselItems = firstContent.carouselItems.OrderBy(x => x.Sort).ToList();
                    firstContent.CarouselChangeSecond = fCt.CarouselChangeSecond;
                }
                return Json(new { firstContent });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "頁首靜態內容發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 取得LOGO
        /// </summary>
        /// <returns></returns>
        [HttpGet("widget/logo")]
        public IActionResult GetLogo()
        {
            try
            {
                
                LogoForm loginLogo = new LogoForm();
                LogoForm searchBarLogo = new LogoForm();
                LogoForm footerLogo = new LogoForm();
                
                // 登入頁Logo
                var lLogo = _widgetInstanceRepository.Query()
                   .Where(x => x.WidgetId == "LoginLogo" && x.IsPublish).OrderByDescending(x => x.Id).FirstOrDefault();

                if (lLogo != null)
                {
                    var logL = JsonConvert.DeserializeObject<IList<LogoForm>>(lLogo.Data);
                    foreach (var c in logL)
                    {
                        c.ImageUrl = _mediaService.GetMediaUrl(c.Image);
                        loginLogo.Image = c.ImageUrl;
                        loginLogo.ImageUrl = c.Image;
                    }
                }

                // SearchBarLogo
                var sLogo = _widgetInstanceRepository.Query()
                   .Where(x => x.WidgetId == "SearchBarLogo" && x.IsPublish).OrderByDescending(x => x.Id).FirstOrDefault();
                if (sLogo != null)
                {
                    var sL = JsonConvert.DeserializeObject<IList<LogoForm>>(sLogo.Data);
                    foreach (var c in sL)
                    {
                        c.ImageUrl = _mediaService.GetMediaUrl(c.Image);
                        searchBarLogo.Image = c.ImageUrl;
                        searchBarLogo.ImageUrl = c.Image;
                    }
                }

                // FooterLogo
                var fLogo = _widgetInstanceRepository.Query()
                   .Where(x => x.WidgetId == "FooterLogo" && x.IsPublish).OrderByDescending(x => x.Id).FirstOrDefault();
                if (fLogo != null)
                {
                    var fL = JsonConvert.DeserializeObject<IList<LogoForm>>(fLogo.Data);
                    foreach (var c in fL)
                    {
                        c.ImageUrl = _mediaService.GetMediaUrl(c.Image);
                        footerLogo.Image = c.ImageUrl;
                        footerLogo.ImageUrl = c.Image;
                    }
                }
                return Json(new { loginLogo, searchBarLogo, footerLogo });
                //return Json(new { loginLogo});
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得LOGO發生錯誤");
                return BadRequest();
            }
        }

    }
}
