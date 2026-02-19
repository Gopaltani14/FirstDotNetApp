using System;

namespace MyFirstAPI.Models;

public class EmployeeModel
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Hire_date { get; set; }
    public int? Manager_id { get; set; }
    public string? Status { get; set; }
}
