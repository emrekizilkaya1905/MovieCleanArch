using System.Net;
using System.Text.Json.Serialization;

namespace MovieApi.Services;

public class ServiceResult<T>
{
    public T? Data { get; set; }
    public List<string>? ErrorMessages { get; set; }

    [JsonIgnore]
    public bool IsSuccess => ErrorMessages is null || ErrorMessages.Count == 0;

    [JsonIgnore]
    public bool IsFail => !IsSuccess;

    [JsonIgnore]
    public HttpStatusCode Status { get; set; }

    [JsonIgnore]
    public string? UrlAsCreated { get; set; }

    public static ServiceResult<T> Success(T data, HttpStatusCode status = HttpStatusCode.OK) => new()
    {
        Data = data,
        Status = status
    };

    public static ServiceResult<T> SuccessAsCreated(T data, string urlAsCreated) => new()
    {
        Data = data,
        Status = HttpStatusCode.Created,
        UrlAsCreated = urlAsCreated
    };

    public static ServiceResult<T> Fail(List<string> errorMessages, HttpStatusCode status = HttpStatusCode.BadRequest) => new()
    {
        ErrorMessages = errorMessages,
        Status = status
    };

    public static ServiceResult<T> Fail(string errorMessage, HttpStatusCode status = HttpStatusCode.BadRequest) =>
        Fail([errorMessage], status);
}

public class ServiceResult
{
    public List<string>? ErrorMessages { get; set; }

    [JsonIgnore]
    public bool IsSuccess => ErrorMessages is null || ErrorMessages.Count == 0;

    [JsonIgnore]
    public bool IsFail => !IsSuccess;

    [JsonIgnore]
    public HttpStatusCode Status { get; set; }

    public static ServiceResult Success(HttpStatusCode status = HttpStatusCode.OK) => new()
    {
        Status = status
    };

    public static ServiceResult Fail(List<string> errorMessages, HttpStatusCode status = HttpStatusCode.BadRequest) => new()
    {
        ErrorMessages = errorMessages,
        Status = status
    };

    public static ServiceResult Fail(string errorMessage, HttpStatusCode status = HttpStatusCode.BadRequest) =>
        Fail([errorMessage], status);
}

