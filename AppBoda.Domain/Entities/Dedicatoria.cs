using System.ComponentModel.DataAnnotations;

namespace AppBoda.Domain.Entities
{
    public class Dedicatoria
    {
        //public int Id { get; set; }
        public Usuario Autor { get; set; }
        public string Contenido { get; set; }
        [ScaffoldColumn(false)]
        public DateTime FechaCreacion { get; set; }
        [ScaffoldColumn(false)]
        public DateTime? FechaEdicion { get; set; }

        public int AutorId { get; set; }

        public Dedicatoria()
        {
            FechaCreacion = DateTime.UtcNow;
        }

        public Dedicatoria(int autorId, string contenido) : this()
        {
            AutorId = autorId;
            Contenido = contenido;
        }

    }
}
