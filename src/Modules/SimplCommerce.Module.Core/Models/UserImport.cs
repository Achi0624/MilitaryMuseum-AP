using System;
using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Core.Models
{
    /// <summary>
    /// 會員資料匯入
    /// </summary>
    public class UserImport : EntityBase
    {
        public UserImport() { CreatedOn = DateTime.Now; }

        /// <summary>
        /// 原始檔案名稱
        /// </summary>
        [StringLength(1000)]
        public string RawFileName { get; set; }

        /// <summary>
        /// 檔案名稱
        /// </summary>
        [StringLength(1000)]
        public string FileName { get; set; }

        /// <summary>
        /// 建立時間
        /// </summary>
        public DateTime CreatedOn { get; set; }

        /// <summary>
        /// 匯入時間
        /// </summary>
        public DateTime? ExecutedOn { get; set; }
    }
}
