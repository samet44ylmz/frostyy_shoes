using System.Text.Json;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using TS.Result;

namespace MuratYilmaz.Web.Middlewares // Namespace'i MVC proje adına göre güncelle
{
    public class ExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            // 1. Eğer istek bir API/AJAX isteği ise JSON dönmeye devam edelim
            if (httpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest" ||
                httpContext.Request.Path.StartsWithSegments("/api"))
            {
                Result<string> errorResult;
                httpContext.Response.ContentType = "application/json";
                httpContext.Response.StatusCode = exception is ValidationException ? 403 : 500;

                if (exception is ValidationException validationException)
                {
                    errorResult = Result<string>.Failure(403, validationException.Errors.Select(s => s.ErrorMessage).ToList());
                }
                else
                {
                    errorResult = Result<string>.Failure(exception.Message);
                }

                await httpContext.Response.WriteAsync(JsonSerializer.Serialize(errorResult), cancellationToken);
                return true;
            }

            return false;
        }
    }
}