

//--------------------------
// Gráficas Iniciales Vacias
//--------------------------
function obtenerInfoGraficaCriteriosNoCompatibilidadVacia() {
    var data1 = google.visualization.arrayToDataTable([[' No Satisfactorios', '%'],
                                                        ['', 100],
                                                        ['', 0],
                                                        ['', 0],
                                                        ['', 0],
                                                        ['', 0],
                                                        ['', 0],
                                                        ['', 0],
                                                        ['', 0],
                                                        ['', 0],
                                                        ['', 0],
                                                        ['', 0],
                                                        ['', 0]]);
    // options permite dar formato a la gráfica.
    var options = {
        title: 'dd/mm/aaaa - dd/mm/aaaa',
        //vAxis: {viewWindowMode: "explicit", viewWindow:{ min: 0.5 }},
        whidth: 400,
        heigth: 240,
        is3D: true,
        colors: ['#ffffff', '#ffffff', '#ffffff'],
        pieSliceText: 'label',
        slices: {
            4: { offset: 0.2 },
            12: { offset: 0.3 },
            14: { offset: 0.4 },
            15: { offset: 0.5 },
        },
        legend: {
            position: 'bottom'
        }
    };
    var chart = new google.visualization.BarChart(document.getElementById('GrCriteriosNoComatibiladad'));
    chart.draw(data1, options);
    google.visualization.events.addListener(chart, 'ready', function () {
    });

}
function obtenerInfoGraficaResultadosVacia() {
    var data1 = google.visualization.arrayToDataTable([['Compatible', '%'],
                                                       ['', 100],
                                                       ['', 0],
                                                       ['', 0]]);
    // options permite dar formato a la gráfica.
    var options = {
        title: 'dd/mm/aaaa - dd/mm/aaaa',
        whidth: 400,
        heigth: 240,
        vAxis: { viewWindowMode: "explicit", viewWindow: { min: 0.5 } },
        is3D: true,
        colors: ['#ffffff', '#ffffff', '#ffffff'],
        pieSliceText: 'label',
        slices: {
            4: { offset: 0.2 },
            12: { offset: 0.3 },
            14: { offset: 0.4 },
            15: { offset: 0.5 },
        },
        legend: {
            position: 'bottom'
        }
    };
    var chart = new google.visualization.BarChart(document.getElementById('GrResultados'));
    chart.draw(data1, options);
    google.visualization.events.addListener(chart, 'ready', function () {
    });
}


function getHijos(node) {
    if (typeof node.nodes === "undefined") return [];
    var hijos = node.nodes;
    node.nodes.forEach(function (n) {
        hijos = hijos.concat(getHijos(n));
    });
    return hijos;
}

/*---------------------------------
Obtiene los datos para el ábol  .
---------------------------------*/
function obtenerInfoArbol() {
    var nivel = 0;
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
            $("#gifCocaCola").show();
        },
        url: 'Servicios/ServiceReporteEvalMedicaCandidatos.asmx/TablaPiramide',
        dataType: 'json',
        data: JSON.stringify({}),
        success: function (datos) {
            if (datos.d != "") {

                var jString = JSON.stringify(datos.d);
                // Se elimina la primera y última doble comilla con la función 'substr'.
                jString = jString.substr(1);
                jString = jString.substr(0, jString.length - 1);
                //'eval' convierte el jString en arreglo 'arr' para poder ser interpretado por el treeview.
                var arr = eval('(' + jString + ')');

                var checkableTree = $('#tree').treeview({
                    data: arr,
                    showIcon: true,
                    showCheckbox: true,
                    multiSelect: true

                });

                $('#tree').on('nodeChecked', function (event, data) {

                    var parent, dummy = data, hijosArbol, hijos = [], checked, unidadNegocio="";

                    while ((parent = $('#tree').treeview('getParent', dummy.nodeId))["nodeId"] != undefined) {
                        dummy = parent;
                        $('#tree').treeview('checkNode', [dummy.nodeId, { silent: true }]);
                    }

                    hijosArbol = getHijos(data);
                    if (hijosArbol.length > 0) {
                        $(hijosArbol).each(function () {
                            //Aqui se chequean los hijos del nodo seleccionado
                            $('#tree').treeview('checkNode', [this.nodeId, { silent: true }]);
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

                    document.getElementById("hfvaloresArbol").value = '';
                    document.getElementById("hfvaloresArbol").value = hijos.toString();

                    unidadNegocio = document.getElementById("hfvaloresArbol").value;

                    ConsultasPorGenero(unidadNegocio);
                    GraficaResultados(unidadNegocio);

                });

                $('#tree').on('nodeUnchecked', function (event, node) {
                    var children, chekedHijos = [], hijosSeleccionados = "";
                    document.getElementById("hfvaloresArbol").value = '';
                    var unidadesDeNegocio = "";
                    children = getHijos(node);
                    document.getElementById("lblFemeninoCandidatosResultados").innerHTML = 0;
                    document.getElementById("lblMasculinoCandidatosResultados").innerHTML = 0;
                    document.getElementById("lblFemeninoCandidatosNoCompatibilidad").innerHTML = 0;
                    document.getElementById("lblMasculinoCandidatosNoCompatibilidad").innerHTML = 0;

                    $(children).each(function () {
                        $('#tree').treeview('uncheckNode', [this.nodeId, { silent: true }]);
                        //Aqui se obtienen los valores del arbol
                    })

                    var checked = $('#tree').treeview('getChecked');

                    for (var i = 0; i < checked.length; i++) {
                        if (checked[i].tags != undefined) {
                            var hijosTieneMasHijos = getHijos(checked[i]);
                            if (hijosTieneMasHijos.length == 0) {
                                chekedHijos.push(checked[i].tags)
                            }
                        }
                    }

                    document.getElementById("hfvaloresArbol").value = chekedHijos;

                    unidadesDeNegocio = document.getElementById("hfvaloresArbol").value;

                    if (unidadesDeNegocio == "") {
                        arbolVacio();
                    } else {
                        arbolVacio();
                        ConsultasPorGenero(unidadesDeNegocio);
                        GraficaResultados(unidadesDeNegocio);
                    }

                });
            }
            else {
                muestraMensajeGeneral("Lo sentimos, el usuario no cuenta con privilegios disponibles.");

            }
        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.");
        }, complete: function (data) {
            $("#gifCocaCola").hide();
        }
    });
}

function arbolVacio() {
    document.getElementById("lblFemeninoCandidatosResultados").innerHTML = 0;
    document.getElementById("lblMasculinoCandidatosResultados").innerHTML = 0;
    document.getElementById("lblFemeninoCandidatosNoCompatibilidad").innerHTML = 0;
    document.getElementById("lblMasculinoCandidatosNoCompatibilidad").innerHTML = 0;
    document.getElementById("GrResultados").style.display = 'none';
    document.getElementById("GrCriteriosNoComatibiladad").style.display = 'none';
    document.getElementById("ImgGraficaResultados").style.display = 'block';
    document.getElementById("imgGraficaCriteriosCandidatos").style.display = 'block';
    //obtenerInfoGraficaResultadosVacia();
    //obtenerInfoGraficaCriteriosNoCompatibilidadVacia();
}

/*-----------------------------------------------
Cuenta de GENEROS para pintarse en labels.
-------------------------------------------------*/
function ConsultasPorGenero(unidadNegocio) {
    document.getElementById("lblFemeninoCandidatosResultados").innerHTML = 0;
    document.getElementById("lblMasculinoCandidatosResultados").innerHTML = 0;
    document.getElementById("lblFemeninoCandidatosNoCompatibilidad").innerHTML = 0;
    document.getElementById("lblMasculinoCandidatosNoCompatibilidad").innerHTML = 0;
    $("#lblMasculinoCandidatosResultados").prop('readonly', true);
    $("#lblMasculinoCandidatosNoCompatibilidad").prop('readonly', true);
    $("#lblFemeninoCandidatosResultados").prop('readonly', true);
    $("#lblFemeninoCandidatosNoCompatibilidad").prop('readonly', true);
    var parametros = [];
    var txtFechaInicio = $("#dateTimePickerRangeEvaluacionMC").val();
    var txtFechaFin = $("#dateTimePickerRangeEvaluacionMC").val();
    var ddlGenero = $("#ddlGenero").val();
    txtFechaInicio = txtFechaInicio.substr(0, txtFechaInicio.length - 13);
    txtFechaFin = txtFechaFin.substr(13);
    if (txtFechaInicio == "") {
        muestraMensajeGeneral("La fecha de inicio para el reporte es obligatoria.");
    } else if (txtFechaFin == "") {
        muestraMensajeGeneralSinBoton("La fecha de fin para el reporte es obligatoria.");
    } else if (ddlGenero == "") {
        muestraMensajeGeneralSinBoton("El género es obligatorio.");
    }
    else {
        parametros[0] = $("#ddlGenero").val();
        parametros[1] = $("#dateTimePickerRangeEvaluacionMC").val();
        parametros[2] = unidadNegocio;
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
                $("#gifCocaCola").show();
            },
            url: 'Servicios/ServiceReporteEvalMedicaCandidatos.asmx/ObtenerCuentaPorGenero',
            dataType: 'json',
            data: JSON.stringify({ parametros: parametros }),
            success: function (data) {
                
                if (data.d.length > 0) {
                    data.d.forEach(function (element) {
                        if (element.DescGenero == "MASCULINO") {
                            document.getElementById("lblMasculinoCandidatosResultados").textContent = element.IdGenero;
                            document.getElementById("lblMasculinoCandidatosNoCompatibilidad").textContent = element.IdGenero;
                        }
                        else {
                            document.getElementById("lblFemeninoCandidatosResultados").textContent = element.IdGenero;
                            document.getElementById("lblFemeninoCandidatosNoCompatibilidad").textContent = element.IdGenero;
                        }
                    });
                } else {
                    document.getElementById("lblMasculinoCandidatosResultados").textContent =0;
                    document.getElementById("lblMasculinoCandidatosNoCompatibilidad").textContent = 0;
                    document.getElementById("lblFemeninoCandidatosResultados").textContent = 0;
                    document.getElementById("lblFemeninoCandidatosNoCompatibilidad").textContent = 0;
                }
                //iterarLista(JSON.stringify(data));
            },
            error: function (err) {
                muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.");
            }, complete: function (data) {
                $("#gifCocaCola").hide();
            }

        });
    }
}

function iterarLista(data) {

    var datajson = JSON.parse(data);
    var length = Object.keys(datajson.d).length;
    for (var i = 0; i < length; i++) {
        var generos = datajson.d[i];
        $("#lblMasculinoCandidatosResultados").prop('readonly', true);
        document.getElementById("lblMasculinoCandidatosResultados").textContent = generos.Masculino;
        $("#lblFemeninoCandidatosResultados").prop('readonly', true);
        document.getElementById("lblFemeninoCandidatosResultados").textContent = generos.Femenino;
        $("#lblMasculinoCandidatosNoCompatibilidad").prop('readonly', true);
        document.getElementById("lblMasculinoCandidatosNoCompatibilidad").textContent = generos.Masculino;
        $("#lblFemeninoCandidatosNoCompatibilidad").prop('readonly', true);
        document.getElementById("lblFemeninoCandidatosNoCompatibilidad").textContent = generos.Femenino;
    }
}


/*-----------------------------------------------
    Funciones para armar gráficas.
-------------------------------------------------*/
function GraficaResultados(unidadNegocio) {
    document.getElementById("GrResultados").style.display = 'block';
    document.getElementById("GrCriteriosNoComatibiladad").style.display = 'block';
    document.getElementById("imgGraficaCriteriosCandidatos").style.display = 'none';
    document.getElementById("ImgGraficaResultados").style.display = 'none';
    $("#arrayResultados").val('');
    $("#imagenesGraficas").empty();
    var parametros = [];
    var txtFechaInicio = $("#dateTimePickerRangeEvaluacionMC").val();
    var txtFechaFin = $("#dateTimePickerRangeEvaluacionMC").val();
    var ddlGenero = $("#ddlGenero").val();
    txtFechaInicio = txtFechaInicio.substr(0, txtFechaInicio.length - 13);
    txtFechaFin = txtFechaFin.substr(13);
    if (txtFechaInicio == "") {
        muestraMensajeGeneral("La fecha de inicio para el reporte es obligatoria.");
    } else if (txtFechaFin == "") {
        muestraMensajeGeneralSinBoton("La fecha de fin para el reporte es obligatoria.");
    } else if (ddlGenero == "") {
        muestraMensajeGeneralSinBoton("El genero es obligatorio.");
    }
    else {
        parametros[0] = $("#ddlGenero").val();
        parametros[1] = $("#dateTimePickerRangeEvaluacionMC").val();
        parametros[2] = unidadNegocio;

        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
                $("#gifCocaCola").show();
            },
            url: 'Servicios/ServiceReporteEvalMedicaCandidatos.asmx/TablaGraficaResultadosSegmt',
            dataType: 'json',
            data: JSON.stringify({ parametros: parametros }),
            success: function (data) {
                if (data.d.length > 0) {

                    var jString = JSON.stringify(data.d);

                    // Se elimina la primera y última doble comilla con la función 'substr'.
                    jString = jString.substr(1);
                    jString = jString.substr(0, jString.length - 1);

                    //'eval' convierte el jString en arreglo 'arr' para poder ser interpretado por el google visualizator.
                    var arr = eval('(' + jString + ')');
                    $("#arrayResultados").val(jString);
                    $("#arrayResultadosTitle").val(parametros[1]);
                    var data1 = google.visualization.arrayToDataTable(arr);

                    // options permite dar formato a la gráfica.
                    var options = {
                        title: parametros[1],
                        whidth: 400,
                        heigth: 240,
                        is3D: true,
                        colors: ['#ff5722', '#ffbd58', '#ffd78c'],
                        pieSliceText: 'label',
                        slices: {
                            4: { offset: 0.2 },
                            12: { offset: 0.3 },
                            14: { offset: 0.4 },
                            15: { offset: 0.5 },
                        },
                        legend: {
                            position: 'bottom'
                        }
                    };
                    var chartResultados = new google.visualization.BarChart(document.getElementById('GrResultados'));
                    chartResultados.draw(data1, options);

                    var content = '<img src="' + chartResultados.getImageURI() + '">';
                    $('#imagenesGraficas').append(content);

                    GraficaCriteriosNoCompatibilidad(unidadNegocio);
                }
                else {
                    //obtenerInfoGraficaCriteriosNoCompatibilidadVacia();
                    document.getElementById("GrResultados").style.display = 'none';
                    document.getElementById("ImgGraficaResultados").style.display = 'block';
                    GraficaCriteriosNoCompatibilidad(unidadNegocio)

                }
            },
            error: function (err) {
                muestraMensajeGeneralSinBoton("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.");
            }, complete: function (data) {
                $("#gifCocaCola").hide();
            }
        });
    }
}

$(document).on('change', '#ddlGraficaResultados', function () {
    llenarGraficas();
});

$(document).on('change', '#ddlGenero', function () {
    //obtenerInfoGraficaCriteriosNoCompatibilidadVacia();
    document.getElementById("imgGraficaCriteriosCandidatos").style.display = 'block';
    document.getElementById("GrCriteriosNoComatibiladad").style.display = 'none';
    document.getElementById("ImgGraficaResultados").style.display = 'block';
    document.getElementById("GrResultados").style.display = 'none';
    $('#tree').treeview('uncheckAll');
});

$(document).on('click', '.applyBtn', function () {
    if ($('#dateTimePickerRangeEvaluacionMC').length) {
        //obtenerInfoGraficaCriteriosNoCompatibilidadVacia();
        document.getElementById("imgGraficaCriteriosCandidatos").style.display = 'block';
        document.getElementById("GrCriteriosNoComatibiladad").style.display = 'none';
        document.getElementById("ImgGraficaResultados").style.display = 'block';
        document.getElementById("GrResultados").style.display = 'none';
        $('#tree').treeview('uncheckAll');
    }
});


function llenarGraficas() {

    $("#imagenesGraficas").empty();
    var stringResultados = $("#arrayResultados").val();
    var tituloResultados = $("#arrayResultadosTitle").val();
    var arrResultados = eval('(' + stringResultados + ')');
    var dataResultados = google.visualization.arrayToDataTable(arrResultados);

    // options permite dar formato a la gráfica.
    var optionsGraficaResultados = {
        title: tituloResultados,
        whidth: 400,
        heigth: 240,
        is3D: true,
        colors: ['#ff5722', '#ffbd58', '#ffd78c'],
        pieSliceText: 'label',
        slices: {
            4: { offset: 0.2 },
            12: { offset: 0.3 },
            14: { offset: 0.4 },
            15: { offset: 0.5 },
        },
        legend: {
            position: 'bottom'
        }
    };
    var chartResultados = new google.visualization.BarChart(document.getElementById('GrResultados'));
    var ddlOpcion = $("#ddlGraficaResultados").val();
    if (ddlOpcion == 1) {
        chartResultados = new google.visualization.BarChart(document.getElementById('GrResultados'));
        chartResultados.draw(dataResultados, optionsGraficaResultados);
        var content = '<img src="' + chartResultados.getImageURI() + '">';
        $('#imagenesGraficas').append(content);

    } else if (ddlOpcion == 2) {
        chartResultados = new google.visualization.PieChart(document.getElementById('GrResultados'));
        chartResultados.draw(dataResultados, optionsGraficaResultados);
        var content = '<img src="' + chartResultados.getImageURI() + '">';
        $('#imagenesGraficas').append(content);
    }

    var stringCriterios = $("#criteriosCompa").val();
    var tituloCriterios = $("#criteriosCompaTitle").val();
    var arrCriterios = eval('(' + stringCriterios + ')');
    var dataCriterios = google.visualization.arrayToDataTable(arrCriterios);

    // options permite dar formato a la gráfica.
    var optionsGraficaCriterios = {
        title: tituloCriterios,
        whidth: 400,
        heigth: 240,
        is3D: true,
        colors: ['#ff5722', '#ffbd58', '#ffd78c'],
        pieSliceText: 'label',
        slices: {
            4: { offset: 0.2 },
            12: { offset: 0.3 },
            14: { offset: 0.4 },
            15: { offset: 0.5 },
        },
        legend: {
            position: 'bottom'
        }
    };

    var chartCriterios = new google.visualization.BarChart(document.getElementById('GrCriteriosNoComatibiladad'));
    var ddlOpcionInterno = $("#ddlGraficaCriteriosNoCompatibilidad").val();
    if (ddlOpcionInterno == 1) {
        chartCriterios = new google.visualization.BarChart(document.getElementById('GrCriteriosNoComatibiladad'));
        chartCriterios.draw(dataCriterios, optionsGraficaCriterios);
        var content = '<img src="' + chartCriterios.getImageURI() + '">';
        $('#imagenesGraficas').append(content);
    } else if (ddlOpcionInterno == 2) {
        chartCriterios = new google.visualization.PieChart(document.getElementById('GrCriteriosNoComatibiladad'));
        chartCriterios.draw(dataCriterios, optionsGraficaCriterios);
        var graficaCriterios = '<img src="' + chartCriterios.getImageURI() + '">';
        $('#imagenesGraficas').append(graficaCriterios);
    }
}

$(document).on('change', '#ddlGraficaCriteriosNoCompatibilidad', function () {
    llenarGraficas();
});

function GraficaCriteriosNoCompatibilidad(unidadNegocio) {
    var parametros = [];
    var txtFechaInicio = $("#dateTimePickerRangeEvaluacionMC").val();
    var txtFechaFin = $("#dateTimePickerRangeEvaluacionMC").val();
    var ddlGenero = $("#ddlGenero").val();
    txtFechaInicio = txtFechaInicio.substr(0, txtFechaInicio.length - 13);
    txtFechaFin = txtFechaFin.substr(13);
    if (txtFechaInicio == "") {
        muestraMensajeGeneral("La fecha de inicio para el reporte es obligatoria.");
    } else if (txtFechaFin == "") {
        muestraMensajeGeneralSinBoton("La fecha de fin para el reporte es obligatoria.");
    } else if (ddlGenero == "") {
        muestraMensajeGeneralSinBoton("El genero es obligatorio.");
    }
    else {
        parametros[0] = $("#ddlGenero").val();
        parametros[1] = $("#dateTimePickerRangeEvaluacionMC").val();
        parametros[2] = unidadNegocio;

        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
                $("#gifCocaCola").show();
            },
            url: 'Servicios/ServiceReporteEvalMedicaCandidatos.asmx/TablaGraficaCaracteristicasSegmt',
            dataType: 'json',
            data: JSON.stringify({ parametros: parametros }),
            success: function (data) {
                if (data.d.length > 0) {
                    var jString = JSON.stringify(data.d);
                    // Se elimina la primera y última doble comilla con la función 'substr'.
                    jString = jString.substr(1);
                    jString = jString.substr(0, jString.length - 1);

                    //'eval' convierte el jString en arreglo 'arr' para poder ser interpretado por el google visualizator.
                    var arr = eval('(' + jString + ')');
                    $("#criteriosCompa").val(jString);
                    $("#criteriosCompaTitle").val(parametros[1]);
                    var data1 = google.visualization.arrayToDataTable(arr);

                    // options permite dar formato a la gráfica.
                    var options = {
                        title: parametros[1],
                        fontSize: 10,
                        whidth: 400,
                        heigth: 500,
                        is3D: true,
                        colors: ['#ff5722', '#ffbd58', '#ffd78c'],
                        pieSliceText: 'label',
                        slices: {
                            4: { offset: 0.2 },
                            12: { offset: 0.3 },
                            14: { offset: 0.4 },
                            15: { offset: 0.5 },
                        },
                        legend: {
                            position: 'bottom'
                        }

                    };

                    var ddlOpcion = $("#ddlGraficaCriteriosNoCompatibilidad").val();
                    if (ddlOpcion == 1) {
                        chartCriterios = new google.visualization.BarChart(document.getElementById('GrCriteriosNoComatibiladad'));
                        chartCriterios.draw(data1, options);
                    } else if (ddlOpcion == 2) {
                        chartCriterios = new google.visualization.PieChart(document.getElementById('GrCriteriosNoComatibiladad'));
                        chartCriterios.draw(data1, options);
                    }


                    //$("#imagenesGraficasDif").empty();
                    //var content = '<img src="' + chartCriterios.getImageURI() + '">';
                    //$('#imagenesGraficasDif').append(content);

                    var content = '<img src="' + chartCriterios.getImageURI() + '">';
                    $('#imagenesGraficas').append(content);
                }
                else {
                    //obtenerInfoGraficaCriteriosNoCompatibilidadVacia();                   
                    document.getElementById("GrCriteriosNoComatibiladad").style.display = 'none';
                    document.getElementById("imgGraficaCriteriosCandidatos").style.display = 'block';

                }
            },

            error: function (err) {
                muestraMensajeGeneralSinBoton("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.");
            }, complete: function (data) {
                $("#gifCocaCola").hide();
            }
        });
    }
}
/*-----------------------------------------
  Rutina para hacer el pdf de las gráficas.
-----------------------------------------*/
function btnGuardarPdf() {

    var lblMasculinoRes = document.getElementById("lblMasculinoCandidatosResultados").textContent;
    var lblFemeninoRes = document.getElementById("lblFemeninoCandidatosResultados").textContent;
    var lblFemeninoCom = document.getElementById("lblFemeninoCandidatosNoCompatibilidad").textContent;
    var lblMasculinoCom = document.getElementById("lblMasculinoCandidatosNoCompatibilidad").textContent;


    if (lblMasculinoRes === "0" && lblFemeninoRes === "0" && lblFemeninoCom === "0" && lblMasculinoCom === "0") {
        muestraMensajeGeneralSinBoton("Necesitas valores en las gráficas para obtener un pdf.");
    }
    else {
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
                $("#gifCocaCola").show();
            },
            url: 'Servicios/ServiceReporteEvalMedicaCandidatos.asmx/ObtenerRegionStaff',
            dataType: 'json',
            data: JSON.stringify({}),
            success: function (data) {
                var doc = new jsPDF('p', 'pt', 'a4') /* Creates a new Document*/

                    try {
                        var Titulos = ['resultados', 'criterios de no compatibilidad'];
                        ObtenerAreasSaludReporteCandidatosPdf();
                        var DataAreasSalud = $("#areasSalud").val();

                        var logo = document.getElementById("imgVidaSaludable");
                        var imgBase64Image = getBase64Image1(logo);
                        var rangoFechas = $("#dateTimePickerRangeEvaluacionMC").val();;
                        var imageTags = $('#imagenesGraficas img');
                        var zonaSegmentacion = data.d;
                        doc.addImage(imgBase64Image, 'JPEG', 50, 0);

                        doc.setFontSize(12); /* Define font size for the document */
                        doc.setTextColor(255, 87, 34);
                        doc.text(385, 115, rangoFechas);
                        //doc.text(357, 130, zonaSegmentacion);

                        var Areas = DataAreasSalud.split(',');
                        switch (Areas.length) {
                            case 1:
                                doc.text(400, 130, DataAreasSalud);
                                break;
                            case 2:
                                doc.text(350, 130, DataAreasSalud);
                                break;
                            case 3:
                                doc.text(305, 130, DataAreasSalud);
                                break;
                            case 4:
                                doc.text(260, 130, DataAreasSalud);
                                break;
                        }

                        /* Define font size for the document */
                        doc.setTextColor(109, 109, 109);
                        //doc.rect(20, 20, 10, 10);
                        var yAxis = 180;
                        var yAxisGrafica = 200;

                        var someText = 'Gráfica ' + Titulos[0] + '  ' + ':  ' + 'Masculinos:  ' + lblMasculinoRes + '  ' + 'Femeninos:  ' + lblFemeninoRes;
                        doc.text(155, yAxis, someText); /* Add some text in the PDF */
                        doc.addImage(imageTags[0], 'png', 120, yAxisGrafica, 0, 0, undefined, 'none');

                        yAxis = yAxis + 250;
                        yAxisGrafica = yAxisGrafica + 250;

                        var someText = 'Gráfica ' + Titulos[1] + '  ' + ':  ' + 'Masculinos:  ' + lblMasculinoRes + '  ' + 'Femeninos:  ' + lblFemeninoRes;
                        doc.text(110, yAxis, someText); /* Add some text in the PDF */
                        doc.addImage(imageTags[1], 'png', 120, yAxisGrafica, 0, 0, undefined, 'none');

                    }
                    catch (e) {
                        doc.text(300, yAxis + 30, 'Ocurrio un error al hacer pdf');
                        yAxis = yAxis + 50 /* Update yAxis */
                    }
                var now = new Date();
                //doc.addHTML($('#cuadradoRojo'), 15, 15, {
                //});
                doc.save('Reporte evaluación médica candidatos_' + now.format("dd/MM/yyyy") + '.pdf') /* Prompts user to save file on his/her machine */
            },

            error: function (err) {
                muestraMensajeGeneralSinBoton("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.");
            }, complete: function (data) {
                $("#gifCocaCola").hide();
            }
        });
    }
}


/*------------------------------------
  Función para hacer reporte de Excel.
------------------------------------*/
function btnGuardarExcel(ReporteEvalucion, filename) {
    //var lblMasculinoRes = document.getElementById("lblMasculinoCandidatosResultados").textContent;
    //var lblFemeninoRes = document.getElementById("lblFemeninoCandidatosResultados").textContent;
    //var lblFemeninoCom = document.getElementById("lblFemeninoCandidatosNoCompatibilidad").textContent;
    //var lblMasculinoCom = document.getElementById("lblMasculinoCandidatosNoCompatibilidad").textContent;
    var parametros = [];

    //if (lblMasculinoRes === "0" && lblFemeninoRes === "0" && lblFemeninoCom === "0" && lblMasculinoCom === "0") {
    //    muestraMensajeGeneralSinBoton("Necesitas información en los filtros para obtener un reporte de Excel..");
    //}
    //else
    //{
    parametros[0] = $("#ddlGenero").val();
    parametros[1] = $("#dateTimePickerRangeEvaluacionMC").val();
    var unidadNegocio = document.getElementById('hfvaloresArbol').value;
    parametros[2] = unidadNegocio;
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
            $("#gifCocaCola").show();
        },
        url: 'Servicios/ServiceReporteEvalMedicaCandidatos.asmx/TablaReporteExcel',
        dataType: 'json',
        data: JSON.stringify({ parametros: parametros }),
        success: function (data) {
            iterarLista(JSON.stringify(data));
            //pintar la tabla
            $("#tablaReportesCandidatos").empty();
            $("#tablaReportesCandidatos").append(data.d);
            var uri = 'data:application/vnd.ms-excel;base64,'
             , template = '<html xmlns:o="urn:schemas-microsoft-com:office:office" xmlns:x="urn:schemas-microsoft-com:office:excel" xmlns="http://www.w3.org/TR/REC-html40"><meta http-equiv="content-type" content="application/vnd.ms-excel; charset=UTF-8"><head><!--[if gte mso 9]><xml><x:ExcelWorkbook><x:ExcelWorksheets><x:ExcelWorksheet><x:Name>{worksheet}</x:Name><x:WorksheetOptions><x:DisplayGridlines/></x:WorksheetOptions></x:ExcelWorksheet></x:ExcelWorksheets></x:ExcelWorkbook></xml><![endif]--></head><body><table>{table}</table></body></html>'
             , base64 = function (s) { return window.btoa(unescape(encodeURIComponent(s))) }
             , format = function (s, c) { return s.replace(/{(\w+)}/g, function (m, p) { return c[p]; }) }

            var table = document.getElementById(ReporteEvalucion);
            var name = "Reporte de atencion medica a candidatos";
            if (!table.nodeType) table = document.getElementById(table)
            var ctx = { worksheet: name || 'Worksheet', table: table.innerHTML }
            //window.location.href = uri + base64(format(template, ctx));
            var now = new Date();
            var downloadLink = window.document.createElement('a');
            var contentTypeHeader = "application/vnd.ms-excel";
            downloadLink.href = window.URL.createObjectURL(new Blob([format(template, ctx)], { type: contentTypeHeader }));
            downloadLink.download = 'Reporte evaluación médica candidatos_' + now.format("dd/MM/yyyy") + '.xls';
            document.body.appendChild(downloadLink);
            downloadLink.click();
            document.body.removeChild(downloadLink);

            ConsultasPorGenero(unidadNegocio);

        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.");
        }, complete: function (data) {
            $("#gifCocaCola").hide();
        }

    });
    //}
}
/*-------------------------------------------------------------------------------
Función que obtiene información para saber en que parte del árbol ubico el cursor. 
--------------------------------------------------------------------------------*/
//function resultadosArbolCandidatos(unidadesNegocio) {
//    document.getElementById("ResultadoArbolResultados").innerHTML = "";
//    document.getElementById("ResultadoArbolNoCompatibilidad").innerHTML = "";
//    $.ajax({
//        type: 'POST',
//        contentType: 'application/json;charset=utf-8',
//        beforeSend: function (xhr) {
//            xhr.setRequestHeader("Authorization", "Basic");
//        },
//        url: 'Servicios/ServiceReporteEvalMedicaCandidatos.asmx/ObtenerResultadosArbolCandidatos',
//        dataType: 'json',
//        data: JSON.stringify({ UnidadesNegocio: unidadesNegocio }),
//        success: function (data) {

//            if (data.d.length > 0) {
//                document.getElementById("ResultadoArbolResultados").innerHTML = data.d;
//                document.getElementById("ResultadoArbolNoCompatibilidad").innerHTML = data.d;
//            }
//        },
//        error: function (err) {
//            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.");
//        }
//    });
//}

function getChildrenCandidatos(node) {
    if (typeof node.nodes === "undefined") return [];

    var children = node.nodes;
    node.nodes.forEach(function (n) {
        children = children.concat(getChildrenCandidatos(n));
    });
    return children;
}

function getParentsCandidatos(node) {
    var parentId = $('#tree').treeview('getParent', node).nodeId;
    if (parentId != undefined) {
        return parentId;
    }
    else {
        return undefined;
    }
}

function getPosicionArbolCandidatos() {
    var fechas = document.getElementById('dateTimePickerRangeEvaluacionMC').value;
    var genero = document.getElementById('ddlGenero').value;

    var UnidadNegocio = document.getElementById('hfvaloresArbol').value;

    if (genero != "" && UnidadNegocio != "") {
        //resultadosArbolCandidatos(UnidadNegocio);
    }
}

/*----------------------------------------------------------------------
  Rutina para convertir imagenes a base 64 para ser utilizadas en el pdf.
-----------------------------------------------------------------------*/
function getBase64Image1(img) {
    var canvas = document.createElement("canvas");   // Lienzo de la imagen. 
    canvas.width = img.width; // Toma el mismo ancho de la imagen recibida por parámetro.
    canvas.height = img.height; // Toma el mismo alto de la imagen recibida por parámetro.
    var ctx = canvas.getContext("2d");// Lo conviete a dos dimensiones.
    ctx.globalAlpha = 1;  //1 transparencia, donde 1 = sin transparencia,  0= total transparencia,  0.5 = semi transparente
    ctx.drawImage(img, 0, 0); // Coordenas dentro del lienzo.
    var dataURL = canvas.toDataURL("image/png");

    //Elimina el prefijo que llevan las imagenes base64.
    //return dataURL.replace(/^data:image\/(png|jpg);base64,/, "");
    return dataURL;
}


function ObtenerAreasSaludReporteCandidatosPdf() {
    var parametros = [];
    parametros[0] = $("#ddlGenero").val();
    parametros[1] = $("#dateTimePickerRangeEvaluacionMC").val();
    var unidadNegocio = document.getElementById('hfvaloresArbol').value;
    parametros[2] = unidadNegocio;
    $.ajax({
        async: false,
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
            $("#gifCocaCola").show();
        },
        url: 'Servicios/ServiceReporteEvalMedicaCandidatos.asmx/ObtenerAreasSaludReportePdf',
        dataType: 'json',
        data: JSON.stringify({ parametros: parametros }),
        success: function (data) {

            if (data.d.length > 0) {
                $("#areasSalud").val(data.d);
                
            }
        },
        error: function (err) {
            muestraMensajeGeneralSinBoton("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.");
        }, complete: function (data) {
            $("#gifCocaCola").hide();
        }
    });
}

