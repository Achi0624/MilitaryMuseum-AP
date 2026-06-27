using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;

namespace SimplCommerce.Module.Orders.Areas.Orders.ViewModels
{
    public class InvoiceItem
    {
        public int? ItemSeq { get; set; }
        
        public string ItemName { get; set; }

        public decimal ItemCount { get; set; }

        public string ItemWord { get; set; }

        public decimal ItemPrice { get; set; }

        public string ItemTaxType { get; set; }

         public decimal ItemAmount { get; set;}

        public string ItemMark { get; set; }
    }

    public class InvoiceResult
    {
        public string MerchantID { get; set; }
        public Dictionary<string, int> RpHeader { get; set; }
        public int TransCode { get; set; }
        public string TransMsg { get; set; }
        public string Data { get; set; }

        public override string ToString()
        {
            return JsonConvert.SerializeObject(this, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
        }
    }

    public class AllowanceByCollegiate
    {
        public string OrderNo { get; set; }
        public string InvoiceNo { get; set; }

        public string InvoiceDate { get; set; }

        public string CustomerName { get; set; }

        public string NotifyMail { get; set; }

        public decimal AllowanceAmount { get; set; }

        public List<AllowanceItem> Items { get; set; }

        public string ReturnURL { get; set; }
    }
    public class AllowanceItem
    {
        public int ItemSeq { get; set; } // 商品序號

        public string ItemName { get; set; } // 商品名稱

        public int ItemCount { get; set; } // 商品數量

        public string ItemWord { get; set; } // 商品單位

        public decimal ItemPrice { get; set; } // 商品單價

        public string ItemTaxType { get; set; } // 課稅別(1:應稅 ; 2:零稅率 ; 3:免稅，可為空)

        public decimal ItemAmount { get; set;} // 含稅商品金額

    }

    public class AllowanceResult
    {
        public string IA_Allow_No { get; set; }
        public string IA_Invoice_No { get; set; }
        public string IA_Date { get; set; }
        public string IIS_Remain_Allowance_Amt { get; set; }
        public string CheckMacValue { get; set; }
    }

    public class InvoiceReturn
    {
        public string OrderNo { get; set;}

        public string InvoiceNo { get; set; }

        public string RandomNo { get; set; }

        public decimal? InvoiceAmount { get; set; }

        public int InvoiceStatus { get; set;}

        public string AllowNo { get; set; }

        public int? RemainAllowanceAmt { get; set; }

        public string AllowDate { get; set; }

        public string InvalidDate { get; set; }

        public string InvalidReason { get; set; }

    }

    public class CheckResult
    {
        public bool success { get; set; }

        public string message { get; set; }
    }
 } 

