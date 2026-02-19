using System;
using Microsoft.Data.SqlClient;

namespace MyFirstAPI.Data;

public class DBConnectionSetup
{
    private readonly string _connectionString;

    public DBConnectionSetup(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string is missing.");
    }

    public async Task<List<T>> ExecuteQueryAsync<T>(
        string query,
        Func<SqlDataReader, T> mapFunction,
        SqlParameter[]? parameters = null
    )
    {
        var result = new List<T>();

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(query, connection);

        if (parameters != null)
        {
            command.Parameters.AddRange(parameters);
        }

        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            result.Add(mapFunction(reader));
        }

        return result;
    }

    public async Task<int> ExecuteNonQueryAsync(
    string query,
    Dictionary<string, object?>? parameters = null)
    {
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(query, connection);

        if (parameters != null)
        {
            foreach (var param in parameters)
            {
                command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
            }
        }
        await connection.OpenAsync();
        return await command.ExecuteNonQueryAsync();
    }

    public async Task<object?> ExecuteScalarAsync(string query)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(query, connection);
        return await command.ExecuteScalarAsync();
    }
}
