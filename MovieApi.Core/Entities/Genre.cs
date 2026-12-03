using MovieApi.Core.Common;
namespace MovieApi.Core.Entities;
public class Genre : BaseEntity<int>
{
    public string Name { get; set; } = string.Empty;
    public List<Movie> Movies { get; set; } = [];
}