using System;
using System.Collections.Generic;

namespace _04DemoEF.Models;

public partial class Shipping
{
    public int ShippingId { get; set; }

    public int? OrderId { get; set; }

    public string? Carrier { get; set; }

    public string? TrackingNumber { get; set; }

    public DateTime? ShippedDate { get; set; }

    public DateTime? DeliveredDate { get; set; }

    public decimal? Cost { get; set; }

    public string? Status { get; set; }

    public string? Address { get; set; }

    public bool? SignatureRequired { get; set; }

    public virtual Order? Order { get; set; }
}
