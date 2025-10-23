using System;
using System.ComponentModel.DataAnnotations;

namespace Parcial3.Models
{
    public class Libro
    {
        [Key] // Indica que este campo será la clave primaria
        public int Id { get; set; }

        [Required] // Campo obligatorio
        [StringLength(100)] // Longitud máxima de 100 caracteres
        public string Titulo { get; set; }

        [Required]
        [StringLength(100)]
        public string Autor { get; set; }

        [StringLength(50)]
        public string Genero { get; set; }

        [DataType(DataType.Date)]
        public DateTime FechaPublicacion { get; set; }

        [Range(0, 999.99)]
        public decimal Precio { get; set; }
    }
}
