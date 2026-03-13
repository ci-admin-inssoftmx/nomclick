using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using com.inssoftmx.Utils;
using System;
using System.Configuration;
using System.Linq;
using System.Text.RegularExpressions;

namespace com.inssoftmx.Business
{
    public class BusSeguridadContrasenas
    {
        public Boolean ValidacionesPassword(int IdEmpresa, int IdEmpleado, string Usuario, string Contrasena, string ConfirmacionContrasena)
        {

            bool passwordCorrecto = false;
            string valueSeguridad = ConfigurationManager.AppSettings["ValueSeguridad"].ToString();//Obtiene el valor del webconfig, verifica si la seguridad para contraseñas esta activada
            if (valueSeguridad == "1")
            {
                string Password = new UtCifradoInformacion().desencriptar64(Contrasena);
                Boolean contresanaIgualACorreo = VerificaDiferenciaCorreoUsuario(IdEmpleado, Password);//Verifica que el nombre de usuario no sea igual que el correo electrónico
                Boolean contrasenaValida = ValidarExpresionRegular(IdEmpresa, Password);
                if (!contresanaIgualACorreo && contrasenaValida)
                {
                    passwordCorrecto = true;
                }
            }

            return passwordCorrecto;
        }

        public Boolean ValidacionesPassword(int IdEmpresa, int IdEmpleado, string Contrasena)
        {
            string valueSeguridad = ConfigurationManager.AppSettings["ValueSeguridad"].ToString();//Obtiene el valor del webconfig, verifica si la seguridad para contraseñas esta activada
            if (valueSeguridad == "1")
            {
                string Password = new UtCifradoInformacion().desencriptar64(Contrasena);
                Boolean verificaCorreo = VerificaDiferenciaCorreoUsuario(IdEmpleado, Password);//Verifica que el nombre de usuario no sea igual que el correo electrónico
                Boolean validaExpresion = ValidarExpresionRegular(IdEmpresa, Password);

                if (!verificaCorreo && validaExpresion)
                {
                    return true;
                }
            }

            return false;
        }

        private void VerificarPatronesDeTeclado(int IdEmpresa, string Contrasena)
        {
            {
            bool ValidarPatrones = new BusConfiguracionesEmpresas().VerificarValidacionPatronesTeclado(IdEmpresa);//Verifica de BD si se van a verificar patrones de teclado
            if (ValidarPatrones)
                if (VerificarPatronesSeguridad(Contrasena))//Verifica si se envía error al validar patrones de seguridad.
                {
                    throw new ApplicationException("Favor de utilizar al menos una mayúscula, una minúscula, un número y alguno de los siguientes signos @_-.#,$ con una longitud entre 12 y 16 caracteres.");
                }
            }
        }

        private bool VerificarPatronesSeguridad(string Password)
        {
            bool Error = false;
            string[] Patrones = { "1234", "2345", "3456", "4567", "5678", "6789", "7890", "890", "0987", "9876", "8765", "7654", "6543", "5432", "4321", "321",
                "qwer", "wert", "erty",  "rtyu", "tyui", "yuio", "uiop", "poiu", "oiuy", "iuyt", "uytr", "ytre", "trew", "rewq",
                "asdf", "sdfg", "dfgh",  "fghj", "ghjk", "hjkl", "jklñ", "ñlkj", "lkjh", "kjhg", "jhgf", "hgfd", "gfds", "fdsa",
                "zxcv", "xcvb", "cvbn",  "vbnm", "mnbv", "nbvc", "bvcx", "vcxz"};
            char[] Caracteres = Password.ToLower().ToCharArray();
            int Contador = 0;

            foreach (string item in Patrones)//Verifica que la contraseña no contenga alguno de los patrones de teclado, en caso de existir, se envía un error.
            {
                if (Password.ToLower().Contains(item))
                {
                    Error = true;
                    return Error;
                }
            }

            for (int Letra = 0; Letra < Caracteres.Count() - 1; Letra++)//Verifica que la contraseña no tenga letras repetidas. Ej. 'aaa', 'bbb', 'ccc'
            {
                if (Caracteres[Letra] == Caracteres[Letra + 1])//En caso de que una letra se repita consecutivamente dentro de una palabra, se aumenta un contador.
                {
                    Contador += 1;
                }
            }

            if (Contador >= 3)//Si el contador llega a 3 o más, se envía un error.
            {
                Error = true;
            }

            return Error;
        }

        private void VerificaDiferenciaUsuarioContrasena(string Usuario, string Contrasena)
        {
            if (Usuario.Equals(Contrasena))//En caso de que el nombre de usuario y la contraseña sean iguales, se envía un error.
            {
                throw new ApplicationException("Favor de utilizar al menos una mayúscula, una minúscula, un número y alguno de los siguientes signos @_-.#,$ con una longitud entre 12 y 16 caracteres.");
            }
        }

        private Boolean VerificaDiferenciaCorreoUsuario(int IdEmpleado, string Contrasena)
        {
            string Correo = new BusEmpleado().ObtenerCorreoEmpleado(IdEmpleado); //Obtiene el correo del usuario.
            if (!string.IsNullOrEmpty(Correo))//Verifica que el correo no venga vacío.
            {
                Correo = Correo.Substring(0, Correo.IndexOf('@'));//Se obtiene el correo electrónico hasta antes del caracter '@'.
                if (Contrasena.Equals(Correo))//Verifica que la contrasena no sea igual al texto del correo electrónico, de ser así, se envía un error
                {
                    return true;
                }
            }
            return false;
        }

        private Boolean ValidarExpresionRegular(int IdEmpresa, string Contrasena)
        {
            EntConfiguracionEmpresas Configuracioncontrasena = new BusConfiguracionesEmpresas().ObtenerParametrosConfiguracionPassword(IdEmpresa); //se obtienen los parámetros de seguridad referentes a Acetar mayúsculas, minúsculas, números, caracteres especiales, máximos y mínimos en longitud de contraseña, y tipo de caracteres especiales que se aceptarán de la DB
            string ExpresionRegular = ObtenerExpresionRegularPassword(Configuracioncontrasena.AceptaNumeros, 
                Configuracioncontrasena.AceptaMayusculas, Configuracioncontrasena.AceptaMinusculas, 
                Configuracioncontrasena.AceptaCaracteresEspeciales, Configuracioncontrasena.TipoCaracteresEspeciales, 
                Convert.ToInt32(Configuracioncontrasena.MinCaracteresStaff), Convert.ToInt32(Configuracioncontrasena.MaxCaracteresStaff));//Se obtiene la expresión regular que se agregará al campo de cambio de contraseña para validar los parámetros de seguridad
            return ValidarExpresion(ExpresionRegular, Contrasena);
        }

        //Método que genera una expresión regular para el campo de cambio de contraseña dependiendo de los parámetros de seguridad obtenidos de la DB
        private string ObtenerExpresionRegularPassword(bool AceptaNumeros, bool AceptaMayusculas, bool AceptaMinusculas, bool AceptaCaracteresEspeciales, string CaracteresEspeciales, int MinimoCaracteres, int MaximoCaracteres)
        {
            string CadenaAceptaNumeros = string.Empty;
            string CadenaAceptaMayusculas = string.Empty;
            string CadenaAceptaMinusculas = string.Empty;
            string CadenaAceptaCaracteresEspeciales = string.Empty;
            string ExpresionRegular = string.Empty;

            if (AceptaNumeros)
            {
                CadenaAceptaNumeros = "(?=(?:.*\\d){1})";
            }

            if (AceptaMayusculas)
            {
                CadenaAceptaMayusculas = "(?=(?:.*[A-Z]){1})";
            }

            if (AceptaMinusculas)
            {
                CadenaAceptaMinusculas = "(?=(?:.*[a-z]){1})";
            }

            if (AceptaCaracteresEspeciales)
            {
                if (!string.IsNullOrEmpty(CaracteresEspeciales))
                {
                    CadenaAceptaCaracteresEspeciales = "(?=(?:.*[" + CaracteresEspeciales + "]){1})";
                }
                else
                {
                    CadenaAceptaCaracteresEspeciales = "(?=(?:.*[-.,_@#$]){1})";
                }
            }

            ExpresionRegular = "^" + CadenaAceptaNumeros + CadenaAceptaMayusculas + CadenaAceptaMinusculas + CadenaAceptaCaracteresEspeciales + "\\S{" + MinimoCaracteres + "," + MaximoCaracteres + "}$";
            return ExpresionRegular;
        }

        private Boolean ValidarExpresion(string ExpresionRegular, string Contrasena)
        {
            Regex reg = new Regex(ExpresionRegular);
            Match match = reg.Match(Contrasena);
            if (!match.Success)
            {
                return false;
            }
            return true;
        }

        private void VerificaCamposVacios(string Contrasena, string ConfirmacionContrasena)
        {
            if (string.IsNullOrEmpty(Contrasena) || string.IsNullOrEmpty(ConfirmacionContrasena))//Verifica que la contraseña o la confirmación de contrasena no vengan vacíos.
            {
                throw new ApplicationException("Favor de utilizar al menos una mayúscula, una minúscula, un número y alguno de los siguientes signos @_-.#,$ con una longitud entre 12 y 16 caracteres.");
            }
        }

        private void VerificaContrasenasIguales(string Contrasena, string ConfirmacionContrasena)
        {
            if (Contrasena != ConfirmacionContrasena)//Envía un error con caso de que la contraseña y la confirmación de contraseña no sean iguales.
            {
                throw new ApplicationException("Las contraseñas no coinciden, Favor de verificar la información");
            }
        }

        public Boolean ValidarIntentos(string tipoAcceso, string Usuario)
        {
            string ValueSeguridad = ConfigurationManager.AppSettings["ValueSeguridad"].ToString();
            if (ValueSeguridad == "1")
            {
                int IdEmpresa = ObtenerEmpresaPorUsuario(tipoAcceso, Usuario);
                int Intentos = new DatLogin().ObtenerIntentosUsuario(tipoAcceso, Usuario);
                int IntentosEmpresa = new BusConfiguracionesEmpresas().ObtenerIntentosEmpresa(IdEmpresa);
                Intentos += 1;
                new DatLogin().AgregarIntentoFallidoLogin(tipoAcceso, Usuario, Intentos);
                //intentos += 1;
                //new DatLogin().AgregarIntentoFallidoLogin(Usuario, intentos);
                if (Intentos >= IntentosEmpresa)
                {
                    ActualizarEstatusSuspendidoEmpleado(tipoAcceso, Usuario);
                    return true;
                }
            }
            return false;
        }

        private int ObtenerEmpresaPorUsuario(string tipoAcceso, string Usuario)
        {
            int IdEmpresa = new DatLogin().ObtenerEmpresaPorUsuario(tipoAcceso, Usuario);
            return IdEmpresa;
        }

        private void ActualizarEstatusSuspendidoEmpleado(string tipoAcceso, string Usuario)
        {
            int LineasAfectadas = new DatLogin().ActualizarEstatusSuspendidoEmpleado(tipoAcceso, Usuario);
            if (LineasAfectadas == 0)
            {
                throw new ApplicationException("Ocurrió un error al suspender el usuario");
            }
        }

        public string VerificarPeriodicidadContrasena(int IdEmpresa, int IdEmpleado)
        {
            string ValueSeguridad = ConfigurationManager.AppSettings["ValueSeguridad"].ToString();
            string Mensaje = string.Empty;

            if (ValueSeguridad == "1")
            {
                int VigenciaContrasena = new BusConfiguracionesEmpresas().ObtenerDiasVigenciaContrasenaPorEmpresa(IdEmpresa);
                DateTime FechaUltimoCambioContrasena = new DatLogin().ObtenerFechaUltimoCambioContrasena(IdEmpleado).Date;
                DateTime FechaActual = DateTime.Now.Date;
                Mensaje = VerificaCambioContrasenaDiaAntes(FechaUltimoCambioContrasena, FechaActual, VigenciaContrasena);
                if (string.IsNullOrEmpty(Mensaje))
                {
                    Mensaje = VerificaCambioContrasenaMismoDia(FechaUltimoCambioContrasena, FechaActual, VigenciaContrasena);
                }
            }
            return Mensaje;
        }

        private string VerificaCambioContrasenaDiaAntes(DateTime FechaUltimoCambio, DateTime FechaActual, int VigenciaContrasena)
        {
            string Mensaje = string.Empty;
            DateTime FechaBusqueda = FechaActual.AddDays((VigenciaContrasena + 1) * (-1));
            if (FechaBusqueda.Date == FechaUltimoCambio.Date)
            {
                //Mensaje = "Tu contraseña vencerá en 24 horas, favor de reestablecerla.";
                Mensaje ="120";
            }
            return Mensaje;
        }

        private string VerificaCambioContrasenaMismoDia(DateTime FechaUltimoCambio, DateTime FechaActual, int VigenciaContrasena)
        {
            string Mensaje = "01";
            DateTime FechaBusqueda = FechaActual.AddDays((VigenciaContrasena) * (-1));
            if (FechaBusqueda.Date == FechaUltimoCambio.Date)
            {
                //Mensaje = "Hoy es la fecha límite para reestablecer tu contraseña.";
                Mensaje = "121";
            }
            return Mensaje;
        }

    }
}
