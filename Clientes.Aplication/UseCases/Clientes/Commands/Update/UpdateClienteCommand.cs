using System.Text.Json.Serialization;
using AutoMapper;
using MediatR;
using Clientes.Aplication.Responses;
using Clientes.Persistense.Persistense.Repository;

namespace Clientes.Aplication.UseCases.Clientes.Commands.Update;

public class UpdateClienteCommand : ClientesCommandBase
{
    [JsonIgnore]
    public long Id { get; set; }

    public class UpdateClietenCommandHandler : IRequestHandler<UpdateClienteCommand, GenericResponse<long>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public UpdateClietenCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;

        }

        public async Task<GenericResponse<long>> Handle(UpdateClienteCommand request,
            CancellationToken cancellationToken)
        {
            var response = new GenericResponse<long>();
            try
            {
                _unitOfWork.BeginTransaction();
                var cliente = _unitOfWork.ClienteRepository.Get(request.Id);
                if (cliente == null)
                {
                    throw new KeyNotFoundException("O cliente informado não existe");
                }
                cliente = _mapper.Map(request, cliente);
                await _unitOfWork.ClienteRepository.UpdateAsync(cliente);
                await _unitOfWork.CommitAsync();
                response.Data = cliente.Id;
                response.Message = "Cliente atualizado com sucesso!";
            }
            catch (Exception e)
            {
                switch (e)
                {
                    case KeyNotFoundException:
                        throw;
                    default:
                        response.Errors = ["Um erro ocorreu ao realizar a atualização do cliente!"];
                        break;
                }
            }
            return response;
        }
    }
}