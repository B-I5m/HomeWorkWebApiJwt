using System.Net;

namespace WebApiJwt.Response;

public class Response<T>
{
    public int StatusCode { get; init; }
    public string? Message { get; init; }
    public T? Data { get; init; }

    public Response() { }

    public Response(T data)
    {
        Data = data;
        StatusCode = (int)HttpStatusCode.OK;
    }

    public Response(HttpStatusCode statusCode, string message)
    {
        StatusCode = (int)statusCode;
        Message = message;
    }

    public Response(HttpStatusCode statusCode, IEnumerable<string> messages)
    {
        StatusCode = (int)statusCode;
        Message = string.Join("; ", messages);
    }

    public Response(HttpStatusCode statusCode, string message, T? data)
    {
        StatusCode = (int)statusCode;
        Message = message;
        Data = data;
    }
}