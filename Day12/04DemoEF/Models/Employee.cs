using System;
using System.Collections.Generic;

namespace _04DemoEF.Models;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public DateTime? HireDate { get; set; }

    public decimal? Salary { get; set; }

    public string? Department { get; set; }

    public int? ManagerId { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<Employee> InverseManager { get; set; } = new List<Employee>();

    public virtual Employee? Manager { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
