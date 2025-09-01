using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using NHibernate;
using NHibernate.Linq;
using Clientes.Domain.Entities;
using Clientes.Persistense.Persistense.Repository.Responses;

namespace Clientes.Persistense.Persistense.Repository.Clientes;

public class ClienteRepository : IClienteRepository
{
    private readonly ISession _session;

    public ClienteRepository(ISession session)
    {
        _session = session;
    }
    public void Create(Cliente entity)
    {
        _session.Save(entity);
    }

    public async Task CreateAsync(Cliente entity)
    {
        await _session.SaveAsync(entity);
    }

    public Cliente? Get(long id)
    {
        var response = _session.Get<Cliente>(id);
        if (response == null)
            return response;
        return response.EhDeletado ? null : response;
    }

    public async Task<Cliente?> GetAsync(long id)
    {
        var response = _session.Get<Cliente>(id);
        if (response == null)
            return response;
        return response.EhDeletado ? null : response;
    }

    public void Update(Cliente entity)
    {
        _session.Update(entity);
    }

    public async Task UpdateAsync(Cliente entity)
    {
        await _session.UpdateAsync(entity);
    }

    public void Delete(Cliente entity)
    {
        entity.EhDeletado = true;
        _session.Update(entity);
    }

    public async Task DeleteAsync(Cliente entity)
    {
        entity.EhDeletado = true;
        await _session.UpdateAsync(entity);
    }

    public PaginatedResponse<Cliente> List(Expression<Func<Cliente, bool>>? filtros, int pagina = 0, int quantidade = 10, string? ordernarPor = null,
        bool crescente = true)
    {
        var query = _session.Query<Cliente>();
        if (filtros != null)
            query = query.Where(filtros).Where(x=> x.EhDeletado == false);
        int total = query.Count();
        if (!string.IsNullOrEmpty(ordernarPor))
        {
            var orderExpression = $"{ordernarPor} {(crescente ? "ascending" : "descending")}";
            query = query.OrderBy(orderExpression);
        }

        if (quantidade > 0)
        {
            query = query.Skip((pagina - 1) * quantidade).Take(quantidade);
        }

        var data = query.ToList();
        return new PaginatedResponse<Cliente>
        {
            Pagina = pagina,
            TotalRegistros = total,
            TotalPaginas = quantidade > 0 ? (int)Math.Ceiling((double)total / quantidade) : 1,
            Registros = data
        };
    }

    public async Task<PaginatedResponse<Cliente>> ListAsync(
        Expression<Func<Cliente, bool>>? filtros,
        int pagina = 0,
        int quantidade = 10,
        string? ordernarPor = null,
        bool crescente = true,
        CancellationToken cancellationToken = default
        )
    {
        var query = _session.Query<Cliente>();

        if (filtros != null)
        {
            query = query.Where(filtros).Where(x => x.EhDeletado == false);
        }

        int total = await query.CountAsync(cancellationToken);

        if (!string.IsNullOrEmpty(ordernarPor))
        {
            var sortExpression = $"{ordernarPor} {(crescente ? "ascending" : "descending" )}";
            query = query.OrderBy(sortExpression);
        }

        if (quantidade > 0)
        {
            query = query.Skip((pagina - 1) * quantidade).Take(quantidade);
        }

        var data = await query.ToListAsync(cancellationToken);
        return new PaginatedResponse<Cliente>
        {
            Pagina = pagina,
            TotalRegistros = total,
            TotalPaginas = quantidade > 0 ? (int)Math.Ceiling((double)total / quantidade) : 1,
            Registros = data
        };
    }

    public IQueryable<Cliente> Query()
    {
        return _session.Query<Cliente>();
    }
}