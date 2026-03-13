using System;

namespace ADHAdmin
{
    public partial class WfReporteAtencionMedicaPrimaria : LlenaControles
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        protected void Page_Load(object sender, EventArgs e)
        {
            ValidacionesIniciales();//Validaciones para verificar que la sesión del usuario sigue activa

            try
            {
                if (!IsPostBack)
                {
                    ObtenerSesionesModulo();//Se generan variables de sesión para verificar en que módulo y submódulo se encuentra el usuario
                    switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                    {
                        case LlenaControles.Acciones.Alta:
                            TituloModulo("CONSULTA"); //Agrega texto a título de módulo, Acciones del módulo y breadcumbs
                            break;
                        case Acciones.Baja:
                            TituloModulo("BAJA"); //Agrega texto a título de módulo, Acciones del módulo y breadcumbs
                            break;
                        case Acciones.Consulta:
                            TituloModulo("CONSULTA"); //Agrega texto a título de módulo, Acciones del módulo y breadcumbs
                            break;
                        case Acciones.Modificaciones:
                            TituloModulo("MODIFICACIÓN"); //Agrega texto a título de módulo, Acciones del módulo y breadcumbs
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