using System;
using System.Collections.Generic;
using System.Web.Services;
using com.inssoftmx.Business;
using com.inssoftmx.Entity;

namespace ADHAdmin.Servicios
{
    /// <summary>
    /// Descripción breve de ServiceCentroDeNotificaciones
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class ServiceCentroDeNotificaciones : WebService
    {
        /// <summary>
        /// Variable de instancia, que hace referencia al objecto de Business.
        /// El objetos Business se encarga de referenciar al objeto Data.
        /// </summary>
        protected BusCentroDeNotificaciones busCentroDeNotificaciones = new BusCentroDeNotificaciones();

        /// <summary>
        /// Metodo que obtiene las notificaciones del trabajador.
        /// </summary>
        /// <returns>Lista de notificaciones de trabajador.</returns>
        [WebMethod(EnableSession = true)]
        public List<EntCentroDeNotificaciones> obtieneNotificaciones()
        {
            EntAccesoUsuarios accesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
            int idEmpleado = accesoUsuario.Empleado.IdEmpleado;
            EntCentroDeTrabajo entCentroDeTrabajo = new MasterService().obtenerSesionCentroDeTrabajo(idEmpleado);


            return busCentroDeNotificaciones.obtenerNotificaciones(idEmpleado, accesoUsuario.Rol.IdRol, entCentroDeTrabajo.idCentroDeTrabajo);
        }
    }
}
