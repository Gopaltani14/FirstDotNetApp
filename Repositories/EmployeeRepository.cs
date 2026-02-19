using System;
using Microsoft.Data.SqlClient;
using MyFirstAPI.Data;
using MyFirstAPI.Models;
using MyFirstAPI.Repositories.Interfaces;

namespace MyFirstAPI.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly DBConnectionSetup _dbconnectionSetup;

    public EmployeeRepository(DBConnectionSetup dBConnectionSetup)
    {
        _dbconnectionSetup = dBConnectionSetup;
    }

    public async Task<List<EmployeeModel>> GetAllEmployeesAsync()
    {
        string query = "SELECT * FROM JG_TL_002_Employee";

        return await _dbconnectionSetup.ExecuteQueryAsync(
            query,
            reader => new EmployeeModel
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Name = reader["Name"]?.ToString(),
                Email = reader["Email"]?.ToString(),
                Hire_date = reader["Hire_date"]?.ToString(),
                Manager_id = reader.IsDBNull(reader.GetOrdinal("Manager_id")) ? null : reader.GetInt32(reader.GetOrdinal("Manager_id")),
                Status = reader["Status"]?.ToString()
            }
        );
    }

    public async Task<object?> getTotalEmpCountAsync()
    {
        var query = "select COUNT(*) from JG_TL_002_Employee";
        var totalEmpCount = await _dbconnectionSetup.ExecuteScalarAsync(query);
        return totalEmpCount;
    }

    public async Task<object> CreateNewEmployeeAsync(CreateEmpModel inputJson)
    {
        var query = "INSERT INTO JG_TL_002_Employee (name, email, hire_date, manager_id, status) VALUES (@Name, @Email, @Hire_date, @Manager_id, @Status)";
        var parameters = new Dictionary<string, object?>
        {
            ["@Name"] = inputJson.Name,
            ["@Email"] = inputJson.Email,
            ["@Hire_date"] = inputJson.Hire_date,
            ["@Manager_id"] = inputJson.Manager_id,
            ["@Status"] = inputJson.Status
        };

        var result = await _dbconnectionSetup.ExecuteNonQueryAsync(query, parameters);
        return result;
    }

    public async Task<object> UpdateEmployeeAsync(EmployeeModel inputJson)
    {
        var query = "UPDATE JG_TL_002_Employee SET name=@Name, email=@Email, hire_date=@Hire_date, manager_id=@Manager_id, status=@Status WHERE id=@Id";
        var parameters = new Dictionary<string, object?>
        {
            ["@Id"] = inputJson.Id,
            ["@Name"] = inputJson.Name,
            ["@Email"] = inputJson.Email,
            ["@Hire_date"] = inputJson.Hire_date,
            ["@Manager_id"] = inputJson.Manager_id,
            ["@Status"] = inputJson.Status
        };

        var result = await _dbconnectionSetup.ExecuteNonQueryAsync(query, parameters);
        return result;
    }

    public async Task<object> DeleteEmployeeAsync(int id)
    {
        var query = "DELETE from JG_TL_002_Employee WHERE id=@Id";
        var parameters = new Dictionary<string, object?>
        {
            ["@Id"] = id
        };
        var result = await _dbconnectionSetup.ExecuteNonQueryAsync(query, parameters);
        return result;
    }

    public async Task<object?> GetEmployeeByIdAsync(int id)
    {
        var query = "SELECT * FROM JG_TL_002_Employee WHERE id=@Id";
        var parameters = new[]
        {
            new SqlParameter("@Id", id)
        };
        var result = await _dbconnectionSetup.ExecuteQueryAsync(
            query,
            reader => new EmployeeModel
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Name = reader["Name"]?.ToString(),
                Email = reader["Email"]?.ToString(),
                Hire_date = reader["Hire_date"]?.ToString(),
                Manager_id = reader.IsDBNull(reader.GetOrdinal("Manager_id")) ? null : reader.GetInt32(reader.GetOrdinal("Manager_id")),
                Status = reader["Status"]?.ToString()
            },
            parameters);
        return result;
    }
}
