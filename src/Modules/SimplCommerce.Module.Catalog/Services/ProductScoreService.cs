using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SimplCommerce.Infrastructure;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Core.Areas.Core.Controllers;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Member.Services;
using Newtonsoft.Json;
using SimplCommerce.Module.Orders.Models;
using NPOI.SS.Formula.Functions;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using static Org.BouncyCastle.Crypto.Engines.SM2Engine;
using System.Collections;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace SimplCommerce.Module.Catalog.Services
{
    public class ProductScoreService : IProductScoreService
    {
        private const string ProductEntityTypeId = "Product";

        private readonly ILogger _logger;
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<Models.ProductScore> _productScoreRepository;
        private readonly IRepository<User> _userRepository;
        private readonly IMemberService _memberService;
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<OrderProductDetail> _orderProductDetailRepository;
        private readonly IRepository<ProductFile> _productFileRepository;
        private readonly IMediaService _mediaService;
        private readonly IRepository<ProductOptionCombination> _productOptionCombinationRepository;

        public ProductScoreService
            (
                ILoggerFactory loggerFactory,
                IRepository<Product> productRepository,
                IRepository<Models.ProductScore> productScoreRepository,
                IRepository<User> userRepository,
                IMemberService memberService,
                IRepository<Order> orderRepository,
                IRepository<OrderProductDetail> orderProductDetailRepository,
                IRepository<ProductFile> productFileRepository,
                IMediaService mediaService,
                IRepository<ProductOptionCombination> productOptionCombinationRepository

            )
        {
            _logger = loggerFactory.CreateLogger<ExternalApiController>();
            _productRepository = productRepository;
            _productScoreRepository = productScoreRepository;
            _userRepository = userRepository;
            _memberService = memberService;
            _orderRepository = orderRepository;
            _orderProductDetailRepository = orderProductDetailRepository;
            _productFileRepository = productFileRepository;
            _mediaService = mediaService;
            _productOptionCombinationRepository = productOptionCombinationRepository;
        }

        /// <summary>
        /// 查詢商品評價
        /// 1.分頁查詢
        /// 2.根據主商品連同查詢子商品的評價
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public async Task<ProductScoreQueryResponse> QueryByPage(ProductScoreQueryForm form)
        {
            string execDesc = "查詢商品評價";
            int pageSize = SimplConstants.PAGE_SIZE;      //一頁幾筆
            int skipCount = Math.Max((form.CurrentPage - 1), 0) * pageSize;      //過濾前面筆數
            _logger.LogInformation($"{execDesc}開始，商品編號:{form.ProductId}");

            try
            {
                var product = await _productRepository.Query().FirstOrDefaultAsync(x => x.Id == form.ProductId);
                if (product == null) 
                {
                    return new ProductScoreQueryResponse
                    {
                        Code = -3,
                        Message = "查無商品編號"
                    };
                }

                var productScore = _productScoreRepository.Query();
                if (product.HasOptions)
                {
                    var poc = await _productOptionCombinationRepository
                        .Query()
                        .Where(x => x.ParentProductId == form.ProductId)
                        .Select(x => x.ProductId)
                        .ToListAsync();

                    productScore = productScore.Where(x => poc.Contains(x.ProductId));
                }
                else
                {
                    productScore = productScore.Where(x => x.ProductId == form.ProductId);
                }

                if (productScore.Count() <= 0)
                {
                    _logger.LogInformation($"{execDesc} 結束");
                    return new ProductScoreQueryResponse
                    {
                        Code = -2,
                        Message = "查無商品評論"
                    };
                }

                productScore = productScore.Skip(skipCount).Take(pageSize);

                List<ProductScoreQueryResult> result = await productScore.Select(x => new ProductScoreQueryResult
                {
                    Nickname = x.CreateBy.Nickname,
                    Score = x.Score,
                    OptionName = x.Product.OptionCombinations.FirstOrDefault() != null ? x.Product.OptionCombinations.FirstOrDefault().Option.Name : null,
                    OptionValue = x.Product.OptionCombinations.FirstOrDefault() != null ? x.Product.OptionCombinations.FirstOrDefault().Value : null,
                    ScoreReason = x.ProductScoreReason,
                    CreatedOn = x.CreatedOn
                }).OrderByDescending(x => x.CreatedOn).ToListAsync();

                _logger.LogInformation($"{execDesc} 結束");
                return new ProductScoreQueryResponse
                {
                    Code = 200,
                    Message = "查詢成功",
                    Data = result
                };
            }
            catch (Exception ex) 
            {
                _logger.LogError($"{execDesc} 發生錯誤", ex);
                return new ProductScoreQueryResponse
                {
                    Code = -1,
                    Message = "系統忙碌中，請稍後。"
                };
            }
        }

        //TODO APP 商品評價建立


        public async Task<OrderProductDetailQueryResponse> QueryOrderDetail(OrderProductDetailQueryForm form, long userId)
        {
            string execDesc = "查詢訂單明細(商品評價)";
            _logger.LogInformation($"{execDesc}開始，訂單編號:{form.OrderNo}");

            try
            {
                OrderProductDetailQueryResponse res = new OrderProductDetailQueryResponse();
                List<OrderProductDetailQuery> productList = new List<OrderProductDetailQuery>();
                var order = await _orderRepository.Query().Where(x => x.CustomerId == userId && x.OrderNo == form.OrderNo).FirstOrDefaultAsync();
                if(order == null)
                {
                    return new OrderProductDetailQueryResponse
                    {
                        Code = -1,
                        Message = "查詢不到訂單"
                    };
                }
                else
                {
                    if(order.IsProductScore.HasValue && order.IsProductScore.Value)
                    {
                        res.IsProductScore = true;
                        res.OrderId = order.Id;
                    }
                    else
                    {
                        List<long> detailList = _orderProductDetailRepository.Query()
                        .Where(x => x.OrderId == order.Id).Select(x => x.ProductId).Distinct().ToList();
                        productList = await _productRepository.Query()
                        .Include(x => x.OptionCombinations).ThenInclude(x => x.Option)
                        .Where(x => detailList.Contains(x.Id)).Select(x => new OrderProductDetailQuery
                        {
                            ProductId = x.Id,
                            ProductName = string.IsNullOrEmpty(x.MetaTitle) ? x.Name : x.MetaTitle,
                            OptionName = x.OptionCombinations.FirstOrDefault() != null ? x.OptionCombinations.FirstOrDefault().Option.Name : null,
                            OptionValue = x.OptionCombinations.FirstOrDefault() != null ? x.OptionCombinations.FirstOrDefault().Value : null,
                        }).ToListAsync();
                        foreach (var p in productList)
                        {
                            p.ThumbnailUrl = _mediaService.GetProductThumbnailUrl(p.ProductId);
                        }

                        res.Data = productList;
                    }
                }
                res.Code = 200;
                return res;
                
            }
            catch (Exception ex)
            {
                _logger.LogError($"{execDesc} 發生錯誤", ex);
                return new OrderProductDetailQueryResponse
                {
                    Code = -1,
                    Message = "系統忙碌中，請稍後。"
                };
            }
        }

        public async Task<ProductScoreResponse> Save(OrderProductDetailQueryForm form, long userId)
        {
            string execDesc = "填寫商品評價";
            _logger.LogInformation($"{execDesc}開始，訂單編號:{form.OrderNo}");
            DateTime now = DateTime.Now;
            var threeMonthsAgo = DateTime.Now.AddMonths(-3);
            var sixMonthsAgo = DateTime.Now.AddMonths(-6);

            try
            {
                List<OrderProductDetailQuery> productList = new List<OrderProductDetailQuery>();
                var order = await _orderRepository.Query().Where(x => x.CustomerId == userId && x.OrderNo == form.OrderNo).FirstOrDefaultAsync();
                if (order == null)
                {
                    return new ProductScoreResponse
                    {
                        Code = -1,
                        Message = "查詢不到訂單"
                    };
                }
                else
                {
                    if (order.IsProductScore.HasValue && order.IsProductScore.Value)
                    {
                        return new ProductScoreResponse
                        {
                            Code = -1,
                            Message = "訂單已填寫過商品評價"
                        };
                    }
                    else
                    {
                        using var transactionOrder = _orderRepository.BeginTransaction();
                        try
                        {
                            
                            List<Models.ProductScore> productScoreList = new List<Models.ProductScore>();
                            foreach (var item in form.ProductScores)
                            {
                                Models.ProductScore productScore = new Models.ProductScore
                                {
                                    ProductId = item.ProductId,
                                    OrderId = order.Id,
                                    ProductScoreReason = item.ScoreReason,
                                    Score = item.Score,
                                    CreatedById = userId,
                                    CreatedOn = now
                                };

                                productScoreList.Add(productScore);
                            }
                            _productScoreRepository.AddRange(productScoreList);
                            await _productScoreRepository.SaveChangesAsync();

                            foreach (var item in productScoreList)
                            {
                                await CalculateProductScore(item.ProductId);
                            }

                            order.IsProductScore = true;
                            order.LatestUpdatedById = userId;
                            order.LatestUpdatedOn = now;
                            await _orderRepository.SaveChangesAsync();
                            transactionOrder.Commit();

                        }
                        catch (Exception e)
                        {
                            transactionOrder.Rollback();
                            return new ProductScoreResponse
                            {
                                Code = -1,
                                Message = "系統錯誤-商品評價未完成"
                            };
                        }
                        
                    }
                }
                return new ProductScoreResponse
                {
                    Code = 200,
                    Message = "填寫完成"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError($"{execDesc} 發生錯誤", ex);
                return new OrderProductDetailQueryResponse
                {
                    Code = -1,
                    Message = "系統忙碌中，請稍後。"
                };
            }
        }

        private async Task CalculateProductScore(long productId)
        {
            var threeMonthsAgo = DateTime.Now.AddMonths(-3);
            var sixMonthsAgo = DateTime.Now.AddMonths(-6);
            //var product = await _productRepository.Query().FirstOrDefaultAsync(x => x.Id == productId);
            List<long> pIdList = new List<long>();
            Product parentProduct;
            // 找主商品
            long parentProductId = _productOptionCombinationRepository.Query()
                                   .Where(x => x.ProductId == productId && x.IsDisplay).Select(x => x.ParentProductId).FirstOrDefault();

            // 若沒有主商品 則自己為主商品
            if(parentProductId == 0)
            {
                parentProductId = productId;
                pIdList.Add(parentProductId);
            }
            else
            {
                pIdList = _productOptionCombinationRepository.Query()
                        .Where(x => x.ParentProductId == parentProductId)
                        .Select(x => x.ProductId)
                        .Distinct()
                        .ToList();
                if (!pIdList.Contains(parentProductId))
                {
                    pIdList.Add(parentProductId);
                }
            }

            parentProduct = await _productRepository.Query().FirstOrDefaultAsync(x => x.Id == parentProductId);

            // 查詢最近三個月的評分數量
            var threeMonthCount = _productScoreRepository.Query()
                .Where(x => pIdList.Contains(x.ProductId) && x.CreatedOn > threeMonthsAgo)
                .Count();

            // 如果有評分紀錄則計算平均，否則給 0
            var threeMonthAverage = threeMonthCount > 0
                ? _productScoreRepository.Query()
                    .Where(x => pIdList.Contains(x.ProductId) && x.CreatedOn > threeMonthsAgo)
                    .Average(x => x.Score)
                : 0;


            if (threeMonthAverage < 3.9)
            {
                var sixMonthCount = _productScoreRepository.Query()
                    .Where(x => pIdList.Contains(x.ProductId) && x.CreatedOn > sixMonthsAgo)
                    .Count();

                var sixMonthAverage = sixMonthCount > 0
                    ? _productScoreRepository.Query()
                        .Where(x => pIdList.Contains(x.ProductId) && x.CreatedOn > sixMonthsAgo)
                        .Average(x => x.Score)
                    : 0;

                if (sixMonthAverage < 3.9)
                {
                    var allCount = _productScoreRepository.Query()
                        .Where(x => pIdList.Contains(x.ProductId))
                        .Count();

                    var allAverage = allCount > 0
                        ? _productScoreRepository.Query()
                            .Where(x => pIdList.Contains(x.ProductId))
                            .Average(x => x.Score)
                        : 0;

                    parentProduct.ScoreAverage = (decimal?)allAverage;
                }
                else
                {
                    parentProduct.ScoreAverage = (decimal?)sixMonthAverage;
                }
            }
            else
            {
                parentProduct.ScoreAverage = (decimal?)threeMonthAverage;
            }
            parentProduct.ScoreCount = _productScoreRepository.Query()
                    .Where(x => pIdList.Contains(x.ProductId))
                    .Count();
            parentProduct.LatestUpdatedOn = DateTime.Now;
            parentProduct.LatestUpdatedById = 10;
            await _productRepository.SaveChangesAsync();
        }

        public async Task<ProductScoreReportResponse> QueryReport(ProductScoreReportRequest form)
        {
            string execDesc = "查詢商品滿意度統計";
            int pageSize = SimplConstants.PAGE_SIZE;

            try
            {
                var product = _productRepository.Query().Where(x => x.IsVisibleIndividually);
                if (!string.IsNullOrEmpty(form.Name))
                {
                    product = product.Where(x => x.Name.Contains(form.Name));
                }

                if (!string.IsNullOrEmpty(form.BarCode))
                {
                    var productIds = _productRepository.Query()
                        .Where(x => x.BarCode.Contains(form.BarCode))
                        .Select(x => x.Id)
                        .ToList();

                    var parentProductIdList = productIds
                        .Union(
                            _productOptionCombinationRepository.Query()
                                .Where(option => productIds.Contains(option.ProductId))
                                .Select(option => option.ParentProductId)
                        )
                        .Distinct()
                        .ToList();
                    product = product.Where(x => parentProductIdList.Contains(x.Id));
                }

                if (!string.IsNullOrEmpty(form.SnCode))
                {
                    product = product.Where(x => x.SN.Contains(form.SnCode));
                }

                if (form.AvgScore != 0)
                {
                    if (form.AvgScore == 1)
                    {
                        product = product.Where(x => x.ScoreAverage != null && x.ScoreAverage >=1 && x.ScoreAverage < 2);
                    }
                    else if (form.AvgScore == 2)
                    {
                        product = product.Where(x => x.ScoreAverage != null && x.ScoreAverage >= 2 && x.ScoreAverage < 3);
                    }
                    else if (form.AvgScore == 3)
                    {
                        product = product.Where(x => x.ScoreAverage != null && x.ScoreAverage >= 3 && x.ScoreAverage < 4);
                    }
                    else if (form.AvgScore == 4)
                    {
                        product = product.Where(x => x.ScoreAverage != null && x.ScoreAverage >= 4 && x.ScoreAverage <= 5);
                    }
                }

                product = product.OrderByDescending(x => x.ScoreAverage);

                // 計算總記錄數
                var totalRecords = product.Count();
                var totalPages = 0;
                if (form.Page > 0)
                {
                    // 每頁顯示的記錄數
                    pageSize = form.ItemsPerPage;
                    int skipCount = Math.Max((form.Page - 1), 0) * pageSize;

                    // 計算總頁數
                    totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

                    product = product.Skip(skipCount).Take(pageSize);
                }

                var productData = await product.ToListAsync();

                List<ProductScoreReportData> data = productData.Select(x => new ProductScoreReportData
                {
                    Id = x.Id,
                    ProductName = x.Name,
                    BarCode = x.BarCode,
                    SnCode = x.SN ?? "",
                    ScoreCount = x.ScoreCount ?? 0,
                    AvgScore = x.ScoreAverage ?? 0
                }).ToList();
                foreach(var p in data)
                {
                    List<long>pIdList = await _productOptionCombinationRepository.Query().Where(x => x.ParentProductId == p.Id).Select(x => x.ProductId).ToListAsync();
                    if (pIdList.Count == 0 || pIdList == null) 
                    {
                        pIdList.Add(p.Id);
                    }
                    var scoreList = _productScoreRepository.Query().Where(x => pIdList.Contains(x.ProductId)).ToList();
                    if (scoreList.Count > 0)
                    {
                        p.OneCount = scoreList.Where(x => x.Score == 1).Count();
                        p.TwoCount = scoreList.Where(x => x.Score == 2).Count();
                        p.ThreeCount = scoreList.Where(x => x.Score == 3).Count();
                        p.FourCount = scoreList.Where(x => x.Score == 4).Count();
                        p.FiveCount = scoreList.Where(x => x.Score == 5).Count();
                    }
                }

                _logger.LogInformation($"{execDesc} 結束");
                return new ProductScoreReportResponse
                {
                    Code = 200,
                    Message ="查詢成功",
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    CurrentPage = form.Page,
                    Data = data
                };

            }
            catch (Exception ex)
            {
                _logger.LogError($"{execDesc} 發生錯誤", ex);
                return new ProductScoreReportResponse
                {
                    Code = -1,
                    Message = "系統忙碌中，請稍後。"
                };
            }
        }
        public IWorkbook BgExportReport(List<ProductScoreReportData> data)
        {
            string exeDesc = "商品滿意度統計匯出Excel";
            _logger.LogInformation($"{exeDesc} 開始");

            #region excel 宣告設定
            //建立Excel
            IWorkbook workbook = new XSSFWorkbook();
            ISheet productSheet = workbook.CreateSheet("商品滿意度統計");
            // Font
            IFont font = workbook.CreateFont();
            font.FontHeightInPoints = 14;
            font.FontName = "標楷體";
            // FontBold
            IFont fontBold = workbook.CreateFont();
            fontBold.IsBold = false;
            fontBold.FontHeightInPoints = 14;
            fontBold.FontName = "標楷體";
            // Border
            ICellStyle styleBorder = workbook.CreateCellStyle();
            styleBorder.BorderTop = BorderStyle.Thin;
            styleBorder.BorderRight = BorderStyle.Thin;
            styleBorder.BorderBottom = BorderStyle.Thin;
            styleBorder.BorderLeft = BorderStyle.Thin;
            // Style
            ICellStyle style = workbook.CreateCellStyle();
            style.CloneStyleFrom(styleBorder);
            style.SetFont(font);
            style.VerticalAlignment = VerticalAlignment.Center;
            // StyleTitle
            ICellStyle styleTitle = workbook.CreateCellStyle();
            styleTitle.CloneStyleFrom(style);
            styleTitle.SetFont(fontBold);
            styleTitle.Alignment = HorizontalAlignment.Center;
            // StyleCenter
            ICellStyle styleCenter = workbook.CreateCellStyle();
            styleCenter.CloneStyleFrom(style);
            styleCenter.Alignment = HorizontalAlignment.Center;

            IRow productRow;
            ICell productCell;
            int productRowIndex = default;
            int col = -1;
            productRow = productSheet.CreateRow(productRowIndex++);
            #endregion

            //_logger.LogInformation($"{exeDesc} 確認點，填入標頭以及設定欄位寬度");
            foreach (KeyValuePair<int, string> dict in new Dictionary<int, string> { { ++col, "商品名稱" }, { ++col, "貨號" }, { ++col, "SN編號" }, { ++col, "評分次數" },
                 { ++col, "平均分數" },{ ++col, "1分總次數" },{ ++col, "2分總次數" },{ ++col, "3分總次數" },{ ++col, "4分總次數" },{ ++col, "5分總次數" },})
            {
                int key = dict.Key;
                productCell = productRow.CreateCell(dict.Key);
                productCell.SetCellValue(dict.Value);
                productCell.CellStyle = styleTitle;
            }
            int[] width = { 50, 15, 15,15,15,15,15,15,15,15 };
            for (int c = 0; c <= col; c++)
            {
                productSheet.SetColumnWidth(c, width[c] * 256);
            }

            //_logger.LogInformation($"{exeDesc} 確認點，填入資料");
            Dictionary<int, string> productScoreListDict;
            foreach (var product in data)
            {
                col = -1;
                productScoreListDict = new() {
                            { ++col, product.ProductName ?? string.Empty},
                            { ++col, product.BarCode ?? string.Empty },
                            { ++col, product.SnCode ?? string.Empty },
                            { ++col, product.ScoreCount.ToString() ?? string.Empty },
                            { ++col, product.AvgScore.ToString() ?? string.Empty },
                            { ++col, product.OneCount.ToString() ?? string.Empty },
                            { ++col, product.TwoCount.ToString() ?? string.Empty },
                            { ++col, product.ThreeCount.ToString() ?? string.Empty },
                            { ++col, product.FourCount.ToString() ?? string.Empty },
                            { ++col, product.FiveCount.ToString() ?? string.Empty }
                        };
                productRow = productSheet.CreateRow(productRowIndex++);
                foreach (KeyValuePair<int, string> dict in productScoreListDict)
                {
                    int key = dict.Key;
                    productCell = productRow.CreateCell(key);
                    productCell.SetCellValue(dict.Value);
                    productCell.CellStyle = (style);
                }
            }
            _logger.LogInformation($"{exeDesc} 確認點，填入完畢，回傳");
            return workbook;
        }

        public async Task<ProductScoreBgQueryResponse> Query(ProductScoreQueryRequest form)
        {
            string execDesc = "查詢商品評價";
            int pageSize = SimplConstants.PAGE_SIZE;

            try
            {
                var productScore = _productScoreRepository.Query()
                    .Include(x => x.Product).ThenInclude(x => x.OptionCombinations).ThenInclude(x => x.Option)
                    .Include(x => x.Order)
                    .AsQueryable();
                if (!string.IsNullOrEmpty(form.Name))
                {
                    productScore = productScore.Where(x => x.Product.Name.Contains(form.Name));
                }

                if (!string.IsNullOrEmpty(form.BarCode))
                {
                    productScore = productScore.Where(x => x.Product.BarCode.Contains(form.BarCode));
                }

                if (!string.IsNullOrEmpty(form.SnCode))
                {
                    productScore = productScore.Where(x => x.Product.SN.Contains(form.SnCode));
                }

                if (form.Score != 0)
                {
                    List<int> scoreList = new List<int> { 1, 2, 3, 4, 5 };
                    if (scoreList.Contains(form.Score))
                    {
                        productScore = productScore.Where(x => x.Score == form.Score);
                    }
                    else if (form.Score == 12)
                    {
                        productScore = productScore.Where(x => x.Score <= 2);
                    }
                    else if (form.Score == 45)
                    {
                        productScore = productScore.Where(x => x.Score >= 4);
                    }
                }

                if (form.DateTimeStart.HasValue)
                {
                    productScore = productScore.Where(x => x.CreatedOn >= form.DateTimeStart.Value);
                }

                if (form.DateTimeEnd.HasValue)
                {
                    productScore = productScore.Where(x => x.CreatedOn < form.DateTimeEnd.Value.AddDays(1));
                }

                productScore = productScore.OrderByDescending(x => x.CreatedOn);

                // 計算總記錄數
                var totalRecords = productScore.Count();
                var totalPages = 0;
                if (form.Page > 0)
                {
                    // 每頁顯示的記錄數
                    pageSize = form.ItemsPerPage;
                    int skipCount = Math.Max((form.Page - 1), 0) * pageSize;

                    // 計算總頁數
                    totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

                    productScore = productScore.Skip(skipCount).Take(pageSize);
                }

                var productData = await productScore.ToListAsync();

                List<ProductScoreQueryData> data = productData.Select(x => new ProductScoreQueryData
                {
                    Id = x.Id,
                    CreatedOn = x.CreatedOn,
                    OrdeNo = x.Order.OrderNo,
                    Name = x.Product.Name,
                    BarCode = x.Product.BarCode,
                    OptionName = x.Product.OptionCombinations.FirstOrDefault() != null ? x.Product.OptionCombinations.FirstOrDefault().Option.Name : null,
                    OptionValue = x.Product.OptionCombinations.FirstOrDefault() != null ? x.Product.OptionCombinations.FirstOrDefault().Value : null,
                    SnCode = x.Product.SN,
                    Score = x.Score,
                    ProductScoreReason = x.ProductScoreReason
                }).ToList();
                
                _logger.LogInformation($"{execDesc} 結束");
                return new ProductScoreBgQueryResponse
                {
                    Code = 200,
                    Message = "查詢成功",
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    CurrentPage = form.Page,
                    Data = data
                };

            }
            catch (Exception ex)
            {
                _logger.LogError($"{execDesc} 發生錯誤", ex);
                return new ProductScoreBgQueryResponse
                {
                    Code = -1,
                    Message = "系統忙碌中，請稍後。"
                };
            }
        }
        public IWorkbook BgExport(List<ProductScoreQueryData> data)
        {
            string exeDesc = "商品評價匯出Excel";
            _logger.LogInformation($"{exeDesc} 開始");

            #region excel 宣告設定
            //建立Excel
            IWorkbook workbook = new XSSFWorkbook();
            ISheet productSheet = workbook.CreateSheet("商品評價");
            // Font
            IFont font = workbook.CreateFont();
            font.FontHeightInPoints = 14;
            font.FontName = "標楷體";
            // FontBold
            IFont fontBold = workbook.CreateFont();
            fontBold.IsBold = false;
            fontBold.FontHeightInPoints = 14;
            fontBold.FontName = "標楷體";
            // Border
            ICellStyle styleBorder = workbook.CreateCellStyle();
            styleBorder.BorderTop = BorderStyle.Thin;
            styleBorder.BorderRight = BorderStyle.Thin;
            styleBorder.BorderBottom = BorderStyle.Thin;
            styleBorder.BorderLeft = BorderStyle.Thin;
            // Style
            ICellStyle style = workbook.CreateCellStyle();
            style.CloneStyleFrom(styleBorder);
            style.SetFont(font);
            style.VerticalAlignment = VerticalAlignment.Center;
            // StyleTitle
            ICellStyle styleTitle = workbook.CreateCellStyle();
            styleTitle.CloneStyleFrom(style);
            styleTitle.SetFont(fontBold);
            styleTitle.Alignment = HorizontalAlignment.Center;
            // StyleCenter
            ICellStyle styleCenter = workbook.CreateCellStyle();
            styleCenter.CloneStyleFrom(style);
            styleCenter.Alignment = HorizontalAlignment.Center;

            IRow productRow;
            ICell productCell;
            int productRowIndex = default;
            int col = -1;
            productRow = productSheet.CreateRow(productRowIndex++);
            #endregion

            //_logger.LogInformation($"{exeDesc} 確認點，填入標頭以及設定欄位寬度");
            foreach (KeyValuePair<int, string> dict in new Dictionary<int, string> { { ++col, "評價日期" }, { ++col, "訂單編號" }, { ++col, "評價商品" }, { ++col, "貨號" },
                 { ++col, "型號" },{ ++col, "SN編號" },{ ++col, "客戶評分" },{ ++col, "客戶留言" }})
            {
                int key = dict.Key;
                productCell = productRow.CreateCell(dict.Key);
                productCell.SetCellValue(dict.Value);
                productCell.CellStyle = styleTitle;
            }
            int[] width = { 40, 35, 35, 15, 15, 15, 15, 50 };
            for (int c = 0; c <= col; c++)
            {
                productSheet.SetColumnWidth(c, width[c] * 256);
            }

            //_logger.LogInformation($"{exeDesc} 確認點，填入資料");
            Dictionary<int, string> productScoreListDict;
            foreach (var product in data)
            {
                col = -1;
                productScoreListDict = new() {
                            { ++col, product.CreatedOn.ToString() ?? string.Empty},
                            { ++col, product.OrdeNo ?? string.Empty },
                            { ++col, product.Name ?? string.Empty },
                            { ++col, product.BarCode ?? string.Empty },
                            { ++col, $"{product.OptionName ?? string.Empty}{product.OptionValue ?? string.Empty}" },
                            { ++col, product.SnCode ?? string.Empty },
                            { ++col, product.Score.ToString() ?? string.Empty },
                            { ++col, product.ProductScoreReason ?? string.Empty },
                        };
                productRow = productSheet.CreateRow(productRowIndex++);
                foreach (KeyValuePair<int, string> dict in productScoreListDict)
                {
                    int key = dict.Key;
                    productCell = productRow.CreateCell(key);
                    productCell.SetCellValue(dict.Value);
                    productCell.CellStyle = (style);
                }
            }
            _logger.LogInformation($"{exeDesc} 確認點，填入完畢，回傳");
            return workbook;
        }

        public async Task<ProductScoreResponse> CalculateAll()
        {
            string execDesc = "手動計算商品評價";
            _logger.LogInformation($"{execDesc}開始");
            DateTime now = DateTime.Now;
            var threeMonthsAgo = DateTime.Now.AddMonths(-3);
            var sixMonthsAgo = DateTime.Now.AddMonths(-6);

            try
            {
                using var transactionOrder = _productRepository.BeginTransaction();
                try
                {
                    var pList = await _productRepository.Query().Where(x => x.IsVisibleIndividually).ToListAsync();

                    foreach(var p in pList)
                    {
                        await CalculateProductScore(p.Id);
                    }
                    transactionOrder.Commit();

                }
                catch (Exception e)
                {
                    transactionOrder.Rollback();
                    return new ProductScoreResponse
                    {
                        Code = -1,
                        Message = "系統錯誤-手動計算商品評價未完成"
                    };
                }
                return new ProductScoreResponse
                {
                    Code = 200,
                    Message = "手動計算商品評價完成"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError($"{execDesc} 發生錯誤", ex);
                return new OrderProductDetailQueryResponse
                {
                    Code = -1,
                    Message = "系統忙碌中，請稍後。"
                };
            }
        }
    }
}
