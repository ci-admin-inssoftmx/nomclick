using ADHAdmin.Servicios;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ADHAdmin
{
    public partial class WfAnalisis : LlenaControles
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        protected void Page_Load(object sender, EventArgs e)
        {
            ValidacionesIniciales();

            try
            {
                if (!IsPostBack)
                {
                    ObtenerSesionesModulo();
                    ObtenerTituloModulo();
                    switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                    {
                        case LlenaControles.Acciones.Diagnostico:
                            modulo.Value = Acciones.Envio.ToString();
                            TituloModulo("DIAGNÓSTICO");
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
            }
        }
    }
}