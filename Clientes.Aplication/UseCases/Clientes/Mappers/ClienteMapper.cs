using AutoMapper;
using Clientes.Aplication.UseCases.Clientes.Commands.Create;
using Clientes.Aplication.UseCases.Clientes.Commands.Update;
using Clientes.Aplication.UseCases.Clientes.Responses;
using Clientes.Domain.Entities;

namespace Clientes.Aplication.UseCases.Clientes.Mappers;

public class ClienteMapper : Profile
{
    public ClienteMapper()
    {
        CreateMap<CreateClienteCommand, Cliente>();
        CreateMap<UpdateClienteCommand, Cliente>();
        CreateMap<Cliente, ClienteResponse>();
    }
}