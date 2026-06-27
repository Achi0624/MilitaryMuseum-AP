//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Extensions.Logging;
//using Newtonsoft.Json;
//using SimplCommerce.Infrastructure.Data;
//using SimplCommerce.Module.Core.Areas.Core.ViewModels;
//using SimplCommerce.Module.Core.Models;
//using SimplCommerce.Module.Core.Services;
////using SimplCommerce.Module.Member.Services;


//namespace SimplCommerce.Module.Core.Areas.Core.Controllers
//{
//    [Area("Core")]
//    [Route("api/public/core")]
//    public class WidgetApiPublicController : Controller
//    {
//        private readonly IWidgetInstanceService _widgetInstanceService;
//        private readonly IRepository<WidgetInstance> _widgetInstanceRepository;
//        private readonly IMediaService _mediaService;
//        private readonly IContentLocalizationService _contentLocalizationService;
//        private readonly ILogger _logger;
//        //private readonly IMemberService _memberService;

//        public WidgetApiPublicController(IWidgetInstanceService widgetInstanceService, 
//            IRepository<WidgetInstance> widgetInstanceRepository, 
//            IContentLocalizationService contentLocalizationService, 
//            IMediaService mediaService,
//             ILoggerFactory loggerFactory
//            //,
//            //IMemberService memberService
//            )
//        {
//            _widgetInstanceRepository = widgetInstanceRepository;
//            _widgetInstanceService = widgetInstanceService;
//            _mediaService = mediaService;
//            _contentLocalizationService = contentLocalizationService;
//            //_memberService = memberService;
//            _logger = loggerFactory.CreateLogger<WidgetApiPublicController>();
//        }

//        /// <summary>
//        /// 首頁內容
//        /// </summary>
//        /// <returns></returns>
//        [HttpGet("widget")]
//        public IActionResult GetWidget(string apiToken)
//        {
//            try
//            {
//                CarouselForm firstContent = new CarouselForm();
//                CarouselForm firstCarousel = new CarouselForm();
//                CarouselForm firstAds = new CarouselForm();
//                CarouselForm categoryList = new CarouselForm();
//                List<CarouselItemForm> countdownList = new List<CarouselItemForm>();
//                CarouselForm secondContent = new CarouselForm();
//                CarouselForm secondCarousel = new CarouselForm();
//                CarouselForm brandSale = new CarouselForm();
//                List<ContentBeforeFooterForm> contentBeforeFooter = new List<ContentBeforeFooterForm>();
//                CarouselForm frontContent = new CarouselForm();

//                // 頁首靜態內容 WidgetId 為 FirstContent
//                var fCt = _widgetInstanceRepository.Query()
//                    .Where(x => x.WidgetId == "FirstContent" && x.IsPublish).OrderByDescending(x => x.Id).FirstOrDefault();
//                if(fCt != null)
//                {
//                    var aContent = JsonConvert.DeserializeObject<IList<CarouselItemForm>>(fCt.Data);
//                    foreach (var c in aContent)
//                    {
//                        c.ImageUrl = _mediaService.GetMediaUrl(c.Image);
//                        firstContent.carouselItems.Add(c);
//                    }
//                    firstContent.carouselItems = firstContent.carouselItems.OrderBy(x => x.Sort).ToList();
//                }

//                // 頁首輪播圖 WidgetId 為 FirstCarousel
//                var fCl = _widgetInstanceRepository.Query().Where(x => x.WidgetId == "FirstCarousel" && x.IsPublish).OrderByDescending(x => x.Id).FirstOrDefault();
//                if (fCl != null)
//                {
//                    var aCarousel = JsonConvert.DeserializeObject<IList<CarouselItemForm>>(fCl.Data);
//                    foreach (var c in aCarousel)
//                    {
//                        c.ImageUrl = _mediaService.GetMediaUrl(c.Image);
//                        firstCarousel.carouselItems.Add(c);
//                    }
//                    firstCarousel.carouselItems = firstCarousel.carouselItems.OrderBy(x => x.Sort).ToList();
//                }

//                // 首頁上四格廣告 WidgetId 為 FirstAds
//                var fAd = _widgetInstanceRepository.Query().Where(x => x.WidgetId == "FirstAds" && x.IsPublish).OrderByDescending(x => x.Id).FirstOrDefault();
//                if (fAd != null)
//                {
//                    var adCarousel = JsonConvert.DeserializeObject<IList<CarouselItemForm>>(fAd.Data);
//                    foreach (var c in adCarousel)
//                    {
//                        c.ImageUrl = _mediaService.GetMediaUrl(c.Image);
//                        firstAds.carouselItems.Add(c);
//                    }
//                    firstAds.carouselItems = firstAds.carouselItems.OrderBy(x => x.Sort).ToList();
//                }

//                // 精選商品分類 WidgetId 為 CategoryList
//                var cL = _widgetInstanceRepository.Query().Where(x => x.WidgetId == "CategoryList" && x.IsPublish).OrderByDescending(x => x.Id).FirstOrDefault();
//                if (cL != null)
//                {
//                    var cListCarousel = JsonConvert.DeserializeObject<IList<CarouselItemForm>>(cL.Data);
//                    foreach (var c in cListCarousel)
//                    {
//                        c.ImageUrl = _mediaService.GetMediaUrl(c.Image);
//                        categoryList.carouselItems.Add(c);
//                    }
//                    categoryList.carouselItems = categoryList.carouselItems.OrderBy(x => x.Sort).ToList();
//                }

//                // 限時秒殺 WidgetId 為 CountdownList
//                //var u = _memberService.
//                var cdL = _widgetInstanceRepository.Query().Where(x => x.WidgetId == "CountdownList" && x.IsPublish).OrderByDescending(x => x.Id).FirstOrDefault();
//                if (cdL != null)
//                {
//                    var cdListCarousel = JsonConvert.DeserializeObject<IList<CarouselItemForm>>(cdL.Data);
//                    foreach (var c in cdListCarousel)
//                    {
//                        c.ImageUrl = _mediaService.GetMediaUrl(c.Image);
//                        countdownList.Add(c);
//                    }
//                    countdownList = countdownList.OrderBy(x => x.Sort).ToList();
//                }

//                // 頁中首靜態內容 WidgetId 為 SecondContent
//                var sCt = _widgetInstanceRepository.Query()
//                    .Where(x => x.WidgetId == "SecondContent" && x.IsPublish).OrderByDescending(x => x.Id).FirstOrDefault();
//                if (sCt != null)
//                {
//                    var bContent = JsonConvert.DeserializeObject<IList<CarouselItemForm>>(sCt.Data);
//                    System.Diagnostics.Debug.WriteLine(bContent.Count);
//                    foreach (var c in bContent)
//                    {
//                        c.ImageUrl = _mediaService.GetMediaUrl(c.Image);
//                        secondContent.carouselItems.Add(c);
//                    }
//                    secondContent.carouselItems = secondContent.carouselItems.OrderBy(x => x.Sort).ToList();
//                }

//                // 頁中輪播圖 WidgetId 為 SecondCarousel
//                var sCl = _widgetInstanceRepository.Query().Where(x => x.WidgetId == "SecondCarousel" && x.IsPublish).OrderByDescending(x => x.Id).FirstOrDefault();
//                if (sCl != null)
//                {
//                    var bCarouse = JsonConvert.DeserializeObject<IList<CarouselItemForm>>(sCl.Data);
//                    foreach (var c in bCarouse)
//                    {
//                        c.ImageUrl = _mediaService.GetMediaUrl(c.Image);
//                        secondCarousel.carouselItems.Add(c);
//                    }
//                    secondCarousel.carouselItems = secondCarousel.carouselItems.OrderBy(x => x.Sort).ToList();
//                }

//                // 品牌促銷 WidgetId 為 BrandSale
//                var bS = _widgetInstanceRepository.Query().Where(x => x.WidgetId == "BrandSale" && x.IsPublish).OrderByDescending(x => x.Id).FirstOrDefault();
//                if (bS != null)
//                {
//                    var bSCarouse = JsonConvert.DeserializeObject<IList<CarouselItemForm>>(bS.Data);
//                    foreach (var c in bSCarouse)
//                    {
//                        c.ImageUrl = _mediaService.GetMediaUrl(c.Image);
//                        brandSale.carouselItems.Add(c);
//                    }
//                    brandSale.carouselItems = brandSale.carouselItems.OrderBy(x => x.Sort).ToList();
//                }

//                // 頁尾四格靜態內容 WidgetId 為 ContentBeforeFooter
//                var cBF = _widgetInstanceRepository.Query().Where(x => x.WidgetId == "ContentBeforeFooter" && x.IsPublish).OrderByDescending(x => x.Id).FirstOrDefault();
//                if (cBF != null)
//                {
//                    var cContent = JsonConvert.DeserializeObject<IList<ContentBeforeFooterForm>>(cBF.Data);
//                    foreach (var c in cContent)
//                    {
//                        c.ImageUrl = _mediaService.GetMediaUrl(c.Image);
//                        contentBeforeFooter.Add(c);
//                    }
//                    contentBeforeFooter = contentBeforeFooter.OrderBy(x => x.Sort).ToList();
//                }

//                // 蓋版 WidgetId 為 FrontContent
//                var frontCt = _widgetInstanceRepository.Query().Where(x => x.WidgetId == "FrontContent" && x.IsPublish).OrderByDescending(x => x.Id).FirstOrDefault();
//                if (frontCt != null)
//                {
//                    var fContent = JsonConvert.DeserializeObject<IList<CarouselItemForm>>(frontCt.Data);
//                    foreach (var c in fContent)
//                    {
//                        c.ImageUrl = _mediaService.GetMediaUrl(c.Image);
//                        frontContent.carouselItems.Add(c);
//                    }
//                    frontContent.carouselItems = frontContent.carouselItems.OrderBy(x => x.Sort).ToList();
//                }

//                return Json(new { firstContent, firstCarousel, firstAds, categoryList, countdownList, secondContent, secondCarousel, brandSale, contentBeforeFooter, frontContent });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "首頁內容發生錯誤");
//                return BadRequest();
//            }
//        }

//        /// <summary>
//        /// 頁首靜態內容
//        /// </summary>
//        /// <returns></returns>
//        [HttpGet("widget/firstContent")]
//        public IActionResult GetFirstContent()
//        {
//            try
//            {
//                List<CarouselItemForm> firstContent = new List<CarouselItemForm>();

//                // 頁首靜態內容 WidgetId 為FirstContent
//                var fCt = _widgetInstanceRepository.Query()
//                    .Where(x => x.WidgetId == "FirstContent" && x.IsPublish).OrderByDescending(x => x.Id).FirstOrDefault();
//                if (fCt != null)
//                {
//                    var aContent = JsonConvert.DeserializeObject<IList<CarouselItemForm>>(fCt.Data);
//                    foreach (var c in aContent)
//                    {
//                        c.ImageUrl = _mediaService.GetMediaUrl(c.Image);
//                        firstContent.Add(c);
//                    }
//                }
//                return Json(new { firstContent });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "頁首靜態內容發生錯誤");
//                return BadRequest();
//            }
//        }

        
//    }

    
//}
