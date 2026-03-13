using System.Collections.Generic;
using com.inssoftmx.Data;
using com.inssoftmx.Entity;

namespace com.inssoftmx.Business
{
    public class BusAnalisis
    {
        /// <summary>
        /// Variable de instancia que hace referencia al objeto de Data.
        /// El objeto Data se encarga de hacer las peticiones a BBDD.
        /// </summary>
        private DatAnalisis datAnalisis = new DatAnalisis();

        /// <summary>
        /// Medoto que permite recuperar las opciones para los valores a mostrar en la seccion de diagnostico.
        /// </summary>
        /// <param name="idEvaluacion">Indentificador de la evaluacion.</param>
        /// <param name="valor">Indentificador de la opcion del valor.</param>
        /// <param name="clasificacion">Indentificador de la opcion de clasificacion.</param>
        /// <returns>Conjunto de trabajadores con diagnostico.</returns>
        public List<EntDiagnostico> obtenerEmpleadosDiagnostico(int idEvaluacion, int valor, int clasificacion)
        {
            return datAnalisis.obtenerEmpleadosDiagnostico(idEvaluacion, valor, clasificacion);
        }
    }
}
