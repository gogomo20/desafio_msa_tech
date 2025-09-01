using MediatR;
using Clientes.Aplication.Responses;
using Clientes.Persistense.Persistense.Repository;

namespace Clientes.Aplication.UseCases.Clientes.Commands.Delete;

public class DeleteClienteCommand : IRequest<GenericResponseNoData>
{
    public long Id { get; set; }

    public class DeleteClienteCommandHandler : IRequestHandler<DeleteClienteCommand, GenericResponseNoData>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteClienteCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<GenericResponseNoData> Handle(DeleteClienteCommand request,
            CancellationToken cancellationToken)
        {
            var response = new GenericResponseNoData();
            try
            {
                _unitOfWork.BeginTransaction();
                var cliente = await _unitOfWork.ClienteRepository.GetAsync(request.Id);
                if (cliente == null)
                {
                    throw new KeyNotFoundException("O cliente informado não existe");
                }

                await _unitOfWork.ClienteRepository.DeleteAsync(cliente);
                await _unitOfWork.CommitAsync();
                response.Message = "Cliente deletado com sucesso!";
            }
            catch (Exception e)
            {
                switch (e)
                {
                    case KeyNotFoundException:
                        throw;
                    default:
                        response.Errors = ["Um erro ocorreu ao realizar a exclusão do cliente!"];
                        break;
                }
            }

            return response;
        }
    }
}