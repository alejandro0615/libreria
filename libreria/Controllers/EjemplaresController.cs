using libreria.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using libreria.Permisos;

namespace libreria.Controllers
{
    public class EjemplaresController : Controller
    {
        //Crear una instancia del contexto
        private LibreriaContext db = new LibreriaContext();
        [SessionAuthorize]
        [PermisosRol(1)]
        [HttpGet]
        public ActionResult Index()
        {
            var ejemplar = db.Ejemplares.Include(l => l.Libro);
            return View(db.Ejemplares.ToList());
        }
        [SessionAuthorize]
        [PermisosRol(4)]
        [Authorize]
        [HttpGet]
        public ActionResult Create()
        {
            ViewBag.LibroId = new SelectList(db.Libros, "LibroId", "Titulo");
            return View();
        }
        [SessionAuthorize]
        [PermisosRol(4)]
        [HttpPost]
        public ActionResult Create(Ejemplar ejemplar)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    db.Ejemplares.Add(ejemplar);
                    db.SaveChanges();
                    return RedirectToAction("Index");

                }
                catch (Exception e)
                {
                    if (e.InnerException != null && e.InnerException.InnerException != null
                        && e.InnerException.InnerException.Message.Contains("IndexCodigo"))
                    {
                        ViewBag.Cod = "No se pueden registrar codigos repetidos!!!";
                    }
                    else
                    {
                        ViewBag.Error = e.Message; ;
                    }
                    ViewBag.LibroId = new SelectList(db.Libros, "LibroId", "titulo", ejemplar.LibroId);
                    return View(ejemplar);
                }
            }
            ViewBag.LibroId = new SelectList(db.Libros, "LibroId", "titulo", ejemplar.LibroId);
            return View(ejemplar);
        }

        [SessionAuthorize]
        [PermisosRol(4)]
        [HttpGet]
        public ActionResult Edit(int? id)
        {
            if (id != null)
            {
                //Torneo torneo = db.Torneos.Find(id);
                var ejemplar = db.Ejemplares.Find(id);
                if (ejemplar != null)
                {
                    ViewBag.LibroId = new SelectList(db.Libros, "LibroId", "titulo", ejemplar.LibroId);
                    return View(ejemplar);
                }
            }
            return View();
        }
        [SessionAuthorize]
        [PermisosRol(4)]
        [HttpPost]
        public ActionResult Edit(Ejemplar ejemplar)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    db.Entry(ejemplar).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("Index");

                }
                catch (Exception e)
                {
                    if (e.InnerException != null && e.InnerException.InnerException != null
                         && e.InnerException.InnerException.Message.Contains("IndexCodigo"))
                    {
                        ViewBag.Cod = "No se pueden registrar codigos repetidos!!!";
                    }
                    else
                    {
                        ViewBag.Error = e.Message;
                    }
                    ViewBag.LibroId = new SelectList(db.Libros, "LibroId", "titulo", ejemplar.LibroId);
                    return View(ejemplar);
                }

            }
            ViewBag.LibroId = new SelectList(db.Libros, "LibroId", "titulo", ejemplar.LibroId);
            return View(ejemplar);
        }
        [SessionAuthorize]
        [PermisosRol(4)]
        [HttpGet]
        public ActionResult Details(int? id)
        {
            if (id != null)
            {
                //Torneo torneo = db.Torneos.Find(id);
                var ejemplar = db.Ejemplares.Find(id);
                if (ejemplar != null)
                {
                    ViewBag.LibroId = new SelectList(db.Libros, "LibroId", "titulo", ejemplar.LibroId);
                    return View(ejemplar);
                }
            }
            return View();
        }

        [SessionAuthorize]
        [PermisosRol(4)]
        public ActionResult Delete(int id)
        {
            Ejemplar ejemplar = db.Ejemplares.Find(id);
            if (ejemplar != null)
            {
                try
                {
                    db.Ejemplares.Remove(ejemplar);
                    db.SaveChanges();

                }
                catch (Exception e)
                {
                    if (e.InnerException != null && e.InnerException.InnerException != null &&
                        e.InnerException.InnerException.Message.Contains("REFERENCE"))
                    {
                        TempData["Error"] = "No se puede eliminar un Ejemplares prestados ";
                    }
                    else
                    {
                        TempData["Error"] = e.Message;
                    }
                }
            }
            return RedirectToAction("Index");

        }


    }
}