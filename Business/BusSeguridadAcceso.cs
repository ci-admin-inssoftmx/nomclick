using System;
using com.inssoftmx.Entity;
using com.inssoftmx.Data;
namespace com.inssoftmx.Business
{
    public class BusSeguridadAcceso
    {

        protected DatSeguridadAcceso datSeguridadAcceso = new DatSeguridadAcceso();
 
        public EntSeguridad ObtenerParametrosSeguridad (int idEmpresa)
        {
            return datSeguridadAcceso.ObtenerParametrosSeguridad(idEmpresa);
        }
    }
}
