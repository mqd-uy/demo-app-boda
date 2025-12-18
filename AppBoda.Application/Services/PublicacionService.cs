using AppBoda.Application.DTOs;
using AppBoda.Application.Interfaces;
using AppBoda.Domain.Entities;
using AppBoda.Domain.Interfaces;

namespace AppBoda.Application.Services
{
    public class PublicacionService : IPublicacionService
    {
        private readonly IRepository<Publicacion> _repositorioPublicacion;
        private readonly IRepository<Comentario> _repositorioComentario;
        private readonly IRepository<Usuario> _repositorioUsuario;
        private readonly IPhotoService _photoService;

        public PublicacionService(
            IRepository<Publicacion> repositorioPublicacion,
            IRepository<Comentario> repositorioComentario,
            IRepository<Usuario> repositorioUsuario,
            IPhotoService photoService)
        {
            _repositorioPublicacion = repositorioPublicacion;
            _repositorioComentario = repositorioComentario;
            _repositorioUsuario = repositorioUsuario;
            _photoService = photoService;
        }

        public async Task<Publicacion> ObtenerPublicacionPorIdAsync(int idPublicacion)
        {
            Publicacion? p = await _repositorioPublicacion.GetByIdAsync(idPublicacion);
            if (p == null)
                throw new KeyNotFoundException("Publicación no encontrada.");
            return p;
        }

        public async Task<IEnumerable<Publicacion>> ObtenerTodasLasPublicacionesAsync()
        {
            return await _repositorioPublicacion.GetAllAsync();
        }

        // se pueden obtener desde el usuario
        public async Task<IEnumerable<Publicacion>> ObtenerPublicacionesPorAutorAsync(int idAutor)
        {
            var publicaciones = await _repositorioPublicacion.GetAllAsync();
            return publicaciones.Where(p => p.AutorId == idAutor);
        }

        public async Task<IEnumerable<Publicacion>> ObtenerPublicacionesPorFiltroAsync(Func<Publicacion, bool> filtro)
        {
            var publicaciones = await _repositorioPublicacion.GetAllAsync();
            return publicaciones.Where(filtro);
        }

        public async Task<Comentario> ObtenerComentarioPorIdAsync(int idComentario)
        {
            Comentario? c = await _repositorioComentario.GetByIdAsync(idComentario);
            if (c == null)
                throw new KeyNotFoundException("Comentario no encontrado.");
            return c;
        }

        public async Task<Publicacion> CrearPublicacionAsync(int idAutor, string contenido, ImageData foto)
        {
            // devuelve la url de la foto dentro del objeto foto
            await _photoService.UploadPhotoAsync(foto);

            var publicacion = new Publicacion(idAutor, contenido, foto.Url!, foto.FileName);
            await _repositorioPublicacion.AddAsync(publicacion);
            await _repositorioPublicacion.SaveChangesAsync();
            return publicacion;
        }

        public async Task ActualizarContenidoPublicacionAsync(int idPublicacion, string nuevoContenido)
        {
            var publicacion = await _repositorioPublicacion.GetByIdAsync(idPublicacion);

            if (publicacion == null)
                throw new KeyNotFoundException("Publicación no encontrada.");

            publicacion.ActualizarContenido(nuevoContenido);
            await _repositorioPublicacion.UpdateAsync(publicacion);
            await _repositorioPublicacion.SaveChangesAsync();
        }

        public async Task ActualizarFotoPublicacionAsync(int idPublicacion, ImageData nuevaFoto)
        {
            if (nuevaFoto == null)
                throw new ArgumentNullException("La foto a actulizar no puede ser nula");

            var publicacion = await _repositorioPublicacion.GetByIdAsync(idPublicacion);

            if (publicacion == null)
                throw new KeyNotFoundException("Publicación no encontrada.");

            // devuelve la url de la foto dentro del objeto foto
            await _photoService.UploadPhotoAsync(nuevaFoto);

            await _photoService.DeletePhotoAsync(publicacion.NombreFoto);

            publicacion.CambiarFoto(nuevaFoto.Url!);
            publicacion.CambiarNombreFoto(nuevaFoto.FileName);
            await _repositorioPublicacion.UpdateAsync(publicacion);
            await _repositorioPublicacion.SaveChangesAsync();
        }

        public async Task AgregarComentarioAsync(int idPublicacion, int idUsuario, string texto)
        {
            var publicacion = await _repositorioPublicacion.GetByIdAsync(idPublicacion);
            /*var usuario = await _repositorioUsuario.GetByIdAsync(idUsuario);  //esto genera error con EF
            if (usuario == null)
                throw new KeyNotFoundException("Usuario no encontrado.");*/

            if (publicacion == null)
                throw new KeyNotFoundException("Publicación no encontrada.");



            // todo cambie aca id por objeto usuario
            publicacion.AgregarComentario(idUsuario, texto);
            await _repositorioPublicacion.UpdateAsync(publicacion);
            await _repositorioPublicacion.SaveChangesAsync();
        }

        public async Task EditarComentarioAsync(int idPublicacion, int idComentario, string nuevoTexto)
        {
            var publicacion = await _repositorioPublicacion.GetByIdAsync(idPublicacion);

            if (publicacion == null)
                throw new KeyNotFoundException("Publicación no encontrada.");

            publicacion.EditarComentario(idComentario, nuevoTexto);
            await _repositorioPublicacion.UpdateAsync(publicacion);
            await _repositorioPublicacion.SaveChangesAsync();
        }

        public async Task EliminarPublicacionAsync(int idPublicacion)
        {
            var publicacion = await _repositorioPublicacion.GetByIdAsync(idPublicacion);

            if (publicacion == null)
                throw new KeyNotFoundException("Publicación no encontrada.");

            await _photoService.DeletePhotoAsync(publicacion.NombreFoto);
            await _repositorioPublicacion.DeleteAsync(publicacion);
            await _repositorioPublicacion.SaveChangesAsync();
        }

        public async Task EliminarComentarioAsync(int idPublicacion, int idComentario)
        {
            var publicacion = await _repositorioPublicacion.GetByIdAsync(idPublicacion);

            if (publicacion == null)
                throw new KeyNotFoundException("Publicación no encontrada.");

            publicacion.EliminarComentario(idComentario);
            await _repositorioPublicacion.UpdateAsync(publicacion);
            await _repositorioPublicacion.SaveChangesAsync();
        }

        public async Task AgregarReaccionAsync(int idPublicacion, int idUsuario, int idTipo)
        {
            var publicacion = await _repositorioPublicacion.GetByIdAsync(idPublicacion);

            if (publicacion == null)
                throw new KeyNotFoundException("Publicación no encontrada.");

            publicacion.AgregarReaccion(idUsuario, idTipo);
            await _repositorioPublicacion.UpdateAsync(publicacion);
            await _repositorioPublicacion.SaveChangesAsync();
        }

        public async Task AgregarReaccionAComentarioAsync(int idPublicacion, int idComentario, int idUsuario, int idTipo)
        {
            var publicacion = await _repositorioPublicacion.GetByIdAsync(idPublicacion);

            if (publicacion == null)
                throw new KeyNotFoundException("Publicación no encontrada.");

            publicacion.AgregarReaccionAComentario(idComentario, idUsuario, idTipo);
            await _repositorioPublicacion.UpdateAsync(publicacion);
            await _repositorioPublicacion.SaveChangesAsync();
        }



    }
}
