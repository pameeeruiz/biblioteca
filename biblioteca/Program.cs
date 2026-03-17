using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using biblioteca.Clases;
namespace biblioteca
{
    internal class Program
    {
        /// <summary>
        /// Gutierrez Ruiz Evelyn Pamela 17/03/2026
        /// Este programa es una biblioteca virtual que permite gestionar libros y préstamos. Se pueden agregar libros, realizar préstamos, devolver libros y consultar la información de los libros y préstamos. 
        /// Esta clase es el programa principal de la biblioteca, donde se crean los objetos de libros y prestamos, y se muestra un menu para interactuar con el usuario y mostrar la informacion de los libros y prestamos.
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            List<Libro> libros = new List<Libro>();
            libros.Add(new Libro(2, "Cien Años de Soledad", "Gabriel García Márquez", 1967, true));
            libros.Add(new Libro(3, "El Principito", "Antoine de Saint-Exupéry", 1943, true));
            libros.Add(new Libro(4, "Don Quijote de la Mancha", "Miguel de Cervantes", 1605, true));
            libros.Add(new Libro(5, "Moby Dick", "Herman Melville", 1851, true));
            libros.Add(new Libro(6, "El Gran Gatsby", "F. Scott Fitzgerald", 1925, true));
            libros.Add(new Libro(5, "Hamlet", "Shakespeare", 1603, false));

            List<Prestamo> prestamos = new List<Prestamo>();
            prestamos.Add(new Prestamo(1, 2, "Juan Pérez", DateTime.Now.AddDays(-7)));
            prestamos.Add(new Prestamo(2, 3, "María Gómez", DateTime.Now.AddDays(-3)));
            prestamos.Add(new Prestamo(3, 4, "Carlos Sánchez", DateTime.Now.AddDays(-10)));
            prestamos.Add(new Prestamo(4, 5, "Ana Martínez", DateTime.Now.AddDays(-1)));
            prestamos.Add(new Prestamo(5, 6, "Luis Rodríguez", DateTime.Now.AddDays(-5)));


            prestamos[1].FechaDevolucion = DateTime.Now;

            int opc;
            do
            {
                Console.WriteLine("\nMENU");
                Console.WriteLine("1. Ver todos los libros");
                Console.WriteLine("2. Ver libros disponibles");
                Console.WriteLine("3. Ver libros prestados");
                Console.WriteLine("4. Ver todos los préstamos");
                Console.WriteLine("5. Ver prestamos activos");
                Console.WriteLine("6. Buscar lirbos por titulo");
                Console.WriteLine("7. Buscar libros por autor");
                Console.WriteLine("8.Buscar prestamos por usuario");
                Console.WriteLine("9. Salir");

                Console.WriteLine("Selecciona una opcion: ");
                if (!int.TryParse(Console.ReadLine(), out opc))
                {
                    Console.WriteLine("Ingresa solo los numeros del menu");
                    opc = 0;
                }

                switch (opc)
                {
                    case 1:
                        Console.WriteLine("\nTodos los libros:");
                        foreach (var libro in libros)
                        {
                            libro.MostrarInfo();
                        }
                        break;

                    case 2:
                        Console.WriteLine("\nLibros disponibles:");
                        var disponibles = libros.Where(l => l.Disponible == true);
                         foreach (var libro in disponibles)
                        {
                            libro.MostrarInfo();
                        }
                        break;

                    case 3:
                        var prestados = libros.Where(l => l.Disponible == false);
                        Console.WriteLine("\nLibros prestados:");
                        foreach (var librop in prestados)
                        {
                            librop.MostrarInfo();
                        }
                        break;

                    case 4:
                        Console.WriteLine("\nTodos los préstamos:");
                        foreach (var p in prestamos)
                        {
                         p.MostrarInfo();
                        }
                        break;
                    case 5:
                        var activos = prestamos.Where(p => p.FechaDevolucion == null);
                        Console.WriteLine("\nPréstamos activos:");
                        foreach (var pa in activos)
                        {
                            pa.MostrarInfo();
                        }
                        break;
                    case 6:
                        Console.WriteLine("Ingresa el titulo a buscar:");
                        string titulo = Console.ReadLine();
                        var buscartu = libros.Where(l => l.Titulo.ToLower().Contains(titulo.ToLower()));
                        foreach (var libro in buscartu)
                        {
                            libro.MostrarInfo();
                        }
                        break;

                    case 7:
                        Console.WriteLine("Ingresa el autor a buscar:");
                        string autor = Console.ReadLine();
                        var buscarau = libros.Where(l => l.Autor.ToLower().Contains(autor.ToLower()));
                        foreach (var libro in buscarau)
                        {
                            libro.MostrarInfo();
                        }
                        break ;
                    case 8:
                        Console.WriteLine("Ingrese el nombre del usuario:");
                        string usuario = Console.ReadLine();
                        var buscarus = prestamos.Where(p => p.NombreUsuario.ToLower().Contains(usuario.ToLower()));
                        foreach (var prestamo in buscarus)
                        {
                            prestamo.MostrarInfo();
                        }
                        break;
                    case 9:
                        Console.WriteLine("Saliendo del programa... Garcias por usar el sistema");
                        break;
                    default:
                        Console.WriteLine("Opción no válida");
                        break;
                }
            } while (true);
        }

    }
}
