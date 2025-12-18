using System.ComponentModel.DataAnnotations;

namespace AppBoda.Domain.Entities
{
    public class Reaccion
    {
        [Key]
        public int Id { get; set; }
        public TipoReaccion Tipo { get; private set; }
        public Usuario Usuario { get; private set; }
        public Publicacion? Publicacion { get; private set; }
        public Comentario? Comentario { get; private set; }

        [Required]
        public int TipoId { get; private set; }
        [Required]
        public int UsuarioId { get; private set; }
        public int? PublicacionId { get; private set; }
        public int? ComentarioId { get; private set; }

        // Constructor requerido por EF Core
        public Reaccion()
        {
        }

        public Reaccion(int idUsuario, int idTipo)
        {
            UsuarioId = idUsuario;
            TipoId = idTipo;
        }

        public override bool Equals(object? obj)
        {
            return obj is Reaccion unaR && unaR.Id == Id;
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}
