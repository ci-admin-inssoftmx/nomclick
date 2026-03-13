using System;
using System.Collections.Generic;
using com.inssoftmx.Data;
using com.inssoftmx.Entity;

namespace com.inssoftmx.Business
{
    public class BusNom035
    {
        /// <summary>
        /// Variable de instancia que hace referencia al objeto de Data.
        /// El objeto Data se encarga de hacer las peticiones a BBDD.
        /// </summary>
        private DatNom035 datNom035 = new DatNom035();

        /// <summary>
        /// Metodo que obtiene el catalogo con base al valor de la variable tipoCatalogo.
        /// </summary>
        /// <param name="tipoCatalogo">Representa el identificador del catalogo que se desea obtener de la BBDD.</param>
        /// <returns>Lista de opciones del catalogo.</returns>
        public List<EntCatNom035> obtenerCatalogo(int tipoCatalogo)
        {
            return datNom035.obtenerCatalogo(tipoCatalogo);
        }

        /// <summary>
        /// Metodo que realiza el conteo de los empleados con base a los tipos de usuarios 
        /// que forman parte del conteo para la NOM035
        /// </summary>
        /// <param name="idEmpresa">Indentificador de la empresa.</param>
        /// <param name="idCentroDeTrabajo">Identificador del centro de trabajo.</param>
        /// <returns>Cantidad de empleados dentro de la contabilizacion.</returns>
        public int obtenerTotalEmpleadosConteo(int idEmpresa, int idCentroDeTrabajo)
        {
            return datNom035.obtenerTotalEmpleadosConteo(idEmpresa, idCentroDeTrabajo);
        }

        /// <summary>
        /// Metodo que consulta si hay evaluaciones actvivas de una empresa.
        /// </summary>
        /// <param name="idEmpresa">Indentificador de la empresa.</param>
        /// <param name="idCentroDeTrabajo">Identificador del centro de trabajo.</param>
        /// <returns>True si hay evaluaciones activas, en caso contrario false.</returns>
        public bool existenEvaluacionesActivas(int idEmpresa, int idCentroDeTrabajo)
        {
            return datNom035.existenEvaluacionesActivas(idEmpresa, idCentroDeTrabajo);
        }

        /// <summary>
        /// Metodo que desactiva las evaluaciones que pertenecen a una empresa.
        /// </summary>
        /// <param name="idEmpresa">Indentificador de la empresa.</param>
        /// <param name="idCentroDeTrabajo">Identificador del centro de trabajo.</param>
        /// <returns>True si la operacion fue correcta, en caso contrario false.</returns>
        public bool desactivarEvaluaciones(int idEmpresa, int idCentroDeTrabajo)
        {
            return datNom035.desactivarEvaluaciones(idEmpresa, idCentroDeTrabajo);
        }

        /// <summary>
        /// Metodo que crea una evaluacion.
        /// </summary>
        /// <param name="idEmpresa">Indentificador de la empresa.</param>
        /// <param name="idCentroDeTrabajo">Identificador del centro de trabajo.</param>
        /// <returns>True si la operacion fue correcta, en caso contrario false.</returns>
        public bool crearEvaluacion(int idEmpresa, int idCentroDeTrabajo)
        {
            return datNom035.crearEvaluacion(idEmpresa, idCentroDeTrabajo);
        }

        /// <summary>
        /// Metodo que obtine la evaluacion en curso de una empresa.
        /// </summary>
        /// <param name="idEmpresa">Indentificador de la empresa.</param>
        /// <param name="idCentroDeTrabajo">Identificador del centro de trabajo.</param>
        /// <returns>Datos de la evaluacion en curso de la empresa.</returns>
        public EntEvaluacion obtenerEvaluacionEnCurso(int idEmpresa, int idCentroDeTrabajo)
        {
            return datNom035.obtenerEvaluacionEnCurso(idEmpresa, idCentroDeTrabajo);
        }

        /// <summary>
        /// Metodo que obtiene las guias de referencia de la NOM035 con base a los siguientes rangos
        /// del total de empleados dentro de la contabilizacion:
        /// 1-15  -> GR I
        /// 16-50 -> GR I y GR II
        /// +50   -> GR I y GR III
        /// </summary>
        /// <param name="totalEmpleados">Total de empleados.</param>
        /// <returns>Guias de referencias con bases al total de empleados.</returns>
        public List<EntGuiaReferencia> obtenerGuiasReferenciaPorPoblacion(int totalEmpleados)
        {
            return datNom035.obtenerGuiasReferenciaPorPoblacion(totalEmpleados);
        }

        /// <summary>
        /// Metodo que registra la relacion M:M entre la evaluacion en curso y las guias de referencia
        /// con base al total de empleados contabilizados de la NOM035.
        /// </summary>
        /// <param name="idEvaluacion">Identificador de la evaluacion.</param>
        /// <param name="idGuia">Identificador de la guia de referencia.</param>
        /// <returns>True si la operacion fue correcta, en caso contrario false.</returns>
        public bool registarGuiaReferenciaPorEvaluacion(int idEvaluacion, int idGuia)
        {
            return datNom035.registarGuiaReferenciaPorEvaluacion(idEvaluacion, idGuia);
        }

        /// <summary>
        /// Metodo que obtiene la informacion del empleado con base al identificador del empleado.
        /// </summary>
        /// <param name="idEmpleado">Identificador del empleado.</param>
        /// <returns>Objeto con la informacion del empleado.</returns>
        public EntEmpleado obtenerInfoEmpleado(int idEmpleado)
        {
            return datNom035.obtenerInfoEmpleado(idEmpleado);
        }

        /// <summary>
        /// Metodo que crea el registro del envio de la evaluacion a un empleado.
        /// </summary>
        /// <param name="idEmpleado">Identificador del empleado.</param>
        /// <param name="idEvaluacion">Identificador de la evaluacion.</param>
        /// <returns>True si la operacion fue correcta, en caso contrario false.</returns>
        public bool registrarEnvioEvaluacion(int idEmpleado, int idEvaluacion)
        {
            return datNom035.registrarEnvioEvaluacion(idEmpleado, idEvaluacion);
        }

        /// <summary>
        /// Metodo que obtiene el registro del envio de la evaluacion de un empleado.
        /// </summary>
        /// <param name="idEmpleado">Identificador del empleado.</param>
        /// <returns>Datos del envio de evaluacion del empleado.</returns>
        public EntEnvioEvaluacion obtenerEnvioEvaluacion(int idEmpleado)
        {
            return datNom035.obtenerEnvioEvaluacion(idEmpleado);
        }

        /// <summary>
        /// Metodo que actualiza el estatus del aviso de la evaluacion de un empleado.
        /// 0 = NO ACEPTADO
        /// 1 = ACEPTADO
        /// </summary>
        /// <param name="idEnvio">Identificador del envio de la evaluacion.</param>
        /// <returns>True si la operacion fue correcta, en caso contrario false.</returns>
        public bool actualizarEstatusAviso(int idEnvio)
        {
            return datNom035.actualizarEstatusAviso(idEnvio);
        }

        /// <summary>
        /// Metodo que actualiza el estatus del las instrucciones de la evaluacion de un empleado.
        /// 0 = NO ACEPTADAS
        /// 1 = ACEPTADAS
        /// </summary>
        /// <param name="idEnvio">Identificador del envio de la evaluacion.</param>
        /// <returns>True si la operacion fue correcta, en caso contrario false.</returns>
        public bool actualizarEstatusInstrucciones(int idEnvio)
        {
            return datNom035.actualizarEstatusInstrucciones(idEnvio);
        }

        /// <summary>
        /// Metodo que actualiza el progreso de la evaluacion de un empleado.
        /// 1 = LEIDO
        /// 2 =	IMCOMPLETO
        /// 3 =	COMPLETO
        /// </summary>
        /// <param name="claveEstatus">Identificador del estatus.</param>
        /// <param name="idEnvio">Identificador del envio de la evaluacion.</param>
        /// <returns>True si la operacion fue correcta, en caso contrario false.</returns>
        public bool actualizarProgresoEvaluacion(int claveEstatus, int idEnvio)
        {
            return datNom035.actualizarProgresoEvaluacion(claveEstatus, idEnvio);
        }

        /// <summary>
        /// Metodo que obtine las guias por evaluacion.
        /// </summary>
        /// <param name="idEvaluacion">Indentificador de la evaluacion.</param>
        /// <returns>Conjunto de guias asociadas a la evaluacion.</returns>
        public List<EntGuiaReferencia> obtenerGuiasPorEvaluacion(int idEvaluacion)
        {
            return datNom035.obtenerGuiasPorEvaluacion(idEvaluacion);
        }

        /// <summary>
        /// Metodo que obtine las secciones por guia.
        /// </summary>
        /// <param name="idGuia">Indentificador de la guia.</param>
        /// <returns>Conjunto de secciones por guia.</returns>
        public List<EntSeccion> obtenerSeccionesPorGuia(int idGuia)
        {
            return datNom035.obtenerSeccionesPorGuia(idGuia);
        }

        /// <summary>
        /// Metodo que valida si la seccion ya fue contestada en su totalidad.
        /// </summary>
        /// <param name="idGuia">Identificador de la guia.</param>
        /// <param name="claveSeccion">Identificador de la seccion.</param>
        /// <returns>True si la seccion ya fue contestada en su totalidad, en caso contrario false.</returns>
        public bool seccionContestada(int idEnvio, int idGuia, int claveSeccion)
        {
            return datNom035.seccionContestada(idEnvio, idGuia, claveSeccion);
        }
        /// <summary>
        /// Metodo que inserta la fecha de resolucion.
        /// </summary>
        /// <param name="fechaResolucion">Fecha de la resolucion.</param>
        /// <param name="idEnvio">Identificador de el idEnvio.</param>
        /// <returns>True si la fecha fue insertada, en caso contrario false.</returns>
        public bool actualizarFechaDeResolucion(DateTime fechaResolucion, int idEnvio)
        {
            return datNom035.actualizarFechaDeResolucion(fechaResolucion, idEnvio);
        }

        /// <summary>
        /// Metodo que obtine las preguntas por guia y seccion.
        /// </summary>
        /// <param name="idGuia">Identificador de la guia.</param>
        /// <param name="claveSeccion">Identificador de la seccion.</param>
        /// <returns>Conjunto de preguntas por guia y seccion.</returns>
        public List<EntPregunta> obtenerPreguntasPorSeccion(int idGuia, int claveSeccion)
        {
            return datNom035.obtenerPreguntasPorSeccion(idGuia, claveSeccion);
        }

        /// <summary>
        /// Metodo que obtine las opciones por pregunta.
        /// </summary>
        /// <param name="idPregunta">Identificador de la pregunta.</param>
        /// <returns>Conjunto de opciones por pregunta.</returns>
        public List<EntOpcion> obtenerOpcionesPoPregunta(int idPregunta)
        {
            return datNom035.obtenerOpcionesPoPregunta(idPregunta);
        }

        /// <summary>
        /// Metodo que obtine la opcion de respuesta por pregunta.
        /// </summary>
        /// <param name="idPregunta">Identificador de la pregunta.</param>
        /// <param name="idEnvio">Identificador del envio de la evaluacion.</param>
        /// <returns>Opcion de respuesta de la pregunta.</returns>
        public int obtenerOpcionPoPregunta(int idPregunta, int idEnvio)
        {
            return datNom035.obtenerOpcionPoPregunta(idPregunta, idEnvio);
        }

        /// <summary>
        /// Metodo que valida si exite el registro de la respuesta de una pregunta.
        /// </summary>
        /// <param name="idPregunta">Identificador de la pregunta.</param>
        /// <param name="idEnvio">Identificador del envio de la evaluacion.</param>
        /// <returns>True si existe la respuesta de la pregunta, en caso contrario false.</returns>
        public EntRespuesta existeRespuestaPregunta(int idPregunta, int idEnvio)
        {
            return datNom035.existeRespuestaPregunta(idPregunta, idEnvio);
        }

        /// <summary>
        /// Metodo que valida si exite el registro de archivos por guia de referencia.
        /// </summary>
        /// <param name="idGuia">Identificador de la guia de referencia.</param>
        /// <param name="idEnvio">Identificador del envio de la evaluacion.</param>
        /// <returns>retorna la entidad Respuesta.</returns>
        public EntRespuesta existeArchivoAdjunto( int idEnvio, int idGuia)
        {
            return datNom035.existeArchivoAdjunto( idEnvio,  idGuia);
        }

        /// <summary>
        /// Metodo que crea el registro de la respuesta de una pregunta.
        /// </summary>
        /// <param name="idOpcion">Identificador de la opcion pregunta.</param>
        /// <param name="idPregunta">Identificador de la pregunta.</param>
        /// <param name="idEnvio">Identificador del envio de la evaluacion.</param>
        /// <returns>True si la operacion fue correcta, en caso contrario false.</returns>
        public EntRespuesta registrarRespuestaPregunta(int idOpcion, int idPregunta, int idEnvio)
        {
            return datNom035.registrarRespuestaPregunta(idOpcion, idPregunta, idEnvio);
        }

        /// <summary>
        /// Metodo que actuliza el registro de la respuesta de una pregunta.
        /// </summary>
        /// <param name="idOpcion">Identificador de la opcion pregunta.</param>
        /// <param name="idPregunta">Identificador de la pregunta.</param>
        /// <param name="idEnvio">Identificador del envio de la evaluacion.</param>
        /// <returns>True si la operacion fue correcta, en caso contrario false.</returns>
        public EntRespuesta actualizarRespuestaPregunta(int idOpcion, int idPregunta, int idEnvio)
        {
            return datNom035.actualizarRespuestaPregunta(idOpcion, idPregunta, idEnvio);
        }

        /// <summary>
        /// Metodo que retorna los identificadores de los empleados con base al identificadoe de la empresa
        /// y el identificador del centro de trabajo para primera vez.
        /// </summary>
        /// <param name="idEmpresa"> Indentificador de la empresa.</param>
        /// <param name="idCentroDeTrabajo">Identificador del centro de trabajo.</param>
        /// <returns>Conjunto de identificadores de usuarios.</returns>
        public List<int> obtenerEmpleadosPrimeraVezTodos(int idEmpresa, int idCentroDeTrabajo)
        {
            return datNom035.obtenerEmpleadosPrimeraVezTodos(idEmpresa, idCentroDeTrabajo);
        }
        public List<int> obtenerEmpleadosPrimeraVezTodosSindicato(int idEmpresa, int idCentroDeTrabajo)
        {
            return datNom035.obtenerEmpleadosPrimeraVezTodosSindicato(idEmpresa, idCentroDeTrabajo);
        }



        public bool actualizarResultadoGuia(int idEnvio, int resultado)
        {
            return datNom035.actualizarResultadoGuia( idEnvio, resultado);
        }

        public bool registrarResultadoGuia(int idEnvio, int resultado)
        {
            return datNom035.registrarResultadoGuia(idEnvio, resultado);
        }

        /// <summary>
        /// Metodo que consulta si hay resultados por id de envio.
        /// </summary>
        /// <param name="idEnvio">Indentificador de envio.</param>
        /// <returns>True si hay resultados, en caso contrario false.</returns>
        public bool existeResultadoGuia(int idEnvio)
        {
            return datNom035.existeResultadoGuia(idEnvio);
        }

        /// <summary>
        /// Metodo que retorna los identificadores de los empleados con base al identificadoe de la empresa
        /// y el identificador del centro de trabajo para nuevo ingreso.
        /// </summary>
        /// <param name="idEmpresa"> Indentificador de la empresa.</param>
        /// <param name="idCentroDeTrabajo">Identificador del centro de trabajo.</param>
        /// <returns>Conjunto de identificadores de usuarios.</returns>
        public List<int> obtenerEmpleadosNuevoIngresoTodos(int idEmpresa, int idCentroDeTrabajo)
        {
            return datNom035.obtenerEmpleadosNuevoIngresoTodos(idEmpresa, idCentroDeTrabajo);
        }

        public List<int> obtenerEmpleadosNuevoIngresoTodosSindicato(int idEmpresa, int idCentroDeTrabajo)
        {
            return datNom035.obtenerEmpleadosNuevoIngresoTodosSindicato(idEmpresa, idCentroDeTrabajo);
        }


        /// <summary>
        /// Método que obtiene las configuraciones generales por nombre de sección y variable.
        /// Si la el campo Variable es vación, devuelve todas las Variables asociadas a la sección.
        /// </summary>
        /// <param name="seccionName">busca en la columna sección de la tabla tb_ConfiguracionGeneral</param>
        /// <param name="variable">busca en la columna Variable de la tabla tb_ConfiguracionGeneral</param>
        /// <returns> Una lista llave valor de los resultados encntrados.</returns>
        public List<Dictionary<string, string>> obtenerConfiguracionesGenerales(string seccionName, string variable)
        {
            return new DatNom035().obtenerConfiguracionesGenerales(seccionName,variable);
        }

        public int insertarCalificacionFinal(int idEnvio, int idGuia)
        {
            return datNom035.insertaCalificacionFinal(idEnvio, idGuia);
        }

        /// <summary>
        /// Metodo que obtiene el catalogo con base al valor de la variable tipoCatalogo.
        /// </summary>
        /// <param name="tipoCatalogo">Representa el identificador del catalogo que se desea obtener de la BBDD.</param>
        /// <returns>Lista de opciones del catalogo.</returns>
        public List<EntCatNom035> obtenerCatalogoPorNombreGrupo(string nombreCatalogo)
        {
            return datNom035.obtenerCatalogoPorNombreGrupo(nombreCatalogo);
        }
        public int borraPregunta(int idEnvioBorrar, int idPregunta)
        {
            return datNom035.borraPregunta(idEnvioBorrar, idPregunta);
        }

        public EntCentroDeTrabajo obtenerCentroDeTrabajoOrigen(int idEmpleado)
        {
            return datNom035.obtenerCentroDeTrabajoOrigen(idEmpleado);

        }

        public string obtenerPlanContratado()
        {
            return datNom035.obtenerPlanContratado();

        }

        /// <summary>
        /// Se extran los centros de trabajo que ya contienen un ciclo de evaluacion vigente, en base a su empresa o empresa padre
        /// </summary>
        /// <param name="filtros"></param>
        /// <returns></returns>
        public List<EntCentroDeTrabajo> obtenerCentrosAfectados(EntFiltrosBusqueda filtros)
        {
            return datNom035.obtenerCentrosAfectados(filtros);

        }

        /// <summary>
        /// Se extrae una lista de los centros de trabajo en base a la empresa o empresa padre.
        /// </summary>
        /// <param name="filtros"></param>
        /// <returns></returns>
        public List<EntCentroDeTrabajo> obtenerCentrosAcrearEvaluacion(EntFiltrosBusqueda filtros)
        {
            return datNom035.obtenerCentrosAcrearEvaluacion(filtros);

        }

        /// <summary>
        /// Se crea una evaluacion para una instancia tipo sindicato.
        /// </summary>
        /// <param name="idEmpresa"></param>
        /// <param name="idCentroDeTrabajo"></param>
        /// <returns></returns>
        public bool crearEvaluacionSindicato(int idEmpresa, int idCentroDeTrabajo)
        {
            return datNom035.crearEvaluacionSindicato(idEmpresa, idCentroDeTrabajo);
        }

        /// <summary>
        /// Se obtiene la informacio correponsdiente al usuario
        /// </summary>
        /// <param name="idEmpleado"></param>
        /// <returns></returns>
        public EntEmpleado obtenerInformacionEmpleadoPorId(int idEmpleado)
        {
            return datNom035.obtenerInformacionEmpleadoPorId(idEmpleado);
        }

        /// <summary>
        /// Se valida que la notificación del empleado este en el centro de notificaciones.
        /// </summary>
        /// <param name="idEmpleado"></param>
        /// <param name="idCentroDeTrabajo"></param>
        /// <returns></returns>
        public bool existeNotificacion(int idEmpleado, int idCentroDeTrabajo)
        {
            return datNom035.existeNotificacion(idEmpleado, idCentroDeTrabajo);
        }


    }
}