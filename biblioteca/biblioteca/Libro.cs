using System;


namespace biblioteca
{
    internal class Libro
    {
     
        // Propiedades
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public int Paginas { get; set; }
        public bool Disponible { get; set; }

        public Libro(string titulo, string autor, int paginas)
        {
            Titulo = titulo;
            Autor = autor;
            Paginas = paginas;
            Disponible = true; 
        }
        public void Prestar()
        {
            if (Disponible)
            {
                Disponible = false;
                Console.WriteLine($"El libro {Titulo} ha sido prestado.");
            }
            else
            {
                Console.WriteLine($"El libro {Titulo} no está disponible para prestar.");
            }
        }

        public void Devolver()
        {
            Disponible = true;
            Console.WriteLine($"El libro {Titulo} ha sido devuelto.");
        }

        public void MostrarInfo()
        {
            string estado = Disponible ? "Disponible" : "No disponible";
            Console.WriteLine($"Título: {Titulo}, Autor: {Autor}, Páginas: {Paginas}, Estado: {estado}");
        }
    }

}
