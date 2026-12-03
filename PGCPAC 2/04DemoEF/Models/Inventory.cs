using System;
using System.Collections.Generic;

namespace _04DemoEF.Models;

public partial class Inventory
{
    public int InventoryId { get; set; }

    public int? ProductId { get; set; }

    public string? Warehouse { get; set; }

    public int? Quantity { get; set; }

    public int? ReservedQuantity { get; set; }

    public int? MinStockLevel { get; set; }

    public DateTime? LastUpdated { get; set; }

    public string? Location { get; set; }

    public decimal? CostPrice { get; set; }

    public string? BatchNumber { get; set; }

    public virtual Product? Product { get; set; }
}
