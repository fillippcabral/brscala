using global::Branef.BRPlantao.Domain.Security;
using Microsoft.Extensions.Configuration;

namespace Branef.BRPlantao.Infrastructure.Services.Security
{
    /// Mock simples que lê roles/tenants de appsettings.json
    public sealed class MockIdentityAcl : IIdentityAcl
    {
        private readonly IConfiguration _cfg;

        public MockIdentityAcl(IConfiguration cfg) => _cfg = cfg;

        public Task<bool> HasRealmRoleAsync(Guid userId, string role)
        {
            // appsettings:  "Rbac:RealmRoles": { "<role>": [ "guid1", "guid2" ] }
            var section = _cfg.GetSection($"Rbac:RealmRoles:{role}")?.Get<string[]>() ?? Array.Empty<string>();
            return Task.FromResult(section.Any(x => Guid.TryParse(x, out var g) && g == userId));
        }

        public Task<bool> HasClientRoleAsync(Guid userId, string clientId, string role)
        {
            // appsettings: "Rbac:ClientRoles": { "<clientId>:<role>": [ "guid1", ... ] }
            var key = $"{clientId}:{role}";
            var section = _cfg.GetSection($"Rbac:ClientRoles:{key}")?.Get<string[]>() ?? Array.Empty<string>();
            return Task.FromResult(section.Any(x => Guid.TryParse(x, out var g) && g == userId));
        }

        public Task<bool> ShareAnyTenantAsync(Guid userA, Guid userB)
        {
            // appsettings:
            // "Rbac:UserTenants": { "userGuid": ["tenantGuid1","tenantGuid2"] }
            var aTenants = ReadTenants(userA);
            var bTenants = ReadTenants(userB);
            var intersect = aTenants.Intersect(bTenants);
            return Task.FromResult(intersect.Any());
        }

        private IEnumerable<Guid> ReadTenants(Guid userId)
        {
            var arr = _cfg.GetSection($"Rbac:UserTenants:{userId}")?.Get<string[]>() ?? Array.Empty<string>();
            foreach (var s in arr)
                if (Guid.TryParse(s, out var g)) yield return g;
        }

        public async Task<List<Guid>> ListUserIdsInRoleAsync(Guid tenantId, string role)
        {
            var ids = new List<Guid>();
            ids.Add(Guid.Parse("e0f6643f-1d77-4953-90f3-ab31a2eb7c1d"));
            ids.Add(Guid.Parse("dcb22814-6837-4e0b-833f-58272aace8cc"));
            return ids;
        }
    }
}
