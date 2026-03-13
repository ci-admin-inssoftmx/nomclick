var globalNombreModulo = '';

/*
variables globales para herramientas
*/
var globalPanelHerramientas = document.getElementById("panelHerramientas");
var globalDivOcultaHerramientas = document.getElementById("tablaOcultaHerramientas");
var jqueryTablaHerramientas = $("#tablaHerramientas");
var jqueryTablaHijaHerramientas = null;
var globalPanelHerramientasSub;
var jqueryTablaAcciones = null;
var globalPanelAcciones;
var jqueryTablaSubSubModulos = null;
var globalPanelSubSubModulos;
/*
variables globales para preguntasFrecuentes
*/
var globalPanelPreguntasFrecuentes = document.getElementById("panelPreguntasFrecuentes");
var globalDivOcultaPreguntasFrecuentes = document.getElementById("tablaOcultaPreguntasFrecuentes");
var jqueryTablaPreguntasFrecuentes = $("#tablaPreguntasFrecuentes");

/*
variables globales para Videos nom035
*/
var globalPanelVideosNom035 = document.getElementById("panelVideosNom035");
var globalDivOcultaVideosNom035 = document.getElementById("tablaOcultaVideosNom035");
var jqueryTablaVideosNom035 = $("#tablaVideosNom035");
var globalPanelVisualizadorDeVideos = document.getElementById("panelVisualizadorDeVideos");
var globalVideo = document.getElementById("video");
var globalMensajeVideo = document.getElementById("mensajeVideo");


/*
** Función que obtine el catálogo de tipos de envio.
*/
function fn_iniciaFuncionesGeneralesAyuda() {
    fn_iniciaTablasAyuda();
    globalNombreModulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    muestraModuloAyuda();
}

function muestraModuloAyuda() {
    switch (globalNombreModulo) {
        case "Herramienta":
            fn_obtenerModulosHerramienta();
            break;
        case "NOM035":
            fn_obtenerVideosNom035();
            break;
        case "PreguntasFrecuentes":
            fn_obtenerPreguntasFrecuentes();
            break;
    }
}

function fn_obtenerModulosHerramienta() {
    doAjax.call(settings = {
        url: 'Servicios/ServiceUsuarios.asmx/obtenerTipoAccesoSesion'
    },
    params = {},
    function success(response) {
        var tipoAcceso = response.d;

        fn_cargarHerramientas(tipoAcceso)
    },
    function complete(response) { },
    showLoading = true);
}

function fn_cargarHerramientas(tipoAcceso) {
    doAjax.call(settings = {
        url: 'Servicios/ServiceAyuda.asmx/obtenerModulosHerramienta'
    },
    params = {},
    function success(response) {
        fn_llenarTablaHerramienta(JSON.stringify(response), tipoAcceso);
    },
    function complete(response) { },
    showLoading = true);
}

function fn_obtenerVideosNom035() {
    doAjax.call(settings = {
        url: 'Servicios/ServiceAyuda.asmx/obtenerVideosNom035'
    },
    params = {},
    function success(response) {
        fn_llenarTablaVideosNom035(JSON.stringify(response));
    },
    function complete(response) { },
    showLoading = true);
}

function fn_obtenerPreguntasFrecuentes() {
    doAjax.call(settings = {
        url: 'Servicios/ServiceAyuda.asmx/obtenerPreguntasFrecuentes'
    },
    params = {},
    function success(response) {
        fn_llenarTablaPreguntasFrecuentes(JSON.stringify(response));
    },
    function complete(response) { },
    showLoading = true);
}

function fn_llenarTablaVideosNom035(data) {
    var parametros = [];
    parametros[0] = "AppTema/images/icon-play-ayuda.png";
    parametros[1] = "fn_VisualizarVideo";
    var datajson = JSON.parse(data);
    jqueryTablaVideosNom035.DataTable().clear().draw();
    var length = Object.keys(datajson.d).length;
    for (var i = 0; i < length; i++) {
        var video = datajson.d[i];
        var videoo;
        var nombreTemaRow = "<label class='tool2'>" + video.nombreTema + "<samp class='tool2text text-justify'>" + video.mensaje + "</samp></label>"

        if ("" != video.urlVideo) {
            videoo = "<span style=cursor:pointer;><img src=" + parametros[0] + "  " + "onclick=\"" + parametros[1] + "\(" + "\'" + video.urlVideo + "\'," + "\'" + video.mensajeVideo + "\'" + ");\" class ='cursorBtnDelete' ></span>";
        } else {
            videoo = "<span style=cursor:pointer;></span>";
        }

        jqueryTablaVideosNom035.dataTable().fnAddData([
          nombreTemaRow,
          videoo
        ]);
    }
    globalPanelVideosNom035.style.display = 'block';
}


function fn_llenarTablaHerramienta(data, tipoAcceso) {
    var parametrosPdf = [];
    parametrosPdf[0] = "AppTema/images/icon_descargar.png";
    parametrosPdf[1] = "fn_VisualizarPdf";
    var parametrosVideo = [];
    parametrosVideo[0] = "AppTema/images/icon-play-ayuda.png";
    parametrosVideo[1] = "fn_VisualizarVideo";
    var datajson = JSON.parse(data);
    jqueryTablaHerramientas.DataTable().clear().draw();
    var length = Object.keys(datajson.d).length;

    for (var i = 0; i < length; i++) {
        var modulo = datajson.d[i];

        var nombreModulo = "<label class='tool2'>" + modulo.modulo + "</label>";
        var nombreSubModulo = "<label class='tool2'>" + modulo.subModulo + "<samp class='tool2text text-justify'>" + modulo.tooltip + "</samp></label>";
        var opcion = "<label class='tool2'>" + modulo.opcion + "<samp class='tool2text text-justify'>" + modulo.tooltip + "</samp></label>";
        var video = "<span style=cursor:pointer;><img src=" + parametrosVideo[0] + "  " + "onclick=\"" + parametrosVideo[1] + "\(" + "\'" + modulo.video + "\'," + "\'" + modulo.mensaje + "\'" + ");\" class ='cursorBtnDelete' ></span>";
        var pdf = "<span style=cursor:pointer;><img src=" + parametrosPdf[0] + "  " + "onclick=\"" + parametrosPdf[1] + "\(" + "\'" + modulo.pdf + "\'" + ");\" class ='cursorBtnDelete' ></span>";
        if ("Master" == tipoAcceso) {

            if ("TRABAJADOR" == modulo.modulo) {
                nombreModulo = "<label class='tool2'>ADMINISTRADOR</label>";
            }
            if ("CARGA INDIVIDUAL" == modulo.subModulo) {
                nombreSubModulo = "<label class='tool2'>ADMINISTRADOR DE LA PLATAFORMA<samp class='tool2text text-justify'>" + modulo.tooltip + "</samp></label>";
            } else if ("USUARIOS" == modulo.subModulo) {
                nombreSubModulo = "<label class='tool2'>USUARIOS Y CONTRASEÑAS<samp class='tool2text text-justify'>" + modulo.tooltip + "</samp></label>";
            }
        }

        jqueryTablaHerramientas.dataTable().fnAddData([
         nombreModulo,
         nombreSubModulo,
         opcion,
         video,
         pdf
        ]);
    }

    if ("Master" == tipoAcceso) {
        $('#tablaHerramientas tbody tr :nth-child(3)').hide();
        document.getElementById("td-opcion").style.display = 'none';
    }

    globalPanelHerramientas.style.display = 'block';
}

function fn_llenarTablaPreguntasFrecuentes(data) {
    var datajson = JSON.parse(data);
    jqueryTablaPreguntasFrecuentes.DataTable().clear().draw();
    var length = Object.keys(datajson.d).length;
    for (var i = 0; i < length; i++) {
        var preguntaFrecuente = datajson.d[i];
        jqueryTablaPreguntasFrecuentes.dataTable().fnAddData([
          fn_regresarHtmlPreguntasFrecuentes(preguntaFrecuente)
        ]);

    }
    globalPanelPreguntasFrecuentes.style.display = 'block';
}

function fn_regresarHtmlPreguntasFrecuentes(preguntaFrecuente) {
    return '<div class="col-md-12 c-ext">' +
        '<div class="d-flex flex-wrap">' +
            '<h4 class="colorgray mb-2 col-md-12 text-justify">' + preguntaFrecuente.pregunta + '</h4>' +
            '<p class="col-md-12 text-justify">' + preguntaFrecuente.respuesta + '</p>' +
        '</div>' +
    '</div>';
}




function fn_VisualizarVideo(urlVideo, mensajeVideo) {
    globalVideo.src = urlVideo;
    globalMensajeVideo.innerHTML = mensajeVideo
    globalPanelVisualizadorDeVideos.style.display = "block";
}
function fn_VisualizarPdf(urlPdf) {
    window.open(urlPdf, "_blank");
}

function fn_CerrarModalVideo() {
    globalVideo.src = '';
    globalPanelVisualizadorDeVideos.style.display = "none";
}