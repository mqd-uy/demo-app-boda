using AppBoda.Application.DTOs;
using AppBoda.Application.Interfaces;
using AppBoda.Domain.Entities;
using AppBoda.Web.Controllers.ActionFilters;
using AppBoda.Web.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AppBoda.Web.Controllers
{
    [VerificarCookieUsuarioFilter]
    [AdminFilter]
    [EstadoFilter]
    public class UsuariosController : Controller
    {
        private readonly IUsuarioService _usuarioService;

        public UsuariosController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        // GET: Usuarios
        public async Task<IActionResult> Index()
        {
            if (ViewBag.Admin)
                return View(await _usuarioService.ObtenerTodosLosUsuariosAsync());

            return RedirectToAction("Details");
        }

        // GET: Usuarios/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                id = ObtenerIdDesdeCookie();

            try
            {
                var usuario = await _usuarioService.ObtenerUsuarioPorIdAsync((int)id);
                ViewBag.IdUsuario = ObtenerIdDesdeCookie();
                return View(usuario);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el usuario: {ex.Message}");
                return NotFound();
            }

        }

        // GET: Usuarios/Perfil
        public IActionResult Perfil()
        {
            var idUsuario = ObtenerIdDesdeCookie();
            return RedirectToAction(nameof(Details), new { id = idUsuario });
        }

        // GET: Usuarios/Create
        public IActionResult Create()
        {
            CargarOpcionesSelectSexoEInvitadoEnViewBag();
            return View();
        }


        // POST: Usuarios/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,Sexo,InvitadoDe,Parentesco")] Usuario usuario, IFormFile fotoPerfil)
        {
            Stream? stream = null; // Inicializar a null para evitar errores de compilación
            ImageData? image = null; // Inicializar a null para manejar el caso de que no haya foto

            if (fotoPerfil != null && fotoPerfil.Length > 0)
            {
                const int maxSizeInBytes = 2 * 1024 * 1024;

                if (fotoPerfil.Length > maxSizeInBytes)
                {
                    stream = await ImageSharp.ReducirImagen(fotoPerfil, 95, 512);
                    image = new ImageData("new_foto-perfil", "image/jpeg", stream);
                }
                else
                {
                    stream = fotoPerfil.OpenReadStream();
                    image = new ImageData("new_foto-perfil", fotoPerfil.ContentType, stream);
                }
            }

            try
            {
                var usuarioCreado = await _usuarioService.CrearUsuarioAsync(usuario.Nombre, usuario.Sexo, usuario.InvitadoDe, usuario.Parentesco, image);
                // Establecer cookie con el id del usuario y el guid
                var options = new CookieOptions
                {
                    HttpOnly = true,
                    Expires = DateTime.UtcNow.AddDays(20)
                };
                Response.Cookies.Append("usuario_id", usuarioCreado.Id.ToString(), options);
                Response.Cookies.Append("usuario_guid", usuarioCreado.Token.ToString(), options);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Ocurrió un error al crear el usuario.");
                CargarOpcionesSelectSexoEInvitadoEnViewBag();
                return View(usuario); // Importante: Devolver la vista con el modelo para mostrar errores
            }
            finally
            {
                stream?.Dispose();
            }

            return RedirectToAction(nameof(Index), "Publicaciones");
        }

        // GET: Usuarios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            var idUsuario = ObtenerIdDesdeCookie();
            if (idUsuario != id)
                return NotFound();

            var usuario = await _usuarioService.ObtenerUsuarioPorIdAsync(idUsuario);

            if (usuario == null)
                return NotFound();

            CargarOpcionesSelectSexoEInvitadoEnViewBag();
            return View(usuario);
        }

        // POST: Usuarios/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Sexo,InvitadoDe,Parentesco")] Usuario usuario, IFormFile? fotoPerfil)
        {
            var idUsuario = ObtenerIdDesdeCookie();

            if (idUsuario != usuario.Id)
                return NotFound();

            Stream? stream = null; // Inicializar a null para evitar errores de compilación
            ImageData? image = null;

            if (fotoPerfil != null && fotoPerfil.Length > 0)
            {
                const int maxSizeInBytes = 3 * 1024 * 1024;

                stream = fotoPerfil.Length > maxSizeInBytes
                    ? await ImageSharp.ReducirImagen(fotoPerfil, 95, 512)
                    : fotoPerfil.OpenReadStream();
                image = new ImageData($"{idUsuario}_foto-perfil", fotoPerfil.ContentType, stream);
            }
            try
            {
                if (image != null)
                    await _usuarioService.ActualizarFotoPerfilAsync(idUsuario, image);

                await _usuarioService.ActualizarUsuarioAsync(idUsuario, usuario.Nombre, usuario.Sexo, usuario.InvitadoDe, usuario.Parentesco);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Ocurrió un error al crear el usuario.");
                CargarOpcionesSelectSexoEInvitadoEnViewBag();
                return View(usuario); // Importante: Devolver la vista con el modelo para mostrar errores
            }
            finally
            {
                stream?.Dispose();
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: Usuarios/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            // todo: chequear admin
            var idUsuario = ObtenerIdDesdeCookie();

            if (idUsuario != id)
                return NotFound();

            var usuario = await _usuarioService.ObtenerUsuarioPorIdAsync(idUsuario);
            return View(usuario);
        }

        // POST: Usuarios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // todo: chequear admin
            var idUsuario = ObtenerIdDesdeCookie();

            await _usuarioService.EliminarUsuarioAsync(idUsuario);
            return RedirectToAction(nameof(Index));
        }

        private void CargarOpcionesSelectSexoEInvitadoEnViewBag()
        {
            ViewBag.SelectOptionsSexo = new List<SelectListItem>() {
                new SelectListItem("Hombre", "0"),
                new SelectListItem("Mujer", "1")
            };
            ViewBag.SelectOptionsInvitadoDe = new List<SelectListItem>() {
                new SelectListItem("Novio", "0"),
                new SelectListItem("Novia", "1")
            };
        }

        public async Task<IActionResult> Dedicatorias()
        {
            var idUsuario = ObtenerIdDesdeCookie();
            try
            {
                var dedicatorias = await _usuarioService.ObtenerDedicatoriasAsync();
                var usuario = await _usuarioService.ObtenerUsuarioPorIdAsync(idUsuario);
                ViewBag.Usuario = usuario;
                return View(dedicatorias);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener las dedicatorias: {ex.Message}");
                return RedirectToAction("Index");
            }
        }

        public async Task<IActionResult> CrearDedicatoria()
        {
            var idUsuario = ObtenerIdDesdeCookie();
            try
            {
                var usuario = await _usuarioService.ObtenerUsuarioPorIdAsync(idUsuario);
                ViewBag.Contenido = usuario.Dedicatoria?.Contenido;
            }
            catch (Exception ex)
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearDedicatoria(string contenido)
        {
            var idUsuario = ObtenerIdDesdeCookie();
            try
            {
                await _usuarioService.CrearDedicatoriaAsync(idUsuario, contenido);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Ocurrió un error al crear la dedicatoria.");
                return View();
            }
            return RedirectToAction(nameof(Dedicatorias));
        }

        public async Task<IActionResult> DeleteDedicatoria()
        {
            var idUsuario = ObtenerIdDesdeCookie();
            try
            {
                var usuario = await _usuarioService.ObtenerUsuarioPorIdAsync(idUsuario);
                return View(usuario);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Ocurrió un error eliminando la dedicatoria.");
            }
            return View();
        }
        [HttpPost, ActionName("DeleteDedicatoria")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteDedicatoriaConfirmed()
        {
            var idUsuario = ObtenerIdDesdeCookie();
            try
            {
                await _usuarioService.EliminarDedicatoriaAsync(idUsuario);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Ocurrió un error eliminando la dedicatoria.");
                return View();
            }
            return RedirectToAction(nameof(Dedicatorias));
        }

        private int ObtenerIdDesdeCookie()
        {
            if (Request.Cookies.TryGetValue("usuario_id", out string? idUsuario))
                return int.Parse(idUsuario);
            return 0;
        }

    }
}
