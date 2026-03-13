using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Web;
using System.Text;
using SelectPdf;
using System.Drawing;
using System.IO;

namespace ADHAdmin
{
    public partial class WfSeguimientoPdf : System.Web.UI.Page
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private const string PARAMETRO_NOMBRE_ARCHIVO = "nombreArchivo";
        private const string PARAMETRO_ID_ARCHIVO = "idArchivo";
        private const string PARAMETRO_ID_ACCION = "accion";
        private const string CONSTANT_VER = "ver";
        private const string CONSTANT_DESCARGA = "descargarRespuestasGuia";
        private const string CONSTANT_DESCARGA_PLANTILLA = "descargaPlantilla";
        private const string PARAMETRO_ID_EMPRESA = "idEmpresa";
        private const string PARAMETRO_ID_CENTRO_TRABAJO = "idCentroDeTrabajo";
        private const string PARAMETRO_ID_ENVIO = "idEnvio";
        private const string PARAMETRO_ID_EMPLEADO = "idEmpleado";
        private const string PARAMETRO_ID_GUIA = "idGuia";
        private const string EXTENSION_ARCHIVO = "pdf";
        private const string CONSTANT_NOMBRE_EMPLEADO_PLANTILLA = "{nombre_empleado}";
        private const string CONSTANT_FECHA_ACTUAL_PLANTILLA = "{fecha_actual}";
        private const string CONSTANT_HORA_ACTUAL_PLANTILLA = "{hora_actual}";
        private const string CONSTANT_FOLIO_PLANTILLA = "{folio_cuestionario}";
        private const string CONSTANT_NUMERO_EMPLEADO_PLANTILLA = "{numero_empleado}";
        private const string CONSTANT_OPCION_SIEMPRE = "Siempre";
        private const string CONSTANT_OPCION_CASI_SIEMPRE = "Casi siempre";
        private const string CONSTANT_OPCION_ALGUNAS_VECES = "Algunas veces";
        private const string CONSTANT_OPCION_CASI_NUNCA = "Casi nunca";
        private const string CONSTANT_OPCION_NUNCA = "Nunca";
        private const string TITULO_SIGUIENTE = "Si su respuesta fue “SÍ”, responda las preguntas siguientes. Si su respuesta fue “NO” pase a las preguntas de la sección siguiente.";
        private const string TITULO_FINAL = "Si su respuesta fue “SÍ”, responda las preguntas siguientes. Si su respuesta fue “NO”, ha concluido el cuestionario."
            + "<br><br><br>Las preguntas siguientes están relacionadas con las actitudes de las personas que supervisa.";
        private const string CONSTANT_PARAMETRO_PREGUNTA = "{pregunta}";
        private const string CONSTANT_PARAMETRO_RESPUESTA_SI = "{respuesta_si}";
        private const string CONSTANT_PARAMETRO_RESPUESTA_NO = "{respuesta_no}";
        private const string CONSTANT_PARAMETRO_TITULO_SECCION = "{titulo_seccion}";
        private const string CONSTANT_PARAMETRO_DIV_SELECCION = "{div_seleccion}";
        private const string CONSTANT_PARAMETRO_OPCION = "{opcion}";
        private const string CONSTANT_PARAMETRO_OPCION_PREGUNTA = "{opciones_pregunta}";
        private const string CONSTANT_PARAMETRO_SECCION_1_PREGUNTA_0 = "{seccion_1_pregunta_0}";
        private const string CONSTANT_PARAMETRO_TITULO_CUESTIONARIO = "{titulo_cuestionario}";
        private const string CONSTANT_PARAMETRO_SECCIONES_COMPLETAS = "{secciones_completas}";
        private const string CONSTANT_PARAMETRO_PREGUNTAS_RESPUESTAS = "{preguntas_respuestas}";
        private const string CONSTANT_TITULO_GUIA_1 = "Titulo_guia_1";
        private const string CONSTANT_TITULO_GUIA_2 = "Titulo_guia_2";
        private const string CONSTANT_TITULO_GUIA_3 = "Titulo_guia_3";
        private const string CONSTANT_PARAMETRO_HEADER = "Header";
        private const string CONSTANT_PARAMETRO_BODY_PAGE = "BodyPage";
        private const string CONSTANT_PARAMETRO_ESTILO_SELECCIONADO = "Seleccionado";
        private const string CONSTANT_PARAMETRO_ESTILO_NO_SELECCIONADO = "NoSeleccionado";
        private const string CONSTANT_PARAMETRO_SECCION_1 = "Seccion_1";
        private const string CONSTANT_PARAMETRO_PREGUNATAS_1 = "Preguntas_1";
        private const string CONSTANT_PARAMETRO_SECCION_2_3 = "Seccion_2_3";
        private const string CONSTANT_PARAMETRO_PREGUNTAS_2_3 = "Preguntas_2_3";
        private const string CONSTANT_PARAMETRO_PREGUNTAS_SI_NO = "Preguntas_si_no";
        private const string CONSTANT_PARAMETRO_OPCIONES_2_3 = "Opciones_2_3";
        private const string CONSTANT_PARAMETRO_FOOTER = "Footer";
        private const string CONSTANT_PARAMETRO_LOGO_PLATAFORMA = "LogoPlataforma";
        private const string PARAMETRO_ID_EVENTO = "idEvento";
        private const string PARAMETRO_TIPO_DOC = "tipoDoc";
        private const string PARAMETRO_ID_EMPLEADO_PREVENCION = "idEmpleado";
        private const string CONSTANT_DESCARGAR_EVENTO = "descargaEvento";
        private const string CONSTANT_DESCARGAR_EVIENCIA_TRABAJADOR = "descargaEvidenciaTrabajadorEvento";

        private BusIdentificacion busIdentificacion = new BusIdentificacion();
        private BusNom035 busNom035 = new BusNom035();
        protected void Page_Load(object sender, EventArgs e)
        {
            ejecutarMetdoPorAccion();
        }

        /// <summary>
        /// ejecutarMetdoPorAccion
        /// Decide que acción ejecutar, las acciones aceptadas  son:
        /// 1 .- descargarRespuestasGuia: Descarga las respuestas o plantilla vacia de la guía seleccionada.
        /// 2.- ver: abre un pdf existente en la pestaña de seguimiento.
        /// </summary>
        private void ejecutarMetdoPorAccion()
        {

            if (!string.IsNullOrEmpty(Request.Form[PARAMETRO_ID_ACCION]))
            {
                string accion = Convert.ToString(Request.Form[PARAMETRO_ID_ACCION]);
                switch (accion)
                {
                    case CONSTANT_VER:
                        cargarPdfSeguimiento();
                        break;
                    case CONSTANT_DESCARGA:
                        descargarGuias(accion);
                        break;
                    case CONSTANT_DESCARGA_PLANTILLA:
                        descargarGuias(accion);
                        break;
                    case CONSTANT_DESCARGAR_EVENTO:
                        descargarArchivosEvento();
                        break;

                    case CONSTANT_DESCARGAR_EVIENCIA_TRABAJADOR:
                        descargarEvidenciaTrabajadorEvento();
                        break;



                }
            }
        }

        /// <summary>
        /// cargarPdfSeguimiento : Método que se encarga de renderizar el archivo PDf.
        /// </summary>
        private void descargarArchivosEvento()
        {
            try
            {
                if (!string.IsNullOrEmpty(Request.Form[PARAMETRO_ID_EVENTO]))
                {
                    int idEvento = Convert.ToInt32(Request.Form[PARAMETRO_ID_EVENTO]);
                    string tipoDoc = Convert.ToString(Request.Form[PARAMETRO_TIPO_DOC]);
                    string nombreArchivo = new BusPrevencion().obtenerNombreArchivo(idEvento,1,0, tipoDoc);
                    byte[] Content = new BusPrevencion().obtenerArchivoPrevencion(idEvento,1,0, tipoDoc);
                    if (Content != null && Content.Length > 0) {                      
                        Response.ContentType = "application/octet-stream"; //set the mime type
                        Response.AddHeader("content-disposition", "attachment; filename=" + nombreArchivo);
                        Response.BufferOutput = true; ;
                        Response.OutputStream.Write(Content, 0, Content.Length);
                        Response.End();
                    }               
                }     
            }
            catch (Exception ex)
            {
                log.Error("descargarArchivosEvento: " + ex.StackTrace);
            }
        }


        private void descargarEvidenciaTrabajadorEvento()
        {
            try
            {
                EntAccesoUsuarios datosAcceso = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                int idEmpleado = datosAcceso.Empleado.IdEmpleado;


                if (!string.IsNullOrEmpty(Request.Form[PARAMETRO_ID_EVENTO]) &&
                   idEmpleado > 0)
                {
                    int idEvento = Convert.ToInt32(Request.Form[PARAMETRO_ID_EVENTO]);
                    string tipoDoc = Convert.ToString(Request.Form[PARAMETRO_TIPO_DOC]);
                    string nombreArchivo = new BusPrevencion().obtenerNombreArchivo(idEvento,2, idEmpleado, tipoDoc);
                    byte[] Content = new BusPrevencion().obtenerArchivoPrevencion(idEvento,2,idEmpleado, tipoDoc);
                    if (Content != null && Content.Length > 0 && !string.IsNullOrEmpty(nombreArchivo))
                    {
                        Response.ContentType = "application/octet-stream"; //set the mime type
                        Response.AddHeader("content-disposition", "attachment; filename=" + nombreArchivo);
                        Response.BufferOutput = true; ;
                        Response.OutputStream.Write(Content, 0, Content.Length);
                        Response.End();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("descargarArchivosEvento: " + ex.StackTrace);
            }
        }


        /// <summary>
        /// cargarPdfSeguimiento : Método que se encarga de renderizar el archivo PDf.
        /// </summary>
        private void cargarPdfSeguimiento()
        {
            try
            {
                if (!string.IsNullOrEmpty(Request.Form[PARAMETRO_ID_ARCHIVO]) &&
                    !string.IsNullOrEmpty(Request.Form[PARAMETRO_NOMBRE_ARCHIVO]))
                {
                    int idArchivo = Convert.ToInt32(Request.Form[PARAMETRO_ID_ARCHIVO]);
                    string nombreArchivo = Convert.ToString(Request.Form[PARAMETRO_NOMBRE_ARCHIVO]);
                    byte[] entArchivosIdentificacion = new BusIdentificacion().ontenerArchivoBinario(idArchivo);

                    Response.ClearContent();
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("Content-Disposition", "inline; filename=" + nombreArchivo);
                    Response.BinaryWrite(entArchivosIdentificacion);
                }
            }
            catch (Exception ex)
            {
                log.Error("cargarPdfSeguimiento: " + ex.StackTrace);
            }
        }

        /// <summary>
        /// Método que ejecuta elproceso de descarga de las plantillas por guía seleccionada.
        /// </summary>
        public void descargarGuias(string accion)
        {

            try
            {
                EntEvaluacion entEvaluacion;
                EntEmpleado entEmpleado;
                string mensaje = "";
                HttpRequest requestParams = HttpContext.Current.Request;
                if (procedeDescarga(requestParams))
                {
                    int idEmpresa = obtenerIdEmpresaEmpleado(requestParams);
                    int idCentroDeTrabajo = obtenerIdCentroDeTrabajo(requestParams);

                    entEvaluacion = new BusNom035().obtenerEvaluacionEnCurso(idEmpresa, idCentroDeTrabajo);
                    if (entEvaluacion != null && entEvaluacion.idEvaluacion > 0)
                    {


                        int idEnvio = obtenerEnteroPorParametro(PARAMETRO_ID_ENVIO, requestParams);
                        int idGuia = obtenerEnteroPorParametro(PARAMETRO_ID_GUIA, requestParams);
                        int idEvaluacion = entEvaluacion.idEvaluacion;
                        
                        entEmpleado = busIdentificacion.obtenerEmpleadoPorIdEnvio(idEnvio, idEvaluacion);

                        int platilla = CONSTANT_DESCARGA_PLANTILLA.Equals(accion) ? 0 : idEnvio;
                        List <EntRespuestasGuias> listaDeRespuestasPorGuia = busIdentificacion.obtenerRespuestasTrabajadorPorGuia(idGuia, platilla);

                        insertDatosEnPlantilla(listaDeRespuestasPorGuia, entEmpleado, idEvaluacion, idGuia);
                    }
                }
                else {
                    mensaje = "Los parametros para descargar el archivo son incorrectos";
                    log.Error(mensaje);
                }

            }
            catch (Exception e)
            {
                log.Error("Problemas en el proceso de descarga", e);
            }
        }

        private int obtenerIdEmpresaEmpleado (HttpRequest requestParams)
        {
            int idEmpresa = 0;
            EntEmpleado entEmpleado = null;

            int idEnvio = obtenerEnteroPorParametro(PARAMETRO_ID_ENVIO, requestParams);
            entEmpleado = busIdentificacion.obtenerEmpleadoIdEnvio(idEnvio);
            if (entEmpleado != null) {
                idEmpresa = entEmpleado.idEmpresa > 0 ? entEmpleado.idEmpresa : obtenerEnteroPorParametro(PARAMETRO_ID_EMPRESA, requestParams);
            }
            if (idEmpresa == 0 )
            {
                log.Error("(identifica ) No se pudo extraer el id de la empresa");
            }
            return idEmpresa;
        }

        private int obtenerIdCentroDeTrabajo(HttpRequest requestParams ) {

            EntEmpleado entEmpleado = null;
            int idCentroDeTrabajo = obtenerEnteroPorParametro(PARAMETRO_ID_CENTRO_TRABAJO, requestParams);
            if (idCentroDeTrabajo == 0) {
                int idEnvio = obtenerEnteroPorParametro(PARAMETRO_ID_ENVIO, requestParams);
                entEmpleado = busIdentificacion.obtenerEmpleadoIdEnvio(idEnvio);
   
                idCentroDeTrabajo = entEmpleado != null && entEmpleado.idCentroDeTrabajo > 0 ? entEmpleado.idCentroDeTrabajo : 0;

            }
            if (idCentroDeTrabajo == 0)
            {
                log.Error("(identifica ) No se pudo extraer el id del centro de trabajo");
            }

            return idCentroDeTrabajo;

        }
        
        /// <summary>
        /// Busca la plantilla en BD segun la guía y una  clave.
        /// </summary>
        /// <param name="idGuia">Identificador de la guia seleecionada.</param>
        /// <returns></returns>
        private List<EntCatNom035> obtenerPlantillaPorGuia(int idGuia)
        {
            List<EntCatNom035> parametrosPlantilla = busIdentificacion.obtenerParametrosPlantillaCuestionario("Plantilla guia");           
            return parametrosPlantilla;
        }        

        /// <summary>
        /// Determina si los parametros en el request son correctos.
        /// </summary>
        /// <param name="requestParams"></param>
        /// <returns>true si existen todos los parametros</returns>
        private Boolean procedeDescarga(HttpRequest requestParams)
        {
            return !string.IsNullOrEmpty(requestParams.Form[PARAMETRO_ID_EMPRESA]) &&
                    !string.IsNullOrEmpty(requestParams.Form[PARAMETRO_ID_CENTRO_TRABAJO]) &&
                    !string.IsNullOrEmpty(requestParams.Form[PARAMETRO_ID_GUIA]) &&
                    !string.IsNullOrEmpty(requestParams.Form[PARAMETRO_ID_ENVIO]);
        }


        /// <summary>
        /// Obtiene los ID enteros del Request.
        /// </summary>
        /// <param name="parametro">Clave del parametro</param>
        /// <param name="requestParams">Request de la pagina.</param>
        /// <returns></returns>
        private int obtenerEnteroPorParametro(string parametro, HttpRequest requestParams)
        {
            return Convert.ToInt32(requestParams.Form[parametro]);
        }

        /// <summary>
        /// Genra un nombre para el archivo pdf a descargar.
        /// </summary>
        /// <param name="idEvaluacion">Identificador de la evaluacion</param>
        /// <param name="numeroTrabajador"> Numero del trabajador.</param>
        /// <param name="idGuia">Identificador de la Guia</param>
        /// <returns></returns>
        private string generarNombreArchivo(int idEvaluacion, string numeroTrabajador, int idGuia)
        {
            string fechaActual = DateTime.Now.ToString("ddMMyyyy_HHmmss");
            return $"{numeroTrabajador}_{idEvaluacion}_guia_{idGuia}_{fechaActual}.{EXTENSION_ARCHIVO}";
        }

        /// <summary>
        /// Genera el folio para insertar en el pdf
        /// </summary>
        /// <param name="numeroTrabajador"> Numero del trabajador.</param>
        /// <param name="idEvaluacion">Identificador de la evaluacion</param>
        /// <returns></returns>
        private string generarFolioCuestionario(string numerotrabajador, int idEvaluacion)
        {
            return $"{numerotrabajador} - {idEvaluacion}";
        }

        /// <summary>
        /// Inicia el proceso de insercción de respuestas en las plantillas segun el id de la guia.
        /// </summary>
        /// <param name="listaDeRespuestasPorGuia">Respuesta contestadas.</param>
        /// <param name="entEmpleado"> Datos del empleado</param>
        /// <param name="idEvaluacion">Identificador de la evaluacion</param>
        /// <param name="idGuia">Identificador de la guia seleecionada.</param>
        private void insertDatosEnPlantilla(List<EntRespuestasGuias> listaDeRespuestasPorGuia, EntEmpleado entEmpleado, int idEvaluacion, int idGuia)
        {
            try
            {
                if (entEmpleado != null && !string.IsNullOrEmpty(entEmpleado.noColaborador))
                {
                    string folioCuestionario = generarFolioCuestionario(entEmpleado.noColaborador, idEvaluacion);

                    switch (idGuia)
                    {
                        case 1:
                            insertaDatosPlantillaGuia1(listaDeRespuestasPorGuia, idGuia, entEmpleado, folioCuestionario, idEvaluacion);
                            break;
                        case 2:
                            insertaDatosPlantillaGuia2(listaDeRespuestasPorGuia, idGuia, entEmpleado, folioCuestionario, idEvaluacion);
                            break;
                        case 3:
                            insertaDatosPlantillaGuia2(listaDeRespuestasPorGuia, idGuia, entEmpleado, folioCuestionario, idEvaluacion);
                            break;
                        default:
                            break;
                    }
                }
                else {
                    log.Info("No se encontraron los datos del empleado.");
                }
            }
            catch (Exception e)
            {
                log.Error("Problemas en el proceso de descarga", e);
                throw new ApplicationException(e.Message);
            }
        }
        

        /// <summary>
        /// Inserta datos en la plantilla de la guia 1.
        /// </summary>
        /// <param name="listaDeRespuestasPorGuia">Respuesta contestadas</param>
        /// <param name="idGuia">Identificador de la guia seleecionada.</param>
        /// <param name="entEmpleado">Datos del empleado</param>
        /// <param name="folioCuestionario">Folio del cuestionario</param>
        /// <param name="idEvaluacion">Identificador de la evaluacion</param>
        private void insertaDatosPlantillaGuia1(List<EntRespuestasGuias> listaDeRespuestasPorGuia, int idGuia, EntEmpleado entEmpleado, string folioCuestionario, int idEvaluacion)
        {
            List<EntCatNom035> parametrosPlantilla = obtenerPlantillaPorGuia(idGuia);
            string header = obtenerParametrosPorClave(parametrosPlantilla, CONSTANT_PARAMETRO_HEADER);
            string cuerpoDePaginaHtml = obtenerParametrosPorClave(parametrosPlantilla, CONSTANT_PARAMETRO_BODY_PAGE);
            string estiloSeleccionado = obtenerParametrosPorClave(parametrosPlantilla, CONSTANT_PARAMETRO_ESTILO_SELECCIONADO);
            string estiloNoSeleccionado = obtenerParametrosPorClave(parametrosPlantilla, CONSTANT_PARAMETRO_ESTILO_NO_SELECCIONADO);
            string seccionHtml = obtenerParametrosPorClave(parametrosPlantilla, CONSTANT_PARAMETRO_SECCION_1);
            string preguntasHtml = obtenerParametrosPorClave(parametrosPlantilla, CONSTANT_PARAMETRO_PREGUNATAS_1);
            string footerHtml = obtenerParametrosPorClave(parametrosPlantilla, CONSTANT_PARAMETRO_FOOTER);
            string rutaLogoCompania = obtenerParametrosPorClave(parametrosPlantilla, CONSTANT_PARAMETRO_LOGO_PLATAFORMA);

            StringBuilder seccionesCompletas = llenaSeccionesPlantillaGuia1(idGuia, seccionHtml, listaDeRespuestasPorGuia,
                preguntasHtml, estiloSeleccionado, estiloNoSeleccionado);

            string titulo = obtenerTituloCuestionario(parametrosPlantilla, idGuia);
            cuerpoDePaginaHtml = cuerpoDePaginaHtml.Replace(CONSTANT_PARAMETRO_TITULO_CUESTIONARIO, titulo);
            cuerpoDePaginaHtml = cuerpoDePaginaHtml.Replace(CONSTANT_PARAMETRO_SECCIONES_COMPLETAS, seccionesCompletas.ToString());

            string nombreArchivo = generarNombreArchivo(idEvaluacion, entEmpleado.noColaborador, idGuia);
            header = insertarDatosEncabezadoPlantilla(entEmpleado, header, folioCuestionario);
            descargaPlantillaEnPdf(header, cuerpoDePaginaHtml.ToString(), nombreArchivo, footerHtml, rutaLogoCompania);
        }


        /// <summary>
        /// Llena las secciones de la plantilla 1
        /// </summary>
        /// <param name="idGuia">Identificador de la guia.</param>
        /// <param name="seccionHtml">string que contiene el html de las secciones</param>
        /// <param name="listaDeRespuestasPorGuia">Lista de respuestas</param>
        /// <param name="preguntasHtml">string que contiene el html de las preguntas</param>
        /// <param name="estiloSeleccionado">string html estilo seleccionado.</param>
        /// <param name="estiloNoSeleccionado">string html estilo no seleccionado.</param>
        /// <returns></returns>
        private StringBuilder llenaSeccionesPlantillaGuia1(int idGuia, string seccionHtml, List<EntRespuestasGuias> listaDeRespuestasPorGuia,
            string preguntasHtml, string estiloSeleccionado, string estiloNoSeleccionado)
        {
            List<EntSeccion> listaSecciones = busNom035.obtenerSeccionesPorGuia(idGuia);
            string htmlsecciones = "";
            string htmlRespuestas;
            StringBuilder preguntasRespuestasBuilder = new StringBuilder();
            StringBuilder seccionesCompletasBuilder = new StringBuilder();
            int countsecciones = busIdentificacion.obtenerSeccionesPorGuia(idGuia);
            int numeroPregunta = 1;
            for (int x = 1; x <= countsecciones; x++)
            {
                numeroPregunta = 1;
                htmlsecciones = seccionHtml;
                htmlsecciones = replaceTituloSeccionGuia1(listaSecciones, htmlsecciones, x);
                foreach (EntRespuestasGuias respuesta in listaDeRespuestasPorGuia)
                {
                    if (respuesta.Seccion == x)
                    {
                        htmlRespuestas = preguntasHtml;
                        if (respuesta.NoPregunta == 0)
                        {

                            htmlsecciones = htmlsecciones.Replace(CONSTANT_PARAMETRO_SECCION_1_PREGUNTA_0, respuesta.Pregunta);
                        }
                        else {
                          
                            htmlsecciones = htmlsecciones.Replace(CONSTANT_PARAMETRO_SECCION_1_PREGUNTA_0, "");
                            htmlRespuestas = validaRespuestasGuia1(respuesta, htmlsecciones, estiloSeleccionado, estiloNoSeleccionado, htmlRespuestas, numeroPregunta);
                            preguntasRespuestasBuilder.Append(htmlRespuestas);
                            numeroPregunta++;
                        }
                       
                    }
                }

                if (preguntasRespuestasBuilder.ToString().Length > 0)
                {
                    htmlsecciones = htmlsecciones.Replace(CONSTANT_PARAMETRO_PREGUNTAS_RESPUESTAS, preguntasRespuestasBuilder.ToString());
                    preguntasRespuestasBuilder.Clear();
                    seccionesCompletasBuilder.Append(htmlsecciones);
                }

            }
            return seccionesCompletasBuilder;

        }

        /// <summary>
        /// Valida las respuestas de la guia 1.
        /// </summary>
        /// <param name="respuesta">EntRespuestasGuias</param>
        /// <param name="htmlsecciones">string que contiene el html para insertar secciones.</param>
        /// <param name="estiloSeleccionado">string html estilo seleccionado.</param>
        /// <param name="estiloNoSeleccionado">string html estilo no seleccionado.</param>
        /// <param name="htmlRespuestas">string html que contiene las respuestas.</param>
        /// <returns></returns>
        private string validaRespuestasGuia1(EntRespuestasGuias respuesta, string htmlsecciones,
            string estiloSeleccionado, string estiloNoSeleccionado, string htmlRespuestas, int numeroPregunta)
        {
            string pregunta = numeroPregunta + ".- " + respuesta.Pregunta;
            htmlRespuestas = htmlRespuestas.Replace(CONSTANT_PARAMETRO_PREGUNTA, pregunta);
            if ("Sí".Equals(respuesta.Respuesta))
            {
                htmlRespuestas = htmlRespuestas.Replace(CONSTANT_PARAMETRO_RESPUESTA_SI, estiloSeleccionado);
                htmlRespuestas = htmlRespuestas.Replace(CONSTANT_PARAMETRO_RESPUESTA_NO, estiloNoSeleccionado);
            }
            else if ("NO".Equals(respuesta.Respuesta))
            {
                htmlRespuestas = htmlRespuestas.Replace(CONSTANT_PARAMETRO_RESPUESTA_SI, estiloNoSeleccionado);
                htmlRespuestas = htmlRespuestas.Replace(CONSTANT_PARAMETRO_RESPUESTA_NO, estiloSeleccionado);
            }
            else {
                htmlRespuestas = htmlRespuestas.Replace(CONSTANT_PARAMETRO_RESPUESTA_SI, estiloNoSeleccionado);
                htmlRespuestas = htmlRespuestas.Replace(CONSTANT_PARAMETRO_RESPUESTA_NO, estiloNoSeleccionado);
            }


            return htmlRespuestas;

        }

        /// <summary>
        /// Reemplaza los titulos de la guia 1.
        /// </summary>
        /// <param name="listaSecciones"> Lista de secciones.</param>
        /// <param name="htmlsecciones">string que contiene el html para insertar secciones.</param>
        /// <param name="x"> variable desde un ciclo</param>
        /// <returns></returns>
        private string replaceTituloSeccionGuia1(List<EntSeccion> listaSecciones, string htmlsecciones, int x)
        {
            EntSeccion entSeccion = listaSecciones.Find(e => e.claveSeccion == x);
            string tituloSeccion = obtenerTituloSeccionGuia1(x, entSeccion.desc);
            htmlsecciones = htmlsecciones.Replace(CONSTANT_PARAMETRO_TITULO_SECCION, tituloSeccion);
            return htmlsecciones;
        }

        private string obtenerTituloSeccionGuia1(int numeroSeccion, string descSeccion) {

            string numero = "";
            switch (numeroSeccion) {
                case 1:
                    numero = "I.- ";
                    break;
                case 2:
                    numero = "II.- ";
                    break;
                case 3:
                    numero = "III.- ";
                    break;
                case 4:
                    numero = "IV.- ";
                    break;
            }

            return numero+ descSeccion;
        }

        /// <summary>
        /// Inserta los datos del encabezado de la plantilla.
        /// </summary>
        /// <param name="entEmpleado">Datos del empleado</param>
        /// <param name="plantillaHtmlGuia">Texto html de la plantilla</param>
        /// <param name="folioCuestionario">Folio del cuestionario</param>
        /// <returns>La plantilla con nuevos datos</returns>
        private string insertarDatosEncabezadoPlantilla(EntEmpleado entEmpleado, string plantillaHtmlGuia, string folioCuestionario)
        {
            string fechaActual = DateTime.Now.ToString("dd/MM/yyyy");
            string horaActual = DateTime.Now.ToString("HH:mm");
            string[] datosEncabezado = { CONSTANT_FOLIO_PLANTILLA, CONSTANT_NOMBRE_EMPLEADO_PLANTILLA, CONSTANT_NUMERO_EMPLEADO_PLANTILLA, CONSTANT_FECHA_ACTUAL_PLANTILLA, CONSTANT_HORA_ACTUAL_PLANTILLA };

            if (entEmpleado.envio != null && entEmpleado.envio.fechaHoraResolucion != null)
            {
                fechaActual = entEmpleado.envio.fechaHoraResolucion.ToString("dd/MM/yyyy");
                horaActual = entEmpleado.envio.fechaHoraResolucion.ToString("HH:mm");
            }

            try
            {
                foreach (string parametro in datosEncabezado)
                {
                    switch (parametro)
                    {
                        case CONSTANT_FOLIO_PLANTILLA:
                            plantillaHtmlGuia = plantillaHtmlGuia.Replace(parametro, folioCuestionario);
                            break;
                        case CONSTANT_NOMBRE_EMPLEADO_PLANTILLA:
                            plantillaHtmlGuia = plantillaHtmlGuia.Replace(parametro, entEmpleado.NombreCompletoEmpleado);
                            break;
                        case CONSTANT_NUMERO_EMPLEADO_PLANTILLA:
                            plantillaHtmlGuia = plantillaHtmlGuia.Replace(parametro, entEmpleado.NoColaborador);
                            break;
                        case CONSTANT_FECHA_ACTUAL_PLANTILLA:
                            plantillaHtmlGuia = plantillaHtmlGuia.Replace(parametro, fechaActual);
                            break;
                        case CONSTANT_HORA_ACTUAL_PLANTILLA:
                            plantillaHtmlGuia = plantillaHtmlGuia.Replace(parametro, horaActual);
                            break;
                    }
                }
            }
            catch (Exception e)
            {
                log.Error(e);
                throw new ApplicationException(e.Message);

            }

            return plantillaHtmlGuia;
        }


        /// <summary>
        /// Inserta los datos de plantilla guia2 y 3.
        /// </summary>
        /// <param name="listaDeRespuestasPorGuia">Respuestas contestadas.</param>
        /// <param name="idGuia">Identificador de la guia.</param>
        /// <param name="entEmpleado"> Datos del empleado.</param>
        /// <param name="folioCuestionario">folio del cuestionario</param>
        /// <param name="idEvaluacion">Identificador del evaluación.</param>
        private void insertaDatosPlantillaGuia2(List<EntRespuestasGuias> listaDeRespuestasPorGuia, int idGuia, EntEmpleado entEmpleado, string folioCuestionario, int idEvaluacion)
        {

            List<EntCatNom035> parametrosPlantilla = obtenerPlantillaPorGuia(idGuia);

            string header = obtenerParametrosPorClave(parametrosPlantilla, CONSTANT_PARAMETRO_HEADER);
            string cuerpoDePaginaHtml = obtenerParametrosPorClave(parametrosPlantilla, CONSTANT_PARAMETRO_BODY_PAGE);
            string estiloSeleccionado = obtenerParametrosPorClave(parametrosPlantilla, CONSTANT_PARAMETRO_ESTILO_SELECCIONADO);
            string estiloNoeleccionado = obtenerParametrosPorClave(parametrosPlantilla, CONSTANT_PARAMETRO_ESTILO_NO_SELECCIONADO);
            string seccionHtml = obtenerParametrosPorClave(parametrosPlantilla, CONSTANT_PARAMETRO_SECCION_2_3);
            string preguntasHtml = obtenerParametrosPorClave(parametrosPlantilla, CONSTANT_PARAMETRO_PREGUNTAS_2_3);
            string preguntasHtmlSiNo = obtenerParametrosPorClave(parametrosPlantilla, CONSTANT_PARAMETRO_PREGUNTAS_SI_NO);
            string opcionesHtml = obtenerParametrosPorClave(parametrosPlantilla, CONSTANT_PARAMETRO_OPCIONES_2_3);
            string footerHtml = obtenerParametrosPorClave(parametrosPlantilla, CONSTANT_PARAMETRO_FOOTER);
            string rutaLogoCompania = obtenerParametrosPorClave(parametrosPlantilla, CONSTANT_PARAMETRO_LOGO_PLATAFORMA);


            List<EntSeccion> listaSecciones = busNom035.obtenerSeccionesPorGuia(idGuia);

            StringBuilder seccionesBuilder = llenaPlantilla(idGuia, listaDeRespuestasPorGuia, listaSecciones, preguntasHtml,
                seccionHtml, preguntasHtmlSiNo, opcionesHtml, estiloSeleccionado, estiloNoeleccionado);


            string titulo = obtenerTituloCuestionario(parametrosPlantilla, idGuia);
            cuerpoDePaginaHtml = cuerpoDePaginaHtml.Replace(CONSTANT_PARAMETRO_TITULO_CUESTIONARIO, titulo);
            cuerpoDePaginaHtml = cuerpoDePaginaHtml.Replace(CONSTANT_PARAMETRO_SECCIONES_COMPLETAS, seccionesBuilder.ToString());

            string nombreArchivo = generarNombreArchivo(idEvaluacion, entEmpleado.noColaborador, idGuia);
            header = insertarDatosEncabezadoPlantilla(entEmpleado, header, folioCuestionario);
            descargaPlantillaEnPdf(header, cuerpoDePaginaHtml.ToString(), nombreArchivo, footerHtml, rutaLogoCompania);
        }

        /// <summary>
        /// Obtiene el titulo de la Guia.
        /// </summary>
        /// <param name="parametrosPlantilla"> Lista de parametros</param>
        /// <param name="idGuia">Identificador de la Guia.</param>
        /// <returns></returns>
        private string obtenerTituloCuestionario(List<EntCatNom035> parametrosPlantilla, int idGuia)
        {
            string titulo;
            switch (idGuia)
            {
                case 1:
                    titulo = obtenerParametrosPorClave(parametrosPlantilla, CONSTANT_TITULO_GUIA_1);
                    break;
                case 2:
                    titulo = obtenerParametrosPorClave(parametrosPlantilla, CONSTANT_TITULO_GUIA_2);
                    break;
                case 3:
                    titulo = obtenerParametrosPorClave(parametrosPlantilla, CONSTANT_TITULO_GUIA_3);
                    break;
                default:
                    titulo = "";
                    break;
            }
            return titulo;
        }


        /// <summary>
        /// Obtiene un string de acuerdo a la clave dentro de una lista EntCatNom035
        /// </summary>
        /// <param name="parametrosPlantilla">Lista de parametros</param>
        /// <param name="clave">palabra clave.</param>
        /// <returns></returns>
        private string obtenerParametrosPorClave(List<EntCatNom035> parametrosPlantilla, string clave)
        {
            EntCatNom035 entCatNom035 = parametrosPlantilla.Find(x => x.clave == clave);
            return entCatNom035 != null && entCatNom035.valor != null ? entCatNom035.valor : "";
        }
        /// <summary>
        /// Llena todo el cuerpo de la plantilla
        /// </summary>
        /// <param name="idGuia">Identificador de la guia.</param>
        /// <param name="listaDeRespuestasPorGuia">Lista de respuestas.</param>
        /// <param name="listaSecciones">Lista de secciones.</param>
        /// <param name="preguntasHtml">string que contiene el html para insertar preguntas.</param>
        /// <param name="seccionHtml">string que contiene el html para insertar secciones.</param>
        /// <param name="preguntasHtmlSiNo">string que contiene el html para insertar preguntas si y no.</param>
        /// <param name="opcionesHtml">string que contiene el html para insertar opciones</param>
        /// <param name="estiloSeleccionado">string html estilo seleccionado.</param>
        /// <param name="estiloNoeleccionado">string html estilo no seleccionado.</param>
        /// <returns></returns>
        private StringBuilder llenaPlantilla(int idGuia, List<EntRespuestasGuias> listaDeRespuestasPorGuia, List<EntSeccion> listaSecciones,
            string preguntasHtml, string seccionHtml, string preguntasHtmlSiNo, string opcionesHtml, string estiloSeleccionado, string estiloNoeleccionado)
        {
            StringBuilder seccionesBuilder = new StringBuilder();
            int countSecciones = busIdentificacion.obtenerSeccionesPorGuia(idGuia);
            StringBuilder preguntasBuilder = new StringBuilder();

            string htmlsecciones = "";
            string htmlRespuestas;

            for (int x = 1; x <= countSecciones; x++)
            {
                foreach (EntRespuestasGuias respuesta in listaDeRespuestasPorGuia)
                {
                    if (respuesta.Seccion == x)
                    {
                        htmlRespuestas = preguntasHtml;
                        htmlsecciones = seccionHtml;
                        htmlsecciones = replaceTitulosSeccion(idGuia, respuesta, listaSecciones, htmlsecciones);

                        htmlRespuestas = replacePreguntas(htmlRespuestas,respuesta,idGuia);

                        if (respuesta.NoPregunta == 0)
                        {
                            htmlsecciones = validaPreguntasCero(respuesta, htmlRespuestas, preguntasHtmlSiNo, opcionesHtml, estiloSeleccionado, estiloNoeleccionado, htmlsecciones);
                            seccionesBuilder.Append(htmlsecciones);

                        }
                        else
                        {
                            htmlRespuestas = validaRespuestasGuias(respuesta, opcionesHtml, estiloSeleccionado, estiloNoeleccionado, htmlRespuestas);
                            preguntasBuilder.Append(htmlRespuestas);
                        }
                    }
                }

                if (preguntasBuilder.ToString().Length > 0)
                {
                    htmlsecciones = htmlsecciones.Replace(CONSTANT_PARAMETRO_PREGUNTAS_RESPUESTAS, preguntasBuilder.ToString());
                    preguntasBuilder.Clear();
                    seccionesBuilder.Append(htmlsecciones);
                }
            }

            return seccionesBuilder;

        }

        /// <summary>
        /// Reeemplaza las preguntas de cada sección.
        /// </summary>
        /// <param name="htmlRespuestas">string que contiene el html para insertar respuestas. </param>
        /// <param name="respuesta">EntRespuestasGuias</param>
        /// <param name="idGuia">Identificador de la guia.</param>
        /// <returns></returns>
        private string replacePreguntas(string htmlRespuestas, EntRespuestasGuias respuesta, int idGuia) {

            if (respuesta.NoPregunta == 0) {

                htmlRespuestas = htmlRespuestas.Replace(CONSTANT_PARAMETRO_PREGUNTA, respuesta.Pregunta);
            }
            else if (respuesta.NoPregunta == 32 && idGuia == 2)
            {
                htmlRespuestas = htmlRespuestas.Replace(CONSTANT_PARAMETRO_PREGUNTA, "<br>" + respuesta.NoPregunta + ".- " + respuesta.Pregunta);
            }
            else if (respuesta.NoPregunta == 45 && idGuia == 2)
            {
                htmlRespuestas = htmlRespuestas.Replace(CONSTANT_PARAMETRO_PREGUNTA, "<br>" + respuesta.NoPregunta + ".- " + respuesta.Pregunta);
            }
            else if (respuesta.NoPregunta == 14 && idGuia == 3)
            {
                htmlRespuestas = htmlRespuestas.Replace(CONSTANT_PARAMETRO_PREGUNTA, "<br><br>" + respuesta.NoPregunta + ".- " + respuesta.Pregunta);
            }
            else if (respuesta.NoPregunta == 46 && idGuia == 3)
            {
                htmlRespuestas = htmlRespuestas.Replace(CONSTANT_PARAMETRO_PREGUNTA, "<br>" + respuesta.NoPregunta + ".- " + respuesta.Pregunta);
            }
            else if (respuesta.NoPregunta == 63 && idGuia == 3)
            {
                htmlRespuestas = htmlRespuestas.Replace(CONSTANT_PARAMETRO_PREGUNTA, "<br>" + respuesta.NoPregunta + ".- " + respuesta.Pregunta);
            }
            else {
                htmlRespuestas = htmlRespuestas.Replace(CONSTANT_PARAMETRO_PREGUNTA, respuesta.NoPregunta + ".- " + respuesta.Pregunta);
            }          

            return htmlRespuestas;
        }

        /// <summary>
        /// Reemplaza los titulos de cada sección.
        /// </summary>
        /// <param name="listaSecciones">Lista de secciones.</param>
        /// <param name="respuesta">EntRespuestasGuias</param>
        /// <param name="idGuia">Identificador de la guia.</param>
        /// <returns></returns>
        private string obtenerTituloSeccion(List<EntSeccion> listaSecciones, EntRespuestasGuias respuesta, int idGuia)
        {

            string tituloSeccion = "";

            if (idGuia == 2 && respuesta.Seccion == 7 && respuesta.NoPregunta >= 41)
            {
                tituloSeccion = TITULO_SIGUIENTE;
            }
            else if (idGuia == 2 && respuesta.Seccion == 8 && respuesta.NoPregunta >= 44)
            {
                tituloSeccion = TITULO_FINAL;
            }
            else if (idGuia == 3 && respuesta.Seccion == 13 && respuesta.NoPregunta >= 65)
            {
                tituloSeccion = TITULO_SIGUIENTE;
            }
            else if (idGuia == 3 && respuesta.Seccion == 14 && respuesta.NoPregunta >= 69)
            {
                tituloSeccion = TITULO_FINAL;
            }
            else
            {
                EntSeccion entSeccion = listaSecciones.Find(x => x.claveSeccion == respuesta.Seccion);
                tituloSeccion = entSeccion.desc;
            }
            return "<br>" + tituloSeccion;
        }

        /// <summary>
        /// Valida las preguntas determinantes con numero 0
        /// </summary>
        /// <param name="respuesta">EntRespuestasGuias</param>
        /// <param name="htmlRespuestas">string que contiene el html para insertar respuestas. </param>
        /// <param name="preguntasHtmlSiNo">string que contiene el html para insertar las respuestas si y no</param>
        /// <param name="opcionesHtml">string que contiene el html para insertar opciones</param>
        /// <param name="estiloSeleccionado">string html estilo seleccionado.</param>
        /// <param name="estiloNoeleccionado">string html estilo no seleccionado.</param>
        /// <param name="htmlsecciones"></param>
        /// <returns></returns>
        private string validaPreguntasCero(EntRespuestasGuias respuesta, string htmlRespuestas, string preguntasHtmlSiNo,
                string opcionesHtml, string estiloSeleccionado, string estiloNoeleccionado, string htmlsecciones)
        {

            string opciones;
            htmlRespuestas = preguntasHtmlSiNo;
            htmlRespuestas = htmlRespuestas.Replace(CONSTANT_PARAMETRO_PREGUNTA, respuesta.NoPregunta == 0 ? respuesta.Pregunta : respuesta.NoPregunta + ".- " + respuesta.Pregunta);
            switch (respuesta.Respuesta)
            {
                case "Sí":
                    opciones = llenaOpcionesPorPreguntaCero(opcionesHtml, 1, estiloSeleccionado, estiloNoeleccionado);
                    break;
                case "NO":
                    opciones = llenaOpcionesPorPreguntaCero(opcionesHtml, 2, estiloSeleccionado, estiloNoeleccionado);
                    break;
                default:
                    opciones = llenaOpcionesPorPreguntaCero(opcionesHtml, 0, estiloSeleccionado, estiloNoeleccionado);
                    break;
            }
            htmlRespuestas = htmlRespuestas.Replace(CONSTANT_PARAMETRO_OPCION_PREGUNTA, opciones);
            htmlsecciones = htmlsecciones.Replace(CONSTANT_PARAMETRO_PREGUNTAS_RESPUESTAS, htmlRespuestas);



            return htmlsecciones;
        }

        /// <summary>
        /// Valida las respuestas elegidas de cada guía.
        /// </summary>
        /// <param name="respuesta">EntRespuestasGuias</param>
        /// <param name="opcionesHtml">string que contiene el html para insertar opciones</param>
        /// <param name="estiloSeleccionado">string html estilo seleccionado.</param>
        /// <param name="estiloNoeleccionado">string html estilo no seleccionado.</param>
        /// <param name="htmlRespuestas">string que contiene el html para insertar respuestas.</param>
        /// <returns></returns>
        private string validaRespuestasGuias(EntRespuestasGuias respuesta, string opcionesHtml, string estiloSeleccionado, string estiloNoeleccionado,
            string htmlRespuestas)
        {
            string opciones;
            switch (respuesta.Respuesta)
            {

                case CONSTANT_OPCION_SIEMPRE:
                    opciones = llenaOpcionesPorPregunta(opcionesHtml, 1, estiloSeleccionado, estiloNoeleccionado);
                    break;
                case CONSTANT_OPCION_CASI_SIEMPRE:
                    opciones = llenaOpcionesPorPregunta(opcionesHtml, 2, estiloSeleccionado, estiloNoeleccionado);
                    break;
                case CONSTANT_OPCION_ALGUNAS_VECES:
                    opciones = llenaOpcionesPorPregunta(opcionesHtml, 3, estiloSeleccionado, estiloNoeleccionado);
                    break;
                case CONSTANT_OPCION_CASI_NUNCA:
                    opciones = llenaOpcionesPorPregunta(opcionesHtml, 4, estiloSeleccionado, estiloNoeleccionado);
                    break;
                case CONSTANT_OPCION_NUNCA:
                    opciones = llenaOpcionesPorPregunta(opcionesHtml, 5, estiloSeleccionado, estiloNoeleccionado);
                    break;

                default:
                    opciones = llenaOpcionesPorPregunta(opcionesHtml, 0, estiloSeleccionado, estiloNoeleccionado);
                    break;
            }

            htmlRespuestas = htmlRespuestas.Replace(CONSTANT_PARAMETRO_OPCION_PREGUNTA, opciones);

            return htmlRespuestas;
        }


        /// <summary>
        /// Reemplaza los titulos de cada sección.
        /// </summary>
        /// <param name="idGuia">identificador de la Guia</param>
        /// <param name="respuesta"> EntRespuestasGuias </param>
        /// <param name="listaSecciones">lista de secciones por guia.</param>
        /// <param name="htmlsecciones">string contiene el html para insertar secciones.</param>
        /// <returns></returns>
        private string replaceTitulosSeccion(int idGuia, EntRespuestasGuias respuesta, List<EntSeccion> listaSecciones, string htmlsecciones)
        {
            string tituloSeccion = "";

            if (idGuia == 2 && respuesta.Seccion == 8 && respuesta.NoPregunta == 0)
            {
                htmlsecciones = htmlsecciones.Replace(CONSTANT_PARAMETRO_TITULO_SECCION, "");

            }
            else if (idGuia == 3 && respuesta.Seccion == 14 && respuesta.NoPregunta == 0)
            {
                htmlsecciones = htmlsecciones.Replace(CONSTANT_PARAMETRO_TITULO_SECCION, "");
            }
            else {
                tituloSeccion = obtenerTituloSeccion(listaSecciones, respuesta, idGuia);
                htmlsecciones = htmlsecciones.Replace(CONSTANT_PARAMETRO_TITULO_SECCION, tituloSeccion);
            }

            return htmlsecciones;
        }


        /// <summary>
        /// Válida las opciones de las preguntas.
        /// </summary>
        /// <param name="htmlOpciones"> string html opciones.</param>
        /// <param name="opcionSeleccionada">1 = Siempre, 2= Casi siempre,3= algunas veces, 4=casi nunca, 5=nunca</param>
        /// <param name="estiloSeleccionado">string html estilo seleccionado.</param>
        /// <param name="estiloNoSeleccionado">string html estilo no seleccionado.</param>
        /// <returns></returns>
        private string llenaOpcionesPorPregunta(string htmlOpciones, int opcionSeleccionada, string estiloSeleccionado, string estiloNoSeleccionado)
        {
            string[] titulosOpciones = {CONSTANT_OPCION_SIEMPRE,CONSTANT_OPCION_CASI_SIEMPRE,
                CONSTANT_OPCION_ALGUNAS_VECES,CONSTANT_OPCION_CASI_NUNCA,CONSTANT_OPCION_NUNCA };
            StringBuilder cargaOpciones = new StringBuilder();
            string opcion;
            for (int x = 1; x <= 5; x++)
            {
                opcion = htmlOpciones;
                opcion = opcion.Replace(CONSTANT_PARAMETRO_OPCION, titulosOpciones[x - 1]);
                if (opcionSeleccionada == x)
                {
                    opcion = opcion.Replace(CONSTANT_PARAMETRO_DIV_SELECCION, estiloSeleccionado);
                }
                else {
                    opcion = opcion.Replace(CONSTANT_PARAMETRO_DIV_SELECCION, estiloNoSeleccionado);
                }
                cargaOpciones.Append(opcion);
            }
            return cargaOpciones.ToString();
        }


        /// <summary>
        /// Valida las preguntas con opciones de si y no.
        /// </summary>
        /// <param name="htmlOpciones"> string html opciones.</param>
        /// <param name="opcionSeleccionada"> 1 = sí, no = 2.</param>
        /// <param name="estiloSeleccionado">string html estilo seleccionado.</param>
        /// <param name="estiloNoSeleccionado">string html estilo no seleccionado.</param>
        /// <returns></returns>
        private string llenaOpcionesPorPreguntaCero(string htmlOpciones, int opcionSeleccionada, string estiloSeleccionado, string estiloNoSeleccionado)
        {
            string[] titulosOpciones = { "Sí", "NO" };
            StringBuilder cargaOpciones = new StringBuilder();
            string opcion;
            for (int x = 1; x <= 2; x++)
            {
                opcion = htmlOpciones;
                opcion = opcion.Replace(CONSTANT_PARAMETRO_OPCION, titulosOpciones[x - 1]);
                if (opcionSeleccionada == x)
                {
                    opcion = opcion.Replace(CONSTANT_PARAMETRO_DIV_SELECCION, estiloSeleccionado);
                }
                else {
                    opcion = opcion.Replace(CONSTANT_PARAMETRO_DIV_SELECCION, estiloNoSeleccionado);
                }
                cargaOpciones.Append(opcion);
            }
            return cargaOpciones.ToString();
        }

        /// <summary>
        /// Configura las opciones del PDF para renderizar un html.
        /// </summary>
        /// <param name="header"> html del header.</param>
        /// <param name="plantillaHtmlGuia"> html de las preguntas</param>
        /// <param name="nombreArchivo"> nombre del archivo</param>
        private void descargaPlantillaEnPdf(string header, string plantillaHtmlGuia, string nombreArchivo, string fooHtml, string rutaLogoCompania)
        {
            try
            {            
                HtmlToPdf converter = new HtmlToPdf();
                converter = obtenerConfiguracionDePagina(converter);
                converter = obtenerConfiguracionHeader(converter, header, rutaLogoCompania);
                converter = obtenerConfiguracionFooter(converter, fooHtml);
               
                PdfDocument doc = converter.ConvertHtmlString(plantillaHtmlGuia, "");

                byte[] pdfBytes = doc.Save();
                Response.ClearContent();
                Response.ContentType = "application/pdf";
                Response.AddHeader("Content-Disposition", "inline; filename=" + nombreArchivo);
                Response.BinaryWrite(pdfBytes);
                doc.Close();

            }
            catch (Exception e)
            {
                log.Error(e);
                throw new ApplicationException(e.Message);
            }
        }

        private HtmlToPdf obtenerConfiguracionDePagina(HtmlToPdf converter)
        {
            PdfPageSize psize = PdfPageSize.Letter;
            converter.Options.PdfPageSize = psize;
            converter.Options.PdfPageOrientation = PdfPageOrientation.Portrait;
            converter.Options.MarginTop = 5;
            converter.Options.AutoFitHeight = HtmlToPdfPageFitMode.NoAdjustment;

            return converter;
        }

        private HtmlToPdf obtenerConfiguracionHeader(HtmlToPdf converter, string header, string rutaLogoCompania)
        {
            converter.Options.DisplayHeader = true;
            converter.Header.DisplayOnFirstPage = true;
            converter.Header.Height = 65;

            PdfHtmlSection headerHtml = new PdfHtmlSection(header, "");
            headerHtml.AutoFitHeight = HtmlToPdfPageFitMode.AutoFit;     
            
            PdfImageSection logoEmpresaCliente = configurarImagenEmpresarial();
            PdfImageSection logoPlataforma = configurarLogoPlataforma(rutaLogoCompania);

            converter.Header.Add(headerHtml);
            if (logoEmpresaCliente != null ) {
                converter.Header.Add(logoEmpresaCliente);
            }         
            converter.Header.Add(logoPlataforma);
            return converter;
        }

        private PdfImageSection configurarLogoPlataforma(string rutaLogoCompania) {
            string imgFile = Server.MapPath(rutaLogoCompania);
            Image img = Image.FromFile(imgFile);
            return new PdfImageSection(375, 4, 80, 40, img);
        }
        private PdfImageSection configurarImagenEmpresarial() {
            PdfImageSection logoEmpresaCliente = null;
            HttpRequest requestParams = HttpContext.Current.Request;
            int idEmpresa = obtenerEnteroPorParametro(PARAMETRO_ID_EMPRESA, requestParams);
            byte[] logoEmpresa = busIdentificacion.obtenerLogoEmpresa(idEmpresa);

            if (logoEmpresa != null && logoEmpresa.Length > 0) {
                Stream stream = new MemoryStream(logoEmpresa);
                Image imageObj = Image.FromStream(stream);
                if (imageObj.Width == imageObj.Height)
                {
                    logoEmpresaCliente = new PdfImageSection(100, 10, 45, imageObj);
                }
                else if (imageObj.Width > imageObj.Height)
                {
                    logoEmpresaCliente = new PdfImageSection(100, 10, 90, imageObj);
                }
                else if (imageObj.Height > imageObj.Width)
                {
                    logoEmpresaCliente = new PdfImageSection(100, 10, 35, imageObj);
                }
            }
            

            return logoEmpresaCliente;
        }

        private HtmlToPdf obtenerConfiguracionFooter(HtmlToPdf converter, string footer)
        {
            PdfHtmlSection footerHtml = new PdfHtmlSection(footer, "");
            footerHtml.AutoFitHeight = HtmlToPdfPageFitMode.AutoFit;
            converter.Options.DisplayFooter = true;
            converter.Footer.Height = 40;
            converter.Footer.DisplayOnFirstPage = true;
           
            PdfTextSection text = new PdfTextSection(540, 4,
                "{page_number}/{total_pages}", new System.Drawing.Font("Arial", 12));
            text.ForeColor = System.Drawing.Color.Gray;
            converter.Footer.Add(footerHtml);
            converter.Footer.Add(text);

            return converter;
        }


    }

}