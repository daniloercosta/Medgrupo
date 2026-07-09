using Medgrupo.Contacts.Domain.Exceptions;
using System.Net;
using System.Text.Json;

namespace Medgrupo.Contacts.Api.Middlewares;

public class MiddlewareTratamentoExcecao
{
    private readonly RequestDelegate _next;
    private readonly ILogger<MiddlewareTratamentoExcecao> _logger;

    public MiddlewareTratamentoExcecao(RequestDelegate next, ILogger<MiddlewareTratamentoExcecao> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ExcecaoDominio ex)
        {
            await WriteErrorAsync(context, HttpStatusCode.BadRequest, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro inesperado ao processar a requisicao.");
            await WriteErrorAsync(context, HttpStatusCode.InternalServerError, "Erro interno no servidor.");
        }
    }

    private static async Task WriteErrorAsync(HttpContext context, HttpStatusCode statusCode, string message)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var payload = JsonSerializer.Serialize(new
        {
            mensagem = message
        });

        await context.Response.WriteAsync(payload);
    }
}
