using System.Collections.Generic;
using com.inssoftmx.Entity;
using com.inssoftmx.Data;
namespace com.inssoftmx.Business
{
    public class BusCentroDeNotificaciones
    {
        /// <summary>
        /// Variables de instancia que hace referencia al objeto de Data.
        /// los objectos Data se encarga de hacer las peticiones a BBDD.
        /// </summary>
        private DatCentroDeNotificaciones datCentroDeNotificaciones = new DatCentroDeNotificaciones();

        /// <summary>
        /// Metodo para obtener notificaciones de trabajador
        /// </summary>
        /// <returns>List<EntCentroDeNotificaciones></returns>
        public List<EntCentroDeNotificaciones> obtenerNotificaciones(int idEmpleado, int idRol, int idCentroDeTrabajo)
        {
            return datCentroDeNotificaciones.obtenerListaNotificaciones(idEmpleado,idRol, idCentroDeTrabajo);
        }
    }
}
