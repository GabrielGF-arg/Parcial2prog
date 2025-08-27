using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parcial2prog
{
    internal class LibroFisico : Libro
    {
        public bool Prestado { get; set; } = false;

        public override bool Disponible => !Prestado;
    }
}