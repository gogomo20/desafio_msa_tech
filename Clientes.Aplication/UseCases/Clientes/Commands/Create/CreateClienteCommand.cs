using AutoMapper;
using MediatR;
using Clientes.Aplication.Responses;
using Clientes.Domain.Entities;
using Clientes.Persistense.Persistense.Repository;

namespace Clientes.Aplication.UseCases.Clientes.Commands.Create;

public class CreateClienteCommand : ClientesCommandBase
{
    public class CreateClienteCommandHandler : IRequestHandler<CreateClienteCommand, GenericResponse<long>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateClienteCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<GenericResponse<long>> Handle(CreateClienteCommand request,
            CancellationToken cancellationToken)
        {
            var response = new GenericResponse<long>();
            try
            {
                var cliente = _mapper.Map<Cliente>(request);
                _unitOfWork.BeginTransaction();
                await _unitOfWork.ClienteRepository.CreateAsync(cliente);
                await _unitOfWork.CommitAsync();
                response.Data = cliente.Id;
                response.Message = "Cliente criado com sucesso!";
            }
            catch (Exception e)
            {
                response.Errors = ["Um erro ocorreu ao realizar cadastro do cliente!"];
            }

            return response;
        }
    }
}