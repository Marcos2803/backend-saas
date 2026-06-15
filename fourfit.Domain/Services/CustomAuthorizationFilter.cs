using fourfit.Domain.Auth.Session;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace fourfit.Domain.Services
{
    public class CustomAuthorizationFilter : IAuthorizationFilter
    {
        private readonly string _role;
        private readonly ICurrentSessionContextAccessor _currentSessionContextAccessor;

        public CustomAuthorizationFilter(
            ICurrentSessionContextAccessor currentSessionContextAccessor,
            string role)
        {
            _currentSessionContextAccessor = currentSessionContextAccessor;
            _role = role;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var session = _currentSessionContextAccessor.GetCurrent();

            if (!session.IsAuthenticated)
            {
                context.Result = new JsonResult(new { message = "Usuário não autenticado" })
                {
                    StatusCode = StatusCodes.Status401Unauthorized
                };
                return;
            }

            if (!session.HasRole(_role))
            {
                context.Result = new JsonResult(new { message = "Acesso negado: Perfil não autorizado." })
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
            }
        }
    }
}
