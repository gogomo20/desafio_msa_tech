using MediatR;

namespace Clientes.Aplication.DefaultRequest;

public class DefaultQueryRequest<TResponse> : IRequest<TResponse>
{
    public string OrdenarPor { get; set; } = "Id";
    public bool Crescente { get; set; } = true;
    public int Pagina { get; set; } = 1;
    public int Quantidade { get; set; } = 10;
}