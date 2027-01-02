using System.Net;

namespace GestionRestaurant.Services
{
    // En développement, sans compte email configuré : l'email s'affiche dans la console.
    public class ConsoleEmailService : IEmailService
    {
        private readonly ILogger<ConsoleEmailService> logger;

        public ConsoleEmailService(ILogger<ConsoleEmailService> logger)
        {
            this.logger = logger;
        }

        public Task EnvoyerAsync(string destinataire, string sujet, string contenuHtml)
        {
            logger.LogWarning("Email non envoyé (section Email non configurée).\nÀ : {Destinataire}\nSujet : {Sujet}\n{Contenu}",
                destinataire, sujet, WebUtility.HtmlDecode(contenuHtml));
            return Task.CompletedTask;
        }
    }
}
