/*Obtiene la pirámide de visualización dependiendo 
de los permisos que tiene el usuario y agrega los 
eventos para seleccionar un nodo como activo o inactivo*/
function obtenerInfoVisualizacionUsuario() {
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
            $("#gifCocaCola").show();
        },
        url: 'Servicios/ServiceReporteIndicadores.asmx/TablaPiramidePermisosIndicadores',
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
                    } else {
                        hijos += node.tags + ",";
                    }

                    document.getElementById("ContentPlaceHolder1_hfArbol").value = hijos;
                    getGraficasIndicadores();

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
            } else {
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
/*Obtiene los nodos hijo de un nodo determinado*/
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

function getSubCategoriaIndicadores(categoria) {
    switch (categoria.id) {
        case 'chkAntiguedad':
            if (categoria.checked) {
                document.getElementById('divAntiguedad').style.display = 'block';
                document.getElementById('chkTodos').checked = false;
                $('#ddlAntiguedad').val("");
            } else {
                document.getElementById('divAntiguedad').style.display = 'none';
            }
            break;
        case 'chkEdad':
            if (categoria.checked) {
                document.getElementById('divEdad').style.display = 'block';
                document.getElementById('chkTodos').checked = false;
                $('#ddlEdad').val("");
            } else {
                document.getElementById('divEdad').style.display = 'none';
            }
            break;
        case 'chkEscolaridad':
            if (categoria.checked) {
                document.getElementById('divEscolaridad').style.display = 'block';
                document.getElementById('chkTodos').checked = false;
                $('#ddlEscolaridad').val("");
            } else {
                document.getElementById('divEscolaridad').style.display = 'none';
            }
            break;
        case 'chkEstadoCivil':
            if (categoria.checked) {
                document.getElementById('divEstadoCivil').style.display = 'block';
                document.getElementById('chkTodos').checked = false;
                $('#ddlEstadoCivil').val("");
            } else {
                document.getElementById('divEstadoCivil').style.display = 'none';
            }
            break;
        case 'chkTodos':
            document.getElementById('divAntiguedad').style.display = 'none';
            document.getElementById('divEdad').style.display = 'none';
            document.getElementById('divEscolaridad').style.display = 'none';
            document.getElementById('divEstadoCivil').style.display = 'none';
            $('#ddlAntiguedad').val("");
            $('#ddlEdad').val("");
            $('#ddlEscolaridad').val("");
            $('#ddlEstadoCivil').val("");
            document.getElementById('chkAntiguedad').checked = false;
            document.getElementById('chkEdad').checked = false;
            document.getElementById('chkEscolaridad').checked = false;
            document.getElementById('chkEstadoCivil').checked = false;
            getGraficasIndicadores();
            break;
    }
}

function obtenerFiltroAntiguedad() {
    var i = 1;
    var ddlFiltroAntiguedad = document.getElementById('ddlAntiguedad');

    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
            $("#gifCocaCola").show();
        },
        url: 'Servicios/ServiceReporteIndicadores.asmx/ObtenerCatalogoAntiguedad',
        dataType: 'json',
        data: JSON.stringify({}),
        success: function (data) {

            if (data.d.length > 0) {
                data.d.forEach(function (element) {
                    ddlFiltroAntiguedad.options[i] = new Option(element.DescCatAntiguedad, element.IdCatAntiguedad);
                    i += 1;
                });
            }
        },
        error: function (err) {
        }, complete: function (data) {
            $("#gifCocaCola").hide();
        }
    });
}

function obtenerFiltroEdad() {
    var i = 1;
    var ddlFiltroEdad = document.getElementById('ddlEdad');

    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
            $("#gifCocaCola").show();
        },
        url: 'Servicios/ServiceReporteIndicadores.asmx/ObtenerCatalogoEdad',
        dataType: 'json',
        data: JSON.stringify({}),
        success: function (data) {

            if (data.d.length > 0) {
                data.d.forEach(function (element) {
                    ddlFiltroEdad.options[i] = new Option(element.DescCatEdad, element.IdCatEdad);
                    i += 1;
                });
            }
        },
        error: function (err) {
        }, complete: function (data) {
            $("#gifCocaCola").hide();
        }
    });
}

function obtenerFiltroEscolaridad() {
    var i = 1;
    var ddlFiltroEscolaridad = document.getElementById('ddlEscolaridad');

    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
            $("#gifCocaCola").show();
        },
        url: 'Servicios/ServiceReporteIndicadores.asmx/ObtenerCatalogoEscolaridades',
        dataType: 'json',
        data: JSON.stringify({}),
        success: function (data) {

            if (data.d.length > 0) {
                data.d.forEach(function (element) {
                    ddlFiltroEscolaridad.options[i] = new Option(element.DescCatEscolaridad, element.IdCatEscolaridad);
                    i += 1;
                });
            }
        },
        error: function (err) {
        }, complete: function (data) {
            $("#gifCocaCola").hide();
        }
    });
}

function obtenerFiltroEstadoCivil() {
    var i = 1;
    var ddlFiltroEstadocivil = document.getElementById('ddlEstadoCivil');

    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
            $("#gifCocaCola").show();
        },
        url: 'Servicios/ServiceReporteIndicadores.asmx/ObtenerCatalogoEstadoCivil',
        dataType: 'json',
        data: JSON.stringify({}),
        success: function (data) {

            if (data.d.length > 0) {
                data.d.forEach(function (element) {
                    ddlFiltroEstadocivil.options[i] = new Option(element.DescCatEstadoCivil, element.IdCatEstadoCivil);
                    i += 1;
                });
            }
        },
        error: function (err) {
        }, complete: function (data) {
            $("#gifCocaCola").hide();
        }
    });
}

function getGraficasIndicadores() {
    var fechas = document.getElementById('dateTimePickerRangeIndicadores').value;
    var genero = document.getElementById('ddlGeneroIndicadores').value;
    var subcategoriaAntiguedad = '';
    var subcategoriaEdad = '';
    var subcategoriaEscolaridad = '';
    var subcategoriaEstadoCivil = '';

    if (!document.getElementById('chkTodos').checked) {
        if (document.getElementById('chkAntiguedad').checked && document.getElementById('ddlAntiguedad').value != '') {
            var ddlAntiguedad = document.getElementById('ddlAntiguedad');
            subcategoriaAntiguedad = ddlAntiguedad.options[ddlAntiguedad.selectedIndex].text;
        }
        if (document.getElementById('chkEdad').checked && document.getElementById('ddlEdad').value != '') {
            var ddlEdad = document.getElementById('ddlEdad');
            subcategoriaEdad = ddlEdad.options[ddlEdad.selectedIndex].text;
        }
        if (document.getElementById('chkEscolaridad').checked && document.getElementById('ddlEscolaridad').value != '') {
            var ddlEscolaridad = document.getElementById('ddlEscolaridad');
            subcategoriaEscolaridad = ddlEscolaridad.value;
        }
        if (document.getElementById('chkEstadoCivil').checked && document.getElementById('ddlEstadoCivil').value != '') {
            var ddlEstadoCivil = document.getElementById('ddlEstadoCivil');
            subcategoriaEstadoCivil = ddlEstadoCivil.value;
        }
    }

    var UnidadNegocio = document.getElementById('ContentPlaceHolder1_hfArbol').value;

    if (genero != "" && UnidadNegocio != "") {
        if (document.getElementById('chkAntiguedad').checked || document.getElementById('chkEdad').checked || document.getElementById('chkEscolaridad').checked || document.getElementById('chkEstadoCivil').checked || document.getElementById('chkTodos').checked) {
            var parametros = [];
            parametros[0] = fechas;
            parametros[1] = genero;
            parametros[2] = subcategoriaAntiguedad;
            parametros[3] = subcategoriaEdad;
            parametros[4] = subcategoriaEscolaridad;
            parametros[5] = subcategoriaEstadoCivil;
            parametros[6] = UnidadNegocio;

            document.getElementById("infoGeneros").style.display = 'block';

            enviarPeticionesGraficas(parametros);
        }
    }
}

/*Se genera grafica de tipo examen*/
function graficaTiposExamen(parametros) {

    //mandamos a traer los generos
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
            $("#gifCocaCola").show();
        },
        url: 'Servicios/ServiceReporteIndicadores.asmx/ObtenerTotalesPorGenero',
        dataType: 'json',
        data: JSON.stringify({ parametros: parametros, nameStore: "Spr_ReporteGlobalTipoExamenGenero" }),
        success: function (data) {
            if (data.d.length > 0) {
                data.d.forEach(function (element) {
                    if (element.DescGenero == "MASCULINO") $("#lblMasculinoTipoExamen").html(element.IdGenero);
                    else $("#lblFemeninoTipoExamen").html(element.IdGenero);
                });
                $.ajax({
                    type: 'POST',
                    contentType: 'application/json;charset=utf-8',
                    beforeSend: function (xhr) {
                        xhr.setRequestHeader("Authorization", "Basic");
                        $("#gifCocaCola").show();
                    },
                    url: 'Servicios/ServiceReporteIndicadores.asmx/Generargraficas',
                    dataType: 'json',
                    data: JSON.stringify({ parametros: parametros, nameStore: "Spr_ReporteGlobalTipoExamen" }),
                    success: function (data) {
                        if (data.d.length > 0) {
                            document.getElementById("ImgGraficaResultadosTiposExamen").style.display = 'none';
                            document.getElementById("piechartTiposExamen").style.display = 'block';
                            document.getElementById("txtTipoExamen").style.display = 'none';

                            var jString = JSON.stringify(data.d);

                            // Se elimina la primera y última doble comilla con la función 'substr'.
                            jString = jString.substr(1);
                            jString = jString.substr(0, jString.length - 1);

                            //'eval' convierte el jString en arreglo 'arr' para poder ser interpretado por el google visualizator.
                            var arr = eval('(' + jString + ')');
                            var data1 = google.visualization.arrayToDataTable(arr);

                            // options permite dar formato a la gráfica.
                            var options = {
                                title: "Tipo de exámen",
                                titleTextStyle: {
                                    fontSize: 12,
                                },
                                'width': 380,
                                'height': 250,
                                legend: { position: 'top', maxLines: 3 },
                                bar: { groupWidth: '75%' },
                                fontSize: 10,
                                colors: ['#ff5722', '#ffa822', '#ffbd58', '#ffd78c', '#a2a2a2', '#848484', '#6e6e6e', '#5d5d5d', '#4a4a4a'],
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

                            var chart = new google.visualization.ColumnChart(document.getElementById('piechartTiposExamen'));
                            chart.draw(data1, options);
                            google.visualization.events.addListener(chart, 'ready', function () {
                            });
                            $('#imagenesGraficasTipoExamen').attr('src', chart.getImageURI());
                        }
                    },
                    error: function (err) {
                    }, complete: function (data) {
                        $("#gifCocaCola").hide();
                    }
                });
            } else {
                document.getElementById("ImgGraficaResultadosTiposExamen").style.display = 'block';
                document.getElementById("piechartTiposExamen").style.display = 'none';
                document.getElementById("txtTipoExamen").style.display = 'block';
                $("#lblMasculinoTipoExamen").html(0);
                $("#lblFemeninoTipoExamen").html(0);
            }

        },
        error: function (err) {
        }, complete: function (data) {
            $("#gifCocaCola").hide();
        }
    });
}

/*Se genera grafica de resultado examen*/
function graficaResultadosExamenes(parametros) {

    //mandamos a traer los generos
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
            $("#gifCocaCola").show();
        },
        url: 'Servicios/ServiceReporteIndicadores.asmx/ObtenerTotalesPorGenero',
        dataType: 'json',
        data: JSON.stringify({ parametros: parametros, nameStore: "Spr_ReporteGlobalResultadoExamenGenero" }),
        success: function (data) {
            if (data.d.length > 0) {
                data.d.forEach(function (element) {
                    if (element.DescGenero == "MASCULINO") $("#lblMasculinoResultadoExamen").html(element.IdGenero);
                    else $("#lblFemeninoResultadoExamen").html(element.IdGenero);
                });
                $.ajax({
                    type: 'POST',
                    contentType: 'application/json;charset=utf-8',
                    beforeSend: function (xhr) {
                        xhr.setRequestHeader("Authorization", "Basic");
                        $("#gifCocaCola").show();
                    },
                    url: 'Servicios/ServiceReporteIndicadores.asmx/Generargraficas',
                    dataType: 'json',
                    data: JSON.stringify({ parametros: parametros, nameStore: "Spr_ReporteGlobalResultadoExamen" }),
                    success: function (data) {
                        if (data.d.length > 0) {
                            document.getElementById("ImgGraficaResultadosExamenes").style.display = 'none';
                            document.getElementById("piechartResultadosExamenes").style.display = 'block';
                            document.getElementById("txtResultadoExamen").style.display = 'none';
                            var jString = JSON.stringify(data.d);

                            // Se elimina la primera y última doble comilla con la función 'substr'.
                            jString = jString.substr(1);
                            jString = jString.substr(0, jString.length - 1);

                            //'eval' convierte el jString en arreglo 'arr' para poder ser interpretado por el google visualizator.
                            var arr = eval('(' + jString + ')');

                            var data1 = google.visualization.arrayToDataTable(arr);

                            // options permite dar formato a la gráfica.
                            var options = {
                                title: "Resultados de exámenes EMP",
                                'width': 380,
                                'height': 250,
                                is3D: true,
                                fontSize: 10,
                                colors: ['#ff5722', '#ffa822', '#ffbd58', '#ffd78c', '#a2a2a2', '#848484', '#6e6e6e', '#5d5d5d', '#4a4a4a'],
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

                            var chart = new google.visualization.ColumnChart(document.getElementById('piechartResultadosExamenes'));
                            chart.draw(data1, options);
                            google.visualization.events.addListener(chart, 'ready', function () {
                            });
                            $('#imagenesGraficasResultadosExamenes').attr('src', chart.getImageURI());
                        }
                    },
                    error: function (err) {
                    }, complete: function (data) {
                        $("#gifCocaCola").hide();
                    }
                });
            } else {
                document.getElementById("ImgGraficaResultadosExamenes").style.display = 'block';
                document.getElementById("piechartResultadosExamenes").style.display = 'none';
                document.getElementById("txtResultadoExamen").style.display = 'block';
                $("#lblMasculinoResultadoExamen").html(0);
                $("#lblFemeninoResultadoExamen").html(0);
            }

        },
        error: function (err) {
        }, complete: function (data) {
            $("#gifCocaCola").hide();
        }
    });
}

/*Se genera grafica de resultado examen*/
function graficaResultadosExamenesEMC(parametros) {

    //mandamos a traer los generos
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
            $("#gifCocaCola").show();
        },
        url: 'Servicios/ServiceReporteIndicadores.asmx/ObtenerTotalesPorGenero',
        dataType: 'json',
        data: JSON.stringify({ parametros: parametros, nameStore: "Spr_ReporteGlobalResultadoExamenGeneroEMC" }),
        success: function (data) {
            if (data.d.length > 0) {
                data.d.forEach(function (element) {

                    if (element.DescGenero == "MASCULINO") $("#lblMasculinoResultadoExamenEMC").html(element.IdGenero);
                    else $("#lblFemeninoResultadoExamenEMC").html(element.IdGenero);
                });
                $.ajax({
                    type: 'POST',
                    contentType: 'application/json;charset=utf-8',
                    beforeSend: function (xhr) {
                        xhr.setRequestHeader("Authorization", "Basic");
                        $("#gifCocaCola").show();
                    },
                    url: 'Servicios/ServiceReporteIndicadores.asmx/Generargraficas',
                    dataType: 'json',
                    data: JSON.stringify({ parametros: parametros, nameStore: "Spr_ReporteGlobalResultadoExamenEMC" }),
                    success: function (data) {
                        if (data.d.length > 0) {
                            document.getElementById("ImgGraficaResultadosExamenesEMC").style.display = 'none';
                            document.getElementById("piechartResultadosExamenesEMC").style.display = 'block';
                            document.getElementById("txtResultadoExamenEMC").style.display = 'none';
                            var jString = JSON.stringify(data.d);

                            // Se elimina la primera y última doble comilla con la función 'substr'.
                            jString = jString.substr(1);
                            jString = jString.substr(0, jString.length - 1);

                            //'eval' convierte el jString en arreglo 'arr' para poder ser interpretado por el google visualizator.
                            var arr = eval('(' + jString + ')');

                            var data1 = google.visualization.arrayToDataTable(arr);

                            // options permite dar formato a la gráfica.
                            var options = {
                                title: "Resultados de exámenes EMC",
                                'width': 380,
                                'height': 250,
                                is3D: true,
                                fontSize: 10,
                                colors: ['#ff5722', '#ffa822', '#ffbd58', '#ffd78c', '#a2a2a2', '#848484', '#6e6e6e', '#5d5d5d', '#4a4a4a'],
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

                            var chart = new google.visualization.ColumnChart(document.getElementById('piechartResultadosExamenesEMC'));
                            chart.draw(data1, options);
                            google.visualization.events.addListener(chart, 'ready', function () {
                            });
                            $('#imagenesGraficasResultadosExamenesEMC').attr('src', chart.getImageURI());
                        }
                    },
                    error: function (err) {
                    }, complete: function (data) {
                        $("#gifCocaCola").hide();
                    }
                });
            } else {
                document.getElementById("ImgGraficaResultadosExamenesEMC").style.display = 'block';
                document.getElementById("piechartResultadosExamenesEMC").style.display = 'none';
                document.getElementById("txtResultadoExamenEMC").style.display = 'block';
                $("#lblMasculinoResultadoExamenEMC").html(0);
                $("#lblFemeninoResultadoExamenEMC").html(0);
            }

        },
        error: function (err) {
        }, complete: function (data) {
            $("#gifCocaCola").hide();
        }
    });
}

/*Se genera grafica grados de salud EMC*/
function graficaGradosSaludEMC(parametros) {
    //mandamos a traer los generos
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
            $("#gifCocaCola").show();
        },
        url: 'Servicios/ServiceReporteIndicadores.asmx/ObtenerTotalesPorGenero',
        dataType: 'json',
        data: JSON.stringify({ parametros: parametros, nameStore: "Spr_ReporteGlobalGradosSaludEMCGenero" }),
        success: function (data) {
            if (data.d.length > 0) {
                data.d.forEach(function (element) {
                    if (element.DescGenero == "MASCULINO") $("#lblMasculinoResultadoEMC").html(element.IdGenero);
                    else $("#lblFemeninoResultadoEMC").html(element.IdGenero);
                });

                $.ajax({
                    type: 'POST',
                    contentType: 'application/json;charset=utf-8',
                    beforeSend: function (xhr) {
                        xhr.setRequestHeader("Authorization", "Basic");
                        $("#gifCocaCola").show();
                    },
                    url: 'Servicios/ServiceReporteIndicadores.asmx/Generargraficas',
                    dataType: 'json',
                    data: JSON.stringify({ parametros: parametros, nameStore: "Spr_ReporteGlobalGradosSaludEMC" }),
                    success: function (data) {
                        if (data.d.length > 0) {
                            document.getElementById("ImgGraficaResultadosGradosSaludEMC").style.display = 'none';
                            document.getElementById("piechartGradosSaludEMC").style.display = 'block';
                            document.getElementById("txtEMC").style.display = 'none';
                            var jString = JSON.stringify(data.d);

                            // Se elimina la primera y última doble comilla con la función 'substr'.
                            jString = jString.substr(1);
                            jString = jString.substr(0, jString.length - 1);

                            //'eval' convierte el jString en arreglo 'arr' para poder ser interpretado por el google visualizator.
                            var arr = eval('(' + jString + ')');

                            var data1 = google.visualization.arrayToDataTable(arr);
                            // options permite dar formato a la gráfica.
                            var options = {
                                title: "Grados de salud EMC",
                                'width': 380,
                                'height': 250,
                                fontSize: 10,
                                colors: ['#ff5722', '#ffa822', '#ffbd58', '#ffd78c', '#a2a2a2', '#848484', '#6e6e6e', '#5d5d5d', '#4a4a4a'],
                                pieHole: 0.5,
                                pieSliceText: 'none',
                            };

                            var chart = new google.visualization.PieChart(document.getElementById('piechartGradosSaludEMC'));
                            chart.draw(data1, options);
                            google.visualization.events.addListener(chart, 'ready', function () {
                            });

                            $('#imagenesGraficasGradosSaludEMC').attr('src', chart.getImageURI());
                        }
                    },
                    error: function (err) {
                    }, complete: function (data) {
                        $("#gifCocaCola").hide();
                    }
                });
            } else {
                document.getElementById("ImgGraficaResultadosGradosSaludEMC").style.display = 'block';
                document.getElementById("piechartGradosSaludEMC").style.display = 'none';
                document.getElementById("txtEMC").style.display = 'block';
                $("#lblMasculinoResultadoEMC").html(0);
                $("#lblFemeninoResultadoEMC").html(0);
            }

        },
        error: function (err) {
        }, complete: function (data) {
            $("#gifCocaCola").hide();
        }
    });

}

/*Se genera grafica grados de salud EMP*/
function graficaGradosSaludEMP(parametros) {
    //mandamos a traer los generos
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
            $("#gifCocaCola").show();
        },
        url: 'Servicios/ServiceReporteIndicadores.asmx/ObtenerTotalesPorGenero',
        dataType: 'json',
        data: JSON.stringify({ parametros: parametros, nameStore: "Spr_ReporteGlobalGradosSaludEMPGenero" }),
        success: function (data) {
            if (data.d.length > 0) {
                data.d.forEach(function (element) {
                    if (element.DescGenero == "MASCULINO") $("#lblMasculinoResultadoEMP").html(element.IdGenero);
                    else $("#lblFemeninoResultadoEMP").html(element.IdGenero);
                });
                $.ajax({
                    type: 'POST',
                    contentType: 'application/json;charset=utf-8',
                    beforeSend: function (xhr) {
                        xhr.setRequestHeader("Authorization", "Basic");
                        $("#gifCocaCola").show();
                    },
                    url: 'Servicios/ServiceReporteIndicadores.asmx/Generargraficas',
                    dataType: 'json',
                    data: JSON.stringify({ parametros: parametros, nameStore: "Spr_ReporteGlobalGradosSaludEMP" }),
                    success: function (data) {
                        if (data.d.length > 0) {
                            document.getElementById("ImgGraficaResultadosGradosSaludEMP").style.display = 'none';
                            document.getElementById("piechartGradosSaludEMP").style.display = 'block';
                            document.getElementById("txtEMP").style.display = 'none';
                            var jString = JSON.stringify(data.d);

                            // Se elimina la primera y última doble comilla con la función 'substr'.
                            jString = jString.substr(1);
                            jString = jString.substr(0, jString.length - 1);

                            //'eval' convierte el jString en arreglo 'arr' para poder ser interpretado por el google visualizator.
                            var arr = eval('(' + jString + ')');
                            var data1 = google.visualization.arrayToDataTable(arr);
                            // options permite dar formato a la gráfica.
                            var options = {
                                title: "Grados de salud EMP",
                                'width': 380,
                                'height': 250,
                                fontSize: 10,
                                colors: ['#ff5722', '#ffa822', '#ffbd58', '#ffd78c', '#a2a2a2', '#848484', '#6e6e6e', '#5d5d5d', '#4a4a4a'],
                                pieHole: 0.5,
                                pieSliceText: 'none',
                            };

                            var chart = new google.visualization.PieChart(document.getElementById('piechartGradosSaludEMP'));
                            chart.draw(data1, options);
                            google.visualization.events.addListener(chart, 'ready', function () {
                            });
                            $('#imagenesGraficasGradosSaludEMP').attr('src', chart.getImageURI());
                        }
                    },
                    error: function (err) {
                    }, complete: function (data) {
                        $("#gifCocaCola").hide();
                    }
                });
            } else {
                document.getElementById("ImgGraficaResultadosGradosSaludEMP").style.display = 'block';
                document.getElementById("piechartGradosSaludEMP").style.display = 'none';
                document.getElementById("txtEMP").style.display = 'block';
                $("#lblMasculinoResultadoEMP").html(0);
                $("#lblFemeninoResultadoEMP").html(0);
            }

        },
        error: function (err) {
        }, complete: function (data) {
            $("#gifCocaCola").hide();
        }
    });

}

/*Se genera grafica diagnostico clinico*/
function graficaDiagnosticoClinico(parametros) {
    //mandamos a traer los generos
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
            $("#gifCocaCola").show();
        },
        url: 'Servicios/ServiceReporteIndicadores.asmx/ObtenerTotalesPorGenero',
        dataType: 'json',
        data: JSON.stringify({ parametros: parametros, nameStore: "Spr_ReporteGlobalDiagnosticoClinicoGenero" }),
        success: function (data) {
            if (data.d.length > 0) {
                data.d.forEach(function (element) {
                    if (element.DescGenero == "MASCULINO") $("#lblMasculinoDiagnosticoClinico").html(element.IdGenero);
                    else $("#lblFemeninoDiagnosticoClinico").html(element.IdGenero);
                });
                $.ajax({
                    type: 'POST',
                    contentType: 'application/json;charset=utf-8',
                    beforeSend: function (xhr) {
                        xhr.setRequestHeader("Authorization", "Basic");
                        $("#gifCocaCola").show();
                    },
                    url: 'Servicios/ServiceReporteIndicadores.asmx/Generargraficas',
                    dataType: 'json',
                    data: JSON.stringify({ parametros: parametros, nameStore: "Spr_ReporteGlobalDiagnosticoClinico" }),
                    success: function (data) {
                        if (data.d.length > 0) {
                            document.getElementById("ImgGraficaResultadosDiagnosticoClinico").style.display = 'none';
                            document.getElementById("piechartDiagnosticoClinico").style.display = 'block';
                            document.getElementById("txtDiagnosticoClinico").style.display = 'none';
                            var jString = JSON.stringify(data.d);

                            // Se elimina la primera y última doble comilla con la función 'substr'.
                            jString = jString.substr(1);
                            jString = jString.substr(0, jString.length - 1);

                            //'eval' convierte el jString en arreglo 'arr' para poder ser interpretado por el google visualizator.
                            var arr = eval('(' + jString + ')');

                            var data1 = google.visualization.arrayToDataTable(arr);


                            // options permite dar formato a la gráfica.
                            var options = {
                                title: "Diagnóstico Clínico",
                                'width': 380,
                                'height': 250,
                                fontSize: 10,
                                colors: ['#ff5722', '#ffa822', '#ffbd58', '#ffd78c', '#a2a2a2', '#848484', '#6e6e6e', '#5d5d5d', '#4a4a4a'],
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

                            var chart = new google.visualization.BarChart(document.getElementById('piechartDiagnosticoClinico'));
                            chart.draw(data1, options);
                            google.visualization.events.addListener(chart, 'ready', function () {
                            });
                            $('#imagenesGraficasDiagnosticoClinico').attr('src', chart.getImageURI());
                        }
                    },
                    error: function (err) {
                    }, complete: function (data) {
                        $("#gifCocaCola").hide();
                    }
                });
            } else {
                document.getElementById("ImgGraficaResultadosDiagnosticoClinico").style.display = 'block';
                document.getElementById("piechartDiagnosticoClinico").style.display = 'none';
                document.getElementById("txtDiagnosticoClinico").style.display = 'block';
                $("#lblMasculinoDiagnosticoClinico").html(0);
                $("#lblFemeninoDiagnosticoClinico").html(0);
            }

        },
        error: function (err) {
        }, complete: function (data) {
            $("#gifCocaCola").hide();
        }
    });
}

/*Se genera grafica colesterol*/
function graficaColesterol(parametros) {
    //mandamos a traer los generos
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
            $("#gifCocaCola").show();
        },
        url: 'Servicios/ServiceReporteIndicadores.asmx/ObtenerTotalesPorGenero',
        dataType: 'json',
        data: JSON.stringify({ parametros: parametros, nameStore: "Spr_ReporteGlobalReferenciaColesterolGenero" }),
        success: function (data) {
            if (data.d.length > 0) {
                data.d.forEach(function (element) {
                    if (element.DescGenero == "MASCULINO") $("#lblMasculinoColesterol").html(element.IdGenero);
                    else $("#lblFemeninoColesterol").html(element.IdGenero);
                });
                $.ajax({
                    type: 'POST',
                    contentType: 'application/json;charset=utf-8',
                    beforeSend: function (xhr) {
                        xhr.setRequestHeader("Authorization", "Basic");
                        $("#gifCocaCola").show();
                    },
                    url: 'Servicios/ServiceReporteIndicadores.asmx/Generargraficas',
                    dataType: 'json',
                    data: JSON.stringify({ parametros: parametros, nameStore: "Spr_ReporteGlobalReferenciaColesterol" }),
                    success: function (data) {
                        if (data.d.length > 0) {
                            document.getElementById("ImgGraficaResultadosColesterol").style.display = 'none';
                            document.getElementById("piechartColesterol").style.display = 'block';
                            document.getElementById("txtColesterol").style.display = 'none';
                            var jString = JSON.stringify(data.d);

                            // Se elimina la primera y última doble comilla con la función 'substr'.
                            jString = jString.substr(1);
                            jString = jString.substr(0, jString.length - 1);

                            //'eval' convierte el jString en arreglo 'arr' para poder ser interpretado por el google visualizator.
                            var arr = eval('(' + jString + ')');
                            var data1 = google.visualization.arrayToDataTable(arr);

                            // options permite dar formato a la gráfica.
                            var options = {
                                title: "Colesterol",
                                'width': 380,
                                'height': 250,
                                fontSize: 10,
                                colors: ['#ff5722', '#ffa822', '#ffbd58', '#ffd78c', '#a2a2a2', '#848484', '#6e6e6e', '#5d5d5d', '#4a4a4a'],
                                pieSliceText: 'none',
                            };

                            var chart = new google.visualization.PieChart(document.getElementById('piechartColesterol'));
                            chart.draw(data1, options);
                            google.visualization.events.addListener(chart, 'ready', function () {
                            });

                            $('#imagenesGraficasColesterol').attr('src', chart.getImageURI());
                        }
                    },
                    error: function (err) {
                    }, complete: function (data) {
                        $("#gifCocaCola").hide();
                    }
                });
            } else {
                document.getElementById("ImgGraficaResultadosColesterol").style.display = 'block';
                document.getElementById("piechartColesterol").style.display = 'none';
                document.getElementById("txtColesterol").style.display = 'block';
                $("#lblMasculinoColesterol").html(0);
                $("#lblFemeninoColesterol").html(0);
            }

        },
        error: function (err) {
        }, complete: function (data) {
            $("#gifCocaCola").hide();
        }
    });
}

/*Se genera grafica glucosa*/
function graficaGlucosa(parametros) {
    //mandamos a traer los generos
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
            $("#gifCocaCola").show();
        },
        url: 'Servicios/ServiceReporteIndicadores.asmx/ObtenerTotalesPorGenero',
        dataType: 'json',
        data: JSON.stringify({ parametros: parametros, nameStore: "Spr_ReporteGlobalReferenciaGlucosaGenero" }),
        success: function (data) {
            if (data.d.length > 0) {
                data.d.forEach(function (element) {
                    if (element.DescGenero == "MASCULINO") $("#lblMasculinoGlucosa").html(element.IdGenero);
                    else $("#lblFemeninoGlucosa").html(element.IdGenero);
                    $.ajax({
                        type: 'POST',
                        contentType: 'application/json;charset=utf-8',
                        beforeSend: function (xhr) {
                            xhr.setRequestHeader("Authorization", "Basic");
                            $("#gifCocaCola").show();
                        },
                        url: 'Servicios/ServiceReporteIndicadores.asmx/Generargraficas',
                        dataType: 'json',
                        data: JSON.stringify({ parametros: parametros, nameStore: "Spr_ReporteGlobalReferenciaGlucosa" }),
                        success: function (data) {
                            if (data.d.length > 0) {
                                document.getElementById("ImgGraficaResultadosGlucosa").style.display = 'none';
                                document.getElementById("piechartGlucosa").style.display = 'block';
                                document.getElementById("txtGlucosa").style.display = 'none';
                                var jString = JSON.stringify(data.d);

                                // Se elimina la primera y última doble comilla con la función 'substr'.
                                jString = jString.substr(1);
                                jString = jString.substr(0, jString.length - 1);

                                //'eval' convierte el jString en arreglo 'arr' para poder ser interpretado por el google visualizator.
                                var arr = eval('(' + jString + ')');
                                var data1 = google.visualization.arrayToDataTable(arr);

                                // options permite dar formato a la gráfica.
                                var options = {
                                    title: "Glucosa",
                                    'width': 380,
                                    'height': 250,
                                    fontSize: 10,
                                    colors: ['#ff5722', '#ffa822', '#ffbd58', '#ffd78c', '#a2a2a2', '#848484', '#6e6e6e', '#5d5d5d', '#4a4a4a'],
                                    pieSliceText: 'none',
                                };

                                var chart = new google.visualization.PieChart(document.getElementById('piechartGlucosa'));
                                chart.draw(data1, options);
                                google.visualization.events.addListener(chart, 'ready', function () {
                                });

                                $('#imagenesGraficasGlucosa').attr('src', chart.getImageURI());
                            }
                        },
                        error: function (err) {
                        }, complete: function (data) {
                            $("#gifCocaCola").hide();
                        }
                    });
                });
            } else {
                document.getElementById("ImgGraficaResultadosGlucosa").style.display = 'block';
                document.getElementById("piechartGlucosa").style.display = 'none';
                document.getElementById("txtGlucosa").style.display = 'block';
                $("#lblMasculinoGlucosa").html(0);
                $("#lblFemeninoGlucosa").html(0);
            }

        },
        error: function (err) {
        }, complete: function (data) {
            $("#gifCocaCola").hide();
        }
    });

}

/*Se genera grafica tension arterial*/
function graficaTensionArterial(parametros) {
    //mandamos a traer los generos
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
            $("#gifCocaCola").show();
        },
        url: 'Servicios/ServiceReporteIndicadores.asmx/ObtenerTotalesPorGenero',
        dataType: 'json',
        data: JSON.stringify({ parametros: parametros, nameStore: "Spr_ReporteGlobalReferenciaTensionArterialGenero" }),
        success: function (data) {
            if (data.d.length > 0) {
                data.d.forEach(function (element) {
                    if (element.DescGenero == "MASCULINO") $("#lblMasculinoTensionArterial").html(element.IdGenero);
                    else $("#lblFemeninoTensionArterial").html(element.IdGenero);
                });
                $.ajax({
                    type: 'POST',
                    contentType: 'application/json;charset=utf-8',
                    beforeSend: function (xhr) {
                        xhr.setRequestHeader("Authorization", "Basic");
                        $("#gifCocaCola").show();
                    },
                    url: 'Servicios/ServiceReporteIndicadores.asmx/Generargraficas',
                    dataType: 'json',
                    data: JSON.stringify({ parametros: parametros, nameStore: "Spr_ReporteGlobalReferenciaTensionArterial" }),
                    success: function (data) {
                        if (data.d.length > 0) {
                            document.getElementById("ImgGraficaTensionArterial").style.display = 'none';
                            document.getElementById("GrTensionArterial").style.display = 'block';
                            document.getElementById("txtTensionArterial").style.display = 'none';
                            var jString = JSON.stringify(data.d);

                            // Se elimina la primera y última doble comilla con la función 'substr'.
                            jString = jString.substr(1);
                            jString = jString.substr(0, jString.length - 1);

                            //'eval' convierte el jString en arreglo 'arr' para poder ser interpretado por el google visualizator.
                            var arr = eval('(' + jString + ')');
                            var data1 = google.visualization.arrayToDataTable(arr);

                            // options permite dar formato a la gráfica.
                            var options = {
                                title: "Tensión Arterial",
                                'width': 380,
                                'height': 250,
                                fontSize: 10,
                                colors: ['#ff5722', '#ffa822', '#ffbd58', '#ffd78c', '#a2a2a2', '#848484', '#6e6e6e', '#5d5d5d', '#4a4a4a'],
                                pieSliceText: 'none',
                            };

                            var chart = new google.visualization.PieChart(document.getElementById('GrTensionArterial'));
                            chart.draw(data1, options);
                            google.visualization.events.addListener(chart, 'ready', function () {
                            });

                            $('#imagenesGraficasTensionArterial').attr('src', chart.getImageURI());
                        }
                    },
                    error: function (err) {
                    }, complete: function (data) {
                        $("#gifCocaCola").hide();
                    }
                });
            } else {
                document.getElementById("ImgGraficaTensionArterial").style.display = 'block';
                document.getElementById("GrTensionArterial").style.display = 'none';
                document.getElementById("txtTensionArterial").style.display = 'block';
                $("#lblMasculinoTensionArterial").html(0);
                $("#lblFemeninoTensionArterial").html(0);
            }

        },
        error: function (err) {
        }, complete: function (data) {
            $("#gifCocaCola").hide();
        }
    });
}

/*Se genera grafica grupo sanguineo*/
function graficaGrupoSanguineo(parametros) {
    //mandamos a traer los generos
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
            $("#gifCocaCola").show();
        },
        url: 'Servicios/ServiceReporteIndicadores.asmx/ObtenerTotalesPorGenero',
        dataType: 'json',
        data: JSON.stringify({ parametros: parametros, nameStore: "Spr_ReporteGlobalGrupoSanguineoGenero" }),
        success: function (data) {
            if (data.d.length > 0) {
                data.d.forEach(function (element) {
                    if (element.DescGenero == "MASCULINO") $("#lblMasculinoGrupoSanguineo").html(element.IdGenero);
                    else $("#lblFemeninoGrupoSanguineo").html(element.IdGenero);
                });
                $.ajax({
                    type: 'POST',
                    contentType: 'application/json;charset=utf-8',
                    beforeSend: function (xhr) {
                        xhr.setRequestHeader("Authorization", "Basic");
                        $("#gifCocaCola").show();
                    },
                    url: 'Servicios/ServiceReporteIndicadores.asmx/Generargraficas',
                    dataType: 'json',
                    data: JSON.stringify({ parametros: parametros, nameStore: "Spr_ReporteGlobalGrupoSanguineo" }),
                    success: function (data) {
                        if (data.d.length > 0) {
                            document.getElementById("ImgGraficaGrupoSanguineo").style.display = 'none';
                            document.getElementById("GrGrupoSanguineo").style.display = 'block';
                            document.getElementById("txtGrupoSanguineo").style.display = 'none';
                            var jString = JSON.stringify(data.d);

                            // Se elimina la primera y última doble comilla con la función 'substr'.
                            jString = jString.substr(1);
                            jString = jString.substr(0, jString.length - 1);

                            //'eval' convierte el jString en arreglo 'arr' para poder ser interpretado por el google visualizator.
                            var arr = eval('(' + jString + ')');
                            var data1 = google.visualization.arrayToDataTable(arr);

                            // options permite dar formato a la gráfica.
                            var options = {
                                title: "Grupo sanguíneo",
                                titleTextStyle: {
                                    fontSize: 12,
                                },
                                'width': 380,
                                'height': 250,
                                fontSize: 10,
                                colors: ['#ff5722', '#a2a2a2', '#ff0404', '#848484', '#ff4e4e', '#6e6e6e', '#ff8989', '#6e6e6e', '#5d5d5d',
                                ' #fca3a3', ' #dedede', ' #b44d4d', ' #858585'],
                                pieSliceText: 'none',
                            };

                            var chart = new google.visualization.PieChart(document.getElementById('GrGrupoSanguineo'));
                            chart.draw(data1, options);
                            google.visualization.events.addListener(chart, 'ready', function () {
                            });

                            $('#imagenesGraficasGrupoSanguineo').attr('src', chart.getImageURI());
                        }
                    },
                    error: function (err) {
                    }, complete: function (data) {
                        $("#gifCocaCola").hide();
                    }
                });
            } else {
                document.getElementById("ImgGraficaGrupoSanguineo").style.display = 'block';
                document.getElementById("GrGrupoSanguineo").style.display = 'none';
                document.getElementById("txtGrupoSanguineo").style.display = 'block';
                $("#lblMasculinoGrupoSanguineo").html(0);
                $("#lblFemeninoGrupoSanguineo").html(0);
            }

        },
        error: function (err) {
        }, complete: function (data) {
            $("#gifCocaCola").hide();
        }
    });
}

/*Se genera grafica tabaquismo*/
function graficaTabaquismo(parametros) {
    //mandamos a traer los generos
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
            $("#gifCocaCola").show();
        },
        url: 'Servicios/ServiceReporteIndicadores.asmx/ObtenerTotalesPorGenero',
        dataType: 'json',
        data: JSON.stringify({ parametros: parametros, nameStore: "Spr_ReporteGlobalReferenciaFumaGenero" }),
        success: function (data) {
            if (data.d.length > 0) {
                data.d.forEach(function (element) {
                    if (element.DescGenero == "MASCULINO") $("#lblMasculinoTabaquismo").html(element.IdGenero);
                    else $("#lblFemeninoTabaquismo").html(element.IdGenero);
                });
                $.ajax({
                    type: 'POST',
                    contentType: 'application/json;charset=utf-8',
                    beforeSend: function (xhr) {
                        xhr.setRequestHeader("Authorization", "Basic");
                        $("#gifCocaCola").show();
                    },
                    url: 'Servicios/ServiceReporteIndicadores.asmx/Generargraficas',
                    dataType: 'json',
                    data: JSON.stringify({ parametros: parametros, nameStore: "Spr_ReporteGlobalReferenciaFuma" }),
                    success: function (data) {
                        if (data.d.length > 0) {
                            document.getElementById("ImgGraficaTabaquismo").style.display = 'none';
                            document.getElementById("GrTabaquismo").style.display = 'block';
                            document.getElementById("txtTabaquismo").style.display = 'none';
                            var jString = JSON.stringify(data.d);

                            // Se elimina la primera y última doble comilla con la función 'substr'.
                            jString = jString.substr(1);
                            jString = jString.substr(0, jString.length - 1);

                            //'eval' convierte el jString en arreglo 'arr' para poder ser interpretado por el google visualizator.
                            var arr = eval('(' + jString + ')');
                            var data1 = google.visualization.arrayToDataTable(arr);

                            // options permite dar formato a la gráfica.
                            var options = {
                                title: "Tabaquismo",
                                'width': 410,
                                'height': 250,
                                fontSize: 10,
                                colors: ['#ff5722', '#ffa822', '#ffbd58', '#ffd78c', '#a2a2a2', '#848484', '#6e6e6e', '#5d5d5d', '#4a4a4a'],
                                pieSliceText: 'none',
                            };

                            var chart = new google.visualization.PieChart(document.getElementById('GrTabaquismo'));
                            chart.draw(data1, options);
                            google.visualization.events.addListener(chart, 'ready', function () {
                            });

                            $('#imagenesGraficasTabaquismo').attr('src', chart.getImageURI());
                        }
                    },
                    error: function (err) {
                    }, complete: function (data) {
                        $("#gifCocaCola").hide();
                    }
                });
            } else {
                document.getElementById("ImgGraficaTabaquismo").style.display = 'block';
                document.getElementById("GrTabaquismo").style.display = 'none';
                document.getElementById("txtTabaquismo").style.display = 'block';
                $("#lblMasculinoTabaquismo").html(0);
                $("#lblFemeninoTabaquismo").html(0);
            }

        },
        error: function (err) {
        }, complete: function (data) {
            $("#gifCocaCola").hide();
        }
    });

}

/*Se genera grafica Alcoholismo*/
function graficaAlcoholismo(parametros) {
    //mandamos a traer los generos
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
            $("#gifCocaCola").show();
        },
        url: 'Servicios/ServiceReporteIndicadores.asmx/ObtenerTotalesPorGenero',
        dataType: 'json',
        data: JSON.stringify({ parametros: parametros, nameStore: "Spr_ReporteGlobalReferenciaAlcoholismoGenero" }),
        success: function (data) {
            if (data.d.length > 0) {
                data.d.forEach(function (element) {
                    if (element.DescGenero == "MASCULINO") $("#lblMasculinoAlcoholismo").html(element.IdGenero);
                    else $("#lblFemeninoAlcoholismo").html(element.IdGenero);
                });
                $.ajax({
                    type: 'POST',
                    contentType: 'application/json;charset=utf-8',
                    beforeSend: function (xhr) {
                        xhr.setRequestHeader("Authorization", "Basic");
                        $("#gifCocaCola").show();
                    },
                    url: 'Servicios/ServiceReporteIndicadores.asmx/Generargraficas',
                    dataType: 'json',
                    data: JSON.stringify({ parametros: parametros, nameStore: "Spr_ReporteGlobalReferenciaAlcoholismo" }),
                    success: function (data) {
                        if (data.d.length > 0) {
                            document.getElementById("ImgGraficaAlcoholismo").style.display = 'none';
                            document.getElementById("GrAlcoholismo").style.display = 'block';
                            document.getElementById("txtAlcoholismo").style.display = 'none';
                            var jString = JSON.stringify(data.d);

                            // Se elimina la primera y última doble comilla con la función 'substr'.
                            jString = jString.substr(1);
                            jString = jString.substr(0, jString.length - 1);

                            //'eval' convierte el jString en arreglo 'arr' para poder ser interpretado por el google visualizator.
                            var arr = eval('(' + jString + ')');
                            var data1 = google.visualization.arrayToDataTable(arr);

                            // options permite dar formato a la gráfica.
                            var options = {
                                title: "Alcoholismo",
                                'width': 390,
                                'height': 250,
                                fontSize: 10,
                                colors: ['#ff5722', '#ffa822', '#ffbd58', '#ffd78c', '#a2a2a2', '#848484', '#6e6e6e', '#5d5d5d', '#4a4a4a'],
                                pieSliceText: 'none',
                            };

                            var chart = new google.visualization.PieChart(document.getElementById('GrAlcoholismo'));
                            chart.draw(data1, options);
                            google.visualization.events.addListener(chart, 'ready', function () {
                            });

                            $('#imagenesGraficasAlcoholismo').attr('src', chart.getImageURI());
                        }
                    },
                    error: function (err) {
                    }, complete: function (data) {
                        $("#gifCocaCola").hide();
                    }
                });
            } else {
                document.getElementById("ImgGraficaAlcoholismo").style.display = 'block';
                document.getElementById("GrAlcoholismo").style.display = 'none';
                document.getElementById("txtAlcoholismo").style.display = 'block';
                $("#lblMasculinoAlcoholismo").html(0);
                $("#lblFemeninoAlcoholismo").html(0);
            }

        },
        error: function (err) {
        }, complete: function (data) {
            $("#gifCocaCola").hide();
        }
    });
}

/*Se genera grafica ejercicio*/
function graficaEjercicio(parametros) {
    //mandamos a traer los generos
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
            $("#gifCocaCola").show();
        },
        url: 'Servicios/ServiceReporteIndicadores.asmx/ObtenerTotalesPorGenero',
        dataType: 'json',
        data: JSON.stringify({ parametros: parametros, nameStore: "Spr_ReporteGlobalReferenciaHabitosEjercicioGenero" }),
        success: function (data) {
            if (data.d.length > 0) {
                data.d.forEach(function (element) {
                    if (element.DescGenero == "MASCULINO") $("#lblMasculinoEjercicio").html(element.IdGenero);
                    else $("#lblFemeninoEjercicio").html(element.IdGenero);
                });
                $.ajax({
                    type: 'POST',
                    contentType: 'application/json;charset=utf-8',
                    beforeSend: function (xhr) {
                        xhr.setRequestHeader("Authorization", "Basic");
                        $("#gifCocaCola").show();
                    },
                    url: 'Servicios/ServiceReporteIndicadores.asmx/Generargraficas',
                    dataType: 'json',
                    data: JSON.stringify({ parametros: parametros, nameStore: "Spr_ReporteGlobalReferenciaHabitosEjercicio" }),
                    success: function (data) {
                        if (data.d.length > 0) {
                            document.getElementById("ImgGraficaEjercicio").style.display = 'none';
                            document.getElementById("GrEjercicio").style.display = 'block';
                            document.getElementById("txtEjercicio").style.display = 'none';
                            var jString = JSON.stringify(data.d);

                            // Se elimina la primera y última doble comilla con la función 'substr'.
                            jString = jString.substr(1);
                            jString = jString.substr(0, jString.length - 1);

                            //'eval' convierte el jString en arreglo 'arr' para poder ser interpretado por el google visualizator.
                            var arr = eval('(' + jString + ')');
                            var data1 = google.visualization.arrayToDataTable(arr);

                            // options permite dar formato a la gráfica.
                            var options = {
                                title: "Ejercicio",
                                'width': 380,
                                'height': 250,
                                fontSize: 10,
                                colors: ['#ff5722', '#ffa822', '#ffbd58', '#ffd78c', '#a2a2a2', '#848484', '#6e6e6e', '#5d5d5d', '#4a4a4a'],
                                pieSliceText: 'none',
                            };

                            var chart = new google.visualization.PieChart(document.getElementById('GrEjercicio'));
                            chart.draw(data1, options);
                            google.visualization.events.addListener(chart, 'ready', function () {
                            });

                            $('#imagenesGraficasEjercicio').attr('src', chart.getImageURI());
                        }
                    },
                    error: function (err) {
                    }, complete: function (data) {
                        $("#gifCocaCola").hide();
                    }
                });
            } else {
                document.getElementById("ImgGraficaEjercicio").style.display = 'block';
                document.getElementById("GrEjercicio").style.display = 'none';
                document.getElementById("txtEjercicio").style.display = 'block';
                $("#lblMasculinoEjercicio").html(0);
                $("#lblFemeninoEjercicio").html(0);
            }

        },
        error: function (err) {
        }, complete: function (data) {
            $("#gifCocaCola").hide();
        }
    });

}

/*Se genera grafica referencia de pesos*/
function graficaReferenciaPesos(parametros) {
    //mandamos a traer los generos
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
            $("#gifCocaCola").show();
        },
        url: 'Servicios/ServiceReporteIndicadores.asmx/ObtenerTotalesPorGenero',
        dataType: 'json',
        data: JSON.stringify({ parametros: parametros, nameStore: "Spr_ReporteGlobalReferenciaIMCGenero" }),
        success: function (data) {
            if (data.d.length > 0) {
                data.d.forEach(function (element) {
                    if (element.DescGenero == "MASCULINO") $("#lblMasculinoReferenciaPasos").html(element.IdGenero);
                    else $("#lblFemeninoReferenciaPasos").html(element.IdGenero);
                });
                $.ajax({
                    type: 'POST',
                    contentType: 'application/json;charset=utf-8',
                    beforeSend: function (xhr) {
                        xhr.setRequestHeader("Authorization", "Basic");
                        $("#gifCocaCola").show();
                    },
                    url: 'Servicios/ServiceReporteIndicadores.asmx/Generargraficas',
                    dataType: 'json',
                    data: JSON.stringify({ parametros: parametros, nameStore: "Spr_ReporteGlobalReferenciaIMC" }),
                    success: function (data) {
                        if (data.d.length > 0) {
                            document.getElementById("ImgReferenciaPesos").style.display = 'none';
                            document.getElementById("GrReferenciaPesos").style.display = 'block';
                            document.getElementById("txtReferenciaPasos").style.display = 'none';
                            var jString = JSON.stringify(data.d);

                            // Se elimina la primera y última doble comilla con la función 'substr'.
                            jString = jString.substr(1);
                            jString = jString.substr(0, jString.length - 1);

                            //'eval' convierte el jString en arreglo 'arr' para poder ser interpretado por el google visualizator.
                            var arr = eval('(' + jString + ')');
                            var data1 = google.visualization.arrayToDataTable(arr);

                            // options permite dar formato a la gráfica.
                            var options = {
                                title: "Referencia de pesos",
                                'width': 380,
                                'height': 250,
                                fontSize: 10,
                                colors: ['#ff5722', '#ffa822', '#ffbd58', '#ffd78c', '#a2a2a2', '#848484', '#6e6e6e', '#5d5d5d', '#4a4a4a'],
                                pieSliceText: 'none',
                            };

                            var chart = new google.visualization.PieChart(document.getElementById('GrReferenciaPesos'));
                            chart.draw(data1, options);
                            google.visualization.events.addListener(chart, 'ready', function () {
                            });

                            $('#imagenesGraficasReferenciaPesos').attr('src', chart.getImageURI());
                        }
                    },
                    error: function (err) {
                    }, complete: function (data) {
                        $("#gifCocaCola").hide();
                    }
                });
            } else {
                document.getElementById("ImgReferenciaPesos").style.display = 'block';
                document.getElementById("GrReferenciaPesos").style.display = 'none';
                document.getElementById("txtReferenciaPasos").style.display = 'block';
                $("#lblMasculinoReferenciaPasos").html(0);
                $("#lblFemeninoReferenciaPasos").html(0);
            }

        },
        error: function (err) {
        }, complete: function (data) {
            $("#gifCocaCola").hide();
        }
    });
}

/*Se genera grafica estilo de vida*/
function graficaEstiloVida(parametros) {
    //mandamos a traer los generos
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
            $("#gifCocaCola").show();
        },
        url: 'Servicios/ServiceReporteIndicadores.asmx/ObtenerTotalesPorGenero',
        dataType: 'json',
        data: JSON.stringify({ parametros: parametros, nameStore: "Spr_ReporteGlobalRangoEstiloVidaGenero" }),
        success: function (data) {
            if (data.d.length > 0) {
                data.d.forEach(function (element) {
                    if (element.DescGenero == "MASCULINO") $("#lblMasculinoEstiloVida").html(element.IdGenero);
                    else $("#lblFemeninoEstiloVida").html(element.IdGenero);
                });
                $.ajax({
                    type: 'POST',
                    contentType: 'application/json;charset=utf-8',
                    beforeSend: function (xhr) {
                        xhr.setRequestHeader("Authorization", "Basic");
                        $("#gifCocaCola").show();
                    },
                    url: 'Servicios/ServiceReporteIndicadores.asmx/Generargraficas',
                    dataType: 'json',
                    data: JSON.stringify({ parametros: parametros, nameStore: "Spr_ReporteGlobalRangoEstiloVida" }),
                    success: function (data) {
                        if (data.d.length > 0) {
                            document.getElementById("ImgEstiloVida").style.display = 'none';
                            document.getElementById("GrEstiloVida").style.display = 'block';
                            document.getElementById("txtEstiloVida").style.display = 'none';
                            var jString = JSON.stringify(data.d);

                            // Se elimina la primera y última doble comilla con la función 'substr'.
                            jString = jString.substr(1);
                            jString = jString.substr(0, jString.length - 1);

                            //'eval' convierte el jString en arreglo 'arr' para poder ser interpretado por el google visualizator.
                            var arr = eval('(' + jString + ')');
                            var data1 = google.visualization.arrayToDataTable(arr);

                            // options permite dar formato a la gráfica.
                            var options = {
                                title: "Estilo de vida",
                                'width': 380,
                                'height': 250,
                                fontSize: 10,
                                colors: ['#ff5722', '#ffa822', '#ffbd58', '#ffd78c', '#a2a2a2', '#848484', '#6e6e6e', '#5d5d5d', '#4a4a4a'],
                                pieSliceText: 'none',
                            };

                            var chart = new google.visualization.PieChart(document.getElementById('GrEstiloVida'));
                            chart.draw(data1, options);
                            google.visualization.events.addListener(chart, 'ready', function () {
                            });

                            $('#imagenesGraficasEstiloVida').attr('src', chart.getImageURI());
                        }
                    },
                    error: function (err) {
                    }, complete: function (data) {
                        $("#gifCocaCola").hide();
                    }
                });
            } else {
                document.getElementById("ImgEstiloVida").style.display = 'block';
                document.getElementById("GrEstiloVida").style.display = 'none';
                document.getElementById("txtEstiloVida").style.display = 'block';
                $("#lblMasculinoEstiloVida").html(0);
                $("#lblFemeninoEstiloVida").html(0);
            }

        },
        error: function (err) {
        }, complete: function (data) {
            $("#gifCocaCola").hide();
        }
    });
}
/*Se genera grafica estres*/
function graficaEstres(parametros) {
    //mandamos a traer los generos
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
            $("#gifCocaCola").show();
        },
        url: 'Servicios/ServiceReporteIndicadores.asmx/ObtenerTotalesPorGenero',
        dataType: 'json',
        data: JSON.stringify({ parametros: parametros, nameStore: "Spr_ReporteGlobalReferenciaEstresGenero" }),
        success: function (data) {
            if (data.d.length > 0) {
                data.d.forEach(function (element) {
                    if (element.DescGenero == "MASCULINO") $("#lblMasculinoEstres").html(element.IdGenero);
                    else $("#lblFemeninoEstres").html(element.IdGenero);
                });
                $.ajax({
                    type: 'POST',
                    contentType: 'application/json;charset=utf-8',
                    beforeSend: function (xhr) {
                        xhr.setRequestHeader("Authorization", "Basic");
                        $("#gifCocaCola").show();
                    },
                    url: 'Servicios/ServiceReporteIndicadores.asmx/Generargraficas',
                    dataType: 'json',
                    data: JSON.stringify({ parametros: parametros, nameStore: "Spr_ReporteGlobalReferenciaEstres" }),
                    success: function (data) {
                        if (data.d.length > 0) {
                            document.getElementById("ImgEstres").style.display = 'none';
                            document.getElementById("GrEstres").style.display = 'block';
                            document.getElementById("txtEstres").style.display = 'none';
                            var jString = JSON.stringify(data.d);

                            // Se elimina la primera y última doble comilla con la función 'substr'.
                            jString = jString.substr(1);
                            jString = jString.substr(0, jString.length - 1);

                            //'eval' convierte el jString en arreglo 'arr' para poder ser interpretado por el google visualizator.
                            var arr = eval('(' + jString + ')');
                            var data1 = google.visualization.arrayToDataTable(arr);

                            // options permite dar formato a la gráfica.
                            var options = {
                                title: "Grado y sobrecarga de estrés",
                                'width': 380,
                                'height': 250,
                                is3D: true,
                                fontSize: 10,
                                colors: ['#ff5722', '#ffa822', '#ffbd58', '#ffd78c', '#a2a2a2', '#848484', '#6e6e6e', '#5d5d5d', '#4a4a4a'],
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

                            var chart = new google.visualization.ColumnChart(document.getElementById('GrEstres'));
                            chart.draw(data1, options);
                            google.visualization.events.addListener(chart, 'ready', function () {
                            });

                            $('#imagenesGraficasEstres').attr('src', chart.getImageURI());
                        }
                    },
                    error: function (err) {
                    }, complete: function (data) {
                        $("#gifCocaCola").hide();
                    }
                });
            } else {
                document.getElementById("ImgEstres").style.display = 'block';
                document.getElementById("GrEstres").style.display = 'none';
                document.getElementById("txtEstres").style.display = 'block';
                $("#lblMasculinoEstres").html(0);
                $("#lblFemeninoEstres").html(0);
            }

        },
        error: function (err) {
        }, complete: function (data) {
            $("#gifCocaCola").hide();
        }
    });
}

/*Se genera condicion fisica*/
function graficaCondicionFisica(parametros) {
    //mandamos a traer los generos
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
            $("#gifCocaCola").show();
        },
        url: 'Servicios/ServiceReporteIndicadores.asmx/ObtenerTotalesPorGenero',
        dataType: 'json',
        data: JSON.stringify({ parametros: parametros, nameStore: "Spr_ReporteGlobalReferenciaICFGenero" }),
        success: function (data) {
            if (data.d.length > 0) {
                data.d.forEach(function (element) {
                    if (element.DescGenero == "MASCULINO") $("#lblMasculinoCondicionFisica").html(element.IdGenero);
                    else $("#lblFemeninoCondicionFisica").html(element.IdGenero);
                });
                $.ajax({
                    type: 'POST',
                    contentType: 'application/json;charset=utf-8',
                    beforeSend: function (xhr) {
                        xhr.setRequestHeader("Authorization", "Basic");
                        $("#gifCocaCola").show();
                    },
                    url: 'Servicios/ServiceReporteIndicadores.asmx/Generargraficas',
                    dataType: 'json',
                    data: JSON.stringify({ parametros: parametros, nameStore: "Spr_ReporteGlobalReferenciaICF" }),
                    success: function (data) {
                        if (data.d.length > 0) {
                            document.getElementById("ImgGraficaCondicionFisica").style.display = 'none';
                            document.getElementById("GrCondicionFisica").style.display = 'block';
                            document.getElementById("txtCondicionFisica").style.display = 'none';
                            var jString = JSON.stringify(data.d);

                            // Se elimina la primera y última doble comilla con la función 'substr'.
                            jString = jString.substr(1);
                            jString = jString.substr(0, jString.length - 1);

                            //'eval' convierte el jString en arreglo 'arr' para poder ser interpretado por el google visualizator.
                            var arr = eval('(' + jString + ')');
                            var data1 = google.visualization.arrayToDataTable(arr);

                            // options permite dar formato a la gráfica.
                            var options = {
                                title: "Índice de condición física",
                                'width': 380,
                                'height': 250,
                                fontSize: 10,
                                colors: ['#ff5722', '#ffa822', '#ffbd58', '#ffd78c', '#a2a2a2', '#848484', '#6e6e6e', '#5d5d5d', '#4a4a4a'],
                                pieSliceText: 'none',
                            };
                            var chart = new google.visualization.PieChart(document.getElementById('GrCondicionFisica'));
                            chart.draw(data1, options);
                            google.visualization.events.addListener(chart, 'ready', function () {
                            });

                            $('#imagenesGraficasCondicionFisica').attr('src', chart.getImageURI());
                        }
                    },
                    error: function (err) {
                    }, complete: function (data) {
                        $("#gifCocaCola").hide();
                    }
                });
            } else {
                document.getElementById("ImgGraficaCondicionFisica").style.display = 'block';
                document.getElementById("GrCondicionFisica").style.display = 'none';
                document.getElementById("txtCondicionFisica").style.display = 'block';
                $("#lblMasculinoCondicionFisica").html(0);
                $("#lblFemeninoCondicionFisica").html(0);
            }

        },
        error: function (err) {
        }, complete: function (data) {
            $("#gifCocaCola").hide();
        }
    });
}

function quitaComillas() {

    return null;
}
/*-----------------------------------------
  Rutina para hacer el pdf de las gráficas.
-----------------------------------------*/
function btnGuardarPdfIndicadores() {
    var ddlGenero = document.getElementById("ddlGeneroIndicadores").value;
    var graficaTipoExamen = $('#imagenesGraficasTipoExamen');
    var resultadosExamenes = $('#imagenesGraficasResultadosExamenes');
    var resultadosExamenesEMC = $('#imagenesGraficasResultadosExamenesEMC');
    var gradosSaludEMC = $('#imagenesGraficasGradosSaludEMC');
    var gradosSaludEMP = $('#imagenesGraficasGradosSaludEMP');
    var diagnosticoClinico = $('#imagenesGraficasDiagnosticoClinico');
    var colesterol = $('#imagenesGraficasColesterol');
    var glucosa = $('#imagenesGraficasGlucosa');
    var tensionArterial = $('#imagenesGraficasTensionArterial');
    var grupoSanguineo = $('#imagenesGraficasGrupoSanguineo');
    var tabaquismo = $('#imagenesGraficasTabaquismo');
    var alcoholismo = $('#imagenesGraficasAlcoholismo');
    var ejercicio = $('#imagenesGraficasEjercicio');
    var referenciaPesos = $('#imagenesGraficasReferenciaPesos');
    var estiloVida = $('#imagenesGraficasEstiloVida');
    var estres = $('#imagenesGraficasEstres');
    var condicionFisica = $('#imagenesGraficasCondicionFisica');

    if (ddlGenero === "") {
        muestraMensajeGeneralSinBoton("Es necesario llenar los campos obligatorios.");
    } else if (document.getElementById('chkAntiguedad').checked == false && document.getElementById('chkEdad').checked == false &&
        document.getElementById('chkEscolaridad').checked == false && document.getElementById('chkEstadoCivil').checked == false &&
        document.getElementById('chkTodos').checked == false) {
        muestraMensajeGeneralSinBoton("Es necesario llenar los campos obligatorios.");
    } else if (document.getElementById('chkAntiguedad').checked == true && $('#ddlAntiguedad').val() == "") {
        muestraMensajeGeneralSinBoton("Es necesario llenar los campos obligatorios.");
    } else if (document.getElementById('chkEdad').checked == true && $('#ddlEdad').val() == "") {
        muestraMensajeGeneralSinBoton("Es necesario llenar los campos obligatorios.");
    } else if (document.getElementById('chkEscolaridad').checked == true && $('#ddlEscolaridad').val() == "") {
        muestraMensajeGeneralSinBoton("Es necesario llenar los campos obligatorios.");
    } else if (document.getElementById('chkEstadoCivil').checked == true && $('#ddlEstadoCivil').val() == "") {
        muestraMensajeGeneralSinBoton("Es necesario llenar los campos obligatorios.");
    } else {
        var doc = new jsPDF('p', 'pt', 'a4') /* Creates a new Document*/

        try {
            var logo = document.getElementById("imgVidaSaludable");
            var imgBase64Image = getBase64ImageReportes(logo);
            var rangoFechas = $("#dateTimePickerRangeIndicadores").val();
            doc.addImage(imgBase64Image, 'JPEG', 10, 0);
            doc.setFontSize(12); /* Define font size for the document */
            doc.setTextColor(255, 87, 34);
            doc.text(385, 115, rangoFechas);
            var logoInformacion = document.getElementById("imgSinInformacion");
            var imgBase64ImageInformacion = getBase64ImageReportes(logoInformacion);
            /* Define font size for the document */
            doc.setTextColor(109, 109, 109);

            if (graficaTipoExamen.attr("src") != "#") doc.addImage(graficaTipoExamen[0], 'png', 20, 240, 0, 0, undefined, 'none');
            else { doc.addImage(imgBase64ImageInformacion, 'jpg', 20, 240, 0, 0, undefined, 'none'); doc.text(20, 230, "Tipo de exámen") }

            if (resultadosExamenes.attr("src") != "#") doc.addImage(resultadosExamenes[0], 'png', 280, 240, 0, 0, undefined, 'none');
            else { doc.addImage(imgBase64ImageInformacion, 'jpg', 280, 240, 0, 0, undefined, 'none'); doc.text(280, 230, "Resultado de exámenes EMP") }

            if (resultadosExamenesEMC.attr("src") != "#") doc.addImage(resultadosExamenesEMC[0], 'png', 20, 520, 0, 0, undefined, 'none');
            else { doc.addImage(imgBase64ImageInformacion, 'jpg', 20, 520, 0, 0, undefined, 'none'); doc.text(20, 510, "Resultado de exámenes EMC") }

            if (gradosSaludEMC.attr("src") != "#") doc.addImage(gradosSaludEMC[0], 'png', 280, 520, 0, 0, undefined, 'none');
            else { doc.addImage(imgBase64ImageInformacion, 'jpg', 280, 520, 0, 0, undefined, 'none'); doc.text(280, 510, " Grados de salud EMC") }

            doc.addPage();
            doc.addImage(imgBase64Image, 'JPEG', 50, 0);
            doc.setFontSize(12);
            doc.setTextColor(255,87,34);
            doc.text(385, 115, rangoFechas);
            doc.setTextColor(109, 109, 109);
            if (gradosSaludEMP.attr("src") != "#") doc.addImage(gradosSaludEMP[0], 'png', 20, 240, 0, 0, undefined, 'none');
            else { doc.addImage(imgBase64ImageInformacion, 'jpg', 20, 240, 0, 0, undefined, 'none'); doc.text(20, 230, " Grados de salud EMP") }

            if (diagnosticoClinico.attr("src") != "#") doc.addImage(diagnosticoClinico[0], 'png', 280, 240, 0, 0, undefined, 'none');
            else { doc.addImage(imgBase64ImageInformacion, 'jpg', 280, 240, 0, 0, undefined, 'none'); doc.text(280, 230, " Diagnostico clínico") }

            if (colesterol.attr("src") != "#") doc.addImage(colesterol[0], 'png', 20, 520, 0, 0, undefined, 'none');
            else { doc.addImage(imgBase64ImageInformacion, 'jpg', 20, 520, 0, 0, undefined, 'none'); doc.text(20, 510, "Colesterol") }

            if (glucosa.attr("src") != "#") doc.addImage(glucosa[0], 'png', 280, 520, 0, 0, undefined, 'none');
            else { doc.addImage(imgBase64ImageInformacion, 'jpg', 280, 520, 0, 0, undefined, 'none'); doc.text(280, 510, "Glucosa") }

            doc.addPage();
            doc.addImage(imgBase64Image, 'JPEG', 50, 0);
            doc.setFontSize(12);
            doc.setTextColor(255,87,34);
            doc.text(385, 115, rangoFechas);
            doc.setTextColor(109, 109, 109);
            if (tensionArterial.attr("src") != "#") doc.addImage(tensionArterial[0], 'png', 20, 240, 0, 0, undefined, 'none');
            else { doc.addImage(imgBase64ImageInformacion, 'jpg', 20, 240, 0, 0, undefined, 'none'); doc.text(20, 230, "Tensión Arterial") }

            if (grupoSanguineo.attr("src") != "#") doc.addImage(grupoSanguineo[0], 'png', 280, 240, 0, 0, undefined, 'none');
            else { doc.addImage(imgBase64ImageInformacion, 'jpg', 280, 240, 0, 0, undefined, 'none'); doc.text(280, 230, "Grupo sanguíneo") }

            if (tabaquismo.attr("src") != "#") doc.addImage(tabaquismo[0], 'png', 20, 520, 0, 0, undefined, 'none');
            else { doc.addImage(imgBase64ImageInformacion, 'jpg', 20, 520, 0, 0, undefined, 'none'); doc.text(20, 510, "Tabaquismo") }

            if (alcoholismo.attr("src") != "#") doc.addImage(alcoholismo[0], 'png', 280, 520, 0, 0, undefined, 'none');
            else { doc.addImage(imgBase64ImageInformacion, 'jpg', 280, 520, 0, 0, undefined, 'none'); doc.text(280, 510, "Alcoholismo") }

            doc.addPage();
            doc.addImage(imgBase64Image, 'JPEG', 50, 0);
            doc.setFontSize(12);
            doc.setTextColor(255, 87, 34);
            doc.text(385, 115, rangoFechas);
            doc.setTextColor(109, 109, 109);
            if (ejercicio.attr("src") != "#") doc.addImage(ejercicio[0], 'png', 20, 240, 0, 0, undefined, 'none');
            else { doc.addImage(imgBase64ImageInformacion, 'jpg', 20, 240, 0, 0, undefined, 'none'); doc.text(20, 230, "Ejercicio") }

            if (referenciaPesos.attr("src") != "#") doc.addImage(referenciaPesos[0], 'png', 280, 240, 0, 0, undefined, 'none');
            else { doc.addImage(imgBase64ImageInformacion, 'jpg', 280, 240, 0, 0, undefined, 'none'); doc.text(280, 230, "Referencia de pesos") }

            if (estiloVida.attr("src") != "#") doc.addImage(estiloVida[0], 'png', 20, 520, 0, 0, undefined, 'none');
            else { doc.addImage(imgBase64ImageInformacion, 'jpg', 20, 520, 0, 0, undefined, 'none'); doc.text(20, 510, "Estilo de vida") }

            if (estres.attr("src") != "#") doc.addImage(estres[0], 'png', 280, 520, 0, 0, undefined, 'none');
            else { doc.addImage(imgBase64ImageInformacion, 'jpg', 280, 520, 0, 0, undefined, 'none'); doc.text(280, 510, "Grado y sobrecarga de estrés") }


            doc.addPage();
            doc.addImage(imgBase64Image, 'JPEG', 50, 0);
            doc.setFontSize(12);
            doc.setTextColor(255, 87, 34);
            doc.text(385, 115, rangoFechas);
            doc.setTextColor(109, 109, 109);
            if (condicionFisica.attr("src") != "#") doc.addImage(condicionFisica[0], 'png', 20, 240, 0, 0, undefined, 'none');
            else { doc.addImage(imgBase64ImageInformacion, 'jpg', 20, 240, 0, 0, undefined, 'none'); doc.text(20, 230, "Indice de condición física") }

        } catch (e) {
            doc.text(300, 20 + 30, 'Ocurrio un error al hacer pdf');
        }
        var now = new Date();
        doc.save('ReporteIndicadores_' + now.format("dd/MM/yyyy") + '.pdf') /* Prompts user to save file on his/her machine */
    }
}

function arbolVacioIndicadores() {

    $('#chkEdad').prop("checked", false);
    $('#chkEscolaridad').prop("checked", false);
    $('#chkEstadoCivil').prop("checked", false);
    $('#chkTodos').prop("checked", false);
    $("#chkAntiguedad").prop("checked", false);

    $('#imagenesGraficasTipoExamen').attr('src', '#');
    $('#imagenesGraficasResultadosExamenes').attr('src', '#');
    $('#imagenesGraficasResultadosExamenesEMC').attr('src', '#');
    $('#imagenesGraficasGradosSaludEMC').attr('src', '#');
    $('#imagenesGraficasGradosSaludEMP').attr('src', '#');
    $('#imagenesGraficasDiagnosticoClinico').attr('src', '#');
    $('#imagenesGraficasColesterol').attr('src', '#');
    $('#imagenesGraficasGlucosa').attr('src', '#');
    $('#imagenesGraficasTensionArterial').attr('src', '#');
    $('#imagenesGraficasGrupoSanguineo').attr('src', '#');
    $('#imagenesGraficasTabaquismo').attr('src', '#');
    $('#imagenesGraficasAlcoholismo').attr('src', '#');
    $('#imagenesGraficasEjercicio').attr('src', '#');
    $('#imagenesGraficasReferenciaPesos').attr('src', '#');
    $('#imagenesGraficasEstiloVida').attr('src', '#');
    $('#imagenesGraficasEstres').attr('src', '#');
    $('#imagenesGraficasCondicionFisica').attr('src', '#');

    document.getElementById('infoGeneros').style.display = 'none';
    $('#lblFemeninoTipoExamen').html(0);
    $('#lblMasculinoTipoExamen').html(0);
    $('#lblFemeninoResultadoExamen').html(0);
    $('#lblMasculinoResultadoExamen').html(0);
    $('#lblMasculinoResultadoExamenEMC').html(0);
    $('#lblFemeninoResultadoExamenEMC').html(0);
    $('#lblFemeninoResultadoEMC').html(0);
    $('#lblMasculinoResultadoEMC').html(0);
    $('#lblFemeninoResultadoEMP').html(0);
    $('#lblMasculinoResultadoEMP').html(0);
    $('#lblFemeninoDiagnosticoClinico').html(0);
    $('#lblMasculinoDiagnosticoClinico').html(0);
    $('#lblFemeninoColesterol').html(0);
    $('#lblMasculinoColesterol').html(0);
    $('#lblFemeninoGlucosa').html(0);
    $('#lblMasculinoGlucosa').html(0);
    $('#lblFemeninoTensionArterial').html(0);
    $('#lblMasculinoTensionArterial').html(0);
    $('#lblFemeninoGrupoSanguineo').html(0);
    $('#lblMasculinoGrupoSanguineo').html(0);
    $('#lblFemeninoTabaquismo').html(0);
    $('#lblMasculinoTabaquismo').html(0);
    $('#lblFemeninoAlcoholismo').html(0);
    $('#lblMasculinoAlcoholismo').html(0);
    $('#lblFemeninoEjercicio').html(0);
    $('#lblMasculinoEjercicio').html(0);
    $('#lblFemeninoReferenciaPasos').html(0);
    $('#lblMasculinoReferenciaPasos').html(0);
    $('#lblFemeninoEstiloVida').html(0);
    $('#lblMasculinoEstiloVida').html(0);
    $('#lblFemeninoEstres').html(0);
    $('#lblMasculinoEstres').html(0);
    $('#lblFemeninoCondicionFisica').html(0);
    $('#lblMasculinoCondicionFisica').html(0);


    $('#ddlAntiguedad').val("");
    $('#ddlEdad').val("");
    $('#ddlEscolaridad').val("");
    $('#ddlEstadoCivil').val("");

    document.getElementById('divAntiguedad').style.display = 'none';
    document.getElementById('divEdad').style.display = 'none';
    document.getElementById('divEscolaridad').style.display = 'none';
    document.getElementById('divEstadoCivil').style.display = 'none';


    document.getElementById("ImgGraficaResultadosTiposExamen").style.display = 'block';
    document.getElementById("piechartTiposExamen").style.display = 'none';
    document.getElementById("txtTipoExamen").style.display = 'block';

    document.getElementById("ImgGraficaResultadosExamenes").style.display = 'block';
    document.getElementById("piechartResultadosExamenes").style.display = 'none';
    document.getElementById("txtResultadoExamen").style.display = 'block';
    document.getElementById("ImgGraficaResultadosExamenesEMC").style.display = 'block';
    document.getElementById("piechartResultadosExamenesEMC").style.display = 'none';
    document.getElementById("txtResultadoExamenEMC").style.display = 'block';
    document.getElementById("ImgGraficaResultadosGradosSaludEMC").style.display = 'block';
    document.getElementById("piechartGradosSaludEMC").style.display = 'none';
    document.getElementById("txtEMC").style.display = 'block';

    document.getElementById("ImgGraficaResultadosGradosSaludEMP").style.display = 'block';
    document.getElementById("piechartGradosSaludEMP").style.display = 'none';
    document.getElementById("txtEMP").style.display = 'block';

    document.getElementById("ImgGraficaResultadosDiagnosticoClinico").style.display = 'block';
    document.getElementById("piechartDiagnosticoClinico").style.display = 'none';
    document.getElementById("txtDiagnosticoClinico").style.display = 'block';

    document.getElementById("ImgGraficaResultadosColesterol").style.display = 'block';
    document.getElementById("piechartColesterol").style.display = 'none';
    document.getElementById("txtColesterol").style.display = 'block';

    document.getElementById("ImgGraficaResultadosGlucosa").style.display = 'block';
    document.getElementById("piechartGlucosa").style.display = 'none';
    document.getElementById("txtGlucosa").style.display = 'block';

    document.getElementById("ImgGraficaTensionArterial").style.display = 'block';
    document.getElementById("GrTensionArterial").style.display = 'none';
    document.getElementById("txtTensionArterial").style.display = 'block';

    document.getElementById("ImgGraficaGrupoSanguineo").style.display = 'block';
    document.getElementById("GrGrupoSanguineo").style.display = 'none';
    document.getElementById("txtGrupoSanguineo").style.display = 'block';

    document.getElementById("ImgGraficaTabaquismo").style.display = 'block';
    document.getElementById("GrTabaquismo").style.display = 'none';
    document.getElementById("txtTabaquismo").style.display = 'block';

    document.getElementById("ImgGraficaAlcoholismo").style.display = 'block';
    document.getElementById("GrAlcoholismo").style.display = 'none';
    document.getElementById("txtAlcoholismo").style.display = 'block';

    document.getElementById("ImgGraficaEjercicio").style.display = 'block';
    document.getElementById("GrEjercicio").style.display = 'none';
    document.getElementById("txtEjercicio").style.display = 'block';

    document.getElementById("ImgReferenciaPesos").style.display = 'block';
    document.getElementById("GrReferenciaPesos").style.display = 'none';
    document.getElementById("txtReferenciaPasos").style.display = 'block';

    document.getElementById("ImgEstiloVida").style.display = 'block';
    document.getElementById("GrEstiloVida").style.display = 'none';
    document.getElementById("txtEstiloVida").style.display = 'block';

    document.getElementById("ImgEstiloVida").style.display = 'block';
    document.getElementById("GrEstiloVida").style.display = 'none';
    document.getElementById("txtEstiloVida").style.display = 'block';

    document.getElementById("ImgEstres").style.display = 'block';
    document.getElementById("GrEstres").style.display = 'none';
    document.getElementById("txtEstres").style.display = 'block';

    document.getElementById("ImgGraficaCondicionFisica").style.display = 'block';
    document.getElementById("GrCondicionFisica").style.display = 'none';
    document.getElementById("txtCondicionFisica").style.display = 'block';
}

$(document).on('change', '#ddlGeneroIndicadores', function () {
    arbolVacioIndicadores();
    $('#tree').treeview('uncheckAll');
});

$(document).on('click', '.applyBtn', function () {
    if ($('#dateTimePickerRangeIndicadores').length) {
        arbolVacioIndicadores();
        $('#ddlGeneroIndicadores').val("");
        $('#tree').treeview('uncheckAll');
    }
});

function btnGuardarExcelIndicadores(tableID) {
    var fechas = document.getElementById('dateTimePickerRangeIndicadores').value;
    var genero = document.getElementById('ddlGeneroIndicadores').value;
    var subcategoriaAntiguedad = '';
    var subcategoriaEdad = '';
    var subcategoriaEscolaridad = '';
    var subcategoriaEstadoCivil = '';
    if (!document.getElementById('chkTodos').checked) {
        if (document.getElementById('chkAntiguedad').checked && document.getElementById('ddlAntiguedad').value != '') {
            var ddlAntiguedad = document.getElementById('ddlAntiguedad');
            subcategoriaAntiguedad = ddlAntiguedad.options[ddlAntiguedad.selectedIndex].text;
        }
        if (document.getElementById('chkEdad').checked && document.getElementById('ddlEdad').value != '') {
            var ddlEdad = document.getElementById('ddlEdad');
            subcategoriaEdad = ddlEdad.options[ddlEdad.selectedIndex].text;
        }
        if (document.getElementById('chkEscolaridad').checked && document.getElementById('ddlEscolaridad').value != '') {
            var ddlEscolaridad = document.getElementById('ddlEscolaridad');
            subcategoriaEscolaridad = ddlEscolaridad.value;
        }
        if (document.getElementById('chkEstadoCivil').checked && document.getElementById('ddlEscolaridad').value != '') {
            var ddlEstadoCivil = document.getElementById('ddlEstadoCivil');
            subcategoriaEstadoCivil = ddlEstadoCivil.value;
        }
    }

    var UnidadNegocio = document.getElementById('ContentPlaceHolder1_hfArbol').value;

    if (genero != "" && UnidadNegocio != "") {
        if (document.getElementById('chkAntiguedad').checked || document.getElementById('chkEdad').checked || document.getElementById('chkEscolaridad').checked || document.getElementById('chkEstadoCivil').checked || document.getElementById('chkTodos').checked) {
            var parametros = [];
            parametros[0] = fechas;
            parametros[1] = genero;
            parametros[2] = subcategoriaAntiguedad;
            parametros[3] = subcategoriaEdad;
            parametros[4] = subcategoriaEscolaridad;
            parametros[5] = subcategoriaEstadoCivil;
            parametros[6] = UnidadNegocio;

            $.ajax({
                type: 'POST',
                contentType: 'application/json;charset=utf-8',
                beforeSend: function (xhr) {
                    xhr.setRequestHeader("Authorization", "Basic");
                    $("#gifCocaCola").show();
                },
                url: 'Servicios/ServiceReporteIndicadores.asmx/GenerarReporteExcel',
                dataType: 'json',
                data: JSON.stringify({ parametros: parametros }),
                success: function (data) {
                    var tablaHtmlIndicadores = "<table style='width: 100%; max-width: 100%; margin-bottom: 20px;'>";
                    tablaHtmlIndicadores += obtenerEncabezadosTablaIndicadores();
                    if (data.d.length > 0) {
                        data.d.forEach(function (reporte, i) {
                            tablaHtmlIndicadores += "<tr>"
                                                    + "<td style='text-align:center; display:none'>" + reporte.idHistoriaClinica + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.nombre + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.tipoHistoriaclinica + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.fechaNacimiento + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.posicionactual + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.razonSocial + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.antiguedad + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.escolaridad + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.estadoCivil + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.edad + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.genero + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.agentes + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.antecedentesPersonales + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.grupoSanguineo + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.tabaquismo + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.indiceTabaquico + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.alcoholismo + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.habitoEjercicio + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.menarca + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.ritmo + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.dismenorrea + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.incapacitante + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.dias + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.fur + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.gestas + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.partos + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.cesareas + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.abortos + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.metodoPlanificacion + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.peso + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.talla + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.imc + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.ta + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.sinLentes + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.campoVisual + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.corregido + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.vCromatica + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.sinLentes1 + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.campoVisual1 + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.corregido1 + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.vCromatica1 + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.radiografiaApTorax + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.rxApLateralColumna + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.audiometria + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.espirometria + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.reposoEKG + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.biometriaHematica + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.quimicaSanguinea + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.examenOrina + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.antidoping + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.clinico + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.resultado + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.gradoSalud + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.subgradoSalud + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.resultadoEstres + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.colesterol + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.referenciaColesterol + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.glucosa + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.referenciaColesterol + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.tensionArterialSistolica + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.tensionAterialDiastolica + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.referenciaTA + "</td>"
                                                    + "<td style='text-align:center'>" + reporte.estiloVidaRiesgo + "</td>"
                                                  + "</tr>";

                        });
                    } else {
                        muestraMensajeGeneral("Lo sentimos, no se encontro información.");
                    }
                    tablaHtmlIndicadores += "</table>"
                    console.log("tabla indicadores" + tablaHtmlIndicadores)
                    $("#" + tableID).empty();
                    $("#" + tableID).append(tablaHtmlIndicadores);
                    var uri = 'data:application/vnd.ms-excel;base64,'
                     , template = '<html xmlns:o="urn:schemas-microsoft-com:office:office" xmlns:x="urn:schemas-microsoft-com:office:excel" xmlns="http://www.w3.org/TR/REC-html40"><meta http-equiv="content-type" content="application/vnd.ms-excel; charset=UTF-8"><head><!--[if gte mso 9]><xml><x:ExcelWorkbook><x:ExcelWorksheets><x:ExcelWorksheet><x:Name>{worksheet}</x:Name><x:WorksheetOptions><x:DisplayGridlines/></x:WorksheetOptions></x:ExcelWorksheet></x:ExcelWorksheets></x:ExcelWorkbook></xml><![endif]--></head><body><table>{table}</table></body></html>'
                     , base64 = function (s) { return window.btoa(unescape(encodeURIComponent(s))) }
                     , format = function (s, c) { return s.replace(/{(\w+)}/g, function (m, p) { return c[p]; }) }

                    var table = document.getElementById(tableID);
                    var name = "Reporte de Mediciones";
                    if (!table.nodeType) table = document.getElementById(table)
                    var ctx = { worksheet: name || 'Worksheet', table: table.innerHTML }
                    var now = new Date();
                    var downloadLink = window.document.createElement('a');
                    var contentTypeHeader = "application/vnd.ms-excel";
                    downloadLink.href = window.URL.createObjectURL(new Blob([format(template, ctx)], { type: contentTypeHeader }));
                    downloadLink.download = 'Reporte indicadores_' + now.format("dd/MM/yyyy") + '.xls';
                    document.body.appendChild(downloadLink);
                    downloadLink.click();
                    document.body.removeChild(downloadLink);





                    //$("#tablaReporteIndicadores").append(data.d);
                    //var uri = 'data:application/vnd.ms-excel;base64,'
                    // , template = '<html xmlns:o="urn:schemas-microsoft-com:office:office" xmlns:x="urn:schemas-microsoft-com:office:excel" xmlns="http://www.w3.org/TR/REC-html40"><meta http-equiv="content-type" content="application/vnd.ms-excel; charset=UTF-8"><head><!--[if gte mso 9]><xml><x:ExcelWorkbook><x:ExcelWorksheets><x:ExcelWorksheet><x:Name>{worksheet}</x:Name><x:WorksheetOptions><x:DisplayGridlines/></x:WorksheetOptions></x:ExcelWorksheet></x:ExcelWorksheets></x:ExcelWorkbook></xml><![endif]--></head><body><table>{table}</table></body></html>'
                    // , base64 = function (s) { return window.btoa(unescape(encodeURIComponent(s))) }
                    // , format = function (s, c) { return s.replace(/{(\w+)}/g, function (m, p) { return c[p]; }) }
                    //var table = document.getElementById(tableID);
                    //var name = "ReporteIndicadores";
                    //if (!table.nodeType) table = document.getElementById(table)
                    //var ctx = { worksheet: name || 'Worksheet', table: table.innerHTML }
                    //var now = new Date();
                    //var downloadLink = window.document.createElement('a');
                    //var contentTypeHeader = "application/vnd.ms-excel";
                    //downloadLink.href = window.URL.createObjectURL(new Blob([format(template, ctx)], { type: contentTypeHeader }));
                    //downloadLink.download = 'ReporteDetencionMedicaPrimaria_' + now.format("dd/MM/yyyy") + '.xls';
                    //document.body.appendChild(downloadLink);
                    //downloadLink.click();
                    //document.body.removeChild(downloadLink);
                },
                error: function (err) {

                }, complete: function (data) {
                    $("#gifCocaCola").hide();
                }
            });
        }
    } else {
        muestraMensajeGeneralSinBoton("Es necesario llenar los campos obligatorios.");
    }
}

var tiempo;
function enviarPeticionesGraficas(parametros) {

    if (tiempo) {
        clearTimeout(tiempo);
    }

    tiempo = setTimeout(function () {
        graficaTiposExamen(parametros);
        graficaResultadosExamenes(parametros);
        graficaResultadosExamenesEMC(parametros);
        graficaGradosSaludEMC(parametros);
        graficaGradosSaludEMP(parametros);
        graficaDiagnosticoClinico(parametros);
        graficaColesterol(parametros);
        graficaGlucosa(parametros);
        graficaTensionArterial(parametros);
        graficaGrupoSanguineo(parametros);
        graficaTabaquismo(parametros);
        graficaAlcoholismo(parametros);
        graficaEjercicio(parametros);
        graficaReferenciaPesos(parametros);
        graficaEstiloVida(parametros);
        graficaEstres(parametros);
        graficaCondicionFisica(parametros);
    }, 3000);
}

function obtenerEncabezadosTablaIndicadores() {
    return "<tr> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>IdHistoriaClinica</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Nombre</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Tipo de historia clínica </th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Fecha de nacimiento</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Posición actual</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Razón social</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Antigüedad</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Escolaridad</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Estado civil</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Edad</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Género</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Agentes</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Antecedentes personales  </th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Grupo sanguíneo</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Tabaquismo</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Índice tabaquico</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Alcoholismo</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Hábito de ejercicio</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Menarca</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Ritmo</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Dismenorrea</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Incapacitante</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Días</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>FUR</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Gestas</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Partos</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Cesáreas</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Abortos</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Método de planificación  </th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Peso</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Talla</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>IMC</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>T.A.</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Sin lentes</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Campo visual</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Corregido</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>V. cromática</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Sin lentes1</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Campo visual1</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Corregido1</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>V. cromática1</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Radiografía AP de Tórax</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Rx AP lateral de columna</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Audiometría</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Espirometría</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>EKG en reposo</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Biometría hemática</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Química sanguinea</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Examen general de orina</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Antidoping</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Clínico</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Resultado</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Grado de salud</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Sub-grado de salud</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Resultado (Grado y sobrecarga de estrés)</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Colesterol</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Referencia colesterol</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Glucosa</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Referencia glucosa</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Tensión arterial sistólica </th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Tensión arterial diastólica</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Referencia tensión arterial</th> "
                + "<th style='background: #ff1717; color: #fafafa; text-align: center; font-weight: bold;'>Resultado estilo de vida (Riesgo Bajo-Moderado-Alto)</th> "
        + "</tr>";
}