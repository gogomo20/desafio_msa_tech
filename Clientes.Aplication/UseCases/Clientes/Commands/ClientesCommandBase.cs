using MediatR;
using Clientes.Aplication.Responses;
using Clientes.Domain.ValueObjects;

namespace Clientes.Aplication.UseCases.Clientes.Commands;

public class ClientesCommandBase : IRequest<GenericResponse<long>>
{
    public string? NomeFantasia { get; set; }
    public string? RazaoSocial { get; set; }
    public string? Cnpj { get; set; }
    public bool? Ativo { get; set; } = true;
}