using System.Web.Services;
using com.inssoftmx.Entity;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using com.inssoftmx.Business;
using com.inssoftmx.Utils;
using System;
using System.Text;
using System.Threading;
using System.Configuration;

namespace ADHAdmin.Servicios
{
    /// <summary>
    /// Permite interactuar con funcionalidades requeridas para la NOM035.
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class ServiceNom035 : ServiceCatNom035
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        /// <summary>
        /// Constante ENVIO_CUESTIONARIO.
        /// </summary>
        private static readonly string ENVIO_CUESTIONARIO = "Envio cuestionario";

        /// <summary>
        /// declaracion de variable del bus de centro de trabajo
        /// </summary>
        private BusCentroDeTrabajo busCentroTrabajo;

        /* Plantilla de envio de cuestionario. */
        EntCatNom035 plantillaEnvioCuestionario;

        /* Datos del envio de cuestionario. */
        EntCatNom035 jsonEnvioCuestionario;

        /// <summary>
        /// Metodo que realiza el envio de la evaluacion con base al tipo de envio.
        /// 1.- Primera vez
        /// 2.- Nuevo ingreso
        /// 3.- Seguimiento
        /// </summary>
        /// <param name="idEmpresa">Indentificador de la empresa.</param>
        /// <param name="idCentroDeTrabajo">Identificador del centro de trabajo.</param>
        /// <param name="tipoEnvio">Identificador del tipo de envio</param>
        /// <param name="empleados">Conjunto de identificadores de empleados.</param>
        [WebMethod(EnableSession = true)]
        public void enviarEvaluacion(int idEmpresa, int idCentroDeTrabajo, int tipoEnvio, List<int> empleados)
        {
            bool esInstanciaSindicato = new MasterService().esInstanciaSindicato();

            if (esInstanciaSindicato)
            {
                enviarEvaluacionesSindicato(idEmpresa, idCentroDeTrabajo, tipoEnvio, empleados);

            }
            else {
                enviarEvaluacionEmpresa(idEmpresa, idCentroDeTrabajo, tipoEnvio, empleados);
            }

        }

        private void enviarEvaluacionesSindicato(int idEmpresa, int idCentroDeTrabajo, int tipoEnvio, List<int> empleados)
        {

            switch (tipoEnvio)
            {
                case 1:
                    if (idEmpresa > 0)
                    {

                        List<EntEvaluacion> evaluaciones = crearEvaluacionSindicato(idEmpresa, idCentroDeTrabajo);
                        foreach (EntEvaluacion evaluacion in evaluaciones)
                        {
                            empleados = busNom035.obtenerEmpleadosPrimeraVezTodosSindicato(evaluacion.idEmpresa, evaluacion.idCentroDeTrabajo);
                            if (empleados != null && empleados.Count > 0)
                            {
                                enviarEvaluacionPorEmpleado(empleados, evaluacion);
                            }
                        }

                    }
                    break;
                case 2:
                    if (idEmpresa > 0 && empleados == null || idEmpresa > 0 && empleados.Count == 0)
                    {

                        empleados = busNom035.obtenerEmpleadosNuevoIngresoTodosSindicato(idEmpresa, idCentroDeTrabajo);
                    }
                    enviarNuevoIngresoPorEmpleado(idEmpresa, idCentroDeTrabajo, empleados);

                    break;

            }
        }

        private void enviarNuevoIngresoPorEmpleado(int idEmpresa, int idCentroDeTrabajo, List<int> listaEmpleados)
        {

            EntEmpleado empleado = null;
            EntEvaluacion evaluacion = null;


            if (idEmpresa > 0 && idCentroDeTrabajo > 0)
            {
                evaluacion = busNom035.obtenerEvaluacionEnCurso(idEmpresa, idCentroDeTrabajo);
                if (listaEmpleados != null && listaEmpleados.Count > 0 && evaluacion != null && evaluacion.idEvaluacion > 0)
                {

                    enviarEvaluacionPorEmpleado(listaEmpleados, evaluacion);

                }
            }
            else {
                foreach (int idEmpleado in listaEmpleados)
                {

                    empleado = busNom035.obtenerInformacionEmpleadoPorId(idEmpleado);

                    if (empleado != null && empleado.IdEmpresa > 0 && empleado.idCentroDeTrabajo > 0)
                    {
                        evaluacion = busNom035.obtenerEvaluacionEnCurso(empleado.IdEmpresa, empleado.idCentroDeTrabajo);

                        registrarEvaluacionesSindicato(idEmpleado, evaluacion);
                    }

                }
            }

        }

        private void registrarEvaluacionesSindicato(int idEmpleado, EntEvaluacion evaluacion)
        {
            bool registroExitoso = false;
            if (evaluacion != null)

            {
                registroExitoso = busNom035.registrarEnvioEvaluacion(idEmpleado, evaluacion.idEvaluacion);
                if (registroExitoso)
                {
                    enviarNotificacion(idEmpleado, 1);
                }
            }
        }

        private void enviarEvaluacionEmpresa(int idEmpresa, int idCentroDeTrabajo, int tipoEnvio, List<int> empleados)
        {

            EntEvaluacion evaluacion = null;

            if (idEmpresa > 0 && idCentroDeTrabajo > 0 && tipoEnvio > 0)
            {
                switch (tipoEnvio)
                {
                    case 1:
                        empleados = busNom035.obtenerEmpleadosPrimeraVezTodos(idEmpresa, idCentroDeTrabajo);

                        evaluacion = crearEvaluacion(idEmpresa, idCentroDeTrabajo);
                        break;
                    case 2:
                        if (empleados == null || empleados.Count == 0)
                        {
                            empleados = busNom035.obtenerEmpleadosNuevoIngresoTodos(idEmpresa, idCentroDeTrabajo);
                        }

                        evaluacion = busNom035.obtenerEvaluacionEnCurso(idEmpresa, idCentroDeTrabajo);
                        break;
                    case 3:

                        break;
                    default:
                        evaluacion = busNom035.obtenerEvaluacionEnCurso(idEmpresa, idCentroDeTrabajo);
                        break;
                }

                if (empleados != null && empleados.Count > 0 && evaluacion != null && evaluacion.idEvaluacion > 0)
                {
                    if (tipoEnvio == 6)
                    {
                        enviarEvaluacionPendientePorEmpleado(empleados, evaluacion);

                    }
                    else {
                        enviarEvaluacionPorEmpleado(empleados, evaluacion);
                    }

                }
            }

        }

        /// <summary>
        /// Metodo que permite crear una evaluacion.
        /// Desactiva aquellas evaluciones activas antes de crear una nueva evaluacion,
        /// de igual forma registrar las guias de referencia a la evaluacion con base al total de empleados.
        /// </summary>
        /// <param name="idEmpresa">Indentificador de la empresa.</param>
        /// <param name="idCentroDeTrabajo">Identificador del centro de trabajo.</param>
        /// <returns>Objeto de con los datos de la evaluacion.</returns>
        private EntEvaluacion crearEvaluacion(int idEmpresa, int idCentroDeTrabajo)
        {
            EntEvaluacion evaluacion = null;

            if (idEmpresa > 0)
            {
                if (busNom035.existenEvaluacionesActivas(idEmpresa, idCentroDeTrabajo))
                {
                    busNom035.desactivarEvaluaciones(idEmpresa, idCentroDeTrabajo);
                }

                bool respuesta = busNom035.crearEvaluacion(idEmpresa, idCentroDeTrabajo);

                if (respuesta)
                {
                    evaluacion = registarGuiasPorEvaluacion(idEmpresa, idCentroDeTrabajo);
                }
            }

            return evaluacion;
        }

        /// <summary>
        /// Metodo para registrar las guias de referencia a la evaluacion con base al total de empleados.
        /// </summary>
        /// <param name="idEmpresa">Indentificador de la empresa.</param>
        /// <param name="idCentroDeTrabajo">Identificador del centro de trabajo.</param>
        /// <returns>Objeto de con los datos de la evaluacion.</returns>
        private EntEvaluacion registarGuiasPorEvaluacion(int idEmpresa, int idCentroDeTrabajo)
        {
            EntEvaluacion evaluacion = busNom035.obtenerEvaluacionEnCurso(idEmpresa, idCentroDeTrabajo);

            if (evaluacion != null && evaluacion.idEvaluacion > 0)
            {

                int totalEmpleados = busNom035.obtenerTotalEmpleadosConteo(idEmpresa, idCentroDeTrabajo);
                List<EntGuiaReferencia> guias = busNom035.obtenerGuiasReferenciaPorPoblacion(totalEmpleados);

                foreach (EntGuiaReferencia guia in guias)
                {
                    busNom035.registarGuiaReferenciaPorEvaluacion(evaluacion.idEvaluacion, guia.idGuia);
                }
            }

            return evaluacion;
        }

        /// <summary>
        /// Metodo que maneja el envio de la notificacion del cuestionario por empleado.
        /// </summary>
        /// <param name="empleados">Conjunto de identificadores de empleados.</param>
        /// <param name="evaluacion">Objeto con los datos de la evaluacion.</param>
        private void enviarEvaluacionPendientePorEmpleado(List<int> empleados, EntEvaluacion evaluacion)
        {
            if (empleados != null && empleados.Count > 0 &&
                evaluacion != null && evaluacion.idEvaluacion > 0)
            {
                foreach (int idEmpleado in empleados)
                {

                    enviarNotificacion(idEmpleado, 1);

                }
            }
        }



        /// <summary>
        /// Metodo que maneja el envio de la notificacion del cuestionario por empleado.
        /// </summary>
        /// <param name="empleados">Conjunto de identificadores de empleados.</param>
        /// <param name="evaluacion">Objeto con los datos de la evaluacion.</param>
        private void enviarEvaluacionPorEmpleado(List<int> empleados, EntEvaluacion evaluacion)
        {
            if (empleados != null && empleados.Count > 0 &&
                evaluacion != null && evaluacion.idEvaluacion > 0)
            {
                log.Debug("(EnvioCuestionario) Hora inicio: " + DateTime.Now.ToString("hh\\:mm\\:ss") + ", registros a procesar: " + empleados.Count);

                int multiplo = 0;
                int segundos = 0;
                int contadorRegistros = 0;
                int contadorRegistrosErrores = 0;
                int contadorRegistrosCorrectos = 0;

                try
                {
                    multiplo = int.Parse(ConfigurationManager.AppSettings["multiploEnvioCorreos"]);
                    segundos = int.Parse(ConfigurationManager.AppSettings["segundosEnvioCorreos"]); ;
                }
                catch (Exception ex)
                {
                    log.Error(ex.StackTrace);
                }

                foreach (int idEmpleado in empleados)
                {
                    contadorRegistros++;

                    log.Debug("(EnvioCuestionario) Registro #" + contadorRegistros + " -------------------------------------------------");

                    bool registroExitoso = busNom035.registrarEnvioEvaluacion(idEmpleado, evaluacion.idEvaluacion);

                    if (registroExitoso)
                    {
                        bool respuesta = enviarNotificacion(idEmpleado, 1);

                        if (respuesta)
                        {
                            log.Debug("(EnvioCuestionario) Se envio el correo");

                            contadorRegistrosCorrectos++;
                        }
                        else
                        {
                            log.Debug("(EnvioCuestionario) No se envio el correo");

                            contadorRegistrosErrores++;
                        }
                    }

                    if (multiplo > 0 && segundos > 0 && contadorRegistros % multiplo == 0)
                    {
                        log.Debug("(EnvioCuestionario) Se suspende proceso por: " + segundos + "s, en mutiplos de: " + multiplo);

                        Thread.Sleep(1000 * segundos);
                    }
                }

                log.Debug("(EnvioCuestionario) Hora fin: " + DateTime.Now.ToString("hh\\:mm\\:ss") + ", registros procesados: " + contadorRegistros + 
                    ", envios correctos: " + contadorRegistrosCorrectos + ", envios incorrectos: " + contadorRegistrosErrores);
            }
        }

        /// <summary>
        /// Metodo que maneja el envio de notificaciones.
        /// </summary>
        /// <param name="idEmpleado">Identificador del empleado.</param>
        /// <param name="tipoNotificacion">Identificador del tipo de notificacion.</param>
        /// <returns>True si el envio es satisfactorio, en caso contrario false.</returns>
        [WebMethod(EnableSession = true)]
        public bool enviarNotificacion(int idEmpleado, int tipoNotificacion)
        {
            bool resultado = false;
            EntInfoNotificacion info = null;
            EntEmpleado empleado = null;

            if (idEmpleado > 0 && tipoNotificacion > 0)
            {
                if (plantillaEnvioCuestionario == null)
                {
                    List<EntCatNom035> plantillas = busNom035.obtenerCatalogo(21);

                    plantillaEnvioCuestionario = plantillas.Find(item => ENVIO_CUESTIONARIO.Equals(item.clave));
                }

                if (jsonEnvioCuestionario == null)
                {
                    List<EntCatNom035> datosNotificacion = busNom035.obtenerCatalogo(22);

                    jsonEnvioCuestionario = datosNotificacion.Find(item => ENVIO_CUESTIONARIO.Equals(item.clave));
                }

                empleado = busNom035.obtenerInfoEmpleado(idEmpleado);

                if (empleado != null && empleado.Email != null && empleado.Email.Trim().Length > 0)
                {
                    switch (tipoNotificacion)
                    {
                        case 1:
                            info = JsonTo.entidad<EntInfoNotificacion>(jsonEnvioCuestionario.valor);
                            info.plantilla = (plantillaEnvioCuestionario != null ? plantillaEnvioCuestionario.valor : "");
                            info.destinatario = empleado.Email;
                            info.nombreDestinatario = empleado.NombreCompleto;
                            break;
                        case 2:
                            break;
                    }

                }
                else {
                    log.Debug("(enviarNotificacion) El empleado no cuenta con correo.(" + idEmpleado + ")");
                }
            }

            if (info != null)
            {
                resultado = UtNotificaciones.enviarCorreo(info);
            }

            return resultado;
        }


        [WebMethod(EnableSession = true)]
        public EntEnvioNotificaciones enviarNotificacionesPedientes(List<int> listaEmpleados, int tipoNotificacion)
        {
            bool resultado = false;
            EntInfoNotificacion info = null;
            EntEmpleado empleado = null;
            EntCatNom035 plantilla = null;
            EntCatNom035 jsonDatos = null;
            EntEnvioNotificaciones entEnvioNotificaciones = new EntEnvioNotificaciones();
            int correosEnviados = 0;
            int centroDeNotificaciones = 0;
            bool existeNotificacion = false;

            try
            {


                List<EntCatNom035> plantillas = busNom035.obtenerCatalogo(21);
                List<EntCatNom035> datosNotificacion = busNom035.obtenerCatalogo(22);

                foreach (int idEmpleado in listaEmpleados)
                {

                    empleado = busNom035.obtenerInfoEmpleado(idEmpleado);

                    if (empleado != null && empleado.Email != null && empleado.Email.Trim().Length > 0)
                    {
                        switch (tipoNotificacion)
                        {
                            case 1:
                                plantilla = plantillas.Find(item => ENVIO_CUESTIONARIO.Equals(item.clave));
                                jsonDatos = datosNotificacion.Find(item => ENVIO_CUESTIONARIO.Equals(item.clave));
                                info = JsonTo.entidad<EntInfoNotificacion>(jsonDatos.valor);
                                info.plantilla = (plantilla != null ? plantilla.valor : "");
                                info.destinatario = empleado.Email;
                                info.nombreDestinatario = empleado.NombreCompleto;
                                break;
                            case 2:
                                break;
                        }



                    }
                    else {

                        log.Info("(enviarNotificacion) El empleado no cuenta con correo.(" + idEmpleado + ")");
                    }


                    if (info != null)
                    {
                        resultado = UtNotificaciones.enviarCorreo(info);
                        correosEnviados = correosEnviados + (resultado ? 1 : 0);

                    }

                    existeNotificacion = busNom035.existeNotificacion(empleado.IdEmpleado, empleado.idCentroDeTrabajo);
                    centroDeNotificaciones = centroDeNotificaciones + (existeNotificacion ? 1 : 0);


                }

                entEnvioNotificaciones.correosEnviados = correosEnviados;
                entEnvioNotificaciones.notificacionesEnviadas = centroDeNotificaciones;

            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }


            return entEnvioNotificaciones;
        }


        /// <summary>
        /// Metodo que permite actualizar el progreso de la evaluacion de un empleado.
        /// </summary>
        /// <param name="claveEstatus">Identificador del estatus.</param>
        /// <param name="idEnvio">Identificador del envio de la evaluacion.</param>
        /// <returns>True si la operacion fue correcta, en caso contrario false.</returns>
        [WebMethod(EnableSession = true)]
        public bool actualizarProgresoEvaluacion(int claveEstatus, int idEnvio)
        {
            bool resultado = false;

            if (claveEstatus >= 0 && idEnvio > 0)
            {
                resultado = busNom035.actualizarProgresoEvaluacion(claveEstatus, idEnvio);
            }

            return resultado;
        }
        /// <summary>
        /// Metodo que permite actualizar la fecha de resolucion del cuestionario.
        /// </summary>
        /// <param name="fechaResolucion">Fecha de resolucion de cuestionario.</param>
        /// <param name="idEnvio">Identificador del envio de la evaluacion.</param>
        /// <returns>True si la operacion fue correcta, en caso contrario false.</returns>
        [WebMethod(EnableSession = true)]
        public bool actualizarFechaDeResolucion(int idEnvio, int idGuia)
        {
            bool resultado = false;

            if (idEnvio > 0)
            {
                resultado = busNom035.actualizarFechaDeResolucion(DateTime.Now, idEnvio);
                insertaCalificacionFinal(idEnvio, idGuia);
            }

            return resultado;
        }

        private void insertaCalificacionFinal(int idEnvio, int idGuia)
        {

            int insert = busNom035.insertarCalificacionFinal(idEnvio, idGuia);
            if (insert == 0)
            {
                log.Error("Error insertando la calificacion final.");
            }
            else {
                log.Info("La calificacion final se inserto correctamente . idEnvio:" + idEnvio + "  guia=" + idGuia);
            }

        }


        /// <summary>
        /// Metodo que recupera los datos de la evalucion del empleado.
        /// Evaluacion > Guias de referencias > Secciones > Preguntas > Opciones.
        /// </summary>
        /// <returns>Datos de la evaluacion.</returns>
        [WebMethod(EnableSession = true)]
        public EntEnvioEvaluacion obtenerCuestionarios(int idEmpleado)
        {
            EntEnvioEvaluacion datosEvaluacion = new EntEnvioEvaluacion();

            if (idEmpleado > 0)
            {
                datosEvaluacion = busNom035.obtenerEnvioEvaluacion(idEmpleado);

                if (datosEvaluacion != null)
                {
                    int idEnvio = datosEvaluacion.idEnvio;
                    EntEvaluacion evaluacion = datosEvaluacion.evaluacion;

                    List<EntGuiaReferencia> guiasRef = busNom035.obtenerGuiasPorEvaluacion(evaluacion.idEvaluacion);

                    if (guiasRef != null && guiasRef.Count > 0)
                    {
                        for (int x = 0; x < guiasRef.Count; x++)
                        {
                            int idGuia = guiasRef[x].idGuia;
                            List<EntSeccion> secciones = busNom035.obtenerSeccionesPorGuia(idGuia);

                            if (secciones != null && secciones.Count > 0)
                            {
                                for (int y = 0; y < secciones.Count; y++)
                                {
                                    int claveSeccion = secciones[y].claveSeccion;
                                    List<EntPregunta> preguntas = busNom035.obtenerPreguntasPorSeccion(idGuia, claveSeccion);

                                    if (preguntas != null && preguntas.Count > 0)
                                    {
                                        for (int z = 0; z < preguntas.Count; z++)
                                        {
                                            int idPregunta = preguntas[z].idPregunta;
                                            preguntas[z].opciones = busNom035.obtenerOpcionesPoPregunta(idPregunta);

                                            EntRespuesta existeRespuesta = busNom035.existeRespuestaPregunta(idPregunta, idEnvio);

                                            if (existeRespuesta.respuesta)
                                            {
                                                preguntas[z].idOpcionRespuesta = busNom035.obtenerOpcionPoPregunta(idPregunta, idEnvio);
                                            }
                                        }
                                    }

                                    secciones[y].seccionContestada = busNom035.seccionContestada(idEnvio, idGuia, claveSeccion);
                                    secciones[y].preguntas = preguntas;
                                }
                            }

                            guiasRef[x].secciones = secciones;
                        }
                    }

                    evaluacion.guiasRef = guiasRef;
                }
            }

            return datosEvaluacion;
        }

        /// <summary>
        /// Metodo que permite hacer el registro de la respuesta de una pregunta.
        /// Si la respuesta existe, se debe actualizar, en caso contrario se registra.
        /// </summary>
        /// <param name="idOpcion"></param>
        /// <param name="idPregunta"></param>
        /// <param name="idEnvio"></param>
        /// <returns>True si la operacion fue correcta, en caso contrario false.</returns>
        [WebMethod(EnableSession = true)]
        public EntRespuesta registrarRespuestaPregunta(int idOpcion, int idPregunta, int idEnvio)
        {
            EntRespuesta entRespuesta = new EntRespuesta();
            if (idOpcion > 0 && idEnvio > 0 && idPregunta > 0)
            {
                entRespuesta = busNom035.existeRespuestaPregunta(idPregunta, idEnvio);

                if (!entRespuesta.esExcepcion)
                {
                    if (entRespuesta.respuesta)
                    {
                        entRespuesta = busNom035.actualizarRespuestaPregunta(idOpcion, idPregunta, idEnvio);
                    }
                    else
                    {
                        entRespuesta = busNom035.registrarRespuestaPregunta(idOpcion, idPregunta, idEnvio);
                    }
                }
            }

            return entRespuesta;
        }

        [WebMethod(EnableSession = true)]
        public int borrarRespuestaPregunta(int idEnvioBorrar, int idPregunta)
        {
            return busNom035.borraPregunta(idEnvioBorrar, idPregunta);

        }

        /// <summary>
        /// Metodo que permite verificar si existe el registro de un archivo por guia.
        /// </summary>
        /// <param name="idGuia"></param>
        /// <param name="idEnvio"></param>
        /// <returns>Retorna una entidad de respuesta.</returns>
        [WebMethod(EnableSession = true)]
        public EntRespuesta existeAdjunto(int idEnvio, int idGuia)
        {
            EntRespuesta entRespuesta = new EntRespuesta();
            if (idEnvio > 0 && idGuia > 0)
            {
                entRespuesta = busNom035.existeArchivoAdjunto(idEnvio, idGuia);
            }

            return entRespuesta;
        }
        /// <summary>
        /// Metodo que permite hacer el registro del resultado de una guia.
        /// Si el resultado existe, se debe actualizar, en caso contrario se registra.
        /// </summary>
        /// <param name="idEnvio"></param>
        /// <returns>True si la operacion fue correcta, en caso contrario false.</returns>
        [WebMethod(EnableSession = true)]
        public bool registrarResultadoGuia(int idEnvio, int resultado)
        {
            bool respuesta = false;

            if (idEnvio > 0 && resultado > 0)
            {
                bool existeRespuesta = busNom035.existeResultadoGuia(idEnvio);

                if (existeRespuesta)
                {
                    respuesta = busNom035.actualizarResultadoGuia(idEnvio, resultado);
                }
                else
                {
                    respuesta = busNom035.registrarResultadoGuia(idEnvio, resultado);
                }
            }

            return respuesta;
        }

        [WebMethod(EnableSession = true)]
        //------------------------------------------------------
        //Método que se encarga de hacer el arreglo para el ábol
        //------------------------------------------------------
        public string obtenerArbolCentrosDeTrabajo(int idEmpresa)
        {
            //string strDatos = string.Empty;
            busCentroTrabajo = new BusCentroDeTrabajo();
            List<EntCentroDeTrabajo> centrosDeTrabajo = busCentroTrabajo.obtenerCentrosDeTrabajo(idEmpresa);

            StringBuilder arbol = new StringBuilder();
            if (centrosDeTrabajo.Count > 0)
            {
                arbol.Append("[{");
                arbol.Append(" text: " + "'CENTROS DE TRABAJO', ");
                arbol.Append(" nodes: [ ");

                foreach (EntCentroDeTrabajo centroDeTrabajo in centrosDeTrabajo)
                {
                    arbol.Append("{");
                    arbol.Append("tags: ['" + centroDeTrabajo.idCentroDeTrabajo + "']," + " text:" + "'" + centroDeTrabajo.nombre + "',");
                    arbol.Append("},");
                }
                arbol.Append(" ]");
                arbol.Append("}]");
            }
            return arbol.ToString();
        }



        [WebMethod(EnableSession = true)]
        //------------------------------------------------------
        //Método que se encarga de hacer el arreglo para el ábol de  centros de trabajo
        //------------------------------------------------------
        public string obtenerCentrosDeTrabajoCarpetaDigital(int idEmpresa)
        {
            //string strDatos = string.Empty;
            busCentroTrabajo = new BusCentroDeTrabajo();
            List<EntCentroDeTrabajo> centrosDeTrabajo = busCentroTrabajo.obtenerCentrosDeTrabajoCarpetaDigital(idEmpresa);

            StringBuilder arbol = new StringBuilder();
            if (centrosDeTrabajo.Count > 0)
            {
                arbol.Append("[{");
                arbol.Append(" text: " + "'CENTROS DE TRABAJO', ");
                arbol.Append(" nodes: [ ");

                foreach (EntCentroDeTrabajo centroDeTrabajo in centrosDeTrabajo)
                {
                    arbol.Append("{");
                    arbol.Append("tags: ['" + centroDeTrabajo.idCentroDeTrabajo + "']," + " text:" + "'" + centroDeTrabajo.nombre + "',");
                    arbol.Append("},");
                }
                arbol.Append(" ]");
                arbol.Append("}]");
            }
            return arbol.ToString();
        }

        /// <summary>
        /// Metodo que obtiene la evaluacion en curso con base al identificador de la empresa y centro de trabajo.
        /// </summary>
        /// <param name="idEmpresa">Indentificador de la empresa.</param>
        /// <param name="idCentroDeTrabajo">Identificador del centro de trabajo.</param>
        /// <returns>Objeto con los datos de la evaluacion en curso.</returns>
        [WebMethod(EnableSession = true)]
        public EntEvaluacion obtenerEvaluacionEnCurso(int idEmpresa, int idCentroDeTrabajo)
        {
            EntEvaluacion evaluacion = busNom035.obtenerEvaluacionEnCurso(idEmpresa, idCentroDeTrabajo);

            if (evaluacion != null && evaluacion.idEvaluacion > 0)
            {
                evaluacion.guiasRef = busNom035.obtenerGuiasPorEvaluacion(evaluacion.idEvaluacion);
            }

            return evaluacion;
        }

        /// <summary>
        /// Método que obtiene las configuraciones generales por nombre de sección y variable.
        /// Si la el campo Variable es vación, devuelve todas las Variables asociadas a la sección.
        /// </summary>
        /// <param name="seccionName">busca en la columna sección de la tabla tb_ConfiguracionGeneral</param>
        /// <param name="variable">busca en la columna Variable de la tabla tb_ConfiguracionGeneral</param>
        /// <returns> Una lista llave valor de los resultados encntrados.</returns>
        [WebMethod(EnableSession = true)]
        public string obtenerConfiguracionesGenerales(string seccionName, string variable)
        {
            return new JavaScriptSerializer().Serialize(new BusNom035().
                                    obtenerConfiguracionesGenerales(seccionName, variable));
        }

        [WebMethod(EnableSession = true)]
        public string obtenerPlanContratado()
        {
            return busNom035.obtenerPlanContratado();
        }

        [WebMethod(EnableSession = true)]
        public List<EntCentroDeTrabajo> obtenerCentrosDeTrabajoAfectados(EntFiltrosBusqueda filtrosBusqueda)
        {
            return busNom035.obtenerCentrosAfectados(filtrosBusqueda); ;
        }

        private List<EntEvaluacion> crearEvaluacionSindicato(int idEmpresa, int idCentroDeTrabajo)
        {
            EntEvaluacion evaluacion = null;
            List<EntEvaluacion> evaluacionesCreadas = new List<EntEvaluacion>();
            bool evaluacionDesactivada = true;
            bool respuesta = false;
            List<int> empleados = null;

            if (idEmpresa > 0 && idCentroDeTrabajo > 0)
            {
                empleados = busNom035.obtenerEmpleadosPrimeraVezTodosSindicato(idEmpresa, idCentroDeTrabajo);
                if (empleados != null && empleados.Count > 0)
                {
                    if (busNom035.existenEvaluacionesActivas(idEmpresa, idCentroDeTrabajo))
                    {
                        evaluacionDesactivada = busNom035.desactivarEvaluaciones(idEmpresa, idCentroDeTrabajo);
                    }

                    if (evaluacionDesactivada)
                    {
                        respuesta = busNom035.crearEvaluacionSindicato(idEmpresa, idCentroDeTrabajo);
                        if (respuesta)
                        {
                            evaluacion = registarGuiasPorEvaluacion(idEmpresa, idCentroDeTrabajo);
                            evaluacionesCreadas.Add(evaluacion);
                        }

                    }
                    else {
                        log.Info("No se pudo desactivar el ciclo de evaluacion, empresa: "
                              + idEmpresa + " idCentro:" + idCentroDeTrabajo);
                    }
                }
                else {
                    log.Info("No hay usuarios activos para crear el ciclo de evaluacion empresa : "
                          + idEmpresa + " idCentro:" + idCentroDeTrabajo);
                }


            }
            else {
                EntFiltrosBusqueda filtros = new EntFiltrosBusqueda();
                filtros.idCentroDeTrabajo = idCentroDeTrabajo;
                filtros.idEmpresa = idEmpresa;
                List<EntCentroDeTrabajo> centrosAfectados = busNom035.obtenerCentrosAfectados(filtros);
                foreach (EntCentroDeTrabajo centro in centrosAfectados)
                {
                    evaluacionDesactivada = busNom035.desactivarEvaluaciones(centro.infoEmpresa.IdEmpresa, centro.idCentroDeTrabajo);
                    if (!evaluacionDesactivada)
                    {
                        log.Info("No se pudo desactivar el ciclo de evaluacion empresa: "
                            + centro.infoEmpresa.IdEmpresa + " idCentro:" + centro.idCentroDeTrabajo);
                    }

                }

                EntEvaluacion evaluacionEnCurso = null;
                List<EntCentroDeTrabajo> centrosNuevoCiclo = busNom035.obtenerCentrosAcrearEvaluacion(filtros);
                foreach (EntCentroDeTrabajo centro in centrosNuevoCiclo)
                {
                    empleados = busNom035.obtenerEmpleadosPrimeraVezTodosSindicato(centro.infoEmpresa.IdEmpresa, centro.idCentroDeTrabajo);
                    if (empleados != null && empleados.Count > 0)
                    {
                        evaluacionEnCurso = busNom035.obtenerEvaluacionEnCurso(centro.infoEmpresa.IdEmpresa, centro.idCentroDeTrabajo);
                        if (evaluacionEnCurso == null)
                        {
                            respuesta = busNom035.crearEvaluacionSindicato(centro.infoEmpresa.IdEmpresa, centro.idCentroDeTrabajo);
                            if (respuesta)
                            {
                                evaluacion = registarGuiasPorEvaluacion(centro.infoEmpresa.IdEmpresa, centro.idCentroDeTrabajo);
                                evaluacionesCreadas.Add(evaluacion);

                            }
                        }

                    }
                    else {
                        log.Info("No hay usuarios activos para crear el ciclo de evaluacion empresa : "
                           + centro.infoEmpresa.IdEmpresa + " idCentro:" + centro.idCentroDeTrabajo);
                    }

                }
            }


            return evaluacionesCreadas;
        }



    }
}
