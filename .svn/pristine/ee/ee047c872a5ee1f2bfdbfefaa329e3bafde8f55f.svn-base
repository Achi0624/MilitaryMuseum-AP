using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;

namespace SimplCommerce.Module.Core.Services.Util
{
    public class ExcelUtil
    {
        public byte[] ExportExcel(string sheetName, string sheetTitle, string[] fieldName, string[] datafield, List<Dictionary<string, object>> dataList)
        {
            #region 判斷欄位名稱與資料欄位，數量需相同
            if (fieldName.Length != datafield.Length) return new byte[0];
            #endregion

            #region 建立Workbook
            XSSFWorkbook workbook = new XSSFWorkbook();
            XSSFSheet sheet = (XSSFSheet)workbook.CreateSheet(sheetName);
            #endregion

            #region 列印樣式
            sheet.PrintSetup.NoColor = true;
            sheet.PrintSetup.Landscape = true;
            sheet.PrintSetup.PaperSize = (short)PaperSize.A4 + 1;
            sheet.SetMargin(MarginType.TopMargin, 0.76);
            sheet.SetMargin(MarginType.BottomMargin, 0.76);
            sheet.SetMargin(MarginType.RightMargin, 0.24);
            sheet.SetMargin(MarginType.LeftMargin, 0.24);
            sheet.HorizontallyCenter = true;
            sheet.IsPrintGridlines = true;
            #endregion

            #region 樣式
            IDataFormat dataFormat = workbook.CreateDataFormat();

            XSSFFont font12 = (XSSFFont)workbook.CreateFont();
            XSSFFont font10 = (XSSFFont)workbook.CreateFont();

            XSSFCellStyle titleStyle = (XSSFCellStyle)workbook.CreateCellStyle();
            XSSFCellStyle fieldNameStyle = (XSSFCellStyle)workbook.CreateCellStyle();
            XSSFCellStyle stringStyle = (XSSFCellStyle)workbook.CreateCellStyle();
            XSSFCellStyle wrapStringStyle = (XSSFCellStyle)workbook.CreateCellStyle();
            XSSFCellStyle centerStringStyle = (XSSFCellStyle)workbook.CreateCellStyle();
            XSSFCellStyle intStyle = (XSSFCellStyle)workbook.CreateCellStyle();
            XSSFCellStyle doubleStyle = (XSSFCellStyle)workbook.CreateCellStyle();

            FontPoint(font12, 12);
            FontPoint(font10, 10);

            StyleCenter(centerStringStyle, titleStyle, fieldNameStyle);
            StyleLeft(stringStyle, wrapStringStyle);
            StyleRight(intStyle, doubleStyle);
            StyleBorderAll(fieldNameStyle, stringStyle, centerStringStyle, wrapStringStyle, intStyle, doubleStyle);
            StyleDataFormat(dataFormat.GetFormat("#,##0"), intStyle);
            StyleDataFormat(dataFormat.GetFormat("#,##0.00"), doubleStyle);
            StyleFont(font12, titleStyle);
            StyleFont(font10, fieldNameStyle, stringStyle, centerStringStyle, wrapStringStyle, intStyle, doubleStyle);
            StyleWrapText(stringStyle, wrapStringStyle, centerStringStyle, fieldNameStyle);
            #endregion

            #region 變數
            int colLen = fieldName.Length;
            int row = -1;
            #endregion

            #region 標題
            sheet.CreateRow(++row);
            sheet.AddMergedRegion(new CellRangeAddress(row, row, 0, colLen - 1));
            sheet.GetRow(row).CreateCell(0).SetCellValue(sheetTitle);
            sheet.GetRow(row).GetCell(0).CellStyle = titleStyle;
            #endregion

            #region 欄位名稱
            sheet.CreateRow(++row);
            for (int i = 0; i < colLen; i++)
            {
                sheet.GetRow(row).CreateCell(i).SetCellValue(fieldName[i]);
                sheet.GetRow(row).GetCell(i).CellStyle = fieldNameStyle;
            }
            #endregion

            #region 資料
            foreach (Dictionary<string, object> dataRow in dataList)
            {
                sheet.CreateRow(++row);
                for (int i = 0; i < datafield.Length; i++)
                {
                    sheet.GetRow(row).CreateCell(i);
                    string field = datafield[i];
                    if (dataRow.ContainsKey(field))
                    {
                        ICell dataCell = sheet.GetRow(row).GetCell(i);
                        if (dataRow[field] == null)
                        {
                            dataCell.SetCellValue("");
                            dataCell.CellStyle = stringStyle;
                        }
                        else
                        {
                            switch (Type.GetTypeCode(dataRow[field].GetType()))
                            {
                                case TypeCode.String:
                                    string value = ((string)dataRow[field]).Trim();
                                    dataCell.SetCellValue(value.Length > 30000 ? value.Substring(0, 30000) : value);
                                    dataCell.CellStyle = value.Contains("\n") ? wrapStringStyle : stringStyle;
                                    break;
                                case TypeCode.Int32:
                                    dataCell.SetCellValue((int)dataRow[field]);
                                    dataCell.CellStyle = intStyle;
                                    break;
                                case TypeCode.Double:
                                    dataCell.SetCellValue((double)dataRow[field]);
                                    dataCell.CellStyle = doubleStyle;
                                    break;
                            }
                        }
                    }
                }
            }
            if (dataList.Count == 0)
            {
                sheet.CreateRow(++row);
                for (int i = 0; i < colLen; i++)
                {
                    sheet.GetRow(row).CreateCell(i).CellStyle = centerStringStyle;
                }
                sheet.AddMergedRegion(new CellRangeAddress(row, row, 0, colLen - 1));
                sheet.GetRow(row).GetCell(0).SetCellValue("查無資料");
            }
            #endregion

            #region 調整欄寬
            int maxColWidth = 30 * 256;
            int A4width = 150 * 256;
            int totalWidth = 0;
            int[] colWidth = new int[colLen];
            for (int i = 0; i < colLen; i++)
            {
                sheet.AutoSizeColumn(i);
                int curColWidth = sheet.GetColumnWidth(i) / 256;
                int rowNum = 1;
                while (rowNum != -1)
                {
                    IRow currentRow = sheet.GetRow(++rowNum);
                    if (currentRow != null)
                    {
                        ICell currentCell = currentRow.GetCell(i);
                        if (currentCell != null)
                        {
                            if (currentCell.CellType == CellType.String)
                            {
                                int length = Encoding.Default.GetBytes(currentCell.StringCellValue).Length;
                                if (curColWidth < length)
                                {
                                    curColWidth = length;
                                }
                            }
                        }
                    }
                    else
                    {
                        rowNum = -1;
                    }
                }
                int thisWidth = curColWidth * 300;
                thisWidth = thisWidth > maxColWidth ? maxColWidth : thisWidth;
                colWidth[i] = thisWidth;
                totalWidth += thisWidth;
                GC.Collect();
            }
            for (int i = 0; i < colLen; i++)
            {
                sheet.SetColumnWidth(i, totalWidth > A4width ? (int)((double)A4width / totalWidth * colWidth[i]) : colWidth[i]);
                GC.Collect();
            }
            #endregion

            #region 轉MemoryStream
            MemoryStream ms = new MemoryStream();
            workbook.Write(ms);
            return ms.ToArray();
            #endregion
        }

        /// <summary>
        /// 設定字體大小
        /// </summary>
        #region 設定字體大小
        private void FontPoint(XSSFFont font, double point)
        {
            font.FontHeightInPoints = point;
        }
        #endregion

        /// <summary>
        /// 設定樣式-置中
        /// </summary>
        #region 設定樣式-置中
        private void StyleCenter(params XSSFCellStyle[] styles)
        {
            foreach (XSSFCellStyle style in styles)
            {
                style.Alignment = HorizontalAlignment.Center;
                style.VerticalAlignment = VerticalAlignment.Center;
            }
        }
        #endregion

        /// <summary>
        /// 設定樣式-靠左
        /// </summary>
        #region 設定樣式-靠左
        private void StyleLeft(params XSSFCellStyle[] styles)
        {
            foreach (XSSFCellStyle style in styles)
            {
                style.Alignment = HorizontalAlignment.Left;
                style.VerticalAlignment = VerticalAlignment.Center;
            }
        }
        #endregion

        /// <summary>
        /// 設定樣式-靠右
        /// </summary>
        #region 設定樣式-靠右
        private void StyleRight(params XSSFCellStyle[] styles)
        {
            foreach (XSSFCellStyle style in styles)
            {
                style.Alignment = HorizontalAlignment.Right;
                style.VerticalAlignment = VerticalAlignment.Center;
            }
        }
        #endregion

        /// <summary>
        /// 設定樣式-框限
        /// </summary>
        #region 設定樣式-框限
        private void StyleBorderAll(params XSSFCellStyle[] styles)
        {
            foreach (XSSFCellStyle style in styles)
            {
                style.BorderTop = BorderStyle.Thin;
                style.BorderBottom = BorderStyle.Thin;
                style.BorderLeft = BorderStyle.Thin;
                style.BorderRight = BorderStyle.Thin;
            }
        }
        #endregion

        /// <summary>
        /// 設定樣式-格式
        /// </summary>
        #region 設定樣式-格式
        private void StyleDataFormat(short dataFormat, params XSSFCellStyle[] styles)
        {
            foreach (XSSFCellStyle style in styles)
            {
                style.SetDataFormat(dataFormat);
            }
        }
        #endregion

        /// <summary>
        /// 設定樣式-字型
        /// </summary>
        #region 設定樣式-字型
        private void StyleFont(XSSFFont font, params XSSFCellStyle[] styles)
        {
            foreach (XSSFCellStyle style in styles)
            {
                style.SetFont(font);
            }
        }
        #endregion

        /// <summary>
        /// 設定樣式-換行
        /// </summary>
        #region 設定樣式-換行
        private void StyleWrapText(params XSSFCellStyle[] styles)
        {
            foreach (XSSFCellStyle style in styles)
            {
                style.WrapText = true;
            }
        }
        #endregion

        public static async Task<IWorkbook> LoadAsync(IFormFile file)
        {
            if (file == null) { return null; }

            using MemoryStream ms = new MemoryStream();
            await file.CopyToAsync(ms);
            ms.Seek(0, SeekOrigin.Begin);
            return WorkbookFactory.Create(ms);
        }
    }
}
