using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace libreria.Permisos
{
    public class SessionAuthorizeAttribute:AuthorizeAttribute
    {
        protected override bool AuthorizeCore(HttpContextBase httpContext) 
        {
            //verificamos si el usuario permanece activo
            if (!httpContext.User.Identity.IsAuthenticated || httpContext.Session["Usuario"] == null) 
            {
                return false;
            }
            return true;
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {   //si no esta autorizado se redirige al inicio de sesion

            filterContext.Result = new RedirectResult("~/Logins/IniciarSesion");
        }
    }

}