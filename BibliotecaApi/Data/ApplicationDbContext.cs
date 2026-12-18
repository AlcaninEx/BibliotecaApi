using BibliotecaApi.Modelos;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Cada DbSet es una tabla de la base de datos
        public virtual DbSet<Autor> Autor { get; set; }
        public virtual DbSet<Libro> Libro { get; set; }
        public virtual DbSet<Prestamo> Prestamo { get; set; }
        public virtual DbSet<Usuario> Usuario { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ClientSetNull: EF no borra en cascada. Si se intenta borrar un autor, libro o usuario
            // que todavía tiene registros relacionados, la clave foránea de SQL Server lo impide.
            // Por eso los controladores comprueban antes TieneLibros / TienePrestamos.
            modelBuilder.Entity<Libro>()
                .HasOne(l => l.Autor)
                .WithMany(a => a.Libro)
                .HasForeignKey(l => l.AutorId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            modelBuilder.Entity<Prestamo>()
                .HasOne(p => p.Usuario)
                .WithMany(u => u.Prestamo)
                .HasForeignKey(p => p.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            modelBuilder.Entity<Prestamo>()
                .HasOne(p => p.Libro)
                .WithMany(l => l.Prestamo)
                .HasForeignKey(p => p.LibroId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        }
    }
}
