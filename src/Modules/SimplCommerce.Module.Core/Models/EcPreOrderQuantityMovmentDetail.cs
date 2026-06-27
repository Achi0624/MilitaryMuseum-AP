using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Core.Models
{
    public class EcPreOrderQuantityMovmentDetail : EntityBase
    {
        public long EcPreOrderQuantityMovmentId { get; set; }

        public long EPOQ_Id { get; set; }

        public long ProductId { get; set; }

        public string BarCode { get; set; }

        /// <summary>
        /// 是否增加 True:是 False:否
        /// </summary>
        public bool QuantityAdjustment { get; set; }

        public int MovmentQuantity { get; set; }

        public int OriginalQuantity { get; set; }

        public int ResultQuantity { get; set; }
    }
}
