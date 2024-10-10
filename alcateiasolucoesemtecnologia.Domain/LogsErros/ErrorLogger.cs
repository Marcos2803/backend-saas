using alcateiasolucoesemtecnologia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace alcateiasolucoesemtecnologia.Domain.LogsErros
{
    public class ErrorLogger<TContext> where TContext : DbContext
    {
        private readonly ILogger<ErrorLogger<TContext>> _logger;
        private readonly TContext _context;

        public ErrorLogger(ILogger<ErrorLogger<TContext>> logger, TContext context)
        {
            _logger = logger;
            _context = context;
        }

        public void LogError(string message) {

            try
            {
                var log = new LogsError
                {
                    DataLog  = DateTime.Now,
                    Message = message
                };
                _context.Set<LogsError>().Add(log);
                _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "Erro ao salvar log na base de dados");
            }
        }
    }
}
