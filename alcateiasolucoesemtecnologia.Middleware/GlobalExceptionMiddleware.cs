using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace alcateiasolucoesemtecnologia.Middleware
{
    public class GlobalExceptionMiddleware: IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(ILogger<GlobalExceptionMiddleware> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            _logger.LogError(exception, "Exceção capturada: {Message}", exception.Message);

            int statusCode;
            string title;

            if (exception is BusinessException busEx)
            {
                // Se for uma exceção nossa, usamos o status que definimos nela
                statusCode = busEx.StatusCode;
                title = "Regra de Negócio";
            }
            else
            {
                // Se for um erro desconhecido (Exception genérica), tratamos como 500
                statusCode = StatusCodes.Status500InternalServerError;
                title = "Erro Inesperado";
            }

            // Criamos um objeto padrão do .NET para respostas de erro (RFC 7807)
            var problemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Erro de Servidor",
                Detail = "Ocorreu um erro inesperado. Por favor, tente novamente mais tarde.",
                Instance = httpContext.Request.Path
            };

            httpContext.Response.StatusCode = statusCode;
            httpContext.Response.ContentType = "application/problem+json";

            var json = JsonSerializer.Serialize(problemDetails);
            await httpContext.Response.WriteAsync(json, cancellationToken);

            return true; // Retorna true para indicar que a exceção foi tratada aqui
        }
    }
}
