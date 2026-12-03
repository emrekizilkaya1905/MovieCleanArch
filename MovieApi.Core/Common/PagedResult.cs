namespace MovieApi.Core.Common;
public class PagedResult<T>
{
    public List<T> Items { get; init; } = [];
    public int TotalItems { get; init; }
    public int CurrentPage { get; init; }
    public int TotalPages => (int)Math.Ceiling(TotalItems / (double)PageSize);
    public int PageSize { get; init; }
    public PagedResult<TResult> Map<TResult>(Func<List<T>, List<TResult>> map) => new()
    {
        Items = map(Items), TotalItems = TotalItems,
        CurrentPage = CurrentPage, PageSize = PageSize
    };
}