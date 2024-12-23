using alcateiasolucoesemtecnologia.Domain.Constantes;
using System.Net;
using System.Net.Mail;
using alcateiasolucoesemtecnologia.Domain.Entities;

using alcateiasolucoesemtecnologia.Domain.Intefaces;
using Newtonsoft.Json;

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

        public async Task EnviarEmailAsync(string destinatario, string assunto, string mensagem, ILogsErrorRepository logsErrorRepository)
        {
           
            try
            {
               
                using (var mailMessage = new MailMessage())
                {
                    mailMessage.From = new MailAddress(_fromEmail);
                    mailMessage.To.Add(destinatario);
                    mailMessage.Subject = assunto;
                    mailMessage.Body = mensagem;
                    mailMessage.IsBodyHtml = true; // Define se o corpo do e-mail será em HTML
                    //mailMessage.SubjectEncoding = Encoding.GetEncoding("ISO-8859-1");
                    //mailMessage.BodyEncoding = Encoding.GetEncoding("ISO-8859-1");

                    using (var smtpClient = new SmtpClient())
                    {
                        
                       
                        smtpClient.Host = EmailServer.SMTP_HOST;
                        smtpClient.Port = EmailServer.SMTP_PORT;
                        smtpClient.EnableSsl = true;
                        smtpClient.UseDefaultCredentials = false;
                        smtpClient.Credentials = new NetworkCredential(_fromEmail, _fromPassword);
                        smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                        //smtpClient.Timeout = 60_000;
                        await smtpClient.SendMailAsync(mailMessage);

                        smtpClient.SendCompleted += async (s, e) =>
                        {
                            if (e.Error != null)
                            {
                                await logsErrorRepository.Register(new alcateiasolucoesemtecnologia.Domain.Entities.LogsError
                                {
                                    Message = JsonConvert.SerializeObject(new LogsErrorJson
                                    {
                                        Metodo = "EnviarEmailAsync",
                                        Mensagem = $"{e.Error.Message}, Destinatario: {destinatario}",
                                    }),
                                    DataLog = DateTime.Now


                                });
                                                               
                                throw new Exception($"menssagem {e.Error.Message }");

                            }
                            else
                            {
                                await logsErrorRepository.Register(new alcateiasolucoesemtecnologia.Domain.Entities.LogsError
                                {
                                    Message = JsonConvert.SerializeObject(new LogsErrorJson
                                    {
                                        Metodo = "EnviarEmailAsync",
                                        Mensagem = $"{e.Error.Message}, Destinatario: {destinatario}",
                                    }),
                                    DataLog = DateTime.Now


                                });
                                Console.WriteLine("E-mail enviado com sucesso!");
                            }
                        };
                       
                    }
                    
                };
                              
            }
            catch (Exception ex)
            {
                await logsErrorRepository.Register(new alcateiasolucoesemtecnologia.Domain.Entities.LogsError
                {
                    Message = JsonConvert.SerializeObject(new LogsErrorJson
                    {
                        Metodo = "EnviarEmailAsync",
                        Mensagem = $"{ex.Message}, Destinatario: {destinatario}",
                    }),
                    DataLog = DateTime.Now


                });
                Console.WriteLine($"Erro ao enviar e-mail: {ex.Message}");
               
            }
        }
    }
}
