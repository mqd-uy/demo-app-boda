using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AppBoda.Web.Controllers.ActionFilters
{
    public class VerificarCookieUsuarioFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // Nombre de la acción actual
            var actionName = context.ActionDescriptor.RouteValues["action"];
            var controllerName = context.ActionDescriptor.RouteValues["controller"];

            // Excluir acciones específicas (en este caso, "Create")
            if (controllerName?.ToLower() == "usuarios" && actionName?.ToLower() == "create")
                return;

            var request = context.HttpContext.Request;
            if (!request.Cookies.ContainsKey("usuario_id"))
            {
                // Redirigir a la acción de creación de usuario si no existe la cookie
                context.Result = new RedirectToActionResult("Create", "Usuarios", null);
            }
        }

    }

}
