using BookStore.Domain.Common;
using BookStore.Infrastructure.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Infrastructure.Controllers;

/// <summary>
/// Classe base para endpoints com métodos auxiliares para tratamento de Result
/// </summary>
[ApiController]
public abstract class BaseEndpoint : ControllerBase
{
    /// <summary>
    /// Converte um Result em uma ActionResult apropriada
    /// </summary>
    protected ActionResult<ApiResponse<T>> ToActionResult<T>(Result<T> result, string? successMessage = null)
    {
        if (result.IsSuccess)
        {
            return Ok(ApiResponse<T>.SuccessResponse(result.Data!, successMessage));
        }

        // Trata erros de validação especificamente
        if (result.ErrorCode == "VALIDATION_ERROR" || result.ValidationErrors?.Any() == true)
        {
            var validationErrors = result.ValidationErrors?.Any() == true
                ? result.ValidationErrors
                : new List<string> { result.ErrorMessage ?? "Validation failed" };

            return BadRequest(ApiResponse<T>.ValidationErrorResponse(validationErrors));
        }

        // Trata outros tipos de erro
        return result.ErrorCode switch
        {
            "CONFLICT" => Conflict(ApiResponse<T>.ConflictResponse(result.ErrorMessage ?? "Conflict occurred")),
            "NOT_FOUND" => NotFound(ApiResponse<T>.NotFoundResponse(result.ErrorMessage ?? "Resource not found")),
            _ => BadRequest(ApiResponse<T>.ErrorResponse(result.ErrorMessage ?? "An error occurred", result.ErrorCode))
        };
    }

    /// <summary>
    /// Converte um Result em um CreatedAtRoute apropriado
    /// </summary>
    protected ActionResult<ApiResponse<T>> ToCreatedAtRouteResult<T>(
        Result<T> result,
        string routeName,
        object routeValues,
        string? successMessage = null)
    {
        if (result.IsSuccess)
        {
            var response = ApiResponse<T>.SuccessResponse(result.Data!, successMessage);
            return CreatedAtRoute(routeName, routeValues, response);
        }

        // Se não foi sucesso, usa o método padrão
        return ToActionResult(result);
    }

    /// <summary>
    /// Retorna um erro 500 Internal Server Error
    /// </summary>
    protected ActionResult<ApiResponse<T>> InternalServerError<T>(string message = "An unexpected error occurred", string errorCode = "INTERNAL_ERROR")
    {
        return StatusCode(
            StatusCodes.Status500InternalServerError,
            ApiResponse<T>.ErrorResponse(message, errorCode));
    }
}
