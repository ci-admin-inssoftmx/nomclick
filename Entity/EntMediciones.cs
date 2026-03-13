using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntMedicion
    {
        public EntMedicion()
        {
            Empleado = new EntEmpleado();
            ReferenciaCintura = new EntCatReferenciaCinturaMediciones();
            FlexibilidadMediciones = new EntCatFlexibilidadMediciones();
            CatClasificaciones = new EntCatClasificaciones();
        }

        public int IdMediciones { get; set; }

        public EntEmpleado Empleado { get; set; }

        public string FechaMedicion { get; set; }

        public decimal CinturaCms { get; set; }

        public EntCatReferenciaCinturaMediciones ReferenciaCintura { get; set; }

        public int FCP0 { get; set; }

        public int Columna1 { get; set; }

        public int FCP1 { get; set; }

        public int Columna2 { get; set; }

        public int FCP2 { get; set; }

        public int Columna3 { get; set; }

        public decimal IndiceRuffier { get; set; }

        public int IdClasificacionRuffier { get; set; }

        public string referenciaDescRufier { get; set; }

        public int NoLagartijas { get; set; }

        public int IdClasificacionLagartijas { get; set; }

        public string referenciaDescLagartijas { get; set; }

        public int Columna4 { get; set; }

        public int NoAbdominales { get; set; }

        public int IdClasificacionAbdominales { get; set; }

        public string referenciaDescAbdominales { get; set; }

        public int Columna5 { get; set; }

        public EntCatFlexibilidadMediciones FlexibilidadMediciones { get; set; }

        public EntCatClasificaciones CatClasificaciones { get; set; }

        public string ClasificacionIGCF { get; set; }

        public string ReferenciaIGCF { get; set; }

        public string referenciaGeneral { get; set; }


        public decimal TensionArterialSistolica { get; set; }

        public decimal TensionArterialDistolica { get; set; }

        public int IdCatReferenciaTA { get; set; }

        public int Glucosa { get; set; }

        public int IdCatReferenciaGlucosa { get; set; }

        public string referenciaGlucosa { get; set; }

        public int Colesterol { get; set; }

        public int IdCatReferenicaColesterol { get; set; }

        public string referenciaColesterol { get; set; }

        public int Trigliceridos { get; set; }

        public int IdCatReferenciaTrigliceridos { get; set; }

        public string referenciaTri { get; set; }

        public int idMedico { get; set; }

        public string medico { get; set; }

        public string imc { get; set; }

        public string  peso { get; set; }

        public string talla { get; set; }

        public string valorICFR { get; set; }

        public int idExploracionFisica { get; set; }

        public string referenciaIMC { get; set; }

        public string referenciaTensionArterial { get; set; }

        
    }
}
