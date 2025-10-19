using alcateiasolucoesemtecnologia.Domain.Constantes;
using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using Newtonsoft.Json;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace alcateiasolucoesemtecnologia.Domain.Services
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

        public async Task<string> EnviarEmailAsync(string NomeCompleto,string destinatario, string assunto, string mensagem, ILogsErrorRepository logsErrorRepository)
        {
           
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                using var mailMessage = new MailMessage
                {
                    From = new MailAddress(_fromEmail),
                    Subject = assunto,
                    Body = CorpoEmail(NomeCompleto,destinatario),
                    IsBodyHtml = true
                };

                mailMessage.To.Add(destinatario);

                using var smtpClient = new SmtpClient(EmailServer.SMTP_HOST, EmailServer.SMTP_PORT)
                {
                    EnableSsl = true,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(EmailServer.FROM_EMAIL, EmailServer.FROM_PASS),
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    Timeout = 20000
                };

                await smtpClient.SendMailAsync(mailMessage);
                await logsErrorRepository.Register(new LogsError
                {
                    Message = JsonConvert.SerializeObject(new LogsErrorJson
                    {
                        Metodo = "EnviarEmailAsync",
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
                        Metodo = "EnviarEmailAsync",
                        Mensagem = $"{ex.Message}, Destinatario: {destinatario}",
                    }),
                    DataLog = DateTime.Now


                });
                Console.WriteLine($"Erro ao enviar e-mail: {ex.Message}");
                return erro;
            }
        }

        public string CorpoEmail(string NomeCompleto, string email)
        {
            string mensagem = $@"
                    <!DOCTYPE html>
                    <html lang='pt-BR'>
                    <body style='font-family: Arial, sans-serif; background-color: #f9f9f9; padding: 20px;'>
                      <div style='max-width: 600px; margin: auto; background-color: #ffffff; padding: 30px; border-radius: 10px; box-shadow: 0 2px 6px rgba(0,0,0,0.1);'>
                        <h2 style='color: #222222; text-align: center;'>Conta criada com sucesso!</h2>

                        <p style='font-size: 16px; color: #333333;'>
                          Olá <strong>{NomeCompleto}</strong>,
                        </p>

                        <p style='font-size: 16px; color: #333333;'>
                          Seja bem-vindo(a) à <strong>Alcateia Barber Shop</strong>! Sua conta foi criada com sucesso e agora você pode aproveitar todos os recursos da nossa plataforma.
                        </p>

                        <p style='font-size: 16px; color: #333333;'>
                          Use seu e-mail <strong>{email}</strong> para acessar o sistema e desbloquear seu primeiro acesso.
                        </p>
                         <p style='font-size: 16px; color: #333333;'>
                            Em seguide cadastre sua empresa e seus funcionarios.
                          </p>
                        <p style='font-size: 16px; color: #333333;'>
                          Agradecemos pela confiança em nossa barbearia e esperamos vê-lo em breve!
                        </p>

                        <div style='margin-top: 30px; text-align: center;'>
                          <a href='https://alcateiabarbershop.com.br' style='background-color: #222222; color: #ffffff; text-decoration: none; padding: 12px 25px; border-radius: 8px; font-weight: bold;'>Acessar o Sistema</a>
                        </div>

                        <p style='margin-top: 40px; font-size: 13px; color: #777777; text-align: center;'>
                          Este é um e-mail automático. Por favor, não responda.
                        </p>
                      </div>
                    </body>
                    </html>";

            return mensagem;


        }
    }
}
