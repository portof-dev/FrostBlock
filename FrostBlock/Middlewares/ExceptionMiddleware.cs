


using System.Text.Json;

namespace FrostBlock.Middlewares;

//!! Envolve toda requisição em um try/cath

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;


    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware>logger)

    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync (HttpContext context)
    {
        try
        {       // deixa a requisição seguir para o Controller
            await _next(context);
        }
        catch (Exception ex)
        {
            
            //*** Detalhes dos logs completos ficam no servidor 
            _logger.LogError(ex, "Erro inesperado na requisição");


            //*** RESPOSTA PARA QUEM CHAMOU A API
            context.Response.StatusCode = 500;
            context.Response.ContentType = "application/json";


            var Response = new
            {
                status = 500, message = "Ocorreu um erro interno no servidor. Tente novamente mais tarde."
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(Response));
        }
    }
}

