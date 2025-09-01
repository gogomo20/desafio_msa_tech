namespace Clientes.Domain.Basis;

public class BaseTable
{
    public virtual long Id { get; set; }
    public virtual DateTime? CriadoEm { get; set; }
    public virtual DateTime? AtualizadoEm { get; set; }
    public virtual bool EhDeletado { get; set; } = false;   
}