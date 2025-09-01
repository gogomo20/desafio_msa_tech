using Clientes.Aplication.UseCases.Clientes.Queries.Get;
using Clientes.Domain.Entities;
using Clientes.Domain.ValueObjects;
using Clientes.Persistense.Persistense.Repository;
using Clientes.Test.Helpers;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Clientes.Test.UseCases.Clientes.Queries.Get;

public class GetClienteQueryTest
{
    private readonly IMediator _mediator;
    private readonly Cliente _clienteInserido;

    public GetClienteQueryTest()
    {
        var provider = ApplicationHost.CreateServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
        var uow = provider.GetRequiredService<IUnitOfWork>();
        _clienteInserido = new Cliente
        {
            Id = 1,
            NomeFantasia = "Teste Cliente",
            RazaoSocial = "Teste Cliente",
            Cnpj = new Cnpj("90.861.854/0001-55"),
            Ativo = true
        };
        uow.BeginTransaction();
        uow.ClienteRepository.Create(_clienteInserido);
        uow.Commit();
    }
    [Fact]
    public async Task Consulta_cliente_retorna_sucesso()
    {
        //Arrange
        var query = new GetClienteQuery
        {
            Id = 1
        };
        //Act
        var result = await _mediator.Send(query);
        var clienteConsultado = result.Data;
        //Assert
        Assert.True(result.Success);
        Assert.NotNull(clienteConsultado);
        Assert.Equal(clienteConsultado.Id, _clienteInserido.Id);
        Assert.Equal(clienteConsultado.NomeFantasia, _clienteInserido.NomeFantasia);
        Assert.Equal(clienteConsultado.RazaoSocial, _clienteInserido.RazaoSocial);
        Assert.Equal(clienteConsultado.Cnpj, _clienteInserido.Cnpj.ToString());
        Assert.Equal(clienteConsultado.Ativo, _clienteInserido.Ativo);    
    }

    [Fact]
    public async Task Deve_Dispara_Exeption_Para_Cliente_Inexistente()
    {
        //Arrange
        var query = new GetClienteQuery
        {
            Id = 9999
        };
        //Assert
        var exeption = await Assert.ThrowsAsync<KeyNotFoundException>(() => _mediator.Send(query));
        Assert.Equal(exeption.Message, "O cliente informado não existe");
    }
}