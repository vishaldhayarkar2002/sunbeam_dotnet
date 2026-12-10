using DemoMVCCRUD.Validations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DemoMVCCRUD.Models;

public partial class Employee
{
    public int No { get; set; }

    //[Required(ErrorMessage ="Name is required.")]
    [SBValidation(ErrorMessage = "Name cannot be empty OR 1234")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Address is required.")]
    public string Address { get; set; } = null!;

    //[Required(ErrorMessage = "Age is required.")]
    //[Range(18, 60, ErrorMessage = "Age must be between 18 and 60.")]
    //public int Age { get; set; }

}
