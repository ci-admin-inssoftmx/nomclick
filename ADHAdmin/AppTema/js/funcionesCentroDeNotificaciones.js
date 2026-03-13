/*Variables Globales*/
var idDoCompGlobal;

function validacionesInicialesNotificacion() {
    obtenerDocsComplementarios();
    obtieneNotificaciones();
    iniciaTablaNotificacionesPatron();
    iniciaTablaNotificacionesTrabajador();
    fn_obtenerCentrosDeTrabajoAsignados();
}

function fn_obtenerCentrosDeTrabajoAsignados() {
    doAjax.call(settings = {
        url: 'Servicios/ServiceUsuarios.asmx/obtenerCentrosDeTrabajoAsignados'
    },
    params = { operacion: 1 },
    function success(response) {

        if (response.d != null && response.d.length > 1) {
            var htmlUlMaster = ' <ul class="list-group">{lista_centro}</ul>';
            var htmlCentrosMaster = '';
            response.d.forEach(function (element) {
                htmlCentrosMaster = htmlCentrosMaster + fn_creaListaCentrosDeTrabajoMaster(element);
            });
            htmlUlMaster = htmlUlMaster.replace('{lista_centro}', htmlCentrosMaster);
            fn_muestraAlertaCentrosDeTrabajoPatron(htmlUlMaster);
        }
    },
    function complete(response) { },
    showLoading = true);
}

function fn_creaListaCentrosDeTrabajoMaster(element) {
    var idradio = 'idRadio_' + element.idCentroDeTrabajo;
    var idLbl = 'idLbl_' + element.idCentroDeTrabajo;

    var htmlList = '<li class="list-unstyled"> <div class="custom-controles custom-radio2">'
                   + ' <input type="radio" id=' + idradio + ' name="radioCentroSesionPatron" class="custom-controles-input" '
                   + ' value="' + element.idCentroDeTrabajo + '" /> '
                   + ' <label  id=' + idLbl + ' class="custom-controles-label" for=' + idradio + '><h4>'
                   + '' + (globalEsInstanciaSindicato ? element.jerarquiaCT : element.nombre) + '  </h4> </label>'
                   + '</div>'
                   + '</li>';
    return htmlList;

}

/*funcion que obtiene las notificaciones*/
function obtieneNotificaciones() {
    doAjax.call(settings = {
        url: 'Servicios/ServiceCentroDeNotificaciones.asmx/obtieneNotificaciones'
    },
    params = {},
    function success(response) {
        controlarTipoAcceso(JSON.stringify(response));
    },
    function complete(response) { },
    showLoading = true);
}

function controlarTipoAcceso(info) {
    doAjax.call(settings = {
        url: 'Servicios/ServiceUsuarios.asmx/obtenerTipoAccesoSesion'
    },
    params = {},
    function success(response) {

        var tipoAcceso = response.d;

        if (tipoAcceso != "Colaborador") {
            document.getElementById("ocultaTablaNotificacionPatron").style.display = "block";


            tablaNotificacionesPatron(info);
        } else {
            document.getElementById("ocultaTablaNotificacionTrabajador").style.display = "block";

            tablaNotificacionesTrabajador(info);
        }
    },
    function complete(response) { },
    showLoading = true);
}



/*funcion para mostrar tabla de notificaciones para Patron*/
function tablaNotificacionesPatron(data) {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    var parametros = [];

    switch (modulo) {
        case "Alta":
            break;
        case "Baja":
            break;
        case "Consulta":
            parametros[0] = "AppTema/imagenes/icon-consulta.png";
            parametros[1] = "obtenerInfoNotificacionPatron";
            break;
        case "Modificaciones":
            break;
    }

    cursor = "style=cursor:pointer;";
    var datajson = JSON.parse(data);
    $("#tablaNotificacionesPatron").DataTable().clear();
    var length = Object.keys(datajson.d).length;
    var now = new Date();
    if (length > 0) {
        for (var i = 0; i < length; i++) {
            var newRow
            var notificacion = datajson.d[i];
            if (notificacion.tipoDeNotificacion == "Cuestionario") {
                newRow = "<span style=cursor:pointer;><img src=" + parametros[0] + "  " + "onclick=\"" + parametros[1] + "\(" + "\'" + notificacion.tipoDeNotificacion + "\'" + ", " + "\'" + notificacion.tipoDeNotificacion + "\'" + ");\" class ='cursorBtnDelete' ></span>";
            } else if (notificacion.tipoDeNotificacion == "Queja") {
                newRow = "";
            } else {
                newRow = "<span style=cursor:pointer;><img src=" + parametros[0] + "  " + "onclick=\"" + parametros[1] + "\(" + "\'" + notificacion.idDoComp + "\'" + ", " + "\'" + notificacion.tipoDeNotificacion + "\'" + ");\" class ='cursorBtnDelete' ></span>";
            }

            $('#tablaNotificacionesPatron').dataTable().fnAddData([
                notificacion.fecha,
                notificacion.tipoDeNotificacion,
                notificacion.nombreNotificacion,
                notificacion.empresa,
                notificacion.subEmpresa,
                notificacion.centroDeTrabajo,
                notificacion.estatus,
                notificacion.obligatorio,
                newRow
            ]);
        }
        document.getElementById("ocultaTablaNotificacionPatron").style.display = 'block';
    } else {
        iniciaTablaNotificacionesPatron();
    }

}

/*funcion para mostrar tabla de notificaciones para trabajador*/
function tablaNotificacionesTrabajador(data) {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    var parametros = [];

    switch (modulo) {
        case "Alta":
            break;
        case "Baja":
            break;
        case "Consulta":
            parametros[0] = "AppTema/imagenes/icon-consulta.png";
            parametros[1] = "obtenerInfoNotificacionTrabajador";
            break;
        case "Modificaciones":
            break;
    }

    cursor = "style=cursor:pointer;";
    var datajson = JSON.parse(data);
    $("#tablaNotificacionesTrabajador").DataTable().clear();
    var length = Object.keys(datajson.d).length;
    var now = new Date();
    if (length > 0) {
        for (var i = 0; i < length; i++) {
            var newRow
            var notificacion = datajson.d[i];
            if (notificacion.tipoDeNotificacion == "Cuestionario") {
                newRow = "<span style=cursor:pointer;><img src=" + parametros[0] + "  " + "onclick=\"" + parametros[1] + "\(" + "\'" + notificacion.tipoDeNotificacion + "\'" + ", " + "\'" + notificacion.tipoDeNotificacion + "\'" + ");\" class ='cursorBtnDelete' ></span>";
            } else {
                newRow = "<span style=cursor:pointer;><img src=" + parametros[0] + "  " + "onclick=\"" + parametros[1] + "\(" + "\'" + notificacion.idDoComp + "\'" + ", " + "\'" + notificacion.tipoDeNotificacion + "\'" + ");\" class ='cursorBtnDelete' ></span>";
            }

            $('#tablaNotificacionesTrabajador').dataTable().fnAddData([
                notificacion.fecha,
                notificacion.tipoDeNotificacion,
                notificacion.nombreNotificacion,
                notificacion.estatus,
                notificacion.obligatorio,
                newRow
            ]);
        }
        document.getElementById("ocultaTablaNotificacionTrabajador").style.display = 'block';
    } else {
        iniciaTablaNotificacionesTrabajador();
    }

}

/*funcion que mostrara la informacion de la notificacion seleccionada del trabajador*/
function obtenerInfoNotificacionTrabajador(idDoComp, tipoComunicado) {
    if (tipoComunicado == "Cuestionario") {
        location.href = "./WfIdentificacion.aspx?accion=8";
    } else if (tipoComunicado == "Evento" || tipoComunicado == "Recomendación") {
        location.href = "./WfPrevencion.aspx?accion=3&preTra=" + idDoComp;
    } else if (tipoComunicado == "Queja") {
        location.href = "./WfBuzonDeQuejas.aspx?accion=3&tk=" + idDoComp;
    } else {
        obtenerPDFConsulta(idDoComp);
    }
}

/*funcion que mostrara la informacion de la notificacion seleccionada del patron*/
function obtenerInfoNotificacionPatron(idDocComp, identificadpr) {
    if (identificadpr == "Cuestionario") {
        location.href = "./WfIdentificacion.aspx?accion=8";
    } else {
        obtenerPDFConsulta(idDocComp);
    }
}

/*Función que muestra el pdf a consultar*/
function obtenerPDFConsulta(idDoComp) {
    idDoCompGlobal = idDoComp;

    doAjax.call(settings = {
        url: 'Servicios/ServicePoliticas.asmx/obtenerPolitica'
    },
    params = { idDoComp: idDoComp, idEmpresa: -1 },
    function success(response) {
        var infoDoc = response.d;

        document.getElementById("lblNombreDocumentoNotificacion").innerHTML = infoDoc.entTipoComunicado.descDoc;

        var urlArchivo = generarObjectURL(infoDoc.docBinarioStr, 'application/pdf');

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

        document.getElementById("pdfConsultaComunicadoNotificacion").style.display = "block";
    },
    function complete(response) { },
    showLoading = true);
}

/*Función que culta el comunicado que se consulto*/
function ocultaComunicadoNotificacionPolitica() {
    doAjax.call(settings = {
        url: 'Servicios/ServicePoliticas.asmx/guardarLecturaPorDoc'
    },
    params = { idDoComp: idDoCompGlobal, idEmpleado: 0, clave: 1 },
    function success(response) { },
    function complete(response) {
        document.getElementById("pdfConsultaComunicadoNotificacion").style.display = "none";
        obtieneNotificaciones();
    },
    showLoading = true);
}