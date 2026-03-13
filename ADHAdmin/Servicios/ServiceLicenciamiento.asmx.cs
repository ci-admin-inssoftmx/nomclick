using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using com.inssoftmx.Business;

namespace ADHAdmin.Servicios
{
    /// <summary>
    /// Descripción breve de ServiceLicenciamiento
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class ServiceLicenciamiento : System.Web.Services.WebService
    {
        /// <summary>
        ///  Obtiene la información de licenciamiento por empresa.
        /// </summary>
        /// <param name="idEmpresa">Identificador de la empresa.</param>
        /// <returns>Lista de sub-empresas.</returns>
        [WebMethod]
        public List<EntLicenciamiento> obtenerLicenciasPorSubEmpresas(int idEmpresa)
        {
            return new BusLicenciamiento().obtenerLicenciasPorSubEmpresas(idEmpresa);
        }

        [WebMethod]
        public List<EntLicenciamiento> obtenerLicenciasPorEmpresaCorporativo(int idEmpresa)
        {
            return new BusLicenciamiento().obtenerLicenciasPorEmpresas(idEmpresa);
        }



        

        /// <summary>
        /// Obtiene la información de licencias por centro de trabajo.
        /// </summary>
        /// <param name="idEmpresa">Identificador de la empresa</param>
        /// <returns>Lista de Centros de trabajo</returns>
        [WebMethod]
        public List<EntLicenciamiento> obtenerLicenciasPorCentrosDeTrabajo(int idEmpresa)
        {
            return new BusLicenciamiento().obtenerLicenciasPorCentrosDeTrabajo(idEmpresa);
        }
    }
}
