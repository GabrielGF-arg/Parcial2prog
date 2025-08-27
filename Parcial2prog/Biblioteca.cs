using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parcial2prog
{
    internal class Biblioteca

        {
            private List<Libro> libros = new List<Libro>();

            public void RegistrarLibro(string tipo, string isbn, string titulo, string autor)
            {
                bool existe = false;
                foreach (var libro in libros)
                {
                    if (libro.ISBN == isbn)
                    {
                        existe = true;
                        break;
                    }
                }

                if (existe)
                {
                    Console.WriteLine("Ya existe un libro con ese ISBN.");
                    return;
                }

                Libro nuevoLibro;
                if (tipo.ToLower() == "fisico")
                    nuevoLibro = new LibroFisico { ISBN = isbn, Titulo = titulo, Autor = autor };
                else
                    nuevoLibro = new LibroDigital { ISBN = isbn, Titulo = titulo, Autor = autor };

                libros.Add(nuevoLibro);
                Console.WriteLine("Libro registrado con éxito.");
            }

            public void RegistrarPrestamo(string isbn, string socio, int dias)
            {
                Libro libro = null;
                foreach (var l in libros)
                {
                    if (l.ISBN == isbn)
                    {
                        libro = l;
                        break;
                    }
                }

                if (libro == null)
                {
                    Console.WriteLine("Libro no encontrado.");
                    return;
                }

                if (!libro.Disponible)
                {
                    Console.WriteLine("El libro no está disponible.");
                    return;
                }

                libro.RegistrarPrestamo();

                if (libro is LibroFisico fisico)
                    fisico.Prestado = true;

                Console.WriteLine("Préstamo registrado con éxito.");
            }

            public void MostrarInformacionLibro(string isbn)
            {
                Libro libro = null;
                foreach (var l in libros)
                {
                    if (l.ISBN == isbn)
                    {
                        libro = l;
                        break;
                    }
                }

                if (libro == null)
                {
                    Console.WriteLine("Libro no encontrado.");
                    return;
                }

                Console.WriteLine($"{libro.ISBN} - {libro.Titulo} ({libro.Autor})");
                Console.WriteLine($"Préstamos: {libro.CantidadPrestamos} - Disponible: {(libro.Disponible ? "Sí" : "No")}");
            }

            public void MostrarTodosLosLibrosYEstadisticas()
            {
                if (libros.Count == 0)
                {
                    Console.WriteLine("No hay libros registrados.");
                    return;
                }

                int totalPrestamos = 0;
                int countFisicos = 0;
                int countDigitales = 0;

                foreach (var libro in libros)
                {
                    Console.WriteLine($"{libro.ISBN} - {libro.Titulo} ({libro.Autor}) - Prestamos: {libro.CantidadPrestamos} - {(libro.Disponible ? "Disponible" : "No disponible")}");
                    totalPrestamos += libro.CantidadPrestamos;
                    if (libro is LibroFisico) countFisicos++;
                    if (libro is LibroDigital) countDigitales++;
                }

                Console.WriteLine("\n--- Estadísticas ---");
                Console.WriteLine($"Total de préstamos: {totalPrestamos}");
                Console.WriteLine($"Libros físicos: {countFisicos}");
                Console.WriteLine($"Libros digitales: {countDigitales}");
            }
        }

    }