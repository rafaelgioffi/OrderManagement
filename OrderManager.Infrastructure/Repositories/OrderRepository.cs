using Microsoft.Data.SqlClient;
using OrderManager.Domain.Entities;
using OrderManager.Domain.Entities.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;

namespace OrderManager.Infrastructure.Repositories
{
    public class OrderRepository
    {

    private readonly String _connectionString;
    private readonly ITenantService _tenantService;

    public OrderRepository(IConfiguration config, ITenantService tenantService)
    {
        _connectionString = config.GetConnectionString("DefaultConnection");
        _tenantService = tenantService;
    }

        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            
            var sql = "SELECT * FROM Orders WHERE TenantId = @TenantId";

            return await conn.QueryAsync<Order>(sql, new { TenantId = _tenantService.GetTenantId() });
        }

        public async Task AddAsync(Order order)
        {
            using var conn = new SqlConnection(_connectionString);
            order.TenantId = _tenantService.GetTenantId();

            var sql = "INSERT INTO Orders (Id, Description, Value, CreatedAt, TenantId) VALUES (@Id, @Description, @Value, @CreatedAt, @TenantId)";

            await conn.ExecuteAsync(sql, order);
        }

    }
}
