/*Variables globales campos politicas*/
var globalLblNombreArchivo = document.getElementById("lblNombreArchivo");
var globalTxtFechaInicioHechos = document.getElementById("txtFechaInicioHechos");
var globalTxtFechaFinHechos = document.getElementById("txtFechaFinHechos");
var globalTxtCuenta = document.getElementById("txtCuenta");
var globalTxtPersonasInvilucradas = document.getElementById("txtPersonasInvilucradas");
var globalTxtSucedieronHechos = document.getElementById("txtSucedieronHechos");
var globalTxtDireccionHechos = document.getElementById("txtDireccionHechos");
var globalTxtDescripcionOcurrido = document.getElementById("txtDescripcionOcurrido");
var globalDdlClasificacionDenuncia = document.getElementById("ddlClasificacionDenuncia");
var globalBtnGuardarQueja = document.getElementById("btnGuardarQueja");
var globalPanelSeguimientos = document.getElementById("panelSeguimientos");
var globalIdAddSeguimiento = document.getElementById("idAddSeguimiento");

var globalLimiteBytesPorArchivo = '';
var globalExtensionesValidas = '';
var globlaljQueryLblFichero = $("#fichero");
var globlaljQueryLblFicheroSeguimiento = $("#ficheroSeguimiento");
var globalBtnSeleccionarDenuncia = document.getElementById('btnSeleccionarDenuncia');
var globalBtnSeleccionarArchivoSeguimiento = document.getElementById('btnSeleccionarArchivoSeguimiento');
var globalArchivosSeleccionadosBuzon = [];
var globaltxtFechaInicioHechosConsulta = document.getElementById("txtFechaInicioHechosConsulta");
var globaltxtFechaFinHechosConsulta = document.getElementById("txtFechaFinHechosConsulta");
var globaltxtCuentaConsulta = document.getElementById("txtCuentaConsulta");
var globaltxtPersonasInvilucradasConsulta = document.getElementById("txtPersonasInvilucradasConsulta");
var globaltxtSucedieronHechosConsulta = document.getElementById("txtSucedieronHechosConsulta");
var globaltxtDireccionHechosConsulta = document.getElementById("txtDireccionHechosConsulta");
var globaltxtDescripcionOcurridoConsulta = document.getElementById("txtDescripcionOcurridoConsulta");
var globaltxtEstatus = document.getElementById("txtEstatus");
var globalddlClasificacionDenunciaConsulta = document.getElementById("ddlClasificacionDenunciaConsulta");
var globalLblArchivoTicketBuzon = document.getElementById("lblArchivoTicketBuzon");
var globalBtnDescargarArchivoTicketBuzon = document.getElementById("btnDescargarArchivoTicketBuzon");
var globalEsArchivoBuzonObligatorio = document.getElementById("esArchivoBuzonObligatorio");


var globalTituloSeguimientoPatron = document.getElementById("seguimientoPatron");
var globalSeguimientoTextAreaPatron = document.getElementById("textAreaPatron");
var globalDdlEstatusSeguimiento = document.getElementById("ddlEstatus");

var globalTicket;
var globalEstatus;
const rutaWfDescargaArchivo = 'WfDescargaArchivo.aspx?';
var banderaRealizarOtraConsulta = false;

/*************************************************************************************/
/***************************FUNCIONES INICIALES Y GENERALES***************************/
/*************************************************************************************/

/*funcion para cargar todas las finciones iniciales de buzon*/
function cargarFuncionesBuzon() {
    fn_EsArchivoBuzonObligatorio();
    fn_obtenerConfiguracionesBuzonDeQuejas();
    cargaClasificacionDenuncia();
    fn_CargarStatusTicket();
    muestraModuloBuzon();

    iniciaTablaBuzonDeQuejas();

    if ($('#aceptarMsjGeneral').length > 0) {
        $('#aceptarMsjGeneral').click(function () {
            if (banderaRealizarOtraConsulta) {
                banderaRealizarOtraConsulta = false;
                fn_RealizarOtraConsulta();
            }
        });
    }

    $('select[name="tablaConsultaBuzonSeguimientos_length"]').on('change', function () {
        truncarTexto();
    });

    $('div[id="tablaConsultaBuzonSeguimientos_paginate"]').on('click', function () {
        truncarTexto();
    });

    $(window).resize(function () {
        truncarTexto();
    });

    fn_validaConsultaCentroNotificaciones();

}

function fn_validaConsultaCentroNotificaciones() {
    var ticket = getQueryStringValue('tk');

    if (ticket != null && !"".localeCompare(ticket) == 0) {

        obtenerInfoBuzon(ticket);

    }
}
function getQueryStringValue(key) {
    return decodeURIComponent(window.location.search.replace(new RegExp("^(?:.*[&\\?]" + encodeURIComponent(key).replace(/[\.\+\*]/g, "\\$&") + "(?:\\=([^&]*))?)?.*$", "i"), "$1"));
}

function fn_EsArchivoBuzonObligatorio() {
    doAjax.call(settings = {
        url: 'Servicios/ServiceBuzonQuejas.asmx/esArchivoBuzonObligatorio'
    },
    params = {},
    function success(response) {
        globalEsArchivoBuzonObligatorio.value = response.d;
    },
    function complete(response) { },
    showLoading = true);
}

/*metodo que muestra el modulo seleccionado*/
function muestraModuloBuzon() {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    switch (modulo) {
        case "Alta":
            document.getElementById("pnlAltaBuzonDeQuejas").style.display = "block";
            //document.getElementById("botonesAltaBuzon").style.display = "block";
            document.getElementById("camposObligatorios").style.display = "block";
            break;
        case "Baja":

            break;
        case "Consulta":
            document.getElementById("pnlConsultaDenuncia").style.display = "block";
            buscaBuzonDeQuejas();
            break;
        case "Modificaciones":

            break;
    }
}

function cargaClasificacionDenuncia() {
    doAjax.call(settings = {
        url: 'Servicios/ServiceBuzonQuejas.asmx/obtenerClasificacionDenuncia'
    },
    params = {},
    function success(response) {
        var i = 0;
        response.d.forEach(function (element) {
            globalDdlClasificacionDenuncia.options[(i += 1)] = new Option(element.descripcion, element.idClasificacionDenuncia);
        });
    },
    function complete(response) { },
    showLoading = true);
}

function fn_CargarStatusTicket() {
    doAjax.call(settings = {
        url: 'Servicios/ServiceBuzonQuejas.asmx/obtenerEstatusDenuncia'
    },
    params = {},
    function success(response) {
        if (response.d.length > 0) {
            var i = 0;
            response.d.forEach(function (element) {
                globalDdlEstatusSeguimiento.options[(i += 1)] = new Option(element.valor, element.clave);
            });
        }
    },
    function complete(response) { },
    showLoading = true);
}

function fn_obtenerConfiguracionesBuzonDeQuejas() {
    doAjax.call(settings = {
        url: 'Servicios/ServiceNom035.asmx/obtenerConfiguracionesGenerales'
    },
    params = { seccionName: 'BUZONQUEJAS', variable: '' },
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




/*Función para asignar el nombre al documetno del como se va a guardar*/
function fechaRegistro() {
    var tiempo = [];
    var fecha = new Date();
    var hora = fecha.getHours();
    var minutos = fecha.getMinutes();
    var segundos = fecha.getSeconds();

    if (hora == 0) { hora = 12 }
    if (hora <= 9) hora = "0" + hora;
    if (minutos <= 9) minutos = "0" + minutos;
    if (segundos <= 9) segundos = "0" + segundos;
    tiempo[0] = fecha.getDate() + "/" + (fecha.getMonth() + 1) + "/" + fecha.getFullYear()
    tiempo[1] = hora + ":" + minutos + "hrs";
    return tiempo;
}

/*funcion que consulta las quejas*/
function buscaBuzonDeQuejas() {
    doAjax.call(settings = {
        url: 'Servicios/ServiceBuzonQuejas.asmx/obtenerQuejas'
    },
    params = {},
    function success(response) {
        tablaQuejas(JSON.stringify(response));
    },
    function complete(response) { },
    showLoading = true);
}

/*Función que llena la tabla de consulta de buzon*/
function tablaQuejas(data) {
    var parametros = validaModuloBuzon();
    datajson = JSON.parse(data);
    $("#tablaConsultaBuzon").DataTable().clear();
    var length = Object.keys(datajson.d).length;
    if (length > 0) {
        for (var i = 0; i < length; i++) {
            var consulta = datajson.d[i];
            globalEstatus = consulta.estatus;
            var newRow = "<span style=cursor:pointer;><img src=" + parametros[0] + "  " + "onclick=\"" + parametros[1] + "\(" + "\'" + consulta.ticket + "\'" + ");\" class ='cursorBtnDelete' ></span>";
            $('#tablaConsultaBuzon').dataTable().fnAddData([
                consulta.ticket,
				consulta.entEmpleado.NombreCompleto,
                consulta.fechaAltaQuejaStr,
                consulta.entClasificacionDenuncia.descripcion,
                consulta.estatus,
                newRow
            ]);
        }
    } else {
        doAjax.call(settings = {
            url: 'Servicios/ServiceUsuarios.asmx/obtenerTipoAccesoSesion'
        },
        params = {},
        function success(response) {
            var tipoAcceso = response.d;

            iniciaTablaBuzonDeQuejas(tipoAcceso);
        },
        function complete(response) { },
        showLoading = true);
    }
}

/*Función que manda imagen dependiendo modulo y funcion a realizar*/
function validaModuloBuzon() {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    var parametrosModulo = [];

    switch (modulo) {
        case "Alta":
            break;
        case "Baja":
            parametrosModulo[0] = "AppTema/imagenes/icon-borrar.png";
            parametrosModulo[1] = "";
            break;
        case "Consulta":
            parametrosModulo[0] = "AppTema/imagenes/icon-consulta.png";
            parametrosModulo[1] = "obtenerInfoBuzon";
            break;
        case "Modificaciones":
            parametrosModulo[0] = "AppTema/imagenes/icon-editar.png";
            parametrosModulo[1] = "";
            break;
    }

    return parametrosModulo;
}

/*Función que manda imagen dependiendo modulo y funcion a realizar*/
function validaModuloBuzonSeguimiento() {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    var parametrosModulo = [];

    switch (modulo) {
        case "Alta":
            break;
        case "Baja":
            parametrosModulo[0] = "AppTema/imagenes/icon-borrar.png";
            parametrosModulo[1] = "";
            break;
        case "Consulta":
            parametrosModulo[0] = "AppTema/images/icon_descargar.png";
            parametrosModulo[1] = "fn_ObtenerArchivoSeguimiento";
            break;
        case "Modificaciones":
            parametrosModulo[0] = "AppTema/imagenes/icon-editar.png";
            parametrosModulo[1] = "";
            break;
    }

    return parametrosModulo;
}


/*Función que obtiene la informacion del buzon*/
function obtenerInfoBuzon(ticket) {
    globalTicket = ticket;

    doAjax.call(settings = {
        url: 'Servicios/ServiceUsuarios.asmx/obtenerTipoAccesoSesion'
    },
    params = {},
    function success(response) {
        if (response.d == "Colaborador") {
            globalIdAddSeguimiento.style.display = "none";
            globalDdlEstatusSeguimiento.disabled = true;
        } else {
            globalIdAddSeguimiento.style.display = "block";
        }
    },
    function complete(response) {
        obtenerInfoTicket(globalTicket);
    },
    showLoading = true);
}

function obtenerInfoTicket(ticket) {
    doAjax.call(settings = {
        url: 'Servicios/ServiceBuzonQuejas.asmx/obtenerInfoTicket'
    },
    params = { ticket: ticket },
    function success(response) {
        try {
            var infoTicket = response.d;
            if (infoTicket != null) {
                globaltxtFechaInicioHechosConsulta.innerHTML = infoTicket.fechaInicioHechosStr;
                globaltxtFechaFinHechosConsulta.innerHTML = infoTicket.fechaFinHechosStr;
                globaltxtCuentaConsulta.innerHTML = infoTicket.comoSeDioCuenta;
                globaltxtPersonasInvilucradasConsulta.innerHTML = infoTicket.personasInvlucradas;
                globaltxtSucedieronHechosConsulta.innerHTML = infoTicket.dondeSucedieronHechos;
                globaltxtDireccionHechosConsulta.innerHTML = infoTicket.direccionHechos;
                globaltxtDescripcionOcurridoConsulta.innerHTML = infoTicket.descripcionOcurrido;
                globalddlClasificacionDenunciaConsulta.innerHTML = infoTicket.entClasificacionDenuncia.descripcion;
                if (infoTicket.archivoEvidenciaStr != '') {
                    globalLblArchivoTicketBuzon.innerHTML = infoTicket.archivoEvidenciaStr
                    globalLblArchivoTicketBuzon.style.display = 'block';
                } else {
                    globalBtnDescargarArchivoTicketBuzon.disabled = true
                }

                for (var i = 0; i < globalDdlEstatusSeguimiento.options.length; i++) {
                    if (globalDdlEstatusSeguimiento.options[i].text === infoTicket.estatus) {
                        globalDdlEstatusSeguimiento.selectedIndex = i;
                        if ('Cerrado' === infoTicket.estatus) {
                            globalDdlEstatusSeguimiento.disabled = true;
                        }
                        globaltxtEstatus.innerHTML = text = globalDdlEstatusSeguimiento.options[globalDdlEstatusSeguimiento.selectedIndex].innerText;

                        break;
                    }
                }
                tablaSeguimiento(infoTicket.listSeguimiento);
            }
        } catch (error) {
            console.error(error);
            muestraMensajeGeneral(globalErrorMessage, true);
        }
    },
    function complete(response) { },
    showLoading = true);

    document.getElementById("pnlConsultaDenuncia").style.display = "none";
    document.getElementById("pnlConsultaInfoBuzonDeQuejas").style.display = "block";
}


function fn_CambioEstatus() {
    if (globalDdlEstatusSeguimiento.value > 0) {
        doAjax.call(settings = {
            url: 'Servicios/ServiceBuzonQuejas.asmx/cambiarEstatusTicket'
        },
        params = { ticket: globalTicket, idEstatus: globalDdlEstatusSeguimiento.value },
        function success(response) {
            if (response.d.respuesta) {
                muestraMensajeGeneral("El estatus del ticket fue modificado correctamente", true);
                if (3 == globalDdlEstatusSeguimiento.value) {
                    globalDdlEstatusSeguimiento.disabled = true;
                }
            } else {
                for (var i = 0; i < globalDdlEstatusSeguimiento.options.length; i++) {
                    if (globalDdlEstatusSeguimiento.options[i].text === globalEstatus) {
                        globalDdlEstatusSeguimiento.selectedIndex = i;
                        if ('Cerrado' === globalEstatus) {
                            globalDdlEstatusSeguimiento.disabled = true;
                        }
                        break;
                    }
                }
                muestraMensajeGeneral("No se pudo modificar el estatus del ticket, favor de contactar a tu administrador ", true);
            }
            globaltxtEstatus.innerHTML = text = globalDdlEstatusSeguimiento.options[globalDdlEstatusSeguimiento.selectedIndex].innerText;

        },
        function complete(response) { },
        showLoading = true);
    }
}

function fn_DescargarArchivosQueja() {
    doAjax.call(settings = {
        url: 'Servicios/ServiceBuzonQuejas.asmx/contadorArchivosQueja'
    },
    params = { ticket: globalTicket },
    function success(response) {
        if (response.d.length > 0) {
            response.d.forEach(function (data, index) {
                let form = document.createElement("form");
                form.setAttribute("method", "post");
                form.setAttribute("action", rutaWfDescargaArchivo);
                form.setAttribute("target", "_blank");
                let inputIdArchivoTicket = document.createElement('input');
                inputIdArchivoTicket.type = 'hidden';
                inputIdArchivoTicket.name = "idArchivoTicket";
                inputIdArchivoTicket.value = data;
                let inputAccion = document.createElement('input');
                inputAccion.type = 'hidden';
                inputAccion.name = "accion";
                inputAccion.value = "descargaArchivosBuzon";
                form.appendChild(inputIdArchivoTicket);
                form.appendChild(inputAccion);
                document.body.appendChild(form);
                form.submit();
                document.body.removeChild(form);
            });
        } else {
            muestraMensajeGeneral("No se encuantran archivos asociados a este No. de ticket: " + globalTicket, true);
        }
    },
    function complete(response) { },
    showLoading = true);
}

/** 
**Función  que valida los archivos seleccionados.
**
**/
function fn_SeleccionarArchivosBuzonDeQuejas(inputFileCargaArchivos) {

    var files = inputFileCargaArchivos.files;
    globalArchivosSeleccionadosBuzon = [];
    if (fn_validaReglasAdjuntarArchivo(files)) {

        $.each(files, function (indice, valor) {

            if (!(new RegExp("(" + globalExtensionesValidas + ")$", "i").test(valor.name))) {
                clearInputFileCargarArchivosBuzon();
                globlaljQueryLblFichero.html('Algunos archivos no tiene una extensión valida, las extensiones permitidas son:'
             + globalExtensionesValidas.replace(/\|/g, ', ').replace(/\./g, '') + '.').css({ "color": "#CD5C5C" });


            } else if (valor.size > globalLimiteBytesPorArchivo) {
                clearInputFileCargarArchivosBuzon();
                globlaljQueryLblFichero.html('Algunos archivos superan el tamaño permitido: ' + formatFileSize(globalLimiteBytesPorArchivo)).css({ "color": "#CD5C5C" });

            } else {
                if (globalArchivosSeleccionadosBuzon.length < 10) {
                    globalArchivosSeleccionadosBuzon.push({ nombre: valor.name, file: valor });

                } else {
                    globalBtnSeleccionarDenuncia.disabled = true;
                }
                fn_muestraNombresArchivos();

            }
        });

    }
}

/** 
**Función  que valida los archivos seleccionados en Seguimiento.
**
**/
function fn_SeleccionarArchivosBuzonDeQuejasSeguimiento(inputFileCargaArchivos) {

    var files = inputFileCargaArchivos.files;
    globalArchivosSeleccionadosBuzon = [];
    if (fn_validaReglasAdjuntarArchivoSeguimiento(files)) {

        $.each(files, function (indice, valor) {

            if (!(new RegExp("(" + globalExtensionesValidas + ")$", "i").test(valor.name))) {
                clearInputFileCargarArchivosBuzonSeguimiento();
                globlaljQueryLblFicheroSeguimiento.html('Algunos archivos no tiene una extensión valida, las extensiones permitidas son:'
             + globalExtensionesValidas.replace(/\|/g, ', ').replace(/\./g, '') + '.').css({ "color": "#CD5C5C" });


            } else if (valor.size > globalLimiteBytesPorArchivo) {
                clearInputFileCargarArchivosBuzonSeguimiento();
                globlaljQueryLblFicheroSeguimiento.html('Algunos archivos superan el tamaño permitido: ' + formatFileSize(globalLimiteBytesPorArchivo)).css({ "color": "#CD5C5C" });

            } else {
                if (globalArchivosSeleccionadosBuzon.length < 5) {
                    globalArchivosSeleccionadosBuzon.push({ nombre: valor.name, file: valor });

                } else {
                    globalBtnSeleccionarArchivoSeguimiento.disabled = true;
                }
                fn_muestraNombresArchivosSeguimientos();

            }
        });

    }
}

/** 
**Función  que muestra los nombres de los archivos seleccionados.
**/
function fn_muestraNombresArchivos() {
    let nombres = '';
    $.each(globalArchivosSeleccionadosBuzon, function (indice, valor) {
        nombres += valor.nombre + '<br>';
        globlaljQueryLblFichero.html(nombres);
    });
}

/** 
**Función  que muestra los nombres de los archivos seleccionados.
**/
function fn_muestraNombresArchivosSeguimientos() {
    let nombres = '';
    $.each(globalArchivosSeleccionadosBuzon, function (indice, valor) {
        nombres += valor.nombre + '<br>';
        globlaljQueryLblFicheroSeguimiento.html(nombres);
    });
}


/** 
**Función que limpia el boton btnSeleccionarDenuncia
**/
function clearInputFileCargarArchivosBuzon() {
    globalBtnSeleccionarDenuncia.value = '';
    globalBtnSeleccionarDenuncia.src = '';
    globlaljQueryLblFichero.html('');
}

/** 
**Función que valida algunas reglas para adjuntar los archivos
**/
function fn_validaReglasAdjuntarArchivo(files) {

    try {
        if (files.length > 10) {
            muestraMensajeGeneralSinBoton(" Solo puedes cargar 10 archivos.");
        }
        else {
            return true;
        }

    } catch (err) {
        muestraMensajeGeneralSinBoton(globalErrorMessage + " (fp-1)");
    }

    return false;
}

/** 
**Función que limpia el boton btnSeleccionarDenuncia
**/
function clearInputFileCargarArchivosBuzonSeguimiento() {
    globalBtnSeleccionarArchivoSeguimiento.value = '';
    globalBtnSeleccionarArchivoSeguimiento.src = '';
    globlaljQueryLblFicheroSeguimiento.html('');
}

/** 
**Función que valida algunas reglas para adjuntar los archivos
**/
function fn_validaReglasAdjuntarArchivoSeguimiento(files) {

    try {
        if (files.length > 5) {
            muestraMensajeGeneralSinBoton(" Solo puedes cargar 10 archivos.");
        }
        else {
            return true;
        }

    } catch (err) {
        muestraMensajeGeneralSinBoton(globalErrorMessage + " (fp-1)");
    }

    return false;
}

/** 
**Función que envia los archivos adjuntos al servicio.
**/
function fn_guardarArchivosBuzon() {
    if (globalTxtFechaInicioHechos.value.trim() == "") {
        muestraMensajeGeneral("La información de: la fecha inicio de los echos es necesaria, por favor le pedimos nos ayude a completar estos datos para poder servirle mejor.", globalBtnGuardarQueja);
    } else if (globalTxtFechaFinHechos.value.trim() == "") {
        muestraMensajeGeneral("La información de: la fecha fin de los echos es necesaria, por favor le pedimos nos ayude a completar estos datos para poder servirle mejor.", globalBtnGuardarQueja);
    } else if (globalTxtCuenta.value.trim() == "") {
        muestraMensajeGeneral("La información de: como se dio cuenta es necesaria, por favor le pedimos nos ayude a completar estos datos para poder servirle mejor.", globalBtnGuardarQueja);
    } else if (globalTxtCuenta.value.trim().length < 25) {
        muestraMensajeGeneralSinBoton("La explicación de como se dio cuenta debe contener al menos 25 letras.");
    } else if (globalTxtCuenta.value.trim().length > 5000) {
        muestraMensajeGeneralSinBoton("La explicación de como se dio cuenta ha alcanzado el máximo de letras, si hace falta más espacio, favor de anexar un documento en la sección de evidencias.");
    } else if (globalTxtPersonasInvilucradas.value.trim() == "") {
        muestraMensajeGeneral("La información de: personas involucradas es necesaria, por favor le pedimos nos ayude a completar estos datos para poder servirle mejor.", globalBtnGuardarQueja);
    } else if (globalTxtPersonasInvilucradas.value.trim().length < 10) {
        muestraMensajeGeneralSinBoton("La información de los involucrados al menos debe tener sus nombres completos o mínimo 10 letras.");
    } else if (globalTxtPersonasInvilucradas.value.trim().length > 1000) {
        muestraMensajeGeneralSinBoton("La información de los involucrados ha alcanzado el máximo de letras.");
    } else if (globalTxtSucedieronHechos.value.trim() == "") {
        muestraMensajeGeneral("La información de: dónde sucedieron los hechos es necesaria, por favor le pedimos nos ayude a completar estos datos para poder servirle mejor.", globalBtnGuardarQueja);
    } else if (globalTxtSucedieronHechos.value.trim().length < 15) {
        muestraMensajeGeneralSinBoton("El detalle de lugar debe contener al menos 15 letras.");
    } else if (globalTxtSucedieronHechos.value.trim().length > 5000) {
        muestraMensajeGeneralSinBoton("La explicación del lugar de los hechos ha alcanzado el máximo de letras, si hace falta más espacio, favor de anexar un documento en la sección de evidencias.");
    } else if (globalTxtDireccionHechos.value.trim() == "") {
        muestraMensajeGeneral("La información de: dirección de los hechos es necesaria, por favor le pedimos nos ayude a completar estos datos para poder servirle mejor.", globalBtnGuardarQueja);
    } else if (globalTxtDescripcionOcurrido.value.trim() == "") {
        muestraMensajeGeneral("La información de: descripción de lo ocurrido  es necesaria, por favor le pedimos nos ayude a completar estos datos para poder servirle mejor.", globalBtnGuardarQueja);
    } else if (globalTxtDescripcionOcurrido.value.trim().length < 25) {
        muestraMensajeGeneralSinBoton("La explicación de lo ocurrido debe contener al menos 25 letras.");
    } else if (globalTxtDescripcionOcurrido.value.trim().length > 5000) {
        muestraMensajeGeneralSinBoton("La explicación de lo ocurrido ha alcanzado el máximo de letras, si hace falta más espacio, favor de anexar un documento en la sección de evidencias.");
    } else if (globalDdlClasificacionDenuncia.value == "0") {

        muestraMensajeGeneral("Es necesario seleccionar una opción para la clasificación de la denuncia, en caso de no estar seguro(a) favor de seleccionar “Otros”, posteriormente se confirmará la información, gracias.", globalBtnGuardarQueja);
        //muestraMensajeGeneral("La información de: clasificación de la denuncia  es necesaria, por favor le pedimos nos ayude a completar estos datos para poder servirle mejor.", globalBtnGuardarQueja);
    } else if (globalEsArchivoBuzonObligatorio.value == 1 && globalArchivosSeleccionadosBuzon.length < 1) {
        muestraMensajeGeneralSinBoton("Debe seleccionar al menos un archivo, por favor le pedimos nos ayude a completar estos datos para poder servirle mejor.", globalBtnGuardarQueja);
    } else {
        let Data = new FormData();
        $.each(globalArchivosSeleccionadosBuzon, function (indice, valor) {
            Data.append(indice, valor.file);
        });

        Data.append('comoSeDioCuenta', globalTxtCuenta.value);
        Data.append('personasInvlucradas', globalTxtPersonasInvilucradas.value);
        Data.append('dondeSucedieronHechos', globalTxtSucedieronHechos.value);
        Data.append('direccionHechos', globalTxtDireccionHechos.value);
        Data.append('descripcionOcurrido', globalTxtDescripcionOcurrido.value);
        Data.append('fechaInicioHechos', globalTxtFechaInicioHechos.value);
        Data.append('fechaFinHechos', globalTxtFechaFinHechos.value);
        Data.append('idClasificacionDenuncia', globalDdlClasificacionDenuncia.value);

        doAjax.call(settings = {
            url: 'Servicios/ServiceBuzonQuejas.asmx/guardarBuzonQueja',
            dataType: 'xml'
        },
        params = Data,
        function success(response) {
            var respuesta = $(response).find('EntRespuesta').find("respuesta").text();
            var ticket = $(response).find('EntRespuesta').find("ticket").text();
            if ("true" == respuesta) {
                var tiempo = fechaRegistro();
                muestraMensajeGeneral("Gracias por su confianza, hemos recibido esta información y se ha asignado el número de ticket: " + ticket + ", con la fecha: " + tiempo[0] + " a las: " + tiempo[1] + ", a partir de este momento, le pedimos esté al pendiente de su centro de notificaciones, en donde le informaremos del avance del análisis de la situación", globalBtnGuardarQueja);
                limpiarFormularioObligatorio();
                limpiarDenunciaQueja();
            } else {
                muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", globalBtnGuardarQueja);
            }
        },
        function complete(response) { },
        showLoading = true);
    }
}

//se 
function fn_ObtenerArchivoSeguimiento(idSeguimiento) {
    fn_ContadorDesArchivosSeguimiento(idSeguimiento)
}

function fn_ContadorDesArchivosSeguimiento(idSeguimiento) {
    doAjax.call(settings = {
        url: 'Servicios/ServiceBuzonQuejas.asmx/contadorArchivosSeguimiento'
    },
    params = { idSeguimiento: idSeguimiento },
    function success(response) {
        if (response.d.length > 0) {
            response.d.forEach(function (data, index) {
                let form = document.createElement("form");
                form.setAttribute("method", "post");
                form.setAttribute("action", rutaWfDescargaArchivo);
                form.setAttribute("target", "_blank");
                let inputArchivo = document.createElement('input');
                inputArchivo.type = 'hidden';
                inputArchivo.name = "idArchivo";
                inputArchivo.value = data;
                let inputAccion = document.createElement('input');
                inputAccion.type = 'hidden';
                inputAccion.name = "accion";
                inputAccion.value = "descargaArchivosBuzonSeguimiento";
                form.appendChild(inputArchivo);
                form.appendChild(inputAccion);
                document.body.appendChild(form);
                form.submit();
                document.body.removeChild(form);
            });
        } else {
            muestraMensajeGeneral("No se encuantran archivos asociados a este No. de ticket: " + globalTicket, true);
        }
    },
    function complete(response) { },
    showLoading = true);
}

/** 
**Función que envia los archivos adjuntos al servicio.
**/
function fn_guardarSeguimientos() {
    var continuar = false;

    if (globalTituloSeguimientoPatron.value.trim().length == 0) {
        muestraMensajeGeneralSinBoton("Es necesario ingresar el título del seguimiento.");
    } else if (globalSeguimientoTextAreaPatron.value.trim().length < 25) {
        muestraMensajeGeneralSinBoton("La explicación del seguimiento debe contener al menos 25 letras.");
    } else if (globalSeguimientoTextAreaPatron.value.trim().length > 5000) {
        muestraMensajeGeneralSinBoton("La explicación del seguimiento ha alcanzado el máximo de letras, si hace falta más espacio, favor de anexar un documento en la sección de evidencias.");
    } else if ("0".localeCompare(globalDdlEstatusSeguimiento.value) == 0) {
        muestraMensajeGeneralSinBoton("Es necesario seleccionar un estatus valido para el seguimiento.");
    }
    else {
        continuar = true;
    }

    if (continuar) {
        let Data = new FormData();
        $.each(globalArchivosSeleccionadosBuzon, function (indice, valor) {
            Data.append(indice, valor.file);
        });

        Data.append('ticket', globalTicket);
        Data.append('titulo', globalTituloSeguimientoPatron.value);
        Data.append('seguimiento', globalSeguimientoTextAreaPatron.value);
        Data.append('idEstatus', globalDdlEstatusSeguimiento.value);

        doAjax.call(settings = {
            url: 'Servicios/ServiceBuzonQuejas.asmx/guardarBuzonQuejaSeguimiento',
            dataType: 'xml'
        },
        params = Data,
        function success(response) {
            var respuesta = $(response).find('EntRespuesta').find("respuesta").text();
            var ticket = $(response).find('EntRespuesta').find("ticket").text();
            if ("true" == respuesta) {
                muestraMensajeGeneral("El seguimiento se registró correctamente.", globalBtnGuardarQueja);
            } else {
                muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", globalBtnGuardarQueja);
            }

            banderaRealizarOtraConsulta = true;
        },
        function complete(response) { },
        showLoading = true);
    }
}

function fn_RealizarOtraConsulta() {
    controlarModalArchivos.reiniciarContenedorModales();

    location.href = "./WfBuzonDeQuejas.aspx?accion=3";
}


function tablaSeguimiento(data) {
    const divSeguimiento = `
    <div class ="containerTruncate">
        <div class ="truncate">
            {texto}
        </div>
        <span class ="showText">ver más</span>
        <span class ="hiddenText">ver menos</span>
    </div>
    `;
    var parametros = validaModuloBuzonSeguimiento();
    $("#tablaConsultaBuzonSeguimientos").DataTable().clear();
    var length = Object.keys(datajson.d).length;
    if (data.length > 0) {
        data.forEach(function (seguimiento) {
            var newRow = "<span style=cursor:pointer;><img src=" + parametros[0] + "  " + "onclick=\"" + parametros[1] + "\(" + "\'" + seguimiento.idSegimiento + "\'" + ");\" class ='cursorBtnDelete' ></span>";
            $('#tablaConsultaBuzonSeguimientos').dataTable().fnAddData([
                seguimiento.ticket,
				seguimiento.titulo,
                divSeguimiento.replace('{texto}', seguimiento.seguimiento),
                newRow
            ]);
        });
        truncarTexto();
    } else {
        iniciaTablaBuzonDeQuejas();
    }
}

function limpiarDenunciaQueja() {
    clearInputFileCargarArchivosBuzon();

    controlarModalArchivos.reiniciarContenedorModales();
}

function controlarCargaDeArchivos(tipoDoc) {
    var identificador = '';
    var titulo = '';
    var btnAdjuntarArchivo = undefined;
    var lblAdjuntarArchivo = undefined;

    switch (tipoDoc) {
        case 1: //alta denuncia/queja
            identificador = 'altaDenunciaQueja';
            titulo = 'Adjuntar archivo';
            btnAdjuntarArchivo = globalBtnSeleccionarDenuncia;
            lblAdjuntarArchivo = globlaljQueryLblFichero;
            break;
        case 2: //seguimiento
            identificador = 'seguimiento';
            titulo = 'Adjuntar archivo';
            btnAdjuntarArchivo = globalBtnSeleccionarArchivoSeguimiento;
            lblAdjuntarArchivo = globlaljQueryLblFicheroSeguimiento;
            break;
        default:
            break;
    }

    controlarModalArchivos.cargarModal({
        identificador: identificador,
        titulo: titulo,
        seleccionar: {
            extensionesPermitidas: globalExtensionesValidas,
            tamanioMaximo: globalLimiteBytesPorArchivo,
            archivosPrecargados: function (archivoAnteriorNombre, archivoAnteriorEliminado, archivos) {
                if (archivos !== undefined && archivos.files.length > 0) {
                    var archivo = archivos.files[0];

                    btnAdjuntarArchivo.files = archivos.files;
                    lblAdjuntarArchivo.html(archivo.name);

                    globalArchivosSeleccionadosBuzon = [];
                    globalArchivosSeleccionadosBuzon.push({ nombre: archivo.name, file: archivo });
                } else if (archivoAnteriorEliminado.value == -1) {
                    btnAdjuntarArchivo.value = '';
                    btnAdjuntarArchivo.src = '';
                    lblAdjuntarArchivo.html('');
                    globalArchivosSeleccionadosBuzon = [];
                }
            }
        },
        cerrar: function () { }
    });
}