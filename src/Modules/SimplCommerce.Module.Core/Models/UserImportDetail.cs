using System;
using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Core.Models
{
    /// <summary>
    /// 會員資料匯入明細
    /// </summary>
    public class UserImportDetail : EntityBase
    {
        /// <summary>
        /// 主檔ID
        /// </summary>
        public long UserImportId { get; set; }

        #region 檔案匯入欄位
        /// <summary>
        /// 項次
        /// </summary>
        [StringLength(256)]
        public string ItemNo { get; set; }

        /// <summary>
        /// 單位代號
        /// </summary>
        [StringLength(256)]
        public string Unit { get; set; }

        /// <summary>
        /// 支薪單位代號
        /// </summary>
        [StringLength(1000)]
        public string PayUnit { get; set; }

        /// <summary>
        /// 官兵個人代碼
        /// </summary>
        [StringLength(256)]
        public string MilitaryNumber { get; set; }

        /// <summary>
        /// 開通密碼
        /// </summary>
        [StringLength(256)]
        public string MilitaryActivationPassword { get; set; }

        /// <summary>
        /// 軍種
        /// </summary>
        [StringLength(100)]
        public string ServiceUnit { get; set; }

        /// <summary>
        /// 服別
        /// </summary>
        [StringLength(100)]
        public string ServiceType { get; set; }

        /// <summary>
        /// 現階
        /// </summary>
        [StringLength(256)]
        public string Rank { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        [StringLength(1000)]
        public string MemoName { get; set; }

        /// <summary>
        /// 身分證字號
        /// </summary>
        [StringLength(1000)]
        public string MemoId { get; set; }

        /// 出生年月日
        /// </summary>
        public DateTime? MemoBirthday { get; set; }

        /// <summary>
        /// 單位
        /// </summary>
        [StringLength(1000)]
        public string UnitName { get; set; }

        /// <summary>
        /// 任本職日期
        /// </summary>
        public DateTime? CommissioningOccupationDate { get; set; }

        /// <summary>
        /// 入伍日期
        /// </summary>
        public DateTime? EnlistmentDate { get; set; }

        /// <summary>
        /// 退伍日期
        /// </summary>
        public DateTime? DischargeTime { get; set; }

        /// <summary>
        /// 任官日期
        /// </summary>
        public DateTime? CommissioningDate { get; set; }

        /// <summary>
        /// 志願役士兵生效日
        /// </summary>
        public DateTime? SoldierDate { get; set; }

        /// <summary>
        /// 志願役士官生效日
        /// </summary>
        public DateTime? SergeantDate { get; set; }

        /// <summary>
        /// 志願役軍官生效日
        /// </summary>
        public DateTime? OfficerDate { get; set; }

        /// <summary>
        /// 再入營日期
        /// </summary>
        public DateTime? ReEnterDate { get; set; }

        /// <summary>
        /// 人員提領識別碼(陸)
        /// </summary>
        [StringLength(1000)]
        public string ArmyNumber { get; set; }

        /// <summary>
        /// 狀態列
        /// </summary>
        [StringLength(1000)]
        public string StatusList { get; set; }

        /// <summary>
        /// 狀態起始日期
        /// </summary>
        public DateTime? StatusStartDate { get; set; }

        /// <summary>
        /// 停用狀態
        /// </summary>
        [StringLength(1000)]
        public string IsDeactivate { get; set; }

        /// <summary>
        /// 資料處理狀態
        /// </summary>
        [StringLength(20)]
        public string DataStatus { get; set; }

        /// <summary>
        /// 備註
        /// </summary>
        [StringLength(1000)]
        public string Note { get; set; }
        #endregion

        #region 資料判斷欄位
        /// <summary>
        /// 會員身份
        /// </summary>
        public int? MemberType { get; set; }

        /// <summary>
        /// 是否任官
        /// </summary>
        public bool? IsCommissioning { get; set; }

        /// <summary>
        /// 實際任官日期
        /// </summary>
        public DateTime? ActualCommissioningDate { get; set; }

        /// <summary>
        /// 任官確認日期
        /// </summary>
        public DateTime? CommissioningConfirmDate { get; set; }

        /// <summary>
        /// 是否已執行退伍清零
        /// </summary>
        public bool? IsDischargeDeductExecuted { get; set; }

        /// <summary>
        /// 是否須執行復官點數歸還
        /// </summary>
        public bool? IsExecuteReturn { get; set; }

        /// <summary>
        /// 是否人工處理
        /// </summary>
        public bool IsManual { get; set; }

        /// <summary>
        /// 備註
        /// </summary>
        [StringLength(1000)]
        public string Comment { get; set; }
        #endregion

        #region 點數異動欄位
        /// <summary>
        /// 點數異動年份
        /// </summary>
        public int? PointsYear { get; set; }

        /// <summary>
        /// 異動點數
        /// </summary>
        public int? AdjustmentPoints {  get; set; }
        #endregion
    }
}
