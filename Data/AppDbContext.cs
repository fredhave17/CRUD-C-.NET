using Microsoft.EntityFrameworkCore;
using ProjetoCursoC_.Models;

namespace ProjetoCursoC_.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) {}

        public DbSet<Personagem> DBZ {get; set;}
    }
}