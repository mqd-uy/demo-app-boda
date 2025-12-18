using AppBoda.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AppBoda.Data
{
    public class DataInitializer
    {
        private readonly AppBodaDbContext _context;

        public DataInitializer(AppBodaDbContext context)
        {
            _context = context;
        }

        public async Task SeedDataAsync()
        {
            if (!await _context.TiposReaccion.AnyAsync())
            {
                var tiposReaccion = new List<TipoReaccion>
                {
                    new TipoReaccion { Nombre = "Me gusta", URLIcono = "/img/reacciones/like.jpg" },
                    new TipoReaccion { Nombre = "Corazón", URLIcono = "/img/reacciones/corazon.jpg" },
                    new TipoReaccion { Nombre = "Divertido", URLIcono = "/img/reacciones/divertido.jpg" }
                };

                _context.TiposReaccion.AddRange(tiposReaccion);
                await _context.SaveChangesAsync();
            }
        }
    }
}
