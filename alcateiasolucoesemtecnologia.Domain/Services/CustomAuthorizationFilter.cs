using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace alcateiasolucoesemtecnologia.Domain.Services
{

    public class CustomAuthorizationFilter : IAuthorizationFilter
    {
        private readonly string _role;
      
        public CustomAuthorizationFilter(string role)
        {
            _role = role;
        }
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var user = context.HttpContext.User;

            if (!user.Identity.IsAuthenticated)
            {
                context.Result = new JsonResult(new { message = "Usuário não autenticado" }) {

                    StatusCode = StatusCodes.Status401Unauthorized

                };
                return;

            }

            if (!user.Identity.IsAuthenticated)
            {
                context.Result = new JsonResult(new { message = "Não encontrado" })
                {

                    StatusCode = StatusCodes.Status404NotFound

                };
                return;

            }
            if (!user.IsInRole(_role))
            {
                context.Result = new JsonResult(new { message = "Acesso negado: Perfil não autorizado." })
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
            }


        }
    }
}
