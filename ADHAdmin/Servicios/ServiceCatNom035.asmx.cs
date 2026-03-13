using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using com.inssoftmx.Utils;
using System.Collections.Generic;
using System.Web.Services;

namespace ADHAdmin
{
    /// <summary>
    /// Permite obtener los catalogos que son utilizados para la NOM035.
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class ServiceCatNom035 : WebService
    {
        /// <summary>
        /// Variable de instancia, que hace referencia al objecto de Business.
        /// El objetos Business se encarga de referenciar al objeto Data.
        /// </summary>
        protected BusNom035 busNom035 = new BusNom035();

        /// <summary>
        /// Metodo que obtiene el catalogo de los Tipos de giros.
        /// </summary>
        /// <returns>Lista de opciones del catalogo.</returns>
        [WebMethod(EnableSession = true)]
        public List<EntCatNom035> obtenerGiros()
        {
            return busNom035.obtenerCatalogo((int) UtTipoCatNom035.GIROS);
        }

        /// <summary>
        /// Metodo que obtiene el catalogo de los Tipos de contratacion.
        /// </summary>
        /// <returns>Lista de opciones del catalogo.</returns>
        [WebMethod(EnableSession = true)]
        public List<EntCatNom035> obtenerTiposContratacion()
        {
            return busNom035.obtenerCatalogo((int) UtTipoCatNom035.TIPOS_CONTRATACION);
        }

        /// <summary>
        /// Metodo que obtiene el catalogo de los Tipos de personal.
        /// </summary>
        /// <returns>Lista de opciones del catalogo.</returns>
        [WebMethod(EnableSession = true)]
        public List<EntCatNom035> obtenerTiposPersonal()
        {
            return busNom035.obtenerCatalogo((int) UtTipoCatNom035.TIPOS_PERSONAL);
        }

        /// <summary>
        /// Metodo que obtiene el catalogo de los Tipos de jornada de trabajo.
        /// </summary>
        /// <returns>Lista de opciones del catalogo.</returns>
        [WebMethod(EnableSession = true)]
        public List<EntCatNom035> obtenerTiposJornadaTrabajo()
        {
            return busNom035.obtenerCatalogo((int) UtTipoCatNom035.TIPOS_JORNADA_TRABAJO);
        }


        /// <summary>
        /// Metodo que obtiene el catalogo de las opciones de rotacion de turnos.
        /// </summary>
        /// <returns>Lista de opciones del catalogo.</returns>
        [WebMethod(EnableSession = true)]
        public List<EntCatNom035> obtenerRotacionTurno()
        {
            return busNom035.obtenerCatalogo((int) UtTipoCatNom035.ROTACION_TURNO);
        }

        /// <summary>
        /// Metodo que obtiene el catalogo de los Tipos de tiempo en el puesto actual.
        /// </summary>
        /// <returns>Lista de opciones del catalogo.</returns>
        [WebMethod(EnableSession = true)]
        public List<EntCatNom035> obtenerTiemposPuestoActual()
        {
            return busNom035.obtenerCatalogo((int) UtTipoCatNom035.TIEMPOS_PUESTO_ACTUAL);
        }


        /// <summary>
        /// Metodo que obtiene el catalogo de los Tipos de tiempo de experiencia laboral.
        /// </summary>
        /// <returns>Lista de opciones del catalogo.</returns>
        [WebMethod(EnableSession = true)]
        public List<EntCatNom035> obtenerTiemposExperienciaLaboral()
        {
            return busNom035.obtenerCatalogo((int) UtTipoCatNom035.TIEMPOS_EXPERIENCIA_LABORAL);
        }

        /// <summary>
        /// Metodo que obtiene el catalogo de los Tipos de envio.
        /// </summary>
        /// <returns>Lista de opciones del catalogo.</returns>
        [WebMethod(EnableSession = true)]
        public List<EntCatNom035> obtenerTiposEnvio(int idEmpresa, int idCentroDeTrabajo)
        {
            
            EntEvaluacion evaluacion = busNom035.obtenerEvaluacionEnCurso(idEmpresa, idCentroDeTrabajo);
            List<EntCatNom035>  listaTiposEnvio = busNom035.obtenerCatalogo((int)UtTipoCatNom035.TIPOS_ENVIO);

            if (evaluacion == null || evaluacion.idEvaluacion ==0)
            {
                if (listaTiposEnvio != null && listaTiposEnvio.Count > 0) {
                    EntCatNom035 entCatNom035 = listaTiposEnvio.Find(x => x.clave == "1");
                    listaTiposEnvio = new List<EntCatNom035>();
                    listaTiposEnvio.Add(entCatNom035);
                }
            }
            return listaTiposEnvio;
        }

        /// <summary>
        /// Método que obtiene el catálogo de los Tipos de puesto.
        /// </summary>
        /// <returns>Lista de opciones del catalogo.</returns>
        [WebMethod(EnableSession = true)]
        public List<EntCatNom035> obtenerTipoDePuesto()
        {
            return busNom035.obtenerCatalogo((int)UtTipoCatNom035.TIPO_PUESTO);
        }

        /// <summary>
        /// Metodo que obtiene el catalogo de los Tipos de eventos en prevención.
        /// </summary>
        /// <returns>Lista de opciones del catalogo.</returns>
        [WebMethod(EnableSession = true)]
        public List<EntCatNom035> obtenerTipoDeEventoPrevencion()
        {
            return busNom035.obtenerCatalogoPorNombreGrupo("Tipo evento prevencion");
        }



        [WebMethod(EnableSession = true)]
        public List<EntCatNom035> obtenerTiposEnvioSindicato(EntFiltrosBusqueda filtrosBusqueda)
        {
            List<EntCatNom035> listaTiposEnvio = busNom035.obtenerCatalogo((int)UtTipoCatNom035.TIPOS_ENVIO);
            EntEvaluacion evaluacion = null;


            int idEmpresa = filtrosBusqueda.idEmpresa;
            int idCentroDeTrabajo = filtrosBusqueda.idCentroDeTrabajo;
            int tipoEnvio = filtrosBusqueda.tipoEnvio;

            if (idEmpresa > 0
                && idCentroDeTrabajo > 0) {

                evaluacion = busNom035.obtenerEvaluacionEnCurso(idEmpresa,idCentroDeTrabajo);
                listaTiposEnvio = obtenerTipoEnvio(evaluacion,listaTiposEnvio);
            }
            else {

                return listaTiposEnvio;
                // 
            }

            return listaTiposEnvio;
        }

        private List<EntCatNom035> obtenerTipoEnvio(EntEvaluacion evaluacion, List<EntCatNom035> listaTiposEnvio)
        {
          
            if (evaluacion == null || evaluacion.idEvaluacion == 0)
            {
                if (listaTiposEnvio != null && listaTiposEnvio.Count > 0)
                {
                    EntCatNom035 entCatNom035 = listaTiposEnvio.Find(x => x.clave == "1");
                    listaTiposEnvio = new List<EntCatNom035>();
                    listaTiposEnvio.Add(entCatNom035);
                }
            }
            return listaTiposEnvio;
        }

    }


}
