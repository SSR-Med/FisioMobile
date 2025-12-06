namespace FisioMobile.Core.Dtos;

public class ResponsePaginationDto<T>
{
    public IEnumerable<T> Data { get; set; } = [];
    public bool HasNext { get; set; }
    public bool HasPrevious { get; set; }
    public int TotalRecords { get; set; }
}
