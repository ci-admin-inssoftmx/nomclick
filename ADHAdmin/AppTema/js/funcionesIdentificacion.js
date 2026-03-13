/*Variables globales Identificacion*/

var globalTituloIdentificacion = document.getElementById("tituloIdentificacion");
var globalDdlTipoEnvio = document.getElementById("ddlTipoEnvio");
var globalDivTipoEnvio = document.getElementById("divTipoEnvio");
var globalCheckBoxTodos = document.getElementById("checkBoxTodos");
var globalBtnEnviarEvaluacion = document.getElementById("btnEnviarEvaluacion");
var jqueryTablaEnvioCuestionario = $("#tablaEnvioCuestionario");
var jqueryTablaSeguimientoCuestionario = $("#tablaSeguimientoCuestionario");
var globalDdlEmpresa = document.getElementById("ddlEmpresa");
var globalDdlSubEmpresa = document.getElementById("ddlSubEmpresa");
var globalDdlCentroDeTabajo = document.getElementById("ddlCentroDeTrabajo");
var globalPanelEnvio = document.getElementById("panelEnvio");
var globalPanelSeguimiento = document.getElementById("panelSeguimiento");
var globalDivOcultaTabla = document.getElementById("tablaOcultaEnvioCuestionario");
var globalDivBtnEnviar = document.getElementById("divBtnEnviar");
var globalDivMensajePrimeraVez = document.getElementById("divMensajeAlertaPrimeraVez");
var globalDivGuiasNom035 = document.getElementById("divGuiasNom035");
var globalDdlGuiasNom035 = document.getElementById("ddlGuiasNom035");
var globalLimiteBytesPorArchivo = '';
var globalExtensionesValidas = '';
var globalNombreModulo = '';
var globalPanelSeleccionarArchivos = document.getElementById("panelSeleccionarArchivos");
var globalBtnCancelarArchivosSeguimiento = document.getElementById("btnCancelarArchivosSeguimiento");
var globalBtnGuardarArchivosSeguimiento = document.getElementById("btnGuardarArchivosSeguimiento");
var globalBtnSeleccionaArchivoSeguimiento = document.getElementById("btnSeleccionaArchivoSeguimiento");
var globalImgExcelSeguimiento = document.getElementById("imgExcelSeguimiento");
var globalPanelMensajesIndentificacion = document.getElementById("panelMensajesIndentificacion");
var globalBtnEliminarArchivoGuardado = document.getElementById("btnEliminarArchivoGuardado");
var globalArchivosSeleccionados = [];
var rowIdCounter = 0;
var globlaljQueryLblmensaje = $("#lblCargaArchivosMensaje");
var globlaljQueryLblmensajeIdentificacion = $("#lblMensajeIndentificacion");
var globalPanelFiltros = document.getElementById("panelFiltros");
var globalTxtCicloEvaluacion = document.getElementById("txtCicloEvaluacion");
var globalLblContadorPendientes = document.getElementById("lblContadorPendientes");
var globalIdListaPendientes = [];
var globalDivCuestionariosPendientes = document.getElementById("divCuestionariosPendientes");
var globalBtnAceptarEnvio = document.getElementById('btnAceptarEnvio');
/*-----------------------------------------------------------------------
------------------------Variables de Cuestionario------------------------
-------------------------------------------------------------------------*/
var globalModulo = document.getElementById("ContentPlaceHolder1_modulo");
var globalIdEnvio = document.getElementById("idEnvio");
var globalEstatusEnvio = document.getElementById("estatusEnvio");
var globalIdBuscador = document.getElementById("idBuscador");
var globalPnlCuestionario = document.getElementById("pnlCuestionario");
var globalDivPanelSeguimientoGuiasEmpleado = document.getElementById("panelSeguimientoGuiasEmpleado");
var globalPnlInfoUsuarios = document.getElementById("pnlInfoUsuarios");
var globalPnlFolio = document.getElementById("pnlFolio");
var globalPnlInfoCuestionario = document.getElementById("pnlInfoCuestionario");
var globalIdEmpleadoRedireccion = document.getElementById("ContentPlaceHolder1_idUsuarioRedireccion");
var jqueryTablaSeguimientoGuiasEmpleado = $("#tablaSeguimientoGuiasEmpleado");
var globalDivOcultaSeguimientoGuiasEmpleado = document.getElementById("ocultaSeguimientoGuiasEmpleado");
var globalLblNoTrabajador = document.getElementById("lblNoTrabajador");
var globalLblNomTrabajador = document.getElementById("lblNomTrabajador");
var globalLblDeptSeccArea = document.getElementById("lblDeptSeccArea");
var globalLblEmpresa = document.getElementById("lblEmpresa");
var globalLblSubEmpresa = document.getElementById("lblSubEmpresa");
var globalLblCentroDeTrab = document.getElementById("lblCentroDeTrab");
var globallblRC = document.getElementById("lblRC");
var globalLblFolio = document.getElementById("lblFolio");
var globalLblSubFolio = document.getElementById("NolblSubFolio");
var globalImgDescargarCuestionario = document.getElementById('idDescargarCuestionario')
var requiereValoracionMedica = [];
var mostrarPreguntas = [];
var recargarLimpiarBuscador = 0;
var globalIdEmpleado;
var globalIdCentroDeTrabajoCuestionarios;
var globalIdEmpresaCuestionarios;
var globalIdGuiaDescarga = 0;
var globalVisualizarInfoUsuarios = 0;
var globalRedirigirModalToTable;
var globalOcultarInfoBuscador = false;
var idEnvioBorrar = 0;  //Variable para borrar preguntas de la 65 a la 68 al seleccionar la resputa No

const cursorIdentificacion = "style=cursor:pointer;";
const rutaIconoDescarga = 'AppTema/images/icon_descargar.png';//para iconos no es necesario una diagonal 
const rutaIconoAdjuntar = 'AppTema/images/icon_adjuntar.png';
const rutaIconoEnviar = 'AppTema/images/icon_enviar.png';
const rutaIconoEditar = 'AppTema/images/icon-editar.png';
const positiveConst = "Positivo";
const negativeConst = "Negativo";
const pendientConst = "Pendiente";
const nuloConst = "Nulo";
const bajoConst = "Bajo";
const medioConst = "Medio";
const altoConst = "Alto";
const muyAltoConst = "Muy alto";
const rutaIconoBorrar = 'AppTema/images/icon-borrar.png';
const rutaIconoVisualizar = 'AppTema/images/icon-consulta.png';
const rutaWFPdfSeguimiento = 'WfSeguimientoPdf.aspx?';
const CONSTANTE_DEFAULT_OPTION = '<option selected="selected" value="0">Seleccione</option>';

var globalDivSubEmpresa = document.getElementById("div-subEmpresa");
var globalDivCentrosAfectados = document.getElementById("divCentrosAfectados");
var globalLblEmpresaFiltro = document.getElementById("lblEmpresaFiltro");
var globalLblSubEmpresaFiltro = document.getElementById("lblSubEmpresaFiltro");





const positivoObject = {
    classColor: "positiveResult",
    iconoColumna4: rutaIconoDescarga,
    iconoColumna5: rutaIconoAdjuntar,
}

const negativoObject = {
    classColor: "negativeResult",
}

const pendienteObject = {
    classColor: "pendienteResult",
    iconoColumna4: rutaIconoEnviar,
    iconoColumna5: rutaIconoEditar,
}
/*******************/

/*
** Función que obtine el catálogo de tipos de envio.
*/
function fn_iniciaFuncionesGeneralesIdentificacion() {
    doAjax.filtrosPredeterminados();
    fn_obtenerConfiguracionesSeguimiento();


    fn_IniciaTablasEnvioCuestionarios();
    //document.getElementById("ContentPlaceHolder1_WfBusquedaSocio1_associateContainer").style.display = 'block';


    globalNombreModulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    fn_changeLabelSindicato();
    muestraModuloIdentificacion();
    fn_seleccionarTodoCheckBox();
}

function fn_obtenerConfiguracionesSeguimiento() {
    doAjax.call(settings = {
        url: 'Servicios/ServiceNom035.asmx/obtenerConfiguracionesGenerales'
    },
    params = { seccionName: 'SEGUIMIENTO', variable: '' },
    function success(response) {
        var valoresFormatoJson = JSON.parse(response.d);

        if (valoresFormatoJson != "") {
            $.each(valoresFormatoJson, function (llave, valor) {
                if (valor.Variable == "BytesPorArchivo") {
                    globalLimiteBytesPorArchivo = parseInt(valor.Valor);

                } else if (valor.Variable == "ExtensionesValidas") {
                    globalExtensionesValidas = valor.Valor;
                }
            });
        }
    },
    function complete(response) { },
    showLoading = false);
}

function fn_changeLabelSindicato() {
    if (globalEsInstanciaSindicato) {
        globalLblEmpresaFiltro.innerHTML = 'Corporativo:';
        globalLblSubEmpresaFiltro.innerHTML = 'Empresa:';

    } else {
        globalLblEmpresaFiltro.innerHTML = 'Empresa';
        globalLblSubEmpresaFiltro.innerHTML = 'Sub-empresa:';
        
    }
}

function muestraModuloIdentificacion() {
    var ddlEmpresa;
    switch (globalNombreModulo) {
        
        case "Envio":
            fn_borrarSesionBuscarTrabajadores();
            globalTituloIdentificacion.innerHTML = "Envío de cuestionarios";
            document.getElementById("camposObligatoriosIdentificacion").style.display = 'block';
            globalDivTipoEnvio.style.display = 'block';
            fn_obtenerTiposEnvio();
            break;
            
        case "Seguimiento":
            fn_borrarSesionBuscarTrabajadores();
            globalTituloIdentificacion.innerHTML = "Seguimiento de cuestionarios";
            if (globalEsInstanciaSindicato) {
                fn_obtenerGuiasDeReferenciaSindicato();
            } else {
                fn_obtenerGuiasDeReferencia();
            }
            globalDivGuiasNom035.style.display = 'block';
            globalImgExcelSeguimiento.style.display = 'block';
            document.getElementById("camposObligatoriosIdentificacion").style.display = 'none';
            break;
        case "Cuestionario":
            document.getElementById("camposObligatoriosIdentificacion").style.display = 'none';
            globalTituloIdentificacion.innerHTML = "Cuestionario";
            globalPanelFiltros.style.display = 'none';
            globalPnlCuestionario.style.display = 'block';
            fn_ValidarPerfil(globalIdEmpleadoRedireccion.value);
            break;
    }

}

function fn_accionesPorventana(globalNombreModulo) {
    globalTxtCicloEvaluacion.value = '';
    switch (globalNombreModulo) {
        case "Envio":
            clearDataTableCuestionario();
            fn_obtenerTiposEnvio();
            break;
        case "Seguimiento":
            if (globalEsInstanciaSindicato) {
                fn_obtenerGuiasDeReferenciaSindicato();
            } else {
                fn_obtenerGuiasDeReferencia();
            }
            clearDataTableSeguimiento();
            globalDivCuestionariosPendientes.style.display = "none";
            break;
    }
}

function fn_accionesPorventanaCentroTrabajo(globalNombreModulo) {
    globalTxtCicloEvaluacion.value = '';
    switch (globalNombreModulo) {
        case "Envio":
            fn_seleccionarTodoCheckBox();
            fn_obtenerTiposEnvio();
            clearDataTableCuestionario();
            break;

    }
}

/*
** Función que obtine el catálogo de tipos de envio.
*/
function fn_obtenerCicloDeEvaluacion() {
    let idCentroDeTrabajo = fn_obtenerIdCentroDeTrabajo();
    let idEmpresa = doAjax.obtenerIdentificadorEmpresa();

    doAjax.call(settings = {
        url: 'Servicios/ServiceNom035.asmx/obtenerEvaluacionEnCurso'
    },
    params = { idEmpresa: idEmpresa, idCentroDeTrabajo: idCentroDeTrabajo },
    function success(response) {
        if (response.d != null) {
            var date = new Date(parseInt(response.d.fechaInicio.substr(6)));

            Date.prototype.ddmmyy = function () {
                var mm = this.getMonth() + 1; // getMonth() is zero-based
                var dd = this.getDate();

                return [
                     (dd > 9 ? '' : '0') + dd,
                     (mm > 9 ? '' : '0') + mm,
                     this.getFullYear()

                ].join('');
            };

            var cicloEvaluacion = response.d.cicloEvaluacion + "-" + date.ddmmyy();
            globalTxtCicloEvaluacion.value = cicloEvaluacion;

        } else {
            globalTxtCicloEvaluacion.value = '';
        }
    },
    function complete(response) { },
    showLoading = true);
}


/**
** Se encarga de limpiar las opciones del campo ddlTipoEnvio
**/
function fn_LimpiarOpcionesTipoEnvio() {
    $('#ddlTipoEnvio')
        .empty()
        .append(CONSTANTE_DEFAULT_OPTION);
}

function obtenerObjetoFiltros(){

    return {
        idEmpresa: fn_validaValorEntero(doAjax.obtenerIdentificadorEmpresa()),
        idCentroDeTrabajo: fn_validaValorEntero(globalDdlCentroDeTabajo.value),
        tipoEnvio:fn_validaValorEntero(globalDdlTipoEnvio.value)
    }

}

function fn_validaValorEntero(value) {

    return value != undefined && value != NaN && value != null && "" != value ? parseInt(value) : 0;

}

/*
** Función que obtine el catálogo de tipos de envio.
*/
function fn_obtenerTiposEnvio() {
    
    fn_LimpiarOpcionesTipoEnvio();
    let filtros = obtenerObjetoFiltros();
   
    if (globalEsInstanciaSindicato) {
        doAjax.call(settings = {
            url: 'Servicios/ServiceCatNom035.asmx/obtenerTiposEnvioSindicato'
        },
       params = { filtrosBusqueda:filtros},
       function success(response) {
           let countTiposEnvio = 0;
           response.d.forEach(function (element) {
               globalDdlTipoEnvio.options[(countTiposEnvio += 1)] = new Option(element.valor, element.clave);
           });
       },
       function complete(response) { },
       showLoading = true);
    } else {
        let idEmpresa = doAjax.obtenerIdentificadorEmpresa();

        if (idEmpresa > 0 && idCentroDeTrabajo > 0) {
            doAjax.call(settings = {
                url: 'Servicios/ServiceCatNom035.asmx/obtenerTiposEnvio'
            },
            params = { idEmpresa: idEmpresa, idCentroDeTrabajo: filtros.idCentroDeTrabajo },
            function success(response) {
                let countTiposEnvio = 0;
                response.d.forEach(function (element) {
                    globalDdlTipoEnvio.options[(countTiposEnvio += 1)] = new Option(element.valor, element.clave);
                });
            },
            function complete(response) { },
            showLoading = true);
        }
    }

    }


/*
** Función que obtine una lista de trabajadores por empresa y centro de
** trabajo del usuario en sesión.
*/
function fn_obtenerTrabajadoresTipoDeEnvioSindicato() {
    jqueryTablaEnvioCuestionario.DataTable().clear().draw();

    let filtros = obtenerObjetoFiltros();
    doAjax.call(settings = {
        url: 'Servicios/ServiceIdentificacion.asmx/obtenerTrabajadoresPorTipoEnvioSindicato'
    },
    params = { filtrosBusqueda: filtros},
    function success(response) {
        response.d.forEach(function (element) {
            jqueryTablaEnvioCuestionario.dataTable().fnAddData([
            element.noColaborador,
            element.NombreCompleto,
            element.area,
            cargarTablaEnvioCuestionarioPorTipoEnvio(element, filtros.tipoEnvio)
            ]);
        });
        globalBtnEnviarEvaluacion.disabled = response.d.length == 0 ? true : false;
        fn_checkBoxTodosPorTipoEnvio(filtros.tipoEnvio);
        muestraElementosEnvioCuestionario();
        globalDivOcultaTabla.style.display = "block";
        globalDivBtnEnviar.style.display = "block";
    },
    function complete(response) { },
    showLoading = true);
}
   

/*
** Función que obtine una lista de trabajadores por empresa y centro de
** trabajo del usuario en sesión.
*/
function fn_obtenerTrabajadoresPorTipoDeEnvio(idEmpresa, idCentroDeTrabajo, tipoEnvio) {
    jqueryTablaEnvioCuestionario.DataTable().clear().draw();

    doAjax.call(settings = {
        url: 'Servicios/ServiceIdentificacion.asmx/obtenerTrabajadoresPorTipoEnvio'
    },
    params = { idEmpresa: idEmpresa, idCentroDeTrabajo: idCentroDeTrabajo, tipoEnvio: tipoEnvio },
    function success(response) {
        response.d.forEach(function (element) {
            jqueryTablaEnvioCuestionario.dataTable().fnAddData([
            element.noColaborador,
            element.NombreCompleto,
            element.area,
            cargarTablaEnvioCuestionarioPorTipoEnvio(element, tipoEnvio)
            ]);
        });
        globalBtnEnviarEvaluacion.disabled = response.d.length == 0 ? true : false;
        fn_checkBoxTodosPorTipoEnvio(tipoEnvio);
        muestraElementosEnvioCuestionario();
        globalDivOcultaTabla.style.display = "block";
        globalDivBtnEnviar.style.display = "block";
    },
    function complete(response) { },
    showLoading = true);
}

function fn_checkBoxTodosPorTipoEnvio(tipoEnvio) {
    if (tipoEnvio == 1) {
        $('#checkBoxTodos').prop('checked', true);
        $('#checkBoxTodos').prop('disabled', true);
    } else {
        $('#checkBoxTodos').prop('checked', false);
        $('#checkBoxTodos').prop('disabled', false);
    }
}

function cargarTablaEnvioCuestionarioPorTipoEnvio(element, tipoEnvio) {
    if (tipoEnvio == 1) {
        tagCheckBox = '<input type="checkbox" id="' + element.IdEmpleado + '" disabled checked/>'
    } else {
        tagCheckBox = '<input type="checkbox" id="' + element.IdEmpleado + '"/>'
    }
    return tagCheckBox;
}


function funcionGeneralIdentificacion(value) {
    muestraMensajeGeneral("Agrega una funcion " + value,
                                  globalBtnEnviarEvaluacion.disabled = true);
}


/*
** Función que valida el tipo de envio seleccionado, para buscar datos de los trabajadores.
*/
function fn_buscarTrabajadoresPorTipoEnvio() {
    if (globalEsInstanciaSindicato) {

        fn_obtenerTrabajadoresTipoDeEnvioSindicato();

    } else if (fn_validaCamposIdentificacion()) {
        var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
        var idCentroTrabajo = globalDdlCentroDeTabajo.value;
        var tipoEnvio = fn_obtenerTipoEnvio();
        fn_obtenerTrabajadoresPorTipoDeEnvio(idEmpresa, idCentroTrabajo, tipoEnvio);
    }
}

/*
** Función que obtiene el tipo de envio.
*/
function fn_obtenerTipoEnvio() {
    return globalDdlTipoEnvio.value.trim() != "" &&
        globalDdlTipoEnvio.value.trim() != "0" ?
        parseInt(globalDdlTipoEnvio.value.trim())
        : 0;
}

/*
** Función que selecciona todos los checkBox de la tabla
*/
function fn_seleccionarTodoCheckBox() {
    $("#checkBoxTodos").click(function (event) {
        var table = event.target.closest('#tablaEnvioCuestionario');
        $('td input:checkbox', table).prop('checked', this.checked).prop('disabled', $(this).is(':checked'));
    });
}

/*
** Función que extrae los checkbox que hayan sido seleccionados de la tabla.
** el id de cada checkbox es igual al id de empleado.
*/
function fn_obtenerIdCheckBoxSeleccionado() {
    var empleadosIdList = [];
    $("#tablaEnvioCuestionario input:checkbox:checked").map(function () {
        empleadosIdList.push(parseInt($(this).attr("id")));
    });
    return empleadosIdList;
}


/*
** Función que ejecuta la lógica para enviar cuestionarios
** de acuerdo al tipo de enío.
*/
function fn_validaEnviarCuestionario() {

    if (globalEsInstanciaSindicato) {
        fn_validaEnvioCuestionarioSindicato();

    } else {
        fn_validaEnvioCuestionario();
    }
    
}

function fn_validaEnvioCuestionarioSindicato() {
    try {
        
        if (globalDdlEmpresa.value != 0 ) {
            var tipoEnvio = fn_obtenerTipoEnvio();
            
            switch (tipoEnvio) {
                //Primera vez
                case 1:
                    globalBtnAceptarEnvio.disabled = false;
                    fn_obtnerCentrosDeTrabajoAfectados();
                    //todo
                    //globalDivMensajePrimeraVez.style.display = "block";
                    break;
                    //Nuevo ingreso
                case 2:
                    fn_enviarCuestionarioNuevoIngreso(tipoEnvio);
                    break;
                    //Seguimiento
                case 3:
                    break;
                default:
                    muestraMensajeGeneral("Por favor eliga un tipo de envío.",
                                                globalBtnEnviarEvaluacion.disabled = false);
                    break;
            }
        }
    }
    catch (err) {
        muestraMensajeGeneral(globalErrorMessage + " (j)",
                                  globalBtnEnviarEvaluacion.disabled = false);
    }
}

function fn_obtnerCentrosDeTrabajoAfectados() {

    let filtros = obtenerObjetoFiltros();
    doAjax.call(settings = {
        url: 'Servicios/ServiceNom035.asmx/obtenerCentrosDeTrabajoAfectados'
    },
       params = { filtrosBusqueda:filtros},
       function success(response) {
         
           let htmlCentros = '';
           let descEmpresa = '';
           let descSubempresa = '';
           let nombre ='';

           if (response.d.length > 0) {
               response.d.forEach(function (element) {
                   let descEmpresa = element.infoEmpresa.DescEmpresa;
                   let descSubempresa = element.infoEmpresa.DescSubEmpresa == '' ? '' : '/' + element.infoEmpresa.DescSubEmpresa;
                   let nombre = element.nombre;

                   htmlCentros = htmlCentros + '<p><span>' + descEmpresa +
                      descSubempresa + '/' + nombre + '</span></p>'
               });

               $(".scrollCtA").append(htmlCentros);
               globalDivCentrosAfectados.style.display = "block";
               globalDivMensajePrimeraVez.style.display = "block";
           } else {
               globalDivCentrosAfectados.style.display = "none";
               globalDivMensajePrimeraVez.style.display = "block";
           } 
       },
       function complete(response) { },
       showLoading = true);

}


function fn_validaEnvioCuestionario() {

    try {
        if (fn_validaCamposIdentificacion()) {
            var tipoEnvio = fn_obtenerTipoEnvio();
            switch (tipoEnvio) {
                //Primera vez
                case 1:
                    globalBtnAceptarEnvio.disabled = false;
                    globalDivMensajePrimeraVez.style.display = "block";
                    break;
                    //Nuevo ingreso
                case 2:
                    fn_enviarCuestionarioNuevoIngreso(tipoEnvio);
                    break;
                    //Seguimiento
                case 3:
                    break;
                default:
                    muestraMensajeGeneral("Por favor eliga un tipo de envío.",
                                                globalBtnEnviarEvaluacion.disabled = false);
                    break;
            }
        }
    }
    catch (err) {
        muestraMensajeGeneral(globalErrorMessage + " (j)",
                                  globalBtnEnviarEvaluacion.disabled = false);
    }
}

function fn_enviarCuestionarioNuevoIngreso(tipoEnvio) {
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    var idCentroTrabajo = globalDdlCentroDeTabajo.value;
    var empleadosIdList = [];

    if (fn_validaReglasNuevoIngreso()) {
        empleadosIdList = !fn_checkBoxTodosIsChecked() ?
            fn_obtenerIdCheckBoxSeleccionado() : [];

        fn_enviarCuestionario(idEmpresa, idCentroTrabajo, tipoEnvio, empleadosIdList);
    }
}

function cancelarEnvioPrimeraVez() {
    globalDivMensajePrimeraVez.style.display = "none";
}


function fn_enviarCuestionarioPrimeraVez() {
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    var idCentroTrabajo = globalDdlCentroDeTabajo.value;
    var tipoEnvio = fn_obtenerTipoEnvio();
    var empleadosIdList = [];
    fn_enviarCuestionario(idEmpresa, idCentroTrabajo, tipoEnvio, empleadosIdList);
}




/*
** Función que ejecuta la peticiónAjax para enviar in formación al servicio (enviarEvaluacion)
*/
function fn_enviarCuestionario(idEmpresa, idCentroTrabajo, tipoEnvio, empleadosIdList) {
    globalBtnAceptarEnvio.disabled = true;
    globalDivMensajePrimeraVez.style.display = "none";

    doAjax.call(settings = {
        url: 'Servicios/ServiceNom035.asmx/enviarEvaluacion'
    },
    params = {
        idEmpresa: idEmpresa, idCentroDeTrabajo: idCentroTrabajo,
        tipoEnvio: tipoEnvio, empleados: empleadosIdList
    },
    function success(response) {
        if (tipoEnvio == 6) {
            muestraMensajeGeneralSinBoton("Notificaciones pendientes enviadas correctamente.");
        } else if (tipoEnvio == 2) {
            globalBtnAceptarEnvio.disabled = false;
            fn_obtenerCicloDeEvaluacion();
            muestraMensajeGeneral("Trabajador(es) incorporados al ciclo vigente satisfactoriamente.",
                               globalBtnEnviarEvaluacion.disabled = false);
            globalDivOcultaTabla.style.display = "none";
            globalDdlTipoEnvio.selectedIndex = 0;
            globalDivBtnEnviar.style.display = "none";
            globalPanelEnvio.style.display = "none";
        } else {
            globalBtnAceptarEnvio.disabled = false;
            fn_obtenerCicloDeEvaluacion();
            muestraMensajeGeneral("Nuevo ciclo de evaluación creado satisfactoriamente.",
                               globalBtnEnviarEvaluacion.disabled = false);
            globalDivOcultaTabla.style.display = "none";
            globalDdlTipoEnvio.selectedIndex = 0;
            globalDivBtnEnviar.style.display = "none";
            globalPanelEnvio.style.display = "none";
        }
    },
    function complete(response) { },
    showLoading = true);
}


/*
** Función que ejecuta la petición Ajax para enviar in formación al servicio (enviarEvaluacion)
*/
function fn_validaReglasNuevoIngreso() {
    if (fn_obtenerIdCheckBoxSeleccionado().length == 0) {
        muestraMensajeGeneral("Por favor seleccione al menos un trabajador para poder realizar el envío.",
                                 globalBtnEnviarEvaluacion.disabled = false);
    } else {
        return true;
    }
    return false;
}

/*
** Función que valida que haya infromación en los campos.
*/
function fn_validaCamposIdentificacion() {
    if (globalDdlEmpresa.value.trim() == "0") {
        muestraMensajeGeneral("Por favor seleccione una empresa.",
                                 globalBtnEnviarEvaluacion.disabled = false);

    } else if (globalDdlCentroDeTabajo.value.trim() == "0") {
        muestraMensajeGeneral("Por favor seleccione un centro de trabajo.",
                                 globalBtnEnviarEvaluacion.disabled = false);

    } else if (globalDdlTipoEnvio.value.trim() == "0") {
        ocultaElementosEnvioCuestionario();
        muestraMensajeGeneral("Por favor seleccione un tipo de envio.",
                                 globalBtnEnviarEvaluacion.disabled = false);

    } else {
        return true;
    }
    clearDataTableCuestionario();
    return false;
}

/*
** Función que valida que el checkBox (Todos) este seleccionado.
*/
function fn_checkBoxTodosIsChecked() {
    return globalCheckBoxTodos.checked;
}

/*
** Función que limpia la tabla envio de cuestionario.
*/
function clearDataTableCuestionario() {
    globalDdlTipoEnvio.selectedIndex = 0;
    jqueryTablaEnvioCuestionario.DataTable().clear().draw();
}

/*
** Función que limpia la tabla seguimiento.
*/
function clearDataTableSeguimiento() {
    globalDdlGuiasNom035.selectedIndex = 0;
    jqueryTablaSeguimientoCuestionario.DataTable().clear().draw();
}

/*
** Función que limpia la tabla cuestionarios.
*/
function clearDataTableCuestionarios() {
    jqueryTablaSeguimientoGuiasEmpleado.DataTable().clear().draw();
}


function muestraElementosEnvioCuestionario() {
    globalPanelEnvio.style.display = 'block'
}

function ocultaElementosEnvioCuestionario() {
    globalDivOcultaTabla.style.display = "none";
    globalDivBtnEnviar.style.display = "none";
}



/*************************************************************************************/
/*                                 SEGUMIENTO                                        */
/*************************************************************************************/
/*
** Función que obtine el catálogo de tipos de envio.
*/
function fn_obtenerGuiasDeReferencia() {

    jqueryTablaSeguimientoCuestionario.DataTable().clear().draw();

    if (fn_validaCamposSeguimientoPatron()) {
        var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
        var idCentroTrabajo = globalDdlCentroDeTabajo.value;

        doAjax.call(settings = {
            url: 'Servicios/ServiceIdentificacion.asmx/obtenerGuiasDeReferencia'
        },
        params = { idEmpresa: idEmpresa, idCentroDeTrabajo: idCentroTrabajo },
        function success(response) {
            var countGuias = 0;
            response.d.forEach(function (element) {
                globalDdlGuiasNom035.options[(countGuias += 1)] = new Option(element.desc, element.idGuia);
            });
        },
        function complete(response) { },
        showLoading = true);
    } else {
        globalDdlGuiasNom035.options.length = 1;
    }
}

function fn_obtenerGuiasDeReferenciaSindicato() {

    $('#ddlGuiasNom035').empty().append(CONSTANTE_DEFAULT_OPTION); 
    jqueryTablaSeguimientoCuestionario.DataTable().clear().draw();
    let idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    let idCentroTrabajo = globalDdlCentroDeTabajo.value;

    if (idEmpresa > 0) {

        doAjax.call(settings = {
            url: 'Servicios/ServiceIdentificacion.asmx/obtenerGuiasDeReferenciaSindicato'
        },
        params = { idEmpresa: idEmpresa, idCentroDeTrabajo: idCentroTrabajo },
        function success(response) {
            var countGuias = 0;
            response.d.forEach(function (element) {
                globalDdlGuiasNom035.options[(countGuias += 1)] = new Option(element.desc, element.idGuia);
            });
        },
        function complete(response) { },
        showLoading = true);
    } else {
        globalDdlGuiasNom035.options.length = 1;
    }
}


/*
** Función que valida que haya infromación en los campos.
*/
function fn_validaCamposSeguimientoPatron() {
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    var idCentroTrabajo = globalDdlCentroDeTabajo.value;
    return idEmpresa > 0 && idCentroTrabajo > 0;
}


/*
** Función que obtine una lista de trabajadores por empresa y centro de
** trabajo del usuario en sesión.
*/
function fn_obtenerTrabajadoresPorTipoDeSeguimiento() {

    if (globalEsInstanciaSindicato) {
        obtenerTrabajadoresSeguimientoSindicato();

    } else {
        globalDivCuestionariosPendientes.style.display = "none";
        globalIdListaPendientes = [];
        jqueryTablaSeguimientoCuestionario.DataTable().clear().draw();
        var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
        var idCentroTrabajo = globalDdlCentroDeTabajo.value;
        var idGuia = globalDdlGuiasNom035.value;

        doAjax.call(settings = {
            url: 'Servicios/ServiceIdentificacion.asmx/obtenerSeguimientoPorGuia'
        },
        params = { idEmpresa: idEmpresa, idCentroDeTrabajo: idCentroTrabajo, idGuia: idGuia },
        function success(response) {
            response.d.forEach(function (element) {
                jqueryTablaSeguimientoCuestionario.dataTable().fnAddData([
                element.noColaborador,
                element.NombreCompleto,
                element.area,
                fn_obtenerPropiedadesHtmlPorIdGuia(idGuia, element, 3),
                '<span id="estatus_' + idGuia + '_' + element.IdEnvio + '">' + element.EstatusGuia + '</span>',
                fn_obtenerPropiedadesHtmlPorIdGuia(idGuia, element, 4),
                fn_obtenerPropiedadesHtmlPorIdGuia(idGuia, element, 5)
                ]);
            });
            globalLblContadorPendientes.innerHTML = "( " + globalIdListaPendientes.length + " )  cuestionarios pendientes ";
            globalPanelSeguimiento.style.display = 'block';
            globalDivCuestionariosPendientes.style.display = "block";
        },
        function complete(response) { },
        showLoading = true);
    }

    
}

function obtenerTrabajadoresSeguimientoSindicato() {
    globalDivCuestionariosPendientes.style.display = "none";
    globalIdListaPendientes = [];
    jqueryTablaSeguimientoCuestionario.DataTable().clear().draw();
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    var idCentroTrabajo = globalDdlCentroDeTabajo.value;
    var idGuia = globalDdlGuiasNom035.value;

    doAjax.call(settings = {
        url: 'Servicios/ServiceIdentificacion.asmx/obtenerSeguimientoPorGuiaSindicato'
    },
    params = { idEmpresa: idEmpresa, idCentroDeTrabajo: idCentroTrabajo, idGuia: idGuia },
    function success(response) {
        response.d.forEach(function (element) {
            jqueryTablaSeguimientoCuestionario.dataTable().fnAddData([
            element.noColaborador,
            element.NombreCompleto,
            element.area,
            fn_obtenerPropiedadesHtmlPorIdGuia(idGuia, element, 3),
            '<span id="estatus_' + idGuia + '_' + element.IdEnvio + '">' + element.EstatusGuia + '</span>',
            fn_obtenerPropiedadesHtmlPorIdGuia(idGuia, element, 4),
            fn_obtenerPropiedadesHtmlPorIdGuia(idGuia, element, 5)
            ]);
        });
        globalLblContadorPendientes.innerHTML = "( " + globalIdListaPendientes.length + " )  cuestionarios pendientes ";
        globalPanelSeguimiento.style.display = 'block';
        globalDivCuestionariosPendientes.style.display = "block";
    },
    function complete(response) { },
    showLoading = true);
}

/*
fn_obtenerPropiedadesHtmlPorIdGuia

Función que obtiene un texto en html depediendo la guía seleccionada
y la columna de la tabla.
*/
function fn_obtenerPropiedadesHtmlPorIdGuia(idGuia, element, columna) {
    let textoHtml;
    let idEnvio = element.IdEnvio;
    let numeroEmpleado = element.noColaborador;
    let resultado = element.ResultadoGuia;
    let idEmpleado = element.IdEmpleado;

    switch (idGuia) {
        case "1":
            textoHtml = fn_obtenerTextoResultadoHtmlPorPestana(idEnvio, resultado, columna, numeroEmpleado, idEmpleado, idGuia);
            break;
        case "2":
            textoHtml = fn_obtenerTextoRiesgosHtmlPorPestana(idEnvio, resultado, columna, numeroEmpleado, idEmpleado, idGuia);
            break;
        case "3":
            textoHtml = fn_obtenerTextoRiesgosHtmlPorPestana(idEnvio, resultado, columna, numeroEmpleado, idEmpleado, idGuia);
            break;
    }
    return textoHtml;
}


/*
fn_obtenerTextoRiesgosHtmlPorColumna

Función que obtiene el texto en html para insertar en la columna "Resultado" de la tabla seguimiento 
para el caso de eventos psicosociales.
*/
function fn_obtenerTextoRiesgosHtmlPorColumna(idEnvio, resultado, columna, numeroEmpleado, idEmpleado) {
    let texto;
    switch (columna) {
        case 3:
            texto = fn_obtenerHtmlColorNivelRiesgoResultado(resultado);
            break;
        case 4:
            texto = fn_obtenerHtmlRutaIconoNivelRiesgo(idEnvio, resultado, columna, numeroEmpleado, idEmpleado);
            break;
        case 5:
            texto = fn_obtenerHtmlRutaIconoNivelRiesgo(idEnvio, resultado, columna, numeroEmpleado, idEmpleado);
            break;
        default:
            textClass = fn_obtenerHtmlColorTextoResultado(resultado);
            break;
    }
    return texto;
}

/*
fn_obtenerHtmlColorNivelRiesgoResultado

Función que obtine el texto html para insertar un color de texto en la columna "Resultado" dependiendo el caso
NULO,BAJO,MEDIO,ALTO,MUY ALTO. Evento psicosocial.
*/
function fn_obtenerHtmlColorNivelRiesgoResultado(resultado) {
    let textClass;
    switch (resultado) {
        case nuloConst:
            textClass = 'zeroRiskResult';
            break;
        case bajoConst:
            textClass = 'lowRiskResult';
            break;
        case medioConst:
            textClass = 'mediumRiskResult';
            break;
        case altoConst:
            textClass = 'highRiskResult';
            break;
        case muyAltoConst:
            textClass = 'veryHighRiskResult';
            break;
        default:
            textClass = pendienteObject.classColor;
            break;
    }
    return '<div class="' + textClass + '">' + resultado + '</label>';
}


/*
fn_obtenerHtmlRutaIconoNivelRiesgo

Función que obtine el texto en html para insertar un icono en la 
columna 4 y 5 para eventos pisicosociales.
*/
function fn_obtenerHtmlRutaIconoNivelRiesgo(idEnvio, resultado, columna, numeroEmpleado, idEmpleado) {
    let icono;
    let nombreFuncion;
    switch (columna) {
        case 4:
            if (fn_validaTextoPendiente(resultado)) {
                globalIdListaPendientes.push(idEmpleado);
                icono = pendienteObject.iconoColumna4;
                nombreFuncion = obtenerTextoFn_enviarSeguimiento(idEmpleado);
            } else {
                icono = positivoObject.iconoColumna4;
                nombreFuncion = obtenerTextoFn_descargarSeguimiento(idEnvio);
            }
            break;

        case 5:
            if (fn_validaTextoPendiente(resultado)) {
                icono = pendienteObject.iconoColumna5;
                nombreFuncion = obtenerTextoFn_editarSeguimiento(idEmpleado);
            } else {
                icono = positivoObject.iconoColumna5;
                nombreFuncion = obtenerTextoFn_adjuntarSeguimiento(idEnvio, numeroEmpleado);
            }
            break;

        default:
            icono = positivoObject.iconoColumna4;
            nombreFuncion = obtenerTextoFn_descargarSeguimiento(idEnvio);
            break;
    }

    return "<span " + cursorIdentificacion + "><img src='" + icono + "' id='" +
               idEnvio + "' onclick='" + nombreFuncion + "'></span>";
}

function fn_obtenerTextoResultadoHtmlPorPestana(idEnvio, resultado, columna, numeroEmpleado, idEmpleado, idGuia) {
    let texto;
    switch (globalNombreModulo) {
        case "Cuestionario":
            texto = fn_obtenerTextoResultadoHtmlPorColumnaCuestionario(idEnvio, resultado, columna, numeroEmpleado, idEmpleado, idGuia);
            break;
        case "Seguimiento":
            texto = fn_obtenerTextoResultadoHtmlPorColumna(idEnvio, resultado, columna, numeroEmpleado, idEmpleado);
            break;
    }
    return texto;
}

function fn_obtenerTextoRiesgosHtmlPorPestana(idEnvio, resultado, columna, numeroEmpleado, idEmpleado, idGuia) {
    let texto;
    switch (globalNombreModulo) {
        case "Cuestionario":
            texto = fn_obtenerTextoRiesgosHtmlPorColumnaCuestionario(idEnvio, resultado, columna, numeroEmpleado, idEmpleado, idGuia);
            break;
        case "Seguimiento":
            texto = fn_obtenerTextoRiesgosHtmlPorColumna(idEnvio, resultado, columna, numeroEmpleado, idEmpleado);
            break;
    }
    return texto;
}



/*
fn_obtenerTextoResultadoHtmlPorColumna

Función que obtine el texto en html para insertar en la columna "Resultado" de la tabla seguimiento 
para el caso de acontecimientos traumáticos.
*/
function fn_obtenerTextoResultadoHtmlPorColumna(idEnvio, resultado, columna, numeroEmpleado, idEmpleado) {
    let texto;
    switch (columna) {
        case 3:
            texto = fn_obtenerHtmlColorTextoResultado(resultado, idEmpleado);
            break;
        case 4:
            texto = fn_obtenerRutaIconoPorColumna(idEnvio, resultado, columna, numeroEmpleado, idEmpleado);
            break;
        case 5:
            texto = fn_obtenerRutaIconoPorColumna(idEnvio, resultado, columna, numeroEmpleado, idEmpleado);
            break;
        default:
            textClass = fn_obtenerHtmlColorTextoResultado(resultado);
            break;
    }
    return texto;
}



/*
fn_obtenerHtmlColorTextoResultado

Función que obtine el texto html para insertar un color de texto en la columna "Resultado" dependiendo el caso
Positivo, Negativo, Pendiente.
*/
function fn_obtenerHtmlColorTextoResultado(resultado, idEmpleado) {
    var textClass;
    switch (resultado) {
        case positiveConst:
            textClass = positivoObject.classColor;
            break;
        case negativeConst:
            textClass = negativoObject.classColor;
            break;
        case pendientConst:
            globalIdListaPendientes.push(idEmpleado);
            textClass = pendienteObject.classColor;
            break;
        default:
            textClass = pendienteObject.classColor;
            break;
    }
    return '<label class="' + textClass + '">' + resultado + '</label>';
}

/*
fn_obtenerRutaIconoPositivoPorColumna

Función que obtine el texto html para insertar un icono y el evento onclick en las columnas 4 y 5  dependiento del caso
Positivo, Negativo, Pendiente.
*/
function fn_obtenerRutaIconoPorColumna(idEnvio, resultado, columna, numeroEmpleado, idEmpleado) {
    let rutaIcono;
    switch (resultado) {
        case positiveConst:
            rutaIcono = fn_obtenerRutaIconoPositivoPorColumna(idEnvio, columna, numeroEmpleado);
            break;
        case negativeConst:
            rutaIcono = fn_obtenerRutaIconoPositivoPorColumna(idEnvio, columna, numeroEmpleado);
            break;
        case pendientConst:
            rutaIcono = fn_obtenerRutaIconoPendientePorColumna(idEnvio, columna, idEmpleado);
            break;
        default:
            rutaIcono = ''
    }
    return rutaIcono;
}

/*
fn_obtenerRutaIconoPositivoPorColumna

Función que arma el texto en html para insertar un icono y el evento onclick 
en las columnas 4 y 5 para cuando el resultado es "Positivo o Negativo"
*/
function fn_obtenerRutaIconoPositivoPorColumna(idEnvio, columna, numeroEmpleado) {
    let icono;
    let nombreFuncion;
    switch (columna) {
        case 4:
            icono = positivoObject.iconoColumna4;
            nombreFuncion = obtenerTextoFn_descargarSeguimiento(idEnvio);
            break;
        case 5:
            icono = positivoObject.iconoColumna5;
            nombreFuncion = obtenerTextoFn_adjuntarSeguimiento(idEnvio, numeroEmpleado);
            break;
        default:
            icono = positivoObject.iconoColumna4;
            nombreFuncion = obtenerTextoFn_adjuntarSeguimiento(idEnvio, numeroEmpleado);
            break;
    }
    return "<span " + cursorIdentificacion + "><img src='" + icono + "' id='" +
               idEnvio + "' onclick='" + nombreFuncion + "'></span>";
}

/*
fn_obtenerRutaIconoPendientePorColumna

Función que arma el texto en html para insertar un icono y el evento onclick 
en las columnas 4 y 5 para cuando el resultado es "Pendiente"
*/
function fn_obtenerRutaIconoPendientePorColumna(idEnvio, columna, idEmpleado) {
    let icono;
    let nombreFuncion;
    switch (columna) {
        case 4:
            icono = pendienteObject.iconoColumna4;
            nombreFuncion = obtenerTextoFn_enviarSeguimiento(idEmpleado);
            break;
        case 5:
            icono = pendienteObject.iconoColumna5;
            nombreFuncion = obtenerTextoFn_editarSeguimiento(idEmpleado);
            break;
        default:
            icono = positivoObject.iconoColumna4;
            nombreFuncion = obtenerTextoFn_editarSeguimiento(idEmpleado);
            break;
    }
    return "<span " + cursorIdentificacion + "><img src='" + icono + "' id='" +
               idEnvio + "' onclick='" + nombreFuncion + "'></span>";
}

/*
fn_validaTextoPendiente

Función que valida que un texto sea igual a la palabra "PENDIENTE".
*/
function fn_validaTextoPendiente(resultado) {
    return pendientConst.trim().localeCompare(resultado) == 0;
}
/*
obtenerTextoFn_enviarSeguimiento

Función que genera un texto para llamar a la función   fn_enviarSeguimiento
y mandar un id de empleado.
*/
function obtenerTextoFn_enviarSeguimiento(idEmpleado) {
    return 'fn_enviarSeguimiento(' + idEmpleado + ');';
}
/*
obtenerTextoFn_descargarSeguimiento

Función que genera un texto para llamar a la función   fn_descargarSeguimiento
y mandar un id de empleado.
*/
function obtenerTextoFn_descargarSeguimiento(idEnvio) {
    return 'fn_descargarSeguimiento(' + idEnvio + ',"descargarRespuestasGuia");';
}

/*
obtenerTextoFn_ObtenerInformacionCuestionarios
Función que genera un texto para llamar a la función
y mandar un id de empleado.
*/
function obtenerTextoFn_ObtenerInformacionCuestionarios(idEmpleado, idGuia, mostrarBorraroCerrar) {
    return 'fn_ObtenerInformacionCuestionarios(' + idEmpleado + ', ' + idGuia + ',' + mostrarBorraroCerrar + ');';
}

/*
obtenerTextoFn_descargarPlantillaCuestionarioVacia

Función que genera un texto para llamar a la función   fn_descargarPlantillaCuestionarioVacia
y mandar un id de empleado.
*/
function obtenerTextoFn_descargarPlantillaCuestionarioVacia(idEnvio, accion, idGuia, idCentroDeTrabajo, idEmpresa) {
    return 'fn_descargarPlantillaCuestionarioVacia(' + idEnvio + ',"' + accion + '",' + idGuia + ',' + idCentroDeTrabajo + ',' + idEmpresa + ');';
}
/*
obtenerTextoFn_adjuntarSeguimiento

Función que genera un texto para llamar a la función   fn_adjuntarSeguimiento
y mandar un id de empleado.
*/
function obtenerTextoFn_adjuntarSeguimiento(idEnvio, numeroEmpleado) {
    return 'fn_adjuntarSeguimiento(' + idEnvio + ',\"' + numeroEmpleado + '\");';
}

/*
obtenerTextoFn_adjuntarArchivoGuiasCuestionarios

Función que genera un texto para llamar a la función   fn_adjuntarArchivoGuiasCuestionarios
y mandar un id de envio,numero de empleado, id empresa,id de guia y id de centro de trabajo.
*/
function obtenerTextoFn_adjuntarArchivoGuiasCuestionarios(idEnvio, numeroEmpleado, idGuia, idCentroDeTrabajo, idEmpresa, redirigir) {
    return 'fn_adjuntarArchivoGuiasCuestionarios(' + idEnvio + ',\"' + numeroEmpleado + '\",' + idGuia + ',' + idCentroDeTrabajo + ',' + idEmpresa + ',' + redirigir + ');';
}


/*
obtenerTextoFn_editarSeguimiento

Función que genera un texto para llamar a la función   fn_editarSeguimiento
y mandar un id de empleado.
*/
function obtenerTextoFn_editarSeguimiento(idEnvio) {
    return 'fn_editarSeguimiento(' + idEnvio + ');';
}

/*
fn_editarSeguimiento

Función que genera un texto para llamar a la función   fn_editarSeguimiento
y mandar un id de empleado.
*/
function fn_editarSeguimiento(idEmpleado) {
    var form = document.createElement("form");
    form.setAttribute("method", "post");
    form.setAttribute("action", "WfIdentificacion.aspx?accion=8");
    form.setAttribute("target", "_self");
    var input = document.createElement('input');
    input.type = 'hidden';
    input.name = "idEmpleadoValue";
    input.value = idEmpleado;
    form.appendChild(input);
    document.body.appendChild(form);
    form.submit();
    document.body.removeChild(form);
}



/*
fn_adjuntarSeguimiento
    
Función que muestra el panel para la carga de archivos pdf.
*/
function fn_adjuntarSeguimiento(idEnvio, numeroEmpleado) {
    globalBtnCancelarArchivosSeguimiento.onclick = function () {
        fn_ocultarPanelSeleccionarArchivos();
        fn_validarEstatusEvidencia(idEnvio);
    }
    globalBtnGuardarArchivosSeguimiento.value = idEnvio;
    globalBtnGuardarArchivosSeguimiento.onclick = function () {
        fn_enviarArchivosSeguimiento(idEnvio, numeroEmpleado)
    };
    fn_validarArchivosAdjuntos(idEnvio);
}


/*
fn_validarArchivosAdjuntos

Función que valida  si ya existe en base de datos un archivo y lo carga en la vista.
*/
function fn_validarArchivosAdjuntos(idEnvio) {

    var idGuia = fn_obtenerIdGuiaSeleccionada() > 0 ? fn_obtenerIdGuiaSeleccionada() : globalIdGuia;
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    var idCentroDeTrabajo = fn_obtenerIdCentroDeTrabajo();

    doAjax.call(settings = {
        url: 'Servicios/ServiceIdentificacion.asmx/obtenerArchivosPorSeguimiento'
    },
    params = { idEmpresa: idEmpresa, idCentroDeTrabajo: idCentroDeTrabajo, idGuia: idGuia, idEnvio: idEnvio },
    function success(response) {
        let existeArchivo = false;
        let nombre = '';
        var idArchivo = null;
        if (response != null && response.d != null) {
            existeArchivo = true;
            nombre = response.d.NombreArchivo;
            idArchivo = response.d.IdArchivoIdentificacion;
        }

        fn_mostrarPanelSeleccionarArchivos(existeArchivo, nombre, idArchivo);
    },
    function complete(response) { },
    showLoading = true);
}


/*
fn_mostrarPanelSeleccionarArchivos

Función que abre el panel de archivos y carga los elementos.
*/
function fn_mostrarPanelSeleccionarArchivos(existeArchivo, nombreArchivo, idArchivo) {
    if (existeArchivo) {
        let table = document.getElementById("tableArchivosSeleccionados");
        let row = table.insertRow(0);
        row.id = 'row_1_archivo';
        let celda1 = row.insertCell(0);
        let celda2 = row.insertCell(1);
        let celda3 = row.insertCell(2);
        celda1.innerHTML = nombreArchivo;

        celda2.innerHTML = "<span " + cursorIdentificacion + "><img src='" + rutaIconoVisualizar +
            "' onclick='fn_mostrarArchivoPdf(" + idArchivo + ",\"" + nombreArchivo + "\");'></span>";

        celda3.innerHTML = "<span " + cursorIdentificacion + "><img src='" + rutaIconoBorrar +
            "' onclick='fn_muestraMensajesIndentificacion(" + row.id + "," + idArchivo + ");'></span>";

        fn_disabledBtnSeleccionaArchivoSeguimiento(true);
        fn_disabledBtnGuardarArchivosSeguimiento(true);
    } else {
        fn_disabledBtnSeleccionaArchivoSeguimiento(false);
        fn_disabledBtnGuardarArchivosSeguimiento(false);
    }
    globalPanelSeleccionarArchivos.style.display = 'block';
}

/*
fn_obtenerIdGuiaSeleccionada

Función que obtiene el id de la guia seleccionada.
*/
function fn_obtenerIdGuiaSeleccionada() {
    return globalDdlGuiasNom035.value;
}

/*
fn_obtenerIdCentroDeTrabajo

Función que obtiene el id del centro de trabajo seleccionado.
*/
function fn_obtenerIdCentroDeTrabajo() {
    return globalDdlCentroDeTabajo.value;
}


/*
fn_ocultarPanelSeleccionarArchivos

Función que oculta la ventana para seleccionar archivos .
*/
function fn_ocultarPanelSeleccionarArchivos() {
    globalArchivosSeleccionados = [];
    rowIdCounter = 0;
    $("#tableArchivosSeleccionados").empty();
    fn_disabledBtnGuardarArchivosSeguimiento(false);
    fn_disabledBtnSeleccionaArchivoSeguimiento(false);
    globlaljQueryLblmensaje.html('');
    clearInputFileCargarArchivos();
    globalPanelSeleccionarArchivos.style.display = 'none';
}

/*
clearInputFileCargarArchivos

Función que limpia el input type file del panel de archivos.
*/
function clearInputFileCargarArchivos() {
    globalBtnSeleccionaArchivoSeguimiento.value = "";
    globalBtnSeleccionaArchivoSeguimiento.src = "";
}




/*
fn_SeleccionarArchivosIdentificacion

Función que valida  el archivo seleccionado.
*/
function fn_SeleccionarArchivosIdentificacion(inputFileCargaArchivos) {

    fn_limpiarLblMensaje();
    var file = inputFileCargaArchivos.files[0];

    if (!(new RegExp("(" + globalExtensionesValidas + ")$", "i").test(inputFileCargaArchivos.value))) {
        clearInputFileCargarArchivos();
        globlaljQueryLblmensaje.html('El archivo debe ser de tipo:'
            + globalExtensionesValidas.replace(/\|/g, ', ').replace(/\./g, '') + '.').css({ "color": "#CD5C5C" });

    } else if (file.size > globalLimiteBytesPorArchivo) {
        globlaljQueryLblmensaje.html('El archivo supera el tamaño permitido: ' + formatFileSize(globalLimiteBytesPorArchivo)).css({ "color": "#CD5C5C" });
        clearInputFileCargarArchivos();

    } else {
        fn_archivosSeleccionados(file);
    }


    /*
    fn_archivosSeleccionados 

    Función interna que agrega el nombre y el icono para el archivo seleccionado.
    */
    function fn_archivosSeleccionados(file) {
        if (fn_validaReglasCargaArchivos(file)) {

            let table = document.getElementById("tableArchivosSeleccionados");
            let valoresFila = fn_validarArchivoIngresados(file);

            let row = table.insertRow(0);
            row.id = valoresFila[0].idFila;
            row.name = valoresFila[0].nombreElemento;
            var cell1 = row.insertCell(0);
            var cell2 = row.insertCell(1);
            cell1.innerHTML = valoresFila[0].valorCelda;
            cell2.innerHTML = "<span " + cursorIdentificacion + "><img src='" + rutaIconoBorrar +
                "' onclick='fn_deleteRowArchivoSeleccionado(" + row.id + ");'></span>";

        }
    }

    /*
    fn_validaReglasCargaArchivos 

    Función interna que valida las  reglas  para cargar un archivo.
    */
    function fn_validaReglasCargaArchivos(file) {
        let result = true;
        let table = document.getElementById("tableArchivosSeleccionados");
        var rows = table.getElementsByTagName("tr");

        if ("application/pdf".localeCompare(file.type) == 0 && rows.length == 0) {
            fn_disabledBtnSeleccionaArchivoSeguimiento(true);
        } else if ("application/pdf".localeCompare(file.type) == 0 && rows.length > 0) {
            fn_disabledBtnSeleccionaArchivoSeguimiento(false);
            globlaljQueryLblmensaje.html('No se puede combinar imagenes con documento pdf.').css({ "color": "#CD5C5C" });
            result = false;
        } else if (rows.length == 4) {
            fn_disabledBtnSeleccionaArchivoSeguimiento(false);
        } else {
            fn_disabledBtnSeleccionaArchivoSeguimiento(false);
        }
        return result;
    }

    /*
    fn_validaReglasCargaArchivos 

    Función que evita que se repitan los nombres de los archivos.
    */
    function fn_validarArchivoIngresados(file) {
        var valoresFila = [];
        let fileName = file.name;
        var extension = fileName.substring(fileName.lastIndexOf('.') + 1, fileName.length) || fileName;
        let nombreArchivo = fileName.replace(/\.[^/.]+$/, "");

        let countRow = 0;
        for (var x = 0; x < globalArchivosSeleccionados.length; x++) {
            if (globalArchivosSeleccionados[x].nombreArchivo.localeCompare(nombreArchivo) == 0) {
                countRow++;
            } else if (globalArchivosSeleccionados[x].nombreArchivo.localeCompare(nombreArchivo.concat("_" + countRow)) == 0) {
                countRow++;
            }
        }
        if (countRow > 0) {
            nombreArchivo = nombreArchivo + '_' + countRow
        }

        rowIdCounter++;
        globalArchivosSeleccionados.push({ nombreArchivo: nombreArchivo, file: file });
        valoresFila.push({ nombreElemento: nombreArchivo, valorCelda: nombreArchivo.concat("." + extension), idFila: "row_".concat(rowIdCounter) });

        return valoresFila;
    }
}

/*
fn_deleteRowArchivoSeleccionado 

Función que elimina la fila de el archivo seleccionado.
*/
function fn_deleteRowArchivoSeleccionado(row) {
    var filaEliminar = document.getElementById(row.id);
    var nombreFila = filaEliminar.name;


    for (var i = 0; i < globalArchivosSeleccionados.length; i++) {
        if (globalArchivosSeleccionados[i].nombreArchivo.localeCompare(nombreFila) == 0) {
            globalArchivosSeleccionados.splice(i, 1);
            break;
        }
    }
    filaEliminar.remove();
    let table = document.getElementById("tableArchivosSeleccionados");
    var rows = table.getElementsByTagName("tr");

    if (rows.length == 0) {
        clearInputFileCargarArchivos();
        rowIdCounter = 0;
        fn_disabledBtnSeleccionaArchivoSeguimiento(false);
    } else if (rows.length > 1) {
        fn_disabledBtnSeleccionaArchivoSeguimiento(false);
    }
}




/*
fn_enviarArchivosSeguimiento 

Función envia los archivos seleccionados al servicio.
*/
function fn_enviarArchivosSeguimiento(idEnvio, numeroEmpleado) {
    var idGuia = globalDdlGuiasNom035.value;
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    var idCentroDeTrabajo = globalDdlCentroDeTabajo.value;
    var Data = new FormData();

    if (fn_validaReglasGuardarArchivo()) {
        fn_disabledBtnGuardarArchivosSeguimiento(true);
        $.each(globalArchivosSeleccionados, function (indice, valor) {
            Data.append(indice, valor.file);
        });
        Data.append('idEnvio', idEnvio);
        Data.append('idGuia', idGuia);
        Data.append('idEmpresa', idEmpresa);
        Data.append('idCentroDeTrabajo', idCentroDeTrabajo);
        Data.append('numeroTrabajador', numeroEmpleado);
        fn_ocultarPanelSeleccionarArchivos();

        doAjax.call(settings = {
            url: 'Servicios/ServiceIdentificacion.asmx/guardarArchivosSeguimiento',
            dataType: 'xml'
        },
        params = Data,
        function success(response) {
            fn_disabledBtnGuardarArchivosSeguimiento(false);
            muestraMensajeGeneral("El archivo se guardo correctamente");

            fn_validarEstatusEvidencia(idEnvio);
        },
        function complete(response) { },
        showLoading = true);
    }
}

/*
fn_disabledBtnSeleccionaArchivoSeguimiento 
        
Función que agrega la propiedad disabled al elemento BtnSeleccionaArchivoSeguimiento.
*/
function fn_disabledBtnSeleccionaArchivoSeguimiento(valor) {
    globalBtnSeleccionaArchivoSeguimiento.disabled = valor;
}
/*
fn_disabledBtnGuardarArchivosSeguimiento 

Función que agrega la propiedad disabled al elemento BtnGuardarArchivosSeguimiento.
*/
function fn_disabledBtnGuardarArchivosSeguimiento(valor) {
    globalBtnGuardarArchivosSeguimiento.disabled = valor;
}

/*
fn_limpiarLblMensaje 

Función que limpia un lbl.
*/
function fn_limpiarLblMensaje() {
    globlaljQueryLblmensaje.html('');
}

/*
fn_validaReglasGuardarArchivo 

Función que limpia un lbl.
*/
function fn_validaReglasGuardarArchivo() {
    if (globalArchivosSeleccionados.length == 0) {
        globlaljQueryLblmensaje.html('Por favor seleccione un archivo.').css({ "color": "#CD5C5C" });
    } else {
        return true;
    }
    return false;
}

/*
fn_ocultaPanelMensajesIndentificacion 

Función que oculta el Panel Mensajes Indentificacion.
*/
function fn_ocultaPanelMensajesIndentificacion() {
    globalPanelMensajesIndentificacion.style.display = "none";
}

/*
fn_muestraMensajesIndentificacion 

Función que muestra el panel mensajes identificacion.
*/
function fn_muestraMensajesIndentificacion(row, idArchivo) {
    globlaljQueryLblmensajeIdentificacion.html = ('¿Estas seguro de eliminar este archivo?');
    globalPanelMensajesIndentificacion.style.display = "block";
    globalBtnEliminarArchivoGuardado.onclick = function () {
        fn_eliminarArchivoCargado(row, idArchivo)
    };
}

/*
fn_eliminarArchivoCargado 

Función que elimina un archivo de la base de datos.
*/
function fn_eliminarArchivoCargado(row, idArchivo) {
    doAjax.call(settings = {
        url: 'Servicios/ServiceIdentificacion.asmx/eliminarArchivosSeguimiento'
    },
    params = { idArchivo: idArchivo },
    function success(response) {
        if (response.d = 1) {
            document.getElementById(row.id).remove();
            fn_disabledBtnSeleccionaArchivoSeguimiento(false);
            fn_ocultaPanelMensajesIndentificacion();
            globalBtnGuardarArchivosSeguimiento.disabled = false;
        }
    },
    function complete(response) { },
    showLoading = true);
}

/*
fn_enviarSeguimiento 

Función que envia una notificacion al colaborador.
*/
function fn_enviarSeguimiento(idEmpleado) {
    doAjax.call(settings = {
        url: 'Servicios/ServiceNom035.asmx/enviarNotificacion'
    },
    params = { idEmpleado: idEmpleado, tipoNotificacion: 1 },
    function success(response) {
        let mensaje = '';
        if (response.d) {
            mensaje = 'La notificación por correo se envió satisfactoriamente.';
        } else {
            mensaje = 'No se puedo enviar la notificación por correo al usuario';
        }
        muestraMensajeGeneral(mensaje, globalBtnEnviarEvaluacion.disabled = true);
    },
    function complete(response) { },
    showLoading = true);
}


/*
fn_mostrarArchivoPdf 

Función que muestra el nombre del archivo guardado y las opciones de ver y eliminar.
*/
function fn_mostrarArchivoPdf(idArchivo, nombreArchivo) {
    let form = document.createElement("form");
    form.setAttribute("method", "post");
    form.setAttribute("action", rutaWFPdfSeguimiento);
    form.setAttribute("target", "_blank");


    let inputId = document.createElement('input');
    inputId.type = 'hidden';
    inputId.name = "idArchivo";
    inputId.value = idArchivo;


    let inputName = document.createElement('input');
    inputName.type = 'hidden';
    inputName.name = "nombreArchivo";
    inputName.value = nombreArchivo;

    let inputAccion = document.createElement('input');
    inputAccion.type = 'hidden';
    inputAccion.name = "accion";
    inputAccion.value = "ver";

    form.appendChild(inputName);
    form.appendChild(inputId);
    form.appendChild(inputAccion);
    document.body.appendChild(form);
    form.submit();
    document.body.removeChild(form);
}

/*
 fn_descargarSeguimiento
 Decarga el pdf de la guia seleccionada.
*/
function fn_descargarSeguimiento(idEnvio, accion) {
    let form = document.createElement("form");
    let idCentroDeTrabajo = fn_obtenerIdCentroDeTrabajo();
    let idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    let idGuia = fn_obtenerIdGuiaSeleccionada();

    form.setAttribute("method", "post");
    form.setAttribute("action", rutaWFPdfSeguimiento);
    form.setAttribute("target", "_blank");


    let inputIdEnvio = document.createElement('input');
    inputIdEnvio.type = 'hidden';
    inputIdEnvio.name = "idEnvio";
    inputIdEnvio.value = idEnvio;

    let inputIdEmpresa = document.createElement('input');
    inputIdEmpresa.type = 'hidden';
    inputIdEmpresa.name = "idEmpresa";
    inputIdEmpresa.value = idEmpresa;

    let inpuntCentroTrabajo = document.createElement('input');
    inpuntCentroTrabajo.type = 'hidden';
    inpuntCentroTrabajo.name = "idCentroDeTrabajo";
    inpuntCentroTrabajo.value = idCentroDeTrabajo;

    let inputAccion = document.createElement('input');
    inputAccion.type = 'hidden';
    inputAccion.name = "accion";
    inputAccion.value = accion;

    let inputIdGuia = document.createElement('input');
    inputIdGuia.type = 'hidden';
    inputIdGuia.name = "idGuia";
    inputIdGuia.value = idGuia;



    form.appendChild(inputIdEnvio);
    form.appendChild(inputIdEmpresa);
    form.appendChild(inpuntCentroTrabajo);
    form.appendChild(inputAccion);
    form.appendChild(inputIdGuia);
    document.body.appendChild(form);
    form.submit();
    document.body.removeChild(form);

}

function fn_enviarNotificacionesPendientes() {
    let idCentroDeTrabajo = fn_obtenerIdCentroDeTrabajo();
    let idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    if (globalEsInstanciaSindicato) {
        fn_enviarRecordatoriosPendientes();

    } else {
        if (globalIdListaPendientes.length > 0) {
            fn_enviarCuestionario(idEmpresa, idCentroDeTrabajo, 6, globalIdListaPendientes);
        }
    }
}

function fn_enviarRecordatoriosPendientes() {
    if (globalIdListaPendientes.length > 0) {
         doAjax.call(settings = {
        url: 'Servicios/ServiceNom035.asmx/enviarNotificacionesPedientes'
    },
    params = { listaEmpleados: globalIdListaPendientes, tipoNotificacion:1 },
    function success(response) {
        let correosEnviados = response.d.correosEnviados != null ? response.d.correosEnviados : 0;
        let notificacionesEnviadas = response.d.notificacionesEnviadas != null ? response.d.notificacionesEnviadas : 0;
        muestraMensajeGeneralSinBoton('Se enviaron un total de Notificaciones por: ' + notificacionesEnviadas
                                        + ', y un total de correos de recordatorio por :' + correosEnviados);
    },
    function complete(response) { },
    showLoading = true);
}
    }
   

function fn_DescargarPlantillasVacias() {
    $('#nav-tab a').each(function () {
        var idGuia = $(this).attr('id').split("-")[1];
        fn_descargarPlantillaCuestionarioVacia(globalIdEnvio.value, "descargaPlantilla", idGuia, globalIdCentroDeTrabajoCuestionarios, globalIdEmpresaCuestionarios);
    });
}

function fn_descargarPlantillaCuestionarioVacia(idEnvio, accion, idGuia, idCentroDeTrabajo, idEmpresa) {
    let form = document.createElement("form");

    form.setAttribute("method", "post");
    form.setAttribute("action", rutaWFPdfSeguimiento);
    form.setAttribute("target", "_blank");


    let inputIdEnvio = document.createElement('input');
    inputIdEnvio.type = 'hidden';
    inputIdEnvio.name = "idEnvio";
    inputIdEnvio.value = idEnvio;

    let inputIdEmpresa = document.createElement('input');
    inputIdEmpresa.type = 'hidden';
    inputIdEmpresa.name = "idEmpresa";
    inputIdEmpresa.value = idEmpresa;

    let inputAccion = document.createElement('input');
    inputAccion.type = 'hidden';
    inputAccion.name = "accion";
    inputAccion.value = accion;

    let inputIdGuia = document.createElement('input');
    inputIdGuia.type = 'hidden';
    inputIdGuia.name = "idGuia";
    inputIdGuia.value = idGuia;

    let inpuntCentroTrabajo = document.createElement('input');
    inpuntCentroTrabajo.type = 'hidden';
    inpuntCentroTrabajo.name = "idCentroDeTrabajo";
    inpuntCentroTrabajo.value = idCentroDeTrabajo;

    form.appendChild(inputIdEnvio);
    form.appendChild(inputIdEmpresa);
    form.appendChild(inpuntCentroTrabajo);
    form.appendChild(inputAccion);
    form.appendChild(inputIdGuia);
    document.body.appendChild(form);
    form.submit();
    document.body.removeChild(form);
}


/****************** REPORTES ********************/
/**
* Permite generar y desgargar el reporte de seguimiento
* con base a los filtros seleccionados.
*/
function exportarReporteSeguimiento(formatoReporte) {
    var tipoReporte = 1;
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    var idCentroDeTrabajo = globalDdlCentroDeTabajo.value;

    if (idEmpresa <= 0) {
        muestraMensajeGeneralSinBoton('Por favor seleccione una empresa. ');
    } else if (idCentroDeTrabajo <= 0) {
        muestraMensajeGeneralSinBoton('Por favor seleccione un centro de trabajo. ');
    } else {
        window.open('WfReportesIdentificacion.aspx?tipoReporte=' + tipoReporte
            + '&formatoReporte=' + formatoReporte + '&idEmpresa=' + idEmpresa
            + '&idCentroDeTrabajo=' + idCentroDeTrabajo
               + '&modulo=seguimiento');
    }
}














































































/*************************************************************************************/
/*                                 CUESTIONARIO                                      */
/*************************************************************************************/

function fn_OcultarMostrarContenidoTabs() {
    $('a[data-toggle="tab"]').on('show.bs.tab', function (e) {
        var href = e.relatedTarget.getAttribute("href");
        if ($(href).hasClass('active')) {
            $(href).removeClass('active');
        }
    });

    $('a[data-toggle="tab"]').click(function (e) {

        if ($(this).hasClass('disabled')) {

            e.preventDefault();

            e.stopPropagation();

            e.stopImmediatePropagation();

            return false;

        }
    });

    $('.btnSiguiente').click(function (event) {
        var idCompuestoSeccion = $(this).parent().parent().attr('id').split('-');
        var idGuia = idCompuestoSeccion[1];
        var idSeccion = idCompuestoSeccion[2];
        var seccionDeterminante = $(this).parent().parent().find('input[name="determinaSeccion"]');
        var longitudPreguntas = $(this).parent().parent().find('[id^=preguntaXseccion' + idSeccion + ']').length;
        var longitudRespuestas = $(this).parent().parent().find('input[name^="pregunta"]:checked').length;
        if (idGuia == 1 && idSeccion == 1) {
            longitudPreguntas -= 1;
        }
        //var idChecked = $(this).attr('id')
        //var elementLabel = document.querySelector("label[for=" + idChecked + "]");
        if (idGuia == 2 && (idSeccion == 7)) {
            var idChecked = $(this).parent().parent().find('input[name^="pregunta"]:checked').attr('id')
            var elementLabel = document.querySelector("label[for=" + idChecked + "]");
            if ("NO" === elementLabel.innerHTML) {
                longitudPreguntas = 1;
                longitudRespuestas = 1;
            }
        }
        else if (idGuia == 3 && (idSeccion == 13)) {
            var idChecked = $(this).parent().parent().find('input[name^="pregunta"]:checked').attr('id')
            var elementLabel = document.querySelector("label[for=" + idChecked + "]");
            if ("NO" === elementLabel.innerHTML) {
                longitudPreguntas = 1;
                longitudRespuestas = 1;
            }
        }

        if (longitudRespuestas === longitudPreguntas) {

            fn_FuncionalidadSeccionDeterminante(seccionDeterminante, idGuia, idSeccion);
        } else {
            muestraMensajeGeneral("Favor de responder todas las preguntas anteriores para poder continuar.", true);
        }
    });

    $('.btnAnterior').click(function () {
        $('#nav-sub-tab > .active').prev('a[data-toggle="tab"]').tab('show');;
    });

    $('.btnGuardar').click(function () {
        var idCompuestoSeccion = $(this).parent().parent().attr('id').split('-');
        var idGuia = idCompuestoSeccion[1];
        var idSeccion = idCompuestoSeccion[2];
        var seccionDeterminante = $(this).parent().parent().find('input[name="determinaSeccion"]');
        var longitudPreguntas = $(this).parent().parent().find('[id^=preguntaXseccion' + idSeccion + ']').length;
        var longitudRespuestas = $(this).parent().parent().find('input[name^="pregunta"]:checked').length;

        if (idGuia == 2 && (idSeccion == 8)) {
            var idChecked = $(this).parent().parent().find('input[name^="pregunta"]:checked').attr('id')
            var elementLabel = document.querySelector("label[for=" + idChecked + "]");
            if ("NO" === elementLabel.innerHTML) {
                longitudPreguntas = 1;
                longitudRespuestas = 1;
            }
        }

        else if (idGuia == 3 && (idSeccion == 14)) {
            var idChecked = $(this).parent().parent().find('input[name^="pregunta"]:checked').attr('id')
            var elementLabel = document.querySelector("label[for=" + idChecked + "]");
            if ("NO" === elementLabel.innerHTML) {
                longitudPreguntas = 1;
                longitudRespuestas = 1;
            }
        }

        if (longitudRespuestas === longitudPreguntas) {
            fn_FuncionalidadSeccionDeterminante(seccionDeterminante, idGuia, idSeccion);
            fn_FuncionalidadUltimaSeccion(idGuia);
        } else {
            muestraMensajeGeneral("Favor de responder todas las preguntas anteriores para poder continuar.", true);
        }

    });

    $('input[name^="pregunta"]').click(function () {
        var idCompuestoSeccion = $(this).parent().parent().parent().attr('id').split('-');
        var idGuia = idCompuestoSeccion[1];
        var idSeccion = idCompuestoSeccion[2];
        var idChecked = $(this).attr('id')
        var elementLabel = document.querySelector("label[for=" + idChecked + "]");
        fn_PreguntaDeterminante(idGuia, idSeccion, elementLabel)
    });
}

function fn_PreguntaDeterminante(idGuia, idSeccion, elementLabel) {
    switch (parseInt(idGuia)) {
        case 2:
            fn_ValidacionesPreguntasGuia2(idSeccion, elementLabel, idGuia);
            break;
        case 3:
            fn_ValidacionesPreguntasGuia3(idSeccion, elementLabel, idGuia);
            break;
    }
}

function fn_ValidacionesPreguntasGuia2(idSeccion, elementLabel, idGuia) {
    switch (parseInt(idSeccion)) {
        case 7:
            fn_ValidacionServicioAClientes(idSeccion, elementLabel);
            break;
        case 8:
            fn_ValidacionJefeTrabajadores(idSeccion, elementLabel, idGuia);
            break;
    }
}

function fn_ValidacionesPreguntasGuia3(idSeccion, elementLabel, idGuia) {
    switch (parseInt(idSeccion)) {
        case 13:
            fn_ValidacionServicioAClientes(idSeccion, elementLabel);
            break;
        case 14:
            fn_ValidacionJefeTrabajadores(idSeccion, elementLabel, idGuia);
            break;
    }
}

function fn_ValidacionServicioAClientes(idSeccion, elementLabel) {
    if ("Sí" === elementLabel.innerHTML) {
        mostrarOcultarPreguntasYrespuestas(idSeccion, 'block');
    } else if ("NO" === elementLabel.innerHTML) {
        mostrarOcultarPreguntasYrespuestas(idSeccion, 'none');
        $('#nav-sub-tab > .active').next('a[data-toggle="tab"]').tab('show');
    }

}

function fn_ValidacionJefeTrabajadores(idSeccion, elementLabel, idGuia) {
    if ("Sí" === elementLabel.innerHTML) {
        mostrarOcultarPreguntasYrespuestas(idSeccion, 'block');
    } else if ("NO" === elementLabel.innerHTML) {
        mostrarOcultarPreguntasYrespuestas(idSeccion, 'none');
        //Se comenta debido a que no debe redireccionar, hasta que se de click en el boton de guardar/cerrar.
        //fn_FuncionalidadUltimaSeccion(idGuia);
    }
}

function mostrarOcultarPreguntasYrespuestas(idSeccion, mostrarOcultar) {
    var divPreguntas = document.querySelectorAll("[id^=preguntaXseccion" + idSeccion + "]");
    var divRespuestas = document.querySelectorAll("[id^=opcionesXpreguntas" + idSeccion + "]");
    fn_MostrarOcultar(divPreguntas, mostrarOcultar,idSeccion);
    fn_MostrarOcultar(divRespuestas, mostrarOcultar, idSeccion);
}

function fn_MostrarOcultar(elementos, mostrarOcultar, idSeccion) {
    for (i = 0; i < elementos.length; i++) {
        if (i > 0) {
            elementos[i].style.display = mostrarOcultar;
            if (mostrarOcultar == 'none') {
                fn_BorraPreguntas(idEnvioBorrar, elementos[i].id);
            }
        }
    }
}

function fn_BorraPreguntas(idEnvioBorrar, idPregunta) {
    var preguntaSplit = idPregunta.split('-');
    doAjax.call(settings = {
        url: 'Servicios/ServiceNom035.asmx/borrarRespuestaPregunta'
    },
        params = { idEnvioBorrar: idEnvioBorrar, idPregunta: preguntaSplit[1] },

        function success(response) {
            $('input:radio[name="pregunta' + preguntaSplit[1] + '"]').prop('checked', false);
        },
        function complete(response) { },
        showLoading = false);
}

function fn_FuncionalidadSeccionDeterminante(seccionDeterminante, idGuia, idSeccion) {
    seccionDeterminante.each(function () {
        var preguntas = $(this).parent().parent().find('input[name^="pregunta"]');
        fn_FuncionalidadPreguntasXseccionYidGuia(preguntas, idGuia, idSeccion, this.value);
    });
}

function fn_FuncionalidadPreguntasXseccionYidGuia(preguntas, idGuia, idSeccion, determinante) {
    switch (parseInt(idGuia)) {
        case 1:
            fn_FuncionalidadPreguntasGuia1(preguntas, idSeccion, determinante, idGuia);
            break;
        case 2:
            fn_FuncionalidadPreguntasGuia2(preguntas, idSeccion, determinante);
            break;
        case 3:
            fn_FuncionalidadPreguntasGuia3(preguntas, idSeccion, determinante);
            break;
    }
}
//validacion de respuestas para guia 1
function fn_FuncionalidadPreguntasGuia1(preguntas, idSeccion, determinante, idGuia) {
    var arregloRespuestas = fn_ArregloDeRespuestas(preguntas);
    switch (parseInt(idSeccion)) {
        case 1:
            fn_ValidacionRespuestasSeccion1(arregloRespuestas, determinante, idGuia);
            break;
        case 2:
            fn_ValidacionRespuestasSeccion2(arregloRespuestas, determinante);
            break;
        case 3:
            fn_ValidacionRespuestasSeccion3(arregloRespuestas, determinante);
            break;
        case 4:
            fn_ValidacionRespuestasSeccion4(arregloRespuestas, determinante);
            break;
    }
}
//validacion de respuestas para seccion 1
function fn_ValidacionRespuestasSeccion1(arregloRespuestas, determinante, idGuia) {
    if (fn_Contiene(arregloRespuestas, "Sí").existe) {
        $('#nav-sub-tab > .active').next('a[data-toggle="tab"]').tab('show');
    } else {
        requiereValoracionMedica.push(
            2
            )
        fn_requiereValoracionMedica(requiereValoracionMedica);
        fn_FuncionalidadUltimaSeccion(idGuia);
    }
}
//validacion de respuestas para seccion 2
function fn_ValidacionRespuestasSeccion2(arregloRespuestas, determinante) {
    if (fn_Contiene(arregloRespuestas, "Sí").existe) {
        requiereValoracionMedica.push(
           1
           )
        fn_requiereValoracionMedica(requiereValoracionMedica);
    }
    $('#nav-sub-tab > .active').next('a[data-toggle="tab"]').tab('show');
}
//validacion de respuestas para seccion 3
function fn_ValidacionRespuestasSeccion3(arregloRespuestas, determinante) {
    var validacion = fn_Contiene(arregloRespuestas, "Sí");
    if (validacion.existe && (validacion.contador >= 3)) {
        requiereValoracionMedica.push(
          1
          )
        fn_requiereValoracionMedica(requiereValoracionMedica);
    }
    $('#nav-sub-tab > .active').next('a[data-toggle="tab"]').tab('show');
}
//validacion de respuestas para seccion 4
function fn_ValidacionRespuestasSeccion4(arregloRespuestas, determinante) {
    var validacion = fn_Contiene(arregloRespuestas, "Sí");
    if (validacion.existe && (validacion.contador >= 2)) {
        requiereValoracionMedica.push(
         1
         )
    }
    fn_requiereValoracionMedica(requiereValoracionMedica);
}

function fn_FuncionalidadPreguntasGuia2(preguntas, idSeccion, determinante) {
    $('#nav-sub-tab > .active').next('a[data-toggle="tab"]').tab('show')
}

function fn_FuncionalidadPreguntasGuia3(preguntas, idSeccion, determinante) {
    $('#nav-sub-tab > .active').next('a[data-toggle="tab"]').tab('show')
}
//llenar arreglo de respuestas por el usuario
function fn_ArregloDeRespuestas(preguntas) {
    var respuestas = [];
    preguntas.each(function (index) {
        if ($(this).is(':checked')) {
            var idChecked = $(this).attr('id')
            var elementLabel = document.querySelector("label[for=" + idChecked + "]");
            respuestas.push(
                    elementLabel.innerHTML
                    )
        }
    });
    return respuestas;
}

//funcionalidad para la ultima seccion
function fn_FuncionalidadUltimaSeccion(idGuia) {
    globalIdGuiaDescarga = idGuia;
    var texto = document.getElementById('nav-' + parseInt(idGuia) + '-tab').innerHTML;
    //document.getElementById("lblTextoCR").innerHTML = "Gracias por responder el cuestionario " + texto;
    if (undefined == $('#nav-tab > .active').next('a').attr("id")) {
        fn_CambioEstatusCuestionario(globalIdEnvio.value, 3);//se cambia estatus a cuestionario completo
        fn_FechaDeResolucion(globalIdEnvio.value, idGuia);
        recargarLimpiarBuscador = 1;
        fn_ExisteAdjunto(globalIdEnvio.value, idGuia, true);
        //document.getElementById("pnlDescargaPlantillasVacias").style.display = 'block';
        //document.getElementById("mensajeCuestionarioRespondido").style.display = 'block';
    } else {
        recargarLimpiarBuscador = 0;
        fn_ExisteAdjunto(globalIdEnvio.value, idGuia, false);
        //document.getElementById("mensajeCuestionarioRespondido").style.display = 'block';
        //document.getElementById("pnlDescargaPlantillasVacias").style.display = 'block';
        var idNextGuia = $('#nav-tab > .active').next('a[data-toggle="tab"]').attr("id");
        $('#nav-tab > .active').next('a[data-toggle="tab"]').removeClass('disabled');
        $('#nav-tab > .active').next('a[data-toggle="tab"]').tab('show');
        $('#nav-tab > .active').prev('a[data-toggle="tab"]').addClass('disabled');
        $('#nav-sub-tab a:first-child').tab('show') // Select first tab
        globalLblSubFolio.innerHTML = globalLblSubFolio.innerHTML.slice(0, -1) + idNextGuia.split("-")[1];
    }
}

//funcionalidad de valoracionMedica si mandan un 2 es negativo si mandan un 1 es positivo
function fn_requiereValoracionMedica(arrayResultado) {
    var resultado;
    if (fn_Contiene(arrayResultado, 1).existe) {
        resultado = 1
    } else {
        resultado = 2
    }

    doAjax.call(settings = {
        url: 'Servicios/ServiceNom035.asmx/registrarResultadoGuia'
    },
    params = { idEnvio: globalIdEnvio.value, resultado: resultado },
    function success(response) {
        if (!response.d) {
            muestraMensajeGeneral(globalErrorMessage, true);
        }
    },
    function complete(response) { },
    showLoading = true);
}

//funcion para obtener informacion o html de los cuestionarios
function fn_ObtenerInformacionCuestionarios(idEmpleado, idGuia, mostrarGuardaroCerrar) {
    doAjax.call(settings = {
        url: 'Servicios/ServiceNom035.asmx/obtenerCuestionarios'
    },
    params = { idEmpleado: idEmpleado },
    function success(response) {
        if (response.d != null) {
            fn_GenerarHtmlCuestionarios(JSON.stringify(response), mostrarGuardaroCerrar);
            globalDivPanelSeguimientoGuiasEmpleado.style.display = 'none';
            
            if (0 == globalVisualizarInfoUsuarios) {
                globalPnlInfoUsuarios.style.display = 'none';
            } else {
                globalPnlInfoUsuarios.style.display = 'block';
            }
            globalPnlFolio.style.display = 'block';
            globalPnlInfoCuestionario.style.display = 'block';
            globalPnlCuestionario.style.display = 'block';
            document.getElementById("consultaImage").style.display = 'none';

            if (idGuia > 1) {
                $('#nav-tab > .active').next('a[data-toggle="tab"]').removeClass('disabled');
                $('#nav-tab > .active').next('a[data-toggle="tab"]').tab('show');
                $('#nav-tab > .active').prev('a[data-toggle="tab"]').addClass('disabled');
                $('#nav-sub-tab a:first-child').tab('show'); // Select first tab
                globalLblSubFolio.innerHTML = globalLblSubFolio.innerHTML.slice(0, -1) + idGuia;
            }
        } else {
            globalPnlInfoUsuarios.style.display = 'none';
            globalPnlFolio.style.display = 'none';
            globalPnlInfoCuestionario.style.display = 'none';
            globalDivPanelSeguimientoGuiasEmpleado.style.display = 'block';
            globalPnlCuestionario.style.display = 'block';
            //document.getElementById("consultaImage").style.display = 'block';
        }
    },
    function complete(response) { },
    showLoading = true);
}

//funcion para generar todo el cuestionario con tabs por guia de referencia
function fn_GenerarHtmlCuestionarios(data, mostrarGuardaroCerrar) {
   
    var datajson = JSON.parse(data);
    var guiasReferencia = datajson.d.evaluacion.guiasRef;
    globalLblFolio.innerHTML += "-" + datajson.d.evaluacion.idEvaluacion;
    globalLblSubFolio.innerHTML += "-" + datajson.d.evaluacion.idEvaluacion + "-" + datajson.d.evaluacion.guiasRef[0].idGuia;
    globallblRC.innerHTML = datajson.d.fechaResolucion
    globalIdEnvio.value = datajson.d.idEnvio;
    globalEstatusEnvio.value = datajson.d.estatus;
    var navTab = document.getElementById('nav-tab');
    var ContenedorNavTab = document.getElementById('nav-tabContent');
    var htmlCuestionario = fn_ObtenerHtmlGuias(guiasReferencia, mostrarGuardaroCerrar);
    navTab.innerHTML = htmlCuestionario.tabs.join('');
    ContenedorNavTab.innerHTML = htmlCuestionario.contentTabs.join('');
    fn_OcultarMostrarContenidoTabs();
    fn_ValidacionEstatusIniciado(datajson.d.idEnvio);
    fn_ValidarIconoDescarga(datajson.d.fechaResolucion);
}

function fn_ValidarIconoDescarga(fechaResolucion) {
    if (null == fechaResolucion) {
        globalImgDescargarCuestionario.style.display = 'block';
    } else {
        globalImgDescargarCuestionario.style.display = 'none';
    }
}
function fn_ValidacionEstatusIniciado(idEnvio) {
    if ("INICIADO" === globalEstatusEnvio.value) {
        fn_CambioEstatusCuestionario(idEnvio, 1);//cambio de estatus a leido = 1
        globalEstatusEnvio.value = "LEÍDO";//cambio de estatus incompleto
    }
}

//funcion para obtener html de gias de regerancia junto con sus secciones
function fn_ObtenerHtmlGuias(guiasReferencia, mostrarGuardaroCerrar) {
    var length = Object.keys(guiasReferencia).length;
    var htmlGuiasTabs = [];
    var htmlGuiasContentTabs = [];
    for (var g = 0; g < length; g++) {
        var guia = guiasReferencia[g];
        var secciones = guia.secciones
        var htmlTab;
        var tabContentHtml;
        if (0 == g) {

            htmlTab = '<a class="indicePanel m-0 p-0 active" id="nav-' + guia.idGuia + '-tab" data-toggle="tab" href="#nav-' + guia.idGuia + '" role="tab" aria-controls="' + guia.idGuia + '" aria-selected="true">' + guia.desc + '</a>';
            tabContentHtml = '<div class="tab-pane fade show active" id="nav-' + guia.idGuia + '" role="tabpanel" aria-labelledby="nav-' + guia.idGuia + '-tab">'
        } else {
            htmlTab = '<a class="indicePanel m-0 p-0 disabled" id="nav-' + guia.idGuia + '-tab" data-toggle="tab" href="#nav-' + guia.idGuia + '" role="tab" aria-controls="' + guia.idGuia + '" aria-selected="false">' + guia.desc + ' </a>';
            tabContentHtml = '<div class="tab-pane fade" id="nav-' + guia.idGuia + '" role="tabpanel" aria-labelledby="nav-' + guia.idGuia + '-tab">'
        }
        htmlGuiasTabs.push(
            htmlTab
            );
        var htmlSecciones = fn_ObtenerHtmlSecciones(secciones, guia.idGuia, mostrarGuardaroCerrar);
        htmlGuiasContentTabs.push(
            tabContentHtml
                + ' <nav class=" p-0 col-1 col-lg-1 ">'
                    + '<div class="borderNone nav nav-tabs" id="nav-sub-tab" role="tablist">'
                        + htmlSecciones.subTabs.join('')
                    + '</div>'
                + ' </nav>'
                + ' <div class="tab-content col-12 col-lg-10" id="nav-sub-tabContent">'
                    + htmlSecciones.contentSubTabs.join('')
                + ' </div>'
            + '</div>'
            );
    }
    return {
        tabs: htmlGuiasTabs,
        contentTabs: htmlGuiasContentTabs
    };
}
//funcion para obtener los tab de secciones junto con sus preguntas y botonos
function fn_ObtenerHtmlSecciones(secciones, idGuia, mostrarGuardaroCerrar) {
    var lengthSecciones = Object.keys(secciones).length;
    var htmlSeccionesTabs = [];
    var htmlSeccionesContentTabs = [];
    for (var s = 0; s < lengthSecciones; s++) {
        var seccion = secciones[s];
        var preguntas = seccion.preguntas;

        var htmlSeccionTab;
        var htmlSeccionContentTab;

        if (0 == s) {
            htmlSeccionTab = '<a class="indicePanel m-0 p-0 active" id="navv-' + idGuia + seccion.claveSeccion + '-tab" data-toggle="tab" href="#navv-' + idGuia + seccion.claveSeccion + '" role="tab" aria-controls="' + idGuia + seccion.claveSeccion + '" aria-selected="true"></a>';
            htmlSeccionContentTab = '<div class="tab-pane fade show active" id="navv-' + idGuia + seccion.claveSeccion + '" role="tabpanel" aria-labelledby="navv-' + idGuia + seccion.claveSeccion + '-tab">'
        } else {
            htmlSeccionTab = '<a class="indicePanel m-0 p-0" id="navv-' + idGuia + seccion.claveSeccion + '-tab" data-toggle="tab" href="#navv-' + idGuia + seccion.claveSeccion + '" role="tab" aria-controls="' + idGuia + seccion.claveSeccion + '" aria-selected="false"></a>';
            htmlSeccionContentTab = '<div class="tab-pane fade" id="navv-' + idGuia + seccion.claveSeccion + '" role="tabpanel" aria-labelledby="navv-' + idGuia + seccion.claveSeccion + '-tab">'
        }

        htmlSeccionesTabs.push(
           htmlSeccionTab
           );
        htmlSeccionesContentTabs.push(
            htmlSeccionContentTab
               + '<div class="seccion d-flex flex-column align-items-center pb-4 pt-4" id="seccion-' + idGuia + '-' + seccion.claveSeccion + '">'
                    + '<input type="hidden" name="determinaSeccion" value="' + seccion.determinaSeccion + '"/>'
                    + '<h2>' + seccion.desc + '</h2>'
                    + '<div class="col-md-12 c-ext">'
                        + fn_ObtenerHtmlPreguntas(preguntas, seccion.claveSeccion, idGuia, seccion.seccionContestada).join('')
                    + '</div>'
                    + '<br/>'
                    + fn_ObtenerHtmlBotones(lengthSecciones, s, seccion, idGuia, mostrarGuardaroCerrar)
                + '</div>'
            + '</div>'
            );
    }
    return {
        subTabs: htmlSeccionesTabs,
        contentSubTabs: htmlSeccionesContentTabs
    };
}
//funcion para obtener botones de anterior, siguiente y guardar segun sea el caso
function fn_ObtenerHtmlBotones(tamanioArregloSecciones, posicionSecciones, seccion, idGuia, mostrarGuardaroCerrar) {
    var htmlBotones = '<div class="col-md-6  d-flex justify-content-around">';
    if (0 == posicionSecciones) {
        htmlBotones += '<button type="button" class="btn btn-orange btnSiguiente" id="siguiente-' + idGuia + '-' + seccion.claveSeccion + '">Siguiente</button>';
    }
    else if (tamanioArregloSecciones - 1 == posicionSecciones) {
        var guardarOCerrar;
        if (mostrarGuardaroCerrar == 1) {
            guardarOCerrar = "Guardar";
        } else {
            guardarOCerrar = "Cerrar";
        }
        htmlBotones += '<button type="button" class="btn btn-orange btnAnterior" id="anterior-' + idGuia + '-' + seccion.claveSeccion + '">Anterior</button>'
                    + '<button type="button" class="btn btn-orange btnGuardar" id="guardar-' + idGuia + '-' + seccion.claveSeccion + '">' + guardarOCerrar + '</button>';
    } else {
        htmlBotones += '<button type="button" class="btn btn-orange btnAnterior" id="anterior-' + idGuia + '-' + seccion.claveSeccion + '">Anterior</button>'
                     + '<button type="button" class="btn btn-orange btnSiguiente" id="siguiente-' + idGuia + '-' + seccion.claveSeccion + '">Siguiente</button>';
    }
    htmlBotones += '</div>';
    return htmlBotones;
}
//funcion para obtener html de preguntas por cada seccion junto con sus opciones de respuesta
function fn_ObtenerHtmlPreguntas(preguntas, idSeccion, idGuia, seccionContestada) {
    var lengthPreguntas = Object.keys(preguntas).length;
    var htmlPreguntas = [];
    var preguntaa = preguntas[0];
    var opcioness = preguntaa.opciones;
    var displayAll = fn_OcultarYMostrarPeguntasPorSeccionAll(0, idSeccion, idGuia, preguntaa.idOpcionRespuesta, opcioness);
    for (var p = 0; p < lengthPreguntas; p++) {
        var pregunta = preguntas[p];
        var opciones = pregunta.opciones;
        var displays = fn_OcultarYMostrarPeguntasPorSeccion(p, idSeccion, idGuia, pregunta.idOpcionRespuesta, opciones, displayAll);
        var textoPregunta = pregunta.noPregunta == '0' ? pregunta.pregunta : pregunta.noPregunta + '.- ' + pregunta.pregunta
        htmlPreguntas.push(
            '<div class="pregunta" ' + displays + ' name = "preguntaXseccion' + idSeccion + '-' + pregunta.idPregunta + '" id = "preguntaXseccion' + idSeccion + '-' + pregunta.idPregunta + '" >'
                 + textoPregunta
            + '</div>'
			+ '<div class="respuestas form-check form-check-inline" ' + displays + ' name = "opcionesXpreguntas' + idSeccion + '-' + pregunta.idPregunta + '" id = "opcionesXpreguntas' + idSeccion + '-' + pregunta.idPregunta + '">'
                + fn_ObtenerHtmlOpciones(opciones, pregunta.idPregunta, pregunta.idOpcionRespuesta, seccionContestada).join('')
            + '</div>'
		);
    }
    return htmlPreguntas;
}
//mostrar y ocultar todas preguntas pos seccion 
function fn_OcultarYMostrarPeguntasPorSeccionAll(posicion, idSeccion, idGuia, opcionPregunta, opciones) {
    var seMostrara = false;
    switch (idGuia) {
        case 2:
            if (idSeccion == 7 || idSeccion == 8) {
                if (posicion == 0 && "Sí" == fn_ContieneIdOpcion(opciones, opcionPregunta)) {
                    seMostrara = true;
                } else {
                    seMostrara = false;
                }
            }
            break;
        case 3:
            if (idSeccion == 13 || idSeccion == 14) {
                if (posicion == 0 && "Sí" == fn_ContieneIdOpcion(opciones, opcionPregunta)) {
                    seMostrara = true;
                } else {
                    seMostrara = false;
                }


            }
            break;
    }
    return seMostrara;
}

//mostrar y ocultar preguntas por seccion
function fn_OcultarYMostrarPeguntasPorSeccion(posicion, idSeccion, idGuia, opcionPregunta, opciones, displayAll) {
    var mostrar = 'style = "display: block"';
    switch (idGuia) {
        case 2:
            if (idSeccion == 7 || idSeccion == 8) {
                if (displayAll) {
                    mostrar = 'style = "display: block"';
                } else {
                    if (posicion > 0) {
                        mostrar = 'style = "display: none"';
                    }
                }
            }
            break;
        case 3:
            if (idSeccion == 13 || idSeccion == 14) {
                if (displayAll) {
                    mostrar = 'style = "display: block"';
                } else {
                    if (posicion > 0) {
                        mostrar = 'style = "display: none"';
                    }
                }
            }
            break;
    }
    return mostrar;
}
//funcion para obtener html las opciones de respuesta por pregunta y seleccionar las respuestas guardadas por el usuario
function fn_ObtenerHtmlOpciones(opciones, idPregunta, idOpcionRespuesta, seccionContestada) {
    var lengthOpciones = Object.keys(opciones).length;
    var htmlOpciones = [];
    for (var o = 0; o < lengthOpciones; o++) {
        var opcion = opciones[o];
        var htmlOpcion = '';
        var funciones = '';
        var type = '';
        var checked = '';
        var disable = '';
        var terminacion = '/>';
        type = 'type="radio"';
        funciones = '" onclick="fn_RegistrarRespuestaPregunta(' + opcion.idOpcion + ',' + idPregunta + ',' + globalIdEnvio.value + ');"';

        if (opcion.idOpcion == idOpcionRespuesta) {
            checked = 'checked="checked"';
        }
        if (seccionContestada) {
            disable = 'disabled';
        }
        htmlOpcion += '<input class="form-check-input" ' + type + ' name = "pregunta' + idPregunta + '" id="opcion-' + opcion.idOpcion + '" value="' + opcion.idOpcion
                            + funciones
                            + checked
                            + disable
                            + terminacion
                    + '<label class="form-check-label" for="opcion-' + opcion.idOpcion + '" ' + disable + ' >' + opcion.opcion + '</label>';
        htmlOpciones.push(htmlOpcion);
    }
    return htmlOpciones;
}

var idPreguntaGeneral = 0;
//funcion para registrar la respuesta del usuario
function fn_RegistrarRespuestaPregunta(idOpcion, idPregunta, idEnvio) {
    idEnvioBorrar = idEnvio;
    idPreguntaGeneral = idPregunta;
    doAjax.call(settings = {
        url: 'Servicios/ServiceNom035.asmx/registrarRespuestaPregunta'
    },
    params = { idOpcion: idOpcion, idPregunta: idPregunta, idEnvio: idEnvio },

    function success(response) {
        if (!response.d.respuesta) {
            muestraMensajeGeneral(globalErrorMessage + "\n" + respuesta.d.mensaje + ".", true);
        } else {
            if ("LEÍDO" === globalEstatusEnvio.value) {
                fn_CambioEstatusCuestionario(idEnvio, 2);//cambio de estatus incompleto = 2
                globalEstatusEnvio.value = "IMCOMPLETO";//cambio de estatus incompleto
            }
        }
    },
    function complete(response) { },
    showLoading = false);
}
//funcion para saber si contiene un string dentro de un array y aparte los cuenta
function fn_Contiene(arreglo, elemento) {
    var existe = false;
    var contador = 0;
    for (var i = 0; i < arreglo.length; i++) {
        if (arreglo[i] === elemento) {
            contador += 1
            existe = true;
        }
    }
    return {
        existe: existe,
        contador: contador
    };
}
//funcion para saber si contiene un id opcion dentro de un array de opciones
function fn_ContieneIdOpcion(jsonOpciones, idOpcion) {
    var opcion = '';
    for (var i = 0; i < jsonOpciones.length; i++) {
        if (jsonOpciones[i].idOpcion === idOpcion) {
            opcion = jsonOpciones[i].opcion
        }
    }
    return opcion
}
//reiniciar buscador
function fn_ReiniciarBuscador() {
    document.getElementById("pnlDescargaPlantillasVacias").style.display = 'none';
    document.getElementById("pnlAccionesBotones").style.display = 'none';
    //document.getElementById("mensajeCuestionarioRespondido").style.display = 'none';
    if (recargarLimpiarBuscador == 1) {
        recargarLimpiarBuscador == 0;
        location.href = "./WfIdentificacion.aspx?accion=8";

    }

}
//funcion para obtener la informacion del trabajador = 0 o patron = 1 en la  busqueda de usuarios
function fn_ObtenerInfoEmpleadoEnBusqueda(tipoBusquedad) {
    var url = '';
    if (tipoBusquedad == 0) {
        url = 'Servicios/MasterService.asmx/validaSesionUsuarioLogeado';
        globalOcultarInfoBuscador = false;
    } else {
        url = 'Servicios/MasterService.asmx/validaSesionActivaColaborador';
    }

    doAjax.call(settings = {
        url: url
    },
    params = {},
    function success(response) {
        fn_llenarDatosTrabajador(response, tipoBusquedad);
    },
    function complete(response) { },
    showLoading = true);
}
//llenar datos del trabajador
function fn_llenarDatosTrabajador(resultado, tipoBusquedad) {
    
    if (resultado.d == null) {
        globalPnlCuestionario.style.display = 'none';
        document.getElementById("consultaImage").style.display = 'block';
    } else {
        globalLblNoTrabajador.innerHTML = resultado.d.noColaborador;
        globalLblNomTrabajador.innerHTML = resultado.d.NombreCompleto;
        if (null != resultado.d.FotografiaString) {
            document.getElementById("imgTrabajador").src = "data:image/;base64," + resultado.d.FotografiaString;
        }
        globalLblFolio.innerHTML = resultado.d.noColaborador;
        globalLblSubFolio.innerHTML = resultado.d.noColaborador;
        globalIdEmpleado = resultado.d.IdEmpleado;
        //fn_ObtenerInformacionCuestionarios(resultado.d.IdEmpleado);

        //Se realiza ajuste de flujo de invocacion de funciones por peticions ajax async.
        fn_ObtenerEmpresayCentroPorIdEmpleado(resultado.d.IdEmpleado, function () {
            fn_ObtenerInformacionGuiasReferencia(resultado.d.IdEmpleado, tipoBusquedad);
        });

    }
}


function fn_ObtenerInformacionGuiasReferencia(idEmpleado, tipoBusquedad) {
    jqueryTablaSeguimientoGuiasEmpleado.DataTable().clear().draw();

    doAjax.call(settings = {
        url: 'Servicios/ServiceIdentificacion.asmx/obtenerResultadoGuiasPorTrabajador'
    },
    params = { idEmpleado: idEmpleado },
    function success(response) {
        response.d.forEach(function (element) {
            jqueryTablaSeguimientoGuiasEmpleado.dataTable().fnAddData([
            element.noColaborador + '-' + element.evaluacion.idEvaluacion + '-' + element.guia.idGuia,//folio
            element.guia.desc,
            '<span id="estatus_' + element.guia.idGuia + '_' + element.IdEnvio + '">' + element.envio.estatus + '</span>',
            fn_obtenerPropiedadesHtmlPorIdGuia(element.guia.idGuia.toString(), element, 3),
            element.envio.fechaResolucion,
            fn_obtenerPropiedadesHtmlPorIdGuia(element.guia.idGuia.toString(), element, 5),
            fn_obtenerPropiedadesHtmlPorIdGuia(element.guia.idGuia.toString(), element, 6),
            fn_obtenerPropiedadesHtmlPorIdGuia(element.guia.idGuia.toString(), element, 7)
            ]);
        });

        globalDivPanelSeguimientoGuiasEmpleado.style.display = 'block';

        if (globalOcultarInfoBuscador) {
            let buscador = document.getElementById("ContentPlaceHolder1_WfBusquedaSocio1_associateContainer");
            if (buscador != null) {
                buscador.style.display = 'none';
            }
        }
    },
    function complete(response) { },
    showLoading = true);
}
//funcion para traer la empresa, subempresa y centro de trabajo
function fn_ObtenerEmpresayCentroPorIdEmpleado(idEmpleado, afterComplete) {
    if (afterComplete === undefined) {
        afterComplete = function () { }
    }

    doAjax.call(settings = {
        url: 'Servicios/ServiceCentroDeTrabajo.asmx/obtenerEmpresayCentro'
    },
    params = { idEmpleado: idEmpleado },
    function success(response) {
        if (response.d.infoEmpresa != null) {
            globalLblEmpresa.innerHTML = response.d.infoEmpresa.descEmpresa;
            globalLblSubEmpresa.innerHTML = "";
            globalIdEmpresaCuestionarios = response.d.infoEmpresa.IdEmpresa;
            
            var idEmpresaPadre = document.getElementById("ddlEmpresa").value;
        }
        globalLblDeptSeccArea.innerHTML = response.d.area;
        globalLblCentroDeTrab.innerHTML = response.d.nombre;
        globalIdCentroDeTrabajoCuestionarios = response.d.idCentroDeTrabajo;
    },
    function complete(response) {
        afterComplete();
    },
    showLoading = true);
}
//Cambiar estatus del cuestionario Iniciado= 0, Leido = 0, Incompleto = 2 y completo = 3
function fn_CambioEstatusCuestionario(idEnvio, estatus) {
    doAjax.call(settings = {
        url: 'Servicios/ServiceNom035.asmx/actualizarProgresoEvaluacion'
    },
    params = { claveEstatus: estatus, idEnvio: idEnvio },
    function success(response) { },
    function complete(response) { },
    showLoading = true);
}

//funcion para insertar la fecha en que se contesto el cuestionario
function fn_FechaDeResolucion(idEnvio, idGuia) {
    doAjax.call(settings = {
        url: 'Servicios/ServiceNom035.asmx/actualizarFechaDeResolucion'
    },
    params = { idEnvio: idEnvio, idGuia: idGuia },
    function success(response) { },
    function complete(response) { },
    showLoading = true);
}

//valida el perfil dependiendo si es una redireccion o no 
function fn_ValidarPerfil(idEmpleadoRedireccion) {
    
    if (idEmpleadoRedireccion == "") {
        globalOcultarInfoBuscador = true;
        fn_ObtenerTipoAccesoSesion();
    } else {
        globalOcultarInfoBuscador = true;
        fn_LlenarvariableSessionBuscador(idEmpleadoRedireccion);

    }

}

function fn_LlenarvariableSessionBuscador(idEmpleadoRedireccion) {
    doAjax.call(settings = {
        url: 'Servicios/MasterService.asmx/obtenerColaboradorRedireccion'
    },
    params = { idEmpleado: idEmpleadoRedireccion },
    function success(response) {
        globalIdBuscador.style.display = 'block';
        globalVisualizarInfoUsuarios = 1 //1= visualizar panel de info del usuarios
        fn_ObtenerInfoEmpleadoEnBusqueda(1);//1=patron 
    },
    function complete(response) { },
    showLoading = true);
}


function fn_ObtenerTipoAccesoSesion() {
    doAjax.call(settings = {
        url: 'Servicios/ServiceUsuarios.asmx/obtenerTipoAccesoSesion'
    },
    params = { },
    function success(response) {
        if (response.d == "Colaborador") {
            globalIdBuscador.style.display = 'none';
            //globalPnlInfoUsuarios.style.display = 'none';
            globalVisualizarInfoUsuarios = 0 //0= no visualizar panel de info del usuarios
            fn_ObtenerInfoEmpleadoEnBusqueda(0); //0=colaborador 

            globalOcultarInfoBuscador = false;
        } else {
            globalIdBuscador.style.display = 'block';
            globalVisualizarInfoUsuarios = 1
            globalOcultarInfoBuscador = true;
            fn_ObtenerInfoEmpleadoEnBusqueda(1);//1=patron 
        }
    },
    function complete(response) { },
    showLoading = true);
}

function fn_MostrarAccionesBotonesModal() {
    document.getElementById("pnlDescargaPlantillasVacias").style.display = 'none';
    document.getElementById("pnlAccionesBotones").style.display = 'block';
}
//funcion para descargar guia
function fn_DescargarGuiaContestada() {
    fn_descargarPlantillaCuestionarioVacia(globalIdEnvio.value, "descargarRespuestasGuia", globalIdGuiaDescarga, globalIdCentroDeTrabajoCuestionarios, globalIdEmpresaCuestionarios);
    //fn_ReiniciarBuscador();
}

//Adjuntar guia contestada y firmada por el trabajador
function fn_AdjuntarGuiaFirmada() {
    var redirigir = 0;
    if (globalRedirigirModalToTable) {
        redirigir = 1;
    }
    document.getElementById("pnlAccionesBotones").style.display = 'none';
    fn_adjuntarArchivoGuiasCuestionarios(globalIdEnvio.value, globalLblNoTrabajador.innerHTML, globalIdGuiaDescarga, globalIdCentroDeTrabajoCuestionarios, globalIdEmpresaCuestionarios, redirigir);
}

/*
fn_obtenerTextoResultadoHtmlPorColumnaCuestionario

Función que obtine el texto en html para insertar en la columna "Resultado" de la tabla seguimiento 
para el caso de acontecimientos traumáticos.
*/
function fn_obtenerTextoResultadoHtmlPorColumnaCuestionario(idEnvio, resultado, columna, numeroEmpleado, idEmpleado, idGuia) {
    let texto;
    switch (columna) {
        case 3:
            texto = fn_obtenerHtmlColorTextoResultado(resultado);
            break;
        case 5:
            texto = fn_validarEstatus(idEnvio, resultado, columna, numeroEmpleado, idEmpleado, idGuia);
            break;
        case 6:
            texto = fn_validarEstatus(idEnvio, resultado, columna, numeroEmpleado, idEmpleado, idGuia);
            break;
        case 7:
            texto = fn_validarEstatus(idEnvio, resultado, columna, numeroEmpleado, idEmpleado, idGuia);
            break;
        default:
            texto = fn_obtenerHtmlColorTextoResultado(resultado);
            break;
    }
    return texto;
}



function fn_validarEstatus(idEnvio, resultado, columna, numeroEmpleado, idEmpleado, idGuia) {
    let rutaIcono;
    switch (resultado) {
        case positiveConst:
            rutaIcono = fn_obtenerRutaIconoPorColumnaResultadoPositivoNegativo(idEnvio, columna, numeroEmpleado, idEmpleado, idGuia);
            break;
        case negativeConst:
            rutaIcono = fn_obtenerRutaIconoPorColumnaResultadoPositivoNegativo(idEnvio, columna, numeroEmpleado, idEmpleado, idGuia);
            break;
        case pendientConst:
            rutaIcono = fn_obtenerRutaIconoPorColumnaResultadoPendiente(idEnvio, columna, numeroEmpleado, idEmpleado, idGuia);
            break;
        default:
            rutaIcono = fn_obtenerRutaIconoPorColumnaResultadoPositivoNegativo(idEnvio, columna, numeroEmpleado, idEmpleado, idGuia);
            break;

    }
    return rutaIcono;
}

function fn_obtenerRutaIconoPorColumnaResultadoPendiente(idEnvio, columna, numeroEmpleado, idEmpleado, idGuia) {
    let icono;
    let mostrarGuardaroCerrar;//1 Guardar 2 Cerrar
    let nombreFuncion;
    switch (columna) {
        case 5:
            icono = pendienteObject.iconoColumna5;
            mostrarGuardaroCerrar = 1;
            nombreFuncion = obtenerTextoFn_ObtenerInformacionCuestionarios(idEmpleado, idGuia, mostrarGuardaroCerrar);
            break;
        case 6:
            icono = positivoObject.iconoColumna4;
            nombreFuncion = obtenerTextoFn_descargarPlantillaCuestionarioVacia(idEnvio, "descargaPlantilla", idGuia, globalIdCentroDeTrabajoCuestionarios, globalIdEmpresaCuestionarios);//funcion para decargar vacio
            break;
        case 7:
            icono = positivoObject.iconoColumna5;
            nombreFuncion = obtenerTextoFn_adjuntarArchivoGuiasCuestionarios(idEnvio, numeroEmpleado, idGuia, globalIdCentroDeTrabajoCuestionarios, globalIdEmpresaCuestionarios, 1);
            break;
        default:
            icono = pendienteObject.iconoColumna5;
            mostrarGuardaroCerrar = 1;
            nombreFuncion = obtenerTextoFn_ObtenerInformacionCuestionarios(idEmpleado, idGuia, mostrarGuardaroCerrar);
            break;
    }
    return "<span " + cursorIdentificacion + "><img src='" + icono + "' id='" +
               idEnvio + "' onclick='" + nombreFuncion + "'></span>";
}

function fn_obtenerRutaIconoPorColumnaResultadoPositivoNegativo(idEnvio, columna, numeroEmpleado, idEmpleado, idGuia) {
    let icono;
    let mostrarGuardaroCerrar;//1 Guardar 2 Cerrar
    let nombreFuncion;
    switch (columna) {
        case 5:
            icono = rutaIconoVisualizar;
            mostrarBorraroCerrar = 2
            nombreFuncion = obtenerTextoFn_ObtenerInformacionCuestionarios(idEmpleado, idGuia, mostrarBorraroCerrar);
            //en lugar de mandar al cuestionario se deberia de visualizar el pdf con la firma
            break;
        case 6:
            icono = positivoObject.iconoColumna4;
            nombreFuncion = obtenerTextoFn_descargarPlantillaCuestionarioVacia(idEnvio, "descargarRespuestasGuia", idGuia, globalIdCentroDeTrabajoCuestionarios, globalIdEmpresaCuestionarios);
            break;
        case 7:
            icono = positivoObject.iconoColumna5;
            nombreFuncion = obtenerTextoFn_adjuntarArchivoGuiasCuestionarios(idEnvio, numeroEmpleado, idGuia, globalIdCentroDeTrabajoCuestionarios, globalIdEmpresaCuestionarios, 1);
            break;
        default:
            icono = positivoObject.iconoColumna5;
            nombreFuncion = obtenerTextoFn_adjuntarArchivoGuiasCuestionarios(idEnvio, numeroEmpleado, idGuia, globalIdCentroDeTrabajoCuestionarios, globalIdEmpresaCuestionarios, 1);
            break;
    }
    return "<span " + cursorIdentificacion + "><img src='" + icono + "' id='" +
               idEnvio + "' onclick='" + nombreFuncion + "'></span>";
}

function fn_obtenerTextoRiesgosHtmlPorColumnaCuestionario(idEnvio, resultado, columna, numeroEmpleado, idEmpleado, idGuia) {
    let texto;
    switch (columna) {
        case 3:
            texto = fn_obtenerHtmlColorNivelRiesgoResultado(resultado);
            break;
        case 5:
            texto = fn_obtenerHtmlRutaIconoNivelRiesgoCuestionario(idEnvio, resultado, columna, numeroEmpleado, idEmpleado, idGuia);
            break;
        case 6:
            texto = fn_obtenerHtmlRutaIconoNivelRiesgoCuestionario(idEnvio, resultado, columna, numeroEmpleado, idEmpleado, idGuia);
            break;
        case 7:
            texto = fn_obtenerHtmlRutaIconoNivelRiesgoCuestionario(idEnvio, resultado, columna, numeroEmpleado, idEmpleado, idGuia);
            break;
        default:
            textClass = fn_obtenerHtmlColorTextoResultado(resultado);
            break;
    }
    return texto;
}

function fn_obtenerHtmlRutaIconoNivelRiesgoCuestionario(idEnvio, resultado, columna, numeroEmpleado, idEmpleado, idGuia) {
    let icono;
    let mostrarGuardaroCerrar;//1 Guardar 2 Cerrar
    let nombreFuncion;
    switch (columna) {
        case 5:
            if (fn_validaTextoPendiente(resultado)) {
                icono = pendienteObject.iconoColumna5;
                mostrarGuardaroCerrar = 1;
            } else {
                mostrarGuardaroCerrar = 2;
                icono = rutaIconoVisualizar;//cambiar icono de lupa
            }

            nombreFuncion = obtenerTextoFn_ObtenerInformacionCuestionarios(idEmpleado, idGuia, mostrarGuardaroCerrar);
            break;
        case 6:
            if (fn_validaTextoPendiente(resultado)) {
                icono = positivoObject.iconoColumna4;
                nombreFuncion = obtenerTextoFn_descargarPlantillaCuestionarioVacia(idEnvio, "descargaPlantilla", idGuia, globalIdCentroDeTrabajoCuestionarios, globalIdEmpresaCuestionarios);//descargarVacio
            } else {
                icono = positivoObject.iconoColumna4;
                nombreFuncion = obtenerTextoFn_descargarPlantillaCuestionarioVacia(idEnvio, "descargarRespuestasGuia", idGuia, globalIdCentroDeTrabajoCuestionarios, globalIdEmpresaCuestionarios);//descargar lleno
            }
            break;
        case 7:
            if (fn_validaTextoPendiente(resultado)) {
                icono = positivoObject.iconoColumna5;
                nombreFuncion = obtenerTextoFn_adjuntarArchivoGuiasCuestionarios(idEnvio, numeroEmpleado, idGuia, globalIdCentroDeTrabajoCuestionarios, globalIdEmpresaCuestionarios, 1);
            } else {
                icono = positivoObject.iconoColumna5;
                nombreFuncion = obtenerTextoFn_adjuntarArchivoGuiasCuestionarios(idEnvio, numeroEmpleado, idGuia, globalIdCentroDeTrabajoCuestionarios, globalIdEmpresaCuestionarios, 1);
            }
            break;
        default:
            icono = positivoObject.iconoColumna4;
            nombreFuncion = obtenerTextoFn_descargarPlantillaCuestionarioVacia(idEnvio, "descargaPlantilla", idGuia, globalIdCentroDeTrabajoCuestionarios, globalIdEmpresaCuestionarios);//descargarVacio
            break;
    }

    return "<span " + cursorIdentificacion + "><img src='" + icono + "' id='" +
               idEnvio + "' onclick='" + nombreFuncion + "'></span>";
}

var globalIdGuia = 0;
/*
fn_adjuntarSeguimiento
    
Función que muestra el panel para la carga de archivos pdf.
*/
function fn_adjuntarArchivoGuiasCuestionarios(idEnvio, numeroEmpleado, idGuia, idCentroDeTrabajo, idEmpresa, redirigir) {
    globalIdGuia = idGuia;
    globalBtnCancelarArchivosSeguimiento.onclick = function () {
        fn_ocultarPanelSeleccionarArchivos();
        fn_validarEstatusEvidencia(idEnvio);
    }
    globalBtnGuardarArchivosSeguimiento.value = idEnvio;
    globalBtnGuardarArchivosSeguimiento.onclick = function () {
        fn_enviarArchivosCuestionarios(idEnvio, numeroEmpleado, idGuia, idCentroDeTrabajo, idEmpresa, redirigir)
    };
    fn_validarArchivosAdjuntos(idEnvio);

}



/*
fn_enviarArchivosSeguimiento 

Función envia los archivos seleccionados al servicio.
*/
function fn_enviarArchivosCuestionarios(idEnvio, numeroEmpleado, idGuia, idCentroDeTrabajo, idEmpresa, redirigir) {

    var Data = new FormData();

    if (fn_validaReglasGuardarArchivo()) {
        fn_disabledBtnGuardarArchivosSeguimiento(true);
        $.each(globalArchivosSeleccionados, function (indice, valor) {
            Data.append(indice, valor.file);
        });
        Data.append('idEnvio', idEnvio);
        Data.append('idGuia', idGuia);
        Data.append('idEmpresa', idEmpresa);
        Data.append('idCentroDeTrabajo', idCentroDeTrabajo);
        Data.append('numeroTrabajador', numeroEmpleado);
        fn_ocultarPanelSeleccionarArchivos();

        doAjax.call(settings = {
            url: 'Servicios/ServiceIdentificacion.asmx/guardarArchivosSeguimiento',
            dataType: 'xml'
        },
        params = Data,
        function success(response) {
            fn_disabledBtnGuardarArchivosSeguimiento(false);
            muestraMensajeGeneral("El archivo se guardo correctamente");

            fn_validarEstatusEvidencia(idEnvio);
        },
        function complete(response) { },
        showLoading = true);
    }
}

function fn_ExisteAdjunto(idEnvio, idGuia, EsUltimaSeccion) {
    doAjax.call(settings = {
        url: 'Servicios/ServiceNom035.asmx/existeAdjunto'
    },
    params = { idGuia: idGuia, idEnvio: idEnvio },
    function success(response) {
        if (response.d.esExcepcion) {
            muestraMensajeGeneral(globalErrorMessage + "\n" + response.d.mensaje + ".", true);
        } else {
            validacionAdjuntoYUltimaSeccion(response.d.respuesta, EsUltimaSeccion);
        }
    },
    function complete(response) { },
    showLoading = true);
}

function validacionAdjuntoYUltimaSeccion(respuesta, EsUltimaSeccion) {
    if (respuesta) {
        if (EsUltimaSeccion) {
            location.href = "./WfIdentificacion.aspx?accion=8";
        }
    } else {
        globalRedirigirModalToTable = EsUltimaSeccion
        document.getElementById("pnlDescargaPlantillasVacias").style.display = 'block';
    }
}

function fn_AsignarTrabajadoresPorEvento() {




}


/*
fn_validarEstatusEvidencia

Función que actualiza el estatus de la evidencia en el datatable del Front.
*/
function fn_validarEstatusEvidencia(idEnvio) {
    var idGuia = fn_obtenerIdGuiaSeleccionada() > 0 ? fn_obtenerIdGuiaSeleccionada() : globalIdGuia;
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    var idCentroDeTrabajo = fn_obtenerIdCentroDeTrabajo();

    doAjax.call(settings = {
        url: 'Servicios/ServiceIdentificacion.asmx/obtenerArchivosPorSeguimiento'
    },
    params = { idEmpresa: idEmpresa, idCentroDeTrabajo: idCentroDeTrabajo, idGuia: idGuia, idEnvio: idEnvio },
    function success(response) {
        var celdaEstatus = document.getElementById('estatus_' + idGuia + '_' + idEnvio);

        if (response != null && response.d != null && celdaEstatus !=null) {
            celdaEstatus.innerHTML = 'Completado con evidencia';
        } else if (celdaEstatus != null && celdaEstatus.innerText.trim() != 'Pendiente') {
            celdaEstatus.innerHTML = 'Completado sin evidencia';
        }
        if (globalRedirigirModalToTable) {
            location.href = "./WfIdentificacion.aspx?accion=8";
        }
    },
    function complete(response) { },
    showLoading = true);
}

/*Objeto con funciones onchage por campo.*/
var identificacionOnChange = {
    empresa: function () {
        globalDdlCentroDeTabajo.value = "0";
        doAjax.filtroSubempresa();
        fn_accionesPorventana(globalNombreModulo);
    },
    subempresa: function () {
        globalDdlCentroDeTabajo.value = "0";
        doAjax.filtoCentroDeTrabajo();
        fn_accionesPorventana(globalNombreModulo);
    },
    centroDeTrabajo: function () {
        fn_accionesPorventanaCentroTrabajo(globalNombreModulo);
        fn_obtenerCicloDeEvaluacion();
        if (globalEsInstanciaSindicato) {
            fn_obtenerGuiasDeReferenciaSindicato();
        } else {
            fn_obtenerGuiasDeReferencia();
        }
    },
    tipoEnvio: function () {
        fn_buscarTrabajadoresPorTipoEnvio();
    }
}