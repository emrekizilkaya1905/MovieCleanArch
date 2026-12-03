namespace MovieApi.Core.Common;

public class BaseEntity<TId>
{
    public TId Id { get; set; } = default!;
}

