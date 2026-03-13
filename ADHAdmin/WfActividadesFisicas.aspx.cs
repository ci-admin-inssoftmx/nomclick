using System;
using com.inssoftmx.Utils;

namespace ADHAdmin
{
    public partial class WfActividadesFisicas : LlenaControles
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private string message;
        protected void Page_Load(object sender, EventArgs e)
        {
            ValidacionesIniciales();

            try
            {
                ObtenerSesionesModulo();
                ObtenerTituloModulo();

                switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                {
                    case Acciones.Alta:
                        modulo.Value = Acciones.Alta.ToString();
                        TituloModulo("ALTA");
                        break;
                    case Acciones.Baja:

                        modulo.Value = Acciones.Baja.ToString();
                        TituloModulo("BAJA");
                        break;
                    case Acciones.Consulta:
                        modulo.Value = Acciones.Consulta.ToString();
                        TituloModulo("CONSULTA");

                        break;
                    case Acciones.Modificaciones:
                        modulo.Value = Acciones.Modificaciones.ToString();
                        TituloModulo("MODIFICACIÓN");
                       
                        break;
                }
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
    }
}