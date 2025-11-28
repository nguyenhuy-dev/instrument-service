using InstrumentService.Application.Exceptions;
using System.Text.Json;
using System.Text.Json.Serialization;
using ApplicationException=InstrumentService.Application.Exceptions.ApplicationException;
using UnauthorizedAccessException=InstrumentService.Application.Exceptions.UnauthorizedAccessException;
using ValidationException=InstrumentService.Application.Exceptions.ValidationException;

namespace InstrumentService.API.Middleware
{
    public class GlobalExceptionHandlerMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlerMiddleware> logger)
    {
        private static readonly JsonSerializerOptions s_writeOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger = logger;

        private readonly RequestDelegate _next = next;

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext httpContext, Exception ex)
        {
            var statusCode = GetStatusCode(ex);

            var response = new ErrorResponse
            {
                StatusCode = statusCode,
                Message = ex.Message,
                Title = GetTitle(ex),
                Errors = GetErrors(ex)
            };

            WriteLog(ex, response.Errors);

            httpContext.Response.ContentType = "application/json";
            httpContext.Response.StatusCode = statusCode;

            var jsonResponse = JsonSerializer.Serialize(response, s_writeOptions);

            await httpContext.Response.WriteAsync(jsonResponse);
        }

        private void WriteLog(Exception ex, List<ErrorDetail>? errorDetails)
        {
            switch (ex)
            {
                case ValidationException validationException:
                    _logger.LogWarning(validationException, "Validation error: {ValidationErrors}.",
                        string.Join(", ", errorDetails!.Select(e => $"{e.Field}: {e.Messages}"))
                    );
                    break;

                case NotFoundException notFoundException:
                    _logger.LogWarning(notFoundException, "Resource not found.");
                    break;

                case UnauthorizedAccessException unauthorizedAccessException:
                    _logger.LogWarning(unauthorizedAccessException, "Unauthorized access attempt.");
                    break;

                case ForbiddenAccessException forbiddenAccessException:
                    _logger.LogWarning(forbiddenAccessException, "Forbidden access attempt.");
                    break;

                case BadRequestException badRequestException:
                    _logger.LogWarning(badRequestException, "Having bad request.");
                    break;

                default:
                    _logger.LogError(ex, "Unhandled exception: {ExceptionType} - {Message}", ex.GetType().Name, ex.Message);
                    break;
            }
        }

        private static List<ErrorDetail>? GetErrors(Exception ex)
        {
            List<ErrorDetail>? errors = null;

            if (ex is ValidationException validationException)
                errors = validationException.ErrorsDictionary.Select(ed => new ErrorDetail
                    {
                        Field = ed.Key,
                        Messages = ed.Value
                    }
                ).ToList();

            return errors;
        }

        private static string GetTitle(Exception ex)
        {
            return ex switch
            {
                ApplicationException applicationException => applicationException.Title,
                _ => "Server Errror"
            };
        }

        private static int GetStatusCode(Exception ex)
        {
            return ex switch
            {
                UnauthorizedAccessException => StatusCodes.Status401Unauthorized,
                ForbiddenAccessException => StatusCodes.Status403Forbidden,
                BadRequestException => StatusCodes.Status400BadRequest,
                NotFoundException => StatusCodes.Status404NotFound,
                ValidationException => StatusCodes.Status400BadRequest,
                _ => StatusCodes.Status500InternalServerError
            };
        }
    }

    public class ErrorResponse
    {
        public int StatusCode { get; set; }

        public string Message { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public List<ErrorDetail>? Errors { get; set; }
    }

    public class ErrorDetail
    {
        public string Field { get; set; } = default!;

        public string[] Messages { get; set; } = default!;
    }
}
