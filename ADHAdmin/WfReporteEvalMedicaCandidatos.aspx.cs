using System;

namespace ADHAdmin
{
    public partial class WfReporteEvalMedicaCandidatos : LlenaControles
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
                    switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                    {
                        case LlenaControles.Acciones.Alta:
                            TituloModulo("CONSULTA");
                            break;
                        case Acciones.Baja:                        
                            TituloModulo("BAJA");
                            break;
                        case Acciones.Consulta:
                            TituloModulo("CONSULTA");
                            break;
                        case Acciones.Modificaciones:
                            TituloModulo("MODIFICACIÓN");
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                //throw new ApplicationException(ex.Message);
            }
        }
    }
}