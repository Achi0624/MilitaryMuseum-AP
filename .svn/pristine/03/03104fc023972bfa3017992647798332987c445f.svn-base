using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Core.Models
{
    public class SystemOperationLog : EntityBase
    {
        public SystemOperationLog() { }

        [Required]
        public int SystemType { get; set; }

        public long? UserId { get; set; }

        public User User { get; set; }

        public long? FunctionId { get; set; }

        public Function Function { get; set; }

        //[StringLength(1000)]
        //public string OperationContent { get; set; }

        [StringLength(256)]
        public string UserIp { get; set; }

        /// <summary>
        /// 操作時間
        /// </summary>
        public DateTimeOffset OperationTime { get; set; }

        /// <summary>
        /// 異動Table
        /// </summary>
        [StringLength(1000)]
        public string OperationTable { get; set; }

        /// <summary>
        /// 異動目標資料
        /// </summary>
        public string OperationData { get; set; }

        /// <summary>
        /// 異動目標資料筆數
        /// </summary>
        public int OperationDataCount { get; set; }

        /// <summary>
        /// 異動前資料內容
        /// </summary>
        public string OperationBeforeContent { get; set; }

        /// <summary>
        /// 異動後資料內容
        /// </summary>
        public string OperationAfterContent { get; set; }

        /// <summary>
        /// 異動操作
        /// 1. 新增
        /// 2. 刪除
        /// 3. 修改
        /// 4. 查詢
        /// 5. 匯入
        /// </summary>
        public int OperationType { get; set; }
    }
}
