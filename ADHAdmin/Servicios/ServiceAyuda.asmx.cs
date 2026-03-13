using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using com.inssoftmx.Business;
using com.inssoftmx.Entity;

namespace ADHAdmin.Servicios
{
    /// <summary>
    /// Descripción breve de ServiceAyuda
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class ServiceAyuda : System.Web.Services.WebService
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private BusAyuda busAyuda = new BusAyuda();
        [WebMethod(EnableSession = true)]
        public List<EntPreguntasFrecuentes> obtenerPreguntasFrecuentes()
        {
            return busAyuda.obtenerPreguntasFrecuentes(obtenerTipoAcceso((string)Session["tipoAccesoSesion"]));
        }

        [WebMethod]
        public List<EntCatVideosNom035> obtenerVideosNom035()
        {
            return busAyuda.obtenerVideosNom035();
        }

        [WebMethod(EnableSession = true)]
        public List<EntModulo> obtenerModulosHerramienta()
        {
            return busAyuda.obtenerModulosHerramienta(obtenerTipoAcceso((string)Session["tipoAccesoSesion"]));
        }


        public int obtenerTipoAcceso(string tipoAccesoSesion)
        {
            int tipoAcceso = 0;
           
            switch (tipoAccesoSesion)
            {
                case "Master":
                    tipoAcceso = 1;
                    break;

                case "Staff":
                    tipoAcceso = 2;
                    break;

                case "Colaborador":
                    tipoAcceso = 3;
                    break;

            }
            return tipoAcceso;
        }
        
    }
}
