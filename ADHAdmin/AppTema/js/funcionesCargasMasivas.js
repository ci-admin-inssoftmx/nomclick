var globalImgExcelPlantilla = document.getElementById('imgExcelPlantilla');
var globalDdlTipoCarga = document.getElementById('ddlTipoCarga');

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

var globalBtnCancelar = document.getElementById('btnCancelar');
var globalBtnValidar = document.getElementById('btnValidar');
var globalBtnConfirmar = document.getElementById('btnConfirmar');
var globalBtnOtraCarga = document.getElementById('btnOtraCarga');

var globalPnlMensajeConfirmarCarga = document.getElementById('pnlMensajeConfirmarCarga');
var globalTextoConfirmar = document.getElementById('textoConfirmarCarga');
var globalNotaConfirmar = document.getElementById('notaConfirmarCarga');

var globalPnlDuplicados = document.getElementById('pnlDuplicados');
var globalTextoUnionGenero = document.querySelectorAll('.textoUnionGenero');
var globalTextoTipoCarga = document.querySelectorAll('.textoTipoCarga');
var globalBtnProcesar = document.getElementById('btnProcesar');

var globalDuplicadoProceso1 = document.getElementById('proceso1');

var globalLblRegistrosActualizados = document.getElementById('lblRegistrosActualizados');
var globalLblRegistrosCreados = document.getElementById('lblRegistrosCreados');
var globalLblRegistrosNoProcesados = document.getElementById('lblRegistrosNoProcesados');

var globalLimiteBytesPorArchivo = 0;
var globalExtensionesValidas = "";
var archivoCargaMasiva;
var globalEndpoint;
var globalDescTipoCarga;

/**
* Carga las funciones en el ready.
*/
function cargarFuncionesCargasMasivas() {
    obtenerConfiguracionesGeneralesCargaMasiva();
    obtenerTiposCargas();
}

/**
* Obtiene los tipos de cargas masivas.
*/
function obtenerTiposCargas() {
    doAjax.call(settings = {
        url: 'Servicios/ServiceCargaMasivaCT.asmx/obtenerTiposCargas'
    },
    params = {},
    function success(response) {
        limpiarCombos(globalDdlTipoCarga.id);

        if (response.d.length > 0) {
            let i = 0;
            response.d.forEach(function (element) {
                globalDdlTipoCarga.options[(i += 1)] = new Option(element.valor, element.clave);
            });
        }
    },
    function complete(response) { },
    showLoading = true);
}

/**
* Permite descarga la plantilla de carga masiva.
*/
function exportarPlantilla() {
    let tipoCarga = globalDdlTipoCarga.value;

    if (tipoCarga == 0) {
        muestraMensajeGeneral("Es necesario seleccionar el tipo de carga.", globalBtnValidar.disabled);
    } else {
        let nombreTipoCarga = tipoCarga == 1 ? 'Empresas.xlsx' : 'CT.xlsx';

        let fecha = new Date();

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

        let nombrePlantilla = 'ADHe035-Formato para Carga de {tipoCarga} {fecha}.xlsx'.replace('{tipoCarga}', globalDescTipoCarga);

        globalImgExcelPlantilla.href = 'AppTema/plantillas/ADHe035-CargaMasiva' + nombreTipoCarga;
        globalImgExcelPlantilla.download = nombrePlantilla.replace('{fecha}', fecha.ddmmyyhsms());
    }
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
* Permite transferir el archivo de carga masiva y valudar la estructura del mismo.
*/
function verificarEstructuraArchivo(archivo) {
    let tipoCarga = globalDdlTipoCarga.value;

    if (archivo.length > 0) {
        doAjax.call(settings = {
            url: 'Servicios/{endpoint}.asmx/verificarArchivo'.replace('{endpoint}', globalEndpoint)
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
        function complete(response) {
            if (response.status == 500) {
                limpiarFormularioCargaMasiva();
            }
        },
        showLoading = true);
    }
}

/**
* Valida que los campos que son requeridos contengan informacion.
*/
function validarCamposRequeridos() {
    var respuesta = false;

    if (globalDdlTipoCarga.value == 0) {
        muestraMensajeGeneral("Es necesario seleccionar el tipo de carga.", globalBtnValidar.disabled);
    } else if (globalBtnSeleccionarArchivo.files.length == 0) {
        muestraMensajeGeneral("Es necesario seleccionar un archivo.", globalBtnValidar.disabled);
    } else {
        respuesta = true;
    }

    return respuesta;
}

/**
* Inicializa el valor del combo a 0.
*/
function limpiarTipoCarga() {
    globalDdlTipoCarga.value = 0;
    globalEndpoint = '';
    globalDescTipoCarga = '';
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

    globalPnlDescargarErroresAlta.setAttribute('style', 'display: none !important');

    globalBtnSeleccionarArchivo.value = '';
    globalBtnSeleccionarArchivo.src = '';
    globalLblSeleccionarArchivo.innerHTML = '';
    archivoCargaMasiva = '';
    globalImgExcelPlantilla.href = '#';
    globalImgExcelPlantilla.removeAttribute('download');

    controlarModalArchivos.reiniciarContenedorModales();
}

/**
* Permite validar los registros del archivo.
*/
function validarArchivoCargaMasiva() {
    if (validarCamposRequeridos()) {
        doAjax.call(settings = {
            url: 'Servicios/{endpoint}.asmx/validarArchivoCargaMasiva'.replace('{endpoint}', globalEndpoint)
        },
        params = {},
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
    if (resultado != null && resultado.respuestaA != null) {
        resultadoA = resultado.respuestaA;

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

        if (resultadoA.registrosCorrectos <= 0) {
            globalBtnConfirmar.disabled = true;
        }
    }
}

/**
* Permite confimar la carga y validar las licencias 
* disponibles contra los registros correctos.
*/
function confirmarCargaMasiva() {
    try {
        let registrosCorrectosA = parseInt(globalLblRegistrosCorrectosAlta.innerHTML);
        let tipoCarga = globalDdlTipoCarga.value;

        if (registrosCorrectosA > 0) {
            let texto = '¿Desea que se generen {unio} {tipoCarga} en el sistema?';
            let nota = 'Para que comiencen a operar {unio} {tipoCarga}, se debe realizar la carga de los trabajadores posteriormente.';
            mostrarMensajeConfirmacionCarga(texto.replace('{unio}', tipoCarga == 1 ? 'las' : 'los').replace('{tipoCarga}', globalDescTipoCarga),
                nota.replace('{unio}', tipoCarga == 1 ? 'estas' : 'estos').replace('{tipoCarga}', globalDescTipoCarga));
        }
    } catch (error) {
        console.error(error);
    }
}

/**
* Procesa los registros correctos para almacenarlos.
*/
function guardarRegistrosCargaMasiva() {
    try {
        let registrosCorrectosA = parseInt(globalLblRegistrosCorrectosAlta.innerHTML);
        if (registrosCorrectosA > 0 || resultadoB.registrosCorrectos > 0 || resultadoC.registrosCorrectos > 0) {
            doAjax.call(settings = {
                url: 'Servicios/{endpoint}.asmx/guardarRegistrosCargaMasiva'.replace('{endpoint}', globalEndpoint)
            },
            params = {},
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
    } catch (error) {
        console.error(error);
    }
}

/**
* De los registros encontrados como duplicados son 
* mostrados en una tabla para su validacion.
*/
function manipularRegistrosDuplicados(registrosDuplicados) {
    let tipoCarga = globalDdlTipoCarga.value;

    if (registrosDuplicados != null && registrosDuplicados.length > 0) {
        var duplicados = [];

        for (var i = 0; i < registrosDuplicados.length; i++) {
            registrosDuplicados[i].registroExistente.estado = 'Actual';
            duplicados.push(registrosDuplicados[i].registroExistente);

            if (registrosDuplicados[i].registrosDuplicados != null && registrosDuplicados[i].registrosDuplicados.length > 0) {
                for (var x = 0; x < registrosDuplicados[i].registrosDuplicados.length; x++) {
                    registrosDuplicados[i].registrosDuplicados[x].estado = 'Nuevo';
                    duplicados.push(registrosDuplicados[i].registrosDuplicados[x]);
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

    let tipoCarga = globalDdlTipoCarga.value;

    globalTextoUnionGenero.forEach(function (element) {
        element.innerHTML = tipoCarga == 1 ? 'a' : 'o';
    });

    globalTextoTipoCarga.forEach(function (element) {
        element.innerHTML = globalDescTipoCarga;
    });

    var tabla = $('#tablaDuplicadosCargasMasivas').dataTable();
    tabla.fnClearTable();

    if (duplicados.length > 0) {
        duplicados.forEach(function (element) {
            let datos = tipoCarga == 1 ?
                [
                    element.IdEmpresa <= 0 ? '-' : element.IdEmpresa,
                    element.DescEmpresa,
                    '',
                    element.Calle + ' ' + element.NumeroExterior,
                    element.CodigoPostal.CodigoPostal,
                    element.estado
                ] :
                [
                    element.idCentroDeTrabajo <= 0 ? '-' : element.idCentroDeTrabajo,
                    element.infoEmpresa.DescEmpresa,
                    element.nombre,
                    element.calle + ' ' + element.numeroExterior,
                    element.infoCP.CodigoPostal,
                    element.estado
                ];

            tabla.fnAddData(datos);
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

    $('#tablaDuplicadosCargasMasivas').dataTable().fnClearTable()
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
            url: 'Servicios/{endpoint}.asmx/guardarRegistrosDuplicadosCargaMasiva'.replace('{endpoint}', globalEndpoint)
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

        globalLblRegistrosActualizados.innerHTML = (resultado.registrosActualizados > 0 ? resultado.registrosActualizados : '-');
        globalLblRegistrosCreados.innerHTML = (resultado.registrosCreados > 0 ? resultado.registrosCreados : '-');
        globalLblRegistrosNoProcesados.innerHTML = (resultado.registrosNoProcesados > 0 ? resultado.registrosNoProcesados : '-');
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
function mostrarMensajeConfirmacionCarga(texto, nota) {
    globalTextoConfirmar.innerHTML = texto;
    globalNotaConfirmar.innerHTML = nota;
    globalPnlMensajeConfirmarCarga.style.display = 'block';
}

/**
* Oculta el mensaje de confirmacion.
*/
function ocultarMensajeConfirmacionCarga() {
    globalTextoConfirmar.innerHTML = '';
    globalNotaConfirmar.innerHTML = '';
    globalPnlMensajeConfirmarCarga.style.display = 'none';
}

function controlarCargaDeArchivos(tipoDoc) {
    if (globalDdlTipoCarga.value == 0) {
        muestraMensajeGeneral("Es necesario seleccionar el tipo de carga.", globalBtnValidar.disabled);
    } else {
        switch (tipoDoc) {
            case 1: //Archivo de cargas masivas
                controlarModalArchivos.cargarModal({
                    identificador: 'cargasMasivas',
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
}


/**
* Objeto con funciones onchage por campo.
*/
var cargasMasivasOnChange = {
    tipoCarga: function () {
        otraCargaMasiva();

        let tipoCarga = globalDdlTipoCarga.value;

        globalEndpoint = tipoCarga == 1 ? 'ServiceCargaMasivaEmpresas' : 'ServiceCargaMasivaCT';
        globalDescTipoCarga = globalDdlTipoCarga.options[globalDdlTipoCarga.selectedIndex].text;

        fn_IniciaTablaDuplicadosCargasMasivas(tipoCarga);
    }
}