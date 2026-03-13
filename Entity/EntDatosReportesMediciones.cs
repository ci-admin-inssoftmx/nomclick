using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntDatosReportesMediciones
    {
        public string nombreColumna = "";

        public int valor = 0;

        /// <summary>
        /// metodo para agregar informacion de la referencia de ICF
        /// </summary>
        /// <param name="nombreColumna"></param>
        /// <param name="valor"></param>
        public EntDatosReportesMediciones(string nombreColumna, int valor)
        {
            this.nombreColumna = nombreColumna;
            this.valor = valor;
        }
    }
}
