using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntConfiguracionEmpresas
    {
        public EntEmpresas Empresa { get; set; }

        public int ContrasenasGuardadas { get; set; }

        public int MinCaracteresStaff { get; set; }

        public int MaxCaracteresStaff { get; set; }

        public int MinCaracterescolaborador { get; set; }

        public int MaxCaracteresColaborador { get; set; }

        public bool AceptaNumeros { get; set; }

        public bool AceptaMayusculas { get; set; }

        public bool AceptaMinusculas { get; set; }

        public bool AceptaCaracteresEspeciales { get; set; }

        public string TipoCaracteresEspeciales { get; set; }

        public bool ValidarPatrones { get; set; }

        public int DiasVigenciaContrasena { get; set; }

        public int DiasVigenciaUsuarioBloqueo { get; set; }

        public int DiasVigenciaUsuarioInactivo { get; set; }

        public int IntentosLogin { get; set; } 

        public int MinutosTiempoSesionActiva { get; set; }

        public string SemillaEncriptacion { get; set; }

        public string ApikeyPush { get; set; }

    }
}
