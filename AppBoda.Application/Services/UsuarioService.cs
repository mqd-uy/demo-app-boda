using AppBoda.Application.DTOs;
using AppBoda.Application.Interfaces;
using AppBoda.Domain.Entities;
using AppBoda.Domain.Interfaces;

namespace AppBoda.Application.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IRepository<Usuario> _repositorioUsuario;
        private readonly IPhotoService _photoService;

        public UsuarioService(
            IRepository<Usuario> repositorioUsuario,
            IPhotoService photoService)
        {
            _repositorioUsuario = repositorioUsuario;
            _photoService = photoService;
        }

        public async Task<Usuario> ObtenerUsuarioPorIdAsync(int idUsuario)
        {
            Usuario? u = await _repositorioUsuario.GetByIdAsync(idUsuario);
            if (u == null)
                throw new KeyNotFoundException("Usuario no encontrado.");
            return u;
        }

        public async Task<IEnumerable<Usuario>> ObtenerTodosLosUsuariosAsync()
        {
            return await _repositorioUsuario.GetAllAsync();
        }

        public async Task<IEnumerable<Usuario>> ObtenerUsuariosPorFiltroAsync(Func<Usuario, bool> filtro)
        {
            var usuarios = await _repositorioUsuario.GetAllAsync();
            return usuarios.Where(filtro);
        }

        public async Task<Usuario> CrearUsuarioAsync(string nombre, Sexo sexo, TipoInvitado invitadoDe, string parentesco, ImageData? fotoPerfil)
        {
            var usuario = new Usuario(nombre, sexo, invitadoDe, parentesco);

            try
            {
                // devuelve la url de la foto dentro del objeto fotoPerfil
                await _photoService.UploadPhotoAsync(fotoPerfil);
                usuario.UrlFotoPerfil = fotoPerfil!.Url;
                usuario.NombreFotoPerfil = fotoPerfil.FileName;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al subir la foto de perfil: {ex.Message}");
                usuario.UrlFotoPerfil = "/img/default-profile.png"; // Ejemplo de imagen por defecto
            }

            await _repositorioUsuario.AddAsync(usuario);
            await _repositorioUsuario.SaveChangesAsync();
            return usuario;
        }

        public async Task ActualizarUsuarioAsync(int idUsuario, string nombre, Sexo sexo, TipoInvitado invitadoDe, string parentesco)
        {
            var usuario = await _repositorioUsuario.GetByIdAsync(idUsuario);

            if (usuario == null)
                throw new KeyNotFoundException("Usuario no encontrado.");

            usuario.Nombre = nombre.Trim();
            usuario.Sexo = sexo;
            usuario.InvitadoDe = invitadoDe;
            usuario.Parentesco = parentesco;

            await _repositorioUsuario.UpdateAsync(usuario);
            await _repositorioUsuario.SaveChangesAsync();
        }

        public async Task ActualizarFotoPerfilAsync(int idUsuario, ImageData nuevaFotoPerfil)
        {
            var usuario = await _repositorioUsuario.GetByIdAsync(idUsuario);

            if (usuario == null)
                throw new KeyNotFoundException("Usuario no encontrado.");

            // devuelve la url de la foto dentro del objeto nuevaFotoPerfil
            await _photoService.UploadPhotoAsync(nuevaFotoPerfil);

            await _photoService.DeletePhotoAsync(usuario.NombreFotoPerfil);

            usuario.UrlFotoPerfil = nuevaFotoPerfil.Url;
            usuario.NombreFotoPerfil = nuevaFotoPerfil.FileName;

            await _repositorioUsuario.UpdateAsync(usuario);
            await _repositorioUsuario.SaveChangesAsync();
        }

        public async Task EliminarUsuarioAsync(int idUsuario)
        {
            var usuario = await _repositorioUsuario.GetByIdAsync(idUsuario);

            if (usuario == null)
                throw new KeyNotFoundException("Usuario no encontrado.");

            await _photoService.DeletePhotoAsync(usuario.NombreFotoPerfil);
            await _repositorioUsuario.DeleteAsync(usuario);
            await _repositorioUsuario.SaveChangesAsync();
        }

        public async Task<IEnumerable<Dedicatoria>> ObtenerDedicatoriasAsync()
        {
            var usuarios = await _repositorioUsuario.GetAllAsync();
            if (usuarios != null)
                return usuarios
                    .Where(u => u.Dedicatoria != null)
                    .Select(u => u.Dedicatoria!);
            return new List<Dedicatoria>();
        }

        public async Task CrearDedicatoriaAsync(int usuarioId, string contenido)
        {
            var usuario = await _repositorioUsuario.GetByIdAsync(usuarioId);
            if (usuario == null)
                throw new KeyNotFoundException("Usuario no encontrado.");
            if (usuario.Dedicatoria == null)
                usuario.Dedicatoria = new Dedicatoria(usuarioId, contenido);
            else
            {
                usuario.Dedicatoria.Contenido = contenido;
                usuario.Dedicatoria.FechaEdicion = DateTime.UtcNow;
            }
            await _repositorioUsuario.UpdateAsync(usuario);
            await _repositorioUsuario.SaveChangesAsync();
        }

        public async Task EliminarDedicatoriaAsync(int usuarioId)
        {
            var usuario = await _repositorioUsuario.GetByIdAsync(usuarioId);
            if (usuario == null)
                throw new KeyNotFoundException("Usuario no encontrado.");
            if (usuario.Dedicatoria != null)
            {
                usuario.Dedicatoria = null;
                await _repositorioUsuario.UpdateAsync(usuario);
                await _repositorioUsuario.SaveChangesAsync();
            }
        }
    }
}
