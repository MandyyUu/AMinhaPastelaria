using System.Net;
using System.Net.Mail;
 
namespace Login.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly IConfiguration _configuration;
 
        // Injetamos a IConfiguration para ler as credenciais do appsettings.json de forma segura
        public EmailSender(IConfiguration configuration)
        {
            _configuration = configuration;
        }
 
        public async Task SendEmailAsync(string email, string subject, string message)
        {
            // 1. Ler as definições de SMTP a partir do appsettings.json
            var smtpServer = _configuration["EmailSettings:SmtpServer"];
            var port = int.Parse(_configuration["EmailSettings:Port"] ?? "587");
            var senderEmail = _configuration["EmailSettings:SenderEmail"];
            var password = _configuration["EmailSettings:Password"];
 
            // 2. Configurar o cliente SMTP
            using var client = new SmtpClient(smtpServer, port)
            {
                Credentials = new NetworkCredential(senderEmail, password),
                EnableSsl = true // Garante a ligação cifrada/segura
            };
 
            // 3. Montar a mensagem de e-mail
            var mailMessage = new MailMessage
            {
                From = new MailAddress(senderEmail!, "Sistema de Login"),
                Subject = subject,
                Body = message,
                IsBodyHtml = true // Permite enviar HTML formatado se quiseres
            };
 
            mailMessage.To.Add(email);
 
            // 4. Disparar o e-mail real!
            await client.SendMailAsync(mailMessage);
        }
    }
}