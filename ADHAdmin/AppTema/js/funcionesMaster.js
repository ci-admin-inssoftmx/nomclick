

var globalTipoAccesoUsuarioSesion = '';
$(document).ready(function () {
    doAjax.call(settings = {
            url: 'Servicios/ServiceUsuarios.asmx/obtenerTipoAccesoSesion'
        },
    params = {},
    function success(response) {
        globalTipoAccesoUsuarioSesion = response.d;

     
            doAjax.call(settings = {
                url: 'Servicios/MasterService.asmx/obtieneImagenEMpresaPadre'
                    },
            params = {},
            function success(response) {
                if (response.d != "") {
                    document.getElementById("ImgBtnMenu").src = "data:image/;base64," + response.d;
                }

                document.getElementById("ImgBtnMenu").style.display = "block";
                if (globalTipoAccesoUsuarioSesion != null && globalTipoAccesoUsuarioSesion != undefined && "Master".localeCompare(globalTipoAccesoUsuarioSesion) == 0) {
                    document.getElementById("ImgBtnMenu").style.cursor = "pointer";
                }
            },
            function complete(response) { },
            showLoading = false);
    },
    function complete(response) { },
    showLoading = false);
   

    //Horizontal Tab
    $('#parentHorizontalTab').easyResponsiveTabs({
        type: 'default', //Types: default, vertical, accordion
        width: 'auto', //auto or any width like 600px
        fit: true, // 100% fit in a container
        tabidentify: 'hor_1', // The tab groups identifier
        activate: function (event) { // Callback function if tab is switched
            var $tab = $(this);
            var $info = $('#nested-tabInfo');
            var $name = $('span', $info);
            $name.text($tab.text());
            $info.show();
        }
    });

    // Child Tab
    $('#ChildVerticalTab_1').easyResponsiveTabs({
        type: 'vertical',
        width: 'auto',
        fit: true,
        tabidentify: 'ver_1', // The tab groups identifier
        activetab_bg: '#ffffff', // background color for active tabs in this group
        inactive_bg: '#ffffff', // background color for inactive tabs in this group
        active_border_color: '#c1c1c1', // border color for active tabs heads in this group
        active_content_border_color: '#ffffff' // border color for active tabs contect in this group so that it matches the tab head border
    });


    // Child Tab
    $('#ChildVerticalTab_2').easyResponsiveTabs({
        type: 'vertical',
        width: 'auto',
        fit: true,
        tabidentify: 'ver_2', // The tab groups identifier
        activetab_bg: '#ffffff', // background color for active tabs in this group
        inactive_bg: '#fff', // background color for inactive tabs in this group
        active_border_color: '#c1c1c1', // border color for active tabs heads in this group
        active_content_border_color: '#ffffff' // border color for active tabs contect in this group so that it matches the tab head border
    });

    $('#ChildVerticalTab_3').easyResponsiveTabs({
        type: 'vertical',
        width: 'auto',
        fit: true,
        tabidentify: 'ver_3', // The tab groups identifier
        activetab_bg: '#ffffff', // background color for active tabs in this group
        inactive_bg: '#ffffff', // background color for inactive tabs in this group
        active_border_color: '#c1c1c1', // border color for active tabs heads in this group
        active_content_border_color: '#ffffff' // border color for active tabs contect in this group so that it matches the tab head border
    });

    $('#ChildVerticalTab_4').easyResponsiveTabs({
        type: 'vertical',
        width: 'auto',
        fit: true,
        tabidentify: 'ver_4', // The tab groups identifier
        activetab_bg: '#ffffff', // background color for active tabs in this group
        inactive_bg: '#ffffff', // background color for inactive tabs in this group
        active_border_color: '#c1c1c1', // border color for active tabs heads in this group
        active_content_border_color: '#ffffff' // border color for active tabs contect in this group so that it matches the tab head border
    });

    $('#ChildVerticalTab_5').easyResponsiveTabs({
        type: 'vertical',
        width: 'auto',
        fit: true,
        tabidentify: 'ver_5', // The tab groups identifier
        activetab_bg: '#ffffff', // background color for active tabs in this group
        inactive_bg: '#ffffff', // background color for inactive tabs in this group
        active_border_color: '#c1c1c1', // border color for active tabs heads in this group
        active_content_border_color: '#ffffff' // border color for active tabs contect in this group so that it matches the tab head border
    });

    $('#ChildVerticalTab_6').easyResponsiveTabs({
        type: 'vertical',
        width: 'auto',
        fit: true,
        tabidentify: 'ver_6', // The tab groups identifier
        activetab_bg: '#ffffff', // background color for active tabs in this group
        inactive_bg: '#ffffff', // background color for inactive tabs in this group
        active_border_color: '#c1c1c1', // border color for active tabs heads in this group
        active_content_border_color: '#ffffff' // border color for active tabs contect in this group so that it matches the tab head border
    });

    $('#ChildVerticalTab_7').easyResponsiveTabs({
        type: 'vertical',
        width: 'auto',
        fit: true,
        tabidentify: 'ver_7', // The tab groups identifier
        activetab_bg: '#ffffff', // background color for active tabs in this group
        inactive_bg: '#ffffff', // background color for inactive tabs in this group
        active_border_color: '#c1c1c1', // border color for active tabs heads in this group
        active_content_border_color: '#ffffff' // border color for active tabs contect in this group so that it matches the tab head border
    });

    $('#ChildVerticalTab_8').easyResponsiveTabs({
        type: 'vertical',
        width: 'auto',
        fit: true,
        tabidentify: 'ver_8', // The tab groups identifier
        activetab_bg: '#ffffff', // background color for active tabs in this group
        inactive_bg: '#ffffff', // background color for inactive tabs in this group
        active_border_color: '#c1c1c1', // border color for active tabs heads in this group
        active_content_border_color: '#ffffff' // border color for active tabs contect in this group so that it matches the tab head border
    });

    $('#ChildVerticalTab_9').easyResponsiveTabs({
        type: 'vertical',
        width: 'auto',
        fit: true,
        tabidentify: 'ver_9', // The tab groups identifier
        activetab_bg: '#ffffff', // background color for active tabs in this group
        inactive_bg: '#ffffff', // background color for inactive tabs in this group
        active_border_color: '#c1c1c1', // border color for active tabs heads in this group
        active_content_border_color: '#ffffff' // border color for active tabs contect in this group so that it matches the tab head border
    });

    $('#ChildVerticalTab_10').easyResponsiveTabs({
        type: 'vertical',
        width: 'auto',
        fit: true,
        tabidentify: 'ver_10', // The tab groups identifier
        activetab_bg: '#ffffff', // background color for active tabs in this group
        inactive_bg: '#ffffff', // background color for inactive tabs in this group
        active_border_color: '#c1c1c1', // border color for active tabs heads in this group
        active_content_border_color: '#ffffff' // border color for active tabs contect in this group so that it matches the tab head border
    });

    $('#ChildVerticalTab_11').easyResponsiveTabs({
        type: 'vertical',
        width: 'auto',
        fit: true,
        tabidentify: 'ver_11', // The tab groups identifier
        activetab_bg: '#ffffff', // background color for active tabs in this group
        inactive_bg: '#ffffff', // background color for inactive tabs in this group
        active_border_color: '#c1c1c1', // border color for active tabs heads in this group
        active_content_border_color: '#ffffff' // border color for active tabs contect in this group so that it matches the tab head border
    });


    $('#ChildVerticalTab_12').easyResponsiveTabs({
        type: 'vertical',
        width: 'auto',
        fit: true,
        tabidentify: 'ver_12', // The tab groups identifier
        activetab_bg: '#ffffff', // background color for active tabs in this group
        inactive_bg: '#ffffff', // background color for inactive tabs in this group
        active_border_color: '#c1c1c1', // border color for active tabs heads in this group
        active_content_border_color: '#ffffff' // border color for active tabs contect in this group so that it matches the tab head border
    });

    $('#ChildVerticalTab_13').easyResponsiveTabs({
        type: 'vertical',
        width: 'auto',
        fit: true,
        tabidentify: 'ver_13', // The tab groups identifier
        activetab_bg: '#ffffff', // background color for active tabs in this group
        inactive_bg: '#ffffff', // background color for inactive tabs in this group
        active_border_color: '#c1c1c1', // border color for active tabs heads in this group
        active_content_border_color: '#ffffff' // border color for active tabs contect in this group so that it matches the tab head border
    });

    $('#exampleModalCenter').on('shown.bs.modal', function () {
        $('#myInput').trigger('focus')
    })

    $('#datetimepicker4').datetimepicker({
        pickTime: false,
        language: 'es'
    });

    $('#datetimepicker1').datetimepicker({
        pickTime: false
    });

    function pageLoad() {
        $('#datetimepicker5').datetimepicker({
            pickTime: false
        });
    }

    (function ($) {
        $.fn.datetimepicker.dates['es'] = {

            daysShort: ["Dom", "Seg", "Ter", "Qua", "Qui", "Sex", "Sáb", "Dom"],
            daysMin: ["Do", "Lu", "Ma", "Mi", "Ju", "Vi", "Sa", "Do"],
            months: ["Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio", "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre"],
            monthsShort: ["Ene", "Feb", "Mar", "Abr", "may", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic"],

        };
    }(jQuery));

    $('#datetimepicker6').datetimepicker({
        format: 'dd/MM/yyyy hh:mm',
        language: 'es',
        autoclose: true
    });

    $('#datetimepicker7').datetimepicker({
        format: 'dd/MM/yyyy',
        pickTime: false,
        language: 'es'
    });

    $('#dateTimePickerPasosInicio').datetimepicker({
        changeDay: false,
        startDate: new Date(),
        changeMonth: false,
        changeYear: false,
        minDate: new Date(),
        format: 'dd/MM/yyyy',
        pickTime: false,
        language: 'es',
        clearBtn: true,
    }).on('changeDate', function () {
        $(this).datetimepicker('hide');
    });

    $('#dateTimePickerPasosFin').datetimepicker({
        changeDay: false,
        startDate: new Date(),
        changeMonth: false,
        changeYear: false,
        minDate: new Date(),
        format: 'dd/MM/yyyy',
        pickTime: false,
        language: 'es'
    }).on('changeDate', function () {
        $('#dateTimePickerPasosFin').datetimepicker('hide');
    });

    $('#dateTimePickerIncapacidad').datetimepicker({
        changeDay: false,
        changeMonth: false,
        changeYear: false,
        minDate: new Date(),
        format: 'dd/MM/yyyy',
        pickTime: false,
        language: 'es'
    }).on('changeDate', function () {
        $('#dateTimePickerIncapacidad').datetimepicker('hide');
    });


    $('#dateTimePickerIncapacidadMas').datetimepicker({
        changeDay: false,
        changeMonth: false,
        changeYear: false,
        minDate: new Date(),
        format: 'dd/MM/yyyy',
        pickTime: false,
        language: 'es'
    }).on('changeDate', function () {
        $('#dateTimePickerIncapacidadMas').datetimepicker('hide');
    });

    $('#dateTimePickerMedicaCandidatosInicio').datetimepicker({
        changeDay: false,
        startDate: new Date(),
        changeMonth: false,
        changeYear: false,
        minDate: new Date(),
        format: 'dd/MM/yyyy',
        pickTime: false,
        language: 'es',
        clearBtn: true,
    }).on('changeDate', function () {
        $(this).datetimepicker('hide');
    });

    $('#dateTimePickerMedicaCandidatosFin').datetimepicker({
        changeDay: false,
        startDate: new Date(),
        changeMonth: false,
        changeYear: false,
        minDate: new Date(),
        format: 'dd/MM/yyyy',
        pickTime: false,
        language: 'es'
    }).on('changeDate', function () {
        $('#dateTimePickerPasosFin').datetimepicker('hide');
    });


    $("#dateTimePickerPlanInicio").datetimepicker({
        changeDay: false,
        startDate: new Date(),
        changeMonth: false,
        changeYear: false,
        minDate: new Date(),
        format: 'dd/MM/yyyy',
        pickTime: false,
        language: 'es'
    }).on('changeDate', function () {
        $('#dateTimePickerPlanInicio').datetimepicker('hide');
    });

    $("#dateTimePickerPlanFin").datetimepicker({
        changeDay: false,
        startDate: new Date(),
        changeMonth: false,
        changeYear: false,
        minDate: new Date(),
        format: 'dd/MM/yyyy',
        pickTime: false,
        language: 'es'
    }).on('changeDate', function () {
        $('#dateTimePickerPlanFin').datetimepicker('hide');
    });

    $('#dateTimePickerFechaConsulta').datetimepicker('disable');

    $('#datetimepicker8').datetimepicker({
        format: 'dd/MM/yyyy',
        pickTime: false,
        language: 'es'
    });

    $("#dateTimePickerAtencionNotaEvolucion").datetimepicker({
        startDate: new Date()
    });
    $("#dateTimePickerAtencionNotaEvolucion").datetimepicker('disable');

    $("#dateTimePickerConsultaNotaEvolucion").datetimepicker({
        changeDay: false,
        startDate: new Date(),
        changeMonth: false,
        changeYear: false,
        minDate: new Date(),
        format: 'dd/MM/yyyy hh:mm',
        pickTime: false,
        language: 'es'
    }).on('changeDate', function () {
        $("#calendarioNotaConsulta").addClass("fa fa-calendar");
    });

    $("#dateTimePickerFechaNacimiento").datetimepicker({
        changeDay: true,
        endDate: new Date(),
        changeMonth: true,
        changeYear: true,
        format: 'dd/MM/yyyy',
        pickTime: false,
        language: 'es'
    }).on('changeDate', function () {
        $('#dateTimePickerFechaNacimiento').datetimepicker('hide');
        calculaEdad();
        validaFechaNacimiento();
    });

    $('#dateTimePickerAltaEmpresa').datetimepicker('disable');

    try {
        $('#dateTimePickerRangeIndicadores').daterangepicker({
            showDropdowns: true,
            minDate: new Date("01/01/2000"),
            endDate: new Date(),
            language: 'es',
            locale: {
                format: 'DD/MM/YYYY'
            }
        }, function (start, end, label) {
            var years = moment().diff(start, 'years');
            var anioInicio = 2000
            var anioActual = (new Date).getFullYear();
            var comparacionAnios = anioActual - anioInicio;
            if (years > comparacionAnios) {
                $('#dateTimePickerRangeIndicadores').data('daterangepicker').setStartDate("01/01/2000");
                $('#dateTimePickerRangeIndicadores').data('daterangepicker').setEndDate(new Date());
            }

        });

        $('#dateTimePickerRangeMediciones').daterangepicker({
            showDropdowns: true,
            minDate: new Date("01/01/2000"),
            endDate: new Date(),
            language: 'es',
            locale: {
                format: 'DD/MM/YYYY'
            }
        }, function (start, end, label) {
            var years = moment().diff(start, 'years');
            var anioInicio = 2000
            var anioActual = (new Date).getFullYear();
            var comparacionAnios = anioActual - anioInicio;
            if (years > comparacionAnios) {
                $('#dateTimePickerRangeMediciones').data('daterangepicker').setStartDate("01/01/2000");
                $('#dateTimePickerRangeMediciones').data('daterangepicker').setEndDate(new Date());
            }

        });

        $('#dateTimePickerRangeAtencionMP').daterangepicker({
            showDropdowns: true,
            minDate: new Date("01/01/2000"),
            endDate: new Date(),
            language: 'es',
            locale: {
                format: 'DD/MM/YYYY'
            }
        }, function (start, end, label) {
            var years = moment().diff(start, 'years');
            var anioInicio = 2000
            var anioActual = (new Date).getFullYear();
            var comparacionAnios = anioActual - anioInicio;
            if (years > comparacionAnios) {
                $('#dateTimePickerRangeMediciones').data('daterangepicker').setStartDate("01/01/2000");
                $('#dateTimePickerRangeMediciones').data('daterangepicker').setEndDate(new Date());
            }

        });
        $('#dateTimePickerRangeEvaluacionMC').daterangepicker({
            showDropdowns: true,
            minDate: new Date("01/01/2000"),
            endDate: new Date(),
            language: 'es',
            locale: {
                format: 'DD/MM/YYYY'
            }
        }, function (start, end, label) {
            var years = moment().diff(start, 'years');
            var anioInicio = 2000
            var anioActual = (new Date).getFullYear();
            var comparacionAnios = anioActual - anioInicio;
            if (years > comparacionAnios) {
                $('#dateTimePickerRangeMediciones').data('daterangepicker').setStartDate("01/01/2000");
                $('#dateTimePickerRangeMediciones').data('daterangepicker').setEndDate(new Date());
            }

        });
    } catch (e) { }

    $("#dateTimePickerFechaVigorPoliticas").datetimepicker({
        changeDay: false,
        startDate: new Date(),
        changeMonth: false,
        changeYear: false,
        minDate: new Date(),
        format: 'dd/MM/yyyy',
        pickTime: false,
        language: 'es'
    }).on('changeDate', function () {
        $("#calendarioFechaVigorPoliticas").addClass("fa fa-calendar");
        $('#dateTimePickerFechaVigorPoliticas').datetimepicker('hide');
    });

    $("#dateTimePickerFechaVigenciaPoliticas").datetimepicker({
        changeDay: false,
        startDate: new Date(),
        changeMonth: false,
        changeYear: false,
        minDate: new Date(),
        changeDay: true,
        changeMonth: true,
        changeYear: true,
        format: 'dd/MM/yyyy',
        pickTime: false,
        language: 'es'
    }).on('changeDate', function () {
        $("#calendarioFechaVigenciaPoliticas").addClass("fa fa-calendar");
        $('#dateTimePickerFechaVigenciaPoliticas').datetimepicker('hide');

    });
    var date = new Date();
    date.setMonth(date.getMonth() - 84);//restamos para que acepte 7 años atras
    $("#dateTimePickerFechaInicioHechos").datetimepicker({
        format: "dd/MM/yyyy",
        startDate: new Date(date),
        endDate: new Date(),
        pickTime: false,
        language: 'es',
    }).on('changeDate', function () {
        $("#calendarioFechaInicioHecho  ").addClass("fa fa-calendar");
        $('#dateTimePickerFechaInicioHechos').datetimepicker('hide');

    });

    $("#dateTimePickerFechaFinHechos").datetimepicker({
        format: "dd/MM/yyyy",
        startDate: new Date(date),
        endDate: new Date(),
        pickTime: false,
        language: 'es',
    }).on('changeDate', function () {
        $("#calendarioFechaFinHecho").addClass("fa fa-calendar");
        $('#dateTimePickerFechaFinHechos').datetimepicker('hide');

    });

    $(".flexnav").flexNav();

    $('#exampleModalLong').on('shown.bs.modal', function () {
        $('#myInput').trigger('focus')
    })

    $('.btnNext').click(function (e) {
        var id = $(this).attr("id");
        e.preventDefault();
        $.ajax({
            type: "POST",
            url: 'WfHistoriaClinica.aspx/InsertaTab',
            data: JSON.stringify({ term: id }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (resultado) {
                $('.resp-tabs-list > .active').next('li').find('a').trigger('click');
            },
            error: function (XMLHttpRequest, textStatus, errorThrown) {
                var error = eval("(" + XMLHttpRequest.responseText + ")");
                aler(error.Message);
            }
        });
    });

    $('.btnPrevious').click(function () {
        $('.resp-tabs-list > .active').prev('li').find('a').trigger('click');
    });


    $('.btnNextHijoFicha').click(function () {

        $('.resp-tabs-list > .activeHijo').next('li').find('a').trigger('click');

    });

    $('.btnPreviousHijoFicha').click(function () {
        $('.resp-tabs-list > .activeHijo').prev('li').find('a').trigger('click');
    });

    $('.btnNextHijoHLaboral').click(function () {

        $('.resp-tabs-list > .activeHijoLaboral').next('li').find('a').trigger('click');

    });

    $('.btnPreviousHijoHLaboral').click(function () {
        $('.resp-tabs-list > .activeHijoLaboral').prev('li').find('a').trigger('click');
    });

    $('.btnNextHijoHPersonal').click(function () {

        $('.resp-tabs-list > .activeHijoPersonal').next('li').find('a').trigger('click');

    });

    $('.btnPreviousHijoHPersonal').click(function () {
        $('.resp-tabs-list > .activeHijoPersonal').prev('li').find('a').trigger('click');
    });

    $('.btnNextHijoInca').click(function () {

        $('.resp-tabs-list > .activeHijoInca').next('li').find('a').trigger('click');

    });

    $('.btnPreviousHijoInca').click(function () {
        $('.resp-tabs-list > .activeHijoInca').prev('li').find('a').trigger('click');
    });


    $('.btnNextHijoAux').click(function () {

        $('.resp-tabs-list > .activeHijoAux').next('li').find('a').trigger('click');

    });

    $('.btnPreviousHijoAux').click(function () {
        $('.resp-tabs-list > .activeHijoAux').prev('li').find('a').trigger('click');
    });

});
//Valida la longitud maxima de un input text de tipo Multiline
function maxMultiLineLength(text, long) {
    var maxlength = new Number(long);
    if (text.value.length > maxlength) {
        text.value = text.value.substring(0, maxlength);
    }
}

function ocultaAvisoEmpresa() {
    document.getElementById('pnlMensaje').style.display = 'none';
}

function muestraAvisoEmpresa() {
    var param = "";
    $(document).ready(function () {
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/MasterService.asmx/avisoEmpresa',
            dataType: 'json',
            data: JSON.stringify({}),
            success: function (data) {
                document.getElementById('pnlMensaje').style.display = 'block';
                document.getElementById('lblTextoMensaje').innerHTML = data.d;
            },
            error: function (err) {
                document.getElementById('pnlMensaje').style.display = 'block';
                document.getElementById('textoCampoVacio').innerHTML = "Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.";
            }
        });
    });
}

/*buscador y panel*/

function busquedaotras() {
    document.getElementById("nuevabusqueda").style.display = 'block';
}

function botonaceptarbusqueda() {
    document.getElementById("nuevabusqueda").style.display = 'none';
}

function botoncancelarbusqueda() {
    document.getElementById("nuevabusqueda").style.display = 'none';
}

$(".oculto").hide();
$(".inf").click(function () {
    var nodo = $(this).attr("href");

    if ($(nodo).is(":visible")) {
        $(nodo).hide();
        return false;
    } else {
        $(".oculto").hide("slow");
        getInfoGeneralPanelColaborador();
        $(nodo).fadeToggle("fast");
        return false;
    }
});

function getInfoGeneralPanelColaborador() {
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServicePanelColaborador.asmx/getInfoGeneralPanelColaborador',
        dataType: 'json',
        data: JSON.stringify({}),
        success: function (data) {
            document.getElementById("numeroColaborador").innerHTML = " " + data.d.noColaborador;
            document.getElementById("nombreColaborador").innerHTML = " " + data.d.NombreCompleto;
            document.getElementById("sexoColaborador").innerHTML = " " + data.d.DescGenero;
            document.getElementById("edadColaborador").innerHTML = " " + data.d.Edad;
            document.getElementById("status").innerHTML = " " + data.d.DescEstatus;
            document.getElementById("fechaAlta").innerHTML = " " + data.d.fechaAltaEmpresa;
            document.getElementById("antiguedad").innerHTML = " " + data.d.AntiguedadEmpresa;
            document.getElementById("uOperativa").innerHTML = " " + data.d.UnidadNegocio.DescCatUnidadNegocio;
            document.getElementById("areaEmpleado").innerHTML = " " + data.d.AreadeSalud.DescCatAreaSalud;
            document.getElementById("tipoRiesgoEmpleado").innerHTML = " " + data.d.Riesgo.DescRiego;

        },
        error: function (err) {

        }
    });
}

var vistaPreviaDoc = '<div class="modalPoliticas" id="contenedorDoc_{idDoComp}" style="display: none;">' +
                         '<h2><span>{tituloDoc}</span></h2>' +
                         '<embed type="application/pdf" class="modalPoliticasConteiner" src="{binDoc}"/>' +
                         '<div class="d-flex flex-column flex-md-row justify-content-center justify-content-around">' +
                            '<div class="form-check">' +
                                '<label class="form-check-label">' +
                                    '<input type="checkbox" id="cbAceptar_{idDoComp}" onclick="manipularBtnSiguiente({idDoComp});"/> Acepto las políticas' +
                                '</label>' +
                            '</div>' +
                            '<button type="button" class="btn btn-red" id="btnSiguiente_{idDoComp}" onclick="guardarLecturaDoc({idDoComp});" disabled="disabled">Siguiente</button>' +
                         '</div>' +
                     '</div>';

function obtenerDocsComplementarios() {
    doAjax.call(settings = {
        url: 'Servicios/ServicePoliticas.asmx/obtenerDocsComplementarios'
    },
    params = {},
    function success(response) {
        if (response.d != null && response.d.length > 0) {
            var documentos = response.d;

            $contenedorVistaPreviaDocs = $('#contenedorVistaPreviaDocs');

            documentos.forEach(function (documento) {
                var idDoComp = documento.idDoComp;

                var tituloDoc = documento.nombreDoc;
                var binDoc = generarObjectURL(documento.docBinarioStr, 'application/pdf');

                if (idDoComp > 0 && tituloDoc.trim() != '' && binDoc.trim() != '') {
                    var fragmento = vistaPreviaDoc.replace(/\{idDoComp\}/g, idDoComp)
                        .replace('{tituloDoc}', tituloDoc).replace('{binDoc}', binDoc);

                    $contenedorVistaPreviaDocs.append(fragmento);
                }

                if ($('div[id^="contenedorDoc_"]').find(':visible').length == 0) {
                    $('#pnlDocsComplementarios').show();
                    $('#contenedorDoc_' + idDoComp).show();
                }
            });
        }
    },
    function complete(response) { },
    showLoading = true);
}

function manipularBtnSiguiente(idDoComp) {
    if (idDoComp > 0) {
        var seleccionado = $('#cbAceptar_' + idDoComp).prop('checked');

        $('#btnSiguiente_' + idDoComp).prop('disabled', !seleccionado);
    }
}

function guardarLecturaDoc(idDoComp) {
    if (idDoComp > 0) {
        doAjax.call(settings = {
            url: 'Servicios/ServicePoliticas.asmx/guardarLecturaPorDoc'
        },
        params = { idDoComp: idDoComp, clave: 4 },
        function success(response) {
            if (response.d != null && response.d > 0) {
                var siguiente = $('#contenedorDoc_' + idDoComp + '+ div[id^="contenedorDoc_"]');
                $('#contenedorDoc_' + idDoComp).hide();

                if (siguiente != undefined && siguiente.length > 0) {
                    siguiente.show();
                } else {
                    $('#pnlDocsComplementarios').hide();
                    location.reload();
                }
            }
        },
        function complete(response) { },
        showLoading = false);
    }
}

function redirectMenu() {
    if (globalTipoAccesoUsuarioSesion != null && globalTipoAccesoUsuarioSesion != undefined && "Master".localeCompare(globalTipoAccesoUsuarioSesion) == 0) {
        location.href = "./WfMenu.aspx";
    } else if (globalTipoAccesoUsuarioSesion == null && globalTipoAccesoUsuarioSesion == undefined) {
        doAjax.call(settings = {
            url: 'Servicios/ServiceUsuarios.asmx/obtenerTipoAccesoSesion'
        },
   params = {},
   function success(response) {
       var tipoAcceso = response.d;

       if (tipoAcceso != null && tipoAcceso != undefined && "Master".localeCompare(tipoAcceso) == 0) {
           location.href = "./WfMenu.aspx";
       }
   },
   function complete(response) { },
   showLoading = false);

    }
   
}


