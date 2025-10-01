using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace BL_ApprSystem
{
    public class EmailService
    {
        private IConfigurationRoot _config;

        public EmailService()
        {
            _config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();
        }

        public void SendEmail(string toEmail, string subject, string body)
        {
            var smtp = _config.GetSection("Smtp");

            var client = new SmtpClient(smtp["Host"])
            {
                Port = int.Parse(smtp["Port"]),
                Credentials = new NetworkCredential(smtp["UserName"], smtp["Password"]),
                EnableSsl = bool.Parse(smtp["EnableSsl"])
            };

            var mail = new MailMessage
            {
                From = new MailAddress(smtp["UserName"]),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mail.To.Add(toEmail);
            client.Send(mail);
        }
    }
}
