using System;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Core.Models;

public class UserCurrentTradeStatus : EntityBase
{
    public long UserId { get; set; }

    public int AvailableMilitaryPoints { get; set; }

    public int AvailableBonus { get; set; }

    public string TradeType { get; set; }

    public bool IsTrading { get; set; }

    public DateTime TradeTime { get; set; }

    public string TradeFrom { get; set; }
}
