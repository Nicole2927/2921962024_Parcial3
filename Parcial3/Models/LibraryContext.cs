using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace Parcial3.Models
{

    public class LibraryContext : DbContext
    {
       
        public LibraryContext() : base("name=LibraryContext")
        {
        }

    
        public DbSet<Libro> Libros { get; set; }
    }
}