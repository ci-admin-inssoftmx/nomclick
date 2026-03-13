using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntResumenEjecutivo
    {
        public int trabajadoresActivos { set; get;}
        public int trabajadoresEvaluadosATS { set; get;}
        public int trabajadoresEvaluadosFRP { set; get; }
        public int idCicloEvaluacion { set; get; }
        public string descCicloEvaluacion { set; get; }
        public EntEmpresas resumenEmpresa { set; get; }
        public EntCentroDeTrabajo resumenCentroDeTrabajo { set; get; }
        public List<EntCentroDeTrabajo> listaCentrosDeTrabajo { set; get; }
        public EntCatNom035 alcance { set; get; }
        public List<EntInfoResumenEjecutivo> informacionResumenEjecutivo { set; get;}   
    }
}
