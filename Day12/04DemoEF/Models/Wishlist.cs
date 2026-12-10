using System;
using System.Collections.Generic;

namespace _04DemoEF.Models;

public partial class Wishlist
{
    public int WishlistId { get; set; }

    public int? CustomerId { get; set; }

    public int? ProductId { get; set; }

    public DateTime? AddedDate { get; set; }

    public string? Notes { get; set; }

    public int? Priority { get; set; }

    public bool? IsPrivate { get; set; }

    public string? ShareUrl { get; set; }

    public bool? ReminderSent { get; set; }

    public string? Source { get; set; }

    public virtual Customer? Customer { get; set; }

    public virtual Product? Product { get; set; }
}
