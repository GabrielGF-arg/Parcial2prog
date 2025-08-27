using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parcial2prog
{
    internal class Prestamo
    {
        public string ISBN { get; set; }
        public string Socio { get; set; }
        public DateTime Fecha { get; set; }
        public int DuracionDias { get; set; }
    }
}