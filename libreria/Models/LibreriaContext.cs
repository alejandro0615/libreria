using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Linq;
using System.Web;

namespace libreria.Models
{
    public class LibreriaContext:DbContext
    {
        //constructor
        public LibreriaContext(): base("DefaultConnection") 
        {
                
        }
        //protege la eliminacion en cascada
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<OneToManyCascadeDeleteConvention>();
        }
        //crear los DbSet para la creacion de las entidades 
        public DbSet <Libro>Libros { get; set; }

        public DbSet<Ejemplar> Ejemplares { get; set; }
        public DbSet<Login> Logins { get; set; }
    }
}