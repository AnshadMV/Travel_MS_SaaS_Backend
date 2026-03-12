using CoreService.Application.DTOs.GeneralDto.CoreService.Application.DTOs;
using Microsoft.Data.SqlClient;
using System.Text.Json;

public class GlobalExceptionMiddleware(
    RequestDelegate next,
    ILogger<GlobalExceptionMiddleware> logger)
{
    private readonly RequestDelegate _next = next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger = logger;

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

    // ❌ REMOVE static
    private async Task HandleExceptionAsync(
        HttpContext context,
        Exception exception)
    {
        context.Response.ContentType = "application/json";

        GeneralResponseDto<object> response;

        switch (exception)
        {
            case UnauthorizedAccessException:
                context.Response.StatusCode = 401;
                response = GeneralResponseDto<object>.Failure(
                    401,
                    exception.Message);
                break;

            case ArgumentException:
                context.Response.StatusCode = 400;
                response = GeneralResponseDto<object>.Failure(
                    400,
                    exception.Message);
                break;

            //case SqlException:
            //    context.Response.StatusCode = 400;
            //    response = GeneralResponseDto<object>.Failure(
            //        400,
            //        "Database error");
            //    break;
            case Microsoft.Data.SqlClient.SqlException sqlEx:
                context.Response.StatusCode = 400;
                _logger.LogError(sqlEx, "SQL Exception: {Message}", sqlEx.Message);
                response = GeneralResponseDto<object>.Failure(
                    400,
                    sqlEx.Message);   // ← temporarily show real error
                break;

            default:
                context.Response.StatusCode = 500;

                // 🔥 LOG ONLY HERE FOR UNHANDLED ERRORS
                _logger.LogError(exception, "Unhandled exception occurred");

                response = GeneralResponseDto<object>.Failure(
                    500,
                    "Internal server error");
                break;
        }

        var json = JsonSerializer.Serialize(response);

        await context.Response.WriteAsync(json);
    }
}
