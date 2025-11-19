namespace BookStore.Domain.Common;

public class Result<T>
{
    public bool IsSuccess { get; private set; }
    public T? Data { get; private set; }
    public string? ErrorMessage { get; private set; }
    public List<string> ValidationErrors { get; private set; } = new();
    public string? ErrorCode { get; private set; }

    private Result(bool isSuccess, T? data, string? errorMessage, List<string>? validationErrors = null, string? errorCode = null)
    {
        IsSuccess = isSuccess;
        Data = data;
        ErrorMessage = errorMessage;
        ValidationErrors = validationErrors ?? new List<string>();
        ErrorCode = errorCode;
    }

    public static Result<T> Success(T data) => new(true, data, null);
    public static Result<T> Failure(string errorMessage, string? errorCode = null) => new(false, default, errorMessage, null, errorCode);
    
    public static Result<T> ValidationFailure(List<string> validationErrors, string? errorCode = "VALIDATION_ERROR") 
        => new(false, default, "Validation failed", validationErrors, errorCode);
    
    // Sobrecarga para aceitar array de strings (usado pelos decorators)
    public static Result<T> ValidationFailure(string[] validationErrors, string? errorCode = "VALIDATION_ERROR") 
        => new(false, default, "Validation failed", validationErrors.ToList(), errorCode);
    
    // Alias para compatibilidade com decorators
    public static Result<T> ValidationError(string[] validationErrors, string? errorCode = "VALIDATION_ERROR") 
        => ValidationFailure(validationErrors, errorCode);
    
    public static Result<T> ValidationError(List<string> validationErrors, string? errorCode = "VALIDATION_ERROR") 
        => ValidationFailure(validationErrors, errorCode);
    
    public static Result<T> NotFound(string? message = null, string? errorCode = "NOT_FOUND") 
        => new(false, default, message ?? "Resource not found", null, errorCode);
    
    public static Result<T> Conflict(string? message = null, string? errorCode = "CONFLICT") 
        => new(false, default, message ?? "Resource conflict", null, errorCode);
}

public class Result
{
    public bool IsSuccess { get; private set; }
    public string? ErrorMessage { get; private set; }
    public List<string> ValidationErrors { get; private set; } = new();
    public string? ErrorCode { get; private set; }

    private Result(bool isSuccess, string? errorMessage, List<string>? validationErrors = null, string? errorCode = null)
    {
        IsSuccess = isSuccess;
        ErrorMessage = errorMessage;
        ValidationErrors = validationErrors ?? new List<string>();
        ErrorCode = errorCode;
    }

    public static Result Success() => new(true, null);
    public static Result Failure(string errorMessage, string? errorCode = null) => new(false, errorMessage, null, errorCode);
    
    public static Result ValidationFailure(List<string> validationErrors, string? errorCode = "VALIDATION_ERROR") 
        => new(false, "Validation failed", validationErrors, errorCode);
    
    // Sobrecarga para aceitar array de strings (usado pelos decorators)
    public static Result ValidationFailure(string[] validationErrors, string? errorCode = "VALIDATION_ERROR") 
        => new(false, "Validation failed", validationErrors.ToList(), errorCode);
    
    // Alias para compatibilidade com decorators
    public static Result ValidationError(string[] validationErrors, string? errorCode = "VALIDATION_ERROR") 
        => ValidationFailure(validationErrors, errorCode);
    
    public static Result ValidationError(List<string> validationErrors, string? errorCode = "VALIDATION_ERROR") 
        => ValidationFailure(validationErrors, errorCode);
    
    public static Result NotFound(string? message = null, string? errorCode = "NOT_FOUND") 
        => new(false, message ?? "Resource not found", null, errorCode);
    
    public static Result Conflict(string? message = null, string? errorCode = "CONFLICT") 
        => new(false, message ?? "Resource conflict", null, errorCode);
}