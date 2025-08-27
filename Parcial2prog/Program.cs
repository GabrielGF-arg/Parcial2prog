using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parcial2prog
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Biblioteca biblioteca = new Biblioteca();
            int opcion;

            do
            {
                Console.WriteLine("\n--- Menú Biblioteca ---");
                Console.WriteLine("1. Registrar libro");
                Console.WriteLine("2. Registrar préstamo");
                Console.WriteLine("3. Mostrar información de un libro");
                Console.WriteLine("4. Mostrar todos los libros y estadísticas");
                Console.WriteLine("5. Salir");
                Console.Write("Elija una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion)) opcion = -1;

                switch (opcion)
                {
                    case 1:
                        Console.Write("Tipo (fisico/digital): ");
                        string tipo = Console.ReadLine();
                        Console.Write("ISBN: ");
                        string isbn = Console.ReadLine();
                        Console.Write("Título: ");
                        string titulo = Console.ReadLine();
                        Console.Write("Autor: ");
                        string autor = Console.ReadLine();
                        biblioteca.RegistrarLibro(tipo, isbn, titulo, autor);
                        break;
                    case 2:
                        Console.Write("ISBN: ");
                        string isbnPrestamo = Console.ReadLine();
                        Console.Write("Socio: ");
                        string socio = Console.ReadLine();
                        Console.Write("Duración (días): ");
                        int dias = int.Parse(Console.ReadLine());
                        biblioteca.RegistrarPrestamo(isbnPrestamo, socio, dias);
                        break;
                    case 3:
                        Console.Write("ISBN: ");
                        string isbnInfo = Console.ReadLine();
                        biblioteca.MostrarInformacionLibro(isbnInfo);
                        break;
                    case 4:
                        biblioteca.MostrarTodosLosLibrosYEstadisticas();
                        break;
                    case 5:
                        Console.WriteLine("Saliendo...");
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }
            } while (opcion != 5);
        }
    }
}