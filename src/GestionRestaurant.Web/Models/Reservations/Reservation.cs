using GestionRestaurant.Web.Models.Auth;

namespace GestionRestaurant.Web.Models.Reservations;

// Personne 2 — Réservations et tables
public class Reservation
{
    public int IdReservation { get; set; }
    public DateTime DateReservation { get; set; }
    public TimeSpan HeureReservation { get; set; }
    public int NombrePersonnes { get; set; }
    public string Statut { get; set; } = string.Empty;

    public int ClientId { get; set; }
    public Client? Client { get; set; }

    public int TableRestaurantId { get; set; }
    public TableRestaurant? Table { get; set; }
}
