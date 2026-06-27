using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Core.Models
{
    public class EcPreOrderQuantityMovment : EntityBase
    {
        /// <summary>
        /// 異動來源 1.EC平台 2.EC後臺
        /// </summary>
        public int MovmentSource { get; set; }

        /// <summary>
        /// 異動編號
        /// </summary>
        public string MovmentNo { get; set; }

        /// <summary>
        /// 異動原因
        /// </summary>
        public string MovmentReason { get; set; }

        /// <summary>
        /// 異動時間
        /// </summary>
        public DateTime? MovmentTime { get; set; }

        /// <summary>
        /// 訂單編號
        /// </summary>
        public string OrderNo { get; set; }

        public IList<EcPreOrderQuantityMovmentDetail> EcPreOrderQuantityMovmentDetailList { get; set; } = new List<EcPreOrderQuantityMovmentDetail>();

        private static int dailySerialNumber = 0;
        private static DateTime lastResetDate = DateTime.Today;

        public EcPreOrderQuantityMovment()
        {
            ResetDailySerialNumberIfNecessary();
        }

        public string CreateNewMovmentNo()
        {
            ResetDailySerialNumberIfNecessary();

            string movmentNo = GenerateMovmentNo();

            dailySerialNumber++;

            return movmentNo;
        }

        private void ResetDailySerialNumberIfNecessary()
        {
            if (lastResetDate != DateTime.Today)
            {
                dailySerialNumber = 0;
                lastResetDate = DateTime.Today;
            }
        }

        private string GenerateMovmentNo()
        {
            string serialNumber = dailySerialNumber.ToString("0000");
            return $"{SimplConstants.PRE_ORDER_ECPQ}{DateTime.Today.ToString("yyyMMdd")}{serialNumber}";
        }

    }
}
