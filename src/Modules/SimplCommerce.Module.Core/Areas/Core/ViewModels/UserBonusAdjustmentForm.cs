using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SimplCommerce.Module.Core.Areas.Core.ViewModels
{
    public class UserBonusAdjustmentForm
    {
        public long UserId { get; set; }

        public int AdjustmentBonus { get; set; }

        public int AdjustmentType { get; set; }
    }
}
