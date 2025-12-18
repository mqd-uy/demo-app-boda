using AppBoda.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AppBoda.Data
{
    public class AppBodaDbContext : DbContext
    {
        public AppBodaDbContext(DbContextOptions<AppBodaDbContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Publicacion> Publicaciones { get; set; }
        public DbSet<Comentario> Comentarios { get; set; }
        public DbSet<Reaccion> Reacciones { get; set; }
        public DbSet<TipoReaccion> TiposReaccion { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Publicacion>()
                .HasOne(p => p.Autor)
                .WithMany(u => u.Publicaciones)
                //.HasForeignKey(p => p.Autor.Id)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Reaccion>(reaccion =>
            {
                // Relación con Publicación
                reaccion.HasOne(r => r.Publicacion)
                    .WithMany(p => p.Reacciones)
                    .HasForeignKey(r => r.PublicacionId)
                    .OnDelete(DeleteBehavior.NoAction); // Eliminación en cascada desde publicación

                // Relación con Comentario
                reaccion.HasOne(r => r.Comentario)
                    .WithMany(c => c.Reacciones)
                    .HasForeignKey(r => r.ComentarioId)
                    .OnDelete(DeleteBehavior.Cascade); // Eliminación en cascada desde comentario

                // Relación con Usuario
                reaccion.HasOne(r => r.Usuario)
                    .WithMany()
                    .HasForeignKey(r => r.UsuarioId)
                    .OnDelete(DeleteBehavior.NoAction); // Evitar eliminación en cascada desde Usuario

                // Relación con TipoReaccion
                reaccion.HasOne(r => r.Tipo)
                    .WithMany()
                    .HasForeignKey(r => r.TipoId)
                    .OnDelete(DeleteBehavior.NoAction); // Evitar eliminación en cascada desde TipoReaccion

                // Para evitar tener que usar un id en reaccion
                reaccion.HasKey(r => r.Id);
            });

            modelBuilder.Entity<Comentario>()
               .HasOne(c => c.Autor)
               .WithMany(u => u.Comentarios)
               //.HasForeignKey("AutorId")
               .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Comentario>()
                .HasOne(c => c.Publicacion)
                .WithMany(p => p.Comentarios)
                //.HasForeignKey("PublicacionId")
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Usuario>()
               .OwnsOne(d => d.Dedicatoria);

            modelBuilder.Entity<Usuario>()
                .Property(e => e.InvitadoDe)
                .HasConversion<int>();

            modelBuilder.Entity<Usuario>()
                .Property(e => e.Sexo)
                .HasConversion<int>();

            //modelBuilder.Entity<Reaccion>()
            //    .HasOne(r => r.Usuario)
            //    .WithMany()
            //    .OnDelete(DeleteBehavior.NoAction);

            //modelBuilder.Entity<Reaccion>()
            //    .HasOne(r => r.Tipo)
            //    .WithMany()
            //    .IsRequired()
            //    .OnDelete(DeleteBehavior.NoAction);

            base.OnModelCreating(modelBuilder);
        }
    }
}
