using System;
using System.Collections.Generic;

namespace _04DemoEF.Models;

public partial class Promotion
{
    public int PromotionId { get; set; }

    public string? PromotionName { get; set; }

    public decimal? DiscountPercent { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public int? ProductId { get; set; }

    public int? CategoryId { get; set; }

    public int? UsageLimit { get; set; }

    public int? UsedCount { get; set; }

    public string? Code { get; set; }

    public virtual Category? Category { get; set; }

    public virtual Product? Product { get; set; }
}
