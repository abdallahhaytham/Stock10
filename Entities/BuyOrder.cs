using System;
using System.Collections.Generic;

namespace StockAppwithxUnit.Entities;

public partial class BuyOrder
{
    public Guid BuyOrderId { get; set; }

    public string? StockSymbol { get; set; }

    public string? StockName { get; set; }

    public DateTime DateAndTimeOfOrder { get; set; }

    public uint? Quantity { get; set; }

    public double? Price { get; set; }
}
