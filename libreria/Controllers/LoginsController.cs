using libreria.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using libreria.Permisos;

namespace libreria.Controllers
{
    public class LoginsController : Controller
    {
        // GET: Libros
        private LibreriaContext db = new LibreriaContext();

        [SessionAuthorize]
        [PermisosRol(1)]
        [HttpGet] //entrega resultados al usuario
        public ActionResult Index() //comentario
        {
            return View(db.Logins.ToList()); //select * from Municipios            
        }

        [SessionAuthorize]
        [PermisosRol(4)]
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [SessionAuthorize]
        [PermisosRol(4)]
        [HttpPost]
        public ActionResult Create(Login login)
        {
            // insert into Municipios(nombre) values(municipio.nombre)
            try
            {
                db.Logins.Add(login);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (Exception e)
            {
                if (e.InnerException != null && e.InnerException.InnerException != null
                   && e.InnerException.InnerException.Message.Contains("IndexDocumento"))
                {
                    ViewBag.Doc = "No se pueden registrar Documentos repetidos!!!";
                }
                else if (e.InnerException != null && e.InnerException.InnerException != null
                   && e.InnerException.InnerException.Message.Contains("IndexUsuario"))
                {
                    ViewBag.Usu = "No se pueden registrar Usuario repetidos!!!";
                }
                else if (e.InnerException != null && e.InnerException.InnerException != null
                   && e.InnerException.InnerException.Message.Contains("IndexCorreo"))
                {
                    ViewBag.Cor = "No se pueden registrar correos repetidos!!!";
                }
                else
                {
                    ViewBag.Error = e.Message; ;
                }
                return View(login);
            }

        }

        [HttpGet]
        [SessionAuthorize]
        [PermisosRol(4)]
        public ActionResult Edit(int? id)
        {
            // select * from Municipio where MunicipioId= id
            Login login = db.Logins.Find(id);
            if (login != null)
            {
                return View(login);
            }
            return View();
        }

        [HttpPost]
        [SessionAuthorize]
        [PermisosRol(4)]
        public ActionResult Edit(Login login)
        {
            if (ModelState.IsValid)
            {
                //update Municipio set nombre= municipio.nombre where id= municipio.MunicipioId
                try
                {
                    db.Entry(login).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (Exception e)
                {
                    if (e.InnerException != null && e.InnerException.InnerException != null
                    && e.InnerException.InnerException.Message.Contains("IndexDocumento"))
                    {
                        ViewBag.Doc = "No se pueden registrar Documentos repetidos!!!";
                    }
                    else if (e.InnerException != null && e.InnerException.InnerException != null
                       && e.InnerException.InnerException.Message.Contains("IndexUsuario"))
                    {
                        ViewBag.Usu = "No se pueden registrar Usuario repetidos!!!";
                    }
                    else if (e.InnerException != null && e.InnerException.InnerException != null
                       && e.InnerException.InnerException.Message.Contains("IndexCorreo"))
                    {
                        ViewBag.Cor = "No se pueden registrar correos repetidos!!!";
                    }
                    return View(login);
                }
            }
            return View(login);
        }

        [HttpGet]
        [SessionAuthorize]
        [PermisosRol(4)]
        public ActionResult Details(int? id)
        {
            // select * from Municipio where MunicipioId= id
            Login login = db.Logins.Find(id);
            if (login != null)
            {
                return View(login);
            }
            return View();
        }
        [SessionAuthorize]
        [PermisosRol(4)]
        public ActionResult Delete(int id)
        {
            Login login = db.Logins.Find(id);
            if (login != null )
            {
                try
                {
                    db.Logins.Remove(login);
                    db.SaveChanges();

                }
                catch (Exception e)
                {
                    if (e.InnerException != null && e.InnerException.InnerException != null)
                    {
                        TempData["Error"] = "No se puede eliminar usuario";
                    }
                    else
                    {
                        TempData["Error"] = e.Message;
                    }
                }
            }
            return RedirectToAction("Index");

        }

        [HttpGet]
        [AllowAnonymous]

        public ActionResult IniciarSesion() 
        {
            return View();
        }
        [AllowAnonymous]
        [HttpPost]
        public ActionResult IniciarSesion(LoginView login)
        {
            if (ModelState.IsValid)
            {
                var user = db.Logins.FirstOrDefault(u => u.Usuario == login.Usuario &&
                u.Pass == login.Pass);
                if (user != null)
                {
                    FormsAuthentication.SetAuthCookie(user.Usuario, false);
                    Session["Usuario"] = user;
                    Session["Rol"] = user.Permiso;
                    VariablesGlobales.valorPermiso = user.Permiso;
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ViewBag.Validar = "error de inicio de sesion, valide porfavor sus credenciales";
                    return View(login);
                }
            }
            return View(login);
        }
        [HttpGet]
        [AllowAnonymous]

        public ActionResult Salir()
        {
            //cierra la autenticacion
           FormsAuthentication.SignOut();
            //limpiamos la variable de sesion 
            Session.Clear();
            Session.Abandon();

            return RedirectToAction("IniciarSesion");
        }
    }
}