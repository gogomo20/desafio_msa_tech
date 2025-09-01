using Clientes.Domain.Basis;
using Clientes.Domain.ValueObjects;

namespace Clientes.Domain.Entities;

public class Cliente : BaseTable
{
    public virtual required string NomeFantasia { get; set; }
    public virtual required string RazaoSocial { get; set; }
    public virtual required Cnpj Cnpj { get; set; }
    public virtual required bool Ativo { get; set; } = true;

}