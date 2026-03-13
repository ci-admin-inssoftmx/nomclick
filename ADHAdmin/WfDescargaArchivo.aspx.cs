using System;
using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using com.inssoftmx.Utils;
using System.Collections.Generic;

using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ADHAdmin
{
    public partial class WfDescargaArchivo : System.Web.UI.Page
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private const string PARAMETRO_ID_ACCION = "accion";

        private const string CONSTANT_DESCARGA_ARCHIVO_BUZON = "descargaArchivosBuzon";
        private const string CONSTANT_DESCARGA_ARCHIVO_BUZON_SEGUIMIENTO = "descargaArchivosBuzonSeguimiento";
        

        private const string PARAMETRO_ID_ARCHIVO_TICKET = "idArchivoTicket";
        private const string PARAMETRO_ID_ARCHIVO = "idArchivo";

        private BusBuzonDeQuejas busQuejas = new BusBuzonDeQuejas();
        protected void Page_Load(object sender, EventArgs e)
        {
            ejecutarMetdoPorAccion();
        }
        private void ejecutarMetdoPorAccion()
        {

            if (!string.IsNullOrEmpty(Request.Form[PARAMETRO_ID_ACCION]))
            {
                string accion = Convert.ToString(Request.Form[PARAMETRO_ID_ACCION]);
                switch (accion)
                {
                    case CONSTANT_DESCARGA_ARCHIVO_BUZON:
                        descargaArchivosBuzonQueja(Convert.ToString(Request.Form[PARAMETRO_ID_ARCHIVO_TICKET]));
                        break;
                    case CONSTANT_DESCARGA_ARCHIVO_BUZON_SEGUIMIENTO:
                        descargaArchivosBuzonQuejaSeguimiento(Convert.ToInt32(Request.Form[PARAMETRO_ID_ARCHIVO]));
                        break;
                        
                }
            }
        }

        /// <summary>
        /// Recupera los pdf y los imprime en pantalla.
        /// </summary>
        /// <param name="ticket"> numero de ticket de la queja.</param>
        private void descargaArchivosBuzonQueja(string idArchivoTicket)
        {
            try
            {
                EntArchivosBuzonQueja archivo = new EntArchivosBuzonQueja(); ;
                archivo = busQuejas.obtenerArchivosTicket(idArchivoTicket);
                Response.ClearContent();
                Response.ContentType = UtCustomTipoContenido.getMimeType(archivo.extension);
                Response.AddHeader("Content-Disposition", "inline; filename="+ archivo.nombre);
                Response.BinaryWrite(archivo.binario);
            }
            catch (Exception e)
            {
                log.Error(e);
                throw new ApplicationException(e.Message);
            }
        }

        private void descargaArchivosBuzonQuejaSeguimiento(int idArchivoSeguimiento)
        {
            try
            {
                EntArchivosBuzonQueja archivo = new EntArchivosBuzonQueja();
                archivo = busQuejas.obtenerArchivosSeguimiento(idArchivoSeguimiento);
                Response.ClearContent();
                Response.ContentType = UtCustomTipoContenido.getMimeType(archivo.extension);
                Response.AddHeader("Content-Disposition", "inline; filename=" + archivo.nombre);
                Response.BinaryWrite(archivo.binario);
            }
            catch (Exception e)
            {
                log.Error(e);
                throw new ApplicationException(e.Message);
            }
        }
    }
}