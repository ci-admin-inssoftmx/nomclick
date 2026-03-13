using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntSegmentacionOrganizacional
    {
        public int IdSegmentacionOrganizacional { get; set; }
        public EntEmpleado Empleado { get; set; }
        public string IdAreaSalud { get; set; }
        public string IdDivision { get; set; }
        public string IdTerritorio { get; set; }
        public string IdEstatalBinomio { get; set; }
        public string IdRegionPlanta   { get; set; }
        public string IdLugarTrabajo   { get; set; }
        public string IdUnidadNegocio  { get; set; }
        public string IdNivelPuesto    { get; set; }
        public string FechaInicio { get; set; }
        public string FechaFin { get; set; }
        public string Generos { get; set; }

    }
}
