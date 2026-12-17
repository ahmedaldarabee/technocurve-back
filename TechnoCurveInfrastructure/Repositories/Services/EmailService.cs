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
            MimeMessage message = new();

            var From = this._config["EmailService:From"]!;
            var To = this._config["EmailService:To"]!;
            int Port = int.Parse(this._config["EmailService:Port"]!);
            var Host = this._config["EmailService:Smtp"]!;

            message.From.Add(new MailboxAddress("TechnoCurve",From!));
            message.To.Add(new MailboxAddress(emailDto.To, emailDto.To));
            
            message.Subject = emailDto.Subject;
            message.Body = new TextPart(MimeKit.Text.TextFormat.Html) { 
                Text = emailDto.Content
            };

            using (var smtp = new MailKit.Net.Smtp.SmtpClient()){
                try{
                    var Username = this._config["EmailService:Username"]!;
                    var Password = this._config["EmailService:Password"]!;

                    await smtp.ConnectAsync(Host, Port,true);
                    await smtp.AuthenticateAsync(Username, Password);
                }
                catch (Exception ex){
                    this._logger.LogError($"Email Service Error: {ex.Message}");
                }
                finally{
                    await smtp.DisconnectAsync(true);
                    await smtp.DisposeAsync();
                }
            }
        }
    }
}
