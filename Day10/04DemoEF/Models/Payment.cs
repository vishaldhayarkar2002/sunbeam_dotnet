using System;
using System.Collections.Generic;

namespace _04DemoEF.Models;

public partial class Payment
{
    public int PaymentId { get; set; }

    public int? OrderId { get; set; }

    public decimal? Amount { get; set; }

    public DateTime? PaymentDate { get; set; }

    public string? PaymentMethod { get; set; }

    public string? TransactionId { get; set; }

    public string? Status { get; set; }

    public string? Gateway { get; set; }

    public string? CardLast4 { get; set; }

    public decimal? RefundedAmount { get; set; }

    public virtual Order? Order { get; set; }
}
