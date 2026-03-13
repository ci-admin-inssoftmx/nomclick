using System.Collections.Generic;
using com.inssoftmx.Entity;
using com.inssoftmx.Data;

namespace com.inssoftmx.Business
{
    public class BusEnvioCorreo
    {

        /// <summary>
        /// Variables de instancia que hace referencia al objeto de Data.
        /// los objectos Data se encarga de hacer las peticiones a BBDD.
        /// </summary>
        private DatEnvioCorreo datEnvioCorreo = new DatEnvioCorreo();
        public void EnvioCorreoAltaUsuario(string TipoUsuario, string IdEmpresa, string IdUsuario, string ClaveUsuario, string Password, string NombreUsuario, string tipoAcceso)
        {
            datEnvioCorreo.EnviaCorreoAltaUsuario(TipoUsuario, IdEmpresa, IdUsuario, ClaveUsuario, Password, NombreUsuario, tipoAcceso);
        }


        public void EnviaCorreo(EntAccesoUsuarios entAccesoUsuarios, string TipoUsuario) {
            datEnvioCorreo.EnviaCorreo(entAccesoUsuarios, TipoUsuario);
        }

        public void EnvioCorreosProximaConsulta(EntSchedulerConfig Configuraciones, EntEmpleado Empleado, EntEvolucionMedica ConsultaMedica) {
            datEnvioCorreo.EnvioCorreosProximaConsulta(Configuraciones, Empleado, ConsultaMedica);
        }

        public void enviaCorreoRecuperacionContrasena(EntRecuperacionContrasena entRecuperacionContrasena)
        {
            datEnvioCorreo.enviaCorreoRecuperacionContrasena(entRecuperacionContrasena);
        }

        public void enviaCorreoInformativo(List<EntCorreoInformativo> entCorreoInformativo)
        {
            datEnvioCorreo.enviaCorreoInformativo(entCorreoInformativo);
        }
    }
}
