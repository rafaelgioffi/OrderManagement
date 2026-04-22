using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using OrderManager.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderManager.Infrastructure.Repositories
{
    public class AuditRepository
    {
        private readonly IMongoCollection<AuditLog> _collection;

        public AuditRepository(IConfiguration config)
        {
            var client = new MongoClient(config.GetConnectionString("Mongo"));
            var database = client.GetDatabase("OrderAuditDB");
            _collection = database.GetCollection<AuditLog>("Logs");
        }

        public async Task Loggin(string action, string details, string tenantId)
        {
            await _collection.InsertOneAsync(new AuditLog
            {
                Action = action,
                Details = details,
                TenantId = tenantId,
                Timestamp = DateTime.UtcNow
            });
        }
    }

    public class AuditLog
    {
        public Guid Id { get; set; }
        public string Action { get; set; }
        public string Details { get; set; }
        public string TenantId { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
