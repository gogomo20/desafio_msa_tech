using FluentValidation;
using NHibernate.Linq;
using Clientes.Aplication.Utils;
using Clientes.Domain.ValueObjects;
using Clientes.Persistense.Persistense.Repository;

namespace Clientes.Aplication.UseCases.Clientes.Commands.Update;

public class UpdateClienteCommandValidation : AbstractValidator<UpdateClienteCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateClienteCommandValidation(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("O Id é obrigatório");
        RuleFor(x => x.NomeFantasia)
            .NotEmpty().WithMessage("O nome fantasia é obrigatório");
        RuleFor(x => x.RazaoSocial)
            .NotEmpty().WithMessage("A razão social é obrigatória");
        RuleFor(x => x.Cnpj)
            .NotEmpty().WithMessage("O CNPJ é obrigatório")
            .Must(CnpjEhValido).WithMessage("O CNPJ informado é inválido");
        RuleFor(x => x.Ativo)
            .NotEmpty().WithMessage("O ativo é obrigatório");
        When(x => !string.IsNullOrEmpty(x.Cnpj) && CnpjEhValido(x.Cnpj), () =>
        {
            RuleFor(x => x.Cnpj)
                .MustAsync(CnpjJaCadastrado).WithMessage("O CNPJ informado já está cadastrado");
        });
    }

    public async Task<bool> CnpjJaCadastrado(UpdateClienteCommand command, string? cnpj,
        CancellationToken cancellationToken)
    {
        var cnpjObject = new Cnpj(cnpj);
        var result = !await _unitOfWork.ClienteRepository.Query()
            .AnyAsync(x => x.Id != command.Id && x.Cnpj.Value == cnpjObject.Value);
        return result;
    }
    private bool CnpjEhValido(string? cnpj)
    {
        if (cnpj == null)
            return false;
        return Cnpj.CnpjEhValido(cnpj.SomenteNumeros());
    }
}