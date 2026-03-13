using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using com.inssoftmx.Utils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Services;

namespace ADHAdmin
{
    /// <summary>
    /// Descripción breve de ServicePersonalEmpresa
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class ServicePersonalEmpresa : System.Web.Services.WebService
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// Variable de instancia, que hace referencia al objecto de Business.
        /// El objetos Business se encarga de referenciar al objeto Data.
        /// </summary>
        protected BusPersonalEmpresa busPersonalEmpresa = new BusPersonalEmpresa();

        private static EntEmpleado Empleado;
        [WebMethod(EnableSession = true)]
        public int AgregarEmpleado(EntEmpleado datosEmpleado)
        {
            int idEmpleado = 0;

            if (datosEmpleado != null && datosEmpleado.CatNom035List != null)
            {
                if (!string.IsNullOrEmpty(datosEmpleado.FotografiaString))
                {
                    datosEmpleado.Fotografia = Convert.FromBase64String(datosEmpleado.FotografiaString);
                }
                else
                {
                    datosEmpleado.Fotografia = Encoding.UTF8.GetBytes("");
                }

                idEmpleado = new BusPersonalEmpresa().InsertPersonalEmpleado(datosEmpleado, datosEmpleado.CatNom035List);
            }

            return idEmpleado;
        }

        public List<EntCatNom035> obtenerinfoCat(List<Dictionary<string, object>> list) {
            List<EntCatNom035> entCatNom035List = new List<EntCatNom035>();
            EntCatNom035 entCatNom035;
            foreach (var item in list)
            {
                entCatNom035 = new EntCatNom035();
                int idGrupo = Convert.ToInt32(item["idGrupo"]);
                string clave = Convert.ToString(item["clave"]);
                entCatNom035.idGrupo = idGrupo;
                entCatNom035.clave = clave;
                entCatNom035List.Add(entCatNom035);
            }
            return entCatNom035List;
        }



        public EntEmpleado ObtenerInfoEmpleado(string[] parametros)
        {
            if (Empleado == null)
            {
                Empleado = new EntEmpleado();
            }
            Empleado.Empresa = new EntEmpresas();
            //Empleado.Empresa.IdEmpresa = (string.IsNullOrEmpty(parametros[1]) ? Convert.ToInt32(parametros[0]) : Convert.ToInt32(parametros[1]));
            if (parametros[1] == "0")
            {
                Empleado.Empresa.IdEmpresa = Convert.ToInt32(parametros[0]);
            }
            else
            {
                Empleado.Empresa.IdEmpresa = Convert.ToInt32(parametros[1]);
            }
            Empleado.NoColaborador = parametros[2];
            Empleado.ApellidoPaterno = parametros[3];
            Empleado.ApellidoMaterno = parametros[4];
            Empleado.Nombres = parametros[5];
            Empleado.IdGenero = Convert.ToInt32(parametros[6]);
            Empleado.FechaNacimiento = parametros[7];
            Empleado.Edad = Convert.ToInt32(parametros[8]);
            Empleado.CURP = parametros[9];
            Empleado.RFC = parametros[10];
            Empleado.EstadoCivil = new EntCatEstadoCivil();
            Empleado.EstadoCivil.IdCatEstadoCivil = Convert.ToInt32(parametros[11]);
            Empleado.LugarNacimiento = parametros[12];
            Empleado.Nacionalidades = new EntCatNacionalidades();
            Empleado.Nacionalidades.IdCatNacionalidad = Convert.ToInt32(parametros[13]);
            Empleado.Escolaridad = new EntCatEscolaridades();
            Empleado.Escolaridad.IdCatEscolaridad = Convert.ToInt32(parametros[14]);
            Empleado.Religion = new EntCatReligiones();
            Empleado.Religion.IdCatReligion = Convert.ToInt32(parametros[15]);
            Empleado.Calle = parametros[16];
            Empleado.Numero = parametros[17];
            Empleado.CodigoPostal = new EntCodigosPostales();
            Empleado.CodigoPostal.CodigoPostal = parametros[18];
            Empleado.CodigoPostal.IdColonia = parametros[19];
            Empleado.TelefonoParticular = parametros[20];
            Empleado.TelefonoOficina = parametros[21];
            Empleado.ExtOficina = parametros[22];
            Empleado.Celular = parametros[23];
            Empleado.Email = parametros[24];
            Empleado.FechaAltaEmpresa = parametros[25];
            Empleado.FechaAltaPrograma = DateTime.Now.Date.ToString();
            Empleado.TipoColaborador = Convert.ToInt32(parametros[26]);
            Empleado.NivelEmpresa = new EntCatNivelesEmpresa();
            Empleado.NivelEmpresa.IdCatNivel = (string.IsNullOrEmpty(parametros[27]) ? 0 : Convert.ToInt32(parametros[27]));
            Empleado.LugarDeTrabajo = new EntCatLugaresTrabajo();
            Empleado.LugarDeTrabajo.IdCatLugarTrabajo = Convert.ToInt32(parametros[28]);
            Empleado.IdServicioMedico = Convert.ToInt32(parametros[29]);
            Empleado.DescServiciomedico = parametros[30];
            Empleado.CedulaProfesional = parametros[31];
            if (parametros[32] != "" && parametros[32] != null)
            {
                Byte[] desencriptar = Convert.FromBase64String(parametros[32]);
                Empleado.Fotografia = desencriptar;
            }
            else
            {
                Empleado.Fotografia = Encoding.UTF8.GetBytes("");
            }
            Empleado.Estatus = Convert.ToInt32(parametros[33]);
            Empleado.AreadeSalud = new EntCatAreaDeSalud();
            Empleado.AreadeSalud.IdCatAreaSalud = Convert.ToInt32(parametros[34]);
            Empleado.Division = new EntCatDivision();
            Empleado.Division.IdCatDivision = Convert.ToInt32(parametros[35]);
            Empleado.Territorio = new EntCatTerritorio();
            Empleado.Territorio.IdCatTerritorio = Convert.ToInt32(parametros[36]);
            Empleado.EstatalBinomio = new EntCatEstatalBinomio();
            Empleado.EstatalBinomio.IdCatEstatalBinomio = Convert.ToInt32(parametros[37]);
            Empleado.RegionPlanta = new EntCatRegionPlanta();
            Empleado.RegionPlanta.IdCatRegionPlanta = Convert.ToInt32(parametros[38]);
            Empleado.UnidadNegocio = new EntCatUnidadNegocio();
            Empleado.UnidadNegocio.IdCatUnidadNegocio = Convert.ToInt32(parametros[39]);
            Empleado.NivelPuesto = new EntCatNivelPuesto();
            Empleado.NivelPuesto.IdCatNivelPuesto = Convert.ToInt32(parametros[40]);

            return Empleado;
        }
        public EntEmpleado ObtenerModifiacionInfoEmpleado(string[] parametros)
        {
            if (Empleado == null)
            {
                Empleado = new EntEmpleado();
            }
            Empleado.Empresa = new EntEmpresas();
            Empleado.Empresa.IdEmpresa = (Convert.ToInt32(parametros[1]) == 0 ? Convert.ToInt32(parametros[0]) : Convert.ToInt32(parametros[1]));
            Empleado.NoColaborador = parametros[2];
            Empleado.ApellidoPaterno = parametros[3];
            Empleado.ApellidoMaterno = parametros[4];
            Empleado.Nombres = parametros[5];
            Empleado.IdGenero = Convert.ToInt32(parametros[6]);
            Empleado.FechaNacimiento = parametros[7];
            Empleado.Edad = Convert.ToInt32(parametros[8]);
            Empleado.CURP = parametros[9];
            Empleado.RFC = parametros[10];
            Empleado.EstadoCivil = new EntCatEstadoCivil();
            Empleado.EstadoCivil.IdCatEstadoCivil = Convert.ToInt32(parametros[11]);
            Empleado.LugarNacimiento = parametros[12];
            Empleado.Nacionalidades = new EntCatNacionalidades();
            Empleado.Nacionalidades.IdCatNacionalidad = Convert.ToInt32(parametros[13]);
            Empleado.Escolaridad = new EntCatEscolaridades();
            Empleado.Escolaridad.IdCatEscolaridad = Convert.ToInt32(parametros[14]);
            Empleado.Religion = new EntCatReligiones();
            Empleado.Religion.IdCatReligion = Convert.ToInt32(parametros[15]);
            Empleado.Calle = parametros[16];
            Empleado.Numero = parametros[17];
            Empleado.CodigoPostal = new EntCodigosPostales();
            Empleado.CodigoPostal.CodigoPostal = parametros[18];
            Empleado.CodigoPostal.IdColonia = parametros[19];
            Empleado.TelefonoParticular = parametros[20];
            Empleado.TelefonoOficina = parametros[21];
            Empleado.ExtOficina = parametros[22];
            Empleado.Celular = parametros[23];
            Empleado.Email = parametros[24];
            Empleado.FechaAltaEmpresa = parametros[25];
            Empleado.FechaAltaPrograma = DateTime.Now.Date.ToString();
            Empleado.TipoColaborador = Convert.ToInt32(parametros[26]);
            Empleado.NivelEmpresa = new EntCatNivelesEmpresa();
            Empleado.NivelEmpresa.IdCatNivel = (string.IsNullOrEmpty(parametros[27]) ? 0 : Convert.ToInt32(parametros[27]));
            Empleado.LugarDeTrabajo = new EntCatLugaresTrabajo();
            Empleado.LugarDeTrabajo.IdCatLugarTrabajo = Convert.ToInt32(parametros[28]);
            Empleado.IdServicioMedico = Convert.ToInt32(parametros[29]);
            Empleado.DescServiciomedico = parametros[30];
            Empleado.CedulaProfesional = parametros[31];
            if (parametros[32] != "" && parametros[32] != null)
            {
                Byte[] desencriptar = Convert.FromBase64String(parametros[32]);
                Empleado.Fotografia = desencriptar;
            }
            else
            {
                Empleado.Fotografia = Encoding.UTF8.GetBytes("");
            }
            Empleado.Estatus = Convert.ToInt32(parametros[33]);
            Empleado.AreadeSalud = new EntCatAreaDeSalud();
            Empleado.AreadeSalud.IdCatAreaSalud = Convert.ToInt32(parametros[34]);
            Empleado.Division = new EntCatDivision();
            Empleado.Division.IdCatDivision = Convert.ToInt32(parametros[35]);
            Empleado.Territorio = new EntCatTerritorio();
            Empleado.Territorio.IdCatTerritorio = Convert.ToInt32(parametros[36]);
            Empleado.EstatalBinomio = new EntCatEstatalBinomio();
            Empleado.EstatalBinomio.IdCatEstatalBinomio = Convert.ToInt32(parametros[37]);
            Empleado.RegionPlanta = new EntCatRegionPlanta();
            Empleado.RegionPlanta.IdCatRegionPlanta = Convert.ToInt32(parametros[38]);
            Empleado.UnidadNegocio = new EntCatUnidadNegocio();
            Empleado.UnidadNegocio.IdCatUnidadNegocio = Convert.ToInt32(parametros[39]);
            Empleado.NivelPuesto = new EntCatNivelPuesto();
            Empleado.NivelPuesto.IdCatNivelPuesto = Convert.ToInt32(parametros[40]);
            Empleado.IdEmpleado = Convert.ToInt32(parametros[41]);

            return Empleado;
        }
        [WebMethod(EnableSession = true)]
        public List<EntEmpleado> obtenerListaPersonalEmpleadoActivo(int idEmpresa, int centroDeTrabajo, string colaborador, int idNivelSegmento, int idNivelArea, int idNivelPuesto)
        {
            List<EntEmpleado> lstEmpleado = null;

            EntAccesoUsuarios EntMedico = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
            int Empleado = EntMedico.Empleado.IdEmpleado;
            EntSegmentacionOrganizacional privilegios = new BusSegmentacionOrganizacional().ObtenerEntSegmentacionOrganizacional(Empleado);
            //if (privilegios.IdAreaSalud != null)
            //{
               lstEmpleado = busPersonalEmpresa.GetListPersonalEmpleadoActivos(idEmpresa, centroDeTrabajo, privilegios, colaborador, idNivelSegmento, idNivelArea, idNivelPuesto);
              
            //}
            return lstEmpleado;
        }

        [WebMethod(EnableSession = true)]
        public List<EntEmpleado> ObtenerListaPersonalEmpleado(int IdEmpresa, int centroDeTrabajo, string colaborador, int idNivelSegmento, int idNivelArea, int idNivelPuesto)
        {
            List<EntEmpleado> LstEmpleado = null;
            EntAccesoUsuarios EntMedico = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
            int Empleado = EntMedico.Empleado.IdEmpleado;
            EntSegmentacionOrganizacional privilegios = new BusSegmentacionOrganizacional().ObtenerEntSegmentacionOrganizacional(Empleado);
            //if (privilegios.IdAreaSalud != null)
            //{
               LstEmpleado = busPersonalEmpresa.ObtenerListaPersonalEmpleado(IdEmpresa,centroDeTrabajo, privilegios, colaborador, idNivelSegmento, idNivelArea, idNivelPuesto);
            //}
            return LstEmpleado;
        }

        [WebMethod(EnableSession = true)]
        public int BajaLogicaPersonalEmpleado(int IdEmpleado)
        {
            int LineasAfectadas = busPersonalEmpresa.BajaLogicaPersonalEmpleado(IdEmpleado);

            return LineasAfectadas;
        }

        [WebMethod(EnableSession = true)]
        public int UpdatePersonalEmpleado(EntEmpleado datosEmpleado)
        {
            int respuesta = 0;

            if (datosEmpleado != null && datosEmpleado.CatNom035List != null)
            {
                if (!string.IsNullOrEmpty(datosEmpleado.FotografiaString))
                {
                    datosEmpleado.Fotografia = Convert.FromBase64String(datosEmpleado.FotografiaString);
                }
                else
                {
                    datosEmpleado.Fotografia = Encoding.UTF8.GetBytes("");
                }

                respuesta = new BusPersonalEmpresa().UpdatePersonalEmpleado(datosEmpleado, datosEmpleado.CatNom035List);
            }

            return respuesta;
        }

        [WebMethod(EnableSession = true)]
        public EntEmpleado ObtenerPersonalEmpleadoPorId(int IdEmpleado)
        {
            EntEmpleado entEmpleado = busPersonalEmpresa.GetPersonalIdEmpleadoId(IdEmpleado);

            if (entEmpleado != null && entEmpleado.EntCentroDeTrabajoList != null 
                && entEmpleado.EntCentroDeTrabajoList.Count > 0)
            {
                int idCentroDeTrabajo = entEmpleado.EntCentroDeTrabajoList.ElementAt(0).idCentroDeTrabajo;
                entEmpleado.nivelesAsignados = obtenerNivelesAsignados(IdEmpleado, idCentroDeTrabajo);
            }

            return entEmpleado;
        }
        [WebMethod(EnableSession = true)]
        public int ObtenerConsecutivoPersonalEmpleado(int IdEmpresa, int IdTipoEmpleado)
        {
            int ConEmpleado = busPersonalEmpresa.ListConsecutivoPersonalEmpleado(IdEmpresa, IdTipoEmpleado);

            return ConEmpleado;
        }
        [WebMethod(EnableSession = true)]
        public List<EntEmpleado> ObtenerNoColaborador(int IdEmpresa)
        {
            List<EntEmpleado> lstNoColaborador = new BusPersonalEmpresa().ObtenerNoColaborador(IdEmpresa);
            return lstNoColaborador;
        }
        [WebMethod(EnableSession = true)]
        public string ValidarNoColaborador(int IdEmpresa, int idCentroDeTrabajo, string NoColaborador)
        {
            string Existe = "";
            Existe = new BusPersonalEmpresa().ValidaEmpleadoNoColaborador(IdEmpresa, idCentroDeTrabajo, NoColaborador);
            return Existe;

        }
        [WebMethod(EnableSession = true)]
        public Dictionary<string, object> validarLicencias(int idEmpresa)
        {
            Dictionary<string, object> respuesta = new Dictionary<string, object>();

            string mensaje = "";
            int existenLicencias = new BusEmpresas().tieneLicenciasDisponibles(idEmpresa,"carga-individual");

            if (existenLicencias == 0)
            {
                mensaje = new BusPersonalEmpresa().obtenerMensageLicencias((int)UtTipoCatNom035.MENSAJES);
            }

            respuesta.Add("existenLicencias", existenLicencias > 0);
            respuesta.Add("mensaje", mensaje);

            return respuesta;
        }

        [WebMethod(EnableSession = true)]
        public List<EntNivel> obtenerNivelesAsignados(int idEmpleado, int idCentroDeTrabajo)
        {
            List<EntNivel> nivelesAsignados = new List<EntNivel>();

            if (idEmpleado > 0 && idCentroDeTrabajo > 0)
            {
                nivelesAsignados = new BusPersonalEmpresa().obtenerNivelesAsignados(idEmpleado, idCentroDeTrabajo);
            }

            return nivelesAsignados;
        }
    }
}