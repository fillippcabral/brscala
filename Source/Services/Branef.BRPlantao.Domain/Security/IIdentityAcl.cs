using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Branef.BRPlantao.Domain.Security
{
    public interface IIdentityAcl
    {
        Task<bool> HasRealmRoleAsync(Guid userId, string role);
        Task<bool> HasClientRoleAsync(Guid userId, string clientId, string role);

        /// Se quiser validar escopo por tenant (mock hoje, real amanhã)
        Task<bool> ShareAnyTenantAsync(Guid userA, Guid userB);

        Task<List<Guid>> ListUserIdsInRoleAsync(Guid tenantId, string role);



    }

}
