using System;
using com.inssoftmx.Utils;

namespace ADHAdmin
{
    public partial class WFHistoriasClinicas : LlenaControles
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private string message;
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
                        case Acciones.Alta:
                            break;
                        case Acciones.Consulta:
                            break;
                        case Acciones.Modificaciones:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void ObtengoEntidades()
        {
        }
    }
}