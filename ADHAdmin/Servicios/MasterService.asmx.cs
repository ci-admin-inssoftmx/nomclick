using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using com.inssoftmx.Utils;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace ADHAdmin
{
    /// <summary>
    /// Summary description for MasterService
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    [System.Web.Script.Services.ScriptService]
    public class MasterService : System.Web.Services.WebService
    {
        public EntAccesoUsuarios AccesoUsuario = new EntAccesoUsuarios();


        [WebMethod(EnableSession = true)]
        public string avisoEmpresa()
        {
            EntAccesoUsuarios AccesoUsuario = null;
            int IdEmpresa = 0;
            if (Session["UsuarioEmpleado"] != null)
            {
                AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                IdEmpresa = AccesoUsuario.Empleado.Empresa.IdEmpresa;

            }

            return new BusEmpresas().ObtenerAvisoPrivacidad(IdEmpresa); ;
        }

        [WebMethod(EnableSession = true)]
        public string validaSesionActiva()
        {
            if (Session["UsuarioEmpleado"] == null)
            {
                return null;
            }
            else
            {
                return "";
            }

        }

        [WebMethod(EnableSession = true)]
        public EntEmpleado validaSesionActivaColaborador()
        {
            if (Session["ListaColaborador"] == null)
            {
                return null;
            }
            else
            {
                EntEmpleado entEmpleadoConsultaNutricional = (EntEmpleado)Session["ListaColaborador"];
                return entEmpleadoConsultaNutricional;
            }

        }

        [WebMethod(EnableSession = true)]
        public int obtenerColaboradorRedireccion(int idEmpleado)
        {
            EntEmpleado empleado = new BusEmpleado().BusquedaEmpleado(idEmpleado);
            Session["ListaColaborador"] = empleado;
            return 1;
        }

        [WebMethod(EnableSession = true)]
        public EntEmpleado validaSesionUsuarioLogeado()
        {
            if (Session["UsuarioEmpleado"] == null)
            {
                return null;
            }
            else
            {
                EntAccesoUsuarios EntUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                return new BusEmpleado().ObtenerEmpleado(EntUsuario.Empleado.IdEmpleado);
            }

        }

        [WebMethod(EnableSession = true)]
        public EntEmpleado limpiarSesionActivaColaborador()
        {
            EntEmpleado usuario = new EntEmpleado();
            Session.Remove("ListaColaborador");
            usuario.IdEmpleado = 0;
            Session["ListaColaborador"] = null;
            return usuario;
        }

        [WebMethod(EnableSession = true)]
        public EntEmpleado validaSesionActivaMedico()
        {
            if (Session["UsuarioEmpleado"] == null)
            {
                return null;
            }
            else
            {
                EntAccesoUsuarios EntMedico = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                return new BusEmpleado().ObtenerEmpleado(EntMedico.Empleado.IdEmpleado);
            }

        }
        [WebMethod(EnableSession = true)]
        public string ValidaSession()
        {

            if (Session["ListaColaborador"] == null)
            {
                return null;
            }
            else
            {
                EntEmpleado entEmpleadoConsultaNutricional = (EntEmpleado)Session["ListaColaborador"];
                return entEmpleadoConsultaNutricional.Edad.ToString();
            }
        }

        [WebMethod(EnableSession = true)]
        public EntEmpleado LlenaEntidadEvolucionMedica()
        {
            EntEmpleado entEmpleado = null;

            if (Session["ListaColaborador"] == null)
            {
                return null;
            }
            else
            {
                entEmpleado = (EntEmpleado)Session["ListaColaborador"];

                List<EntEvolucionMedica> listNotas = new BusEvolucionMedica().ObtenerListaConsultasMedicas(entEmpleado.IdEmpleado);
                EntEmpleado Empleado = new BusEmpleado().ObtenerEmpleado(entEmpleado.IdEmpleado);

                return Empleado;

            }

        }

        /*
         * Metodo que regresa el id de la empresa padre a la que pertenece un un usuario
         */
        public int idEmpresaUsuario()
        {
            int IdEmpresa = 0;
            if (Session["UsuarioEmpleado"] != null)
            {
                AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                if (esInstanciaSindicato())
                {
                   IdEmpresa = AccesoUsuario.Empleado.Empresa.IdEmpresaPadre > 1 ?
                   AccesoUsuario.Empleado.Empresa.IdEmpresaPadre :
                   AccesoUsuario.Empleado.Empresa.IdEmpresa;

                }
                else {
                    IdEmpresa = AccesoUsuario.Empleado.Empresa.IdEmpresa;
                }
            }

            return IdEmpresa;
        }

        public int idSubEmpresaUsuario()
        {
            int idEmpresaEnSesion = 0;
            EntAccesoUsuarios sesionUsuario = obtenerSessionUsuario();
            EntCentroDeTrabajo centroEnSesion = obtenerSesionCentroDeTrabajo(sesionUsuario.Empleado.IdEmpleado);
            if (centroEnSesion != null)
            {
                EntEmpresas entEmpresa = new BusEmpresas().obtenerIdEmpresaCentroTrabajo(centroEnSesion.idCentroDeTrabajo);

                idEmpresaEnSesion = entEmpresa != null && entEmpresa.IdEmpresaPadre > 1
                  ? entEmpresa.IdEmpresa : 0;
            }
            else {
                idEmpresaEnSesion = idEmpresaUsuario();

            }
                    

           return idEmpresaEnSesion;
        }

        public EntAccesoUsuarios obtenerSessionUsuario()
        {       
            if (Session["UsuarioEmpleado"] != null)
            {
               AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];  
            }
            return AccesoUsuario;
        }

        /*
         * Metodo que carga la empresa padre del usuario logueado
         */
        [WebMethod(EnableSession = true)]
        public List<EntEmpresas> cargaEmpresaPadre()
        {
            return new BusEmpresas().ObtenerEmpresasPadre(idEmpresaUsuario());
        }

        [WebMethod(EnableSession = true)]
        public List<EntEmpresas> cargaEmpresaPadreSindicato(string modulo)
        {
            List<EntEmpresas> listaEmpresas = new List<EntEmpresas>();
            EntAccesoUsuarios sesionUsuario =  obtenerSessionUsuario();

            if (sesionUsuario.Rol.IdRol == 2 || sesionUsuario.Rol.IdRol == 3)
            {
                

                 EntCentroDeTrabajo centroEnSesion = obtenerSesionCentroDeTrabajo(sesionUsuario.Empleado.IdEmpleado);
                if (centroEnSesion != null) {
                    EntEmpresas entEmpresa = new BusEmpresas().obtenerIdEmpresaCentroTrabajo(centroEnSesion.idCentroDeTrabajo);
                    int idEmpresa = 0;
                    if (!string.IsNullOrEmpty(modulo) && "Envio".Equals(modulo)
                        || !string.IsNullOrEmpty(modulo) && "Seguimiento".Equals(modulo))
                    {
                        idEmpresa = entEmpresa != null && entEmpresa.IdEmpresaPadre > 1
                         ? entEmpresa.IdEmpresaPadre
                         : entEmpresa != null && entEmpresa.IdEmpresa > 0
                         ? entEmpresa.IdEmpresa : 0;

                        int idEmpresaEmpleado = sesionUsuario.Empleado.IdEmpresa;
                        sesionUsuario.Empleado.IdEmpresa = idEmpresa > 0 ? idEmpresa : idEmpresaEmpleado;

                        listaEmpresas = new BusEmpresas().ObtenerEmpresasPadreAsignadas(sesionUsuario);

                    }
                    else {
                        entEmpresa = new BusEmpresas().obtenerIdEmpresaCentroTrabajo(centroEnSesion.idCentroDeTrabajo);
                        listaEmpresas = new BusEmpresas().ObtenerEmpresaAsignada(entEmpresa.IdEmpresa);
                    }   
                }     
            }
            else {
                listaEmpresas = new BusEmpresas().ObtenerEmpresasPadreSindicato(1, idEmpresaUsuario());
            }
            return listaEmpresas;
        }


        /*
        * Metodo que que trae de sesion el idEmpresa
        */
        [WebMethod(EnableSession = true)]
        public List<EntEmpresas> cargaSubEmpresas(int idEmpresaPadre)
        {
          return new BusEmpresas().ObtenerEmpresasHijo(idEmpresaPadre);
        }

        /*
        * Metodo que que trae los estados civiles
        */
        [WebMethod(EnableSession = true)]
        public List<EntCatEstadoCivil> estadoCivil()
        {
            return new BusCatEstadoCivil().ObtenerEntCatEstadoCivil();
        }

        /*
        * Metodo que que trae las nacionalidades
        */
        [WebMethod(EnableSession = true)]
        public List<EntCatNacionalidades> nacionalidades()
        {
            return new BusCatNacionalidad().ObtenerCatNacionalidades();
        }

        /*
        * Metodo que que trae las escolaridades
        */
        [WebMethod(EnableSession = true)]
        public List<EntCatEscolaridades> escolaridades()
        {
            return new BusCatEscolaridades().ObtenerCatEscolaridades();
        }

        /*
         * Metodo que que trae las religiones
         */
        [WebMethod(EnableSession = true)]
        public List<EntCatReligiones> religion()
        {
            return new BusCatReligion().ObtenerCatReligion();
        }

        /*
        * Metodo que que trae el nivel organizacional
        */
        [WebMethod(EnableSession = true)]
        public List<EntNivelesEmpresa> nivelOrganizacional()
        {
            return new BusPiramideOrganizacional().ObtenerNivelesEmpresaPorEmpresa(idEmpresaUsuario());
        }

        /*
        * Metodo que que trae los puestos dependiendo el nivel organizacional
        */
        [WebMethod(EnableSession = true)]
        public List<EntCatNivelesEmpresa> obtienePuestos(int idNivel)
        {
            return new BusPiramideOrganizacional().ObtenerCatalogoNivelesPorNivel(idNivel);
        }

        /*
        * Metodo que que trae los lugares de trabajo
        */
        [WebMethod(EnableSession = true)]
        public List<EntCatLugaresTrabajo> lugaresDeTrabajo(int idRegion)
        {
            int idEmpresa = 0;
            EntAccesoUsuarios EntMedico = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
            idEmpresa = EntMedico.Empleado.Empresa.IdEmpresa;
            return new BusCatLugarTrabajo().ObtenerCatLugaresTrabajo(idRegion,idEmpresa);
        }

        /*
         * Metodo que llena el combo de colonias de alta y modificacion de empresa
         * @paramas cp 
         * @return  List<EntCodigosPostales>
         */
        [WebMethod(EnableSession = true)]
        public List<EntCodigosPostales> llenaColonias(string cp)
        {
            List<EntCodigosPostales> LstCodigosPostales = new BusCodigosPostales().ObtenerColonias(cp);

            return LstCodigosPostales;
        }

        /*
         * Metodo que contiene delegacion, ciudad, estado  pais dependiendo el 
         * @paramas cp 
         * @paramas colonia
         * return EntCodigosPostales
         */
        [WebMethod(EnableSession = true)]
        public EntCodigosPostales obtenerDireccion(string cp, string idColonia)
        {
            return new BusCodigosPostales().ObtenerDireccion(cp, idColonia);
        }


        /*
         * Metodo que que trae los areas de salud
         */
        [WebMethod(EnableSession = true)]
        public List<EntCatAreaDeSalud> lstAreadeSalud()
        {
            int idEmpresa = 0;
            EntAccesoUsuarios EntMedico = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
            idEmpresa = EntMedico.Empleado.Empresa.IdEmpresa;
            return new BusCatAreaDeSalud().ObtenerEntCatAreadeSalud(idEmpresa);
        }
        /*
         * Metodo que que trae los lista de divisiones
         */
        [WebMethod(EnableSession = true)]
        public List<EntCatDivision> lstDivision(int idAreaSalud)
        {
            int idEmpresa = 0;
            EntAccesoUsuarios EntMedico = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
            idEmpresa = EntMedico.Empleado.Empresa.IdEmpresa;
            return new BusCatDivision().ObtenerEntCatDivision(idAreaSalud,idEmpresa);
        }
        /*
         * Metodo que que trae los estatales
         */
        [WebMethod(EnableSession = true)]
        public List<EntCatEstatalBinomio> lstEstatalBinomio(int idTerritorio)
        {
            int idEmpresa = 0;
            EntAccesoUsuarios EntMedico = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
            idEmpresa = EntMedico.Empleado.Empresa.IdEmpresa;
            return new BusCatEstatalBinomio().ObtenerEntCatEstatalBinomio(idTerritorio,idEmpresa);
        }
        /*
         * Metodo que que trae las regiones o plantas
         */
        [WebMethod(EnableSession = true)]
        public List<EntCatRegionPlanta> lstRegionPlanta(int idEstatal)
        {
            int idEmpresa = 0;
            EntAccesoUsuarios EntMedico = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
            idEmpresa = EntMedico.Empleado.Empresa.IdEmpresa;
            return new BusCatRegionPlanta().ObtenerEntCatRegionPlanta(idEstatal,idEmpresa);
        }
        /*
         * Metodo que que trae los territorios
         */
        [WebMethod(EnableSession = true)]
        public List<EntCatTerritorio> lstTerritorio(int idDivision)
        {
            int idEmpresa = 0;
            EntAccesoUsuarios EntMedico = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
            idEmpresa = EntMedico.Empleado.Empresa.IdEmpresa;
            return new BusCatTerritorio().ObtenerEntCatTerritorio(idDivision,idEmpresa);
        }
        /*
         * Metodo que que trae las unidades de negocio
         */
        [WebMethod(EnableSession = true)]
        public List<EntCatUnidadNegocio> lstUnidadNegocio(int idLugar)
        {
            int idEmpresa = 0;
            EntAccesoUsuarios EntMedico = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
            idEmpresa = EntMedico.Empleado.Empresa.IdEmpresa;
            return new BusCatUnidadNegocio().ObtenerEntCatUnidadNegocio(idLugar,idEmpresa);
        }

        /*
         * Metodo que que trae las niveles de puesto 
         */
        [WebMethod(EnableSession = true)]
        public List<EntCatNivelPuesto> lstNivelPuesto()
        {
            //int idNivel
            return new BusCatNivelPusto().ObtenerEntCatNivelPuesto();
        }

        /// <summary>
        /// Recupera de sesion el idEmpresa del usuario.
        /// </summary>
        /// <returns></returns>
        [WebMethod(EnableSession = true)]
        public int obtenerIdEmpresaSesion()
        {
            int idEmpresa = 0;
            if (esInstanciaSindicato())
            {
                idEmpresa = idSubEmpresaUsuario();
            }
            else {
                idEmpresa = idEmpresaUsuario();
            }
            return idEmpresa;
        }

        /// <summary>
        /// Recupera de sesion los centros de trabajo del usuario.
        /// </summary>
        /// <returns></returns>
        private List<EntCentroDeTrabajo> obtenerCentrosDeTrabajoUsuario()
        {
            List<EntCentroDeTrabajo> centros = new List<EntCentroDeTrabajo>();

            if (Session["UsuarioEmpleado"] != null)
            {
                AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                centros = asignarFiltroCentroDeTrabajoEnSesion(AccesoUsuario);
            }

            return centros;
        }

        private List<EntCentroDeTrabajo> asignarFiltroCentroDeTrabajoEnSesion(EntAccesoUsuarios accesoUsuario) {
            List<EntCentroDeTrabajo> centrosDeTrabajoPorEmpresa = null;
            List<EntCentroDeTrabajo> listaCentrosDeTrabajoARevisar = null;
            List<EntCentroDeTrabajo> listaCentrosDeTrabajo = new ServiceUsuarios().obtenerCentrosDeTrabajoAsignados(2);

            EntCentroDeTrabajo entCentroDeTrabajo = obtenerSesionCentroDeTrabajo(accesoUsuario.Empleado.IdEmpleado);

            if (listaCentrosDeTrabajo.Count > 0) {
                listaCentrosDeTrabajoARevisar = listaCentrosDeTrabajo;
            }else {
                listaCentrosDeTrabajoARevisar = accesoUsuario.Empleado.EntCentroDeTrabajoList;
            }

            foreach (EntCentroDeTrabajo centro in listaCentrosDeTrabajoARevisar) {
                if (centro.idCentroDeTrabajo == entCentroDeTrabajo.idCentroDeTrabajo) {
                    centro.enSesion = true;
                    break;
                }
            }


            if (esInstanciaSindicato() && accesoUsuario.Rol.IdRol == 2 && entCentroDeTrabajo.idCentroDeTrabajo > 0)
            {
                centrosDeTrabajoPorEmpresa = new List<EntCentroDeTrabajo>();
                EntEmpresas entEmpresa = new BusEmpresas().obtenerIdEmpresaCentroTrabajo(entCentroDeTrabajo.idCentroDeTrabajo);

                if (entEmpresa != null && entEmpresa.IdEmpresa > 0)
                {
                    foreach (EntCentroDeTrabajo centro in listaCentrosDeTrabajoARevisar)
                    {

                        if (centro.idEmpresa == entEmpresa.IdEmpresa)
                        {
                            centrosDeTrabajoPorEmpresa.Add(centro);
                        }

                    }

                }
            }
            else {
                centrosDeTrabajoPorEmpresa = listaCentrosDeTrabajoARevisar;
            }

            return centrosDeTrabajoPorEmpresa;
        }

        /// <summary>
        /// Recupera de sesion los centros de trabajo del usuario.
        /// </summary>
        /// <returns></returns>
        [WebMethod(EnableSession = true)]
        public List<EntCentroDeTrabajo> obtenerCentrosDeTrabajoSesion()
        {
            return obtenerCentrosDeTrabajoUsuario();
        }

        [WebMethod(EnableSession = true)]
        public string obtieneImagenEMpresaPadre()
        {
            EntAccesoUsuarios AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
            return new BusEmpresas().ObtenerImagenEmpresaPadre(AccesoUsuario.Empleado.Empresa.IdEmpresa);
        }



        public EntCentroDeTrabajo obtenerSesionCentroDeTrabajo(int idEmpleado)
        {
            EntCentroDeTrabajo entCentroDeTrabajo = null;

            if (Session[UtQueries.SESSION_CENTRO_DE_TRABAJO] != null)
            {
                entCentroDeTrabajo = (EntCentroDeTrabajo)Session[UtQueries.SESSION_CENTRO_DE_TRABAJO];
            }
            else {
                entCentroDeTrabajo = obtenerCentroDeTrabajoOrigen(idEmpleado);
            }

            return entCentroDeTrabajo;
        }

        public EntCentroDeTrabajo obtenerCentroDeTrabajoOrigen(int idEmpleado)
        {
            return new BusNom035().obtenerCentroDeTrabajoOrigen(idEmpleado);
        }

        [WebMethod(EnableSession = true)]
        public void registraSessionCentroDeTrabajo(EntCentroDeTrabajo centrodeTrabajoEnSesion)
        {
            Session[UtQueries.SESSION_CENTRO_DE_TRABAJO] = centrodeTrabajoEnSesion;
        }

        [WebMethod(EnableSession = true)]
        public bool esInstanciaSindicato()
        {
            int esInstanciaSindicato = Convert.ToInt16(ConfigurationManager.AppSettings["esInstanciaSindicato"].ToString());
            return esInstanciaSindicato == 1;

        }

        [WebMethod(EnableSession = true)]
        public void borrarSessionListaColaborador()
        {
            Session["ListaColaborador"] = null; 

        }

    }
}
