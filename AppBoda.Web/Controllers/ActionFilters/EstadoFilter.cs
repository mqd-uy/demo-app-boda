using AppBoda.Web.Models;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AppBoda.Web.Controllers.ActionFilters
{
    public class EstadoFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            AppState _appState = context.HttpContext.RequestServices.GetService<AppState>();

            // anonimizado para repo público
            DateTime fechaApertura = new DateTime();
            if (DateTime.UtcNow > fechaApertura && _appState.Estado == State.Previa)
                _appState.Estado = State.Normal;

            switch (_appState.Estado)
            {
                case State.Normal:
                    break;
                case State.Previa:
                    context.Result = new Microsoft.AspNetCore.Mvc.ViewResult() { ViewName = "/Views/Shared/Previa.cshtml" };
                    break;
                case State.Suspendida:
                    if (context.HttpContext.Request.Method.ToLower() == "post")
                        context.Result = new Microsoft.AspNetCore.Mvc.ViewResult() { ViewName = "/Views/Shared/Suspendida.cshtml" };
                    break;
                case State.Cancelada:
                    context.Result = new Microsoft.AspNetCore.Mvc.ViewResult() { ViewName = "/Views/Shared/Cancelada.cshtml" };
                    break;
            }
        }
    }
}
