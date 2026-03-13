var extensionesPermitidas = "", limiteBytesPorArchivo = 0;

function cargarConfiguracionesGeneralesNotaEvo() {
    $.ajax({
        type: 'POST',
        contentType: "application/json;charset=utf-8",
        async: false,
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServiceNotaEvolucion.asmx/ConfiguracionesGenerales',
        dataType: 'json',
        data: '{}',
        success: function (data) {
            var resultado = JSON.parse(data.d);
            $.each(resultado, function (llave, valor) {
                if (valor.Variable == "LimteTamanoPorArchivo") {
                    limiteBytesPorArchivo = parseInt(valor.Valor)
                }
                if (valor.Variable == "ExtensionesValidas") {
                    extensionesPermitidas = valor.Valor;
                }
            });
        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled = true);
        }
    });
}
 
/*----------------------------------------------------------------------------------------
Metodo que carga de inicio el grupo de enfermedades
-----------------------------------------------------------------------------------------*/
function cargaGrupoEnfermedades() {
    var grupoEnfermedades = document.getElementById('catalogoGrupoEnfermedades');
    var i = 1;
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServiceNotaEvolucion.asmx/cargaGrupoEnfermedades',
        dataType: 'json',
        data: JSON.stringify({}),
        success: function (data) {
            if (data.d.length > 0) {
                grupoEnfermedades.options[0] = new Option("Seleccione", "0");
                grupoEnfermedades.value = grupoEnfermedades.options[0];
                data.d.forEach(function (element) {
                    grupoEnfermedades.options[i] = new Option(element.descGrupoEnfermedad, element.idGrupoEnfermedad);
                    i += 1;
                });
            }
        },
        error: function (err) {
        }
    });
}

/*----------------------------------------------------------------------------------------
metodo que agrega el tipo de consulta de forma dinamica a el front
-----------------------------------------------------------------------------------------*/
function cargaTipoConsulta() {
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServiceNotaEvolucion.asmx/cargaTipoConsulta',
        dataType: 'json',
        data: JSON.stringify({}),
        success: function (data) {
            $("#tipoNotaEvolucion").html('');
            if (data.d != "") {
                data.d.forEach(function (element) {
                    $("#tipoConsulta").append('<div class="radioBtn" ><input type="radio" name="rTipoConsulta" value="' + element.idTipoConsulta + '"/>' + " " + "<label>" + element.descTipoConsulta + "</label></div>");
                });
            }
        },
        error: function (err) {
        }
    });
}

/*----------------------------------------------------------------------------------------
Funcion que obtiene los radiobuttons del tipo de atencion medica y los genera  de forma dinamica
-----------------------------------------------------------------------------------------*/
function obtenerTipoAtencionMedica() {
    $(document).ready(function () {
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceNotaEvolucion.asmx/ObtenerTipoAtencionMedica',
            dataType: 'json',
            data: JSON.stringify({}),
            success: function (data) {
                $("#rblTipoDeAtencion").html('');

                if (data.d != "") {
                    data.d.forEach(function (element) {
                        $("#rblTipoDeAtencion").append('<div class="radioBtn" ><input type="radio" class="rincapacidad" name="tipoAtencion" value="' + element.IdCatTipoAtencionMedica + '"/>' + " " + "<label>" + element.DescTipoAtencionMedica + '</label></div>');
                    });
                }
            },
            error: function (err) {
            }
        });
    });
}

/*----------------------------------------------------------------------------------------
Metodo que carga lainformacion del empleado seleccionada en la tabla
-----------------------------------------------------------------------------------------*/
function ConsultarModificacionNotaEvolucion() {
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/MasterService.asmx/LlenaEntidadEvolucionMedica',
        dataType: 'json',
        data: JSON.stringify({}),
        success: function (data) {

            if (data.d != null) {
                document.getElementById("txtNombreEmpleado").value = data.d.NombreCompleto;
                document.getElementById("txtEdadEmpleado").value = data.d.Edad + " años";
                document.getElementById("txtAntiguedaEnCompania").value = data.d.AntiguedadEmpresa;
                document.getElementById("txtUnidadOperativa").value = data.d.LugarDeTrabajo.DescCatLugarTrabajo;
                document.getElementById("txtEstacionTrabajo").value = data.d.NivelEmpresa.DescCatNivel;
                document.getElementById("hidIdCatLugarDeTrabajo").value = data.d.LugarDeTrabajo.IdCatLugarTrabajo;
                document.getElementById("hidPuestoTrabajo").value = data.d.NivelEmpresa.IdCatNivel;
            }
        },
        error: function (err) {
        }
    });
}

/*----------------------------------------------------------------------------------------
Metodo valida que exista un colaborador en la sesion
-----------------------------------------------------------------------------------------*/
function validaSesionColaboradorNota() {
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/MasterService.asmx/validaSesionActivaColaborador',
        dataType: 'json',
        data: JSON.stringify({}),
        success: function (data) {
            var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
            if (data.d == null) {
                document.getElementById("pnlBusqueda").style.display = "none";
                document.getElementById("pnlBusquedaModificacion").style.display = 'none';
                document.getElementById("ConsultaImageNota").style.display = 'block';
                document.getElementById("pnlBotonesAlta").style.display = 'none';
                document.getElementById("pnlAlta").style.display = 'none';
            } else if (data.d != null && document.getElementById("pnlBusqueda").style.display == "none" && modulo == 'Alta') {
                muestraModulosNotaEvolucion();
                fechaServidor();
                ConsultarModificacionNotaEvolucion();
                document.getElementById("ConsultaImageNota").style.display = 'none';
                document.getElementById("pnlAlta").style.display = "block";
                document.getElementById("pnlBotonesAlta").style.display = 'block';
                document.getElementById("camposObligatorios").style.display = 'block';
            } else if (data.d != null && document.getElementById("pnlBusqueda").style.display == "none" && modulo != 'Alta') {
                muestraModulosNotaEvolucion();
                iniciaTablaNotaEvolucionModificacion();
                fechaServidor();
                iniciaTablaNotaEvolucion();
                ConsultarModificacionNotaEvolucion();
                document.getElementById("pnlAlta").style.display = 'none';
                document.getElementById("pnlBotonesAlta").style.display = 'none';
                document.getElementById("pnlBotonesAlta").style.display = 'none';
                document.getElementById("ConsultaImageNota").style.display = 'none';
                document.getElementById("pnlBotonesAlta").style.display = 'none';
            }
        },
        error: function (err) {

        }
    });
}

/*----------------------------------------------------------------------------------------
Metodo valida que exista un medíco en la sesion
-----------------------------------------------------------------------------------------*/
function validaSesionMedicorNota() {
    $(document).ready(function () {
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/MasterService.asmx/validaSesionActivaMedico',
            dataType: 'json',
            data: JSON.stringify({}),
            success: function (data) {
                if (data.d != null) {
                    document.getElementById("txtNombreDoctor").value = data.d.NombreCompletoEmpleado;
                    document.getElementById("txtCedulaProfesional").value = data.d.CedulaProfesional;
                    document.getElementById("idMedico").value = data.d.IdEmpleado;
                }
            },
            error: function (err) {

            }
        });
    });
}

/*----------------------------------------------------------------------------------------
Funcion que muesra los divs de la pantalla
-----------------------------------------------------------------------------------------*/
function muestraModulosNotaEvolucion() {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    switch (modulo) {
        case "Alta":
            document.getElementById("pnlBusqueda").style.display = 'none';
            document.getElementById("pnlBotonesModificar").style.display = 'none';
            obtenerTipoAtencionMedica();
            cargaGrupoEnfermedades();
            cargaTipoConsulta();
            break;
        case "Consulta":
            document.getElementById("pnlAlta").style.display = 'none';
            document.getElementById("pnlBotonesAlta").style.display = 'none';
            document.getElementById("pnlBotonesModificar").style.display = 'none';
            document.getElementById("camposObligatorios").style.display = 'none';
            consultaNotaEvolucion();
            break;
        case "Modificaciones":
            document.getElementById("pnlAlta").style.display = 'none';
            document.getElementById("pnlBotonesAlta").style.display = 'none';
            document.getElementById("pnlBotonesModificar").style.display = 'none';
            document.getElementById("camposObligatorios").style.display = 'none';
            modificaNotaEvolucion();
            break;
    }
}

/*----------------------------------------------------------------------------------------
funcion que da de alta una nota de evolucion
-----------------------------------------------------------------------------------------*/
var idFichaMedica;
function agregarNotaEvolucion() {
    var txtFechaDeAtencion = document.getElementById("txtFechaDeAtencion").value;
    var txtProximaConsulta = document.getElementById("txtProximaConsulta").value;
    var txtNombreEmpleado = document.getElementById("txtNombreEmpleado").value;
    var txtEdadEmpleado = document.getElementById("txtEdadEmpleado").value;
    var tipoAtencion = document.getElementsByName("tipoAtencion").value;
    var txtAntiguedaEnCompania = document.getElementById("txtAntiguedaEnCompania").value;
    var txtUnidadOperativav = document.getElementById("txtUnidadOperativa").value;
    var hidIdCatLugarDeTrabajo = document.getElementById("hidIdCatLugarDeTrabajo").value;
    var hidIdEvolucionMedica = document.getElementById("hidIdEvolucionMedica").value;
    var txtEstacionTrabajo = document.getElementById("txtEstacionTrabajo").value;
    var hidPuestoTrabajo = document.getElementById("hidPuestoTrabajo").value;
    var txtImpresionDiagnostico = document.getElementById("txtImpresionDiagnostico").value;
    var txtNombreDoctor = document.getElementById("txtNombreDoctor").value;
    var idMedico = document.getElementById("idMedico").value;
    var txtAntiguedadPosicionActual = document.getElementById("txtAntiguedadPosicionActual").value;
    var txtCedulaProfesional = document.getElementById("txtCedulaProfesional").value;
    var txtSubjetivo = document.getElementById("txtSubjetivo").value;
    var txtObjetivo = document.getElementById("txtObjetivo").value;
    var txtEvaluacion = document.getElementById("txtEvaluacion").value;
    var txtPlan = document.getElementById("txtPlan").value;
    var txtObservaciones = document.getElementById("txtObservaciones").value;
    var rTipoConsulta = document.getElementsByName("rTipoConsulta").value;
    var catalogoGrupoEnfermedades = document.getElementById("catalogoGrupoEnfermedades").value;
    var GuardarbtnGuardarMod = document.getElementById("btnGuardar").disabled;
    guararNotaEvolucion = true;

    var parametros = []
    if (txtNombreEmpleado == "") {
        //document.getElementById("mensajeColaborador").style.display = 'block';
    } else if (!$('input[name="rTipoConsulta"]').is(':checked')) {
        muestraMensajeGeneral("Debe seleccionar un tipo de consulta.", guararNotaEvolucion);
    } else if (catalogoGrupoEnfermedades == "0") {
        muestraMensajeGeneral("Debe seleccionar un grupo de enfermedad.", guararNotaEvolucion);
    }
        //else if (txtProximaConsulta == "") {
        //    muestraMensajeGeneral("La próxima consulta es obligatoria.", guararNotaEvolucion);
        //}
    else if (txtImpresionDiagnostico == "") {
        muestraMensajeGeneral("Impresión diagnóstica no puede estar vacía .", guararNotaEvolucion);
    } else if (!$('input[name="tipoAtencion"]').is(':checked')) {
        muestraMensajeGeneral("Debe seleccionar un tipo de atención.", guararNotaEvolucion);
    }
        //else if (txtProximaConsulta < txtFechaDeAtencion) {
        //    muestraMensajeGeneral("La fecha de próxima consulta debe ser posterior a la fecha actual.", guararNotaEvolucion);
        //}
    else if (!$('input[name="rblIncapacidaEmpleado"]').is(':checked')) {
        muestraMensajeGeneral("Debe seleccionar si requiere incapacidad.", guararNotaEvolucion);
    } else {
        parametros[0] = txtNombreEmpleado.trim();
        parametros[1] = txtEdadEmpleado.replace("años", "").trim();
        parametros[2] = txtAntiguedaEnCompania.trim();
        parametros[3] = $('input:radio[name=tipoAtencion]:checked').val();
        parametros[4] = hidIdCatLugarDeTrabajo.trim();
        parametros[5] = hidPuestoTrabajo.trim();
        parametros[6] = txtImpresionDiagnostico.trim();
        parametros[7] = txtFechaDeAtencion;
        parametros[8] = idMedico.trim();
        parametros[9] = txtSubjetivo.trim();
        parametros[10] = txtObjetivo.trim();
        parametros[11] = txtEvaluacion.trim();
        parametros[12] = txtPlan.trim();
        parametros[13] = $('input[name=rblIncapacidaEmpleado]:checked').val();
        parametros[14] = txtObservaciones.trim();
        parametros[15] = null;
        parametros[16] = txtProximaConsulta;
        parametros[17] = 0;
        parametros[18] = $('input[name=rTipoConsulta]:checked').val();
        parametros[19] = catalogoGrupoEnfermedades;
        parametros[20] = "";
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceNotaEvolucion.asmx/agregarNotaEvolucion',
            dataType: 'json',
            data: JSON.stringify({ parametros: parametros }),
            success: function (data) {
                idFichaMedica = data.d;
                var IdEvolucionMedica = data.d;
                if ($("#fluUploadFile").val() != ""){//Si existe archivo adjunto se envia el archivo
                    var adjunto = document.getElementById('fluUploadFile').files[0];
                    fn_enviarArchivosNotaEvolucion(IdEvolucionMedica, [adjunto]);
                }
                else{
                    document.getElementById("registroAgregado").style.display = "block";
                }
            },
            error: function (err) {
                muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", guararNotaEvolucion);
            }
        });
    }
}

/*----------------------------------------------------------------------------------------
funcion que invoca la funcion de consulta o modificacion dependiendo el caso
-----------------------------------------------------------------------------------------*/
function validaNotaEvolucion() {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    var parametrosModulo = [];
    switch (modulo) {
        case "Consulta":
            parametrosModulo[0] = "AppTema/imagenes/icon-consulta.png";
            parametrosModulo[1] = "consultarNotaEvolucion";
            parametrosModulo[2] = "AppTema/imagenes/descargar.png";//Icono para apartado de descarga.
            break;
        case "Modificaciones":
            parametrosModulo[0] = "AppTema/imagenes/icon-editar.png";
            parametrosModulo[1] = "modificarNotaEvolucion";
            break;
    }
    return parametrosModulo;
}

/*----------------------------------------------------------------------------------------
Funcion que llena la tabla de las  notas de evolucion existentes para el usuario
-----------------------------------------------------------------------------------------*/
function consultaNotaEvolucion() {

    $(document).ready(function () {
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceNotaEvolucion.asmx/ConsultarNotaEvolucion',
            dataType: 'json',
            data: JSON.stringify({}),
            success: function (data) {
                if (data.d != "") {
                    llenaTablaNotaEvolucion(JSON.stringify(data));
                }
            },
            error: function (err) {
            }
        });
    });
}

/*----------------------------------------------------------------------------------------
Funcion que obtiene el pdf amostrar en la consulta
-----------------------------------------------------------------------------------------*/
function consultarNotaEvolucion(idEvolucionMedica, tipoPdf) {
    if (tipoPdf == "1") {//Si se solicita generar pdf no es necesario llamar el servicio getArchivoPdfConsultaEvolucion
        window.open('WfNotaEvolucionPdf.aspx?IdReporteMedicoPdf=1&IdEvolucionMedica=' + idEvolucionMedica, '_blank');
    } else {//Si no se solicita pdf se genera descarga de archivo adjunto.
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceNotaEvolucion.asmx/getArchivoPdfConsultaEvolucion',
            dataType: 'json',
            data: JSON.stringify({ idEvolucionMedica: idEvolucionMedica }),
            success: function (data) {
                var archivoRespuesta = data.d.split("|");

                if (data.d != "" && data.d != "||" && tipoPdf == "2") {
                    //var pdfWindow = window.open("");//Se remplaza iframe con elemento <a> En lugar de abrir una nueva ventana y generar elli el archivo con iframe.
                    //var extension = data.d.split("|");
                    //pdfWindow.document.write("<iframe width='100%' height='100%' src='data:" + extension[1] + ";base64, " + extension[2] + "'></iframe>")
                    var archivoAdjunto = base64toBlob(archivoRespuesta[2], archivoRespuesta[1]);
                    var link = document.createElement('a');
                    link.href = window.URL.createObjectURL(archivoAdjunto);
                    link.download = archivoRespuesta[0] + "." + archivoRespuesta[1].split('/').pop();
                    link.click();
                }
                    //else if (tipoPdf == "1") {
                    //    window.open('WfNotaEvolucionPdf.aspx?IdReporteMedicoPdf=1&IdEvolucionMedica=' + idEvolucionMedica, '_blank');
                    //}
                else {
                    muestraMensajeGeneral("La nota de evolución no cuenta con archivo adjunto.", document.getElementById("btnGuardarMod").disabled)
                }
            },
            error: function (err) {
            }
        });
    }
}

/*----------------------------------------------------------------------------------------
Funcion que obtiene la informacion de la nota de evolucion a modificar
-----------------------------------------------------------------------------------------*/
function modificaNotaEvolucion() {
    $(document).ready(function () {
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceNotaEvolucion.asmx/ConsultarModificacionNotaEvolucion',
            dataType: 'json',
            data: JSON.stringify({}),
            success: function (data) {
                if (data.d != "") {
                    llenaTablaNotaEvolucionModificacion(JSON.stringify(data));
                }
            },
            error: function (err) {
            }
        });
    });
}

/*----------------------------------------------------------------------------------------
Funcion que obtiene la informacion de la nota de evolucion a consultar
-----------------------------------------------------------------------------------------*/
function llenaTablaNotaEvolucion(data) {
    var parametros = validaNotaEvolucion();
    cursor = "style=cursor:pointer;";
    var datajson = JSON.parse(data);
    $("#tablaNotaEvolucion").DataTable().clear();
    var length = Object.keys(datajson.d).length;
    for (var i = 0; i < length; i++) {
        var notaEvolucion = datajson.d[i];
        var newRow = "<span " + cursor + " ><img src=" + parametros[0] + " onclick=" + parametros[1] + "(" + notaEvolucion.IdEvolucionMedica + ","+ "1"+");" + "></span>";//carga por sistema
        var newRowDownload = "<span " + cursor + " ><img src=" + parametros[2] + " onclick=" + parametros[1] + "(" + notaEvolucion.IdEvolucionMedica + "," + "2" + ");" + " style='width: 30px;'></span>";//elemento para descarga de archivos.
        $('#tablaNotaEvolucion').dataTable().fnAddData([
            notaEvolucion.fechaStr,
            notaEvolucion.ImpresionDiagnostica,
            notaEvolucion.Medico.NombreCompletoMedico,
            newRow,
            newRowDownload
        ]);
        document.getElementById("pnlAlta").style.display = 'none';
        document.getElementById("pnlBotonesAlta").style.display = 'none';
        document.getElementById("pnlBusqueda").style.display = 'block';
    }
}

function llenaTablaNotaEvolucionModificacion(data) {
    var parametros = validaNotaEvolucion();
    cursor = "style=cursor:pointer;";
    var datajson = JSON.parse(data);
    $("#tablaNotaEvolucionModificacion").DataTable().clear();
    var length = Object.keys(datajson.d).length;
    for (var i = 0; i < length; i++) {
        var notaEvolucion = datajson.d[i];
        var newRow = "<span " + cursor + " ><img src=" + parametros[0] + " onclick=" + parametros[1] + "(" + notaEvolucion.IdEvolucionMedica + ","+ "1"+");" + "></span>";//carga por sistema
        $('#tablaNotaEvolucionModificacion').dataTable().fnAddData([
            notaEvolucion.fechaStr,
            notaEvolucion.ImpresionDiagnostica,
            notaEvolucion.Medico.NombreCompletoMedico,
            newRow
        ]);
        document.getElementById("pnlAlta").style.display = 'none';
        document.getElementById("pnlBotonesAlta").style.display = 'none';
        document.getElementById("pnlBusqueda").style.display = 'none';
        document.getElementById("pnlBusquedaModificacion").style.display = 'block';
    }
}

/*----------------------------------------------------------------------------------------
Funcion que limpia los campos del formulario de nota de evolucion
-----------------------------------------------------------------------------------------*/
function cancelarNotaEvolucion() {
    $("#calendarioNotaConsulta").addClass("fa fa-calendar"); 
    document.getElementById("txtImpresionDiagnostico").value = "";
    document.getElementById("catalogoGrupoEnfermedades").value = "0";
    document.getElementById("txtSubjetivo").value = "";
    document.getElementById("txtObjetivo").value = "";
    document.getElementById("txtEvaluacion").value = "";
    document.getElementById("txtPlan").value = "";
    document.getElementById("txtObservaciones").value = "";
    document.getElementById("fluUploadFile").src = "";
    $("#lblUploadFile").html("Selecciona un archivo").css("font-weight", "");;
    $('#dateTimePickerConsultaNotaEvolucion').datetimepicker('setDate', new Date());
    $('#txtProximaConsulta').val('');
    $('input:radio[name=tipoAtencion]').each(function (i, v) {
        v.checked = false;
    });
    $('input:radio[name=rblIncapacidaEmpleado]').each(function (i, v) {
        v.checked = false;
    });
    $('input:radio[name=rTipoConsulta]').each(function (i, v) {
        v.checked = false;
    });
}

/*----------------------------------------------------------------------------------------
Funcion que oculta divs
-----------------------------------------------------------------------------------------*/
function cancelarModificaNotaEvolucion() {
    document.getElementById("pnlAlta").style.display = 'none';
    document.getElementById("pnlBotonesModificar").style.display = 'none';
    document.getElementById("pnlBusqueda").style.display = "none";
    document.getElementById("pnlBusquedaModificacion").style.display = "block";
}

/*----------------------------------------------------------------------------------------
Funcion que obtiene los datos cuando se va amodificar una nota de evolucion
-----------------------------------------------------------------------------------------*/
function modificarNotaEvolucion(IdEvolucionMedica) {
    obtieneDatosTrabajador();
    obtieneDatosConsultaMedica(IdEvolucionMedica);
    idFichaMedica = IdEvolucionMedica;
    //document.getElementById("pnlUploadFile").style.display = 'none';
    document.getElementById("fluUploadFile").value = "";
    document.getElementById("fluUploadFile").src = "";
    //document.getElementById("lblUploadFile").innerHTML = "Selecciona un archivo";
    document.getElementById("pnlAlta").style.display = 'block';
    document.getElementById("pnlBotonesModificar").style.display = 'block';
    document.getElementById("camposObligatorios").style.display = 'block';
    document.getElementById("pnlBusqueda").style.display = "none";
    document.getElementById("pnlBusquedaModificacion").style.display = "none";
}

/*----------------------------------------------------------------------------------------
Funcion que obtiene los datos cuando se va amodificar una nota de evolucion
-----------------------------------------------------------------------------------------*/
function obtieneDatosConsultaMedica(IdEvolucionMedica) {
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServiceNotaEvolucion.asmx/ObtenerConsultaPorId',
        dataType: 'json',
        data: JSON.stringify({ IdEvolucionMedica: IdEvolucionMedica }),
        success: function (data) {
            if (data.d != "") {
                document.getElementById("txtAntiguedaEnCompania").value = data.d.AntiguedadEmpresa;
                document.getElementById("txtUnidadOperativa").value = data.d.UnidadOperativaEmpleado.DescCatLugarTrabajo;
                document.getElementById("hidIdCatLugarDeTrabajo").value = data.d.UnidadOperativaEmpleado.IdCatLugarTrabajo;
                document.getElementById("txtImpresionDiagnostico").value = data.d.ImpresionDiagnostica;
                //document.getElementById("txtEstacionTrabajo").value //pendiente por validar
                document.getElementById("hidPuestoTrabajo").value = data.d.PuestoEmpleado.IdCatNivel;
                if (data.d.fechaStrProximaConsulta == "01/01/2015 07:00") {
                    document.getElementById("txtProximaConsulta").value = "";
                } else {
                    document.getElementById("txtProximaConsulta").value = data.d.fechaStrProximaConsulta;
                }
                document.getElementById("txtSubjetivo").value = data.d.Subjetivo;
                document.getElementById("txtObjetivo").value = data.d.Objetivo;
                document.getElementById("txtEvaluacion").value = data.d.Evaluacion;
                document.getElementById("txtPlan").value = data.d.PlanEvolucion
                document.getElementById("hidIdEvolucionMedica").value = data.d.IdEvolucionMedica;
                document.getElementById("txtObservaciones").value = data.d.Observaciones;
                document.getElementById("idTipoAtencion").value = data.d.AtencionMedica.IdCatTipoAtencionMedica;
                document.getElementById("idGrupoEnfermedadesH").value = data.d.entGrupoEnfermedades.idGrupoEnfermedad;
                document.getElementById("idTipoConsultaH").value = data.d.entTipoConsulta.idTipoConsulta;
                $('input:radio[name=rblIncapacidaEmpleado]')[data.d.Incapacidad].checked = true;
                if (data.d.NombreArchivo == "")//Se agrega nombre de archivo adjunto si es que existe.
                    $("#lblUploadFile").html("Selecciona un archivo").css("font-weight", "");
                else
                    $("#lblUploadFile").html(data.d.NombreArchivo + "." + (data.d.Extension.split("/").pop())).css("font-weight", "bold");
                obtenerTipoAtencionMedica();
                cargaGrupoEnfermedades();
                cargaTipoConsulta();
            }
        },
        error: function (err) {
        }
    });
}

/*----------------------------------------------------------------------------------------
Funcion que obtiene la informacion del trabajador
-----------------------------------------------------------------------------------------*/
function obtieneDatosTrabajador() {
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServiceNotaEvolucion.asmx/ConsultarInfoNotaEvolucion',
        dataType: 'json',
        data: JSON.stringify({}),
        success: function (data) {
            if (data.d != "") {
                document.getElementById("txtNombreEmpleado").value = data.d.NombreCompleto;
                document.getElementById("txtEdadEmpleado").value = data.d.EdadEmpleado + " años";
                document.getElementById("txtAntiguedaEnCompania").value = data.d.AntiguedadEmpresa;
                document.getElementById("txtUnidadOperativa").value = data.d.LugarDeTrabajo.DescCatLugarTrabajo;
                document.getElementById("txtEstacionTrabajo").value = data.d.NivelEmpresa.DescCatNivel;
                document.getElementById("hidIdCatLugarDeTrabajo").value = data.d.LugarDeTrabajo.IdCatLugarTrabajo;
                document.getElementById("hidPuestoTrabajo").value = data.d.NivelEmpresa.IdCatNivel;
            }
        },
        error: function (err) {
        }
    });
}

/*----------------------------------------------------------------------------------------
funcion que carga el pdf 
-----------------------------------------------------------------------------------------*/
var x;
function cargaPDF(fluUploadFile, lblUploadFile) {
    var file = fluUploadFile.files[0];
    var reader = new FileReader();
    if (!(new RegExp("(" + extensionesPermitidas + ")$", "i").test(fluUploadFile.value))) {
        $("#" + lblUploadFile).html("Selecciona un archivo").css("font-weight", "");
        document.getElementById(fluUploadFile.id).value = "";
        document.getElementById(fluUploadFile.id).src = "";
        muestraMensajeGeneral("El formato del archivo debe ser: </br>" + extensionesPermitidas.replace(/\|/g, ', ').replace(/\./g, ''), document.getElementById("btnGuardarMod").disabled)
    } else if (file.size > limiteBytesPorArchivo) {//Se agrega validacion de tamaño de archivo.
        $("#" + lblUploadFile).html("Selecciona un archivo").css("font-weight", "");
        document.getElementById(fluUploadFile.id).value = "";
        document.getElementById(fluUploadFile.id).src = "";
        muestraMensajeGeneral("El archivo no debe ser mayor a " + formatFileSize(limiteBytesPorArchivo), document.getElementById("btnGuardar").disabled)
    } else {
        $("#" + lblUploadFile).html(file.name).css("font-weight", "bold");
    }
}

/*----------------------------------------------------------------------------------------
Funcion que oculta mensaje de que se agrego una nota de evolucion
-----------------------------------------------------------------------------------------*/
function ocultaMsjAgregadoNE() {
    document.getElementById("registroAgregado").style.display = "none";
    cancelarNotaEvolucion();
}

/*----------------------------------------------------------------------------------------
Funcion que genera el pdf al dar click al boton descargar cuando se da de alta una nota 
-----------------------------------------------------------------------------------------*/
function generaPDFNotaEvolucion() {
    window.open('WfNotaEvolucionPdf.aspx?IdReporteMedicoPdf=1&IdEvolucionMedica=' + idFichaMedica, '_blank');
}

/*----------------------------------------------------------------------------------------
Funcion que oculta el mensaje al cancelar la modificacion de nota de evolucion
-----------------------------------------------------------------------------------------*/
function ocultaMensajeSeguro() {
    document.getElementById("mesajeModificarNotaEvolucion").style.display = "none";
}

/*----------------------------------------------------------------------------------------
Funcion que valida los campos obligatorios antes de modificar la nota de evolucion
-----------------------------------------------------------------------------------------*/
function modificacionNotaEvolucion() {
    var txtFechaDeAtencion = document.getElementById("txtFechaDeAtencion").value;
    var txtProximaConsulta = document.getElementById("txtProximaConsulta").value;
    var txtNombreEmpleado = document.getElementById("txtNombreEmpleado").value;
    var txtImpresionDiagnostico = document.getElementById("txtImpresionDiagnostico").value;
    var catalogoGrupoEnfermedades = document.getElementById("catalogoGrupoEnfermedades").value;
    var GuardarbtnGuardarMod = document.getElementById("btnGuardar").disabled;
    guararNotaEvolucion = true;

    if (!$('input[name="rTipoConsulta"]').is(':checked')) {
        muestraMensajeGeneral("Debe seleccionar un tipo de consulta.", guararNotaEvolucion);
    } else if (catalogoGrupoEnfermedades == "0") {
        muestraMensajeGeneral("Debe seleccionar un grupo de enfermedad.", guararNotaEvolucion);
    } else if (txtImpresionDiagnostico == "") {
        muestraMensajeGeneral("Impresión diagnóstica no puede estar vacía .", guararNotaEvolucion);
    } else if (!$('input[name="tipoAtencion"]').is(':checked')) {
        muestraMensajeGeneral("Debe seleccionar un tipo de atención.", guararNotaEvolucion);
    } else if (!$('input[name="rblIncapacidaEmpleado"]').is(':checked')) {
        muestraMensajeGeneral("Debe seleccionar si requiere incapacidad.", guararNotaEvolucion);
    } else {
        document.getElementById("mesajeModificarNotaEvolucion").style.display = "block";
    }
}

/*----------------------------------------------------------------------------------------
Funcion que modifica la nota de evolucion
-----------------------------------------------------------------------------------------*/
function modificarNota() {
    var txtFechaDeAtencion = document.getElementById("txtFechaDeAtencion").value;
    var txtProximaConsulta = document.getElementById("txtProximaConsulta").value;
    var txtNombreEmpleado = document.getElementById("txtNombreEmpleado").value;
    var txtEdadEmpleado = document.getElementById("txtEdadEmpleado").value;
    var tipoAtencion = document.getElementsByName("tipoAtencion").value;
    var txtAntiguedaEnCompania = document.getElementById("txtAntiguedaEnCompania").value;
    var txtUnidadOperativav = document.getElementById("txtUnidadOperativa").value;
    var hidIdCatLugarDeTrabajo = document.getElementById("hidIdCatLugarDeTrabajo").value;
    var hidIdEvolucionMedica = document.getElementById("hidIdEvolucionMedica").value;
    var txtEstacionTrabajo = document.getElementById("txtEstacionTrabajo").value;
    var hidPuestoTrabajo = document.getElementById("hidPuestoTrabajo").value;
    var txtImpresionDiagnostico = document.getElementById("txtImpresionDiagnostico").value;
    var txtNombreDoctor = document.getElementById("txtNombreDoctor").value;
    var idMedico = document.getElementById("idMedico").value;
    var txtAntiguedadPosicionActual = document.getElementById("txtAntiguedadPosicionActual").value;
    var txtCedulaProfesional = document.getElementById("txtCedulaProfesional").value;
    var txtSubjetivo = document.getElementById("txtSubjetivo").value;
    var txtObjetivo = document.getElementById("txtObjetivo").value;
    var txtEvaluacion = document.getElementById("txtEvaluacion").value;
    var txtPlan = document.getElementById("txtPlan").value;
    var txtObservaciones = document.getElementById("txtObservaciones").value;
    var rTipoConsulta = document.getElementsByName("rTipoConsulta").value;
    var catalogoGrupoEnfermedades = document.getElementById("catalogoGrupoEnfermedades").value;
    var archivoPdf = document.getElementById("fluUploadFile").src;
    document.getElementById("mesajeModificarNotaEvolucion").style.display = 'none';
    var parametros = []
    parametros[0] = txtNombreEmpleado.trim();
    parametros[1] = txtEdadEmpleado.replace("años", "").trim();
    parametros[2] = txtAntiguedaEnCompania.trim();
    parametros[3] = $('input:radio[name=tipoAtencion]:checked').val();
    parametros[4] = hidIdCatLugarDeTrabajo.trim();
    parametros[5] = hidPuestoTrabajo.trim();
    parametros[6] = txtImpresionDiagnostico.trim();
    parametros[7] = txtFechaDeAtencion;
    parametros[8] = idMedico.trim();
    parametros[9] = txtSubjetivo.trim();
    parametros[10] = txtObjetivo.trim();
    parametros[11] = txtEvaluacion.trim();
    parametros[12] = txtPlan.trim();
    parametros[13] = $('input[name=rblIncapacidaEmpleado]:checked').val();
    parametros[14] = txtObservaciones.trim();
    parametros[15] = "";
    parametros[20] = "";
    //if (document.getElementById("fluUploadFile").value == "") {
    //    parametros[15] = "";
    //    parametros[20] = "";
    //} else {
    //	parametros[15] = archivoPdf.split(",")[1];
    //	parametros[20] = $('#fluUploadFile')[0].files[0].type;
    //}
    parametros[16] = txtProximaConsulta;
    parametros[17] = idFichaMedica;
    parametros[18] = $('input[name=rTipoConsulta]:checked').val();
    parametros[19] = catalogoGrupoEnfermedades;
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServiceNotaEvolucion.asmx/actualizaNotaEvolucion',
        dataType: 'json',
        data: JSON.stringify({ parametros: parametros }),
        success: function (data) {
            if (data.d > 0) {
                if ($("#fluUploadFile").val() != "") {//Se envia archivo cuando existe.
                    var adjunto = document.getElementById('fluUploadFile').files[0];
                    fn_enviarArchivosNotaEvolucion(idFichaMedica, [adjunto], false);
                }
                else {
                    ocultaMensajeSeguro();
                }
                //splitsArchivoNotaEvolucion(idFichaMedica);
            } else {
                muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", guardarbtnGuardarMod);
            }
        },
        error: function (err) {
        }
    });

}

/*----------------------------------------------------------------------------------------
Funcion que obtiene el base 64 del archivo y tipo de archivo, ademas de eso hace un split
al base64
-----------------------------------------------------------------------------------------*/
function splitsArchivoNotaEvolucion(idFichaMedica) {
    var archivoPdf = "";
    var tipoArchivo = "";
    var splitArchivoPdf = "";
    archivoPdf = document.getElementById("fluUploadFile").src;
    tipoArchivo = $('#fluUploadFile')[0].files[0].type;
    splitArchivoPdf = archivoPdf.split(",")[1];
    console.log($('#fluUploadFile'));
    //10 valor unico agregador solo como tipo de auxiliar para archivo de nota de evolucion
    agregaArchivoNotaEvolucion(splitArchivoPdf, idFichaMedica, 10, tipoArchivo);
    
    console.log(document.getElementById("fluUploadFile").src);
}
/*----------------------------------------------------------------------------------------
Funcion que divide el archivo en pedazos de 100000 caracteres
-----------------------------------------------------------------------------------------*/
function agregaArchivoNotaEvolucion(archivo, idFichaMedica, idTipoAuxiliar, tipoArchivo) {
    var tamanoFragmento = 100000
    var t_framento = 0;
    var esUltimoFragmento = false;
    for (var i = 0; i < archivo.length; i += tamanoFragmento) {
        var fragmento;
        t_framento = i;
        if (archivo.length > i + tamanoFragmento) {
            fragmento = archivo.substring(t_framento, i + tamanoFragmento);
        } else {
            fragmento = archivo.substring(t_framento, archivo.length);
            esUltimoFragmento = true;
        }
        enviarFramentoArchivoAServidorNE(fragmento, esUltimoFragmento, idFichaMedica, idTipoAuxiliar, tipoArchivo);
    }
    
    document.getElementById("mensajeOkModificacionNotaEvolucion").style.display = "block";
}
/*----------------------------------------------------------------------------------------
Funcion que envia archivo de nota de evolucion al servidor
-----------------------------------------------------------------------------------------*/
function enviarFramentoArchivoAServidorNE(fragmento, esUltimoFragmento, idFichaMedica, idTipoAuxiliar, tipoArchivo) {
    $.ajax({
        type: 'POST',
        contentType: "application/json;charset=utf-8",
        async: false,
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServiceNotaEvolucion.asmx/ingresaArchivoNE',
        dataType: 'json',
        data: JSON.stringify({ fragmento: fragmento, esUltimoFragmento: esUltimoFragmento, idFichaMedica: idFichaMedica, idTipoAuxiliar: idTipoAuxiliar, tipoArchivo: tipoArchivo }),
        success: function (data) {
           
        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled = true);
        }
    });
}

/*----------------------------------------------------------------------------------------
Funcion que oculta mensaje de que se modifico correctamente la nota de evolucion
-----------------------------------------------------------------------------------------*/
function ocultaMensajeOkModificacionNotaEvolucion() {
    document.getElementById("mensajeOkModificacionNotaEvolucion").style.display = "none";
    document.getElementById("pnlAlta").style.display = "none";
    document.getElementById("pnlBotonesModificar").style.display = "none";
    document.getElementById("camposObligatorios").style.display = 'none';
}

//Metodo para enviar archivo-
function fn_enviarArchivosNotaEvolucion(IdEvolucionMedica, dataArchivos, esAlta) {
    var Data = new FormData();
    $.each(dataArchivos, function (indice, valor) {
        Data.append(indice, valor);
    });
    Data.append('IdEvolucionMedica', IdEvolucionMedica);
    $.ajax({
        type: "POST",
        url: 'Servicios/ServiceNotaEvolucion.asmx/ingresaArchivoNotaEvolucion',
        contentType: false,
        dataType: 'xml',//Tipo de respuesta que devuelve el servicio
        processData: false,//no procesa envio ni respuesta (Se envia y recibe tal cual se generan los datos).
        data: Data,
        success: function (resultado) {
            if (esAlta)
                $("#registroAgregado").css("display", "block");
            else
                ocultaMensajeSeguro();
        },
        error: function (XMLHttpRequest, textStatus, errorThrown) {
            muestraMensajeGeneral("Ocurrió un error en carga de archivos, intente mas tarde. " + errorThrown);
        }
    });
}

//Conversor de base 64 en archivo.
//Recibe la cadena en base64
//Recibe tipo de contenido(MIME).
function base64toBlob(base64Data, contentType) {
    contentType = contentType || '';
    var sliceSize = 512;
    var byteCharacters = atob(base64Data);
    var bytesLength = byteCharacters.length;
    var slicesCount = Math.ceil(bytesLength / sliceSize);
    var byteArrays = new Array(slicesCount);

    for (var sliceIndex = 0; sliceIndex < slicesCount; ++sliceIndex) {
        var begin = sliceIndex * sliceSize;
        var end = Math.min(begin + sliceSize, bytesLength);

        var bytes = new Array(end - begin);
        for (var offset = begin, i = 0; offset < end; ++i, ++offset) {
            bytes[i] = byteCharacters[offset].charCodeAt(0);
        }
        byteArrays[sliceIndex] = new Uint8Array(bytes);
    }
    return new Blob(byteArrays, { type: contentType });
}


//Devuelve el equivalente de bytes en GB, MB o KB
function formatFileSize(bytes) {
    if (typeof bytes !== 'number') {
        return '';
    }

    if (bytes >= 1073741824) {
        return (bytes / 1073741824).toFixed(2) + ' GB';
    }

    if (bytes >= 1048576) {
        return (bytes / 1048576).toFixed(2) + ' MB';
    }

    return (bytes / 1024).toFixed(2) + ' KB';
}