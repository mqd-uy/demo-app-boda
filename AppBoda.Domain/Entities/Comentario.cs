using System.ComponentModel.DataAnnotations;

namespace AppBoda.Domain.Entities
{
    public class Comentario
    {
        public int Id { get; set; }
        public Usuario Autor { get; set; }
        public Publicacion Publicacion { get; set; }
        [Required(ErrorMessage ="El comentario no puede estar vacío")]
        public string Texto { get; set; }
        [ScaffoldColumn(false)]
        public DateTime FechaCreacion { get; set; }
        [ScaffoldColumn(false)]
        public DateTime? FechaEdicion { get; set; }

        public List<Reaccion> Reacciones { get; set; }
        public int AutorId { get; set; }
        public int PublicacionId { get; set; }

        public Comentario()
        {
            Reacciones = new List<Reaccion>();
            FechaCreacion = DateTime.UtcNow;
        }

        public Comentario(int idUsuario, string texto) : this()
        {
            AutorId = idUsuario;
            Texto = texto;
        }

        public void EditarTexto(string nuevoTexto)
        {
            Texto = nuevoTexto;
            FechaEdicion = DateTime.UtcNow;
        }

        public void AgregarReaccion(int idUsuario, int idTipoReaccion)
        {
            var reaccion = Reacciones.Find(r => r.UsuarioId == idUsuario);

            if (reaccion == null)
            {
                Reacciones.Add(new Reaccion(idUsuario, idTipoReaccion));
            }
            else
            {
                if (reaccion.TipoId != idTipoReaccion)
                    Reacciones.Add(new Reaccion(idUsuario, idTipoReaccion));
                Reacciones.Remove(reaccion);
            }
        }
    }
}
