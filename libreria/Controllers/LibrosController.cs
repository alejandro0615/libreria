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
    [SessionAuthorize]
    public class LibrosController : Controller
    {
        // GET: Libros
        private LibreriaContext db = new LibreriaContext();
        
        //[HttpGet] //entrega resultados al usuario
        [PermisosRol(1)]
        public ActionResult Index() //comentario
        {
            return View(db.Libros.ToList()); //select * from Municipios            
        }

        //[HttpGet]
        [PermisosRol(4)]
        public ActionResult Create()
        {
            return View();
        }
        
        //[HttpPost]
        [PermisosRol(4)]
        public ActionResult Create(Libro libro)
        {
            // insert into Municipios(nombre) values(municipio.nombre)
            try
            {
                db.Libros.Add(libro);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (Exception e)
            {
                if (e.InnerException != null && e.InnerException.InnerException != null
                   && e.InnerException.InnerException.Message.Contains("IndexTitulo"))
                {
                    ViewBag.Titulo = "No se pueden registrar titulos repetidos!!!";
                }
                else if (e.InnerException != null && e.InnerException.InnerException != null
                   && e.InnerException.InnerException.Message.Contains("IndexISBN"))
                {
                    ViewBag.Isbn = "No se pueden registrar ISBN repetidos!!!";
                }
                else
                {
                    ViewBag.Error = e.Message; ;
                }
                return View(libro);
            }

        }
        
        [HttpGet]
        [PermisosRol(4)]
        public ActionResult Edit(int? id)
        {
            // select * from Municipio where MunicipioId= id
            Libro libro = db.Libros.Find(id);
            if (libro != null)
            {
                return View(libro);
            }
            return View();
        }
        
        [HttpPost]
        [PermisosRol(4)]
        public ActionResult Edit(Libro libro)
        {
            if (ModelState.IsValid)
            {
                //update Municipio set nombre= municipio.nombre where id= municipio.MunicipioId
                try
                {
                    db.Entry(libro).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (Exception e)
                {
                    if (e.InnerException != null && e.InnerException.InnerException != null
                        && e.InnerException.InnerException.Message.Contains("IndexTitulo"))
                    {
                        ViewBag.Titulo = "No se pueden registrar titulos repetidos!!!";
                    }
                    else if (e.InnerException != null && e.InnerException.InnerException != null
                       && e.InnerException.InnerException.Message.Contains("IndexISBN"))
                    {
                        ViewBag.Isbn = "No se pueden registrar ISBN repetidos!!!";
                    }
                    else
                    {
                        ViewBag.Error = e.Message; ;
                    }
                    return View(libro);
                }
            }
            return View(libro);
        }
        
        [HttpGet]
        [PermisosRol(4)]
        public ActionResult Details(int? id)
        {
            // select * from Municipio where MunicipioId= id
            Libro libro = db.Libros.Find(id);
            if (libro != null)
            {
                return View(libro);
            }
            return View();
        }
        [PermisosRol(4)]
        public ActionResult Delete(int id)
        {
            Libro libro = db.Libros.Find(id);
            if (libro != null && VariablesGlobales.valorPermiso == 4)
            {
                try
                {
                    db.Libros.Remove(libro);
                    db.SaveChanges();

                }
                catch (Exception e)
                {
                    if (e.InnerException != null && e.InnerException.InnerException != null &&
                        e.InnerException.InnerException.Message.Contains("REFERENCE"))
                    {
                        TempData["Error"] = "No se puede eliminar un Libro con ejemplares"; 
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
