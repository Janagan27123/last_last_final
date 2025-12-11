namespace DreamLanka.Application.Common;

public class ServiceResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public List<string> Errors { get; set; } = new();

    public static ServiceResponse<T> SuccessResult(T data, string message = "Operation successful")
    {
        return new ServiceResponse<T>
        {
            Success = true,
            Message = message,
            Data = data
        };
    }

    public static ServiceResponse<T> FailureResult(string message, List<string>? errors = null)
    {
        return new ServiceResponse<T>
        {
            Success = false,
            Message = message,
            Errors = errors ?? new List<string>()
        };
    }
}

public class ServiceResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public List<string> Errors { get; set; } = new();

    public static ServiceResponse SuccessResult(string message = "Operation successful")
    {
        return new ServiceResponse
        {
            Success = true,
            Message = message
        };
    }

    public static ServiceResponse FailureResult(string message, List<string>? errors = null)
    {
        return new ServiceResponse
        {
            Success = false,
            Message = message,
            Errors = errors ?? new List<string>()
        };
    }
}


