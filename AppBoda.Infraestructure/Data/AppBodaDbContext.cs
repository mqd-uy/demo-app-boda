using AppBoda.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AppBoda.Infraestructure.Data
{
    //public class AppBodaDbContext : DbContext
    //{
    //    public AppBodaDbContext(DbContextOptions<AppBodaDbContext> options)
    //        : base(options)
    //    {
    //    }

    //    // DbSets para las entidades
    //    public DbSet<Usuario> Usuarios { get; set; } = null!;
    //    public DbSet<Dedicatoria> Dedicatorias { get; set; } = null!;
    //    public DbSet<Publicacion> Publicaciones { get; set; } = null!;
    //    public DbSet<Comentario> Comentarios { get; set; } = null!;
    //    public DbSet<Reaccion> Reacciones { get; set; } = null!;

    //    protected override void OnModelCreating(ModelBuilder modelBuilder)
    //    {
    //        base.OnModelCreating(modelBuilder);

    //        // Configuración básica con Fluent API
    //        modelBuilder.Entity<Usuario>()
    //            .HasMany(u => u.Publicaciones)
    //            .WithOne(p => p.Autor)
    //            .HasForeignKey(p => p.UsuarioId);

    //        modelBuilder.Entity<Usuario>()
    //            .HasOne(u => u.Dedicatoria)
    //            .WithOne(d => d.Usuario)
    //            .HasForeignKey<Dedicatoria>(d => d.UsuarioId);

    //        modelBuilder.Entity<Publicacion>()
    //            .HasMany(p => p.Comentarios)
    //            .WithOne(c => c.Publicacion)
    //            .HasForeignKey(c => c.PublicacionId);

    //        modelBuilder.Entity<Comentario>()
    //            .HasMany(c => c.Reacciones)
    //            .WithOne(r => r.Comentario)
    //            .HasForeignKey(r => r.ComentarioId);

    //        modelBuilder.Entity<Publicacion>()
    //            .HasMany(p => p.Reacciones)
    //            .WithOne(r => r.Publicacion)
    //            .HasForeignKey(r => r.PublicacionId);

    //        // Configurar propiedades específicas si es necesario (longitudes, restricciones, etc.)
    //    }
    //}
}
