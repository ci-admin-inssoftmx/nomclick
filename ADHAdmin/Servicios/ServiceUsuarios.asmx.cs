using ADHAdmin.Servicios;
using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using com.inssoftmx.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.Services;
using System.Web.UI.WebControls;


namespace ADHAdmin
{
    /// <summary>
    /// Descripción breve de ServiceUsuarios
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class ServiceUsuarios : WebService
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// Variable de instancia, que hace referencia al objecto de Business.
        /// El objetos Business se encarga de referenciar al objeto Data.
        /// </summary>
        protected BusSeguridadAcceso busSeguridadAcceso = new BusSeguridadAcceso();

        /*
         * Metodo que carga los usuarios de una empresa/sub-empresa y tipo de usuario
         */
        [WebMethod(EnableSession = true)]
        public List<EntEmpleado> obtieneUsuarios(int tipoempleado, string noColaborador, string nombre, int idEmpresa, string Accion, int idCentroDeTrabajo)
        {
            switch (Accion)
            {
                case "Alta":
                    Accion = "1";
                    break;
                case "Baja":
                    Accion = "2";
                    break;
                case "Consulta":
                    Accion = "3";
                    break;
                case "Modificacion":
                    Accion = "4";
                    break;

            }
            if (Accion == "1")
            {
                return new BusAccesoUsuarios().ObtenerUsuariosEmpleadosSinUsuario(tipoempleado, noColaborador, nombre, idEmpresa, idCentroDeTrabajo);
            }
            else
            {
                return new BusAccesoUsuarios().ObtenerUsuariosEmpleados(tipoempleado, noColaborador, nombre, idEmpresa, Accion, idCentroDeTrabajo);
            }

        }

        /*
        * Metodo obtiene la consulta de los usuarios
        */
        [WebMethod(EnableSession = true)]
        public EntAccesoUsuarios consultaUsuario(string tipoEmpleado, int idUsuario, int idEmpresa)
        {
            EntAccesoUsuarios entAccesoUsuarios;
            if (tipoEmpleado == "1")
            {
                entAccesoUsuarios = new BusAccesoUsuarios().ObtenerUsuarioStaff(idUsuario);

                if (entAccesoUsuarios.Empleado != null) {
                    entAccesoUsuarios.centrosDeTrabajoTreeView = obtenerNodosArbol(idEmpresa, idUsuario);
                }                
            }
            else
            {
                entAccesoUsuarios=  new BusAccesoUsuarios().ObtenerUsuarioColaborador(idUsuario);
            }

            return entAccesoUsuarios;
        }

        /*
       * Metodo que carga los usuarios de una empresa/sub-empresa y tipo de usuario
       */
        [WebMethod(EnableSession = true)]
        public int altaUsuario(string[] parametros, List<EntCentroDeTrabajo> listaCentrosDeTrabajo)
        {
            int resultado = 0;
            EntAccesoUsuarios datosUsuario = ObtenerEntidadUsuarioAlta(parametros);

            bool exiteUsuario = existeUsuario((datosUsuario.TipoAcceso == 1 ? "Staff" : "Colaborador"), datosUsuario.Usuario);

            if (!exiteUsuario)
            {
                if (parametros[1] == "1")//Staff
                {
                    resultado = new BusAccesoUsuarios().InsertaUsuarioStaff(datosUsuario, parametros[1]);
                    int idCentroOriginal = parametros[10] != null ? Convert.ToInt32(parametros[10]): 0;
                    asignarCentrosDeTrabajo(listaCentrosDeTrabajo, datosUsuario.Empleado.IdEmpleado, idCentroOriginal);
                   
                }
                else//Colaborador
                {
                    resultado = new BusAccesoUsuarios().InsertaUsuarioColaborador(datosUsuario, parametros[1]);
                }
            }

            return resultado;
        }

        private bool existeUsuario(string tipo, string usuario)
        {
            return new BusLogin().VerificarUsuarioExistente(tipo, usuario);
        }

        public EntAccesoUsuarios ObtenerEntidadUsuarioAlta(string[] parametros)
        {
            string TipoUsuario = parametros[1];

            EntAccesoUsuarios entAccesoUsuarios = new EntAccesoUsuarios();
            entAccesoUsuarios.IdAccesoUsuarioColaborador = Convert.ToInt32(parametros[9]); //Incrementable 
            entAccesoUsuarios.TipoAcceso = int.Parse(parametros[1]);
            entAccesoUsuarios.Usuario = parametros[2];
            entAccesoUsuarios.Contrasenia = parametros[3];
            entAccesoUsuarios.PasswordEncriptado = new UtCifradoInformacion().Encriptar(parametros[3]);
            entAccesoUsuarios.AvisoPrivacidad = 0;
            entAccesoUsuarios.FechaAvisoPrivacidad = null;
            entAccesoUsuarios.FechaUltimoAcceso = null;
            entAccesoUsuarios.EstatusCambioContrasena = 0;
            entAccesoUsuarios.FechaCreacion = DateTime.Now;
            entAccesoUsuarios.Intentos = 0;
            entAccesoUsuarios.Estatus = new EntCatEstatus();
            entAccesoUsuarios.Estatus.IdEstatus = int.Parse(parametros[4]);
            entAccesoUsuarios.Empleado = new EntEmpleado();
            entAccesoUsuarios.Empleado.IdEmpleado = int.Parse(parametros[5]);
            entAccesoUsuarios.Empleado.Nombres = parametros[6];
            entAccesoUsuarios.Empleado.Email = parametros[7];
            entAccesoUsuarios.Empleado.Empresa = new EntEmpresas();
            entAccesoUsuarios.Empleado.Empresa.IdEmpresa = Convert.ToInt32(parametros[0]);
            entAccesoUsuarios.Rol = new EntRoles();
            entAccesoUsuarios.Rol.IdRol = int.Parse(parametros[8]);

            return entAccesoUsuarios;
        }

        public EntAccesoUsuarios ObtenerEntidadUsuarioModificacion(string[] parametros)
        {

            string TipoUsuario = parametros[1];
            EntAccesoUsuarios entAccesoUsuarios = new EntAccesoUsuarios();
            entAccesoUsuarios.IdAccesoUsuarioColaborador = int.Parse(parametros[5]);
            entAccesoUsuarios.TipoAcceso = int.Parse(parametros[1]);
            entAccesoUsuarios.Usuario = parametros[2];
            if (parametros[10] == "0")//SI
            {
                entAccesoUsuarios.Contrasenia = parametros[3];
                entAccesoUsuarios.PasswordEncriptado = new UtCifradoInformacion().Encriptar(parametros[3]);
            }
            entAccesoUsuarios.AvisoPrivacidad = 0;
            entAccesoUsuarios.FechaAvisoPrivacidad = null;
            entAccesoUsuarios.FechaUltimoAcceso = null;
            entAccesoUsuarios.EstatusCambioContrasena = 0;
            entAccesoUsuarios.FechaCreacion = DateTime.Now;
            entAccesoUsuarios.Intentos = 0;
            entAccesoUsuarios.Estatus = new EntCatEstatus();
            entAccesoUsuarios.Estatus.IdEstatus = int.Parse(parametros[4]);
            entAccesoUsuarios.Empleado = new EntEmpleado();
            entAccesoUsuarios.Empleado.IdEmpleado = int.Parse(parametros[5]);
            entAccesoUsuarios.Empleado.Nombres = parametros[6];
            entAccesoUsuarios.Empleado.Email = parametros[7];
            entAccesoUsuarios.Empleado.Empresa = new EntEmpresas();
            entAccesoUsuarios.Empleado.Empresa.IdEmpresa = Convert.ToInt32(parametros[0]);
            entAccesoUsuarios.Rol = new EntRoles();
            entAccesoUsuarios.Rol.IdRol = int.Parse(parametros[8]);

            return entAccesoUsuarios;
        }


        /*
        * Metodo que carga los usuarios de una empresa/sub-empresa y tipo de usuario
        */
        [WebMethod(EnableSession = true)]
        public int eliminaUsuarios(int idEmpresa, string tipoEmpleado, int idEmpleado)
        {
            if (tipoEmpleado == "1")
            {
                return new BusAccesoUsuarios().EliminaUsuarioStaff(idEmpleado, idEmpresa);
            }
            else
            {
                return new BusAccesoUsuarios().EliminaUsuarioColaborador(idEmpleado);
            }
        }

        /*
        * Metodo que carga los roles por empresa
        */
        [WebMethod(EnableSession = true)]
        public List<EntRoles> ObtenerRolesActivosPorEmpresa(int idEmpresa, string tipoUsuario)
        {
            List<EntRoles> roles = new List<EntRoles>();
            List<EntRoles> rolesPorEmpresa = new BusRoles().ObtenerRolesActivosPorEmpresa(idEmpresa);
            List<EntPermisosRol> permisos = obtenerPermisosPorRol();

            if (permisos != null && permisos.Count > 0)
            {
                EntPermisosRol permiso = permisos.Find(item => item.tipoUsuarioPermitido == Convert.ToInt16(tipoUsuario));

                foreach(int rolPermitido in permiso.rolesPermitidos)
                {
                    EntRoles rol = rolesPorEmpresa.Find(item => item.IdRol == rolPermitido);

                    if (rol != null)
                    {
                        roles.Add(rol);
                    }
                }
            }

            return roles;
        }

        /*
        * Metodo que carga los status por empresa
        */
        [WebMethod(EnableSession = true)]
        public List<EntCatEstatus> ObtenerListaEstatusPorEmpresa(int idEmpresa)
        {
            return new BusAccesoUsuarios().ObtenerListaEstatusPorEmpresa(idEmpresa);
        }

        [WebMethod(EnableSession = true)]
        public string generaPassword(int idEmpresa, string tipoEmpleado)
        {
            EntSeguridad Seguridad = busSeguridadAcceso.ObtenerParametrosSeguridad(idEmpresa);//se obtienen los parámetros de seguridad referentes a Acetar mayúsculas, minúsculas, números, caracteres especiales, máximos y mínimos en longitud de contraseña, y tipo de caracteres especiales que se aceptarán de la DB

            int MinimoCaracteres = Int32.Parse(Seguridad.MinCaracteresStaff);//Se obtiene el mínimo de longitud de contraseña
            int MaximoCaracteres = Int32.Parse(Seguridad.MaxCaracteresStaff);//Se obtiene el máximo de longitud de contraseña
            return new UtRandomPassword().Generate(MinimoCaracteres, MaximoCaracteres);
        }

        [WebMethod(EnableSession = true)]
        public int modificaUsuario(string[] parametros, List<EntCentroDeTrabajo> listaCentrosDeTrabajo)
        {
            int modificacionEstatus = 0;
            bool restablecerPssword = false;
            if (parametros[10] == "0")
            {
                restablecerPssword = true;
            }
            EntAccesoUsuarios entidadAccesoUsuarios = ObtenerEntidadUsuarioModificacion(parametros);

            if (parametros[1] == "1")
            {
                modificacionEstatus = new BusAccesoUsuarios().ActualizaUsuarioStaff(entidadAccesoUsuarios, restablecerPssword, parametros[1]);
                if (entidadAccesoUsuarios.Empleado != null) {
                    actualizarCentrosDeTrabajoAsignados(listaCentrosDeTrabajo, entidadAccesoUsuarios.Empleado.IdEmpleado);
                }
               
            }
            else
            {
                modificacionEstatus = new BusAccesoUsuarios().ActualizaUsuarioColaborador(entidadAccesoUsuarios, restablecerPssword, parametros[1]);
            }

            //if (0 != modificacionEstatus)
            //{
            //    List<EntCatEstatus> listaEstatusUsuarioColStaff = new BusAccesoUsuarios().obtenerListaEstatusUsuarioColStaff(entidadAccesoUsuarios.Empleado.IdEmpleado);
            //    verificaEstatusTbEmpleado(listaEstatusUsuarioColStaff, entidadAccesoUsuarios.Empleado.IdEmpleado);
            //}

            return modificacionEstatus;
        }

        /// <summary>
        /// Se actualizan los centros  de trabao asignados al patron.
        /// </summary>
        /// <param name="listaCentrosDeTrabajoNuevos"></param>
        /// <param name="idEmpleado"></param>
        private void actualizarCentrosDeTrabajoAsignados(List<EntCentroDeTrabajo> listaCentrosDeTrabajoNuevos, int idEmpleado){
            BusAccesoUsuarios busAccesoUsuarios = new BusAccesoUsuarios();
            int idCentroOrigen = busAccesoUsuarios.obtenerCentroDeTrabajoOrigen(idEmpleado);
            List<EntCentroDeTrabajo> listaCentrosDeTrabajoAsignados = busAccesoUsuarios.obtenerCentrosDeTrabajoAsignados(idEmpleado);
            // elimina los centros de trabajo que fueron desasignados
            foreach (EntCentroDeTrabajo centroAsignado in listaCentrosDeTrabajoAsignados) {
                bool eliminado = true;
                foreach (EntCentroDeTrabajo centroNuevo in listaCentrosDeTrabajoNuevos) {
                    if (centroNuevo.idCentroDeTrabajo == centroAsignado.idCentroDeTrabajo) {
                        eliminado = false;
                        break;
                    }
                }
            
                if (eliminado && centroAsignado.idCentroDeTrabajo != idCentroOrigen) {
                    busAccesoUsuarios.eliminaCentrosDeTrabajoAsignados(centroAsignado.idCentroDeTrabajo,idEmpleado);
                }
            }


            //inserta los nuevos centros de trabajo
            foreach (EntCentroDeTrabajo centroNuevo in listaCentrosDeTrabajoNuevos)
            {
                bool nuevo = true;
                foreach (EntCentroDeTrabajo centroAsignado in listaCentrosDeTrabajoAsignados)
                {
                    if (centroNuevo.idCentroDeTrabajo == centroAsignado.idCentroDeTrabajo)
                    {
                        nuevo = false;
                        break;
                    }
                }

                if (nuevo && centroNuevo.idCentroDeTrabajo != idCentroOrigen)
                {
                    busAccesoUsuarios.insertaCentrosDeTrabajoPatron(idEmpleado,centroNuevo.idCentroDeTrabajo);

                }
            }
        }

        private int verificaEstatusTbEmpleado(List<EntCatEstatus> listaEstatusUsuarioColStaff, int idEmpleado)
        {
            int lineasActualizadas = 0;
            switch (listaEstatusUsuarioColStaff.Count)
            {
                case 1:
                    if (0 == listaEstatusUsuarioColStaff.ElementAt(0).IdEstatus)
                    {
                        lineasActualizadas  =  actualizarEstatusTbEmpleado(idEmpleado, listaEstatusUsuarioColStaff.ElementAt(0).IdEstatus);
                    }
                    else if (1 == listaEstatusUsuarioColStaff.ElementAt(0).IdEstatus)
                    {
                        lineasActualizadas = actualizarEstatusTbEmpleado(idEmpleado, listaEstatusUsuarioColStaff.ElementAt(0).IdEstatus);
                    }
                    break;
                case 2:
                    if (0 == listaEstatusUsuarioColStaff.ElementAt(0).IdEstatus && 0 == listaEstatusUsuarioColStaff.ElementAt(1).IdEstatus)
                    {
                        lineasActualizadas = actualizarEstatusTbEmpleado(idEmpleado, 0);
                    }
                    else if (1 == listaEstatusUsuarioColStaff.ElementAt(0).IdEstatus && 1 == listaEstatusUsuarioColStaff.ElementAt(1).IdEstatus)
                    {
                        lineasActualizadas = actualizarEstatusTbEmpleado(idEmpleado, 1);
                    }
                    else if (0 == listaEstatusUsuarioColStaff.ElementAt(0).IdEstatus && 1 == listaEstatusUsuarioColStaff.ElementAt(1).IdEstatus)
                    {
                        lineasActualizadas = actualizarEstatusTbEmpleado(idEmpleado, 1);
                    }
                    else if (1 == listaEstatusUsuarioColStaff.ElementAt(0).IdEstatus && 0 == listaEstatusUsuarioColStaff.ElementAt(1).IdEstatus)
                    {
                        lineasActualizadas = actualizarEstatusTbEmpleado(idEmpleado, 1);
                    }
                    break;
                default:
                    break;
            }
            return lineasActualizadas;
        }

        private int actualizarEstatusTbEmpleado(int idEmpleado, int estatus)
        {
            return new BusAccesoUsuarios().actualizarEstatusTbEmpleado(idEmpleado, estatus);
        }

        /*
         * Metodo que agrega los privilegios al staff
         */
        private static EntSegmentacionOrganizacional SegmentacionOrg;

        [WebMethod(EnableSession = true)]
        public int agregarPrivilegiosSttaff(string[] parametros)
        {
            return new BusSegmentacionOrganizacional().InsertSegmentacionOrganizacional(Convert.ToInt32(parametros[0]), parametros[1]);
        }

        /*
         * Metodo que llena la enridad de segmentacion organizacional del staff
         */
        public EntSegmentacionOrganizacional llenarInfoEntSegmentacionOrganizacional(string[] parametros)
        {
            if (SegmentacionOrg == null)
            {
                SegmentacionOrg = new EntSegmentacionOrganizacional();
            }
            SegmentacionOrg.Empleado = new EntEmpleado();
            SegmentacionOrg.Empleado.IdEmpleado = Convert.ToInt32(parametros[0]);
            SegmentacionOrg.IdUnidadNegocio = parametros[1];


            return SegmentacionOrg;
        }

        /*
         * Metodo que modifica los privilegios al staff
         */

        [WebMethod(EnableSession = true)]
        public int modificarPrivilegiosSttaff(string[] parametros)
        {
            return new BusSegmentacionOrganizacional().UpdateSegmentacionOrganizacional(Convert.ToInt32(parametros[0]), parametros[1]);
        }

        /*
         * Metodo que obtiene los privilegios al staff
         */
        [WebMethod(EnableSession = true)]
        public EntSegmentacionOrganizacional obtenerDatosporStaff(int idEmpleado)
        {
            EntSegmentacionOrganizacional entSegmentacion = new BusSegmentacionOrganizacional().ObtenerEntSegmentacionOrganizacional(idEmpleado);
            return entSegmentacion;
        }

        /*
         * Metodo que obtiene todos los privilegios de un staff
         */
        [WebMethod(EnableSession = true)]
        public List<EntCatUnidadNegocio> lstCatPrivilegios(int idEmpresa)
        {
            List<EntCatUnidadNegocio> lstPriv = new BusAccesoUsuarios().lstPrivilegios(idEmpresa);
            return lstPriv;
        }
        /*
         Método que se encarga de hacer el arreglo para el ábol
        */
        [WebMethod(EnableSession = true)]
        public string TablaPiramideModificacion(int idEmpleado, int idEmpresa)
        {
            try
            {
                EntAccesoUsuarios AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                int IdEmp = Convert.ToInt32(AccesoUsuario.Empleado.IdEmpleado);
                List<EntCatUnidadNegocio> tablaGeneralEmpleado = new BusAccesoUsuarios().lstPrivilegios(idEmpresa);
                List<EntCatUnidadNegocio> tablaPrivilegiosEmpleado = new BusReporteAtencionMedicaPrimaria().ObtenerPrivilegiosPorUsuario(idEmpleado, idEmpresa);
                string strDatos = "";

                if (tablaPrivilegiosEmpleado.Count > 0)
                {

                    strDatos = "[";

                    //Catalogo de area de saluf para formar el arbol vacio 
                    var areaSalud = tablaGeneralEmpleado.Select(x => x.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud).Distinct().ToList();
                    foreach (var area in areaSalud)
                    {
                        var selArea = tablaGeneralEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area).FirstOrDefault();
                        selArea.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.DescCatAreaSalud = selArea.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.DescCatAreaSalud.Replace("\n", "");
                        selArea.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.DescCatAreaSalud = selArea.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.DescCatAreaSalud.Replace("\t", "");
                        //Catalogo de area de salud forech que verifica si esta check el arbol     
                        strDatos = strDatos + "{";

                        var areaSaludPrivilegios = tablaPrivilegiosEmpleado.Select(x => x.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud).Distinct().ToList();

                        foreach (var areaprivilegios in areaSaludPrivilegios)
                        {
                            var selAreaPrivilegios = tablaPrivilegiosEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == areaprivilegios).FirstOrDefault();
                            if (selAreaPrivilegios.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == selArea.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud)
                            {
                                strDatos = strDatos + "state:{ checked: true},";
                            }
                        }
                        strDatos = strDatos + " text:'" + selArea.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.DescCatAreaSalud + "',";

                        #region Division

                        var catDivision = tablaGeneralEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area)
                             .Select(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision).Distinct().ToList();

                        foreach (var division in catDivision)
                        {
                            var selDivision = tablaGeneralEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                 && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division).FirstOrDefault();
                            selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.DescCatDivision = selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.DescCatDivision.Replace("\n", "");
                            selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.DescCatDivision = selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.DescCatDivision.Replace("\t", "");

                            if (catDivision.First() == division)
                            {
                                strDatos = strDatos + " nodes: [";
                            }
                            //  Catalogo de Division forech que verifica si esta check el arbol
                            strDatos = strDatos + "{";

                            var catDivisionPrivilegios = tablaPrivilegiosEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area)
                             .Select(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision).Distinct().ToList();

                            foreach (var divisionPrivilegios in catDivisionPrivilegios)
                            {
                                if (divisionPrivilegios == division)
                                {
                                    strDatos = strDatos + "state:{ checked: true},";
                                }
                            }
                            strDatos = strDatos + "tags: ['" + selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision + "']," + " text:" + "'" + selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.DescCatDivision + "',";
                            #region Territorio

                            var catTerritorio = tablaGeneralEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision)
                               .Select(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio).Distinct().ToList();

                            foreach (var territorio in catTerritorio)
                            {
                                var selTerritorio = tablaGeneralEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                     && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division
                                     && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == territorio).FirstOrDefault();

                                selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.DescCatTerritorio = selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.DescCatTerritorio.Replace("\n", "");
                                selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.DescCatTerritorio = selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.DescCatTerritorio.Replace("\t", "");

                                if (catTerritorio.First() == territorio)
                                {
                                    strDatos = strDatos + " nodes: [";
                                }
                                // Catalogo de Territorio forech que verifica si esta check el arbol
                                strDatos = strDatos + "{";

                                var catTerritorioPrivilegios = tablaPrivilegiosEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                               && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision)
                              .Select(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio).Distinct().ToList();

                                foreach (var territorioPrivilegios in catTerritorioPrivilegios)
                                {
                                    if (territorioPrivilegios == territorio)
                                    {
                                        strDatos = strDatos + "state:{ checked: true},";
                                    }
                                }
                                strDatos = strDatos + "tags: ['" + selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio + "']," + " text:" + "'" + selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.DescCatTerritorio + "',";

                                #region Estatal

                                var catEstatal = tablaGeneralEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                     && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision
                                     && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio)
                                    .Select(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio).Distinct().ToList();

                                foreach (var estatal in catEstatal)
                                {
                                    var selEstatal = tablaGeneralEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                        && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == territorio
                                        && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal).FirstOrDefault();

                                    selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.DescCatEstatalBinomio = selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.DescCatEstatalBinomio.Replace("\n", "");
                                    selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.DescCatEstatalBinomio = selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.DescCatEstatalBinomio.Replace("\t", "");

                                    if (catEstatal.First() == estatal)
                                    {
                                        strDatos = strDatos + " nodes: [";
                                    }
                                    // Catalogo de Estatal forech que verifica si esta check el arbol
                                    strDatos = strDatos + "{";
                                    var catEstatalPrivilegios = tablaPrivilegiosEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                 && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision
                                 && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio)
                                .Select(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio).Distinct().ToList();

                                    foreach (var estatalPrivilegios in catEstatalPrivilegios)
                                    {
                                        if (estatalPrivilegios == estatal)
                                        {
                                            strDatos = strDatos + "state:{ checked: true},";
                                        }
                                    }
                                    strDatos = strDatos + "tags: ['" + selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio + "']," + " text:" + "'" + selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.DescCatEstatalBinomio + "',";


                                    #region Region

                                    var catRegion = tablaGeneralEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                           && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision
                                           && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio
                                           && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal).Select(y => y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta).Distinct().ToList();

                                    foreach (var region in catRegion)
                                    {
                                        var selRegion = tablaGeneralEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                             && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == territorio
                                             && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal && y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta == region).FirstOrDefault();

                                        selRegion.LugarTrabajo.RegionPlanta.DescCatRegionPlanta = selRegion.LugarTrabajo.RegionPlanta.DescCatRegionPlanta.Replace("\n", "");
                                        selRegion.LugarTrabajo.RegionPlanta.DescCatRegionPlanta = selRegion.LugarTrabajo.RegionPlanta.DescCatRegionPlanta.Replace("\t", "");

                                        if (catRegion.First() == region)
                                        {
                                            strDatos = strDatos + " nodes: [";
                                        }
                                        // Catalogo de Region forech que verifica si esta check el arbol
                                        strDatos = strDatos + "{";
                                        var catRegionPrivilegios = tablaPrivilegiosEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                         && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision
                                         && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio
                                         && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal).Select(y => y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta).Distinct().ToList();

                                        foreach (var regionPrivilegios in catRegionPrivilegios)
                                        {
                                            if (regionPrivilegios == region)
                                            {
                                                strDatos = strDatos + "state:{ checked: true},";
                                            }
                                        }
                                        strDatos = strDatos + "tags: ['" + selRegion.LugarTrabajo.RegionPlanta.IdCatRegionPlanta + "']," + " text:" + "'" + selRegion.LugarTrabajo.RegionPlanta.DescCatRegionPlanta + "',";


                                        #region Luegar de trabajo

                                        var catLugarTrabajo = tablaGeneralEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                               && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision
                                               && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio
                                               && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal && y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta == region)
                                            .Select(y => y.LugarTrabajo.IdCatLugarTrabajo).Distinct().ToList();

                                        foreach (var lugarTrabajo in catLugarTrabajo)
                                        {
                                            var selLugarTrabajo = tablaGeneralEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                                 && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division
                                                 && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == territorio
                                                 && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal
                                                 && y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta == region
                                                 && y.LugarTrabajo.IdCatLugarTrabajo == lugarTrabajo).FirstOrDefault();

                                            selLugarTrabajo.LugarTrabajo.DescCatLugarTrabajo = selLugarTrabajo.LugarTrabajo.DescCatLugarTrabajo.Replace("\n", "");
                                            selLugarTrabajo.LugarTrabajo.DescCatLugarTrabajo = selLugarTrabajo.LugarTrabajo.DescCatLugarTrabajo.Replace("\t", "");

                                            if (catLugarTrabajo.First() == lugarTrabajo)
                                            {
                                                strDatos = strDatos + " nodes: [";
                                            }
                                            // Catalogo de Lugar Trabajo forech que verifica si esta check el arbol
                                            strDatos = strDatos + "{";
                                            var catLugarTrabajoPrivilegios = tablaPrivilegiosEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                          && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision
                                          && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio
                                          && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal && y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta == region)
                                            .Select(y => y.LugarTrabajo.IdCatLugarTrabajo).Distinct().ToList();

                                            foreach (var lugarTrabajoPrivilegios in catLugarTrabajoPrivilegios)
                                            {
                                                if (lugarTrabajoPrivilegios == lugarTrabajo)
                                                {
                                                    strDatos = strDatos + "state:{ checked: true},";
                                                }
                                            }
                                            strDatos = strDatos + "tags: ['" + selLugarTrabajo.LugarTrabajo.IdCatLugarTrabajo + "']," + " text:" + "'" + selLugarTrabajo.LugarTrabajo.DescCatLugarTrabajo + "',";

                                            #region Unidad

                                            var catUnidadNegocio = tablaGeneralEmpleado.Select(x => x)
                                                 .Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                                   && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision
                                                   && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio
                                                   && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal
                                                   && y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta == region
                                                   && y.LugarTrabajo.IdCatLugarTrabajo == lugarTrabajo)
                                                   .Select(y => y.IdCatUnidadNegocio).Distinct().ToList();

                                            foreach (var unidadNegocio in catUnidadNegocio)
                                            {
                                                var selUnidadNegocio = tablaGeneralEmpleado.Select(x => x).
                                                    Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                                     && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division
                                                     && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == territorio
                                                     && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal
                                                     && y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta == region
                                                     && y.LugarTrabajo.IdCatLugarTrabajo == lugarTrabajo
                                                     && y.IdCatUnidadNegocio == unidadNegocio).FirstOrDefault();

                                                selUnidadNegocio.DescCatUnidadNegocio = selUnidadNegocio.DescCatUnidadNegocio.Replace("\n", "");
                                                selUnidadNegocio.DescCatUnidadNegocio = selUnidadNegocio.DescCatUnidadNegocio.Replace("\t", "");

                                                if (catUnidadNegocio.First() == unidadNegocio)
                                                {
                                                    strDatos = strDatos + " nodes: [";
                                                }
                                                // Catalogo de Unidad de Negocio forech que verifica si esta check el arbol
                                                strDatos = strDatos + "{";
                                                var catUnidadNegocioPrivilegios = tablaPrivilegiosEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                                   && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision
                                                   && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio
                                                   && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal
                                                   && y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta == region
                                                   && y.LugarTrabajo.IdCatLugarTrabajo == lugarTrabajo).Select(y => y.IdCatUnidadNegocio).Distinct().ToList();

                                                foreach (var unidadNegocioPrivilegios in catUnidadNegocioPrivilegios)
                                                {
                                                    if (unidadNegocioPrivilegios == unidadNegocio)
                                                    {
                                                        strDatos = strDatos + "state:{ checked: true},";
                                                    }
                                                }
                                                strDatos = strDatos + "tags: ['" + selUnidadNegocio.IdCatUnidadNegocio + "']," + " text:" + "'" + selUnidadNegocio.DescCatUnidadNegocio + "'";

                                                if (catUnidadNegocio.Last() == unidadNegocio)
                                                {
                                                    strDatos = strDatos + "}]";
                                                }
                                                else
                                                {
                                                    strDatos = strDatos + "},";
                                                }

                                            }// Cierra Foreach unidadNegocio

                                            #endregion

                                            if (catLugarTrabajo.Last() == lugarTrabajo)
                                            {
                                                strDatos = strDatos + "}]";
                                            }
                                            else
                                            {
                                                strDatos = strDatos + "},";
                                            }

                                        }// Cierre de foreach de Lugar de trabajo 



                                        #endregion

                                        if (catRegion.Last() == region)
                                        {
                                            strDatos = strDatos + "}]";
                                        }
                                        else
                                        {
                                            strDatos = strDatos + "},";
                                        }
                                        // }//Cierre de privilegios Region
                                    }// Cierre de foreach de Region


                                    #endregion

                                    if (catEstatal.Last() == estatal)
                                    {
                                        strDatos = strDatos + "}]";
                                    }
                                    else
                                    {
                                        strDatos = strDatos + "},";
                                    }

                                }// Cierre de foreach de Estatal

                                #endregion

                                if (catTerritorio.Last() == territorio)
                                {
                                    strDatos = strDatos + "}]";
                                }
                                else
                                {
                                    strDatos = strDatos + "},";
                                }

                            }// Cierre de forech de territorio                
                            #endregion
                            if (catDivision.Last() == division)
                            {
                                strDatos = strDatos + "}]";
                            }
                            else
                            {
                                strDatos = strDatos + "},";
                            }

                        }// Cierre de forech de division 

                        #endregion


                        if (areaSalud.Last() == area)
                        {
                            // strDatos = strDatos + "}]";
                        }
                        else
                        {
                            strDatos = strDatos + "},";
                        }

                    }//Cierre de forech de Area de salud 
                    strDatos = strDatos + "}]";
                }

                return strDatos;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        /*
         Método que se encarga de hacer el arreglo para el ábol
         */
        [WebMethod(EnableSession = true)]
        public string TablaPiramideConsulta(int idEmpleado, int idEmpresa)
        {
            try
            {
                EntAccesoUsuarios AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                int IdEmp = Convert.ToInt32(AccesoUsuario.Empleado.IdEmpleado);
                string strDatos = "";

                //lstPrivilegios

                List<EntCatUnidadNegocio> tablaGeneralEmpleado = new BusReporteAtencionMedicaPrimaria().ObtenerPrivilegiosPorUsuario(idEmpleado, idEmpresa);
                if (tablaGeneralEmpleado.Count > 0)
                {
                    strDatos = "[";
                    var areaSalud = tablaGeneralEmpleado.Select(x => x.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud).Distinct().ToList();
                    foreach (var area in areaSalud)
                    {
                        var selArea = tablaGeneralEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area).FirstOrDefault();
                        selArea.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.DescCatAreaSalud = selArea.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.DescCatAreaSalud.Replace("\n", "");
                        selArea.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.DescCatAreaSalud = selArea.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.DescCatAreaSalud.Replace("\t", "");
                        //if (areaSalud.First() == area)
                        //{
                        //    strDatos = strDatos + " nodes: [";
                        //}

                        strDatos = strDatos + "{";
                        strDatos = strDatos + "state:{ checked: true},";
                        strDatos = strDatos + " text:" + "'" + selArea.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud + "-" + selArea.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.DescCatAreaSalud + "',";
                        strDatos = strDatos + "";

                        var catDivision = tablaGeneralEmpleado.Select(x => x)
                             .Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area)
                             .Select(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision).Distinct().ToList();
                        foreach (var division in catDivision)
                        {
                            var selDivision = tablaGeneralEmpleado.Select(x => x).
                                Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                 && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division)
                                .FirstOrDefault();
                            selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.DescCatDivision = selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.DescCatDivision.Replace("\n", "");
                            selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.DescCatDivision = selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.DescCatDivision.Replace("\t", "");

                            if (catDivision.First() == division)
                            {

                                strDatos = strDatos + " nodes: [";

                            }

                            strDatos = strDatos + "{";
                            strDatos = strDatos + "state:{ checked: true,expanded: true},";
                            strDatos = strDatos + "tags: ['" + selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision + "']," + " text:" + "'" + selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.DescCatDivision + "',";
                            strDatos = strDatos + "";


                            var catTerritorio = tablaGeneralEmpleado.Select(x => x)
                           .Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                            && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision)
                           .Select(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio).Distinct().ToList();
                            foreach (var territorio in catTerritorio)
                            {
                                var selTerritorio = tablaGeneralEmpleado.Select(x => x).
                                    Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                     && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division
                                     && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == territorio)
                                    .FirstOrDefault();

                                selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.DescCatTerritorio = selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.DescCatTerritorio.Replace("\n", "");
                                selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.DescCatTerritorio = selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.DescCatTerritorio.Replace("\t", "");

                                if (catTerritorio.First() == territorio)
                                {
                                    strDatos = strDatos + " nodes: [";
                                }

                                strDatos = strDatos + "{";
                                strDatos = strDatos + "state:{ checked: true,expanded: true},";
                                strDatos = strDatos + "tags: ['" + selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio + "']," + " text:" + "'" + selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.DescCatTerritorio + "',";

                                strDatos = strDatos + "";


                                var catEstatal = tablaGeneralEmpleado.Select(x => x)
                                    .Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                     && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision
                                     && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio)
                                    .Select(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio).Distinct().ToList();


                                foreach (var estatal in catEstatal)
                                {
                                    var selEstatal = tablaGeneralEmpleado.Select(x => x).
                                       Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                        && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division
                                        && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == territorio
                                        && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal)
                                       .FirstOrDefault();

                                    selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.DescCatEstatalBinomio = selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.DescCatEstatalBinomio.Replace("\n", "");
                                    selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.DescCatEstatalBinomio = selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.DescCatEstatalBinomio.Replace("\t", "");

                                    if (catEstatal.First() == estatal)
                                    {
                                        strDatos = strDatos + " nodes: [";
                                    }

                                    strDatos = strDatos + "{";
                                    strDatos = strDatos + "state:{ checked: true,expanded: true},";
                                    strDatos = strDatos + "tags: ['" + selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio + "']," + " text:" + "'" + selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.DescCatEstatalBinomio + "',";

                                    strDatos = strDatos + "";


                                    var catRegion = tablaGeneralEmpleado.Select(x => x)
                                    .Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                           && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision
                                           && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio
                                           && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal)
                                    .Select(y => y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta).Distinct().ToList();
                                    foreach (var region in catRegion)
                                    {
                                        var selRegion = tablaGeneralEmpleado.Select(x => x).
                                            Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                             && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division
                                             && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == territorio
                                             && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal
                                             && y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta == region).FirstOrDefault();

                                        selRegion.LugarTrabajo.RegionPlanta.DescCatRegionPlanta = selRegion.LugarTrabajo.RegionPlanta.DescCatRegionPlanta.Replace("\n", "");
                                        selRegion.LugarTrabajo.RegionPlanta.DescCatRegionPlanta = selRegion.LugarTrabajo.RegionPlanta.DescCatRegionPlanta.Replace("\t", "");

                                        if (catRegion.First() == region)
                                        {
                                            strDatos = strDatos + " nodes: [";
                                        }

                                        strDatos = strDatos + "{";
                                        strDatos = strDatos + "state:{ checked: true,expanded: true},";
                                        strDatos = strDatos + "tags: ['" + selRegion.LugarTrabajo.RegionPlanta.IdCatRegionPlanta + "']," + " text:" + "'" + selRegion.LugarTrabajo.RegionPlanta.DescCatRegionPlanta + "',";

                                        strDatos = strDatos + "";

                                        var catLugarTrabajo = tablaGeneralEmpleado.Select(x => x)
                                             .Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                               && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision
                                               && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio
                                               && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal
                                               && y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta == region)
                                            .Select(y => y.LugarTrabajo.IdCatLugarTrabajo).Distinct().ToList();

                                        foreach (var lugarTrabajo in catLugarTrabajo)
                                        {
                                            var selLugarTrabajo = tablaGeneralEmpleado.Select(x => x).
                                                Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                                 && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division
                                                 && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == territorio
                                                 && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal
                                                 && y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta == region
                                                 && y.LugarTrabajo.IdCatLugarTrabajo == lugarTrabajo).FirstOrDefault();

                                            selLugarTrabajo.LugarTrabajo.DescCatLugarTrabajo = selLugarTrabajo.LugarTrabajo.DescCatLugarTrabajo.Replace("\n", "");
                                            selLugarTrabajo.LugarTrabajo.DescCatLugarTrabajo = selLugarTrabajo.LugarTrabajo.DescCatLugarTrabajo.Replace("\t", "");

                                            if (catLugarTrabajo.First() == lugarTrabajo)
                                            {
                                                strDatos = strDatos + " nodes: [";
                                            }

                                            strDatos = strDatos + "{";
                                            strDatos = strDatos + "state:{ checked: true,expanded: true},";
                                            strDatos = strDatos + "tags: ['" + selLugarTrabajo.LugarTrabajo.IdCatLugarTrabajo + "']," + " text:" + "'" + selLugarTrabajo.LugarTrabajo.DescCatLugarTrabajo + "',";

                                            strDatos = strDatos + "";

                                            var catUnidadNegocio = tablaGeneralEmpleado.Select(x => x)
                                                 .Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                                   && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision
                                                   && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio
                                                   && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal
                                                   && y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta == region
                                                   && y.LugarTrabajo.IdCatLugarTrabajo == lugarTrabajo)
                                                   .Select(y => y.IdCatUnidadNegocio).Distinct().ToList();

                                            foreach (var unidadNegocio in catUnidadNegocio)
                                            {
                                                var selUnidadNegocio = tablaGeneralEmpleado.Select(x => x).
                                                    Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                                     && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division
                                                     && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == territorio
                                                     && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal
                                                     && y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta == region
                                                     && y.LugarTrabajo.IdCatLugarTrabajo == lugarTrabajo
                                                     && y.IdCatUnidadNegocio == unidadNegocio).FirstOrDefault();

                                                selUnidadNegocio.DescCatUnidadNegocio = selUnidadNegocio.DescCatUnidadNegocio.Replace("\n", "");
                                                selUnidadNegocio.DescCatUnidadNegocio = selUnidadNegocio.DescCatUnidadNegocio.Replace("\t", "");

                                                if (catUnidadNegocio.First() == unidadNegocio)
                                                {
                                                    strDatos = strDatos + " nodes: [";
                                                }

                                                strDatos = strDatos + "{";
                                                strDatos = strDatos + "state:{ checked: true },";
                                                strDatos = strDatos + "tags: ['" + selUnidadNegocio.IdCatUnidadNegocio + "']," + " text:" + "'" + selUnidadNegocio.DescCatUnidadNegocio + "'";

                                                strDatos = strDatos + "";

                                                if (catUnidadNegocio.Last() == unidadNegocio)
                                                {
                                                    strDatos = strDatos + "}]";
                                                }
                                                else
                                                {
                                                    strDatos = strDatos + "},";
                                                }

                                            }// Cierra Foreach unidadNegocio



                                            if (catLugarTrabajo.Last() == lugarTrabajo)
                                            {
                                                strDatos = strDatos + "}]";
                                            }
                                            else
                                            {
                                                strDatos = strDatos + "},";
                                            }
                                        }// Cierre de foreach de Lugar de trabajo 


                                        if (catRegion.Last() == region)
                                        {
                                            strDatos = strDatos + "}]";
                                        }
                                        else
                                        {
                                            strDatos = strDatos + "},";
                                        }
                                    }// Cierre de foreach de Region

                                    if (catEstatal.Last() == estatal)
                                    {
                                        strDatos = strDatos + "}]";
                                    }
                                    else
                                    {
                                        strDatos = strDatos + "},";
                                    }
                                }// Cierre de foreach de Estatal

                                if (catTerritorio.Last() == territorio)
                                {
                                    strDatos = strDatos + "}]";
                                }
                                else
                                {
                                    strDatos = strDatos + "},";
                                }
                            }// Cierre de forech de territorio  

                            if (catDivision.Last() == division)
                            {
                                strDatos = strDatos + "}]";
                            }
                            else
                            {
                                strDatos = strDatos + "},";
                            }
                        }// Cierre de forech de division 

                        if (areaSalud.Last() == area)
                        {
                            // strDatos = strDatos + "}]";
                        }
                        else
                        {
                            strDatos = strDatos + "},";
                        }
                    }//Cierre de forech de Area de salud 

                    // strDatos = strDatos + "state:{ checked: true, disabled:true ,expanded: true },";
                    strDatos = strDatos + "}]";

                    return strDatos;
                }
                return strDatos;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        /*
         Método que se encarga de hacer el arreglo para el ábol en consulta
         */
        [WebMethod(EnableSession = true)]
        public string TablaPiramide(int idEmpleado, int idEmpresa)
        {
            try
            {
                EntAccesoUsuarios AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                int IdEmp = Convert.ToInt32(AccesoUsuario.Empleado.IdEmpleado);
                string strDatos;
                strDatos = "[";

                List<EntCatUnidadNegocio> tablaGeneralEmpleado = new BusAccesoUsuarios().lstPrivilegios(idEmpresa);
                /// List<EntCatUnidadNegocio> tablaPrivilegiosEmpleado = new BusReporteAtencionMedicaPrimaria().ObtenerPrivilegiosPorUsuario(idEmpleado);
                //Catalogo de area de salud para formar el arbol vacio 
                var areaSalud = tablaGeneralEmpleado.Select(x => x.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud).Distinct().ToList();
                foreach (var area in areaSalud)
                {
                    var selArea = tablaGeneralEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area).FirstOrDefault();
                    selArea.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.DescCatAreaSalud = selArea.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.DescCatAreaSalud.Replace("\n", "");
                    selArea.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.DescCatAreaSalud = selArea.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.DescCatAreaSalud.Replace("\t", "");

                    strDatos = strDatos + "{";
                    strDatos = strDatos + " text:" + "'" + selArea.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud + "-" + selArea.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.DescCatAreaSalud + "',";
                    strDatos = strDatos + "";

                    var catDivision = tablaGeneralEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area)
                         .Select(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision).Distinct().ToList();

                    foreach (var division in catDivision)
                    {
                        var selDivision = tablaGeneralEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                             && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division).FirstOrDefault();
                        selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.DescCatDivision = selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.DescCatDivision.Replace("\n", "");
                        selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.DescCatDivision = selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.DescCatDivision.Replace("\t", "");

                        if (catDivision.First() == division)
                        {
                            strDatos = strDatos + " nodes: [";
                        }
                        strDatos = strDatos + "{";
                        strDatos = strDatos + "tags: ['" + selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision + "']," + " text:" + "'" + selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.DescCatDivision + "',";
                        strDatos = strDatos + "";

                        var catTerritorio = tablaGeneralEmpleado.Select(x => x)
                           .Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                            && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision)
                           .Select(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio).Distinct().ToList();
                        foreach (var territorio in catTerritorio)
                        {
                            var selTerritorio = tablaGeneralEmpleado.Select(x => x).
                                Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                 && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division
                                 && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == territorio)
                                .FirstOrDefault();

                            selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.DescCatTerritorio = selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.DescCatTerritorio.Replace("\n", "");
                            selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.DescCatTerritorio = selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.DescCatTerritorio.Replace("\t", "");

                            if (catTerritorio.First() == territorio)
                            {
                                strDatos = strDatos + " nodes: [";
                            }

                            strDatos = strDatos + "{";
                            strDatos = strDatos + "tags: ['" + selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio + "']," + " text:" + "'" + selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.DescCatTerritorio + "',";
                            strDatos = strDatos + "";


                            var catEstatal = tablaGeneralEmpleado.Select(x => x)
                                .Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                 && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision
                                 && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio)
                                .Select(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio).Distinct().ToList();


                            foreach (var estatal in catEstatal)
                            {
                                var selEstatal = tablaGeneralEmpleado.Select(x => x).
                                   Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                    && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division
                                    && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == territorio
                                    && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal)
                                   .FirstOrDefault();

                                selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.DescCatEstatalBinomio = selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.DescCatEstatalBinomio.Replace("\n", "");
                                selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.DescCatEstatalBinomio = selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.DescCatEstatalBinomio.Replace("\t", "");

                                if (catEstatal.First() == estatal)
                                {
                                    strDatos = strDatos + " nodes: [";
                                }

                                strDatos = strDatos + "{";
                                strDatos = strDatos + "tags: ['" + selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio + "']," + " text:" + "'" + selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.DescCatEstatalBinomio + "',";
                                strDatos = strDatos + "";


                                var catRegion = tablaGeneralEmpleado.Select(x => x)
                                .Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                       && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision
                                       && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio
                                       && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal)
                                .Select(y => y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta).Distinct().ToList();
                                foreach (var region in catRegion)
                                {
                                    var selRegion = tablaGeneralEmpleado.Select(x => x).
                                        Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                         && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division
                                         && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == territorio
                                         && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal
                                         && y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta == region).FirstOrDefault();

                                    selRegion.LugarTrabajo.RegionPlanta.DescCatRegionPlanta = selRegion.LugarTrabajo.RegionPlanta.DescCatRegionPlanta.Replace("\n", "");
                                    selRegion.LugarTrabajo.RegionPlanta.DescCatRegionPlanta = selRegion.LugarTrabajo.RegionPlanta.DescCatRegionPlanta.Replace("\t", "");

                                    if (catRegion.First() == region)
                                    {
                                        strDatos = strDatos + " nodes: [";
                                    }

                                    strDatos = strDatos + "{";
                                    strDatos = strDatos + "tags: ['" + selRegion.LugarTrabajo.RegionPlanta.IdCatRegionPlanta + "']," + " text:" + "'" + selRegion.LugarTrabajo.RegionPlanta.DescCatRegionPlanta + "',";
                                    strDatos = strDatos + "";

                                    var catLugarTrabajo = tablaGeneralEmpleado.Select(x => x)
                                         .Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                           && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision
                                           && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio
                                           && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal
                                           && y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta == region)
                                        .Select(y => y.LugarTrabajo.IdCatLugarTrabajo).Distinct().ToList();

                                    foreach (var lugarTrabajo in catLugarTrabajo)
                                    {
                                        var selLugarTrabajo = tablaGeneralEmpleado.Select(x => x).
                                            Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                             && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division
                                             && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == territorio
                                             && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal
                                             && y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta == region
                                             && y.LugarTrabajo.IdCatLugarTrabajo == lugarTrabajo).FirstOrDefault();

                                        selLugarTrabajo.LugarTrabajo.DescCatLugarTrabajo = selLugarTrabajo.LugarTrabajo.DescCatLugarTrabajo.Replace("\n", "");
                                        selLugarTrabajo.LugarTrabajo.DescCatLugarTrabajo = selLugarTrabajo.LugarTrabajo.DescCatLugarTrabajo.Replace("\t", "");

                                        if (catLugarTrabajo.First() == lugarTrabajo)
                                        {
                                            strDatos = strDatos + " nodes: [";
                                        }

                                        strDatos = strDatos + "{";
                                        strDatos = strDatos + "tags: ['" + selLugarTrabajo.LugarTrabajo.IdCatLugarTrabajo + "']," + " text:" + "'" + selLugarTrabajo.LugarTrabajo.DescCatLugarTrabajo + "',";
                                        strDatos = strDatos + "";

                                        var catUnidadNegocio = tablaGeneralEmpleado.Select(x => x)
                                             .Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                               && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision
                                               && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio
                                               && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal
                                               && y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta == region
                                               && y.LugarTrabajo.IdCatLugarTrabajo == lugarTrabajo)
                                               .Select(y => y.IdCatUnidadNegocio).Distinct().ToList();

                                        foreach (var unidadNegocio in catUnidadNegocio)
                                        {
                                            var selUnidadNegocio = tablaGeneralEmpleado.Select(x => x).
                                                Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                                 && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division
                                                 && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == territorio
                                                 && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal
                                                 && y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta == region
                                                 && y.LugarTrabajo.IdCatLugarTrabajo == lugarTrabajo
                                                 && y.IdCatUnidadNegocio == unidadNegocio).FirstOrDefault();

                                            selUnidadNegocio.DescCatUnidadNegocio = selUnidadNegocio.DescCatUnidadNegocio.Replace("\n", "");
                                            selUnidadNegocio.DescCatUnidadNegocio = selUnidadNegocio.DescCatUnidadNegocio.Replace("\t", "");

                                            if (catUnidadNegocio.First() == unidadNegocio)
                                            {
                                                strDatos = strDatos + " nodes: [";
                                            }

                                            strDatos = strDatos + "{";
                                            strDatos = strDatos + "tags: ['" + selUnidadNegocio.IdCatUnidadNegocio + "']," + " text:" + "'" + selUnidadNegocio.DescCatUnidadNegocio + "'";
                                            strDatos = strDatos + "";

                                            if (catUnidadNegocio.Last() == unidadNegocio)
                                            {
                                                strDatos = strDatos + "}]";
                                            }
                                            else
                                            {
                                                strDatos = strDatos + "},";
                                            }

                                        }// Cierra Foreach unidadNegocio



                                        if (catLugarTrabajo.Last() == lugarTrabajo)
                                        {
                                            strDatos = strDatos + "}]";
                                        }
                                        else
                                        {
                                            strDatos = strDatos + "},";
                                        }
                                    }// Cierre de foreach de Lugar de trabajo 


                                    if (catRegion.Last() == region)
                                    {
                                        strDatos = strDatos + "}]";
                                    }
                                    else
                                    {
                                        strDatos = strDatos + "},";
                                    }
                                }// Cierre de foreach de Region

                                if (catEstatal.Last() == estatal)
                                {
                                    strDatos = strDatos + "}]";
                                }
                                else
                                {
                                    strDatos = strDatos + "},";
                                }
                            }// Cierre de foreach de Estatal

                            if (catTerritorio.Last() == territorio)
                            {
                                strDatos = strDatos + "}]";
                            }
                            else
                            {
                                strDatos = strDatos + "},";
                            }
                        }// Cierre de forech de territorio  

                        if (catDivision.Last() == division)
                        {
                            strDatos = strDatos + "}]";
                        }
                        else
                        {
                            strDatos = strDatos + "},";
                        }
                    }// Cierre de forech de division 

                    if (areaSalud.Last() == area)
                    {
                        // strDatos = strDatos + "}]";
                    }
                    else
                    {
                        strDatos = strDatos + "},";
                    }

                }//Cierre de forech de Area de salud 

                strDatos = strDatos + "}]";
                return strDatos;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        /*
         Método que se encarga de obtener la unidad de negocio para el hidden del arbol 
         */
        [WebMethod(EnableSession = true)]
        public EntSegmentacionOrganizacional obtenerDatosUnidadNegocioEmpleadoArbol(int idEmpleado)
        {
            EntSegmentacionOrganizacional UnidadNegocio = new BusSegmentacionOrganizacional().obtenerDatosEmpleadoUnidadNegocio(idEmpleado);
            return UnidadNegocio;
        }
        /*
         Método que se encarga de hacer el arbol cuando consultas el arbol en  alta 
         */
        [WebMethod(EnableSession = true)]
        public string TablaPiramideConsultaAlta(string Privilegios, int idEmpresa)
        {
            try
            {
                EntAccesoUsuarios AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                int IdEmp = Convert.ToInt32(AccesoUsuario.Empleado.IdEmpleado);
                List<EntCatUnidadNegocio> tablaGeneralEmpleado = new BusAccesoUsuarios().lstPrivilegios(idEmpresa);
                List<EntCatUnidadNegocio> tablaPrivilegiosEmpleado = new BusSegmentacionOrganizacional().obtenerPrivilegiosAlta(Privilegios, idEmpresa);
                string strDatos = "";

                if (tablaPrivilegiosEmpleado.Count > 0)
                {

                    strDatos = "[";

                    //Catalogo de area de saluf para formar el arbol vacio 
                    var areaSalud = tablaGeneralEmpleado.Select(x => x.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud).Distinct().ToList();
                    foreach (var area in areaSalud)
                    {
                        var selArea = tablaGeneralEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area).FirstOrDefault();
                        selArea.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.DescCatAreaSalud = selArea.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.DescCatAreaSalud.Replace("\n", "");
                        selArea.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.DescCatAreaSalud = selArea.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.DescCatAreaSalud.Replace("\t", "");
                        //Catalogo de area de salud forech que verifica si esta check el arbol     
                        strDatos = strDatos + "{";

                        var areaSaludPrivilegios = tablaPrivilegiosEmpleado.Select(x => x.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud).Distinct().ToList();

                        foreach (var areaprivilegios in areaSaludPrivilegios)
                        {
                            var selAreaPrivilegios = tablaPrivilegiosEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == areaprivilegios).FirstOrDefault();
                            if (selAreaPrivilegios.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == selArea.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud)
                            {
                                strDatos = strDatos + "state:{ checked: true},";
                            }
                        }
                        strDatos = strDatos + " text:'" + selArea.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.DescCatAreaSalud + "',";

                        #region Division

                        var catDivision = tablaGeneralEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area)
                             .Select(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision).Distinct().ToList();

                        foreach (var division in catDivision)
                        {
                            var selDivision = tablaGeneralEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                 && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division).FirstOrDefault();
                            selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.DescCatDivision = selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.DescCatDivision.Replace("\n", "");
                            selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.DescCatDivision = selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.DescCatDivision.Replace("\t", "");

                            if (catDivision.First() == division)
                            {
                                strDatos = strDatos + " nodes: [";
                            }
                            //  Catalogo de Division forech que verifica si esta check el arbol
                            strDatos = strDatos + "{";

                            var catDivisionPrivilegios = tablaPrivilegiosEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area)
                             .Select(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision).Distinct().ToList();

                            foreach (var divisionPrivilegios in catDivisionPrivilegios)
                            {
                                if (divisionPrivilegios == division)
                                {
                                    strDatos = strDatos + "state:{ checked: true},";
                                }
                            }
                            strDatos = strDatos + "tags: ['" + selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision + "']," + " text:" + "'" + selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.DescCatDivision + "',";
                            #region Territorio

                            var catTerritorio = tablaGeneralEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision)
                               .Select(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio).Distinct().ToList();

                            foreach (var territorio in catTerritorio)
                            {
                                var selTerritorio = tablaGeneralEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                     && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division
                                     && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == territorio).FirstOrDefault();

                                selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.DescCatTerritorio = selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.DescCatTerritorio.Replace("\n", "");
                                selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.DescCatTerritorio = selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.DescCatTerritorio.Replace("\t", "");

                                if (catTerritorio.First() == territorio)
                                {
                                    strDatos = strDatos + " nodes: [";
                                }
                                // Catalogo de Territorio forech que verifica si esta check el arbol
                                strDatos = strDatos + "{";

                                var catTerritorioPrivilegios = tablaPrivilegiosEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                               && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision)
                              .Select(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio).Distinct().ToList();

                                foreach (var territorioPrivilegios in catTerritorioPrivilegios)
                                {
                                    if (territorioPrivilegios == territorio)
                                    {
                                        strDatos = strDatos + "state:{ checked: true},";
                                    }
                                }
                                strDatos = strDatos + "tags: ['" + selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio + "']," + " text:" + "'" + selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.DescCatTerritorio + "',";

                                #region Estatal

                                var catEstatal = tablaGeneralEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                     && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision
                                     && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio)
                                    .Select(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio).Distinct().ToList();

                                foreach (var estatal in catEstatal)
                                {
                                    var selEstatal = tablaGeneralEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                        && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == territorio
                                        && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal).FirstOrDefault();

                                    selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.DescCatEstatalBinomio = selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.DescCatEstatalBinomio.Replace("\n", "");
                                    selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.DescCatEstatalBinomio = selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.DescCatEstatalBinomio.Replace("\t", "");

                                    if (catEstatal.First() == estatal)
                                    {
                                        strDatos = strDatos + " nodes: [";
                                    }
                                    // Catalogo de Estatal forech que verifica si esta check el arbol
                                    strDatos = strDatos + "{";
                                    var catEstatalPrivilegios = tablaPrivilegiosEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                 && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision
                                 && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio)
                                .Select(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio).Distinct().ToList();

                                    foreach (var estatalPrivilegios in catEstatalPrivilegios)
                                    {
                                        if (estatalPrivilegios == estatal)
                                        {
                                            strDatos = strDatos + "state:{ checked: true},";
                                        }
                                    }
                                    strDatos = strDatos + "tags: ['" + selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio + "']," + " text:" + "'" + selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.DescCatEstatalBinomio + "',";


                                    #region Region

                                    var catRegion = tablaGeneralEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                           && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision
                                           && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio
                                           && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal).Select(y => y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta).Distinct().ToList();

                                    foreach (var region in catRegion)
                                    {
                                        var selRegion = tablaGeneralEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                             && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == territorio
                                             && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal && y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta == region).FirstOrDefault();

                                        selRegion.LugarTrabajo.RegionPlanta.DescCatRegionPlanta = selRegion.LugarTrabajo.RegionPlanta.DescCatRegionPlanta.Replace("\n", "");
                                        selRegion.LugarTrabajo.RegionPlanta.DescCatRegionPlanta = selRegion.LugarTrabajo.RegionPlanta.DescCatRegionPlanta.Replace("\t", "");

                                        if (catRegion.First() == region)
                                        {
                                            strDatos = strDatos + " nodes: [";
                                        }
                                        // Catalogo de Region forech que verifica si esta check el arbol
                                        strDatos = strDatos + "{";
                                        var catRegionPrivilegios = tablaPrivilegiosEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                         && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision
                                         && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio
                                         && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal).Select(y => y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta).Distinct().ToList();

                                        foreach (var regionPrivilegios in catRegionPrivilegios)
                                        {
                                            if (regionPrivilegios == region)
                                            {
                                                strDatos = strDatos + "state:{ checked: true},";
                                            }
                                        }
                                        strDatos = strDatos + "tags: ['" + selRegion.LugarTrabajo.RegionPlanta.IdCatRegionPlanta + "']," + " text:" + "'" + selRegion.LugarTrabajo.RegionPlanta.DescCatRegionPlanta + "',";


                                        #region Luegar de trabajo

                                        var catLugarTrabajo = tablaGeneralEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                               && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision
                                               && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio
                                               && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal && y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta == region)
                                            .Select(y => y.LugarTrabajo.IdCatLugarTrabajo).Distinct().ToList();

                                        foreach (var lugarTrabajo in catLugarTrabajo)
                                        {
                                            var selLugarTrabajo = tablaGeneralEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                                 && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division
                                                 && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == territorio
                                                 && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal
                                                 && y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta == region
                                                 && y.LugarTrabajo.IdCatLugarTrabajo == lugarTrabajo).FirstOrDefault();

                                            selLugarTrabajo.LugarTrabajo.DescCatLugarTrabajo = selLugarTrabajo.LugarTrabajo.DescCatLugarTrabajo.Replace("\n", "");
                                            selLugarTrabajo.LugarTrabajo.DescCatLugarTrabajo = selLugarTrabajo.LugarTrabajo.DescCatLugarTrabajo.Replace("\t", "");

                                            if (catLugarTrabajo.First() == lugarTrabajo)
                                            {
                                                strDatos = strDatos + " nodes: [";
                                            }
                                            // Catalogo de Lugar Trabajo forech que verifica si esta check el arbol
                                            strDatos = strDatos + "{";
                                            var catLugarTrabajoPrivilegios = tablaPrivilegiosEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                          && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision
                                          && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio
                                          && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal && y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta == region)
                                            .Select(y => y.LugarTrabajo.IdCatLugarTrabajo).Distinct().ToList();

                                            foreach (var lugarTrabajoPrivilegios in catLugarTrabajoPrivilegios)
                                            {
                                                if (lugarTrabajoPrivilegios == lugarTrabajo)
                                                {
                                                    strDatos = strDatos + "state:{ checked: true},";
                                                }
                                            }
                                            strDatos = strDatos + "tags: ['" + selLugarTrabajo.LugarTrabajo.IdCatLugarTrabajo + "']," + " text:" + "'" + selLugarTrabajo.LugarTrabajo.DescCatLugarTrabajo + "',";

                                            #region Unidad

                                            var catUnidadNegocio = tablaGeneralEmpleado.Select(x => x)
                                                 .Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                                   && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision
                                                   && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio
                                                   && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal
                                                   && y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta == region
                                                   && y.LugarTrabajo.IdCatLugarTrabajo == lugarTrabajo)
                                                   .Select(y => y.IdCatUnidadNegocio).Distinct().ToList();

                                            foreach (var unidadNegocio in catUnidadNegocio)
                                            {
                                                var selUnidadNegocio = tablaGeneralEmpleado.Select(x => x).
                                                    Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                                     && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division
                                                     && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == territorio
                                                     && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal
                                                     && y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta == region
                                                     && y.LugarTrabajo.IdCatLugarTrabajo == lugarTrabajo
                                                     && y.IdCatUnidadNegocio == unidadNegocio).FirstOrDefault();

                                                selUnidadNegocio.DescCatUnidadNegocio = selUnidadNegocio.DescCatUnidadNegocio.Replace("\n", "");
                                                selUnidadNegocio.DescCatUnidadNegocio = selUnidadNegocio.DescCatUnidadNegocio.Replace("\t", "");

                                                if (catUnidadNegocio.First() == unidadNegocio)
                                                {
                                                    strDatos = strDatos + " nodes: [";
                                                }
                                                // Catalogo de Unidad de Negocio forech que verifica si esta check el arbol
                                                strDatos = strDatos + "{";
                                                var catUnidadNegocioPrivilegios = tablaPrivilegiosEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                                   && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision
                                                   && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio
                                                   && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal
                                                   && y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta == region
                                                   && y.LugarTrabajo.IdCatLugarTrabajo == lugarTrabajo).Select(y => y.IdCatUnidadNegocio).Distinct().ToList();

                                                foreach (var unidadNegocioPrivilegios in catUnidadNegocioPrivilegios)
                                                {
                                                    if (unidadNegocioPrivilegios == unidadNegocio)
                                                    {
                                                        strDatos = strDatos + "state:{ checked: true},";
                                                    }
                                                }
                                                strDatos = strDatos + "tags: ['" + selUnidadNegocio.IdCatUnidadNegocio + "']," + " text:" + "'" + selUnidadNegocio.DescCatUnidadNegocio + "'";

                                                if (catUnidadNegocio.Last() == unidadNegocio)
                                                {
                                                    strDatos = strDatos + "}]";
                                                }
                                                else
                                                {
                                                    strDatos = strDatos + "},";
                                                }

                                            }// Cierra Foreach unidadNegocio

                                            #endregion

                                            if (catLugarTrabajo.Last() == lugarTrabajo)
                                            {
                                                strDatos = strDatos + "}]";
                                            }
                                            else
                                            {
                                                strDatos = strDatos + "},";
                                            }

                                        }// Cierre de foreach de Lugar de trabajo 



                                        #endregion

                                        if (catRegion.Last() == region)
                                        {
                                            strDatos = strDatos + "}]";
                                        }
                                        else
                                        {
                                            strDatos = strDatos + "},";
                                        }
                                        // }//Cierre de privilegios Region
                                    }// Cierre de foreach de Region


                                    #endregion

                                    if (catEstatal.Last() == estatal)
                                    {
                                        strDatos = strDatos + "}]";
                                    }
                                    else
                                    {
                                        strDatos = strDatos + "},";
                                    }

                                }// Cierre de foreach de Estatal

                                #endregion

                                if (catTerritorio.Last() == territorio)
                                {
                                    strDatos = strDatos + "}]";
                                }
                                else
                                {
                                    strDatos = strDatos + "},";
                                }

                            }// Cierre de forech de territorio                
                            #endregion
                            if (catDivision.Last() == division)
                            {
                                strDatos = strDatos + "}]";
                            }
                            else
                            {
                                strDatos = strDatos + "},";
                            }

                        }// Cierre de forech de division 

                        #endregion


                        if (areaSalud.Last() == area)
                        {
                            // strDatos = strDatos + "}]";
                        }
                        else
                        {
                            strDatos = strDatos + "},";
                        }

                    }//Cierre de forech de Area de salud 
                    strDatos = strDatos + "}]";
                }

                return strDatos;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        /// <summary>
        /// Recupera las opciones de los tipos de usuario.
        /// </summary>
        /// <returns>Conjunto de opciones de tipo de usuario.</returns>
        [WebMethod(EnableSession = true)]
        public List<EntCatNom035> obtenerTiposDeUsuario()
        {
            List<EntCatNom035> tiposUsuarios = new List<EntCatNom035>();
            List<EntCatNom035> catTiposUsuarios = new BusNom035().obtenerCatalogo(18);
            List<EntPermisosRol> permisos = obtenerPermisosPorRol();

            if (permisos != null && permisos.Count > 0)
            {
                foreach(EntPermisosRol permiso in permisos)
                {
                    EntCatNom035 tipoUsuario = catTiposUsuarios.Find(item => Convert.ToInt16(item.clave) == permiso.tipoUsuarioPermitido);

                    if (tipoUsuario != null)
                    {
                        tiposUsuarios.Add(tipoUsuario);
                    }
                }
            }

            return tiposUsuarios;
        }

        /// <summary>
        /// Recupera de sesion el tipo de usuario:
        /// Master
        /// Staff
        /// Colaborador
        /// </summary>
        /// <returns>El tipo de acceso.</returns>
        [WebMethod(EnableSession = true)]
        public string obtenerTipoAccesoSesion()
        {
            return (string) Session["tipoAccesoSesion"];
        }

        /// <summary>
        /// Recupera los permisos por rol.
        /// </summary>
        /// <returns>Conjunto de objetos.</returns>
        private List<EntPermisosRol> obtenerPermisosPorRol()
        {
            List<EntPermisosRol> permisos = new List<EntPermisosRol>();
            EntAccesoUsuarios datosAcceso = (EntAccesoUsuarios) Session["UsuarioEmpleado"];
            List<EntCatNom035> permisosPorRol = new BusNom035().obtenerCatalogo(20);

            if (datosAcceso != null && datosAcceso.Rol != null)
            {
                EntCatNom035 jsonPermisos = permisosPorRol.Find(item => Convert.ToInt16(item.clave) == datosAcceso.Rol.IdRol);

                if (jsonPermisos != null && !string.IsNullOrEmpty(jsonPermisos.valor))
                {
                    permisos = JsonTo.entidad<List<EntPermisosRol>>(jsonPermisos.valor);
                }
            }

            return permisos;
        }

        /// <summary>
        /// Inserta los nuevos centros de trabajo para un patron.
        /// </summary>
        /// <param name="listaCentrosDeTrabajo"></param>
        /// <param name="idEmpleado"></param>
        /// <param name="idCentroOriginal"></param>
        private void asignarCentrosDeTrabajo(List<EntCentroDeTrabajo> listaCentrosDeTrabajo, int idEmpleado, int idCentroOriginal) {
            if (listaCentrosDeTrabajo != null && listaCentrosDeTrabajo.Count > 0 && idEmpleado > 0)
            {               
                BusAccesoUsuarios acceso = new BusAccesoUsuarios();
                foreach (EntCentroDeTrabajo centro in listaCentrosDeTrabajo) {
                    if (centro.idCentroDeTrabajo != idCentroOriginal) {
                        int id = acceso.insertaCentrosDeTrabajoPatron(idEmpleado, centro.idCentroDeTrabajo);
                        if (id == 0)
                        {
                            log.Error("No se pudo asignar el centro de trabajo con id: " + centro.idCentroDeTrabajo
                                + " ,para el trabajador:" + idEmpleado);
                        }
                    }              
                    
                }
            }
        }

        /// <summary>
        /// Obtiene todos los centros de trabajo activos y con empleados de una empresa.
        /// </summary>
        /// <param name="idEmpresa"></param>
        /// <param name="idCentroDeTrabajoOriginal"></param>
        /// <returns></returns>
        [WebMethod(EnableSession = true)]
        public dynamic obtenerCentrosDeTrabajoPorEmpresa(int idEmpresa, int idEmpleado) {
            return obtenerNodosArbol(idEmpresa, idEmpleado);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="operacion">Parametro que indica que tipo de operacion es:
        /// 1= Significa que viene por primera vez </param>
        /// 
        /// <returns></returns>
        [WebMethod(EnableSession = true)]
        public List<EntCentroDeTrabajo> obtenerCentrosDeTrabajoAsignados(int operacion) {
            List<EntCentroDeTrabajo> obtenerCentrosDeTrabajoAsignados = new List<EntCentroDeTrabajo>();

            EntAccesoUsuarios accesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
            if (accesoUsuario != null && accesoUsuario.Rol.IdRol == 2)
            {
                int idEmpleado = accesoUsuario.Empleado.IdEmpleado;
                if (idEmpleado > 0)
                {
                    if (Session[UtQueries.SESSION_CENTRO_DE_TRABAJO] == null || operacion == 2)
                    {
                        obtenerCentrosDeTrabajoAsignados = new BusAccesoUsuarios().obtenerCentrosDeTrabajoAsignados(idEmpleado);
                    }
                }
            }   
            return obtenerCentrosDeTrabajoAsignados;
        }

        /// <summary>
        /// Permite generar la jerarquia del arbol apartir de la raiz.
        /// </summary>
        /// <returns></returns>
        private dynamic obtenerNodosArbol(int idEmpresa, int idEmpleado)
        {
            bool esInstanciaSindicato = new MasterService().esInstanciaSindicato();
            string tipoAcceso = obtenerTipoAccesoSesion();
            var nodes = new List<dynamic>();

            if (tipoAcceso.Equals("Master", StringComparison.OrdinalIgnoreCase) && esInstanciaSindicato)
            {
                nodes = obtenerNodoSuperior(1, idEmpleado);
            } 
            else
            {
                EntEmpresas superior = new ServiceSubEmpresa().ObtenerSubEmpresaPorId(idEmpresa);
                dynamic node = new
                {
                    text = superior.DescEmpresa,
                    nodes = new List<dynamic>()
                };

                node.nodes.Add(obtenerNodoInferior(superior.IdEmpresa, idEmpleado));

                nodes.Add(node);
            }

            return nodes;
        }

        /// <summary>
        /// Permite recuperar informacion del nodo superior y generar la jerarquia.
        /// </summary>
        /// <param name="idEmpresa"></param>
        /// <returns></returns>
        private List<dynamic> obtenerNodoSuperior(int idEmpresa, int idEmpleado)
        {
            dynamic nodes = new List<dynamic>();

            List<EntEmpresas> superiores = new BusAccesoUsuarios().obtenerEmpresas(idEmpresa);

            foreach (EntEmpresas superior in superiores)
            {
                dynamic node = new
                {
                    text = superior.DescEmpresa,
                    nodes = new List<dynamic>()
                };

                dynamic nodoInferior = obtenerNodoInferior(superior.IdEmpresa, idEmpleado);

                if (nodoInferior != null)
                {
                    node.nodes.Add(nodoInferior);
                }

                List<EntEmpresas> inferiores = new BusAccesoUsuarios().obtenerEmpresas(superior.IdEmpresa);

                if (inferiores.Count > 0)
                {
                    node.nodes.AddRange(obtenerNodoSuperior(superior.IdEmpresa, idEmpleado));
                }

                nodes.Add(node);
            }

            return nodes;
        }

        /// <summary>
        /// /// Permite recuperar informacion del nodo inferior y generar la jerarquia.
        /// </summary>
        /// <param name="idEmpresa"></param>
        /// <returns></returns>
        private dynamic obtenerNodoInferior(int idEmpresa, int idEmpleado)
        {
            List<EntCentroDeTrabajo> cts = new BusAccesoUsuarios().obtenerCentrosPorEmpresa(idEmpresa);
            List<EntCentroDeTrabajo> ctAsignados = new BusAccesoUsuarios().obtenerCentrosDeTrabajoAsignados(idEmpleado);
            int idCentroDeTrabajoOrigen = new BusAccesoUsuarios().obtenerCentroDeTrabajoOrigen(idEmpleado);

            dynamic node = null;

            if (cts != null && cts.Count > 0)
            {
                node = new
                {
                    text = "Centros de trabajo",
                    nodes = new List<dynamic>()
                };
                
                foreach (EntCentroDeTrabajo ct in cts)
                {
                    bool esCtOrigen = ct.idCentroDeTrabajo == idCentroDeTrabajoOrigen;
                    bool esCtAsignado = ctAsignados.Exists(item => item.idCentroDeTrabajo == ct.idCentroDeTrabajo);

                    var nodoCT = new
                    {
                        text = ct.nombre,
                        state = new Dictionary<string, object>()
                    {
                        { "checked", (esCtOrigen || esCtAsignado) },
                        { "disabled", (esCtOrigen && esCtAsignado) }
                    },
                        tags = new object[] { ct.idCentroDeTrabajo }
                    };

                    node.nodes.Add(nodoCT);
                }
            }

            return node;
        }
    }

}