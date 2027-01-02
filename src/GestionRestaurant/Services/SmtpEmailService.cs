using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;

namespace GestionRestaurant.Services
{
    // Envoie les emails avec un serveur SMTP (Gmail par défaut)
    public class SmtpEmailService : IEmailService
    {
        private readonly EmailSettings config;

        public SmtpEmailService(IOptions<EmailSettings> options)
        {
            config = options.Value;
        }

        public async Task EnvoyerAsync(string destinataire, string sujet, string contenuHtml)
        {
            using var message = new MailMessage
            {
                From = new MailAddress(config.Utilisateur, config.NomExpediteur),
                Subject = sujet,
                Body = contenuHtml,
                IsBodyHtml = true
            };
            message.To.Add(destinataire);

            using var smtp = new SmtpClient(config.Serveur, config.Port)
            {
                EnableSsl = config.Ssl,
                Credentials = new NetworkCredential(config.Utilisateur, config.MotDePasse)
            };

            // Si le serveur ne répond pas, on abandonne après 20 secondes
            using var delai = new CancellationTokenSource(TimeSpan.FromSeconds(20));
            await smtp.SendMailAsync(message, delai.Token);
        }
    }
}
