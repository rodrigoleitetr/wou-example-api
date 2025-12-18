using Users.Domain.Entities;

namespace Users.Infrastructure.Repositories;

public class PermissionRepository : IPermissionRepository
{
    // TODO: Injetar DbContext ou outra implementação de acesso a dados

    public Task<IEnumerable<Permission>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        // TODO: Implementar acesso ao banco de dados
        throw new NotImplementedException();
    }

    public Task<Permission?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        // TODO: Implementar acesso ao banco de dados
        throw new NotImplementedException();
    }

    public Task<Permission> CreateAsync(Permission permission, CancellationToken cancellationToken = default)
    {
        // TODO: Implementar acesso ao banco de dados
        throw new NotImplementedException();
    }

    public Task<Permission> UpdateAsync(Permission permission, CancellationToken cancellationToken = default)
    {
        // TODO: Implementar acesso ao banco de dados
        throw new NotImplementedException();
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        // TODO: Implementar acesso ao banco de dados
        throw new NotImplementedException();
    }

    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        // TODO: Implementar acesso ao banco de dados
        throw new NotImplementedException();
    }
}

