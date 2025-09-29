using System.Data;
using Dapper;
using Warmhouse.DeviceService.Models;

namespace Warmhouse.DeviceService.Repositories;

public interface ISensorsRepository
{
    Task<Device?> GetSensorByIdAsync(int deviceId);
}

public class SensorsRepository : ISensorsRepository
{
    private readonly IDbConnection _connection;

    public SensorsRepository(IDbConnection connection)
    {
        _connection = connection;
    }

    public async Task<Device?> GetSensorByIdAsync(int deviceId)
    {
        const string query = @"
            SELECT * 
            FROM sensors 
            WHERE id = @DeviceId";

        return await _connection.QueryFirstOrDefaultAsync<Device>(query, new { DeviceId = deviceId });
    }
}