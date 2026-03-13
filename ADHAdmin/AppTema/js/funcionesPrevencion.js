/*************************************************************************** 
                         VARIABLES GLOBALES
****************************************************************************/
var globalDdlEmpresa = document.getElementById("ddlEmpresa");
var globalDdlSubEmpresa = document.getElementById("ddlSubEmpresa");
var globalDdlCentroDeTrabajo = document.getElementById("ddlCentroDeTrabajo");
//var globalDdlAreasDeTrabajo = document.getElementById("ddlAreaDeTrabajo");
var globalDdlEventosPrevencion = document.getElementById("ddlEventosPrevencion");
var globalTxtNombreEvento = document.getElementById("txtNombreEvento");
var globalTxtSedeUbicacion = document.getElementById("txtSedeUbicacion");
var globlaBtnGuardarEventoPrevencion = document.getElementById("btnGuardarEventoPrevencion");
var globlaDdlFormatosPrevencion = document.getElementById("ddlFormatosPrevencion");
var globalModalAsignacionIndividual = document.getElementById("modalAsignacionIndividual");
var jqueryTablaAsignacionGrupal = $("#tablaAsignarGrupos");
var jqueryTablaAsignacionGrupalConsulta = $("#tablaAsignarGruposConsulta");
var globalPanelEmpresasPrevencion = document.getElementById("panelEmpresasPrevencion");

var jqueryTablaAsignacionTrabajadorGrupal = $("#tablaAsignacionTrabajadorGrupal");
var jqueryTablaAsignacionIndividual = $("#tablaAsignacionIndividual");
var globalTablaAsignacionGrupal = document.getElementById('tablaAsignacionGrupal');
var globalBtnAdjuntarMaterialPrevencion = document.getElementById('btnAdjuntarMaterialPrevencion');
var globalBtnAdjuntarEvidenciaPrevencion = document.getElementById('btnAdjuntarEvidenciaPrevencion');
var globalBtnAdjuntarEvidenciaConsulta = document.getElementById('btnAdjuntarEvidenciaConsulta');


var globlaljQueryLblMensajeEvidenciaPrevencion = $("#lblCargaArchivoEvidenciaMensajePrevencion");
var globlaljQueryLblMensajePrevencion = $("#lblCargaArchivosMensajePrevencion");
var globlaljQueryLblMensajeAdjuntarEvidenciaConsulta = $("#lblMensajeAdjuntarEvidenciaConsulta");

var globlalPanelListasRecomendacion = document.getElementById("panelListasRecomendacion");
var globalDdlCategoriaPrevencion = document.getElementById("ddlCategoriaPrevencion");
var globalDdlDominioPrevencion = document.getElementById("ddlDominioPrevencion");
var globalDdlDimensionPrevencion = document.getElementById("ddlDimensionPrevencion");
var globalDivAdjuntarEvidenciaConsulta = document.getElementById("divAdjuntarEvidenciaConsulta");
var globalDivDescargaEvidenciaConsulta = document.getElementById("divDescargaEvidenciaConsulta");
var globalBtnDescargaEvidenciaConsulta = document.getElementById("btnDescargaEvidenciaConsulta");
var globalLblDescargaEvidenciaConsulta = document.getElementById("lblDescargaEvidenciaConsulta");
var globalBtnDescargaMaterialConsulta = document.getElementById("btnDescargaMaterialConsulta");
var globalLblDescargaMaterialConsulta = document.getElementById("lblDescargaMaterialConsulta");
var globalPanelGrupal = document.getElementById("panelGrupal");
var globalModalAsignacionTrabajadorGrupal = document.getElementById('modalAsignacionTrabajadorGrupal');
var globalLblCategoriaConsulta = document.getElementById('lblCategoriaConsulta');
var globalLblDominioConsulta = document.getElementById('lblDominioConsulta');
var globalLblDimensionConsulta = document.getElementById('lblDimensionConsulta');
var globalDivAdjuntarEvidenciaPrevencion = document.getElementById("divAdjuntarEvidenciaPrevencion");
var globaBtnAsignarIndividual = document.getElementById('btnAsignarIndividual');
const rutaWFPdfSeguimientoPrevencion = 'WfSeguimientoPdf.aspx?';
var globalEvidenciaCargada = false;



var globalTxtNombreTrabajadorIndividual = document.getElementById("txtNombreTrabajador");
var globalPanelIndividual = document.getElementById("panelIndividual");
var globalTxtFechaInicioEventoPrevencion = document.getElementById('txtFechaInicioEventoPrevencion');
var globalTxtFechaVigenciaPrevencion = document.getElementById('txtFechaVigenciaPrevencion');
var globalTxtComentariosEventoPrevencion = document.getElementById('txtComentariosEventoPrevencion');
var globaldivComentarioEvaluacionPrevencion = document.getElementById('divComentarioEvaluacionTrabajador');
var globalPanelCamposEvento = document.getElementById('panelCamposEvento');
var globalDivBtnGuardarCancelar = document.getElementById('divBtnGuardarCancelar');
var globalDivBtnModificarCancelar = document.getElementById('divBtnModificarCancelar');
var globalPanelFiltrosPrevencion = document.getElementById("panelFiltrosPrevencion");
var globalPanelEventosPrevencion = document.getElementById("panelEventosPrevencion");
var globalPanelBajaPrevencion = document.getElementById("panelBajaPrevencion");
var globalPanelConsultaPrevencion = document.getElementById("panelConsultaPrevencion");
var globalPanelModificacionPrevencion = document.getElementById("panelModificacionPrevencion");
var globalMensajeBorrarPrevencion = document.getElementById("mensajeBorrarPrevencion");
var globalConsultaInfoPrevencion = document.getElementById("consultaInfoPrevencion");
var globalMensajeModificarPrevencion = document.getElementById("mensajeModificarPrevencion");
var globalDivConsultaRecomendacion = document.getElementById("divConsultaRecomendacion");
var globalDivBtnAsignarTipoAccion = document.getElementById("divBtnAsignarTipoAccion");
var globalDivTipoAcccionPre = document.getElementById("divTipoAcccionPre");
var globalLblMensajeGeneralPrevencion = document.getElementById("lblMensajeGeneralPrevencion");


/*variables para llenar info de consulta*/
var globalEmpresaConsultaPrevencion = document.getElementById("empresaConsultaPrevencion");
var globalSubEmpresaConsultaPrevencion = document.getElementById("subEmpresaConsultaPrevencion");
var globalCentroTrabajoConsultaPrevencion = document.getElementById("centroTrabajoConsultaPrevencion");
var globalTipoAccionConsultaPrevencion = document.getElementById("tipoAccionConsultaPrevencion");
var globalNombreConsultaPrevencionr = document.getElementById("nombreConsultaPrevencion");
var globalTipoEventoConsultaPrevencion = document.getElementById("tipoEventoConsultaPrevencion");
var globalUbicacionConsultaPrevencion = document.getElementById("ubicacionConsultaPrevencion");
var globalTipoFormatoConsultaPrevencionr = document.getElementById("tipoFormatoConsultaPrevencion");
var globalFechaInicioConsultaPrevencion = document.getElementById("fechaInicioConsultaPrevencion");
var globalFechaVigenciaConsultaPrevencion = document.getElementById("fechaVigenciaConsultaPrevencion");
var globalAsignacionConsultaPrevencion = document.getElementById("asignacionConsultaPrevencion");
var globalComentariosConsultaPrevencion = document.getElementById("comentariosConsultaPrevencion");
var globalTipoAsignacionConsultaPrevencion = document.getElementById("tipoAsignacionConsultaPrevencion");
var globalNombreTrabajadorConsultaPrevencion = document.getElementById("nombreTrabajadorConsultaPrevencion");
var globalPanelTipoAccionDescripciones = document.getElementById("panelTipoAccionDescripciones");
var globalDivBtnConbsulta = document.getElementById("divBtnConbsulta");
var globalDivBtnConfirmarEvento = document.getElementById("divBtnConfirmarEvento");
var globalDivBtnCompletarEvento = document.getElementById("divBtnCompletarEvento");
var globalMensajeCancelarConfirmacionEvento = document.getElementById("mensajeCancelarConfirmacionEvento");
var globalMensajeCancelarCompletarEvento = document.getElementById("mensajeCancelarCompletarEvento");
var globalTxtComentarioEvaluacion = document.getElementById("txtComentarioEvaluacion");
var globalDivArchivosTrabajadorPrevencion = document.getElementById("divArchivosTrabajadorPrevencion");
var globalDivMensajesGeneralesPrevencion = document.getElementById("divMensajesGeneralesPrevencion");
var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
var idEventoBaja;
var idEvento = 0;
var globalPanelFiltrosPrevencion = document.getElementById("panelFiltrosPrevencion");
var globalPanelEventosPrevencion = document.getElementById("panelEventosPrevencion");
var globalGrupoSeleccionado = 0;
var globalLimiteBytesPorArchivoPrevencion = 0;
var globalExtensionesValidasPrevencion = '';
var tipoAcceso;
var globalTipoAsignacion;


const CONSTANTE_DEFAULT_OPTIONS = '<option selected="selected" value="test">Seleccione</option>';
const CONSTANTE_AREA = "Área";
const cursorIdentificacion = "style=cursor:pointer;";
const CONSTANTE_URL_LISTAS_NOM = "Servicios/ServicePrevencion.asmx/obtenerListasNom035";
const CONSTANTE_URL_NIVELES = "Servicios/ServiceCentroDeTrabajo.asmx/obtenerNivelesOrganizacionales";
const CONSTANTE_URL_EVENTOS = "Servicios/ServiceCatNom035.asmx/obtenerTipoDeEventoPrevencion";
const CONSTANTE_URL_OBTENER_EMPLEADOS = "Servicios/ServicePrevencion.asmx/obtenerListaDeTrabajadores";
const CONSTANTE_URL_GUARDAR_EVENTO = "Servicios/ServicePrevencion.asmx/guardarEventoPrevencion";
const CONSTANTE_URL_PREVENCIONES = "Servicios/ServicePrevencion.asmx/obtenerPrevenciones";
const CONSTANTE_URL_PREVENCION_BAJA_LOGICA = "Servicios/ServicePrevencion.asmx/bajaPrevencion"
const CONSTANTE_URL_PREVENCION_CONSULTA_INFO = "Servicios/ServicePrevencion.asmx/consultaInfoPrevencion"
const URL_PREVENCION_CONSULTA_RECOMENDACION = "Servicios/ServicePrevencion.asmx/conusltaInfoRecomendacion"
const CONSTANTE_URL_PREVENCION_DESCARGA_ARCHIVO = "Servicios/ServicePrevencion.asmx/consultaTotalArchivos"
const CONSTANTE_URL_MODIFICAR_EVENTO = "Servicios/ServicePrevencion.asmx/modificarEventoPrevencion"
const CONSTANTE_URL_ElIMINAR_GRUPO_EVENTO = "Servicios/ServicePrevencion.asmx/eliminarGrupoEvento";
const CONSTANTE_URL_CONFIRMAR_ASISTENCIA = "Servicios/ServicePrevencion.asmx/confirmarAsistencia";
const URL_OBTENER_INFO_PLAN_ACCION = "Servicios/ServicePlanDeAccion.asmx/obtenerInformacionGeneralPlanDeAccion";
const URL_OBTENER_INFO_RECOMENDACION = "Servicios/ServicePlanDeAccion.asmx/obtenerRecomendacionPlanAccion";

const CONSTANTE_DATA_TYPE_JSON = 'json';
const CONSTANTE_PETICION_POST = 'POST';
const CONSTANTE_CONTENTTYPE_UTF8 = 'application/json;charset=utf-8';
const CONSTANTE_AUTHORIZATION = "Authorization";
const CONSTANTE_BASIC = "Basic";
const CONSTANTE_MENSAJE_EVENTO_REQUERIDO = "Es requerido seleccionar un tipo de evento.";
const CONSTANTE_MENSAJE_NOMBRE_REQUERIDO = "El nombre del evento es requerido debe contener al menos 5 letras y un máximo de 30.";
const CONSTANTE_MENSAJE_NOMBRE_SEDE_UBICACION = "La sede/ubicación/URL, es requerido y debe contener al menos 10 letras y un máximo de 1000.";
const CONSTANTE_MENSAJE_NOMBRE_TIPO_FORMATO = "Es requerido seleccionar un tipo de formato.";
const CONSTANTE_MENSAJE_FECHA_INICIO_EVENTO = "Es requerido ingresar una fecha de inicio para el evento.";
const CONSTANTE_MENSAJE_FECHA_VIGENCIA_EVENTO = "Es requerido ingresar una fecha de vigencia para el evento.";
const CONSTANTE_MENSAJE_PLAN_PREVENTIVO = "Es requerido seleccionar si corresponde al plan preventivo o no.";
const CONSTANTE_MENSAJE_COMENTARIOS = "Es requerido ingresar los comentarios correspondientes, con un mínimo de 15 letras y un máximo de 5,000 letras.";
const CONSTANTE_MENSAJE_ASIGNACION = "Es requerido seleccionar un tipo de asignación.";
const CONSTANTE_MENSAJE_CENTRO_TRABAJO = "Es requerido seleccionar un centro de trabajo.";
const CONSTANTE_MENSAJE_FECHA_INICIO = "La hora fin del evento debe ser mayor a la hora inicio.";
const CONSTANTE_MENSAJE_TRABAJADOR_REQUERIDO = "Es requerido seleccionar un trabajador para la carga individual.";
const CONSTANTE_MENSAJE_BAJA_SATISFACTORIA = "La prevención se borro con exito.";
const CONSTANTE_MENSAJE_CATEGORIA_REQUERIDA = "Es requerido seleccionar una categoría.";
const CONSTANTE_MENSAJE_DOMINIO_REQUERID0 = "Es requerido seleccionar un dominio.";
const CONSTANTE_MENSAJE_DIMENSION_REQUERIDA = "Es requerido seleccionar una dimensión.";
const CONSTANTE_MENSAJE_SELECCIONE_GRUPO = "Es requerido seleccionar un grupo.";
const CONSTANTE_MENSAJE_HORA_INICIO_6 = "La hora de inicio no puede ser menor a las 6:00 horas o mayor a las 21:00 horas, el campo es obligatorio.";
const CONSTANTE_MENSAJE_HORA_FIN_6 = "La hora fin del evento no puede ser menor a las 6:00 horas o mayor a las 21:00 horas, el campo es obligatorio.";
const CONSTANTE_MENSAJE_DURACION_1_HORA = "La duración del evento debe ser al menos de 1 hora.";
const CONSTANTE_MENSAJE_DURACION_8_HORAS = "La duración del evento debe ser menor a 8 horas.";
const CONSTANTE_MENSAJE_TRABAJDORES_GRUPO = "Es requerio seleccionar trabajadores para cada grupo.";
const CONSTANTE_MENSAJE_CONFIRMACION_EVENTO = "Gracias por confirmar su asistencia, puede regresar en cualquier momento a consultar y descargar el material que está disponible para este evento o actividad.";
const CONSTANTE_MENSAJE_VALIDA_EVIDENCIA = "Para completar, es necesario adjuntar al menos una evidencia de su asistencia. ";

const rutaIconoBorrarPrevencion = 'AppTema/images/icon-borrar.png';
const rutaIconoConsultaPrevencion = 'AppTema/images/icon-consulta.png';
const CONSTANTE_DISPLAY_BLOCK = "block";
const CONSTANTE_DISPLAY_FLEX = "flex";
const CONSTANTE_DISPLAY_NONE = "none";
const CONSTANTE_VACIA = "";


/** variables plan de accion**/
var globaldivNivelPrioridad = document.getElementById("divNivelPrioridad");
var globalDivClasificacionPlan = document.getElementById("divClasificacionPlan");
var globalDivNivelRiesgo = document.getElementById("divNivelRiesgo");
var globalTxtNivelPrioridadPlan = document.getElementById("txtNivelPrioridadPlan");
var globalLblNivelRiesgoPlan = document.getElementById("lblNivelRiesgoPlan");
var globalTxtClasificacionPlan = document.getElementById("txtClasificacionPlan");

var globalHiddenIdRecomendacionGeneral = document.getElementById("ContentPlaceHolder1_hiddenIdRecomendacionGeneral");
var globalHiddenIdPlanAccion = document.getElementById("ContentPlaceHolder1_hiddenIdPlanAccion");
var globalHiddenTipoRecomendacion = document.getElementById("ContentPlaceHolder1_hiddenTipoRecomendacion");
var globalHiddenTipoAccion = document.getElementById("ContentPlaceHolder1_hiddenTipoAccion");
var globalHiddenIdNivel = document.getElementById("ContentPlaceHolder1_hiddenIdNivel");
var globalHiddenIdRecomendacionCatalogo = document.getElementById("ContentPlaceHolder1_hiddenIdRecomendacionCatalogo");
var globalHiddenModulo = document.getElementById("ContentPlaceHolder1_hiddenModulo");
var globalHiddenIdCicloEvaluacion = document.getElementById("ContentPlaceHolder1_hiddenIdCicloEvaluacion");
var globalHiddenDescEstatus = document.getElementById("ContentPlaceHolder1_hiddenDescEstatus");
var globalHiddendDesClasificacion = document.getElementById("ContentPlaceHolder1_hiddendDesClasificacion");
var globalHiddenDescEstatusEvento = document.getElementById("ContentPlaceHolder1_hiddenDescEstatusEvento");
var globalHiddenTieneEvidencia = document.getElementById('ContentPlaceHolder1_hiddenTieneEvidencia');

var globalMensajeFinalizarPrevencion = document.getElementById('mensajeFinalizarPrevencion');
var globalFiltroCodigoPlanAccion = document.getElementById('filtroCodigoPlanAccion');
var globalFiltroEstatusPlanAccion = document.getElementById('filtroEstatusPlanAccion');
var globalTxtCodigoPlanAccion = document.getElementById('txtCodigoPlanAccion');
var globalDdlEstatusPlanAccion = document.getElementById('ddlEstatusPlanAccion');
var globalDivMensajeGruposPlanAccion = document.getElementById("divMensajeGruposPlanAccion");
var globalLblTrabajadoresRecomendacion = document.getElementById("lblTrabajadoresRecomendacion");
var globalInputParticipantesRecomendacion = document.getElementById("inputParticipantesRecomendacion");
var globalLblMsnTrabajadoresRecomendacion = $("#lblMsnTrabajadoresRecomendacion");
var globalIdRecomendacionPlanAccion = 0;
var globalTipoRecomendacionPlanAccion = 0;
var globalIdPlanDeAccion = 0;
var globalTipoAccionPlanAccion;
var globalIdNivelPrioridadPlanAccion = 0;
var globalIdRecomendacionCatalogo = 0;
var globalTrabajadoresPorRecomendacion = 0;
var globalListaTrabajadoresRecomendacion = [];
var globalIdCategoriaRecomendacion = 0;
var globalIdDominioRecomendacion = 0;
var globalIdModulo = 0;
var globalCicloEvaluacionPlanAccion = 0;


const CONSTANTE_POSITIVO = "Positivo";
const CONSTANTE_NEGATIVO = "Negativo";
const CONSTANTE_PENDIENTE = "Pendiente";
const CONSTANTE_NULO = "Nulo";
const CONSTANTE_BAJO = "Bajo";
const CONSTANTE_MEDIO = "Medio";
const CONSTANTE_ALTO = "Alto";
const CONSTANTE_MUY_ALTO = "Muy alto";

var globalLblTituloCupo = document.getElementById('lblTituloCupo');

var globalEliminarEvidencia = 0;
var globalEliminarMaterial = 0;

/*************************************************************************** 
                        
****************************************************************************/



/**
** Función que obtine el catálogo de tipos de envio.
**/
function fn_iniciaFuncionesGeneralesPrevencion() {
    obtenerTipoAccesoSesionPrevencion();
    fn_obtenerConfiguracionesPrevencion();
    doAjax.filtrosPredeterminados();

    fn_iniciaDateTimePickerPrevencion();
    iniciaTablaBajaPrevencion();
    iniciaTablaConsultaPrevencion();
    iniciaTablaModificacionPrevencion();
    fn_configuracionesAsignacionGrupal();
}


/**
* Recupera de sesion el tipo de acceso.
*/
function obtenerTipoAccesoSesionPrevencion() {
    doAjax.call(settings = {
        url: 'Servicios/ServiceUsuarios.asmx/obtenerTipoAccesoSesion'
    },
    params = {},
    function success(response) {
        tipoAcceso = response.d;
    },
    function complete(response) { },
    showLoading = false);
}

function fn_obtenerConfiguracionesPrevencion() {
    doAjax.call(settings = {
        url: 'Servicios/ServiceNom035.asmx/obtenerConfiguracionesGenerales'
    },
    params = { seccionName: 'PREVENCION_MATERIAL', variable: '' },
    function success(response) {
        var valoresFormatoJson = JSON.parse(response.d);

        if (valoresFormatoJson != "") {
            $.each(valoresFormatoJson, function (llave, valor) {
                if (valor.Variable == "BytesPorArchivo") {
                    globalLimiteBytesPorArchivoPrevencion = parseInt(valor.Valor);

                } else if (valor.Variable == "ExtensionesValidas") {
                    globalExtensionesValidasPrevencion = valor.Valor;
                }
            });
        }
    },
    function complete(response) { },
    showLoading = false);
}

function fn_asignaTipoAccionPrevencion() {
    var radioValue = $("input[name='radioButtonTipoAccion']:checked").val();
    var lblTipoAccionPrevencion = document.getElementById("lblTipoAccionPrevencion");
    if (radioValue == 1) {
        lblTipoAccionPrevencion.innerHTML = "Evento";
        globalPanelTipoAccionDescripciones.style.display = CONSTANTE_DISPLAY_NONE;
        globalDivBtnAsignarTipoAccion.style.display = CONSTANTE_DISPLAY_NONE;
        fn_muestraPanelCamposEvento();
    } else if (radioValue == 2) {
        lblTipoAccionPrevencion.innerHTML = "Recomendación";
        globalDivBtnAsignarTipoAccion.style.display = CONSTANTE_DISPLAY_NONE;
        globalPanelTipoAccionDescripciones.style.display = CONSTANTE_DISPLAY_NONE;
        fn_muestraPanelCamposRecomendacion();
    }

}

function fn_validacamposFilaSeleccionada(globalGrupoSeleccionado) {
    if (globalGrupoSeleccionado > 0) {
        var idEvento = document.getElementById("txtEvento-" + globalGrupoSeleccionado);
        var idDuracion = document.getElementById("txtDuracion-" + globalGrupoSeleccionado);
        var idFecha = document.getElementById("txtFechaEvento-" + globalGrupoSeleccionado + "-fecha");
        var idHoraInicio = document.getElementById("txtFechaEvento-" + globalGrupoSeleccionado + "-horaInicio");
        var idHoraFin = document.getElementById("txtFechaEvento-" + globalGrupoSeleccionado + "-horaFin");

        if (idEvento != null && idDuracion != null && idFecha != null &&
            idHoraInicio != null && idHoraFin != null) {
            if (idEvento.value.length == 0) {

                muestraMensajeGeneralSinBoton("Ingresa un nombre de evento.");

            } else if (idFecha.value.length == 0) {

                muestraMensajeGeneralSinBoton("Ingresa una fecha de evento.");
            }
            else if (idHoraInicio.value.length == 0) {

                muestraMensajeGeneralSinBoton("Ingresa una hora de inicio.");
            }
            else if (idHoraFin.value.length == 0) {

                muestraMensajeGeneralSinBoton("Ingresa una hora fin.");
            } else {
                return true;
            }

        }

    }
    return false;
}


/**
Valida si viene una rcomendación de plan de acción en la url:
rmon = idDelaRecomendacion  (dominio o categoria)
pAc = idPlanAccion id del plan de accion
trem = tipoRecomendacion (dominio o categoria para saber a que tabla buscar), 
tiA = TipoAccion: (1) Agregar acción, (2) Configurar acción.
ivel= id nivel de prioridad (1.- Organizacional) (2.-Grupal) (3.-Individual)
iRecat = id recomendacion en el catalogo de recomendaciones.
mod = modulo de donde proviene la peticion (1 alta),(4 modificacion)
ice = ciclo de evaluacion
**/
function fn_validaRecomendacionesPlanAccion() {

    globalIdModulo = globalHiddenModulo.value;
    globalIdPlanDeAccion = globalHiddenIdPlanAccion.value;
    globalTipoAccionPlanAccion = globalHiddenTipoAccion.value;
    globalCicloEvaluacionPlanAccion = globalHiddenIdCicloEvaluacion.value;


    if ("2".localeCompare(globalTipoAccionPlanAccion) == 0) {
        globalIdRecomendacionPlanAccion = globalHiddenIdRecomendacionGeneral.value;
        globalTipoRecomendacionPlanAccion = globalHiddenTipoRecomendacion.value;
        globalIdPlanDeAccion = globalHiddenIdPlanAccion.value;

        globalIdNivelPrioridadPlanAccion = globalHiddenIdNivel.value;
        globalIdRecomendacionCatalogo = globalHiddenIdRecomendacionCatalogo.value;

        if (fn_PlanDeAccionValido(globalIdRecomendacionPlanAccion, globalIdPlanDeAccion,
            globalTipoRecomendacionPlanAccion, globalTipoAccionPlanAccion, globalIdNivelPrioridadPlanAccion)) {

            fn_validaInfoPlanAgregarAccion(globalIdPlanDeAccion);
            switch (globalTipoAccionPlanAccion) {
                //Case 1: agregar accion
                case "1":
                    globalPanelEventosPrevencion.style.display = CONSTANTE_DISPLAY_BLOCK;
                    globalDivBtnAsignarTipoAccion.style.display = CONSTANTE_DISPLAY_BLOCK;
                    break;
                    // Case 2: configurar accion
                case "2":
                    fn_obtenerIformacioRecomendacionPlanAccion();
                    break;
            }
        } else {
            globalIdRecomendacionPlanAccion = 0;
            globalTipoRecomendacionPlanAccion = "";
            globalIdPlanDeAccion = 0;
            globalTipoAccionPlanAccion = "";
            globalIdNivelPrioridadPlanAccion = 0;
            globalIdRecomendacionCatalogo = 0;
            globalPanelEventosPrevencion.style.display = CONSTANTE_DISPLAY_BLOCK;
            globalDivBtnAsignarTipoAccion.style.display = CONSTANTE_DISPLAY_BLOCK;
        }


    } else if ("1".localeCompare(globalTipoAccionPlanAccion) == 0) {
        globalIdPlanDeAccion = globalHiddenIdPlanAccion.value;
        fn_validaInfoPlanAgregarAccion(globalIdPlanDeAccion);
        globalPanelEventosPrevencion.style.display = CONSTANTE_DISPLAY_BLOCK;
        globalDivBtnAsignarTipoAccion.style.display = CONSTANTE_DISPLAY_BLOCK;

    } else {
        globalIdRecomendacionPlanAccion = 0;
        globalTipoRecomendacionPlanAccion = "";
        globalIdPlanDeAccion = 0;
        globalTipoAccionPlanAccion = "";
        globalIdNivelPrioridadPlanAccion = 0;
        globalIdRecomendacionCatalogo = 0;
        globalPanelEventosPrevencion.style.display = CONSTANTE_DISPLAY_BLOCK;
        globalDivBtnAsignarTipoAccion.style.display = CONSTANTE_DISPLAY_BLOCK;
    }
}


function fn_validaRecomendacionesModificacion() {

    globalIdModulo = globalHiddenModulo.value;
    globalIdPlanDeAccion = globalHiddenIdPlanAccion.value;
    globalTipoAccionPlanAccion = globalHiddenTipoAccion.value;
    globalCicloEvaluacionPlanAccion = globalHiddenIdCicloEvaluacion.value;
    globalIdRecomendacionPlanAccion = globalHiddenIdRecomendacionGeneral.value
    globalTipoRecomendacionPlanAccion = globalHiddenTipoRecomendacion.value;
    globalIdNivelPrioridadPlanAccion = globalHiddenIdNivel.value == 0 ? 1 : globalHiddenIdNivel.value;
    globalIdRecomendacionCatalogo = globalHiddenIdRecomendacionCatalogo.value;

    // Para el caso de prevenir globalIdRecomendacionCatalogo contiene el id de evento en tb_evento
    if ("prevenir".localeCompare(globalTipoRecomendacionPlanAccion) == 0 && globalIdRecomendacionCatalogo > 0) {
        globalIdRecomendacionPlanAccion = globalIdRecomendacionCatalogo;
        idEvento = globalIdRecomendacionCatalogo;
    }


    if (fn_PlanDeAccionValido(globalIdRecomendacionPlanAccion, globalIdPlanDeAccion,
        globalTipoRecomendacionPlanAccion, globalTipoAccionPlanAccion,
        globalIdNivelPrioridadPlanAccion)) {

        fn_validaInfoPlanAgregarAccion(globalIdPlanDeAccion);
        consultaInformacionRecomendacion(globalIdRecomendacionPlanAccion);


    } else {
        globalPanelModificacionPrevencion.style.display = CONSTANTE_DISPLAY_BLOCK;
        fn_BuscaPrevenciones(4);
    }
}

function consultaInformacionRecomendacion(idRecomendacion) {
    let idCentroDeTrabajo = globalDdlCentroDeTrabajo.value;
    globalDivBtnGuardarCancelar.style.display = CONSTANTE_DISPLAY_NONE;
    globalPanelConsultaPrevencion.style.display = CONSTANTE_DISPLAY_NONE;

    doAjax.call(settings = {
        url: URL_PREVENCION_CONSULTA_RECOMENDACION
    },
   params = {
       idPlanAccion: globalIdPlanDeAccion, idRecomendacion: idRecomendacion,
       tipoRecomendacion: globalTipoRecomendacionPlanAccion, idCentroDeTrabajo: idCentroDeTrabajo, tipoAcceso: tipoAcceso
   },
   function success(response) {
       if (response != null && response.d != null) {
           fn_llenaInfoModificacionPrevencion(response.d);
       }
   },
   function complete(response) { },
   showLoading = true);
}

/**
Otiene la información general del plan de accion.
**/
function fn_validaInfoPlanAgregarAccion(idPlanDeAccion) {
    doAjax.call(settings = {
        url: URL_OBTENER_INFO_PLAN_ACCION
    },
    params = { idPlanDeAccion: idPlanDeAccion },
    function success(response) {
        if (response != null && response.d != null) {
            globalTxtCodigoPlanAccion.value = response.d.codigoPlanAccion;
            globalDdlEstatusPlanAccion.options[(0)] = new Option(response.d.estatusPlan);
            globalFiltroCodigoPlanAccion.style.display = CONSTANTE_DISPLAY_BLOCK;
            globalFiltroEstatusPlanAccion.style.display = CONSTANTE_DISPLAY_BLOCK;
        }
    },
    function complete(response) { },
    showLoading = true);
}

/** 
Obtiene la informacion de la recomendacion generada en plan de accion.
**/
function fn_obtenerIformacioRecomendacionPlanAccion() {
    var solicitud = fn_generarObjetoRecomendacion();

    doAjax.call(settings = {
        url: URL_OBTENER_INFO_RECOMENDACION
    },
    params = { solicitud: solicitud },
    function success(response) {
        if (response != null && response.d != null) {
            fn_muestraVistaPorNivelPlanAccion(globalIdNivelPrioridadPlanAccion, response.d);
        }
    },
    function complete(response) { },
    showLoading = true);
}

/**
**/
function fn_muestraVistaPorNivelPlanAccion(globalIdNivelPrioridadPlanAccion, recomendacion) {
    switch (globalIdNivelPrioridadPlanAccion) {
        // case 3 = Tercer nivel (individual)
        case "3":
            fn_LlenaDatosNivelTres(recomendacion);
            fn_muestraVistaNivelTres();
            break;
            //Case 1y 2: segundo y primer nivel.
        case "1":
        case "2":
            fn_obtenerDatosNivelUnoDos(recomendacion);
            break;
    }
}

/**
Obtiene la informacion de la recomendacion: numero de trabajadores asignados al grupo
y muestra la pantalla para configurar los participantes.
**/
function fn_obtenerDatosNivelUnoDos(recomendacion) {
    if (recomendacion.trabajadoresAsignados.length > 0) {
        globalListaTrabajadoresRecomendacion = recomendacion.trabajadoresAsignados;
        globalTrabajadoresPorRecomendacion = recomendacion.trabajadoresAsignados.length;
        var participantes = 1;

        if (globalTrabajadoresPorRecomendacion > 10) {
            participantes = Math.ceil(globalTrabajadoresPorRecomendacion / 10);
        }
        globalInputParticipantesRecomendacion.value = participantes;
        globalLblTrabajadoresRecomendacion.innerHTML = "Se encontraron <b>" + globalTrabajadoresPorRecomendacion + "</b> participantes para el tipo de acción: <b>Recomendación</b>";
        globalDivMensajeGruposPlanAccion.style.display = CONSTANTE_DISPLAY_BLOCK;
        fn_llenaDatosNivelUnoDos(recomendacion);
        fn_muestraCamposPlanAccion(recomendacion)
    }
}

/**
Obtiene la informacion general de la recomendacion.
**/
function fn_llenaDatosNivelUnoDos(recomendacion, trabajadoresAsignados) {
    globalTxtNombreEvento.value = recomendacion.descRecomendacion;
    globalDdlEventosPrevencion.value = recomendacion.claveTipoEvento;
    if (recomendacion.idCategoria > 0) {
        globalIdCategoriaRecomendacion = recomendacion.idCategoria;
    }
    if (recomendacion.idDominio > 0) {
        globalIdDominioRecomendacion = recomendacion.idDominio;
    }
}

/**
Crea una fila para el grupo según los datos de la recomendación
**/
function fn_agregarFilasDeGruposRecomendacion(trabajadores, cupo) {
    globalPanelTablaGrupos.style.display = CONSTANTE_DISPLAY_BLOCK;
    let table = jqueryTablaAsignacionGrupal.DataTable();
    table.row.add([
            '<input  type="text" id="txtNombreGrupo_' + globalRoeCounterGrupos + '" name="txtNombreGrupo_' + globalRoeCounterGrupos + '" maxlength="30" class="campos_importantes" />',
            fn_generaDateTimePicker(""),
            fn_generaDateTimePickerHoraInicio(""),
            fn_generaDateTimePickerHoraFin(""),
            '<label id="lblDuracion_' + globalRoeCounterGrupos + '" maxlength="10"  disabled="disabled"/>',
            '<label id="lblTrabjadoresAsignados_' + globalRoeCounterGrupos + '" maxlength="3" disabled="disabled">' + trabajadores + "/" + cupo + '</label>',
            '<button class="btn btn-red" type="button" id="lblAsignarTrabajadores_' + globalRoeCounterGrupos + cursorIdentificacion + ' " onclick ="fn_mostrarAsignacionGrupal();" style="display: block">Asignar</button>',
            "<span " + cursorIdentificacion + "><img src='AppTema/images/icon-borrar.png' id='0' class='borra_fila' ></span>",

    ]).draw(false);
    fn_iniciaDateTimePickerFechaInicio();
    fn_iniciaDateTimePickerHoraInicio();
    fn_iniciaDateTimePickerHoraFin();
    globalRoeCounterGrupos++;
}

/**
Valida los datos de la recomendación y los muestra en pantalla.
**/
function fn_muestraDatosNivelUnoDos() {
    if (globalInputParticipantesRecomendacion.value > 0) {

        globalLblMsnTrabajadoresRecomendacion.hide();
        fn_llenaGruposRecomendacion();
        globalDivMensajeGruposPlanAccion.style.display = CONSTANTE_DISPLAY_NONE;
        globalTxtNumeroDeEmpleadosPorGrupo.value = globalInputParticipantesRecomendacion.value;
        $("#radioBtnRecomendacionPrevencion").prop("checked", true);
        globalPanelEventosPrevencion.style.display = CONSTANTE_DISPLAY_BLOCK;
        lblTipoAccionPrevencion.innerHTML = "Recomendación";
        globalDivBtnAsignarTipoAccion.style.display = CONSTANTE_DISPLAY_NONE;
        globalPanelTipoAccionDescripciones.style.display = CONSTANTE_DISPLAY_NONE;
        $("#radioBtnAsignacion_2").prop("checked", true);
        $("#radioBtnPlanPre_1").prop("checked", true);
        document.getElementById("divRadioBtnAsignacion_2").style.display = CONSTANTE_DISPLAY_BLOCK;
        document.getElementById("divRadioBtnAsignacion_1").style.display = CONSTANTE_DISPLAY_NONE;
        fn_muestraPanelCamposRecomendacion(function () {
            globalDdlCategoriaPrevencion.value = globalIdCategoriaRecomendacion.toString();
            globalDdlDominioPrevencion.value = globalIdDominioRecomendacion.toString();
        });
        fn_muestraAsignacionGrupal();
    } else {
        globalLblMsnTrabajadoresRecomendacion.show();
        globalLblMsnTrabajadoresRecomendacion.html("El número de participantes por grupo debe ser mayor a cero.")
        .css({
            "color": "#CD5C5C"
        });
    }

}

/**
Crear los grupos de acuerdo a la configuracion elegida por el usuario y la recomendacion.
**/
function fn_llenaGruposRecomendacion() {
    var trabajadores = 0;
    var contadorGrupos = 0;
    var objetoEmpleado;
    var contadorParticipantes = 1;
    var participantes = globalInputParticipantesRecomendacion.value;
    var gruposACrear = Math.ceil(globalTrabajadoresPorRecomendacion / participantes)

    for (var x = 0; x < gruposACrear; x++) {
        contadorGrupos = x + 1;
        if (globalListaTrabajadoresRecomendacion.length > 0) {
            for (var y = 0; y < globalListaTrabajadoresRecomendacion.length; y++) {
                if (contadorParticipantes <= participantes) {
                    trabajadores++;
                    objetoEmpleado = generarObjetoEmpleado(globalListaTrabajadoresRecomendacion[y].IdEmpleado);
                    globalListaDeTrabajadoresPorGrupos.push({
                        objetoEmpleado: objetoEmpleado, indexGrupo: "rowGrupo_" + contadorGrupos
                    });
                    globalListaTrabajadoresRecomendacion.splice(y, 1);
                    y--;
                    contadorParticipantes++;
                } else {
                    contadorParticipantes = 1;
                    break;
                }
            }
        }
        fn_agregarFilasDeGruposRecomendacion(trabajadores, participantes);
        trabajadores = 0;
    }
}

/**
Oculta un mensaje  en pantalla y valida  si hay que redirigir a Plan de accion.
**/
function fn_ocultarMensajeGruposPlanAccion() {
    globalDivMensajeGruposPlanAccion.style.display = CONSTANTE_DISPLAY_NONE;
    fn_irAPlanDeAccion();
}

/**
Obtiene los datos de la recomendacion de nivel 3(Individual)
**/
function fn_LlenaDatosNivelTres(recomendacion) {
    globalTxtNombreEvento.value = recomendacion.descRecomendacion;
    globalDdlEventosPrevencion.value = recomendacion.claveTipoEvento;
    globalTxtNombreTrabajadorIndividual.value = recomendacion.empleado.nombreCompletoEmpleado;
    globalTxtNombreTrabajadorIndividual.name = recomendacion.empleado.IdEmpleado;
    $("#radioBtnAsignacion_1").prop("checked", true);
    $("#radioBtnPlanPre_2").prop("checked", true);
    document.getElementById("divRadioBtnAsignacion_1").style.display = CONSTANTE_DISPLAY_BLOCK;
    document.getElementById("divRadioBtnAsignacion_2").style.display = CONSTANTE_DISPLAY_NONE;
    fn_muestraAsignacionIndividual();
    fn_muestraCamposPlanAccion(recomendacion);
}

/**
Muestra la vista correspondiente al nivel 3
**/
function fn_muestraVistaNivelTres() {
    $("#radioBtnEventoPrevencion").prop("checked", true);
    globalPanelEventosPrevencion.style.display = CONSTANTE_DISPLAY_BLOCK;
    lblTipoAccionPrevencion.innerHTML = "Evento";
    globalPanelTipoAccionDescripciones.style.display = CONSTANTE_DISPLAY_NONE;
    globalDivBtnAsignarTipoAccion.style.display = CONSTANTE_DISPLAY_NONE;
    btnAsignarIndividual.disabled = true;
    fn_muestraPanelCamposEvento();


}

function fn_muestraCamposPlanAccion(recomendacion) {
    globalTxtClasificacionPlan.value = globalHiddendDesClasificacion.value;
    llenaNivelPrioridadPlanAccion();
    fn_obtenerHtmlColorNivelRiesgoResultado(recomendacion.desNivelRiesgo);
    globaldivNivelPrioridad.style.display = CONSTANTE_DISPLAY_BLOCK;
    globalDivClasificacionPlan.style.display = CONSTANTE_DISPLAY_BLOCK;
    globalDivNivelRiesgo.style.display = CONSTANTE_DISPLAY_BLOCK;
}

/*
fn_obtenerHtmlColorNivelRiesgoResultado

Función que obtine el texto html para insertar un color dependiendo el caso:
NULO,BAJO,MEDIO,ALTO,MUY ALTO, POSITIVO,NEGATIVO.
*/
function fn_obtenerHtmlColorNivelRiesgoResultado(resultado) {
    let textClass;
    switch (resultado) {
        case CONSTANTE_NULO:
            textClass = 'zeroRiskResult';
            break;
        case CONSTANTE_BAJO:
            textClass = 'lowRiskResult';
            break;
        case CONSTANTE_MEDIO:
            textClass = 'mediumRiskResult';
            break;
        case CONSTANTE_ALTO:
            textClass = 'highRiskResult';
            break;
        case CONSTANTE_MUY_ALTO:
            textClass = 'veryHighRiskResult';
            break;
        case CONSTANTE_POSITIVO:
            textClass = 'veryHighRiskResult';
            break;
        case CONSTANTE_NEGATIVO:
            textClass = 'lowRiskResult';
            break;
        default:
            textClass = '';
            break;
    }

    globalLblNivelRiesgoPlan.innerHTML = resultado;
    globalLblNivelRiesgoPlan.style.display = "inline-block";
    if (!''.localeCompare(textClass) == 0) {
        globalLblNivelRiesgoPlan.classList.add(textClass);
    }


}

function llenaNivelPrioridadPlanAccion() {
    switch (globalIdNivelPrioridadPlanAccion) {
        case "1":
            globalTxtNivelPrioridadPlan.value = "Primero";
            break;
        case "2":
            globalTxtNivelPrioridadPlan.value = "Segundo";
            break;
        case "3":
            globalTxtNivelPrioridadPlan.value = "Tercero";
            break;
    }
}

/** 
Genera un objeto similar al existente en la Entidad EntRecomendacionesPlanAccion.
**/
function fn_generarObjetoRecomendacion() {
    return {
        idPlanAccion: globalIdPlanDeAccion,
        idPlanAccionRecomendacion: globalIdRecomendacionPlanAccion,
        tipoRecomendacion: globalTipoRecomendacionPlanAccion,
        idNivelPrioridad: globalIdNivelPrioridadPlanAccion,
        idRecomendacionCatalogo: globalIdRecomendacionCatalogo,
    }
}

/**
Valida que los parametros de Plan de accion sean correctos.
**/
function fn_PlanDeAccionValido(idRecomendacion, idPlanDeAccion, tipoDeRecomendacion, tipoAccionPrevenir, idNivel) {
    return idRecomendacion > 0 && idPlanDeAccion > 0 &&
            !"".localeCompare(tipoDeRecomendacion.trim()) == 0
            && tipoAccionPrevenir > 0 && idNivel > 0;
}


function fn_ValidaModuloPrevencion() {
    switch (modulo) {
        case "Alta":
            fn_obtenerEventosPrevencion();
            fn_validaRecomendacionesPlanAccion();
            globalDivTipoAcccionPre.style.display = CONSTANTE_DISPLAY_BLOCK;
            globalPanelFiltrosPrevencion.style.display = CONSTANTE_DISPLAY_BLOCK;
            break;
        case "Baja":
            globalPanelBajaPrevencion.style.display = CONSTANTE_DISPLAY_BLOCK;
            fn_BuscaPrevenciones(modulo);
            break;
        case "Consulta":
            if (tipoAcceso == "Colaborador") {
                globalConsultaInfoPrevencion.style.display = CONSTANTE_DISPLAY_BLOCK;
                globalDivBtnConfirmarEvento.style.display = CONSTANTE_DISPLAY_BLOCK;
                var idEventoTrabajador = getQueryStringValue("preTra");
                consultaInfoPrevencion(idEventoTrabajador);
            } else {
                globalDivBtnAsignarTipoAccion.style.display = CONSTANTE_DISPLAY_NONE;
                globalPanelConsultaPrevencion.style.display = CONSTANTE_DISPLAY_BLOCK;
                globalDivBtnConbsulta.style.display = CONSTANTE_DISPLAY_NONE;
                fn_BuscaPrevenciones(modulo)
            }

            break;
        case "Modificaciones":
            fn_obtenerEventosPrevencion();
            globalDivBtnAsignarTipoAccion.style.display = CONSTANTE_DISPLAY_NONE;
            globalDivTipoAcccionPre.style.display = CONSTANTE_DISPLAY_NONE;
            fn_validaRecomendacionesModificacion();
            break;
    }
}


function getQueryStringValue(key) {
    return decodeURIComponent(window.location.search.replace(new RegExp("^(?:.*[&\\?]" + encodeURIComponent(key).replace(/[\.\+\*]/g, "\\$&") + "(?:\\=([^&]*))?)?.*$", "i"), "$1"));
}

/**
** Función que se encarga de llenar llenar el campo ddlAreaDetrabajo
**/
function fn_llenarOpcionesAreas(idCentroDeTrabajo) {
    try {
        doAjax.call(settings = {
            url: CONSTANTE_URL_NIVELES
        },
        params = { idAccion: 3, idCentroDeTrabajo: idCentroDeTrabajo },
        function success(response) {
            if (response != null && response.d != null && response.d.length > 0) {
                response.d.forEach(function (nivel) {
                    if (CONSTANTE_AREA.localeCompare(nivel.descripcion) == 0) {
                        let countAreas = 0;
                        nivel.subNiveles.forEach(function (area) {
                            globalDdlAreasDeTrabajo.options[(countAreas += 1)] =
                                new Option(area.descripcion, area.idNivel);
                        });
                    }
                });
            }
        },
        function complete(response) { },
        showLoading = true);
    } catch (err) {
        muestraMensajeGeneralSinBoton(globalErrorMessage + " (fp-1)");
    }
}

/**
** Se encarga de limpiar las opciones del campo ddlAreaDeTrabajo
**/
function fn_LimpiarOpcionesAreas() {
    $('#ddlAreaDeTrabajo')
        .empty()
        .append(CONSTANTE_DEFAULT_OPTIONS);
}


/**
** Función que se encarga de llenar llenar el campo ddlAreaDetrabajo
**/
function fn_obtenerEventosPrevencion() {
    try {
        doAjax.call(settings = {
            url: CONSTANTE_URL_EVENTOS
        },
        params = {},
        function success(response) {
            if (response != null && response.d != null && response.d.length > 0) {
                let countEventos = 0;
                response.d.forEach(function (evento) {
                    globalDdlEventosPrevencion.options[(countEventos += 1)] =
                                new Option(evento.valor, evento.clave);
                });
            }
        },
        function complete(response) { },
        showLoading = true);
    } catch (err) {
        muestraMensajeGeneralSinBoton(globalErrorMessage + " (fp-2)");
    }
}




function fn_mostrarAsignacionIndividual() {

    if (fn_validaAsignacionIndividual()) {
        fn_obtenerEmpleadosPrevencion();
        globalModalAsignacionIndividual.style.display = CONSTANTE_DISPLAY_BLOCK;
    }
}
function fn_ocultarModalAsignacionIndividual() {
    globalModalAsignacionIndividual.style.display = CONSTANTE_DISPLAY_NONE;
}


/**
** Función que se encarga de llenar llenar el campo ddlAreaDetrabajo
**/
function fn_obtenerEmpleadosPrevencion() {
    try {
        jqueryTablaAsignacionIndividual.DataTable().clear().draw();
        let idEmpresa = doAjax.obtenerIdentificadorEmpresa();
        let idCentroDeTrabajo = globalDdlCentroDeTrabajo.value;

        doAjax.call(settings = {
            url: CONSTANTE_URL_OBTENER_EMPLEADOS
        },
        params = { idEmpresa: idEmpresa, idCentroDeTrabajo: idCentroDeTrabajo },
        function success(response) {
            if (response != null && response.d != null && response.d.length > 0) {
                let countAreas = 0;
                response.d.forEach(function (empleado) {

                    jqueryTablaAsignacionIndividual.dataTable().fnAddData([
                        empleado.noColaborador,
                        empleado.NombreCompleto,
                        empleado.area,
                        ' <input type="radio" name="radioButtonAsignacionIndividual" value="' + empleado.NombreCompleto + '" id="' + empleado.IdEmpleado + '"/>']);
                });
            }
        },
        function complete(response) { },
        showLoading = true);
    } catch (err) {
        muestraMensajeGeneralSinBoton(globalErrorMessage + " (fp-1-1)");
    }
}

function fn_asignarTrabajador() {
    var empleadoSeleccionado = fn_obtenerIdButtonSeleccionado();
    if (empleadoSeleccionado.length > 0 && empleadoSeleccionado.length == 1) {
        globalTxtNombreTrabajadorIndividual.value = empleadoSeleccionado[0].nombre;
        globalTxtNombreTrabajadorIndividual.name = empleadoSeleccionado[0].idEmpleado;
        fn_ocultarModalAsignacionIndividual();
    } else {

        //muestraMensajeGeneralSinBoton('Por favor seleccione un empleado.');
    }


}

function fn_obtenerIdButtonSeleccionado() {
    var empleado = [];
    $("#tablaAsignacionIndividual input:radio:checked").map(function () {
        empleado.push({
            idEmpleado: parseInt($(this).attr("id")), nombre: $(this).attr("value")
        });
    });
    return empleado;
}

function fn_muestraAsignacionIndividual() {
    jqueryTablaAsignacionGrupal.DataTable().clear().draw();
    globalPanelIndividual.style.display = CONSTANTE_DISPLAY_BLOCK;
    globalPanelGrupal.style.display = CONSTANTE_DISPLAY_NONE;
    globalPanelTablaGrupos.style.display = CONSTANTE_DISPLAY_NONE;

}

function fn_muestraAsignacionGrupal() {
    globalPanelIndividual.style.display = CONSTANTE_DISPLAY_NONE;
    globalPanelGrupal.style.display = CONSTANTE_DISPLAY_BLOCK;
}




function fn_validaCamposRequeridosEvento() {

    if ("0".localeCompare(globalDdlEventosPrevencion.value.trim()) == 0) {
        muestraMensajeGeneralSinBoton(CONSTANTE_MENSAJE_EVENTO_REQUERIDO);

    } else if (CONSTANTE_VACIA.localeCompare(globalTxtNombreEvento.value.trim()) == 0
        || globalTxtNombreEvento.value.trim().length < 5) {
        muestraMensajeGeneralSinBoton(CONSTANTE_MENSAJE_NOMBRE_REQUERIDO);

    } else if (CONSTANTE_VACIA.localeCompare(globalTxtSedeUbicacion.value.trim()) == 0) {
        muestraMensajeGeneralSinBoton(CONSTANTE_MENSAJE_NOMBRE_SEDE_UBICACION);

    } else if (!fn_validaTipoFormato()) {
        muestraMensajeGeneralSinBoton(CONSTANTE_MENSAJE_NOMBRE_TIPO_FORMATO);

    } else if (CONSTANTE_VACIA.localeCompare(globalTxtFechaInicioEventoPrevencion.value.trim()) == 0) {
        muestraMensajeGeneralSinBoton(CONSTANTE_MENSAJE_FECHA_INICIO_EVENTO);

    } else if (CONSTANTE_VACIA.localeCompare(globalTxtFechaVigenciaPrevencion.value.trim()) == 0) {
        muestraMensajeGeneralSinBoton(CONSTANTE_MENSAJE_FECHA_VIGENCIA_EVENTO);

    } else if (!fn_validaPlanPreventivo()) {
        muestraMensajeGeneralSinBoton(CONSTANTE_MENSAJE_PLAN_PREVENTIVO);
    } else if (CONSTANTE_VACIA.localeCompare(globalTxtComentariosEventoPrevencion.value.trim()) == 0
        || globalTxtComentariosEventoPrevencion.value.length < 15) {

        muestraMensajeGeneralSinBoton(CONSTANTE_MENSAJE_COMENTARIOS);

    } else if (!fn_validaTipoAsignacion()) {
        muestraMensajeGeneralSinBoton(CONSTANTE_MENSAJE_ASIGNACION);
    } else if (!fn_validaFechaVigenciaPrevencion()) {

    } else {
        return true;
    }
    return false;
}

function fn_validaTipoFormato() {
    let tipoFormato = $('input[name=radioButtonTipoFormato]:checked', '#panelEventosPrevencion').val();
    return tipoFormato != undefined;
}

function fn_validaPlanPreventivo() {
    let plan = $('input[name=radioButtonPreventivo]:checked', '#panelEventosPrevencion').val();
    return plan != undefined;
}

function fn_validaTipoAsignacion() {
    let asignacion = $('input[name=radioButtonTipoAsignacion]:checked', '#panelEventosPrevencion').val();
    return asignacion != undefined;
}


function fn_guardarEventoPrevencion() {

    let tipoAccion = fn_obtenerTipoAccion();
    let tipoAsignacion = fn_obtenerTipoAsignacion();

    if (fn_validaCamposRequeridosEvento()) {
        if ("1".localeCompare(tipoAccion) == 0) {//evento

            fn_guardaEventoPrevencion(tipoAsignacion);

        } else if ("2".localeCompare(tipoAccion) == 0) { //recomendacion

            fn_guardaRecomendacionPrevencion(tipoAsignacion);
        }
    }

    controlarModalArchivos.reiniciarContenedorModales();
}

function fn_guardaRecomendacionPrevencion(asignacion) {
    if (fn_validaCamposRecomendacion()) {
        if (asignacion == 1 && fn_validaCamposAsignacionIndividual()) {
            fn_enviarGuardarEventoArchivo();
        } else if (asignacion == 2) {
            fn_guardaEventoGrupal();
        }
    }
}


function fn_guardaEventoPrevencion(asignacion) {
    if (asignacion == 1) {//individual
        if (fn_validaCamposAsignacionIndividual()) {
            fn_enviarGuardarEventoArchivo();
        }
    } else if (asignacion == 2) { //grupal
        fn_guardaEventoGrupal();
    }
}

function fn_modificaEventoIndividual() {
    if (fn_validaCamposAsignacionIndividual()) {
        try {

            fn_modificarGuardarEventoArchivo();
        } catch (err) {
            muestraMensajeGeneralSinBoton(globalErrorMessage + " (fp-1-e-a1)");
        }
    }
}

/**
Guarda toda la información del evento.
**/
function fn_enviarGuardarEventoArchivo() {

    let idEmpleado = CONSTANTE_VACIA.localeCompare(globalTxtNombreTrabajadorIndividual.name) == 0 ? 0 : globalTxtNombreTrabajadorIndividual.name;
    let idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    var evento = fn_generarObjetoEvento(idEmpleado, idEmpresa, globalListaDeGruposPorEvento);
    var event = JSON.stringify(evento);
    var Data = new FormData();
    var archivo = globalBtnAdjuntarMaterialPrevencion.files[0];
    var evidencia = globalBtnAdjuntarEvidenciaPrevencion.files[0];

    Data.append("eliminarEvidencia", globalEliminarEvidencia);
    Data.append("eliminarMaterial", globalEliminarMaterial);
    Data.append("material", archivo);
    Data.append("evidencia", evidencia);
    Data.append('evento', event);
    Data.append('modificacion', 3);

    doAjax.call(settings = {
        url: 'Servicios/ServicePrevencion.asmx/guardarEventoPrevencion',
        dataType: 'xml'
    },
    params = Data,
    function success(response) {
        var elemento = response.documentElement.textContent;
        if (response != null && elemento != null && "1".localeCompare(elemento) == 0) {
            let tipoAccion = fn_obtenerTipoAccion();
            if (modulo == "Alta") {
                fn_reiniciaPantallaPrevencion();
                muestraMensajeGeneralSinBoton('{tipoAccion} se guardo correctamente'.replace('{tipoAccion}', tipoAccion == 1 ? 'El evento' : 'La recomendacion'));
                globalDivBtnAsignarTipoAccion.style.display = CONSTANTE_DISPLAY_BLOCK;
                fn_irAPlanDeAccion();
            } else if (modulo == "Modificaciones") {
                if ("3".localeCompare(elemento) == 0) {
                    muestraMensajeGeneralSinBoton('Algunos datos del evento no se actualizaron correctamente. Por favor revise la información.');
                    fn_reiniciaPantallaPrevencion();
                    fn_reiniciaPantallaModificacion();
                    fn_limpiaVariablesPlanAccion();


                } else if (fn_validaEstatusEvento()) {
                    document.getElementById('lblMensajeFinalizarEvento').innerHTML = '¿Desea finalizar {tipoAccion} ?'.replace('{tipoAccion}', tipoAccion == 1 ? 'el evento' : 'la recomendacion');
                    globalMensajeFinalizarPrevencion.style.display = 'block';
                }
                else {
                    muestraMensajeGeneralSinBoton('{tipoAccion} se modifico correctamente'.replace('{tipoAccion}', tipoAccion == 1 ? 'El evento' : 'La recomendacion'));
                    fn_reiniciaPantallaPrevencion();
                    fn_reiniciaPantallaModificacion();
                    fn_limpiaVariablesPlanAccion();

                }             
            }
            else {
                muestraMensajeGeneralSinBoton('Ocurrió un problema guardando los datos del evento, por favor contacte al administrador');
                fn_limpiaVariablesPlanAccion();

            }
        } else if (response != null && elemento != null && "8".localeCompare(elemento) == 0) {
             muestraMensajeGeneralSinBoton('Es necesario crear un ciclo de evaluación para poder guardar un evento.');

    }
    },
    function complete(response) { },
    showLoading = true);
}

function fn_reiniciaPantallaModificacion() {
    globalMensajeFinalizarPrevencion.style.display = CONSTANTE_DISPLAY_NONE;
    globalPanelEventosPrevencion.style.display = CONSTANTE_DISPLAY_NONE;
    globalDivBtnModificarCancelar.style.display = CONSTANTE_DISPLAY_NONE;
    globalPanelFiltrosPrevencion.style.display = CONSTANTE_DISPLAY_BLOCK;
    globalPanelModificacionPrevencion.style.display = CONSTANTE_DISPLAY_BLOCK;
    if (globalIdPlanDeAccion > 0) {
        fn_irAPlanDeAccion();
    } else {
        fn_BuscaPrevenciones(modulo)
    }
}

function fn_actualizarEstatusEvento() {

    let idEmpleado = CONSTANTE_VACIA.localeCompare(globalTxtNombreTrabajadorIndividual.name) == 0 ? 0 : globalTxtNombreTrabajadorIndividual.name;
    let idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    var evento = fn_generarObjetoEvento(idEmpleado, idEmpresa, globalListaDeGruposPorEvento);
    var event = JSON.stringify(evento);
    doAjax.call(settings = {
        url: 'Servicios/ServicePrevencion.asmx/actualizarEstatusEvento',
    },
        params = { idEvento: idEvento, evento: evento },
        function success(response) {
            let tipoAccion = fn_obtenerTipoAccion();
            if (response.d) {
                fn_reiniciaPantallaPrevencion();
                fn_reiniciaPantallaModificacion();
                muestraMensajeGeneralSinBoton('{tipoAccion} se modifico correctamente'.replace('{tipoAccion}', tipoAccion == 1 ? 'El evento' : 'La recomendacion'));
            } else {
                muestraMensajeGeneralSinBoton('Ocurrió un problema para actualizar el estatus del evento.');
            }
            fn_limpiaVariablesPlanAccion();

        },
        function complete(response) { },
        showLoading = true);


}
    function fn_validaEstatusEvento(){
        return globalHiddenDescEstatusEvento.value != undefined
        && globalHiddenDescEstatusEvento.value != null
        && !''.localeCompare(globalHiddenDescEstatusEvento.value) == 0
        && !'Finalizado'.localeCompare(globalHiddenDescEstatusEvento.value)==0
        && globalHiddenTieneEvidencia.value != undefined
        && globalHiddenTieneEvidencia.value != null
        && !''.localeCompare(globalHiddenTieneEvidencia.value) == 0;
    }

/**
Valida si es necesario redirigir a Plan de accion
**/
function fn_irAPlanDeAccion() {
    if (globalIdModulo == 1) {
        location.href = "./WfPlanDeAccion.aspx?accion=1&iPa=" + globalIdPlanDeAccion + "&ice=" + globalCicloEvaluacionPlanAccion;
    } else if (globalIdModulo == 4) {
        location.href = "./WfPlanDeAccion.aspx?accion=4&iPa=" + globalIdPlanDeAccion + "&ice=" + globalCicloEvaluacionPlanAccion;
    }
}

function fn_cancelarModificarPrevencionEstatus() {
    let tipoAccion = fn_obtenerTipoAccion();
    muestraMensajeGeneralSinBoton('{tipoAccion} se modifico correctamente'.replace('{tipoAccion}', tipoAccion == 1 ? 'El evento' : 'La recomendacion'));
    fn_cancelarModificarPrevencion();
}
/**
Reinicia los valores por defecto de la pantalla.
**/
function fn_reiniciaPantallaPrevencion() {
    fn_irAPlanDeAccion();
    fn_clearInputFileCargarArchivos();
    fn_clearInputFileCargarArchivosEvidencia();
    globalPanelCamposEvento.style.display = CONSTANTE_DISPLAY_NONE;
    globalDivBtnGuardarCancelar.style.display = CONSTANTE_DISPLAY_NONE;
    globalPanelGrupal.style.display = CONSTANTE_DISPLAY_NONE;
    jqueryTablaAsignacionGrupal.DataTable().clear().draw();
    jqueryTablaAsignacionTrabajadorGrupal.DataTable().clear().draw();
    jqueryTablaAsignacionIndividual.DataTable().clear().draw();
    fn_limpiaCamposEventoPrevencion();
    globalListaDeGruposPorEvento = [];
    globalListaDeTrabajadoresPorGrupos = [];
    globalPanelTablaGrupos.style.display = CONSTANTE_DISPLAY_NONE;
    globalRoeCounterGrupos = 1;
    globalIdRowIndexTablaAsignacion = 0;
    globalTxtNumeroDeEmpleadosPorGrupo.value = "";

    controlarModalArchivos.reiniciarContenedorModales();
}

function fn_muestrabtnasignar() {
    globalDivBtnAsignarTipoAccion.style.display = CONSTANTE_DISPLAY_BLOCK;
}

function fn_limpiaCamposEventoPrevencion() {

    globalPanelTipoAccionDescripciones.style.display = CONSTANTE_DISPLAY_BLOCK;
    //globalDivBtnAsignarTipoAccion.style.display = CONSTANTE_DISPLAY_BLOCK;

    globalDivAdjuntarEvidenciaPrevencion.style.display = CONSTANTE_DISPLAY_NONE;
    globlalPanelListasRecomendacion.style.display = CONSTANTE_DISPLAY_BLOCK;
    globalPanelCamposEvento.style.display = CONSTANTE_DISPLAY_NONE;
    globalDivBtnGuardarCancelar.style.display = CONSTANTE_DISPLAY_NONE;

    globalTxtNombreEvento.value = CONSTANTE_VACIA;
    globalDdlEventosPrevencion.value = 0;
    globalTxtSedeUbicacion.value = CONSTANTE_VACIA;
    $('input[name="radioButtonTipoFormato"]').prop('checked', false);
    globalTxtFechaInicioEventoPrevencion.value = CONSTANTE_VACIA;
    globalTxtFechaVigenciaPrevencion.value = CONSTANTE_VACIA;
    $('input[name="radioButtonPreventivo"]').prop('checked', false);
    globalTxtComentariosEventoPrevencion.value = CONSTANTE_VACIA;
    $('input[name="radioButtonTipoAsignacion"]').prop('checked', false);
    globalTxtNombreTrabajadorIndividual.value = CONSTANTE_VACIA;
    globalPanelIndividual.style.display = CONSTANTE_DISPLAY_NONE;
    $('input[name="radioButtonTipoAccion"]').prop('checked', false);
}

function fn_validaCamposRecomendacion() {
    if ("0".localeCompare(globalDdlCategoriaPrevencion.value) == 0) {
        muestraMensajeGeneralSinBoton(CONSTANTE_MENSAJE_CATEGORIA_REQUERIDA);

    } else if ("0".localeCompare(globalDdlDominioPrevencion.value) == 0) {
        muestraMensajeGeneralSinBoton(CONSTANTE_MENSAJE_DOMINIO_REQUERID0);

    } else if ("0".localeCompare(globalDdlDimensionPrevencion.value) == 0) {
        muestraMensajeGeneralSinBoton(CONSTANTE_MENSAJE_DIMENSION_REQUERIDA);
    } else {
        return true;
    }
    return false;
}

function fn_validaCamposAsignacionIndividual() {
    if (globalTxtNombreTrabajadorIndividual.value.trim().length == 0) {
        muestraMensajeGeneralSinBoton(CONSTANTE_MENSAJE_TRABAJADOR_REQUERIDO);
    } else {
        return true;
    }
    return false;
}


function fn_valorTipoFormato() {
    let tipoFormato = $('input[name=radioButtonTipoFormato]:checked', '#panelEventosPrevencion').val();
    return tipoFormato;
}

function fn_obtenerTipoAsignacion() {
    let asignacion = $('input[name=radioButtonTipoAsignacion]:checked', '#panelEventosPrevencion').val();
    return asignacion;
}


function fn_obtenerTipoAccion() {
    let asignacion = $('input[name=radioButtonTipoAccion]:checked', '#panelEventosPrevencion').val();
    return asignacion;
}


function fn_obtenerValorPlanPreventivo() {
    let plan = $('input[name=radioButtonPreventivo]:checked', '#panelEventosPrevencion').val();
    return plan;
}

function fn_validaAsignacionIndividual() {
    if ("0".localeCompare(globalDdlCentroDeTrabajo.value) == 0) {
        muestraMensajeGeneralSinBoton(CONSTANTE_MENSAJE_CENTRO_TRABAJO);
    }
    else {
        return true;
    }
    return false;
}


function fn_generarObjetoEvento(idEmpleado, idEmpresa, grupos) {
    return {
        idEvento: idEvento,
        idEmpleado: idEmpleado,
        nombre: globalTxtNombreEvento.value,
        idGrupoEvento: 0,
        idClaveEvento: globalDdlEventosPrevencion.value,
        sede: globalTxtSedeUbicacion.value,
        tipoFormato: parseInt(fn_valorTipoFormato()),
        fechaInicio: globalTxtFechaInicioEventoPrevencion.value,
        fechaVigencia: globalTxtFechaVigenciaPrevencion.value,
        planPreventivo: parseInt(fn_obtenerValorPlanPreventivo()),
        tipoAsignacion: parseInt(fn_obtenerTipoAsignacion()),
        comentarios: globalTxtComentariosEventoPrevencion.value,
        idCentroDeTrabajo: parseInt(globalDdlCentroDeTrabajo.value),
        empleados: null,
        tipoAccion: parseInt(fn_obtenerTipoAccion()),
        idCategoria: globalDdlCategoriaPrevencion.value,
        idDominio: globalDdlDominioPrevencion.value,
        idDimension: globalDdlDimensionPrevencion.value,
        idEmpresa: idEmpresa,
        grupos: grupos,
        idPlanDeAccion: fn_generaDafaultValueInt(globalIdPlanDeAccion),
        idRecomendacion: fn_generaDafaultValueInt(globalIdRecomendacionPlanAccion),
        tipoRecomendacion: globalTipoRecomendacionPlanAccion,
        idNivelPrioridad: fn_generaDafaultValueInt(globalIdNivelPrioridadPlanAccion),
        desNivelRiesgo: globalLblNivelRiesgoPlan.textContent,
        descClasificacion: globalTxtClasificacionPlan.value,
    }
}

function fn_generaDafaultValueInt(variable) {
    return variable == undefined || "".localeCompare(variable) == 0 ? 0 : variable;
}

function fn_muestraPanelCamposRecomendacion(afterComplete) {
    fn_llenarListasNom035(afterComplete);
    globlalPanelListasRecomendacion.style.display = CONSTANTE_DISPLAY_BLOCK;
    globalPanelCamposEvento.style.display = CONSTANTE_DISPLAY_BLOCK;
    globalDivBtnGuardarCancelar.style.display = CONSTANTE_DISPLAY_BLOCK;
}

function fn_muestraPanelCamposEvento() {
    globalDivAdjuntarEvidenciaPrevencion.style.display = CONSTANTE_DISPLAY_NONE;
    globlalPanelListasRecomendacion.style.display = CONSTANTE_DISPLAY_NONE;
    globalPanelCamposEvento.style.display = CONSTANTE_DISPLAY_BLOCK;
    globalDivBtnGuardarCancelar.style.display = CONSTANTE_DISPLAY_BLOCK;
}

function fn_BuscaPrevenciones(modulo) {
    let idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    let idCentroDeTrabajo = globalDdlCentroDeTrabajo.value;

    if (idEmpresa > 0 && idCentroDeTrabajo > 0) {
        doAjax.call(settings = {
            url: CONSTANTE_URL_PREVENCIONES
        },
        params = { modulo: modulo, idEmpresa: idEmpresa, idCentroDeTrabajo: idCentroDeTrabajo },
        function success(response) {
            if (response != null && response.d != null) {
                fn_llenaTablaPrevencion(JSON.stringify(response.d));
            }
        },
        function complete(response) { },
        showLoading = true);
    } else {
        muestraMensajeGeneralSinBoton("Es requerido eligir una empresa y un centro de trabajo.");
    }


}

function fn_llenaTablaPrevencion(data) {
    var parametros = fn_ModuloPrevencion();
    var datajson = JSON.parse(data);

    if (modulo == "Baja") {
        $("#tablaBajaPrevencion").DataTable().clear();
        var length = Object.keys(datajson).length
        if (length > 0) {
            for (var i = 0; i < length; i++) {
                var baja = datajson[i]
                var newRow = "<span style=cursor:pointer;><img src=" + parametros[0] + "  " + "onclick=\"" + parametros[1] + "\(" + "\'" + baja.idEvento + "\'" + ");\" class ='cursorBtnDelete' ></span>";
                $('#tablaBajaPrevencion').dataTable().fnAddData([
                     baja.nombre,
                     baja.evento,
                     baja.asignacion,
                     baja.planPreventivo,
                     baja.fechaCreacion,
                    newRow
                ]);
            }
        } else {
            iniciaTablaBajaPrevencion();
        }
    } else if (modulo == "Consulta") {
        if (tipoAcceso == "Colaborador") {

        } else {
            $("#tablaConsultaPrevencion").DataTable().clear();
            var length = Object.keys(datajson).length
            if (length > 0) {
                for (var i = 0; i < length; i++) {
                    var consulta = datajson[i]
                    var newRow = "<span style=cursor:pointer;><img src=" + parametros[0] + "  " + "onclick=\"" + parametros[1] + "\(" + "\'" + consulta.idEvento + "\'" + ");\" class ='cursorBtnDelete' ></span>";
                    $('#tablaConsultaPrevencion').dataTable().fnAddData([
                         consulta.nombre,
                         consulta.evento,
                         consulta.asignacion,
                         consulta.planPreventivo,
                         consulta.fechaCreacion,
                        newRow
                    ]);
                }
            } else {
                iniciaTablaConsultaPrevencion();
            }
        }

    } else if (modulo == "Modificaciones") {
        globalDivBtnAsignarTipoAccion.style.display = CONSTANTE_DISPLAY_NONE;
        $("#tablaModificacionPrevencion").DataTable().clear();
        var length = Object.keys(datajson).length
        if (length > 0) {
            for (var i = 0; i < length; i++) {
                var consulta = datajson[i]
                var newRow = "<span style=cursor:pointer;><img src=" + parametros[0] + "  " + "onclick=\"" + parametros[1] + "\(" + "\'" + consulta.idEvento + "\'" + ");\" class ='cursorBtnDelete' ></span>";
                var newRow2 = "<span style=cursor:pointer;><img src=" + parametros[2] + "  " + "onclick=\"" + parametros[1] + "\(" + "\'" + consulta.idEvento + "\'" + ");\" class ='cursorBtnDelete' ></span>";
                var newRow3 = "<span style=cursor:pointer;><img src=" + parametros[4] + "  " + "onclick=\"" + parametros[1] + "\(" + "\'" + consulta.idEvento + "\'" + ");\" class ='cursorBtnDelete' ></span>";
                $('#tablaModificacionPrevencion').dataTable().fnAddData([
                    consulta.nombre,
                    consulta.evento,
                    consulta.asignacion,
                    consulta.planPreventivo,
                    consulta.fechaCreacion,
                    newRow,
                    newRow2,
                    newRow3

                ]);
            }
        } else {
            iniciaTablaModificacionPrevencion();
        }
    }
}

function fn_ModuloPrevencion() {
    var parametrosModulo = [];

    switch (modulo) {
        case "Alta":
            break;
        case "Baja":
            parametrosModulo[0] = "AppTema/imagenes/icon-borrar.png";
            parametrosModulo[1] = "msjBorrarPrevencion";
            break;
        case "Consulta":
            parametrosModulo[0] = "AppTema/imagenes/icon-consulta.png";
            parametrosModulo[1] = "consultaInfoPrevencion";
            break;
        case "Modificaciones":
            parametrosModulo[0] = "AppTema/imagenes/icon-editar.png";
            parametrosModulo[1] = "consultaInfoPrevencionModificacion";
            parametrosModulo[2] = "AppTema/imagenes/icon-evidencia.png";
            parametrosModulo[3] = "";
            parametrosModulo[4] = "AppTema/imagenes/icon-material.png";
            parametrosModulo[5] = "";
            break;
    }

    return parametrosModulo;
}

function msjBorrarPrevencion(idEvento) {
    idEventoBaja = idEvento;
    globalMensajeBorrarPrevencion.style.display = CONSTANTE_DISPLAY_BLOCK;
}

function cancelarBorradoPrevencion() {
    globalMensajeBorrarPrevencion.style.display = CONSTANTE_DISPLAY_NONE;
}

function borrarPrevencion() {
    globalMensajeBorrarPrevencion.style.display = CONSTANTE_DISPLAY_NONE;

    doAjax.call(settings = {
        url: CONSTANTE_URL_PREVENCION_BAJA_LOGICA
    },
    params = { idEventoBaja: idEventoBaja },
    function success(response) {
        if (response != null && response.d != null && response.d == 1) {
            muestraMensajeGeneralSinBoton(CONSTANTE_MENSAJE_BAJA_SATISFACTORIA);
            fn_BuscaPrevenciones(modulo);
        }
    },
    function complete(response) { },
    showLoading = true);
}

function consultaInfoPrevencionModificacion(idPrevencion) {
    idEvento = idPrevencion;

    let idCentroDeTrabajo = globalDdlCentroDeTrabajo.value;
    globalDivBtnGuardarCancelar.style.display = CONSTANTE_DISPLAY_NONE;
    globalPanelConsultaPrevencion.style.display = CONSTANTE_DISPLAY_NONE;

    doAjax.call(settings = {
        url: CONSTANTE_URL_PREVENCION_CONSULTA_INFO
    },
    params = { idPrevencion: idPrevencion, idCentroDeTrabajo: idCentroDeTrabajo, tipoAcceso: tipoAcceso },
    function success(response) {
        if (response != null && response.d != null) {
            fn_llenaInfoModificacionPrevencion(response.d);
        }
    },
    function complete(response) { },
    showLoading = true);
}



function consultaInfoPrevencion(idPrevencion) {
    try {
        idEvento = idPrevencion;
        let idCentroDeTrabajo = globalDdlCentroDeTrabajo.value;
        globalPanelConsultaPrevencion.style.display = CONSTANTE_DISPLAY_NONE;

        doAjax.call(settings = {
            url: CONSTANTE_URL_PREVENCION_CONSULTA_INFO
        },
        params = { idPrevencion: idPrevencion, idCentroDeTrabajo: idCentroDeTrabajo, tipoAcceso: tipoAcceso },
        function success(response) {
            if (response != null && response.d != null) {
                fn_llenaInfoConsultaPrevencion(response.d);
            }
        },
        function complete(response) { },
        showLoading = true);
    } catch (err) {
        console.log(err);
        muestraMensajeGeneralSinBoton(globalErrorMessage + " (fpse)");
    }
}

function fn_llenaInfoModificacionPrevencion(data) {
    idEvento = data.idEvento;
    globalHiddenDescEstatusEvento.value = data.descEstatusEvento;
    
    if (data.idPlanDeAccion > 0) {

        if (data.tipoAccion == 1) {
            globaBtnAsignarIndividual.disabled = true;
        }
        fn_validaInfoPlanAgregarAccion(data.idPlanDeAccion);
        fn_obtenerIformacioRecomendacionPlanAccionM(data);
    } else {
        globalFiltroCodigoPlanAccion.style.display = CONSTANTE_DISPLAY_NONE;
        globalFiltroEstatusPlanAccion.style.display = CONSTANTE_DISPLAY_NONE;
        globaBtnAsignarIndividual.disabled = false;
    }

    if (data.tipoAccion == 1) {
        document.getElementById("divTipoAccionEvento").style.display = CONSTANTE_DISPLAY_BLOCK;
        document.getElementById("divTipoAccionRecomendacion").style.display = CONSTANTE_DISPLAY_NONE;
        $("#radioBtnEventoPrevencion").prop("checked", true);
        fn_muestraPanelCamposEvento();


    } else if (data.tipoAccion == 2) {
        document.getElementById("divTipoAccionEvento").style.display = CONSTANTE_DISPLAY_NONE;
        document.getElementById("divTipoAccionRecomendacion").style.display = CONSTANTE_DISPLAY_BLOCK;
        $("#radioBtnRecomendacionPrevencion").prop("checked", true);

        fn_muestraPanelCamposRecomendacion(function () {
            globalDdlCategoriaPrevencion.value = data.idCategoria;
            globalDdlDominioPrevencion.value = data.idDominio;
            globalDdlDimensionPrevencion.value = data.idDimension;
        });
    }

    if (data.idFormato == 1) {
        $("#radioBtnTipoFormato_1").prop("checked", true);
    } else if (data.idFormato == 2) {
        $("#radioBtnTipoFormato_2").prop("checked", true);
    }

    if (data.idPlanPreventivo == 1) {
        $("#radioBtnPlanPre_1").prop("checked", true);
    } else if (data.idPlanPreventivo == 0) {
        $("#radioBtnPlanPre_2").prop("checked", true);
    }

    if (data.idAsignacion == 1) {

        $("#radioBtnAsignacion_1").prop("checked", true);
        document.getElementById("divRadioBtnAsignacion_1").style.display = CONSTANTE_DISPLAY_BLOCK;
        document.getElementById("divRadioBtnAsignacion_2").style.display = CONSTANTE_DISPLAY_NONE;
        fn_muestraAsignacionIndividual();

    } else if (data.idAsignacion == 2) {

        $("#radioBtnAsignacion_2").prop("checked", true);
        document.getElementById("divRadioBtnAsignacion_1").style.display = CONSTANTE_DISPLAY_NONE;
        document.getElementById("divRadioBtnAsignacion_2").style.display = CONSTANTE_DISPLAY_BLOCK;
        fn_muestraAsignacionGrupal();


        var objetoEmpleado;
        if (data.grupos.length > 0) {
            globalListaGruposModificacion = data.grupos;
            $.each(data.grupos, function (indice, grupo) {
                globalNumeroTrabajadoresPorGrupo = grupo.cupo;
                globalTxtNumeroDeEmpleadosPorGrupo.value = grupo.cupo;
                var i = indice + 1;
                fn_agregarFilasDeGruposModificacion(grupo);
                $.each(grupo.trabajadores, function (indice, trabajador) {
                    objetoEmpleado = generarObjetoEmpleado(trabajador.IdEmpleado);
                    globalListaDeTrabajadoresPorGrupos.push({
                        objetoEmpleado: objetoEmpleado, indexGrupo: "rowGrupo_" + i
                    });
                });
            });
        }
    }

    globalDivAdjuntarEvidenciaPrevencion.style.display = CONSTANTE_DISPLAY_FLEX;
    globlaljQueryLblMensajePrevencion.html(data.nombreArchivoMaterial);
    globlaljQueryLblMensajeEvidenciaPrevencion.html(data.nombreArchivoEvidencia);
    globalHiddenTieneEvidencia.value =  data.nombreArchivoEvidencia;

    globalDdlEventosPrevencion.value = data.idClaveEvento
    globalTxtNombreEvento.value = data.nombre;
    globalTxtSedeUbicacion.value = data.sede;

    globalTxtFechaInicioEventoPrevencion.value = data.fechaInicio;
    globalTxtFechaVigenciaPrevencion.value = data.fechaVigencia;

    globalTxtComentariosEventoPrevencion.value = data.comentarios;

    globalTxtNombreTrabajadorIndividual.value = data.nombreEmpleado;
    globalTxtNombreTrabajadorIndividual.name = data.idEmpleado;


    globalPanelModificacionPrevencion.style.display = CONSTANTE_DISPLAY_NONE;
    globalDivBtnModificarCancelar.style.display = CONSTANTE_DISPLAY_BLOCK;
    globalPanelFiltrosPrevencion.style.display = CONSTANTE_DISPLAY_BLOCK;
    globalPanelEventosPrevencion.style.display = CONSTANTE_DISPLAY_BLOCK;
    globalDivBtnGuardarCancelar.style.display = CONSTANTE_DISPLAY_NONE;






}

function fn_obtenerIformacioRecomendacionPlanAccionM(data) {
    globalIdPlanDeAccion = data.idPlanDeAccion;
    globalIdRecomendacionPlanAccion = data.idRecomendacion;
    globalTipoRecomendacionPlanAccion = data.tipoRecomendacion;
    globalIdNivelPrioridadPlanAccion = "" + data.idNivelPrioridad;
    globalIdRecomendacionCatalogo = 0;
    globalHiddendDesClasificacion.value = data.descClasificacion != undefined &&
        !''.localeCompare(data.descClasificacion) == 0 ? data.descClasificacion : globalHiddendDesClasificacion.value;

    var solicitud = fn_generarObjetoRecomendacion();

    doAjax.call(settings = {
        url: URL_OBTENER_INFO_RECOMENDACION
    },
    params = { solicitud: solicitud },
    function success(response) {
        if (response != null && response.d != null) {
            fn_muestraCamposPlanAccion(response.d);
        }
    },
    function complete(response) { },
    showLoading = true);
}

var globalListaGruposModificacion = [];

function fn_llenaInfoConsultaPrevencion(data) {

    if (tipoAcceso == "Colaborador") {
        globalDivAdjuntarEvidenciaConsulta.style.display = CONSTANTE_DISPLAY_BLOCK;

        if (!"".localeCompare(data.nombreEvidenciaTrabajador) == 0) {
            globalEvidenciaCargada = true;
            globlaljQueryLblMensajeAdjuntarEvidenciaConsulta.html(data.nombreEvidenciaTrabajador);
        }

        globalTxtNombreTrabajadorIndividual.value = data.nombreEmpleado;
        globalTxtNombreTrabajadorIndividual.name = data.idEmpleado;

        globalTxtComentarioEvaluacion.value = data.comentarioEvaluacion;
        globalDivArchivosTrabajadorPrevencion.style.display = CONSTANTE_DISPLAY_BLOCK;
        globalDivBtnConbsulta.style.display = CONSTANTE_DISPLAY_NONE;
        if (data.cumplioEvento == 0 && data.confirmoAsistencia == 0) {
            globaldivComentarioEvaluacionPrevencion.style.display = CONSTANTE_DISPLAY_NONE;
            globalDivBtnConfirmarEvento.style.display = CONSTANTE_DISPLAY_BLOCK;
            globalDivBtnCompletarEvento.style.display = CONSTANTE_DISPLAY_NONE;

        } else if (data.cumplioEvento == 0 && data.confirmoAsistencia == 1) {
            globalDivBtnConfirmarEvento.style.display = CONSTANTE_DISPLAY_NONE;
            globalDivBtnCompletarEvento.style.display = CONSTANTE_DISPLAY_BLOCK;
            globaldivComentarioEvaluacionPrevencion.style.display = CONSTANTE_DISPLAY_BLOCK;
            globalTxtComentarioEvaluacion.disabled = false;
        } else if (data.cumplioEvento == 1 && data.confirmoAsistencia == 1) {
            globalDivBtnConfirmarEvento.style.display = CONSTANTE_DISPLAY_NONE;
            globalDivBtnCompletarEvento.style.display = CONSTANTE_DISPLAY_NONE;
            globalTxtComentarioEvaluacion.disabled = true;
            globaldivComentarioEvaluacionPrevencion.style.display = CONSTANTE_DISPLAY_BLOCK;
        }
    } else {
        globalDivDescargaEvidenciaConsulta.style.display = CONSTANTE_DISPLAY_BLOCK;

        let nombreArchiEvidencia = data.nombreArchivoEvidencia;
        if (nombreArchiEvidencia != null && !CONSTANTE_VACIA.localeCompare(nombreArchiEvidencia) == 0) {
            globalLblDescargaEvidenciaConsulta.innerHTML = nombreArchiEvidencia;
            globalBtnDescargaEvidenciaConsulta.onclick = function () {
                fn_mostrarArchivoPdfPrevencion('evidencia');
            }
        } else {
            globalBtnDescargaEvidenciaConsulta.disabled = true;
        }

        globalDivArchivosTrabajadorPrevencion.style.display = CONSTANTE_DISPLAY_NONE;
        globaldivComentarioEvaluacionPrevencion.style.display = CONSTANTE_DISPLAY_NONE;
        globalDivBtnConbsulta.style.display = CONSTANTE_DISPLAY_BLOCK;
    }

    globalGruposConsultaPorEvento = [];
    jqueryTablaAsignacionGrupalConsulta.DataTable().clear().draw();

    globalConsultaInfoPrevencion.style.display = CONSTANTE_DISPLAY_BLOCK;
    globalPanelFiltrosPrevencion.style.display = CONSTANTE_DISPLAY_NONE;
    globalPanelEmpresasPrevencion.style.display = CONSTANTE_DISPLAY_NONE;
    globalEmpresaConsultaPrevencion.innerHTML = (globalDdlEmpresa.value > 0 ? $("#" + globalDdlEmpresa.id + " option:selected").text() : '');
    globalSubEmpresaConsultaPrevencion.innerHTML = (globalDdlSubEmpresa.value > 0 ? $("#" + globalDdlSubEmpresa.id + " option:selected").text() : '');
    globalCentroTrabajoConsultaPrevencion.innerHTML = (globalDdlCentroDeTrabajo.value > 0 ? $("#" + globalDdlCentroDeTrabajo.id + " option:selected").text() : '');
    globalTipoAccionConsultaPrevencion.innerHTML = data.tipoAccionDesc;
    globalNombreConsultaPrevencionr.innerHTML = data.nombre;
    globalTipoEventoConsultaPrevencion.innerHTML = data.evento;
    globalUbicacionConsultaPrevencion.innerHTML = data.sede;
    globalTipoFormatoConsultaPrevencionr.innerHTML = data.formato;
    globalFechaInicioConsultaPrevencion.innerHTML = data.fechaInicio;
    globalFechaVigenciaConsultaPrevencion.innerHTML = data.fechaVigencia;
    globalAsignacionConsultaPrevencion.innerHTML = data.idPlanPreventivo == 0 ? "No" : "Si";
    globalComentariosConsultaPrevencion.innerHTML = data.comentarios;
    globalTipoAsignacionConsultaPrevencion.innerHTML = data.asignacion;
    globalNombreTrabajadorConsultaPrevencion.innerHTML = data.nombreEmpleado;

    globalTipoAsignacion = data.idAsignacion;

    if (data.tipoAccion == 2) {
        globalLblCategoriaConsulta.innerHTML = data.desCategoria;
        globalLblDominioConsulta.innerHTML = data.desDominio;
        globalLblDimensionConsulta.innerHTML = data.desDimension;

        globalDivConsultaRecomendacion.style.display = CONSTANTE_DISPLAY_BLOCK;
    } else {
        globalDivConsultaRecomendacion.style.display = CONSTANTE_DISPLAY_NONE;
    }

    let nombreArchiMaterial = data.nombreArchivoMaterial;
    if (nombreArchiMaterial != null && !CONSTANTE_VACIA.localeCompare(nombreArchiMaterial) == 0) {
        globalLblDescargaMaterialConsulta.innerHTML = nombreArchiMaterial;
        globalBtnDescargaMaterialConsulta.onclick = function () {
            fn_mostrarArchivoPdfPrevencion('material');
        }
    } else {
        globalBtnDescargaMaterialConsulta.disabled = true;
    }

    if (data.grupos.length > 0) {
        globalLblTituloCupo.style.display = 'inline';
        document.getElementById("divlblTrbajadorIndividual").style.display = CONSTANTE_DISPLAY_NONE;
        globalPanelTablaGruposConsulta.style.display = CONSTANTE_DISPLAY_BLOCK;
        globalGruposConsultaPorEvento = data.grupos;
        var cupo = 0;
        if (tipoAcceso == "Colaborador") {
            globalDivBtnConbsulta.style.display = CONSTANTE_DISPLAY_NONE;
            $.each(data.grupos, function (indice, grupo) {
                cupo = grupo.cupo;
                jqueryTablaAsignacionGrupalConsulta.dataTable().fnAddData([
                grupo.nombreGrupo,
                grupo.fechaEvento,
                grupo.horaInicio,
                grupo.horaFin,
                grupo.duracion,
                grupo.trabajadores.length + "/" + cupo,
                "<span></span>"
                ]);

            });
        } else {
            $.each(data.grupos, function (indice, grupo) {
                cupo = grupo.cupo;
                jqueryTablaAsignacionGrupalConsulta.dataTable().fnAddData([
                grupo.nombreGrupo,
                grupo.fechaEvento,
                grupo.horaInicio,
                grupo.horaFin,
                grupo.duracion,
                grupo.trabajadores.length + "/" + cupo,
                "<span " + cursorIdentificacion + "><img src='" + rutaIconoConsultaPrevencion + "' id='" +
                grupo.idEvento + "' onclick='fn_mostrarTrbajadoresPorGrupoConsulta(" + grupo.idEvento + "," + grupo.idGrupo + ");'></span>"
                ]);

            });
        }


        document.getElementById("lblCupoGrupoPrevencion").innerHTML = cupo;

    } else {
        globalLblTituloCupo.style.display = 'none';
        document.getElementById("lblCupoGrupoPrevencion").innerHTML = "";
        document.getElementById("divlblTrbajadorIndividual").style.display = CONSTANTE_DISPLAY_BLOCK;
        globalPanelTablaGruposConsulta.style.display = CONSTANTE_DISPLAY_NONE;
    }

}

var jqueryTablaConsultaTrabajadoresPorGrupo = $("#tablaConsultaTrabajadoresPorGrupo");
var globalModalConsultaTrabajadoresPorGrupo = document.getElementById("modalConsultaTrabajadoresPorGrupo");
var globalPanelTablaGruposConsulta = document.getElementById("panelTablaGruposConsulta");
var globalGruposConsultaPorEvento = [];


function fn_mostrarTrbajadoresPorGrupoConsulta(idEvento, idGrupo) {

    jqueryTablaConsultaTrabajadoresPorGrupo.DataTable().clear().draw();
    let listaGrupo = globalGruposConsultaPorEvento.filter(function (lista) {
        return lista.idEvento == idEvento && lista.idGrupo == idGrupo;
    });

    var a = 0;
    if (listaGrupo.length > 0) {

        $.each(listaGrupo, function (indice, grupo) {

            $.each(grupo.trabajadores, function (indice, trabajador) {
                jqueryTablaConsultaTrabajadoresPorGrupo.dataTable().fnAddData([
                    trabajador.noColaborador,
                    trabajador.NombreCompleto,
                    trabajador.area,
                    '<input type="checkbox" checked disabled="disabled"/>'
                ]);
            });
        });
        globalModalConsultaTrabajadoresPorGrupo.style.display = CONSTANTE_DISPLAY_BLOCK;

    }
}

function fn_ocultarModalConsultaTrabajadores() {
    globalModalConsultaTrabajadoresPorGrupo.style.display = CONSTANTE_DISPLAY_NONE;
}



function fn_OtraConsulta() {
    globalPanelFiltrosPrevencion.style.display = CONSTANTE_DISPLAY_BLOCK;
    globalDivBtnConbsulta.style.display = CONSTANTE_DISPLAY_NONE;
    globalConsultaInfoPrevencion.style.display = CONSTANTE_DISPLAY_NONE;
    globalPanelConsultaPrevencion.style.display = CONSTANTE_DISPLAY_BLOCK;
    globalPanelEmpresasPrevencion.style.display = CONSTANTE_DISPLAY_BLOCK;

    globalBtnAdjuntarEvidenciaConsulta.value = '';
    globalBtnAdjuntarEvidenciaConsulta.src = '';
    globlaljQueryLblMensajeAdjuntarEvidenciaConsulta.html('');
    globalBtnDescargaEvidenciaConsulta.onclick = function () { }
    globalLblDescargaEvidenciaConsulta.innerHTML = '';
    globalBtnDescargaMaterialConsulta.onclick = function () { }
    globalLblDescargaMaterialConsulta.innerHTML = '';
    controlarModalArchivos.reiniciarContenedorModales();
}

function fn_obtenerEmpleadosPrevencionGrupal() {
    try {
        jqueryTablaAsignacionGrupalEmpleados.DataTable().clear().draw();
        let idEmpresa = doAjax.obtenerIdentificadorEmpresa();
        let idCentroDeTrabajo = globalDdlCentroDeTrabajo.value;

        doAjax.call(settings = {
            url: CONSTANTE_URL_OBTENER_EMPLEADOS
        },
        params = { idEmpresa: idEmpresa, idCentroDeTrabajo: idCentroDeTrabajo },
        function success(response) {
            if (response != null && response.d != null && response.d.length > 0) {
                let countAreas = 0;
                response.d.forEach(function (empleado) {
                    jqueryTablaAsignacionGrupalEmpleados.dataTable().fnAddData([
                        empleado.noColaborador,
                        empleado.NombreCompleto,
                        empleado.area,
                       '<input type="checkbox" id="' + empleado.IdEmpleado + '"/>'
                    ]);
                });
            }
        },
        function complete(response) { },
        showLoading = true);
    } catch (err) {
        muestraMensajeGeneralSinBoton(globalErrorMessage + " (fp-1-1)");
    }
}

function fn_obtenerIdCheckBoxSeleccionado() {
    var empleadosIdList = [];
    $("#tablaEnvioCuestionario input:checkbox:checked").map(function () {
        empleadosIdList.push(parseInt($(this).attr("id")));
    });
    return empleadosIdList;
}

function fn_AsignarTrabajadoresPorEvento() {
    var idEmpleados = fn_obtenerIdCheckBoxSeleccionado();

}


function fn_validaEvidenciasPrevencion(inputFileEvidencia) {
    fn_limpiarLblMensajeEvidencia();
    var file = inputFileEvidencia.files[0];

    if (!(new RegExp("(" + globalExtensionesValidasPrevencion + ")$", "i").test(inputFileEvidencia.value))) {
        fn_clearInputFileCargarArchivosEvidencia();
        globlaljQueryLblMensajeEvidenciaPrevencion.html('El archivo no tiene una extensión valida, las extensiones permitidas son: '
            + globalExtensionesValidasPrevencion.replace(/\|/g, ', ').replace(/\./g, '') + '.').css({
                "color": "#CD5C5C"
            });

    } else if (file.size > globalLimiteBytesPorArchivoPrevencion) {
        globlaljQueryLblMensajeEvidenciaPrevencion.html('El archivo supera el tamaño permitido: ' + formatFileSize(globalLimiteBytesPorArchivoPrevencion)).css({
            "color": "#CD5C5C"
        });
        fn_clearInputFileCargarArchivosEvidencia();

    } else {
        globlaljQueryLblMensajeEvidenciaPrevencion.html(file.name).css({
            "color": "#CD5C5C"
        });
        globalHiddenTieneEvidencia.value = file.name;

    }


}

function fn_validaEvidenciaTrabajadorPrevencion(inputFileEvidencia) {

    fn_limpiarLblMensaje();
    var file = inputFileEvidencia.files[0];

    if (!(new RegExp("(" + globalExtensionesValidasPrevencion + ")$", "i").test(inputFileEvidencia.value))) {
        fn_clearInputFileCargarArchivos();
        globlaljQueryLblMensajeAdjuntarEvidenciaConsulta.html('El archivo no tiene una extensión valida, las extensiones permitidas son: '
            + globalExtensionesValidasPrevencion.replace(/\|/g, ', ').replace(/\./g, '') + '.').css({
                "color": "#CD5C5C"
            });

    } else if (file.size > globalLimiteBytesPorArchivoPrevencion) {
        globlaljQueryLblMensajeAdjuntarEvidenciaConsulta.html('El archivo supera el tamaño permitido: ' + formatFileSize(globalLimiteBytesPorArchivoPrevencion)).css({
            "color": "#CD5C5C"
        });
        fn_clearInputFileCargarArchivos();

    } else {

        fn_enviarGuardarArchivoEvidenciaTrabajador(file);
        globlaljQueryLblMensajeAdjuntarEvidenciaConsulta.html(file.name).css({
            "color": "#004BCF"
        });
    }

}


function fn_validaMaterialPrevencion(inputFileMaterial) {


    fn_limpiarLblMensaje();
    var file = inputFileMaterial.files[0];

    if (!(new RegExp("(" + globalExtensionesValidasPrevencion + ")$", "i").test(inputFileMaterial.value))) {
        fn_clearInputFileCargarArchivos();
        globlaljQueryLblMensajePrevencion.html('El archivo no tiene una extensión valida, las extensiones permitidas son: '
            + globalExtensionesValidasPrevencion.replace(/\|/g, ', ').replace(/\./g, '') + '.').css({
                "color": "#CD5C5C"
            });

    } else if (file.size > globalLimiteBytesPorArchivoPrevencion) {
        globlaljQueryLblMensajePrevencion.html('El archivo supera el tamaño permitido: ' + formatFileSize(globalLimiteBytesPorArchivoPrevencion)).css({
            "color": "#CD5C5C"
        });
        fn_clearInputFileCargarArchivos();

    } else {
        globlaljQueryLblMensajePrevencion.html(file.name).css({
            "color": "#CD5C5C"
        });
    }


}

function fn_limpiarLblMensaje() {
    globlaljQueryLblMensajePrevencion.html('');
}

function fn_limpiarLblMensajeEvidencia() {
    globlaljQueryLblMensajeEvidenciaPrevencion.html('');
}

function fn_clearInputFileCargarArchivos() {
    globalBtnAdjuntarMaterialPrevencion.value = "";
    globalBtnAdjuntarMaterialPrevencion.src = "";
    fn_limpiarLblMensaje();

}


function fn_clearInputFileCargarArchivosEvidencia() {
    globalBtnAdjuntarEvidenciaPrevencion.value = "";
    globalBtnAdjuntarEvidenciaPrevencion.src = "";
    fn_limpiarLblMensajeEvidencia();

}


/**
** Función que se encarga de llenar llenar el campo ddlAreaDetrabajo
**/
function fn_llenarListasNom035(afterComplete) {
    if (afterComplete === undefined) {
        afterComplete = function () { }
    }

    let idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    let idCentroDeTrabajo = globalDdlCentroDeTrabajo.value;

    doAjax.call(settings = {
        url: CONSTANTE_URL_LISTAS_NOM
    },
    params = { idEmpresa: idEmpresa, idCentroDeTrabajo: idCentroDeTrabajo },
    function success(response) {
        if (response != null && response.d != null) {
            fn_llenaListasRecomendacion(response.d.listaCategorias, globalDdlCategoriaPrevencion);
            fn_llenaListasRecomendacion(response.d.listaDimensiones, globalDdlDimensionPrevencion);
            fn_llenaListasRecomendacion(response.d.listaDominios, globalDdlDominioPrevencion);
        }
    },
    function complete(response) {
        afterComplete();
    },
    showLoading = true);
}

function fn_llenaListasRecomendacion(lista, ddlInutValue) {
    let count = 0;
    lista.forEach(function (evento) {
        ddlInutValue.options[(count += 1)] =
                    new Option(evento.valor, evento.idGrupo);
    });
}

function fn_cancelarModificarPrevencion() {
    fn_irAPlanDeAccion();
    globalDivBtnModificarCancelar.style.display = CONSTANTE_DISPLAY_NONE;
    globalMensajeModificarPrevencion.style.display = CONSTANTE_DISPLAY_NONE;
    fn_reiniciaPantallaPrevencion();
    globalConsultaInfoPrevencion.style.display = CONSTANTE_DISPLAY_NONE;
    globalPanelFiltrosPrevencion.style.display = CONSTANTE_DISPLAY_NONE;
    globalPanelModificacionPrevencion.style.display = CONSTANTE_DISPLAY_BLOCK;
    fn_BuscaPrevenciones(modulo)
    globalPanelEventosPrevencion.style.display = CONSTANTE_DISPLAY_NONE;
    globalDivBtnGuardarCancelar.style.display = CONSTANTE_DISPLAY_NONE;
    globalDivBtnAsignarTipoAccion.style.display = CONSTANTE_DISPLAY_NONE;
    globalPanelFiltrosPrevencion.style.display = CONSTANTE_DISPLAY_BLOCK;
    fn_limpiaVariablesPlanAccion();
    globalMensajeFinalizarPrevencion.style.display = CONSTANTE_DISPLAY_NONE;
}

function fn_limpiaVariablesPlanAccion() {
    globalIdRecomendacionPlanAccion = 0;
    globalTipoRecomendacionPlanAccion = 0;
    globalIdPlanDeAccion = 0;
    globalTipoAccionPlanAccion;
    globalIdNivelPrioridadPlanAccion = 0;
    globalIdRecomendacionCatalogo = 0;
    globalTrabajadoresPorRecomendacion = 0;
    globalListaTrabajadoresRecomendacion = [];
    globalIdCategoriaRecomendacion = 0;
    globalIdDominioRecomendacion = 0;
    globalIdModulo = 0;
    globalCicloEvaluacionPlanAccion = 0;


    globalHiddenIdRecomendacionGeneral.value = "";
    globalHiddenIdPlanAccion.value = "";
    globalHiddenTipoRecomendacion.value = "";
    globalHiddenTipoAccion.value = "";
    globalHiddenIdNivel.value = "";
    globalHiddenIdRecomendacionCatalogo.value = "";
    globalHiddenModulo.value = "";
    globalHiddenIdCicloEvaluacion.value = "";
    globalHiddenDescEstatus.value = "";
    globalHiddendDesClasificacion.value = "";
}

function fn_msjModificarEventoPrevencion() {
    globalMensajeModificarPrevencion.style.display = CONSTANTE_DISPLAY_BLOCK;
}

function fn_modificarPrevencion() {
    globalMensajeModificarPrevencion.style.display = CONSTANTE_DISPLAY_NONE;
    fn_guardarEventoPrevencion();
    controlarModalArchivos.reiniciarContenedorModales();
}


/*
fn_mostrarArchivoPdf 

Función que muestra el nombre del archivo guardado y las opciones de ver y eliminar.
*/
function fn_mostrarArchivoPdfPrevencion(tipoDoc) {

    let form = document.createElement("form");
    form.setAttribute("method", "post");
    form.setAttribute("action", rutaWFPdfSeguimientoPrevencion);
    form.setAttribute("target", "_blank");


    let inputId = document.createElement('input');
    inputId.type = 'hidden';
    inputId.name = "idEvento";
    inputId.value = idEvento;

    let inputTipoDoc = document.createElement('input');
    inputTipoDoc.type = 'hidden';
    inputTipoDoc.name = "tipoDoc";
    inputTipoDoc.value = tipoDoc;

    let inputAccion = document.createElement('input');
    inputAccion.type = 'hidden';
    inputAccion.name = "accion";
    inputAccion.value = "descargaEvento";


    form.appendChild(inputId);
    form.appendChild(inputAccion);
    form.appendChild(inputTipoDoc);
    document.body.appendChild(form);
    form.submit();
    document.body.removeChild(form);
}



function fn_descaragarEvidenciaTrabajador(idEmpleado, tipoDoc) {

    let form = document.createElement("form");
    form.setAttribute("method", "post");
    form.setAttribute("action", rutaWFPdfSeguimientoPrevencion);
    form.setAttribute("target", "_blank");


    let inputId = document.createElement('input');
    inputId.type = 'hidden';
    inputId.name = "idEvento";
    inputId.value = idEvento;

    let inputTipoDoc = document.createElement('input');
    inputTipoDoc.type = 'hidden';
    inputTipoDoc.name = "tipoDoc";
    inputTipoDoc.value = tipoDoc;

    let inputAccion = document.createElement('input');
    inputAccion.type = 'hidden';
    inputAccion.name = "accion";
    inputAccion.value = "descargaEvidenciaTrabajadorEvento";
    form.appendChild(inputId);
    form.appendChild(inputTipoDoc);
    form.appendChild(inputAccion);
    document.body.appendChild(form);
    form.submit();
    document.body.removeChild(form);
}





/************************************************************************************
************************************************************************************
                                      AsIGNACION GRUPAL
*************************************************************************************
************************************************************************************/
var globalIdRowIndexTablaAsignacion = 0;
var globalPanelTablaGrupos = document.getElementById("panelTablaGrupos");
var globalRoeCounterGrupos = 1;
var globalTxtNumeroDeEmpleadosPorGrupo = document.getElementById("txtNumeroDeEmpleadosPorGrupo");
var globalGruposRowId = 0;


const globalTxtNombreTag = "txtNombreGrupo_";
const CONSTANTE_TXT_FECHA_EVENTO = "txtHoraFechaEventoGrupo_";
const CONSTANTE_TXT_HORA_INICIO = "txtHoraInicio_";
const CONSTANTE_TXT_HORA_FIN = "txtHoraFin_";
const CONSTANTE_LBL_DURACION = "lblDuracion_";
const CONSTANTE_MENSAJE_NOMBRE_GRUPO = "Es requerido ingresar el nombre del grupo.";
const CONSTANTE_MENSAJE_FECHA_EVENTO = "Es requerido ingresar la fecha del evento.";
const CONSTANTE_MENSAJE_HORA_INICIO = "Es requerido ingresar la hora de inicio del evento.";
const CONSTANTE_MENSAJE_HORA_FIN = "Es requerido ingresar la hora de fin del evento.";
const CONSTANTE_MENSAJE_FECHA_GRUPO_EVENTO = "Es necesario que la fecha de este grupo, sea igual o mayor a la fecha de inicio del evento.";

function asignaValorGrupal(id) {

    $('#' + id.id).attr('value', id.value);
    let table = jqueryTablaAsignacionGrupal.DataTable();
    $("#tablaAsignarGrupos td input").on('change', function () {
        var $td = $(this).parent();
        $td.find('input').attr('value', id.value);
        table.cell($td).invalidate().draw();
    });

    //table.cell({ row: 0, column: 0 }).append(id.value);

}

function fn_agregarFilasDeGrupos() {
    if (globalTxtNumeroDeEmpleadosPorGrupo.value > 0) {
        globalPanelTablaGrupos.style.display = CONSTANTE_DISPLAY_BLOCK;
        let table = jqueryTablaAsignacionGrupal.DataTable();
        table.row.add([
                '<input  type="text" id="txtNombreGrupo_' + globalRoeCounterGrupos + '" name="txtNombreGrupo_' + globalRoeCounterGrupos + '" maxlength="30" class="campos_importantes" />',
                fn_generaDateTimePicker(""),
               fn_generaDateTimePickerHoraInicio(""),
               fn_generaDateTimePickerHoraFin(""),
                '<label id="lblDuracion_' + globalRoeCounterGrupos + '" maxlength="10"  disabled="disabled"/>',
                '<label id="lblTrabjadoresAsignados_' + globalRoeCounterGrupos + '"/>',
                '<button class="btn btn-red" type="button" id="lblAsignarTrabajadores_' + globalRoeCounterGrupos + cursorIdentificacion + '" onclick ="fn_mostrarAsignacionGrupal();" style="display: block">Asignar</button>',
                "<span " + cursorIdentificacion + "><img src='AppTema/images/icon-borrar.png' id='0' class='borra_fila' ></span>",

        ]).draw(false);
        fn_iniciaDateTimePickerFechaInicio();
        fn_iniciaDateTimePickerHoraInicio();
        fn_iniciaDateTimePickerHoraFin();
        globalRoeCounterGrupos++;

    } else {
        muestraMensajeGeneralSinBoton("Es requerido ingresar un número de participantes por grupo.");
    }

}


function fn_agregarFilasDeGruposModificacion(grupo) {

    let table = jqueryTablaAsignacionGrupal.DataTable();
    globalPanelTablaGrupos.style.display = CONSTANTE_DISPLAY_BLOCK;
    table.row.add([
            ' <input type="text" id="txtNombreGrupo_' + globalRoeCounterGrupos + '" maxlength="30" class="campos_importantes" value ="' + grupo.nombreGrupo + '" name="' + grupo.idGrupo + '"/>',
            fn_generaDateTimePicker(grupo.fechaEvento),
           fn_generaDateTimePickerHoraInicio(grupo.horaInicio),
           fn_generaDateTimePickerHoraFin(grupo.horaFin),
            '<label id="lblDuracion_' + globalRoeCounterGrupos + '" maxlength="10"  disabled="disabled">' + grupo.duracion + '</label>',
            '<label id="lblTrabjadoresAsignados_' + globalRoeCounterGrupos + '" maxlength="3" disabled="disabled">' + grupo.trabajadores.length + "/" + grupo.cupo + '</label>',
             '<button class="btn btn-red" type="button" id="lblAsignarTrabajadores_' + globalRoeCounterGrupos + cursorIdentificacion + '" onclick ="fn_mostrarAsignacionGrupal();" style="display: block">Asignar</button>',
             "<span " + cursorIdentificacion + "><img src='AppTema/images/icon-borrar.png' id='" + grupo.idGrupo + "' class='borra_fila'></span>"

    ]).draw(true);

    fn_iniciaDateTimePickerFechaInicio();
    fn_iniciaDateTimePickerHoraInicio();
    fn_iniciaDateTimePickerHoraFin();
    globalRoeCounterGrupos++;
}

function fn_iniciaDateTimePickerHoraInicio() {
    var idPickerHoraInicio = '#datetimepickerHoraInicio_' + globalRoeCounterGrupos;
    var idPickerHoraFin = '#datetimepickerHoraFin_' + globalRoeCounterGrupos;

    $(idPickerHoraInicio).datetimepicker({
        format: 'hh:mm',
        pickTime: true,
        language: 'es',
        use24hours: true,
        startDate: new Date()

    }).on('changeDate', function () {
        fn_validateTime(0)

    });
}

function fn_iniciaDateTimePickerHoraFin() {
    var idPicker = '#datetimepickerHoraFin_' + globalRoeCounterGrupos;
    $(idPicker).datetimepicker({
        format: 'hh:mm',
        pickTime: true,
        language: 'es',
        use24hours: true,
        startDate: new Date()
    }).on('changeDate', function () {
        fn_validateTime(0);

    });
}

function fn_iniciaDateTimePickerFechaInicio() {
    var idPickerFechaInicio = '#datetimepickerFechaEventoGrupo_' + globalRoeCounterGrupos;
    $(idPickerFechaInicio).datetimepicker({
        changeDay: true,
        changeMonth: true,
        changeYear: true,
        format: 'dd/MM/yyyy',
        pickTime: false,
        language: 'es',
        startDate: new Date(),
    }).on('changeDate', function () {
        $(idPickerFechaInicio).datetimepicker('hide');
        if (!fn_validaFechaInicioEvento(0)) {
            muestraMensajeGeneralSinBoton(CONSTANTE_MENSAJE_FECHA_GRUPO_EVENTO);
        }
    });

}

function fn_validaFechaInicioEvento(index) {
    if (index == 0) {
        index = globalIdRowIndexTablaAsignacion;
    }

    let fechaInicioEvento = document.getElementById("txtFechaInicioEventoPrevencion");
    let fechaGrupal = document.getElementById("txtHoraFechaEventoGrupo_" + index);
    if ("" != fechaInicioEvento.value) {

        let partesFechaInicio = fechaInicioEvento.value.split("/");
        let partesFechaGrupo = fechaGrupal.value.split("/");

        let startDate = Date.parse(partesFechaInicio[1] + "/" + partesFechaInicio[0] + "/" + partesFechaInicio[2]);
        let grupalStartDate = Date.parse(partesFechaGrupo[1] + "/" + partesFechaGrupo[0] + "/" + partesFechaGrupo[2]);

        if (grupalStartDate >= startDate) {
            return true;
        } else {
            fechaGrupal.value = "";
        }

    } else {
        muestraMensajeGeneralSinBoton("Debe ingresar una fecha inicio");
        fechaGrupal.value = "";
        return true;
    }
    return false;
}

function fn_generaDateTimePickerHoraFin(hora) {
    return '<br/><div id="datetimepickerHoraFin_' + globalRoeCounterGrupos + '" class="input-append"  style="width:100%"> ' +
                '<input type="text" placeholder="hh:mm"  id="txtHoraFin_' + globalRoeCounterGrupos + '"  disabled="disabled" value="' + hora + '"/>  ' +
                '<span class="add-on" onclick="fn_seleccionaFilaActual(' + globalRoeCounterGrupos + ');">' +
                   ' <i data-date-icon="fa fa-clock-o fa-clock" data-time-icon="fa fa-clock-o fa-clock" data-down-icon="fa fa-clock-o fa-clock"></i>' +
                 '</span> ' +
              '</div>';
}

function fn_generaDateTimePickerHoraInicio(hora) {
    return '<br/><div id="datetimepickerHoraInicio_' + globalRoeCounterGrupos + '" class="input-append"  style="width:100%">  ' +
                '<input type="text" placeholder="hh:mm"   id="txtHoraInicio_' + globalRoeCounterGrupos + '" disabled="disabled" value="' + hora + '"/>' +
                '<span class="add-on" onclick="fn_seleccionaFilaActual(' + globalRoeCounterGrupos + ');">' +
                   ' <i data-date-icon="fa fa-clock-o fa-clock" data-time-icon="fa fa-clock-o fa-clock" data-down-icon="fa fa-clock-o fa-clock"></i>' +
                 '</span> ' +
              '</div>';
}

function fn_seleccionaFilaActual(row) {
    var table = jqueryTablaAsignacionGrupal.DataTable();
    var rows = $('tr', '#tablaAsignarGrupos');
    table.$('tr.selected').removeClass('selected');
    rows.eq(row).addClass('selected');
    globalIdRowIndexTablaAsignacion = row;
    globalGruposRowId = rows[row].id;
}


function fn_generaDateTimePicker(fecha) {
    return '<br/><div id="datetimepickerFechaEventoGrupo_' + globalRoeCounterGrupos + '" class="input-append"  style="width:100%"> ' +
                '<input type="text" placeholder="dd/mm/aaaa" id="txtHoraFechaEventoGrupo_' + globalRoeCounterGrupos + '" disabled="disabled" value="' + fecha + '" /> ' +
                '<span class="add-on" onclick="fn_seleccionaFilaActual(' + globalRoeCounterGrupos + ');"> ' +
                  '<i data-date-icon="fa fa-calendar"> ' +
                  '</i> ' +
                '</span> ' +
              '</div>';
}


function fn_validateTime(index) {
    if (index == 0) {
        index = globalIdRowIndexTablaAsignacion;
    }
    let started = document.getElementById(CONSTANTE_TXT_HORA_INICIO + index);
    let finished = document.getElementById(CONSTANTE_TXT_HORA_FIN + index);
    let txtDuracion = document.getElementById("lblDuracion_" + index);

    var inicio = Date.parse("01/01/2019 " + started.value);
    var fin = Date.parse("01/01/2019 " + finished.value);
    let seishoras = Date.parse("01/01/2019 06:00");
    let veintiUnHoras = Date.parse("01/01/2019 21:00");
    let diff = fin - inicio;
    let hoursMath = Math.floor(diff / 3.6e6);
    let minutesMath = Math.floor((diff % 3.6e6) / 6e4);
    //let fila = "<br/> (Fila: " + index + ")";

    if (started.value != '' && finished.value != '') {
        if (inicio >= fin) {
            txtDuracion.innerHTML = CONSTANTE_VACIA;
            muestraMensajeGeneralSinBoton(CONSTANTE_MENSAJE_FECHA_INICIO /*+ fila*/);
        } else if (inicio < seishoras || inicio > veintiUnHoras) {
            txtDuracion.innerHTML = CONSTANTE_VACIA;
            muestraMensajeGeneralSinBoton(CONSTANTE_MENSAJE_HORA_INICIO_6 /*+ fila*/);
        } else if (fin < seishoras || fin > veintiUnHoras) {
            txtDuracion.innerHTML = CONSTANTE_VACIA;
            muestraMensajeGeneralSinBoton(CONSTANTE_MENSAJE_HORA_FIN_6 /*+ fila*/);
        } else if (hoursMath < 1) {
            txtDuracion.innerHTML = CONSTANTE_VACIA;
            muestraMensajeGeneralSinBoton(CONSTANTE_MENSAJE_DURACION_1_HORA /*+ fila*/);

        } else if (hoursMath > 8 && minutesMath > 0) {
            txtDuracion.innerHTML = CONSTANTE_VACIA;
            muestraMensajeGeneralSinBoton(CONSTANTE_MENSAJE_DURACION_8_HORAS /*+ fila*/)
        } else {

            let hora = hoursMath == 1 && minutesMath == 0 ? ' hr' : hoursMath == 1 && minutesMath > 0 ? ' hrs' : hoursMath > 1 ? 'hrs' : '';
            let minutos = minutesMath == 0 ? '' : minutesMath > 0 && minutesMath < 10 ? ':0' + minutesMath : ':' + minutesMath;
            txtDuracion.innerHTML = hoursMath + minutos + hora;
            return true;
        }

    } else {

    }

    return false;

}


function fn_validaAsignacionGrupal(index) {
    if (index == 0) {
        index = globalIdRowIndexTablaAsignacion;
    }
    let nombreGrupo = document.getElementById(globalTxtNombreTag + index);
    let fechaEvento = document.getElementById(CONSTANTE_TXT_FECHA_EVENTO + index);
    let horaInicio = document.getElementById(CONSTANTE_TXT_HORA_INICIO + index);
    let horaFin = document.getElementById(CONSTANTE_TXT_HORA_FIN + index);
    //let fila = "<br/> (Fila: " + index + ")";
    if ("0".localeCompare(globalDdlCentroDeTrabajo.value) == 0) {
        muestraMensajeGeneralSinBoton(CONSTANTE_MENSAJE_CENTRO_TRABAJO);

    } else if (jqueryTablaAsignacionGrupal.DataTable().rows('.selected').data().length == 0) {
        muestraMensajeGeneralSinBoton(CONSTANTE_MENSAJE_SELECCIONE_GRUPO);

    } else if (nombreGrupo != null && CONSTANTE_VACIA.localeCompare(nombreGrupo.value.trim()) == 0) {
        muestraMensajeGeneralSinBoton(CONSTANTE_MENSAJE_NOMBRE_GRUPO /*+ fila*/);

    } else if (fechaEvento != null && CONSTANTE_VACIA.localeCompare(fechaEvento.value.trim()) == 0) {
        muestraMensajeGeneralSinBoton(CONSTANTE_MENSAJE_FECHA_EVENTO /*+ fila*/);

    } else if (horaInicio != null && CONSTANTE_VACIA.localeCompare(horaInicio.value.trim()) == 0) {
        muestraMensajeGeneralSinBoton(CONSTANTE_MENSAJE_HORA_INICIO /*+ fila*/);

    } else if (horaFin != null && CONSTANTE_VACIA.localeCompare(horaFin.value.trim()) == 0) {
        muestraMensajeGeneralSinBoton(CONSTANTE_MENSAJE_HORA_FIN /*+ fila*/);

    } else if (!fn_validaFechaInicioEvento(index)) {
        muestraMensajeGeneralSinBoton(CONSTANTE_MENSAJE_FECHA_GRUPO_EVENTO /*+ fila*/);
    }
    else {
        return true;
    }
    return false;
}




function fn_configuracionesAsignacionGrupal() {

    var table = jqueryTablaAsignacionGrupal.DataTable();

    $('#tablaAsignarGrupos tbody').on('click', 'tr', function () {
        if (!$(this).hasClass('selected')) {
            globalGruposRowId = this.id;
            globalIdRowIndexTablaAsignacion = this.rowIndex;
            table.$('tr.selected').removeClass('selected');
            $(this).addClass('selected');
        }
    });



    $('#tablaAsignarGrupos').on('click', 'tbody .borra_fila', function () {

        globalFilaGrupoAEliminar = this;
        var listaEmpleados = globalListaDeTrabajadoresPorGrupos.filter(function (lista) {
            return lista.indexGrupo == globalGruposRowId
        });
        if (listaEmpleados.length > 0) {
            muestraMensajeGeneralSinBoton("Es requerido que el grupo no tenga trabajadores para poder ser eliminado.");
        } else if (jqueryTablaAsignacionGrupal.DataTable().rows('.selected').data().length > 0) {

            if (this.id > 0) {
                globalFilaGrupoAEliminar = this;
                document.getElementById("mensajeEliminarGrupoPrevencion").style.display = CONSTANTE_DISPLAY_BLOCK;
            } else {
                globalFilaGrupoAEliminar = "";
                fn_eliminarTrabajadoresDeLista(globalGruposRowId);
                table.row($(this).closest('tr')).remove().draw(false);
                if (globalRoeCounterGrupos > 1) {
                    globalRoeCounterGrupos--
                }
            }

        }

    });
}

function fn_ocultaMensajeEliminarGrupo() {
    globalFilaGrupoAEliminar = "";
    document.getElementById("mensajeEliminarGrupoPrevencion").style.display = CONSTANTE_DISPLAY_NONE;
}



function fn_procesoEliminarGrupo() {
    let table = jqueryTablaAsignacionGrupal.DataTable();
    document.getElementById("mensajeEliminarGrupoPrevencion").style.display = CONSTANTE_DISPLAY_NONE;
    if (globalFilaGrupoAEliminar != null && !CONSTANTE_VACIA.localeCompare(globalFilaGrupoAEliminar) == 0) {
        var idGrupo = globalFilaGrupoAEliminar.id;

        let eliminarGrupo = fn_eliminarGrupoEvento(idGrupo);
        if (eliminarGrupo == 1) {
            fn_eliminarTrabajadoresDeLista(globalGruposRowId);
            table.row($(globalFilaGrupoAEliminar).closest('tr')).remove().draw(false);
            if (globalRoeCounterGrupos > 1) {
                globalRoeCounterGrupos--
            }
        } else {
            muestraMensajeGeneralSinBoton("Problemas para eliminar el grupo, contacte a un administrardor o intentelo más tarde");
        }

    }
    globalFilaGrupoAEliminar = "";

}

var globalFilaGrupoAEliminar = "";

function fn_eliminarGrupoEvento(idGrupo) {
    var resultado = 0;
    if (idGrupo > 0) {
        try {
            doAjax.call(settings = {
                url: CONSTANTE_URL_ElIMINAR_GRUPO_EVENTO
            },
            params = { idGrupo: idGrupo },
            function success(response) {
                if (response != null && response.d != null && response.d == 1) {
                    resultado = response.d;
                }
            },
            function complete(response) { },
            showLoading = true);
        } catch (err) {
            muestraMensajeGeneralSinBoton(globalErrorMessage + " (f-)");
        }
    }
    return resultado;
}




function fn_eliminarGrupo() {
    let table = jqueryTablaAsignacionGrupal.DataTable();
    table.row('.selected').remove().draw(false);
}


function fn_obtenerEmpleadosPrevencionGrupal() {

    try {
        jqueryTablaAsignacionTrabajadorGrupal.DataTable().clear().draw();
        let idEmpresa = doAjax.obtenerIdentificadorEmpresa();
        let idCentroDeTrabajo = globalDdlCentroDeTrabajo.value;

        doAjax.call(settings = {
            url: CONSTANTE_URL_OBTENER_EMPLEADOS
        },
        params = { idEmpresa: idEmpresa, idCentroDeTrabajo: idCentroDeTrabajo },
        function success(response) {
            if (response != null && response.d != null && response.d.length > 0) {
                response.d.forEach(function (empleado) {

                    jqueryTablaAsignacionTrabajadorGrupal.dataTable().fnAddData([
                        empleado.noColaborador,
                        empleado.NombreCompleto,
                        empleado.area,
                        fn_validaTrabajadoresAsignados(empleado.IdEmpleado)
                    ]);
                });
                globalModalAsignacionTrabajadorGrupal.style.display = CONSTANTE_DISPLAY_BLOCK;
            }
        },
        function complete(response) { },
        showLoading = true);
    } catch (err) {
        muestraMensajeGeneralSinBoton(globalErrorMessage + " (f-)");
    }
}

function fn_validaTrabajadoresAsignados(idEmpleado) {
    let texChecked = '<input type="checkbox" name="invitacionCheck" value="' + idEmpleado + '" onclick="fn_valiadaMaximoDeTrabajadores(this);">';
    var listaEmpleadosPoFila = globalListaDeTrabajadoresPorGrupos.filter(function (lista) {
        return lista.indexGrupo == globalGruposRowId
    });

    $.each(listaEmpleadosPoFila, function (indice, trabajador) {
        var empleado = trabajador.objetoEmpleado;
        if (idEmpleado == empleado.IdEmpleado) {

            texChecked = '<input type="checkbox" name="invitacionCheck" value="' + idEmpleado + '" checked onclick="fn_valiadaMaximoDeTrabajadores(this);">';
            return false;
        }
    });
    return texChecked;
}


var globalListaDeGruposPorEvento = [];
function fn_mostrarAsignacionGrupal() {
    globalLblMensajeTablaGrupal.html('');
    if (fn_validaAsignacionGrupal(0) && fn_validateTime(0)) {
        fn_obtenerEmpleadosPrevencionGrupal();
    }
}



function fn_ocultarModalAsignacionGrupal() {
    globalModalAsignacionTrabajadorGrupal.style.display = CONSTANTE_DISPLAY_NONE;
}

/*
** Función que extrae los checkbox que hayan sido seleccionados de la tabla.
** el id de cada checkbox es igual al id de empleado.
*/

function fn_obtenerIdCheckBoxSeleccionadoPrevencion() {

    var globalEmpleadosIdListPrevencion = [];
    $("#tablaAsignacionTrabajadorGrupal input:checkbox:checked").map(function () {
        globalEmpleadosIdListPrevencion.push(parseInt($(this).attr("value")));
    });
    return globalEmpleadosIdListPrevencion;
}




var globalListaDeTrabajadoresPorGrupos = [];
function fn_GuadarEmpleadosPorGrupo() {
    var table = jqueryTablaAsignacionTrabajadorGrupal.DataTable();
    table.search('').columns().search('').draw();
    table.page.len(-1).draw();

    if (fn_valiadaMaximoDeTrabajadoresPorGrupo()) {
        fn_eliminarTrabajadoresDeLista(globalGruposRowId);
        var objetoEmpleado;
        let empleados = fn_obtenerIdCheckBoxSeleccionadoPrevencion();
        if (empleados.length > 0) {
            for (var x = 0; x < empleados.length; x++) {
                objetoEmpleado = generarObjetoEmpleado(empleados[x]);
                globalListaDeTrabajadoresPorGrupos.push({
                    objetoEmpleado: objetoEmpleado, indexGrupo: globalGruposRowId
                });
            }
            document.getElementById("lblTrabjadoresAsignados_" + globalIdRowIndexTablaAsignacion).innerHTML = empleados.length + "/" + globalTxtNumeroDeEmpleadosPorGrupo.value;

        } else {
            document.getElementById("lblTrabjadoresAsignados_" + globalIdRowIndexTablaAsignacion).innerHTML = "";
        }
        fn_ocultarModalAsignacionGrupal();
    }

}


function fn_generaListaDeGrupos(trabajadores, a) {
    fn_eliminaGrupo(a);
    let idGrupo = parseInt(document.getElementById(globalTxtNombreTag + a).name) > 0 ? parseInt(document.getElementById(globalTxtNombreTag + a).name) : 0;
    let nombreGrupo = document.getElementById(globalTxtNombreTag + a).value;
    let fechaEvento = document.getElementById(CONSTANTE_TXT_FECHA_EVENTO + a).value;
    let horaInicio = document.getElementById(CONSTANTE_TXT_HORA_INICIO + a).value;
    let duracion = document.getElementById(CONSTANTE_LBL_DURACION + a).textContent;
    let horaFin = document.getElementById(CONSTANTE_TXT_HORA_FIN + a).value;


    var grupo = fn_generarObjetoGrupo(a, nombreGrupo, fechaEvento, horaInicio,
        horaFin, globalTxtNumeroDeEmpleadosPorGrupo.value, trabajadores, duracion, idGrupo);

    globalListaDeGruposPorEvento.push(grupo);

}

function fn_eliminarTrabajadoresDeLista(a) {
    for (var i = 0; i < globalListaDeTrabajadoresPorGrupos.length; i++) {
        if (globalListaDeTrabajadoresPorGrupos[i].indexGrupo == a) {
            globalListaDeTrabajadoresPorGrupos.splice(i, 1);
            i--;
        }
    }
}

function fn_eliminaGrupo(a) {
    for (var i = 0; i < globalListaDeGruposPorEvento.length; i++) {
        if (globalListaDeGruposPorEvento[i].filaGrupo == a) {
            globalListaDeGruposPorEvento.splice(i, 1);
            i--;
        }
    }
}


function fn_guardaEventoGrupal() {

    var table = jqueryTablaAsignacionGrupal.DataTable();
    table.search('').columns().search('').draw();

    var rows = $('tr', '#tablaAsignarGrupos');

    if (globalRoeCounterGrupos > 1) {
        for (var a = 0; a < rows.length; a++) {
            //var fila = "<br/> (Fila: " + a + ")";
            let nombreGrupo = document.getElementById(globalTxtNombreTag + a);
            if (nombreGrupo != undefined && nombreGrupo != null) {

                if (fn_validaAsignacionGrupal(a) && fn_validateTime(a)) {
                    var listaEmpleados = globalListaDeTrabajadoresPorGrupos.filter(function (lista) {
                        return lista.indexGrupo == "rowGrupo_" + a;
                    });

                    if (listaEmpleados.length > 0) {
                        var trabajadores = [];
                        for (var x = 0; x < listaEmpleados.length; x++) {
                            trabajadores.push(listaEmpleados[x].objetoEmpleado);
                        }
                        fn_generaListaDeGrupos(trabajadores, a);
                    } else {

                        globalListaDeGruposPorEvento = [];

                        muestraMensajeGeneralSinBoton(CONSTANTE_MENSAJE_TRABAJDORES_GRUPO /*+ fila*/);
                        break;
                    }
                } else {
                    globalListaDeGruposPorEvento = [];
                    break;
                }
            }
        }
    } else {
        muestraMensajeGeneralSinBoton("Es requerido agregar al menos un grupo.");
    }


    if (globalListaDeGruposPorEvento.length > 0) {
        fn_enviarGuardarEventoArchivo();
    }
}



function fn_generarObjetoGrupo(filaGrupo, nombreGrupo, fechaEvento, horaInicio, horaFin, cupo, trabajadores, duracion, idGrupo) {
    return {
        filaGrupo: filaGrupo,
        idGrupo: idGrupo,
        nombreGrupo: nombreGrupo,
        idGrupoEvento: 0,
        fechaEvento: fechaEvento,
        horaInicio: horaInicio,
        horaFin: horaFin,
        cupo: cupo,
        trabajadores: trabajadores,
        duracion: duracion
    }
}

function generarObjetoEmpleado(idEmpleado, idGrupo) {
    return {
        IdEmpleado: idEmpleado,
        IdEmpresa: idGrupo
    }
}

var globalNumeroTrabajadoresPorGrupo = 0;


function fn_validaNumeroDeTrabajadores(element) {
    if (globalListaDeTrabajadoresPorGrupos.length > 0) {
        element.value = globalNumeroTrabajadoresPorGrupo;
        muestraMensajeGeneralSinBoton("Para cambiar este valor, es requerido no tener trabajadores asignados a un grupo.");

    } else {
        globalNumeroTrabajadoresPorGrupo = element.value;
    }

}

var globalLblMensajeTablaGrupal = $("#lblMensajeTablaGrupal");

function fn_valiadaMaximoDeTrabajadoresPorGrupo() {
    let maximoEmpleados = globalTxtNumeroDeEmpleadosPorGrupo.value;
    let empleados = fn_obtenerIdCheckBoxSeleccionadoPrevencion();
    if (empleados.length > maximoEmpleados) {
        globalLblMensajeTablaGrupal.html('Número máximo de trabajadores alcanzado ' + maximoEmpleados + '/' + maximoEmpleados).css({
            "color": "#CD5C5C"
        });

    } else {
        globalLblMensajeTablaGrupal.html('');
        return true;

    }

    return false;

}


function fn_valiadaMaximoDeTrabajadores(element) {
    let maximoEmpleados = globalTxtNumeroDeEmpleadosPorGrupo.value;
    let empleados = fn_obtenerIdCheckBoxSeleccionadoPrevencion();
    if (empleados.length > maximoEmpleados) {
        element.checked = false;
        globalLblMensajeTablaGrupal.html('Número máximo de trabajadores alcanzado ' + maximoEmpleados + '/' + maximoEmpleados).css({
            "color": "#CD5C5C"
        });
    } else {
        globalLblMensajeTablaGrupal.html('');
    }
}
function fn_iniciaDateTimePickerPrevencion() {
    $("#dateTimePickerFechaInicioEventoPrevencion").datetimepicker({
        changeDay: true,
        changeMonth: true,
        changeYear: true,
        format: 'dd/MM/yyyy',
        pickTime: false,
        language: 'es',
        startDate: new Date(),
    }).on('changeDate', function () {
        $('#dateTimePickerFechaInicioEventoPrevencion').datetimepicker('hide');
        fn_validaFechaVigenciaPrevencion();
    });


    $("#dateTimePickerFechaVigenciaPrevencion").datetimepicker({
        changeDay: true,
        changeMonth: true,
        changeYear: true,
        format: 'dd/MM/yyyy',
        pickTime: false,
        language: 'es',
        startDate: new Date()
    }).on('changeDate', function () {
        $('#dateTimePickerFechaVigenciaPrevencion').datetimepicker('hide');
        fn_validaFechaVigenciaPrevencion();

    });
}

function fn_validaFechaVigenciaPrevencion() {
    let fechaInicioEvento = document.getElementById("txtFechaInicioEventoPrevencion");
    let fechaVigencia = document.getElementById("txtFechaVigenciaPrevencion");
    if ("" != fechaInicioEvento.value && "" != fechaVigencia.value) {
        let partesFechaInicio = fechaInicioEvento.value.split("/");
        let partesFechaViugencia = fechaVigencia.value.split("/");

        let startDate = Date.parse(partesFechaInicio[1] + "/" + partesFechaInicio[0] + "/" + partesFechaInicio[2]);
        let vigenciaDate = Date.parse(partesFechaViugencia[1] + "/" + partesFechaViugencia[0] + "/" + partesFechaViugencia[2]);

        if (startDate > vigenciaDate) {
            fechaVigencia.value = "";
            muestraMensajeGeneralSinBoton("Es requerido ingresar una fecha de vigencia mayor o igual al día de la fecha de inicio.");
            return false;
        }
    }
    return true;
}

function fn_mensajeCancelarConfirmacionEvento() {
    globalMensajeCancelarConfirmacionEvento.style.display = CONSTANTE_DISPLAY_BLOCK;
}

function fn_OcultaMensajeCancelarConfirmacion() {
    globalMensajeCancelarConfirmacionEvento.style.display = CONSTANTE_DISPLAY_NONE;
}

function fn_redirectCentroNotificaciones() {
    location.href = "./WfCentroDeNotificaciones.aspx?accion=3";
}

function fn_confirmaAsistencia(iidentificador) {
    let tipoAccion = iidentificador.localeCompare("Completar") == 0 ? "Completar" : "Confirmar";//1 confirmar
    try {
        if (fn_validaCamposCompletarEvento(tipoAccion)) {
            let comentario = globalTxtComentarioEvaluacion.value;

            doAjax.call(settings = {
                url: CONSTANTE_URL_CONFIRMAR_ASISTENCIA
            },
            params = { idEvento: idEvento, tipoAccion: tipoAccion, tipoAsignacion: globalTipoAsignacion, comentarioEvaluacion: comentario },
            function success(response) {
                if (response != null && response.d != null && response.d >= 1) {
                    if ("Confirmar".localeCompare(iidentificador) == 0) {
                        globalLblMensajeGeneralPrevencion.innerHTML = CONSTANTE_MENSAJE_CONFIRMACION_EVENTO;
                        globalDivMensajesGeneralesPrevencion.style.display = CONSTANTE_DISPLAY_BLOCK;                 
                    } else if (("Completar".localeCompare(iidentificador) == 0)) {
                        fn_redirectCentroNotificaciones();
                    }
                }
            },
            function complete(response) { },
            showLoading = true);
        }
    } catch (err) {
        muestraMensajeGeneralSinBoton(globalErrorMessage + " (f-)");
    }
}

function fn_validaCamposCompletarEvento(tipoAccion) {
    if ("Completar".localeCompare(tipoAccion) == 0) {

        if (CONSTANTE_VACIA.localeCompare(globalTxtComentarioEvaluacion.value) == 0) {
            muestraMensajeGeneralSinBoton("Es requerido llenar  el campo evaluación.");
        }
        else if (!globalEvidenciaCargada) {
            muestraMensajeGeneralSinBoton(CONSTANTE_MENSAJE_VALIDA_EVIDENCIA);

        } else {
            return true;
        }
    } else {
        return true;
    }

    return false;

}

function fn_completarEvento() {
    globalDivBtnConfirmarEvento.style.display = CONSTANTE_DISPLAY_NONE;
    globalDivBtnCompletarEvento.style.display = CONSTANTE_DISPLAY_BLOCK;
}

function fn_mensajeCancelarCompletarEvento() {
    globalMensajeCancelarCompletarEvento.style.display = CONSTANTE_DISPLAY_BLOCK;
}

function fn_OcultaMensajeCancelarCompletar() {
    globalMensajeCancelarCompletarEvento.style.display = CONSTANTE_DISPLAY_NONE;
}

function fn_enviarGuardarArchivoEvidenciaTrabajador(archivo) {
    let idEmpleado = CONSTANTE_VACIA.localeCompare(globalTxtNombreTrabajadorIndividual.name) == 0 ? 0 : globalTxtNombreTrabajadorIndividual.name;
    let Data = new FormData();

    Data.append("eliminarEvidencia", globalEliminarEvidencia);
    Data.append("evidencia", archivo);
    Data.append("idEvento", idEvento);

    doAjax.call(settings = {
        url: 'Servicios/ServicePrevencion.asmx/guardarEvidenciaTrabajadorPrevencion',
        dataType: 'xml'
    },
    params = Data,
    function success(response) {
        let elemento = response.documentElement.textContent;
        if ("1".localeCompare(elemento) == 0 || "2".localeCompare(elemento) == 0) {
            muestraMensajeGeneralSinBoton("Evidencia cargada correctamente.");
            globalEvidenciaCargada = true;
        } else if (parseInt(elemento) == 3) {
            muestraMensajeGeneralSinBoton("Evidencia eliminada correctamente.");
        }
    },
    function complete(response) { },
    showLoading = true);
}

function controlarCargaDeArchivos(tipoDoc) {
    var identificador = '';
    var idEmpleado = CONSTANTE_VACIA.localeCompare(globalTxtNombreTrabajadorIndividual.name) == 0 ? 0 : globalTxtNombreTrabajadorIndividual.name;

    switch (tipoDoc) {
        case 1: //Material
            identificador = 'material';
            controlarModalArchivos.cargarModal({
                identificador: identificador,
                titulo: 'Adjuntar material',
                seleccionar: {
                    extensionesPermitidas: globalExtensionesValidasPrevencion,
                    tamanioMaximo: globalLimiteBytesPorArchivoPrevencion,
                    archivosPrecargados: function (archivoAnteriorNombre, archivoAnteriorEliminado, archivos) {
                        if (archivos !== undefined && archivos.files.length > 0) {
                            var archivo = archivos.files[0];

                            globalBtnAdjuntarMaterialPrevencion.files = archivos.files;
                            globlaljQueryLblMensajePrevencion.html(archivo.name);
                        } else if (archivoAnteriorEliminado.value < 0 && archivoAnteriorNombre.value.trim() > 0) {
                            globlaljQueryLblMensajePrevencion.html(archivoAnteriorNombre.value);
                        } else if (archivoAnteriorEliminado.value == -1) {
                            fn_clearInputFileCargarArchivos();
                        }

                        globalEliminarMaterial = archivoAnteriorEliminado.value;
                    },
                    archivosCargados: function (archivoAnteriorNombre, archivoAnteriorEliminado, archivos) {
                        if (archivoAnteriorEliminado.value == 0 && archivos.files.length <= 0 &&
                            (modulo == 'Modificaciones' || modulo == 'Consulta') &&
                            globlaljQueryLblMensajePrevencion.text().trim().length > 0) {

                            doAjax.call(settings = {
                                url: 'Servicios/ServicePrevencion.asmx/obtenerDocumento'
                            },
                            params = { idEvento: idEvento, tipo: (tipoAcceso == 'Colaborador' ? 2 : 1), idEmpleado: idEmpleado, tipoDoc: identificador },
                            function success(response) {
                                if (response.d != '') {
                                    var base64 = response.d;
                                    var nombreArchivo = globlaljQueryLblMensajePrevencion.text();

                                    archivoAnteriorNombre.value = nombreArchivo;
                                    archivoAnteriorEliminado.value = 1;

                                    controlarModalArchivos.agregarRegistroTablaDocs(identificador, base64, nombreArchivo);
                                }
                            },
                            function complete(response) { },
                            showLoading = false);
                        }
                    }
                },
                cerrar: function () { }
            });
            break;
        case 2: //Evidencia
            var btnAdjuntarEvidencia = globalBtnAdjuntarEvidenciaPrevencion;
            var lblAdjuntarEvidencia = globlaljQueryLblMensajeEvidenciaPrevencion;
            var eventoGuardar = function () { }

            if (modulo == 'Consulta' && tipoAcceso == 'Colaborador') {
                btnAdjuntarEvidencia = globalBtnAdjuntarEvidenciaConsulta;
                lblAdjuntarEvidencia = globlaljQueryLblMensajeAdjuntarEvidenciaConsulta;

                eventoCerrar = undefined;
                eventoGuardar = function (archivoAnteriorNombre, archivoAnteriorEliminado, archivos) {
                    globalEliminarEvidencia = archivoAnteriorEliminado.value;

                    if (archivoAnteriorEliminado.value == -1 || archivos.files.length > 0) {
                        var archivo = archivos.files.length > 0 ? archivos.files[0] : undefined;

                        fn_enviarGuardarArchivoEvidenciaTrabajador(archivo);
                    }
                }
            } else {
                eventoCerrar = function () { };
                eventoGuardar = undefined;
            }

            identificador = 'evidencia';
            controlarModalArchivos.cargarModal({
                identificador: identificador,
                titulo: 'Adjuntar evidencia',
                seleccionar: {
                    extensionesPermitidas: globalExtensionesValidasPrevencion,
                    tamanioMaximo: globalLimiteBytesPorArchivoPrevencion,
                    archivosPrecargados: function (archivoAnteriorNombre, archivoAnteriorEliminado, archivos) {
                        if (archivos !== undefined && archivos.files.length > 0) {
                            var archivo = archivos.files[0];

                            btnAdjuntarEvidencia.files = archivos.files;
                            lblAdjuntarEvidencia.html(archivo.name);
                            globalHiddenTieneEvidencia.value = archivo.name;
                        } else if (archivoAnteriorEliminado.value < 0 && archivoAnteriorNombre.value.trim() > 0) {
                            lblAdjuntarEvidencia.html(archivoAnteriorNombre.value);
                            globalHiddenTieneEvidencia.value = archivoAnteriorNombre.value;
                        } else if (archivoAnteriorEliminado.value == -1) {
                            btnAdjuntarEvidencia.value = "";
                            btnAdjuntarEvidencia.src = "";
                            lblAdjuntarEvidencia.html('');
                            globalHiddenTieneEvidencia.value = '';
                        }

                        globalEliminarEvidencia = archivoAnteriorEliminado.value;
                    },
                    archivosCargados: function (archivoAnteriorNombre, archivoAnteriorEliminado, archivos) {
                        if (archivoAnteriorEliminado.value == 0 && archivos.files.length <= 0 &&
                            (modulo == 'Modificaciones' || modulo == 'Consulta') &&
                            lblAdjuntarEvidencia.text().trim().length > 0) {

                            doAjax.call(settings = {
                                url: 'Servicios/ServicePrevencion.asmx/obtenerDocumento'
                            },
                            params = { idEvento: idEvento, tipo: (tipoAcceso == 'Colaborador' ? 2 : 1), idEmpleado: idEmpleado, tipoDoc: identificador },
                            function success(response) {
                                if (response.d != '') {
                                    var base64 = response.d;
                                    var nombreArchivo = lblAdjuntarEvidencia.text();

                                    archivoAnteriorNombre.value = nombreArchivo;
                                    archivoAnteriorEliminado.value = 1;

                                    controlarModalArchivos.agregarRegistroTablaDocs(identificador, base64, nombreArchivo);
                                }
                            },
                            function complete(response) { },
                            showLoading = false);
                        }
                    }
                },
                cerrar: eventoCerrar,
                guardar: eventoGuardar
            });
            break;
        default:
            break;
    }
}

/*Objeto con funciones onchage por campo.*/
var prevencionOnChange = {
    empresa: function () {
        doAjax.filtroSubempresa();
    },
    subempresa: function () {
        doAjax.filtoCentroDeTrabajo();
    },
    centroDeTrabajo: function () {
        fn_ValidaModuloPrevencion();
    }
}
