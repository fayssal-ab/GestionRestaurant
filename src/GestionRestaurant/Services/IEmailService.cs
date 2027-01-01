namespace GestionRestaurant.Services
{
    public interface IEmailService
    {
        Task EnvoyerAsync(string destinataire, string sujet, string contenuHtml);
    }
}
