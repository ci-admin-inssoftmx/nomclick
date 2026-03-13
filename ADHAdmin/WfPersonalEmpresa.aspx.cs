using System;


namespace ADHAdmin
{
    public partial class WfPersonalEmpresa : LlenaControles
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
            }
            catch (Exception ex)
            {
                log.Info("Ha ocurrido una exepcion: " + ex.StackTrace);
            }
        }     
    }
}