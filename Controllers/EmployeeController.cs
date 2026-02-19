using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyFirstAPI.Models;
using MyFirstAPI.Repositories.Interfaces;

namespace MyFirstAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeController(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        [HttpGet("get-all-employees")]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _employeeRepository.GetAllEmployeesAsync();
            return Ok(employees);
        }

        [HttpGet("total-emp-count")]
        public async Task<IActionResult> GetTotalEmpCount()
        {
            var totalEmployees = await _employeeRepository.getTotalEmpCountAsync();
            return Ok("Total Employees:" + totalEmployees);
        }

        [HttpPost("add-employee")]
        public async Task<IActionResult> CreateNewEmployee([FromBody] CreateEmpModel inputJson)
        {
            var createNewEmp = await _employeeRepository.CreateNewEmployeeAsync(inputJson);

            if (createNewEmp is int result && result > 0)
                return Ok("New employee created successfully.");
            else
                return BadRequest("Failed to create new employee.");
        }

        [HttpPut("update-employee")]
        public async Task<IActionResult> UpdateEmployee([FromBody] EmployeeModel inputJson)
        {
            var updateEmp = await _employeeRepository.UpdateEmployeeAsync(inputJson);
            if (updateEmp is int result && result > 0)
                return Ok("Employee updated successfully with ID: " + inputJson.Id);
            else
                return BadRequest("Failed to update employee.");
        }

        [HttpDelete("delete-employee/{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var deleteEmp = await _employeeRepository.DeleteEmployeeAsync(id);
            if (deleteEmp is int result && result > 0)
                return Ok("Employee deleted successfully with ID: " + id);
            else
                return BadRequest("Failed to delete employee.");
        }

        [HttpGet("get-employee-by-id/{id}")]
        public async Task<IActionResult> GetEmployeeById([FromRoute] int id)
        {
            var employees = await _employeeRepository.GetEmployeeByIdAsync(id);
            return Ok(employees);
        }
    }
}
