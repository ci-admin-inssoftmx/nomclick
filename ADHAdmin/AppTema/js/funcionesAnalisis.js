var globalReporteExcel = false;
var globalDdlValores = document.getElementById('ddlValores');
var globalDdlClasificacion = document.getElementById('ddlClasificacion');
var globalPanelDiagnostico = document.getElementById('panelDiagnostico');
var globalBtnAceptar = document.getElementById('btnAceptarAnalisis');
var globalTotalParametros = 0;
var globalContador = 0;
var globalLblEmpresaFiltro = document.getElementById("lblEmpresaFiltro");
var globalLblSubEmpresaFiltro = document.getElementById("lblSubEmpresaFiltro");



/**
* Carga las funciones en el ready.
*/
function cargarFuncionesAnalisis() {
    controlarTipoAcceso();
    doAjax.filtrosPredeterminados();
    fn_IniciaTablaDiagnostico();
    
}


function controlarTipoAcceso() {
    doAjax.call(settings = {
        url: 'Servicios/ServiceUsuarios.asmx/obtenerTipoAccesoSesion'
    },
    params = {},
    function success(response) {
        var tipoAcceso = response.d;
        if (tipoAcceso == 'Staff' && globalEsInstanciaSindicato) {
            globalLblEmpresaFiltro.innerHTML = '*Empresa corporativo:';
            globalLblSubEmpresaFiltro.innerHTML = 'Empresa:';
        }
    },
    function complete(response) { },
    showLoading = false);
}

/**
* Obtiene las opciones disponibles para el campo "Valores".
*/
function obtenerOpcionesValores() {
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    var idCentroDeTrabajo = globalDdlCentroDeTrabajo.value;

    if (idEmpresa > 0 && idCentroDeTrabajo > 0) {
        doAjax.call(settings = {
            url: 'Servicios/ServiceAnalisis.asmx/obtenerOpcionesValores'
        },
        params = { idEmpresa: idEmpresa, idCentroDeTrabajo: idCentroDeTrabajo },
        function success(response) {
            limpiarCombos(globalDdlValores.id);

            if (response.d.length > 0) {
                let i = 0;
                response.d.forEach(function (element) {
                    globalDdlValores.options[(i += 1)] = new Option(element.valor, element.clave);
                });
            } else {
                globalDdlValores.value = 0;
            }
        },
        function complete(response) {
            panelGeneralSeleccionarFiltros('valor');
        },
        showLoading = true);
    }
}

/**
* Obtiene las opciones disponibles para el campo "Clasificacion" con base 
* a la opcion seleccionada en el campo "Valores".
*/
function obtenerOpcionesClasificacion(valor) {
    if (valor > 0) {
        doAjax.call(settings = {
            url: 'Servicios/ServiceAnalisis.asmx/obtenerOpcionesClasificacion'
        },
        params = { valor: valor },
        function success(response) {
            limpiarCombos(globalDdlClasificacion.id);

            if (response.d.length > 0) {
                var i = 0;
                response.d.forEach(function (element) {
                    globalDdlClasificacion.options[(i += 1)] = new Option(element.valor, element.clave);
                });
            } else {
                globalDdlClasificacion.value = 0;
            }
        },
        function complete(response) {
            panelGeneralSeleccionarFiltros('clasificacion');
        },
        showLoading = true);
    }
}

/**
* Permite obtiener el conjunto de empleados con un 
* diagnostico con base a los filtros seleccionados.
*/
function obtenerEmpleadosDiagnostico() {
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    var idCentroDeTrabajo = globalDdlCentroDeTrabajo.value;
    var valor = globalDdlValores.value;

    if (idEmpresa > 0 && idCentroDeTrabajo > 0 && valor > 0) {
        var clasificacion = globalDdlClasificacion.value;

        doAjax.call(settings = {
            url: 'Servicios/ServiceAnalisis.asmx/obtenerEmpleadosDiagnostico'
        },
        params = {
            idEmpresa: idEmpresa, idCentroDeTrabajo: idCentroDeTrabajo,
            valor: valor, clasificacion: clasificacion
        },
        function success(response) {
            dataTableDiagnostico(response);
        },
        function complete(response) { },
        showLoading = true);
    }
}

/**
* Permite mostrar u ocultar los registros en la tabla de resultados.
*/
function dataTableDiagnostico(data) {
    var tabla = $('#tablaDiagnostico').dataTable();
    tabla.fnClearTable();

    var hayRegistros = data.d.length > 0;

    if (hayRegistros) {
        data.d.forEach(function (element) {
            tabla.fnAddData([
                element.empleado.IdEmpleado,
                element.empleado.noColaborador,
                element.empleado.NombreCompleto,
                dataTableCambiarColorTexto(element.diagnostico),
                '',
                ''
            ]);
        });
    }

    globalReporteExcel = hayRegistros;
    ocultarResultados(false);
}

/**
* Permite cambiar el color del texto de registros del datatable.
*/
function dataTableCambiarColorTexto(texto) {
    if (texto.toUpperCase() == 'CONTROL') {
        texto = '<font color="red">' + texto + '</font>';
    }

    return texto;
}

/**
* Permite generar y desgargar el reporte de diagnostico
* con base a los filtros seleccionados.
*/
function exportarReporteDiagnostico(formatoReporte) {
    /*var tipoReporte = 1;
    var idEmpresa = obtenerIdentificadorEmpresa();
    var idCentroDeTrabajo = globalDdlCentroDeTrabajo.value;
    var valor = globalDdlValores.value;

    if (validarCamposObligatorios()) {
        var clasificacion = globalDdlClasificacion.value;

        if (globalReporteExcel) {
            window.open('WfReportesAnalisis.aspx?tipoReporte=' + tipoReporte
            + '&formatoReporte=' + formatoReporte + '&idEmpresa=' + idEmpresa
            + '&idCentroDeTrabajo=' + idCentroDeTrabajo + '&valor=' + valor
            + '&clasificacion=' + clasificacion);
        } else {
            muestraMensajeGeneralSinBoton('Ningún dato disponible para el reporte.');
        }
    } */

    var tipoReporte = 1;
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    var idCentroDeTrabajo = globalDdlCentroDeTrabajo.value;

    if (idEmpresa <= 0) {
        muestraMensajeGeneralSinBoton('Por favor seleccione una empresa. ');
    } else if (idCentroDeTrabajo <= 0) {
        muestraMensajeGeneralSinBoton('Por favor seleccione un centro de trabajo. ');
    } else {
        window.open('WfReportesIdentificacion.aspx?tipoReporte=' + tipoReporte
            + '&formatoReporte=' + formatoReporte + '&idEmpresa=' + idEmpresa
            + '&idCentroDeTrabajo=' + idCentroDeTrabajo
            + '&modulo=analisis');
    }
}

/**
* Permite manipular la visibilidad del panel de resultados.
*/
function ocultarResultados(ocultar) {
    if (ocultar) {
        globalPanelDiagnostico.style.display = 'none';
    } else {
        globalPanelDiagnostico.style.display = 'block';
    }
}

/**
* Valida que los campos obligatorios tengan un valor valido.
*/
function validarCamposObligatorios() {
    var continuar = false;

    if (globalDdlEmpresa.value <= 0) {
        muestraMensajeGeneral('Es necesario seleccionar un empresa. ', globalBtnAceptar.disabled);
    } else if (globalDdlCentroDeTrabajo.value <= 0) {
        muestraMensajeGeneral('Es necesario seleccionar un centro de trabajo. ', globalBtnAceptar.disabled);
    } else if (globalDdlValores.value <= 0) {
        muestraMensajeGeneral('Es necesario seleccionar un valor. ', globalBtnAceptar.disabled);
    } else {
        continuar = true;
    }

    return continuar;
}

/**
* Autoseleccion de filtro de valor y clasificacion para cargar los registros
* en Control o Prevencion.
*/
function panelGeneralSeleccionarFiltros(tipo) {
    var parametros = getUrlVars();
    globalTotalParametros = Object.keys(parametros).length;

    if (globalTotalParametros > 1) {
        if (globalContador < 2) {
            switch (tipo) {
                case 'valor':
                    if (parametros['valor'] != null) {
                        var valor = parametros['valor'];

                        if (valor !== undefined && valor != null && valor.toString().trim() != '') {
                            globalDdlValores.value = valor;
                            globalDdlValores.onchange();
                        }
                    }
                    break;
                case 'clasificacion':
                    if (parametros['clasificacion'] != null) {
                        var clasificacion = parametros['clasificacion'];

                        if (clasificacion !== undefined && clasificacion != null && clasificacion.toString().trim() != '') {
                            globalDdlClasificacion.value = clasificacion;
                            globalDdlClasificacion.onchange();
                        }
                    }
                    break;
            }
        }

        globalContador += 1;
    }
}

/**
* Objeto con funciones onchage por campo.
*/
var analisisOnChange = {
    empresa: function () {
        doAjax.filtroSubempresa();

        limpiarCombos(globalDdlValores.id);
        limpiarCombos(globalDdlClasificacion.id);
        limpiarCombos(globalDdlCentroDeTrabajo.id);
        ocultarResultados(true);
    },
    subempresa: function () {
        doAjax.filtoCentroDeTrabajo();

        limpiarCombos(globalDdlValores.id);
        limpiarCombos(globalDdlClasificacion.id);
        ocultarResultados(true);
    },
    centroDeTrabajo: function () {
        limpiarCombos(globalDdlValores.id);
        limpiarCombos(globalDdlClasificacion.id);
        ocultarResultados(true);
        obtenerOpcionesValores();
    },
    valores: function () {
        limpiarCombos(globalDdlClasificacion.id);
        ocultarResultados(true);
        obtenerOpcionesClasificacion(globalDdlValores.value);

        if (globalTotalParametros == 1 && globalContador == 0 ||
            globalTotalParametros > 1 && globalContador >= 1) {
            obtenerEmpleadosDiagnostico();
        }
    },
    clasificacion: function () {
        ocultarResultados(true);
        obtenerEmpleadosDiagnostico();
    }
}