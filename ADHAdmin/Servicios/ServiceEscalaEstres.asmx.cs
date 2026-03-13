using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace ADHAdmin
{
    /// <summary>
    /// Descripción breve de ServiceEscaladeEstres
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class ServiceEscaladeEstres : System.Web.Services.WebService
    {

        [WebMethod(EnableSession = true)]
        public List<EntCatPreguntasEscalaDeEstres> ObtenerPreguntasEncuesta()
        {
            List<EntCatPreguntasEscalaDeEstres> LstPreguntas = new BusEscalaDeEstres().ObtenerPreguntasEscalaDeEstres();
            return LstPreguntas;
        }
    }
}
