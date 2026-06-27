using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using NPOI.HPSF;
using NPOI.SS.Formula.PTG;
using Org.BouncyCastle.Crypto;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Core.Services.Util;
using SimplCommerce.Module.Orders.Models;
using static SimplCommerce.Module.Core.Services.SaleableService;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.Data;
using System.IO;
using System.Text.RegularExpressions;
using NPOI.SS.Util;

namespace SimplCommerce.Module.Core.Areas.Core.Controllers
{
    [Area("Core")]
    [Route("OrderStatistics")]
    public class OrderStatisticsController : Controller
    {
        private readonly ILogger _logger;
        private readonly IRepository<PlatformInfo> _platformInfo;
        private readonly IRepository<PlatformAllowedIP> _platformAllowedIP;
        private readonly IRepository<PlatformAuth> _platformAuth;
        private readonly IExternalApiService _iExternalApiService;
        private readonly IOrderStatisticsService _OrderStatisticsService;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<PosToken> _posTokenRepository;
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<OrderProductDetail> _orderProductDetailRepository;
       

        public OrderStatisticsController(ILoggerFactory loggerFactory
            , IRepository<PlatformInfo> platformInfo
            , IRepository<PlatformAllowedIP> platformAllowedIP
            , IRepository<PlatformAuth> platformAuth
            , IExternalApiService iExternalApiService
            , IOrderStatisticsService OrderStatisticsService
            , IRepository<User> userRepository
            , IRepository<PosToken> posTokenRepository
            , IRepository<Order> orderRepository
            , IRepository<OrderProductDetail> orderProductDetailRepository)
        {
            _platformInfo = platformInfo;
            _platformAllowedIP = platformAllowedIP;
            _platformAuth = platformAuth;
            _iExternalApiService = iExternalApiService;
            _logger = loggerFactory.CreateLogger<ExternalApiController>();
            _userRepository = userRepository;
            _posTokenRepository = posTokenRepository;
            _orderRepository = orderRepository;
            _orderProductDetailRepository = orderProductDetailRepository;
            _OrderStatisticsService = OrderStatisticsService;

        }


        /// <summary>
        /// 訂單統計
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("ec-OrderStatistics")]
        public async Task<IActionResult> OrderStatisticsQuery([FromBody] OrderStatisticsForm form)
        {
            string ResponseMsg = "";
            var res = new Dictionary<string, object>();
            try
            {
                List<OrderStatisticsResponse> result = new List<OrderStatisticsResponse>();

                    result = _OrderStatisticsService.QueryOrderStatisticsTable(form);

                //建立Excel
                HSSFWorkbook hssfworkbook = new HSSFWorkbook(); //建立活頁簿
                ISheet sheet = hssfworkbook.CreateSheet("sheet"); //建立sheet

                //設定樣式
                ICellStyle headerStyle = hssfworkbook.CreateCellStyle();
                IFont headerfont = hssfworkbook.CreateFont();
                headerStyle.Alignment = HorizontalAlignment.Center; //水平置中
                headerStyle.VerticalAlignment = VerticalAlignment.Center; //垂直置中
                headerfont.FontName = "微軟正黑體";
                headerfont.FontHeightInPoints = 20;
                headerfont.Boldweight = (short)FontBoldWeight.Bold;
                headerStyle.SetFont(headerfont);

                //新增標題列
                sheet.CreateRow(0); //需先用CreateRow建立,才可通过GetRow取得該欄位
                sheet.AddMergedRegion(new CellRangeAddress(0, 1, 0, 11)); //合併1~2列及A~C欄儲存格
                sheet.GetRow(0).CreateCell(0).SetCellValue("訂單統計");
                sheet.GetRow(0).GetCell(0).CellStyle = headerStyle; //套用樣式
                sheet.CreateRow(2).CreateCell(0).SetCellValue("查詢日期:" + Convert.ToString(DateTime.Now));
                sheet.GetRow(2).CreateCell(1).SetCellValue("訂單編號:" + Convert.ToString(form.OrderNo));
                sheet.GetRow(2).CreateCell(2).SetCellValue("商品貨號:" + Convert.ToString(form.BarCode));
                sheet.GetRow(2).CreateCell(3).SetCellValue("訂單日期起:" + Convert.ToString(form.CreatedOnStart) + "~迄:" + Convert.ToString(form.CreatedOnEnd));
                //sheet.GetRow(2).CreateCell(4).SetCellValue("訂單日期迄:" + Convert.ToString(form.CreatedOnEnd));
                sheet.GetRow(2).CreateCell(4).SetCellValue("訂單來源:" + Convert.ToString(form.OrderSource));
                sheet.GetRow(2).CreateCell(5).SetCellValue("門市編號:" + Convert.ToString(form.PosStoreNo));
                sheet.GetRow(2).CreateCell(6).SetCellValue("訂單交易類別:" + Convert.ToString(form.TransactionType));
                sheet.GetRow(2).CreateCell(7).SetCellValue("訂單類型:" + Convert.ToString(form.OrderType));
                sheet.GetRow(2).CreateCell(8).SetCellValue("訂單狀態:" + Convert.ToString(form.OrderStatus));
                sheet.GetRow(2).CreateCell(9).SetCellValue("付款方式:" + Convert.ToString(form.PaymentMethod));
                sheet.GetRow(2).CreateCell(10).SetCellValue("送貨方式:" + Convert.ToString(form.ShippingMethod));
                sheet.GetRow(2).CreateCell(11).SetCellValue("滿意度評分起:" + Convert.ToString(form.OrderScoreStart) + "~迄:" + Convert.ToString(form.OrderScoreEnd));
                // sheet.GetRow(2).CreateCell(13).SetCellValue("滿意度評分迄:" + Convert.ToString(form.OrderScoreEnd));
                sheet.CreateRow(3).CreateCell(0).SetCellValue("訂單編號");
                sheet.GetRow(3).CreateCell(1).SetCellValue("商品條碼");
                sheet.GetRow(3).CreateCell(2).SetCellValue("銷售訂單總數");
                sheet.GetRow(3).CreateCell(3).SetCellValue("不重複銷售訂單人次");
                sheet.GetRow(3).CreateCell(4).SetCellValue("退貨單總數");
                sheet.GetRow(3).CreateCell(5).SetCellValue("返修單總數");
                sheet.GetRow(3).CreateCell(6).SetCellValue("訂單商品總自費金額");
                sheet.GetRow(3).CreateCell(7).SetCellValue("訂單商品總使用[公費點數]");
                sheet.GetRow(3).CreateCell(8).SetCellValue("訂單商品總金額");
                sheet.GetRow(3).CreateCell(9).SetCellValue("運費");
                sheet.GetRow(3).CreateCell(10).SetCellValue("發票金額");
                sheet.GetRow(3).CreateCell(11).SetCellValue("商品銷售數量");
                sheet.GetRow(3).CreateCell(12).SetCellValue("商品退貨數量");
                sheet.GetRow(3).CreateCell(13).SetCellValue("商品返修數量");

                //填入資料
                if (result != null) { 
                    int rowIndex = 4;
                    for (int row = 0; row < result.Count(); row++)
                    {
                        sheet.CreateRow(rowIndex).CreateCell(0).SetCellValue(result[row].OrderId);
                        sheet.GetRow(rowIndex).CreateCell(1).SetCellValue(result[row].BarCode);
                        sheet.GetRow(rowIndex).CreateCell(2).SetCellValue(result[row].OrderNoCountTran1);
                        sheet.GetRow(rowIndex).CreateCell(3).SetCellValue(result[row].CustomerIdCount);
                        sheet.GetRow(rowIndex).CreateCell(4).SetCellValue(result[row].OrderNoCountTran2);
                        sheet.GetRow(rowIndex).CreateCell(5).SetCellValue(result[row].OrderNoCountTran3);
                        sheet.GetRow(rowIndex).CreateCell(6).SetCellValue(Convert.ToDouble(result[row].TotalPayment));
                        sheet.GetRow(rowIndex).CreateCell(7).SetCellValue(Convert.ToDouble(result[row].TotalMilitaryPoints));
                        sheet.GetRow(rowIndex).CreateCell(8).SetCellValue(Convert.ToDouble(result[row].TotalProductAmount));
                        sheet.GetRow(rowIndex).CreateCell(9).SetCellValue(Convert.ToDouble(result[row].ShippingFee));
                        sheet.GetRow(rowIndex).CreateCell(10).SetCellValue(Convert.ToDouble(result[row].InvoiceAmount));
                        sheet.GetRow(rowIndex).CreateCell(11).SetCellValue(result[row].TotalSaleQuantity);
                        sheet.GetRow(rowIndex).CreateCell(12).SetCellValue(result[row].ReturnTotalSaleQuantity);
                        sheet.GetRow(rowIndex).CreateCell(13).SetCellValue(result[row].ExchangeTotalSaleQuantity);
                        rowIndex++;
                    }                   
                }
                var excelDatas = new MemoryStream();
                hssfworkbook.Write(excelDatas);
                return File(excelDatas.ToArray(), "application/vnd.ms-excel", string.Format($"訂單統計"+ DateTime.Now.ToString("yyyyMMddHHmmss") +".xls"));
            
                //return Json(result);
            }
            catch (Exception ex)
            {
        /// 任官發放點數
                _logger.LogError(ex, "訂單統計發生錯誤");
                return BadRequest();
            }
        }

    }
}
