using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace biblioteca
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Libro libro1 = new Libro("Cien Años de Soledad", "Gabriel García Márquez", 417);
            Libro libro2 = new Libro("1984", "George Orwell", 328);
            Libro libro3 = new Libro("Don Quijote de la Mancha", "Miguel de Cervantes", 863);

            Console.WriteLine("=== Información de los libros ===");
            libro1.MostrarInfo();
            libro2.MostrarInfo();
            libro3.MostrarInfo();

            Console.WriteLine("\n=== Prestando el segundo libro ===");
            libro2.Prestar();

            Console.WriteLine("\n=== Devolviendo el segundo libro ===");
            libro2.Prestar();

            Console.WriteLine("\n=== Estado de los libros después del préstamo ===");
            libro1.MostrarInfo();
            libro2.MostrarInfo();
            libro3.MostrarInfo();

            Console.WriteLine("\n=== Devolviendo el segundo libro ===");
            libro2.Devolver();

            Console.WriteLine("\n=== Estado final de los libros ===");
            libro1.MostrarInfo();
            libro2.MostrarInfo();
            libro3.MostrarInfo();

        }
    }

 }
