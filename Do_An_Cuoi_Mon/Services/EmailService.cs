using System.Net;
using System.Net.Mail;
namespace Do_An_Cuoi_Mon.Services
{
    
    public class EmailService
    {
        private readonly string _fromEmail = "pvhieu443@gmail.com";
        private readonly string _appPassword = "othlrgvoykaodhsb"; // App Password

        public void Send(string to, string subject, string body)
        {
            var smtp = new SmtpClient("smtp.gmail.com", 587)
            {
                Credentials = new NetworkCredential(_fromEmail, _appPassword),
                EnableSsl = true,
                UseDefaultCredentials = false
            };

            var mail = new MailMessage
            {
                From = new MailAddress(_fromEmail, "NCC Cinema"),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mail.To.Add(to);

            smtp.Send(mail);
        }
    }
}
