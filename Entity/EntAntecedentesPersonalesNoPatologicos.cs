using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntAntecedentesPersonalesNoPatologicos
    {
        public int IdAntecedentesPersonalesNoPatologicos { get; set; }
        public string GrupoSanguineo { get; set; }
        public int Transfusiones { get; set; }
        public EntCatTipoVivienda TipoVivienda { get; set; }
        public int NoPersonasVivienda { get; set; }
        public EntCatTipoAlimentacion TipoAlimentacion { get; set; }
        public bool ServicioAguaPotable { get; set; }
        public bool ServicioLuz { get; set; }
        public bool ServicioDrenaje { get; set; }
        public int IdEmpleado { get; set; }
         
        public DateTime Fecha { get; set; }

    }
}
