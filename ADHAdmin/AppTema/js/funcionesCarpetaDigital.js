var globalDdlCicloEvaluacion = document.getElementById('ddlCicloEvaluacion');
var globalIdCentrosDeTrabajo = document.getElementById('idCentrosDeTrabajo');
var globalDdlAlcance = document.getElementById('ddlAlcance');
var globalTipoReporte = document.getElementById('idTipoReporte');
var globalCreacionReporteEjecutivo = document.getElementById('creacionReporteEjecutivo');
var globalContenedorArbol = document.getElementById('contenedorArbol');
var globalContenedorReporteEvidencias = document.getElementById('contenedorReporteEvidencias');
var globalBtnOtraConsultaReporte = document.getElementById('btnOtraConsultaReporte');
var globalExcelResumenEjecutivo = document.getElementById('excelResumenEjecutivo'); 

var sumaTotalTrabajadores = 0;
var sumaTotalTrabajadoresEvaluados = 0;
var comparaCentroTrabajo = 0;

var globalLogoEmpresa = '';

const MSN_VALIDAR_CICLO_EVALUACION = "Favor de seleccionar un ciclo de evaluación.";
const MSN_VALIDAR_ALCANCE = "Favor de seleccionar un alcance.";
const MSN_VALIDAR_CENTROS_DE_TRABAJO = "Favor de seleccionar al menos un centro de trabajo.";
const MSN_VALIDAR_CENTRO_DE_TRABAJO = "Favor de seleccionar un Centro de trabajo.";
const MSN_VALIDAR_REPORTE = "Favor de generar el reporte.";
const MSN_VALIDAR_EMPRESA = "Favor de seleccionar una empresa.";


function cargarFuncionesCarpeta() {
    fn_obtenerlogoEmpresa();
    doAjax.filtrosPredeterminados(function () {
        fn_obtenerArbolCentrosDeTrabajo(globalDdlEmpresa.value);
    });

    document.getElementById('btnReporteEjecutivo').style.display = 'block';
}

/**
* Recupera el logotipo de la empresa.
*/
function fn_obtenerlogoEmpresa() {
    doAjax.call(settings = {
        url: 'Servicios/MasterService.asmx/obtieneImagenEMpresaPadre'
    },
    params = {},
    function success(response) {
        if (response.d != null) {
            globalLogoEmpresa = 'data:image/;base64,' + response.d;
        }
    },
    function complete(response) { },
    showLoading = true);
}

function eliminarHijos() {
    var carpetaHtml = document.getElementById("tablasCarpetaDigital");
    var hijo = carpetaHtml.lastElementChild;
    while (hijo) {
        carpetaHtml.removeChild(hijo);
        hijo = carpetaHtml.lastElementChild;
    }
}

function fn_obtenerJson() {
    eliminarHijos();

    let idEmpresa = doAjax.obtenerIdentificadorEmpresa();

    doAjax.call(settings = {
        url: 'Servicios/ServiceCarpetaDigital.asmx/obtenerInformacionCarpetaDigital'
    },
    params = {
        idEmpresa: idEmpresa, alcance: globalDdlAlcance.value,
        idCentroTrabajo: globalIdCentrosDeTrabajo.value, tipoReporte: 1
    },
    function success(response) {
        fn_dibujarGraficas(response.d);
    },
    function complete(response) { },
    showLoading = true);
}

function fn_dibujarGraficas(informacionGraficas) {
    if (informacionGraficas.infoCentrosTrabajo.length > 1) {
        fn_dibugarGraficasGeneral(informacionGraficas.infoCentrosTrabajo, informacionGraficas.empresa, informacionGraficas.infoCentrosTrabajo.length);
    }
    informacionGraficas.infoCentrosTrabajo.forEach(function (datosCentro, index) {
        sumaTotalTrabajadores = 0;
        sumaTotalTrabajadoresEvaluados = 0;
        sumaTotalTrabajadores = datosCentro.totalTrabajadores.general;

        datosCentro.ciclosEvaluacion.forEach(function (datosCiclo) {
            datosCiclo.guias.forEach(function (datosGuia) {
                //validamos que no se repita el CT
                if (comparaCentroTrabajo != datosCentro.centroTrabajo.idCentroDeTrabajo) {
                    sumaTotalTrabajadoresEvaluados = datosGuia.totalTrabajadoresEvaluados;
                }
                comparaCentroTrabajo = datosCentro.centroTrabajo.idCentroDeTrabajo;
                if (1 === datosGuia.idGuia) {
                    fn_graficasATS(datosGuia, datosCentro);

                } else if (2 === datosGuia.idGuia) {

                    fn_graficasCategoriaFRP(datosGuia.diagnostico.categorias, datosCentro);
                    fn_graficasPastelFRP(datosGuia.diagnostico.categorias, datosCentro);
                    fn_graficasDominioFRP(datosGuia.diagnostico.categorias, datosCentro);

                } else {

                    fn_graficasCategoriaFRPEO(datosGuia.diagnostico.categorias, datosCentro);
                    fn_graficasPastelFRPEO(datosGuia.diagnostico.categorias, datosCentro);
                    fn_graficasDominioFRPEO(datosGuia.diagnostico.categorias, datosCentro);
                }

            });
        });

    });
    return true;
}


function fn_dibugarGraficasGeneral(infoCentrosTrabajo, empresa, contadorCentrosTrabajo) {

    //ATS
    var totalTrabajadoresFemenino = 0;
    var totalTrabajadoresMasculino = 0;
    var totalCandidatosFemenino = 0;
    var totalCandidatosMasculino = 0;
    var totalNoCandidatosFemenino = 0;
    var totalNoCandidatosMasculino = 0;
    var totalSinResponderFemenino = 0;
    var totalSinResponderMasculino = 0;
    //FRP
    var totalTrabajadoresRiesgoMuyAlto = 0;
    var totalTrabajadoresRiesgoAlto = 0;
    var totalTrabajadoresRiesgoMedio = 0;
    var totalTrabajadoresRiesgoBajo = 0;
    var totalTrabajadoresRiesgoNulo = 0;

    var infoTotal = [];
    var infoTotalRiesgo = [];
    var infoTotalDominio = [];
    var infoTotalTablaCategorias = [];
    var infoTotalCategorias = [];
    var infoTotalTablaDominios = [];
    var infoTotalDominios = [];


    infoCentrosTrabajo.forEach(function (datosCentro, indexCentro) {
        sumaTotalTrabajadores = sumaTotalTrabajadores + datosCentro.totalTrabajadores.general;

        totalTrabajadoresFemenino += datosCentro.totalTrabajadores.femenino
        totalTrabajadoresMasculino += datosCentro.totalTrabajadores.masculino
        var infoDatosCategoria = [];
        var infoDatosCategoriaRiesgo = [];
        var infoTablaDominio = [];
        var infoDatosDominio = [];
        datosCentro.ciclosEvaluacion.forEach(function (datosCiclo, indexCentro) {
            datosCiclo.guias.forEach(function (datosGuia) {
                //validamos que no se repita el CT
                if (comparaCentroTrabajo != datosCentro.centroTrabajo.idCentroDeTrabajo) {
                    sumaTotalTrabajadoresEvaluados = sumaTotalTrabajadoresEvaluados + datosGuia.totalTrabajadoresEvaluados;
                    comparaCentroTrabajo = datosCentro.centroTrabajo.idCentroDeTrabajo;

                }
                if (1 === datosGuia.idGuia) {
                    totalCandidatosFemenino += datosGuia.diagnostico.candidatos.femenino;
                    totalCandidatosMasculino += datosGuia.diagnostico.candidatos.masculino;
                    totalNoCandidatosFemenino += datosGuia.diagnostico.noCandidatos.femenino;
                    totalNoCandidatosMasculino += datosGuia.diagnostico.noCandidatos.masculino;
                    totalSinResponderFemenino += datosGuia.diagnostico.sinResponder.femenino;
                    totalSinResponderMasculino += datosGuia.diagnostico.sinResponder.masculino;
                } else if (2 === datosGuia.idGuia) {
                    var calificacionesCategorias = [];
                    var nombreCategorias = [];
                    var nombreDominios = [];
                    calificacionesCategorias.push(datosCentro.centroTrabajo.nombre);
                    infoTablaDominio.push(datosCentro.centroTrabajo.nombre);
                    datosGuia.diagnostico.categorias.forEach(function (datosCategorias, indexCategoria) {
                        var trabajadoresCategoria = [];
                        var riesgosPorcentajeCategorias = [];

                        trabajadoresCategoria.push(datosCategorias.descripcion);
                        riesgosPorcentajeCategorias.push(datosCategorias.descripcion);

                        datosCategorias.estadistica.forEach(function (estadistica, index) {
                            trabajadoresCategoria.push(estadistica.totalTrabajadores);
                            riesgosPorcentajeCategorias.push(estadistica.nivelRiesgo);
                            riesgosPorcentajeCategorias.push(estadistica.porcentaje);
                        });
                        //TRABAJADORES POR CATEGORIA
                        infoDatosCategoria.push(trabajadoresCategoria);
                        //PORCENTAJES Y RIESGOS POR CATEGORIA
                        infoDatosCategoriaRiesgo.push(riesgosPorcentajeCategorias);

                        datosCategorias.dominios.forEach(function (dominio, indexDominio) {
                            var trabajadoresDominio = [];
                            trabajadoresDominio.push(dominio.descripcion);
                            dominio.estadistica.forEach(function (estadistica, index) {
                                trabajadoresDominio.push(estadistica.totalTrabajadores);
                            })

                            infoDatosDominio.push(trabajadoresDominio);

                            infoTablaDominio.push
                            (
                            dominio.calificacion
                            );
                            nombreDominios.push
                            (
                            dominio.descripcion
                            );

                        });

                        calificacionesCategorias.push(datosCategorias.calificacion);
                        nombreCategorias.push(datosCategorias.descripcion);

                    });
                    calificacionesCategorias.push(fn_sumaValoresArreglo(calificacionesCategorias, 1));//suma las calificaciones por categoria
                    infoTotalTablaCategorias.push(calificacionesCategorias);//tabla general de calificaciones por categoria
                    infoTotalCategorias.push(nombreCategorias);//nombre de vcategorias para la tabla general de calificaciones
                    infoTablaDominio.push(fn_sumaValoresArreglo(infoTablaDominio, 1));//suma de los calores de dominio 
                    infoTotalTablaDominios.push(infoTablaDominio);
                    infoTotalDominios.push(nombreDominios);
                } else {
                    var calificacionesCategorias = [];
                    var nombreCategorias = [];
                    var nombreDominios = [];
                    calificacionesCategorias.push(datosCentro.centroTrabajo.nombre);
                    infoTablaDominio.push(datosCentro.centroTrabajo.nombre);

                    datosGuia.diagnostico.categorias.forEach(function (datosCategorias, indexCategoria) {
                        var trabajadoresCategoria = [];
                        var riesgosPorcentajeCategorias = [];
                        trabajadoresCategoria.push(datosCategorias.descripcion);
                        riesgosPorcentajeCategorias.push(datosCategorias.descripcion);

                        datosCategorias.estadistica.forEach(function (estadistica, index) {
                            trabajadoresCategoria.push(estadistica.totalTrabajadores);
                            riesgosPorcentajeCategorias.push(estadistica.nivelRiesgo);
                            riesgosPorcentajeCategorias.push(estadistica.porcentaje);
                        });
                        //TRABAJADORES POR CATEGORIA
                        infoDatosCategoria.push(trabajadoresCategoria);
                        //PORCENTAJES Y RIESGOS POR CATEGORIA
                        infoDatosCategoriaRiesgo.push(riesgosPorcentajeCategorias);
                        datosCategorias.dominios.forEach(function (dominio, indexDominio) {
                            var trabajadoresDominio = [];
                            trabajadoresDominio.push(dominio.descripcion);
                            dominio.estadistica.forEach(function (estadistica, index) {
                                trabajadoresDominio.push(estadistica.totalTrabajadores);
                            })
                            infoDatosDominio.push(trabajadoresDominio);

                            infoTablaDominio.push
                            (
                            dominio.calificacion
                            );
                            nombreDominios.push
                            (
                            dominio.descripcion
                            );
                        });
                        calificacionesCategorias.push(datosCategorias.calificacion);
                        nombreCategorias.push(datosCategorias.descripcion);
                    });
                    calificacionesCategorias.push(fn_sumaValoresArreglo(calificacionesCategorias, 1));
                    infoTotalTablaCategorias.push(calificacionesCategorias);
                    infoTotalCategorias.push(nombreCategorias);
                    infoTablaDominio.push(fn_sumaValoresArreglo(infoTablaDominio, 1));
                    infoTotalTablaDominios.push(infoTablaDominio);
                    infoTotalDominios.push(nombreDominios);
                }

            });
        });

        if (infoDatosCategoria.length > 0) {
            infoTotal.push(infoDatosCategoria);
        }
        if (infoDatosCategoriaRiesgo.length > 0) {
            infoTotalRiesgo.push(infoDatosCategoriaRiesgo);
        }
        if (infoDatosDominio.length > 0) {
            infoTotalDominio.push(infoDatosDominio);
        }
    });




    /*
    ==============================================================
    ==============================================================
    */


    var informacionAts = {
        totalTrabajadoresFemenino: totalTrabajadoresFemenino,
        totalTrabajadoresMasculino: totalTrabajadoresMasculino,
        totalCandidatosFemenino: totalCandidatosFemenino,
        totalCandidatosMasculino: totalCandidatosMasculino,
        totalNoCandidatosFemenino: totalNoCandidatosFemenino,
        totalNoCandidatosMasculino: totalNoCandidatosMasculino,
        totalSinResponderFemenino: totalSinResponderFemenino,
        totalSinResponderMasculino: totalSinResponderMasculino
    };
    //LLAMADO DE GRAFICA ATS GENERAL
    fn_graficasATSGeneral(informacionAts);
    //LLAMADA GRAFICA GENERAL CATEGORIAS FRPEO
    if (infoTotal.length > 0) {
        fn_graficasCategoriaFRPEOGeneral(infoTotal);
    }

    //LLAMADA GRAFICA GENERAL CATEGORIAS PASTEL FRPEO
    if (infoTotalRiesgo.length > 0) {
        fn_graficasPastelFRPEOGeneral(infoTotalRiesgo);
    }

    //LLAMADA GRAFICA DOMINIO GENERAL FRPEO
    if (infoTotalDominio.length > 0) {
        fn_graficasDominioFRPEOGeneral(infoTotalDominio);
    }

    //LLAMADA GRAFICA CATEGORIA GENERAL
    if (infoTotalTablaCategorias.length > 0) {
        fn_tablaCategoriasGeneral(infoTotalTablaCategorias, infoTotalCategorias, empresa, contadorCentrosTrabajo);
    }

    //LLAMADA GRAFICA DOMINIO GENERAL
    if (infoTotalTablaDominios.length > 0) {
        fn_tablaDominiosGeneral(infoTotalTablaDominios, infoTotalDominios, empresa, contadorCentrosTrabajo);
    }

}

//GRAFICAS ATS GENERAL
function fn_graficasATSGeneral(informacionAts) {
    var divpage = document.createElement('div');
    divpage.setAttribute("class", "d-flex flex-wrap whitebackground paginas");

    //añadimos encabezado a la grafica
    divpage.innerHTML += agregaEncabezadoReporteEjecutivo('ACONTECIMIENTO TRAUMÁTICO SEVERO', '--', sumaTotalTrabajadores, sumaTotalTrabajadoresEvaluados, 'ATS');

    //globalCreacionReporteEjecutivo.innerHTML += agregaEncabezadoReporteEjecutivo('ACONTECIMIENTO TRAUMÁTICO SEVERO', '--', sumaTotalTrabajadores, sumaTotalTrabajadoresEvaluados, 'ATS');

    var divTabla = document.createElement('div');
    divTabla.setAttribute("id", "tablaATSGeneral");
    divTabla.setAttribute("class", "tablaReporteEjecutivoGeneral");
    var divTablaColum = document.createElement('div');
    divTablaColum.setAttribute("id", "tablaColumnATSGeneral");
    divTablaColum.setAttribute("class", "columnReporteEjecutivoGeneral");
    var divBeforeBreak = document.createElement('div');
    divBeforeBreak.setAttribute("class", "beforeClass");

    divpage.appendChild(divTabla);
    divpage.appendChild(divTablaColum);
    divpage.appendChild(divBeforeBreak);
    globalCreacionReporteEjecutivo.appendChild(divpage);

    var datosTabla = new google.visualization.DataTable();
    datosTabla.addColumn('string', 'Descripción');
    datosTabla.addColumn('number', 'Mujer');
    datosTabla.addColumn('number', 'Hombre');
    datosTabla.addRows([
      ['Candidatos para Control', informacionAts.totalCandidatosFemenino, informacionAts.totalCandidatosMasculino],
      ['Candidatos para Prevención', informacionAts.totalNoCandidatosFemenino, informacionAts.totalNoCandidatosMasculino],
      ['Sin responder', informacionAts.totalSinResponderFemenino, informacionAts.totalSinResponderMasculino],
      ['Trabajadores activos', informacionAts.totalTrabajadoresFemenino, informacionAts.totalTrabajadoresMasculino]
    ]);

    datosTabla.setColumnProperty(0, 'style', 'background-color: red;');
    var opcionesTabla =
  {
      showRowNumber: false,
      width: '50%',
      height: '100%',
      allowHtml: true
  };
    var container = document.getElementById('tablaATSGeneral');
    var tabla = new google.visualization.Table(container);
    google.visualization.events.addListener(tabla, 'ready', function () {
        container.getElementsByTagName('TR')[0].cells[1].style.background = '#ff66ff';
        container.getElementsByTagName('TR')[0].cells[2].style.background = '#0070c0';
    });

    tabla.draw(datosTabla, opcionesTabla);

    var datosBar = google.visualization.arrayToDataTable([
          ['Descripción', 'Mujer', 'Hombre'],
          ['Candidatos para Control', informacionAts.totalCandidatosFemenino, informacionAts.totalCandidatosMasculino],
          ['Candidatos para Prevención', informacionAts.totalNoCandidatosFemenino, informacionAts.totalNoCandidatosMasculino],
          ['Sin responder', informacionAts.totalSinResponderFemenino, informacionAts.totalSinResponderMasculino]
    ]);

    var opcionesBar = {
        // title: "ACONTECIMIENTO TRAUMÁTICO SEVERO",
        titleTextStyle: {
            fontSize: 9,
        },
        legend: {
            position: 'top', maxLines: 3
        },
        bar: {
            groupWidth: '50%'
        },
        width: '50%',
        height: '100%',
        colors: ['#ff66ff', '#0070c0'],
        legend: {
            position: "bottom"
        },
    };

    var bar = new google.visualization.ColumnChart(document.getElementById('tablaColumnATSGeneral'));
    bar.draw(datosBar, opcionesBar);

}

//GRAFICAS CATEGORIAS FRPEOGENERAL
function fn_graficasCategoriaFRPEOGeneral(informacionCategorias) {

    var divpage = document.createElement('div');
    divpage.setAttribute("class", "d-flex flex-wrap whitebackground paginas");
    //agregamos encabezado
    divpage.innerHTML += agregaEncabezadoReporteEjecutivo('FACTORES DE RIESGO PSICOSOCIALES (FRP + EO)', '--', sumaTotalTrabajadores, sumaTotalTrabajadoresEvaluados, 'FRP+EO');

    //globalCreacionReporteEjecutivo.innerHTML += agregaEncabezadoReporteEjecutivo('FACTORES DE RIESGO PSICOSOCIALES (FRP + EO)', '--', sumaTotalTrabajadores, sumaTotalTrabajadoresEvaluados, 'FRP+EO');

    var divTabla = document.createElement('div');
    divTabla.setAttribute("id", "TablaFRPEOGENERAL");
    divTabla.setAttribute("class", "tablaReporteEjecutivoGeneral");

    var divTablaColum = document.createElement('div');
    divTablaColum.setAttribute("id", "TablaColumnFRPEOGENERAL");
    divTablaColum.setAttribute("class", "columnReporteEjecutivoGeneral");

    var divBeforeBreak = document.createElement('div');
    divBeforeBreak.setAttribute("class", "beforeClass");

    divpage.appendChild(divTabla);
    divpage.appendChild(divTablaColum);
    divpage.appendChild(divBeforeBreak);

    globalCreacionReporteEjecutivo.appendChild(divpage);

    var datosTabla = new google.visualization.DataTable();
    datosTabla.addColumn('string', 'CATEGORÍA');
    datosTabla.addColumn('number', 'MUY ALTO');
    datosTabla.addColumn('number', 'ALTO');
    datosTabla.addColumn('number', 'MEDIO');
    datosTabla.addColumn('number', 'BAJO');
    datosTabla.addColumn('number', 'NULO');

    var filasCategorias = informacionCategorias.length;
    var columnasCategorias = 0;
    var categoriasIguales = [];

    for (var i = 0; i < filasCategorias; i++) {
        columnasCategorias = informacionCategorias[i].length;
        for (var j = 0; j < columnasCategorias; j++) {
            categoriasIguales.push(informacionCategorias[i][j]);
        }

    }

    var ultimo;
    var categoriasConValorSumado = categoriasIguales.reduce(function (anterior, actual) {
        if (ultimo) {
            if (ultimo[0] === actual[0]) {
                ultimo[1] += actual[1] //MUY alto
                ultimo[2] += actual[2]; //Alto
                ultimo[3] += actual[3]; //Medio
                ultimo[4] += actual[4]; //Bajo
                ultimo[5] += actual[5]; //Nulo
                return anterior;
            }
        }
        ultimo = actual;
        anterior.push(actual);
        return anterior;
    }, []);

    categoriasConValorSumado.forEach(function (categorias, indexCategoria) {
        datosTabla.addRows([
                categorias
        ]);

        var opcionesTabla =
                            {
                                showRowNumber: false,
                                width: '50%',
                                height: '100%',
                            };

        var container = document.getElementById('TablaFRPEOGENERAL');
        var tabla = new google.visualization.Table(container);
        google.visualization.events.addListener(tabla, 'ready', function () {
            container.getElementsByTagName('TR')[0].cells[0].style.background = '#0070c0';
            container.getElementsByTagName('TR')[0].cells[0].style.color = '#FFFFFF';
            container.getElementsByTagName('TR')[0].cells[1].style.background = '#ff0000';
            container.getElementsByTagName('TR')[0].cells[2].style.background = '#ffc000';
            container.getElementsByTagName('TR')[0].cells[3].style.background = '#ffff00';
            container.getElementsByTagName('TR')[0].cells[4].style.background = '#6bf56e';
            container.getElementsByTagName('TR')[0].cells[5].style.background = '#9be5f7';
        });
        tabla.draw(datosTabla, opcionesTabla);


        var opcionesBar = {
            title: "CATEGORÍAS",
            titleTextStyle: {
                fontSize: 9,
            },
            legend: {
                position: 'top', maxLines: 3
            },
            bar: {
                groupWidth: '75%'
            },
            width: '100%',
            height: '100%',
            colors: ['#ff0000', '#ffc000', '#ffff00', '#6bf56e', '#9be5f7'],
            legend: {
                position: "bottom"
            },
            vAxis: {
                textStyle: { fontSize: 9 }
            },
            hAxis: {
                textStyle: { fontSize: 9 },
                showTextEvery: 1,
                slantedText: false,
                maxTextLines: 4
            }
        };
        var bar = new google.visualization.ColumnChart(document.getElementById('TablaColumnFRPEOGENERAL'));
        bar.draw(datosTabla, opcionesBar);

    });

}

//GRAFICAS PASTEL FRPEOGENERAL
function fn_graficasPastelFRPEOGeneral(informacionCategoriasRiesgos) {
    var divpage = document.createElement('div');
    divpage.setAttribute("class", "d-flex flex-wrap whitebackground paginas");
    divpage.innerHTML += agregaEncabezadoReporteEjecutivo('', '--', sumaTotalTrabajadores, sumaTotalTrabajadoresEvaluados, 'FRP+EO');
    //Infromacion de los niveles de riesgo por colores.
    divpage.innerHTML += `
    <div style="display: flex; justify-content: space-around; align-items: center; width: 100%;">
        <h4>Niveles de riesgo</h4>
        <div style="width: 80%; display: flex; justify-content: space-around; text-align: center">
            <div style="width: 15%; background: #FF0000; padding:6px; color:#212121">MUY ALTO</div>
            <div style="width: 15%; background: #fcc000; padding:6px; color:#212121">ALTO</div>
            <div style="width: 15%; background: #e5e501; padding:6px; color:#212121">MEDIO</div>
            <div style="width: 15%; background: #6bf46e; padding:6px; color:#212121">BAJO</div>
            <div style="width: 15%; background: #9be5f7; padding:6px; color:#212121">NULO</div>
        </div>
    </div>
    `;
    globalCreacionReporteEjecutivo.appendChild(divpage);
    var filasCategorias = informacionCategoriasRiesgos.length;
    var columnasCategorias = 0;
    var categoriasIguales = [];

    for (var i = 0; i < filasCategorias; i++) {
        columnasCategorias = informacionCategoriasRiesgos[i].length;
        for (var j = 0; j < columnasCategorias; j++) {
            categoriasIguales.push(informacionCategoriasRiesgos[i][j]);
        }

    }

    var ultimo;
    var categoriasConValorSumado = categoriasIguales.reduce(function (anterior, actual) {
        if (ultimo) {
            if (ultimo[0] === actual[0]) {
                ultimo[1] = actual[1] //Muy Alto Riesgo
                ultimo[2] += actual[2]; //Muy Alto
                ultimo[3] = actual[3] // Alto Riesgo
                ultimo[4] += actual[4]; //Alto
                ultimo[5] = actual[5] //Medio Riesgo
                ultimo[6] += actual[6]; //Medio
                ultimo[7] = actual[7] //Bajo Riesgo
                ultimo[8] += actual[8]; //Bajo
                ultimo[9] = actual[9] //Nulo Riesgo
                ultimo[10] += actual[10]; //Nulo
                return anterior;
            }
        }
        ultimo = actual;
        anterior.push(actual);
        return anterior;
    }, []);


    var i = 0;
    categoriasConValorSumado.forEach(function (datosCategoriaRiesgo, indexCategoriaRiesgo) {
        var divGraficaPastel = document.createElement('div');
        divGraficaPastel.setAttribute("id", "graficaPastelFRPEOGeneral" + indexCategoriaRiesgo);
        divGraficaPastel.setAttribute("class", "pastel");

        divpage.appendChild(divGraficaPastel);
        //if (indexCategoriaRiesgo == 2) {
        //    var divBeforeBreak = document.createElement('div');
        //    divBeforeBreak.setAttribute("class", "beforeClass");
        //    globalCreacionReporteEjecutivo.appendChild(divBeforeBreak);
        //}

        var datosPastel = new google.visualization.DataTable();
        datosPastel.addColumn('string', 'RIESGO');
        datosPastel.addColumn('number', 'PORCENTAJE');

        datosPastel.addRows([
                [
                 datosCategoriaRiesgo[1],
                 datosCategoriaRiesgo[2]
                ],
                [
                 datosCategoriaRiesgo[3],
                 datosCategoriaRiesgo[4]
                ],
                [
                 datosCategoriaRiesgo[5],
                 datosCategoriaRiesgo[6]
                ],
                [
                 datosCategoriaRiesgo[7],
                 datosCategoriaRiesgo[8]
                ],
                [
                 datosCategoriaRiesgo[9],
                 datosCategoriaRiesgo[10]
                ]
        ]);


        var options = {
            title: datosCategoriaRiesgo[0],
            colors: ['#ff0000', '#ffc000', '#ffff00', '#6bf56e', '#9be5f7'],
            sliceVisibilityThreshold: 0,
            pieSliceTextStyle: {
                color: 'black'
            },
            fontSize: 9,
            is3D: true,
            legend: {
                position: 'labeled'
            },
            width: '50%',
            height: '100%',
        };

        var graficaPastell = new google.visualization.PieChart(document.getElementById('graficaPastelFRPEOGeneral' + indexCategoriaRiesgo));
        graficaPastell.draw(datosPastel, options);
        $('#imagenesGraficasFRPEOGeneral' + i).attr('src', graficaPastell.getImageURI());

        i = i + 1;
    });
    var divBeforeBreak = document.createElement('div');
    divBeforeBreak.setAttribute("class", "beforeClass");
    divpage.appendChild(divBeforeBreak);

}

//GRAFICAS DOMINIOS GENERAL
function fn_graficasDominioFRPEOGeneral(informacionDominios) {
    var divpage = document.createElement('div');
    divpage.setAttribute("class", "d-flex flex-wrap whitebackground paginas");
    divpage.innerHTML += agregaEncabezadoReporteEjecutivo('DOMINIO', '--', sumaTotalTrabajadores, sumaTotalTrabajadoresEvaluados, 'FRP+EO');

    var divTabla = document.createElement('div');
    divTabla.setAttribute("id", "TablaDominioFRPEOGeneral");
    divTabla.setAttribute("class", "tablaReporteEjecutivoGeneral");

    var divTablaColum = document.createElement('div');
    divTablaColum.setAttribute("id", "TablaColumnDominioFRPEOGeneral");
    divTablaColum.setAttribute("class", "columnReporteEjecutivoGeneral");

    var divBeforeBreak = document.createElement('div');
    divBeforeBreak.setAttribute("class", "beforeClass");

    divpage.appendChild(divTabla);
    divpage.appendChild(divTablaColum);
    divpage.appendChild(divBeforeBreak);
    globalCreacionReporteEjecutivo.appendChild(divpage);

    var datosTabla = new google.visualization.DataTable();
    datosTabla.addColumn('string', 'DOMINIO');
    datosTabla.addColumn('number', 'MUY ALTO');
    datosTabla.addColumn('number', 'ALTO');
    datosTabla.addColumn('number', 'MEDIO');
    datosTabla.addColumn('number', 'BAJO');
    datosTabla.addColumn('number', 'NULO');

    var filasDominios = informacionDominios.length;
    var columnasDominios = 0;
    var dominiosIguales = [];

    for (var i = 0; i < filasDominios; i++) {
        columnasDominios = informacionDominios[i].length
        for (var j = 0; j < columnasDominios; j++) {
            dominiosIguales.push(informacionDominios[i][j]);
        }
    }


    var ultimo;
    var dominiosConValorSumado = dominiosIguales.reduce(function (anterior, actual) {
    
        if (ultimo) {
            if (ultimo[0] === actual[0]) {
                ultimo[1] += actual[1] //MUY alto
                ultimo[2] += actual[2]; //Alto
                ultimo[3] += actual[3]; //Medio
                ultimo[4] += actual[4]; //Bajo
                ultimo[5] += actual[5]; //Nulo
                return anterior;
            }
        }
        ultimo = actual;
        anterior.push(actual);
        return anterior;
    }, []);

    dominiosConValorSumado.forEach(function (datosDominios, indexDominios) {
        datosTabla.addRows([
                datosDominios
        ]);
    });

    var opcionesTabla =
                            {
                                showRowNumber: false,
                                width: '50%',
                                height: '100%',
                            };

    var container = document.getElementById('TablaDominioFRPEOGeneral');
    var tablaDominio = new google.visualization.Table(container);
    google.visualization.events.addListener(tablaDominio, 'ready', function () {
        container.getElementsByTagName('TR')[0].cells[0].style.background = '#0070c0';
        container.getElementsByTagName('TR')[0].cells[0].style.color = '#FFFFFF';
        container.getElementsByTagName('TR')[0].cells[1].style.background = '#ff0000';
        container.getElementsByTagName('TR')[0].cells[2].style.background = '#ffc000';
        container.getElementsByTagName('TR')[0].cells[3].style.background = '#ffff00';
        container.getElementsByTagName('TR')[0].cells[4].style.background = '#6bf56e';
        container.getElementsByTagName('TR')[0].cells[5].style.background = '#9be5f7';
    });
    tablaDominio.draw(datosTabla, opcionesTabla);

    var opcionesBar = {
        title: "DOMINIOS",
        titleTextStyle: {
            fontSize: 9,
        },
        bar: {
            groupWidth: '75%'
        },
        width: '100%',
        height: '100%',
        colors: ['#ff0000', '#ffc000', '#ffff00', '#6bf56e', '#9be5f7'],
        legend: {
            position: "bottom"
        },
        vAxis: {
            textStyle: { fontSize: 9 }
        },
        hAxis: {
            textStyle: { fontSize: 9 },
            showTextEvery: 1,
            slantedText: false,
            maxTextLines: 4
        }
    };

    var bar = new google.visualization.ColumnChart(document.getElementById('TablaColumnDominioFRPEOGeneral'));
    bar.draw(datosTabla, opcionesBar);
    $('#imagenesGraficasDominioFRPEOGeneral').attr('src', bar.getImageURI());

}

//TABLA DE CATEGORIAS GENERAL
function fn_tablaCategoriasGeneral(infoTotalTablaCategorias, categorias, empresa, contadorCentrosTrabajo) {
    var divpage = document.createElement('div');
    divpage.setAttribute("class", "d-flex flex-wrap whitebackground paginas");
    divpage.innerHTML += agregaEncabezadoReporteEjecutivo('CATEGORIAS', '--', sumaTotalTrabajadores, sumaTotalTrabajadoresEvaluados, 'FRP+EO');

    var divTabla = document.createElement('div');
    divTabla.setAttribute("id", "TablaCategoriasGeneral");
    divTabla.setAttribute("class", "tablasReporteEjecutivoGeneral");

    var divBeforeBreak = document.createElement('div');
    divBeforeBreak.setAttribute("class", "beforeClass");



    divpage.appendChild(divTabla);
    divpage.appendChild(divBeforeBreak);
    globalCreacionReporteEjecutivo.appendChild(divpage);


    var datosTabla = new google.visualization.DataTable();
    datosTabla.addColumn('string', '<p style=" font-size: 11px">Centro de trabajo</p>');

    if (categorias.length > 0) {
        var posicion = 0;
        var mayor = categorias[0].length

        for (var x = 0; x < categorias.length; x++) {
            if (categorias[x].length > mayor) {
                posicion = x;
                mayor = categorias[x].length;
            }
        }

        categorias[posicion].forEach(function (categoria, indexx) {
            datosTabla.addColumn('number', '<p style=" font-size: 11px">' + categoria + '</p>');
        });
    }

    datosTabla.addColumn('number', '<p style=" font-size: 11px">Calificación final</p>');

    var numeroColumnas = datosTabla.getNumberOfColumns();

    infoTotalTablaCategorias.forEach(function (tablaCategoria, filas) {
        if (tablaCategoria.length < numeroColumnas) {
            var menosPosicion = numeroColumnas - tablaCategoria.length;

            for (var x = 1; x <= menosPosicion; x++) {
                //indice donde se gregara, elementos a eliminar, valor(es) a agregar.
                tablaCategoria.splice(tablaCategoria.length - x, 0, 0);
            }
        }

        datosTabla.addRows([tablaCategoria]);
    });

    var filasCategorias = infoTotalTablaCategorias.length;
    var columnasCategorias = infoTotalTablaCategorias[0].length;
    var totalColumnasCategoria = [];
    var totalPromedioColumnasCategoria = [];
    for (var j = 0; j < columnasCategorias; j++) {
        var numero = 0.0;
        for (var i = 0; i < filasCategorias; i++) {
            if (j == 0) {
                totalColumnasCategoria[0] = numero;
            } else {
                var numeros = parseFloat(infoTotalTablaCategorias[i][j]);
                numero = numero + numeros;
            }
        }
        totalColumnasCategoria[j] = numero;
    }

    for (var l = 0 ; l < totalColumnasCategoria.length; l++) {
        if (l == 0) {
            totalPromedioColumnasCategoria[l] = empresa.nombre;
        } else {
            totalPromedioColumnasCategoria[l] = (totalColumnasCategoria[l] / contadorCentrosTrabajo);
        }
    }

    datosTabla.addRows([totalPromedioColumnasCategoria]);
    var opcionesTabla =
  {
      showRowNumber: false,
      width: '100%',
      height: '100%',
      allowHtml: true,
      titleTextStyle: {
          fontSize: 9,
      },
  };

    var container = document.getElementById('TablaCategoriasGeneral');
    var tabla = new google.visualization.Table(container);
    google.visualization.events.addListener(tabla, 'ready', function () {
        for (var i = 0; i < datosTabla.getNumberOfColumns() ; i++) {
            container.getElementsByTagName('TR')[0].cells[i].style.background = '#0070c0';
            container.getElementsByTagName('TR')[0].cells[i].style.color = '#FFFFFF';
        }
        container.getElementsByTagName('TR')[datosTabla.getNumberOfRows()].cells[0].style.backgroundColor = '#0070c0';
        container.getElementsByTagName('TR')[datosTabla.getNumberOfRows()].cells[0].style.color = '#FFFFFF';
    });

    tabla.draw(datosTabla, opcionesTabla);


}

//TABLA DE DOMINIOS GENERAL
function fn_tablaDominiosGeneral(infoTotalTablaDominios, dominios, empresa, contadorCentrosTrabajo) {
    var divpage = document.createElement('div');
    divpage.setAttribute("class", "d-flex flex-wrap whitebackground paginas");
    divpage.innerHTML += "<h3>CATEGORIA/DOMINIOS</h3>";
    var divTabla = document.createElement('div');
    divTabla.setAttribute("id", "TablaDominiosGeneral");
    divTabla.setAttribute("class", "tablasReporteEjecutivoGeneral");

    var divBeforeBreak = document.createElement('div');
    divBeforeBreak.setAttribute("class", "beforeClass");

    divpage.appendChild(divTabla);
    divpage.appendChild(divBeforeBreak);
    globalCreacionReporteEjecutivo.appendChild(divpage);

    var datosTabla = new google.visualization.DataTable();
    datosTabla.addColumn('string', '<p style=" font-size: 11px">Centro de trabajo</p>');

    if (dominios.length > 0) {
        var posicion = 0;
        var mayor = dominios[0].length

        for (var x = 0; x < dominios.length; x++) {
            if (dominios[x].length > mayor) {
                posicion = x;
                mayor = dominios[x].length;
            }
        }

        dominios[posicion].forEach(function (dominio, indexx) {
            datosTabla.addColumn('number', '<p style=" font-size: 11px">' + dominio + '</p>');
        });
    }

    datosTabla.addColumn('number', '<p style=" font-size: 9px">Calificación final</p>');

    var numeroColumnas = datosTabla.getNumberOfColumns();

    infoTotalTablaDominios.forEach(function (tablaDominio, filas) {
        if (tablaDominio.length < numeroColumnas) {
            var menosPosicion = numeroColumnas - tablaDominio.length;

            for (var x = 1; x <= menosPosicion; x++) {
                //indice donde se gregara, elementos a eliminar, valor(es) a agregar.
                tablaDominio.splice(tablaDominio.length - x, 0, 0);
            }
        }

        datosTabla.addRows([tablaDominio]);
    });

    var filasDominios = infoTotalTablaDominios.length;
    var columnasDominios = infoTotalTablaDominios[0].length;
    var totalColumnasDominio = [];
    var totalPromedioColumnasDominio = [];

    for (var j = 0; j < columnasDominios; j++) {
        var numero = 0.0;
        for (var i = 0; i < filasDominios; i++) {
            if (j == 0) {
                totalColumnasDominio[0] = numero;
            } else {
                var numeros = parseFloat(infoTotalTablaDominios[i][j]);
                numero = numero + numeros;

            }
        }
        totalColumnasDominio[j] = numero;
    }

    for (var l = 0 ; l < totalColumnasDominio.length; l++) {
        if (l == 0) {
            totalPromedioColumnasDominio[l] = empresa.nombre;
        } else {
            totalPromedioColumnasDominio[l] = (totalColumnasDominio[l] / contadorCentrosTrabajo);
        }
    }

    datosTabla.addRows([
               totalPromedioColumnasDominio
    ]);


    var opcionesTabla =
  {
      showRowNumber: false,
      width: '100%',
      height: '100%',
      allowHtml: true,
      titleTextStyle: {
          fontSize: 9,
      },
  };

    var container = document.getElementById('TablaDominiosGeneral');
    var tabla = new google.visualization.Table(container);
    google.visualization.events.addListener(tabla, 'ready', function () {

        for (var i = 0; i < datosTabla.getNumberOfColumns() ; i++) {
            container.getElementsByTagName('TR')[0].cells[i].style.background = '#0070c0';
            container.getElementsByTagName('TR')[0].cells[i].style.color = '#FFFFFF';
        }

        container.getElementsByTagName('TR')[datosTabla.getNumberOfRows()].cells[0].style.backgroundColor = '#0070c0';
        container.getElementsByTagName('TR')[datosTabla.getNumberOfRows()].cells[0].style.color = '#FFFFFF';
    });
    tabla.draw(datosTabla, opcionesTabla);

}

//Graficas dominio FRPEO
function fn_graficasDominioFRPEO(categorias, datosCentros) {
    var divpage = document.createElement('div');
    divpage.setAttribute("class", "d-flex flex-wrap whitebackground paginas");
    divpage.innerHTML += agregaEncabezadoReporteEjecutivo('', sumaTotalTrabajadores, sumaTotalTrabajadoresEvaluados, 'FRP + EO');

    var divTabla = document.createElement('div');
    divTabla.setAttribute("id", "tablaDinamicaDominioFRPEO" + datosCentros.centroTrabajo.idCentroDeTrabajo);
    divTabla.setAttribute("class", "tablaReporteEjecutivoGeneral");

    var divTablaColum = document.createElement('div');
    divTablaColum.setAttribute("id", "columnaDinamicaDominioFRPEO" + datosCentros.centroTrabajo.idCentroDeTrabajo);
    divTablaColum.setAttribute("class", "columnReporteEjecutivoGeneral");

    var divBeforeBreak = document.createElement('div');
    divBeforeBreak.setAttribute("class", "beforeClass");

    divpage.appendChild(divTabla);
    divpage.appendChild(divTablaColum);
    divpage.appendChild(divBeforeBreak);
    globalCreacionReporteEjecutivo.appendChild(divpage);

    var datosTabla = new google.visualization.DataTable();
    datosTabla.addColumn('string', 'DOMINIO');
    datosTabla.addColumn('number', 'MUY ALTO');
    datosTabla.addColumn('number', 'ALTO');
    datosTabla.addColumn('number', 'MEDIO');
    datosTabla.addColumn('number', 'BAJO');
    datosTabla.addColumn('number', 'NULO');

    var opcionesTabla =
                           {
                               showRowNumber: false,
                               width: '50%',
                               height: '100%',
                           };
    var container = document.getElementById('tablaDinamicaDominioFRPEO' + datosCentros.centroTrabajo.idCentroDeTrabajo);
    var tablaDominio = new google.visualization.Table(container);

    categorias.forEach(function (datosCategorias, indexCategoria) {
        datosCategorias.dominios.forEach(function (datosDominios, indexDominio) {
            datosTabla.addRows([
                [datosDominios.descripcion,
                 datosDominios.estadistica[0].totalTrabajadores,
                 datosDominios.estadistica[1].totalTrabajadores,
                 datosDominios.estadistica[2].totalTrabajadores,
                 datosDominios.estadistica[3].totalTrabajadores,
                 datosDominios.estadistica[4].totalTrabajadores,
                ]
            ]);

            google.visualization.events.addListener(tablaDominio, 'ready', function () {
                container.getElementsByTagName('TR')[0].cells[0].style.background = '#0070c0';
                container.getElementsByTagName('TR')[0].cells[0].style.color = '#FFFFFF';
                container.getElementsByTagName('TR')[0].cells[1].style.background = '#ff0000';
                container.getElementsByTagName('TR')[0].cells[2].style.background = '#ffc000';
                container.getElementsByTagName('TR')[0].cells[3].style.background = '#ffff00';
                container.getElementsByTagName('TR')[0].cells[4].style.background = '#6bf56e';
                container.getElementsByTagName('TR')[0].cells[5].style.background = '#9be5f7';
            });
        });
    });

    tablaDominio.draw(datosTabla, opcionesTabla);

    var opcionesBar = {
        title: "DOMINIOS",
        titleTextStyle: {
            fontSize: 9,
        },
        bar: {
            groupWidth: '75%'
        },
        width: '100%',
        height: '100%',
        colors: ['#ff0000', '#ffc000', '#ffff00', '#6bf56e', '#9be5f7'],
        legend: {
            position: "bottom"
        },
        vAxis: {
            textStyle: { fontSize: 9 }
        },
        hAxis: {
            textStyle: { fontSize: 9 },
            showTextEvery: 1,
            slantedText: false,
            maxTextLines: 4
        }
    };

    var bar = new google.visualization.ColumnChart(document.getElementById('columnaDinamicaDominioFRPEO' + datosCentros.centroTrabajo.idCentroDeTrabajo));
    bar.draw(datosTabla, opcionesBar);

}

//Graficas dominio FRP
function fn_graficasDominioFRP(categorias, datosCentros) {
    var divpage = document.createElement('div');
    divpage.setAttribute("class", "d-flex flex-wrap whitebackground paginas");
    divpage.innerHTML += agregaEncabezadoReporteEjecutivo('', datosCentros.centroTrabajo.nombre, sumaTotalTrabajadores, sumaTotalTrabajadoresEvaluados, 'FRP');

    var divTabla = document.createElement('div');
    divTabla.setAttribute("id", "tablaDinamicaDominioFRP" + datosCentros.centroTrabajo.idCentroDeTrabajo);
    divTabla.setAttribute("class", "tablaReporteEjecutivoGeneral");

    var divTablaColum = document.createElement('div');
    divTablaColum.setAttribute("id", "columnaDinamicaDominioFRP" + datosCentros.centroTrabajo.idCentroDeTrabajo);
    divTablaColum.setAttribute("class", "columnReporteEjecutivoGeneral");

    var divBeforeBreak = document.createElement('div');
    divBeforeBreak.setAttribute("class", "beforeClass");

    divpage.appendChild(divTabla);
    divpage.appendChild(divTablaColum);
    divpage.appendChild(divBeforeBreak);
    globalCreacionReporteEjecutivo.appendChild(divpage);
    var datosTabla = new google.visualization.DataTable();
    datosTabla.addColumn('string', 'DOMINIO');
    datosTabla.addColumn('number', 'MUY ALTO');
    datosTabla.addColumn('number', 'ALTO');
    datosTabla.addColumn('number', 'MEDIO');
    datosTabla.addColumn('number', 'BAJO');
    datosTabla.addColumn('number', 'NULO');

    categorias.forEach(function (datosCategorias, indexCategoria) {
        datosCategorias.dominios.forEach(function (datosDominios, indexDominio) {
            datosTabla.addRows([
                [datosDominios.descripcion,
                 datosDominios.estadistica[0].totalTrabajadores,
                 datosDominios.estadistica[1].totalTrabajadores,
                 datosDominios.estadistica[2].totalTrabajadores,
                 datosDominios.estadistica[3].totalTrabajadores,
                 datosDominios.estadistica[4].totalTrabajadores,
                ]
            ]);
        });
    });

    var opcionesTabla =
                            {
                                showRowNumber: false,
                                width: '50%',
                                height: '100%',
                            };

    var container = document.getElementById('tablaDinamicaDominioFRP' + datosCentros.centroTrabajo.idCentroDeTrabajo);
    var tablaDominio = new google.visualization.Table(container);
    google.visualization.events.addListener(tablaDominio, 'ready', function () {
        container.getElementsByTagName('TR')[0].cells[0].style.background = '#0070c0';
        container.getElementsByTagName('TR')[0].cells[0].style.color = '#FFFFFF';
        container.getElementsByTagName('TR')[0].cells[1].style.background = '#ff0000';
        container.getElementsByTagName('TR')[0].cells[2].style.background = '#ffc000';
        container.getElementsByTagName('TR')[0].cells[3].style.background = '#ffff00';
        container.getElementsByTagName('TR')[0].cells[4].style.background = '#6bf56e';
        container.getElementsByTagName('TR')[0].cells[5].style.background = '#9be5f7';
    });
    tablaDominio.draw(datosTabla, opcionesTabla);

    var opcionesBar = {
        title: "DOMINIOS",
        titleTextStyle: {
            fontSize: 9,
        },
        bar: {
            groupWidth: '75%'
        },
        width: '100%',
        height: '100%',
        colors: ['#ff0000', '#ffc000', '#ffff00', '#6bf56e', '#9be5f7'],
        legend: {
            position: "bottom"
        },
        vAxis: {
            textStyle: { fontSize: 10 }
        },
        hAxis: {
            textStyle: { fontSize: 10 },
            showTextEvery: 1,
            slantedText: false,
            maxTextLines: 4
        }
    };


    var bar = new google.visualization.ColumnChart(document.getElementById('columnaDinamicaDominioFRP' + datosCentros.centroTrabajo.idCentroDeTrabajo));
    bar.draw(datosTabla, opcionesBar);

}

//GRAFICAS FRPEO DINAMICAS
function fn_graficasCategoriaFRPEO(categorias, datosCentros) {
    var divpage = document.createElement('div');
    divpage.setAttribute("class", "d-flex flex-wrap whitebackground paginas");
    divpage.innerHTML += agregaEncabezadoReporteEjecutivo('', datosCentros.centroTrabajo.nombre, sumaTotalTrabajadores, sumaTotalTrabajadoresEvaluados, 'FRP + EO');

    var divTabla = document.createElement('div');
    divTabla.setAttribute("id", "tablaDinamicaFRPEO" + datosCentros.centroTrabajo.idCentroDeTrabajo);
    divTabla.setAttribute("class", "tablaReporteEjecutivoGeneral");

    var divTablaColum = document.createElement('div');
    divTablaColum.setAttribute("id", "columnaDinamicaFRPEO" + datosCentros.centroTrabajo.idCentroDeTrabajo);
    divTablaColum.setAttribute("class", "columnReporteEjecutivoGeneral");

    var divBeforeBreak = document.createElement('div');
    divBeforeBreak.setAttribute("class", "beforeClass");

    divpage.appendChild(divTabla);
    divpage.appendChild(divTablaColum);
    divpage.appendChild(divBeforeBreak);
    globalCreacionReporteEjecutivo.appendChild(divpage);
    var datosTabla = new google.visualization.DataTable();
    datosTabla.addColumn('string', 'CATEGORÍA');
    datosTabla.addColumn('number', 'MUY ALTO');
    datosTabla.addColumn('number', 'ALTO');
    datosTabla.addColumn('number', 'MEDIO');
    datosTabla.addColumn('number', 'BAJO');
    datosTabla.addColumn('number', 'NULO');
    var opcionesTabla =
                           {
                               showRowNumber: false,
                               width: '50%',
                               height: '100%',
                           };

    var container = document.getElementById('tablaDinamicaFRPEO' + datosCentros.centroTrabajo.idCentroDeTrabajo);
    var tabla = new google.visualization.Table(container);

    categorias.forEach(function (datosCategorias, indexCategoria) {
        datosTabla.addRows([
                [datosCategorias.descripcion,
                 datosCategorias.estadistica[0].totalTrabajadores,
                 datosCategorias.estadistica[1].totalTrabajadores,
                 datosCategorias.estadistica[2].totalTrabajadores,
                 datosCategorias.estadistica[3].totalTrabajadores,
                 datosCategorias.estadistica[4].totalTrabajadores,
                ]
        ]);

        google.visualization.events.addListener(tabla, 'ready', function () {
            container.getElementsByTagName('TR')[0].cells[0].style.background = '#0070c0';
            container.getElementsByTagName('TR')[0].cells[0].style.color = '#FFFFFF';
            container.getElementsByTagName('TR')[0].cells[1].style.background = '#ff0000';
            container.getElementsByTagName('TR')[0].cells[2].style.background = '#ffc000';
            container.getElementsByTagName('TR')[0].cells[3].style.background = '#ffff00';
            container.getElementsByTagName('TR')[0].cells[4].style.background = '#6bf56e';
            container.getElementsByTagName('TR')[0].cells[5].style.background = '#9be5f7';
        });

    });

    tabla.draw(datosTabla, opcionesTabla);

    var opcionesBar = {
        title: "CATEGORÍAS",
        titleTextStyle: {
            fontSize: 9,
        },
        legend: {
            position: 'top', maxLines: 3
        },
        bar: {
            groupWidth: '75%'
        },
        width: '80%',
        height: '100%',
        colors: ['#ff0000', '#ffc000', '#ffff00', '#6bf56e', '#9be5f7'],
        legend: {
            position: "bottom"
        },
        vAxis: {
            textStyle: { fontSize: 9 }
        },
        hAxis: {
            textStyle: { fontSize: 9 },
            showTextEvery: 1,
            slantedText: false,
            maxTextLines: 4
        }
    };

    var bar = new google.visualization.ColumnChart(document.getElementById('columnaDinamicaFRPEO' + datosCentros.centroTrabajo.idCentroDeTrabajo));
    bar.draw(datosTabla, opcionesBar);



}

//GRAFICAS FRP DINAMICAS
function fn_graficasCategoriaFRP(categorias, datosCentros) {
    var divpage = document.createElement('div');
    divpage.setAttribute("class", "d-flex flex-wrap whitebackground paginas");
    divpage.innerHTML += agregaEncabezadoReporteEjecutivo('', datosCentros.centroTrabajo.nombre, sumaTotalTrabajadores, sumaTotalTrabajadoresEvaluados, 'FRP');

    var divTabla = document.createElement('div');
    divTabla.setAttribute("id", "tablaDinamicaFRP" + datosCentros.centroTrabajo.idCentroDeTrabajo);
    divTabla.setAttribute("class", "tablaReporteEjecutivoGeneral");

    var divTablaColum = document.createElement('div');
    divTablaColum.setAttribute("id", "columnaDinamicaFRP" + datosCentros.centroTrabajo.idCentroDeTrabajo);
    divTablaColum.setAttribute("class", "columnReporteEjecutivoGeneral");
    var divBeforeBreak = document.createElement('div');
    divBeforeBreak.setAttribute("class", "beforeClass");


    divpage.appendChild(divTabla);
    divpage.appendChild(divTablaColum);
    divpage.appendChild(divBeforeBreak);
    globalCreacionReporteEjecutivo.appendChild(divpage);
    var datosTabla = new google.visualization.DataTable();
    datosTabla.addColumn('string', 'CATEGORÍA');
    datosTabla.addColumn('number', 'MUY ALTO');
    datosTabla.addColumn('number', 'ALTO');
    datosTabla.addColumn('number', 'MEDIO');
    datosTabla.addColumn('number', 'BAJO');
    datosTabla.addColumn('number', 'NULO');

    var container = document.getElementById('tablaDinamicaFRP' + datosCentros.centroTrabajo.idCentroDeTrabajo);
    var tabla = new google.visualization.Table(container);
    var opcionesTabla =
                            {
                                showRowNumber: false,
                                width: '50%',
                                height: '100%',

                            };

    categorias.forEach(function (datosCategorias, indexCategoria) {
        datosTabla.addRows([
                [datosCategorias.descripcion,
                 datosCategorias.estadistica[0].totalTrabajadores,
                 datosCategorias.estadistica[1].totalTrabajadores,
                 datosCategorias.estadistica[2].totalTrabajadores,
                 datosCategorias.estadistica[3].totalTrabajadores,
                 datosCategorias.estadistica[4].totalTrabajadores,
                ]
        ]);


        google.visualization.events.addListener(tabla, 'ready', function () {
            container.getElementsByTagName('TR')[0].cells[0].style.background = '#0070c0';
            container.getElementsByTagName('TR')[0].cells[0].style.color = '#FFFFFF';
            container.getElementsByTagName('TR')[0].cells[1].style.background = '#ff0000';
            container.getElementsByTagName('TR')[0].cells[2].style.background = '#ffc000';
            container.getElementsByTagName('TR')[0].cells[3].style.background = '#ffff00';
            container.getElementsByTagName('TR')[0].cells[4].style.background = '#6bf56e';
            container.getElementsByTagName('TR')[0].cells[5].style.background = '#9be5f7';
        });
    });

    tabla.draw(datosTabla, opcionesTabla);



    var opcionesBar = {
        title: "CATEGORÍAS",
        titleTextStyle: {
            fontSize: 9,
        },
        legend: {
            position: 'top', maxLines: 3
        },
        bar: {
            groupWidth: '75%'
        },
        width: '100%',
        height: '100%',
        colors: ['#ff0000', '#ffc000', '#ffff00', '#6bf56e', '#9be5f7'],
        legend: {
            position: "bottom"
        },
        vAxis: {
            textStyle: { fontSize: 9 }
        },
        hAxis: {
            textStyle: { fontSize: 9 },
            showTextEvery: 1,
            slantedText: false,
            maxTextLines: 4
        }
    };
    var bar = new google.visualization.ColumnChart(document.getElementById('columnaDinamicaFRP' + datosCentros.centroTrabajo.idCentroDeTrabajo));
    bar.draw(datosTabla, opcionesBar);

}

//GRAFICAS PASTEL FRPEO
function fn_graficasPastelFRPEO(categorias, datosCentros) {
    var divpage = document.createElement('div');
    divpage.setAttribute("class", "d-flex flex-wrap whitebackground paginas");
    divpage.innerHTML += agregaEncabezadoReporteEjecutivo('', datosCentros.centroTrabajo.nombre, sumaTotalTrabajadores, sumaTotalTrabajadoresEvaluados, 'FRP + EO');
    divpage.innerHTML += "<img src='AppTema/imagenes/nivelesDeRisesgo.png' />";
    globalCreacionReporteEjecutivo.appendChild(divpage);
    categorias.forEach(function (datosCategoria, indexCategoria) {
        var divGraficaPastel = document.createElement('div');
        divGraficaPastel.setAttribute("id", "graficaPastelFRPEO" + indexCategoria + datosCentros.centroTrabajo.idCentroDeTrabajo);
        divGraficaPastel.setAttribute("class", "pastel");

        divpage.appendChild(divGraficaPastel);


        var datosPastel = new google.visualization.DataTable();
        datosPastel.addColumn('string', 'RIESGO');
        datosPastel.addColumn('number', 'PORCENTAJE');

        datosPastel.addRows([
                [
                 datosCategoria.estadistica[0].nivelRiesgo,
                 datosCategoria.estadistica[0].porcentaje
                ],
                [
                 datosCategoria.estadistica[1].nivelRiesgo,
                 datosCategoria.estadistica[1].porcentaje
                ],
                [
                 datosCategoria.estadistica[2].nivelRiesgo,
                 datosCategoria.estadistica[2].porcentaje
                ],
                [
                 datosCategoria.estadistica[3].nivelRiesgo,
                 datosCategoria.estadistica[3].porcentaje
                ],
                [
                 datosCategoria.estadistica[4].nivelRiesgo,
                 datosCategoria.estadistica[4].porcentaje
                ]
        ]);


        var options = {
            title: datosCategoria.descripcion,
            colors: ['#ff0000', '#ffc000', '#ffff00', '#6bf56e', '#9be5f7'],
            sliceVisibilityThreshold: 0,
            pieSliceTextStyle: {
                color: 'black'
            },
            fontSize: 9,
            is3D: true,
            legend: {
                position: 'labeled'
            },
            width: '50%',
            height: '100%',
        };

        var graficaPastell = new google.visualization.PieChart(document.getElementById('graficaPastelFRPEO' + indexCategoria + datosCentros.centroTrabajo.idCentroDeTrabajo));
        graficaPastell.draw(datosPastel, options);


    });
    var divBeforeBreak = document.createElement('div');
    divBeforeBreak.setAttribute("class", "beforeClass");
    divpage.appendChild(divBeforeBreak);
}

//GRAFICAS PASTEL FRP
function fn_graficasPastelFRP(categorias, datosCentros) {

    var divpage = document.createElement('div');
    divpage.setAttribute("class", "d-flex flex-wrap whitebackground paginas");
    divpage.innerHTML += agregaEncabezadoReporteEjecutivo('', datosCentros.centroTrabajo.nombre, sumaTotalTrabajadores, sumaTotalTrabajadoresEvaluados, 'FRP');
    divpage.innerHTML += "<img src='AppTema/imagenes/nivelesDeRisesgo.png' />";
    globalCreacionReporteEjecutivo.appendChild(divpage);
    categorias.forEach(function (datosCategoria, indexCategoria) {
        var divGraficaPastel = document.createElement('div');
        divGraficaPastel.setAttribute("id", "graficaPastelFRP" + indexCategoria + datosCentros.centroTrabajo.idCentroDeTrabajo);
        divGraficaPastel.setAttribute("class", "pastel");

        divpage.appendChild(divGraficaPastel);



        var datosPastel = new google.visualization.DataTable();
        datosPastel.addColumn('string', 'RIESGO');
        datosPastel.addColumn('number', 'PORCENTAJE');

        datosPastel.addRows([
                [
                 datosCategoria.estadistica[0].nivelRiesgo,
                 datosCategoria.estadistica[0].porcentaje
                ],
                [
                 datosCategoria.estadistica[1].nivelRiesgo,
                 datosCategoria.estadistica[1].porcentaje
                ],
                [
                 datosCategoria.estadistica[2].nivelRiesgo,
                 datosCategoria.estadistica[2].porcentaje
                ],
                [
                 datosCategoria.estadistica[3].nivelRiesgo,
                 datosCategoria.estadistica[3].porcentaje
                ],
                [
                 datosCategoria.estadistica[4].nivelRiesgo,
                 datosCategoria.estadistica[4].porcentaje
                ]
        ]);


        var options = {
            title: datosCategoria.descripcion,
            colors: ['#ff0000', '#ffc000', '#ffff00', '#6bf56e', '#9be5f7'],
            sliceVisibilityThreshold: 0,
            pieSliceTextStyle: {
                color: 'black'
            },
            fontSize: 9,
            is3D: true,
            legend: {
                position: 'labeled'
            },
            width: '50%',
            height: '100%',
        };

        var graficaPastell = new google.visualization.PieChart(document.getElementById('graficaPastelFRP' + indexCategoria + datosCentros.centroTrabajo.idCentroDeTrabajo));
        graficaPastell.draw(datosPastel, options);

    });
    var divBeforeBreak = document.createElement('div');
    divBeforeBreak.setAttribute("class", "beforeClass");
    divpage.appendChild(divBeforeBreak);
}

//GRAFICAS ATS
function fn_graficasATS(datosGuias, datosCentros) {
    var divpage = document.createElement('div');
    divpage.setAttribute("class", "d-flex flex-wrap whitebackground paginas");
    divpage.innerHTML += agregaEncabezadoReporteEjecutivo('', datosCentros.centroTrabajo.nombre, sumaTotalTrabajadores, sumaTotalTrabajadoresEvaluados, 'ATS');

    var divTabla = document.createElement('div');
    divTabla.setAttribute("id", "tablaDinamicaATS" + datosCentros.centroTrabajo.idCentroDeTrabajo);
    divTabla.setAttribute("class", "tablaReporteEjecutivoGeneral");

    var divTablaColum = document.createElement('div');
    divTablaColum.setAttribute("id", "columnaDinamicaATS" + datosCentros.centroTrabajo.idCentroDeTrabajo);
    divTablaColum.setAttribute("class", "columnReporteEjecutivoGeneral");

    var divBeforeBreak = document.createElement('div');
    divBeforeBreak.setAttribute("class", "beforeClass");

    divpage.appendChild(divTabla);
    divpage.appendChild(divTablaColum);
    divpage.appendChild(divBeforeBreak);
    globalCreacionReporteEjecutivo.appendChild(divpage);
    var datosTabla = new google.visualization.DataTable();
    datosTabla.addColumn('string', 'Descripción');
    datosTabla.addColumn('number', 'Mujer');
    datosTabla.addColumn('number', 'Hombre');
    datosTabla.addRows([
      ['Candidatos para Control', datosGuias.diagnostico.candidatos.femenino, datosGuias.diagnostico.candidatos.masculino],
      ['Candidatos para Prevención', datosGuias.diagnostico.noCandidatos.femenino, datosGuias.diagnostico.noCandidatos.masculino],
      ['Sin responder', datosGuias.diagnostico.sinResponder.femenino, datosGuias.diagnostico.sinResponder.masculino],
      ['Trabajadores activos', datosCentros.totalTrabajadores.femenino, datosCentros.totalTrabajadores.masculino]
    ]);
    var opcionesTabla =
  {
      showRowNumber: false,
      width: '50%',
      height: '100%',
      allowHtml: true
  };

    var container = document.getElementById('tablaDinamicaATS' + datosCentros.centroTrabajo.idCentroDeTrabajo);
    var tabla = new google.visualization.Table(container);
    google.visualization.events.addListener(tabla, 'ready', function () {
        container.getElementsByTagName('TR')[0].cells[1].style.background = '#ff66ff';
        container.getElementsByTagName('TR')[0].cells[2].style.background = '#0070c0';
    });

    tabla.draw(datosTabla, opcionesTabla);

    var datosBar = google.visualization.arrayToDataTable([
          ['Descripción', 'Mujer', 'Hombre'],
          ['Candidatos para Control', datosGuias.diagnostico.candidatos.femenino, datosGuias.diagnostico.candidatos.masculino],
          ['Candidatos para Prevención', datosGuias.diagnostico.noCandidatos.femenino, datosGuias.diagnostico.noCandidatos.masculino],
          ['Sin responder', datosGuias.diagnostico.sinResponder.femenino, datosGuias.diagnostico.sinResponder.masculino]
    ]);

    var opcionesBar = {
        title: "ACONTECIMIENTO TRAUMÁTICO SEVERO",
        titleTextStyle: {
            fontSize: 9,
        },
        legend: {
            position: 'top', maxLines: 3
        },
        bar: {
            groupWidth: '75%'
        },
        width: '50%',
        height: '100%',
        colors: ['#ff66ff', '#0070c0'],
        legend: {
            position: "bottom"
        },
    };

    var bar = new google.visualization.ColumnChart(document.getElementById('columnaDinamicaATS' + datosCentros.centroTrabajo.idCentroDeTrabajo));
    bar.draw(datosBar, opcionesBar);
}

// Funcion que obtiene el arbol de centros de trabajo.
function fn_obtenerArbolCentrosDeTrabajo(idEmpresa) {
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();

    doAjax.call(settings = {
        url: 'Servicios/ServiceNom035.asmx/obtenerCentrosDeTrabajoCarpetaDigital'
    },
    params = { idEmpresa: idEmpresa },
    function success(response) {
        if (response.d != "") {
            var respuestaString = JSON.stringify(response.d);
            // Se elimina la primera y última doble comilla con la función 'substr'.
            respuestaString = respuestaString.substr(1);
            respuestaString = respuestaString.substr(0, respuestaString.length - 1);
            //'eval' convierte el jString en arreglo 'arr' para poder ser interpretado por el treeview.
            var respuestaArreglo = eval('(' + respuestaString + ')');
            $('#tree').treeview({
                data: respuestaArreglo,
            });
            var checkableTree = $('#tree').treeview({
                data: respuestaArreglo,
                showIcon: true,
                showCheckbox: true,
            });

            //para seleccionar los nodos no chekeados
            $('#tree').on('nodeChecked', function (event, data) {

                var parent, dummy = data, hijosArbol, hijos = [], checked, unidadNegocio = "";
                while ((parent = $('#tree').treeview('getParent', dummy.nodeId))["nodeId"] != undefined) {
                    dummy = parent;
                    $('#tree').treeview('checkNode', [dummy.nodeId, {
                        silent: true
                    }]);
                }

                hijosArbol = getHijos(data);
                if (hijosArbol.length > 0) {
                    $(hijosArbol).each(function () {
                        //Aqui se chequean los hijos del nodo seleccionado
                        $('#tree').treeview('checkNode', [this.nodeId, {
                            silent: true
                        }]);
                    })
                }

                var checked = $('#tree').treeview('getChecked');

                for (var i = 0; i < checked.length; i++) {
                    //se seleccionan todos los hijos
                    if (checked[i].tags != undefined) {
                        var hijosTieneMasHijos = getHijos(checked[i]);
                        if (hijosTieneMasHijos.length == 0) {
                            hijos.push(checked[i].tags)
                        }
                    }
                }

                globalIdCentrosDeTrabajo.value = hijos.toString();

            });
            //para deseleccionar los  nodos chekeados
            $('#tree').on('nodeUnchecked', function (event, node) {
                var children, chekedHijos = [], hijosSeleccionados = "";
                children = getHijos(node);
                $(children).each(function () {
                    $('#tree').treeview('uncheckNode', [this.nodeId, {
                        silent: true
                    }]);
                    //Aqui se obtienen los valores del arbol
                })
                globalIdCentrosDeTrabajo.value = chekedHijos;
                var checked = $('#tree').treeview('getChecked');
                for (var i = 0; i < checked.length; i++) {
                    if (checked[i].tags != undefined) {
                        var hijosTieneMasHijos = getHijos(checked[i]);
                        if (hijosTieneMasHijos.length == 0) {
                            chekedHijos.push(checked[i].tags)
                        }
                    }
                }
                globalIdCentrosDeTrabajo.value = chekedHijos;

            });
        }
    },
    function complete(response) { },
    showLoading = true);
}

function getPadres(node) {
    var parentId = $('#tree').treeview('getParent', node).nodeId;
    if (parentId != undefined) {
        return parentId;
    }
    else {
        return undefined;
    }
}

function getHijos(node) {
    if (typeof node.nodes === "undefined") return [];
    var hijos = node.nodes;
    node.nodes.forEach(function (n) {
        hijos = hijos.concat(getHijos(n));
    });
    return hijos;
}

function obtenerFechaHora() {
    var fecha = new Date();

    var dia = fecha.getDate() < 10 ? '0' + fecha.getDate() : fecha.getDate();
    var mes = (fecha.getMonth() + 1); mes = mes < 10 ? '0' + mes : mes;
    var anio = fecha.getFullYear();
    var horas = fecha.getHours() < 10 ? '0' + fecha.getHours() : fecha.getHours();
    var minutos = fecha.getMinutes() < 10 ? '0' + fecha.getMinutes() : fecha.getMinutes();
    var segundos = fecha.getSeconds() < 10 ? '0' + fecha.getSeconds() : fecha.getSeconds();

    return dia + '/' + mes + '/' + anio + '  ' + horas + ':' + minutos + ':' + segundos;
}

/**
Funcion que invoca al reporte ejecutivo
**/
function fn_generarReporteEjecutivo() {

    let formulario = fn_crearNuevoFormulario();
    let idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    let objetoResumen = fn_generarObjetoResumenEjecutivo();

    if (validaPeticionResumenEjecutivo(objetoResumen)) {
        let parametrosJson = JSON.stringify(objetoResumen);

        let inputIdEmpresa = fn_crearElementoInput("resumen", parametrosJson);

        formulario.appendChild(inputIdEmpresa);
        document.body.appendChild(formulario);

        formulario.submit();
        document.body.removeChild(formulario);
    }
}

/**
Valida que la peticion sea valida, para poder  invocar el reporte ejecutivo
**/
function validaPeticionResumenEjecutivo(objetoResumen) {

    if (objetoResumen.alcance.clave == 0) {
        muestraMensajeGeneralSinBoton(MSN_VALIDAR_ALCANCE);

    } else if (objetoResumen.listaCentrosDeTrabajo == null
        || objetoResumen.listaCentrosDeTrabajo.length == 0) {
        muestraMensajeGeneralSinBoton(MSN_VALIDAR_CENTROS_DE_TRABAJO);

    } else if (objetoResumen.resumenEmpresa.idEmpresa == 0) {
        muestraMensajeGeneralSinBoton(MSN_VALIDAR_EMPRESA);

    } else if (objetoResumen.resumenCentroDeTrabajo.idCentroDeTrabajo == 0) {
        muestraMensajeGeneralSinBoton(MSN_VALIDAR_CENTRO_DE_TRABAJO);
    } else {
        return true;
    }
    return false;
}

/**
Funcion que crea un formulario para mandar una peticion post
**/
function fn_crearNuevoFormulario() {
    var form = document.createElement("form");
    form.setAttribute("method", "post");
    form.setAttribute("action", "WfReporteEjecutivoCarpetaDigital.aspx?");
    form.setAttribute("target", "_blank");
    return form;
}

/**
Funcion que crea un elemento input html, para agregar a un formulario.
**/
function fn_crearElementoInput(name, value) {
    var inputHtml = document.createElement('input');
    inputHtml.type = 'hidden';
    inputHtml.name = name;
    inputHtml.value = value;
    return inputHtml;
}

/**
Funcion que crea genera una estructura de tipo ResumenEjecutivo.
(ResumenEjecutivo) entidad.
**/
function fn_generarObjetoResumenEjecutivo() {
    return {
        resumenEmpresa: fn_generarObjetoEmpresa(),
        resumenCentroDeTrabajo: fn_generarObjetoCentroDeTrabajo(globalDdlCentroDeTrabajo.value),
        alcance: fn_generarObjetoAlcance(),
        listaCentrosDeTrabajo: fn_otenerCentrosDeTrabajoSeleccionados(),
    }
}

/**
Funcion que crea genera una estructura de tipo resumenEmpresa.
(ResumenEjecutivo) entidad.
**/
function fn_generarObjetoEmpresa() {
    return {
        IdEmpresa: doAjax.obtenerIdentificadorEmpresa()
    }
}

/**
Funcion que crea genera una estructura de tipo resumenCentroDetrabajo.
(ResumenEjecutivo) entidad.
**/
function fn_generarObjetoCentroDeTrabajo(idCentro) {
    return {
        idCentroDeTrabajo: parseInt(idCentro)
    }
}

/**
Funcion que crea genera una estructura de tipo alcance Nom035Cat.
(ResumenEjecutivo) entidad.
**/
function fn_generarObjetoAlcance() {
    return {
        clave: globalDdlAlcance.value
    }
}

/**
Funcion que obtiene los centros de trabajo seleccionados para extrear la información.
**/
function fn_otenerCentrosDeTrabajoSeleccionados() {
    var listaCentrosDeTrabajo = [];
    var idCentroDeTrabajo = 0;
    var checked = $('#tree').treeview('getChecked');
    for (var i = 0; i < checked.length; i++) {
        if (checked[i].tags != undefined) {
            idCentroDeTrabajo = checked[i].tags;
            listaCentrosDeTrabajo.push(fn_generarObjetoCentroDeTrabajo(idCentroDeTrabajo));
        }
    }
    return listaCentrosDeTrabajo;
}

function obtenerCiclosEvaluacionCarpetaDigital() {
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    var idCentroDeTrabajo = globalDdlCentroDeTrabajo.value;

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
    function complete(response) { },
    showLoading = true);
}

function obtenerCatAlcanceCarpetaDigital() {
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


function creaReporteCarpetaDigital(tipoReporte) {
    listaCentrosDeTrabajo: fn_otenerCentrosDeTrabajoSeleccionados();

    if (globalDdlCicloEvaluacion.value == '0') {
        muestraMensajeGeneralSinBoton(MSN_VALIDAR_CICLO_EVALUACION);
    } else if (globalDdlAlcance.value == '0') {
        muestraMensajeGeneralSinBoton(MSN_VALIDAR_ALCANCE);

    } else if (fn_otenerCentrosDeTrabajoSeleccionados().length == 0) {
        muestraMensajeGeneralSinBoton(MSN_VALIDAR_CENTROS_DE_TRABAJO);
    } else {
        //1 Reporte ejecutivo
        //2 Reporte detallado
        globalTipoReporte.value = tipoReporte;
        document.getElementById('mensajeTipoReporte').style.display = 'none';

        globalContenedorArbol.style.display = 'none';
        if (tipoReporte == 1) {
            document.getElementById('contenedorGraficasReporteEjecutivo').style.display = 'block';
            fn_obtenerJson();
            document.getElementById("banderaReporteListo").value = '1';
            globalBtnOtraConsultaReporte.style.display = 'block';
        } else if (tipoReporte == 2) {
            globalContenedorReporteEvidencias.style.display = 'block';
            fn_obtenerInfoReporteEvidencias(tipoReporte);
            document.getElementById("banderaReporteListo").value = '1';
            globalBtnOtraConsultaReporte.style.display = 'block';
        }
    }
}

function fn_exportPDF() {

    if (globalDdlCicloEvaluacion.value == '0') {
        muestraMensajeGeneralSinBoton(MSN_VALIDAR_CICLO_EVALUACION);
    } else if (globalDdlAlcance.value == '0') {
        muestraMensajeGeneralSinBoton(MSN_VALIDAR_ALCANCE);
    } else if (fn_otenerCentrosDeTrabajoSeleccionados().length == 0) {
        muestraMensajeGeneralSinBoton(MSN_VALIDAR_CENTROS_DE_TRABAJO);
    } else if (document.getElementById('banderaReporteListo').value == '0') {
        muestraMensajeGeneralSinBoton(MSN_VALIDAR_REPORTE);
    } else if (globalTipoReporte.value == 1) {
        loadmask.show();
        fn_exportarReporteEjecutivoPDF();
    } else if (globalTipoReporte.value == 2) {
        loadmask.show();
        fn_exportarReporteEvidenciasPDF();  
    }
}

function fn_exportarReporteEjecutivoPDF() {
    var paginas = document.getElementsByClassName("paginas");

    var opt = {
        filename: 'Reporte_ejecutivo_' + globalDdlCicloEvaluacion.options[globalDdlCicloEvaluacion.selectedIndex].text + '_' + obtenerFechaHora() + '.pdf'.trim(),
        image: {
            type: 'jpeg', quality: 0.98
        },

        jsPDF: {
            unit: 'mm', format: 'a4', orientation: 'portrait', compressPDF: true
        },
        pagebreak: { before: '.beforeClass' }
    };

    var doc = html2pdf().set(opt).from(paginas[0]).toPdf()

    try {
        for (var j = 1; j < paginas.length; j++) {
            doc = doc.get('pdf').then(
              pdf => { pdf.addPage() }
            ).from(paginas[j]).toContainer().toCanvas().toPdf()
        }
    } catch (e) {

    }

    doc.save().then(function () {
        setTimeout(function () {
            loadmask.hide();
        }, 1000);
    });;
}


function fn_exportarReporteEvidenciasPDF() {
    var paginas = document.getElementsByClassName("paginaEvidencias");

    var opt = {
        filename: 'Reporte_evidencias_' + globalDdlCicloEvaluacion.options[globalDdlCicloEvaluacion.selectedIndex].text + '_' + obtenerFechaHora() + '.pdf'.trim(),
        image: {
            type: 'jpeg', quality: 0.98
        },

        jsPDF: {
            unit: 'mm', format: 'a4', orientation: 'portrait', compressPDF: true
        },
        pagebreak: {
            before: '.beforeClass'
        }
    };


    var doc = html2pdf().set(opt).from(paginas[0]).toPdf();

    try {
        for (var j = 1; j < paginas.length; j++) {
            doc = doc.get('pdf').then(
                  pdf => { pdf.addPage() }
        ).from(paginas[j]).toContainer().toCanvas().toPdf()
        }
    } catch (e) {

    }

    doc.save().then(function () {
        setTimeout(function () {
            loadmask.hide();
        }, 1000);
    });;
}


function generaNuevaConsultaReporte() {
    document.getElementById("creacionReporteEjecutivo").innerHTML = "";
    globalContenedorReporteEvidencias.innerHTML = "";
    document.getElementById("tablasCarpetaDigital").innerHTML = "";
    sumaTotalTrabajadores = 0;
    sumaTotalTrabajadoresEvaluados = 0;
    comparaCentroTrabajo = 0;

    globalContenedorArbol.style.display = 'block';
    document.getElementById('contenedorGraficasReporteEjecutivo').style.display = 'none';
    globalContenedorReporteEvidencias.style.display = 'none';
    document.getElementById('tablasCarpetaDigital').style.display = 'none';
    document.getElementById('banderaReporteListo').value = '0';

    globalBtnOtraConsultaReporte.style.display = 'none';
}


function fn_sumaValoresArreglo(arreglo, posicion) {
    var total = 0.0,
        len = arreglo.length;

    for (var i = posicion; i < len; i++) {
        total += parseFloat(arreglo[i]);
    }

    return total;
};

var contadorImgPadre = 0;
function agregaEncabezadoReporteEjecutivo(nombreTablaResumenEjecutivo, centroDeTrabajo, trabajadoresActivos, trabajadoresEvaluados, diagnostico) {
    var htmlEncabezadoReporteEjecutivo = "<div class='col-9 d-flex justify-content-around'> " +
            "<div class='col-3 d-flex align-items-center justify-content-center'> " +
              "  <img src='{logoEmpresa}' /> " +
            "</div> " +
           "<div class='col-9 text-center'> " +
                "<h3>Resumen ejecutivo</h3> " +
                "<p>Diagnóstico de la Aplicación de Guía(s) para la <b>NOM 035</b></p> " +
               "<br /> " +
               "   <p><b>{fechaGeneracionReporte}</b></p> " +
           "</div> " +
           "        </div> " +

           "<div class='backTabla col-3 position-relative d-flex align-items-center justify-content-center'> " +
            "<h4 style='right: 5%; top: 5%;' class='position-absolute whitetext'>ADHe. 035</h4> " +
            "<img src='AppTema/imagenes/banner/logo_adh.png' /> " +
        "</div> " +
        "<div class='col-4 text-center backTablaDark whitetext p-2 border1'> " +
            "<span class='opacity8'>Empresa:</span> <span>{nombreEmpresa}</span> " +
        "</div> " +
        "<div class='col-4 text-center backTablaDark whitetext p-2 border1'> " +
            "<span class='opacity8'>Su-Empresa:</span> <span id='nombreSubEmpresaReporte'>{nombreSubEmpresa}</span> " +
        "</div> " +
        "<div class='col-4 text-center backTablaDark whitetext p-2 border1'> " +
            "<span class='opacity8'>Centro de trabajo:</span> <span id='CentroDeTrabajoReporte'>{nombreCentroTrabajo}</span> " +
        "</div> " +
        "<div class='col-6 text-center backTablaMainDark whitetext p-2 border1'> " +
            "<span class='opacity8'>Trabajadores activos:</span> <span id='trabajadoresActivosReporte'>{numeroTrabajadoresActivos}</span> " +
        "</div> " +
        "<div class='col-6 text-center backTablaMainDark whitetext p-2 border1'> " +
            "<span class='opacity8'>Trabajadores evaluados:</span> <span id='trabajadresEvaludadosReporte'>{numeroTrabajadoresEvaluados}</span> " +
        "</div> " +
        "<div class='col-4 text-center whitetext backTablaMain p-2 border1'> " +
            "<span class='opacity8'>Alcance:</span> <span id='alcanceReporte'>{nombreAlcance}</span> " +
        "</div> " +
        "<div class='col-4 text-center whitetext backTablaMain p-2 border1'> " +
            "<span class='opacity8'>Ciclo de evaluación:</span> <span id='cicloEvaluacionReporte'>{nombreCicloEvaluacion}</span> " +
        "</div> " +
        "<div class='col-4 text-center whitetext backTablaMain p-2 border1'> " +
        "    <span class='opacity8'>Diagnóstico:</span> <span id='diagnosticoReporte'>{nombreDiagnostico}</span> " +
      "  </div> " +
       "<h3>{nombreTablaResumenEjecutivo}</h3> " +

    "</div>";

    htmlEncabezadoReporteEjecutivo = htmlEncabezadoReporteEjecutivo.replace('{logoEmpresa}', globalLogoEmpresa);

    htmlEncabezadoReporteEjecutivo = htmlEncabezadoReporteEjecutivo.replace("{fechaGeneracionReporte}", obtenerFechaHora());
    htmlEncabezadoReporteEjecutivo = htmlEncabezadoReporteEjecutivo.replace("{nombreEmpresa}", globalDdlEmpresa.options[globalDdlEmpresa.selectedIndex].text);
    htmlEncabezadoReporteEjecutivo = htmlEncabezadoReporteEjecutivo.replace("{nombreTablaResumenEjecutivo}", nombreTablaResumenEjecutivo);
    htmlEncabezadoReporteEjecutivo = !"".localeCompare(globalDdlSubEmpresa.value.trim()) == 0 ? htmlEncabezadoReporteEjecutivo.replace("{nombreSubEmpresa}", globalDdlSubEmpresa.options[globalDdlEmpresa.selectedIndex].text) : htmlEncabezadoReporteEjecutivo.replace("{nombreSubEmpresa}", "");

    htmlEncabezadoReporteEjecutivo = htmlEncabezadoReporteEjecutivo.replace("{nombreCentroTrabajo}", centroDeTrabajo);
    htmlEncabezadoReporteEjecutivo = htmlEncabezadoReporteEjecutivo.replace("{numeroTrabajadoresActivos}", trabajadoresActivos);
    htmlEncabezadoReporteEjecutivo = htmlEncabezadoReporteEjecutivo.replace("{numeroTrabajadoresEvaluados}", trabajadoresEvaluados);
    htmlEncabezadoReporteEjecutivo = htmlEncabezadoReporteEjecutivo.replace("{nombreAlcance}", globalDdlAlcance.options[globalDdlAlcance.selectedIndex].text);
    htmlEncabezadoReporteEjecutivo = htmlEncabezadoReporteEjecutivo.replace("{nombreCicloEvaluacion}", globalDdlCicloEvaluacion.options[globalDdlCicloEvaluacion.selectedIndex].text);
    htmlEncabezadoReporteEjecutivo = htmlEncabezadoReporteEjecutivo.replace("{nombreDiagnostico}", diagnostico);

    contadorImgPadre = contadorImgPadre + 1;
    return htmlEncabezadoReporteEjecutivo;
}

/******************************************************************************************************************************
Reporte de evidencias
*******************************************************************************************************************************/

/**
* Solicita la informacion del reporte de evidencias.
* Invoca la funcion para generar el html del reporte.
*/
function fn_obtenerInfoReporteEvidencias(tipoReporte) {
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();

    doAjax.call(settings = {
        url: 'Servicios/ServiceCarpetaDigital.asmx/obtenerInfoReporteEvidencias'
    },
    params = { idEmpresa: idEmpresa, alcance: globalDdlAlcance.value, 
        idCentroTrabajo: globalIdCentrosDeTrabajo.value, tipoReporte: tipoReporte },
    function success(response) {
        var infoReporte = JSON.parse(response.d);

        fn_generarReporteEvidencias(infoReporte);
    },
    function complete(response) { },
    showLoading = true);
}

/**
* Genera el html del reporte de evidencias.
*/
function fn_generarReporteEvidencias(infoReporte) {
    //Encabezado del reporte.
    var htmlInfoEncabezado = `
    <table style='margin-top: 20px; width: 100%; border-collapse: collapse; text-align: center; border: solid 1px #979799;' border='1'>
        <tr style='border-right: solid 1px transparent;' border='1'>
            <td style='background: #fff;' colspan='3'><img style='max-height: 90px;' src='{logoEmpresa}'></td>
            <td style='background: #fff;' colspan='6'>
                <div style='font-size: 22px; padding-bottom: 12px; color: #2b3e61; font-weight: bold'>Evidencias</div>
                <div style='font-size: 16px; padding-bottom: 6px; color: #2b3e61; font-weight: lighter'>Diagnóstico empresarial para la <b>NOM 035</b></div>
                <div>{fechaHora}</div>
            </td>
            <td style='background: #2b3e61; text-align: right' colspan='1'><img style='max-height: 90px; max-width: 100%' src='AppTema/imagenes/banner/logo_adh.png'></td>
            <td style='background: #2b3e61; color: white; font-weight: bold; font-size: 32px; text-align: left;' colspan='2'>ADHe.035</td>
        </tr>
        <tr>
            <td style='background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px;' colspan='4'>Empresa: {nombreEmpresa}</td>
            <td style='background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px;' colspan='4'>Sub-empresa: {nombreSubEmpresa}</td>
            <td style='background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px;' colspan='4'>Centro de trabajo: {nombreCentroDeTrabajo} </td>
        </tr>
        <tr>
            <td style='background: #fff; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ' colspan='6'>Trabajadores activos: {trabajadoresActivo}</td>
            <td style='background: #fff; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ' colspan='6'>Trabajadores evaluados: {trabajadoresEvaluados}</td>
        </tr>
        <tr>
            <td style='background: #fff; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ' colspan='4'>Alcance: {nombreAlcance}</td>
            <td style='background: #fff; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ' colspan='4'>Ciclo de evaluación: {nombreCicloActivo}</td>
            <td style='background: #fff; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ' colspan='4'>Diagnóstico: {nombreDiagnostico}</td>
        </tr>
    </table>
    `;

    //Informacion de la empresa/subempresa.
    var htmlInfoEmpresa = `
    <div style='text-align: center;margin-top: 20px; width:100%; display:flex; justify-content: space-around'>
        <div style='width: 40%'>
            <h3 style=''>Empresa</h3>
            <div style='width: 100%; display: flex;'>
                <div style='border: solid 1px #979799;width: 50%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; '>Nombre: </div>
                <div style='border: solid 1px #979799;width: 50%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; '>{empresa.nombre}</div>
            </div>
            <div style='width: 100%; display: flex;'>
                <div style='border: solid 1px #979799;width: 50%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; '>Calle: </div>
                <div style='border: solid 1px #979799;width: 50%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; '>{empresa.calle}</div>
            </div>
            <div style='width: 100%; display: flex;'>
                <div style='border: solid 1px #979799;width: 50%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; '>Número exterior: </div>
                <div style='border: solid 1px #979799;width: 50%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; '>{empresa.numExt}</div>
            </div>
            <div style='width: 100%; display: flex;'>
                <div style='border: solid 1px #979799;width: 50%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; '>Número interior: </div>
                <div style='border: solid 1px #979799;width: 50%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; '>{empresa.numInt}</div>
            </div>
            <div style='width: 100%; display: flex;'>
                <div style='border: solid 1px #979799;width: 50%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; '>CP: </div>
                <div style='border: solid 1px #979799;width: 50%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; '>{empresa.codigoPostal}</div>
            </div>
            <div style='width: 100%; display: flex;'>
                <div style='border: solid 1px #979799;width: 50%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; '>Colonia: </div>
                <div style='border: solid 1px #979799;width: 50%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; '>{empresa.colonia}</div>
            </div>
            <div style='width: 100%; display: flex;'>
                <div style='border: solid 1px #979799;width: 50%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; '>Alcaldía o municipio: </div>
                <div style='border: solid 1px #979799;width: 50%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; '>{empresa.alcaldia}</div>
            </div>
            <div style='width: 100%; display: flex;'>
                <div style='border: solid 1px #979799;width: 50%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; '>Giro empresarial: </div>
                <div style='border: solid 1px #979799;width: 50%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; '>{empresa.giro}</div>
            </div>
            <div style='width: 100%; display: flex;'>
                <div style='border: solid 1px #979799;width: 50%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; '>RFC: </div>
                <div style='border: solid 1px #979799;width: 50%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; '>{empresa.rfc}</div>
            </div>
        </div>
        <div style='width: 40%'>
            <h3 style=''>Sub-empresa</h3>
            <div style='width: 100%; display: flex;'>
                <div style='border: solid 1px #979799;width: 50%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; '>Nombre: </div>
                <div style='border: solid 1px #979799;width: 50%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; '>{subempresa.nombre}</div>
            </div>
            <div style='width: 100%; display: flex;'>
                <div style='border: solid 1px #979799;width: 50%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; '>Calle: </div>
                <div style='border: solid 1px #979799;width: 50%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; '>{subempresa.calle}</div>
            </div>
            <div style='width: 100%; display: flex;'>
                <div style='border: solid 1px #979799;width: 50%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; '>Número exterior: </div>
                <div style='border: solid 1px #979799;width: 50%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; '>{subempresa.numExt}</div>
            </div>
            <div style='width: 100%; display: flex;'>
                <div style='border: solid 1px #979799;width: 50%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; '>Número interior: </div>
                <div style='border: solid 1px #979799;width: 50%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; '>{subempresa.numInt}</div>
            </div>
            <div style='width: 100%; display: flex;'>
                <div style='border: solid 1px #979799;width: 50%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; '>CP: </div>
                <div style='border: solid 1px #979799;width: 50%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; '>{subempresa.codigoPostal}</div>
            </div>
            <div style='width: 100%; display: flex;'>
                <div style='border: solid 1px #979799;width: 50%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; '>Colonia: </div>
                <div style='border: solid 1px #979799;width: 50%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; '>{subempresa.colonia}</div>
            </div>
            <div style='width: 100%; display: flex;'>
                <div style='border: solid 1px #979799;width: 50%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; '>Alcaldía o municipio: </div>
                <div style='border: solid 1px #979799;width: 50%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; '>{subempresa.alcaldia}</div>
            </div>
            <div style='width: 100%; display: flex;'>
                <div style='border: solid 1px #979799;width: 50%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; '>RFC: </div>
                <div style='border: solid 1px #979799;width: 50%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; '>{subempresa.rfc}</div>
            </div>
        </div>
    </div>
    `;

    //Estadistica de trabajadores evaluados por guia de la empresa.
    var htmlInfoEstadisticaGuias = `
        <table style="margin-top: 20px; width: 100%; border-collapse: collapse; text-align: center; border: solid 1px #979799;" border="1">
            <tr style="background:#d1d2d4; color: #212121">
                <th style="padding: 8px 14px; font-weight: bold" colspan="4">ATS (Guía I) </th>
                <th style="padding: 8px 14px; font-weight: bold" colspan="4">FRP (Guía II) </th>
                <th style="padding: 8px 14px; font-weight: bold" colspan="4">FRP & EO (Guía III) </th>
            </tr>
            <tr>
                <td style="background: #fff; padding: 8px 14px;" colspan="4">{totalTrabajadoresATS}</td>
                <td style="background: #fff; padding: 8px 14px;" colspan="4">{totalTrabajadoresFRP}</td>
                <td style="background: #fff; padding: 8px 14px;" colspan="4">{totalTrabajadoresFRPEO}</td>
            </tr>
        </table>
    `;

    //Informacion del centro de trabajo.
    //Estadistica de trabajadores evaluados del centro de trabajo.
    //Segmentos, areas y puestos del centro de trabajo.
    var htmlInfoCentroTrabajo = `
    <div style="text-align: center;margin-top: 20px; width:100%; display:flex; flex-wrap: wrap; justify-content: space-around">
        <div style="width: 40%">
            <h3 style="">Centro de trabajo</h3>
            <div style="width: 100%; display: flex;">
                <div style="border: solid 1px #979799;width: 50%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Nombre: </div>
                <div style="border: solid 1px #979799;width: 50%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{centroTrabajo.nombre}</div>
            </div>
            <div style="width: 100%; display: flex;">
                <div style="border: solid 1px #979799;width: 50%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Calle: </div>
                <div style="border: solid 1px #979799;width: 50%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{centroTrabajo.calle}</div>
            </div>
            <div style="width: 100%; display: flex;">
                <div style="border: solid 1px #979799;width: 50%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Número exterior: </div>
                <div style="border: solid 1px #979799;width: 50%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{centroTrabajo.numExt}</div>
            </div>
            <div style="width: 100%; display: flex;">
                <div style="border: solid 1px #979799;width: 50%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Número interior: </div>
                <div style="border: solid 1px #979799;width: 50%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{centroTrabajo.numInt}</div>
            </div>
            <div style="width: 100%; display: flex;">
                <div style="border: solid 1px #979799;width: 50%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">CP: </div>
                <div style="border: solid 1px #979799;width: 50%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{centroTrabajo.codigoPostal}</div>
            </div>
            <div style="width: 100%; display: flex;">
                <div style="border: solid 1px #979799;width: 50%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Colonia: </div>
                <div style="border: solid 1px #979799;width: 50%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{centroTrabajo.colonia}</div>
            </div>
            <div style="width: 100%; display: flex;">
                <div style="border: solid 1px #979799;width: 50%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Alcaldía o municipio:
                </div>
                <div style="border: solid 1px #979799;width: 50%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{centroTrabajo.alcaldia}</div>
            </div>
        </div>
        <div style="width: 40%">
            <h3 style="">Trabajadores evaluados</h3>
            <table style="margin-top: 20px; width: 100%; border-collapse: collapse; text-align: center; border: solid 1px #979799;" border="1">
                <tr style="background:#d1d2d4; color: #212121">
                    <th style="padding: 8px 14px; font-weight: bold" colspan="4">ATS (Guía I) </th>
                    <th style="padding: 8px 14px; font-weight: bold" colspan="4">FRP (Guía II) </th>
                    <th style="padding: 8px 14px; font-weight: bold" colspan="4">FRP & EO (Guía III) </th>
                </tr>
                <tr>
                    <td style="background: #fff; padding: 8px 14px;" colspan="4">{totalTrabajadoresATS}</td>
                    <td style="background: #fff; padding: 8px 14px;" colspan="4">{totalTrabajadoresFRP}</td>
                    <td style="background: #fff; padding: 8px 14px;" colspan="4">{totalTrabajadoresFRPEO}</td>
                </tr>
            </table>
        </div>
        <div style="text-align: center;margin-top: 20px; display:flex; justify-content: space-around; width: 80%;">
            <div style="width: 30%">
                <table style="margin-top: 20px; width: 100%; border-collapse: collapse; text-align: center; border: solid 1px #979799;" border="1">
                    <tr style="background:#d1d2d4; color: #212121">
                        <th style="padding: 8px 14px; font-weight: bold" colspan="4">Segmentos</th>
                    </tr>
                    {segmentos}
                </table>
            </div>
            <div style="width: 30%">
                <table style="margin-top: 20px; width: 100%; border-collapse: collapse; text-align: center; border: solid 1px #979799;" border="1">
                    <tr style="background:#d1d2d4; color: #212121">
                        <th style="padding: 8px 14px; font-weight: bold" colspan="4">Áreas</th>
                    </tr>
                    {areas}
                </table>
            </div>
            <div style="width: 30%">
                <table style="margin-top: 20px; width: 100%; border-collapse: collapse; text-align: center; border: solid 1px #979799;" border="1">
                    <tr style="background:#d1d2d4; color: #212121">
                        <th style="padding: 8px 14px; font-weight: bold" colspan="4">Puestos</th>
                    </tr>
                    {puestos}
                </table>
            </div>
        </div>
    </div>
    `;

    //Infomacion de los ciclos de evaluacon.
    //Estadistica del diagnostico de ATS.
    var htmlInfoCiclosEvaluacion = `
    <div style="text-align: center;margin-top: 20px; width:100%; display:flex; flex-wrap: wrap; justify-content: space-around">
        <div style="width: 40%">
            <h3 style="">Ciclos de evaluación</h3>
            <table style="margin-top: 20px; width: 100%; border-collapse: collapse; text-align: center; border: solid 1px #979799;" border="1">
                <tr style="background:#d1d2d4; color: #212121">
                    <th style="padding: 8px 14px; font-weight: bold" colspan="4">Ciclo</th>
                    <th style="padding: 8px 14px; font-weight: bold" colspan="4">Fecha de inicio</th>
                    <th style="padding: 8px 14px; font-weight: bold" colspan="4">Fecha de cierre</th>
                    <th style="padding: 8px 14px; font-weight: bold" colspan="4">Estatus</th>
                </tr>
                {ciclosEvaluacion}
            </table>
        </div>
        <div style="width: 40%">
            <h3 style="">Acontecimientos Traumáticos Severos</h3>
            <table style="margin-top: 20px; width: 100%; border-collapse: collapse; text-align: center; border: solid 1px #979799;" border="1">
                <tr style="background:#d1d2d4; color: #212121">
                    <th style="padding: 8px 14px; font-weight: bold" colspan="8">Descripción</th>
                    <th style="padding: 8px 14px; font-weight: bold" colspan="2">Mujer</th>
                    <th style="padding: 8px 14px; font-weight: bold" colspan="2">Hombre</th>

                </tr>
                <tr>
                    <td style="background: #fff; text-align: left; padding: 8px 14px;" colspan="8">Candidatos para Control</td>
                    <td style="background: #f1a5ff; padding: 8px 14px;" colspan="2">{candidatos.femenino}</td>
                    <td style="background: #6b88ff; padding: 8px 14px;" colspan="2">{candidatos.masculino}</td>
                </tr>
                <tr>
                    <td style="background: #fff; text-align: left; padding: 8px 14px;" colspan="8">Candidatos para Prevención</td>
                    <td style="background: #f1a5ff; padding: 8px 14px;" colspan="2">{noCandidatos.femenino}</td>
                    <td style="background: #6b88ff; padding: 8px 14px;" colspan="2">{noCandidatos.masculino}</td>
                </tr>
                <tr>
                    <td style="background: #fff; text-align: left; padding: 8px 14px;" colspan="8">Sin responder</td>
                    <td style="background: #f1a5ff; padding: 8px 14px;" colspan="2">{sinResponder.femenino}</td>
                    <td style="background: #6b88ff; padding: 8px 14px;" colspan="2">{sinResponder.masculino}</td>
                </tr>
            </table>
        </div>
    </div>
    `;

    //Infromacion de los niveles de riesgo por colores.
    var htmlNivelesRiesgo = `
    <div style="display: flex; justify-content: space-around; align-items: center; width: 100%; margin-top: 20px;">
        <h4>Niveles de riesgo</h4>
        <div style="width: 80%; display: flex; justify-content: space-around; text-align: center">
            <div style="width: 15%; background: #FF0000; padding:6px; color:#fff">MUY ALTO</div>
            <div style="width: 15%; background: #fcc000; padding:6px; color:#212121">ALTO</div>
            <div style="width: 15%; background: #e5e501; padding:6px; color:#212121">MEDIO</div>
            <div style="width: 15%; background: #6bf46e; padding:6px; color:#212121">BAJO</div>
            <div style="width: 15%; background: #9be5f7; padding:6px; color:#212121">NULO</div>
        </div>
    </div>
    `;

    //Promedio del centro de trabaja del diagnostico de FRP o FRPEO segun aplique por categorias.
    var htmlPromediosCategoriasFRP = `
    <h3 style="width: 100%; text-align: center; margin-top: 20px">{tituloFRP}</h3>
    {nivelesRiesgo}
    <h3 style="width: 100%; text-align: center; margin-top: 20px">Categorías</h3>
    <div style="text-align: center;margin-top: 20px; width:100%; display:flex; flex-wrap: wrap; justify-content: space-around">
        <div style="width: 70%">
            <table style="width: 100%; border-collapse: collapse; text-align: center; border: solid 1px #979799;" border="1">
                <tr style="background:#d1d2d4; color: #212121">
                    <th style="padding: 8px 14px; font-weight: bold" colspan="6">Categoría</th>
                    <th style="font-weight: bold" colspan="1">Calificación</th>
                </tr>
                {promedioCategorias}
                {promedioFinalCategorias}
            </table>
        </div>
    </div>
    `;

    //Promedio del centro de trabaja del diagnostico de FRP o FRPEO segun aplique por dominios.
    var htmlPromediosDominiosFRP = `
    <h3 style="width: 100%; text-align: center; margin-top: 20px">Categorías/Dominios</h3>
    <table style="margin-top: 20px; width: 100%; border-collapse: collapse; text-align: center; border: solid 1px #979799;" border="1">
        <tr style="background:#d1d2d4; color: #212121">
            <th style="padding: 8px 14px; font-weight: bold" colspan="4">Categoría</th>
            <th style="padding: 8px 14px; font-weight: bold" colspan="4">Dominio</th>
            <th style="padding: 8px 14px; font-weight: bold" colspan="4">Calificación</th>
        </tr>
        {promedioDominios}
        {promedioFinalDominios}
    </table>
    `;

    //Politicas, Obligaciones, Reglamentos y Comunicados.
    var htmlComunicados = `
    <h3 style="width: 100%; text-align: center; margin-top: 20px">Políticas, Obligaciones, Reglamentos y Comunicados</h3>
    <table style="margin-top: 20px; width: 100%; border-collapse: collapse; text-align: center; border: solid 1px #979799;" border="1">
        <tr style="background:#d1d2d4; color: #212121">
            <th style="padding: 8px 14px; font-weight: bold" colspan="1">Nombre del documento</th>
            <th style="padding: 8px 14px; font-weight: bold" colspan="1">Fecha de publicación</th>
            <th style="padding: 8px 14px; font-weight: bold" colspan="1">Fecha de vigencia</th>
            <th style="padding: 8px 14px; font-weight: bold" colspan="1">Tipo de comunicado</th>
            <th style="padding: 8px 14px; font-weight: bold" colspan="1">Obligatorio</th>
            <th style="padding: 8px 14px; font-weight: bold" colspan="1">Estatus</th>
        </tr>
        {comunicados}
    </table>
    `;

    //Informacion de la agrupacion (Segmento, Area y Puesto).
    //Total de trabajadores activos y evaluados de la agrupacion.
    var htmlAgrupacionTrabajadores = `
    <div style="text-align: center;margin-top: 20px; width:100%; display:flex; flex-wrap: wrap; justify-content: space-around">
        <h3 style="width: 100%; text-align: center; margin-top: 20px">Grupo de trabajadores</h3>
        <div style="text-align: center;margin-top: 20px; display:flex; justify-content: space-around; width: 80%;">
            <div style="width: 30%">
                <table style="margin-top: 20px; width: 100%; border-collapse: collapse; text-align: center; border: solid 1px #979799;" border="1">
                    <tr style="background:#d1d2d4; color: #212121">
                        <th style="padding: 8px 14px; font-weight: bold" colspan="4">Segmento</th>
                    </tr>
                    <tr><td style="background: #fff; padding: 8px 14px;" colspan="4">{segmento}</td></tr>
                </table>
            </div>
            <div style="width: 30%">
                <table style="margin-top: 20px; width: 100%; border-collapse: collapse; text-align: center; border: solid 1px #979799;" border="1">
                    <tr style="background:#d1d2d4; color: #212121">
                        <th style="padding: 8px 14px; font-weight: bold" colspan="4">Área</th>
                    </tr>
                    <tr><td style="background: #fff; padding: 8px 14px;" colspan="4">{area}</td></tr>
                </table>
            </div>
            <div style="width: 30%">
                <table style="margin-top: 20px; width: 100%; border-collapse: collapse; text-align: center; border: solid 1px #979799;" border="1">
                    <tr style="background:#d1d2d4; color: #212121">
                        <th style="padding: 8px 14px; font-weight: bold" colspan="4">Puesto</th>
                    </tr>
                    <tr><td style="background: #fff; padding: 8px 14px;" colspan="4">{puesto}</td></tr>
                </table>
            </div>
        </div>
        <div style="width: 40%">
            <table style="margin-top: 20px; width: 100%; border-collapse: collapse; text-align: center; border: solid 1px #979799;" border="1">
                <tr style="background:#d1d2d4; color: #212121">
                    <th style="padding: 8px 14px; font-weight: bold" colspan="4">Trabajadores activos</th>
                    <th style="padding: 8px 14px; font-weight: bold" colspan="4">Trabajadores evaluados</th>
                </tr>
                <tr>
                    <td style="background: #fff; padding: 8px 14px;" colspan="4">{totalTrabajadores.activos}</td>
                    <td style="background: #fff; padding: 8px 14px;" colspan="4">{totalTrabajadores.evaluados}</td>
                </tr>
            </table>
        </div>
    </div>
    `;

    //Informacion del trabajador (Datos personales/Datos laborales).
    var htmlDatosTrabajador = `
    <h3 style="width: 100%; text-align: center; margin-top: 20px">Datos del trabajador</h3>
    <div style="display: flex; flex-wrap: wrap;">
        <div style="width: 50%; display: flex;">
            <div style="border: solid 1px #979799;width: 30%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Nombre: </div>
            <div style="border: solid 1px #979799;width: 70%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{datosPersonales.nombre}</div>
        </div>
        <div style="width: 20%; display: flex;">
            <div style="border: solid 1px #979799;width: 50%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Edad: </div>
            <div style="border: solid 1px #979799;width: 50%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{datosPersonales.edad}</div>
        </div>
        <div style="width: 30%; display: flex;">
            <div style="border: solid 1px #979799;width: 60%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">No. de trabajador: </div>
            <div style="border: solid 1px #979799;width: 50%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{datosPersonales.noTrabajador}</div>
        </div>
        <div style="width: 30%; display: flex;">
            <div style="border: solid 1px #979799;width: 50%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Género: </div>
            <div style="border: solid 1px #979799;width: 50%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{datosPersonales.genero}</div>
        </div>
        <div style="width: 70%; display: flex;">
            <div style="border: solid 1px #979799;width: 30%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Correo electrónico: </div>
            <div style="border: solid 1px #979799;width: 70%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{datosPersonales.correo}</div>
        </div>
        <div style="width: 50%; display: flex;">
            <div style="border: solid 1px #979799;width: 50%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Estatus civil: </div>
            <div style="border: solid 1px #979799;width: 50%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{datosPersonales.estadoCivil}</div>
        </div>
        <div style="width: 50%; display: flex;">
            <div style="border: solid 1px #979799;width: 50%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Nivel de estudios: </div>
            <div style="border: solid 1px #979799;width: 50%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{datosPersonales.nivelEstudios}</div>
        </div>
    </div>
    <div style="margin-top: 20px; display: flex; flex-wrap: wrap;">
        <div style="width: 30%; display: flex;">
            <div style="border: solid 1px #979799;width: 30%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Segmento: </div>
            <div style="border: solid 1px #979799;width: 70%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{datosLaborales.segmento}</div>
        </div>
        <div style="width: 30%; display: flex;">
            <div style="border: solid 1px #979799;width: 30%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Área: </div>
            <div style="border: solid 1px #979799;width: 70%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{datosLaborales.area}</div>
        </div>
        <div style="width: 40%; display: flex;">
            <div style="border: solid 1px #979799;width: 20%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Puesto: </div>
            <div style="border: solid 1px #979799;width: 80%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{datosLaborales.puesto}</div>
        </div>
        <div style="width: 30%; display: flex;">
            <div style="border: solid 1px #979799;width: 60%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Tipo de puesto: </div>
            <div style="border: solid 1px #979799;width: 40%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{datosLaborales.tipoPuesto}</div>
        </div>
        <div style="width: 70%; display: flex;">
            <div style="border: solid 1px #979799;width: 30%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Tipo de contratación: </div>
            <div style="border: solid 1px #979799;width: 70%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{datosLaborales.tipoContratacion}</div>
        </div>
    </div>
    <div style="margin-top: 20px; display: flex; flex-wrap: wrap;">
        <div style="width: 30%; display: flex;">
            <div style="border: solid 1px #979799;width: 60%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Tipo de personal: </div>
            <div style="border: solid 1px #979799;width: 40%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{datosLaborales.tipoPersonal}</div>
        </div>
        <div style="width: 30%; display: flex;">
            <div style="border: solid 1px #979799;width: 60%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Tipo de jornada de trabajo: </div>
            <div style="border: solid 1px #979799;width: 40%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{datosLaborales.tipoJornada}</div>
        </div>
        <div style="width: 40%; display: flex;">
            <div style="border: solid 1px #979799;width: 60%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Realiza rotación de turno: </div>
            <div style="border: solid 1px #979799;width: 40%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{datosLaborales.rotacionTurno}</div>
        </div>
        <div style="width: 50%; display: flex;">
            <div style="border: solid 1px #979799;width: 60%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Tiempo en el puesto actual: </div>
            <div style="border: solid 1px #979799;width: 40%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{datosLaborales.tiempoPuesto}</div>
        </div>
        <div style="width: 50%; display: flex;">
            <div style="border: solid 1px #979799;width: 60%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Tiempo de experiencia laboral: </div>
            <div style="border: solid 1px #979799;width: 40%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{datosLaborales.tiempoExperiencia}</div>
        </div>
    </div>
    `;

    //Informacion del aviso de privacidad.
    //Informacion del acceso a la plataforma.
    var htmlAccesoPlataforma = `
    <div style="text-align: center;margin-top: 20px; width:100%; display:flex; flex-wrap: wrap; justify-content: space-around">
        <div style="width: 30%">
            <h3 style="">Aviso de privacidad</h3>
            <div style="width: 100%; display: flex; flex-wrap: wrap">
                <div style="border: solid 1px #979799;width: 100%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Fecha de aceptación</div>
                <div style="border: solid 1px #979799;width: 100%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{avisoPrivacidad}</div>
            </div>
        </div>
        <div style="width: 50%">
            <h3 style="">Acceso a la plataforma</h3>
            <table style="margin-top: 20px; width: 100%; border-collapse: collapse; text-align: center; border: solid 1px #979799;" border="1">
                <tr style="background:#d1d2d4; color: #212121">
                    <th style="padding: 8px 14px; font-weight: bold" colspan="4">Fecha de cambio de contraseña</th>
                    <th style="padding: 8px 14px; font-weight: bold" colspan="4">Fecha de primer ingreso</th>
                    <th style="padding: 8px 14px; font-weight: bold" colspan="4">Fecha de último ingreso </th>
                </tr>
                <tr>
                    <td style="background: #fff; padding: 8px 14px;" colspan="4">{accesoPlataforma.fechaCambioCredenciales}</td>
                    <td style="background: #fff; padding: 8px 14px;" colspan="4">{accesoPlataforma.fechaPrimerIngreso}</td>
                    <td style="background: #fff; padding: 8px 14px;" colspan="4">{accesoPlataforma.fechaUltimoIngreso}</td>
                </tr>
            </table>
        </div>

    </div>
    `;

    //Informacion del diagnostico de ATS y FRP o FRPEO segun aplique.
    var htmlDiagnosticoGeneralTrabajador = `
    {nivelesRiesgo}
    <h3 style="width: 100%; text-align: center; margin-top: 20px">Diagnóstico general</h3>
    <table style="margin-top: 20px; width: 100%; border-collapse: collapse; text-align: center; border: solid 1px #979799;" border="1">
        <tr style="background:#d1d2d4; color: #212121">
            <th style="padding: 8px 14px; font-weight: bold" colspan="1">ATS (Guía I)</th>
            <th style="padding: 8px 14px; font-weight: bold" colspan="1">FRP (Guía II)</th>
            <th style="padding: 8px 14px; font-weight: bold" colspan="1">FRP & EO (Guía III)</th>
        </tr>
        <tr>
            <td style="background: {colorHexATS}; color: {colorTextoATS}; padding: 8px 14px;" colspan="1">{diagnosticoTrabajadorATS}</td>
            <td style="background: {colorHexFRP}; color: {colorTextoFRP}; padding: 8px 14px;" colspan="1">{diagnosticoTrabajadorFRP}</td>
            <td style="background: {colorHexFRPEO}; color: {colorTextoFRPEO}; padding: 8px 14px;" colspan="1">{diagnosticoTrabajadorFRPEO}</td>
        </tr>
    </table>
    `;

    //Informacion de las quejas y denuncias del trabajador.
    var htmlQuejasDenunciasTrabajador = `
    <h3 style="width: 100%; text-align: center; margin-top: 20px">Quejas y denuncias</h3>
    <table style="margin-top: 20px; width: 100%; border-collapse: collapse; text-align: center; border: solid 1px #979799;" border="1">
        <tr style="background:#d1d2d4; color: #212121">
            <th style="padding: 8px 14px; font-weight: bold" colspan="1">Tipo</th>
            <th style="padding: 8px 14px; font-weight: bold" colspan="1">Clasificación</th>
            <th style="padding: 8px 14px; font-weight: bold" colspan="1">Fecha de alta</th>
            <th style="padding: 8px 14px; font-weight: bold" colspan="1">Estatus</th>
        </tr>
        {quejasDenuncias}
    </table>
    `;

    //Informacion de los comunicados que recibio el trabajador.
    var htmlComunicadosTrabajador = `
    <h3 style="width: 100%; text-align: center; margin-top: 20px">Comunicados</h3>
    <table style="margin-top: 20px; width: 100%; border-collapse: collapse; text-align: center; border: solid 1px #979799;" border="1">
        <tr style="background:#d1d2d4; color: #212121">
            <th style="padding: 8px 14px; font-weight: bold" colspan="1">Nombre del documento</th>
            <th style="padding: 8px 14px; font-weight: bold" colspan="1">Tipo de comunicado</th>
            <th style="padding: 8px 14px; font-weight: bold" colspan="1">Fecha de aceptación</th>
            <th style="padding: 8px 14px; font-weight: bold" colspan="1">Obligatorio</th>
        </tr>
        {comunicados}
    </table>
    `;

    //Información de los cuestionarios del trabajador.
    var htmlCuestionariosTrabajador = `
    <h3 style="width: 100%; text-align: center; margin-top: 20px">Cuestionarios</h3>
    <table style="margin-top: 20px; width: 100%; border-collapse: collapse; text-align: center; border: solid 1px #979799;" border="1">
        <tr style="background:#d1d2d4; color: #212121">
            <th style="padding: 8px 14px; font-weight: bold" colspan="1">Ciclo de evaluación</th>
            <th style="padding: 8px 14px; font-weight: bold" colspan="1">Guía</th>
            <th style="padding: 8px 14px; font-weight: bold" colspan="1">Fecha de envío</th>
            <th style="padding: 8px 14px; font-weight: bold" colspan="1">Fecha de resolución</th>
            <th style="padding: 8px 14px; font-weight: bold" colspan="1">Evidencia (URL)</th>
            <th style="padding: 8px 14px; font-weight: bold" colspan="1">Estatus del ciclo</th>
        </tr>
        {cuestionariosTrabajador}
    </table>
    `;

    //Informacion del diagnostico de ATS por ciclo.
    var htmlDiagnosticosTrabajadorATS = `
    {nivelesRiesgo}
    <h3 style ="width: 100%; text-align: center; margin-top: 20px">Diagnóstico de Acontecimiento Traumático Severo</h3>
    <table style="margin-top: 20px; width: 100%; border-collapse: collapse; text-align: center; border: solid 1px #979799;" border="1">
        <tr style ="background:#d1d2d4; color: #212121">
            <th style ="padding: 8px 14px; font-weight: bold" colspan="1">Ciclo de evaluación</th>
            <th style="padding: 8px 14px; font-weight: bold" colspan="1">Estatus del ciclo</th>
            <th style = "padding: 8px 14px; font-weight: bold" colspan="1">Resultado</th>
        </tr>
        {diagnosticosTrabajadorATS}
    </table>
    `;

    //Informacion del diagnostico de FRP por ciclo.
    var htmlDiagnosticosTrabajadorFRP = `
    <h3 style="width: 100%; text-align: center; margin-top: 20px">Diagnóstico de Factores de Riesgo Psicosocial (Categoría)</h3>
    <table style="margin-top: 20px; width: 100%; border-collapse: collapse; text-align: center; border: solid 1px #979799;" border="1">
        <tr style="background:#d1d2d4; color: #212121">
            <th style="padding: 8px 18px; font-weight: bold" colspan="1">Ciclo de evaluación</th>
            <th style="padding: 8px 14px; font-weight: bold" colspan="1">Estatus del ciclo</th>
            {categoriasFRP}
        </tr>
        {diagnosticosTrabajadorFRP}
    </table>
    `;

    //Informacion del plan de accion del trabajador.
    var htmlTituloPlanAccion = '<h3 style="width: 100%; text-align: center;margin-bottom: 0; margin-top: 20px">Plan de acción</h3>';
    var htmlPageBreak = `
        <div class="beforeClass">
        </div>
        `;
    var htmlPlanAccionTrabajador = `
    <div style ="display: flex;margin-top: 20px; justify-content: space-around; align-items: center; width: 100%;">
        <div style ="width: 30%; text-align: center">
            <h3> Ciclo de evaluación: <span style="color: #979799">{cicloEvaluacion}</span></h3>
        </div>
        <div style ="width: 30%; text-align: center">
            <h3> Plan de acción: <span style="color: #979799">{codigoPlan}</span></h3>
        </div>
        <div style="width: 30%; text-align: center">
            <h3>Nivel: <span style="color: #979799">{nivel}</span></h3>
        </div>
    </div>
    <div style="display: flex;margin-top: 20px; justify-content: space-around; align-items: center; width: 100%;">
        <div style="width: 30%; text-align: center">
            <div style="width: 100%; display: flex; flex-wrap: wrap">
                <div style="border: solid 1px #979799;width: 100%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Acción</div>
                <div style="border: solid 1px #979799;width: 100%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{accion}</div>
            </div>
        </div>
        <div style="width: 30%; text-align: center">
            <div style="width: 100%; display: flex; flex-wrap: wrap">
                <div style="border: solid 1px #979799;width: 100%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Tipo de asignación</div>
                <div style="border: solid 1px #979799;width: 100%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{tipoAsignacion}</div>
            </div>
        </div>
        <div style="width: 30%; text-align: center">
            <div style="width: 100%; display: flex; flex-wrap: wrap">
                <div style="border: solid 1px #979799;width: 100%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Fecha del evento</div>
                <div style="border: solid 1px #979799;width: 100%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{fechaEvento}</div>
            </div>
        </div>
    </div>
    <div style= "display: flex;margin-top: 20px; justify-content: space-around; align-items: center; width: 100%;" >
        <div style="width: 30%; text-align: center">
            <div style="width: 100%; display: flex; flex-wrap: wrap">
                <div style="border: solid 1px #979799;width: 100%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Fecha de invitación al evento</div>
                <div style="border: solid 1px #979799;width: 100%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{fechaInvitacion}</div>
            </div>
        </div>
        <!--
        <div style="width: 30%; text-align: center">
            <div style="width: 100%; display: flex; flex-wrap: wrap">
                <div style="border: solid 1px #979799;width: 100%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Confirmación del evento</div>
                <div style="border: solid 1px #979799;width: 100%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{fechaConfirmacion}</div>
            </div>
        </div>
        -->
        <div style= "width: 30%; text-align: center" >
            <div style="width: 100%; display: flex; flex-wrap: wrap">
                <div style="border: solid 1px #979799;width: 100%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Clasificación de plan</div>
                <div style="border: solid 1px #979799;width: 100%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{clasificacion}</div>
            </div>
        </div>
    </div>
    <div style="display: flex;margin-top: 20px; justify-content: space-around; align-items: center; width: 100%;">
        <div style= "width: 30%; text-align: center" >
            <div style="width: 100%; display: flex; flex-wrap: wrap">
                <div style="border: solid 1px #979799;width: 100%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Nivel de riesgo</div>
                <div style="background: {colorHex}; border: solid 1px #979799;width: 100%; color: {colorTexto}; font-size:14px;padding: 6px 14px;">{nivelRiesgo}</div>
            </div>
        </div>
        <!--
        <div style="width: 30%; text-align: center">
            <div style="width: 100%; display: flex; flex-wrap: wrap">
                <div style="border: solid 1px #979799;width: 100%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Evidencias</div>
                <div style="border: solid 1px #979799;width: 100%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{urlEvidencia}</div>
            </div>
        </div>
        -->
        <div style="width: 30%; text-align: center">
            <div style="width: 100%; display: flex; flex-wrap: wrap">
                <div style="border: solid 1px #979799;width: 100%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Origen</div>
                <div style="border: solid 1px #979799;width: 100%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{origen}</div>
            </div>
        </div>
    </div>
    `;

    //Informacion de los eventos de prevencion/promover.
    var htmlTituloPrevencionPromover = '<h3 style="width: 100%; text-align: center;margin-bottom: 0; margin-top: 20px">Prevención promover</h3>';
    var htmlPrevencionPromoverTrbajador = `
    <div style="margin-top: 20px; display: flex; justify-content: space-around; align-items: center; width: 100%;">
        <h4 style ="width: 50%; text-align: center;">Tipo de Acción: <span style="color: #979799">{tipoAccion}</span></h4>
        <h4 style = "width: 50%; text-align: center;">Tipo de evento: <span style="color: #979799" >{tipoEvento} </span></h4 >
        <h4 style ="width: 50%; text-align: center;">Nombre: <span style= "color: #979799">{nombre}</span></h4>
    </div>
    <div style="margin-top: 20px; width:100%; display: flex; flex-wrap: wrap; justify-content: center">
        <div style="width: 70%; display: flex;">
            <div style="border: solid 1px #979799;width: 30%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Tipo de formato: </div>
            <div style="border: solid 1px #979799;width: 70%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{tipoFormato}</div>
        </div>
        <div style="width: 70%; display: flex;">
            <div style="border: solid 1px #979799;width: 30%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Inicio: </div>
            <div style="border: solid 1px #979799;width: 70%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{inicio}</div>
        </div>
        <div style="width: 70%; display: flex;">
            <div style="border: solid 1px #979799;width: 30%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Vigencia: </div>
            <div style="border: solid 1px #979799;width: 70%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{vigencia}</div>
        </div>
        <div style="width: 70%; display: flex;">
            <div style="border: solid 1px #979799;width: 30%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Plan preventivo: </div>
            <div style="border: solid 1px #979799;width: 70%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{planPreventivo}</div>
        </div>
        <div style="width: 70%; display: flex;">
            <div style ="border: solid 1px #979799;width: 30%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Tipo de asignación: </div>
            <div style="border: solid 1px #979799;width: 70%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{tipoAsignacion}</div>
        </div>
        <div style="width: 70%; display: flex;">
            <div style="border: solid 1px #979799;width: 30%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Clasificación de Plan: </div>
            <div style="border: solid 1px #979799;width: 70%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{clasificacion}</div>
        </div>
        <div style = "width: 70%; display: flex;" >
            <div style="border: solid 1px #979799;width: 30%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Fecha de invitación al evento: </div>
            <div style="border: solid 1px #979799;width: 70%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{fechaInvitacion}</div>
        </div>
        <!--
        <div style="width: 70%; display: flex;">
            <div style ="border: solid 1px #979799;width: 30%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Confirmación del evento: </div>
            <div style="border: solid 1px #979799;width: 70%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{fechaConfirmacion}</div>
        </div>
        <div style="width: 70%; display: flex;">
            <div style="border: solid 1px #979799;width: 30%; background: #d1d2d4; color: #212121;font-weight: bold; font-size:14px;padding: 6px 14px; ">Evidencias: </div>
            <div style="border: solid 1px #979799;width: 70%; background: #fff; color: #212121; font-size:14px;padding: 6px 14px; ">{urlEvidencia}</div>
        </div>
        -->
    </div>
    `;

    var htmlReporteEvidencias = '';

    if (infoReporte !== undefined && infoReporte.infoCentrosTrabajo.length > 0) {
        var divPaginas = document.createElement('div');
        divPaginas.setAttribute("class", "paginaEvidencias");
        var htmlDivPaginaUno = '';
        var fechaHora = obtenerFechaHora();
        var centrosDeTrabajo = infoReporte.infoCentrosTrabajo;
        var totalTrabajadoresActivos = 0;
        var totalTrabajadoresEvaluados = 0;
        var totalTrabajadoresATS = 0;
        var totalTrabajadoresFRP = 0;
        var totalTrabajadoresFRPEO = 0;

        //Informacion de la empresa/subempresa.
        var infoEmpresa = htmlInfoEmpresa.
        replace('{empresa.nombre}', fn_obtenerValor(infoReporte.empresa.nombre)).
        replace('{empresa.calle}', fn_obtenerValor(infoReporte.empresa.calle)).
        replace('{empresa.numExt}', fn_obtenerValor(infoReporte.empresa.numExt)).
        replace('{empresa.numInt}', fn_obtenerValor(infoReporte.empresa.numInt)).
        replace('{empresa.codigoPostal}', fn_obtenerValor(infoReporte.empresa.codigoPostal)).
        replace('{empresa.colonia}', fn_obtenerValor(infoReporte.empresa.colonia)).
        replace('{empresa.alcaldia}', fn_obtenerValor(infoReporte.empresa.alcaldia)).
        replace('{empresa.giro}', fn_obtenerValor(infoReporte.empresa.giro)).
        replace('{empresa.rfc}', fn_obtenerValor(infoReporte.empresa.rfc)).
        replace('{subempresa.nombre}', fn_obtenerValor(infoReporte.subempresa.nombre)).
        replace('{subempresa.calle}', fn_obtenerValor(infoReporte.subempresa.calle)).
        replace('{subempresa.numExt}', fn_obtenerValor(infoReporte.subempresa.numExt)).
        replace('{subempresa.numInt}', fn_obtenerValor(infoReporte.subempresa.numInt)).
        replace('{subempresa.codigoPostal}', fn_obtenerValor(infoReporte.subempresa.codigoPostal)).
        replace('{subempresa.colonia}', fn_obtenerValor(infoReporte.subempresa.colonia)).
        replace('{subempresa.alcaldia}', fn_obtenerValor(infoReporte.subempresa.alcaldia)).
        replace('{subempresa.rfc}', fn_obtenerValor(infoReporte.subempresa.rfc));
        //Informacion de la empresa/subempresa.

        //Pagina(s) general, multiples centros de trabajo.
        if (centrosDeTrabajo.length > 1) {
            //Informacion del encabezado.

            htmlDivPaginaUno = htmlInfoEncabezado.
            replace('{logoEmpresa}', globalLogoEmpresa).
            replace('{fechaHora}', fechaHora).
            replace('{nombreEmpresa}', infoReporte.empresa.nombre).
            replace('{nombreSubEmpresa}', fn_obtenerValor(infoReporte.subempresa.nombre)).
            replace('{nombreCentroDeTrabajo}', '-');

            totalTrabajadoresActivos = 0;
            totalTrabajadoresEvaluados = 0;
            totalTrabajadoresATS = 0;
            totalTrabajadoresFRP = 0;
            totalTrabajadoresFRPEO = 0;

            centrosDeTrabajo.forEach(function (info, indice) {
                //Se suman los totales de trabajadores activos.
                totalTrabajadoresActivos += info.totalTrabajadores.general;

                //Se suman los totales de trabajadores evaluados por evaluacion con estatus activo.
                if (info.ciclosEvaluacion !== undefined && info.ciclosEvaluacion.length > 0) {
                    for (var x = 0; x < info.ciclosEvaluacion.length; x++) {
                        var infoCiclo = info.ciclosEvaluacion[x];

                        if (infoCiclo.estatus.toString().toUpperCase() == 'ACTIVO') {
                            totalTrabajadoresEvaluados += infoCiclo.totalTrabajadoresEvaluados;

                            for (var y = 0; y < infoCiclo.guias.length; y++) {
                                var infoGuia = infoCiclo.guias[y];

                                switch (infoGuia.idGuia) {
                                    case 1:
                                        totalTrabajadoresATS += infoGuia.totalTrabajadoresEvaluados;
                                        break;
                                    case 2:
                                        totalTrabajadoresFRP += infoGuia.totalTrabajadoresEvaluados;
                                        break;
                                    case 3:
                                        totalTrabajadoresFRPEO += infoGuia.totalTrabajadoresEvaluados;
                                        break;
                                }
                            }
                        }
                    }
                }
            });

            htmlDivPaginaUno = htmlDivPaginaUno.
            replace('{trabajadoresActivo}', totalTrabajadoresActivos).
            replace('{trabajadoresEvaluados}', totalTrabajadoresEvaluados).
            replace('{nombreAlcance}', infoReporte.alcance).
            replace('{nombreCicloActivo}', '-').
            replace('{nombreDiagnostico}', '-');
            //Informacion del encabezado.

            //Informacion de la empresa/subempresa.
            htmlDivPaginaUno += infoEmpresa;
            //Informacion de la empresa/subempresa.

            //Estadistica de trabajadores evaluados por guia.
            htmlDivPaginaUno += htmlInfoEstadisticaGuias.
            replace('{totalTrabajadoresATS}', totalTrabajadoresATS).
            replace('{totalTrabajadoresFRP}', totalTrabajadoresFRP).
            replace('{totalTrabajadoresFRPEO}', totalTrabajadoresFRPEO);
            //Estadistica de trabajadores evaluados por guia.
            divPaginas.innerHTML = htmlDivPaginaUno

            globalContenedorReporteEvidencias.appendChild(divPaginas);
        }

        //Se reinicia variable, debido a que la informacion de la empresa esta en la pagina general. 
        if (centrosDeTrabajo.length > 1) {
            infoEmpresa = '';
        }

        //Pagina(s) particulares por centro de trabajo.
        centrosDeTrabajo.forEach(function (info, indice) {
            var divPaginasEmpresa = document.createElement('div');
            divPaginasEmpresa.setAttribute("class", "paginaEvidencias");
            var htmlDivPaginasEmpresa = '';
            //Informacion del encabezado.
            var infoEncabezado = htmlInfoEncabezado.
            replace('{logoEmpresa}', globalLogoEmpresa).
            replace('{fechaHora}', fechaHora).
            replace('{nombreEmpresa}', infoReporte.empresa.nombre).
            replace('{nombreSubEmpresa}', fn_obtenerValor(infoReporte.subempresa.nombre)).
            replace('{nombreCentroDeTrabajo}', info.centroTrabajo.nombre);

            // Se obtiene el total de trabajadores evaluados de la evaluacion con estatus activo.
            totalTrabajadoresActivos = info.totalTrabajadores.general;
            totalTrabajadoresEvaluados = 0;
            var cicloEvaluacion = '';
            var diagnosticos = '';
            totalTrabajadoresATS = 0;
            totalTrabajadoresFRP = 0;
            totalTrabajadoresFRPEO = 0;
            var diagnosticoATS = {};
            var tituloFRP = '';
            var diagnosticoFRP = {};

            //Informacion del ciclo en curso.
            if (info.ciclosEvaluacion !== undefined && info.ciclosEvaluacion.length > 0) {

                for (var x = 0; x < info.ciclosEvaluacion.length; x++) {
                    var infoCiclo = info.ciclosEvaluacion[x];

                    if (infoCiclo.estatus.toString().toUpperCase() == 'ACTIVO') {
                        totalTrabajadoresEvaluados = infoCiclo.totalTrabajadoresEvaluados;
                        cicloEvaluacion = infoCiclo.cicloEvaluacion;

                        for (var y = 0; y < infoCiclo.guias.length; y++) {
                            var infoGuia = infoCiclo.guias[y];

                            diagnosticos += infoGuia.descripcionAbrev + (y < infoCiclo.guias.length - 1 ? ', ' : '');

                            switch (infoGuia.idGuia) {
                                case 1:
                                    totalTrabajadoresATS = infoGuia.totalTrabajadoresEvaluados;
                                    diagnosticoATS = infoGuia.diagnostico;
                                    break;
                                case 2:
                                    totalTrabajadoresFRP = infoGuia.totalTrabajadoresEvaluados;
                                    tituloFRP = infoGuia.descripcion;
                                    diagnosticoFRP = infoGuia.diagnostico;
                                    break;
                                case 3:
                                    totalTrabajadoresFRPEO = infoGuia.totalTrabajadoresEvaluados;
                                    tituloFRP = infoGuia.descripcion;
                                    diagnosticoFRP = infoGuia.diagnostico;
                                    break;
                            }
                        }
                    }
                }
            }

            infoEncabezado = infoEncabezado.
            replace('{trabajadoresActivo}', totalTrabajadoresActivos).
            replace('{trabajadoresEvaluados}', totalTrabajadoresEvaluados).
            replace('{nombreAlcance}', infoReporte.alcance).
            replace('{nombreCicloActivo}', cicloEvaluacion).
            replace('{nombreDiagnostico}', diagnosticos);

            //htmlReporteEvidencias += infoEncabezado;
            htmlDivPaginasEmpresa += infoEncabezado;
            //Informacion del encabezado.

            //Informacion de la empresa/subempresa.
            htmlDivPaginasEmpresa += infoEmpresa;
            //Informacion de la empresa/subempresa.
            divPaginasEmpresa.innerHTML = htmlDivPaginasEmpresa
            globalContenedorReporteEvidencias.appendChild(divPaginasEmpresa);

            var divPaginasCentros = document.createElement('div');
            divPaginasCentros.setAttribute("class", "paginaEvidencias");
            var htmlDivPaginasCentros = '';

            //Informacion del centro de trabajo.
            htmlDivPaginasCentros += htmlInfoCentroTrabajo.
            replace('{centroTrabajo.nombre}', fn_obtenerValor(info.centroTrabajo.nombre)).
            replace('{centroTrabajo.calle}', fn_obtenerValor(info.centroTrabajo.calle)).
            replace('{centroTrabajo.numExt}', fn_obtenerValor(info.centroTrabajo.numExt)).
            replace('{centroTrabajo.numInt}', fn_obtenerValor(info.centroTrabajo.numInt)).
            replace('{centroTrabajo.codigoPostal}', fn_obtenerValor(info.centroTrabajo.codigoPostal)).
            replace('{centroTrabajo.colonia}', fn_obtenerValor(info.centroTrabajo.colonia)).
            replace('{centroTrabajo.alcaldia}', fn_obtenerValor(info.centroTrabajo.alcaldia));
            //Informacion del centro de trabajo.

            //Estadistica de trabajadores evaluados del centro de trabajo.
            htmlDivPaginasCentros = htmlDivPaginasCentros.
            replace('{totalTrabajadoresATS}', (totalTrabajadoresATS == 0 ? 'N/A' : totalTrabajadoresATS)).
            replace('{totalTrabajadoresFRP}', (totalTrabajadoresFRP == 0 ? 'N/A' : totalTrabajadoresFRP)).
            replace('{totalTrabajadoresFRPEO}', (totalTrabajadoresFRPEO == 0 ? 'N/A' : totalTrabajadoresFRPEO));
            //Estadistica de trabajadores evaluados del centro de trabajo.

            //Segmentos, areas y puestos del centro de trabajo.
            var subniveles = '';
            for (var x = 0; x < info.centroTrabajo.segmentos.length; x++) {
                var nivel = '<tr><td style="background: #fff; padding: 8px 14px;" colspan="4">{nivel}</td></tr>';
                subniveles += nivel.replace('{nivel}', info.centroTrabajo.segmentos[x]);
            }

            htmlDivPaginasCentros = htmlDivPaginasCentros.replace('{segmentos}', subniveles);

            subniveles = '';
            for (var x = 0; x < info.centroTrabajo.areas.length; x++) {
                var nivel = '<tr><td style="background: #fff; padding: 8px 14px;" colspan="4">{nivel}</td></tr>';
                subniveles += nivel.replace('{nivel}', info.centroTrabajo.areas[x]);
            }

            htmlDivPaginasCentros = htmlDivPaginasCentros.replace('{areas}', subniveles);

            subniveles = '';
            for (var x = 0; x < info.centroTrabajo.puestos.length; x++) {
                var nivel = '<tr><td style="background: #fff; padding: 8px 14px;" colspan="4">{nivel}</td></tr>';
                subniveles += nivel.replace('{nivel}', info.centroTrabajo.puestos[x]);
            }

            htmlDivPaginasCentros = htmlDivPaginasCentros.replace('{puestos}', subniveles);
            //Segmentos, areas y puestos del centro de trabajo.

            divPaginasCentros.innerHTML = htmlDivPaginasCentros

            globalContenedorReporteEvidencias.appendChild(divPaginasCentros);

            var divPaginasEstadistica = document.createElement('div');
            divPaginasEstadistica.setAttribute("class", "paginaEvidencias");
            var htmlDivPaginasEstadistica = '';

            //Infomacion de los ciclos de evaluacon.
            var ciclosEvaluacion = '';
            for (var x = 0; x < info.ciclosEvaluacion.length; x++) {
                var ciclo = `
                <tr>
                    <td style="background: #fff; padding: 8px 14px;" colspan="4">{cicloEvaluacion}</td>
                    <td style="background: #fff; padding: 8px 14px;" colspan="4">{fechaInicio}</td>
                    <td style="background: #fff; padding: 8px 14px;" colspan="4">{fechaFin}</td>
                    <td style="background: #fff; padding: 8px 14px;" colspan="4">{estatus}</td>
                </tr>
                `;
                ciclosEvaluacion += ciclo.
                replace('{cicloEvaluacion}', info.ciclosEvaluacion[x].cicloEvaluacion).
                replace('{fechaInicio}', info.ciclosEvaluacion[x].fechaInicio).
                replace('{fechaFin}', info.ciclosEvaluacion[x].fechaFin).
                replace('{estatus}', info.ciclosEvaluacion[x].estatus);
            }

            htmlDivPaginasEstadistica += htmlInfoCiclosEvaluacion.replace('{ciclosEvaluacion}', ciclosEvaluacion);
            //Infomacion de los ciclos de evaluacon.

            //Estadistica del diagnostico de ATS.
            htmlDivPaginasEstadistica = htmlDivPaginasEstadistica.
            replace('{candidatos.femenino}', (diagnosticoATS.candidatos.femenino === undefined ? 0 : diagnosticoATS.candidatos.femenino)).
            replace('{candidatos.masculino}', (diagnosticoATS.candidatos.masculino === undefined ? 0 : diagnosticoATS.candidatos.masculino)).
            replace('{noCandidatos.femenino}', (diagnosticoATS.noCandidatos.femenino === undefined ? 0 : diagnosticoATS.noCandidatos.femenino)).
            replace('{noCandidatos.masculino}', (diagnosticoATS.noCandidatos.masculino === undefined ? 0 : diagnosticoATS.noCandidatos.masculino)).
            replace('{sinResponder.femenino}', (diagnosticoATS.sinResponder.femenino === undefined ? 0 : diagnosticoATS.sinResponder.femenino)).
            replace('{sinResponder.masculino}', (diagnosticoATS.sinResponder.masculino === undefined ? 0 : diagnosticoATS.sinResponder.masculino));
            //Estadistica del diagnostico de ATS.
            divPaginasEstadistica.innerHTML = htmlDivPaginasEstadistica

            globalContenedorReporteEvidencias.appendChild(divPaginasEstadistica);
            var divPaginasPromedio = document.createElement('div');
            divPaginasPromedio.setAttribute("class", "paginaEvidencias");
            var htmlDivPaginasPromedio = '';
            //Promedio del centro de trabaja del diagnostico de FRP o FRPEO segun aplique.
            if (diagnosticoFRP != undefined && Object.keys(diagnosticoFRP).length > 0) {
                htmlDivPaginasPromedio += htmlPromediosCategoriasFRP.replace('{nivelesRiesgo}', htmlNivelesRiesgo);

                //Categorias
                var promedioCategorias = '';
                var promedioFinalCategorias = `
                <tr>
                    <td style="background: #d1d2d4; padding: 8px 14px; text-align: left" colspan="6">Calificación final</td>
                    <td style="font-weight: bold; background: {colorHex}; color: {colorTexto};" colspan="1">{calificacion}</td>
                </tr>
                `;
                for (var x = 0; x < diagnosticoFRP.categorias.length; x++) {
                    var infoCategoria = diagnosticoFRP.categorias[x];
                    var categoria = `
                    <tr>
                        <td style="background: #fff; padding: 8px 14px; text-align: left" colspan="6">{categoria}</td>
                        <td style="background: {colorHex}; color: {colorTexto};" colspan="1">{calificacion}</td>
                    </tr>
                    `;

                    promedioCategorias += categoria.
                    replace('{categoria}', infoCategoria.descripcion).
                    replace('{calificacion}', infoCategoria.calificacion.toFixed(2)).
                    replace('{colorHex}', fn_obtenerColorNivelRiesgo(infoCategoria.nivelRiesgo)).
                    replace('{colorTexto}', fn_obtenerColorTextoNivelRiesgo(infoCategoria.nivelRiesgo));
                }

                promedioFinalCategorias = promedioFinalCategorias.
                replace('{calificacion}', diagnosticoFRP.calificacionFinal.toFixed(2)).
                replace('{colorHex}', fn_obtenerColorNivelRiesgo(diagnosticoFRP.nivelRiesgoFinal)).
                replace('{colorTexto}', fn_obtenerColorTextoNivelRiesgo(diagnosticoFRP.nivelRiesgoFinal));

                htmlDivPaginasPromedio = htmlDivPaginasPromedio.
                replace('{tituloFRP}', tituloFRP).
                replace('{promedioCategorias}', promedioCategorias).
                replace('{promedioFinalCategorias}', promedioFinalCategorias);
                //Categorias

                //Categorias/Dominios
                var promedioDominios = '';
                var promedioFinalDominios = `
                <tr>
                    <td style="padding: 8px 14px; background: #d1d2d4; font-weight: bold" colspan="4">Calificación final</td>
                    <td style="padding: 8px 14px; background: #d1d2d4;" colspan="4"></td>
                    <td style="padding: 6px; background: {colorHex}; color: {colorTexto}; font-weight: bold;" colspan="4">{calificacion}</td>
                </tr>
                `;
                for (var x = 0; x < diagnosticoFRP.categorias.length; x++) {
                    var infoCategoria = diagnosticoFRP.categorias[x];
                    var categoria = '<td style="background: #fff; padding: 8px 14px;" colspan="4" rowspan="{numDominios}">{categoria}</td>';
                    categoria = categoria.
                    replace('{numDominios}', infoCategoria.dominios.length).
                    replace('{categoria}', infoCategoria.descripcion);

                    var dominios = '';
                    for (var y = 0; y < infoCategoria.dominios.length; y++) {
                        var infoDominio = infoCategoria.dominios[y];
                        var dominio = `
                        <tr>
                            {categoria}
                            <td style="background: #fff; padding: 8px 14px;" colspan="4">{dominio}</td>
                            <td style="padding: 6px; background: {colorHex}; color: {colorTexto};" colspan="4">{calificacion}</td>
                        </tr>
                        `;

                        dominios += dominio.
                        replace('{categoria}', (y > 0) ? '' : categoria).
                        replace('{dominio}', infoDominio.descripcion).
                        replace('{calificacion}', infoDominio.calificacion.toFixed(2)).
                        replace('{colorHex}', fn_obtenerColorNivelRiesgo(infoDominio.nivelRiesgo)).
                        replace('{colorTexto}', fn_obtenerColorTextoNivelRiesgo(infoDominio.nivelRiesgo));
                    }

                    promedioDominios += dominios;
                }

                promedioFinalDominios = promedioFinalDominios.
                replace('{calificacion}', diagnosticoFRP.calificacionFinal.toFixed(2)).
                replace('{colorHex}', fn_obtenerColorNivelRiesgo(diagnosticoFRP.nivelRiesgoFinal)).
                replace('{colorTexto}', fn_obtenerColorTextoNivelRiesgo(diagnosticoFRP.nivelRiesgoFinal));

                htmlDivPaginasPromedio += htmlPromediosDominiosFRP.
                replace('{promedioDominios}', promedioDominios).
                replace('{promedioFinalDominios}', promedioFinalDominios);
                //Categorias/Dominios
            }
            //Promedio del centro de trabaja del diagnostico de FRP o FRPEO segun aplique.

            divPaginasPromedio.innerHTML = htmlDivPaginasPromedio

            globalContenedorReporteEvidencias.appendChild(divPaginasPromedio);

            var divPaginasComunicados = document.createElement('div');
            divPaginasComunicados.setAttribute("class", "paginaEvidencias");
            var htmlDivPaginasComunicados = '';

            //Politicas, Obligaciones, Reglamentos y Comunicados.
            var comunicados = '';
            for (var x = 0; x < info.comunicados.length; x++) {
                var infoComunicado = info.comunicados[x];
                var comunicado = `
                <tr>
                    <td style="background: #fff; padding: 8px 14px;" colspan="1">{nombreDocumento}</td>
                    <td style="background: #fff; padding: 8px 14px;" colspan="1">{fechaPublicacion}</td>
                    <td style="background: #fff; padding: 8px 14px;" colspan="1">{fechaVigencia}</td>
                    <td style="background: #fff; padding: 8px 14px;" colspan="1">{tipoDocumento}</td>
                    <td style="background: #fff; padding: 8px 14px;" colspan="1">{obligatorio}</td>
                    <td style="background: #fff; padding: 8px 14px;" colspan="1">{estatus}</td>
                </tr>
                `;

                comunicados += comunicado.
                replace('{nombreDocumento}', infoComunicado.nombreDocumento).
                replace('{fechaPublicacion}', infoComunicado.fechaPublicacion).
                replace('{fechaVigencia}', infoComunicado.fechaVigencia).
                replace('{tipoDocumento}', infoComunicado.tipoDocumento).
                replace('{obligatorio}', infoComunicado.obligatorio).
                replace('{estatus}', infoComunicado.estatus);
            }

            htmlDivPaginasComunicados += htmlComunicados.
            replace('{comunicados}', comunicados);
            //Politicas, Obligaciones, Reglamentos y Comunicados.
            divPaginasComunicados.innerHTML = htmlDivPaginasComunicados
            globalContenedorReporteEvidencias.appendChild(divPaginasComunicados);

            //Agrupacion por Segmento, Area y Puesto.
            var trabajadoresAgrupados = '';
            for (var x = 0; x < info.trabajadoresAgrupados.length; x++) {
                var grupo = info.trabajadoresAgrupados[x];
                var divPaginasGrupo = document.createElement('div');
                divPaginasGrupo.setAttribute("class", "paginaEvidencias");
                var htmlDivPaginasGrupo = '';
                //Informacion de la agrupacion (Segmento, Area y Puesto).
                htmlDivPaginasGrupo += htmlAgrupacionTrabajadores.
                replace('{segmento}', fn_obtenerValor(grupo.segmento)).
                replace('{area}', fn_obtenerValor(grupo.area)).
                replace('{puesto}', fn_obtenerValor(grupo.puesto));
                //Informacion de la agrupacion (Segmento, Area y Puesto).

                //Total de trabajadores activos y evaluados de la agrupacion.
                htmlDivPaginasGrupo = htmlDivPaginasGrupo.
                replace('{totalTrabajadores.activos}', grupo.totalTrabajadores.activos).
                replace('{totalTrabajadores.evaluados}', grupo.totalTrabajadores.evaluados);
                //Total de trabajadores activos y evaluados de la agrupacion.
                divPaginasGrupo.innerHTML = htmlDivPaginasGrupo

                globalContenedorReporteEvidencias.appendChild(divPaginasGrupo);

                //Informacion del trabajador.
                for (var y = 0; y < grupo.trabajadores.length; y++) {
                    var divPaginasInfoTrabajador = document.createElement('div');
                    divPaginasInfoTrabajador.setAttribute("class", "paginaEvidencias");
                    var htmlDivPaginasInfoTrabajador = '';

                    var trabajador = grupo.trabajadores[y];
                    //Datos personales.
                    htmlDivPaginasInfoTrabajador += htmlDatosTrabajador.
                    replace('{datosPersonales.nombre}', trabajador.datosPersonales.nombre).
                    replace('{datosPersonales.edad}', trabajador.datosPersonales.edad).
                    replace('{datosPersonales.noTrabajador}', trabajador.datosPersonales.noTrabajador).
                    replace('{datosPersonales.genero}', trabajador.datosPersonales.genero).
                    replace('{datosPersonales.correo}', fn_obtenerValor(trabajador.datosPersonales.correo)).
                    replace('{datosPersonales.estadoCivil}', fn_obtenerValor(trabajador.datosPersonales.estadoCivil)).
                    replace('{datosPersonales.nivelEstudios}', fn_obtenerValor(trabajador.datosPersonales.nivelEstudios));
                    //Datos personales.

                    //Datos laborales.
                    htmlDivPaginasInfoTrabajador = htmlDivPaginasInfoTrabajador.
                    replace('{datosLaborales.segmento}', fn_obtenerValor(trabajador.datosLaborales.segmento)).
                    replace('{datosLaborales.area}', fn_obtenerValor(trabajador.datosLaborales.area)).
                    replace('{datosLaborales.puesto}', fn_obtenerValor(trabajador.datosLaborales.puesto)).
                    replace('{datosLaborales.tipoPuesto}', trabajador.datosLaborales.tipoPuesto).
                    replace('{datosLaborales.tipoContratacion}', trabajador.datosLaborales.tipoContratacion).
                    replace('{datosLaborales.tipoPersonal}', trabajador.datosLaborales.tipoPersonal).
                    replace('{datosLaborales.tipoJornada}', trabajador.datosLaborales.tipoJornada).
                    replace('{datosLaborales.rotacionTurno}', trabajador.datosLaborales.rotacionTurno).
                    replace('{datosLaborales.tiempoPuesto}', trabajador.datosLaborales.tiempoPuesto).
                    replace('{datosLaborales.tiempoExperiencia}', trabajador.datosLaborales.tiempoExperiencia);
                    //Datos laborales.

                    //Informacion del aviso de privacidad.
                    htmlDivPaginasInfoTrabajador += htmlAccesoPlataforma.
                    replace('{avisoPrivacidad}', fn_obtenerValor(trabajador.avisoPrivacidad));
                    //Informacion del aviso de privacidad.

                    //Informacion del acceso a la plataforma.
                    htmlDivPaginasInfoTrabajador = htmlDivPaginasInfoTrabajador.
                    replace('{accesoPlataforma.fechaCambioCredenciales}', fn_obtenerValor(trabajador.accesoPlataforma.fechaCambioCredenciales)).
                    replace('{accesoPlataforma.fechaPrimerIngreso}', fn_obtenerValor(trabajador.accesoPlataforma.fechaPrimerIngreso)).
                    replace('{accesoPlataforma.fechaUltimoIngreso}', fn_obtenerValor(trabajador.accesoPlataforma.fechaUltimoIngreso));
                    //Informacion del acceso a la plataforma.

                    var diagnosticoTrabajadorATS = '';
                    var diagnosticoTrabajadorFRP = '';
                    var diagnosticoTrabajadorFRPEO = '';
                    var cuestionariosTrabajador = '';
                    var diagnosticosTrabajadorATS = '';
                    var categoriasFRP = '';
                    var diagnosticosTrabajadorFRP = '';

                    if (trabajador.ciclosEvaluacion !== undefined && trabajador.ciclosEvaluacion.length > 0) {
                        var numeroCategorias = 0;

                        for (var z = 0; z < trabajador.ciclosEvaluacion.length; z++) {
                            var infoCiclo = trabajador.ciclosEvaluacion[z];

                            for (var xa = 0; xa < infoCiclo.guias.length; xa++) {
                                var infoGuia = infoCiclo.guias[xa];

                                if (infoGuia.idGuia > 1) {
                                    var categorias = infoGuia.diagnostico.categorias;

                                    for (var xb = 0; xb < categorias.length; xb++) {
                                        var categoria = categorias[xb];
                                        var categoriaFRP = '<th style="padding: 8px 14px; font-weight: bold" colspan="1">{categoria}</th>';

                                        if (categoriasFRP.indexOf(categoria.descripcion) < 0) {
                                            numeroCategorias++;
                                            categoriasFRP += categoriaFRP.
                                            replace('{categoria}', categoria.descripcion);
                                        }
                                    }
                                }
                            }
                        }

                        for (var z = 0; z < trabajador.ciclosEvaluacion.length; z++) {
                            var infoCiclo = trabajador.ciclosEvaluacion[z];

                            for (var xa = 0; xa < infoCiclo.guias.length; xa++) {
                                var infoGuia = infoCiclo.guias[xa];
                                var filaCuestionarioTrabajador = `
                                <tr>
                                    <td style="background: #fff; padding: 8px 14px;" colspan="1">{cicloEvaluacion}</td>
                                    <td style="background: #fff; padding: 8px 14px;" colspan="1">{descripcionAbrev}</td>
                                    <td style="background: #fff; padding: 8px 14px;" colspan="1">{fechaEnvio}</td>
                                    <td style="background: #fff; padding: 8px 14px;" colspan="1">{fechaResolucion}</td>
                                    <td style="background: #fff; padding: 8px 14px;" colspan="1">{urlEvidencia}</td>
                                    <td style="background: #fff; padding: 8px 14px;" colspan="1">{estatus}</td>
                                </tr>
                                `;
                                var filaDiagnosticoTrabajadorATS = `
                                <tr>
                                    <td style="background: #fff; padding: 8px 14px;" colspan="1">{cicloEvaluacion}</td>
                                    <td style="background: #fff; padding: 8px 14px;" colspan="1">{estatus}</td>
                                    <td style="background: {colorHex}; color: {colorTexto}; padding: 8px 14px;" colspan="1">{resultado}</td>
                                </tr>
                                `;
                                var filaDiagnosticoTrabajadorFRP = `
                                <tr>
                                    <td style="background: #fff; padding: 8px 14px;" colspan="1">{cicloEvaluacion}</td>
                                    <td style="background: #fff; padding: 8px 14px;" colspan="1">{estatus}</td>
                                    {resultadosCategorias}
                                </tr>
                                `;

                                if (infoCiclo.estatus.toString().toUpperCase() == 'ACTIVO') {
                                    switch (infoGuia.idGuia) {
                                        case 1:
                                            diagnosticoTrabajadorATS = infoGuia.diagnostico.resultado;
                                            break;
                                        case 2:
                                            diagnosticoTrabajadorFRP = infoGuia.diagnostico.nivelRiesgoFinal;
                                            break;
                                        case 3:
                                            diagnosticoTrabajadorFRPEO = infoGuia.diagnostico.nivelRiesgoFinal;
                                            break;
                                    }
                                }

                                switch (infoGuia.idGuia) {
                                    case 1:
                                        diagnosticosTrabajadorATS += filaDiagnosticoTrabajadorATS.
                                        replace('{cicloEvaluacion}', infoCiclo.cicloEvaluacion).
                                        replace('{estatus}', infoCiclo.estatus).
                                        replace('{colorHex}', fn_obtenerColorNivelRiesgo(infoGuia.diagnostico.resultado)).
                                        replace('{colorTexto}', fn_obtenerColorTextoNivelRiesgo(infoGuia.diagnostico.resultado)).
                                        replace('{resultado}', fn_obtenerValor(infoGuia.diagnostico.resultado));
                                        break;
                                    case 2:
                                    case 3:
                                        var resultadosCategorias = '';
                                        for (var xb = 0; xb < infoGuia.diagnostico.categorias.length; xb++) {
                                            var infoCategoria = infoGuia.diagnostico.categorias[xb];
                                            var resultadoCategoria = '<td style="background: {colorHex}; color: {colorTexto}; padding: 8px 14px;" colspan="1">{resultadoCategoria}</td>';

                                            resultadosCategorias += resultadoCategoria.
                                            replace('{colorHex}', fn_obtenerColorNivelRiesgo(infoCategoria.nivelRiesgo)).
                                            replace('{colorTexto}', fn_obtenerColorTextoNivelRiesgo(infoCategoria.nivelRiesgo)).
                                            replace('{resultadoCategoria}', fn_obtenerValor(infoCategoria.calificacion != undefined ? infoCategoria.calificacion.toFixed(2) : ''));
                                        }

                                        if (infoGuia.diagnostico.categorias.length < numeroCategorias) {
                                            resultadosCategorias += '<td style="background: #fff; padding: 8px 14px;" colspan="1">-</td>';
                                        }

                                        diagnosticosTrabajadorFRP += filaDiagnosticoTrabajadorFRP.
                                        replace('{cicloEvaluacion}', infoCiclo.cicloEvaluacion).
                                        replace('{estatus}', infoCiclo.estatus).
                                        replace('{resultadosCategorias}', resultadosCategorias);
                                        break;
                                }

                                cuestionariosTrabajador += filaCuestionarioTrabajador.
                                replace('{cicloEvaluacion}', infoCiclo.cicloEvaluacion).
                                replace('{descripcionAbrev}', infoGuia.descripcionAbrev).
                                replace('{fechaEnvio}', infoGuia.fechaEnvio).
                                replace('{fechaResolucion}', infoGuia.fechaResolucion).
                                replace('{urlEvidencia}', infoGuia.urlEvidencia).
                                replace('{estatus}', infoCiclo.estatus);
                            }
                        }
                    }

                    //Informacion del diagnostico de ATS y FRP o FRPEO segun aplique.
                    htmlDivPaginasInfoTrabajador += htmlDiagnosticoGeneralTrabajador.
                    replace('{nivelesRiesgo}', htmlNivelesRiesgo).
                    replace('{colorHexATS}', fn_obtenerColorNivelRiesgo(diagnosticoTrabajadorATS)).
                    replace('{colorTextoATS}', fn_obtenerColorTextoNivelRiesgo(diagnosticoTrabajadorATS)).
                    replace('{diagnosticoTrabajadorATS}', (diagnosticoTrabajadorATS == '' ? 'N/A' : fn_obtenerValor(diagnosticoTrabajadorATS))).
                    replace('{colorHexFRP}', fn_obtenerColorNivelRiesgo(diagnosticoTrabajadorFRP)).
                    replace('{colorTextoFRP}', fn_obtenerColorTextoNivelRiesgo(diagnosticoTrabajadorFRP)).
                    replace('{diagnosticoTrabajadorFRP}', (diagnosticoTrabajadorFRP == '' ? 'N/A' : fn_obtenerValor(diagnosticoTrabajadorFRP))).
                    replace('{colorHexFRPEO}', fn_obtenerColorNivelRiesgo(diagnosticoTrabajadorFRPEO)).
                    replace('{colorTextoFRPEO}', fn_obtenerColorTextoNivelRiesgo(diagnosticoTrabajadorFRPEO)).
                    replace('{diagnosticoTrabajadorFRPEO}', (diagnosticoTrabajadorFRPEO == '' ? 'N/A' : fn_obtenerValor(diagnosticoTrabajadorFRPEO)));
                    //Informacion del diagnostico de ATS y FRP o FRPEO segun aplique.

                    divPaginasInfoTrabajador.innerHTML = htmlDivPaginasInfoTrabajador

                    globalContenedorReporteEvidencias.appendChild(divPaginasInfoTrabajador);

                    var divPaginasDenuncia = document.createElement('div');
                    divPaginasDenuncia.setAttribute("class", "paginaEvidencias");
                    var htmlDivPaginasDenuncia = '';
                    //Informacion de las quejas y denuncias del trabajador.
                    var quejasDenuncias = '';
                    if (trabajador.quejasDenuncias !== undefined && trabajador.quejasDenuncias.length > 0) {
                        for (var z = 0; z < trabajador.quejasDenuncias.length; z++) {
                            var infoQuejaDenuncia = trabajador.quejasDenuncias[z];
                            var quejaDenuncia = `
                            <tr>
                                <td style="background: #fff; padding: 8px 14px;" colspan="1">{tipo}</td>
                                <td style="background: #fff; padding: 8px 14px;" colspan="1">{clasificacion}</td>
                                <td style="background: #fff; padding: 8px 14px;" colspan="1">{fechaAlta}</td>
                                <td style="background: #fff; padding: 8px 14px;" colspan="1">{estatus}</td>
                            </tr>
                            `;

                            quejasDenuncias += quejaDenuncia.
                            replace('{tipo}', infoQuejaDenuncia.tipo).
                            replace('{clasificacion}', infoQuejaDenuncia.clasificacion).
                            replace('{fechaAlta}', infoQuejaDenuncia.fechaAlta).
                            replace('{estatus}', infoQuejaDenuncia.estatus);
                        }
                    } else {
                        quejasDenuncias = `
                        <tr>
                            <td style="background: #fff; padding: 8px 14px;" colspan="1">-</td>
                            <td style="background: #fff; padding: 8px 14px;" colspan="1">-</td>
                            <td style="background: #fff; padding: 8px 14px;" colspan="1">-</td>
                            <td style="background: #fff; padding: 8px 14px;" colspan="1">-</td>
                        </tr>
                        `;
                    }

                    htmlDivPaginasDenuncia += htmlQuejasDenunciasTrabajador.
                    replace('{quejasDenuncias}', quejasDenuncias);
                    divPaginasDenuncia.innerHTML = htmlDivPaginasDenuncia
                    globalContenedorReporteEvidencias.appendChild(divPaginasDenuncia);
                    //Informacion de las quejas y denuncias del trabajador.

                    //Informacion de los comunicados que recibio el trabajador.
                    var divPaginasComCues = document.createElement('div');
                    divPaginasComCues.setAttribute("class", "paginaEvidencias");
                    var htmlDivPaginasComCues = '';
                    var comunicados = '';
                    for (var z = 0; z < trabajador.comunicados.length; z++) {
                        var infoComunicado = trabajador.comunicados[z];
                        var comunicado = `
                        <tr>
                            <td style="background: #fff; padding: 8px 14px;" colspan="1">{nombreDocumento}</td>
                            <td style="background: #fff; padding: 8px 14px;" colspan="1">{tipoDocumento}</td>
                            <td style="background: #fff; padding: 8px 14px;" colspan="1">{fechaRevision}</td>
                            <td style="background: #fff; padding: 8px 14px;" colspan="1">{obligatorio}</td>
                        </tr>
                        `;

                        comunicados += comunicado.
                        replace('{nombreDocumento}', infoComunicado.nombreDocumento).
                        replace('{tipoDocumento}', infoComunicado.tipoDocumento).
                        replace('{fechaRevision}', fn_obtenerValor(infoComunicado.fechaRevision)).
                        replace('{obligatorio}', infoComunicado.obligatorio);
                    }
                    if (comunicados != '') {
                        htmlDivPaginasComCues = htmlComunicadosTrabajador.
                        replace('{comunicados}', comunicados);
                        //Informacion de los comunicados que recibio el trabajador.
                    }


                    //Información de los cuestionarios del trabajador.
                    if (cuestionariosTrabajador != '') {
                        htmlDivPaginasComCues = htmlDivPaginasComCues.
                        replace('{cuestionariosTrabajador}', cuestionariosTrabajador);
                    }
                    divPaginasComCues.innerHTML = htmlDivPaginasComCues
                    globalContenedorReporteEvidencias.appendChild(divPaginasComCues);
                    //Información de los cuestionarios del trabajador.

                    //Informacion del diagnostico de ATS por ciclo.
                    var divPaginasDiagnostico = document.createElement('div');
                    divPaginasDiagnostico.setAttribute("class", "paginaEvidencias");
                    var htmlDivPaginasDiagnostico = '';
                    if (diagnosticosTrabajadorATS != '') {
                        htmlDivPaginasDiagnostico += htmlDiagnosticosTrabajadorATS.
                        replace('{nivelesRiesgo}', htmlNivelesRiesgo).
                        replace('{diagnosticosTrabajadorATS}', diagnosticosTrabajadorATS);
                    }
                    //Informacion del diagnostico de ATS por ciclo.

                    //Informacion del diagnostico de ATS por ciclo.
                    if (diagnosticosTrabajadorFRP != '') {
                        htmlDivPaginasDiagnostico += htmlDiagnosticosTrabajadorFRP.
                        replace('{categoriasFRP}', categoriasFRP).
                        replace('{diagnosticosTrabajadorFRP}', diagnosticosTrabajadorFRP);
                    }
                    divPaginasDiagnostico.innerHTML = htmlDivPaginasDiagnostico
                    globalContenedorReporteEvidencias.appendChild(divPaginasDiagnostico);
                    //Informacion del diagnostico de ATS por ciclo.

                    //Informacion del plan de accion del trabajador.
                    var divPaginasPlanAccion = document.createElement('div');
                    divPaginasPlanAccion.setAttribute("class", "paginaEvidencias");
                    var htmlDivPaginasPlanAccion = '';
                    if (trabajador.planAccion.length > 0) {
                        var planesAccion = '';
                        var division = 1
                        for (var z = 0; z < trabajador.planAccion.length; z++) {
                            var planAccion = trabajador.planAccion[z];

                            planesAccion += htmlPlanAccionTrabajador.
                            replace('{cicloEvaluacion}', planAccion.cicloEvaluacion).
                            replace('{codigoPlan}', planAccion.codigoPlan).
                            replace('{nivel}', planAccion.nivel).
                            replace('{accion}', planAccion.accion).
                            replace('{tipoAsignacion}', planAccion.tipoAsignacion).
                            replace('{fechaEvento}', planAccion.fechaEvento).
                            replace('{fechaInvitacion}', planAccion.fechaInvitacion).
                            replace('{fechaConfirmacion}', planAccion.fechaConfirmacion).
                            replace('{clasificacion}', planAccion.clasificacion).
                            replace('{nivelRiesgo}', planAccion.nivelRiesgo).
                            replace('{colorHex}', fn_obtenerColorNivelRiesgo(planAccion.nivelRiesgo)).
                            replace('{colorTexto}', fn_obtenerColorTextoNivelRiesgo(planAccion.nivelRiesgo)).
                            replace('{urlEvidencia}', planAccion.urlEvidencia).
                            replace('{origen}', planAccion.origen);
                            if (division < trabajador.planAccion.length && z == division) {
                                division += 2;
                                planesAccion += htmlPageBreak;
                            }


                        }

                        htmlDivPaginasPlanAccion += planesAccion;
                    }
                    if (htmlDivPaginasPlanAccion != '') {
                        divPaginasPlanAccion.innerHTML = htmlDivPaginasPlanAccion
                        globalContenedorReporteEvidencias.appendChild(divPaginasPlanAccion);
                    }

                    //Informacion del plan de accion del trabajador.

                    //Informacion de los eventos de prevencion/promover.
                    var divPaginasPrevencion = document.createElement('div');
                    divPaginasPrevencion.setAttribute("class", "paginaEvidencias");
                    var htmlDivPaginasPrevencion = '';
                    if (trabajador.prevencionPromover.length > 0) {
                        var eventosPrevencionPromover = '';
                        var division = 1
                        for (var z = 0; z < trabajador.prevencionPromover.length; z++) {
                            var prevencionPromover = trabajador.prevencionPromover[z];

                            eventosPrevencionPromover += htmlPrevencionPromoverTrbajador.
                            replace('{tipoAccion}', prevencionPromover.tipoAccion).
                            replace('{tipoEvento}', prevencionPromover.tipoEvento).
                            replace('{nombre}', prevencionPromover.nombre).
                            replace('{tipoFormato}', prevencionPromover.tipoFormato).
                            replace('{inicio}', prevencionPromover.inicio).
                            replace('{vigencia}', prevencionPromover.vigencia).
                            replace('{planPreventivo}', prevencionPromover.planPreventivo).
                            replace('{tipoAsignacion}', prevencionPromover.tipoAsignacion).
                            replace('{clasificacion}', prevencionPromover.clasificacion).
                            replace('{fechaInvitacion}', prevencionPromover.fechaInvitacion).
                            replace('{fechaConfirmacion}', prevencionPromover.fechaConfirmacion).
                            replace('{urlEvidencia}', prevencionPromover.urlEvidencia);
                            if (division < trabajador.prevencionPromover.length && z == division) {
                                division += 2;
                                eventosPrevencionPromover += htmlPageBreak;
                            }
                        }
                        htmlDivPaginasPrevencion += htmlTituloPrevencionPromover + eventosPrevencionPromover
                        //trabajadoresAgrupados += htmlTituloPrevencionPromover + eventosPrevencionPromover;
                    }

                    if (htmlDivPaginasPrevencion != '') {
                        divPaginasPrevencion.innerHTML = htmlDivPaginasPrevencion
                        globalContenedorReporteEvidencias.appendChild(divPaginasPrevencion);
                    }

                    //Informacion de los eventos de prevencion/promover.
                }
                //Informacion del trabajador.
            }

        });
    }

    // globalContenedorReporteEvidencias.innerHTML = htmlReporteEvidencias;
}

/**
* Si el valor es indefinido, nulo o vacio, retorna un guion, en caso contrario el valor.
*/
function fn_obtenerValor(valor) {
    if (valor === undefined || valor == null || valor.toString().trim() == '') {
        valor = '-';
    }

    return valor;
}

/**
* Obtiener el color hexadecimal del nivel de riesgo.
*/
function fn_obtenerColorNivelRiesgo(nivelRiesgo) {
    var coloresNivelesRiesgoHex = {
        positivo: '#FF0000',
        negativo: '#6BF56E',
        muy_alto: '#FF0000',
        alto: '#FCC000',
        medio: '#E5E501',
        bajo: '#6BF56E',
        nulo: '#9BE5F7'
    }

    nivelRiesgo = fn_obtenerValor(nivelRiesgo);
    nivelRiesgo = generarIdentificadorValido(nivelRiesgo).toLowerCase();

    var colorHex = coloresNivelesRiesgoHex[nivelRiesgo];

    return colorHex === undefined ? '#fff' : colorHex;
}

/**
* Obtiener el color del texto por nivel de riesgo.
*/
function fn_obtenerColorTextoNivelRiesgo(nivelRiesgo) {
    var coloresNivelesRiesgoHex = {
        positivo: '#FFF',
        muy_alto: '#FFF'
    }

    nivelRiesgo = fn_obtenerValor(nivelRiesgo);
    nivelRiesgo = generarIdentificadorValido(nivelRiesgo).toLowerCase();

    var colorHex = coloresNivelesRiesgoHex[nivelRiesgo];

    return colorHex === undefined ? '#000' : colorHex;
}
/******************************************************************************************************************************
Reporte de evidencias
*******************************************************************************************************************************/
function tabTipoReporte(tipoReporte) {
    generaNuevaConsultaReporte();
    if (tipoReporte == '1') {
        globalTipoReporte.value = 1
        document.getElementById('btnReporteEjecutivo').style.display = 'block';
        document.getElementById('btnReporteEvidencias').style.display = 'none';
        globalExcelResumenEjecutivo.style.display = 'block';
    } else {
        globalTipoReporte.value = 2
        document.getElementById('btnReporteEvidencias').style.display = 'block';
        document.getElementById('btnReporteEjecutivo').style.display = 'none';
        globalExcelResumenEjecutivo.style.display = 'none';
    }
}

/*Objeto con funciones onchage por campo.*/
var carpetaOnChange = {
    empresa: function () {
        doAjax.filtroSubempresa();

        limpiarCombos(globalDdlCicloEvaluacion.id);
        globalDdlAlcance.value = 0;
    },
    subempresa: function () {
        doAjax.filtoCentroDeTrabajo();

        limpiarCombos(globalDdlCicloEvaluacion.id);
        globalDdlAlcance.value = 0;
    },
    centroDeTrabajo: function () {
        limpiarCombos(globalDdlCicloEvaluacion.id);
        globalDdlAlcance.value = 0;

        obtenerCiclosEvaluacionCarpetaDigital();
    },
    cicloEvaluacion: function () {
        obtenerCatAlcanceCarpetaDigital();

        globalDdlAlcance.value = 0;
    }
}