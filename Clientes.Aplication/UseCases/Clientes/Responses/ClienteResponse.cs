namespace Clientes.Aplication.UseCases.Clientes.Responses;

public class ClienteResponse
{
    public long Id { get; set; }
    public string? NomeFantasia { get; set; }
    public string? RazaoSocial { get; set; }
    public string? Cnpj { get; set; }
    public bool? Ativo { get; set; }
}