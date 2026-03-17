using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace biblioteca.Clases
{
    /// <summary>
    /// Gutierrez Ruiz Evelyn Pamela 17/03/2026
    /// Esta clase representa un libro en la biblioteca, con propiedades como id, titulo, autor, año de publicación y disponibilidad. 
    /// tiene un método para mostrar la información del libro.
    /// </summary>
    public class Libro
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public int AñoPublicacion { get; set; }
        public bool Disponible { get; set; }

        public Libro(int id, string titulo, string autor, int añoPublicacion, bool disponible) 
        {
            Id = id;
            Titulo = titulo;
            Autor = autor;
            AñoPublicacion = añoPublicacion;
            Disponible = disponible;
        }

        public void MostrarInfo() 
        {
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Título: {Titulo}");
            Console.WriteLine($"Autor: {Autor}");
            Console.WriteLine($"Año de Publicación: {AñoPublicacion}");
            Console.WriteLine($"Disponible: {Disponible}");
            Console.WriteLine("----------------------------------------");

        }
    }
}
