using System.Linq.Expressions;
using Clientes.Domain.Entities;
using Clientes.Persistense.Persistense.Repository.Responses;

namespace Clientes.Persistense.Persistense.Repository;

public interface IRepository<T> where T : class
{
    public void Create(T entity);
    public Task CreateAsync(T entity);
    public T? Get(long id); 
    public Task<T?> GetAsync(long id);
    public void Update(T entity);
    public Task UpdateAsync(T entity);
    public void Delete(T entity);
    public Task DeleteAsync(T entity);

    public PaginatedResponse<T> List(
        Expression<Func<T, bool>>? filtros,
        int pagina = 0,
        int quantidade = 10,
        string? ordernarPor = null,
        bool crescente = true
        );
    public Task<PaginatedResponse<T>> ListAsync(
        Expression<Func<T, bool>>? filtros,
        int pagina = 0,
        int quantidade = 10,
        string? ordernarPor = null,
        bool crescente = true,
        CancellationToken cancellationToken = default
    );

    public IQueryable<T> Query();
    
}