using System;
using MyFirstAPI.Models;

namespace MyFirstAPI.Repositories.Interfaces;

public interface IEmployeeRepository
{
    Task<List<EmployeeModel>> GetAllEmployeesAsync();
    Task<object?> getTotalEmpCountAsync();
    Task<object> CreateNewEmployeeAsync(CreateEmpModel inputJson);
    Task<object> UpdateEmployeeAsync(EmployeeModel inputJson);
    Task<object> DeleteEmployeeAsync(int id);
    Task<object?> GetEmployeeByIdAsync(int id);
}
