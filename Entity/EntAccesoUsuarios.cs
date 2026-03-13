using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntAccesoUsuarios
    {
        //public int IdAccesoUsuarioColaborador { get; set; }
        private int idAccesoUsuarioColaborador;

        public int IdAccesoUsuarioColaborador
        {

            get { return idAccesoUsuarioColaborador; }
            set {
                if (value.ToString() == "")
                    throw new ApplicationException("El Acceso es obligatorio");
                idAccesoUsuarioColaborador = value;
            }
        }


        public EntEmpleado Empleado { get; set; }
        //public string Usuario { get; set; }
        private string usuario;

        public string Usuario
        {
            get { return usuario; }

            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ApplicationException("El Usuario es obligatorio");
                //if (value.Length <= 3)
                //    throw new ApplicationException("El nombre no puede ser menor a 3 caracteres");
                usuario = value;
            }
        }

        //public string Contrasenia { get; set; }

        private string contrasenia;

        public string Contrasenia
        {
            get { return contrasenia; }
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ApplicationException("La contraseña es obligatoria");
                //if (value.Length <= 3)
                //    throw new ApplicationException("El nombre no puede ser menor a 3 caracteres");
                contrasenia = value;
            }
        }



        public string PasswordEncriptado { get; set; }
        public int AvisoPrivacidad { get; set; }
        public DateTime? FechaAvisoPrivacidad { get; set; }
        public string FechaAvisoPrivacidadStr { get; set; }
        public DateTime? FechaUltimoAcceso { get; set; }
        public string FechaUltimoAccesoStr { get; set; }

        public int EstatusCambioContrasena { get; set; }
        public DateTime FechaCreacion { get; set; }

        public string FechaCreacionStr { get; set; }
        
        public int Intentos { get; set; }
        //public int TipoAcceso { get; set; }

        private int tipoAcceso;

        public int TipoAcceso
        {
            get { return tipoAcceso; }
            set
            {
                if (value.ToString() == "0")
                    throw new ApplicationException("El tipo acceso es obligatorio");
                tipoAcceso = value;
            }
        }

        public EntRoles Rol { get; set; }

        public EntCatEstatus Estatus { get; set; }

        public string TipoUsuarioDesc { get; set; }
        public string TipoAccesoDesc { get; set; }

        public int IntentosLogin { get; set; }

        public List<EntCentroDeTrabajo> centrosDetrabajoAsignados { get; set; }

        public dynamic centrosDeTrabajoTreeView { get; set; }

    }
}
