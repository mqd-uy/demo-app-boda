using AppBoda.Application.DTOs;
using AppBoda.Domain.Entities;

namespace AppBoda.Application.Interfaces
{
    public interface IUsuarioService
    {
        Task<Usuario> ObtenerUsuarioPorIdAsync(int idUsuario);
        Task<IEnumerable<Usuario>> ObtenerTodosLosUsuariosAsync();
        Task<IEnumerable<Usuario>> ObtenerUsuariosPorFiltroAsync(Func<Usuario, bool> filtro);
        Task<Usuario> CrearUsuarioAsync(string nombre, Sexo sexo, TipoInvitado invitadoDe, string parentesco, ImageData? fotoPerfil);
        Task ActualizarUsuarioAsync(int idUsuario, string nombre, Sexo sexo, TipoInvitado invitadoDe, string parentesco);
        Task ActualizarFotoPerfilAsync(int idUsuario, ImageData nuevaFotoPerfil);
        Task EliminarUsuarioAsync(int idUsuario);
        Task<IEnumerable<Dedicatoria>> ObtenerDedicatoriasAsync();
        Task CrearDedicatoriaAsync(int usuarioId, string contenido);
        Task EliminarDedicatoriaAsync(int usuarioId);
    }
}
