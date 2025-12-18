using Microsoft.AspNetCore.Mvc;
using AppBoda.Domain.Entities;
using AppBoda.Application.DTOs;
using AppBoda.Application.Interfaces;
using AppBoda.Web.Controllers.ActionFilters;
using AppBoda.Web.Utils;

namespace AppBoda.Web.Controllers
{
    [VerificarCookieUsuarioFilter]
    [AdminFilter]
    [EstadoFilter]
    public class PublicacionesController : Controller
    {
        private readonly IPublicacionService _publicacionService;

        public PublicacionesController(IPublicacionService publicacionService)
        {
            _publicacionService = publicacionService;
        }

        // /**** prueba de manejo de excepciones
        public IActionResult Error()
        {
            Publicacion a = null;
            a.ActualizarContenido("hola");
            return BadRequest();
        }

        // GET: Publicaciones
        public async Task<IActionResult> Index()
        {
            var publicaciones = await _publicacionService.ObtenerTodasLasPublicacionesAsync();
            return View(publicaciones);
        }

        // GET: Publicaciones
        public async Task<IActionResult> PublicacionesAutor(int? id)
        {
            if (id == null)
            {
                id = ObtenerIdDesdeCookie();
                ViewBag.IsOwner = true;
            }
            else if (id == ObtenerIdDesdeCookie())
            {
                ViewBag.IsOwner = true;
            }
            var publicaciones = await _publicacionService.ObtenerPublicacionesPorAutorAsync((int)id);
            return View(publicaciones);
        }

        // GET: Publicaciones/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();
            try
            {
                var publicacion = await _publicacionService.ObtenerPublicacionPorIdAsync((int)id);
                ViewBag.UsuarioId = ObtenerIdDesdeCookie();
                return View(publicacion);
            }
            catch (Exception)
            {
                return NotFound("La publicación fue eliminada");
            }
        }

        // GET: Publicaciones/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Publicaciones/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Contenido")] Publicacion publicacion, IFormFile foto)
        {
            if (foto == null || foto.Length == 0)
            {
                ModelState.AddModelError(string.Empty, "Debe subir una foto para publicar.");
                return View(publicacion);
            }

            publicacion.AutorId = ObtenerIdDesdeCookie();
            const int maxSizeInBytes = 3 * 1024 * 1024;

            Stream stream = foto.Length > maxSizeInBytes
                ? await ImageSharp.ReducirImagen(foto, 100, 1920)
                : foto.OpenReadStream();
            ImageData image = new ImageData($"pub_{publicacion.AutorId}", foto.ContentType, stream);
            try
            {
                await _publicacionService.CrearPublicacionAsync(publicacion.AutorId, publicacion.Contenido, image);
            }
            catch (Exception e)
            {
                ModelState.AddModelError(string.Empty, "Error al crear la publicación.");
                return View(publicacion);
            }
            finally
            {
                stream.Close();
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Publicaciones/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();
            try
            {
                var publicacion = await _publicacionService.ObtenerPublicacionPorIdAsync((int)id);
                var usuarioId = ObtenerIdDesdeCookie();
                if (usuarioId != publicacion.AutorId)
                    return RedirectToAction(nameof(UsuariosController.Create), "usuarios");
                return View(publicacion);
            }
            catch (Exception)
            {
                return NotFound("La publicación no existe");
            }
        }

        // POST: Publicaciones/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,AutorId,Contenido")] Publicacion publicacion, IFormFile nuevaFoto)
        {
            if (id != publicacion.Id)
                return NotFound();

            var usuarioId = ObtenerIdDesdeCookie();
            if (usuarioId != publicacion.AutorId)
                return RedirectToAction(nameof(UsuariosController.Create), "usuarios");

            try
            {
                await _publicacionService.ActualizarContenidoPublicacionAsync(id, publicacion.Contenido);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(publicacion);
            }
            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: Publicaciones/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();
            try
            {
                var publicacion = await _publicacionService.ObtenerPublicacionPorIdAsync((int)id);
                var usuarioId = ObtenerIdDesdeCookie();
                if (usuarioId != publicacion.AutorId)
                    return RedirectToAction(nameof(UsuariosController.Create), "Usuarios");

                return View(publicacion);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        // POST: Publicaciones/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var publicacion = await _publicacionService.ObtenerPublicacionPorIdAsync(id);
                var usuarioId = ObtenerIdDesdeCookie();
                if (usuarioId != publicacion.AutorId)
                    return RedirectToAction(nameof(UsuariosController.Create), "Usuarios");
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
            try
            {
                await _publicacionService.EliminarPublicacionAsync(id);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Comentar(int? id)
        {
            if (id == null)
                return NotFound();
            try
            {
                var publicacion = await _publicacionService.ObtenerPublicacionPorIdAsync((int)id);
                ViewBag.Publicacion = publicacion;
                return View();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Comentar([Bind("Texto,PublicacionId")] Comentario comentario)
        {
            comentario.AutorId = ObtenerIdDesdeCookie();
            try
            {
                await _publicacionService.AgregarComentarioAsync(comentario.PublicacionId, comentario.AutorId, comentario.Texto);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                try
                {
                    var publicacion = await _publicacionService.ObtenerPublicacionPorIdAsync(comentario.PublicacionId);
                    ViewBag.Publicacion = publicacion!;
                    return View(comentario);
                }
                catch (Exception e)
                {
                    return NotFound(e.Message);
                }
            }
            return RedirectToAction(nameof(Details), new { id = comentario.PublicacionId });
        }

        [HttpPost]
        public async Task<IActionResult> Reaccionar(int idPublicacion, int idTipo)
        {
            var idUsuario = ObtenerIdDesdeCookie();
            try
            {
                await _publicacionService.AgregarReaccionAsync(idPublicacion, idUsuario, idTipo);
                var publicacion = await _publicacionService.ObtenerPublicacionPorIdAsync(idPublicacion);
                if (publicacion == null)
                    return NotFound("La publicación no existe");

                var reaccionesPorTipo = publicacion.Reacciones
                    .GroupBy(r => r.TipoId) // ver tipo en tabla de tipo de reaccion
                    .ToDictionary(g => g.Key, g => g.Count());

                return Json(new { success = true, reaccionesPorTipo });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        [HttpPost]
        public async Task<IActionResult> ReaccionarComentario(int idPublicacion, int idComentario, int idTipo)
        {
            var idUsuario = ObtenerIdDesdeCookie();
            try
            {
                await _publicacionService.AgregarReaccionAComentarioAsync(idPublicacion, idComentario, idUsuario, idTipo);
                var comentario = await _publicacionService.ObtenerComentarioPorIdAsync(idComentario);

                var reaccionesPorTipo = comentario.Reacciones
                    .GroupBy(r => r.TipoId) // ver tipo en tabla de tipo de reaccion
                    .ToDictionary(g => g.Key, g => g.Count());

                return Json(new { success = true, reaccionesPorTipo });
            }
            catch (Exception)
            {
                return NotFound("El comentario fue eliminado");
            }
        }

        public async Task<IActionResult> EditComentario(int idPublicacion, int idComentario)
        {
            try
            {
                var comentario = await _publicacionService.ObtenerComentarioPorIdAsync(idComentario);
                return View(comentario);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditComentario([Bind("Id,Texto,PublicacionId,AutorId")] Comentario comentario)
        {
            var usuarioId = ObtenerIdDesdeCookie();
            if (usuarioId != comentario.AutorId)
                return RedirectToAction(nameof(UsuariosController.Create), "Usuarios");

            try
            {
                await _publicacionService.EditarComentarioAsync(comentario.PublicacionId, comentario.Id, comentario.Texto);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(comentario);
            }
            return RedirectToAction(nameof(Details), new { id = comentario.PublicacionId });
        }

        // GET: Publicaciones/DeleteComentario/5
        public async Task<IActionResult> DeleteComentario(int? id)
        {
            if (id == null)
                return NotFound();

            try
            {
                var comentario = await _publicacionService.ObtenerComentarioPorIdAsync((int)id);
                var usuarioId = ObtenerIdDesdeCookie();
                if (usuarioId != comentario.AutorId)
                    return RedirectToAction(nameof(UsuariosController.Create), "Usuarios");

                return View(comentario);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }

        }

        // POST: Publicaciones/Delete/5
        [HttpPost, ActionName("DeleteComentario")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteComentarioConfirmed(int id)
        {
            Comentario? comentario = null;
            try
            {
                comentario = await _publicacionService.ObtenerComentarioPorIdAsync(id);
                var usuarioId = ObtenerIdDesdeCookie();
                if (usuarioId != comentario.AutorId)
                    return RedirectToAction(nameof(UsuariosController.Create), "Usuarios");
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
            try
            {
                await _publicacionService.EliminarComentarioAsync(comentario.PublicacionId, comentario.Id);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
            return RedirectToAction(nameof(Details), new { id = comentario.PublicacionId });
        }

        private int ObtenerIdDesdeCookie()
        {
            if (Request.Cookies.TryGetValue("usuario_id", out var token))
            {
                return int.Parse(token);
            }
            return 0;
        }

        private ViewResult NotFound(string message = "No encontramos ese elemento")
        {
            Response.StatusCode = 404;
            ViewBag.ErrorMessage = message;
            return View("NotFound");
        }
    }
}
