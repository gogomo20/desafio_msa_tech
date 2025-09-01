using MediatR;
using Clientes.Aplication.UseCases.Clientes.Commands.Update;
using Clientes.Domain.Entities;
using Clientes.Domain.ValueObjects;
using Clientes.Persistense.Persistense.Repository;
using Clientes.Test.Helpers;
using FluentValidation.TestHelper;
using Microsoft.Extensions.DependencyInjection;

namespace Clientes.Test.UseCases.Clientes.Commands.Update;

public class UpdateClienteCommandTest
{
    private readonly IMediator _mediator;
    private readonly UpdateClienteCommandValidation _validation;
    private readonly IUnitOfWork _unitOfWork;


    public UpdateClienteCommandTest()
    {
        var provider = ApplicationHost.CreateServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
        _unitOfWork = provider.GetRequiredService<IUnitOfWork>();
        _validation = new UpdateClienteCommandValidation(_unitOfWork);

        var cliente = new Cliente
        {
            Id = 1,
            NomeFantasia = "Teste Cliente",
            RazaoSocial = "Teste Cliente",
            Cnpj = new Cnpj("90.861.854/0001-55"),
            Ativo = true
        };
        var clienteSecundario = new Cliente
        {
            Id = 2,
            NomeFantasia = "Teste Cliente",
            RazaoSocial = "Teste Cliente",
            Cnpj = new Cnpj("17.671.760/0001-23"),
            Ativo = true
        };
        _unitOfWork.BeginTransaction();
        _unitOfWork.ClienteRepository.Create(cliente);
        _unitOfWork.ClienteRepository.Create(clienteSecundario);
        _unitOfWork.Commit();
    }

    [Fact]
    public async Task Atualizar_retorna_sucesso()
    {
        //Arrange
        var command = new UpdateClienteCommand
        {
            Id = 1,
            NomeFantasia = "Novo nome fantasia",
            RazaoSocial = "Novo nome social",
            Cnpj = "68.161.609/0001-86",
            Ativo = false
        };
        var cnpj = new Cnpj(command.Cnpj);
        //Act
        var validationResult = await _validation.TestValidateAsync(command);
        var response = await _mediator.Send(command);
        var novoValor = await _unitOfWork.ClienteRepository.GetAsync(command.Id);
        //Assert
        Assert.True(response.Success);
        Assert.NotNull(novoValor);
        Assert.Equal(command.NomeFantasia, novoValor.NomeFantasia);
        Assert.Equal(command.RazaoSocial, novoValor.RazaoSocial);
        Assert.True(novoValor.Cnpj.Value == cnpj.Value);
        Assert.Equal(command.Ativo, novoValor.Ativo);
        validationResult.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task Deve_possuir_nome_fantasia()
    {
        //Arrange
        var command = new UpdateClienteCommand
        {
            Id = 1,
            NomeFantasia = null,
            RazaoSocial = "Teste nome fantasian vazio",
            Cnpj = "68.161.609/0001-86",
            Ativo = false
        };
        //Act
        var validationResult = await _validation.TestValidateAsync(command);
        //Assert
        validationResult.ShouldHaveValidationErrorFor(x => x.NomeFantasia)
            .WithErrorMessage("O nome fantasia é obrigatório");
    }

    [Fact]
    public async Task Deve_possuir_Razao_Social()
    {
        //Arrange
        var command = new UpdateClienteCommand
        {
            Id = 1,
            NomeFantasia = "Teste nome razao social vazio",
            RazaoSocial = null,
            Cnpj = "68.161.609/0001-86",
            Ativo = false
        };
        //Act
        var validationResult = await _validation.TestValidateAsync(command);
        //Assert
        validationResult.ShouldHaveValidationErrorFor(x => x.RazaoSocial)
            .WithErrorMessage("A razão social é obrigatória");
    }

    [Fact]
    public async Task Deve_possuir_Cnpj()
    {
        //Arrange
        var command = new UpdateClienteCommand
        {
            Id = 1,
            NomeFantasia = "Teste cnpj vazio",
            RazaoSocial = "Teste cnpj vazio",
            Cnpj = null,
            Ativo = false
        };
        //Act
        var validationResult = await _validation.TestValidateAsync(command);
        //Assert
        validationResult.ShouldHaveValidationErrorFor(x => x.Cnpj)
            .WithErrorMessage("O CNPJ é obrigatório");
    }

    [Fact]
    public async Task Deve_possuir_cnpj_valido()
    {
        //Arrange
        var command = new UpdateClienteCommand
        {
            Id = 1,
            NomeFantasia = null,
            RazaoSocial = "Teste nome fantasian vazio",
            Cnpj = "1231231321",
            Ativo = false
        };
        //Act
        var validationResult = await _validation.TestValidateAsync(command);
        //Assert
        validationResult.ShouldHaveValidationErrorFor(x => x.Cnpj)
            .WithErrorMessage("O CNPJ informado é inválido");
    }

    [Fact]
    public async Task Nao_Deve_Possuir_Cnpj_duplicado()
    {
        var command = new UpdateClienteCommand
        {
            Id = 1,
            NomeFantasia = "Teste cnpj duplicado",
            RazaoSocial = "Teste cnpj duplicado",
            Cnpj = "17.671.760/0001-23", // Cnpj do cliente secundario
            Ativo = false
        };
        //Act
        var validationResult = await _validation.TestValidateAsync(command);
        //Assert
        validationResult.ShouldHaveValidationErrorFor(x => x.Cnpj)
            .WithErrorMessage("O CNPJ informado já está cadastrado");
    }

    [Fact]
    public async Task Deve_possuir_Ativo()
    {
        //Arrange
        var command = new UpdateClienteCommand
        {
            Id = 1,
            NomeFantasia = "Teste ativo vazio",
            RazaoSocial = "Teste ativo vazio",
            Cnpj = "17.671.760/0001-23", // Cnpj do cliente secundario
            Ativo = null
        };
        //Act
        var validationResult = await _validation.TestValidateAsync(command);
        //Assert
        validationResult.ShouldHaveValidationErrorFor(x => x.Ativo)
            .WithErrorMessage("O ativo é obrigatório");
    }

    [Fact]
    public async Task Deve_Lancar_Exeption_Quando_Id_Nao_Existir()
    {
        //Arrange
        var command = new UpdateClienteCommand
        {
            Id = 999,
            NomeFantasia = "Teste id inexistente",
            RazaoSocial = "Teste id inexistente",
            Cnpj = "17.671.760/0001-23", // Cnpj do cliente secundario
            Ativo = null
        };
        //Assert
        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(() => _mediator.Send(command));
        Assert.Equal(exception.Message, "O cliente informado não existe");
    }
}