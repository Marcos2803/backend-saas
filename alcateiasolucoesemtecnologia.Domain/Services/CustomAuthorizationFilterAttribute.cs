using Microsoft.AspNetCore.Mvc;

namespace alcateiasolucoesemtecnologia.Domain.Services
{
    public class CustomAuthorizationFilterAttribute : TypeFilterAttribute
    {
        public CustomAuthorizationFilterAttribute(string role) : base(typeof(CustomAuthorizationFilter))
        {
            Arguments = new object[] { role };
        }
    }

}