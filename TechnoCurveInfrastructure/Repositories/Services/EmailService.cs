using MailKit;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;

using TechnoCurveCore.DTOs;
using TechnoCurveCore.Services;

namespace TechnoCurveInfrastructure.Repositories.Services {
    public class EmailService : IEmailService {

        private readonly IConfiguration _config;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration config, ILogger<EmailService> logger){
            this._config = config;
            this._logger = logger;
        }

        //send email by using Simple Mail Transfer Protocol 
        public async Task SendEmail(EmailDTO emailDto){

            //message Preparation.
            var From = this._config["EmailService:From"]!;
            MimeMessage message = new MimeMessage();
            message.From.Add(new MailboxAddress("TechnoCurve",From!));
            message.To.Add(new MailboxAddress(emailDto.To, emailDto.To));
            
            message.Subject = emailDto.Subject;
            message.Body = new TextPart(MimeKit.Text.TextFormat.Html) { 
                Text = emailDto.Content
            };

            //Connection Preparation.
            using (var smtp = new MailKit.Net.Smtp.SmtpClient()){
                try{
                    var Username = this._config["EmailService:Username"]!;
                    var Password = this._config["EmailService:Password"]!;
                    var Host = this._config["EmailService:Smtp"]!;
                    int Port = int.Parse(this._config["EmailService:Port"]!);

                    var socketOptions = Port == 465 ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls;
                    await smtp.ConnectAsync(Host, Port, socketOptions);
                    await smtp.AuthenticateAsync(Username, Password);
                    await smtp.SendAsync(message);
                }
                catch (Exception ex){
                    this._logger.LogError($"Email Service Error: {ex.Message}");
                    throw;
                }
                finally{
                    if (smtp.IsConnected)
                        await smtp.DisconnectAsync(true);
                    smtp.Dispose();//clean-up / release internal objects or (sockets, streams) that be unnecessary from memory
                }
            }
        }
    }
}
