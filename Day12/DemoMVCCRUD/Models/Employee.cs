using DemoMVCCRUD.Validations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace DemoMVCCRUD.Models;

public partial class Employee
{
    [JsonPropertyName("No")]
    public int No { get; set; }

    //[Required(ErrorMessage ="Name is required.")]
    [SBValidation(ErrorMessage = "Name cannot be empty OR 1234")]
    [JsonPropertyName("Name")]
    public string Name { get; set; } = null!;


    [Required(ErrorMessage = "Address is required.")]
    [JsonPropertyName("Address")]
    public string Address { get; set; } = null!;

    //[Required(ErrorMessage = "Age is required.")]
    //[Range(18, 60, ErrorMessage = "Age must be between 18 and 60.")]
    //public int Age { get; set; }

}
