using alcateiasolucoesemtecnoliga.Infra.Data.Contexto;
using alcateiasolucoesemtecnologia.Domain.Constantes;
using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Enumerables;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.Domain.Services;
using alcateirasolucoesemtecnlogia.HangFire.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace alcateirasolucoesemtecnlogia.HangFire.Servicos
{
    public class AgendamentosServices : IAgendamentoServices
    {
        private readonly DataContexto _dataContexto;
        private readonly ILogsErrorRepository _logsErrorRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AgendamentosServices(DataContexto dataContexto, ILogsErrorRepository logsErrorRepository)
        {
            _dataContexto = dataContexto;
            _logsErrorRepository = logsErrorRepository;
        }
        public async Task<IEnumerable<Agendamentos>> BuscarAgendamentos()
        {
            try
            {
                var agora = DateTime.Now;
                //var resultados = await _dataContexto.Agendamentos
                //                .Where(a => a.StatusId == (int)EnumStatus.Agendado &&
                //                a.DataAgendamento.TimeOfDay <= DateTime.Now.TimeOfDay &&
                //                a.DataAgendamento.ToString("yyyy/MM/dd") == DateTime.Now.ToString("yyyy/MM/dd")).ToListAsync();
                var resultados = await _dataContexto.Agendamentos
                                .Where(a => a.StatusId == (int)EnumStatus.Agendado &&
                                 a.DataAgendamento.Date == agora.Date && // Comparação de data
                                 a.DataAgendamento.TimeOfDay <= agora.TimeOfDay) // Comparação de hora
                                .ToListAsync();

                if (resultados.Any()) {

                    var enviarEmail = new EnviarEmailAgendamentosServices(          
                                        fromEmail: EmailServer.FROM_EMAIL,
                                        fromPassword: EmailServer.FROM_PASS
                                       
                                    );

                    foreach (var agendamento in resultados) {


                         //await enviarEmail.EnviarEmailAsync(
                         //    NomeCompleto: $"{models.PrimeiroNome} {models.UltimoNome}",
                         //    destinatario: agendamento.no,
                         //    assunto: "Alcateia Barber Shop",
                         //    mensagem: "Conta criada com sucesso!",
                         //    _logsErrorRepository
                         //    );
                    }
                    return resultados;
                }
                else
                {
                    return Enumerable.Empty<Agendamentos>();    
                }

               
            }
            catch (Exception ex)
            {

                throw;
            }
        }
       
    }
}
