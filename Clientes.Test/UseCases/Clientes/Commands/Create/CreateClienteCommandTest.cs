using Clientes.Test.Helpers;
using FluentValidation.TestHelper;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Clientes.Aplication.UseCases.Clientes.Commands.Create;
using Clientes.Domain.Entities;
using Clientes.Domain.ValueObjects;
using Clientes.Persistense.Persistense.Repository;

namespace Clientes.Test.UseCases.Clientes.Commands.Create;

public class CreateClienteCommandTest
{
    private readonly IMediator _mediator;
    private readonly CreateClienteCommandValidation _validation;

    public CreateClienteCommandTest()
    {
        var provider = ApplicationHost.CreateServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
        var uow = provider.GetRequiredService<IUnitOfWork>();
        _validation = new CreateClienteCommandValidation(uow);
        var cliente = new Cliente
        {
            Id = 1,
            NomeFantasia = "Teste Cliente",
            RazaoSocial = "Teste Cliente",
            Cnpj = new Cnpj("90.861.854/0001-55"),
            Ativo = true
        };
        uow.BeginTransaction();
        uow.ClienteRepository.Create(cliente);
        uow.Commit();
    }

    [Fact]
    public async Task Criar_Retorna_sucesso()
    {
        //Arrange
        var command = new CreateClienteCommand()
        {
            NomeFantasia = "Teste cliente sucesso",
            RazaoSocial = "Teste cliente sucesso",
            Cnpj = "69.271.267/0001-10", // Cnpj válido e diferente do que cadastrado no construtor
            Ativo = true
        };
        //Act
        var validationResult = await _validation.TestValidateAsync(command);
        var result = await _mediator.Send(command);
        //Assert
        Assert.True(result.Success);
        validationResult.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task Deve_Possuir_Nome_Fantasia()
    {
        //Arrange
        var command = new CreateClienteCommand()
        {
            NomeFantasia = null,
            RazaoSocial = "Teste cliente nome fantasia",
            Cnpj = "47.608.990/0001-09", 
            Ativo = true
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
        var command = new CreateClienteCommand()
        {
            NomeFantasia = "Teste cliente razao social",
            RazaoSocial = null,
            Cnpj = "47.608.990/0001-09", 
            Ativo = true
        };
        //Act
        var validationResult = await _validation.TestValidateAsync(command);
        //Assert
        validationResult.ShouldHaveValidationErrorFor(x => x.RazaoSocial)
            .WithErrorMessage("A razão social é obrigatória");
    }

    [Fact]
    public async Task Deve_Possuir_Cnpj()
    {
        //Arrange
        var command = new CreateClienteCommand()
        {
            NomeFantasia = "Teste cliente cnpj vazio",
            RazaoSocial = "Teste cliente cnpj vazio",
            Cnpj = null, 
            Ativo = true
        };
        //Act
        var validationResult = await _validation.TestValidateAsync(command);
        //Assert
        validationResult.ShouldHaveValidationErrorFor(x => x.Cnpj)
            .WithErrorMessage("O CNPJ é obrigatório");
    }

    [Fact]
    public async Task Deve_Possuir_CNPJ_valido()
    {
        //Arrange
        var command = new CreateClienteCommand()
        {
            NomeFantasia = "Teste cliente cnpj valido",
            RazaoSocial = "Teste cliente cnpj valido",
            Cnpj = "12312312323", 
            Ativo = true
        };
        //Act
        var validationResult = await _validation.TestValidateAsync(command);
        //Assert
        validationResult.ShouldHaveValidationErrorFor(x => x.Cnpj)
            .WithErrorMessage("O CNPJ informado é inválido");
    }

    [Fact]
    public async Task Cnpj_nao_deve_ser_duplicado()
    {
        //Arrange
        var command = new CreateClienteCommand()
        {
            NomeFantasia = "Teste cliente cnpj duplicado",
            RazaoSocial = "Teste cliente cnpj duplicado",
            Cnpj = "90.861.854/0001-55", //Mesmo cnpj utilizado no construtor
            Ativo = true
        };
        //Act
        var validationResult = await _validation.TestValidateAsync(command);
        //Assert
        validationResult.ShouldHaveValidationErrorFor(x => x.Cnpj)
            .WithErrorMessage("O CNPJ informado já está cadastrado");
    }

    [Fact]
    public async Task Deve_Possuir_Ativo()
    {
        //Arrange
        var command = new CreateClienteCommand()
        {
            NomeFantasia = "Teste ativo vazio",
            RazaoSocial = "Teste ativo vazio",
            Cnpj = "31.665.166/0001-50",
            Ativo = null
        };
        //Act
        var validationResult = await _validation.TestValidateAsync(command);
        //Assert
        validationResult.ShouldHaveValidationErrorFor(x => x.Ativo)
            .WithErrorMessage("O ativo é obrigatório");
    }
}