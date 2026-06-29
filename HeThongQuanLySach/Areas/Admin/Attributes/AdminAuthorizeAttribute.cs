using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace HeThongQuanLySach.Attributes
{
    public class AdminAuthorizeAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var role = context.HttpContext.Session.GetString("VaiTro");

            if (string.IsNullOrEmpty(role))
            {
                context.Result = new RedirectToActionResult(
                    "Login",
                    "Account",
                    null);

                return;
            }

            if (role != "Admin")
            {
                context.Result = new RedirectToActionResult(
                    "Index",
                    "Home",
                    null);

                return;
            }

            base.OnActionExecuting(context);
        }
    }
}