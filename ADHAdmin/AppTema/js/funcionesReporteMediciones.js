


/*---------------------------------
Obtiene los datos para visualizar el arbol .
---------------------------------*/
function obtenerInfoArbolMediciones() {
    //$(document).ready(function () {
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
            $("#gifCocaCola").show();
        },
        url: 'Servicios/ServiceReporteEvalMedicaCandidatos.asmx/TablaPiramide',//se utiliza el mismo servicio de candidatos para reutilizar codigo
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
                    var parent, dummy = data, hijosArbol, hijos = [], checked, unidadNegocio = "";
                    while ((parent = $('#tree').treeview('getParent', dummy.nodeId))["nodeId"] != undefined) {
                        dummy = parent;
                        $('#tree').treeview('checkNode', [dummy.nodeId, { silent: true }]);
                    }

                    hijosArbol = getHijosMediciones(data);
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
                            var hijosTieneMasHijos = getHijosMediciones(checked[i]);
                            if (hijosTieneMasHijos.length == 0) {
                                hijos.push(checked[i].tags)
                            }
                        }
                    }
                    document.getElementById("medicionesValoresArbol").value = '';
                    document.getElementById("medicionesValoresArbol").value = hijos.toString();
                    unidadNegocio = document.getElementById("medicionesValoresArbol").value;
                    console.log("unidadesDeNegocio cheked ===" + unidadNegocio);
                    ConsultasPorGeneroMediciones(unidadNegocio);
                    graficaReferenciaICF(unidadNegocio);
                    graficaReferenciaCintura(unidadNegocio);
                });

                $('#tree').on('nodeUnchecked', function (event, node) {
                    var children, chekedHijos = [], hijosSeleccionados = "";
                    document.getElementById("medicionesValoresArbol").value = '';
                    var unidadesDeNegocio = "";
                    children = getHijosMediciones(node);
                    $(children).each(function () {
                        $('#tree').treeview('uncheckNode', [this.nodeId, { silent: true }]);
                        //Aqui se obtienen los valores del arbol
                    })
                    var checked = $('#tree').treeview('getChecked');
                    for (var i = 0; i < checked.length; i++) {
                        if (checked[i].tags != undefined) {
                            var hijosTieneMasHijos = getHijosMediciones(checked[i]);
                            if (hijosTieneMasHijos.length == 0) {
                                chekedHijos.push(checked[i].tags)
                            }
                        }
                    }
                    document.getElementById("medicionesValoresArbol").value = chekedHijos;
                    unidadesDeNegocio = document.getElementById("medicionesValoresArbol").value;
                    console.log("unidadesDeNegocio uncheked ===" + unidadesDeNegocio);
                    if (unidadesDeNegocio == "") {
                        arbolVacio();
                    } else {
                        arbolVacio();
                        ConsultasPorGeneroMediciones(unidadesDeNegocio);
                        graficaReferenciaICF(unidadesDeNegocio);
                        graficaReferenciaCintura(unidadesDeNegocio);
                    }
                });
            } else {

                muestraMensajeGeneral("Lo sentimos, el usuario no cuenta con privilegios disponibles.");

            }
        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.");
        }, complete: function (data) {
            $("#gifCocaCola").hide();
        }
    });
    //});
}

function getHijosMediciones(node) {
    if (typeof node.nodes === "undefined") return [];
    var hijos = node.nodes;
    node.nodes.forEach(function (n) {
        hijos = hijos.concat(getHijosMediciones(n));
    });
    return hijos;
}

/*-----------------------------------------------
cuenta de generos.
-------------------------------------------------*/
function ConsultasPorGeneroMediciones(unidadNegocio) {
    document.getElementById("lblFemeninoICF").innerHTML = 0;
    document.getElementById("lblMasculinoICF").innerHTML = 0;
    document.getElementById("lblFemeninoCintura").innerHTML = 0;
    document.getElementById("lblMasculinoCintura").innerHTML = 0;
    $("#lblMasculinoICF").prop('readonly', true);
    $("#lblFemeninoICF").prop('readonly', true);
    $("#lblMasculinoCintura").prop('readonly', true);
    $("#lblFemeninoCintura").prop('readonly', true);
    var parametros = [];
    var txtFechaInicio = $("#dateTimePickerRangeMediciones").val();
    var txtFechaFin = $("#dateTimePickerRangeMediciones").val();
    var ddlGenero = $("#ddlGeneroMediciones").val();
    txtFechaInicio = txtFechaInicio.substr(0, txtFechaInicio.length - 13);
    txtFechaFin = txtFechaFin.substr(13);
    if (txtFechaInicio == "") {
        muestraMensajeGeneral("Es necesario llenar los campos obligatorios.");
    } else if (txtFechaFin == "") {
        muestraMensajeGeneralSinBoton("Es necesario llenar los campos obligatorios.");
    } else if (ddlGenero == "") {
        muestraMensajeGeneralSinBoton("Es necesario llenar los campos obligatorios.");
    }
    else {
        parametros[0] = $("#ddlGeneroMediciones").val();
        parametros[1] = $("#dateTimePickerRangeMediciones").val();
        parametros[2] = unidadNegocio;
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
                $("#gifCocaCola").show();
            },
            url: 'Servicios/ServicioReporteMediciones.asmx/obtenerCuentaPorGenero',
            dataType: 'json',
            data: JSON.stringify({ parametros: parametros }),
            success: function (data) {
                if (data.d.length > 0) {
                    data.d.forEach(function (element) {
                        if (element.DescGenero == "MASCULINO") {
                            document.getElementById("lblMasculinoICF").textContent = element.IdGenero;
                            document.getElementById("lblMasculinoCintura").textContent = element.IdGenero;
                        }
                        else {
                            document.getElementById("lblFemeninoICF").textContent = element.IdGenero;
                            document.getElementById("lblFemeninoCintura").textContent = element.IdGenero;
                        }
                    });
                } else {
                    document.getElementById("lblMasculinoICF").textContent = 0;
                    document.getElementById("lblFemeninoICF").textContent = 0;
                    document.getElementById("lblMasculinoCintura").textContent = 0;
                    document.getElementById("lblFemeninoCintura").textContent = 0;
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

function graficaReferenciaICF(unidadNegocio) {
    document.getElementById("GrICF").style.display = 'block';
    document.getElementById("ImgGraficaICF").style.display = 'none';
    //$("#arrayResultados").val('');
    $("#imagenesGraficasICF").empty();
    var parametros = [];
    var txtFechaInicio = $("#dateTimePickerRangeMediciones").val();
    var txtFechaFin = $("#dateTimePickerRangeMediciones").val();
    var ddlGenero = $("#ddlGeneroMediciones").val();
    txtFechaInicio = txtFechaInicio.substr(0, txtFechaInicio.length - 13);
    txtFechaFin = txtFechaFin.substr(13);
    if (txtFechaInicio == "") {
        muestraMensajeGeneral("Es necesario llenar los campos obligatorios.");
    } else if (txtFechaFin == "") {
        muestraMensajeGeneralSinBoton("Es necesario llenar los campos obligatorios.");
    } else if (ddlGenero == "") {
        muestraMensajeGeneralSinBoton("Es necesario llenar los campos obligatorios.");
    }
    else {
        parametros[0] = $("#ddlGeneroMediciones").val();
        parametros[1] = $("#dateTimePickerRangeMediciones").val();
        parametros[2] = unidadNegocio;
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
                $("#gifCocaCola").show();
            },
            url: 'Servicios/ServicioReporteMediciones.asmx/obtenerDatosGraficaPorReferenciaICF',
            dataType: 'json',
            data: JSON.stringify({ parametros: parametros }),
            success: function (data) {
                if (data.d.length > 0) {
                    var dataValues = new google.visualization.DataTable();
                    dataValues.addColumn('string', 'Consultas');
                    dataValues.addColumn('number', 'Consultas');
                    for (var i = 0; i < data.d.length; i++) {
                        dataValues.addRow([data.d[i].nombreColumna, data.d[i].valor]);
                    }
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
                    var chartResultados = new google.visualization.BarChart(document.getElementById('GrICF'));
                    chartResultados.draw(dataValues, options);

                    document.getElementById("GrICF").style.display = 'block';
                    document.getElementById("ImgGraficaICF").style.display = 'none';
                    var content = '<img src="' + chartResultados.getImageURI() + '">';
                    $('#imagenesGraficasICF').append(content);
                    //GraficaCriteriosNoCompatibilidad(unidadNegocio);
                }
                else {
                    document.getElementById("GrICF").style.display = 'none';
                    document.getElementById("ImgGraficaICF").style.display = 'block';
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

function graficaReferenciaCintura(unidadNegocio) {
    document.getElementById("GrCintura").style.display = 'block';
    document.getElementById("imgGraficaCintura").style.display = 'none';
    $("#imagenesGraficasCintura").empty();
    var parametros = [];
    var txtFechaInicio = $("#dateTimePickerRangeMediciones").val();
    var txtFechaFin = $("#dateTimePickerRangeMediciones").val();
    var ddlGenero = $("#ddlGeneroMediciones").val();
    txtFechaInicio = txtFechaInicio.substr(0, txtFechaInicio.length - 13);
    txtFechaFin = txtFechaFin.substr(13);
    if (txtFechaInicio == "") {
        muestraMensajeGeneral("Es necesario llenar los campos obligatorios.");
    } else if (txtFechaFin == "") {
        muestraMensajeGeneralSinBoton("Es necesario llenar los campos obligatorios.");
    } else if (ddlGenero == "") {
        muestraMensajeGeneralSinBoton("Es necesario llenar los campos obligatorios.");
    }
    else {
        parametros[0] = $("#ddlGeneroMediciones").val();
        parametros[1] = $("#dateTimePickerRangeMediciones").val();
        parametros[2] = unidadNegocio;
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
                $("#gifCocaCola").show();
            },
            url: 'Servicios/ServicioReporteMediciones.asmx/obtenerDatosGraficaPorReferenciaCintura',
            dataType: 'json',
            data: JSON.stringify({ parametros: parametros }),
            success: function (data) {
                if (data.d.length > 0) {
                    var dataValues = new google.visualization.DataTable();
                    dataValues.addColumn('string', 'Consultas');
                    dataValues.addColumn('number', 'Consultas');
                    for (var i = 0; i < data.d.length; i++) {
                        dataValues.addRow([data.d[i].nombreColumna, data.d[i].valor]);
                    }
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
                    var chartResultados = new google.visualization.BarChart(document.getElementById('GrCintura'));
                    chartResultados.draw(dataValues, options);

                    document.getElementById("GrCintura").style.display = 'block';
                    document.getElementById("imgGraficaCintura").style.display = 'none';
                    var content = '<img src="' + chartResultados.getImageURI() + '">';
                    $('#imagenesGraficasCintura').append(content);
                    //GraficaCriteriosNoCompatibilidad(unidadNegocio);
                }
                else {
                    document.getElementById("GrCintura").style.display = 'none';
                    document.getElementById("imgGraficaCintura").style.display = 'block';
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

function arbolVacio() {
    document.getElementById("lblMasculinoICF").textContent = 0;
    document.getElementById("lblFemeninoICF").textContent = 0;
    document.getElementById("lblMasculinoCintura").textContent = 0;
    document.getElementById("lblFemeninoCintura").textContent = 0;
    document.getElementById("GrICF").style.display = 'none';
    document.getElementById("ImgGraficaICF").style.display = 'block';
    document.getElementById("GrCintura").style.display = 'none';
    document.getElementById("imgGraficaCintura").style.display = 'block';
}

$(document).on('change', '#ddlGeneroMediciones', function () {
    arbolVacio();
    $('#tree').treeview('uncheckAll');
});

$(document).on('click', '.applyBtn', function () {
    if ($('#dateTimePickerRangeMediciones').length) {
        arbolVacio();
        $('#tree').treeview('uncheckAll');
    }
});


/*-----------------------------------------
  Rutina para hacer el pdf de las gráficas.
-----------------------------------------*/
function btnGuardarPdfMediciones() {
    var lblMasculinoICF = document.getElementById("lblMasculinoICF").textContent;
    var lblFemeninoICF = document.getElementById("lblFemeninoICF").textContent;
    var lblMasculinoCintura = document.getElementById("lblMasculinoCintura").textContent;
    var lblFemeninoCintura = document.getElementById("lblFemeninoCintura").textContent;
    if (lblMasculinoICF === "0" && lblFemeninoICF === "0" && lblMasculinoCintura === "0" && lblFemeninoCintura === "0") {
        muestraMensajeGeneralSinBoton("Es necesario llenar los campos obligatorios.");
    }
    else {
        var doc = new jsPDF('p', 'pt', 'a4') /* Creates a new Document*/
        try {
            var Titulos = ['referencia ICF', 'referencia ICC'];
            var logo = document.getElementById("imgVidaSaludable");
            var imgBase64Image = getBase64ImageReportes(logo);
            var rangoFechas = $("#dateTimePickerRangeMediciones").val();

            var imagesICF = $('#imagenesGraficasICF img');
            var imagesCintura = $('#imagenesGraficasCintura img');

            doc.addImage(imgBase64Image, 'JPEG', 50, 0);
            doc.setFontSize(12); /* Define font size for the document */
            doc.setTextColor(255, 87, 34);
            doc.text(385, 115, rangoFechas);

            /* Define font size for the document */
            doc.setTextColor(109, 109, 109);
            //doc.rect(20, 20, 10, 10);
            var yAxis = 180;
            var yAxisGrafica = 200;

            var someText = 'Gráfica ' + Titulos[0] + '  ' + ':  ' + 'Masculinos:  ' + lblMasculinoICF + '  ' + 'Femeninos:  ' + lblFemeninoICF;
            doc.text(110, yAxis, someText); /* Add some text in the PDF */
            doc.addImage(imagesICF[0], 'png', 120, yAxisGrafica, 0, 0, undefined, 'none');

            yAxis = yAxis + 250;
            yAxisGrafica = yAxisGrafica + 250;

            var someText = 'Gráfica ' + Titulos[1] + '  ' + ':  ' + 'Masculinos:  ' + lblMasculinoCintura + '  ' + 'Femeninos:  ' + lblFemeninoCintura;
            doc.text(110, yAxis, someText); /* Add some text in the PDF */
            doc.addImage(imagesCintura[0], 'png', 120, yAxisGrafica, 0, 0, undefined, 'none');

        }
        catch (e) {
            doc.text(300, yAxis + 30, 'Ocurrio un error al hacer pdf');
            yAxis = yAxis + 50 /* Update yAxis */
        }
        var now = new Date();
        //doc.addHTML($('#cuadradoRojo'), 15, 15, {
        //});
        doc.save('Reporte mediciones_' + now.format("dd/MM/yyyy") + '.pdf') /* Prompts user to save file on his/her machine */
    }
}


/*------------------------------------
  Función para hacer reporte de Excel.
------------------------------------*/
function btnGuardarExcelMediciones(reporteMediciones) {
    var parametros = [];
    var lblMasculinoICF = document.getElementById("lblMasculinoICF").textContent;
    var lblFemeninoICF = document.getElementById("lblFemeninoICF").textContent;
    var lblMasculinoCintura = document.getElementById("lblMasculinoCintura").textContent;
    var lblFemeninoCintura = document.getElementById("lblFemeninoCintura").textContent;
    if (lblMasculinoICF === "0" && lblFemeninoICF === "0" && lblMasculinoCintura === "0" && lblFemeninoCintura === "0") {
        muestraMensajeGeneralSinBoton("Es necesario llenar los campos obligatorios.");
    } else {
        parametros[0] = $("#ddlGeneroMediciones").val();
        parametros[1] = $("#dateTimePickerRangeMediciones").val();
        var unidadNegocio = document.getElementById('medicionesValoresArbol').value;
        parametros[2] = unidadNegocio;

        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
                $("#gifCocaCola").show();
            },
            url: 'Servicios/ServicioReporteMediciones.asmx/obtenerDatosExcelMediciones',
            dataType: 'json',
            data: JSON.stringify({ parametros: parametros }),
            success: function (data) {
                var tablaHtmlMediciones = "<table style='width: 100%; max-width: 100%; margin-bottom: 20px;'>";
                tablaHtmlMediciones += obtenerEncabezadosTablaMediciones();
                if (data.d.length > 0) {
                    data.d.forEach(function (medicion, i) {
                        i += 1;
                        tablaHtmlMediciones += "<tr>"
                                                    + "<td style='text-align:center'>" + i + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.FechaMedicion + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.Empleado.noColaborador + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.Empleado.nombreCompletoEmpleado + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.Empleado.descGenero + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.Empleado.edadEmpleado + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.peso + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.talla + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.imc + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.referenciaIMC + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.CinturaCms + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.ReferenciaCintura.DescCatReferenciaCintura + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.FCP0 + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.Columna1 + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.FCP1 + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.Columna2 + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.FCP2 + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.Columna3 + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.IndiceRuffier + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.referenciaDescRufier + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.valorICFR + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.NoLagartijas + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.referenciaDescLagartijas + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.Columna4 + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.Columna4 + "</td>" //se pone el mismo valor de columna 4 para el valor icf
                                                    + "<td style='text-align:center'>" + medicion.NoAbdominales + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.referenciaDescAbdominales + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.Columna5 + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.Columna5 + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.FlexibilidadMediciones.DescCatFlexibilidad + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.FlexibilidadMediciones.ReferenciaFlexibilidad + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.ReferenciaIGCF + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.ClasificacionIGCF + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.referenciaGeneral + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.TensionArterialSistolica + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.TensionArterialDistolica + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.referenciaTensionArterial + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.Glucosa + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.referenciaGlucosa + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.Colesterol + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.referenciaColesterol + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.Trigliceridos + "</td>"
                                                    + "<td style='text-align:center'>" + medicion.referenciaTri + "</td>"
                                              + "</tr>";

                    });
                } else {
                    muestraMensajeGeneral("Lo sentimos, no se encontro información.");
                }
                tablaHtmlMediciones += "</table>"
                console.log("tabla mediciones" + tablaHtmlMediciones)
                //iterarLista(JSON.stringify(data));
                ////pintar la tabla
                $("#" + reporteMediciones).empty();
                $("#" + reporteMediciones).append(tablaHtmlMediciones);
                var uri = 'data:application/vnd.ms-excel;base64,'
                 , template = '<html xmlns:o="urn:schemas-microsoft-com:office:office" xmlns:x="urn:schemas-microsoft-com:office:excel" xmlns="http://www.w3.org/TR/REC-html40"><meta http-equiv="content-type" content="application/vnd.ms-excel; charset=UTF-8"><head><!--[if gte mso 9]><xml><x:ExcelWorkbook><x:ExcelWorksheets><x:ExcelWorksheet><x:Name>{worksheet}</x:Name><x:WorksheetOptions><x:DisplayGridlines/></x:WorksheetOptions></x:ExcelWorksheet></x:ExcelWorksheets></x:ExcelWorkbook></xml><![endif]--></head><body><table>{table}</table></body></html>'
                 , base64 = function (s) { return window.btoa(unescape(encodeURIComponent(s))) }
                 , format = function (s, c) { return s.replace(/{(\w+)}/g, function (m, p) { return c[p]; }) }

                var table = document.getElementById(reporteMediciones);
                var name = "Reporte de Mediciones";
                if (!table.nodeType) table = document.getElementById(table)
                var ctx = { worksheet: name || 'Worksheet', table: table.innerHTML }
                //window.location.href = uri + base64(format(template, ctx));
                var now = new Date();
                var downloadLink = window.document.createElement('a');
                var contentTypeHeader = "application/vnd.ms-excel";
                downloadLink.href = window.URL.createObjectURL(new Blob([format(template, ctx)], { type: contentTypeHeader }));
                downloadLink.download = 'Reporte mediciones_' + now.format("dd/MM/yyyy") + '.xls';
                document.body.appendChild(downloadLink);
                downloadLink.click();
                document.body.removeChild(downloadLink);

                //ConsultasPorGenero(unidadNegocio);

            },
            error: function (err) {
                muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.");
            }, complete: function (data) {
                $("#gifCocaCola").hide();
            }

        });
    }

}
function obtenerEncabezadosTablaMediciones() {
    return "<tr> "
            + "<th style='background-color:#000000; color:#ffffff; text-align: center; font-weight: bold;'>ITEM</th> "
            + "<th style='background-color:#95D552; color:#ffffff; text-align: center; font-weight: bold;'>Fecha</th> "
            + "<th style='background-color:#95D552; color:#ffffff; text-align: center; font-weight: bold;'>Número de empleado</th> "
            + "<th style='background-color:#95D552; color:#ffffff; text-align: center; font-weight: bold;'>Nombre</th> "
            + "<th style='background-color:#95D552; color:#ffffff; text-align: center; font-weight: bold;'>Sexo</th> "
            + "<th style='background-color:#95D552; color:#ffffff; text-align: center; font-weight: bold;'>Edad</th> "
            + "<th style='background-color:#95D552; color:#ffffff; text-align: center; font-weight: bold;'>Peso (kg)</th> "
            + "<th style='background-color:#95D552; color:#ffffff; text-align: center; font-weight: bold;'>Talla (m)</th> "
            + "<th style='background-color:#95D552; color:#ffffff; text-align: center; font-weight: bold;'>IMC</th> "
            + "<th style='background-color:#95D552; color:#ffffff; text-align: center; font-weight: bold;'>Referencia IMC</th> "
            + "<th style='background-color:#E90707; color:#ffffff; text-align: center; font-weight: bold;'>Cintura cms</th> "
            + "<th style='background-color:#F1D60F; color:#ffffff; text-align: center; font-weight: bold;'>Referencia circunferencia de cintura</th> "
            + "<th style='background-color:#E90707; color:#ffffff; text-align: center; font-weight: bold;'>FC reposo P0 (medir 15 seg)</th> "
            + "<th style='background-color:#F1D60F; color:#ffffff; text-align: center; font-weight: bold;'>1</th> "
            + "<th style='background-color:#E90707; color:#ffffff; text-align: center; font-weight: bold;'>FC al terminar esfuerzo P1 (medir 15 seg)</th> "
            + "<th style='background-color:#F1D60F; color:#ffffff; text-align: center; font-weight: bold;'>2</th> "
            + "<th style='background-color:#E90707; color:#ffffff; text-align: center; font-weight: bold;'>FC al minuto del esfuerzo P2 (medir 15 seg)</th> "
            + "<th style='background-color:#F1D60F; color:#ffffff; text-align: center; font-weight: bold;'>3</th> "
            + "<th style='background-color:#F1D60F; color:#ffffff; text-align: center; font-weight: bold;'>I. Ruffier</th> "
            + "<th style='background-color:#F1D60F; color:#ffffff; text-align: center; font-weight: bold;'>DX PRUEBA</th> "
            + "<th style='background-color:#F1D60F; color:#ffffff; text-align: center; font-weight: bold;'>VALOR ICF</th> "
            + "<th style='background-color:#E90707; color:#ffffff; text-align: center; font-weight: bold;'>Número de lagartijas (en 30 seg)</th> "
            + "<th style='background-color:#F1D60F; color:#ffffff; text-align: center; font-weight: bold;'>DX. Lagartijas</th> "
            + "<th style='background-color:#F1D60F; color:#ffffff; text-align: center; font-weight: bold;'>4</th> "
            + "<th style='background-color:#F1D60F; color:#ffffff; text-align: center; font-weight: bold;'>VALOR ICF</th> "
            + "<th style='background-color:#E90707; color:#ffffff; text-align: center; font-weight: bold;'>Número de abdominales (en 30 seg)</th> "
            + "<th style='background-color:#F1D60F; color:#ffffff; text-align: center; font-weight: bold;'>DX. Abdominales</th> "
            + "<th style='background-color:#F1D60F; color:#ffffff; text-align: center; font-weight: bold;'>5</th> "
            + "<th style='background-color:#F1D60F; color:#ffffff; text-align: center; font-weight: bold;'>VALOR ICF</th> "
            + "<th style='background-color:#E90707; color:#ffffff; text-align: center; font-weight: bold;'>Flexibilidad</th> "
            + "<th style='background-color:#F1D60F; color:#ffffff; text-align: center; font-weight: bold;'>DX. Flexibilidad</th> "
            + "<th style='background-color:#F1D60F; color:#ffffff; text-align: center; font-weight: bold;'>VALOR IGCF</th> "
            + "<th style='background-color:#F1D60F; color:#ffffff; text-align: center; font-weight: bold;'>CALIF. ICF</th> "
            + "<th style='background-color:#F1D60F; color:#ffffff; text-align: center; font-weight: bold;'>Referencia</th> "
            + "<th style='background-color:#E90707; color:#ffffff; text-align: center; font-weight: bold;'>Tensión Arterial Sistólica</th> "
            + "<th style='background-color:#E90707; color:#ffffff; text-align: center; font-weight: bold;'>Tensión Arterial Diastólica</th> "
            + "<th style='background-color:#F1D60F; color:#ffffff; text-align: center; font-weight: bold;'>Referencia</th> "
            + "<th style='background-color:#E90707; color:#ffffff; text-align: center; font-weight: bold;'>Glucosa</th> "
            + "<th style='background-color:#F1D60F; color:#ffffff; text-align: center; font-weight: bold;'>Referencia</th> "
            + "<th style='background-color:#E90707; color:#ffffff; text-align: center; font-weight: bold;'>Colesterol</th> "
            + "<th style='background-color:#F1D60F; color:#ffffff; text-align: center; font-weight: bold;'>Referencia</th> "
            + "<th style='background-color:#E90707; color:#ffffff; text-align: center; font-weight: bold;'>Triglicéridos</th> "
            + "<th style='background-color:#F1D60F; color:#ffffff; text-align: center; font-weight: bold;'>Referencia</th> "
        + "</tr>";
}