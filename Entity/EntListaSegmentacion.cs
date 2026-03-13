using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntListaSegmentacion
    {
        public EntEmpleado Empleado { get; set; }
        public int IdCatAreaSalud { get; set; }
        public string DescCatAreaSalud { get; set; }
        public int IdCatDivision { get; set; }
        public string DescCatDivison { get; set; }
        public int IdCatTerritorio { get; set; }
        public string DescCatTerritorio { get; set; }
        public int IdCatEstatalBinomio { get; set; }
        public string DescCatEstatalBinomio { get; set; }
        public int IdCatRegionPlanta { get; set; }
        public string DescCatRegionPlanta { get; set; }
        public int IdCatLugarTrabajo { get; set; }
        public string DescLugarTrabajo { get; set; }
        public int IdCatUnidadNegocio { get; set; }
        public string DescCatUnidadNegocio { get; set; }
        public string FechaInicio { get; set; }
        public string FechaFin { get; set; }
        public EntCatResultadosCompatibilidadHistoriaClinica CatResultados { get; set; }
        public EntCaracteristicasCompatibilidadHistoriaClinica CatCarCompatibilidad { get; set; }
        public string Consultas { get; set; }
        public string Fecha { get; set; }
        public int Años { get; set; }
        public int Mes { get; set; }
    }
}
