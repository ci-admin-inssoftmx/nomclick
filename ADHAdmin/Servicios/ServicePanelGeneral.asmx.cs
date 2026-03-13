using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using System.Collections.Generic;
using System.Web.Services;
using System;

namespace ADHAdmin.Servicios
{
    /// <summary>
    /// Descripción breve de ServicePanelGeneral
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class ServicePanelGeneral : System.Web.Services.WebService
    {
        /// <summary>
        /// Constante para el genero Masculino.
        /// </summary>
        private static readonly int M = 1;

        /// <summary>
        /// Constante para el genero Femenino.
        /// </summary>
        private static readonly int F = 2;

        /// <summary>
        /// Variable de log.
        /// </summary>
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// Variable de instancia, que hace referencia al objecto de BusNom035.
        /// El objetos Business se encarga de referenciar al objeto Data.
        /// </summary>
        private BusNom035 busNom035 = new BusNom035();

        /// <summary>
        /// Variable de instancia, que hace referencia al objecto de BusNom035.
        /// El objetos Business se encarga de referenciar al objeto Data.
        /// </summary>
        private BusPanelGeneral busPanelGeneral = new BusPanelGeneral();

        /// <summary>
        /// Medoto que permite recuperar los ciclos de evaluacion con base a la empresa y centro de trabajo.
        /// </summary>
        /// <param name="idEmpresa">Identificador de la empresa.</param>
        /// <param name="idCentroDeTrabajo">Identificador del centro de trabajo</param>
        /// <returns>Conjunto de ciclos</returns>
        [WebMethod(EnableSession = true)]
        public List<EntEvaluacion> obtenerCiclosEvaluacion(int idEmpresa, int idCentroDeTrabajo)
        {
            List<EntEvaluacion> evaluaciones = new List<EntEvaluacion>();

            if (idEmpresa > 0 && idCentroDeTrabajo > 0)
            {
                evaluaciones = busPanelGeneral.obtenerCiclosEvaluacion(idEmpresa, idCentroDeTrabajo);
            }

            return evaluaciones;
        }

        /// <summary>
        /// Medoto que permite recuperar los ciclos de evaluacion con base a la empresa y centro de trabajo.
        /// </summary>
        /// <param name="idEvaluacion">Identificador de la evaluacion.</param>
        /// <returns>Conjunto de ciclos</returns>
        [WebMethod(EnableSession = true)]
        public List<EntGuiaReferencia> obtenerGuiasEvaluacion(int idEvaluacion)
        {
            List<EntGuiaReferencia> guias = new List<EntGuiaReferencia>();

            if (idEvaluacion > 0)
            {
                guias = busNom035.obtenerGuiasPorEvaluacion(idEvaluacion);
            }

            return guias;
        }

        /// <summary>
        /// Medoto que permite recuperar el catalogo de Alcance.
        /// </summary>
        /// <returns>Conjunto de opciones</returns>
        [WebMethod(EnableSession = true)]
        public List<EntCatNom035> obtenerCatAlcance()
        {
            return busNom035.obtenerCatalogo(36);
        }

        /// <summary>
        /// Metodo que permite la recuperacion de la estadistica de proceso.
        /// </summary>
        /// <param name="solicitud">Objeto con datos de la solicitud.</param>
        /// <returns>Objeto con los datos de la estatistica.</returns>
        [WebMethod(EnableSession = true)]
        public Dictionary<string, EntPanelGeneral> obtenerInfoProceso(EntPanelGeneral solicitud)
        {
            Dictionary<string, EntPanelGeneral> respuesta = new Dictionary<string, EntPanelGeneral>();

            solicitud.tipoEstadistica = EntPanelGeneral.TipoEstadistica.IDENTIFICACION_ENVIO;
            respuesta.Add("idenEnvio", obtenerEstadistica(solicitud, true));
            solicitud.tipoEstadistica = EntPanelGeneral.TipoEstadistica.IDENTIFICACION_SEGUIMIENTO;
            respuesta.Add("idenSeguimiento", obtenerEstadistica(solicitud, true));

            solicitud.tipoEstadistica = EntPanelGeneral.TipoEstadistica.ANALISIS_CONTROL;
            respuesta.Add("anControl", obtenerEstadistica(solicitud, true));
            solicitud.tipoEstadistica = EntPanelGeneral.TipoEstadistica.ANALISIS_PREVENCION;
            respuesta.Add("anPrevencion", obtenerEstadistica(solicitud, true));

            solicitud.tipoEstadistica = EntPanelGeneral.TipoEstadistica.PREVENCIONPROMOVER_ENVIO;
            respuesta.Add("preproEnvio", obtenerEstadistica(solicitud, true));
            solicitud.tipoEstadistica = EntPanelGeneral.TipoEstadistica.PREVENCIONPROMOVER_SEGUIMIENTO;
            respuesta.Add("preproSeguimiento", obtenerEstadistica(solicitud, true));

            return respuesta;
        }

        /// <summary>
        /// Metodo que permite la recuperacion de la estadistica de ATS.
        /// </summary>
        /// <param name="solicitud">Objeto con datos de la solicitud.</param>
        /// <returns>Objeto con los datos de la estatistica.</returns>
        [WebMethod(EnableSession = true)]
        public Dictionary<string, EntPanelGeneral> obtenerInfoATS(EntPanelGeneral solicitud)
        {
            Dictionary<string, EntPanelGeneral> respuesta = new Dictionary<string, EntPanelGeneral>();

            solicitud.tipoEstadistica = EntPanelGeneral.TipoEstadistica.ANALISIS_CONTROL;
            respuesta.Add("atsCandidato", obtenerEstadistica(solicitud, true));
            solicitud.tipoEstadistica = EntPanelGeneral.TipoEstadistica.ANALISIS_PREVENCION;
            respuesta.Add("atsNoCandidato", obtenerEstadistica(solicitud, true));

            return respuesta;
        }

        /// <summary>
        /// Metodo que permite recuperar el lisado de Categorias, Dominios y Dimensiones 
        /// de la evaluacion.
        /// </summary>
        /// <param name="idEvaluacion">Identificador de la evaluacion.</param>
        /// <returns>Objeto con las colecciones de Categorias, Dominios y Dimensiones.</returns>
        [WebMethod(EnableSession = true)]
        public EntListasNom035 obtenerCategoriasDominiosDimensiones(int idEvaluacion)
        {
            EntListasNom035 listasNom035 = new EntListasNom035();

            if (idEvaluacion > 0)
            {
                listasNom035 = busPanelGeneral.obtenerCategoriasDominiosDimensiones(idEvaluacion);
            }

            return listasNom035;
        }

        /// <summary>
        /// Metodo que permite la recuperacion de la estadistica de categorias de riesgo.
        /// </summary>
        /// <param name="solicitud">Objeto con datos de la solicitud.</param>
        /// <returns>Objeto con los datos de la estatistica.</returns>
        [WebMethod(EnableSession = true)]
        public Dictionary<string, EntPanelGeneral> obtenerInfoCategoriasRiesgo(EntPanelGeneral solicitud)
        {
            Dictionary<string, EntPanelGeneral> respuesta = new Dictionary<string, EntPanelGeneral>();

            solicitud.tipoEstadistica = EntPanelGeneral.TipoEstadistica.CATEGORIAS_RIESGO;
            respuesta.Add("categoriasRiesgo", obtenerEstadistica(solicitud, true));

            return respuesta;
        }

        /// <summary>
        /// Metodo que permite la recuperacion de la estadistica de quejas y denuncias.
        /// </summary>
        /// <param name="solicitud">Objeto con datos de la solicitud.</param>
        /// <returns>Objeto con los datos de la estatistica.</returns>
        [WebMethod(EnableSession = true)]
        public Dictionary<string, EntPanelGeneral> obtenerInfoBuzonQD(EntPanelGeneral solicitud)
        {
            Dictionary<string, EntPanelGeneral> respuesta = new Dictionary<string, EntPanelGeneral>();

            solicitud.tipoEstadistica = EntPanelGeneral.TipoEstadistica.BUZON_QUEJAS;
            respuesta.Add("buzonQuejas", obtenerEstadistica(solicitud, false));
            solicitud.tipoEstadistica = EntPanelGeneral.TipoEstadistica.BUZON_DENUNCIAS;
            respuesta.Add("buzonDenuncias", obtenerEstadistica(solicitud, false));

            return respuesta;
        }

        /// <summary>
        /// Realiza la recuperacion de la informacion para realizar el calculo de la estadistica por tipo.
        /// </summary>
        /// <param name="solicitud">Datos de la solicitud para la estadisticas.</param>
        /// <returns>Recultado de la estadistica.</returns>
        private EntPanelGeneral obtenerEstadistica(EntPanelGeneral solicitud, bool aplicaMuestraMinima)
        {
            EntPanelGeneral respuesta = new EntPanelGeneral();
            bool redondearEntero = false;

            if (solicitud != null)
            {
                respuesta.totalTrabajadores = busPanelGeneral.obtenerTotalTrabajadores(solicitud);
                respuesta.totalTrabajadoresM = busPanelGeneral.obtenerTotalTrabajadoresGenero(solicitud, M);
                respuesta.totalTrabajadoresF = busPanelGeneral.obtenerTotalTrabajadoresGenero(solicitud, F);

                if (solicitud.idAlcance == 2 && (aplicaMuestraMinima && respuesta.totalTrabajadores > 50))
                {
                    int muestraMinima = calcularMuestraMinima(respuesta.totalTrabajadores);

                    respuesta.totalTrabajadoresM = calcularEquivalenteTotal(respuesta.totalTrabajadoresM, respuesta.totalTrabajadores, muestraMinima);
                    respuesta.totalTrabajadoresF = calcularEquivalenteTotal(respuesta.totalTrabajadoresF, respuesta.totalTrabajadores, muestraMinima);
                    respuesta.totalTrabajadores = muestraMinima;

                    solicitud.totalTrabajadoresM = respuesta.totalTrabajadoresM;
                    solicitud.totalTrabajadoresF = respuesta.totalTrabajadoresF;

                    respuesta.totalTrabajadoresAvanceM = busPanelGeneral.obtenerTotalTrabajadoresAvanceRandomGenero(solicitud, M);
                    respuesta.totalTrabajadoresAvanceF = busPanelGeneral.obtenerTotalTrabajadoresAvanceRandomGenero(solicitud, F);
                }
                else
                {
                    respuesta.totalTrabajadoresAvanceM = busPanelGeneral.obtenerTotalTrabajadoresAvanceGenero(solicitud, M);
                    respuesta.totalTrabajadoresAvanceF = busPanelGeneral.obtenerTotalTrabajadoresAvanceGenero(solicitud, F);
                }

                int sumaTotal = respuesta.totalTrabajadoresM + respuesta.totalTrabajadoresF;

                if (sumaTotal > respuesta.totalTrabajadores)
                {
                    int sobranteTotal = sumaTotal - respuesta.totalTrabajadores;

                    if (respuesta.totalTrabajadoresM > 0)
                    {
                        respuesta.totalTrabajadoresM = respuesta.totalTrabajadoresM - sobranteTotal;
                    }

                    if (respuesta.totalTrabajadoresAvanceM > 0)
                    {
                        respuesta.totalTrabajadoresAvanceM = respuesta.totalTrabajadoresAvanceM - sobranteTotal;
                    }
                }

                respuesta.totalTrabajadoresAvanceA = respuesta.totalTrabajadoresAvanceM + respuesta.totalTrabajadoresAvanceF;
                respuesta.porcentajeAvance = calcularPorcentajeTotal(respuesta.totalTrabajadoresAvanceA, respuesta.totalTrabajadores, redondearEntero);

                switch (solicitud.tipoEstadistica)
                {
                    case EntPanelGeneral.TipoEstadistica.CATEGORIAS_RIESGO:
                        respuesta.idEmpresa = solicitud.idEmpresa;
                        respuesta.idCentroDeTrabajo = solicitud.idCentroDeTrabajo;
                        respuesta.idEvaluacion = solicitud.idEvaluacion;
                        respuesta.idAlcance = solicitud.idAlcance;

                        EntListasNom035 listasNom035 = busPanelGeneral.obtenerCategoriasDominiosDimensiones(respuesta.idEvaluacion);

                        respuesta.promediosDominios = obtenerPromediosDominios(respuesta, listasNom035.listaDominios);
                        respuesta.promediosCategorias = obtenerPromediosCategorias(respuesta, listasNom035.listaCategorias);
                        respuesta.promedioCalificacionFinal = obtenerPromedioCalificacionFinal(respuesta);
                        break;
                }
            }

            return respuesta;
        }

        /// <summary>
        /// Metodo que permite recuperar el promedio por dominio del conjunto de trabajadores
        /// evaluados, sumando sus calificaciones por dominio y dividiendo entre el total de trabajadores.
        /// </summary>
        /// <param name="info">Informacion de la solcitud.</param>
        /// <param name="dominios">Conjunto de dominios.</param>
        /// <returns>Conjunto de promedios por dominio.</returns>
        private List<EntInfoPromedio> obtenerPromediosDominios(EntPanelGeneral info, List<EntCatNom035> dominios)
        {
            List<EntInfoPromedio> promedios = new List<EntInfoPromedio>();

            if (dominios != null && dominios.Count > 0 && info != null && info.totalTrabajadoresAvanceA > 0)
            {
                foreach (EntCatNom035 dominio in dominios)
                {
                    int idDominio = Convert.ToInt16(dominio.clave);
                    double promedioDominio = busPanelGeneral.obtenerPromedioDominio(info, idDominio);
                    string nivelRiesgo = busPanelGeneral.obtenerNivelRiesgoDominio(info.idEvaluacion, idDominio, promedioDominio);

                    EntInfoPromedio promedio = new EntInfoPromedio();
                    promedio.idPadre = dominio.idGrupo;
                    promedio.identificador = idDominio;
                    promedio.promedio = promedioDominio;
                    promedio.nivelRiesgo = nivelRiesgo;

                    promedios.Add(promedio);
                }
            }

            return promedios;
        }

        /// <summary>
        /// Metodo que permite calcular el promedio por categoria, sumando el
        /// total de los promedios de cada dominio y dividiendo entre el total promedios.
        /// </summary>
        /// <param name="info">Informacion de la solcitud.</param>
        /// <param name="categorias">Conjunto de categorias.</param>
        /// <returns>Conjunto de promedios por categoria.</returns>
        private List<EntInfoPromedio> obtenerPromediosCategorias(EntPanelGeneral info, List<EntCatNom035> categorias)
        {
            List<EntInfoPromedio> promedios = new List<EntInfoPromedio>();

            if (categorias != null && categorias.Count > 0)
            {
                foreach (EntCatNom035 categoria in categorias)
                {
                    int idCategoria = Convert.ToInt16(categoria.clave);

                    List<EntInfoPromedio> promediosDominios = info.promediosDominios.FindAll(item => item.idPadre == idCategoria);

                    double promedioCategoria = 0;
                    foreach (EntInfoPromedio promedioDominio in promediosDominios)
                    {
                        promedioCategoria += promedioDominio.promedio;
                    }

                    string nivelRiesgo = busPanelGeneral.obtenerNivelRiesgoCategoria(info.idEvaluacion, idCategoria, promedioCategoria);

                    EntInfoPromedio promedio = new EntInfoPromedio();
                    promedio.idPadre = categoria.idGrupo;
                    promedio.identificador = idCategoria;
                    promedio.promedio = promedioCategoria;
                    promedio.nivelRiesgo = nivelRiesgo;

                    promedios.Add(promedio);
                }
            }

            return promedios;
        }

        /// <summary>
        /// Metodo que permite calcular el promedio de la calificacion final, sumando el
        /// totol de los promedios de cada categorias y dividiendo entre el total de promedios.
        /// </summary>
        /// <param name="info">Informacion de la solcitud.</param>
        /// <returns>Promedio de la calificacion final.</returns>
        private EntInfoPromedio obtenerPromedioCalificacionFinal(EntPanelGeneral info)
        {
            EntInfoPromedio promedio = new EntInfoPromedio();

            if (info != null && info.totalTrabajadoresAvanceA > 0)
            {
                double promedioCalFinal = 0;
                foreach (EntInfoPromedio promedioCategoria in info.promediosCategorias)
                {
                    promedioCalFinal += promedioCategoria.promedio;
                }

                string nivelRiesgo = busPanelGeneral.obtenerNivelRiesgoCalificacionFinal(info.idEvaluacion, promedioCalFinal);

                promedio.promedio = promedioCalFinal;
                promedio.nivelRiesgo = nivelRiesgo;
            }

            return promedio;
        }

        /// <summary>
        /// Metodo que permite realizar el calculo de la muestra minima 
        /// con base a la formula expuesta en el documento de la NOM-035
        /// </summary>
        /// <param name="totalTrabajadores">Total de trabajadores</param>
        /// <returns>Muestra minima</returns>
        public int calcularMuestraMinima(int totalTrabajadores)
        {
            int muestraMinima = 0;

            double v1 = 0.9604;
            double v2 = 0.0025;

            double d1 = v1 * totalTrabajadores;
            double d2 = (v2 * (totalTrabajadores - 1)) + v1;

            try
            {
                double resultado = d1 / d2;

                muestraMinima = (int)Math.Round(resultado);
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
            }

            return muestraMinima;
        }

        /// <summary>
        /// Metodo que calcula el total equivalente al porcentaje.
        /// </summary>
        /// <param name="totalTrabajadoresPorGenero">Total de trabajadores por genero</param>
        /// <param name="totalTrabajadores">Total de trabajadores</param>
        /// <param name="muestraMinima">Muestra minima calculada</param>
        /// <returns>total de trabajadores</returns>
        public int calcularEquivalenteTotal(int totalTrabajadoresPorGenero, int totalTrabajadores, int muestraMinima)
        {
            int porcentaje = 0;
            double porcentajeTrabajadores = calcularPorcentajeTotal(totalTrabajadoresPorGenero, totalTrabajadores, true);

            try
            {
                double resultado = (Convert.ToDouble(porcentajeTrabajadores) / Convert.ToDouble(100)) * muestraMinima;

                porcentaje = (int)Math.Round(resultado);
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
            }

            return porcentaje;
        }

        /// <summary>
        /// Metodo que calcula el total equivalente al porcentaje.
        /// </summary>
        /// <param name="totalAvance">Total de avance</param>
        /// <param name="totalTrabajadores">Total de trabajadores</param>
        /// <param name="redondearEntero">Bandera que indica si se debe redondear a entero o no</param>
        /// <returns>porcentaje de avance</returns>
        public double calcularPorcentajeTotal(int totalAvance, int totalTrabajadores, bool redondearEntero)
        {
            double porcentaje = 0;

            try
            {
                double resultado = (totalTrabajadores > 0 ? (Convert.ToDouble(totalAvance) * Convert.ToDouble(100)) / totalTrabajadores : 0);

                porcentaje = redondearValor(resultado, redondearEntero);
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
            }

            return porcentaje;
        }

        /// <summary>
        /// Metodo que permite redondear a entero en decial o a dos decimales. 
        /// </summary>
        /// <param name="valor">Valor a redondear.</param>
        /// <param name="redondearEntero">Si se redondea a entero o no.</param>
        /// <returns>Valor redondeado</returns>
        private double redondearValor(double valor, bool redondearEntero)
        {
            double valorRedondeado = 0;

            try
            {
                if (redondearEntero)
                {
                    valorRedondeado = (int)Math.Round(valor);
                }
                else
                {
                    valorRedondeado = Math.Round(valor, 2);
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
            }

            return valorRedondeado;
        }

        /// <summary>
        /// Metodo que permite recuperar el porcentaje actual y el porcentaje minimo de seguimiento 
        /// de cuestionarios.
        /// </summary>
        /// <param name="idEvaluacion">Identificador de la evaluacion.</param>
        /// <returns>Objeto con datos para el porcentaje actual y minimo.</returns>
        [WebMethod(EnableSession = true)]
        public bool cumpleMinimoSeguimiento(int idEvaluacion)
        {
            return busPanelGeneral.cumpleMinimoSeguimiento(idEvaluacion);
        }
    }
}
