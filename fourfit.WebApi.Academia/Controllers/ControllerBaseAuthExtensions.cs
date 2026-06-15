using fourfit.Core.Auth.Contracts;
using fourfit.Core.Auth.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace fourfit.WebApi.Academia.Controllers
{
    internal static class ControllerBaseAuthExtensions
    {
        public static ObjectResult ToAuthError(this ControllerBase controller, AuthException exception)
        {
            var statusCode = exception.Code switch
            {
                AuthErrorCodes.SessionInvalid => StatusCodes.Status401Unauthorized,
                AuthErrorCodes.NoMembership => StatusCodes.Status403Forbidden,
                AuthErrorCodes.ScopeForbidden => StatusCodes.Status403Forbidden,
                AuthErrorCodes.NoContext => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status400BadRequest
            };

            return controller.StatusCode(statusCode, exception.ToResponse());
        }
    }
}
