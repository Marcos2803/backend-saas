using alcateiasolucoesemtecnoliga.Infra.Data.Contexto;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.Repositories.Repository;
using alcateirasolucoesemtecnlogia.HangFire.Interfaces;
using alcateirasolucoesemtecnlogia.HangFire.Servicos;
using AutoMapper.Features;
using Hangfire;
using Hangfire.SqlServer;
using HangfireBasicAuthenticationFilter;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<DataContexto>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("HangfireConnection")));

builder.Services.AddHangfire(configuration =>
    configuration.SetDataCompatibilityLevel(CompatibilityLevel.Version_170) // Versão de compatibilidade
                 .UseSimpleAssemblyNameTypeSerializer()
                 .UseRecommendedSerializerSettings()
                 .UseSqlServerStorage(builder.Configuration.GetConnectionString("HangfireConnection"), new SqlServerStorageOptions
                 {
                     CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                     SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                     QueuePollInterval = TimeSpan.Zero,
                     UseRecommendedIsolationLevel = true,
                     DisableGlobalLocks = true // Melhor performance para clusters
                 }));

builder.Services.AddHangfireServer();
// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<TarefasServices>();
builder.Services.AddScoped<ITipoContaServices, TipoContaServices>();
builder.Services.AddScoped<IAgendamentoServices, AgendamentosServices>();
builder.Services.AddScoped<ILogsErrorRepository, LogsErrorRepository>();
var app = builder.Build();


app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    DashboardTitle = "HangFire Dashboard",
    Authorization = new[]
    {
        new HangfireCustomBasicAuthenticationFilter
        {
            User = builder.Configuration["HangfireSettings:UserName"],
            Pass = builder.Configuration["HangfireSettings:Password"]
        }
    }
});
// Configuração de rotas
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Rota para teste do Hangfire
app.MapGet("/", () => "hangfire");


// Configure Recurring Job
RecurringJob.AddOrUpdate<ITipoContaServices>(
    "BuscarMensalidadesVencidasJob",
    service => service.BuscarTipoConta(),
    "*/5 * * * *");

RecurringJob.AddOrUpdate<IAgendamentoServices>(
    "BuscarAgendamentosJob",
    service => service.BuscarAgendamentos(),
    "*/5 * * * *");


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}



app.Run();


