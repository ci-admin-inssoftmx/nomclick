using com.inssoftmx.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ADHAdmin
{
    public partial class WfPdfSeguimiento : System.Web.UI.Page
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private static readonly string PARAMERO_NOMBRE_ARCHIVO = "nombreArchivo";
        private static readonly string PARAMERO_ID_ARCHIVO = "idArchivo";
        private static string sessionRol;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session.IsNewSession)
                {
                    Session.Clear();
                    Session.Abandon();
                    Response.Redirect(("Colaborador".Equals(sessionRol) ? "WfLoginSocios.aspx?=3" : "WfLogin.aspx?=2"), true);

                }
                else
                {
                    sessionRol = (string)Session["tipoAccesoSesion"];
                    cargarPdfSeguimiento();
                }
            }
        }


        /// <summary>
        /// cargarPdfSeguimiento : Método que se encarga de renderizar el archivo PDf.
        /// </summary>
        private void cargarPdfSeguimiento() {           
            try
            {  
                if (!string.IsNullOrEmpty(Request.Form[PARAMERO_ID_ARCHIVO]) && 
                    !string.IsNullOrEmpty(Request.Form[PARAMERO_NOMBRE_ARCHIVO]))
                {
                    int idArchivo = Convert.ToInt32(Request.Form[PARAMERO_ID_ARCHIVO]);
                    string nombreArchivo = Convert.ToString(Request.Form[PARAMERO_NOMBRE_ARCHIVO]);
                    byte[] entArchivosIdentificacion = new BusIdentificacion().ontenerArchivoBinario(idArchivo);

                    Response.ClearContent();
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("Content-Disposition", "inline; filename=" + nombreArchivo);
                    Response.BinaryWrite(entArchivosIdentificacion);
                }                    
            }
            catch (Exception ex)
            {
                log.Error("cargarPdfSeguimiento: " + ex.StackTrace);             
            }
        }   
    }
}