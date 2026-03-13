var globalLblEmpresa = document.getElementById("lblEmpresa");
var globalLblSubEmpresa = document.getElementById("lblSubEmpresa");

var globalImgExcelPlantilla = document.getElementById('imgExcelPlantilla');

var globalPnlProcesarArchivo = document.getElementById('pnlProcesarArchivo');
var globalPnlSeleccionarArchivo = document.getElementById('pnlSeleccionarArchivo');
var globalPnlResultadoValidacion = document.getElementById('pnlResultadoValidacion');
var globalPnlResultadoCarga = document.getElementById('pnlResultadoCarga');

var globalLblSeleccionarArchivo = document.getElementById('lblSeleccionarArchivo');
var globalBtnSeleccionarArchivo = document.getElementById('btnSeleccionarArchivo');

var globalLblRegistrosLeidosAlta = document.getElementById('lblRegistrosLeidosAlta');
var globalLblRegistrosIncorrectosAlta = document.getElementById('lblRegistrosIncorrectosAlta');
var globalLblRegistrosCorrectosAlta = document.getElementById('lblRegistrosCorrectosAlta');
var globalLblHoraInicioAlta = document.getElementById('lblHoraInicioAlta');
var globalLblHoraFinAlta = document.getElementById('lblHoraFinAlta');
var globalLblTiempoTotalAlta = document.getElementById('lblTiempoTotalAlta');
var globalLblFechaAlta = document.getElementById('lblFechaAlta');
var globalPnlDescargarErroresAlta = document.getElementById('pnlDescargarErroresAlta');

var globalLblRegistrosLeidosBaja = document.getElementById('lblRegistrosLeidosBaja');
var globalLblRegistrosIncorrectosBaja = document.getElementById('lblRegistrosIncorrectosBaja');
var globalLblRegistrosCorrectosBaja = document.getElementById('lblRegistrosCorrectosBaja');
var globalLblHoraInicioBaja = document.getElementById('lblHoraInicioBaja');
var globalLblHoraFinBaja = document.getElementById('lblHoraFinBaja');
var globalLblTiempoTotalBaja = document.getElementById('lblTiempoTotalBaja');
var globalLblFechaBaja = document.getElementById('lblFechaBaja');

var globalLblRegistrosLeidosCambio = document.getElementById('lblRegistrosLeidosCambio');
var globalLblRegistrosIncorrectosCambio = document.getElementById('lblRegistrosIncorrectosCambio');
var globalLblRegistrosCorrectosCambio = document.getElementById('lblRegistrosCorrectosCambio');
var globalLblHoraInicioCambio = document.getElementById('lblHoraInicioCambio');
var globalLblHoraFinCambio = document.getElementById('lblHoraFinCambio');
var globalLblTiempoTotalCambio = document.getElementById('lblTiempoTotalCambio');
var globalLblFechaCambio = document.getElementById('lblFechaCambio');

var globalBtnCancelar = document.getElementById('btnCancelar');
var globalBtnValidar = document.getElementById('btnValidar');
var globalBtnConfirmar = document.getElementById('btnConfirmar');
var globalBtnOtraCarga = document.getElementById('btnOtraCarga');

var globalPnlMensajeConfirmarCarga = document.getElementById('pnlMensajeConfirmarCarga');
var globalTextoConfirmar = document.getElementById('textoConfirmarCarga');
var globalPnlMensajeConfirmarInvitacion = document.getElementById('pnlMensajeConfirmarInvitacion');

var globalPnlDuplicados = document.getElementById('pnlDuplicados');
var globalBtnProcesar = document.getElementById('btnProcesar');

var globalDuplicadoProceso1 = document.getElementById('proceso1');

var globalLblRegistrosBaja = document.getElementById('lblRegistrosBaja');
var globalLblRegistrosActualizados = document.getElementById('lblRegistrosActualizados');
var globalLblRegistrosCreados = document.getElementById('lblRegistrosCreados');
var globalLblRegistrosNoProcesados = document.getElementById('lblRegistrosNoProcesados');
var globalPnlDescargarUsuariosAcceso = document.getElementById('pnlDescargarUsuariosAcceso');

var globalLblEmpresaAlta = document.getElementById('lblEmpresaAlta');
var globalLblSubEmpresaAlta = document.getElementById('lblSubEmpresaAlta');

var globalLimiteBytesPorArchivo = 0;
var globalExtensionesValidas = "";
var archivoCargaMasiva;

/**
* Carga las funciones en el ready.
*/
function cargarFuncionesCargaMasiva() {
    doAjax.filtrosPredeterminados();

    obtenerConfiguracionesGeneralesCargaMasiva();

    fn_IniciaTablaDuplicados();

    if (globalEsInstanciaSindicato) {
        globalLblEmpresaAlta.innerHTML = '*Empresa corporativo:';
        globalLblSubEmpresaAlta.innerHTML = 'Empresa:';
    }
}

/**
* Permite descarga la plantilla de carga masiva.
*/
function exportarPlantilla() {
    globalImgExcelPlantilla.href = 'AppTema/plantillas/ADHe035-CargaMasiva{corp}.xlsx'.replace('{corp}', globalEsInstanciaSindicato ? 'Corp' : '');

    var fecha = new Date();

    Date.prototype.ddmmyyhsms = function () {
        var mm = this.getMonth() + 1;
        var dd = this.getDate();
        var hs = this.getHours();
        var ms = this.getMinutes();

        return [
             (dd > 9 ? '' : '0') + dd,
             (mm > 9 ? '' : '0') + mm,
             this.getFullYear(), hs, ms

        ].join('');
    };

    var nombrePlantilla = 'ADHe035-Formato para Carga de Trabajadores {fecha}.xlsx';

    globalImgExcelPlantilla.download = nombrePlantilla.replace('{fecha}', fecha.ddmmyyhsms());
}

/**
* Recupera las configuraciones de extensiones
* permitidas para cargar un archivo y el tamaño máximo del archivo.
*/
function obtenerConfiguracionesGeneralesCargaMasiva() {
    doAjax.call(settings = {
        url: 'Servicios/ServiceNom035.asmx/obtenerConfiguracionesGenerales'
    },
    params = { seccionName: 'CARGA_MASIVA', variable: '' },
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

/**
* Permite la carga del archivo y
* se almacena en una variable global codificado en base64.
*/
function seleccionarArchivoCargaMasiva() {
    var file = globalBtnSeleccionarArchivo.files[0];
    var reader = new FileReader();

    if (!(new RegExp("(" + globalExtensionesValidas + ")$", "i").test(globalBtnSeleccionarArchivo.value))) {//Validacion de la extension.
        $("#" + globalLblSeleccionarArchivo.id).html("Seleccionar archivo").css("font-weight", "");
        document.getElementById(globalBtnSeleccionarArchivo.id).value = "";
        document.getElementById(globalBtnSeleccionarArchivo.id).src = "";
        muestraMensajeGeneral("El formato del archivo debe ser: </br>" + globalExtensionesValidas.replace(/\|/g, ', ').replace(/\./g, ''), globalBtnValidar.disabled);
    } else if (file.size > globalLimiteBytesPorArchivo) {//validacion del tamaño del archivo.
        $("#" + globalLblSeleccionarArchivo.id).html("Seleccionar archivo").css("font-weight", "");
        document.getElementById(globalBtnSeleccionarArchivo.id).value = "";
        document.getElementById(globalBtnSeleccionarArchivo.id).src = "";
        muestraMensajeGeneral("El archivo no debe ser mayor a " + formatFileSize(globalLimiteBytesPorArchivo), globalBtnValidar.disabled);
    } else {
        reader.onloadend = function () {
            var base64 = reader.result.split(",");
            archivoCargaMasiva = base64[1];

            verificarEstructuraArchivo(archivoCargaMasiva);
        }
        reader.readAsDataURL(file);

        $("#" + globalLblSeleccionarArchivo.id).html(file.name).css("font-weight", "bold");
    }
}

function verificarEstructuraArchivo(archivo) {
    if (archivo.length > 0) {
        doAjax.call(settings = {
            url: 'Servicios/ServiceCargaMasiva.asmx/verificarArchivo'
        },
        params = { archivoCargaMasiva: archivo },
        function success(response) {
            if (!response.d) {
                $("#" + globalLblSeleccionarArchivo.id).html("Seleccionar archivo").css("font-weight", "");
                globalBtnSeleccionarArchivo.value = '';
                globalBtnSeleccionarArchivo.src = '';
                globalLblSeleccionarArchivo.innerHTML = '';
                archivoCargaMasiva = '';

                controlarModalArchivos.reiniciarContenedorModales();

                muestraMensajeGeneral('El archivo no corresponde a la plantilla del sistema.', globalBtnValidar.disabled);
            }
        },
        function complete(response) { },
        showLoading = true);
    }
}

/**
* Valida que los campos que son requeridos contengan informacion.
*/
function validarCamposRequeridos() {
    var respuesta = false;

    if (globalDdlEmpresa.value == 0) {
        muestraMensajeGeneral("Es necesario seleccionar una empresa.", globalBtnValidar.disabled);
    } else if (globalBtnSeleccionarArchivo.files.length == 0) {
        muestraMensajeGeneral("Es necesario seleccionar un archivo.", globalBtnValidar.disabled);
    } else {
        respuesta = true;
    }

    return respuesta;
}

/**
* Limoia los campos del formulario de seleccion y 
* validacion del archivo de carga masiva.
*/
function limpiarFormularioCargaMasiva() {
    globalPnlSeleccionarArchivo.style.display = 'block';
    globalBtnCancelar.style.display = 'block';
    globalBtnValidar.style.display = 'block';
    globalPnlResultadoValidacion.style.display = 'none';
    globalBtnConfirmar.disabled = false;
    globalBtnConfirmar.style.display = 'none';

    globalLblRegistrosLeidosAlta.innerHTML = '';
    globalLblRegistrosIncorrectosAlta.innerHTML = '';
    globalLblRegistrosCorrectosAlta.innerHTML = '';
    globalLblHoraInicioAlta.innerHTML = '';
    globalLblHoraFinAlta.innerHTML = '';
    globalLblTiempoTotalAlta.innerHTML = '';
    globalLblFechaAlta.innerHTML = '';

    globalLblRegistrosLeidosBaja.innerHTML = '';
    globalLblRegistrosIncorrectosBaja.innerHTML = '';
    globalLblRegistrosCorrectosBaja.innerHTML = '';
    globalLblHoraInicioBaja.innerHTML = '';
    globalLblHoraFinBaja.innerHTML = '';
    globalLblTiempoTotalBaja.innerHTML = '';
    globalLblFechaBaja.innerHTML = '';

    globalLblRegistrosLeidosCambio.innerHTML = '';
    globalLblRegistrosIncorrectosCambio.innerHTML = '';
    globalLblRegistrosCorrectosCambio.innerHTML = '';
    globalLblHoraInicioCambio.innerHTML = '';
    globalLblHoraFinCambio.innerHTML = '';
    globalLblTiempoTotalCambio.innerHTML = '';
    globalLblFechaCambio.innerHTML = '';

    globalPnlDescargarErroresAlta.setAttribute('style', 'display: none !important');
    globalPnlDescargarUsuariosAcceso.setAttribute('style', 'display: none !important');

    globalBtnSeleccionarArchivo.value = '';
    globalBtnSeleccionarArchivo.src = '';
    globalLblSeleccionarArchivo.innerHTML = '';
    archivoCargaMasiva = '';

    controlarModalArchivos.reiniciarContenedorModales();
}

/**
* Permite transferir el archivo de carga masiva y procesar el mismo.
*/
function validarArchivoCargaMasiva() {
    if (validarCamposRequeridos()) {
        var idEmpresa = doAjax.obtenerIdentificadorEmpresa();

        doAjax.call(settings = {
            url: 'Servicios/ServiceCargaMasiva.asmx/validarArchivoCargaMasiva'
        },
        params = { idEmpresa: idEmpresa },
        function success(response) {
            mostrarResultadoValidacion(response.d);
        },
        function complete(response) { },
        showLoading = true);
    }
}

/**
* Permite mostrar el resultado de la validacion del archivo de carga masiva.
*/
function mostrarResultadoValidacion(resultado) {
    if (resultado != null && resultado.respuestaA != null && resultado.respuestaB != null && resultado.respuestaC != null) {
        resultadoA = resultado.respuestaA;
        resultadoB = resultado.respuestaB;
        resultadoC = resultado.respuestaC;

        globalPnlSeleccionarArchivo.style.display = 'none';
        globalBtnValidar.style.display = 'none';
        globalPnlResultadoValidacion.style.display = 'block';
        globalBtnConfirmar.style.display = 'block';

        globalLblRegistrosLeidosAlta.innerHTML = (resultadoA.registrosLeidos > 0 ? resultadoA.registrosLeidos : '-');
        globalLblRegistrosIncorrectosAlta.innerHTML = (resultadoA.registrosIncorrectos > 0 ? resultadoA.registrosIncorrectos : '-');
        globalLblRegistrosCorrectosAlta.innerHTML = (resultadoA.registrosCorrectos > 0 ? resultadoA.registrosCorrectos : '-');
        globalLblHoraInicioAlta.innerHTML = resultadoA.horaInicio;
        globalLblHoraFinAlta.innerHTML = resultadoA.horaFin;
        globalLblTiempoTotalAlta.innerHTML = resultadoA.tiempoTotal;
        globalLblFechaAlta.innerHTML = resultadoA.fecha;

        if (resultadoA.registrosIncorrectos > 0) {
            globalPnlDescargarErroresAlta.style.display = 'block';
        }

        globalLblRegistrosLeidosBaja.innerHTML = (resultadoB.registrosLeidos > 0 ? resultadoB.registrosLeidos : '-');
        globalLblRegistrosIncorrectosBaja.innerHTML = (resultadoB.registrosIncorrectos > 0 ? resultadoB.registrosIncorrectos : '-');
        globalLblRegistrosCorrectosBaja.innerHTML = (resultadoB.registrosCorrectos > 0 ? resultadoB.registrosCorrectos : '-');
        globalLblHoraInicioBaja.innerHTML = resultadoB.horaInicio;
        globalLblHoraFinBaja.innerHTML = resultadoB.horaFin;
        globalLblTiempoTotalBaja.innerHTML = resultadoB.tiempoTotal;
        globalLblFechaBaja.innerHTML = resultadoB.fecha;

        globalLblRegistrosLeidosCambio.innerHTML = (resultadoC.registrosLeidos > 0 ? resultadoC.registrosLeidos : '-');
        globalLblRegistrosIncorrectosCambio.innerHTML = (resultadoC.registrosIncorrectos > 0 ? resultadoC.registrosIncorrectos : '-');
        globalLblRegistrosCorrectosCambio.innerHTML = (resultadoC.registrosCorrectos > 0 ? resultadoC.registrosCorrectos : '-');
        globalLblHoraInicioCambio.innerHTML = resultadoC.horaInicio;
        globalLblHoraFinCambio.innerHTML = resultadoC.horaFin;
        globalLblTiempoTotalCambio.innerHTML = resultadoC.tiempoTotal;
        globalLblFechaCambio.innerHTML = resultadoC.fecha;

        if (resultadoA.registrosCorrectos <= 0 && resultadoB.registrosCorrectos <= 0 && resultadoC.registrosCorrectos <= 0) {
            globalBtnConfirmar.disabled = true;
        }
    }
}

/**
* Permite confimar la carga y validar las licencias 
* disponibles contra los registros correctos.
*/
function confirmarCargaMasiva() {
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    var registrosCorrectosA = 0;

    try {
        registrosCorrectosA = parseInt(globalLblRegistrosCorrectosAlta.innerHTML);
    } catch (error) { }

    doAjax.call(settings = {
        url: 'Servicios/ServiceCargaMasiva.asmx/obtenerLicenciasDisponibles'
    },
    params = { idEmpresa: idEmpresa },
    function success(response) {
        var licenciasDisponibles = response.d;

        if (registrosCorrectosA > 0 && registrosCorrectosA > licenciasDisponibles) {
            mostrarMensajeConfirmacionCarga('<p> Se ha encontrado que existen ' + licenciasDisponibles + ' licencias disponibles y hay ' + registrosCorrectosA +
                ' Trabajadores en el archivo, por lo tanto no alcanza su plan contratado para incluirlos a todos,</p> <p class="text-muted"> ¿Confirmar' +
                ' la carga hasta donde alcancen las licencias o desea esperar hasta contratar más licencias? </p>', globalBtnConfirmar.disabled);
        } else if (registrosCorrectosA > 0) {
            mostrarMensajeConfirmacionCarga('¿Está seguro de querer confirmar la carga de ' + registrosCorrectosA + '?');
        } else {
            mostrarMensajeConfirmacionCarga('¿Está seguro de querer confirmar la carga?');
        }
    },
    function complete(response) { },
    showLoading = true);
}

/**
* Procesa los registros correctos para almacenarlos.
*/
function guardarRegistrosCargaMasiva(enviarCorreo) {
    var registrosCorrectosA = 0;

    try {
        registrosCorrectosA = parseInt(globalLblRegistrosCorrectosAlta.innerHTML);
    } catch (error) { }


    if (registrosCorrectosA > 0 || resultadoB.registrosCorrectos > 0 || resultadoC.registrosCorrectos > 0) {
        doAjax.call(settings = {
            url: 'Servicios/ServiceCargaMasiva.asmx/guardarRegistrosCargaMasiva'
        },
        params = { enviarCorreo: enviarCorreo },
        function success(response) {
            limpiarFormularioCargaMasiva();

            if (response.d != null) {
                var registrosDuplicados = response.d.registrosDuplicadosProcesados;

                if (registrosDuplicados.length > 0) {
                    manipularRegistrosDuplicados(registrosDuplicados);
                } else {
                    mostrarResultadoCarga(response.d);

                    muestraMensajeGeneralSinBoton('El proceso de carga ha finalizado.');
                }
            }
        },
        function complete(response) { },
        showLoading = true);
    }
}

/**
* De los registros encontrados como duplicados son 
* mostrados en una tabla para su validacion.
*/
function manipularRegistrosDuplicados(registrosDuplicados) {
    if (registrosDuplicados != null && registrosDuplicados.length > 0) {
        var duplicados = [];

        for (var i = 0; i < registrosDuplicados.length; i++) {
            registrosDuplicados[i].empleadoExistente.usuario = 'Actual';
            duplicados.push(registrosDuplicados[i].empleadoExistente);

            if (registrosDuplicados[i].empleadosDuplicados != null && registrosDuplicados[i].empleadosDuplicados.length > 0) {
                for (var x = 0; x < registrosDuplicados[i].empleadosDuplicados.length; x++) {
                    registrosDuplicados[i].empleadosDuplicados[x].usuario = 'Nuevo';
                    duplicados.push(registrosDuplicados[i].empleadosDuplicados[x]);
                }
            }
        }

        dataTableDuplicados(duplicados);
    }
}

/**
* Permite mostrar u ocultar los registros en la tabla de resultados.
*/
function dataTableDuplicados(duplicados) {
    globalPnlProcesarArchivo.style.display = 'none';
    globalBtnCancelar.style.display = 'none';
    globalBtnValidar.style.display = 'none';
    globalBtnConfirmar.style.display = 'none';
    globalPnlDuplicados.style.display = 'block';
    globalBtnProcesar.style.display = 'block';

    var tabla = $('#tablaDuplicados').dataTable();
    tabla.fnClearTable();

    if (duplicados.length > 0) {
        duplicados.forEach(function (element) {
            tabla.fnAddData([
                        element.IdEmpleado,
                        element.noColaborador,
                        element.NombreCompleto,
                        element.FechaNacimiento,
                        element.RFC,
                        element.CURP,
                        element.usuario
            ]);
        });
    }
}

/**
* Limpia el formulario de los registros duplicados.
*/
function limpiarFormularioDuplicadosCargaMasiva() {
    globalPnlProcesarArchivo.style.display = 'block';
    globalPnlDuplicados.style.display = 'none';
    globalBtnProcesar.style.display = 'none';

    $('#tablaDuplicados').dataTable().fnClearTable()
    globalDuplicadoProceso1.checked = true;
}

/**
* Procesa los registros duplicados con base a la opcion 
* seleccionada.
*/
function guardarRegistrosDuplicadosCargaMasiva() {
    var tipoProceso = $('input:radio[name="radioDuplicados"]:checked').val();

    if (tipoProceso > 0) {
        doAjax.call(settings = {
            url: 'Servicios/ServiceCargaMasiva.asmx/guardarRegistrosDuplicadosCargaMasiva'
        },
        params = { tipoProceso: tipoProceso },
        function success(response) {
            if (response.d != null) {
                limpiarFormularioDuplicadosCargaMasiva();

                mostrarResultadoCarga(response.d);

                muestraMensajeGeneralSinBoton('El proceso de carga ha finalizado.');
            }
        },
        function complete(response) { },
        showLoading = true);
    }
}

/**
* Muestra el resultado final de la carga masiva.
*/
function mostrarResultadoCarga(resultado) {
    if (resultado != null) {
        globalPnlSeleccionarArchivo.style.display = 'none';
        globalBtnCancelar.style.display = 'none';
        globalBtnValidar.style.display = 'none';
        globalPnlResultadoCarga.style.display = 'block';
        globalBtnOtraCarga.style.display = 'block';

        globalLblRegistrosBaja.innerHTML = (resultado.registrosBaja > 0 ? resultado.registrosBaja : '-');
        globalLblRegistrosActualizados.innerHTML = (resultado.registrosActualizados > 0 ? resultado.registrosActualizados : '-');
        globalLblRegistrosCreados.innerHTML = (resultado.registrosCreados > 0 ? resultado.registrosCreados : '-');
        globalLblRegistrosNoProcesados.innerHTML = (resultado.registrosNoProcesados > 0 ? resultado.registrosNoProcesados : '-');

        if (resultado.totalUsuariosAcceso > 0) {
            globalPnlDescargarUsuariosAcceso.style.display = 'block';
        }
    }
}

/**
* Permite generar y desgargar el reporte de errores o usuarios de acceso.
*/
function exportarReporteCargaMasiva(tipoReporte) {
    var totalRegistros = 0;

    try {
        switch (tipoReporte) {
            case 1:
                totalRegistros = parseInt(globalLblRegistrosIncorrectosAlta.innerHTML);
                break;
            case 2:
                totalRegistros = parseInt(globalLblRegistrosCreados.innerHTML);
                break;
        }
    } catch (error) { }

    if (totalRegistros > 0) {
        window.open('WfReportesCargaMasiva.aspx?tipoReporte=' + tipoReporte);
    } else {
        muestraMensajeGeneralSinBoton('Ningún dato disponible para el reporte.');
    }
}

/**
* Permite limpiar los formularios y retornar a la seleccion
* de un nuevo archivo de carga.
*/
function otraCargaMasiva() {
    limpiarFormularioDuplicadosCargaMasiva();
    limpiarFormularioCargaMasiva();

    globalPnlResultadoCarga.style.display = 'none';
    globalBtnOtraCarga.style.display = 'none';
}

/**
* Muestra el mensaje de confirmacion.
*/
function mostrarMensajeConfirmacionCarga(texto) {
    globalTextoConfirmar.innerHTML = texto;
    globalPnlMensajeConfirmarCarga.style.display = 'block';
}

/**
* Oculta el mensaje de confirmacion.
*/
function ocultarMensajeConfirmacionCarga() {
    globalTextoConfirmar.innerHTML = '';
    globalPnlMensajeConfirmarCarga.style.display = 'none';
}

/**
* Muestra el mensaje de confirmacion de los correos de bienvenida.
*/
function mostrarMensajeConfirmacionInvitacion() {
    var registrosCorrectosA = 0;

    try {
        registrosCorrectosA = parseInt(globalLblRegistrosCorrectosAlta.innerHTML);
    } catch (error) { }


    if (registrosCorrectosA > 0) {
        globalPnlMensajeConfirmarInvitacion.style.display = 'block';
    } else {
        guardarRegistrosCargaMasiva(false);
    }
}

/**
* Oculta el mensaje de confirmacion de los correos de bienvenida.
*/
function ocultarMensajeConfirmacionInvitacion() {
    globalPnlMensajeConfirmarInvitacion.style.display = 'none';
}

function controlarCargaDeArchivos(tipoDoc) {
    switch (tipoDoc) {
        case 1: //Archivo de carga masiva
            controlarModalArchivos.cargarModal({
                identificador: 'cargaMasiva',
                titulo: 'Adjuntar archivo',
                seleccionar: {
                    extensionesPermitidas: globalExtensionesValidas,
                    tamanioMaximo: globalLimiteBytesPorArchivo,
                    archivosPrecargados: function (archivoAnteriorNombre, archivoAnteriorEliminado, archivos) {
                        if (archivos !== undefined && archivos.files.length > 0) {
                            var archivo = archivos.files[0];

                            globalBtnSeleccionarArchivo.files = archivos.files;
                            globalLblSeleccionarArchivo.innerHTML = archivo.name;

                            var reader = new FileReader();
                            reader.onloadend = function () {
                                var base64 = reader.result.split(",");
                                archivoCargaMasiva = base64[1];

                                verificarEstructuraArchivo(archivoCargaMasiva);
                            }
                            reader.readAsDataURL(archivo);
                        } else if (archivoAnteriorEliminado.value == -1) {
                            globalBtnSeleccionarArchivo.value = '';
                            globalBtnSeleccionarArchivo.src = '';
                            globalLblSeleccionarArchivo.innerHTML = '';
                            archivoCargaMasiva = '';
                        }
                    }
                },
                cerrar: function () { }
            });
            break;
        default:
            break;
    }
}


/**
* Objeto con funciones onchage por campo.
*/
var cargaMasivaOnChange = {
    empresa: function () {
        doAjax.filtroSubempresa({ idEmpresaPadre: globalDdlEmpresa.value }, function () { });

        otraCargaMasiva();
    },
    subempresa: function () {
        otraCargaMasiva();
    },
    centroDeTrabajo: function () {

    }
}