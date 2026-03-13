using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntSeguridad
    {
        public int ContrasenasGuardadas { get; set; }

        public string MinCaracteresStaff { get; set; }

        public string MaxCaracteresStaff { get; set; }

        public string MinCaracteresColaborador { get; set; }

        public string MaxCaracteresColaborador { get; set; }

        public bool AceptaNumeros { get; set; }

        public bool AceptaMayusculas { get; set; }

        public bool AceptaMinusculas { get; set; }

        public bool AceptaCaracteresEspeciales { get; set; }

        public string CaracteresEspeciales { get; set; }

        public bool ValidaPatrones { get; set; }

        public int VigenciasContrasena { get; set; }

        public int VigenciaContrasenaBloqueo { get; set; }

        public int VigenciaContrasenaInactivo { get; set; }

        public int IntentosLogin { get; set; }
    }
}
