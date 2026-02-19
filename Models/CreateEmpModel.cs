using System;

namespace MyFirstAPI.Models;

public class CreateEmpModel
{
    public string? Name { get; set; }
    public string? Email { get; set; }
    public DateTime? Hire_date { get; set; }
    public int? Manager_id { get; set; }
    public string? Status { get; set; }
}
