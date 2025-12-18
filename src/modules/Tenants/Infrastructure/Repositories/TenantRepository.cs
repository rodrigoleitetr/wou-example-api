using Tenants.Domain.Entities;

namespace Tenants.Infrastructure.Repositories;

public class TenantRepository : ITenantRepository
{
    // TODO: Injetar DbContext ou outra implementação de acesso a dados
    // NOTA: Este repositório deve usar um banco de dados "master" compartilhado
    // onde todos os tenants são armazenados

    public Task<Tenant?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        // TODO: Implementar acesso ao banco de dados master
        throw new NotImplementedException();
    }

    public Task<Tenant?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        // TODO: Implementar acesso ao banco de dados master
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Tenant>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        // TODO: Implementar acesso ao banco de dados master
        throw new NotImplementedException();
    }

    public Task<Tenant> CreateAsync(Tenant tenant, CancellationToken cancellationToken = default)
    {
        // TODO: Implementar acesso ao banco de dados master
        throw new NotImplementedException();
    }

    public Task<Tenant> UpdateAsync(Tenant tenant, CancellationToken cancellationToken = default)
    {
        // TODO: Implementar acesso ao banco de dados master
        throw new NotImplementedException();
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        // TODO: Implementar acesso ao banco de dados master
        throw new NotImplementedException();
    }
}

