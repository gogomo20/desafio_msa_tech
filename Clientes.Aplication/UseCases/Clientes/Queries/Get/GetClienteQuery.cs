using AutoMapper;
using Clientes.Aplication.Responses;
using Clientes.Persistense.Persistense.Repository;
using MediatR;
using Clientes.Aplication.UseCases.Clientes.Responses;

namespace Clientes.Aplication.UseCases.Clientes.Queries.Get;

public class GetClienteQuery : IRequest<GenericResponse<ClienteResponse>>
{
    public long Id { get; set; }
    public class GetClienteQueryHandler : IRequestHandler<GetClienteQuery, GenericResponse<ClienteResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetClienteQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<GenericResponse<ClienteResponse>> Handle(GetClienteQuery query,
            CancellationToken cancellationToken)
        {
            var resposne = new GenericResponse<ClienteResponse>();
            try
            {
                var cliente = _unitOfWork.ClienteRepository.Get(query.Id);
                if(cliente == null)
                    throw new KeyNotFoundException("O cliente informado não existe");
                resposne.Data = _mapper.Map<ClienteResponse>(cliente);
                resposne.Message = "Cliente consultado com sucesso!";
            }
            catch (Exception e)
            {
                switch (e)
                {
                    case KeyNotFoundException:
                        throw;
                    default:
                        resposne.Errors = ["Um erro ocorreu ao realizar a consulta do cliente!"];
                        break;
                }
            }
            return resposne;
        }
    }
}