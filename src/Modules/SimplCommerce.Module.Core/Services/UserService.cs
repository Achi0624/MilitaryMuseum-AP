using System;
using System.Linq;
using Microsoft.Extensions.Logging;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Areas.Core.Controllers;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Member.Models;
using System.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Core.Extensions;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc;
using SimplCommerce.Module.Orders.Models;
using NPOI.SS.Formula.Functions;

namespace SimplCommerce.Module.Core.Services
{
    public class UserService : IUserService
    {        
        private readonly ILogger _logger;
        private readonly IRepository<UserProductAllowed> _userProductAllowedRepository;
        private readonly IRepository<ProductAllowedSaleType> _productAllowedSaleTypeRepository;
        private readonly IApiLogService _apiLogServiceRepository;
        private readonly IWorkContext _workContext;
        private readonly IRepository<OrderPurchaseQuantity> _orderPurchaseQuantityRepository;
        private readonly IRepository<MilitaryProduct> _militaryProductRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<OrderProductDetail> _orderProductDetailRepository;
        private readonly IRepository<UserRemark> _userRemarkRepository;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<MilitaryPoints_SpecialAdjustment> _militaryPointsSpecialAdjustmentRepository;


        public UserService(ILoggerFactory loggerFactory,
            IRepository<UserProductAllowed> userProductAllowedRepository,
            IRepository<ProductAllowedSaleType> productAllowedSaleTypeRepository,
            IApiLogService apiLogServiceRepository,
            IWorkContext workContext,
            IRepository<OrderPurchaseQuantity> orderPurchaseQuantityRepository,
            IRepository<MilitaryProduct> militaryProductRepository,
            IRepository<Product> productRepository,
            IRepository<Order> orderRepository,
            IRepository<OrderProductDetail> orderProductDetailRepository,
            IRepository<UserRemark> userRemarkRepository,
            IRepository<User> userRepository,
            IRepository<MilitaryPoints_SpecialAdjustment> militaryPointsSpecialAdjustmentRepository)
        {
            _logger = loggerFactory.CreateLogger<UserService>();
            _userProductAllowedRepository = userProductAllowedRepository;
            _productAllowedSaleTypeRepository = productAllowedSaleTypeRepository;
            _apiLogServiceRepository = apiLogServiceRepository;
            _workContext = workContext;
            _orderPurchaseQuantityRepository = orderPurchaseQuantityRepository;
            _militaryProductRepository = militaryProductRepository;
            _productRepository = productRepository;
            _orderRepository = orderRepository;
            _orderProductDetailRepository = orderProductDetailRepository;
            _userRemarkRepository = userRemarkRepository;
            _userRepository = userRepository;
            _militaryPointsSpecialAdjustmentRepository = militaryPointsSpecialAdjustmentRepository;
        }

        public async Task<bool> UpdateUserProductAllowed(UpateUserProductAllowed form)
        {
            string exeDesc = "更新會員允售類別";
            
            try
            {
                _logger.LogInformation($"{exeDesc}開始");
                DateTime now = DateTime.Now;
                List<int> afterupast = form.AllowedSaleTypes;
                var beforeData = new Dictionary<string, object>();
                var afterData = new Dictionary<string, object>();
                var operationData = new Dictionary<string, object>();
                var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
                string userIp = _workContext.GetUserIp(); //取得使用者的IP
                int memberType = form.Membertype;
                List<UserProductAllowed> insertList = new List<UserProductAllowed>();
                List<UserProductAllowed> deleteList = new List<UserProductAllowed>();
                List<int> productAllowedType = _productAllowedSaleTypeRepository.Query().Select(x => x.AllowedSaleType).ToList();
                if (!afterupast.All(x => productAllowedType.Contains(x))) { return false; }

                List<int> beforeupast = _userProductAllowedRepository.Query().Where(x => x.MemberType == form.Membertype).Select(x => x.AllowedSaleType).ToList();
                // DB有
                var deleteupast = beforeupast.Except(afterupast).ToList();
                // DB沒有
                var insetrupast = afterupast.Except(beforeupast).ToList();
                operationData.Add("MemberType", form.Membertype);
                beforeData.Add("UserProductAllowedType", beforeupast);
                afterData.Add("UserProductAllowedType", afterupast);

                if(insetrupast.Count > 0)
                {
                    foreach(int a  in insetrupast)
                    {
                        UserProductAllowed upa = new UserProductAllowed
                        {
                            MemberType = memberType,
                            AllowedSaleType = a,
                            CreatedById = currentUser.Id,
                            CreatedOn = now,
                            LatestUpdatedById = currentUser.Id,
                            LatestUpdatedOn = now
                        };
                        insertList.Add(upa);
                    }
                    _userProductAllowedRepository.AddRange(insertList);
                }

                if (deleteupast.Count > 0)
                {
                    deleteList = _userProductAllowedRepository.Query().Where(x => x.MemberType == memberType && deleteupast.Contains(x.AllowedSaleType)).ToList();
                    _userProductAllowedRepository.RemoveRange(deleteList);
                }
                
                SystemOperationLog sol = new SystemOperationLog
                {
                    SystemType = 2,
                    UserId = currentUser.Id,
                    OperationType = OperationType.MODIFY,
                    FunctionId = FunctionConstants.USER_LIST,
                    OperationTable = DataBaseConstants.CORE_USERPRODUCTALLOWED,
                    OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    OperationDataCount = 1,
                    OperationBeforeContent = JsonConvert.SerializeObject(beforeData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    OperationAfterContent = JsonConvert.SerializeObject(afterData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    UserIp = userIp,
                    OperationTime = now
                };

                _apiLogServiceRepository.AddOperationLog(sol);
                _userProductAllowedRepository.SaveChanges();
                return true; ;
            } 
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{exeDesc} 發生錯誤");
                return false;
            }
        }

        public async Task<Dictionary<string, object>> UserPurchaseQuantityDetail(QueryUserPurchaseQuantityList form)
        {
            string execDesc = "查限購紀錄";
            _logger.LogInformation($"{execDesc}[SERVICE],參數: {JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            string message = "";
            bool success = false;
            Dictionary<string, object> res = new Dictionary<string, object>();
            int pageSize = 10;

            #region 查會員限購紀錄
            var purchaseQuantiyList = await _orderPurchaseQuantityRepository.Query().Where(x => x.UserId == form.UserId).Select(x => new
            {
                x.PurchaseYear,
                x.ProductId,
                x.Quantity
            }).ToListAsync();
            #endregion

            // 商品ID
            var productIdList = purchaseQuantiyList.Select(x => x.ProductId).ToList();

            #region 商品列表
            var productList = await _productRepository.Query().Where(x => productIdList.Contains(x.Id)).Select(x => new
            {
                x.Id,
                x.BarCode,
                x.Name,
                x.SN
            }).ToListAsync();
            #endregion
            
            // 商品SN
            var SNList = productList.Where(x => x.SN != null).Select(x => x.SN).ToList();

            #region SN限購數量
            var militaryProduct = await _militaryProductRepository.Query().Where(x => SNList.Contains(x.SN)).Select(x => new
            {
                x.SN,
                x.Name,
                x.MilitaryPointsYealyQuantity
            }).ToListAsync();
            #endregion

            // 限購&商品&SN left join
            var query = from p in productList
                        join pq in purchaseQuantiyList on p.Id equals pq.ProductId into pqJoinList
                        from pqJoin in pqJoinList.DefaultIfEmpty()
                        join mppq in militaryProduct on p.SN equals mppq.SN
                        select new
                        {
                            pqJoin.PurchaseYear,
                            p.BarCode,
                            pqJoin.ProductId,
                            p.Name,
                            pqJoin.Quantity,
                            SN = mppq.SN ?? "",
                            SNName = mppq.Name ?? "",
                            MilitaryPointsYealyQuantity = mppq.MilitaryPointsYealyQuantity ?? 0
                        };

            // group by 購買年份& SN
            var groupedQuery = from q in query
                               group q by new { q.PurchaseYear, q.SN } into g
                               select new
                               {
                                   g.Key.PurchaseYear,
                                   g.Key.SN,
                                   TotalQuantity = g.Sum(x => x.Quantity),
                                   Details = g.FirstOrDefault()
                               };

            var result = groupedQuery.Where(x => x.TotalQuantity > 0).OrderByDescending(x => x.PurchaseYear).ThenBy(x => x.Details.SN);
            int totalRecords = result.Count();
            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            var data = result.Skip((form.Page - 1) * pageSize).Take(pageSize).ToList();

            if (totalRecords > 0)
            {
                message = $"查詢限購紀錄成功";
                success = true;
                res.Add("data", data);
                res.Add("totalPages", totalPages);
                res.Add("totalRecords", totalRecords);
                res.Add("currentPage", form.Page);
                res.Add("message", message);
                res.Add("success", success);
            }
            else
            {
                message = "查無限購紀錄";
                success = true;
                res.Add("message", message);
                res.Add("success", success);
                _logger.LogWarning($"查無{execDesc}");
            }

            _logger.LogInformation($"{execDesc}[SERVICE]-END");
            return res;
        }

        public async Task<Dictionary<string, object>> GetOrderListBySN(GetUserOrderBySN form)
        {
            string execDesc = "SN查會員購買訂單";
            _logger.LogInformation($"{execDesc}[SERVICE],參數: {JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            string message = "";
            bool success = false;
            Dictionary<string, object> res = new Dictionary<string, object>();
            var productList = await _productRepository.Query().Where(x => x.SN == form.SN).ToListAsync();
            var productIdList = productList.Select(x => x.Id).ToList();
            // 不可計算為限購的銷售訂單狀態
            int[] excludeOrderStatus = new int[] { (int)OrderStatusSale.Canceled, (int)OrderStatusSale.NoPickUpCanceled, (int)OrderStatusSale.PendingPayment, (int)OrderStatusSale.PaymentFailed };
            var orderList = await _orderRepository.Query().Where(x => x.Customer.Id == form.UserId && x.TransactionType == (int)OrderTransactionType.Sale 
                                                                                                               && x.CreatedOn.Year == form.Year && !excludeOrderStatus.Contains(x.OrderStatus)).ToListAsync();
            if(orderList.Count > 0)
            {
                var orderIdList = orderList.Select(x => x.Id).ToList();
                var opdList = await _orderProductDetailRepository.Query().Where(x => orderIdList.Contains(x.OrderId) && productIdList.Contains(x.ProductId) && x.DetailTotalMilitaryPoints != 0).ToListAsync();
                if (opdList.Count > 0) 
                {
                    var SNorderIdList = opdList.Select(x => x.OrderId).Distinct().ToList();
                    var qty = opdList.GroupBy(x => x.OrderId).Select(g => new
                    {
                        OrderId =g.Key,
                        quantity = g.Sum(x => x.SaleQuantity)
                    }).ToList();
                    var SNorderNoList = orderList.Where(x => SNorderIdList.Contains(x.Id)).Select(x => new
                    {
                        OrderNo =x.OrderNo,
                        Quantity = qty.Where(q => q.OrderId == x.Id).Select(q=> q.quantity).FirstOrDefault()
                    }).ToList();

                    success = true;
                    message = "查詢成功";
                    res.Add("data", SNorderNoList);
                }
                else
                {
                    success = true;
                    message = "查無資料";
                }
            }
            else
            {
                success = true;
                message = "查無資料";
            }
            res.Add("success", success);
            res.Add("message", message);
            
            return res;
        }

        public async Task<Dictionary<string, object>> RemarkQuery(QueryRemarkRequest form)
        {
            string execDesc = "使用者備註查詢";
            _logger.LogInformation($"{execDesc}[SERVICE],參數: {JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            string message = "";
            bool success = false;
            int pageSize = form.ItemsPerPage;
            Dictionary<string, object> res = new Dictionary<string, object>();

            var resultList = _userRemarkRepository
                .Query()
                .Include(x => x.CreatedBy)
                .Where(x => x.UserId == form.UserId)
                .OrderByDescending(x => x.CreatedOn);

            var totalRecords = resultList.Count();
            var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);// 計算總頁數

            var userRemarkList = resultList
                .Skip((form.Page - 1) * pageSize).Take(pageSize)
                .Select(x => new
                {
                    x.Id,
                    x.UserId,
                    x.Content,
                    x.Type,
                    x.CreatedOn,
                    CreatedName = (x.CreatedBy.FullName).Equals("Guest") ? x.CreatedBy.Nickname : x.CreatedBy.FullName
                })
                .ToList();

            success = true;
            message = "查詢成功";
            res.Add("data", userRemarkList);
            res.Add("totalPages", totalPages);
            res.Add("totalRecords", totalRecords);
            res.Add("currentPage", form.Page);
            res.Add("success", success);
            res.Add("message", message);

            return res;
        }

        public async Task<Dictionary<string, object>> RemarkConvert()
        {
            string execDesc = "使用者備註轉換";
            _logger.LogInformation($"{execDesc}開始");
            string message = "";
            bool success = false;
            Dictionary<string, object> res = new Dictionary<string, object>();

            using var transactionOrder = _userRemarkRepository.BeginTransaction();
            try
            {
                List<UserRemark> userRemarks = new List<UserRemark>();
                var uList = await _userRepository.Query().Where(x => x.DeviceToken != null).ToListAsync();

                if (uList.Count > 0)
                {
                    foreach (var u in uList)
                    {
                        UserRemark userRemark = new UserRemark()
                        {
                            UserId = u.Id,
                            Content = u.DeviceToken,
                            Type = "備註",
                            CreatedOn = DateTime.Now,
                        };

                        userRemarks.Add(userRemark);
                    }
                    _userRemarkRepository.AddRange(userRemarks);
                    await _userRemarkRepository.SaveChangesAsync();
                }

                transactionOrder.Commit();
                success = true;
                res.Add("success", success);
                res.Add("message", message);

                return res;
            }
            catch (Exception ex)
            {
                transactionOrder.Rollback();
                _logger.LogError(ex, $"{execDesc} 發生錯誤");
                message = ex.Message;
                res.Add("success", success);
                res.Add("message", message);
                return res;
            }
            
        }

        public async Task<Dictionary<string, object>> SpecialAdjustmentQuery(QuerySpecialAdjustmentRequest form)
        {
            string execDesc = "使用者專案點數異動查詢";
            _logger.LogInformation($"{execDesc}[SERVICE],參數: {JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            string message = "";
            bool success = false;
            int pageSize = form.ItemsPerPage;
            Dictionary<string, object> res = new Dictionary<string, object>();

            var resultList = _militaryPointsSpecialAdjustmentRepository
                .Query()
                .Include(x => x.CreatedBy)
                .Where(x => x.UserId == form.UserId)
                .OrderByDescending(x => x.CreatedOn);

            var totalRecords = resultList.Count();
            var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);// 計算總頁數

            var executeStatusDict = new Dictionary<int, string>
            {
                [SpecialAdjExecuteStatus.NOTEXECUTED] = SpecialAdjExecuteStatus.NOTEXECUTED_DESC,
                [SpecialAdjExecuteStatus.EXECUTED]= SpecialAdjExecuteStatus.EXECUTED_DESC,
                [SpecialAdjExecuteStatus.FINISH] = SpecialAdjExecuteStatus.FINISH_DESC
            };
            var specialAdjList = resultList
                .Skip((form.Page - 1) * pageSize).Take(pageSize)
                .Select(x => new
                {
                    x.Id,
                    x.UserId,
                    x.PointsYear,
                    Type = x.IsAdd ? "專案還點" : "專案扣點",
                    AdjustmentPoints = x.AdjustmentPoints,
                    x.UsedPoints,
                    x.RemainPoints,
                    ExecuteStatus = executeStatusDict.GetValueOrDefault(x.ExecuteStatus,x.ExecuteStatus.ToString()),
                    x.CreatedOn,
                    CreatedName = x.CreatedBy.FullName
                })
                .ToList();

            success = true;
            message = "查詢成功";
            res.Add("data", specialAdjList);
            res.Add("totalPages", totalPages);
            res.Add("totalRecords", totalRecords);
            res.Add("currentPage", form.Page);
            res.Add("success", success);
            res.Add("message", message);

            return res;
        }
    }
}
