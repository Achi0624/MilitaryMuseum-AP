using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Core.Models
{
    public class User : IdentityUser<long>, IEntityWithTypedId<long>, IExtendableObject
    {
        public User()
        {
            CreatedOn = DateTimeOffset.Now;
            LatestUpdatedOn = DateTimeOffset.Now;
            MilitaryPointVersion = 1;

            UserHashHistories = new List<UserHashHistory>();
        }

        public virtual IList<UserHashHistory> UserHashHistories { get; set; }

        public const string SettingsDataKey = "Settings";

        public Guid UserGuid { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        [StringLength(450)]
        public string FullName { get; set; }

        public long? VendorId { get; set; }

        public bool IsDeleted { get; set; }

        public DateTimeOffset CreatedOn { get; set; }

        public DateTimeOffset LatestUpdatedOn { get; set; }

        public IList<UserAddress> UserAddresses { get; set; } = new List<UserAddress>();

        public UserAddress DefaultShippingAddress { get; set; }

        public long? DefaultShippingAddressId { get; set; }

        public UserAddress DefaultBillingAddress { get; set; }

        public long? DefaultBillingAddressId { get; set; }

        [StringLength(450)]
        public string RefreshTokenHash { get; set; }

        public IList<UserRole> Roles { get; set; } = new List<UserRole>();

        public IList<CustomerGroupUser> CustomerGroups { get; set; } = new List<CustomerGroupUser>();

        [StringLength(450)]
        public string Culture { get; set; }

        /// <inheritdoc />
        public string ExtensionData { get; set; }

        /// <summary>
        /// 使用者類別
        /// </summary>
        public int UserType { get; set; }

        /// <summary>
        /// 會員身份
        /// </summary>
        public int? MemberType { get; set; }

        /// <summary>
        /// 退伍日期
        /// </summary>
        public DateTime? DischargeTime { get; set; }

        /// <summary>
        /// 官兵個人代碼
        /// </summary>
        [StringLength(256)]
        public string? MilitaryNumber { get; set; }

        /// <summary>
        /// 開通密碼
        /// </summary>
        [StringLength(256)]
        public string? MilitaryActivationPassword { get; set; }

        public DateTime? RegistrationTime { get; set; }

        [StringLength(256)]
        public string? IdNumber { get; set; }

        public int? Sex { get; set; }

        /// <summary>
        /// 入伍日期
        /// </summary>
        public DateTime? EnlistmentDate { get; set; }

        public int? TenureYears { get; set; }

        /// <summary>
        /// 單位代號
        /// </summary>
        [StringLength(256)]
        public string? Unit { get; set; }

        /// <summary>
        /// 現階
        /// </summary>
        [StringLength(256)]
        public string? Rank { get; set; }

        [StringLength(256)]
        public string? Telephone { get; set; }

        public long? PC_Id { get; set; }

        /// <summary>
        /// 任官日期
        /// </summary>
        public DateTime? CommissioningDate { get; set; }

        /// <summary>
        /// 任官確認日期
        /// </summary>
        public DateTime? CommissioningConfirmDate { get; set; }

        /// <summary>
        /// 是否任官
        /// </summary>
        public bool? IsCommissioning { get; set; }

        /// <summary>
        /// 是否已執行退伍清零
        /// </summary>
        public bool? IsDischargeDeductExecuted { get; set; }

        /// <summary>
        /// 是否須執行復官點數歸還
        /// </summary>
        public bool? IsExecuteReturn { get; set; }

        public int? AvailableMilitaryPoints { get; set; }

        public DateTime? MilitaryPointsExpirationDate { get; set; }

        [StringLength(1000)]
        public string? MemberDataAuthorization { get; set; }

        public DateTime? MemberDataExpirationTime { get; set; }

        public DateTime? Birthday { get; set; }

        public int? AuthCode { get; set; }

        public DateTime? AuthTime { get; set; }

        [StringLength(10)]
        public string? LoginCode { get; set; }

        public DateTime? LoginExpirationTime { get; set; }

        /// <summary>
        /// 暱稱
        /// </summary>
        [StringLength(256)]
        public string? Nickname { get; set; }

        public string DeviceToken { get; set; }

        public DateTime? DeactivationTime { get; set; }

        /// <summary>
        /// 支薪單位代號
        /// </summary>
        [StringLength(1000)]
        public string PayUnit { get; set; }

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
        /// 實際任官日期
        /// </summary>
        public DateTime? ActualCommissioningDate { get; set; }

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
        /// 手機常用條碼
        /// </summary>
        [StringLength(20)]
        public string CommonMobileCarrier { get; set; }

        /// <summary>
        /// 剩餘[紅利點數]
        /// </summary>
        [StringLength(20)]
        public int? AvailableBonus { get; set; }

        /// <summary>
        /// 是否為VIP
        /// </summary>
        public bool IsVip { get; set; }

        /// <summary>
        /// 是否為教官
        /// </summary>
        public bool IsInstructor { get; set; }

        /// <summary>
        /// 公費點數交易版本
        /// </summary>
        public int MilitaryPointVersion { get; set; }

        /// <summary>
        /// 是否為手動停用帳號
        /// </summary>
        public bool? IsManualDeactivation { get; set; }

        /// <summary>
        /// 是否專案暫停
        /// </summary>
        public bool IsPaused { get; set; }

        /// <summary>
        /// 剩餘[購物金]
        /// </summary>
        public int? AvailableVoucher { get; set; }


    }
}
