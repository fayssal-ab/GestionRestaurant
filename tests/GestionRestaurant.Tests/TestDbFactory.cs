using GestionRestaurant.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace GestionRestaurant.Tests;

// Utilisez ceci dans vos tests : using var db = TestDbFactory.Create();
public static class TestDbFactory
{
    public static AppDbContext Create()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }
}
