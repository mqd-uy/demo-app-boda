namespace AppBoda.Domain.Entities
{
    public class TipoReaccion
    {
        public int Id { get; set; }
        public string Nombre { get; set; } // "Me gusta", "Corazón", "Risa", etc.
        public string URLIcono { get; set; } // URL o ruta al icono
    }
}
