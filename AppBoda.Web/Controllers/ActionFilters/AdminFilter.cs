using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace AppBoda.Web.Controllers.ActionFilters
{
    public class AdminFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var viewData = context.Controller.GetType().GetProperty("ViewData")?.GetValue(context.Controller) as ViewDataDictionary;

            if (context.HttpContext.Session.Keys.Contains("user"))
            {
                if (viewData != null)
                    viewData["admin"] = true;
            }
            else
            {
                if (viewData != null)
                    viewData["admin"] = false;

                if (context.Controller.GetType().Name == "AdminController")
                    context.Result = new Microsoft.AspNetCore.Mvc.RedirectToActionResult("Login", "Admin", null);
            }
        }
    }
}
