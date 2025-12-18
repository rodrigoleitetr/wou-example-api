using Users.Domain.Entities;

namespace Users.Infrastructure.Repositories;

public class RoleRepository : IRoleRepository
{
    // TODO: Injetar DbContext ou outra implementação de acesso a dados

    public Task<IEnumerable<Role>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        // TODO: Implementar acesso ao banco de dados
        throw new NotImplementedException();
    }

    public Task<Role?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        // TODO: Implementar acesso ao banco de dados
        throw new NotImplementedException();
    }

    public Task<Role> CreateAsync(Role role, CancellationToken cancellationToken = default)
    {
        // TODO: Implementar acesso ao banco de dados
        throw new NotImplementedException();
    }

    public Task<Role> UpdateAsync(Role role, CancellationToken cancellationToken = default)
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

