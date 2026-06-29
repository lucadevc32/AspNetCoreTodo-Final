using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using AspNetCoreTodo.Models; // Esto es necesario para que reconozca TodoItem

namespace AspNetCoreTodo.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // --- ESTA ES LA LÍNEA QUE FALTA ---
        public DbSet<TodoItem> Items { get; set; }
        // ----------------------------------
    }
}