using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using com.inssoftmx.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace ADHAdmin.Servicios
{
    /// <summary>
    /// servicio para obtener informacion de los centros de trabajo de las empresas
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
     [System.Web.Script.Services.ScriptService]
    public class ServiceCentroDeTrabajo : WebService
    {
        /// <summary>
        /// Variable de instancia, que hace referencia al objecto de Business.
        /// El objetos Business se encargan de referenciar al objeto Data.
        /// </summary>
        protected BusCentroDeTrabajo busCentroDeTrabajo = new BusCentroDeTrabajo();

        /// <summary>
        /// Variable de instancia, que hace referencia al objecto de BusNom035.
        /// El objetos Business se encarga de referenciar al objeto Data.
        /// </summary>
        private BusNom035 busNom035 = new BusNom035();

        /// <summary>
        /// endpoint para obtener la empresa padre
        /// </summary>
        /// <returns> List<EntEmpresas> </returns>
        [WebMethod(EnableSession = true)]
        public List<EntEmpresas> obtenerEmpresasPadre()
        {
            EntAccesoUsuarios accesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
            return busCentroDeTrabajo.obtenerEmpresasPadre(accesoUsuario.Empleado.Empresa.IdEmpresa);
        }

        /// <summary>
        /// endpoint para ontener las empresas hijas de una subempresa
        /// </summary>
        /// <param name="idEmpresa"></param>
        /// <returns>List<EntEmpresas> </returns>
        [WebMethod(EnableSession = true)]
        public List<EntEmpresas> obtenerSubEmpresasActivas(int idEmpresa)
        {
            return busCentroDeTrabajo.obtenerListaSubEmpresasActivas(idEmpresa);
        }

        /// <summary>
        /// enpoint para obtener la lista de centros de trabajo activos
        /// </summary>
        /// <param name="idEmpresa"></param>
        /// <returns>List<EntCentroDeTrabajo></returns>
        [WebMethod(EnableSession = true)]
        public List<EntCentroDeTrabajo> obtenerCentrosDeTrabajoActivos(int idEmpresa)
        {
            return busCentroDeTrabajo.obtenerListaCentrosDeTrabajoActivos(idEmpresa);
        }

        /// <summary>
        /// enpoint para obtener la lista de centros de trabajo activos e inactivos
        /// </summary>
        /// <param name="idEmpresa"></param>
        /// <returns>List<EntCentroDeTrabajo></returns>
        [WebMethod(EnableSession = true)]
        public List<EntCentroDeTrabajo> obtenerCentrosDeTrabajoActivosYnoActivos(int idEmpresa)
        {
            return busCentroDeTrabajo.obtenerListaCentrosDeTrabajoActivosYnoActivos(idEmpresa);
        }
        /// <summary>
        /// enpoint para corroborar que no haya nombres repetidos por empresa
        /// </summary>
        /// <param name="idEmpresa"></param>
        /// <param name="nombreCentro"></param>
        /// <returns></returns>
        [WebMethod(EnableSession = true)]
        public int existeNombreCentroDeTrabajo(int idEmpresa, String nombreCentro)
        {
            return busCentroDeTrabajo.existeNombreCentroDeTrabajo(idEmpresa, nombreCentro);
        }

        /// <summary>
        /// enpoint para agregar centro de trabajo a la base de datos
        /// </summary>
        /// <param name="parametroCentroTrabajo"></param>
        /// <returns></returns>
        [WebMethod(EnableSession = true)]
        public int agregarCentroDeTrabajo(EntCentroDeTrabajo parametroCentroTrabajo) {
            int idNivelCT = busCentroDeTrabajo.insertaCentroDeTrabajo(parametroCentroTrabajo);

            guardarNiveles(parametroCentroTrabajo.niveles, idNivelCT);

            return idNivelCT;
        }

        /// <summary>
        /// metodo para llenar entidad de centro de trabajo
        /// </summary>
        /// <param name="parametroCentroTrabajo"></param>
        /// <returns></returns>
        private EntCentroDeTrabajo obtenerEntCentroDeTrabajo(String[] parametroCentroTrabajo){
            EntCentroDeTrabajo entCentroDeTrabajo = new EntCentroDeTrabajo();
            EntEmpresas entEmpresas = new EntEmpresas();
            EntCodigosPostales entCodigosPostales = new EntCodigosPostales();
            entEmpresas.IdEmpresa =Convert.ToInt32(parametroCentroTrabajo[0]);
            entCentroDeTrabajo.nombre = parametroCentroTrabajo[1];
            entCentroDeTrabajo.estatus = 1; 
            entCentroDeTrabajo.responsable = parametroCentroTrabajo[2];
            entCentroDeTrabajo.calle = parametroCentroTrabajo[3];
            entCentroDeTrabajo.numeroExterior = parametroCentroTrabajo[4];
            entCentroDeTrabajo.numeroInterior = parametroCentroTrabajo[5];
            entCodigosPostales.CodigoPostal = parametroCentroTrabajo[6];
            entCodigosPostales.IdColonia = parametroCentroTrabajo[7];
            entCentroDeTrabajo.infoEmpresa = entEmpresas;
            entCentroDeTrabajo.infoCP = entCodigosPostales;
            entCentroDeTrabajo.telefono = parametroCentroTrabajo[8];
            return entCentroDeTrabajo;
        }
        /// <summary>
        /// endpoint para dar de baja un centro de trabajo mediante su id
        /// </summary>
        /// <param name="idCentroDeTrabajo"></param>
        /// <returns></returns>
        [WebMethod(EnableSession = true)]
        public int bajaLogicaCentroDeTrabajo(int idCentroDeTrabajo)
        {
            int idNivelCT = busCentroDeTrabajo.obtenerIdNivelCT(idCentroDeTrabajo);
            eliminarNivelesPorBaja(idNivelCT);

            return busCentroDeTrabajo.bajaLogicaCentroDeTrabajo(idCentroDeTrabajo);
        }

        /// <summary>
        /// enpoint para obtener informacion del centro de trabajo por id
        /// </summary>
        /// <param name="idCentroDeTrabajo"></param>
        /// <returns></returns>
        [WebMethod(EnableSession = true)]
        public EntCentroDeTrabajo obtenerInformacionCentroDeTrabajoPorId(int idCentroDeTrabajo)
        {
            return busCentroDeTrabajo.obtenerInformacionCentroDeTrabajoPorId(idCentroDeTrabajo);
        }
        /// <summary>
        /// Recupera los centros de trabajo con base al identificador de la empresa/sub-empresa.
        /// </summary>
        /// <param name="idEmpresa">Identificador de la empresa/sub-empresa.</param>
        /// <returns>Coleccion de centros de trabajo.</returns>
        [WebMethod(EnableSession = true)]
        public List<EntCentroDeTrabajo> obtenerCentrosDeTrabajo(int idEmpresa)
        {
            return busCentroDeTrabajo.obtenerCentrosDeTrabajo(idEmpresa);
        }
        [WebMethod(EnableSession = true)]
        public int modificarCentroDeTrabajo(EntCentroDeTrabajo parametroCentroTrabajo, int idCentroDeTrabajo)
        {
            int idNivelCT = busCentroDeTrabajo.obtenerIdNivelCT(idCentroDeTrabajo);

            busCentroDeTrabajo.modificarNivelCT(parametroCentroTrabajo.nombre, idNivelCT);
            guardarNiveles(parametroCentroTrabajo.niveles, idNivelCT);

            return busCentroDeTrabajo.modificarCentroDeTrabajo(parametroCentroTrabajo,  idCentroDeTrabajo);
        }

        [WebMethod(EnableSession = true)]
        public EntCentroDeTrabajo obtenerEmpresayCentro(int idEmpleado)
        {
            return busCentroDeTrabajo.obtenerEmpresayCentro(idEmpleado);
        }

        /// <summary>
        /// Enum de acciones del sub-modulo.
        /// </summary>
        private enum Accion
        {
            Alta = 1,
            Consulta = 3,
            Modificacion = 4
        }

        /// <summary>
        /// Permite recuperar la estructura de los niveles organizacionales.
        /// </summary>
        /// <param name="idAccion">Identificador de la accion.</param>
        /// <param name="idCentroDeTrabajo">Identificador del nivel del centro de trabajo.</param>
        /// <returns>Conjunto de objectos con la estructura de los niveles.</returns>
        [WebMethod(EnableSession = true)]
        public List<EntNivel> obtenerNivelesOrganizacionales(int idAccion, int idCentroDeTrabajo)
        {
            List<EntNivel> niveles = new List<EntNivel>();
            Accion accion = obtenerEnum<Accion>(idAccion);

            if (idCentroDeTrabajo > 0) {
                int idNivelCT = busCentroDeTrabajo.obtenerIdNivelCT(idCentroDeTrabajo);

                switch (accion)
                {
                    case Accion.Alta:
                        niveles = obtenerSubNivelesPredeterminados();
                        break;
                    case Accion.Consulta:
                    case Accion.Modificacion:
                        niveles = obtenerSubNiveles(idNivelCT);
                        break;
                }
            }

            return niveles;
        }

        /// <summary>
        /// Permite guardar los niveles con base al identificador del padre.
        /// </summary>
        /// <param name="niveles">Conjunto de niveles.</param>
        /// <param name="idPadre">Identificador del padre.</param>
        /// <returns>True si la operacion fue correcta, en caso contrario False.</returns>
        private bool guardarNiveles(List<EntNivel> niveles, int idPadre)
        {
            bool respuesta = false;

            if (niveles != null  && niveles.Count > 0)
            {
                foreach(EntNivel nivel in niveles)
                {
                    if (nivel.idPadre <= 0)
                    {
                        nivel.idPadre = idPadre;
                    }

                    bool nivelExistente = busCentroDeTrabajo.nivelExistente(nivel);

                    if (!nivelExistente)
                    {
                        int idNivel = busCentroDeTrabajo.guardarNivel(nivel);

                        if (nivel.subNiveles != null && nivel.subNiveles.Count > 0)
                        {
                            guardarNiveles(nivel.subNiveles, idNivel);
                        }
                    }
                    else if (nivel.subNiveles != null && nivel.subNiveles.Count > 0)
                    {
                        guardarNiveles(nivel.subNiveles, nivel.idNivel);
                    }
                }
            }

            return respuesta;
        }

        /// <summary>
        /// Permite eliminar los niveles con base al identificador unico del nivel.
        /// </summary>
        /// <param name="niveles">Conjunto de identificadores de niveles.</param>
        /// <returns>True si la operacion fue correcta, en caso contrario False.</returns>
        [WebMethod(EnableSession = true)]
        public bool eliminarNiveles(List<int> niveles)
        {
            bool respuesta = false;

            if (niveles != null && niveles.Count > 0)
            {
                foreach (int idNivel in niveles)
                {
                    respuesta = busCentroDeTrabajo.eliminarNivel(idNivel);
                }
            }

            return respuesta;
        }

        /// <summary>
        /// Permite eliminar los niveles por baja del CT.
        /// </summary>
        /// <param name="idPadre">Identificador del nivel padre.</param>
        private void eliminarNivelesPorBaja(int idPadre)
        {
            List<EntNivel> niveles = busCentroDeTrabajo.obtenerSubNiveles(idPadre);

            if (niveles != null && niveles.Count > 0)
            {
                foreach (EntNivel nivel in niveles)
                {
                    busCentroDeTrabajo.eliminarNivel(nivel.idNivel);

                    eliminarNivelesPorBaja(nivel.idNivel);
                }
            }
        }

        /// <summary>
        /// Permite obtener los niveles inferiores al centro de trabajo
        /// que estaran de forma predeterminada.
        /// 1.- Segmento.
        /// 2.- Area.
        /// 3.- Puesto.
        /// </summary>
        /// <returns>Conjunto de objectos con la estructura de los niveles.</returns>
        private List<EntNivel> obtenerSubNivelesPredeterminados()
        {
            List<EntNivel> niveles = new List<EntNivel>();
            /*List<EntCatNom035> datosNiveles = busNom035.obtenerCatalogo(30);
            EntCatNom035 jsonNiveles = datosNiveles.Find(item => "NivelesPredeterminadosCT".Equals(item.clave));

            if (jsonNiveles != null && string.IsNullOrEmpty(jsonNiveles.valor))
            {
                niveles = JsonTo.entidad<List<EntNivel>>(jsonNiveles.valor);
            }*/

            /*
            * Informacion de prueba, pendiente de revisar para cargar desde parametrizacion.
            * Si se carga desde parametrizacion se debe implementar la carga dinamica en el Front.
            */
            string jsonNiveles = "[{" +
                "\"idNivel\": 0," +
                "\"descripcion\": \"Segmento\"," +
                "\"subNiveles\": []" +
            "}, {" +
                "\"idNivel\": 0," +
                "\"descripcion\": \"Área\"," +
                "\"subNiveles\": [{" +
                    "\"idNivel\": 0," +
                    "\"descripcion\": \"Desarrollo\"," +
                    "\"subNiveles\": []" +
                "},{" +
                    "\"idNivel\": 0," +
                    "\"descripcion\": \"Diseño\"," +
                    "\"subNiveles\": []" +
                "}]" +
            "}, {" +
                "\"idNivel\": 0," +
                "\"descripcion\": \"Puesto\"," +
                "\"subNiveles\": []" +
            "}]";

            if (!string.IsNullOrEmpty(jsonNiveles))
            {
                niveles = JsonTo.entidad<List<EntNivel>>(jsonNiveles);
            }

            return niveles;
        }

        /// <summary>
        /// Permite obtener los niveles inferiores con base al idPadre de los sub-niveles.
        /// </summary>
        /// <param name="idPadre">Identificador del padre de los sub-niveles.</param>
        /// <returns>Conjunto de objectos con la estructura de los niveles.</returns>
        private List<EntNivel> obtenerSubNiveles(int idPadre)
        {
            List<EntNivel> niveles = new List<EntNivel>();

            niveles = busCentroDeTrabajo.obtenerSubNiveles(idPadre);

            if (niveles != null && niveles.Count > 0) {
                foreach (EntNivel nivel in niveles)
                {
                    nivel.subNiveles = obtenerSubNiveles(nivel.idNivel);
                }
            }

            return niveles;
        }

        /// <summary>
        /// Recupera el tipo de enum con base al identificador.
        /// </summary>
        /// <typeparam name="T">Tipo de enum.</typeparam>
        /// <param name="identificador">Identificador referente al enum.</param>
        /// <returns>Enum.</returns>
        private T obtenerEnum<T>(int identificador)
        {
            return (T)Enum.Parse(typeof(T), Convert.ToString(identificador));
        }
    }
}
