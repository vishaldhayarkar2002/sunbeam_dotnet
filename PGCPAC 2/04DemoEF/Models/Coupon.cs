using System;
using System.Collections.Generic;

namespace _04DemoEF.Models;

public partial class Coupon
{
    public int CouponId { get; set; }

    public string? Code { get; set; }

    public decimal? DiscountAmount { get; set; }

    public decimal? DiscountPercent { get; set; }

    public DateTime? ValidFrom { get; set; }

    public DateTime? ValidTo { get; set; }

    public decimal? MinOrderAmount { get; set; }

    public int? MaxUses { get; set; }

    public int? UsedCount { get; set; }

    public bool? IsActive { get; set; }

    public string? Description { get; set; }
}
