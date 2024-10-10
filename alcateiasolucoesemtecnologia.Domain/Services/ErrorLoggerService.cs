using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;

namespace alcateiasolucoesemtecnologia.Domain.Services
{
    public static class ErrorLoggerService
    {
        public static async Task LogErrorAsync(
            IUnitOfWork unitOfWork, 
            string metodo, 
            string mensagem, 
            string userId,
            HttpContext httpContext
            )
        {
            
                       
            var errorLog = new LogsErrorJson
            {
                PcSettings = DesktopConfigurationServices.GetPcSetting(httpContext),
                UserId = userId,
                Metodo = metodo,
                Mensagem = mensagem
            };


            await unitOfWork.LogErrorRepository.Register(new LogsError
            {
                DataLog = DateTime.Now,
                Message = JsonConvert.SerializeObject(errorLog) // Serializa o objeto de log completo como string JSON
                 
            });
            await unitOfWork.Save();
        }
    }
}
