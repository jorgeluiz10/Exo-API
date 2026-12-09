using ExoApi.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace ExoApi.Middleware;

/// <summary>Captura exceções não tratadas e devolve respostas padronizadas (ProblemDetails).</summary>
public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (AppException ex)
        {
            await Responder(context, ex.StatusCode, ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro não tratado em {Metodo} {Caminho}", context.Request.Method, context.Request.Path);
            await Responder(context, StatusCodes.Status500InternalServerError,
                "Ocorreu um erro interno. Tente novamente mais tarde.");
        }
    }

    private static async Task Responder(HttpContext context, int status, string detalhe)
    {
        if (context.Response.HasStarted) return;

        context.Response.Clear();
        context.Response.StatusCode = status;
        context.Response.ContentType = "application/problem+json";

        var problema = new ProblemDetails
        {
            Status = status,
            Title = TituloPadrao(status),
            Detail = detalhe,
            Instance = context.Request.Path
        };

        await context.Response.WriteAsJsonAsync(problema);
    }

    private static string TituloPadrao(int status) => status switch
    {
        400 => "Requisição inválida",
        401 => "Não autenticado",
        404 => "Recurso não encontrado",
        409 => "Conflito",
        _ => "Erro interno do servidor"
    };
}
