///*-----------------------------------------------------------------------
//------------------------Variables globales Identificacion----------------
//-------------------------------------------------------------------------*/
//var globalModulo = document.getElementById("ContentPlaceHolder1_modulo");
//var globalIdEnvio = document.getElementById("idEnvio");
//var globalEstatusEnvio = document.getElementById("estatusEnvio");

///*-----------------------------------------------------------------------
//------------------------Variables de consulta----------------------------
//-------------------------------------------------------------------------*/
//var GolablLblNoTrabajador  =  document.getElementById("lblNoTrabajador");
//var GolablLblNomTrabajador = document.getElementById("lblNomTrabajador");
//var GolablLblDeptSeccArea  = document.getElementById("lblDeptSeccArea");
//var GolablLblEmpresa       = document.getElementById("lblEmpresa");
//var GolablLblSubEmpresa    = document.getElementById("lblSubEmpresa");
//var GolablLblCentroDeTrab  = document.getElementById("lblCentroDeTrab");
//var GolabllblRC            = document.getElementById("lblRC");
//var GolablLblFolio         = document.getElementById("lblFolio");
//var GolablImgDescargarCuestionario = document.getElementById('idDescargarCuestionario')

//var parametrosAjaxConfiguracion = {};
//parametrosAjaxConfiguracion.type = "POST";
//parametrosAjaxConfiguracion.dataType = 'json';
//parametrosAjaxConfiguracion.contentType = 'application/json;charset=utf-8';
//var parametrosAjaxDatos = {};
//var requiereValoracionMedica = [];
//var mostrarPreguntas = [];
//var recargarLimpiarBuscador = 0;
//function fn_Iniciar() {
//    fn_LlamarServiciosPorAccion();
//}
//function fn_OcultarMostrarContenidoTabs() {
//    $('a[data-toggle="tab"]').on('show.bs.tab', function (e) {
//        var href = e.relatedTarget.getAttribute("href");
//        if ($(href).hasClass('active')) {
//            $(href).removeClass('active');
//        }
//    });

//    $('a[data-toggle="tab"]').click(function (e) {

//        if ($(this).hasClass('disabled')) {

//            e.preventDefault();

//            e.stopPropagation();

//            e.stopImmediatePropagation();

//            return false;

//        }
//    });

//    $('.btnSiguiente').click(function (event) {
//        var idCompuestoSeccion = $(this).parent().parent().attr('id').split('-');
//        var idGuia = idCompuestoSeccion[1];
//        var idSeccion = idCompuestoSeccion[2];
//        var seccionDeterminante = $(this).parent().parent().find('input[name="determinaSeccion"]');
//        var longitudPreguntas = $(this).parent().parent().find('[id^=preguntaXseccion' + idSeccion + ']').length;
//        var longitudRespuestas = $(this).parent().parent().find('input[name^="pregunta"]:checked').length;
//        if (idGuia ==1 && idSeccion == 1) {
//            longitudPreguntas -= 1
//        }
//        if (longitudRespuestas === longitudPreguntas) {

//            fn_FuncionalidadSeccionDeterminante(seccionDeterminante, idGuia, idSeccion);
//        }else{
//            muestraMensajeGeneral("Favor de responder todas las preguntas anteriores para poder continuar.", true);
//        }
//    });

//    $('.btnAnterior').click(function () {
//        $('#nav-sub-tab > .active').prev('a[data-toggle="tab"]').tab('show');;
//    });

//    $('.btnGuardar').click(function () {
//        var idCompuestoSeccion = $(this).parent().parent().attr('id').split('-');
//        var idGuia = idCompuestoSeccion[1];
//        var idSeccion = idCompuestoSeccion[2];
//        var seccionDeterminante = $(this).parent().parent().find('input[name="determinaSeccion"]');
//        var longitudPreguntas = $(this).parent().parent().find('[id^=preguntaXseccion' + idSeccion + ']').length;
//        var longitudRespuestas = $(this).parent().parent().find('input[name^="pregunta"]:checked').length;
//        if (longitudRespuestas === longitudPreguntas) {
//            fn_FuncionalidadSeccionDeterminante(seccionDeterminante, idGuia, idSeccion);
//            fn_FuncionalidadUltimaSeccion(idGuia);
//        } else {
//            muestraMensajeGeneral("Favor de responder todas las preguntas anteriores para poder continuar.", true);
//        }
        
//    });

//    $('input[name^="pregunta"]').click(function () {
//        var idCompuestoSeccion = $(this).parent().parent().parent().attr('id').split('-');
//        var idGuia = idCompuestoSeccion[1];
//        var idSeccion = idCompuestoSeccion[2];
//        var idChecked = $(this).attr('id')
//        var elementLabel = document.querySelector("label[for=" + idChecked + "]");
//        fn_PreguntaDeterminante(idGuia, idSeccion, elementLabel)
//    });
//}

//function fn_PreguntaDeterminante(idGuia, idSeccion, elementLabel) {
//    switch (parseInt(idGuia)) {
//        case 2:
//            fn_ValidacionesPreguntasGuia2(idSeccion, elementLabel, idGuia);
//            break;
//        case 3:
//            fn_ValidacionesPreguntasGuia3(idSeccion, elementLabel, idGuia);
//            break;
//    }
//}

//function fn_ValidacionesPreguntasGuia2(idSeccion, elementLabel, idGuia) {
//    switch (parseInt(idSeccion)) {
//        case 7:
//            fn_ValidacionServicioAClientes(idSeccion, elementLabel);
//            break;
//        case 8:
//            fn_ValidacionJefeTrabajadores(idSeccion, elementLabel, idGuia);
//            break;
//    }
//}

//function fn_ValidacionesPreguntasGuia3(idSeccion, elementLabel, idGuia) {
//    switch (parseInt(idSeccion)) {
//        case 13:
//            fn_ValidacionServicioAClientes(idSeccion, elementLabel);
//            break;
//        case 14:
//            fn_ValidacionJefeTrabajadores(idSeccion, elementLabel, idGuia);
//            break;
//    }
//}

//function fn_ValidacionServicioAClientes(idSeccion, elementLabel) {
//    if ("Sí" === elementLabel.innerHTML) {
//        mostrarOcultarPreguntasYrespuestas(idSeccion, 'block');
//    } else if ("NO" === elementLabel.innerHTML) {
//        mostrarOcultarPreguntasYrespuestas(idSeccion, 'none');
//        $('#nav-sub-tab > .active').next('a[data-toggle="tab"]').tab('show');
//    }

//}

//function fn_ValidacionJefeTrabajadores(idSeccion, elementLabel, idGuia) {
//    if ("Sí" === elementLabel.innerHTML) {
//        mostrarOcultarPreguntasYrespuestas(idSeccion, 'block');
//    } else if ("NO" === elementLabel.innerHTML) {
//        mostrarOcultarPreguntasYrespuestas(idSeccion,'none');
//        fn_FuncionalidadUltimaSeccion(idGuia);
//    }
//}

//function mostrarOcultarPreguntasYrespuestas(idSeccion, mostrarOcultar) {
//    var divPreguntas = document.querySelectorAll("[id^=preguntaXseccion" + idSeccion + "]");
//    var divRespuestas = document.querySelectorAll("[id^=opcionesXpreguntas" + idSeccion + "]");
//    fn_MostrarOcultar(divPreguntas, mostrarOcultar);
//    fn_MostrarOcultar(divRespuestas, mostrarOcultar);
//}

//function fn_MostrarOcultar(elementos, mostrarOcultar) {
//    for (i = 0; i < elementos.length; i++) {
//        if (i > 0) {
//            elementos[i].style.display = mostrarOcultar;
//        }
//    }
//}

//function fn_FuncionalidadSeccionDeterminante(seccionDeterminante, idGuia, idSeccion ) {
//    seccionDeterminante.each(function () {
//        var preguntas = $(this).parent().parent().find('input[name^="pregunta"]');
//        fn_FuncionalidadPreguntasXseccionYidGuia(preguntas, idGuia, idSeccion, this.value);
//    });
//}

//function fn_FuncionalidadPreguntasXseccionYidGuia(preguntas, idGuia, idSeccion, determinante) {
//    switch (parseInt(idGuia)) {
//        case 1:
//            fn_FuncionalidadPreguntasGuia1(preguntas, idSeccion, determinante, idGuia);
//            break;
//        case 2:
//            fn_FuncionalidadPreguntasGuia2(preguntas, idSeccion, determinante);
//            break;
//        case 3:
//            fn_FuncionalidadPreguntasGuia3(preguntas, idSeccion, determinante);
//            break;
//    }
//}
////validacion de respuestas para guia 1
//function fn_FuncionalidadPreguntasGuia1(preguntas, idSeccion, determinante, idGuia) {
//    var arregloRespuestas = fn_ArregloDeRespuestas(preguntas);
//    switch (parseInt(idSeccion)) {
//        case 1:
//            fn_ValidacionRespuestasSeccion1(arregloRespuestas, determinante, idGuia);
//            break;
//        case 2:
//            fn_ValidacionRespuestasSeccion2(arregloRespuestas, determinante);
//            break;
//        case 3:
//            fn_ValidacionRespuestasSeccion3(arregloRespuestas, determinante);
//            break;
//        case 4:
//            fn_ValidacionRespuestasSeccion4(arregloRespuestas, determinante);
//            break;
//    }
//}
////validacion de respuestas para seccion 1
//function fn_ValidacionRespuestasSeccion1(arregloRespuestas, determinante, idGuia) {
//    if (fn_Contiene(arregloRespuestas, "Sí").existe) {
//        $('#nav-sub-tab > .active').next('a[data-toggle="tab"]').tab('show');
//    } else {
//        requiereValoracionMedica.push(
//            2
//            )
//        fn_requiereValoracionMedica(requiereValoracionMedica);
//        fn_FuncionalidadUltimaSeccion(idGuia);
//    }
//}
////validacion de respuestas para seccion 2
//function fn_ValidacionRespuestasSeccion2(arregloRespuestas, determinante) {
//    if (fn_Contiene(arregloRespuestas, "Sí").existe) {
//        requiereValoracionMedica.push(
//           1
//           )
//        fn_requiereValoracionMedica(requiereValoracionMedica);
//    }
//    $('#nav-sub-tab > .active').next('a[data-toggle="tab"]').tab('show');
//}
////validacion de respuestas para seccion 3
//function fn_ValidacionRespuestasSeccion3(arregloRespuestas, determinante) {
//    var validacion = fn_Contiene(arregloRespuestas, "Sí");
//    if (validacion.existe && (validacion.contador >= 3)) {
//        requiereValoracionMedica.push(
//          1
//          )
//        fn_requiereValoracionMedica(requiereValoracionMedica);
//    }
//    $('#nav-sub-tab > .active').next('a[data-toggle="tab"]').tab('show');
//}
////validacion de respuestas para seccion 4
//function fn_ValidacionRespuestasSeccion4(arregloRespuestas, determinante) {
//    var validacion = fn_Contiene(arregloRespuestas, "Sí");
//    if (validacion.existe && (validacion.contador >= 2)) {
//        requiereValoracionMedica.push(
//         1
//         )
//        fn_requiereValoracionMedica(requiereValoracionMedica);
//    }
//}

//function fn_FuncionalidadPreguntasGuia2(preguntas, idSeccion, determinante) {
//    $('#nav-sub-tab > .active').next('a[data-toggle="tab"]').tab('show')
//}

//function fn_FuncionalidadPreguntasGuia3(preguntas, idSeccion, determinante) {
//    $('#nav-sub-tab > .active').next('a[data-toggle="tab"]').tab('show')
//}
////llenar arreglo de respuestas por el usuario
//function fn_ArregloDeRespuestas(preguntas) {
//    var respuestas = [];
//    preguntas.each(function (index) {
//        if ($(this).is(':checked')) {
//            var idChecked = $(this).attr('id')
//            var elementLabel = document.querySelector("label[for=" + idChecked + "]");
//            respuestas.push(
//                    elementLabel.innerHTML
//                    )
//        }
//    });
//    return respuestas;
//}

////funcionalidad para la ultima seccion
//function fn_FuncionalidadUltimaSeccion(idGuia) {
//    var texto = document.getElementById('nav-' + parseInt(idGuia) + '-tab').innerHTML;
//    document.getElementById("lblTextoCR").innerHTML = "Gracias por responder el cuestionario " + texto;
//    if (undefined == $('#nav-tab > .active').next('a').attr("id")) {
//        fn_CambioEstatusCuestionario(globalIdEnvio.value, 3);//se cambia estatus a cuestionario completo
//        fn_FechaDeResolucion(globalIdEnvio.value);
//        recargarLimpiarBuscador = 1;
//        document.getElementById("mensajeCuestionarioRespondido").style.display = 'block';
//    } else {
//        recargarLimpiarBuscador = 0;
//        document.getElementById("mensajeCuestionarioRespondido").style.display = 'block';
//        $('#nav-tab > .active').next('a[data-toggle="tab"]').removeClass('disabled');
//        $('#nav-tab > .active').next('a[data-toggle="tab"]').tab('show');
//        $('#nav-tab > .active').prev('a[data-toggle="tab"]').addClass('disabled');
//        $('#nav-sub-tab a:first-child').tab('show') // Select first tab
//    }
//}

////funcionalidad de valoracionMedica si mandan un 2 es negativo si mandan un 1 es positivo
//function fn_requiereValoracionMedica(arrayResultado) {
//    var resultado;
//    if (fn_Contiene(arrayResultado,1).existe) {
//        resultado = 1
//    }else{
//     resultado = 2
//    }

//    parametrosAjaxConfiguracion.url = 'Servicios/ServiceNom035.asmx/registrarResultadoGuia';
//    parametrosAjaxDatos.idEnvio = globalIdEnvio.value;
//    parametrosAjaxDatos.resultado = resultado;
    
//    fn_AjaxCall(parametrosAjaxConfiguracion, parametrosAjaxDatos, function (Response, status) {
//        if (!status.success) {
//            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", true);
//        }
//    });
//}

//function fn_LlamarServiciosPorAccion() {
//    //Accion del modulo 
//    var modulo = globalModulo.value;
//    //De acuerdo a la accion del modulo se mostrara ya sea el modulo de alta o el modulo de busqueda
//    switch (modulo) {
//        case "Alta":
//            fn_ObtenerInfoEmpleadoEnBusqueda();
//            //fn_ObtenerInformacionCuestionarios(50035);
//            break;
//        case "Consulta":
//            break;
//    }
//}
////funcion para obtener informacion o html de los cuestionarios
//function fn_ObtenerInformacionCuestionarios(idEmpleado) {
//    parametrosAjaxConfiguracion.url = 'Servicios/ServiceNom035.asmx/obtenerCuestionarios';
//    parametrosAjaxDatos.idEmpleado = idEmpleado;
//    fn_AjaxCall(parametrosAjaxConfiguracion, parametrosAjaxDatos, function (Response, status) {
//        if (status.success) {
//            //console.log(JSON.stringify(Response));
//            fn_GenerarHtmlCuestionarios(JSON.stringify(Response));
//        } else {
//            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", true);
//        }
//    });
//}

////funcion generica para llamadas ajax
//function fn_AjaxCall(parametrosAjaxConfiguracion, parametrosAjaxDatos, callback) {
//    $.ajax({
//        type: parametrosAjaxConfiguracion.type,
//        contentType: parametrosAjaxConfiguracion.contentType,
//        beforeSend: function (xhr) {
//            xhr.setRequestHeader("Authorization", "Basic");
//        },
//        url: parametrosAjaxConfiguracion.url,
//        quietMillis: 100,
//        dataType: parametrosAjaxConfiguracion.dataType,
//        data: JSON.stringify(parametrosAjaxDatos),
//        success: function (response) {
//            callback(response, { success: true });
//        },
//        error: function (response) {
//            callback(response, { error: true });
//        }
//    });
//}
////funcion para generar todo el cuestionario con tabs por guia de referencia
//function fn_GenerarHtmlCuestionarios(data) {
//    var datajson = JSON.parse(data);
//    var guiasReferencia = datajson.d.evaluacion.guiasRef;
//    GolablLblFolio.innerHTML += "-" + datajson.d.evaluacion.idEvaluacion;
//    GolabllblRC.innerHTML = datajson.d.fechaResolucion
//    globalIdEnvio.value = datajson.d.idEnvio;
//    var navTab = document.getElementById('nav-tab');
//    var ContenedorNavTab = document.getElementById('nav-tabContent');
//    var htmlCuestionario = fn_ObtenerHtmlGuias(guiasReferencia);
//    navTab.innerHTML = htmlCuestionario.tabs.join('');
//    ContenedorNavTab.innerHTML = htmlCuestionario.contentTabs.join('');
//    fn_OcultarMostrarContenidoTabs();
//    globalEstatusEnvio.value = datajson.d.estatus;
//    fn_ValidacionEstatusIniciado(datajson.d.idEnvio);
//    fn_ValidarIconoDescarga(datajson.d.fechaResolucion);
//}

//function fn_ValidarIconoDescarga(fechaResolucion) {
//    if (null != fechaResolucion) {
//        GolablImgDescargarCuestionario.style.display = 'none';
//    } else {
//        GolablImgDescargarCuestionario.style.display = 'block';
//    }
//}
//function fn_ValidacionEstatusIniciado(idEnvio) {
//    if ("INICIADO" === globalEstatusEnvio.value) {
//        fn_CambioEstatusCuestionario(idEnvio, 1);//cambio de estatus a leido = 1
//        globalEstatusEnvio.value = "LEÍDO";//cambio de estatus incompleto
//    }
//}

////funcion para obtener html de gias de regerancia junto con sus secciones
//function fn_ObtenerHtmlGuias(guiasReferencia) {
//    var length = Object.keys(guiasReferencia).length;
//    var htmlGuiasTabs = [];
//    var htmlGuiasContentTabs = [];
//    for (var g = 0; g < length; g++) {
//        var guia = guiasReferencia[g];
//        var secciones = guia.secciones
//        var htmlTab;
//        var tabContentHtml;
//        if (0 == g) {
//            htmlTab = '<a class=" p-0 active" id="nav-' + guia.idGuia + '-tab" data-toggle="tab" href="#nav-' + guia.idGuia + '" role="tab" aria-controls="' + guia.idGuia + '" aria-selected="true">' + guia.desc + '</a>';
//            tabContentHtml = '<div class="tab-pane fade show active" id="nav-' + guia.idGuia + '" role="tabpanel" aria-labelledby="nav-' + guia.idGuia + '-tab">'
//        } else {
//            htmlTab = '<a class="col-12 p-0 col-lg-3 nav-item nav-link disabled" id="nav-' + guia.idGuia + '-tab" data-toggle="tab" href="#nav-' + guia.idGuia + '" role="tab" aria-controls="' + guia.idGuia + '" aria-selected="false">' + guia.desc + ' </a>';
//            tabContentHtml = '<div class="tab-pane fade" id="nav-' + guia.idGuia + '" role="tabpanel" aria-labelledby="nav-' + guia.idGuia + '-tab">'
//        }
//        htmlGuiasTabs.push(
//            htmlTab
//            );
//        var htmlSecciones = fn_ObtenerHtmlSecciones(secciones, guia.idGuia);
//        htmlGuiasContentTabs.push(
//            tabContentHtml
//                + ' <nav class="p-0 col-1 col-lg-1 ">'
//                    + '<div class="nav nav-tabs" id="nav-sub-tab" role="tablist">'
//                        + htmlSecciones.subTabs.join('')
//                    + '</div>'
//                + ' </nav>'
//                + ' <div class="tab-content col-12 col-lg-10" id="nav-sub-tabContent">'
//                    + htmlSecciones.contentSubTabs.join('')
//                + ' </div>'
//            + '</div>'
//            );
//    }
//    return {
//        tabs: htmlGuiasTabs,
//        contentTabs: htmlGuiasContentTabs
//    };
//}
////funcion para obtener los tab de secciones junto con sus preguntas y botonos
//function fn_ObtenerHtmlSecciones(secciones, idGuia) {
//    var lengthSecciones = Object.keys(secciones).length;
//    var htmlSeccionesTabs = [];
//    var htmlSeccionesContentTabs = [];
//    for (var s = 0; s < lengthSecciones; s++) {
//        var seccion = secciones[s];
//        var preguntas = seccion.preguntas;

//        var htmlSeccionTab;
//        var htmlSeccionContentTab;

//        if (0 == s) {
//            htmlSeccionTab = '<a class=" p-0  active" id="navv-' + idGuia + seccion.claveSeccion + '-tab" data-toggle="tab" href="#navv-' + idGuia + seccion.claveSeccion + '" role="tab" aria-controls="' + idGuia + seccion.claveSeccion + '" aria-selected="true"></a>';
//            htmlSeccionContentTab = '<div class="tab-pane fade show active" id="navv-' + idGuia + seccion.claveSeccion + '" role="tabpanel" aria-labelledby="navv-' + idGuia + seccion.claveSeccion + '-tab">'
//        } else {
//            htmlSeccionTab = '<a class="col-12 p-0 col-lg-3 nav-item nav-link" id="navv-' + idGuia + seccion.claveSeccion + '-tab" data-toggle="tab" href="#navv-' + idGuia + seccion.claveSeccion + '" role="tab" aria-controls="' + idGuia + seccion.claveSeccion + '" aria-selected="false"></a>';
//            htmlSeccionContentTab = '<div class="tab-pane fade" id="navv-' + idGuia + seccion.claveSeccion + '" role="tabpanel" aria-labelledby="navv-' + idGuia + seccion.claveSeccion + '-tab">'
//        }

//        htmlSeccionesTabs.push(
//           htmlSeccionTab
//           );
//        htmlSeccionesContentTabs.push(
//            htmlSeccionContentTab
//               + '<div class="seccion" id="seccion-' + idGuia + '-' + seccion.claveSeccion + '">'
//                    + '<input type="hidden" name="determinaSeccion" value="' + seccion.determinaSeccion + '"/>'
//                    + '<h3>' + seccion.desc + '</h3>'
//                    + '<div class="col-md-12 c-ext">'
//                        + fn_ObtenerHtmlPreguntas(preguntas, seccion.claveSeccion, idGuia, seccion.seccionContestada).join('')
//                    + '</div>'
//                    + '<br/>'
//                    + fn_ObtenerHtmlBotones(lengthSecciones, s, seccion, idGuia)
//                + '</div>'
//            + '</div>'
//            );
//    }
//    return {
//        subTabs: htmlSeccionesTabs,
//        contentSubTabs: htmlSeccionesContentTabs
//    };
//}
////funcion para obtener botones de anterior, siguiente y guardar segun sea el caso
//function fn_ObtenerHtmlBotones(tamañoArregloSecciones, posicionSecciones, seccion, idGuia) {
//    var htmlBotones = '<div class="col-md-12 text-center">';
//    if (0 == posicionSecciones) {
//        htmlBotones += '<button type="button" class="btn btn-orange btnSiguiente" id="siguiente-' + idGuia + '-' + seccion.claveSeccion + '">Siguiente</button>';
//    }
//    else if (tamañoArregloSecciones - 1 == posicionSecciones) {
//        htmlBotones += '<button type="button" class="btn btn-orange btnAnterior" id="anterior-' + idGuia + '-' + seccion.claveSeccion + '">Anterior</button>'
//                        +'<button type="button" class="btn btn-orange btnGuardar" id="guardar-' + idGuia + '-' + seccion.claveSeccion + '">Guardar</button>';
//    } else {
//        htmlBotones += '<button type="button" class="btn btn-orange btnAnterior" id="anterior-' + idGuia + '-' + seccion.claveSeccion + '">Anterior</button>'
//                     +'<button type="button" class="btn btn-orange btnSiguiente" id="siguiente-' + idGuia + '-' + seccion.claveSeccion + '">Siguiente</button>';
//    }
//    htmlBotones += '</div>';
//    return htmlBotones;
//}
////funcion para obtener html de preguntas por cada seccion junto con sus opciones de respuesta
//function fn_ObtenerHtmlPreguntas(preguntas, idSeccion, idGuia, seccionContestada) {
//    var lengthPreguntas = Object.keys(preguntas).length;
//    var htmlPreguntas = [];
//    var preguntaa = preguntas[0];
//    var opcioness = preguntaa.opciones;
//    var displayAll = fn_OcultarYMostrarPeguntasPorSeccionAll(0, idSeccion, idGuia, preguntaa.idOpcionRespuesta, opcioness);
//    for (var p = 0; p < lengthPreguntas; p++) {
//        var pregunta = preguntas[p];
//        var opciones = pregunta.opciones;
//        var displays = fn_OcultarYMostrarPeguntasPorSeccion(p, idSeccion, idGuia, pregunta.idOpcionRespuesta, opciones, displayAll);
//        htmlPreguntas.push(
//            '<div class="pregunta" ' + displays + ' name = "preguntaXseccion' + idSeccion + '-' + pregunta.idPregunta + '" id = "preguntaXseccion' + idSeccion + '-' + pregunta.idPregunta + '" >'
//                 + pregunta.pregunta
//            + '</div>'
//			+ '<div class="respuestas form-check form-check-inline" ' + displays + ' name = "opcionesXpreguntas' + idSeccion + '-' + pregunta.idPregunta + '" id = "opcionesXpreguntas' + idSeccion + '-' + pregunta.idPregunta + '">'
//                + fn_ObtenerHtmlOpciones(opciones, pregunta.idPregunta, pregunta.idOpcionRespuesta, seccionContestada).join('')
//            + '</div>'
//		);
//    }
//    return htmlPreguntas;
//}
////mostrar y ocultar todas preguntas pos seccion 
//function fn_OcultarYMostrarPeguntasPorSeccionAll(posicion, idSeccion, idGuia, opcionPregunta, opciones) {
//    var seMostrara = false;
//    switch (idGuia) {
//        case 2:
//            if (idSeccion == 7 || idSeccion == 8) {
//                if (posicion == 0 && "Sí" == fn_ContieneIdOpcion(opciones, opcionPregunta)) {
//                    seMostrara = true;
//                } else {
//                    seMostrara = false;
//                }
//            }
//            break;
//        case 3:
//            if (idSeccion == 13 || idSeccion == 14) {
//                if (posicion == 0 && "Sí" == fn_ContieneIdOpcion(opciones, opcionPregunta)) {
//                    seMostrara = true;
//                } else {
//                    seMostrara = false;
//                }
//            }
//            break;
//    }
//    return seMostrara;
//}

////mostrar y ocultar preguntas por seccion
//function fn_OcultarYMostrarPeguntasPorSeccion(posicion, idSeccion, idGuia, opcionPregunta, opciones, displayAll) {
//    var mostrar = 'style = "display: block"';
//    switch (idGuia) {
//        case 2:
//            if (idSeccion == 7 || idSeccion == 8) {
//                if (displayAll) {
//                    mostrar = 'style = "display: block"';
//                } else {
//                    if (posicion > 0) {
//                        mostrar = 'style = "display: none"';
//                    }
//                }
//            }
//            break;
//        case 3:
//            if (idSeccion == 13 || idSeccion == 14) {
//                if (displayAll) {
//                    mostrar = 'style = "display: block"';
//                } else {
//                    if (posicion > 0) {
//                        mostrar = 'style = "display: none"';
//                    }
//                }
//            }
//            break;
//    }
//    return mostrar;
//}
////funcion para obtener html las opciones de respuesta por pregunta y seleccionar las respuestas guardadas por el usuario
//function fn_ObtenerHtmlOpciones(opciones, idPregunta, idOpcionRespuesta, seccionContestada) {
//    var lengthOpciones = Object.keys(opciones).length;
//    var htmlOpciones = [];
//    for (var o = 0; o < lengthOpciones; o++) {
//        var opcion = opciones[o];
//        var htmlOpcion = '';
//        var funciones = '';
//        var type = '';
//        var checked = '';
//        var disable = '';
//        var terminacion = '/>';
//        type = 'type="radio"';
//        funciones = '" onclick="fn_RegistrarRespuestaPregunta(' + opcion.idOpcion + ',' + idPregunta + ',' + globalIdEnvio.value + ');"';

//        if (opcion.idOpcion == idOpcionRespuesta) {
//            checked = 'checked="checked"';
//        }
//        if (seccionContestada) {
//            disable = 'disabled';
//        }
//        htmlOpcion += '<input class="form-check-input" ' + type + ' name = "pregunta' + idPregunta + '" id="opcion-' + opcion.idOpcion + '" value="' + opcion.idOpcion
//                            + funciones
//                            + checked
//                            + disable
//                            + terminacion
//                    + '<label class="form-check-label" for="opcion-' + opcion.idOpcion + '" ' + disable + ' >' + opcion.opcion + '</label>';
//        htmlOpciones.push(htmlOpcion);
//    }
//    return htmlOpciones;
//}
////funcion para registrar la respuesta del usuario
//function fn_RegistrarRespuestaPregunta(idOpcion, idPregunta, idEnvio) {
//    parametrosAjaxConfiguracion.url = 'Servicios/ServiceNom035.asmx/registrarRespuestaPregunta';
//    parametrosAjaxDatos.idOpcion = idOpcion;
//    parametrosAjaxDatos.idPregunta = idPregunta;
//    parametrosAjaxDatos.idEnvio = idEnvio;
//    fn_AjaxCall(parametrosAjaxConfiguracion, parametrosAjaxDatos, function (Response, status) {
//        if (!status.success) {
//            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", true);
//        } else {
//            if ("LEÍDO" === globalEstatusEnvio.value) {
//                fn_CambioEstatusCuestionario(idEnvio, 2);//cambio de estatus incompleto = 2
//                globalEstatusEnvio.value = "IMCOMPLETO";//cambio de estatus incompleto
//            }
            
//        }
//    });
//}
////funcion para saber si contiene un string dentro de un array y aparte los cuenta
//function fn_Contiene(arreglo, elemento) {
//    var existe = false;
//    var contador = 0;
//    for (var i = 0; i < arreglo.length; i++) {
//        if (arreglo[i] === elemento) {
//            contador += 1
//            existe =  true;
//        }
//    }
//    return {
//        existe: existe,
//        contador: contador
//    };
//}
////funcion para saber si contiene un id opcion dentro de un array de opciones
//function fn_ContieneIdOpcion(jsonOpciones, idOpcion) {
//    var opcion = '';
//    for (var i = 0; i < jsonOpciones.length; i++) {
//        if (jsonOpciones[i].idOpcion === idOpcion) {
//            opcion = jsonOpciones[i].opcion
//        }
//    }
//    return opcion
//}
////reiniciar buscador
//function fn_ReiniciarBuscador() {
//    document.getElementById("mensajeCuestionarioRespondido").style.display = 'none';
//    if (recargarLimpiarBuscador == 1) {
//        parametrosAjaxConfiguracion.url = 'Servicios/MasterService.asmx/limpiarSesionActivaColaborador';
//        fn_AjaxCall(parametrosAjaxConfiguracion, parametrosAjaxDatos, function (Response, status) {
//            recargarLimpiarBuscador == 0;
//            location.href = "./WfCuestionarios.aspx?accion=1";
//        });
//    }
    
//}
////funcion para obtener la informacion del empleado en la  busqueda de usuarios
//function fn_ObtenerInfoEmpleadoEnBusqueda() {
//    parametrosAjaxConfiguracion.url = 'Servicios/MasterService.asmx/validaSesionActivaColaborador';
//    fn_AjaxCall(parametrosAjaxConfiguracion, parametrosAjaxDatos, function (Response, status) {
//        if (status.success) {
//            fn_llenarDatosTrabajador(Response);
//        } else {
//            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", true);
//        }
//    });
//}
////llenar datos del trabajador
//function fn_llenarDatosTrabajador(resultado) {
//    if (resultado.d == null) {
//        document.getElementById("pnlCuestionario").style.display = 'none';
//        document.getElementById("consultaImage").style.display = 'block';
//    } else {
//        GolablLblNoTrabajador.innerHTML = resultado.d.noColaborador
//        GolablLblNomTrabajador.innerHTML = resultado.d.NombreCompleto
//        if (null != resultado.d.FotografiaString) {
//            document.getElementById("imgTrabajador").src = "data:image/;base64," + resultado.d.FotografiaString;
//        }
//        GolablLblFolio.innerHTML = resultado.d.noColaborador
//        fn_ObtenerEmpresayCentroPorIdEmpleado(resultado.d.IdEmpleado)
//        fn_ObtenerInformacionCuestionarios(resultado.d.IdEmpleado);

//        document.getElementById("pnlCuestionario").style.display = 'block';
//        document.getElementById("consultaImage").style.display = 'none';
//    }
//}
////funcion para traer la empresa, subempresa y centro de trabajo
//function fn_ObtenerEmpresayCentroPorIdEmpleado(idEmpleado) {
//    parametrosAjaxDatos.idEmpleado = idEmpleado;
//    parametrosAjaxConfiguracion.url = 'Servicios/ServiceCentroDeTrabajo.asmx/obtenerEmpresayCentro';
//    fn_AjaxCall(parametrosAjaxConfiguracion, parametrosAjaxDatos, function (response, status) {
//        if (status.success) {
//            if (response.d.infoEmpresa.Empresa.DescEmpresa == null) {
//                GolablLblEmpresa.innerHTML = response.d.infoEmpresa.descEmpresa;
//                GolablLblSubEmpresa.innerHTML = "";
//            } else {
//                GolablLblEmpresa.innerHTML = response.d.infoEmpresa.Empresa.descEmpresa
//                GolablLblSubEmpresa.innerHTML = response.d.infoEmpresa.descEmpresa
//            }
//            GolablLblCentroDeTrab.innerHTML = response.d.nombre;
//        }
//    });
//}
////Cambiar estatus del cuestionario Iniciado= 0, Leido = 0, Incompleto = 2 y completo = 3
//function fn_CambioEstatusCuestionario(idEnvio, estatus) {
//    parametrosAjaxDatos.claveEstatus = estatus;
//    parametrosAjaxDatos.idEnvio = idEnvio;
//    parametrosAjaxConfiguracion.url = 'Servicios/ServiceNom035.asmx/actualizarProgresoEvaluacion';
//    fn_AjaxCall(parametrosAjaxConfiguracion, parametrosAjaxDatos, function (Response, status) {
//        if (!status.success) {
//            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", true);
//        }
//    });
//}

////funcion para insertar la fecha en que se contesto el cuestionario
//function fn_FechaDeResolucion(idEnvio) {
//    parametrosAjaxDatos.idEnvio = idEnvio;
//    parametrosAjaxConfiguracion.url = 'Servicios/ServiceNom035.asmx/actualizarFechaDeResolucion';
//    fn_AjaxCall(parametrosAjaxConfiguracion, parametrosAjaxDatos, function (Response, status) {
//        if (!status.success) {
//            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", true);
//        }
//    });
//}



