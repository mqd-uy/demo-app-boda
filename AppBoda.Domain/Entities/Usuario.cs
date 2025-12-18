using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace AppBoda.Domain.Entities
{
    public class Usuario
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "Debes ingresar tu nombre")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Debes ingresar tu sexo")]
        public Sexo Sexo { get; set; }

        [Required(ErrorMessage = "Debes ingresar de quién eres invitado")]
        public TipoInvitado InvitadoDe { get; set; }

        [Required(ErrorMessage = "Debes ingresar tu parentesco con el novio/a")]
        public string Parentesco { get; set; }

        [ScaffoldColumn(false)]
        public string? UrlFotoPerfil { get; set; }

        [ScaffoldColumn(false)]
        public string? NombreFotoPerfil { get; set; }

        [Required]
        [ScaffoldColumn(false)]
        public Guid Token { get; set; }

        public List<Publicacion> Publicaciones { get; set; }
        public List<Comentario> Comentarios { get; set; }
        public Dedicatoria? Dedicatoria { get; set; }

        public Usuario() // Constructor para generar el GUID automáticamente
        {
            Publicaciones = new List<Publicacion>();
            Comentarios = new List<Comentario>();
            Token = Guid.NewGuid();
        }

        public Usuario(string nombre, Sexo sexo, TipoInvitado invitadoDe, string parentesco) : this()
        {
            Nombre = nombre.Trim();
            Sexo = sexo;
            InvitadoDe = invitadoDe;
            Parentesco = parentesco;
        }

        public override string ToString()
        {
            return $"{Nombre}, {Parentesco.ToLower()} {(InvitadoDe == TipoInvitado.Novio ? "del novio" : "de la novia")}";
        }
    }

    public enum TipoInvitado
    {
        [Description("Novio")]
        Novio,
        [Description("Novia")]
        Novia
    }

    public enum Sexo
    {
        [Description("Hombre")]
        Masculino,
        [Description("Mujer")]
        Femenino
    }
}
