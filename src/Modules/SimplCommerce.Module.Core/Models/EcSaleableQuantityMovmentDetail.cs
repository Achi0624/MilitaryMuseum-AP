using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Core.Models;

public partial class EcSaleableQuantityMovmentDetail : EntityBase
{
    /// <summary>
    /// 序號
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 庫存異動id
    /// </summary>
    public long MovmentId { get; set; }

    /// <summary>
    /// 商品序號
    /// </summary>
    public long ProductId { get; set; }

    /// <summary>
    /// 商品條碼
    /// </summary>
    public string BarCode { get; set; }

    /// <summary>
    /// 是否增加
    /// </summary>
    public bool QuantityAdjustment { get; set; }

    /// <summary>
    /// 異動數量
    /// </summary>
    public int MovmentQuantity { get; set; }

    /// <summary>
    /// 異動前數量
    /// </summary>
    public int? OriginalQuantity { get; set; }

    /// <summary>
    /// 異動後數量
    /// </summary>
    public int? ResultQuantity { get; set; }
}
