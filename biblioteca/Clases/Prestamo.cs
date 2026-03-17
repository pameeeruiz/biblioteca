using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace biblioteca.Clases
{
    /// <summary>
    /// Gutierrez Ruiz Evelyn Pamela 17/03/2026
    /// Esta clase representa un préstamo de un libro en la biblioteca, con propiedades como id del préstamo, id del libro, nombre del usuario, fecha de préstamo y fecha de devolución.
    /// </summary>
    public class Prestamo
    {
        public int Id { get; set; }
        public int IdLibro { get; set; }
        public string NombreUsuario { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public DateTime? FechaDevolucion { get; set; }

        public Prestamo (int id, int idlibro, string nombreusuario, DateTime fechaprestamo)        
        {
            Id = id;
            IdLibro = idlibro;
            NombreUsuario = nombreusuario;
            FechaPrestamo = fechaprestamo;
            FechaDevolucion = null;
        }

        public void MostrarInfo() 
        {
            Console.WriteLine($"ID del Préstamo: {Id}");
            Console.WriteLine($"ID del Libro: {IdLibro}");
            Console.WriteLine($"Nombre del Usuario: {NombreUsuario}");
            Console.WriteLine($"Fecha de Préstamo: {FechaPrestamo.ToShortDateString()}");
            if (FechaDevolucion == null)
            {
                Console.WriteLine("Estado: Activo");
            }
            else
            {
                Console.WriteLine($"Fecha de Devolución: {FechaDevolucion.Value.ToShortDateString()}");
            }
            Console.WriteLine("----------------------------------------");
        }
    }
}
