using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Services;
using com.inssoftmx.Utils;

namespace ADHAdmin
{
    /// <summary>
    /// Summary description for LoginService
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    [System.Web.Script.Services.ScriptService]
    public class LoginService : System.Web.Services.WebService
    {

        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private static string sessionRol = null;
        /// <summary>
        /// Variable de instancia, que hace referencia al objecto de Business.
        /// El objetos Business se encarga de referenciar al objeto Data.
        /// </summary>
        protected BusEnvioCorreo busEnvioCorreo = new BusEnvioCorreo();

        [WebMethod(EnableSession = true)]
        /*
         * Metodo que valida el inicio de seion cuando se da clic en boton entrar
         * el metodo regresa codigos de detalle donde:
         * 01 el usuario y contraseña son validos se deja pasar al sistema
         * 04 el usuario y/o contraseña son incorrectos
         * 103 Has Excedido el número de intentos, favor de acceder en 24 hrsx
         * 110 Usuario inactivo, favor de contactar a tu administrador
         * 111 Usuario bloqueado, favor de contactar a tu administrador.
         */
        public string inicioSesion(string origen, string user, string password)
        {
            string codigo = null;
            EntAccesoUsuarios entUsuario;
            try
            {
                //validamos si es necesario mostrar captcha en el tercer intento 
                if (Session["IntentsCaptcha"] == null)
                    Session["IntentsCaptcha"] = 0;
                if (Convert.ToInt32(Session["IntentsCaptcha"]) == 2)
                {
                    Session["IntentsCaptcha"] = Convert.ToInt32(Session["IntentsCaptcha"]) + 1;
                    return "123";
                }
                Session["IntentsCaptcha"] = Convert.ToInt32(Session["IntentsCaptcha"]) + 1;
                //Valida si el usuario existe para validar numero de intentos
                bool Existe = new BusLogin().VerificarUsuarioExistente(origen, user);

                if (Existe)
                {//Usuario encontrado
                    EntAccesoUsuarios AccesoUsuarios = new BusLogin().ValidarCredencialesAcceso(origen, user, password);
                    entUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                    if (AccesoUsuarios.Empleado != null)
                    {//Credenciales correctas
                        switch (AccesoUsuarios.Estatus.IdEstatus)
                        {
                            case 0: //usuario inactivo
                                codigo = "110";
                                break;
                            case 1:
                                //120:contraseña vence en 24 horas
                                //121:Fecha limite para restablecer contraseña
                                // 01:Accesso a la plataforma correcto.
                                codigo = ValidateLoginProcess(origen, AccesoUsuarios);
                               
                                bool esMaster = new BusLogin().esMaster(AccesoUsuarios.Empleado.IdEmpleado);

                                Session["tipoAccesoSesion"] = "Staff".Equals(origen) && esMaster ? "Master" : origen;
                                sessionRol = (string)Session["tipoAccesoSesion"];
                                break;
                            case 2: //usuario bloqueado
                                codigo = "111";
                                break;
                            case 3: //usuario suspendido
                                codigo = "103";
                                break;
                        }

                        new BusLogin().ReiniciarIntentos(origen, AccesoUsuarios.Empleado.IdEmpleado);
                    }
                    else
                    {
                        Boolean intentos = new BusSeguridadContrasenas().ValidarIntentos(origen, user);

                        if (intentos)
                        {//Excedio el numero de intentos permitidos
                            codigo = "103";
                        }
                        else
                        {//No existe el usuario o contraseña
                            codigo = "04";
                        }
                    }
                }
                else
                {//No existe el usuario o contraseña
                    codigo = "04";
                }
            }
            catch (Exception)
            {
                return null;
            }
           
            return codigo;
        }


        private string ValidateLoginProcess(string tipoAcceso, EntAccesoUsuarios AccesoUsuarios)
        {
            
            int IdEmpresa = AccesoUsuarios.Empleado.Empresa.IdEmpresa;
            int IdEmpleado = AccesoUsuarios.Empleado.IdEmpleado;
            bool EstatusCambioContrasena = Convert.ToBoolean(AccesoUsuarios.EstatusCambioContrasena);
            Session["UsuarioEmpleado"] = AccesoUsuarios;
            bool AvisoPrivacidadLeido = Convert.ToBoolean(AccesoUsuarios.AvisoPrivacidad);


            if (AvisoPrivacidadLeido)
            {
                //120,121 o 01
                if (EstatusCambioContrasena)
                {
                    return GenerarAcceso(tipoAcceso);
                }
                else
                {
                    return "124";
                }
            }
            else
            {
                //el usuario no ha aceptado el aviso de priivacidad
                new BusLogin().ReiniciarIntentos(tipoAcceso, IdEmpleado);
                return new BusLogin().ObtenerAvisoPrivacidad(IdEmpresa);
            }
        }


        /*Se comenta metodo no utilizado debido a que se incluye tipo de acceso al metodo GenerarAcceso*/
        /*private string ValidateUserAcces(int IdEmpresa, int IdEmpleado)
        {
            string code = ValidateUserData(IdEmpresa, IdEmpleado);
            if ("01".Equals(code.Trim()))
            {
                return GenerarAcceso();
            }
            return code;
        }

        private string ValidateUserData(int IdEmpresa, int IdEmpleado)
        {
            return new BusSeguridadContrasenas().VerificarPeriodicidadContrasena(IdEmpresa, IdEmpleado);
        }*/

        public string GenerarAcceso(string tipoAcceso)
        {
            string codeReturn = "";
            EntAccesoUsuarios AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
            int IdEmpresa = AccesoUsuario.Empleado.Empresa.IdEmpresa;
            int IdEmpleado = AccesoUsuario.Empleado.IdEmpleado;
            Session.Timeout = new BusConfiguracionesEmpresas().ObtenerTiempoSesionActivaPorEmpresa(IdEmpresa);

            new BusAccesoUsuarios().ActualizarFechaUltimoAcceso(tipoAcceso, IdEmpleado);
            new BusLogin().ReiniciarIntentos(tipoAcceso, IdEmpleado);
            //se agrega esta bandera en true para que se active el que inicie sesion en centro de notificacion

            if (AccesoUsuario.Rol.DescRol == "Master")
            {
                codeReturn = "02";
                Session["iniciaSesionNom035"] = false;
            } 
            else
            {
                codeReturn = "01";
                Session["iniciaSesionNom035"] = true;
            }
            
            return codeReturn;

        }

        [WebMethod(EnableSession = true)]
        public int aceptoAvisoPrivacidad(string origen, string user, string password)
        {
            EntAccesoUsuarios AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
            int IdEmpleado = AccesoUsuario.Empleado.IdEmpleado;
            return new BusLogin().ActualizarEstatusAvisoPrivacidad(origen, IdEmpleado);
        }

        [WebMethod(EnableSession = true)]
        public string cambiarContrasena(string origen, string user, string password, string confirmPassword)
        {
            try
            {
                EntAccesoUsuarios AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                int IdEmpresa = AccesoUsuario.Empleado.Empresa.IdEmpresa;
                int IdEmpleado = AccesoUsuario.Empleado.IdEmpleado;
                Boolean passwordCorrecto = new BusSeguridadContrasenas().ValidacionesPassword(IdEmpresa, IdEmpleado, user, password, confirmPassword);               
                if (!passwordCorrecto)
                {
                    return "03";
                }
                else {
                    Boolean actualizaContrasena = new BusLogin().ActualizarContrasena(origen, IdEmpleado, password);
                    if (actualizaContrasena)
                    {
                        new BusLogin().ReiniciarIntentos(origen, IdEmpleado);
                        return GenerarAcceso(origen);
                    }
                    else
                    {
                        return "03";
                    }
                }
            }
            catch (Exception)
            {
                return "Favor de contactar con el administrador.";
            }

        }

        [WebMethod(EnableSession = true)]
        public string enviarCorreo(string origen, string correo, string usuarioAcceso)
        {
            BusLogin busLogin = new BusLogin();

            EntAccesoUsuarios infoUsuario = new EntAccesoUsuarios();
            EntRecuperacionContrasena infoRecuperacionContrasena = new EntRecuperacionContrasena();
            try
            {
                bool existeUsuario = busLogin.BuscaCorreoValido(origen, correo, usuarioAcceso);

                if (existeUsuario)
                {
                    infoUsuario = busLogin.getInfoEmpleado(origen, correo, usuarioAcceso);
                    infoUsuario.Empleado.Email = correo;
                    infoRecuperacionContrasena = busLogin.getInfoRecuperacionContrasena(infoUsuario.Empleado.IdEmpleado);

                    if (infoRecuperacionContrasena.idCodigo == 0)//no tiene registro
                    {
                        infoRecuperacionContrasena = new EntRecuperacionContrasena();
                        infoRecuperacionContrasena = llenaNuevaInstanciaInfoContrasena(origen, infoUsuario);
                        busEnvioCorreo.enviaCorreoRecuperacionContrasena(infoRecuperacionContrasena);
                        return getCodigoAccion(busLogin.insertInfoCodigoContrasena(infoRecuperacionContrasena), "insert");
                    }
                    else
                    {
                        TimeSpan Dif = infoRecuperacionContrasena.fechaLimite.Subtract(DateTime.Now);
                        EntConfEmpRecuperacionContrasena entConfEmpRecuperacionContrasena = new EntConfEmpRecuperacionContrasena();
                        entConfEmpRecuperacionContrasena = busLogin.getinfoEmpresaRecuperacionContraseña(infoUsuario.Empleado.Empresa.IdEmpresa);
                        if (Dif.TotalMinutes > 0 && Dif.TotalMinutes <= entConfEmpRecuperacionContrasena.minutosValidacionToken)
                        {
                            return "02";
                        }
                        else
                        {
                            infoRecuperacionContrasena = new EntRecuperacionContrasena();
                            infoRecuperacionContrasena = llenaNuevaInstanciaInfoContrasena(origen, infoUsuario);
                            busEnvioCorreo.enviaCorreoRecuperacionContrasena(infoRecuperacionContrasena);
                            return getCodigoAccion(busLogin.updateInfoCodigoContrasena(infoRecuperacionContrasena), "update");
                        }
                    }
                }
                else
                {
                    return "05";
                }
            }
            catch (Exception)
            {
                return "Favor de contactar con el administrador.";
            }

        }

        public string getCodigoAccion(int codigo, string accion)
        {
            if (0 == codigo)
            {
                return accion.Equals("insert") ? "03" : "04";
            }
            else
            {
                return "01";
            }
        }

        public EntRecuperacionContrasena llenaNuevaInstanciaInfoContrasena(string tipoAcceso, EntAccesoUsuarios infoUsuario)
        {
            EntRecuperacionContrasena infoRecuperacionContrasena = new EntRecuperacionContrasena();
            DateTime today = DateTime.Now;
            BusLogin busLogin = new BusLogin();
            EntConfEmpRecuperacionContrasena entConfEmpRecuperacionContrasena = new EntConfEmpRecuperacionContrasena();
            entConfEmpRecuperacionContrasena = busLogin.getinfoEmpresaRecuperacionContraseña(infoUsuario.Empleado.Empresa.IdEmpresa);
            string codigo = busLogin.encrypt();//token generado aleatoriamente
            DateTime fechaLimite = today.AddMinutes(entConfEmpRecuperacionContrasena.minutosValidacionToken);//minutos para validacion de token
            infoRecuperacionContrasena.codigoContrasena = codigo;
            infoRecuperacionContrasena.idEmpleado = infoUsuario.Empleado.IdEmpleado;
            infoRecuperacionContrasena.fechaLimite = fechaLimite;
            infoRecuperacionContrasena.status = 1;
            infoRecuperacionContrasena.idEmpresa = infoUsuario.Empleado.Empresa.IdEmpresa;
            infoRecuperacionContrasena.fechaStatus = today;
            infoRecuperacionContrasena.urlRedirect = entConfEmpRecuperacionContrasena.urlRedirectEmp;
            string body = entConfEmpRecuperacionContrasena.bodyHtmlEmp;
            body = body.Replace("Nombre", infoUsuario.Empleado.Nombres);
            body = body.Replace("code", codigo);
            body = body.Replace("deadLine", fechaLimite.ToString());
            if ("Colaborador".Equals(tipoAcceso))
            {
                body = body.Replace("Liga", entConfEmpRecuperacionContrasena.urlRedirectEmp.Replace("WfLogin.aspx", "WfLoginSocios.aspx") + codigo);
            } else
            {
                body = body.Replace("Liga", entConfEmpRecuperacionContrasena.urlRedirectEmp + codigo);
            }
            infoRecuperacionContrasena.bodyHtml = body;//body en html
            infoRecuperacionContrasena.urlRedirect = entConfEmpRecuperacionContrasena.urlRedirectEmp;
            infoRecuperacionContrasena.enviarA = infoUsuario.Empleado.Email;
            infoRecuperacionContrasena.enviarDesde = entConfEmpRecuperacionContrasena.mailRemitente;
            infoRecuperacionContrasena.asunto = "Recuperación de contraseña";
            return infoRecuperacionContrasena;
        }



        [WebMethod(EnableSession = true)]
        public string generaPDFPrueba()
        {

            new BusLogin().generaPDF();

            return "01";
        }


        [WebMethod(EnableSession = true)]
        public string recuperarContrasenaByCode(string origen, string contrasena, string codigo)
        {
            try
            {
                BusLogin busLogin = new BusLogin();
                EntRecuperacionContrasena infoRecuperacionContrasena = new EntRecuperacionContrasena();
                infoRecuperacionContrasena = busLogin.getInfoRecuperacionContrasenaByCode(codigo);
                Boolean validaciones = new BusSeguridadContrasenas().ValidacionesPassword(infoRecuperacionContrasena.idEmpresa, infoRecuperacionContrasena.idEmpleado, contrasena);
                if (validaciones)
                {
                    if (!verificarPatronesSeguridad(contrasena))//desencriptar el base 64 y comparar la contraseña
                    {
                        if (infoRecuperacionContrasena.idCodigo == 0)//no tiene registro
                        {
                            return "06";
                        }
                        else
                        {
                            return comparaFechaCodigo(origen, infoRecuperacionContrasena, contrasena);
                        }
                    }
                    else
                    {
                        return "203";
                    }
                }
                else
                {
                    return "204";
                }


            }
            catch (Exception)
            {
                return "Favor de contactar con el administrador.";
            }
        }

        private string comparaFechaCodigo(string tipoAcceso, EntRecuperacionContrasena infoRecuperacionContrasena, string contrasena)
        {
            try
            {
                BusLogin busLogin = new BusLogin();
                TimeSpan Dif = infoRecuperacionContrasena.fechaLimite.Subtract(DateTime.Now);
                EntConfEmpRecuperacionContrasena entConfEmpRecuperacionContrasena = new EntConfEmpRecuperacionContrasena();
                entConfEmpRecuperacionContrasena = busLogin.getinfoEmpresaRecuperacionContraseña(infoRecuperacionContrasena.idEmpresa);
                if (Dif.TotalMinutes > 0 && Dif.TotalMinutes <= entConfEmpRecuperacionContrasena.minutosValidacionToken)
                {
                    return compararStatus(tipoAcceso, infoRecuperacionContrasena, contrasena);
                }
                else
                {
                    return "201";
                }
            }
            catch (Exception)
            {
                return "Favor de contactar con el administrador.";
            }
        }



        private string compararStatus(string tipoAcceso, EntRecuperacionContrasena infoRecuperacionContrasena, string contrasena)
        {
            BusLogin busLogin = new BusLogin();
            if (infoRecuperacionContrasena.status == 0)
            {
                return "202";
            }
            else
            {
                Boolean actualizaContrasena = new BusLogin().ActualizarContrasena(tipoAcceso, infoRecuperacionContrasena.idEmpleado, contrasena);
                if (actualizaContrasena)
                {
                    new BusLogin().ReiniciarIntentos(tipoAcceso, infoRecuperacionContrasena.idEmpleado);
                    infoRecuperacionContrasena.status = 0;
                    infoRecuperacionContrasena.fechaStatus = DateTime.Now;
                    busLogin.updateInfoCodigoContrasena(infoRecuperacionContrasena);
                    return "01";
                }
                else
                {
                    return "108";
                }
            }
        }



        private bool verificarPatronesSeguridad(string Password)
        {
            string password = new UtCifradoInformacion().desencriptar64(Password);
            bool error = false;
            string[] patrones = { "1234", "2345", "3456", "4567", "5678", "6789", "7890", "890", "0987", "9876", "8765", "7654", "6543", "5432", "4321", "321",
                "qwer", "wert", "erty",  "rtyu", "tyui", "yuio", "uiop", "poiu", "oiuy", "iuyt", "uytr", "ytre", "trew", "rewq",
                "asdf", "sdfg", "dfgh",  "fghj", "ghjk", "hjkl", "jklñ", "ñlkj", "lkjh", "kjhg", "jhgf", "hgfd", "gfds", "fdsa",
                "zxcv", "xcvb", "cvbn",  "vbnm", "mnbv", "nbvc", "bvcx", "vcxz"};
            char[] caracteres = password.ToLower().ToCharArray();
            int contador = 0;

            foreach (string item in patrones)//Verifica que la contraseña no contenga alguno de los patrones de teclado, en caso de existir, se envía un error.
            {
                if (password.ToLower().Contains(item))
                {
                    error = true;
                    return error;
                }
            }

            for (int letra = 0; letra < caracteres.Count() - 1; letra++)//Verifica que la contraseña no tenga letras repetidas. Ej. 'aaa', 'bbb', 'ccc'
            {
                if (caracteres[letra] == caracteres[letra + 1])//En caso de que una letra se repita consecutivamente dentro de una palabra, se aumenta un contador.
                {
                    contador += 1;
                }
            }

            if (contador >= 3)//Si el contador llega a 3 o más, se envía un error.
            {
                error = true;
            }

            return error;
        }

        [WebMethod(EnableSession = true)]
        public void enviarCorreoMasivo(string idEmpresa, int tipoEnvio)
        {

            try
            {
                //5.- Envío masivo de correos a doctores informando plataforma en mantenimiento.
                //6.- Happy path de plataforma productiva
                //7.- Envío masivo de correos a doctores solicitando borrado de caché y adjuntando guía de usuario con nuevos requerimientos Sprint
                List<EntCorreoInformativo> entCorreoInformativo = new BusLogin().llenadatosCorreoInformativo(idEmpresa, tipoEnvio);

                busEnvioCorreo.enviaCorreoInformativo(entCorreoInformativo);
            }

            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
            }

        }

        [WebMethod(EnableSession = true)]
        public string obtieneImagenEMpresaPadre()
        {
            return new BusEmpresas().ObtenerImagenEmpresaPadre(2);
        }

        [WebMethod(EnableSession = true)]
        public string validaSesion()
        {
            string redirect = "";
            if (Session.IsNewSession) {

                redirect = sessionRol != null && "Colaborador".Equals(sessionRol) ? "./WfLoginSocios.aspx?=2": "./WfLogin.aspx?=2";
            }
            return redirect;
        }
    }
}