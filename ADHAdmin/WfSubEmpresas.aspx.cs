using System;

namespace ADHAdmin
{
    public partial class WfSubEmpresas : LlenaControles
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
                        case Acciones.Alta:
                            TituloModulo("ALTA");
                            modulo.Value = Acciones.Alta.ToString();
                            //DivEstatus.Visible = false;
                            break;
                        case Acciones.Baja:
                            TituloModulo("BAJA");
                            modulo.Value = Acciones.Baja.ToString();

                            break;
                        case Acciones.Consulta:
                            TituloModulo("CONSULTA");
                            modulo.Value = Acciones.Consulta.ToString();

                            break;
                        case Acciones.Modificaciones:
                            TituloModulo("MODIFICACIÓN");
                            modulo.Value = Acciones.Modificaciones.ToString();
                            //DivEstatus.Visible = true;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
    }
}