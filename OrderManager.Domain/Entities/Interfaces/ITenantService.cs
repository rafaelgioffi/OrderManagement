using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderManager.Domain.Entities.Interfaces
{
    public interface ITenantService
    {
        string GetTenantId();
    }
}
