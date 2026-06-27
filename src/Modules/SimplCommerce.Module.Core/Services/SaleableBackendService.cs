using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Areas.Core.Controllers;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Models;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.Data;
using SimplCommerce.Module.Catalog.Models;

namespace SimplCommerce.Module.Core.Services
{
    public class SaleableBackendService : ISaleableBackendService
    {
        private readonly ILogger _logger;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<ECSaleableQuantity> _eCSaleableQuantityRepository;
        private readonly IRepository<EcSaleableQuantityDailyClose> _ecSaleableQuantityDailyCloseRepository;
        private readonly IRepository<EcSaleableQuantityMovment> _ecSaleableQuantityMovmentRepository;
        private readonly IRepository<EcSaleableQuantityMovmentDetail> _ecSaleableQuantityMovmentDetailRepository;
        private readonly IRepository<PCSaleableQuantity> _pCSaleableQuantityRepository;
        private readonly IRepository<PhysicalChannel.Models.PhysicalChannel> _physicalChannelRepository;


        public SaleableBackendService(
            ILoggerFactory loggerFactory,
            IRepository<User> userRepository,
            IRepository<Product> productRepository,
            IRepository<ECSaleableQuantity> eCSaleableQuantityRepository,
            IRepository<EcSaleableQuantityDailyClose> ecSaleableQuantityDailyCloseRepository,
            IRepository<EcSaleableQuantityMovment> ecSaleableQuantityMovmentRepository,
            IRepository<EcSaleableQuantityMovmentDetail> ecSaleableQuantityMovmentDetailRepository,
            IRepository<PCSaleableQuantity> pCSaleableQuantityRepository,
            IRepository<PhysicalChannel.Models.PhysicalChannel> physicalChannelRepository
        )
        {
            _logger = loggerFactory.CreateLogger<ExternalApiController>();
            _userRepository = userRepository;
            _productRepository = productRepository;
            _eCSaleableQuantityRepository = eCSaleableQuantityRepository;
            _ecSaleableQuantityDailyCloseRepository = ecSaleableQuantityDailyCloseRepository;
            _ecSaleableQuantityMovmentRepository = ecSaleableQuantityMovmentRepository;
            _ecSaleableQuantityMovmentDetailRepository = ecSaleableQuantityMovmentDetailRepository;
            _pCSaleableQuantityRepository = pCSaleableQuantityRepository;
            _physicalChannelRepository = physicalChannelRepository;
        }

        public List<ECSaleableQuantityView> QueryECSaleableQuantityList(QueryECSaleableQuantityForm form)
        {
            List<long> pidList = new List<long>();
            if (!string.IsNullOrEmpty(form.ProductName))
            {
                pidList = _productRepository.Query()
                    .Where(x => (string.IsNullOrEmpty(form.ProductName) || (x.Name.Contains(form.ProductName)) || (x.MetaTitle.Contains(form.ProductName)))
                    ).Select(x => x.Id).ToList();
            }

            int pagesize = 10;
            int page = form.CurrentPage < 1 ? 1 : form.CurrentPage;
            List<ECSaleableQuantity> list = _eCSaleableQuantityRepository.Query()
                .Where(x => (string.IsNullOrEmpty(form.Barcode) || x.BarCode.Contains(form.Barcode))
                && (string.IsNullOrEmpty(form.ProductName) || pidList.Contains(x.ProductId))
                ).Skip((page - 1) * pagesize).Take(pagesize).ToList();

            List<ECSaleableQuantityView> resultList = new List<ECSaleableQuantityView>();
            foreach (var item in list)
            {
                Product p = _productRepository.Query().Where(x => x.Id == item.ProductId).FirstOrDefault();
                if (p != null)
                {
                    ECSaleableQuantityView view = new ECSaleableQuantityView();
                    view.ProductName = p.Name;
                    view.BarCode = item.BarCode;
                    view.SaleableQuantity = item.SaleableQuantity;
                    view.LatestUpdatedOn = item.LatestUpdatedOn;

                    resultList.Add(view);
                }
            }

            return resultList;
        }
        public int QueryECSaleabletotalRecords(QueryECSaleableQuantityForm form)
        {
            List<long> pidList = new List<long>();
            if (!string.IsNullOrEmpty(form.ProductName))
            {
                pidList = _productRepository.Query()
                    .Where(x => (string.IsNullOrEmpty(form.ProductName) || (x.Name.Contains(form.ProductName)) || (x.MetaTitle.Contains(form.ProductName)))
                    ).Select(x => x.Id).ToList();
            }


            List<ECSaleableQuantity> list = _eCSaleableQuantityRepository.Query()
                .Where(x => (string.IsNullOrEmpty(form.Barcode) || x.BarCode.Contains(form.Barcode))
                && (string.IsNullOrEmpty(form.ProductName) || pidList.Contains(x.ProductId))
                ).ToList();



            return list.Count;
        }

        public List<ECSaleableQuantityDailyCloseView> QueryECSaleableQuantityDailyCloseList(QueryECSaleableQuantityDailyCloseForm form)
        {
            List<long> pidList = new List<long>();
            if (!string.IsNullOrEmpty(form.ProductName))
            {
                pidList = _productRepository.Query()
                    .Where(x => (string.IsNullOrEmpty(form.ProductName) || (x.Name.Contains(form.ProductName)) || (x.MetaTitle.Contains(form.ProductName)))
                    ).Select(x => x.Id).ToList();
            }

            int pagesize = 10;
            int page = form.CurrentPage < 1 ? 1 : form.CurrentPage;
            List<EcSaleableQuantityDailyClose> list = _ecSaleableQuantityDailyCloseRepository.Query()
                .Where(x => (string.IsNullOrEmpty(form.Barcode) || x.BarCode.Contains(form.Barcode))
                && (string.IsNullOrEmpty(form.ProductName) || pidList.Contains(x.ProductId))
                && (String.IsNullOrEmpty(form.StartTime.ToString()) || x.Dailyclosedate > form.StartTime)
                && (String.IsNullOrEmpty(form.EndTime.ToString()) || x.Dailyclosedate <= form.EndTime.Value.AddDays(1))
                ).Skip((page - 1) * pagesize).Take(pagesize).ToList();

            List<ECSaleableQuantityDailyCloseView> resultList = new List<ECSaleableQuantityDailyCloseView>();
            foreach (var item in list)
            {
                Product p = _productRepository.Query().Where(x => x.Id == item.ProductId).FirstOrDefault();
                ECSaleableQuantityDailyCloseView view = new ECSaleableQuantityDailyCloseView();
                view.ProductName = p.Name;
                view.BarCode = item.BarCode;
                view.SaleableQuantity = item.SaleableQuantity;
                view.DailyCloseDate = item.Dailyclosedate;
                view.LatestUpdatedOn = item.LatestUpdatedOn;

                resultList.Add(view);
            }

            return resultList;
        }
        public int QueryECSaleableQuantityDailyCloseTotalRecords(QueryECSaleableQuantityDailyCloseForm form)
        {
            List<long> pidList = new List<long>();
            if (!string.IsNullOrEmpty(form.ProductName))
            {
                pidList = _productRepository.Query()
                    .Where(x => (string.IsNullOrEmpty(form.ProductName) || (x.Name.Contains(form.ProductName)) || (x.MetaTitle.Contains(form.ProductName)))
                    ).Select(x => x.Id).ToList();
            }


            List<EcSaleableQuantityDailyClose> list = _ecSaleableQuantityDailyCloseRepository.Query()
                .Where(x => (string.IsNullOrEmpty(form.Barcode) || x.BarCode.Contains(form.Barcode))
                && (string.IsNullOrEmpty(form.ProductName) || pidList.Contains(x.ProductId))
                && (String.IsNullOrEmpty(form.StartTime.ToString()) || x.Dailyclosedate > form.StartTime)
                && (String.IsNullOrEmpty(form.EndTime.ToString()) || x.Dailyclosedate <= form.EndTime.Value.AddDays(1))
                ).ToList();
            return list.Count;
        }

        public Dictionary<string, object> QueryECSaleableQuantityMovmentList(QueryECSaleableQuantityMovmentForm form)
        {
            string exeDesc = "EC庫存異動紀錄查詢";
            _logger.LogInformation($"{exeDesc} 開始");
            int pageSize = 10;

            //商品名稱查詢
            _logger.LogInformation($"{exeDesc} 確認點，商品名稱查詢");
            var products = _productRepository.Query()
                .Select(x => new
                {
                    x.Id,
                    x.MetaTitle,
                    x.Name,
                    x.BarCode
                }).ToList();

            //庫存異動紀錄查詢
            _logger.LogInformation($"{exeDesc} 確認點，異動記錄查詢");
            var movmentList = _ecSaleableQuantityMovmentRepository.Query().ToList();

            //庫存異動紀錄明細查詢
            _logger.LogInformation($"{exeDesc} 確認點，異動記錄明細查詢");
            var movmentDetailList = _ecSaleableQuantityMovmentDetailRepository.Query().ToList();

            var query = from md in movmentDetailList
                        join m in movmentList on md.MovmentId equals m.Id into movmentJoin
                        from movment in movmentJoin.DefaultIfEmpty()
                        join p in products on md.ProductId equals p.Id into productJoin
                        from product in productJoin.DefaultIfEmpty()
                        select new ECSaleableQuantityMovmentView
                        {
                            ProductName = product.Name,
                            BarCode = md.BarCode,
                            MovmentQuantity = md.MovmentQuantity,
                            QuantityAdjustment = md.QuantityAdjustment,
                            MovmentSource = movment.MovmentSource,
                            MovmentNo = movment.MovmentNo,
                            MovmentReason = movment.MovmentReason,
                            ApiId = movment.ApiId,
                            MovmentTime = movment.MovmentTime,
                            OriginalQuantity = md.OriginalQuantity,
                            ResultQuantity = md.ResultQuantity,
                            OrderNo = movment.OrderNo,
                            MetaTitle = product.MetaTitle
                        };

            var result = query.Where(x =>
                        (string.IsNullOrEmpty(form.ProductName) || (x.ProductName.Contains(form.ProductName)) || (x.MetaTitle != null && x.MetaTitle.Contains(form.ProductName)))
                        && (string.IsNullOrEmpty(form.Barcode) || x.BarCode.Contains(form.Barcode))
                        && (string.IsNullOrEmpty(form.OrderNo) || x.OrderNo.Contains(form.OrderNo))
                        && (string.IsNullOrEmpty(form.MovmentNo) || x.MovmentNo.Contains(form.MovmentNo))
                        && (form.StartTime == null || x.MovmentTime > form.StartTime)
                        && (form.EndTime == null || x.MovmentTime <= form.EndTime.Value.AddDays(1))
                        && (form.QuantityAdjustment == null || x.QuantityAdjustment == form.QuantityAdjustment)
                        )
                .OrderByDescending(x => x.MovmentTime)
                .ToList();

            int totalRecords = result.Count();
            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            var data = result.Skip((form.Page - 1) * pageSize).Take(pageSize).ToList();

            var res = new Dictionary<string, object>
            {
                { "Data", data },
                { "TotalPages", totalPages },
                { "TotalRecords", totalRecords},
                { "Page", form.Page},
                { "Index", Enumerable.Range((form.Page - 1) * pageSize + 1, data.Count).ToList()}
            };

            return res;
        }

        public int QueryECSaleableQuantityMovmentTotalRecords(QueryECSaleableQuantityMovmentForm form)
        {
            List<long> pidList = new List<long>();
            if (!string.IsNullOrEmpty(form.ProductName))
            {
                pidList = _productRepository.Query()
                    .Where(x => (string.IsNullOrEmpty(form.ProductName) || (x.Name.Contains(form.ProductName)) || (x.MetaTitle.Contains(form.ProductName)))
                    ).Select(x => x.Id).ToList();
            }

            List<long> midList = new List<long>();
            midList = _ecSaleableQuantityMovmentRepository.Query()
                .Where(x => (string.IsNullOrEmpty(form.MovmentNo) || (x.MovmentNo.Contains(form.MovmentNo)))
                && (string.IsNullOrEmpty(form.OrderNo) || x.OrderNo.Equals(form.OrderNo))
                && (form.StartTime == null || x.MovmentTime > form.StartTime)
                && (form.EndTime == null || x.MovmentTime <= form.EndTime.Value.AddDays(1))
                ).Select(x => x.Id).ToList();

            List<EcSaleableQuantityMovmentDetail> list = _ecSaleableQuantityMovmentDetailRepository.Query()
                .Where(x => (string.IsNullOrEmpty(form.Barcode) || x.BarCode.Contains(form.Barcode))
                && (string.IsNullOrEmpty(form.ProductName) || pidList.Contains(x.ProductId))
                && (midList.Count == 0 || midList.Contains(x.MovmentId))
                && (form.QuantityAdjustment == null || x.QuantityAdjustment == form.QuantityAdjustment)
                ).ToList();
            return list.Count;
        }

        public List<PCSaleableQuantityView> QueryPCSaleableQuantityList(QueryPCSaleableQuantityForm form)
        {
            List<long> pidList = new List<long>();
            if (!string.IsNullOrEmpty(form.ProductName))
            {
                pidList = _productRepository.Query()
                    .Where(x => (string.IsNullOrEmpty(form.ProductName) || (x.Name.Contains(form.ProductName)) || (x.MetaTitle.Contains(form.ProductName)))
                    ).Select(x => x.Id).ToList();
            }

            int pagesize = 10;
            int page = form.CurrentPage < 1 ? 1 : form.CurrentPage;
            List<PCSaleableQuantity> list = _pCSaleableQuantityRepository.Query()
                .Where(x => (string.IsNullOrEmpty(form.Barcode) || x.BarCode.Contains(form.Barcode))
                && (string.IsNullOrEmpty(form.ProductName) || pidList.Contains(x.ProductId))
                && (string.IsNullOrEmpty(form.StoreNo) || x.StoreNo.Equals(form.StoreNo))
                ).Skip((page - 1) * pagesize).Take(pagesize).ToList();

            List<PCSaleableQuantityView> resultList = new List<PCSaleableQuantityView>();
            foreach (var item in list)
            {
                Product p = _productRepository.Query().Where(x => x.Id == item.ProductId).FirstOrDefault();
                var pc = _physicalChannelRepository.Query().Where(x => x.Id == item.PC_Id).FirstOrDefault();
                PCSaleableQuantityView view = new PCSaleableQuantityView();
                view.ProductName = p.Name;
                view.BarCode = item.BarCode;
                view.SaleableQuantity = item.SaleableQuantity;
                view.LatestUpdatedOn = item.LatestUpdatedOn;
                view.PCName = pc.PC_Name;
                view.StoreNo = item.StoreNo;

                resultList.Add(view);
            }

            return resultList;
        }
        public int QueryPCSaleableQuantityTotalRecords(QueryPCSaleableQuantityForm form)
        {
            List<long> pidList = new List<long>();
            if (!string.IsNullOrEmpty(form.ProductName))
            {
                pidList = _productRepository.Query()
                    .Where(x => (string.IsNullOrEmpty(form.ProductName) || (x.Name.Contains(form.ProductName)) || (x.MetaTitle.Contains(form.ProductName)))
                    ).Select(x => x.Id).ToList();
            }

            List<PCSaleableQuantity> list = _pCSaleableQuantityRepository.Query()
                .Where(x => (string.IsNullOrEmpty(form.Barcode) || x.BarCode.Contains(form.Barcode))
                && (string.IsNullOrEmpty(form.ProductName) || pidList.Contains(x.ProductId))
                && (string.IsNullOrEmpty(form.StoreNo) || x.StoreNo.Equals(form.StoreNo))
                ).ToList();

            return list.Count;
        }

        public List<ECSaleableQuantityView> ECSaleableQuantityListForExport(QueryECSaleableQuantityForm form)
        {
            List<long> pidList = new List<long>();
            if (!string.IsNullOrEmpty(form.ProductName))
            {
                pidList = _productRepository.Query()
                    .Where(x => (string.IsNullOrEmpty(form.ProductName) || (x.Name.Contains(form.ProductName)) || (x.MetaTitle.Contains(form.ProductName)))
                    ).Select(x => x.Id).ToList();
            }

            List<ECSaleableQuantity> list = _eCSaleableQuantityRepository.Query()
                .Where(x => (string.IsNullOrEmpty(form.Barcode) || x.BarCode.Contains(form.Barcode))
                && (string.IsNullOrEmpty(form.ProductName) || pidList.Contains(x.ProductId))
                ).ToList();

            List<ECSaleableQuantityView> resultList = new List<ECSaleableQuantityView>();
            foreach (var item in list)
            {
                Product p = _productRepository.Query().Where(x => x.Id == item.ProductId).FirstOrDefault();
                if (p != null)
                {
                    ECSaleableQuantityView view = new ECSaleableQuantityView();
                    view.ProductName = p.Name;
                    view.BarCode = item.BarCode;
                    view.SaleableQuantity = item.SaleableQuantity;
                    view.LatestUpdatedOn = item.LatestUpdatedOn;

                    resultList.Add(view);
                }
            }
            return resultList;
        }

        public IWorkbook BgExportECSaleableQuantity(List<ECSaleableQuantityView> ecSaleableQuantity)
        {
            //建立Excel
            IWorkbook workbook = new XSSFWorkbook();
            ISheet popSheet = workbook.CreateSheet("EC庫存資料匯出");

            IDataFormat dataFormat = workbook.CreateDataFormat();
            short numFormat = dataFormat.GetFormat("#,##0");
            short DateFormat = dataFormat.GetFormat("yyyy/MM/dd");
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
            // StyleCenterNum
            ICellStyle StyleCenterNum = workbook.CreateCellStyle();
            StyleCenterNum.CloneStyleFrom(style);
            StyleCenterNum.VerticalAlignment = VerticalAlignment.Center;
            StyleCenterNum.DataFormat = numFormat;
            // StyleCenterDate
            ICellStyle StyleCenterDate = workbook.CreateCellStyle();
            StyleCenterDate.CloneStyleFrom(style);
            StyleCenterDate.Alignment = HorizontalAlignment.Center;
            StyleCenterDate.DataFormat = DateFormat;

            IRow popRow;
            NPOI.SS.UserModel.ICell popCell;
            int ecsqRowIndex = default;
            popRow = popSheet.CreateRow(ecsqRowIndex++);
            var col = -1;
            foreach (KeyValuePair<int, string> dict in new Dictionary<int, string> { { ++col, "項次" }, { ++col, "商品條碼" }, { ++col, "商品名稱" }, { ++col, "庫存量 " }, { ++col, "最後修改時間" } })
            {
                int key = dict.Key;
                popCell = popRow.CreateCell(dict.Key);
                popCell.SetCellValue(dict.Value);
                popCell.CellStyle = styleTitle;
            }
            int[] width = { 10, 15, 50, 20, 20, 25 };
            for (int c = 0; c <= col; c++)
            {
                popSheet.SetColumnWidth(c, width[c] * 256);
            }

            Dictionary<int, object> ecQuantityListDict;
            foreach (var ecsq in ecSaleableQuantity)
            {
                ecQuantityListDict = new() {
                            { 0, ecsqRowIndex.ToString() ?? string.Empty},
                            { 1, ecsq.BarCode?? string.Empty },
                            { 2, ecsq.ProductName.ToString() ?? string.Empty},
                            { 3, ecsq.SaleableQuantity},
                            { 4, ecsq.LatestUpdatedOn},
                        };
                popRow = popSheet.CreateRow(ecsqRowIndex++);
                foreach (KeyValuePair<int, object> dict in ecQuantityListDict)
                {
                    int key = dict.Key;
                    popCell = popRow.CreateCell(key);
                    if (key == 3)
                    {
                        popCell.SetCellValue((int)dict.Value);
                        popCell.CellStyle = (StyleCenterNum);
                    }
                    else if (key == 4)
                    {
                        popCell.SetCellValue((DateTime)dict.Value);
                        popCell.CellStyle = (StyleCenterDate);
                    }
                    else
                    {
                        popCell.SetCellValue(dict.Value.ToString());
                        popCell.CellStyle = (style);
                    }
                }
            }
            return workbook;
        }

        /// <summary>
        /// EC庫存異動查詢(匯出用)
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public List<ECSaleableQuantityMovmentView> QueryECSaleableQuantityMovmentListForExport(QueryECSaleableQuantityMovmentForm form)
        {
            string exeDesc = "EC庫存異動查詢(匯出用)";
            _logger.LogInformation($"{exeDesc} 開始");

            //商品名稱查詢
            //_logger.LogInformation($"{exeDesc} 確認點，商品名稱查詢");
            var products = _productRepository.Query()
                .Select(x => new
                {
                    x.Id,
                    x.MetaTitle,
                    x.Name,
                    x.BarCode
                }).ToList();

            //庫存異動紀錄查詢
            //_logger.LogInformation($"{exeDesc} 確認點，異動記錄查詢");
            var movmentList = _ecSaleableQuantityMovmentRepository.Query().ToList();

            //庫存異動紀錄明細查詢
            //_logger.LogInformation($"{exeDesc} 確認點，異動記錄明細查詢");
            var movmentDetailList = _ecSaleableQuantityMovmentDetailRepository.Query().ToList();

            var query = from md in movmentDetailList
                        join m in movmentList on md.MovmentId equals m.Id into movmentJoin
                        from movment in movmentJoin.DefaultIfEmpty()
                        join p in products on md.ProductId equals p.Id into productJoin
                        from product in productJoin.DefaultIfEmpty()
                        select new ECSaleableQuantityMovmentView
                        {
                            ProductName = product.Name,
                            BarCode = md.BarCode,
                            MovmentQuantity = md.MovmentQuantity,
                            QuantityAdjustment = md.QuantityAdjustment,
                            MovmentSource = movment.MovmentSource,
                            MovmentNo = movment.MovmentNo,
                            MovmentReason = movment.MovmentReason,
                            ApiId = movment.ApiId,
                            MovmentTime = movment.MovmentTime,
                            OriginalQuantity = md.OriginalQuantity,
                            ResultQuantity = md.ResultQuantity,
                            OrderNo = movment.OrderNo,
                            MetaTitle = product.MetaTitle
                        };

            var result = query.Where(x =>
                        (string.IsNullOrEmpty(form.ProductName) || (x.ProductName.Contains(form.ProductName)) || (x.MetaTitle != null && x.MetaTitle.Contains(form.ProductName)))
                        && (string.IsNullOrEmpty(form.Barcode) || x.BarCode.Contains(form.Barcode))
                        && (string.IsNullOrEmpty(form.OrderNo) || x.OrderNo.Contains(form.OrderNo))
                        && (string.IsNullOrEmpty(form.MovmentNo) || x.MovmentNo.Contains(form.MovmentNo))
                        && (form.StartTime == null || x.MovmentTime > form.StartTime)
                        && (form.EndTime == null || x.MovmentTime <= form.EndTime.Value.AddDays(1))
                        && (form.QuantityAdjustment == null || x.QuantityAdjustment == form.QuantityAdjustment)
                        )
                .OrderByDescending(x => x.MovmentTime)
                .ToList();

            _logger.LogInformation($"{exeDesc} 結束");
            return result;
        }

        public IWorkbook BgExportECSaleableQuantityMovments(List<ECSaleableQuantityMovmentView> movments)
        {
            string exeDesc = "EC庫存異動紀錄匯出Excel";
            _logger.LogInformation($"{exeDesc} 開始");

            #region excel 宣告設定
            //建立Excel
            IWorkbook workbook = new XSSFWorkbook();
            ISheet movmentSheet = workbook.CreateSheet("EC庫存異動紀錄匯出");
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

            IRow movmentRow;
            ICell movmentCell;
            int movmentRowIndex = default;
            movmentRow = movmentSheet.CreateRow(movmentRowIndex++);
            #endregion

            //_logger.LogInformation($"{exeDesc} 確認點，填入標頭以及設定欄位寬度");
            foreach (KeyValuePair<int, string> dict in new Dictionary<int, string> { { 0, "項次" }, { 1, "商品條碼" }, { 2, "商品名稱" }, { 3, "異動編號" }, { 4, "訂單編號" },{ 5, "異動原因" },{ 6, "異動來源" },{ 7, "異動數量" }, { 8, "異動前數量" }, { 9, "異動後數量" },
                    { 10, "ERP更新數量" },{11, "API序號" },{ 12, "庫存異動時間" }})
            {
                int key = dict.Key;
                movmentCell = movmentRow.CreateCell(dict.Key);
                movmentCell.SetCellValue(dict.Value);
                movmentCell.CellStyle = styleTitle;
            }
            int[] width = { 10, 15, 35, 25, 25, 20, 20, 20, 20, 20, 20, 18, 38 };
            for (int c = 0; c <= 12; c++)
            {
                movmentSheet.SetColumnWidth(c, width[c] * 256);
            }

            //_logger.LogInformation($"{exeDesc} 確認點，填入資料");
            Dictionary<int, string> movmentListDict;
            foreach (var movment in movments)
            {
                movmentListDict = new() {
                            { 0, movmentRowIndex.ToString() ?? string.Empty},
                            { 1, movment.BarCode ?? string.Empty },
                            { 2, movment.ProductName ?? string.Empty},
                            { 3, movment.MovmentNo ?? string.Empty},
                            { 4, movment.OrderNo ?? string.Empty},
                            { 5, movment.MovmentReason ?? string.Empty},
                            { 6, movment.MovmentSource == 1 ? "EC平台" : movment.MovmentSource == 2 ? "生活ERP" : string.Empty},
                            { 7, (movment.QuantityAdjustment ? "+" : "-") + movment.MovmentQuantity.ToString()},
                            { 8, movment.OriginalQuantity.ToString() ?? string.Empty},
                            { 9, movment.ResultQuantity.ToString()?? string.Empty},
                            { 10, movment.MovmentSource == 1 ? "-" : movment.MovmentSource == 2 ? movment.MovmentQuantity.ToString() : string.Empty},
                            { 11, movment.ApiId ?? string.Empty},
                            { 12, movment.MovmentTime.Value.ToString("yyyy/M/d tt hh:mm:ss") ?? string.Empty}
                        };
                movmentRow = movmentSheet.CreateRow(movmentRowIndex++);
                foreach (KeyValuePair<int, string> dict in movmentListDict)
                {
                    int key = dict.Key;
                    movmentCell = movmentRow.CreateCell(key);
                    movmentCell.SetCellValue(dict.Value);
                    movmentCell.CellStyle = (style);
                }
            }
            _logger.LogInformation($"{exeDesc} 確認點，填入完畢，回傳");
            return workbook;
        }
    }
}
