using Microsoft.AspNetCore.Mvc;

namespace fourfit.Domain.Services
{
    public class CustomAuthorizationFilterAttribute : TypeFilterAttribute
    {
        public CustomAuthorizationFilterAttribute(string role) : base(typeof(CustomAuthorizationFilter))
        {
            Arguments = new object[] { role };
        }
    }

}