
namespace BookStore.Infrastructure.Responses;

public class ApiResponse<T>
{
    public T? Data { get; set; }
    public string? Message { get; set; }
    public string? ErrorCode { get; set; }
    public IEnumerable<string>? ValidationErrors { get; set; }

    public static ApiResponse<T> SuccessResponse(T data, string? message = null)
        => new ApiResponse<T> { Data = data, Message = message };

    public static ApiResponse<T> ConflictResponse(string message)
        => new ApiResponse<T> { Message = message, ErrorCode = "CONFLICT" };

    public static ApiResponse<T> ValidationErrorResponse(IEnumerable<string> errors)
        => new ApiResponse<T> { ValidationErrors = errors, ErrorCode = "VALIDATION_ERROR" };

    public static ApiResponse<T> ErrorResponse(string message, string? errorCode = null)
        => new ApiResponse<T> { Message = message, ErrorCode = errorCode };

    public static object NotFoundResponse(string v)
        => new ApiResponse<T> { Message = v, ErrorCode = "NOT_FOUND" };
}

