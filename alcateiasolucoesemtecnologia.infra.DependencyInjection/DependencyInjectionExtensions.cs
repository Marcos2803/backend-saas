using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.Domain.Jwt;
using alcateiasolucoesemtecnologia.Repositories.Repository;
using alcateiasolucoesemtecnologia.Repositories.Repository.Jwt;
using Microsoft.Extensions.DependencyInjection;

namespace alcateiasolucoesemtecnologia.infra.DependencyInjection
{
    public static class DependencyInjectionExtensions
    {
        public static IServiceCollection AddProjectDependencies(this IServiceCollection services)
        {
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IGenerateJwtTokenrRepository, GeneratorJwtTokenRepository>();
            services.AddScoped<IClientesSistemaRepository, ClientesSistemaRepository>();
            services.AddScoped<IClienteSistemasDashboardsRepository, ClientesSistemasDashbordsRespository>();
            services.AddScoped<ILogsErrorRepository, LogsErrorRepository>();
            
            return services;
        }
    }
}
