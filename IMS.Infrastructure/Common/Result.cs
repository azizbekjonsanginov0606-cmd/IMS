namespace IMS.Common;

public class Result<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string? Message { get; set; }
    public int StatusCode { get; set; }

    public static Result<T> Ok(T data, string? message = null) => new()
    {
        Success = true,
        Data = data,
        Message = message,
        StatusCode = 200
    };

    public static Result<T> Created(T data) => new()
    {
        Success = true,
        Data = data,
        Message = "Бомуваффақият сохта шуд",
        StatusCode = 201
    };

    public static Result<T> NotFound(string message = "Ёфт нашуд") => new()
    {
        Success = false,
        Message = message,
        StatusCode = 404
    };

    public static Result<T> Fail(string message, int statusCode = 400) => new()
    {
        Success = false,
        Message = message,
        StatusCode = statusCode
    };
}


public class PagedResult<T>
{
    public IEnumerable<T> Items { get; set; } = new List<T>();
    public int TotalCount { get; set; }      
    public int Page { get; set; }          
    public int PageSize { get; set; }   
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    public bool HasNextPage => Page < TotalPages;
    public bool HasPreviousPage => Page > 1;
}
