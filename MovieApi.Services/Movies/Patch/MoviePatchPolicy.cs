using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using MovieApi.Core.DTOs.Movies.Patch;

namespace MovieApi.Services.Movies.Patch;

internal static class MoviePatchPolicy
{
    private static readonly HashSet<string> Paths = new(StringComparer.Ordinal)
    {
        "/title", "/year", "/genreId", "/duration",
        "/details/synopsis", "/details/language", "/details/budget"
    };
    private static readonly HashSet<string> Operations = new(StringComparer.Ordinal)
    {
        "add", "remove", "replace", "move", "copy", "test"
    };

    public static string? Validate(JsonPatchDocument<MoviePatchDto>? patch)
    {
        if (patch is null || patch.Operations.Count is < 1 or > 32)
            return "A patch must contain between 1 and 32 operations.";
        foreach (var operation in patch.Operations)
        {
            if (operation is null || !Operations.Contains(operation.op ?? ""))
                return "Unsupported patch operation.";
            if (!Paths.Contains(operation.path ?? ""))
                return $"Path '{operation.path}' is not editable.";
            if (operation.op is "move" or "copy" && !Paths.Contains(operation.from ?? ""))
                return $"Source path '{operation.from}' is not editable.";
        }
        return null;
    }
}