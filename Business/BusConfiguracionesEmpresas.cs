using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using com.inssoftmx.Entity;
using com.inssoftmx.Data;

namespace com.inssoftmx.Business
{
    public class BusConfiguracionesEmpresas
    {
        public EntConfiguracionEmpresas GetConfiguracionesPorIdEmpresa(int IdEmpresa) {
            EntConfiguracionEmpresas ConfiguracionesEmpresa = new DatConfiguracionesEmpresas().GetConfiguracionesPorIdEmpresa(IdEmpresa);
            return ConfiguracionesEmpresa;
        }

        public int ObtenerTiempoSesionActivaPorEmpresa(int IdEmpresa)
        {
            int TiempoSesionActiva = new DatConfiguracionesEmpresas().ObtenerTiempoSesionActivaPorEmpresa(IdEmpresa);
            return TiempoSesionActiva;
        }

        public int ObtenerIntentosEmpresa(int IdEmpresa)
        {
            int IntentosEmpresa = new DatConfiguracionesEmpresas().ObtenerIntentosPorEmpresa(IdEmpresa);
            return IntentosEmpresa;
        }

        public int ObtenerDiasVigenciaContrasenaPorEmpresa(int IdEmpresa)
        {
            int DiasBloqueo = new DatConfiguracionesEmpresas().ObtenerDiasVigenciaContrasenaPorEmpresa(IdEmpresa);
            return DiasBloqueo;
        }

        public int ObtenerMaximoCaracteresStaff(int IdEmpresa)
        {
            int MaxCaracteresStaff = new DatConfiguracionesEmpresas().ObtenerMaximoCaracteresStaff(IdEmpresa);
            return MaxCaracteresStaff;
        }

        public string ObtenerCaracteresEspecialesPorEmpresa(int IdEmpresa)
        {
            string CaracteresEspeciales = new DatConfiguracionesEmpresas().ObtenerCaracteresEspecialesPorEmpresa(IdEmpresa);
            return CaracteresEspeciales;
        }

        public bool VerificarValidacionPatronesTeclado(int IdEmpresa)
        {
            bool ValidarPatrones = new DatConfiguracionesEmpresas().VerificarValidacionPatronesTeclado(IdEmpresa);
            return ValidarPatrones;
        }

        public EntConfiguracionEmpresas ObtenerParametrosConfiguracionPassword(int IdEmpresa)
        {
            EntConfiguracionEmpresas ConfiguracionContrasena = new DatConfiguracionesEmpresas().GetParametrosConfiguracionPassword(IdEmpresa);
            return ConfiguracionContrasena;
        }
    }
}
