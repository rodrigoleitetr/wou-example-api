using Shared.Infrastructure.Tenant;
using Users.Domain.Entities;

namespace Users.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IDbContextProvider _dbContextProvider;

    public UserRepository(IDbContextProvider dbContextProvider)
    {
        _dbContextProvider = dbContextProvider;
    }

    // TODO: Injetar DbContext usando a connection string do tenant atual
    // O DbContext deve ser criado usando _dbContextProvider.GetConnectionStringAsync()

    public Task<IEnumerable<User>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        // TODO: Implementar acesso ao banco de dados
        throw new NotImplementedException();
    }

    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        // TODO: Implementar acesso ao banco de dados
        throw new NotImplementedException();
    }

    public Task<User> CreateAsync(User user, CancellationToken cancellationToken = default)
    {
        // TODO: Implementar acesso ao banco de dados
        throw new NotImplementedException();
    }

    public Task<User> UpdateAsync(User user, CancellationToken cancellationToken = default)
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

