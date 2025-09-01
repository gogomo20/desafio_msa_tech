namespace Clientes.Aplication.Responses;

public class DefaultApiResponse<T>
{
    public required string Message { get; set; }
    public required T Registros { get; set; }
    public int Paginas { get; set; }
    public int TotalDeRegistros { get; set; }
    public int PaginaAtual { get; set; }
    public int? ProximaPagina { get; set; }
    public int? PaginaAnterior { get; set; }
}