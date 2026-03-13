using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
namespace com.inssoftmx.Entity
{
    public class EntPlanFisico
    {

        public EntPlanFisico()
        {
            EntCatTipoRiesgo = new EntCatTipoRiesgo();
        }
        public int IdPlanFisico { get; set; }

        private string descPlanFisico;

        public string DescPlanFisico
        {
            get
            {
                return descPlanFisico;
            }
            set
            {
                descPlanFisico = value;
            }
        }

        public string fechaInicio;

        public string FechaInicio
        {
            get
            {
                return Convert.ToDateTime(fechaInicio).ToString("dd/MM/yyyy");
            }
            set
            {

                fechaInicio = value;

            }
        }
        

        private string fechaFin;

        public string FechaFin
        {
            get { return Convert.ToDateTime(fechaFin).ToString("dd/MM/yyyy"); }
            set { fechaFin = value; }
        }


        public EntCatTipoFiltroPlanFisico FiltroPlanFisico { get; set; }



        public EntCatTipoRiesgo EntCatTipoRiesgo { get; set; }

        public int IdTipoPlanFisico { get; set; }

        public EntEmpresas Empresa { get; set; }
    }
}
