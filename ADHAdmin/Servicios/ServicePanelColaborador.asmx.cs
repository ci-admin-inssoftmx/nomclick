using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace ADHAdmin.Servicios
{
    /// <summary>
    /// Descripción breve de WebService1
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class WebService1 : System.Web.Services.WebService
    {

        [WebMethod(EnableSession = true)]
        public EntEmpleado getInfoGeneralPanelColaborador()
        {
            EntEmpleado usuario = new EntEmpleado();
            if (Session["ListaColaborador"] != null)
            {
                usuario = (EntEmpleado)Session["ListaColaborador"];
            }
            else
            {
                usuario.IdEmpleado = 0;
            } 
            return usuario;
        }
    }
}