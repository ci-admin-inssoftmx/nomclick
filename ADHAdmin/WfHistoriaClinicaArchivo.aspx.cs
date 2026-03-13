using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ADHAdmin
{
    public partial class WfHistoriaClinicaArchivo : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            int idHistoria = Convert.ToInt32(Request.QueryString["IdHistoria"]);
            int idArchivo = Convert.ToInt32(Request.QueryString["IdArchivo"]);
            //EnableTheming lugar de recibir lista de entidad se recibe una tabla con los datos del archivo.
            //List<EntAuxiliaresDiagnosticoArchivo> listaArchivos = new BusAuxiliaresDiagnosticos().getArchivosHistoria(idHistoria);
            DataTable dt = new BusAuxiliaresDiagnosticos().ArchivosHistoriaClinica(idHistoria, idArchivo);


            if (dt.Rows.Count > 0)
            {
                //List<EntAuxiliaresDiagnosticoArchivo> Archivo = listaArchivos.Where(x => x.IdAuxiliaresDiagnosticoArchivo == idArchivo).ToList();
                byte[] imagen = (byte[])dt.Rows[0]["Archivo"];
                string NombreArchivo = dt.Rows[0]["NombreArchivo"].ToString();
                string ExtensionArchivo = dt.Rows[0]["ExtensionArchivo"].ToString();
                Response.Clear();
                System.IO.MemoryStream ms = new System.IO.MemoryStream(imagen);
                Response.ContentType = "application/" + ExtensionArchivo;
                Response.AddHeader("content-disposition", "attachment;filename=" + NombreArchivo + "." + ExtensionArchivo);
                Response.Buffer = true;
                ms.WriteTo(Response.OutputStream);
                Response.End();

            }
        }
    }
}