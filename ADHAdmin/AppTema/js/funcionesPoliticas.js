var globalDdlTipoComunicado = document.getElementById('ddlTipoComunicado');
var globalDdlEstatusProceso = document.getElementById('ddlEstatusProceso');
var globalTxtNombrePolitica = document.getElementById("txtNombrePolitica");
var globalTxtFechaVigorPolitica = document.getElementById("txtFechaVigorPolitica");
var globalTxtFechaVigenciaPolitica = document.getElementById("txtFechaVigenciaPolitica");
var globalCheckBoxObligatorio = document.getElementById("checkBoxObligatorio");
var globalDdlEstatusPolitica = document.getElementById("ddlEstatusPolitica");
var globalBtnGuardarPolitica = document.getElementById("btnGuardarPolitica");
var globalBtnSeleccionaPolitica = document.getElementById("btnSeleccionaPolitica");
var globalLblPolitica = $("#lblPolitica");
var globalIdEmpresaAnterior = document.getElementById("idEmpresaAnterior");
var globalIdCentroDeTrabajoAnterior = document.getElementById("idCentroDeTrabajoAnterior");
var globalCamposObligatoriosPoliticas = document.getElementById("camposObligatoriosPoliticas");
var globalSeleccionarCentroDeTrabajoAnterior = false;

/*Variables globales campos politicas*/

var globalLimiteBytesPorArchivo = 0;
var globalExtensionesValidas = "";
var archivoComunicadoPdf = [];
var idDoComp = 0;
var dataJson;
var base64PDF;
var tipoComunocadoActual;

/*************************************************************************************/
/*************************** FUNCIONES ***********************************************/
/*************************************************************************************/

function cargarFuncionesPoliticas() {
    obtenerDocsComplementarios();
    doAjax.filtrosPredeterminados(function () {
        muestraModuloPoliticas();
    });

    obtenerConfiguracionesGeneralesPoliticas();
    cargaTipoComunicado();
    cargaEstatusProceso();

    iniciaTablaBajaPoliticas();
    iniciaTablaConsultaPoliticas();
    iniciaTablaModificacionPoliticas();
}

/*Función que carga los tipos de comunicados*/
function cargaTipoComunicado() {
    doAjax.call(settings = {
        url: 'Servicios/ServicePoliticas.asmx/cargaTipoComunicado'
    },
    params = {},
    function success(response) {
        var i = 0;
        response.d.forEach(function (element) {
            globalDdlTipoComunicado.options[(i += 1)] = new Option(element.descDoc, element.idTipoDoc);
        });
    },
    function complete(response) { },
    showLoading = false);
}

function cargaEstatusProceso() {
    doAjax.call(settings = {
        url: 'Servicios/ServicePoliticas.asmx/cargarEstatusProcesos'
    },
    params = {},
    function success(response) {
        var i = 0;
        response.d.forEach(function (element) {
            globalDdlEstatusProceso.options[(i += 1)] = new Option(element.descripcion, element.idEstatusDoc);
        });
    },
    function complete(response) { },
    showLoading = false);
}

/*metodo que muestra el modulo seleccionado*/
function muestraModuloPoliticas() {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;

    doAjax.call(settings = {
        url: 'Servicios/ServiceUsuarios.asmx/obtenerTipoAccesoSesion'
    },
    params = {},
    function success(response) {
        var tipoAcceso = response.d;

        if (tipoAcceso != "Colaborador") {
            globalDdlCentroDeTrabajo.disabled = false;
        }
    },
    function complete(response) { },
    showLoading = true);

    switch (modulo) {
        case "Alta":
            document.getElementById("pnlAltaPolitica").style.display = 'block';
            document.getElementById("pnlBtnGuardar").style.display = 'block';
            globalCamposObligatoriosPoliticas.style.display = "block";
            break;
        case "Baja":
            document.getElementById("pnlBajaPolitica").style.display = 'block';
            globalCamposObligatoriosPoliticas.style.display = "block";
            break;
        case "Consulta":
            document.getElementById("pnlConsultaPoliticaTabla").style.display = 'block';
            globalCamposObligatoriosPoliticas.style.display = "block";

            if (ddlCentroDeTrabajo.value == 0) {
                buscaPoliticas();
            }
            break;
        case "Modificaciones":
            document.getElementById("pnlModificacionPoliticaTabla").style.display = 'block';
            document.getElementById("pnlAltaPolitica").style.display = 'none';
            document.getElementById("pnlInfoAdicionalMod").style.display = 'none';
            document.getElementById("pnlBotonesMod").style.display = 'none';
            document.getElementById("pnlAdjuntarArchivo").classList.remove('campos_importantes');
            globalCamposObligatoriosPoliticas.style.display = "block";
            break;
    }
}

/**Función que obtiene las configuraciones es de extensiones*/
/*permitidas para cargar un archivo y el tamaño máximo del archivo.*/
function obtenerConfiguracionesGeneralesPoliticas() {
    doAjax.call(settings = {
        url: 'Servicios/ServiceNom035.asmx/obtenerConfiguracionesGenerales'
    },
    params = { seccionName: 'POLITICAS', variable: '' },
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

/*Función que convierte a entero el valor del checkbox (Obligatorio)*/
function convertCheckValue() {
    return globalCheckBoxObligatorio.checked ? 1 : 0;
}

/*Función que valida que el archivo seleccionado no exceda el tamaño permitido.*/
function validaTamanoArchivo(size) {
    return size > globalLimiteBytesPorArchivo;
}

/*Función que carga el pdf y manda a variable* global el Base64*/
function cargaPDFPoliticas(fluUploadFile, lblUploadFile) {
    var file = fluUploadFile.files[0];
    var reader = new FileReader();
    if (!(new RegExp("(" + globalExtensionesValidas + ")$", "i").test(fluUploadFile.value))) {//validamos la extension 
        $("#" + lblUploadFile).html("Seleccionar archivo").css("font-weight", "");
        document.getElementById(fluUploadFile.id).value = "";
        document.getElementById(fluUploadFile.id).src = "";
        muestraMensajeGeneral("El formato del archivo debe ser: </br>" + globalExtensionesValidas.replace(/\|/g, ', ').replace(/\./g, ''), globalBtnGuardarPolitica.disabled)
    } else if (validaTamanoArchivo(file.size)) {//Se agrega validacion de tamaño de archivo.
        $("#" + lblUploadFile).html("Seleccionar archivo").css("font-weight", "");
        document.getElementById(fluUploadFile.id).value = "";
        document.getElementById(fluUploadFile.id).src = "";
        muestraMensajeGeneral("El archivo no debe ser mayor a " + formatFileSize(globalLimiteBytesPorArchivo), globalBtnGuardarPolitica.disabled)
    } else {
        reader.onloadend = function () {
            var base64 = reader.result.split(",");
            base64PDF = base64[1];
        }
        reader.readAsDataURL(file);
        $("#" + lblUploadFile).html(nombrePDF()).css("font-weight", "bold");
    }
}

/*Función para asignar el nombre al documetno del como se va a guardar*/
function nombrePDF() {
    var nombreArchivo;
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

    var tipoComunicado = globalDdlTipoComunicado.options[globalDdlTipoComunicado.selectedIndex].innerText;
    nombreArchivo = tipoComunicado + "_" + fecha.ddmmyyhsms();

    return nombreArchivo;
}

/*Función que busca notificaciones para baja*/
function buscaPoliticas() {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    var url = "";

    switch (modulo) {
        case "Alta":
            break;
        case "Baja":
            url = 'Servicios/ServicePoliticas.asmx/buscaPoliticasBaja';

            solicitudBuscarPoliticas(url);
            break;
        case "Consulta":
            doAjax.call(settings = {
                url: 'Servicios/ServiceUsuarios.asmx/obtenerTipoAccesoSesion'
            },
            params = {},
            function success(response) {
                var tipoAcceso = response.d;

                if (tipoAcceso == "Colaborador") {
                    url = 'Servicios/ServicePoliticas.asmx/obtenerPoliticasActivasConsulta';
                } else {
                    url = 'Servicios/ServicePoliticas.asmx/obtenerPoliticasConsulta';
                }

                solicitudBuscarPoliticas(url);
            },
            function complete(response) { },
            showLoading = true);
            break;
        case "Modificaciones":
            url = 'Servicios/ServicePoliticas.asmx/obtenerPoliticasModificacion';

            solicitudBuscarPoliticas(url);
            break;
    }
}

function solicitudBuscarPoliticas(url) {
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();

    if (idEmpresa > 0 && url != '') {
        var parametros = [];
        parametros[0] = idEmpresa;
        parametros[1] = globalDdlCentroDeTrabajo.value.trim();
        parametros[2] = 0;
        parametros[3] = '';
        parametros[4] = '';
        parametros[5] = '';
        parametros[6] = 0;
        parametros[7] = '';
        parametros[8] = 0;
        parametros[9] = idDoComp;
        parametros[10] = 1;//activo o inactivo

        doAjax.call(settings = {
            url: url
        },
        params = { parametros: parametros },
        function success(response) {
            tablaPoliticas(JSON.stringify(response));
        },
        function complete(response) { },
        showLoading = true);
    } else {
        $("#tablaBajaPoliticas").dataTable().fnClearTable();
        $("#tablaConsultaPoliticas").dataTable().fnClearTable();
        $("#tablaModificacionPoliticas").dataTable().fnClearTable();
    }
}

/*Función que llena la tabla dependiendo el modulo baja, consulta o modificación*/
function tablaPoliticas(data) {
    var parametros = validaModuloPoliticas();
    cursor = "style=cursor:pointer;";
    datajson = JSON.parse(data);
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;

    if (modulo == "Baja") {
        $("#tablaBajaPoliticas").DataTable().clear();
        var length = Object.keys(datajson.d).length;
        if (length > 0) {
            for (var i = 0; i < length; i++) {
                var baja = datajson.d[i];
                var newRow = "<span style=cursor:pointer;><img src=" + parametros[0] + "  " + "onclick=\"" + parametros[1] + "\(" + "\'" + baja.idDoComp + "\'" + ");\" class ='cursorBtnDelete' ></span>";
                $('#tablaBajaPoliticas').dataTable().fnAddData([
                    baja.estadisticaLectura,
                    baja.nombreDoc,
                    baja.entTipoComunicado.descDoc,
                    baja.fechaVigor,
                    baja.fechaVigencia,
                    baja.estatusProceso,
                    newRow
                ]);
            }
        } else {
            iniciaTablaBajaPoliticas();
        }

    } else if (modulo == "Consulta") {
        $("#tablaConsultaPoliticas").DataTable().clear();
        var length = Object.keys(datajson.d).length;
        if (length > 0) {
            for (var i = 0; i < length; i++) {
                var consulta = datajson.d[i];
                var newRow = "<span style=cursor:pointer;><img src=" + parametros[0] + "  " + "onclick=\"" + parametros[1] + "\(" + "\'" + consulta.idDoComp + "\'" + ", '');\" class ='cursorBtnDelete' ></span>";
                var newRow2 = "<span style=cursor:pointer;><a id='pdfTitle' " + "onclick=\"" + parametros[1] + "\(" + "\'" + consulta.idDoComp + "\'" + ", 'descarga' );\" download=" + consulta.nombreDoc.replace(/ /g, "_") + ".pdf" + " " + "/><img src=" + parametros[2] + " " + "class ='cursorBtnDelete' ></span>";
                var obligatorio = "";
                (consulta.obligatorio == 1 ? obligatorio = "Obligatorio" : obligatorio = "No Obligatorio")
                $('#tablaConsultaPoliticas').dataTable().fnAddData([
                    consulta.estadisticaLectura,
                    consulta.nombreDoc,
                    consulta.fechaVigor,
                    consulta.fechaVigencia,
                    consulta.estatusProceso,
                    obligatorio,
                    newRow,
                    newRow2
                ]);
            }
        } else {
            iniciaTablaConsultaPoliticas();
        }

    } else if (modulo == "Modificaciones") {
        $("#tablaModificacionPoliticas").DataTable().clear();
        var length = Object.keys(datajson.d).length;

        if (length > 0) {
            for (var i = 0; i < length; i++) {
                var modificacion = datajson.d[i];
                var obligatorio = (modificacion.obligatorio == 1 ? "Obligatorio" : "No Obligatorio");
                var newRow = "<span style=cursor:pointer;><img src=" + parametros[0] + "  " + "onclick=\"" + parametros[1] + "\(" + "\'" + modificacion.idDoComp + "\'" + ");\" class ='cursorBtnDelete' ></span>";

                $('#tablaModificacionPoliticas').dataTable().fnAddData([
                    modificacion.estadisticaLectura,
                    modificacion.nombreDoc,
                    modificacion.fechaVigor,
                    modificacion.fechaVigencia,
                    modificacion.estatusProceso,
                    obligatorio,
                    modificacion.estatus,
                    newRow
                ]);
            }
        } else {
            iniciaTablaModificacionPoliticas();
        }

    }

}

/*Función que manda imagen dependiendo modulo y funcion a realizar*/
function validaModuloPoliticas() {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    var parametrosModulo = [];

    switch (modulo) {
        case "Alta":
            break;
        case "Baja":
            parametrosModulo[0] = "AppTema/imagenes/icon-borrar.png";
            parametrosModulo[1] = "msjBorrarPolitica";
            break;
        case "Consulta":
            parametrosModulo[0] = "AppTema/imagenes/icon-consulta.png";
            parametrosModulo[1] = "obtenerPDFConsulta";
            parametrosModulo[2] = "AppTema/images/icon_descargar.png";
            break;
        case "Modificaciones":
            parametrosModulo[0] = "AppTema/imagenes/icon-editar.png";
            parametrosModulo[1] = "obtenerInfoPoliticaModificacion";
            break;
    }

    return parametrosModulo;
}

/*Función que limpia el formulario de politica*/
function limpiarFormularioPoliticas() {
    globalDdlTipoComunicado.value = 0;
    globalDdlEstatusProceso.value = 0;
    globalTxtNombrePolitica.value = '';
    globalTxtFechaVigorPolitica.value = '';
    globalTxtFechaVigenciaPolitica.value = '';
    globalCheckBoxObligatorio.checked = false;

    globalBtnSeleccionaPolitica.value = '';
    globalBtnSeleccionaPolitica.src = '';
    globalLblPolitica.html('');
    controlarModalArchivos.reiniciarContenedorModales();
}

/*Función para validar que la fecha vigor no sea mayor a fecha vigencia*/
function validaFechaSuperior() {
    var respuesta = true;
    var fechaVigor = globalTxtFechaVigorPolitica.value;
    var fechaVigencia = globalTxtFechaVigenciaPolitica.value;

    if (fechaVigor.trim().length > 0 && fechaVigencia.trim().length > 0) {
        fechaVigor = fechaVigor.replace(/^(\d{2})\/(\d{2})\/(\d{4})$/g, '$3/$2/$1');
        fechaVigencia = fechaVigencia.replace(/^(\d{2})\/(\d{2})\/(\d{4})$/g, '$3/$2/$1');

        fechaVigor = new Date(fechaVigor);
        fechaVigencia = new Date(fechaVigencia);

        respuesta = fechaVigor > fechaVigencia;
    }

    return respuesta;
}


/*************************************************************************************
****************************FUNCIONES PARA  MODULO DE ALTA****************************
**************************************************************************************/

/*Función que manda guardar los datos de la política*/
function guardarPolitica() {
    if (globalDdlEmpresa.value.trim() == "0") {
        muestraMensajeGeneral("Es necesario seleccionar una empresa.", globalBtnGuardarPolitica.disabled);
    } else if (globalDdlTipoComunicado.value.trim() == "0") {
        muestraMensajeGeneral("Es necesario seleccionar un tipo de comunicado.", globalBtnGuardarPolitica.disabled);
    } else if (globalDdlEstatusProceso.value.trim() == "0") {
        muestraMensajeGeneral("Es necesario seleccionar el estatus.", globalBtnGuardarPolitica.disabled);
    } else if (globalTxtNombrePolitica.value.trim() == "") {
        muestraMensajeGeneral("Es necesario ingresar el nombre del documento.", globalBtnGuardarPolitica.disabled);
    } else if (globalTxtFechaVigorPolitica.value.trim() == "") {
        muestraMensajeGeneral("Es necesario ingresar la fecha de vigor.", globalBtnGuardarPolitica.disabled);
    } else if (globalTxtFechaVigenciaPolitica.value.trim() == "") {
        muestraMensajeGeneral("Es necesario ingresar la fecha de vigencia.", globalBtnGuardarPolitica.disabled);
    } else if (globalBtnSeleccionaPolitica.files.length == 0) {
        muestraMensajeGeneral("Es necesario seleccionar un archivo.", globalBtnGuardarPolitica.disabled);
    } else if (validaFechaSuperior()) {
        muestraMensajeGeneral("La fecha de vigor no puede ser superior a la fecha de vigencia.", globalBtnGuardarPolitica.disabled);
    } else {
        var parametros = [];
        parametros[0] = doAjax.obtenerIdentificadorEmpresa();
        parametros[1] = globalDdlCentroDeTrabajo.value.trim();
        parametros[2] = globalDdlTipoComunicado.value.trim();
        parametros[3] = globalTxtNombrePolitica.value.trim();
        parametros[4] = globalTxtFechaVigorPolitica.value.trim();
        parametros[5] = globalTxtFechaVigenciaPolitica.value.trim();
        parametros[6] = convertCheckValue();
        parametros[7] = base64PDF;
        parametros[8] = globalDdlEstatusProceso.value.trim();
        parametros[9] = idDoComp;
        parametros[10] = 1;

        doAjax.call(settings = {
            url: 'Servicios/ServicePoliticas.asmx/guardarPolitica'
        },
        params = { parametros: parametros },
        function success(response) {
            if (response.d == -1) {
                var tipoComunicado = globalDdlTipoComunicado.options[globalDdlTipoComunicado.selectedIndex].innerText;

                muestraMensajeGeneral("Se han alcanzado el número máximo de documentos para: " + tipoComunicado + "\n por favor elimine un documento existente para poder agregar el siguiente.", globalBtnGuardarPolitica.disabled);
            } else {
                muestraMensajeGeneral("Política registrada con exito.", globalBtnGuardarPolitica.disabled);
                limpiarFormularioPoliticas();
            }
        },
        function complete(response) { },
        showLoading = true);
    }
}

/*************************************************************************************
*****************************FUNCIONES PARA MODULO DE BAJA****************************
**************************************************************************************/

/*Función que manda mensaje* seguro inactivar la politica
*/
function msjBorrarPolitica(idDoCompo) {
    idDoComp = idDoCompo;
    document.getElementById('mensajeBorrarPolitica').style.display = 'block'
}

/*Función que oculta mensaje de borrar politica*/
function cancelarBorradoPolitica() {
    document.getElementById('mensajeBorrarPolitica').style.display = 'none'
}

/*Función que manda a cambiar estatus a inactivo a una politica*/
function borrarPolitica() {
    doAjax.call(settings = {
        url: 'Servicios/MasterService.asmx/obtenerIdEmpresaSesion'
    },
    params = {},
    function success(response) {
        if (response.d > 0) {
            document.getElementById('mensajeBorrarPolitica').style.display = 'none'
            muestraMensajeGeneral("La política se borro con exito.", globalBtnGuardarPolitica.disabled);
            buscaPoliticas();
        }
    },
    function complete(response) { },
    showLoading = true);
}

/*************************************************************************************
***************************FUNCIONES PARA MODULO DE CONSULTA**************************
**************************************************************************************/

/*Función que muestra el pdf a consultar*/
function obtenerPDFConsulta(idDoCompo, descarga) {
    idDoComp = idDoCompo;
    let idEmpresa = doAjax.obtenerIdentificadorEmpresa();

    doAjax.call(settings = {
        url: 'Servicios/ServicePoliticas.asmx/obtenerPolitica'
    },
    params = { idDoComp: idDoComp, idEmpresa: idEmpresa },
    function success(response) {
        var infoDoc = response.d;

        var urlArchivo = generarObjectURL(infoDoc.docBinarioStr, 'application/pdf');

        if (descarga == "descarga") {
            var element = document.createElement('a');
            element.setAttribute("href", urlArchivo);
            element.setAttribute("download", infoDoc.docBinarioStr);
            element.download = infoDoc.nombreDoc.replace(/\s/g, "_") + '.pdf';
            element.style.display = 'none';
            document.body.appendChild(element);

            element.click();

            document.body.removeChild(element);
        } else {
            document.getElementById("lblNombreDocumento").innerHTML = infoDoc.entTipoComunicado.descDoc;

            var embedContent = document.getElementById("divEmbedContent");
            if (embedContent.firstChild != undefined && embedContent.firstChild != null &&
                embedContent.firstChild.nodeName == 'EMBED') {
                embedContent.removeChild(embedContent.firstChild);
            }

            var embed = document.createElement('embed');
            embed.type = 'application/pdf';
            embed.style = 'width: 100%; height: 100%';
            embed.src = urlArchivo;
            embedContent.appendChild(embed);

            document.getElementById("pdfConsultaComunicado").style.display = "block";
        }
    },
    function complete(response) { },
    showLoading = true);
}

/*Función que muestra el pdf cargado actual*/
function consultaPDFActual() {
    var idDoComp = document.getElementById("idDoComp").value;

    obtenerPDFConsulta(idDoComp, 'consultar');
}

/*Función que culta el comunicado que se consulto */
function ocultaComunicado() {
    doAjax.call(settings = {
        url: 'Servicios/ServicePoliticas.asmx/guardarLecturaPorDoc'
    },
    params = { idDoComp: idDoComp, idEmpleado: 0, clave: 1 },
    function success(response) { },
    function complete(response) {
        document.getElementById("pdfConsultaComunicado").style.display = "none";
    },
    showLoading = true);
}

/*************************************************************************************/
/**************************FUNCIONES PARA MODULO DE MODIFICAR**************************/
/**************************************************************************************/

/*Función que muestra la informacion a modificar*/
function obtenerInfoPoliticaModificacion(idPolitica) {
    globalIdEmpresaAnterior.value = doAjax.obtenerIdentificadorEmpresa();
    globalIdCentroDeTrabajoAnterior.value = globalDdlCentroDeTrabajo.value;

    idDoComp = idPolitica;

    var length = Object.keys(datajson.d).length;
    if (length > 0) {
        var modifica = datajson.d.find(item => item.idDoComp == idPolitica);

        if (modifica != null) {
            if ($('select#' + globalDdlEmpresa.id + ' > option[value="' + modifica.idEmpresa + '"]').length > 0) {
                globalDdlEmpresa.value = modifica.idEmpresa;
                globalDdlSubEmpresa.value = 0;
            } else if ($('select#' + globalDdlSubEmpresa.id + ' > option[value="' + modifica.idEmpresa + '"]').length > 0) {
                globalDdlSubEmpresa.value = modifica.idEmpresa;
            }

            globalDdlCentroDeTrabajo.value = modifica.idCentroDeTrabajo;

            tipoComunocadoActual = modifica.entTipoComunicado.descDoc;
            (modifica.estatus == "ACTIVO" ? globalDdlEstatusPolitica.value = 1 : globalDdlEstatusPolitica.value = 0)
            globalDdlTipoComunicado.value = modifica.entTipoComunicado.idTipoDoc;
            globalTxtNombrePolitica.value = modifica.nombreDoc;
            globalTxtFechaVigorPolitica.value = modifica.fechaVigor;
            globalTxtFechaVigenciaPolitica.value = modifica.fechaVigencia;
            (modifica.obligatorio == 1 ? globalCheckBoxObligatorio.checked = true : globalCheckBoxObligatorio.checked = false)
            document.getElementById("idDoComp").value = modifica.idDoComp;
            globalDdlEstatusProceso.value = modifica.entEstatusProceso.idEstatusDoc;
        }
    }

    document.getElementById("pnlModificacionPoliticaTabla").style.display = "none";
    document.getElementById("pnlAltaPolitica").style.display = 'block';
    document.getElementById("pnlInfoAdicionalMod").style.display = 'block';
    document.getElementById("pnlBotonesMod").style.display = 'block';
}

/*Función que regresa a la tabla de modificaciones*/
function regresarModificacion() {
    revertirFiltros();

    muestraModuloPoliticas();
    globalBtnSeleccionaPolitica.value = '';
    globalBtnSeleccionaPolitica.src = '';
    globalLblPolitica.html('');
    controlarModalArchivos.reiniciarContenedorModales();
}

/*Función que oculta mensaje de modificar politica*/
function cancelarModificarPolitica() {
    document.getElementById("mensajeModificarPolitica").style.display = "none";
}

/*Función valida que se llenen campos obligatorios para modificar politica*/
function validaFormularioModificaPolitica() {
    if (globalDdlEmpresa.value.trim() == "0") {
        muestraMensajeGeneral("Es necesario seleccionar una empresa.", globalBtnGuardarPolitica.disabled);
    } else if (globalDdlTipoComunicado.value.trim() == "0") {
        muestraMensajeGeneral("Es necesario seleccionar un tipo de comunicado.", globalBtnGuardarPolitica.disabled);
    } else if (globalDdlEstatusProceso.value.trim() == "0") {
        muestraMensajeGeneral("Es necesario seleccionar el estatus.", globalBtnGuardarPolitica.disabled);
    } else if (globalTxtNombrePolitica.value.trim() == "") {
        muestraMensajeGeneral("Es necesario ingresar el nombre del documento.", globalBtnGuardarPolitica.disabled);
    } else if (globalTxtFechaVigorPolitica.value.trim() == "") {
        muestraMensajeGeneral("Es necesario ingresar la fecha de vigor.", globalBtnGuardarPolitica.disabled);
    } else if (globalTxtFechaVigenciaPolitica.value.trim() == "") {
        muestraMensajeGeneral("Es necesario ingresar la fecha de vigencia.", globalBtnGuardarPolitica.disabled);
    } else if (validaFechaSuperior()) {
        muestraMensajeGeneral("La fecha de vigor no puede ser superior a la fecha de vigencia.", globalBtnGuardarPolitica.disabled);
    } else {
        document.getElementById("mensajeModificarPolitica").style.display = "block";
    }
}

/*Función que modifica la politica*/
function modificarPolitica() {
    document.getElementById("mensajeModificarPolitica").style.display = "none";
    let idEmpresa = doAjax.obtenerIdentificadorEmpresa();

    var parametros = [];
    parametros[0] = idEmpresa;
    parametros[1] = globalDdlCentroDeTrabajo.value.trim();
    parametros[2] = globalDdlTipoComunicado.value.trim();
    parametros[3] = globalTxtNombrePolitica.value.trim();
    parametros[4] = globalTxtFechaVigorPolitica.value.trim();
    parametros[5] = globalTxtFechaVigenciaPolitica.value.trim()
    parametros[6] = convertCheckValue();
    parametros[7] = base64PDF;
    parametros[8] = globalDdlEstatusProceso.value.trim();
    parametros[9] = idDoComp;
    parametros[10] = globalDdlEstatusPolitica.value;

    if (base64PDF == undefined || base64PDF == null || base64PDF == '') {
        doAjax.call(settings = {
            url: 'Servicios/ServicePoliticas.asmx/obtenerPolitica'
        },
         params = { idDoComp: idDoComp, idEmpresa: idEmpresa },
         function success(response) {
             if (response != null && response.d.docBinarioStr != null) {
                 parametros[7] = response.d.docBinarioStr;

                 solicitudModificarPolitica(parametros);
             }
         },
         function complete(response) { },
         showLoading = true);
    } else {
        solicitudModificarPolitica(parametros);
    }
}

function solicitudModificarPolitica(parametros) {
    doAjax.call(settings = {
        url: 'Servicios/ServicePoliticas.asmx/modificaPolitica'
    },
    params = { parametros: parametros },
    function success(response) {
        if (response.d > 0) {
            limpiarFormularioPoliticas();
            revertirFiltros();
            muestraModuloPoliticas();
            muestraMensajeGeneral("Política modificada con exito.", globalBtnGuardarPolitica.disabled);
        }
    },
    function complete(response) { },
    showLoading = true);
}

function revertirFiltros() {
    if ($('select#' + globalDdlEmpresa.id + ' > option[value="' + globalIdEmpresaAnterior.value + '"]').length > 0) {
        globalDdlEmpresa.value = globalIdEmpresaAnterior.value;
        globalDdlSubEmpresa.value = 0;
        globalDdlSubEmpresa.onchange();
    } else if ($('select#' + globalDdlSubEmpresa.id + ' > option[value="' + globalIdEmpresaAnterior.value + '"]').length > 0) {
        globalDdlSubEmpresa.value = globalIdEmpresaAnterior.value;
        globalDdlSubEmpresa.onchange();
    } else {
        globalDdlSubEmpresa.value = 0;
        globalDdlSubEmpresa.onchange();
    }

    globalSeleccionarCentroDeTrabajoAnterior = true;
}

function controlarCargaDeArchivos(tipoDoc) {
    switch (tipoDoc) {
        case 1: //politica
            controlarModalArchivos.cargarModal({
                identificador: 'politica',
                titulo: 'Adjuntar archivo',
                seleccionar: {
                    extensionesPermitidas: globalExtensionesValidas,
                    tamanioMaximo: globalLimiteBytesPorArchivo,
                    archivosPrecargados: function (archivoAnteriorNombre, archivoAnteriorEliminado, archivos) {
                        if (archivos !== undefined && archivos.files.length > 0) {
                            var archivo = archivos.files[0];

                            globalBtnSeleccionaPolitica.files = archivos.files;
                            globalLblPolitica.html(archivo.name);

                            var reader = new FileReader();
                            reader.onloadend = function () {
                                var base64 = reader.result.split(",");
                                base64PDF = base64[1];
                            }
                            reader.readAsDataURL(archivo);
                        } else if (archivoAnteriorEliminado.value == -1) {
                            globalBtnSeleccionaPolitica.value = '';
                            globalBtnSeleccionaPolitica.src = '';
                            globalLblPolitica.html('');
                            base64PDF = '';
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

/*Objeto con funciones onchage por campo.*/
var politicasOnChange = {
    empresa: function () {
        doAjax.filtroSubempresa();

        buscaPoliticas();
    },
    subempresa: function () {
        doAjax.filtoCentroDeTrabajo({ idEmpresa: doAjax.obtenerIdentificadorEmpresa() }, function () {
            if (globalSeleccionarCentroDeTrabajoAnterior) {
                globalDdlCentroDeTrabajo.value = globalIdCentroDeTrabajoAnterior.value;
            }

            buscaPoliticas();
        });
    },
    centroDeTrabajo: function () {
        buscaPoliticas();
    },
    tipoComunicado: function () {
    }
}