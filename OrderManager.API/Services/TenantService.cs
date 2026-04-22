using OrderManager.Domain.Entities.Interfaces;

namespace OrderManager.API.Services
{
    public class TenantService : ITenantService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TenantService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string GetTenantId()
        {
            var tenantId = _httpContextAccessor.HttpContext?.Request.Headers["X-Tenant-ID"].ToString();

            if (string.IsNullOrEmpty(tenantId))
            {
                throw new Exception("Tenant não identificado!");
            }

            return tenantId;
        }
    }
}
