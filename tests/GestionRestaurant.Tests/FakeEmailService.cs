using System.Net;
using System.Text.RegularExpressions;
using GestionRestaurant.Services;

namespace GestionRestaurant.Tests
{
    // Garde les emails en mémoire au lieu de les envoyer
    public class FakeEmailService : IEmailService
    {
        public List<(string Destinataire, string Contenu)> Envoyes { get; } = new();
        public bool EnPanne { get; set; }

        // Le jeton du dernier lien envoyé
        public string DernierJeton =>
            Regex.Match(WebUtility.HtmlDecode(Envoyes[^1].Contenu), "jeton=([0-9A-F]+)").Groups[1].Value;

        public Task EnvoyerAsync(string destinataire, string sujet, string contenuHtml)
        {
            if (EnPanne) throw new InvalidOperationException("Serveur email en panne");
            Envoyes.Add((destinataire, contenuHtml));
            return Task.CompletedTask;
        }
    }
}
