using System.Net;
using System.Net.Mail;
using System.Web;
using fourfit.Domain.Constantes;
using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;
using Newtonsoft.Json;

namespace fourfit.Domain.Services
{
    public class EnviarEmailAgendamentosServices
    {
        private readonly string _fromEmail;
        private readonly string _fromPassword;

        public EnviarEmailAgendamentosServices(string fromEmail, string fromPassword)
        {
            _fromEmail = fromEmail;
            _fromPassword = fromPassword;
        }

        public async Task<string> EnviarEmailAsync(string nomeCompleto, string destinatario, string assunto, string mensagem, ILogsErrorRepository logsErrorRepository)
        {
            return await EnviarEmailHtmlAsync(destinatario, assunto, CorpoEmail(nomeCompleto, destinatario), logsErrorRepository, "EnviarEmailAsync");
        }

        public async Task<string> EnviarEmailRecuperacaoSenhaAsync(string nomeCompleto, string destinatario, string token, ILogsErrorRepository logsErrorRepository)
        {
            return await EnviarEmailHtmlAsync(destinatario, "Recuperacao de senha - FourFit", CorpoEmailRecuperacaoSenha(nomeCompleto, destinatario, token), logsErrorRepository, "EnviarEmailRecuperacaoSenhaAsync");
        }

        public async Task<string> EnviarEmailMagicLinkAsync(
            string nomeCompleto,
            string destinatario,
            string linkAcesso,
            DateTimeOffset expiraEmUtc,
            ILogsErrorRepository logsErrorRepository)
        {
            return await EnviarEmailHtmlAsync(
                destinatario,
                "Seu link de acesso - FourFit",
                CorpoEmailMagicLink(nomeCompleto, linkAcesso, expiraEmUtc),
                logsErrorRepository,
                "EnviarEmailMagicLinkAsync");
        }

        private async Task<string> EnviarEmailHtmlAsync(string destinatario, string assunto, string corpoHtml, ILogsErrorRepository logsErrorRepository, string metodo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_fromEmail) || string.IsNullOrWhiteSpace(_fromPassword))
                {
                    throw new InvalidOperationException("As credenciais SMTP do FourFit nao foram configuradas.");
                }

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                using var mailMessage = new MailMessage
                {
                    From = new MailAddress(_fromEmail, EmailServer.FROM_NAME),
                    Subject = assunto,
                    Body = corpoHtml,
                    IsBodyHtml = true
                };

                mailMessage.To.Add(destinatario);

                using var smtpClient = new SmtpClient(EmailServer.SMTP_HOST, EmailServer.SMTP_PORT)
                {
                    EnableSsl = true,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(_fromEmail, _fromPassword),
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    Timeout = 20000
                };

                await smtpClient.SendMailAsync(mailMessage);
                await logsErrorRepository.Register(new LogsError
                {
                    Message = JsonConvert.SerializeObject(new LogsErrorJson
                    {
                        Metodo = metodo,
                        Mensagem = $"E-mail enviado com sucesso para:  {destinatario}",
                    }),
                    DataLog = DateTime.Now
                });

                return $"E-mail enviado com sucesso para {destinatario}";
            }
            catch (Exception ex)
            {
                string erro = $"Erro ao enviar e-mail: {ex.Message}, Destinatário: {destinatario}";
                await logsErrorRepository.Register(new LogsError
                {
                    Message = JsonConvert.SerializeObject(new LogsErrorJson
                    {
                        Metodo = metodo,
                        Mensagem = $"{ex.Message}, Destinatario: {destinatario}",
                    }),
                    DataLog = DateTime.Now
                });

                Console.WriteLine($"Erro ao enviar e-mail: {ex.Message}");
                return erro;
            }
        }

        public string CorpoEmail(string nomeCompleto, string email)
        {
            string mensagem = $@"
                    <!DOCTYPE html>
                    <html lang='pt-BR'>
                    <body style='font-family: Arial, sans-serif; background-color: #f9f9f9; padding: 20px;'>
                      <div style='max-width: 600px; margin: auto; background-color: #ffffff; padding: 30px; border-radius: 10px; box-shadow: 0 2px 6px rgba(0,0,0,0.1);'>
                        <h2 style='color: #222222; text-align: center;'>Conta criada com sucesso!</h2>

                        <p style='font-size: 16px; color: #333333;'>
                          Ola <strong>{nomeCompleto}</strong>,
                        </p>

                        <p style='font-size: 16px; color: #333333;'>
                          Seja bem-vindo(a) a <strong>Four Fit</strong>! Sua conta foi criada com sucesso e agora voce pode aproveitar todos os recursos da nossa plataforma.
                        </p>

                        <p style='font-size: 16px; color: #333333;'>
                          Use seu e-mail <strong>{email}</strong> para acessar o sistema e desbloquear seu primeiro acesso.
                        </p>

                        <p style='font-size: 16px; color: #333333;'>
                          Em seguida cadastre sua empresa e seus funcionarios.
                        </p>

                        <p style='font-size: 16px; color: #333333;'>
                          Agradecemos pela confianca em nossa plataforma e esperamos ver sua academia crescendo com a Four Fit!
                        </p>

                        <div style='margin-top: 30px; text-align: center;'>
                          <a href='https://fourfit.com.br' style='background-color: #222222; color: #ffffff; text-decoration: none; padding: 12px 25px; border-radius: 8px; font-weight: bold;'>Acessar o Sistema</a>
                        </div>

                        <p style='margin-top: 40px; font-size: 13px; color: #777777; text-align: center;'>
                          Este e um e-mail automatico. Por favor, nao responda.
                        </p>
                      </div>
                    </body>
                    </html>";

            return mensagem;
        }

        public string CorpoEmailRecuperacaoSenha(string nomeCompleto, string email, string token)
        {
            var tokenCodificado = HttpUtility.UrlEncode(token);
            var emailCodificado = HttpUtility.UrlEncode(email);
            var baseUrl = FrontendServer.PUBLIC_WEB_BASE_URL.TrimEnd('/');
            var linkRecuperacao = $"{baseUrl}/RecuperarSenha?email={emailCodificado}&token={tokenCodificado}";

            return $@"
                    <!DOCTYPE html>
                    <html lang='pt-BR'>
                    <body style='font-family: Arial, sans-serif; background-color: #f9f9f9; padding: 20px;'>
                      <div style='max-width: 600px; margin: auto; background-color: #ffffff; padding: 30px; border-radius: 10px; box-shadow: 0 2px 6px rgba(0,0,0,0.1);'>
                        <h2 style='color: #222222; text-align: center;'>Recuperacao de senha</h2>
                        <p style='font-size: 16px; color: #333333;'>Ola <strong>{nomeCompleto}</strong>,</p>
                        <p style='font-size: 16px; color: #333333;'>Recebemos uma solicitacao para redefinir a senha da sua conta FourFit.</p>
                        <p style='font-size: 16px; color: #333333;'>Use o link abaixo para continuar a recuperacao:</p>
                        <div style='margin: 24px 0; text-align: center;'>
                          <a href='{linkRecuperacao}' style='background-color: #222222; color: #ffffff; text-decoration: none; padding: 12px 25px; border-radius: 8px; font-weight: bold;'>Redefinir senha</a>
                        </div>
                        <p style='font-size: 14px; color: #555555;'>Se precisar informar manualmente, use este token:</p>
                        <div style='padding: 14px; background-color: #f3f4f6; border-radius: 8px; word-break: break-all; font-size: 13px; color: #222222;'>{token}</div>
                        <p style='margin-top: 24px; font-size: 13px; color: #777777; text-align: center;'>Se voce nao solicitou a redefinicao, ignore este e-mail.</p>
                      </div>
                    </body>
                    </html>";
        }

        public string CorpoEmailMagicLink(string nomeCompleto, string linkAcesso, DateTimeOffset expiraEmUtc)
        {
            var expiraEm = expiraEmUtc.ToLocalTime().ToString("dd/MM/yyyy 'as' HH:mm");

            return $@"
                    <!DOCTYPE html>
                    <html lang='pt-BR'>
                    <body style='font-family: Arial, sans-serif; background-color: #f9f9f9; padding: 20px;'>
                      <div style='max-width: 600px; margin: auto; background-color: #ffffff; padding: 30px; border-radius: 10px; box-shadow: 0 2px 6px rgba(0,0,0,0.1);'>
                        <h2 style='color: #222222; text-align: center;'>Seu acesso a FourFit</h2>
                        <p style='font-size: 16px; color: #333333;'>Ola <strong>{nomeCompleto}</strong>,</p>
                        <p style='font-size: 16px; color: #333333;'>Clique no botao abaixo para entrar na sua area sem precisar definir senha agora.</p>
                        <div style='margin: 24px 0; text-align: center;'>
                          <a href='{linkAcesso}' style='background-color: #10b981; color: #ffffff; text-decoration: none; padding: 12px 25px; border-radius: 8px; font-weight: bold;'>Entrar com link seguro</a>
                        </div>
                        <p style='font-size: 14px; color: #555555;'>Esse link expira em <strong>{expiraEm}</strong> e pode ser usado apenas uma vez.</p>
                        <p style='margin-top: 24px; font-size: 13px; color: #777777; text-align: center;'>Se voce nao solicitou este acesso, ignore este e-mail.</p>
                      </div>
                    </body>
                    </html>";
        }
    }
}
