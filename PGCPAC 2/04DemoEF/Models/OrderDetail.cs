using System;
using System.Collections.Generic;

namespace _04DemoEF.Models;

public partial class OrderDetail
{
    public int OrderDetailId { get; set; }

    public int? OrderId { get; set; }

    public int? ProductId { get; set; }

    public int? Quantity { get; set; }

    public decimal? UnitPrice { get; set; }

    public decimal? Discount { get; set; }

    public decimal? LineTotal { get; set; }

    public DateTime? ShippedDate { get; set; }

    public string? Notes { get; set; }

    public string? TrackingNumber { get; set; }

    public virtual Order? Order { get; set; }

    public virtual Product? Product { get; set; }
}
