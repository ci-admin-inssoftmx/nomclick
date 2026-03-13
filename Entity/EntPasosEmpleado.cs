using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntPasosEmpleado
    {
        public int Id_PasosEmpleado { get; set; }
        public EntRetos Retos { get; set; }
        public int IdReto { get; set; }
        public DateTime FechaDiaria { get; set; }
        public decimal Pasos { get; set; }
        public decimal CaloriasCol { get; set; }
        public int DistanciaKm { get; set; }
        public EntEmpresas Empresas { get; set; }
        public int IdEmpresa { get; set; }
        public int Fecha { get; set; }
    }
}
