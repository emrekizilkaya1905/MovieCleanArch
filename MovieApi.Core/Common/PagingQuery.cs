using System.ComponentModel.DataAnnotations;
namespace MovieApi.Core.Common;
public class PagingQuery
{
    private int pageSize = 10;
    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;
    [Range(1, 100)]
    public int PageSize
    {
        get => pageSize;
        set => pageSize = Math.Min(value, 100);
    }
}