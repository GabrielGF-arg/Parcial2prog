using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parcial2prog
{
        abstract class Libro
        {
            public string ISBN { get; set; }
            public string Titulo { get; set; }
            public string Autor { get; set; }
            public int CantidadPrestamos { get; private set; }

            public abstract bool Disponible { get; }

            public void RegistrarPrestamo()
            {
                CantidadPrestamos++;
            }
        }

    }