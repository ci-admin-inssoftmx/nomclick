var globalTxtDescripcion = document.getElementById('txtDescripcion');
var globalPnlFiltros = document.getElementById('pnlFiltros');
var globalDdlCicloEvaluacion = document.getElementById('ddlCicloEvaluacion');
var globalDdlAlcance = document.getElementById('ddlAlcance');

var globalPnlGeneral = document.getElementById('pnlGeneral');
var globalPnlCicloEvaluacion = document.getElementById('pnlCicloEvaluacion');
var globalPnlAlcance = document.getElementById('pnlAlcance');
var globalTabAcontecimientoTraumatico = document.getElementById('nav-tab-ats-titulo');
var globalTabCategoriasRiesgo = document.getElementById('nav-tab-categoriasRiesgo');
var globalBarChartATS = document.getElementById('barChartATS');
var globalBarChartBuzonQD = document.getElementById('barChartBuzonQD');
var globalTooltipPlan = document.getElementById('tooltipPlan');
var globalNavTabPlanDeAccion = document.getElementById('nav-tab-planDeAccion');

var indicadorCompleto = '<img src="AppTema/imagenes/panelGeneral/correct.svg"/>';
var indicadorAvance = '<span class="porcentajeCirculo">{porcentaje}<span style="font-weight: 100; font-size: 24px">%</span></span>';
var coloresClass = {
    rojo: 'rojoPanel',
    naranja: 'naranjaPanel',
    amarillo: 'amarilloPanel',
    verdeClaro: 'verdeClaroPanel',
    verdeOscuro: 'verdeOscuroPanel'
}
var coloresHex = {
    rojo: '#E50909',
    naranja: '#FF5722',
    amarillo: '#EFE10F',
    verdeClaro: '#00D41E',
    verdeOscuro: '#349742'
}
var coloresNivelesRiesgoHex = {
    muy_alto: '#FF0000',
    alto: '#FFC000',
    medio: '#E5E500',
    bajo: '#6BF56E',
    nulo: '#9BE5F7'
}
var coloresTarjetasClass = {
    muy_alto: 'muyAltoCard ',
    alto: 'altoCard ',
    medio: 'medioCard ',
    bajo: 'bajoCard ',
    nulo: 'nuloCard'
}
var subTitulos = {
    proceso: 'fomentar un entorno saludable',
    acontecimientoTraumatico: 'candidatos para Control',
    categoriasRiesgo: 'fomentar un entorno saludable',
    buzonQuejas: 'escuchando al trabajador'
}
var ejecucionTimeout;
var porcentajesATS = {
    atsCandidatoM: 0,
    atsCandidatoF: 0,
    atsNoCandidatoM: 0,
    atsNoCandidatoF: 0
}
var porcentajesBuzonQD = {
    buzonQuejasResueltasM: 0,
    buzonTotalQuejasM: 0,
    buzonQuejasResueltasF: 0,
    buzonTotalQuejasF: 0,
    buzonDenunciasResueltasM: 0,
    buzonTotalDenunciasM: 0,
    buzonDenunciasResueltasF: 0,
    buzonTotalDenunciasF: 0
}
var globalTabActual = '';
var tooltipNivelesRiesgo = {
    muyAlto: 'Se requiere realizar el análisis de cada categoría y dominio para establecer las acciones de ' +
    'intervención apropiadas, mediante un Programa de intervención que deberá incluir evaluaciones ' +
    'específicas, y contemplar campañas de sensibilización, revisar la política de prevención de ' +
    'riesgos psicosociales y programas para la prevención de los factores de riesgo psicosocial, la ' +
    'promoción de un entorno organizacional favorable y la prevención de la violencia laboral, así ' +
    'como reforzar su aplicación y difusión.',
    alto: 'Se requiere realizar un análisis de cada categoría y dominio, de manera que se puedan ' +
    'determinar las acciones de intervención apropiadas a través de un Programa de intervención, ' +
    'que podrá incluir una evaluación específica y deberá incluir una campaña de sensibilización, ' +
    'revisar la política de prevención de riesgos psicosociales y programas para la prevención de los ' +
    'factores de riesgo psicosocial, la promoción de un entorno organizacional favorable y la ' +
    'prevención de la violencia laboral, así como reforzar su aplicación y difusión.',
    medio: 'Se requiere revisar la política de prevención de riesgos psicosociales y programas para la ' +
    'prevención de los factores de riesgo psicosocial, la promoción de un entorno organizacional ' +
    'favorable y la prevención de la violencia laboral, así como reforzar su aplicación y difusión, ' +
    'mediante un Programa de intervención.',
    bajo: 'Es necesario una mayor difusión de la política de prevención de riesgos psicosociales y ' +
    'programas para: la prevención de los factores de riesgo psicosocial, la promoción de un entorno ' +
    'organizacional favorable y la prevención de la violencia laboral.',
    nulo: 'El riesgo resulta despreciable por lo que no se requiere medidas adicionales.'
}
var divCategoria = '<div class="d-flex align-items-center">' +
                        '<div class="mb-5 d-flex align-items-center">' +
                            '<img class="mr-3" src="AppTema/imagenes/panelGeneral/poligonoOrange.png"/>' +
                            '<div class="position-relative col-md-5 ml-2 cardPanel d-flex align-items-center">' +
                                '<h2 class="position-absolute titleCategorias" id="categoriaPromedio_{categoriaIdGrupo}">0</h2>' +
                                '<svg xmlns="http://www.w3.org/2000/svg" width="109.206" height="97.142" viewBox="0 0 139.206 117.142">' +
                                    '<path id="categoriaColor_{categoriaIdGrupo}" d="M1410.608,529.082a25.3,25.3,0,0,1,11.773,18.8,20.408,20.408,0,1,0-11.773-18.8Zm-13.378,41.8a20.412,20.412,0,1,0-20.417-20.409,20.411,20.411,0,0,0,20.417,20.409Zm8.662,1.392h-17.322a26.176,26.176,0,0,0-26.143,26.143v21.19l.059.33,1.459.459a119.079,119.079,0,0,0,35.541,5.726c19.214,0,30.343-5.472,31.039-5.828l1.357-.686h.145v-21.19a26.164,26.164,0,0,0-26.134-26.143Zm33.776-21.071h-17.186a25.154,25.154,0,0,1-7.77,17.525,31.05,31.05,0,0,1,22.191,29.723v6.524c16.972-.621,26.753-5.429,27.4-5.752l1.358-.695h.152v-21.19a26.17,26.17,0,0,0-26.143-26.134Zm-78.26-1.391a20.287,20.287,0,0,0,10.858-3.156,25.3,25.3,0,0,1,9.5-16.117c.017-.38.061-.753.061-1.145a20.418,20.418,0,1,0-20.419,20.417Zm18.341,18.916a25.188,25.188,0,0,1-7.763-17.431c-.636-.044-1.273-.094-1.915-.094h-17.322a26.164,26.164,0,0,0-26.143,26.134v21.19l.05.33,1.459.458a122.5,122.5,0,0,0,29.443,5.531v-6.4a31.051,31.051,0,0,1,22.19-29.723Zm0,0" transform="translate(-1326.605 -508.98)" fill="#9BE5F7" />' +
                                '</svg>' +
                            '</div>' +
                            '<div class="col-md-6 ml-4">' +
                                '<h6>{categoriaValor}</h6>' +
                            '</div>' +
                        '</div>' +
                   '</div>';
var divDominios = '<div class="d-flex">{dominios}</div>'
var divDominio = '<div class="mb-5 {espacioClass} tooltip-pnl-general">' +
                      '<div class="d-flex align-items-center cardPanel nuloCard flex-column" id="dominioColor_{dominioIdGrupo}">' +
                           '<h2 class="m-0" id="dominioPromedio_{dominioIdGrupo}">0</h2>' +
                           '<div class="p-3">' +
                                '<h6>{dominioValor}</h6>' +
                           '</div>' +
                      '</div>' +
                      '<span id="tooltipDominio_{dominioIdGrupo}" class="tooltext-pnl-general tooltip-pnl-dominios">' +
                            '{ulDimensiones}' +
                      '</span>' +
                 '</div>';
var ulDimensiones = '<ul>{dimensiones}</ul>';
var liDimension = '<li>{dimensionValor}</li>';

/**
* Funcion que permite cargar las funciones principales en el onload.
*/
function cargarFuncionesPanelGeneral() {
    doAjax.filtrosPredeterminados();

    navegacionTabs();
    google.charts.load('current', { 'packages': ['corechart'] });
}

function controlarTipoAcceso() {
    doAjax.call(settings = {
        url: 'Servicios/ServiceUsuarios.asmx/obtenerTipoAccesoSesion'
    },
    params = {},
    function success(response) {
        var tipoAcceso = response.d;

        if (tipoAcceso == 'Colaborador') {
            autoSeleccionarCicloEvaluacion();

            $('div#nav-tabContentPanelGeneral a').each(function (index) {
                $(this).removeAttr('href').css('cursor', 'default');
                $(this).find('[class="SubPanel"]').css('text-decoration', 'none');
            });

            globalNavTabPlanDeAccion.style.display = 'none';
        } else {
            globalNavTabPlanDeAccion.style.display = 'block';
        }
    },
    function complete(response) { },
    showLoading = false);
}

/**
* Manipula la navegacion de los tabs.
*/
function navegacionTabs() {
    $('a[data-toggle="tab"]').on('show.bs.tab', function (e) {
        var href = e.relatedTarget.getAttribute("href");

        if ($(href).hasClass('active')) {
            $(href).removeClass('active');
        }
    });

    $('#nav-tab-panel-general a[href^="#nav-"]').click(function () {
        var tabActual = $(this).attr('href');
        tabActual = tabActual.replace(/\#nav\-/gi, '');
        globalTabActual = tabActual;

        globalTxtDescripcion.innerText = '(' + subTitulos[tabActual] + ')';

        switch (tabActual) {
            case 'buzonQuejas':
                globalPnlCicloEvaluacion.style.display = 'none';
                globalPnlAlcance.style.display = 'none';
                break
            default:
                globalPnlCicloEvaluacion.style.display = 'block';
                globalPnlAlcance.style.display = 'block';
                break;
        }

        obtenerInfoPanelGeneral(false, tabActual);
    });
}

/**
* Autoselecciona el ciclo en curso en caso de ser el tipo de accoso Colaborador.
*/
function autoSeleccionarCicloEvaluacion() {
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    var idCentroDeTrabajo = globalDdlCentroDeTrabajo.value;

    if (idEmpresa > 0 && idCentroDeTrabajo > 0) {
        doAjax.call(settings = {
            url: 'Servicios/ServiceNom035.asmx/obtenerEvaluacionEnCurso'
        },
        params = { idEmpresa: idEmpresa, idCentroDeTrabajo: idCentroDeTrabajo },
        function success(response) {
            hacerCampoNoObligatorio(globalDdlCicloEvaluacion.id);

            var evaluacion = response.d;

            if (evaluacion != null && evaluacion.idEvaluacion > 0) {
                globalDdlCicloEvaluacion.value = evaluacion.idEvaluacion;
                globalDdlCicloEvaluacion.onchange();
            }
        },
        function complete(response) {},
        showLoading = true);
    }
}

/**
* Recupera el conjunto de ciclos de evaluacion con base a la empresa y ct.
*/
function obtenerCiclosEvaluacion() {
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    var idCentroDeTrabajo = globalDdlCentroDeTrabajo.value;

    if (idEmpresa > 0 && idCentroDeTrabajo > 0) {
        doAjax.call(settings = {
            url: 'Servicios/ServicePanelGeneral.asmx/obtenerCiclosEvaluacion'
        },
        params = { idEmpresa: idEmpresa, idCentroDeTrabajo: idCentroDeTrabajo },
        function success(response) {
            limpiarCombos(globalDdlCicloEvaluacion.id);

            if (response.d.length > 0) {
                var i = 0;
                response.d.forEach(function (element) {
                    var fechaInicio = new Date(parseInt(element.fechaInicio.substr(6)));

                    Date.prototype.ddmmyy = function () {
                        var mm = this.getMonth() + 1;
                        var dd = this.getDate();

                        return [
                             (dd > 9 ? '' : '0') + dd,
                             (mm > 9 ? '' : '0') + mm,
                             this.getFullYear()

                        ].join('');
                    };

                    var ciclo = element.cicloEvaluacion + '-' + fechaInicio.ddmmyy();

                    globalDdlCicloEvaluacion.options[(i += 1)] = new Option(ciclo, element.idEvaluacion);

                    if (element.estatus == 'INACTIVO') {
                        globalDdlCicloEvaluacion.options[i].disabled = true;
                    }
                });
            } else {
                globalDdlCicloEvaluacion.value = 0;
            }
        },
        function complete(response) {
            controlarTipoAcceso();
        },
        showLoading = true);
    }
}

/**
* Manipula el tab de Categorias de riesgo.
*/
function manipularTabCategoriasRiesgo() {
    var idEvaluacion = globalDdlCicloEvaluacion.value;

    if (idEvaluacion > 0) {
        doAjax.call(settings = {
            url: 'Servicios/ServicePanelGeneral.asmx/obtenerGuiasEvaluacion'
        },
        params = { idEvaluacion: idEvaluacion },
        function success(response) {
            var guias = response.d;

            if (guias != null) {
                if (guias.length > 1) {
                    globalTabCategoriasRiesgo.style.display = 'block';
                } else {
                    globalTabCategoriasRiesgo.style.display = 'none';
                }

                var guiasDiagnostico = '';
                for (var x = 0; x < guias.length; x++) {
                    var guia = guias[x];

                    guiasDiagnostico += guia.descripcionAbrev + (x < guias.length - 1 ? ' + ' : '');
                }

                globalTabAcontecimientoTraumatico.innerHTML = 'Diagnóstico ({guiasDiagnostico})'.replace('{guiasDiagnostico}', guiasDiagnostico);
            }

            $('#nav-tab-proceso').click();
        },
        function complete(response) { },
        showLoading = false);
    } else {
        globalTabCategoriasRiesgo.style.display = 'none';
    }
}

/**
* Recupera el catalogo de Alcance con base a la evaluacion.
*/
function obtenerCatAlcance() {
    var idEvaluacion = globalDdlCicloEvaluacion.value;

    if (idEvaluacion > 0) {
        doAjax.call(settings = {
            url: 'Servicios/ServicePanelGeneral.asmx/obtenerCatAlcance'
        },
        params = {},
        function success(response) {
            limpiarCombos(globalDdlAlcance.id);

            if (response.d.length > 0) {
                var i = 0;
                response.d.forEach(function (element) {
                    globalDdlAlcance.options[(i += 1)] = new Option(element.valor, element.clave);
                });
            } else {
                globalDdlAlcance.value = 0;
            }
        },
        function complete(response) { },
        showLoading = true);
    }
}

/**
* Recupera la informacion relacionada al panel general por modalidad.
*/
function obtenerInfoPanelGeneral(banderaAsync, tabActual) {
    var idAlcance = globalDdlAlcance.value;

    if (!banderaAsync) {
        ocultarComponentesPanelGeneral();
    }

    var solicitud = {
        idEmpresa: doAjax.obtenerIdentificadorEmpresa(),
        idCentroDeTrabajo: globalDdlCentroDeTrabajo.value,
        idEvaluacion: globalDdlCicloEvaluacion.value,
        idAlcance: idAlcance
    }

    if (tabActual == undefined || tabActual == null || tabActual == '') {
        tabActual = $('#nav-tab-panel-general a[href^="#nav-"][class*="active"]').attr('href');
        tabActual = tabActual.replace(/\#nav\-/gi, '');
    }

    switch (tabActual) {
        case 'proceso':
            if (idAlcance > 0) {
                obtenerInfoProceso(solicitud, banderaAsync);
            }
            break;
        case 'acontecimientoTraumatico':
            if (idAlcance > 0) {
                obtenerInfoATS(solicitud, banderaAsync);
            }
            break;
        case 'categoriasRiesgo':
            if (idAlcance > 0) {
                obtenerCategoriasDominiosDimensiones(solicitud, banderaAsync);
                obtenerInfoCategoriasRiesgo(solicitud, banderaAsync);
            }
            break;
        case 'buzonQuejas':
            obtenerInfoBuzonQD(solicitud, banderaAsync);
            break;
        default:
            ocultarComponentesPanelGeneral();
            break;
    }
}

/**
* Realiza la peticion al servicio para recuperar la estadistica de proceso.
*/
function obtenerInfoProceso(solicitud, banderaAsync) {
    doAjax.call(settings = {
        url: 'Servicios/ServicePanelGeneral.asmx/obtenerInfoProceso'
    },
    params = { solicitud: solicitud },
    function success(response) {
        if (response.d != null) {
            globalPnlGeneral.style.display = 'block';

            for (var tipo in response.d) {
                controlarValoresProceso(response.d[tipo], tipo);
            }

            ejecucionTimeout = setTimeout(function () { obtenerInfoPanelGeneral(true); }, 120000);
        }
    },
    function complete(response) { },
    showLoading = (!banderaAsync ? true : false));
}

/**
* Controla los elementos del tab de proceso para 
* asignar los valores de la estadistica y el semaforo.
*/
function controlarValoresProceso(info, identificador) {
    var fragmento = '';
    var color = '';
    var avance = '{avance} / {total}';

    var porcentaje = 0;
    var avanceMasculino = 0;
    var avanceFemenino = 0;
    var avanceAmbos = 0;

    if (info != null) {
        porcentaje = Math.round(info.porcentajeAvance);

        avanceMasculino = avance.replace('{avance}', info.totalTrabajadoresAvanceM).replace('{total}', info.totalTrabajadoresM);
        avanceFemenino = avance.replace('{avance}', info.totalTrabajadoresAvanceF).replace('{total}', info.totalTrabajadoresF);
        avanceAmbos = avance.replace('{avance}', (info.totalTrabajadoresAvanceA)).replace('{total}', info.totalTrabajadores);
    } else {
        avanceMasculino = avance.replace('{avance}', 0).replace('{total}', 0);
        avanceFemenino = avance.replace('{avance}', 0).replace('{total}', 0);
        avanceAmbos = avance.replace('{avance}', 0).replace('{total}', 0);
    }

    $circulo = $('#' + identificador + 'Circulo');
    $barra = $('#' + identificador + 'Barra');
    $descarga = $('#' + identificador + 'Descarga');
    $avanceM = $('#' + identificador + 'AvanceM');
    $avanceF = $('#' + identificador + 'AvanceF');
    $avanceA = $('#' + identificador + 'AvanceA');

    for (var c in coloresClass) {
        $circulo.removeClass(coloresClass[c]);
        $barra.removeClass(coloresClass[c]);
    }

    $circulo.find('img').remove();
    $circulo.find('span').remove();

    if (porcentaje >= 100) {
        fragmento = indicadorCompleto;

        color = coloresClass.verdeOscuro;
    } else {
        if (porcentaje < 0) {
            porcentaje = 0;
        }

        fragmento = indicadorAvance.replace('{porcentaje}', porcentaje);

        if (porcentaje >= 0 && porcentaje <= 19) {
            color = coloresClass.rojo;
        } else if (porcentaje >= 20 && porcentaje <= 39) {
            color = coloresClass.naranja;
        } else if (porcentaje >= 40 && porcentaje <= 69) {
            color = coloresClass.amarillo
        } else if (porcentaje >= 70 && porcentaje <= 99) {
            color = coloresClass.verdeClaro;
        }
    }

    $circulo.addClass(color);
    $circulo.append(fragmento);

    $barra.addClass(color);
    $barra.width(porcentaje + '%');
    $descarga.hide();
    $avanceM.text(avanceMasculino);
    $avanceF.text(avanceFemenino);
    $avanceA.text(avanceAmbos);
}

/**
* Realiza la peticion al servicio para recuperar la estadistica de ATS.
*/
function obtenerInfoATS(solicitud, banderaAsync) {
    doAjax.call(settings = {
        url: 'Servicios/ServicePanelGeneral.asmx/obtenerInfoATS'
    },
    params = { solicitud: solicitud },
    function success(response) {
        if (response.d != null) {
            globalPnlGeneral.style.display = 'block';

            for (var tipo in response.d) {
                controlarValoresATS(response.d[tipo], tipo);
            }

            ejecucionTimeout = setTimeout(function () { obtenerInfoPanelGeneral(true); }, 120000);
        }
    },
    function complete(response) {
        google.charts.setOnLoadCallback(generarGraficasATS);
    },
    showLoading = (!banderaAsync ? true : false));
}

/**
* Controla los elementos del tab de ATS para 
* asignar los valores de la estadistica.
*/
function controlarValoresATS(info, identificador) {
    var color = '';
    var avance = '{avance} / {total}';

    var porcentaje = 0;
    var avanceMasculino = 0;
    var avanceFemenino = 0;
    var avanceAmbos = 0;

    if (info != null) {
        porcentaje = Math.round(info.porcentajeAvance);

        avanceMasculino = avance.replace('{avance}', info.totalTrabajadoresAvanceM).replace('{total}', info.totalTrabajadoresM);
        avanceFemenino = avance.replace('{avance}', info.totalTrabajadoresAvanceF).replace('{total}', info.totalTrabajadoresF);
        avanceAmbos = avance.replace('{avance}', (info.totalTrabajadoresAvanceA)).replace('{total}', info.totalTrabajadores);
    } else {
        avanceMasculino = avance.replace('{avance}', 0).replace('{total}', 0);
        avanceFemenino = avance.replace('{avance}', 0).replace('{total}', 0);
        avanceAmbos = avance.replace('{avance}', 0).replace('{total}', 0);
    }

    $circulo = $('#' + identificador + 'Circulo');
    $avanceM = $('#' + identificador + 'AvanceM');
    $avanceF = $('#' + identificador + 'AvanceF');
    $avanceA = $('#' + identificador + 'AvanceA');


    if (porcentaje < 0) {
        porcentaje = 0;
    }

    $circulo.text(porcentaje);
    $avanceM.text(avanceMasculino);
    $avanceF.text(avanceFemenino);
    $avanceA.text(avanceAmbos);

    switch (identificador) {
        case 'atsCandidato':
            porcentajesATS.atsCandidatoM = calcularPorcentajeTotal(info.totalTrabajadoresAvanceM, info.totalTrabajadoresM, false);
            porcentajesATS.atsCandidatoF = calcularPorcentajeTotal(info.totalTrabajadoresAvanceF, info.totalTrabajadoresF, false);
            break;
        case 'atsNoCandidato':
            porcentajesATS.atsNoCandidatoM = calcularPorcentajeTotal(info.totalTrabajadoresAvanceM, info.totalTrabajadoresM, false);
            porcentajesATS.atsNoCandidatoF = calcularPorcentajeTotal(info.totalTrabajadoresAvanceF, info.totalTrabajadoresF, false);
            break;
    }
}

/**
* Genera las graficas de Acontecimientos traumaticos.
*/
function generarGraficasATS() {
    globalBarChartATS.style.display = 'block';

    var data = google.visualization.arrayToDataTable([
          ['Element', 'Density', { role: 'annotation' }, { role: 'style' }],
          ['Candidatos \n  para Control', porcentajesATS.atsCandidatoM, (porcentajesATS.atsCandidatoM + '%'), '#fc0505'],
          ['Candidatos \n  para Prevención', porcentajesATS.atsNoCandidatoM, (porcentajesATS.atsNoCandidatoM + '%'), '#b9b7b7'],
          ['Candidatos \n  para Control', porcentajesATS.atsCandidatoF, (porcentajesATS.atsCandidatoF + '%'), '#fc0505'],
          ['Candidatos \n  para Prevención', porcentajesATS.atsNoCandidatoF, (porcentajesATS.atsNoCandidatoF + '%'), '#b9b7b7']
    ]);

    var view = new google.visualization.DataView(data);
    var options = {
        height: 400,
        width: 800,
        bar: { groupWidth: '95%' },
        legend: { position: 'none' },
        vAxis: {
            baseline: 0,
            baselineColor: '#000000',
            minValue: 0,
            maxValue: 100,
            format: '#\'%\'',
            ticks: [0, 100]
        },
        vAxes: [
            {
                gridlines: { color: 'transparent' }
            }
        ],
        hAxis: {
            baseline: 0,
            baselineColor: '#000000'
        },
        tooltip: {
            trigger: 'none'
        }
    };

    var chart = new google.visualization.ColumnChart(globalBarChartATS);
    chart.draw(view, options);
}

/**
* Realiza la peticion para recuperar las Categorias, Dominios y Dimensiones por evaluacion.
*/
function obtenerCategoriasDominiosDimensiones(solicitud, banderaAsync) {
    if (!banderaAsync) {
        doAjax.call(settings = {
            url: 'Servicios/ServicePanelGeneral.asmx/obtenerCategoriasDominiosDimensiones'
        },
        params = { idEvaluacion: solicitud.idEvaluacion },
        function success(response) {
            if (response.d != null) {
                controlarCategoriasDominiosDimensiones(response.d);
            }
        },
        function complete(response) { },
        showLoading = false);
    }
}

function controlarCategoriasDominiosDimensiones(listas) {
    $('#tooltipMuyAlto').text(tooltipNivelesRiesgo.muyAlto);
    $('#tooltipAlto').text(tooltipNivelesRiesgo.alto);
    $('#tooltipMedio').text(tooltipNivelesRiesgo.medio);
    $('#tooltipBajo').text(tooltipNivelesRiesgo.bajo);
    $('#tooltipNulo').text(tooltipNivelesRiesgo.nulo);

    $('#dominiosDinamicos > div + *').remove();
    $('#categoriasDinamicas > *').remove();
    if (listas != null) {
        if (listas.listaCategorias != null && listas.listaCategorias.length > 0) {
            listas.listaCategorias.forEach(function (categoria) {
                var fragmentoCategoria = divCategoria.replace(/\{categoriaIdGrupo\}/gi, categoria.clave).replace('{categoriaValor}', categoria.valor);

                if (listas.listaDominios != null && listas.listaDominios.length > 0) {
                    var dominios = listas.listaDominios.filter(item => item.idGrupo == categoria.clave);
                    var fragmentoDominios = '';

                    dominios.reverse();
                    dominios.forEach(function (dominio, index) {
                        var fragmentoDimensiones = '';

                        if (listas.listaDimensiones != null && listas.listaDimensiones.length > 0) {
                            var dimensiones = listas.listaDimensiones.filter(item => item.idGrupo == dominio.clave);

                            dimensiones.forEach(function (dimension) {
                                fragmentoDimensiones += liDimension.replace('{dimensionValor}', dimension.valor);
                            });

                            fragmentoDimensiones = ulDimensiones.replace('{dimensiones}', fragmentoDimensiones);
                        }

                        fragmentoDominios += divDominio.replace('{espacioClass}', (index == dominios.length - 1 ? '' : 'mr-4'))
                            .replace(/\{dominioIdGrupo\}/gi, dominio.clave).replace('{dominioValor}', dominio.valor)
                            .replace('{ulDimensiones}', fragmentoDimensiones);
                    });

                    fragmentoDominios = divDominios.replace('{dominios}', fragmentoDominios);

                    $('#dominiosDinamicos').append(fragmentoDominios);
                }

                $('#categoriasDinamicas').append(fragmentoCategoria);
            });
        }
    }
}

/**
* Realiza la peticion al servicio para recuperar la estadistica de Buzon de quejas/denuncias.
*/
function obtenerInfoCategoriasRiesgo(solicitud, banderaAsync) {
    doAjax.call(settings = {
        url: 'Servicios/ServicePanelGeneral.asmx/obtenerInfoCategoriasRiesgo'
    },
    params = { solicitud: solicitud },
    function success(response) {
        if (response.d != null) {
            globalPnlGeneral.style.display = 'block';

            for (var tipo in response.d) {
                controlarValoresCategoriasRiesgo(response.d[tipo], tipo);
            }

            ejecucionTimeout = setTimeout(function () { obtenerInfoPanelGeneral(true); }, 120000);
        }
    },
    function complete(response) { },
    showLoading = (!banderaAsync ? true : false));
}

/**
* Controla los elementos del tab de Categorias de riesgo para 
* asignar los valores de la estadistica.
*/
function controlarValoresCategoriasRiesgo(info, identificador) {
    var avance = '{avance} / {total}';

    var avanceMasculino = 0;
    var avanceFemenino = 0;
    var avanceAmbos = 0;

    if (info != null) {
        avanceMasculino = avance.replace('{avance}', info.totalTrabajadoresAvanceM).replace('{total}', info.totalTrabajadoresM);
        avanceFemenino = avance.replace('{avance}', info.totalTrabajadoresAvanceF).replace('{total}', info.totalTrabajadoresF);
        avanceAmbos = avance.replace('{avance}', (info.totalTrabajadoresAvanceA)).replace('{total}', info.totalTrabajadores);
    } else {
        avanceMasculino = avance.replace('{avance}', 0).replace('{total}', 0);
        avanceFemenino = avance.replace('{avance}', 0).replace('{total}', 0);
        avanceAmbos = avance.replace('{avance}', 0).replace('{total}', 0);
    }

    $avanceM = $('#' + identificador + 'AvanceM');
    $avanceF = $('#' + identificador + 'AvanceF');
    $avanceA = $('#' + identificador + 'AvanceA');

    $avanceM.text(avanceMasculino);
    $avanceF.text(avanceFemenino);
    $avanceA.text(avanceAmbos);

    if (info.promediosDominios != null) {
        info.promediosDominios.forEach(function (dominio) {
            for (var c in coloresTarjetasClass) {
                $('#dominioPromedio_' + dominio.identificador).removeClass(coloresTarjetasClass[c]);
            }

            $('#dominioPromedio_' + dominio.identificador).text(dominio.promedio.toFixed(2));

            var nivelRiesgo = generarIdentificadorValido(dominio.nivelRiesgo).toLowerCase();
            var colorClass = coloresTarjetasClass[nivelRiesgo];
            $('#dominioColor_' + dominio.identificador).addClass(colorClass);
        });
    }

    if (info.promediosCategorias != null) {
        info.promediosCategorias.forEach(function (categoria) {
            $('#categoriaPromedio_' + categoria.identificador).text(categoria.promedio.toFixed(2));

            var nivelRiesgo = generarIdentificadorValido(categoria.nivelRiesgo).toLowerCase();
            var colorHex = coloresNivelesRiesgoHex[nivelRiesgo];
            $('#categoriaColor_' + categoria.identificador).attr('fill', colorHex);
        });
    }

    if (info.promedioCalificacionFinal != null) {
        var calificacionFinal = info.promedioCalificacionFinal;

        $('#categoriaPromedioFinal').text(calificacionFinal.promedio.toFixed(2));

        var nivelRiesgo = generarIdentificadorValido(calificacionFinal.nivelRiesgo).toLowerCase();
        var colorHex = coloresNivelesRiesgoHex[nivelRiesgo];
        $('#categoriaPromedioFinalColor').attr('fill', colorHex);
    }
}

/**
* Realiza la peticion al servicio para recuperar la estadistica de Buzon de quejas/denuncias.
*/
function obtenerInfoBuzonQD(solicitud, banderaAsync) {
    doAjax.call(settings = {
        url: 'Servicios/ServicePanelGeneral.asmx/obtenerInfoBuzonQD'
    },
    params = { solicitud: solicitud },
    function success(response) {
        if (response.d != null) {
            globalPnlGeneral.style.display = 'block';

            for (var tipo in response.d) {
                controlarValoresBuzonQD(response.d[tipo], tipo);
            }

            ejecucionTimeout = setTimeout(function () { obtenerInfoPanelGeneral(true); }, 120000);
        }
    },
    function complete(response) {
        google.charts.setOnLoadCallback(generarGraficasBuzonQD);
    },
    showLoading = (!banderaAsync ? true : false));
}

/**
* Controla los elementos del tab de Buzon de quejas/denuncias para 
* asignar los valores de la estadistica.
*/
function controlarValoresBuzonQD(info, identificador) {
    var color = '';
    var avance = '{avance} / {total}';

    var porcentaje = 0;
    var avanceMasculino = 0;
    var avanceFemenino = 0;
    var avanceAmbos = 0;

    if (info != null) {
        porcentaje = Math.round(info.porcentajeAvance);
        porcentaje = restarPorcentaje(info.porcentajeAvance, info.totalTrabajadores);

        avanceMasculino = avance.replace('{avance}', (info.totalTrabajadoresM - info.totalTrabajadoresAvanceM)).replace('{total}', info.totalTrabajadoresM);
        avanceFemenino = avance.replace('{avance}', (info.totalTrabajadoresF - info.totalTrabajadoresAvanceF)).replace('{total}', info.totalTrabajadoresF);
        avanceAmbos = avance.replace('{avance}', (info.totalTrabajadores - info.totalTrabajadoresAvanceA)).replace('{total}', info.totalTrabajadores);
    } else {
        avanceMasculino = avance.replace('{avance}', 0).replace('{total}', 0);
        avanceFemenino = avance.replace('{avance}', 0).replace('{total}', 0);
        avanceAmbos = avance.replace('{avance}', 0).replace('{total}', 0);
    }

    $pnlCirculo = $('#' + identificador + 'PnlCirculo');
    $circulo = $('#' + identificador + 'Circulo');
    $avanceM = $('#' + identificador + 'AvanceM');
    $avanceF = $('#' + identificador + 'AvanceF');
    $avanceA = $('#' + identificador + 'AvanceA');

    for (var c in coloresClass) {
        $pnlCirculo.removeClass(coloresClass[c]);
    }

    if (porcentaje < 0) {
        porcentaje = 0;
    }

    if (porcentaje > 40) {
        color = coloresClass.rojo;
    } else if (porcentaje > 30 && porcentaje <= 40) {
        color = coloresClass.naranja;
    } else if (porcentaje > 20 && porcentaje <= 30) {
        color = coloresClass.amarillo
    } else if (porcentaje > 10 && porcentaje <= 20) {
        color = coloresClass.verdeClaro;
    } else if (porcentaje <= 10) {
        color = coloresClass.verdeOscuro;
    }

    $pnlCirculo.addClass(color);
    $circulo.text(porcentaje);
    $avanceM.text(avanceMasculino);
    $avanceF.text(avanceFemenino);
    $avanceA.text(avanceAmbos);

    switch (identificador) {
        case 'buzonQuejas':
            porcentajesBuzonQD.buzonQuejasResueltasM = calcularPorcentajeTotal(info.totalTrabajadoresAvanceM, info.totalTrabajadoresM, false);
            porcentajesBuzonQD.buzonTotalQuejasM = info.totalTrabajadoresM;
            porcentajesBuzonQD.buzonQuejasResueltasF = calcularPorcentajeTotal(info.totalTrabajadoresAvanceF, info.totalTrabajadoresF, false);
            porcentajesBuzonQD.buzonTotalQuejasF = info.totalTrabajadoresF;
            break;
        case 'buzonDenuncias':
            porcentajesBuzonQD.buzonDenunciasResueltasM = calcularPorcentajeTotal(info.totalTrabajadoresAvanceM, info.totalTrabajadoresM, false);
            porcentajesBuzonQD.buzonTotalDenunciasM = info.totalTrabajadoresM;
            porcentajesBuzonQD.buzonDenunciasResueltasF = calcularPorcentajeTotal(info.totalTrabajadoresAvanceF, info.totalTrabajadoresF, false);
            porcentajesBuzonQD.buzonTotalDenunciasF = info.totalTrabajadoresF;
            break;
    }
}

/**
* Genera las graficas de Acontecimientos traumaticos.
*/
function generarGraficasBuzonQD() {
    globalBarChartBuzonQD.style.display = 'block';

    var porcentajeTotal = 100;
    var buzonQuejasNoResueltasM = restarPorcentaje(porcentajesBuzonQD.buzonQuejasResueltasM, porcentajesBuzonQD.buzonTotalQuejasM);
    var buzonQuejasNoResueltasF = restarPorcentaje(porcentajesBuzonQD.buzonQuejasResueltasF, porcentajesBuzonQD.buzonTotalQuejasF);
    var buzonDenunciasNoResueltasM = restarPorcentaje(porcentajesBuzonQD.buzonDenunciasResueltasM, porcentajesBuzonQD.buzonTotalDenunciasM);
    var buzonDenunciasNoResueltasF = restarPorcentaje(porcentajesBuzonQD.buzonDenunciasResueltasF, porcentajesBuzonQD.buzonTotalDenunciasF);

    var data = google.visualization.arrayToDataTable([
          ['Element', 'NoResueltas', { role: 'annotation' }, { role: 'style' }, 'Resueltas', { role: 'annotation' }, { role: 'style' }],
          ['Quejas', buzonQuejasNoResueltasM, (buzonQuejasNoResueltasM + '%'), coloresHex.rojo,
              porcentajesBuzonQD.buzonQuejasResueltasM, (porcentajesBuzonQD.buzonQuejasResueltasM + '%'), coloresHex.verdeClaro],
          ['Denuncias', buzonDenunciasNoResueltasM, (buzonDenunciasNoResueltasM + '%'), coloresHex.rojo,
              porcentajesBuzonQD.buzonDenunciasResueltasM, (porcentajesBuzonQD.buzonDenunciasResueltasM + '%'), coloresHex.verdeClaro],
          ['Quejas', buzonQuejasNoResueltasF, (buzonQuejasNoResueltasF + '%'), coloresHex.rojo,
              porcentajesBuzonQD.buzonQuejasResueltasF, (porcentajesBuzonQD.buzonQuejasResueltasF + '%'), coloresHex.verdeClaro],
          ['Denuncias', buzonDenunciasNoResueltasF, (buzonDenunciasNoResueltasF + '%'), coloresHex.rojo,
              porcentajesBuzonQD.buzonDenunciasResueltasF, (porcentajesBuzonQD.buzonDenunciasResueltasF + '%'), coloresHex.verdeClaro]
    ]);

    var view = new google.visualization.DataView(data);
    var options = {
        height: 400,
        width: 800,
        bar: { groupWidth: '95%' },
        legend: { position: 'none' },
        isStacked: true,
        vAxis: {
            baseline: 0,
            baselineColor: '#000000',
            minValue: 0,
            maxValue: 100,
            format: '#\'%\'',
            ticks: [0, 100]
        },
        vAxes: [
            {
                gridlines: { color: 'transparent' }
            }
        ],
        hAxis: {
            baseline: 0,
            baselineColor: '#000000'
        },
        tooltip: {
            trigger: 'none'
        },
        series: {
            1: {
                annotations: {
                    stem: {
                        length: 30
                    }
                }
            },
        }
    };

    var chart = new google.visualization.ColumnChart(globalBarChartBuzonQD);
    chart.draw(view, options);
}

/**
* Resta el porcentaje de avance del porcentaje total 100%
*/
function restarPorcentaje(porcentajeAvance, totalIncidentes) {
    var porcentajeTotal = 100;

    return (totalIncidentes > 0 ? parseFloat(porcentajeTotal - porcentajeAvance) : 0);
}

/**
* Realiza el calculo del porcentaje de un total.
*/
function calcularPorcentajeTotal(totalAvance, totalTrabajadores, redondearEntero) {
    var porcentaje = 0;
    var resultado = (totalTrabajadores > 0 ? (totalAvance * 100) / totalTrabajadores : 0);

    if (redondearEntero) {
        porcentaje = parseInt(Math.round(resultado));
    } else {
        porcentaje = parseFloat(resultado.toFixed(2));
    }

    if (porcentaje < 0) {
        porcentaje = 0;
    }

    return porcentaje;
}

function ocultarComponentesPanelGeneral() {
    clearTimeout(ejecucionTimeout);
    globalPnlGeneral.style.display = 'none';
    globalBarChartATS.style.display = 'none';
    globalBarChartBuzonQD.style.display = 'none';
}

function validacionMinimoSeguimiento() {
    var idEvaluacion = globalDdlCicloEvaluacion.value;
    if (idEvaluacion > 0) {
        doAjax.call(settings = {
            url: 'Servicios/ServicePanelGeneral.asmx/cumpleMinimoSeguimiento'
        },
        params = { idEvaluacion: idEvaluacion },
        function success(response) {
            globalNavTabPlanDeAccion.style.setProperty('cursor', 'pointer', 'important');

            if (response.d) {
                globalNavTabPlanDeAccion.classList.add('disabled');
                globalNavTabPlanDeAccion.setAttribute('onclick', 'redireccionarPlanAccion()');
            } else {
                globalNavTabPlanDeAccion.classList.add('disabled');
                globalTooltipPlan.setAttribute('data-toggle', 'popover');
                globalTooltipPlan.setAttribute('title', '');
                globalTooltipPlan.setAttribute('data-placement', 'top');
                globalTooltipPlan.setAttribute('data-content', 'NO se ha logrado alcanzar el mínimo requerido,  ya que se tenga,  el mínimo requerido de la muestra, con base en la regla de la NOM-035, será posible generar un plan de acción para este alcance y porque ya hay suficiente personal que respondió y es válido.');
                $('[data-toggle="popover"]').popover();
            }
        },
        function complete(response) { },
        showLoading = false);
    }
}

function redireccionarPlanAccion() {
    location.href = "./WfPlanDeAccion.aspx?accion=1";
}

/**
* Objeto con funciones onchage por campo.
*/
var panelGeneralOnChange = {
    empresa: function () {
        ocultarComponentesPanelGeneral();

        doAjax.filtroSubempresa();

        limpiarCombos(globalDdlCicloEvaluacion.id);
        limpiarCombos(globalDdlAlcance.id);
    },
    subempresa: function () {
        ocultarComponentesPanelGeneral();

        doAjax.filtoCentroDeTrabajo();

        limpiarCombos(globalDdlCicloEvaluacion.id);
        limpiarCombos(globalDdlAlcance.id);
    },
    centroDeTrabajo: function () {
        ocultarComponentesPanelGeneral();

        limpiarCombos(globalDdlCicloEvaluacion.id);
        limpiarCombos(globalDdlAlcance.id);

        obtenerCiclosEvaluacion();

        if (globalTabActual == 'buzonQuejas') {
            manipularTabCategoriasRiesgo();
            obtenerInfoPanelGeneral(false, globalTabActual);
        }
    },
    cicloEvaluacion: function () {
        ocultarComponentesPanelGeneral();

        limpiarCombos(globalDdlAlcance.id);
        obtenerCatAlcance();
        manipularTabCategoriasRiesgo();
    },
    alcance: function () {
        ocultarComponentesPanelGeneral();
        validacionMinimoSeguimiento();
        obtenerInfoPanelGeneral(false);
    }
}