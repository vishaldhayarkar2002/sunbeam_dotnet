using System;
using System.Collections.Generic;

namespace DemoMVCCRUD.Models;

public partial class Employee
{
    public int No { get; set; }

    public string Name { get; set; } = null!;

    public string Address { get; set; } = null!;
}
