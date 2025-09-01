using Clientes.Aplication.UseCases.Clientes.Commands.Delete;
using Clientes.Domain.Entities;
using Clientes.Domain.ValueObjects;
using Clientes.Persistense.Persistense.Repository;
using Clientes.Test.Helpers;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Clientes.Test.UseCases.Clientes.Commands.Delete;

public class DeleteClienteCommandTest
{
    private readonly IMediator _mediator;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteClienteCommandTest()
    {
        var provider = ApplicationHost.CreateServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
        _unitOfWork = provider.GetRequiredService<IUnitOfWork>();
        var cliente = new Cliente
        {
            Id = 1,
            NomeFantasia = "Teste Cliente",
            RazaoSocial = "Teste Cliente",
            Cnpj = new Cnpj("90.861.854/0001-55"),
            Ativo = true
        };
        _unitOfWork.BeginTransaction();
        _unitOfWork.ClienteRepository.Create(cliente);
        _unitOfWork.Commit();
    }
    
    [Fact]
    public async Task Deve_Deletar_Cliente()
    {
        //Arrange
        var command = new DeleteClienteCommand()
        {
            Id = 1
        };
        //Act
        var result = await _mediator.Send(command);
        var cliente = await _unitOfWork.ClienteRepository.GetAsync(command.Id);
        //Assert
        Assert.True(result.Success);
        Assert.Null(cliente);
    }

    [Fact]
    public async Task Deve_Disparar_exeption_Para_Cliente_Inexistente()
    {
        //Arrange
        var command = new DeleteClienteCommand()
        {
            Id = 9999
        };
        //Assert
        var exeption = await Assert.ThrowsAsync<KeyNotFoundException>(() => _mediator.Send(command));
        Assert.Equal(exeption.Message, "O cliente informado não existe");
    }
}