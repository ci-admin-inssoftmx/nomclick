
using System;


namespace ADHAdmin
{
    public partial class WfIdentificacion : LlenaControles
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        protected void Page_Load(object sender, EventArgs e)
        {
            ValidacionesIniciales();

            try
            {
                // int idEmpleado;
                
                if (!IsPostBack)
                {
                    ObtenerSesionesModulo();
                    ObtenerTituloModulo();
                    switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                    {
                        case Acciones.Envio:
                            modulo.Value = Acciones.Envio.ToString();
                            TituloModulo("ENVÍO");
                            break;
                        case Acciones.Seguimiento:
                            modulo.Value = Acciones.Seguimiento.ToString();
                            TituloModulo("SEGUIMIENTO");             
                            break;
                        case Acciones.Cuestionario:
                            if (!string.IsNullOrEmpty(Request.Form["idEmpleadoValue"]))
                            {
                                idUsuarioRedireccion.Value = Request.Form["idEmpleadoValue"];
                            }
                            modulo.Value = Acciones.Cuestionario.ToString();
                            TituloModulo("CUESTIONARIO");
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