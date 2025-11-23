using log4net;
using log4net.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace alcateiasolucoesemtecnologia.Middleware.Logging
{
    public static class LogMiddleware
    {
        private static readonly ILog _logger;

        static LogMiddleware()
        {
            var logRepository = LogManager.GetRepository(Assembly.GetEntryAssembly());
            XmlConfigurator.Configure(logRepository, new FileInfo("log4net.config"));
            _logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        }

        public static void Initialize()
        {
            // Pode ser usado para inicializar manualmente se quiser
        }

        public static void LogError(Exception ex, string message = null)
        {
            try
            {
                _logger.Error(message ?? ex.Message, ex);

                // Envio assíncrono para API de logs
               // LogApiClient.SendErrorAsync(ex, message).ConfigureAwait(false);
            }
            catch
            {
                // Nunca deve quebrar a aplicação
            }
        }

        public static void LogInfo(string message)
        {
            try
            {
                _logger.Info(message);
            }
            catch { }
        }

    }
}
