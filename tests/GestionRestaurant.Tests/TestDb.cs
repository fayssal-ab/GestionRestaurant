using GestionRestaurant.Data;
using Microsoft.EntityFrameworkCore;

namespace GestionRestaurant.Tests
{
    // Crée une base en mémoire, vide et différente pour chaque test
    public static class TestDb
    {
        public static RestaurantContext Creer()
        {
            var options = new DbContextOptionsBuilder<RestaurantContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new RestaurantContext(options);
        }
    }
}
