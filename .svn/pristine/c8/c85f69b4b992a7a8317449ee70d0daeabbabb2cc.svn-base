using System;
using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Core.Models
{
    /// <summary>
    /// 會員異動紀錄
    /// </summary>
    public class UserHistory : EntityBase
    {
        /// <summary>
        /// 使用者ID
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 使用者類別
        /// </summary>
        public int UserType { get; set; }

        /// <summary>
        /// 會員身份
        /// </summary>
        public int? MemberType { get; set; }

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
        /// 是否已執行退伍清零
        /// </summary>
        public bool? IsDischargeDeductExecuted { get; set; }

        /// <summary>
        /// 退伍日期
        /// </summary>
        public DateTime? DischargeTime { get; set; }

        /// <summary>
        /// 是否任官
        /// </summary>
        public bool? IsCommissioning { get; set; }

        /// <summary>
        /// 實際任官日期
        /// </summary>
        public DateTime? ActualCommissioningDate { get; set; }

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
        /// 任官確認日期
        /// </summary>
        public DateTime? CommissioningConfirmDate { get; set; }

        /// <summary>
        /// 是否須執行復官點數歸還
        /// </summary>
        public bool? IsExecuteReturn { get; set; }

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

        #region 匯入時不會異動的欄位
        [StringLength(256)]
        public string UserName { get; set; }

        [StringLength(256)]
        public string NormalizedUserName { get; set; }

        [StringLength(256)]
        public string Email { get; set; }

        [StringLength(256)]
        public string NormalizedEmail { get; set; }

        public bool EmailConfirmed { get; set; }

        [StringLength(256)]
        public string PasswordHash { get; set; }

        [StringLength(256)]
        public string SecurityStamp { get; set; }

        [StringLength(256)]
        public string ConcurrencyStamp { get; set; }

        [StringLength(256)]
        public string PhoneNumber { get; set; }

        public bool PhoneNumberConfirmed { get; set; }

        public bool TwoFactorEnabled { get; set; }

        public DateTimeOffset? LockoutEnd { get; set; }

        public bool LockoutEnabled { get; set; }

        public int AccessFailedCount { get; set; }

        public Guid UserGuid { get; set; }

        [StringLength(450)]
        public string FullName { get; set; }

        public long? VendorId { get; set; }

        public bool IsDeleted { get; set; }

        public DateTimeOffset CreatedOn { get; set; }

        public DateTimeOffset LatestUpdatedOn { get; set; }

        public long? DefaultShippingAddressId { get; set; }

        public long? DefaultBillingAddressId { get; set; }

        [StringLength(450)]
        public string RefreshTokenHash { get; set; }

        [StringLength(450)]
        public string Culture { get; set; }

        public string ExtensionData { get; set; }

        public DateTime? RegistrationTime { get; set; }

        [StringLength(256)]
        public string IdNumber { get; set; }

        public int? Sex { get; set; }

        public int? TenureYears { get; set; }

        [StringLength(256)]
        public string Telephone { get; set; }

        public long? PC_Id { get; set; }

        public int? AvailableMilitaryPoints { get; set; }

        public DateTime? MilitaryPointsExpirationDate { get; set; }

        [StringLength(1000)]
        public string MemberDataAuthorization { get; set; }

        public DateTime? MemberDataExpirationTime { get; set; }

        public DateTime? Birthday { get; set; }

        public int? AuthCode { get; set; }

        public DateTime? AuthTime { get; set; }

        [StringLength(10)]
        public string? LoginCode { get; set; }

        public DateTime? LoginExpirationTime { get; set; }

        [StringLength(256)]
        public string Nickname { get; set; }

        [StringLength(256)]
        public string DeviceToken { get; set; }

        public DateTime? DeactivationTime { get; set; }
        #endregion
    }
}
