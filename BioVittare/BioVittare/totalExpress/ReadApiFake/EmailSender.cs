using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Net;
using System.Text;

namespace TotalExpress
{
    public class EmailSender
    {
        public static void Send(string senderEmail, string senderPassword, string recipientEmail, string subject, string body)
        {
            try
            {
                // Configura o cliente SMTP
                SmtpClient smtpClient = new SmtpClient("smtp.gmail.com", 465)
                {
                    Credentials = new NetworkCredential(senderEmail, senderPassword),
                    EnableSsl = true
                };

                // Cria a mensagem de e-mail
                MailMessage mailMessage = new MailMessage
                {
                    From = new MailAddress(senderEmail),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = false
                };

                mailMessage.To.Add(recipientEmail);

                // Envia o e-mail
                smtpClient.Send(mailMessage);
                Console.WriteLine("Email enviado com sucesso.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocorreu um erro ao enviar o e-mail: {ex.Message}");
            }
        }
    }


}
