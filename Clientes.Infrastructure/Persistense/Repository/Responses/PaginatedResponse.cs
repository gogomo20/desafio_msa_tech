namespace Clientes.Persistense.Persistense.Repository.Responses;

public class PaginatedResponse<T>
{
    public int Pagina { get; set; }
    public int TotalPaginas { get; set; }
    public int TotalRegistros { get; set; }
    public List<T> Registros { get; set; }
}