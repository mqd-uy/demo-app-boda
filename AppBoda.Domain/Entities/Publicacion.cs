using System.ComponentModel.DataAnnotations;

namespace AppBoda.Domain.Entities
{
    public class Publicacion
    {
        public int Id { get; set; }

        [Required]
        public Usuario Autor { get; set; }

        public string? Contenido { get; set; }

        [Required]
        public string UrlFoto { get; set; }

        [Required]
        [ScaffoldColumn(false)]
        public string NombreFoto { get; set; }

        [ScaffoldColumn(false)]
        public DateTime FechaCreacion { get; set; }

        [ScaffoldColumn(false)]
        public DateTime? FechaEdicion { get; set; }

        public List<Comentario> Comentarios { get; set; }
        public List<Reaccion> Reacciones { get; set; }
        public int AutorId { get; set; }

        public Publicacion()
        {
            Comentarios = new List<Comentario>();
            Reacciones = new List<Reaccion>();
            FechaCreacion = DateTime.UtcNow;
        }

        public Publicacion(int idAutor, string? contenido, string urlFoto, string nombreFoto) : this()
        {
            AutorId = idAutor;
            Contenido = contenido;
            UrlFoto = urlFoto;
            NombreFoto = nombreFoto;
        }

        public void ActualizarContenido(string nuevoContenido)
        {
            Contenido = nuevoContenido;
            FechaEdicion = DateTime.UtcNow;
        }

        public void CambiarFoto(string nuevaUrlFoto)
        {
            UrlFoto = nuevaUrlFoto;
            FechaEdicion = DateTime.UtcNow;
        }

        public void CambiarNombreFoto(string nuevaNombreFoto)
        {
            NombreFoto = nuevaNombreFoto;
            FechaEdicion = DateTime.UtcNow;
        }

        //todo cambie aca id por objeto usuario
        public void AgregarComentario(int autorId, string texto)
        {
            Comentarios.Add(new Comentario(autorId, texto));
        }

        public void EditarComentario(int idComentario, string nuevoTexto)
        {
            var comentario = Comentarios.FirstOrDefault(c => c.Id == idComentario);

            if (comentario == null)
                throw new Exception("Comentario no encontrado.");

            comentario.EditarTexto(nuevoTexto);
        }

        public void EliminarComentario(int idComentario)
        {
            var comentario = Comentarios.FirstOrDefault(c => c.Id == idComentario);

            if (comentario == null)
                throw new Exception("Comentario no encontrado.");

            Comentarios.Remove(comentario);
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

        public void AgregarReaccionAComentario(int idComentario, int idUsuario, int idTipoReaccion)
        {
            var comentario = Comentarios.Find(c => c.Id == idComentario);

            if (comentario == null)
                throw new Exception("Comentario no encontrado.");

            comentario.AgregarReaccion(idUsuario, idTipoReaccion);
        }

    }
}
