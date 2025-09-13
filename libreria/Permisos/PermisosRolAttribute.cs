using libreria.Controllers;
using libreria.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;

namespace libreria.Permisos
{
    public class PermisosRolAttribute : ActionFilterAttribute
    {
        // atributos 
        private int idrol;

        //constructor

        public PermisosRolAttribute(int _idrol)
        {
            this.idrol = _idrol;
        }
        //el metodo override sirve para sobre escribir una accion ya existente 
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var sessionUsuario = HttpContext.Current.Session["Usuario"] as Models.Login;
            if (sessionUsuario == null)
            {
                filterContext.Result = new RedirectResult("~/Logins/IniciarSesion");
            }
            else if (sessionUsuario.Permiso < this.idrol) 
            {
                filterContext.Result = new RedirectResult("~/Home/SinPermiso");
            }
                base.OnActionExecuting(filterContext);
        }
    }
}