namespace GestionRestaurant.Services
{
    // Section "Email" de la configuration.
    // Le mot de passe se met dans les secrets utilisateur, jamais dans appsettings.json.
    public class EmailSettings
    {
        public string Serveur { get; set; } = "";
        public int Port { get; set; } = 587;
        public bool Ssl { get; set; } = true;
        public string Utilisateur { get; set; } = "";
        public string MotDePasse { get; set; } = "";
        public string NomExpediteur { get; set; } = "Le Restaurant";
    }
}
