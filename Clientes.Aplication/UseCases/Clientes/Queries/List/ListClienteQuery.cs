using AutoMapper;
using MediatR;
using Clientes.Aplication.DefaultRequest;
using Clientes.Aplication.Responses;
using Clientes.Domain.Basis;
using Clientes.Domain.Entities;
using Clientes.Domain.ValueObjects;
using Clientes.Persistense.Persistense.Repository;
using Clientes.Aplication.UseCases.Clientes.Responses;

namespace Clientes.Aplication.UseCases.Clientes.Queries.List;

public class ListClienteQuery : DefaultQueryRequest<DefaultApiResponse<ICollection<ClienteResponse>>>
{
    public long? FiltroId { get; set; }
    public string? FiltroRasaoSocial { get; set; }
    public string? FiltrosNomeFantasia { get; set; }
    public string? FiltroCnpj { get; set; }

    public class
        ListClienteQueryHandler : IRequestHandler<ListClienteQuery, DefaultApiResponse<ICollection<ClienteResponse>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ListClienteQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<DefaultApiResponse<ICollection<ClienteResponse>>> Handle(ListClienteQuery query,
            CancellationToken cancellationToken)
        {
            var filtro = new Filter<Cliente>();
            if (query.FiltroId.HasValue)
                filtro.And(x => x.Id == query.FiltroId);
            if (!string.IsNullOrEmpty(query.FiltrosNomeFantasia))
                filtro.And(x => x.NomeFantasia.Contains(query.FiltrosNomeFantasia));
            if (!string.IsNullOrEmpty(query.FiltroRasaoSocial))
                filtro.And(x => x.RazaoSocial.Contains(query.FiltroRasaoSocial));
            if (!string.IsNullOrEmpty(query.FiltroCnpj) && Cnpj.CnpjEhValido(query.FiltroCnpj))
                filtro.And(x => x.Cnpj.Value == query.FiltroCnpj);
            _unitOfWork.BeginTransaction();
            var consulta = await _unitOfWork.ClienteRepository.ListAsync(
                filtros: filtro.BuildExpression(),
                ordernarPor: query.OrdenarPor,
                crescente: query.Crescente,
                pagina: query.Pagina,
                quantidade: query.Quantidade,
                cancellationToken: cancellationToken
            );
            var clientes = _mapper.Map<ICollection<ClienteResponse>>(consulta.Registros);
            return new DefaultApiResponse<ICollection<ClienteResponse>>()
            {
                Registros = clientes,
                Paginas = consulta.TotalPaginas,
                TotalDeRegistros = consulta.TotalRegistros,
                PaginaAtual = consulta.Pagina,
                ProximaPagina = query.Pagina < consulta.TotalPaginas ? query.Pagina + 1 : null,
                PaginaAnterior = query.Pagina > 1 ? query.Pagina - 1 : null,
                Message = "Clientes listados com sucesso!"
            };
            
        }
    }
}