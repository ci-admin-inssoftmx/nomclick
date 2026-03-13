//Obtiene los tipos de consulta que el reporte puede generar
function obtenerTiposConsultaReporte() {
    var i = 2;
    var ddlTiposConsulta = document.getElementById('tipoConsulta');

    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
            $("#gifCocaCola").show();
        },
        url: 'Servicios/ServiceReporteAtencionMedicaPrimaria.asmx/ObtenerTiposConsulta',
        dataType: 'json',
        data: JSON.stringify({}),
        success: function (data) {

            if (data.d.length > 0) {
                data.d.forEach(function (element) {
                    ddlTiposConsulta.options[i] = new Option(element.descTipoConsulta, element.idTipoConsulta);
                    i += 1;
                });
            }
        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
        }, complete: function (data) {
            $("#gifCocaCola").hide();
        }
    });
}
//Obtiene la pirámide de visualización dependiendo de los permisos que tiene el usuario y agrega los eventos para seleccionar un nodo como activo o inactivo
function obtenerInfoVisualizacionUsuarioRMP() {
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
            $("#gifCocaCola").show();
        },
        url: 'Servicios/ServiceReporteAtencionMedicaPrimaria.asmx/TablaPiramidePermisos',
        dataType: 'json',
        data: JSON.stringify({}),
        success: function (datos) {
            if (datos.d.length > 0) {
                var jString = JSON.stringify(datos.d);
                // Se elimina la primera y última doble comilla con la función 'substr'.
                jString = jString.substr(1);
                jString = jString.substr(0, jString.length - 1);
                //'eval' convierte el jString en arreglo 'arr' para poder ser interpretado por el treeview.
                var arr = eval('(' + jString + ')');
                $('#tree').treeview({ data: arr, });
                var $checkableTree = $('#tree').treeview({
                    data: arr,
                    showIcon: true,
                    showCheckbox: true
                });

                $('#tree').on('nodeChecked', function (event, node) {
                    var children = getChildren(node);
                    var hijos = document.getElementById("ContentPlaceHolder1_hfArbol").value;
                    if (children.length > 0) {
                        $(children).each(function () {
                            //Aqui se chequean los hijos del nodo seleccionado
                            $('#tree').treeview('checkNode', [this.nodeId, { silent: true }]);

                            //Aqui se obtienen los valores del arbol
                            var nodohijo = $('#tree').treeview('getNode', this.nodeId);
                            var children2 = getChildren(nodohijo);
                            if (children2.length == 0) {
                                hijos += nodohijo.tags + ",";
                            }
                        })
                    }
                    else {
                        hijos += node.tags + ",";
                    }


                    document.getElementById("ContentPlaceHolder1_hfArbol").value = hijos;
                    getGraficas();

                    var parentId = $('#tree').treeview('getParent', node.nodeId).nodeId;
                    while (parentId != undefined) {
                        $('#tree').treeview('checkNode', [parentId, { silent: true }]);
                        parentId = getParents(parentId);
                    }
                });

                $('#tree').on('nodeUnchecked', function (event, node) {
                    var hijosSeleccionados = document.getElementById("ContentPlaceHolder1_hfArbol").value;
                    var hijos = "";
                    var children = getChildren(node);
                    $(children).each(function () {
                        $('#tree').treeview('uncheckNode', [this.nodeId, { silent: true }]);

                        //Aqui se obtienen los valores del arbol
                        var nodohijo = $('#tree').treeview('getNode', this.nodeId);
                        var children2 = getChildren(nodohijo);
                        if (children2.length == 0) {
                            hijos += nodohijo.tags + ",";
                        }
                    })

                    var hijosNuevos = hijosSeleccionados.replace(hijos, "");
                    document.getElementById("ContentPlaceHolder1_hfArbol").value = hijosNuevos;

                    //Aqui se deselecciona el padre cuando no tiene hijos seleccionados
                    var hijosDeseleccionados = 0;
                    var parentId = $('#tree').treeview('getParent', node.nodeId).nodeId;
                    var nodoPadre = $('#tree').treeview('getNode', parentId);
                    var children = getChildren(nodoPadre);

                    $(children).each(function () {
                        //hijosDeseleccionados = $('#tree').treeview('getUnchecked', this.nodeId);
                    })

                });
            }
            else {
                muestraMensajeGeneralSinBoton("Lo sentimos, el usuario no cuenta con privilegios disponibles.");
            }
        },
        error: function (err) {
            muestraMensajeGeneralSinBoton("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.");
        }, complete: function (data) {
            $("#gifCocaCola").hide();
        }
    });
}
//Obtiene los nodos hijo de un nodo determinado
function getChildren(node) {
    if (typeof node.nodes === "undefined") return [];
    var children = node.nodes;
    node.nodes.forEach(function (n) {
        children = children.concat(getChildren(n));
    });
    return children;
}

function getParents(node) {
    var parentId = $('#tree').treeview('getParent', node).nodeId;
    if (parentId != undefined) {
        return parentId;
    }
    else {
        return undefined;
    }
}

function getGraficas() {
    var fechas = document.getElementById('dateTimePickerRangeAtencionMP').value;
    var genero = document.getElementById('genero').value;
    var tipoConsulta = document.getElementById('tipoConsulta').value;
    var UnidadNegocio = document.getElementById('ContentPlaceHolder1_hfArbol').value;

    if (genero != "" && tipoConsulta != "" && UnidadNegocio != "") {
        var parametros = [];
        parametros[0] = fechas;
        parametros[1] = genero;
        parametros[2] = tipoConsulta;
        parametros[3] = UnidadNegocio;

        graficaTiposAtencion(parametros);
        graficaTiposEnfermedad(parametros);
        totalConsultasPorGenero(parametros);
        totalConsultasPorTipoConsulta(parametros);
        //resultadosArbol(parametros[3]);
    }
}

function getBase64Image(img) {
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

function graficaTiposAtencionVacia() {
    document.getElementById("imgGraficaCriterios").style.display = 'block';
    document.getElementById("piechartTiposAtencion").style.display = 'none';
    
    //var data1 = google.visualization.arrayToDataTable([['Tipos de atención', '%'],
    //                                                    ['', 100],
    //                                                    ['', 0],
    //                                                    ['', 0],
    //                                                    ['', 0],
    //                                                    ['', 0],
    //                                                    ['', 0],
    //                                                    ['', 0],
    //                                                    ['', 0],
    //                                                    ['', 0],
    //                                                    ['', 0],
    //                                                    ['', 0]

//] );
    // options permite dar formato a la gráfica.
    var options = {
        title: 'dd/mm/aaaa - dd/mm/aaaa',
        whidth: 400,
        heigth: 240,
        is3D: true,
        colors: ['#ffffff', '#ffffff', '#ffffff'],
        pieSliceText: 'label',
        hAxis: {
            viewWindowMode: 'explicit',
            viewWindow: {
                min: 0
            }
        },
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
    var chart = new google.visualization.BarChart(document.getElementById('piechartTiposAtencion'));
  //  chart.draw(data1, options);

    google.visualization.events.addListener(chart, 'ready', function () {
    });
}

function graficaTiposAtencion(parametros) {
    $(document).ready(function () {
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
                $("#gifCocaCola").show();
            },
            url: 'Servicios/ServiceReporteAtencionMedicaPrimaria.asmx/GenerarReporteTiposAtencion',
            dataType: 'json',
            data: JSON.stringify({ parametros: parametros }),
            success: function (data) {
                if (data.d.length > 0) {
                    document.getElementById("imgGraficaCriterios").style.display = 'none';
                    document.getElementById("piechartTiposAtencion").style.display = 'block';
                    var jString = JSON.stringify(data.d);

                    // Se elimina la primera y última doble comilla con la función 'substr'.
                    jString = jString.substr(1);
                    jString = jString.substr(0, jString.length - 1);

                    //'eval' convierte el jString en arreglo 'arr' para poder ser interpretado por el google visualizator.
                    var arr = eval('(' + jString + ')');

                    var data1 = google.visualization.arrayToDataTable(arr);

                    // options permite dar formato a la gráfica.
                    var options = {
                        title: parametros[0],
                        'width': 600,//650
                        'height': 450,//500
                        'left': 20,
                        is3D: true,
                        fontSize: 12,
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

                    cambioGraficaTiposAtencion(data1, options);

                    //google.visualization.events.addListener(chart, 'ready', function () {
                    //});

                    //Evento click encargado de generar el PDF de la gráfica.
                    $('#save-pdf').click(function (e) {
                        var doc = new jsPDF();
                        var imgString64 = getBase64Image(document.getElementById("imgADH"));//Llama a la rutina que conviete a base64.
                        doc.addImage(imgString64, 'JPEG', 0, 0, 0, 300)
                        doc.addImage(chart.getImageURI(), 0, 0)

                        doc.setTextColor(255, 87, 34);
                        doc.setFontSize(20)
                        doc.text(35, 30, 'Texto color azul cielo')  //La primera coordenada es horizontal, la segunda coordenada es vertical.

                        doc.setTextColor(0, 0, 0)
                        doc.setFontSize(40)
                        doc.text(50, 250, 'Ejemplo Graficon ADH')
                        doc.save('chart.pdf');
                        false;
                    });

                }
            },
            error: function (err) {
                muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
            }, complete: function (data) {
                $("#gifCocaCola").hide();
            }
        });
    });
}

function graficaTiposEnfermedadVacia() {
    document.getElementById("imgGraficaCriteriosTiposEnfermedad").style.display = 'block';
    document.getElementById("piechartTiposEnfermedad").style.display = 'none';
    //var data1 = google.visualization.arrayToDataTable([['Tipos de enfermedad', '%'],
    //                                                    ['', 100],
    //                                                    ['', 0],
    //                                                    ['', 0],
    //                                                    ['', 0],
    //                                                    ['', 0],
    //                                                    ['', 0],
    //                                                    ['', 0],
    //                                                    ['', 0],
    //                                                    ['', 0],
    //                                                    ['', 0],
    //                                                    ['', 0]
    //]);
    // options permite dar formato a la gráfica.
    var options = {
        title: 'dd/mm/aaaa - dd/mm/aaaa',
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
    var chart = new google.visualization.BarChart(document.getElementById('piechartTiposEnfermedad'));
   // chart.draw(data1, options);

    google.visualization.events.addListener(chart, 'ready', function () {
    });
}

function graficaTiposEnfermedad(parametros) {
    $(document).ready(function () {
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
                $("#gifCocaCola").show();
            },
            url: 'Servicios/ServiceReporteAtencionMedicaPrimaria.asmx/GenerarReporteTiposEnfermedad',
            dataType: 'json',
            data: JSON.stringify({ parametros: parametros }),
            success: function (data) {
                if (data.d.length > 0) {
                    document.getElementById("imgGraficaCriteriosTiposEnfermedad").style.display = 'none';
                    document.getElementById("piechartTiposEnfermedad").style.display = 'block';
                    var jString = JSON.stringify(data.d);

                    // Se elimina la primera y última doble comilla con la función 'substr'.
                    jString = jString.substr(1);
                    jString = jString.substr(0, jString.length - 1);

                    //'eval' convierte el jString en arreglo 'arr' para poder ser interpretado por el google visualizator.
                    var arr = eval('(' + jString + ')');

                    var data1 = google.visualization.arrayToDataTable(arr);

                    // options permite dar formato a la gráfica.
                    var options = {
                        title: parametros[0],
                        'width': 600,//650
                        //'height': 580,//600
                        'height': 700,//600
                        'left': 20,
                        'top': 20,
                        is3D: true,
                        fontSize: 10,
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

                    cambioGraficaTiposEnfermedad(data1, options);

                    //google.visualization.events.addListener(chart, 'ready', function () {
                    //});

                    //Evento click encargado de generar el PDF de la gráfica.
                    $('#save-pdf').click(function (e) {
                        var doc = new jsPDF();
                        var imgString64 = getBase64Image(document.getElementById("imgADH"));//Llama a la rutina que conviete a base64.
                        doc.addImage(imgString64, 'JPEG', 0, 0, 0, 300)
                        doc.addImage(chart.getImageURI(), 0, 0)

                        doc.setTextColor(255, 87, 34);
                        doc.setFontSize(20)
                        doc.text(35, 30, 'Texto color azul cielo')  //La primera coordenada es horizontal, la segunda coordenada es vertical.

                        doc.setTextColor(0, 0, 0)
                        doc.setFontSize(40)
                        doc.text(50, 250, 'Ejemplo Graficon ADH')
                        doc.save('chart.pdf');
                        false;
                    });
                }
            },
            error: function (err) {
                muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
            }, complete: function (data) {
                $("#gifCocaCola").hide();
            }
        });
    });
}

$(document).on('change', '#genero, #tipoConsulta', function () {
    graficaTiposAtencionVacia();
    graficaTiposEnfermedadVacia();
    $('#tree').treeview('uncheckAll');
});

$(document).on('click', '.applyBtn', function () {
    if ($('#dateTimePickerRangeAtencionMP').length) {
        $('#genero').val('');
        $('#tipoConsulta').val('');
        graficaTiposAtencionVacia();
        graficaTiposEnfermedadVacia();
        $('#tree').treeview('uncheckAll');
    }
});

function totalConsultasPorGenero(parametros) {
    document.getElementById("lblMasculinoTiposAtencion").innerHTML = 0;
    document.getElementById("lblFemeninoTiposAtencion").innerHTML = 0;
    document.getElementById("lblMasculinoTiposEnfermedad").innerHTML = 0;
    document.getElementById("lblFemeninoTiposEnfermedad").innerHTML = 0;
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
            $("#gifCocaCola").show();
        },
        url: 'Servicios/ServiceReporteAtencionMedicaPrimaria.asmx/ObtenerTotalesPorGenero',
        dataType: 'json',
        data: JSON.stringify({ parametros: parametros }),
        success: function (data) {

            if (data.d.length > 0) {
                data.d.forEach(function (element) {
                    if (element.DescGenero == "MASCULINO") {
                        document.getElementById("lblMasculinoTiposAtencion").innerHTML = element.IdGenero;
                        document.getElementById("lblMasculinoTiposEnfermedad").innerHTML = element.IdGenero;
                    }
                    else {
                        document.getElementById("lblFemeninoTiposAtencion").innerHTML = element.IdGenero;
                        document.getElementById("lblFemeninoTiposEnfermedad").innerHTML = element.IdGenero;
                    }
                });
            }
        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
        }, complete: function (data) {
            $("#gifCocaCola").hide();
        }
    });
}

function totalConsultasPorTipoConsulta(parametros) {
    document.getElementById("lblInicialTiposAtencion").innerHTML = 0;
    document.getElementById("lblSubsecuenteTiposAtencion").innerHTML = 0;
    document.getElementById("lblInicialTiposEnfermedad").innerHTML = 0;
    document.getElementById("lblSubsecuenteTiposEnfermedad").innerHTML = 0;
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
            $("#gifCocaCola").show();
        },
        url: 'Servicios/ServiceReporteAtencionMedicaPrimaria.asmx/ObtenerTotalesPorTipoConsulta',
        dataType: 'json',
        data: JSON.stringify({ parametros: parametros }),
        success: function (data) {

            if (data.d.length > 0) {
                data.d.forEach(function (element) {
                    if (element.descTipoConsulta == "Inicial") {
                        document.getElementById("lblInicialTiposAtencion").innerHTML = element.idTipoConsulta;
                        document.getElementById("lblInicialTiposEnfermedad").innerHTML = element.idTipoConsulta;
                    }
                    else {
                        document.getElementById("lblSubsecuenteTiposAtencion").innerHTML = element.idTipoConsulta;
                        document.getElementById("lblSubsecuenteTiposEnfermedad").innerHTML = element.idTipoConsulta;
                    }
                });
            }
        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
        }, complete: function (data) {
            $("#gifCocaCola").hide();
        }
    });
}

//function resultadosArbol(unidadesNegocio) {
//    //document.getElementById("ResultadoArbolTiposAtencion").innerHTML = "";
//    //document.getElementById("ResultadoArbolTiposEnfermedad").innerHTML = "";
//    $.ajax({
//        type: 'POST',
//        contentType: 'application/json;charset=utf-8',
//        beforeSend: function (xhr) {
//            xhr.setRequestHeader("Authorization", "Basic");
//        },
//        url: 'Servicios/ServiceReporteAtencionMedicaPrimaria.asmx/ObtenerResultadosArbol',
//        dataType: 'json',
//        data: JSON.stringify({ UnidadesNegocio: unidadesNegocio }),
//        success: function (data) {

//            if (data.d.length > 0) {
//                //document.getElementById("ResultadoArbolTiposAtencion").innerHTML = data.d;
//                //document.getElementById("ResultadoArbolTiposEnfermedad").innerHTML = data.d;
//            }
//        },
//        error: function (err) {
//            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
//        }
//    });
//}

function cambioGraficaTiposAtencion(data1, options) {
    var ddlOpcionTiposvisualizacion = document.getElementById('ddlGraficaTiposAtencion').value;
    if (ddlOpcionTiposvisualizacion == 0) {
        var chart = new google.visualization.BarChart(document.getElementById('piechartTiposAtencion'));
        chart.draw(data1, options);
        google.visualization.events.addListener(chart, 'ready', function () {
        });
    } else if (ddlOpcionTiposvisualizacion == 1) {
        var chart = new google.visualization.PieChart(document.getElementById('piechartTiposAtencion'));
        chart.draw(data1, options);
        google.visualization.events.addListener(chart, 'ready', function () {
        });
    } else if (ddlOpcionTiposvisualizacion == 3) {
        alert("seleccione un tipo de gráfica 1");
    }

    var content = '<img src="' + chart.getImageURI() + '">';
    $('#imagenesGraficas').empty();
    $('#imagenesGraficas').append(content);

}

function limpiarGraficasPdf() {
    $('#imagenesGraficas').empty();
}

function cambioGraficaTiposEnfermedad(data1, options) {
    var ddlOpcionTiposvisualizacion = document.getElementById('ddlGraficaTiposEnfermedad').value;
    if (ddlOpcionTiposvisualizacion == 0) {
        var chart = new google.visualization.BarChart(document.getElementById('piechartTiposEnfermedad'));
        chart.draw(data1, options);
    } else if (ddlOpcionTiposvisualizacion == 1) {
        var chart = new google.visualization.PieChart(document.getElementById('piechartTiposEnfermedad'));
        chart.draw(data1, options);
    } else if (ddlOpcionTiposvisualizacion == 3) {
        alert("seleccione un tipo de gráfica 1");
    }

    var content = '<img src="' + chart.getImageURI() + '">';
    $('#imagenesGraficas').append(content);
}

function ReporteExcel(tableID, filename) {
    var fechas = document.getElementById('dateTimePickerRangeAtencionMP').value;
    var genero = document.getElementById('genero').value;
    var tipoConsulta = document.getElementById('tipoConsulta').value;
    var UnidadNegocio = document.getElementById('ContentPlaceHolder1_hfArbol').value;

    if (genero != "" && tipoConsulta != "" && UnidadNegocio != "") {
        var parametros = [];
        parametros[0] = fechas;
        parametros[1] = genero;
        parametros[2] = tipoConsulta;
        parametros[3] = UnidadNegocio;

        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
                $("#gifCocaCola").show();
            },
            url: 'Servicios/ServiceReporteAtencionMedicaPrimaria.asmx/EnfermedadesGeneralesExcel',
            dataType: 'json',
            data: JSON.stringify({ parametros: parametros }),
            success: function (data) {

                //pintar la tabla
                $("#tablaEnfermedades").append(data.d);

                var uri = 'data:application/vnd.ms-excel;base64,'
                 , template = '<html xmlns:o="urn:schemas-microsoft-com:office:office" xmlns:x="urn:schemas-microsoft-com:office:excel" xmlns="http://www.w3.org/TR/REC-html40"><meta http-equiv="content-type" content="application/vnd.ms-excel; charset=UTF-8"><head><!--[if gte mso 9]><xml><x:ExcelWorkbook><x:ExcelWorksheets><x:ExcelWorksheet><x:Name>{worksheet}</x:Name><x:WorksheetOptions><x:DisplayGridlines/></x:WorksheetOptions></x:ExcelWorksheet></x:ExcelWorksheets></x:ExcelWorkbook></xml><![endif]--></head><body><table>{table}</table></body></html>'
                 , base64 = function (s) { return window.btoa(unescape(encodeURIComponent(s))) }
                 , format = function (s, c) { return s.replace(/{(\w+)}/g, function (m, p) { return c[p]; }) }

                var table = document.getElementById(tableID);
                var name = "EnfermedadesGenerales";
                if (!table.nodeType) table = document.getElementById(table)
                var ctx = { worksheet: name || 'Worksheet', table: table.innerHTML }
                var now = new Date();
                var downloadLink = window.document.createElement('a');
                var contentTypeHeader = "application/vnd.ms-excel";
                downloadLink.href = window.URL.createObjectURL(new Blob([format(template, ctx)], { type: contentTypeHeader }));
                downloadLink.download = 'Reporte de atención médica primaria_' + now.format("dd/MM/yyyy") + '.xls';
                document.body.appendChild(downloadLink);
                downloadLink.click();
                document.body.removeChild(downloadLink);
                //window.location.href = uri + base64(format(template, ctx))
            },
            error: function (err) {
                //muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);

            }, complete: function (data) {
                $("#gifCocaCola").hide();
            }
        });
    }
    else
    {
        muestraMensajeGeneralSinBoton("Es necesario llenar los campos obligatorios.");
    }


}

function ReportePdf() {
    var fechas = document.getElementById('dateTimePickerRangeAtencionMP').value;
    var genero = document.getElementById('genero').value;
    var tipoConsulta = document.getElementById('tipoConsulta').value;
    var UnidadNegocio = document.getElementById('ContentPlaceHolder1_hfArbol').value;
    

    if (genero != "" && tipoConsulta != "" && UnidadNegocio != "") {
        var parametros = [];
        parametros[0] = fechas;
        parametros[1] = genero;
        parametros[2] = tipoConsulta;
        parametros[3] = UnidadNegocio;

        var doc = new jsPDF('p', 'pt', 'a4', false) /* Creates a new Document*/
        try {
            var GeneroMasculino = document.getElementById('lblMasculinoTiposAtencion');
            var GeneroFemenino = document.getElementById('lblFemeninoTiposAtencion');
            ObtenerAreasSaludReportePdf(parametros);

            var DataAreasSalud = document.getElementById('ContentPlaceHolder1_hfAreasSalud').value;


            var imageTags = $('#imagenesGraficas img');
            var encabezado = getBase64Image(document.getElementById("encabezadopdf"));
            doc.addImage(encabezado, 'jpg', 0, 0, 600, 100, undefined, 'none');
            var Titulos = ['Tipos de atención: ', 'Tipos de enfermedad: '];

            doc.setFontSize(12); /* Define font size for the document */

            var textoGeneros = '';
            textoGeneros += 'Femeninos: ' + GeneroFemenino.innerHTML;
            textoGeneros += ' Masculinos: ' + GeneroMasculino.innerHTML;


            doc.setTextColor(255, 87, 34);
            doc.text(380, 115, fechas);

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
            

            doc.setTextColor(109, 109, 109);

            var yAxis = 165;
            var yAxisTittle = 155;

            var someText = 'Gráfica ' + Titulos[0] + ' ' + textoGeneros;
            doc.text(155, yAxisTittle, someText);

            doc.addImage(imageTags[0], 'png', 120, yAxis, 340, 290, undefined, 'none');


            yAxis = yAxis + 360; /* Update yAxis */
            yAxisTittle = yAxisTittle + 360;

            someText = 'Gráfica ' + Titulos[1] + ' ' + textoGeneros;
            doc.text(155, yAxisTittle, someText);

            doc.addImage(imageTags[1], 'png', 120, yAxis, 340, 290, undefined, 'none');


            var now = new Date();
            doc.save('Reporte de atención médica primaria_' + now.format("dd/MM/yyyy") + '.pdf') /* Prompts user to save file on his/her machine */
        }
        catch (e) {
            doc.text(120, yAxis + 30, 'SOME ERROR OCCURRED WHILE ADDING IMAGE');
            yAxis = yAxis + 50 /* Update yAxis */
        }
    } else {
        muestraMensajeGeneralSinBoton("Es necesario llenar los campos obligatorios.");
    }
}

function ObtenerAreasSaludReportePdf(parametros) {
    $.ajax({
        async: false,
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
            $("#gifCocaCola").show();
        },
        url: 'Servicios/ServiceReporteAtencionMedicaPrimaria.asmx/ObtenerAreasSaludReportePdf',
        dataType: 'json',
        data: JSON.stringify({ parametros: parametros }),
        success: function (data) {

            if (data.d.length > 0) {
                document.getElementById('ContentPlaceHolder1_hfAreasSalud').value = data.d;
            }
        },
        error: function (err) {
            muestraMensajeGeneralSinBoton("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.");
        }, complete: function (data) {
            $("#gifCocaCola").hide();
        }
    });
}