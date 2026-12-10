using System;
using System.Collections.Generic;

namespace _04DemoEF.Models;

public partial class Review
{
    public int ReviewId { get; set; }

    public int? ProductId { get; set; }

    public int? CustomerId { get; set; }

    public int? Rating { get; set; }

    public string? ReviewText { get; set; }

    public DateTime? ReviewDate { get; set; }

    public bool? IsApproved { get; set; }

    public int? HelpfulVotes { get; set; }

    public string? Title { get; set; }

    public string? ReviewerEmail { get; set; }

    public virtual Customer? Customer { get; set; }

    public virtual Product? Product { get; set; }
}
