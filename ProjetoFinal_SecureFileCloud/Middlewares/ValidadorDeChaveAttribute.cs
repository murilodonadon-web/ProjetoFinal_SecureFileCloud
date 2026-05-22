using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

public class ValidadorDeChaveAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        // buscar a chave no header
        var temChave = context.HttpContext.Request.Headers.TryGetValue("Token-Acesso", out var valorDaChave);

        // lógica de verificação da chave e valor
        if (!temChave || valorDaChave != "12345")
        {
            context.Result = new ContentResult()
            {
                StatusCode = 401, // Não autorizado
                Content = "Acesso negado: Token de acesso invalido ou ausente."
            };
            return;
        }
    }
}