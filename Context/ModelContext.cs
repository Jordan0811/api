using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace PracticaAPI_03.Context
{
    public class ModelContext : DbContext
    {
        public ModelContext(DbContextOptions<ModelContext> options) : base(options)
        {
        }
        public DbSet<Servicio> Servicios { get; set; }
        public DbSet<Autorizacion> Autorizaciones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Servicio>().ToTable("servicios");
            modelBuilder.Entity<Autorizacion>().ToTable("autorizaciones");
        }
    }
}
