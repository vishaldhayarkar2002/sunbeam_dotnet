using System;
using System.Collections.Generic;

namespace _04DemoEF.Models;

public partial class Log
{
    public long LogId { get; set; }

    public string? TableName { get; set; }

    public int? RecordId { get; set; }

    public string? Action { get; set; }

    public string? OldValue { get; set; }

    public string? NewValue { get; set; }

    public int? UserId { get; set; }

    public DateTime? LogDate { get; set; }

    public string? Ipaddress { get; set; }

    public string? SessionId { get; set; }

    public string? UserAgent { get; set; }
}
