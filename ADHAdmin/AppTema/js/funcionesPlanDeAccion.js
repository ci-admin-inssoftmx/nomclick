var globalNombreModulo = '';
var globalDdlCicloEvaluacion = document.getElementById('ddlCicloEvaluacion');
var globalDivRadioGuiaUno = document.getElementById('divRadioGuiaUno');
var globalDivRadioGuiaDos = document.getElementById('divRadioGuiaDos');
var globalDivRadioGuiaTres = document.getElementById('divRadioGuiaTres');
var globalDivRadioIntegral = document.getElementById('divRadioIntegral');
var globaljQueryLblPorcentajeAts = $("#lblPorcentajeAts");
var globaljQueryLblPorcentajeFrp = $("#lblPorcentajeFrp");
var globaljQueryLblPorcentajeFrpEo = $("#lblPorcentajeFrpEo");
var globaljQueryLblPorcentajeIntegral = $("#lblPorcentajeIntegral");
var globalRadioButtonAts = document.getElementById('radioButtonAts');
var globalRadioButtonFrp = document.getElementById('radioButtonFrp');
var globalRadioButtonFrpEo = document.getElementById('radioButtonFrpEo');
var globalRadioButtonIntegral = document.getElementById('radioButtonIntegral');
var globalPanelPlanDeAccionGeneral = document.getElementById('panelPlanDeAccionGeneral');
var globalPanelPlanDeAccionGeneralOpciones = document.getElementById('panelPlanDeAccionGeneralOpciones');
var globalPanelBotonCrear = document.getElementById('panelBotonCrear');
var globalLblMensajePlanDeAccion = document.getElementById('lblMensajePlanDeAccion');
var globalPanelMensajePlanDeAcccion = document.getElementById('panelMensajePlanDeAcccion');
var globalMensajeNuevoPlan = "Está seguro de continuar creando el plan de acción para: \"{1}\" en la opción \"{2}\"?";
var globlalBtnOpcionSiPlanAccion = document.getElementById('btnOpcionSiPlanAccion');
var globlalBtnOpcionNoPlanAccion = document.getElementById('btnOpcionNoPlanAccion');
var jqueryTablaPlanDeAccion = $("#tablaPlanDeAccion");
var jqueryTablaPlanDeAccionOpciones = $("#tablaPlanDeAccionOpciones");
var globalPanelMensajeEliminarRecomendacion = document.getElementById('panelMensajeEliminarRecomendacion');
var globalBtnAceptarEliminar = document.getElementById('btnAceptarEliminar');
var globalFilaRecomendacion;
var globalPanelInformacionPlanAccion = document.getElementById('panelInformacionPlanAccion');
var globalTxtCodigoPlanAccion = document.getElementById('txtCodigoPlanAccion');
var globalTxtEstatusPlanAccion = document.getElementById('txtEstatusPlanAccion');
var globalPanelMensajeEliminarPlanDeAcccion = document.getElementById('panelMensajeEliminarPlanDeAcccion');
var globalBtnOpcionSiEliminarPlanAccion = document.getElementById('btnOpcionSiEliminarPlanAccion');
var globalFilaPlanAccion;
var globalTipoRecomendacion;
var globalIdPlanDeAccion;
var globalIdNivel;
var globalIdRecomendacionCatalogo;
var globalEstatusPlanRecomendacion;
var globalPanelPlanDeAccionDetalleConsulta = document.getElementById('panelPlanDeAccionDetalleConsulta');
var jqueryTablaPlanDeAccionDetalleConsulta = $("#tablaPlanDeAccionDetalleConsulta");
var globalPanelPlanDeAccionDetalleModificacion = document.getElementById('panelPlanDeAccionDetalleModificacion');
var jqueryTablaPlanDeAccionDetalleModificacion = $("#tablaPlanDeAccionDetalleModificacion");
var globalPanelMensajeEliminarRecomendacionModificacion = document.getElementById('panelMensajeEliminarRecomendacionModificacion');
var globalBtnAceptarEliminarModificacion = document.getElementById('btnAceptarEliminarModificacion');
var globalBtnAgregarAccion = document.getElementById('btnAgregarAccion');
var globalBtnAgregarAccionModificacion = document.getElementById('btnAgregarAccionModificacion');
var globalClasificacionPlan;
var globalReporteExcel = false;

const CURSOR_STYLE = "style=cursor:pointer;";
const URL_CICLO_EVALUACION = 'Servicios/ServicePanelGeneral.asmx/obtenerCiclosEvaluacion';
const URL_OBETENER_AVANCE_GUIAS_ACTIVAS = 'Servicios/ServicePlanDeAccion.asmx/obtenerAvancesGuiasDeReferencia';
const URL_GENERAR_PLAN_DE_ACCION = 'Servicios/ServicePlanDeAccion.asmx/generarPlanDeAccion';
const URL_PLAN_DE_ACCION_DETALLE = 'Servicios/ServicePlanDeAccion.asmx/obtenerDetalleConsultaPlanAccion';
const URL_OBTENER_INFO_GENERAL_PLANES_ACCION = 'Servicios/ServicePlanDeAccion.asmx/obtenerInfoGeneralPlanesAccion';
const URL_ELIMINAR_RECOMENDACION = 'Servicios/ServicePlanDeAccion.asmx/eliminarRecomendacion';
const URL_BAJA_PLAN_ACCION = 'Servicios/ServicePlanDeAccion.asmx/exitosaBajaPlanAccion';
const PLAN_ACCION_TYPE_REQUEST = 'POST';
const PLAN_ACCION_CONTENT_TYPE = 'application/json;charset=utf-8';
const PLAN_ACCION_AUTHORIZATION = 'Authorization';
const PLAN_ACCION_BASIC = 'Basic';
const PLAN_ACCION_DATA_TYPE = 'json';
const PLAN_ACCION_DISPLAY_BLOCK = 'block';
const PLAN_ACCION_OPCIONES_DISPLAY_BLOCK = 'block';
const PLAN_ACCION_DISPLAY_NONE = 'none';
const CONSTANTE_MENSAJE_ALCANCE = "Por favor seleccione un alcance para generar el plan de acción.";
const CONSTANTE_MENSAJE_OPCION_PLAN = "Por favor seleccione una opcion para generar el plan de acción.";
const CONSTANTE_MENSAJE_NO_CUMPLE_MUESTRA = "Todavía no has alcanzado la muestra mínima para generar un plan de acción, por favor asegúrate de contar con el mínimo de personal evaluado para poder avanzar al plan de acción.";
const NUEVO_PLAN_DE_ACCION = "Nuevo plan de acción";
const COMPLEMENTO_PLAN_DE_ACCION = "Complemento de plan de acción";
const INTEGRAL = "Integral";
const RUTA_ICONO_BORRAR = 'AppTema/images/icon-borrar.png';
const RUTA_ICONO_CONSULTAR = 'AppTema/images/icon-consulta.png';
const RUTA_ICONO_MODIFICAR = 'AppTema/images/icon-editar.png';
const CONSTANTE_POSITIVO = "Positivo";
const CONSTANTE_NEGATIVO = "Negativo";
const CONSTANTE_PENDIENTE = "Pendiente";
const CONSTANTE_NULO = "Nulo";
const CONSTANTE_BAJO = "Bajo";
const CONSTANTE_MEDIO = "Medio";
const CONSTANTE_ALTO = "Alto";
const CONSTANTE_MUY_ALTO = "Muy alto";

/**
* Primera funcion llamada desde el WfPlandeAccion.aspx
*/
function fn_cargarFuncionesPlanDeAccion() {
    doAjax.filtrosPredeterminados();

    fn_iniciaTablasPlanDeAccion();
    fn_configuracioneTablaPlanDeAccion();
    fn_configuracionesTablaInfoPlanesDeAccion();
    fn_configuracionesTablaPlanDeAccionDetalleConsulta();
    fn_configuracionesTablaPlanDeAccionDetalleModificacion();
    fn_configuracionesTablaPlanDeAccionEliminarDetalleModificacion();
}

function fn_validaPlandeAccion() {
    let idPlanAccionFromPrevencion = getQueryStringValueFromUrl("iPa");
    let idCicloEvaluacion = getQueryStringValueFromUrl("ice");
    if (!"".localeCompare(idPlanAccionFromPrevencion) == 0 && idPlanAccionFromPrevencion > 0) {
        globalDdlCicloEvaluacion.value = idCicloEvaluacion;
        fn_obtenerDetallePlanDeAcccion(idPlanAccionFromPrevencion);
    }

}

/*
obtener el detalle de plan de accion para modificacion
tipoAccion 2 baja, 3 alta, 4 modificacion
*/
function fn_obtenerDetallePlanDeAcccion(idPlanAccion) {
    globalIdPlanDeAccion = idPlanAccion;
    var tipoProceso = 2; //para obtener las recomendaciones el tipo de proceso debe ser 2

    doAjax.call(settings = {
        url: URL_PLAN_DE_ACCION_DETALLE
    },
    params = { idPlanAccion: idPlanAccion, proceso: tipoProceso, accion: 4 },
    function success(response) {
        if (response != null && response.d != null) {
            fn_insertarDetalleModificacionPlanAccionTabla(response, idPlanAccion);
            fn_operacionesModulo();
        }
    },
    function complete(response) { },
    showLoading = true);
}
function getQueryStringValueFromUrl(key) {
    return decodeURIComponent(window.location.search.replace(new RegExp("^(?:.*[&\\?]" + encodeURIComponent(key).replace(/[\.\+\*]/g, "\\$&") + "(?:\\=([^&]*))?)?.*$", "i"), "$1"));
}


/*
Inicializa la configuracion de la tabla con id tablaPlanDeAccion.
*/
function fn_iniciaTablasPlanDeAccion() {
    $("#tablaPlanDeAccion").DataTable({
        dom: 'fBlrtip',
        lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
        language: {
            "sProcessing": "Procesando...",
            "sLengthMenu": "Mostrar _MENU_ ",
            "sZeroRecords": "No se encontraron planes de acción",
            "sEmptyTable": "Ningún dato disponible en esta tabla",
            "sInfo": "Mostrando acciones del _START_ al _END_ de un total de _TOTAL_",
            "sInfoEmpty": "Mostrando acciones del 0 al 0 de un total de 0 acciones",
            "sInfoFiltered": "(filtrado de un total de _MAX_ acciones)",
            "sInfoPostFix": "",
            "sSearch": "Buscar acción:",
            "sUrl": "",
            "sInfoThousands": ",",
            "sLoadingRecords": "Cargando...",
            "oPaginate": {
                "sFirst": "Primero",
                "sLast": "Último",
                "sNext": "Siguiente",
                "sPrevious": "Anterior"
            },
            "oAria": {
                "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                "sSortDescending": ": Activar para ordenar la columna de manera descendente"
            }
        },
        columns: [{
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
         {
             "targets": 'nosort',
             "orderable": false
         },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        }],
        order: [],
        'fnCreatedRow': function (nRow, aData, iDataIndex) {
            var a = iDataIndex + 1;
            $(nRow).attr('id', 'rowLicenciaId_' + a);
        }
    });
    $("#tablaPlanDeAccionDetalleConsulta").DataTable({
        dom: 'fBlrtip',
        lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
        language: {
            "sProcessing": "Procesando...",
            "sLengthMenu": "Mostrar _MENU_ ",
            "sZeroRecords": "No se encontraron planes de acción",
            "sEmptyTable": "Ningún dato disponible en esta tabla",
            "sInfo": "Mostrando acciones del _START_ al _END_ de un total de _TOTAL_",
            "sInfoEmpty": "Mostrando acciones del 0 al 0 de un total de 0 acciones",
            "sInfoFiltered": "(filtrado de un total de _MAX_ acciones)",
            "sInfoPostFix": "",
            "sSearch": "Buscar acción:",
            "sUrl": "",
            "sInfoThousands": ",",
            "sLoadingRecords": "Cargando...",
            "oPaginate": {
                "sFirst": "Primero",
                "sLast": "Último",
                "sNext": "Siguiente",
                "sPrevious": "Anterior"
            },
            "oAria": {
                "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                "sSortDescending": ": Activar para ordenar la columna de manera descendente"
            }
        },
        columns: [{
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
         {
             "targets": 'nosort',
             "orderable": false
         },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        }],
        order: []
    });
    $("#tablaPlanDeAccionDetalleModificacion").DataTable({
        dom: 'fBlrtip',
        lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
        language: {
            "sProcessing": "Procesando...",
            "sLengthMenu": "Mostrar _MENU_ ",
            "sZeroRecords": "No se encontraron planes de acción",
            "sEmptyTable": "Ningún dato disponible en esta tabla",
            "sInfo": "Mostrando acciones del _START_ al _END_ de un total de _TOTAL_",
            "sInfoEmpty": "Mostrando acciones del 0 al 0 de un total de 0 acciones",
            "sInfoFiltered": "(filtrado de un total de _MAX_ acciones)",
            "sInfoPostFix": "",
            "sSearch": "Buscar acción:",
            "sUrl": "",
            "sInfoThousands": ",",
            "sLoadingRecords": "Cargando...",
            "oPaginate": {
                "sFirst": "Primero",
                "sLast": "Último",
                "sNext": "Siguiente",
                "sPrevious": "Anterior"
            },
            "oAria": {
                "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                "sSortDescending": ": Activar para ordenar la columna de manera descendente"
            }
        },
        columns: [{
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
         {
             "targets": 'nosort',
             "orderable": false
         },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        }],
        order: [],
        'fnCreatedRow': function (nRow, aData, iDataIndex) {
            var a = iDataIndex + 1;
            $(nRow).attr('id', 'rowLicenciaId_' + a);
        }
    });
    $("#tablaPlanDeAccionOpciones").DataTable({
        dom: 'fBlrtip',
        lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
        language: {
            "sProcessing": "Procesando...",
            "sLengthMenu": "Mostrar _MENU_ ",
            "sZeroRecords": "No se encontraron planes de acción",
            "sEmptyTable": "Ningún dato disponible en esta tabla",
            "sInfo": "Mostrando acciones del _START_ al _END_ de un total de _TOTAL_",
            "sInfoEmpty": "Mostrando acciones del 0 al 0 de un total de 0 acciones",
            "sInfoFiltered": "(filtrado de un total de _MAX_ acciones)",
            "sInfoPostFix": "",
            "sSearch": "Buscar acción:",
            "sUrl": "",
            "sInfoThousands": ",",
            "sLoadingRecords": "Cargando...",
            "oPaginate": {
                "sFirst": "Primero",
                "sLast": "Último",
                "sNext": "Siguiente",
                "sPrevious": "Anterior"
            },
            "oAria": {
                "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                "sSortDescending": ": Activar para ordenar la columna de manera descendente"
            }
        },
        columns: [{
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
         {
             "targets": 'nosort',
             "orderable": false
         },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        }],
        order: []
    });
}

function ocultarCampos() {
    globalDivRadioGuiaUno.style.display = PLAN_ACCION_DISPLAY_NONE;
    globalDivRadioGuiaDos.style.display = PLAN_ACCION_DISPLAY_NONE;
    globalDivRadioGuiaTres.style.display = PLAN_ACCION_DISPLAY_NONE;
    globalDivRadioIntegral.style.display = PLAN_ACCION_DISPLAY_NONE;
    globalPanelPlanDeAccionGeneral.style.display = PLAN_ACCION_DISPLAY_NONE;
    globalPanelBotonCrear.style.display = PLAN_ACCION_DISPLAY_NONE;
}

function fn_operacionesModulo() {
    globalNombreModulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    switch (globalNombreModulo) {
        case "Alta":
            fn_obtenerGuiasDeReferenciaActivas();
            globalBtnAgregarAccionModificacion.style.display = PLAN_ACCION_DISPLAY_NONE;
            globalPanelPlanDeAccionGeneral.style.display = PLAN_ACCION_DISPLAY_BLOCK;
            globalBtnAgregarAccion.style.display = PLAN_ACCION_DISPLAY_NONE;
            globalPanelBotonCrear.style.display = PLAN_ACCION_DISPLAY_BLOCK;
            //parametrosModulo[0] = "AppTema/images/icon-borrar.png";
            //parametrosModulo[1] = "borrarPlanFisico";
            break;
        case "Baja":
            fn_obtenerInfoGeneralPlanesAccion(2);
            globalPanelPlanDeAccionGeneralOpciones.style.display = PLAN_ACCION_OPCIONES_DISPLAY_BLOCK;
            //parametrosModulo[0] = "AppTema/images/icon-borrar.png";
            //parametrosModulo[1] = "borrarQuema";
            break;
        case "Consulta":
            fn_obtenerInfoGeneralPlanesAccion(3);
            globalPanelPlanDeAccionGeneralOpciones.style.display = PLAN_ACCION_OPCIONES_DISPLAY_BLOCK;
            //parametrosModulo[0] = "AppTema/imagenes/icon-consulta.png";
            //parametrosModulo[1] = "consultarQuema";
            break;
        case "Modificaciones":
            fn_obtenerInfoGeneralPlanesAccion(4);
            globalPanelPlanDeAccionGeneralOpciones.style.display = PLAN_ACCION_OPCIONES_DISPLAY_BLOCK;
            break;
    }
}

/*
Ejecuta el plan de Accion de acuerdo a las opciones seleccionadas.
*/
function fn_obtenerInfoGeneralPlanesAccion(tipoAccion) {
    var idEvaluacion = globalDdlCicloEvaluacion.value
    var tipoProceso = 1; //para obtener los planes el tipo de proceso debe ser 1

    doAjax.call(settings = {
        url: URL_OBTENER_INFO_GENERAL_PLANES_ACCION
    },
    params = { idEvaluacion: idEvaluacion, proceso: tipoProceso, accion: tipoAccion },
    function success(response) {
        if (response != null && response.d != null) {
            fn_insertaInfoGeneralPlanesAccionEnTabla(response, tipoAccion);
        }
    },
    function complete(response) { },
    showLoading = true);
}

/*
inserta los datos en la tabla pLandeAccion.
*/
function fn_insertaInfoGeneralPlanesAccionEnTabla(response, tipoAccion) {
    globalPanelPlanDeAccionDetalleConsulta.style.display = PLAN_ACCION_DISPLAY_NONE;
    jqueryTablaPlanDeAccionDetalleConsulta.DataTable().clear().draw();
    globalPanelPlanDeAccionDetalleModificacion.style.display = PLAN_ACCION_DISPLAY_NONE;
    jqueryTablaPlanDeAccionDetalleModificacion.DataTable().clear().draw();

    jqueryTablaPlanDeAccionOpciones.DataTable().clear().draw();
    response.d.forEach(function (informacionGeneralPlanAccion) {
        var boton;
        var clasesCss;
        switch (tipoAccion) {
            case 2:
                if (informacionGeneralPlanAccion.accionesIniciadas > 0) {
                    clasesCss = "borrar_planAccionDisabled";
                } else {
                    clasesCss = "borrar_planAccion";
                }
                boton = "<span " + CURSOR_STYLE + "><img src='" + RUTA_ICONO_BORRAR +
            "' class='" + clasesCss + "' id='" + informacionGeneralPlanAccion.planAccion + "'></span>";
                break;
            case 3:
                clasesCss = "consultar_planAccion";
                boton = "<span " + CURSOR_STYLE + "><img src='" + RUTA_ICONO_CONSULTAR +
            "' class='" + clasesCss + "' id='" + informacionGeneralPlanAccion.idPlanAccion + "'></span>";
                break;
            case 4:
                clasesCss = "modificar_planAccion";
                boton = "<span " + CURSOR_STYLE + "><img src='" + RUTA_ICONO_MODIFICAR +
            "' class='" + clasesCss + "' id='" + informacionGeneralPlanAccion.idPlanAccion + "'></span>";
                break;
        }

        jqueryTablaPlanDeAccionOpciones.dataTable().fnAddData([
        informacionGeneralPlanAccion.planAccion,
        informacionGeneralPlanAccion.tipoPlan,
        informacionGeneralPlanAccion.alcance,
        informacionGeneralPlanAccion.accionesRecomendadas,
        informacionGeneralPlanAccion.accionesIniciadas,
        informacionGeneralPlanAccion.accionesProceso,
        informacionGeneralPlanAccion.accionesFinalizadas,
        boton
        ]);
    });
}

/*
Generar un evento onclick sobre el icono de borrar, llamando la clase "borrar_planAccion"
Guardar el objeto de la fila actual al nivel del DATA TABLE.
*/
function fn_configuracionesTablaInfoPlanesDeAccion() {
    //BAJA
    var tablaAccionOpciones = jqueryTablaPlanDeAccionOpciones.DataTable();
    $('#tablaPlanDeAccionOpciones').on('click', 'tbody .borrar_planAccion', function () {
        globalFilaPlanAccion = this;
        fn_muestraMensajeEliminarPlanAccion(this.id);
    });
}
/*
Generar un evento onclick sobre el icono de lupa, llamando la clase "consultar_planAccion"
*/
function fn_configuracionesTablaPlanDeAccionDetalleConsulta() {
    //Consulta
    var tablaPlanDeAccionDetalleConsulta = jqueryTablaPlanDeAccionOpciones.DataTable();
    var tipopAccion = 3; //la accion es para consulta
    $('#tablaPlanDeAccionOpciones').on('click', 'tbody .consultar_planAccion', function () {
        fn_obtenerDetalleConsultaPlanDeAccion(this.id, tipopAccion);
    });
}

/*
Generar un evento onclick sobre el icono de lapiz, llamando la clase "modificar_planAccion"
*/
function fn_configuracionesTablaPlanDeAccionDetalleModificacion() {
    //Consulta
    var tablaPlanDeAccionDetalleModificacion = jqueryTablaPlanDeAccionOpciones.DataTable();
    var tipopAccion = 4; //la accion es para modificacion
    $('#tablaPlanDeAccionOpciones').on('click', 'tbody .modificar_planAccion', function () {
        fn_obtenerDetalleModificaPlanDeAccion(this.id, tipopAccion);
    });
}

/*
Obtiene los ciclos de evaluacion creados hasta el momento.
*/
function obtenerCiclosEvaluacion() {
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    var idCentroDeTrabajo = globalDdlCentroDeTrabajo.value;

    doAjax.call(settings = {
        url: URL_CICLO_EVALUACION
    },
    params = { idEmpresa: idEmpresa, idCentroDeTrabajo: idCentroDeTrabajo },
    function success(response) {
        if (response != null && response.d != null && response.d.length > 0) {
            limpiarCombos(globalDdlCicloEvaluacion.id);

            var i = 0;
            response.d.forEach(function (element) {
                var fechaInicio = new Date(parseInt(element.fechaInicio.substr(6)));

                Date.prototype.ddmmyy = function () {
                    var mm = this.getMonth() + 1;
                    var dd = this.getDate();
                    return [
                         (dd > 9 ? '' : '0') + dd,
                         (mm > 9 ? '' : '0') + mm,
                         this.getFullYear()

                    ].join('');
                };

                var ciclo = element.cicloEvaluacion + '-' + fechaInicio.ddmmyy();
                globalDdlCicloEvaluacion.options[(i += 1)] = new Option(ciclo, element.idEvaluacion);
                if (element.estatus == 'INACTIVO') {
                    globalDdlCicloEvaluacion.options[i].disabled = true;
                }
            });
        } else {
            globalDdlCicloEvaluacion.value = 0;
        }
    },
    function complete(response) {
        fn_validaPlandeAccion();
    },
    showLoading = true);
}


/*
Se obtiene el porcentaje de avance por cada guia de evaluacion
*/
function fn_obtenerGuiasDeReferenciaActivas() {
    var solicitud = {
        idEmpresa: doAjax.obtenerIdentificadorEmpresa(),
        idCentroDeTrabajo: globalDdlCentroDeTrabajo.value,
        idEvaluacion: globalDdlCicloEvaluacion.value
    }

    doAjax.call(settings = {
        url: URL_OBETENER_AVANCE_GUIAS_ACTIVAS
    },
    params = { solicitud: solicitud },
    function success(response) {
        if (response != null && response.d != null && response.d.length > 0) {
            response.d.forEach(function (datos) {
                var porcentajeAvance = Math.round(datos.porcentajeAvance);
                var porcentajeMinimo = Math.round(datos.totalTrabajadores);

                switch (datos.idGuia) {
                    case 1:
                        fn_showAvanceGuiaUno(porcentajeAvance, porcentajeMinimo);
                        break;
                    case 2:
                        fn_showAvanceGuiaDos(porcentajeAvance, porcentajeMinimo);
                        break;
                    case 3:
                        fn_showAvanceGuiaTres(porcentajeAvance, porcentajeMinimo);
                        break;
                    case 4:
                        fn_muestraOpcionIntegral(porcentajeAvance, porcentajeMinimo);
                        break;
                    default:
                        fn_showAvanceGuiaUno(porcentajeAvance, porcentajeMinimo);
                        break;
                }
            });
        }
    },
    function complete(response) { },
    showLoading = true);
}

/*
Obtiene un color de fondo segun el porcentaje de avance.
*/
function fn_backgroundColorPorcentaje(porcentaje, porcentajeMinimo) {
    return porcentaje >= porcentajeMinimo ? "green" : "red";
}

/*
Obtiene un color de letra segun el porcentaje de avance.
*/
function fn_fontColorPorcentaje(porcentaje, porcentajeMinimo) {
    return porcentaje >= porcentajeMinimo ? "#000000" : "#FFFFFF";
}

/*
Desabilita los radio button si el avance es menor a porcentaje minimo requerido.
*/
function fn_disabledRadioButton(porcentaje, porcentajeMinimo) {
    return porcentaje < porcentajeMinimo;
}
/*
Muestra el porcentaje de avance de la guia 1
*/
function fn_showAvanceGuiaUno(porcentaje, porcentajeMinimo) {
    globaljQueryLblPorcentajeAts.html("ATS  " + porcentaje + "%").css({ "color": fn_fontColorPorcentaje(porcentaje, porcentajeMinimo) });
    globalDivRadioGuiaUno.style.display = PLAN_ACCION_DISPLAY_BLOCK;
    globalDivRadioGuiaUno.style.backgroundColor = fn_backgroundColorPorcentaje(porcentaje, porcentajeMinimo);
    globalRadioButtonAts.value = porcentaje;

    $("#pm" + globalRadioButtonAts.id).val(porcentajeMinimo);
}

/*
Muestra el porcentaje de avance de la guia 2
*/
function fn_showAvanceGuiaDos(porcentaje, porcentajeMinimo) {
    globaljQueryLblPorcentajeFrp.html("FRP  " + porcentaje + "%").css({ "color": fn_fontColorPorcentaje(porcentaje, porcentajeMinimo) });
    globalDivRadioGuiaDos.style.display = PLAN_ACCION_DISPLAY_BLOCK;
    globalDivRadioGuiaDos.style.backgroundColor = fn_backgroundColorPorcentaje(porcentaje, porcentajeMinimo);
    globalRadioButtonFrp.value = porcentaje;

    $("#pm" + globalRadioButtonFrp.id).val(porcentajeMinimo);
}

/* 
Muestra el porcentaje de avance de la guia 3
*/
function fn_showAvanceGuiaTres(porcentaje, porcentajeMinimo) {
    globaljQueryLblPorcentajeFrpEo.html("FRP/EO  " + porcentaje + "%").css({ "color": fn_fontColorPorcentaje(porcentaje, porcentajeMinimo) });
    globalDivRadioGuiaTres.style.display = PLAN_ACCION_DISPLAY_BLOCK;
    globalDivRadioGuiaTres.style.backgroundColor = fn_backgroundColorPorcentaje(porcentaje, porcentajeMinimo);
    globalRadioButtonFrpEo.value = porcentaje;

    $("#pm" + globalRadioButtonFrpEo.id).val(porcentajeMinimo);
}
/*
Muestra la opcion "Integral" y el avance en conjunto de las guias, segun aplique (G1 y G2 o G1 y G3).
*/
function fn_muestraOpcionIntegral(porcentaje, porcentajeMinimo) {
    globaljQueryLblPorcentajeIntegral.html("Integral " + porcentaje + "%").css({ "color": fn_fontColorPorcentaje(porcentaje, porcentajeMinimo) });
    globalDivRadioIntegral.style.display = PLAN_ACCION_DISPLAY_BLOCK;
    globalDivRadioIntegral.style.backgroundColor = fn_backgroundColorPorcentaje(porcentaje, porcentajeMinimo);
    globalRadioButtonIntegral.value = porcentaje;

    $("#pm" + globalRadioButtonIntegral.id).val(porcentajeMinimo);
}

/*
Retorna true si el avance esta al 100 %
*/
function fn_validaAvance(porcentajeAvance) {
    return porcentajeAvance == 100;
}

/*
Se ejecuta esta funcion cuando se pulsa el boton Crear.
*/
function fn_crearPlanAccion() {
    if (fn_validaCamposRequeridos()) {
        var planACrear = fn_obtenerPlanACrear();
        fn_muestraPanelMensajePlanDeAccion(planACrear);
    }
}

/*
Obtiene el valor del radioButton "radioButtonTipoPlanDeAccion" 
opcion 1:  Crear NUEVO Plan de Acción
opcion 2: Crear COMPLEMENTO de Plan de Acción
*/
function fn_obtenerPlanACrear() {
    return radioValue = $("input[name='radioButtonTipoPlanDeAccion']:checked").val();
}

/*
Contruye un mensaje basado en las opciones seleccionas de la seccion alcanca y Plan de accion.
Muestra el mensaje en pantalla.
*/
function fn_muestraPanelMensajePlanDeAccion(opcion) {
    var mensajePlan = "1".localeCompare(opcion) == 0 ? NUEVO_PLAN_DE_ACCION :
        "2".localeCompare(opcion) == 0 ? COMPLEMENTO_PLAN_DE_ACCION : '';

    if (fn_validaMuestraMinima()) {
        globalLblMensajePlanDeAccion.innerHTML = fn_obtenerMensajePlanDeAccion(mensajePlan);

        globlalBtnOpcionSiPlanAccion.value = opcion;
        globalPanelMensajePlanDeAcccion.style.display = PLAN_ACCION_DISPLAY_BLOCK;
    } else {
        muestraMensajeGeneralSinBoton(CONSTANTE_MENSAJE_NO_CUMPLE_MUESTRA);
    }
}

/*
Construye el mensaje a mostrar para crear el Plan de accion.
*/
function fn_obtenerMensajePlanDeAccion(mensaje) {
    var alcance = fn_obtnerTextoAlcance();
    var mensajeNuevoPlan = '';
    mensajeNuevoPlan = globalMensajeNuevoPlan.replace("{1}", alcance);
    mensajeNuevoPlan = mensajeNuevoPlan.replace("{2}", mensaje);
    return mensajeNuevoPlan;
}

/*
Obtiene un texto en base al id de cada radioButton en la seccion de alcance.
*/
function fn_obtnerTextoAlcance() {
    var texto = '';
    var radioId = $("input[name='radioButtonAlcance']:checked").attr('id');
    switch (radioId) {
        case 'radioButtonAts':
            texto = 'ATS';
            break;
        case 'radioButtonFrp':
            texto = 'FRP';
            break;
        case 'radioButtonFrpEo':
            texto = 'FRP/EO ';
            break;
        case 'radioButtonIntegral':
            texto = 'Integral';
            break;
        default:
            texto = '';
            break;
    }
    return texto;

}

/*
Obtiene un texto en base al id de cada radioButton en la seccion de alcance.
*/
function fn_obtnerValorTextoAlcance() {
    var valorOpcion = 0;
    var radioId = $("input[name='radioButtonAlcance']:checked").attr('id');
    switch (radioId) {
        case 'radioButtonAts':
            valorOpcion = 1;
            break;
        case 'radioButtonFrp':
            valorOpcion = 2;
            break;
        case 'radioButtonFrpEo':
            valorOpcion = 3;
            break;
        case 'radioButtonIntegral':
            valorOpcion = 4;
            break;
        default:
            valorOpcion = 1;
            break;
    }
    return valorOpcion;

}

/*
Si el valor del radioButtton es igual a 100 se cumple a muestra minima.
*/
function fn_validaMuestraMinima() {
    var radioValue = $("input[name='radioButtonAlcance']:checked").val();
    var porcentajeMinimo = $("#pm" + $("input[name='radioButtonAlcance']:checked").attr('id')).val();

    return parseInt(radioValue) >= parseInt(porcentajeMinimo);
}

/*
Valida que haya opciones seleeciones seleccionadas.
*/
function fn_validaCamposRequeridos() {
    if (!fn_validaOpcionAlcance()) {
        muestraMensajeGeneralSinBoton(CONSTANTE_MENSAJE_ALCANCE);

    } else if (!fn_validaOpcionPlanAccion()) {
        muestraMensajeGeneralSinBoton(CONSTANTE_MENSAJE_OPCION_PLAN);
    } else {
        return true;
    }
    return false;
}

/* 
Valida que se haya seleccionado alguna opcion de alcance.
*/
function fn_validaOpcionAlcance() {
    let alcance = $('input[name=radioButtonAlcance]:checked').val();
    return alcance != undefined;
}

/*
 Otiene el valor de la opcion seleccionaa en la seccion alcance:
 1=ATS
 2=FRP
 3=FRP/EO
 4= Integral
*/
function fn_valorOpcionAlcance() {
    return $('input[name=radioButtonAlcance]:checked').val();;
}

/*
Valida que sa haya seleccionado alguna opcion de Plande accion.
*/
function fn_validaOpcionPlanAccion() {
    let plan = $('input[name=radioButtonTipoPlanDeAccion]:checked').val();
    return plan != undefined;
}

/* 
Oculta el mensaje para crear el plan de accion.
*/
function fn_olcultaMensaje() {
    globalPanelMensajePlanDeAcccion.style.display = PLAN_ACCION_DISPLAY_NONE;
}
/* 
Oculta el mensaje para dar de baja el plan de accion.
*/
function fn_olcultaMensajeEliminarPlanAccion() {
    globalPanelMensajeEliminarPlanDeAcccion.style.display = PLAN_ACCION_DISPLAY_NONE;
}
/*
Ejecuta el plan de Accion de acuerdo a las opciones seleccionadas.
opcion 1:  Crear NUEVO Plan de Acción
opcion 2: Crear COMPLEMENTO de Plan de Acción
*/
function fn_ejecutaPlanDeAccion() {
    fn_olcultaMensaje();
    var opcionPlanDeAccion = fn_obtenerPlanACrear();
    var alcance = fn_obtnerValorTextoAlcance();

    if (opcionPlanDeAccion > 0 && alcance > 0) {
        var solicitud = fn_generarObjetoPlanDeAccion(opcionPlanDeAccion, alcance);

        doAjax.call(settings = {
            url: URL_GENERAR_PLAN_DE_ACCION
        },
        params = { solicitud: solicitud },
        function success(response) {
            if (response != null && response.d != null) {
                fn_validaDatosPlanDeAccion(response);
            }
        },
        function complete(response) { },
        showLoading = true);
    }
}
/*
Valida los datos del plan de accion retornados por el servicio.
insrta los datos en la tabla pLandeAccion.
*/
function fn_validaDatosPlanDeAccion(response) {
    if (response.d.mensaje != undefined && response.d.mensaje != null && response.d.mensaje != '') {
        muestraMensajeGeneralSinBoton(response.d.mensaje);
    } else if (response.d.idPlanDeAccion > 0) {
        globalPanelInformacionPlanAccion.style.display = PLAN_ACCION_DISPLAY_BLOCK;
        globalTxtCodigoPlanAccion.value = response.d.codigoPlanAccion;
        globalTxtEstatusPlanAccion.value = response.d.estatusPlan;
        globalIdPlanDeAccion = response.d.idPlanDeAccion;

        jqueryTablaPlanDeAccion.DataTable().clear().draw();
        response.d.listaDeRecomendaciones.forEach(function (recomendacion) {
            jqueryTablaPlanDeAccion.dataTable().fnAddData([
            recomendacion.descNivelPrioridad,
            recomendacion.descRecomendacion,
            recomendacion.descEstatus,
            recomendacion.fechaRealizacion,
            recomendacion.clasificacionPlan,
            fn_obtenerHtmlColorNivelRiesgoResultado(recomendacion.desNivelRiesgo),
            recomendacion.tipoDeAccion,
            "<input type='radio' value='" + recomendacion.idPlanAccionRecomendacion +
            "' name='radioButtonRecomendacion' onclick='fn_obtenerDatosRecomendacion(\"" + recomendacion.tipoRecomendacion + "\","
            + response.d.idPlanDeAccion + "," + recomendacion.idNivelPrioridad + ","
            + recomendacion.idRecomendacionCatalogo + " ,\"" + recomendacion.descEstatus + "\" ,\"" + recomendacion.clasificacionPlan + "\")'/>",

             "<span " + CURSOR_STYLE + "><img src='" + RUTA_ICONO_BORRAR +
                "' class='borrar_fila' id='" + recomendacion.tipoRecomendacion + recomendacion.idPlanAccionRecomendacion + "'></span>"
            ]);
        });

        globalReporteExcel = response.d.listaDeRecomendaciones.length > 0;
    } else {
        globalPanelInformacionPlanAccion.style.display = PLAN_ACCION_DISPLAY_NONE
        jqueryTablaPlanDeAccion.DataTable().clear().draw();
        muestraMensajeGeneralSinBoton('Estimado usuario, le informamos que no hay personal que requiera un plan de acción.');
    }
}

function fn_obtenerDatosRecomendacion(tipoRecomendacion, idPlanAccion, idNivel, idRecomendacionCatalogo, estatus, desClasificacion) {
    globalIdRecomendacionCatalogo = idRecomendacionCatalogo;
    globalTipoRecomendacion = tipoRecomendacion;
    globalIdPlanDeAccion = idPlanAccion;
    globalIdNivel = idNivel;
    globalEstatusPlanRecomendacion = estatus;
    globalClasificacionPlan = desClasificacion;
}
/*
obtener el detalle de plan de accion para consulta
tipoAccion 2 baja, 3 alta, 4 modificacion
*/
function fn_obtenerDetalleConsultaPlanDeAccion(idPlanAccion, tipoAccion) {
    var tipoProceso = 2; //para obtener las recomendaciones el tipo de proceso debe ser 2

    doAjax.call(settings = {
        url: URL_PLAN_DE_ACCION_DETALLE
    },
    params = { idPlanAccion: idPlanAccion, proceso: tipoProceso, accion: tipoAccion },
    function success(response) {
        if (response != null && response.d != null) {
            fn_insertarDetallePlanAccionTabla(response, idPlanAccion);
        }
    },
    function complete(response) { },
    showLoading = true);
}

/*
obtener el detalle de plan de accion para modificacion
tipoAccion 2 baja, 3 alta, 4 modificacion
*/
function fn_obtenerDetalleModificaPlanDeAccion(idPlanAccion, tipoAccion) {
    globalIdPlanDeAccion = idPlanAccion;
    var tipoProceso = 2; //para obtener las recomendaciones el tipo de proceso debe ser 2

    doAjax.call(settings = {
        url: URL_PLAN_DE_ACCION_DETALLE
    },
    params = { idPlanAccion: idPlanAccion, proceso: tipoProceso, accion: tipoAccion },
    function success(response) {
        if (response != null && response.d != null) {
            fn_insertarDetalleModificacionPlanAccionTabla(response, idPlanAccion);
        }
    },
    function complete(response) { },
    showLoading = true);
}

/*
insrta los datos en la tabla de detalleConsultapLandeAccion.
*/
function fn_insertarDetallePlanAccionTabla(response, idPlandeAccion) {
    globalPanelPlanDeAccionDetalleConsulta.style.display = PLAN_ACCION_DISPLAY_BLOCK;
    jqueryTablaPlanDeAccionDetalleConsulta.DataTable().clear().draw();
    if (response.d.length > 0) {
        globalReporteExcel = true;
        globalIdPlanDeAccion = idPlandeAccion;
        response.d.forEach(function (recomendacion) {
            jqueryTablaPlanDeAccionDetalleConsulta.dataTable().fnAddData([
            recomendacion.descNivelPrioridad,
            recomendacion.descRecomendacion,
            recomendacion.descEstatus,
            recomendacion.fechaRealizacion,
            recomendacion.clasificacionPlan,
            fn_obtenerHtmlColorNivelRiesgoResultado(recomendacion.desNivelRiesgo),
            recomendacion.tipoDeAccion
            ]);
        });
    } else {
        globalReporteExcel = false;
        globalIdPlanDeAccion = 0;
    }
}

/*
insrta los datos en la tabla de detalleConsultapLandeAccion.
*/
function fn_insertarDetalleModificacionPlanAccionTabla(response, idPlanAccion) {
    globalPanelPlanDeAccionDetalleModificacion.style.display = PLAN_ACCION_DISPLAY_BLOCK;
    jqueryTablaPlanDeAccionDetalleModificacion.DataTable().clear().draw();
    if (response.d.length > 0) {
        globalReporteExcel = true;
        globalIdPlanDeAccion = idPlanAccion;
        response.d.forEach(function (recomendacion) {
            var clasesCss;
            if ('Sin asignar' == recomendacion.descEstatus) {
                clasesCss = "borrar_fila";
            } else {
                clasesCss = "borrar_filaDisabled";
            }
            jqueryTablaPlanDeAccionDetalleModificacion.dataTable().fnAddData([
            recomendacion.descNivelPrioridad,
            recomendacion.descRecomendacion,
            recomendacion.descEstatus,
            recomendacion.fechaRealizacion,
            recomendacion.clasificacionPlan,
            fn_obtenerHtmlColorNivelRiesgoResultado(recomendacion.desNivelRiesgo),
            recomendacion.tipoDeAccion,
            "<input type='radio' value='" + recomendacion.idPlanAccionRecomendacion +
            "' name='radioButtonRecomendacion' onclick='fn_obtenerDatosRecomendacion(\"" + recomendacion.tipoRecomendacion + "\","
            + idPlanAccion + "," + recomendacion.idNivelPrioridad + ","
            + recomendacion.idRecomendacionCatalogo + " ,\"" + recomendacion.descEstatus + "\",\"" + recomendacion.clasificacionPlan + "\")'/>",

             "<span " + CURSOR_STYLE + "><img src='" + RUTA_ICONO_BORRAR +
                "' class='" + clasesCss + "' id='" + recomendacion.tipoRecomendacion + recomendacion.idPlanAccionRecomendacion + "'></span>"
            ]);
        });
    } else {
        globalReporteExcel = false;
        globalIdPlanDeAccion = 0;
    }
}

/*
Identifica el id si es categoría o dominio.
*/
function fn_obtenerIdCategoriaDominio(recomendacion) {
    return recomendacion.idAccionRecoCategoria > 0 ? recomendacion.idAccionRecoCategoria :
        recomendacion.idAccionRecoDominio > 0 ? recomendacion.idAccionRecoDominio : 0;
}

/*
Genera un objeto de tipo plan Acción.
*/
function fn_generarObjetoPlanDeAccion(tipoOpcionPlan, alcancePlanAccion) {
    return {
        idEmpresa: doAjax.obtenerIdentificadorEmpresa(),
        idCentroDeTrabajo: globalDdlCentroDeTrabajo.value,
        idEvaluacion: globalDdlCicloEvaluacion.value,
        tipoDeOpcionPlan: tipoOpcionPlan,
        alcancePlanAccion: alcancePlanAccion,
    }
}


/*
Muestra el mensaje para eliminar una recomendación.
*/
function fn_muestraMensajeEliminarRecomendacion(idRecomendacion) {
    globalBtnAceptarEliminar.value = idRecomendacion;
    globalPanelMensajeEliminarRecomendacion.style.display = PLAN_ACCION_DISPLAY_BLOCK;
}

/*
Muestra el mensaje para eliminar una recomendación.
*/
function fn_muestraMensajeEliminarRecomendacionModificacion(idRecomendacion) {
    globalBtnAceptarEliminarModificacion.value = idRecomendacion;
    globalPanelMensajeEliminarRecomendacionModificacion.style.display = PLAN_ACCION_DISPLAY_BLOCK;
}

/*
Muestra el mensaje para eliminar una recomendación.
*/
function fn_muestraMensajeEliminarPlanAccion(planAccion) {
    globalBtnOpcionSiEliminarPlanAccion.value = planAccion;
    globalPanelMensajeEliminarPlanDeAcccion.style.display = PLAN_ACCION_DISPLAY_BLOCK;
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
    return '<div class="' + textClass + '">' + resultado + '</label>';
}
/*
Oculta el mensaje eliminar recomendacion
*/

function fn_cancelarEliminar() {
    globalPanelMensajeEliminarRecomendacion.style.display = PLAN_ACCION_DISPLAY_NONE;
    globalPanelMensajeEliminarRecomendacionModificacion.style.display = PLAN_ACCION_DISPLAY_NONE;
}

/*
Oculta el mensaje eliminar recomendacion Modificacion
*/

function fn_cancelarEliminarModificacion() {
    globalPanelMensajeEliminarRecomendacionModificacion.style.display = PLAN_ACCION_DISPLAY_NONE;
}


/*
Elimina una recomendacion mediante una peticon ajax.
Si el resultado es true, elimina la fila seleccionada,
sin necesidad de recargar los datos.
*/
function fn_eliminarRecomendacion() {
    globalPanelMensajeEliminarRecomendacion.style.display = PLAN_ACCION_DISPLAY_NONE;
    var peticion = fn_generarObjetoEliminarRecomendacion();//divido el tipo de recomendacion y el id de recomendacion

    doAjax.call(settings = {
        url: URL_ELIMINAR_RECOMENDACION
    },
    params = { idRecomendacion: peticion.idRecomendacion, tipoRecomendacion: peticion.tipoRecomendacion },
    function success(response) {
        if (response && globalFilaRecomendacion != undefined) {
            var table = jqueryTablaPlanDeAccion.DataTable();
            table.row($(globalFilaRecomendacion).closest('tr')).remove().draw(false);
            globalFilaRecomendacion = null;
        }
    },
    function complete(response) { },
    showLoading = true);
}

/*
Genera un objeto de tipo eliminar Recoomendacion Modificacion.
*/
function fn_generarObjetoEliminarRecomendacion() {
    return {
        tipoRecomendacion: globalBtnAceptarEliminar.value.split(/(\d+)/)[0],
        idRecomendacion: globalBtnAceptarEliminar.value.split(/(\d+)/)[1],
    }
}

/*
Elimina una recomendacion mediante una peticon ajax.
Si el resultado es true, elimina la fila seleccionada en la opcion de modificacion,
sin necesidad de recargar los datos.
*/
function fn_eliminarRecomendacionModificacion() {
    globalPanelMensajeEliminarRecomendacionModificacion.style.display = PLAN_ACCION_DISPLAY_NONE;
    var peticion = fn_generarObjetoEliminarRecomendacionModificacion();//divido el tipo de recomendacion y el id de recomendacion

    doAjax.call(settings = {
        url: URL_ELIMINAR_RECOMENDACION
    },
    params = { idRecomendacion: peticion.idRecomendacion, tipoRecomendacion: peticion.tipoRecomendacion },
    function success(response) {
        if (response && globalFilaRecomendacion != undefined) {
            var table = jqueryTablaPlanDeAccionDetalleModificacion.DataTable();
            table.row($(globalFilaRecomendacion).closest('tr')).remove().draw(false);
            globalFilaRecomendacion = null;
        }
    },
    function complete(response) { },
    showLoading = true);
}

/*
Genera un objeto de tipo eliminar Recoomendacion Modificacion.
*/
function fn_generarObjetoEliminarRecomendacionModificacion() {
    return {
        tipoRecomendacion: globalBtnAceptarEliminarModificacion.value.split(/(\d+)/)[0],
        idRecomendacion: globalBtnAceptarEliminarModificacion.value.split(/(\d+)/)[1],
    }
}

/*
Elimina un pla de accion mediante una peticon ajax.
Si el resultado es true, elimina la fila seleccionada,
sin necesidad de recargar los datos.
*/
function fn_eliminaPlanDeAccion() {
    globalPanelMensajeEliminarPlanDeAcccion.style.display = PLAN_ACCION_DISPLAY_NONE;
    var planAccion = globalBtnOpcionSiEliminarPlanAccion.value;
    var idEvaluacion = globalDdlCicloEvaluacion.value;

    doAjax.call(settings = {
        url: URL_BAJA_PLAN_ACCION
    },
    params = { planAccion: planAccion, idEvaluacion: idEvaluacion },
    function success(response) {
        if (response && globalFilaPlanAccion != undefined) {
            muestraMensajeGeneral("El plan de acción se eliminó correctamente", true);
            var table = jqueryTablaPlanDeAccionOpciones.DataTable();
            table.row($(globalFilaPlanAccion).closest('tr')).remove().draw(false);
            globalFilaPlanAccion = null;
        }
    },
    function complete(response) { },
    showLoading = true);
}

/*
Generar un evento onclick sobre el icono de borrar, llamando la clase "borrar_fila"
Guardar el objeto d ela fila actual al nivel del DATA TABLE.
*/
function fn_configuracioneTablaPlanDeAccion() {
    var table = jqueryTablaPlanDeAccion.DataTable();
    $('#tablaPlanDeAccion').on('click', 'tbody .borrar_fila', function () {
        if (this.id != undefined && this.id != "") {
            globalFilaRecomendacion = this;
            fn_muestraMensajeEliminarRecomendacion(this.id);
        }
    });
}

/*
Generar un evento onclick sobre el icono de borrar, llamando la clase "borrar_fila"
Guardar el objeto d ela fila actual al nivel del DATA TABLE.
*/
function fn_configuracionesTablaPlanDeAccionEliminarDetalleModificacion() {
    var table = jqueryTablaPlanDeAccionDetalleModificacion.DataTable();
    $('#tablaPlanDeAccionDetalleModificacion').on('click', 'tbody .borrar_fila', function () {
        if (this.id != undefined && this.id != "") {
            globalFilaRecomendacion = this;
            fn_muestraMensajeEliminarRecomendacionModificacion(this.id);
        }
    });

}

/*
Función llamada por el botón Confiurar acción
*/
function fn_configurarAccion() {
    if (fn_validaRecomendacionSeleccionada()) {
        let idRecomendacion = fn_obtenerIdRecomencionAEditar();
        let modulo = "Alta".localeCompare(globalNombreModulo) == 0 ? 1 :
                        "Modificaciones".localeCompare(globalNombreModulo) == 0 ? 4 : 0;
        let estatus = "Asignado".localeCompare(globalEstatusPlanRecomendacion) == 0 ||
            "Finalizado".localeCompare(globalEstatusPlanRecomendacion) == 0 ? 1 : 0;
        let accion = 0;

        if (estatus == 1) {
            accion = 4;
        } else if (estatus == 0) {
            accion = 1;
        }


        var form = document.createElement("form");
        form.setAttribute("method", "post");
        form.setAttribute("action", "WfPrevencion.aspx?accion=" + accion);
        form.setAttribute("target", "_self");

        let inputIdRecomendacion = crearElemetoInputHtml("idRecomendacionGeneral", idRecomendacion);
        let inputIdPlanAccion = crearElemetoInputHtml("idPlanDeAccion", globalIdPlanDeAccion);
        let inputTipoRecomendacion = crearElemetoInputHtml("tipoRecomendacion", globalTipoRecomendacion);
        let inputTipoAccion = crearElemetoInputHtml("tipoAccion", 2);
        let inputIdNivel = crearElemetoInputHtml("idNivel", globalIdNivel);
        let inputRecoCatalogo = crearElemetoInputHtml("idRecomendacionCatalogo", globalIdRecomendacionCatalogo);
        let inputModulo = crearElemetoInputHtml("modulo", modulo);
        let inputIdCicloEva = crearElemetoInputHtml("idCicloEvaluacion", globalDdlCicloEvaluacion.value);
        let inputEstatus = crearElemetoInputHtml("descEstatus", estatus);
        let inputDesClasificacion = crearElemetoInputHtml("desClasificacion", globalClasificacionPlan);



        form.appendChild(inputIdRecomendacion);
        form.appendChild(inputIdPlanAccion);
        form.appendChild(inputTipoRecomendacion);
        form.appendChild(inputTipoAccion);
        form.appendChild(inputIdNivel);
        form.appendChild(inputRecoCatalogo);
        form.appendChild(inputModulo);
        form.appendChild(inputIdCicloEva);
        form.appendChild(inputEstatus);
        form.appendChild(inputDesClasificacion);

        document.body.appendChild(form);
        form.submit();
        document.body.removeChild(form);




    } else {
        muestraMensajeGeneralSinBoton("Por favor eliga una recomendación.");
    }
}


function crearElemetoInputHtml(nombre, valor) {
    var inputElement = document.createElement('input');
    inputElement.type = 'hidden';
    inputElement.name = nombre;
    inputElement.value = valor;

    return inputElement;
}

/*
Función llamada por el botón Agregar acción
*/
function fn_agregarAccion() {
    let idRecomendacion = fn_obtenerIdRecomencionAEditar();
    var form = document.createElement("form");
    form.setAttribute("method", "post");
    form.setAttribute("action", "WfPrevencion.aspx?accion=1");
    form.setAttribute("target", "_self");

    let inputIdPlanAccion = crearElemetoInputHtml("idPlanDeAccion", globalIdPlanDeAccion);
    let inputTipoAccion = crearElemetoInputHtml("tipoAccion", 1);
    let inputModulo = crearElemetoInputHtml("modulo", 4);
    let inputIdCicloEva = crearElemetoInputHtml("idCicloEvaluacion", globalDdlCicloEvaluacion.value);

    form.appendChild(inputIdPlanAccion);
    form.appendChild(inputTipoAccion);
    form.appendChild(inputModulo);
    form.appendChild(inputIdCicloEva);

    document.body.appendChild(form);
    form.submit();
    document.body.removeChild(form);


}

/*
Obtiene el valor del radioButton :radioButtonRecomendacion 
Equivale al id de la recomendación.
*/
function fn_obtenerIdRecomencionAEditar() {
    return radioValue = $("input[name='radioButtonRecomendacion']:checked").val();
}

/*
Valida que se haya seleccionado una recomendación.
*/
function fn_validaRecomendacionSeleccionada() {
    let alcance = $('input[name=radioButtonRecomendacion]:checked').val();
    return alcance != undefined && globalIdPlanDeAccion;
}

/**
* Permite generar y desgargar el reporte del Plan de Accion.
*/
function fn_exportarPlanDeAccion() {
    if (globalReporteExcel && globalIdPlanDeAccion > 0) {
        window.open('WfReportePlanDeAccion.aspx?idPlanAccion=' + globalIdPlanDeAccion);
    } else {
        muestraMensajeGeneralSinBoton('Ningún dato disponible para el reporte.');
    }
}

/**
* Objeto con funciones onchage por campo.
*/
var filtrosPlanDeAccionOnChange = {
    empresa: function () {
        doAjax.filtroSubempresa();

        ocultarCampos();
        limpiarCombos(globalDdlCicloEvaluacion.id);
    },
    subempresa: function () {
        doAjax.filtoCentroDeTrabajo();

        ocultarCampos();
        limpiarCombos(globalDdlCicloEvaluacion.id);
    },
    centroDeTrabajo: function () {
        ocultarCampos();
        limpiarCombos(globalDdlCicloEvaluacion.id);

        obtenerCiclosEvaluacion();
    },
    cicloEvaluacion: function () {
        ocultarCampos();

        fn_operacionesModulo();
    }
}