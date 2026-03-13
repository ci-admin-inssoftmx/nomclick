using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using com.inssoftmx.Entity;
using com.inssoftmx.Data;

namespace com.inssoftmx.Business
{
    public class BusAyuda
    {
        protected DatAyuda datAyuda = new DatAyuda();
        public List<EntPreguntasFrecuentes> obtenerPreguntasFrecuentes(int tipoAcceso)
        {
            return datAyuda.obtenerPreguntasFrecuentes(tipoAcceso);
        }

        public List<EntCatVideosNom035> obtenerVideosNom035()
        {
            return datAyuda.obtenerVideosNom035();
        }

        public List<EntModulo> obtenerModulosHerramienta(int tipoAcceso)
        {
            return datAyuda.obtenerModulosHerramienta(tipoAcceso);
        }

    }
}
