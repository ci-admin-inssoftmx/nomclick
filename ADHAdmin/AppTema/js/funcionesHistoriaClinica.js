var archivosGabinete = [], archivosLaboratorio = [], archivoHistoriaPdf = [];
var extensionesPermitidas = "", limiteBytesPorArchivo = 0;

$(function () {

    $('#drop a').click(function () {
        // Simulate a click on the file input button
        // to show the file browser dialog
        $(this).parent().find('input').click();
    });

    $('#drop2 a').click(function () {
        // Simulate a click on the file input button
        // to show the file browser dialog
        $(this).parent().find('input').click();
    });
    $("#diagnosticos-tab, #entrega-tab").on('click', function () {
        //Al dar clic en auxiliares diagnostico o recomendaciones se consultan las configuraciones generales.
        fn_consultaConfiguracinGeneral();
    });
});

var hc = 1;
function cargaPdfHistoria(fluUploadFileHistoria, lblUploadFileHistoria) {
    var adjuntos = [];
    var contador = 1;
    var file = fluUploadFileHistoria.files[0];
    var reader = new FileReader();
    var filePath = fluUploadFileHistoria.value;
    var typeAplication = file.type;
    var allowedExtensions = new RegExp("(" + extensionesPermitidas + ")$", "i");//expresion regular según configuraciones generales.
    if (!allowedExtensions.exec(filePath)) {
        document.getElementById(lblUploadFileHistoria).innerHTML = "Selecciona un archivo";
        document.getElementById(fluUploadFileHistoria.id).value = "";
        document.getElementById(fluUploadFileHistoria.id).src = "";
        muestraMensajeGeneral("El formato del archivo debe ser: </br>" + extensionesPermitidas.replace(/\|/g, ', ').replace(/\./g, ''), document.getElementById("btnGuardar").disabled)
    } else if (file.size > limiteBytesPorArchivo) {//Se agrega validacion de tamaño de archivo
        document.getElementById(lblUploadFileHistoria).innerHTML = "Selecciona un archivo";
        document.getElementById(fluUploadFileHistoria.id).value = "";
        document.getElementById(fluUploadFileHistoria.id).src = "";
        muestraMensajeGeneral("El archivo no debe ser mayor a " + formatFileSize(limiteBytesPorArchivo), document.getElementById("btnGuardar").disabled)
    } else {
        if ($("#archivoHC1").attr('src') != "") {
            $("#itemFileHistorial1").addClass("uploadVisible").attr("name", "");
            $("#nameFileHistorial1").html(file.name);
            $("#pesoFileHistorial1").html(formatFileSize(file.size));
        }
        archivoHistoriaPdf[0] = file;
    }
}

function formatFileSize(bytes) {//Se corrigen valores para la conversion byetes.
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

var countGabinete = 0;
function cargaPDFGabineteHistoriaClinica(upl) {
    var adjuntos = [];
    var contador = 1;
    var file = upl.files[0];
    var reader = new FileReader();
    var filePath = upl.value;
    var typeAplication = file.type;
    var allowedExtensions = new RegExp("(" + extensionesPermitidas + ")$", "i");//expresion regular según configuraciones generales.
    if (!allowedExtensions.exec(filePath)) {
        document.getElementById(upl.id).value = "";
        document.getElementById(upl.id).src = "";
        muestraMensajeGeneral("El formato del archivo debe ser: </br>" + extensionesPermitidas.replace(/\|/g, ', ').replace(/\./g, ''), document.getElementById("btnGuardar").disabled)
    } else if (file.size > limiteBytesPorArchivo) {//Se agrega validacion de tamaño de archivo
        document.getElementById(upl.id).value = "";
        document.getElementById(upl.id).src = "";
        muestraMensajeGeneral("El archivo no debe ser mayor a " + formatFileSize(limiteBytesPorArchivo), document.getElementById("btnGuardar").disabled)
    } else {
        var numeroDeArchivos = archivosGabinete.length;
        if (numeroDeArchivos < 3) {
            $("#idFormGabinete .upload").removeClass("uploadVisible").attr("name","");;
            archivosGabinete.push(file);//Se agrega archivo a arreglo de archivos.
            $.each(archivosGabinete, function (indice, valor) {//Se muestran en interfaz archivos seleccionados
                if (typeof (valor) == "string") {//Si el contenido del arreglo es string se agrega id de arcjivo que no se debe borrar.
                    $("#item" + (indice + 1)).addClass("uploadVisible").attr("name", valor.split('|')[2]);
                    $("#name" + (indice + 1)).html(valor.split('|')[0]);
                    $("#peso" + (indice + 1)).html(formatFileSize(parseInt(valor.split('|')[1])));
                } else {
                    $("#item" + (indice + 1)).addClass("uploadVisible").attr("name", "");
                    $("#name" + (indice + 1)).html(valor.name);
                    $("#peso" + (indice + 1)).html(formatFileSize(valor.size));
                }
            });
        } else {
            muestraMensajeGeneral("Excediste el máximo de archivos. ", document.getElementById("btnGuardar").disabled)
        }
    }

}

var countLaboratorio = 1;
function cargaPDFLaboralClinica(upl) {
    var file = upl.files[0];
    var adjuntos = [];
    var contador = 1;
    var reader = new FileReader();
    var filePath = upl.value;
    var typeAplication = file.type;
    var allowedExtensions = new RegExp("(" + extensionesPermitidas + ")$", "i");//expresion regular según configuraciones generales.
    if (!allowedExtensions.exec(filePath)) {
        document.getElementById(upl.id).value = "";
        document.getElementById(upl.id).src = "";
        muestraMensajeGeneral("El formato del archivo debe ser: </br>" + extensionesPermitidas.replace(/\|/g, ', ').replace(/\./g, ''), document.getElementById("btnGuardar").disabled)
    } else if (file.size > limiteBytesPorArchivo) {//Se agrega validacion de tamaño de archivo
        document.getElementById(upl.id).value = "";
        document.getElementById(upl.id).src = "";
        muestraMensajeGeneral("El archivono no debe ser mayor a " + formatFileSize(limiteBytesPorArchivo), document.getElementById("btnGuardar").disabled)
    } else {
        var numeroDeArchivos = archivosLaboratorio.length;
        if (numeroDeArchivos < 3) {
            $("#idFormLab .upload").removeClass("uploadVisible").attr("name", "");;
            archivosLaboratorio.push(file);//Se agrega archivo a arreglo de archivos.
            $.each(archivosLaboratorio, function (indice, valor) {//Se muestran en interfaz archivos seleccionados
                if (typeof (valor) == "string") {//Si el contenido del arreglo es string se agrega id de arcjivo que no se debe borrar.
                    $("#itemLaboral" + (indice + 1)).addClass("uploadVisible").attr("name", valor.split('|')[2]);
                    $("#nameLaboral" + (indice + 1)).html(valor.split('|')[0]);
                    $("#pesoLaboral" + (indice + 1)).html(formatFileSize(parseInt(valor.split('|')[1])));
                } else {                          
                    $("#itemLaboral" + (indice + 1)).addClass("uploadVisible").attr("name", "");
                    $("#nameLaboral" + (indice + 1)).html(valor.name);
                    $("#pesoLaboral" + (indice + 1)).html(formatFileSize(valor.size));
                }
            });
        } else {
            muestraMensajeGeneral("Excediste el máximo de archivos. ", document.getElementById("btnGuardar").disabled)
        }
    }
}

function llenaCamposDinamicos() {
    historiaLaboralExposicionAgentes();
    historiaFamiliarAntecedentes();
    signosSintomasEnfermedad();
    exploracionFisica();
}

function historiaLaboralExposicionAgentes() {
    $(document).ready(function () {
        $.ajax({
            async: false,
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceHistoriaClinica.asmx/HistoriaLaboralExposicionAgentes',
            dataType: 'json',
            data: JSON.stringify({}),
            success: function (data) {
                document.getElementById("DivHistoriaLaboralExposicionAgentes").innerHTML = data.d;
            },
            error: function (err) {
            }
        });
    });
}

function historiaFamiliarAntecedentes() {
    $(document).ready(function () {
        $.ajax({
            async: false,
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceHistoriaClinica.asmx/HistoriaFamiliarAntecedentes',
            dataType: 'json',
            data: JSON.stringify({}),
            success: function (data) {
                document.getElementById("DivHistoriaFamiliarAntecedentes").innerHTML = data.d;
            },
            error: function (err) {
            }
        });
    });
}

function signosSintomasEnfermedad() {
    $(document).ready(function () {
        $.ajax({
            async: false,
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceHistoriaClinica.asmx/SignosSintomasEnfermedad',
            dataType: 'json',
            data: JSON.stringify({}),
            success: function (data) {
                document.getElementById("DivSignosSintomasEnfermedad").innerHTML = data.d;
            },
            error: function (err) {
            }
        });
    });
}

function exploracionFisica() {
    $(document).ready(function () {
        $.ajax({
            async: false,
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceHistoriaClinica.asmx/ExploracionFisica',
            dataType: 'json',
            data: JSON.stringify({}),
            success: function (data) {
                document.getElementById("DivExploracionFisica").innerHTML = data.d;
            },
            error: function (err) {
            }
        });
    });
}

function llenaListas() {

    llenarDdlEstadoCivil();
    llenarDdlEscolaridad();
    //llenarDdlAniosTabaquismo();
    llenarDdlExfumador();
    llenarDdlResultadoClinico();
    llenarDdlCriterioCompatibilidad();
    llenarDdlGradoSalud();
    llenarDdlGradoSubGrupo();
}

function llenarDdlEstadoCivil() {
    $(document).ready(function () {
        var estadoCivil = document.getElementById("ddlEstadoCivil");
        var i = 1;
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceHistoriaClinica.asmx/LlenarDdlEstadoCivil',
            dataType: 'json',
            data: JSON.stringify({}),
            success: function (data) {
                if (data.d.length > 0) {
                    estadoCivil.options[0] = new Option("Seleccione", "0");
                    data.d.forEach(function (element) {

                        estadoCivil.options[i] = new Option(element.DescCatEstadoCivil, element.IdCatEstadoCivil);
                        i = i + 1;
                    });
                }
            },
            error: function (err) {
            }
        });
    });
}

function llenarDdlEscolaridad() {
    $(document).ready(function () {
        var escolaridad = document.getElementById("ddlEscolaridad");
        var i = 1;
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceHistoriaClinica.asmx/LlenarDdlEscolaridad',
            dataType: 'json',
            data: JSON.stringify({}),
            success: function (data) {
                if (data.d.length > 0) {
                    escolaridad.options[0] = new Option("Seleccione", "0");
                    data.d.forEach(function (element) {
                        escolaridad.options[i] = new Option(element.DescCatEscolaridad, element.IdCatEscolaridad);
                        i = i + 1;
                    });
                }
            },
            error: function (err) {
            }
        });
    });
}

function llenarDdlAniosTabaquismo() {
    $(document).ready(function () {
        var tabaquismo = document.getElementById("ddlAniosTabaquismo");
        var i = 1;
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceHistoriaClinica.asmx/LlenarDdlTabaquismo',
            dataType: 'json',
            data: JSON.stringify({}),
            success: function (data) {
                if (data.d.length > 0) {
                    tabaquismo.options[0] = new Option("Seleccione", "0");
                    data.d.forEach(function (element) {
                        tabaquismo.options[i] = new Option(element.DescCatTabaquismoAnosHabito, element.IdCatTabaquismoAnosHabito);
                        i = i + 1;
                    });
                }
            },
            error: function (err) {
            }
        });
    });
}

function llenarDdlExfumador() {
    $(document).ready(function () {
        var exFumador = document.getElementById("ddlExFumador");
        var i = 0;
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceHistoriaClinica.asmx/LlenarDdlExfumador',
            dataType: 'json',
            data: JSON.stringify({}),
            success: function (data) {
                if (data.d.length > 0) {

                    //exFumador.options[0] = new Option("Seleccione:", "0");
                    data.d.forEach(function (element) {

                        exFumador.options[i] = new Option(element.DescCatTabaquismoExfumador, element.IdCatTabaquismoExfumador);
                        i = i + 1;
                    });
                }
            },
            error: function (err) {
            }
        });
    });
}

function llenarDdlResultadoClinico() {
    $(document).ready(function () {
        var resultadoClinico = document.getElementById("ddlResultadoClinico");
        var i = 0;
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceHistoriaClinica.asmx/LlenarDdlResultadoClinico',
            dataType: 'json',
            data: JSON.stringify({}),
            success: function (data) {
                if (data.d.length > 0) {
                    //resultadoClinico.options[0] = new Option("Seleccione:", "0");
                    data.d.forEach(function (element) {

                        resultadoClinico.options[i] = new Option(element.DescCatGradoSaludPorDiagnostico, element.IdCatGradoSaludPorDiagnostico);
                        i = i + 1;
                    });
                }
            },
            error: function (err) {
                muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
            }
        });
    });
}

function llenarDdlCriterioCompatibilidad() {
    $(document).ready(function () {
        var compatibilidad = document.getElementById("ddlCriterioNoCompatibilidad");
        var i = 0;
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceHistoriaClinica.asmx/LlenarDdlCompatibilidad',
            dataType: 'json',
            data: JSON.stringify({}),
            success: function (data) {
                if (data.d.length > 0) {
                    //compatibilidad.options[0] = new Option("Seleccione:", "0");
                    data.d.forEach(function (element) {
                        compatibilidad.options[i] = new Option(element.DescCatCaracteristicasCompatibilidadHistoriaClinica, element.IdCatCaracteristicasCompatibilidadHistoriaClinica);
                        i = i + 1;
                    });
                }
            },
            error: function (err) {
            }
        });
    });
}

function llenarDdlGradoSalud() {
    $(document).ready(function () {
        var gradoSalud = document.getElementById("ddlGradoSalud");
        var i = 0;
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceHistoriaClinica.asmx/LlenarDdlGradoSalud',
            dataType: 'json',
            data: JSON.stringify({}),
            success: function (data) {
                if (data.d.length > 0) {
                    //gradoSalud.options[0] = new Option("Seleccione:", "0");
                    data.d.forEach(function (element) {
                        gradoSalud.options[i] = new Option(element.DescCatGradoSalud, element.IdCatGradoSalud);
                        i = i + 1;
                    });
                }
            },
            error: function (err) {
            }
        });
    });
}

function llenarDdlGradoSubGrupo() {
    $(document).ready(function () {
        var resultadosubGrupo = document.getElementById("ddlSubGradoSalud");
        var count = 1;
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceHistoriaClinica.asmx/LlenarDdlSubGrupoSalud',
            dataType: 'json',
            data: JSON.stringify({}),
            success: function (data) {
                if (data.d.length > 0) {
                    resultadosubGrupo.options[0] = new Option("Seleccione", "0");

                    data.d.forEach(function (element) {
                        resultadosubGrupo.options[count] = new Option(element.DescCatGradoSalud, element.IdCatGradoSalud);
                        count = count + 1;
                    });
                }
            },
            error: function (err) {
            }
        });
    });
}

function getInfoGeneralStaff() {
    $(document).ready(function () {
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceHistoriaClinica.asmx/getInfoGeneralStaff',
            dataType: 'json',
            data: JSON.stringify({}),
            success: function (data) {
                if (data.d.Empleado.IdEmpleado != 0) {
                    document.getElementById("IdNombreMedico").value = data.d.Empleado.NombreCompleto;
                }
            },
            error: function (err) {
            }
        });
    });
}

function LlenarFichaIdentificacionColaborador() {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    getInfoGeneralStaff();

    $(document).ready(function () {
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
                if (data.d.IdEmpleado != 0) {
                    switch (modulo) {
                        case "Alta":
                            document.getElementById("IdAltaHistoria").style.display = 'block';
                            var tipoColaborador = data.d.TipoColaborador;
                            if (tipoColaborador == 2) {
                                //Es candidato
                                document.getElementById("IdTipoHistoriaEMC").checked = true;
                                document.getElementById("IdTipoHistoriaEMP").style.visibility = "hidden";
                                document.getElementById("IdTipoHistoriaRetorno").style.visibility = "hidden";
                                document.getElementById("IdTipoHistoriaRetiro").style.visibility = "hidden";
                            }
                            else {
                                document.getElementById("IdTipoHistoriaEMP").checked = true;
                                document.getElementById("IdTipoHistoriaEMC").style.visibility = "hidden";
                            }
                            controlesInicio();
                            ValidaHistoriaTerminada();
                            document.getElementById("IdImageHistoria").style.display = 'none';
                            break;
                        case "Consulta":
                            document.getElementById("IdAltaHistoria").style.display = 'none';
                            document.getElementById("IdGridHistoria").style.display = 'block';
                            document.getElementById("IdImageHistoria").style.display = 'none';
                            obtenerTablaHistoria();
                            break;
                        case "Modificaciones":
                            document.getElementById("IdImageHistoria").style.display = 'none';
                            document.getElementById("IdAltaHistoria").style.display = 'none';
                            document.getElementById("IdGridHistoria").style.display = 'block';
                            document.getElementById("pnlUploadFileHistoria").style.display = 'none';
                            document.getElementById("idFormGabinete").style.display = 'block';
                            document.getElementById("idFormLab").style.display = 'block';
                            //document.getElementById("IdImageHistoria").style.display = 'block';
                            obtenerTablaHistoria();
                            var tipoColaborador = data.d.TipoColaborador;
                            if (tipoColaborador == 2) {
                                //Es candidato
                                document.getElementById("IdTipoHistoriaEMC").checked = true;
                                document.getElementById("IdTipoHistoriaEMP").style.visibility = "hidden";
                                document.getElementById("IdTipoHistoriaRetorno").style.visibility = "hidden";
                                document.getElementById("IdTipoHistoriaRetiro").style.visibility = "hidden";
                            }
                            else {
                                document.getElementById("IdTipoHistoriaEMP").checked = true;
                                document.getElementById("IdTipoHistoriaEMC").style.visibility = "hidden";
                            }
                            controlesInicio();
                            break;
                    }

                    document.getElementById("IdNombre").value = data.d.nombres;
                    document.getElementById("IdApellidoPaterno").value = data.d.apellidoPaterno;
                    document.getElementById("IdApellidoMaterno").value = data.d.apellidoMaterno;
                    document.getElementById("ddlEstadoCivil").value = data.d.EstadoCivil.IdCatEstadoCivil;
                    document.getElementById("ddlEscolaridad").value = data.d.Escolaridad.IdCatEscolaridad;
                    document.getElementById("txtFechaNacimiento").value = data.d.fechaNacimiento;
                    document.getElementById("txtEdad").value = data.d.Edad;
                    document.getElementById("ddlGenero").value = data.d.idGenero;
                    document.getElementById("IdPosicionActual").value = data.d.NivelEmpresa.DescCatNivel;
                    document.getElementById("IdRazonSocial").value = data.d.LugarDeTrabajo.DescCatLugarTrabajo;
                    document.getElementById("IdUnidadOperativa").value = data.d.UnidadNegocio.DescCatUnidadNegocio;
                    document.getElementById("IdFechaRealizacion").value = data.d.FechaDeAtencionEmpleado;
                    document.getElementById("IdGinecoObstetrico").style.display = (data.d.idGenero == "0") ? 'block' : 'none';
                }
                else {
                    document.getElementById("IdImageHistoria").style.display = 'block';
                    // muestraTipoHistoriaMensaje('2');
                }
            },
            error: function (err) {
            }
        });
    });
}

function controlesInicio() {
    //Exposicion agentes
    document.getElementById('RuidoNo').checked = true;
    document.getElementById('IluminacionNo').checked = true;
    document.getElementById('TemperaturasExtremasNo').checked = true;
    document.getElementById('VibracionesNo').checked = true;
    document.getElementById('RadiacionesNo').checked = true;
    //Quimicos
    document.getElementById('NeblinasNo').checked = true;
    document.getElementById('HumosNo').checked = true;
    document.getElementById('PolvosNo').checked = true;
    document.getElementById('LiquidosNo').checked = true;
    document.getElementById('GasesyvaporesNo').checked = true;
    document.getElementById('ContactoconproductoquimicoNo').checked = true;
    //Biologicos 
    document.getElementById('MicroorganismospatogenosNo').checked = true;
    document.getElementById('FluidoscorporalesNo').checked = true;
    //Ergonómicos  
    document.getElementById('SentadotiempoprolongadoNo').checked = true;
    document.getElementById('DepietiempoprolongadoNo').checked = true;
    document.getElementById('MovimientosrepetitivosNo').checked = true;
    document.getElementById('PosicionesforzadasNo').checked = true;
    document.getElementById('LevantamientodecargasNo').checked = true;
    //Psicosociales  
    document.getElementById('SobrecargalaboralNo').checked = true;
    document.getElementById('TurnosNo').checked = true;
    //Mecánicos 
    document.getElementById('CaidasNo').checked = true;
    document.getElementById('HerramientamanualNo').checked = true;
    document.getElementById('MaquinasNo').checked = true;
    document.getElementById('ProyeccionesNo').checked = true;

    document.getElementById('RuidoAnios').value = "N/A";
    document.getElementById('RuidoHora').value = "N/A";

    document.getElementById('IluminacionAnios').value = "N/A";
    document.getElementById('IluminacionHora').value = "N/A";

    document.getElementById('TemperaturasExtremasAnios').value = "N/A";
    document.getElementById('TemperaturasExtremasHora').value = "N/A";

    document.getElementById('VibracionesAnios').value = "N/A";
    document.getElementById('VibracionesHora').value = "N/A";

    document.getElementById('RadiacionesAnios').value = "N/A";
    document.getElementById('RadiacionesHora').value = "N/A";

    document.getElementById('NeblinasAnios').value = "N/A";
    document.getElementById('NeblinasHora').value = "N/A";

    document.getElementById('HumosAnios').value = "N/A";
    document.getElementById('HumosHora').value = "N/A";

    document.getElementById('PolvosAnios').value = "N/A";
    document.getElementById('PolvosHora').value = "N/A";

    document.getElementById('LiquidosAnios').value = "N/A";
    document.getElementById('LiquidosHora').value = "N/A";

    document.getElementById('GasesyvaporesAnios').value = "N/A";
    document.getElementById('GasesyvaporesHora').value = "N/A";

    document.getElementById('ContactoconproductoquimicoAnios').value = "N/A";
    document.getElementById('ContactoconproductoquimicoHora').value = "N/A";

    document.getElementById('MicroorganismospatogenosAnios').value = "N/A";
    document.getElementById('MicroorganismospatogenosHora').value = "N/A";

    document.getElementById('FluidoscorporalesAnios').value = "N/A";
    document.getElementById('FluidoscorporalesHora').value = "N/A";

    document.getElementById('SentadotiempoprolongadoAnios').value = "N/A";
    document.getElementById('SentadotiempoprolongadoHora').value = "N/A";

    document.getElementById('DepietiempoprolongadoAnios').value = "N/A";
    document.getElementById('DepietiempoprolongadoHora').value = "N/A";

    document.getElementById('MovimientosrepetitivosAnios').value = "N/A";
    document.getElementById('MovimientosrepetitivosHora').value = "N/A";

    document.getElementById('PosicionesforzadasAnios').value = "N/A";
    document.getElementById('PosicionesforzadasHora').value = "N/A";

    document.getElementById('LevantamientodecargasAnios').value = "N/A";
    document.getElementById('LevantamientodecargasHora').value = "N/A";

    document.getElementById('SobrecargalaboralAnios').value = "N/A";
    document.getElementById('SobrecargalaboralHora').value = "N/A";

    document.getElementById('TurnosAnios').value = "N/A";
    document.getElementById('TurnosHora').value = "N/A";

    document.getElementById('CaidasAnios').value = "N/A";
    document.getElementById('CaidasHora').value = "N/A";

    document.getElementById('HerramientamanualAnios').value = "N/A";
    document.getElementById('HerramientamanualHora').value = "N/A";

    document.getElementById('MaquinasAnios').value = "N/A";
    document.getElementById('MaquinasHora').value = "N/A";

    document.getElementById('ProyeccionesAnios').value = "N/A";
    document.getElementById('ProyeccionesHora').value = "N/A";

    document.getElementById('IdDiabeticoNo').checked = true;
    document.getElementById('IdCardiovascularesNo').checked = true;
    document.getElementById('IdRenalesNo').checked = true;
    document.getElementById('IdNeurologicosNo').checked = true;
    document.getElementById('IdOncologicosNo').checked = true;
    document.getElementById('IdRespiratoriosNo').checked = true;
    document.getElementById('IdHipertensosNo').checked = true;
    document.getElementById('IdTraumaticosNo').checked = true;
    document.getElementById('IdQuirurgicosNo').checked = true;
    document.getElementById('IdEpilepticosNo').checked = true;
    document.getElementById('IdLumbalgiasNo').checked = true;
    document.getElementById('IdAlergicosNo').checked = true;
    document.getElementById('IdOtrosNo').checked = true;

    document.getElementById('IdDiabeticoComentarios').value = "N/A";
    document.getElementById('IdCardiovascularesComentarios').value = "N/A";
    document.getElementById('IdRenalesComentarios').value = "N/A";
    document.getElementById('IdNeurologicosComentarios').value = "N/A";
    document.getElementById('IdOncologicosComentarios').value = "N/A";
    document.getElementById('IdRespiratoriosComentarios').value = "N/A";
    document.getElementById('IdHipertensosComentarios').value = "N/A";
    document.getElementById('IdTraumaticosComentarios').value = "N/A";
    document.getElementById('IdQuirurgicosComentarios').value = "N/A";
    document.getElementById('IdEpilepticosComentarios').value = "N/A";
    document.getElementById('IdLumbalgiasComentarios').value = "N/A";
    document.getElementById('IdAlergicosComentarios').value = "N/A";
    document.getElementById('IdOtrosComentarios').value = "N/A";

    document.getElementById('IdTransfusionesNo').checked = true;
    document.getElementById('IdMedicamentoNo').checked = true;
    document.getElementById('IdTabaquismoNo').checked = true;
    document.getElementById('IdAlcoholismoNo').checked = true;
    document.getElementById('IdDrogaNo').checked = true;
    document.getElementById('IdLesionesNo').checked = true;
    document.getElementById('IdEjercicioNo').checked = true;
    document.getElementById('noRiesgo1').checked = true;
    document.getElementById('noEnfermedad1').checked = true;

    disableIncapacidades("rt", true, 1, false);
    disableIncapacidades("eg", true, 1, false);

    document.getElementById('IdGabineteRadiografiaNoRealiza').checked = true;
    document.getElementById('IdGabineteRxAPNoRealiza').checked = true;
    document.getElementById('IdGabineteAudiometriaNoRealiza').checked = true;
    document.getElementById('IdGabineteEspirometriaNoRealiza').checked = true;
    document.getElementById('IdGabineteEkgNoRealiza').checked = true;
    document.getElementById('IdLaboratorioBiometriaNoRealiza').checked = true;
    document.getElementById('IdLaboratorioQuimicaNoRealiza').checked = true;
    document.getElementById('IdLaboratorioExamenNoRealiza').checked = true;
    document.getElementById('IdLaboratorioAntidopingNoRealiza').checked = true;
    document.getElementById('IdTipoResultadoCompatible').checked = true;
}

function muestraTipoHistoriaMensaje(idTipoMensaje) {
    textoMensaje = (idTipoMensaje == '2') ? "No olvides cargar un colaborador para comenzar la consulta" : "El colaborador ya cuenta con una historia clínica en esta fecha";
    document.getElementById("IdMensajeHistoriaClinica").style.display = 'block';
    document.getElementById("IdMensaje").innerHTML = textoMensaje;
    document.getElementById("IdImagenHistoriaClinica").src = 'AppTema/images/icon-ok80.png';
    document.getElementById("IdBotonAceptar").style.display = 'block';
    document.getElementById("IdBotonSeguro").style.display = 'none';
    document.getElementById("IdBotonAceptarModificacion").style.display = 'none';
    document.getElementById("IdBotonCancelar").style.display = 'none';
}

function ocultaMensajeHistoria() {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    document.getElementById("IdMensajeHistoriaClinica").style.display = 'none';
    switch (modulo) {
        case "Alta":
            document.getElementById('idHistoriaClinica').value = "0";
            location.reload();
            break;
        case "Modificaciones":
            break;
    }
}

function ocultaMensajeHistoriaModificacion() {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    document.getElementById("IdMensajeHistoriaClinica").style.display = 'none';
    document.getElementById('idHistoriaClinica').value = "0";
    switch (modulo) {
        case "Alta":
            location.href = "./WfHistoriaClinica.aspx?accion=3";
            break;
        case "Consulta":
            break;
        case "Modificaciones":
            location.reload();
            document.getElementById("IdAltaHistoria").style.display = 'none';
            document.getElementById("IdGridHistoria").style.display = 'block';
            //document.getElementById("IdImageHistoria").style.display = 'none';
            obtenerTablaHistoria();
            controlesInicio();
            break;
    }
}

function CalcularIMC() {
    var IMC = 0.0;
    var Talla = document.getElementById('IdTalla').value;
    var Peso = document.getElementById('IdPeso').value;

    if (Peso != "" && Talla != "") {
        var NuevaTalla = (parseFloat(Talla) * parseFloat(Talla));
        if (NuevaTalla != 0 && Peso != 0) {
            IMC = (parseFloat(Peso) / NuevaTalla).toFixed(2);
            document.getElementById('IdImc').value = IMC;
        }
        else {
            document.getElementById('IdImc').value = "0";
        }
    }
}

function calcularIndiceTabaquismo() {
    var Indice = 0;
    var NoCigarros = document.getElementById('IdNumeroCigarros').value;
    var AniosHabito = document.getElementById('IdAniosHabitoCigarros').value;

    if (NoCigarros != "" && AniosHabito != "") {
        var calculo = (parseFloat(NoCigarros) * parseFloat(AniosHabito));
        Indice = (parseFloat(calculo) / 20).toFixed(2);
        document.getElementById('IdIndiceTabaquismo').value = Indice;

    }
}

function mensajeGuardaHistoria() {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    switch (modulo) {
        case "Alta":
            //textoMensaje = "Registro agregado satisfactoriamente.";
            //document.getElementById("IdMensajeHistoriaClinica").style.display = 'block';
            //document.getElementById("IdMensaje").innerHTML = textoMensaje;
            //document.getElementById("IdImagenHistoriaClinica").src = 'AppTema/images/icon-ok80.png';
            //document.getElementById("IdBotonAceptar").style.display = 'block';
            //document.getElementById("IdBotonAceptarModificacion").style.display = 'none';
            //document.getElementById("IdBotonSeguro").style.display = 'none';
            //document.getElementById("IdBotonCancelar").style.display = 'none';
            //LIMPIA Controles FALTA
            //limpiaCamposHistoria();
            validaExisteHistoria(2, 2, 1);
            break;
        case "Consulta":
            break;
        case "Modificaciones":
            textoMensaje = "¿Estas seguro que quieres modificar?";
            document.getElementById("IdMensajeHistoriaClinica").style.display = 'block';
            document.getElementById("IdMensaje").innerHTML = textoMensaje;
            document.getElementById("IdImagenHistoriaClinica").src = 'AppTema/images/icon-ok80.png';
            document.getElementById("IdBotonAceptar").style.display = 'none';
            document.getElementById("IdBotonAceptarModificacion").style.display = 'none';
            document.getElementById("IdBotonSeguro").style.display = 'block';
            document.getElementById("IdBotonCancelar").style.display = 'block';
            break;
    }
}


function ocultamensajeGuardaHistoria() {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    switch (modulo) {
        case "Alta":
            textoMensaje = "Registro agregado satisfactoriamente.";
            document.getElementById("IdMensajeHistoriaClinica").style.display = 'none';
            document.getElementById("IdMensaje").innerHTML = textoMensaje;
            document.getElementById("IdImagenHistoriaClinica").src = 'AppTema/images/icon-ok80.png';
            document.getElementById("IdBotonAceptar").style.display = 'none';
            document.getElementById("IdBotonAceptarModificacion").style.display = 'none';
            document.getElementById("IdBotonSeguro").style.display = 'none';
            document.getElementById("IdBotonCancelar").style.display = 'none';
            //LIMPIA Controles FALTA
            break;
        case "Consulta":
            break;
        case "Modificaciones":
            textoMensaje = "¿Estas seguro que quieres modificar?";
            document.getElementById("IdMensajeHistoriaClinica").style.display = 'none';
            document.getElementById("IdMensaje").innerHTML = textoMensaje;
            document.getElementById("IdImagenHistoriaClinica").src = 'AppTema/images/icon-ok80.png';
            document.getElementById("IdBotonAceptar").style.display = 'none';
            document.getElementById("IdBotonAceptarModificacion").style.display = 'none';
            document.getElementById("IdBotonSeguro").style.display = 'none';
            document.getElementById("IdBotonCancelar").style.display = 'none';
            break;
    }
}

function mensajeGuardaHistoriaModificacion() {
    textoMensaje = "Registro agregado satisfactoriamente.";
    document.getElementById("IdMensajeHistoriaClinica").style.display = 'block';
    document.getElementById("IdMensaje").innerHTML = textoMensaje;
    document.getElementById("IdImagenHistoriaClinica").src = 'AppTema/images/icon-ok80.png';
    document.getElementById("IdBotonAceptar").style.display = 'none';
    document.getElementById("IdBotonAceptarModificacion").style.display = 'block';
    document.getElementById("IdBotonSeguro").style.display = 'none';
    document.getElementById("IdBotonCancelar").style.display = 'none';
    //LIMPIA Controles FALTA
    // limpiaCamposHistoria();
}

function disableIncapacidades(incapacidad, idTipo, num, remove) {


    if (incapacidad == "rt") {
        document.getElementById('diagnosticoRiesgo' + num).disabled = idTipo;
        document.getElementById('IppRiesgo' + num).disabled = idTipo;

        if (num > 1) {
            $("#dateTimePickerIncapacidad" + num).datetimepicker('disable');
        } else {
            $("#dateTimePickerIncapacidad").datetimepicker('disable');
        }
        document.getElementById('anoRiesgo' + num).disabled = idTipo;
        document.getElementById('duracionRiesgo' + num).disabled = idTipo;
        document.getElementById('descripcionRiesgo' + num).disabled = idTipo;


        if (idTipo) {
            document.getElementById('diagnosticoRiesgo' + num).value = "";
            document.getElementById('IppRiesgo' + num).value = "";
            document.getElementById('anoRiesgo' + num).value = "";
            document.getElementById('duracionRiesgo' + num).value = "";
            document.getElementById('descripcionRiesgo' + num).value = "";

        } else {

            if (num > 1) {
                $("#dateTimePickerIncapacidad" + num).datetimepicker('enable');
            } else {
                $("#dateTimePickerIncapacidad").datetimepicker('enable');
            }

        }
    } else if (incapacidad == "eg") {
        document.getElementById('diagnosticoEnfermedad' + num).disabled = idTipo;
        document.getElementById('InvalidezEnfermedad' + num).disabled = idTipo;

        if (num > 1) {
            $("#dateTimePickerIncapacidadMas" + num).datetimepicker('disable');
        } else {
            $("#dateTimePickerIncapacidadMas").datetimepicker('disable');
        }

        document.getElementById('anoEnfermedad' + num).disabled = idTipo;
        document.getElementById('duracionEnfermedad' + num).disabled = idTipo;
        document.getElementById('descripcionEnfermedad' + num).disabled = idTipo;

        if (idTipo) {
            document.getElementById('diagnosticoEnfermedad' + num).value = "";
            document.getElementById('InvalidezEnfermedad' + num).value = "";
            document.getElementById('anoEnfermedad' + num).value = "";
            document.getElementById('duracionEnfermedad' + num).value = "";
            document.getElementById('descripcionEnfermedad' + num).value = "";

        } else {

            if (num > 1) {
                $("#dateTimePickerIncapacidadMas" + num).datetimepicker('enable');
            } else {
                $("#dateTimePickerIncapacidadMas").datetimepicker('enable');
            }

        }
    }
}

function validaExisteHistoria(idTipoH, idTerminaHistoria, Tab) {
    var idTipoHistoria = idTipoH;
    var IdHC = document.getElementById('idHistoriaClinica').value;

    if (Tab == 1) {
        //return 0;
    }
    else if (Tab == "G") {
        var IdEdadInicioTrabajo = document.getElementById("IdEdadInicioTrabajo").value;

        if (IdEdadInicioTrabajo == "") {
            next(6);
            muestraMensajeGeneral("La edad de inicio de actividad laboral es obligatorio.", btnGuardar);
            return 0;
        }
        //else if (!actividad_fields()) {
        //    next(6);
        //    return 0;
        //}

        var RuidoSi = document.getElementById("RuidoSi");
        var IluminacionSi = document.getElementById("IluminacionSi");
        var TemperaturasExtremasSi = document.getElementById("TemperaturasExtremasSi");
        var VibracionesSi = document.getElementById("VibracionesSi");
        var RadiacionesSi = document.getElementById("RadiacionesSi");

        var NeblinasSi = document.getElementById("NeblinasSi");
        var HumosSi = document.getElementById("HumosSi");
        var PolvosSi = document.getElementById("PolvosSi");
        var LiquidosSi = document.getElementById("LiquidosSi");
        var GasesyvaporesSi = document.getElementById("GasesyvaporesSi");
        var ContactoconproductoquimicoSi = document.getElementById("ContactoconproductoquimicoSi");

        var MicroorganismospatogenosSi = document.getElementById("MicroorganismospatogenosSi");
        var FluidoscorporalesSi = document.getElementById("FluidoscorporalesSi");

        var SentadotiempoprolongadoSi = document.getElementById("SentadotiempoprolongadoSi");
        var DepietiempoprolongadoSi = document.getElementById("DepietiempoprolongadoSi");
        var MovimientosrepetitivosSi = document.getElementById("MovimientosrepetitivosSi");
        var PosicionesforzadasSi = document.getElementById("PosicionesforzadasSi");
        var LevantamientodecargasSi = document.getElementById("LevantamientodecargasSi");

        var SobrecargalaboralSi = document.getElementById("SobrecargalaboralSi");
        var TurnosSi = document.getElementById("TurnosSi");

        var CaidasSi = document.getElementById("CaidasSi");
        var HerramientamanualSi = document.getElementById("HerramientamanualSi");
        var MaquinasSi = document.getElementById("MaquinasSi");
        var ProyeccionesSi = document.getElementById("ProyeccionesSi");

        var RuidoAnios = document.getElementById("IdEdadInicioTrabajo").value;
        var RuidoHora = document.getElementById("RuidoHora").value;
        var IluminacionAnios = document.getElementById("IluminacionAnios").value;
        var IluminacionHora = document.getElementById("IluminacionHora").value;
        var TemperaturasExtremasAnios = document.getElementById("TemperaturasExtremasAnios").value;
        var TemperaturasExtremasHora = document.getElementById("TemperaturasExtremasHora").value;
        var VibracionesAnios = document.getElementById("VibracionesAnios").value;
        var VibracionesHora = document.getElementById("VibracionesHora").value;
        var RadiacionesAnios = document.getElementById("RadiacionesAnios").value;
        var RadiacionesHora = document.getElementById("RadiacionesHora").value;

        var NeblinasAnios = document.getElementById("NeblinasAnios").value;
        var NeblinasHora = document.getElementById("NeblinasHora").value;
        var HumosAnios = document.getElementById("HumosAnios").value;
        var HumosHora = document.getElementById("HumosHora").value;
        var PolvosAnios = document.getElementById("PolvosAnios").value;
        var PolvosHora = document.getElementById("PolvosHora").value;
        var LiquidosAnios = document.getElementById("LiquidosAnios").value;
        var LquidosHora = document.getElementById("LiquidosHora").value;
        var GasesyvaporesAnios = document.getElementById("GasesyvaporesAnios").value;
        var GasesyvaporesHora = document.getElementById("GasesyvaporesHora").value;
        var ContactoconproductoquimicoAnios = document.getElementById("ContactoconproductoquimicoAnios").value;
        var ContactoconproductoquimicoHora = document.getElementById("ContactoconproductoquimicoHora").value;

        var patogenosAnios = document.getElementById("MicroorganismospatogenosAnios").value;
        var patogenosHora = document.getElementById("MicroorganismospatogenosHora").value;
        var FluidoscorporalesAnios = document.getElementById("FluidoscorporalesAnios").value;
        var FluidoscorporalesHora = document.getElementById("FluidoscorporalesHora").value;

        var SentadotiempoprolongadoAnios = document.getElementById("SentadotiempoprolongadoAnios").value;
        var SentadotiempoprolongadoHora = document.getElementById("SentadotiempoprolongadoHora").value;
        var DepietiempoprolongadoAnios = document.getElementById("DepietiempoprolongadoAnios").value;
        var DepietiempoprolongadoHora = document.getElementById("DepietiempoprolongadoHora").value;
        var MovimientosrepetitivosAnios = document.getElementById("MovimientosrepetitivosAnios").value;
        var MovimientosrepetitivosHora = document.getElementById("MovimientosrepetitivosHora").value;
        var PosicionesforzadasAnios = document.getElementById("PosicionesforzadasAnios").value;
        var PosicionesforzadasHora = document.getElementById("PosicionesforzadasHora").value;
        var LevantamientodecargasAnios = document.getElementById("LevantamientodecargasAnios").value;
        var LevantamientodecargasHora = document.getElementById("LevantamientodecargasHora").value;

        var SobrecargalaboralAnios = document.getElementById("SobrecargalaboralAnios").value;
        var SobrecargalaboralHora = document.getElementById("SobrecargalaboralHora").value;
        var TurnosAnios = document.getElementById("TurnosAnios").value;
        var TurnosHora = document.getElementById("TurnosHora").value;

        var CaidasAnios = document.getElementById("CaidasAnios").value;
        var CaidasHora = document.getElementById("CaidasHora").value;
        var HerramientamanualAnios = document.getElementById("HerramientamanualAnios").value;
        var HerramientamanualHora = document.getElementById("HerramientamanualHora").value;
        var MaquinasAnios = document.getElementById("MaquinasAnios").value;
        var MaquinasHora = document.getElementById("MaquinasHora").value;
        var ProyeccionesAnios = document.getElementById("ProyeccionesAnios").value;
        var ProyeccionesHora = document.getElementById("ProyeccionesHora").value;

        var IdActividadesExtralaborales = document.getElementById("IdActividadesExtralaborales").value;

        if (RuidoSi.checked) {
            if (RuidoAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para ruido es obligatorio.", btnGuardar);
                return 0;
            } else if (RuidoHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para ruido es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (IluminacionSi.checked) {
            if (IluminacionAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Iluminacion es obligatorio.", btnGuardar);
                return 0;
            } else if (IluminacionHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Iluminacion es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (TemperaturasExtremasSi.checked) {
            if (TemperaturasExtremasAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para TemperaturasExtremas es obligatorio.", btnGuardar);
                return 0;
            } else if (TemperaturasExtremasHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para TemperaturasExtremas es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (VibracionesSi.checked) {
            if (VibracionesAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para vibraciones es obligatorio.", btnGuardar);
                return 0;
            } else if (VibracionesHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para vibraciones es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (RadiacionesSi.checked) {
            if (RadiacionesAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para radiaciones es obligatorio.", btnGuardar);
                return 0;
            } else if (RadiacionesHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para radiaciones es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (NeblinasSi.checked) {
            if (NeblinasAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para neblinas es obligatorio.", btnGuardar);
                return 0;
            } else if (NeblinasHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para neblinas es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (HumosSi.checked) {
            if (HumosAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para humos es obligatorio.", btnGuardar);
                return 0;
            } else if (HumosHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para humos es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (PolvosSi.checked) {
            if (PolvosAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para polvos es obligatorio.", btnGuardar);
                return 0;
            } else if (PolvosHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para polvos es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (LiquidosSi.checked) {
            if (LiquidosAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Liquidos es obligatorio.", btnGuardar);
                return 0;
            } else if (LquidosHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Liquidos es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (GasesyvaporesSi.checked) {
            if (GasesyvaporesAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Gasesyvapores es obligatorio.", btnGuardar);
                return 0;
            } else if (GasesyvaporesHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Gasesyvapores es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (ContactoconproductoquimicoSi.checked) {
            if (ContactoconproductoquimicoAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Contactoconproductoquimico es obligatorio.", btnGuardar);
                return 0;
            } else if (ContactoconproductoquimicoHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Contactoconproductoquimico es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (MicroorganismospatogenosSi.checked) {
            if (patogenosAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Microorganismospatogenos es obligatorio.", btnGuardar);
                return 0;
            } else if (patogenosHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Microorganismospatogenos es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (FluidoscorporalesSi.checked) {
            if (FluidoscorporalesAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Fluidoscorporales es obligatorio.", btnGuardar);
                return 0;
            } else if (FluidoscorporalesHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Fluidoscorporales es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (SentadotiempoprolongadoSi.checked) {
            if (SentadotiempoprolongadoAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Sentadotiempoprolongado es obligatorio.", btnGuardar);
                return 0;
            } else if (SentadotiempoprolongadoHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Sentadotiempoprolongado es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (DepietiempoprolongadoSi.checked) {
            if (DepietiempoprolongadoAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Depietiempoprolongado es obligatorio.", btnGuardar);
                return 0;
            } else if (DepietiempoprolongadoHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Depietiempoprolongado es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (MovimientosrepetitivosSi.checked) {
            if (MovimientosrepetitivosAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Movimientosrepetitivos es obligatorio.", btnGuardar);
                return 0;
            } else if (MovimientosrepetitivosHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Movimientosrepetitivos es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (PosicionesforzadasSi.checked) {
            if (PosicionesforzadasAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Posicionesforzadas es obligatorio.", btnGuardar);
                return 0;
            } else if (PosicionesforzadasHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Posicionesforzadas es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (LevantamientodecargasSi.checked) {
            if (LevantamientodecargasAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Levantamientodecargas es obligatorio.", btnGuardar);
                return 0;
            } else if (LevantamientodecargasHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Levantamientodecargas es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (SobrecargalaboralSi.checked) {
            if (SobrecargalaboralAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Sobrecargalaboral es obligatorio.", btnGuardar);
                return 0;
            } else if (SobrecargalaboralHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Sobrecargalaboral es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (TurnosSi.checked) {
            if (TurnosAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para turnos es obligatorio.", btnGuardar);
                return 0;
            } else if (TurnosHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para turnos es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (CaidasSi.checked) {
            if (CaidasAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Caidas es obligatorio.", btnGuardar);
                return 0;
            } else if (CaidasHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Caidas es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (HerramientamanualSi.checked) {
            if (HerramientamanualAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Herramientamanual es obligatorio.", btnGuardar);
                return 0;
            } else if (HerramientamanualHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Herramientamanual es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (MaquinasSi.checked) {
            if (MaquinasAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Maquinas es obligatorio.", btnGuardar);
                return 0;
            } else if (MaquinasHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Maquinas es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (ProyeccionesSi.checked) {
            if (ProyeccionesAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para proyecciones es obligatorio.", btnGuardar);
                return 0;
            } else if (ProyeccionesHoraProyeccionesHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para proyecciones es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (IdActividadesExtralaborales == "") {
            next(8);
            muestraMensajeGeneral("Las actividades extralaborales es obligatorio.", btnGuardar);
            return 0;
        }

        var ddlGrupoSanguineo = document.getElementById("ddlGrupoSanguineo").value;

        if (ddlGrupoSanguineo == 0) {
            next(14);
            muestraMensajeGeneral("El grupo sanguíneo es obligatorio.", btnGuardar);
            return 0;
        }

        var RespiratorioSignoSintoma = document.getElementById("RespiratorioSignoSintoma").value;
        var RespiratorioTiempoEvolucion = document.getElementById("RespiratorioTiempoEvolucion").value;
        var RespiratorioObservacionesSignoSintoma = document.getElementById("RespiratorioObservacionesSignoSintoma").value;

        var DigestivoSignoSintoma = document.getElementById("DigestivoSignoSintoma").value;
        var DigestivoTiempoEvolucion = document.getElementById("DigestivoTiempoEvolucion").value;
        var DigestivoObservacionesSignoSintoma = document.getElementById("DigestivoObservacionesSignoSintoma").value;

        var CardiovascularSignoSintoma = document.getElementById("CardiovascularSignoSintoma").value;
        var CardiovascularTiempoEvolucion = document.getElementById("CardiovascularTiempoEvolucion").value;
        var CardiovascularObservacionesSignoSintoma = document.getElementById("CardiovascularObservacionesSignoSintoma").value;

        var GenitourinarioSignoSintoma = document.getElementById("GenitourinarioSignoSintoma").value;
        var GenitourinarioTiempoEvolucion = document.getElementById("GenitourinarioTiempoEvolucion").value;
        var GenitourinarioObservacionesSignoSintoma = document.getElementById("GenitourinarioObservacionesSignoSintoma").value;

        var EndocrinoSignoSintoma = document.getElementById("EndocrinoSignoSintoma").value;
        var EndocrinoTiempoEvolucion = document.getElementById("EndocrinoTiempoEvolucion").value;
        var EndocrinoObservacionesSignoSintoma = document.getElementById("EndocrinoObservacionesSignoSintoma").value;

        var HematopoyeticoylinfaticosignoSintoma = document.getElementById("HematopoyeticoylinfaticoSignoSintoma").value;
        var HematopoyeticoylinfaticotiempoEvolucion = document.getElementById("HematopoyeticoylinfaticoTiempoEvolucion").value;
        var HematopoyeticoylinfáticoobservacionessignoSintoma = document.getElementById("HematopoyeticoylinfaticoObservacionesSignoSintoma").value;

        var pielyanexossignoSintoma = document.getElementById("PielyanexosSignoSintoma").value;
        var pielyanexostiempoEvolucion = document.getElementById("PielyanexosTiempoEvolucion").value;
        var pielyanexosobservacionessignoSintoma = document.getElementById("PielyanexosObservacionesSignoSintoma").value;

        var MusculoesqueleticosignoSintoma = document.getElementById("MusculoesqueleticoSignoSintoma").value;
        var MusculoesqueleticotiempoEvolucion = document.getElementById("MusculoesqueleticoTiempoEvolucion").value;
        var MusculoesqueleticoobservacionessignoSintoma = document.getElementById("MusculoesqueleticoObservacionesSignoSintoma").value;

        var nerviososignoSintoma = document.getElementById("NerviosoSignoSintoma").value;
        var nerviosotiempoEvolucion = document.getElementById("NerviosoTiempoEvolucion").value;
        var nerviosoobservacionessignoSintoma = document.getElementById("NerviosoObservacionesSignoSintoma").value;

        var OrganosdelosSentidossignoSintoma = document.getElementById("OrganosdelossentidosSignoSintoma").value;
        var OrganosdelosSentidostiempoEvolucion = document.getElementById("OrganosdelossentidosTiempoEvolucion").value;
        var OrganosdelosSentidosobservacionessignoSintoma = document.getElementById("OrganosdelossentidosObservacionesSignoSintoma").value;

        var esferapsiquicasignoSintoma = document.getElementById("EsferapsiquicaSignoSintoma").value;
        var esferapsiquicatiempoEvolucion = document.getElementById("EsferapsiquicaTiempoEvolucion").value;
        var esferapsiquicaobservacionessignoSintoma = document.getElementById("EsferapsiquicaObservacionesSignoSintoma").value;

        var SintomasgeneralessignoSintoma = document.getElementById("SintomasgeneralesSignoSintoma").value;
        var SintomasgeneralestiempoEvolucion = document.getElementById("SintomasgeneralesTiempoEvolucion").value;
        var SintomasgeneralesobservacionessignoSintoma = document.getElementById("SintomasgeneralesObservacionesSignoSintoma").value;

        //if (RespiratorioSignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("El signo o síntoma respiratorio es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (RespiratorioTiempoEvolucion == "") {
        //    next(20);
        //    muestraMensajeGeneral("El tiempo de evolución respiratorio es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (RespiratorioObservacionesSignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("Las observaciones respiratorio es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (DigestivoSignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("El signo o síntoma digestivo es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (DigestivoTiempoEvolucion == "") {
        //    next(20);
        //    muestraMensajeGeneral("El tiempo de evolución digestivo es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (DigestivoObservacionesSignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("Las observaciones digestivo es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (CardiovascularSignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("El signo o síntoma cardiovascular es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (CardiovascularTiempoEvolucion == "") {
        //    next(20);
        //    muestraMensajeGeneral("El tiempo de evolución cardiovascular es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (CardiovascularObservacionesSignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("Las observaciones cardiovascular es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (GenitourinarioSignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("El signo o síntoma genitourinario es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (GenitourinarioTiempoEvolucion == "") {
        //    next(20);
        //    muestraMensajeGeneral("El tiempo de evolución genitourinario es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (GenitourinarioObservacionesSignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("Las observaciones genitourinario es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (EndocrinoSignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("El signo o síntoma Endocrino es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (EndocrinoTiempoEvolucion == "") {
        //    next(20);
        //    muestraMensajeGeneral("El tiempo de evolución Endocrino es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (EndocrinoObservacionesSignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("Las observaciones Endocrino es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (HematopoyeticoylinfaticosignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("El signo o síntoma Hematopoyeticoylinfatico es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (HematopoyeticoylinfaticotiempoEvolucion == "") {
        //    next(20);
        //    muestraMensajeGeneral("El tiempo de evolución Hematopoyeticoylinfatico es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (HematopoyeticoylinfáticoobservacionessignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("Las observaciones Hematopoyeticoylinfatico es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (pielyanexossignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("El signo o síntoma Pielyanexos es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (pielyanexostiempoEvolucion == "") {
        //    next(20);
        //    muestraMensajeGeneral("El tiempo de evolución Pielyanexos es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (pielyanexosobservacionessignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("Las observaciones Pielyanexos es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (MusculoesqueleticosignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("El signo o síntoma Musculoesqueletico es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (MusculoesqueleticotiempoEvolucion == "") {
        //    next(20);
        //    muestraMensajeGeneral("El tiempo de evolución Musculoesqueletico es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (MusculoesqueleticoobservacionessignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("Las observaciones Musculoesqueletico es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (nerviososignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("El signo o síntoma de los nervioso es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (nerviosotiempoEvolucion == "") {
        //    next(20);
        //    muestraMensajeGeneral("El tiempo de evolución  de los nervioso es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (nerviosoobservacionessignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("Las observaciones de los nervioso es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (OrganosdelosSentidossignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("El signo o síntoma de los Organosdelossentidos es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (OrganosdelosSentidostiempoEvolucion == "") {
        //    next(20);
        //    muestraMensajeGeneral("El tiempo de evolución de los Organosdelossentidos es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (OrganosdelosSentidosobservacionessignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("Las observaciones de los Organosdelossentidos es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (esferapsiquicasignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("El signo o síntoma de Esferapsiquica es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (esferapsiquicatiempoEvolucion == "") {
        //    next(20);
        //    muestraMensajeGeneral("El tiempo de evolución de Esferapsiquica es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (esferapsiquicaobservacionessignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("Las observaciones de Esferapsiquica es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (SintomasgeneralessignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("El signo o síntoma de los Sintomasgenerales es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (SintomasgeneralestiempoEvolucion == "") {
        //    next(20);
        //    muestraMensajeGeneral("El tiempo de evolución de los Sintomasgenerales es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (SintomasgeneralesobservacionessignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("Las observaciones de los Sintomasgenerales es obligatorio.", btnGuardar);
        //    return 0;
        //}

        var IdPeso = document.getElementById("IdPeso").value;
        var IdTalla = document.getElementById("IdTalla").value;
        var IdImc = document.getElementById("IdImc").value;
        var IdTA = document.getElementById("IdTA").value;
        var idFC = document.getElementById("idFC").value;
        var IdFR = document.getElementById("IdFR").value;
        var IdSao2 = document.getElementById("IdSao2").value;
        var IdTemperatura = document.getElementById("IdTemperatura").value;
        var CabezaCuelloHallazgos = document.getElementById("CabezaCuelloHallazgos").value;
        var CabezaCuelloObservacionesFisico = document.getElementById("CabezaCuelloObservacionesFisico").value;
        var ToraxHallazgos = document.getElementById("ToraxHallazgos").value;
        var ToraxObservacionesFisico = document.getElementById("ToraxObservacionesFisico").value;
        var AbdomenHallazgos = document.getElementById("AbdomenHallazgos").value;
        var AbdomenObservacionesFisico = document.getElementById("AbdomenObservacionesFisico").value;
        var ExtremidadesSuperioresHallazgos = document.getElementById("ExtremidadessuperioresHallazgos").value;
        var ExtremidadesSuperioresObservacionesFisico = document.getElementById("ExtremidadessuperioresObservacionesFisico").value;
        var ExtremidadesInferioresHallazgos = document.getElementById("ExtremidadesinferioresHallazgos").value;
        var ExtremidadesInferioresObservacionesFisico = document.getElementById("ExtremidadesinferioresObservacionesFisico").value;
        var PielyanexosHallazgos = document.getElementById("PielyanexosHallazgos").value;
        var PielyanexosObservacionesFisico = document.getElementById("PielyanexosObservacionesFisico").value;
        var OjoderechoSinLentes = document.getElementById("OjoderechoSinLentes").value;
        var OjoderechoCampoVisual = document.getElementById("OjoderechoCampoVisual").value;
        var OjoderechoCorreguido = document.getElementById("OjoderechoCorreguido").value;
        var OjoderechoVCromatica = document.getElementById("OjoderechoVCromatica").value;
        var OjoizquierdoSinLentes = document.getElementById("OjoizquierdoSinLentes").value;
        var OjoizquierdoCampoVisual = document.getElementById("OjoizquierdoCampoVisual").value;
        var OjoizquierdoCorreguido = document.getElementById("OjoizquierdoCorreguido").value;
        var OjoizquierdoVCromatica = document.getElementById("OjoizquierdoVCromatica").value;
        var IdEvaluacionIshihara = document.getElementById("IdEvaluacionIshihara").value;

        //if (IdPeso == 0) {
        //    next(22);
        //    muestraMensajeGeneral("El peso es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (IdTalla == 0) {
        //    next(22);
        //    muestraMensajeGeneral("La talla es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (IdImc == "") {
        //    next(22);
        //    muestraMensajeGeneral("El IMC es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (IdTA == "") {
        //    next(22);
        //    muestraMensajeGeneral("El T.A es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (idFC == "") {
        //    next(22);
        //    muestraMensajeGeneral("El F.C. es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (IdFR == "") {
        //    next(22);
        //    muestraMensajeGeneral("El F.R. es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (IdTemperatura == "") {
        //    next(22);
        //    muestraMensajeGeneral("La temperatura es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (IdSao2 == "") {
        //    next(22);
        //    muestraMensajeGeneral("El Sao2 es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (CabezaCuelloHallazgos == "") {
        //    next(22);
        //    muestraMensajeGeneral("Los hallazgos CabezaCuello es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (CabezaCuelloObservacionesFisico == "") {
        //    next(22);
        //    muestraMensajeGeneral("Las observaciones CabezaCuello es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (ToraxHallazgos == "") {
        //    next(22);
        //    muestraMensajeGeneral("Los hallazgos Torax es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (ToraxObservacionesFisico == "") {
        //    next(22);
        //    muestraMensajeGeneral("Las observaciones Torax es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (AbdomenHallazgos == "") {
        //    next(22);
        //    muestraMensajeGeneral("Los hallazgos abdomen es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (AbdomenObservacionesFisico == "") {
        //    next(22);
        //    muestraMensajeGeneral("Las observaciones abdomen es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (ExtremidadesSuperioresHallazgos == "") {
        //    next(22);
        //    muestraMensajeGeneral("Los hallazgos Extremidadessuperiores es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (ExtremidadesSuperioresObservacionesFisico == "") {
        //    next(22);
        //    muestraMensajeGeneral("Las observaciones Extremidadessuperiores es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (ExtremidadesInferioresHallazgos == "") {
        //    next(22);
        //    muestraMensajeGeneral("Los hallazgos Extremidadesinferiores es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (ExtremidadesInferioresObservacionesFisico == "") {
        //    next(22);
        //    muestraMensajeGeneral("Las observaciones Extremidadesinferiores es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (PielyanexosHallazgos == "") {
        //    next(22);
        //    muestraMensajeGeneral("Los hallazgos Pielyanexos es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (PielyanexosObservacionesFisico == "") {
        //    next(22);
        //    muestraMensajeGeneral("Las observaciones Pielyanexos es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (OjoderechoSinLentes == "") {
        //    next(22);
        //    muestraMensajeGeneral("Sin lentes Ojoderecho es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (OjoderechoCampoVisual == "") {
        //    next(22);
        //    muestraMensajeGeneral("Campo visual Ojoderecho es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (OjoderechoCorreguido == "") {
        //    next(22);
        //    muestraMensajeGeneral("Corregido Ojoderecho es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (OjoderechoVCromatica == "") {
        //    next(22);
        //    muestraMensajeGeneral("V.cromática Ojoderecho es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (OjoizquierdoSinLentes == "") {
        //    next(22);
        //    muestraMensajeGeneral("Sin lentes Ojoizquierdo es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (OjoizquierdoCampoVisual == "") {
        //    next(22);
        //    muestraMensajeGeneral("Campo visual Ojoizquierdo es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (OjoizquierdoCorreguido == "") {
        //    next(22);
        //    muestraMensajeGeneral("Corregido Ojoizquierdo es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (OjoizquierdoVCromatica == "") {
        //    next(22);
        //    muestraMensajeGeneral("V.cromática Ojoizquierdo es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (IdEvaluacionIshihara == "") {
        //    next(22);
        //    muestraMensajeGeneral("La evaluación ishihara es obligatorio.", btnGuardar);
        //    return 0;
        //}

        var IdEtiologico = document.getElementById("IdEtiologico").value;
        var ddlResultadoClinico = document.getElementById("ddlResultadoClinico").value;

        //if (IdEtiologico == "") {
        //    next(28);
        //    muestraMensajeGeneral("El diagnóstico etiológicoes es obligatorio.", btnGuardar);
        //    return 0;
        //} else

        if (ddlResultadoClinico == 0) {
            next(28);
            muestraMensajeGeneral("El diagnóstico clínico es obligatorio.", btnGuardar);
            return 0;
        }

        var IdTipoResultadoCompatible = document.getElementById("IdTipoResultadoCompatible");
        var IdTipoResultadoNoCompatible = document.getElementById("IdTipoResultadoNoCompatible");
        var IdTipoResultadoIncompleto = document.getElementById("IdTipoResultadoIncompleto");
        var ddlCriterioNoCompatibilidad = document.getElementById("ddlCriterioNoCompatibilidad").value;
        var ddlGradoSalud = document.getElementById("ddlGradoSalud").value;
        var ddlSubGradoSalud = document.getElementById("ddlSubGradoSalud").value;
        var IdPronosticoVida = document.getElementById("IdPronosticoVida").value;
        var IdPronosticoFuncion = document.getElementById("IdPronosticoFuncion").value;
        var IdPronosticoTrabajo = document.getElementById("IdPronosticoTrabajo").value;
        var IdPronosticoComentarios = document.getElementById("IdPronosticoComentarios").value;

        if (IdTipoResultadoNoCompatible.checked) {
            if (ddlCriterioNoCompatibilidad == 0) {
                next(30);
                muestraMensajeGeneral("El criterio de no compatibilidad es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (ddlGradoSalud == 0) {
            next(30);
            muestraMensajeGeneral("El grado de salud es obligatorio.", btnGuardar);
            return 0;
        } else if (ddlSubGradoSalud == 0) {
            next(30);
            muestraMensajeGeneral("El Sub-grado de salud es obligatorio.", btnGuardar);
            return 0;
        }
        //else if (IdPronosticoVida == "") {
        //    next(30);
        //    muestraMensajeGeneral("El Pronostico para vida es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (IdPronosticoFuncion == "") {
        //    next(30);
        //    muestraMensajeGeneral("El Pronostico para la Función es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (IdPronosticoTrabajo == "") {
        //    next(30);
        //    muestraMensajeGeneral("El Pronostico para trabajo es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (IdPronosticoComentarios == "") {
        //    next(30);
        //    muestraMensajeGeneral("Los comentarios son obligatorios.", btnGuardar);
        //    return 0;
        //}

        //var IdRecomendacionesUno = document.getElementById("IdRecomendacionesUno").value;
        //var IdRecomendacionesDos = document.getElementById("IdRecomendacionesDos").value;
        //var IdRecomendacionesTres = document.getElementById("IdRecomendacionesTres").value;
        //var IdRecomendacionesCuatro = document.getElementById("IdRecomendacionesCuatro").value;
        //var IdRecomendacionesCinco = document.getElementById("IdRecomendacionesCinco").value;

        //if (IdRecomendacionesUno == "" && IdRecomendacionesDos == "" && IdRecomendacionesTres == "" && IdRecomendacionesCuatro == "" && IdRecomendacionesCinco == "") {
        //    muestraMensajeGeneral("Las recomendaciones son obligatorias.", btnGuardar);
        //    return 0;
        //}

        mensajeGuardaHistoria();
        return 0;
    }
    else if (Tab == 5) {
        var IdEdadInicioTrabajo = document.getElementById("IdEdadInicioTrabajo").value;

        if (IdEdadInicioTrabajo == "") {
            next(6);
            muestraMensajeGeneral("La edad de inicio de actividad laboral es obligatorio.", btnGuardar);
            return 0;
        }
        //} else if (!actividad_fields()) {
        //    next(6);
        //    return 0;
        //}
    }
    else if (Tab == 7) {
        var RuidoSi = document.getElementById("RuidoSi");
        var IluminacionSi = document.getElementById("IluminacionSi");
        var TemperaturasExtremasSi = document.getElementById("TemperaturasExtremasSi");
        var VibracionesSi = document.getElementById("VibracionesSi");
        var RadiacionesSi = document.getElementById("RadiacionesSi");

        var NeblinasSi = document.getElementById("NeblinasSi");
        var HumosSi = document.getElementById("HumosSi");
        var PolvosSi = document.getElementById("PolvosSi");
        var LiquidosSi = document.getElementById("LiquidosSi");
        var GasesyvaporesSi = document.getElementById("GasesyvaporesSi");
        var ContactoconproductoquimicoSi = document.getElementById("ContactoconproductoquimicoSi");

        var MicroorganismospatogenosSi = document.getElementById("MicroorganismospatogenosSi");
        var FluidoscorporalesSi = document.getElementById("FluidoscorporalesSi");

        var SentadotiempoprolongadoSi = document.getElementById("SentadotiempoprolongadoSi");
        var DepietiempoprolongadoSi = document.getElementById("DepietiempoprolongadoSi");
        var MovimientosrepetitivosSi = document.getElementById("MovimientosrepetitivosSi");
        var PosicionesforzadasSi = document.getElementById("PosicionesforzadasSi");
        var LevantamientodecargasSi = document.getElementById("LevantamientodecargasSi");

        var SobrecargalaboralSi = document.getElementById("SobrecargalaboralSi");
        var TurnosSi = document.getElementById("TurnosSi");

        var CaidasSi = document.getElementById("CaidasSi");
        var HerramientamanualSi = document.getElementById("HerramientamanualSi");
        var MaquinasSi = document.getElementById("MaquinasSi");
        var ProyeccionesSi = document.getElementById("ProyeccionesSi");

        var RuidoAnios = document.getElementById("IdEdadInicioTrabajo").value;
        var RuidoHora = document.getElementById("RuidoHora").value;
        var IluminacionAnios = document.getElementById("IluminacionAnios").value;
        var IluminacionHora = document.getElementById("IluminacionHora").value;
        var TemperaturasExtremasAnios = document.getElementById("TemperaturasExtremasAnios").value;
        var TemperaturasExtremasHora = document.getElementById("TemperaturasExtremasHora").value;
        var VibracionesAnios = document.getElementById("VibracionesAnios").value;
        var VibracionesHora = document.getElementById("VibracionesHora").value;
        var RadiacionesAnios = document.getElementById("RadiacionesAnios").value;
        var RadiacionesHora = document.getElementById("RadiacionesHora").value;

        var NeblinasAnios = document.getElementById("NeblinasAnios").value;
        var NeblinasHora = document.getElementById("NeblinasHora").value;
        var HumosAnios = document.getElementById("HumosAnios").value;
        var HumosHora = document.getElementById("HumosHora").value;
        var PolvosAnios = document.getElementById("PolvosAnios").value;
        var PolvosHora = document.getElementById("PolvosHora").value;
        var LiquidosAnios = document.getElementById("LiquidosAnios").value;
        var LquidosHora = document.getElementById("LiquidosHora").value;
        var GasesyvaporesAnios = document.getElementById("GasesyvaporesAnios").value;
        var GasesyvaporesHora = document.getElementById("GasesyvaporesHora").value;
        var ContactoconproductoquimicoAnios = document.getElementById("ContactoconproductoquimicoAnios").value;
        var ContactoconproductoquimicoHora = document.getElementById("ContactoconproductoquimicoHora").value;

        var patogenosAnios = document.getElementById("MicroorganismospatogenosAnios").value;
        var patogenosHora = document.getElementById("MicroorganismospatogenosHora").value;
        var FluidoscorporalesAnios = document.getElementById("FluidoscorporalesAnios").value;
        var FluidoscorporalesHora = document.getElementById("FluidoscorporalesHora").value;

        var SentadotiempoprolongadoAnios = document.getElementById("SentadotiempoprolongadoAnios").value;
        var SentadotiempoprolongadoHora = document.getElementById("SentadotiempoprolongadoHora").value;
        var DepietiempoprolongadoAnios = document.getElementById("DepietiempoprolongadoAnios").value;
        var DepietiempoprolongadoHora = document.getElementById("DepietiempoprolongadoHora").value;
        var MovimientosrepetitivosAnios = document.getElementById("MovimientosrepetitivosAnios").value;
        var MovimientosrepetitivosHora = document.getElementById("MovimientosrepetitivosHora").value;
        var PosicionesforzadasAnios = document.getElementById("PosicionesforzadasAnios").value;
        var PosicionesforzadasHora = document.getElementById("PosicionesforzadasHora").value;
        var LevantamientodecargasAnios = document.getElementById("LevantamientodecargasAnios").value;
        var LevantamientodecargasHora = document.getElementById("LevantamientodecargasHora").value;

        var SobrecargalaboralAnios = document.getElementById("SobrecargalaboralAnios").value;
        var SobrecargalaboralHora = document.getElementById("SobrecargalaboralHora").value;
        var TurnosAnios = document.getElementById("TurnosAnios").value;
        var TurnosHora = document.getElementById("TurnosHora").value;

        var CaidasAnios = document.getElementById("CaidasAnios").value;
        var CaidasHora = document.getElementById("CaidasHora").value;
        var HerramientamanualAnios = document.getElementById("HerramientamanualAnios").value;
        var HerramientamanualHora = document.getElementById("HerramientamanualHora").value;
        var MaquinasAnios = document.getElementById("MaquinasAnios").value;
        var MaquinasHora = document.getElementById("MaquinasHora").value;
        var ProyeccionesAnios = document.getElementById("ProyeccionesAnios").value;
        var ProyeccionesHora = document.getElementById("ProyeccionesHora").value;

        var IdActividadesExtralaborales = document.getElementById("IdActividadesExtralaborales").value;

        if (RuidoSi.checked) {
            if (RuidoAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para ruido es obligatorio.", btnGuardar);
                return 0;
            } else if (RuidoHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para ruido es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (IluminacionSi.checked) {
            if (IluminacionAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Iluminacion es obligatorio.", btnGuardar);
                return 0;
            } else if (IluminacionHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Iluminacion es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (TemperaturasExtremasSi.checked) {
            if (TemperaturasExtremasAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para TemperaturasExtremas es obligatorio.", btnGuardar);
                return 0;
            } else if (TemperaturasExtremasHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para TemperaturasExtremas es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (VibracionesSi.checked) {
            if (VibracionesAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para vibraciones es obligatorio.", btnGuardar);
                return 0;
            } else if (VibracionesHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para vibraciones es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (RadiacionesSi.checked) {
            if (RadiacionesAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para radiaciones es obligatorio.", btnGuardar);
                return 0;
            } else if (RadiacionesHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para radiaciones es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (NeblinasSi.checked) {
            if (NeblinasAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para neblinas es obligatorio.", btnGuardar);
                return 0;
            } else if (NeblinasHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para neblinas es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (HumosSi.checked) {
            if (HumosAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para humos es obligatorio.", btnGuardar);
                return 0;
            } else if (HumosHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para humos es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (PolvosSi.checked) {
            if (PolvosAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para polvos es obligatorio.", btnGuardar);
                return 0;
            } else if (PolvosHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para polvos es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (LiquidosSi.checked) {
            if (LiquidosAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Liquidos es obligatorio.", btnGuardar);
                return 0;
            } else if (LquidosHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Liquidos es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (GasesyvaporesSi.checked) {
            if (GasesyvaporesAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Gasesyvapores es obligatorio.", btnGuardar);
                return 0;
            } else if (GasesyvaporesHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Gasesyvapores es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (ContactoconproductoquimicoSi.checked) {
            if (ContactoconproductoquimicoAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Contactoconproductoquimico es obligatorio.", btnGuardar);
                return 0;
            } else if (ContactoconproductoquimicoHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Contactoconproductoquimico es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (MicroorganismospatogenosSi.checked) {
            if (patogenosAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Microorganismospatogenos es obligatorio.", btnGuardar);
                return 0;
            } else if (patogenosHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Microorganismospatogenos es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (FluidoscorporalesSi.checked) {
            if (FluidoscorporalesAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Fluidoscorporales es obligatorio.", btnGuardar);
                return 0;
            } else if (FluidoscorporalesHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Fluidoscorporales es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (SentadotiempoprolongadoSi.checked) {
            if (SentadotiempoprolongadoAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Sentadotiempoprolongado es obligatorio.", btnGuardar);
                return 0;
            } else if (SentadotiempoprolongadoHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Sentadotiempoprolongado es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (DepietiempoprolongadoSi.checked) {
            if (DepietiempoprolongadoAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Depietiempoprolongado es obligatorio.", btnGuardar);
                return 0;
            } else if (DepietiempoprolongadoHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Depietiempoprolongado es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (MovimientosrepetitivosSi.checked) {
            if (MovimientosrepetitivosAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Movimientosrepetitivos es obligatorio.", btnGuardar);
                return 0;
            } else if (MovimientosrepetitivosHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Movimientosrepetitivos es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (PosicionesforzadasSi.checked) {
            if (PosicionesforzadasAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Posicionesforzadas es obligatorio.", btnGuardar);
                return 0;
            } else if (PosicionesforzadasHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Posicionesforzadas es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (LevantamientodecargasSi.checked) {
            if (LevantamientodecargasAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Levantamientodecargas es obligatorio.", btnGuardar);
                return 0;
            } else if (LevantamientodecargasHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Levantamientodecargas es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (SobrecargalaboralSi.checked) {
            if (SobrecargalaboralAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Sobrecargalaboral es obligatorio.", btnGuardar);
                return 0;
            } else if (SobrecargalaboralHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Sobrecargalaboral es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (TurnosSi.checked) {
            if (TurnosAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para turnos es obligatorio.", btnGuardar);
                return 0;
            } else if (TurnosHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para turnos es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (CaidasSi.checked) {
            if (CaidasAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Caidas es obligatorio.", btnGuardar);
                return 0;
            } else if (CaidasHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Caidas es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (HerramientamanualSi.checked) {
            if (HerramientamanualAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Herramientamanual es obligatorio.", btnGuardar);
                return 0;
            } else if (HerramientamanualHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Herramientamanual es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (MaquinasSi.checked) {
            if (MaquinasAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Maquinas es obligatorio.", btnGuardar);
                return 0;
            } else if (MaquinasHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para Maquinas es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (ProyeccionesSi.checked) {
            if (ProyeccionesAnios == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para proyecciones es obligatorio.", btnGuardar);
                return 0;
            } else if (ProyeccionesHoraProyeccionesHora == "") {
                next(8);
                muestraMensajeGeneral("El tiempo de exposición para proyecciones es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (IdActividadesExtralaborales == "") {
            next(8);
            muestraMensajeGeneral("Las actividades extralaborales es obligatorio.", btnGuardar);
            return 0;
        }
    }
    else if (Tab == 13) {
        var ddlGrupoSanguineo = document.getElementById("ddlGrupoSanguineo").value;

        if (ddlGrupoSanguineo == 0) {
            next(14);
            muestraMensajeGeneral("El grupo sanguíneo es obligatorio.", btnGuardar);
            return 0;
        }
    }
    else if (Tab == 15) {
        var regresoRiesgo = datos_fields_siguiente();
        if (!regresoRiesgo) {
            next(13);
            return 0;
        }
    }
    else if (Tab == 17) {

        var regresoEnfermedads = enfermedad_fields_siguiente();

        if (!regresoEnfermedads) {

            next(18);
            return 0;
        }
    }
    else if (Tab == 19) {
        var RespiratorioSignoSintoma = document.getElementById("RespiratorioSignoSintoma").value;
        var RespiratorioTiempoEvolucion = document.getElementById("RespiratorioTiempoEvolucion").value;
        var RespiratorioObservacionesSignoSintoma = document.getElementById("RespiratorioObservacionesSignoSintoma").value;

        var DigestivoSignoSintoma = document.getElementById("DigestivoSignoSintoma").value;
        var DigestivoTiempoEvolucion = document.getElementById("DigestivoTiempoEvolucion").value;
        var DigestivoObservacionesSignoSintoma = document.getElementById("DigestivoObservacionesSignoSintoma").value;

        var CardiovascularSignoSintoma = document.getElementById("CardiovascularSignoSintoma").value;
        var CardiovascularTiempoEvolucion = document.getElementById("CardiovascularTiempoEvolucion").value;
        var CardiovascularObservacionesSignoSintoma = document.getElementById("CardiovascularObservacionesSignoSintoma").value;

        var GenitourinarioSignoSintoma = document.getElementById("GenitourinarioSignoSintoma").value;
        var GenitourinarioTiempoEvolucion = document.getElementById("GenitourinarioTiempoEvolucion").value;
        var GenitourinarioObservacionesSignoSintoma = document.getElementById("GenitourinarioObservacionesSignoSintoma").value;

        var EndocrinoSignoSintoma = document.getElementById("EndocrinoSignoSintoma").value;
        var EndocrinoTiempoEvolucion = document.getElementById("EndocrinoTiempoEvolucion").value;
        var EndocrinoObservacionesSignoSintoma = document.getElementById("EndocrinoObservacionesSignoSintoma").value;

        var HematopoyeticoylinfaticosignoSintoma = document.getElementById("HematopoyeticoylinfaticoSignoSintoma").value;
        var HematopoyeticoylinfaticotiempoEvolucion = document.getElementById("HematopoyeticoylinfaticoTiempoEvolucion").value;
        var HematopoyeticoylinfáticoobservacionessignoSintoma = document.getElementById("HematopoyeticoylinfaticoObservacionesSignoSintoma").value;

        var pielyanexossignoSintoma = document.getElementById("PielyanexosSignoSintoma").value;
        var pielyanexostiempoEvolucion = document.getElementById("PielyanexosTiempoEvolucion").value;
        var pielyanexosobservacionessignoSintoma = document.getElementById("PielyanexosObservacionesSignoSintoma").value;

        var MusculoesqueleticosignoSintoma = document.getElementById("MusculoesqueleticoSignoSintoma").value;
        var MusculoesqueleticotiempoEvolucion = document.getElementById("MusculoesqueleticoTiempoEvolucion").value;
        var MusculoesqueleticoobservacionessignoSintoma = document.getElementById("MusculoesqueleticoObservacionesSignoSintoma").value;

        var nerviososignoSintoma = document.getElementById("NerviosoSignoSintoma").value;
        var nerviosotiempoEvolucion = document.getElementById("NerviosoTiempoEvolucion").value;
        var nerviosoobservacionessignoSintoma = document.getElementById("NerviosoObservacionesSignoSintoma").value;

        var OrganosdelosSentidossignoSintoma = document.getElementById("OrganosdelossentidosSignoSintoma").value;
        var OrganosdelosSentidostiempoEvolucion = document.getElementById("OrganosdelossentidosTiempoEvolucion").value;
        var OrganosdelosSentidosobservacionessignoSintoma = document.getElementById("OrganosdelossentidosObservacionesSignoSintoma").value;

        var esferapsiquicasignoSintoma = document.getElementById("EsferapsiquicaSignoSintoma").value;
        var esferapsiquicatiempoEvolucion = document.getElementById("EsferapsiquicaTiempoEvolucion").value;
        var esferapsiquicaobservacionessignoSintoma = document.getElementById("EsferapsiquicaObservacionesSignoSintoma").value;

        var SintomasgeneralessignoSintoma = document.getElementById("SintomasgeneralesSignoSintoma").value;
        var SintomasgeneralestiempoEvolucion = document.getElementById("SintomasgeneralesTiempoEvolucion").value;
        var SintomasgeneralesobservacionessignoSintoma = document.getElementById("SintomasgeneralesObservacionesSignoSintoma").value;

        //if (RespiratorioSignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("El signo o síntoma respiratorio es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (RespiratorioTiempoEvolucion == "") {
        //    next(20);
        //    muestraMensajeGeneral("El tiempo de evolución respiratorio es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (RespiratorioObservacionesSignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("Las observaciones respiratorio es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (DigestivoSignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("El signo o síntoma digestivo es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (DigestivoTiempoEvolucion == "") {
        //    next(20);
        //    muestraMensajeGeneral("El tiempo de evolución digestivo es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (DigestivoObservacionesSignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("Las observaciones digestivo es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (CardiovascularSignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("El signo o síntoma cardiovascular es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (CardiovascularTiempoEvolucion == "") {
        //    next(20);
        //    muestraMensajeGeneral("El tiempo de evolución cardiovascular es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (CardiovascularObservacionesSignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("Las observaciones cardiovascular es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (GenitourinarioSignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("El signo o síntoma genitourinario es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (GenitourinarioTiempoEvolucion == "") {
        //    next(20);
        //    muestraMensajeGeneral("El tiempo de evolución genitourinario es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (GenitourinarioObservacionesSignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("Las observaciones genitourinario es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (EndocrinoSignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("El signo o síntoma Endocrino es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (EndocrinoTiempoEvolucion == "") {
        //    next(20);
        //    muestraMensajeGeneral("El tiempo de evolución Endocrino es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (EndocrinoObservacionesSignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("Las observaciones Endocrino es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (HematopoyeticoylinfaticosignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("El signo o síntoma Hematopoyeticoylinfatico es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (HematopoyeticoylinfaticotiempoEvolucion == "") {
        //    next(20);
        //    muestraMensajeGeneral("El tiempo de evolución Hematopoyeticoylinfatico es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (HematopoyeticoylinfáticoobservacionessignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("Las observaciones Hematopoyeticoylinfatico es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (pielyanexossignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("El signo o síntoma Pielyanexos es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (pielyanexostiempoEvolucion == "") {
        //    next(20);
        //    muestraMensajeGeneral("El tiempo de evolución Pielyanexos es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (pielyanexosobservacionessignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("Las observaciones Pielyanexos es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (MusculoesqueleticosignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("El signo o síntoma Musculoesqueletico es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (MusculoesqueleticotiempoEvolucion == "") {
        //    next(20);
        //    muestraMensajeGeneral("El tiempo de evolución Musculoesqueletico es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (MusculoesqueleticoobservacionessignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("Las observaciones Musculoesqueletico es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (nerviososignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("El signo o síntoma de los nervioso es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (nerviosotiempoEvolucion == "") {
        //    next(20);
        //    muestraMensajeGeneral("El tiempo de evolución  de los nervioso es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (nerviosoobservacionessignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("Las observaciones de los nervioso es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (OrganosdelosSentidossignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("El signo o síntoma de los Organosdelossentidos es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (OrganosdelosSentidostiempoEvolucion == "") {
        //    next(20);
        //    muestraMensajeGeneral("El tiempo de evolución de los Organosdelossentidos es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (OrganosdelosSentidosobservacionessignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("Las observaciones de los Organosdelossentidos es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (esferapsiquicasignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("El signo o síntoma de Esferapsiquica es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (esferapsiquicatiempoEvolucion == "") {
        //    next(20);
        //    muestraMensajeGeneral("El tiempo de evolución de Esferapsiquica es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (esferapsiquicaobservacionessignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("Las observaciones de Esferapsiquica es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (SintomasgeneralessignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("El signo o síntoma de los Sintomasgenerales es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (SintomasgeneralestiempoEvolucion == "") {
        //    next(20);
        //    muestraMensajeGeneral("El tiempo de evolución de los Sintomasgenerales es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (SintomasgeneralesobservacionessignoSintoma == "") {
        //    next(20);
        //    muestraMensajeGeneral("Las observaciones de los Sintomasgenerales es obligatorio.", btnGuardar);
        //    return 0;
        //}
    }
    else if (Tab == 21) {
        var IdPeso = document.getElementById("IdPeso").value;
        var IdTalla = document.getElementById("IdTalla").value;
        var IdImc = document.getElementById("IdImc").value;
        var IdTA = document.getElementById("IdTA").value;
        var idFC = document.getElementById("idFC").value;
        var IdFR = document.getElementById("IdFR").value;
        var IdSao2 = document.getElementById("IdSao2").value;
        var IdTemperatura = document.getElementById("IdTemperatura").value;
        var CabezaCuelloHallazgos = document.getElementById("CabezaCuelloHallazgos").value;
        var CabezaCuelloObservacionesFisico = document.getElementById("CabezaCuelloObservacionesFisico").value;
        var ToraxHallazgos = document.getElementById("ToraxHallazgos").value;
        var ToraxObservacionesFisico = document.getElementById("ToraxObservacionesFisico").value;
        var AbdomenHallazgos = document.getElementById("AbdomenHallazgos").value;
        var AbdomenObservacionesFisico = document.getElementById("AbdomenObservacionesFisico").value;
        var ExtremidadesSuperioresHallazgos = document.getElementById("ExtremidadessuperioresHallazgos").value;
        var ExtremidadesSuperioresObservacionesFisico = document.getElementById("ExtremidadessuperioresObservacionesFisico").value;
        var ExtremidadesInferioresHallazgos = document.getElementById("ExtremidadesinferioresHallazgos").value;
        var ExtremidadesInferioresObservacionesFisico = document.getElementById("ExtremidadesinferioresObservacionesFisico").value;
        var PielyanexosHallazgos = document.getElementById("PielyanexosHallazgos").value;
        var PielyanexosObservacionesFisico = document.getElementById("PielyanexosObservacionesFisico").value;
        var OjoderechoSinLentes = document.getElementById("OjoderechoSinLentes").value;
        var OjoderechoCampoVisual = document.getElementById("OjoderechoCampoVisual").value;
        var OjoderechoCorreguido = document.getElementById("OjoderechoCorreguido").value;
        var OjoderechoVCromatica = document.getElementById("OjoderechoVCromatica").value;
        var OjoizquierdoSinLentes = document.getElementById("OjoizquierdoSinLentes").value;
        var OjoizquierdoCampoVisual = document.getElementById("OjoizquierdoCampoVisual").value;
        var OjoizquierdoCorreguido = document.getElementById("OjoizquierdoCorreguido").value;
        var OjoizquierdoVCromatica = document.getElementById("OjoizquierdoVCromatica").value;
        var IdEvaluacionIshihara = document.getElementById("IdEvaluacionIshihara").value;

        //if (IdPeso == 0) {
        //    next(22);
        //    muestraMensajeGeneral("El peso es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (IdTalla == 0) {
        //    next(22);
        //    muestraMensajeGeneral("La talla es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (IdImc == "") {
        //    next(22);
        //    muestraMensajeGeneral("El IMC es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (IdTA == "") {
        //    next(22);
        //    muestraMensajeGeneral("El T.A es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (idFC == "") {
        //    next(22);
        //    muestraMensajeGeneral("El F.C. es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (IdFR == "") {
        //    next(22);
        //    muestraMensajeGeneral("El F.R. es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (IdTemperatura == "") {
        //    next(22);
        //    muestraMensajeGeneral("La temperatura es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (IdSao2 == "") {
        //    next(22);
        //    muestraMensajeGeneral("El Sao2 es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (CabezaCuelloHallazgos == "") {
        //    next(22);
        //    muestraMensajeGeneral("Los hallazgos CabezaCuello es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (CabezaCuelloObservacionesFisico == "") {
        //    next(22);
        //    muestraMensajeGeneral("Las observaciones CabezaCuello es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (ToraxHallazgos == "") {
        //    next(22);
        //    muestraMensajeGeneral("Los hallazgos Torax es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (ToraxObservacionesFisico == "") {
        //    next(22);
        //    muestraMensajeGeneral("Las observaciones Torax es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (AbdomenHallazgos == "") {
        //    next(22);
        //    muestraMensajeGeneral("Los hallazgos abdomen es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (AbdomenObservacionesFisico == "") {
        //    next(22);
        //    muestraMensajeGeneral("Las observaciones abdomen es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (ExtremidadesSuperioresHallazgos == "") {
        //    next(22);
        //    muestraMensajeGeneral("Los hallazgos Extremidadessuperiores es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (ExtremidadesSuperioresObservacionesFisico == "") {
        //    next(22);
        //    muestraMensajeGeneral("Las observaciones Extremidadessuperiores es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (ExtremidadesInferioresHallazgos == "") {
        //    next(22);
        //    muestraMensajeGeneral("Los hallazgos Extremidadesinferiores es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (ExtremidadesInferioresObservacionesFisico == "") {
        //    next(22);
        //    muestraMensajeGeneral("Las observaciones Extremidadesinferiores es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (PielyanexosHallazgos == "") {
        //    next(22);
        //    muestraMensajeGeneral("Los hallazgos Pielyanexos es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (PielyanexosObservacionesFisico == "") {
        //    next(22);
        //    muestraMensajeGeneral("Las observaciones Pielyanexos es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (OjoderechoSinLentes == "") {
        //    next(22);
        //    muestraMensajeGeneral("Sin lentes Ojoderecho es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (OjoderechoCampoVisual == "") {
        //    next(22);
        //    muestraMensajeGeneral("Campo visual Ojoderecho es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (OjoderechoCorreguido == "") {
        //    next(22);
        //    muestraMensajeGeneral("Corregido Ojoderecho es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (OjoderechoVCromatica == "") {
        //    next(22);
        //    muestraMensajeGeneral("V.cromática Ojoderecho es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (OjoizquierdoSinLentes == "") {
        //    next(22);
        //    muestraMensajeGeneral("Sin lentes Ojoizquierdo es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (OjoizquierdoCampoVisual == "") {
        //    next(22);
        //    muestraMensajeGeneral("Campo visual Ojoizquierdo es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (OjoizquierdoCorreguido == "") {
        //    next(22);
        //    muestraMensajeGeneral("Corregido Ojoizquierdo es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (OjoizquierdoVCromatica == "") {
        //    next(22);
        //    muestraMensajeGeneral("V.cromática Ojoizquierdo es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (IdEvaluacionIshihara == "") {
        //    next(22);
        //    muestraMensajeGeneral("La evaluación ishihara es obligatorio.", btnGuardar);
        //    return 0;
        //}
    }
    else if (Tab == 27) {
        var IdEtiologico = document.getElementById("IdEtiologico").value;
        var ddlResultadoClinico = document.getElementById("ddlResultadoClinico").value;

        //if (IdEtiologico == "") {
        //    next(28);
        //    muestraMensajeGeneral("El diagnóstico etiológicoes es obligatorio.", btnGuardar);
        //    return 0;
        //} else
        if (ddlResultadoClinico == 0) {
            next(28);
            muestraMensajeGeneral("El diagnóstico clínico es obligatorio.", btnGuardar);
            return 0;
        }
    }
    else if (Tab == 29) {
        var IdTipoResultadoCompatible = document.getElementById("IdTipoResultadoCompatible");
        var IdTipoResultadoNoCompatible = document.getElementById("IdTipoResultadoNoCompatible");
        var IdTipoResultadoIncompleto = document.getElementById("IdTipoResultadoIncompleto");
        var ddlCriterioNoCompatibilidad = document.getElementById("ddlCriterioNoCompatibilidad").value;
        var ddlGradoSalud = document.getElementById("ddlGradoSalud").value;
        var ddlSubGradoSalud = document.getElementById("ddlSubGradoSalud").value;
        var IdPronosticoVida = document.getElementById("IdPronosticoVida").value;
        var IdPronosticoFuncion = document.getElementById("IdPronosticoFuncion").value;
        var IdPronosticoTrabajo = document.getElementById("IdPronosticoTrabajo").value;
        var IdPronosticoComentarios = document.getElementById("IdPronosticoComentarios").value;

        if (IdTipoResultadoNoCompatible.checked) {
            if (ddlCriterioNoCompatibilidad == 0) {
                next(30);
                muestraMensajeGeneral("El criterio de no compatibilidad es obligatorio.", btnGuardar);
                return 0;
            }
        } else if (ddlGradoSalud == 0) {
            next(30);
            muestraMensajeGeneral("El grado de salud es obligatorio.", btnGuardar);
            return 0;
        } else if (ddlSubGradoSalud == 0) {
            next(30);
            muestraMensajeGeneral("El Sub-grado de salud es obligatorio.", btnGuardar);
            return 0;
        }
        //} else if (IdPronosticoVida == "") {
        //    next(30);
        //    muestraMensajeGeneral("El Pronostico para vida es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (IdPronosticoFuncion == "") {
        //    next(30);
        //    muestraMensajeGeneral("El Pronostico para la Función es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (IdPronosticoTrabajo == "") {
        //    next(30);
        //    muestraMensajeGeneral("El Pronostico para trabajo es obligatorio.", btnGuardar);
        //    return 0;
        //} else if (IdPronosticoComentarios == "") {
        //    next(30);
        //    muestraMensajeGeneral("Los comentarios son obligatorios.", btnGuardar);
        //    return 0;
        //}
    }


    // Ficha de identificación (1)  
    var fichaIdentificacion = [];
    fichaIdentificacion[0] = $("input[name='tipoHistoria']:checked").val();
    fichaIdentificacion[1] = document.getElementById('IdFechaRealizacion').value;

    //Historia Laboral (2)
    var historialLaboralPreguntas = [];
    var historialLaboralActividad = [];

    //1.-Actividad laboral
    historialLaboralPreguntas[0] = document.getElementById('IdEdadInicioTrabajo').value;
    historialLaboralPreguntas[1] = document.getElementById('IdActividadesExtralaborales').value;

    var countExposicion = document.getElementById('idCountExposicionTrabajo').value;
    var countExpo = 0;

    for (var i = 0; i < countExposicion; i++) {
        countExpo = countExpo + 1;
        if (document.getElementById('empresaActividad' + countExpo) != null) {

            var exposicionTrabajo = [];
            exposicionTrabajo[0] = document.getElementById('empresaActividad' + countExpo).value;
            exposicionTrabajo[1] = document.getElementById('puestoActividad' + countExpo).value;
            exposicionTrabajo[2] = document.getElementById('tiempoActividad' + countExpo).value;
            exposicionTrabajo[3] = document.getElementById('antecedenteActividad' + countExpo).value;
            historialLaboralActividad[i] = exposicionTrabajo;
        }
        else {
            i = i - 1;
        }
    }

    //2.-Exposicion agentes en el trabajo
    var historialLaboralExposicion = [];

    //fisicos
    var ExposicionFisicoRuido = [];
    var ExposicionFisicoIluminacion = [];
    var ExposicionFisicoTemperatura = [];
    var ExposicionFisicoVibraciones = [];
    var ExposicionFisicoRadiaciones = [];

    ExposicionFisicoRuido[0] = $("input[name='Ruido']:checked").val();
    ExposicionFisicoRuido[1] = document.getElementById('RuidoAnios').value;
    ExposicionFisicoRuido[2] = document.getElementById('RuidoHora').value;
    ExposicionFisicoRuido[3] = document.getElementById("RuidoEpp").checked;
    ExposicionFisicoRuido[4] = document.getElementById('RuidoVigMe').checked;
    historialLaboralExposicion[0] = ExposicionFisicoRuido;

    ExposicionFisicoIluminacion[0] = $("input[name='Iluminacion']:checked").val();
    ExposicionFisicoIluminacion[1] = document.getElementById('IluminacionAnios').value;
    ExposicionFisicoIluminacion[2] = document.getElementById('IluminacionHora').value;
    ExposicionFisicoIluminacion[3] = document.getElementById('IluminacionEpp').checked;
    ExposicionFisicoIluminacion[4] = document.getElementById('IluminacionVigMe').checked;
    historialLaboralExposicion[1] = ExposicionFisicoIluminacion;

    ExposicionFisicoTemperatura[0] = $("input[name='TemperaturasExtremas']:checked").val();
    ExposicionFisicoTemperatura[1] = document.getElementById('TemperaturasExtremasAnios').value;
    ExposicionFisicoTemperatura[2] = document.getElementById('TemperaturasExtremasHora').value;
    ExposicionFisicoTemperatura[3] = document.getElementById('TemperaturasExtremasEpp').checked;
    ExposicionFisicoTemperatura[4] = document.getElementById('TemperaturasExtremasVigMe').checked;
    historialLaboralExposicion[2] = ExposicionFisicoTemperatura;

    ExposicionFisicoVibraciones[0] = $("input[name='Vibraciones']:checked").val();
    ExposicionFisicoVibraciones[1] = document.getElementById('VibracionesAnios').value;
    ExposicionFisicoVibraciones[2] = document.getElementById('VibracionesHora').value;
    ExposicionFisicoVibraciones[3] = document.getElementById('VibracionesEpp').checked;
    ExposicionFisicoVibraciones[4] = document.getElementById('VibracionesVigMe').checked;
    historialLaboralExposicion[3] = ExposicionFisicoVibraciones;

    ExposicionFisicoRadiaciones[0] = $("input[name='Radiaciones']:checked").val();
    ExposicionFisicoRadiaciones[1] = document.getElementById('RadiacionesAnios').value;
    ExposicionFisicoRadiaciones[2] = document.getElementById('RadiacionesHora').value;
    ExposicionFisicoRadiaciones[3] = document.getElementById('RadiacionesEpp').checked;
    ExposicionFisicoRadiaciones[4] = document.getElementById('RadiacionesVigMe').checked;
    historialLaboralExposicion[4] = ExposicionFisicoRadiaciones;

    //Quimicos
    var ExposicionQuimicoNeblinas = [];
    var ExposicionQuimicoHumos = [];
    var ExposicionQuimicoPolvos = [];
    var ExposicionQuimicoLiquidos = [];
    var ExposicionQuimicoGases = [];
    var ExposicionesQuimicoContacto = [];

    ExposicionQuimicoNeblinas[0] = $("input[name='Neblinas']:checked").val();
    ExposicionQuimicoNeblinas[1] = document.getElementById('NeblinasAnios').value;
    ExposicionQuimicoNeblinas[2] = document.getElementById('NeblinasHora').value;
    ExposicionQuimicoNeblinas[3] = document.getElementById('NeblinasEpp').checked;
    ExposicionQuimicoNeblinas[4] = document.getElementById('NeblinasVigMe').checked;
    historialLaboralExposicion[5] = ExposicionQuimicoNeblinas;

    ExposicionQuimicoHumos[0] = $("input[name='Humos']:checked").val();
    ExposicionQuimicoHumos[1] = document.getElementById('HumosAnios').value;
    ExposicionQuimicoHumos[2] = document.getElementById('HumosHora').value;
    ExposicionQuimicoHumos[3] = document.getElementById('HumosEpp').checked;
    ExposicionQuimicoHumos[4] = document.getElementById('HumosVigMe').checked;
    historialLaboralExposicion[6] = ExposicionQuimicoHumos;

    ExposicionQuimicoPolvos[0] = $("input[name='Polvos']:checked").val();
    ExposicionQuimicoPolvos[1] = document.getElementById('PolvosAnios').value;
    ExposicionQuimicoPolvos[2] = document.getElementById('PolvosHora').value;
    ExposicionQuimicoPolvos[3] = document.getElementById('PolvosEpp').checked;
    ExposicionQuimicoPolvos[4] = document.getElementById('PolvosVigMe').checked;
    historialLaboralExposicion[7] = ExposicionQuimicoPolvos;

    ExposicionQuimicoLiquidos[0] = $("input[name='Liquidos']:checked").val();
    ExposicionQuimicoLiquidos[1] = document.getElementById('LiquidosAnios').value;
    ExposicionQuimicoLiquidos[2] = document.getElementById('LiquidosHora').value;
    ExposicionQuimicoLiquidos[3] = document.getElementById('LiquidosEpp').checked;
    ExposicionQuimicoLiquidos[4] = document.getElementById('LiquidosVigMe').checked;
    historialLaboralExposicion[8] = ExposicionQuimicoLiquidos;

    ExposicionQuimicoGases[0] = $("input[name='Gasesyvapores']:checked").val();
    ExposicionQuimicoGases[1] = document.getElementById('GasesyvaporesAnios').value;
    ExposicionQuimicoGases[2] = document.getElementById('GasesyvaporesHora').value;
    ExposicionQuimicoGases[3] = document.getElementById('GasesyvaporesEpp').checked;
    ExposicionQuimicoGases[4] = document.getElementById('GasesyvaporesVigMe').checked;
    historialLaboralExposicion[9] = ExposicionQuimicoGases;

    ExposicionesQuimicoContacto[0] = $("input[name='Contactoconproductoquimico']:checked").val();
    ExposicionesQuimicoContacto[1] = document.getElementById('ContactoconproductoquimicoAnios').value;
    ExposicionesQuimicoContacto[2] = document.getElementById('ContactoconproductoquimicoHora').value;
    ExposicionesQuimicoContacto[3] = document.getElementById('ContactoconproductoquimicoEpp').checked;
    ExposicionesQuimicoContacto[4] = document.getElementById('ContactoconproductoquimicoVigMe').checked;
    historialLaboralExposicion[10] = ExposicionesQuimicoContacto;

    //Biologicos
    var ExposicionBiologicosMicroorganismos = [];
    var ExposicionBiologicosFluidos = [];

    ExposicionBiologicosMicroorganismos[0] = $("input[name='Microorganismospatogenos']:checked").val();
    ExposicionBiologicosMicroorganismos[1] = document.getElementById('MicroorganismospatogenosAnios').value;
    ExposicionBiologicosMicroorganismos[2] = document.getElementById('MicroorganismospatogenosHora').value;
    ExposicionBiologicosMicroorganismos[3] = document.getElementById('MicroorganismospatogenosEpp').checked;
    ExposicionBiologicosMicroorganismos[4] = document.getElementById('MicroorganismospatogenosVigMe').checked;
    historialLaboralExposicion[11] = ExposicionBiologicosMicroorganismos;

    ExposicionBiologicosFluidos[0] = $("input[name='Fluidoscorporales']:checked").val();
    ExposicionBiologicosFluidos[1] = document.getElementById('FluidoscorporalesAnios').value;
    ExposicionBiologicosFluidos[2] = document.getElementById('FluidoscorporalesHora').value;
    ExposicionBiologicosFluidos[3] = document.getElementById('FluidoscorporalesEpp').checked;
    ExposicionBiologicosFluidos[4] = document.getElementById('FluidoscorporalesVigMe').checked;
    historialLaboralExposicion[12] = ExposicionBiologicosFluidos;

    //Ergonómicos
    var ExposicionErgonomicosSentado = [];
    var ExposicionErgonomicosDepie = [];
    var ExposicionErgonomicosMovimientos = [];
    var ExposicionErgonomicosPosiciones = [];
    var ExposicionErgonomicosLevantamiento = [];

    ExposicionErgonomicosSentado[0] = $("input[name='Sentadotiempoprolongado']:checked").val();
    ExposicionErgonomicosSentado[1] = document.getElementById('SentadotiempoprolongadoAnios').value;
    ExposicionErgonomicosSentado[2] = document.getElementById('SentadotiempoprolongadoHora').value;
    ExposicionErgonomicosSentado[3] = document.getElementById('SentadotiempoprolongadoEpp').checked;
    ExposicionErgonomicosSentado[4] = document.getElementById('SentadotiempoprolongadoVigMe').checked;
    historialLaboralExposicion[13] = ExposicionErgonomicosSentado;

    ExposicionErgonomicosDepie[0] = $("input[name='Depietiempoprolongado']:checked").val();
    ExposicionErgonomicosDepie[1] = document.getElementById('DepietiempoprolongadoAnios').value;
    ExposicionErgonomicosDepie[2] = document.getElementById('DepietiempoprolongadoHora').value;
    ExposicionErgonomicosDepie[3] = document.getElementById('DepietiempoprolongadoEpp').checked;
    ExposicionErgonomicosDepie[4] = document.getElementById('DepietiempoprolongadoVigMe').checked;
    historialLaboralExposicion[14] = ExposicionErgonomicosDepie;

    ExposicionErgonomicosMovimientos[0] = $("input[name='Movimientosrepetitivos']:checked").val();
    ExposicionErgonomicosMovimientos[1] = document.getElementById('MovimientosrepetitivosAnios').value;
    ExposicionErgonomicosMovimientos[2] = document.getElementById('MovimientosrepetitivosHora').value;
    ExposicionErgonomicosMovimientos[3] = document.getElementById('MovimientosrepetitivosEpp').checked;
    ExposicionErgonomicosMovimientos[4] = document.getElementById('MovimientosrepetitivosVigMe').checked;
    historialLaboralExposicion[15] = ExposicionErgonomicosMovimientos;

    ExposicionErgonomicosPosiciones[0] = $("input[name='Posicionesforzadas']:checked").val();
    ExposicionErgonomicosPosiciones[1] = document.getElementById('PosicionesforzadasAnios').value;
    ExposicionErgonomicosPosiciones[2] = document.getElementById('PosicionesforzadasHora').value;
    ExposicionErgonomicosPosiciones[3] = document.getElementById('PosicionesforzadasEpp').checked;
    ExposicionErgonomicosPosiciones[4] = document.getElementById('PosicionesforzadasVigMe').checked;
    historialLaboralExposicion[16] = ExposicionErgonomicosPosiciones;

    ExposicionErgonomicosLevantamiento[0] = $("input[name='Levantamientodecargas']:checked").val();
    ExposicionErgonomicosLevantamiento[1] = document.getElementById('LevantamientodecargasAnios').value;
    ExposicionErgonomicosLevantamiento[2] = document.getElementById('LevantamientodecargasHora').value;
    ExposicionErgonomicosLevantamiento[3] = document.getElementById('LevantamientodecargasEpp').checked;
    ExposicionErgonomicosLevantamiento[4] = document.getElementById('LevantamientodecargasVigMe').checked;
    historialLaboralExposicion[17] = ExposicionErgonomicosLevantamiento;

    //Psicosociales
    var ExposicionPsicosocialesSobrecarga = [];
    var ExposicionPsicosocialesTurnos = [];

    ExposicionPsicosocialesSobrecarga[0] = $("input[name='Sobrecargalaboral']:checked").val();
    ExposicionPsicosocialesSobrecarga[1] = document.getElementById('SobrecargalaboralAnios').value;
    ExposicionPsicosocialesSobrecarga[2] = document.getElementById('SobrecargalaboralHora').value;
    ExposicionPsicosocialesSobrecarga[3] = document.getElementById('SobrecargalaboralEpp').checked;
    ExposicionPsicosocialesSobrecarga[4] = document.getElementById('SobrecargalaboralVigMe').checked;
    historialLaboralExposicion[18] = ExposicionPsicosocialesSobrecarga;

    ExposicionPsicosocialesTurnos[0] = $("input[name='Turnos']:checked").val();
    ExposicionPsicosocialesTurnos[1] = document.getElementById('TurnosAnios').value;
    ExposicionPsicosocialesTurnos[2] = document.getElementById('TurnosHora').value;
    ExposicionPsicosocialesTurnos[3] = document.getElementById('TurnosEpp').checked;
    ExposicionPsicosocialesTurnos[4] = document.getElementById('TurnosVigMe').checked;
    historialLaboralExposicion[19] = ExposicionPsicosocialesTurnos;

    //Mecánicos
    var ExposicionMecanicosCaidas = [];
    var ExposicionMecanicosHerramienta = [];
    var ExposicionMecanicosMaquinas = [];
    var ExposicionMecanicosProyecciones = [];

    ExposicionMecanicosCaidas[0] = $("input[name='Caidas']:checked").val();
    ExposicionMecanicosCaidas[1] = document.getElementById('CaidasAnios').value;
    ExposicionMecanicosCaidas[2] = document.getElementById('CaidasHora').value;
    ExposicionMecanicosCaidas[3] = document.getElementById('CaidasEpp').checked;
    ExposicionMecanicosCaidas[4] = document.getElementById('CaidasVigMe').checked;
    historialLaboralExposicion[20] = ExposicionMecanicosCaidas;

    ExposicionMecanicosHerramienta[0] = $("input[name='Herramientamanual']:checked").val();
    ExposicionMecanicosHerramienta[1] = document.getElementById('HerramientamanualAnios').value;
    ExposicionMecanicosHerramienta[2] = document.getElementById('HerramientamanualHora').value;
    ExposicionMecanicosHerramienta[3] = document.getElementById('HerramientamanualEpp').checked;
    ExposicionMecanicosHerramienta[4] = document.getElementById('HerramientamanualVigMe').checked;
    historialLaboralExposicion[21] = ExposicionMecanicosHerramienta;

    ExposicionMecanicosMaquinas[0] = $("input[name='Maquinas']:checked").val();
    ExposicionMecanicosMaquinas[1] = document.getElementById('MaquinasAnios').value;
    ExposicionMecanicosMaquinas[2] = document.getElementById('MaquinasHora').value;
    ExposicionMecanicosMaquinas[3] = document.getElementById('MaquinasEpp').checked;
    ExposicionMecanicosMaquinas[4] = document.getElementById('MaquinasVigMe').checked;
    historialLaboralExposicion[22] = ExposicionMecanicosMaquinas;

    ExposicionMecanicosProyecciones[0] = $("input[name='Proyecciones']:checked").val();
    ExposicionMecanicosProyecciones[1] = document.getElementById('ProyeccionesAnios').value;
    ExposicionMecanicosProyecciones[2] = document.getElementById('ProyeccionesHora').value;
    ExposicionMecanicosProyecciones[3] = document.getElementById('ProyeccionesEpp').checked;
    ExposicionMecanicosProyecciones[4] = document.getElementById('ProyeccionesVigMe').checked;
    historialLaboralExposicion[23] = ExposicionMecanicosProyecciones;

    //Historia familiar (3)
    var historiaFamiliarAntecedentes = [];
    var AntecedentesCardiovasculares = [];
    var AntecedentesDiabetes = [];
    var AntecedentesInmunologicos = [];
    var AntecedentesEpilepticos = [];
    var AntecedentesOncologicos = [];
    var AntecedentesNeurologicos = [];
    var AntecedentesMalformaciones = [];
    var AntecedentesEndocrino = [];
    var AntecedentesOtros = [];

    AntecedentesCardiovasculares[0] = document.getElementById('CardiovascularesAbuelo').checked;
    AntecedentesCardiovasculares[1] = document.getElementById('CardiovascularesPadre').checked;
    AntecedentesCardiovasculares[2] = document.getElementById('CardiovascularesHermano').checked;
    AntecedentesCardiovasculares[3] = document.getElementById('CardiovascularesHijo').checked;
    AntecedentesCardiovasculares[4] = document.getElementById('CardiovascularesOtros').value;
    AntecedentesCardiovasculares[5] = document.getElementById('CardiovascularesComentario').value;
    historiaFamiliarAntecedentes[0] = AntecedentesCardiovasculares;

    AntecedentesDiabetes[0] = document.getElementById('Diabetestipo1o2Abuelo').checked;
    AntecedentesDiabetes[1] = document.getElementById('Diabetestipo1o2Padre').checked;
    AntecedentesDiabetes[2] = document.getElementById('Diabetestipo1o2Hermano').checked;
    AntecedentesDiabetes[3] = document.getElementById('Diabetestipo1o2Hijo').checked;
    AntecedentesDiabetes[4] = document.getElementById('Diabetestipo1o2Otros').value;
    AntecedentesDiabetes[5] = document.getElementById('Diabetestipo1o2Comentario').value;
    historiaFamiliarAntecedentes[1] = AntecedentesDiabetes;

    AntecedentesInmunologicos[0] = document.getElementById('InmunologicosAbuelo').checked;
    AntecedentesInmunologicos[1] = document.getElementById('InmunologicosPadre').checked;
    AntecedentesInmunologicos[2] = document.getElementById('InmunologicosHermano').checked;
    AntecedentesInmunologicos[3] = document.getElementById('InmunologicosHijo').checked;
    AntecedentesInmunologicos[4] = document.getElementById('InmunologicosOtros').value;
    AntecedentesInmunologicos[5] = document.getElementById('InmunologicosComentario').value;
    historiaFamiliarAntecedentes[2] = AntecedentesInmunologicos;

    AntecedentesEpilepticos[0] = document.getElementById('EpilepticosAbuelo').checked;
    AntecedentesEpilepticos[1] = document.getElementById('EpilepticosPadre').checked;
    AntecedentesEpilepticos[2] = document.getElementById('EpilepticosHermano').checked;
    AntecedentesEpilepticos[3] = document.getElementById('EpilepticosHijo').checked;
    AntecedentesEpilepticos[4] = document.getElementById('EpilepticosOtros').value;
    AntecedentesEpilepticos[5] = document.getElementById('EpilepticosComentario').value;
    historiaFamiliarAntecedentes[3] = AntecedentesEpilepticos;

    AntecedentesOncologicos[0] = document.getElementById('OncologicosAbuelo').checked;
    AntecedentesOncologicos[1] = document.getElementById('OncologicosPadre').checked;
    AntecedentesOncologicos[2] = document.getElementById('OncologicosHermano').checked;
    AntecedentesOncologicos[3] = document.getElementById('OncologicosHijo').checked;
    AntecedentesOncologicos[4] = document.getElementById('OncologicosOtros').value;
    AntecedentesOncologicos[5] = document.getElementById('OncologicosComentario').value;
    historiaFamiliarAntecedentes[4] = AntecedentesOncologicos;

    AntecedentesNeurologicos[0] = document.getElementById('NeurologicosPsiquiatricosAbuelo').checked;
    AntecedentesNeurologicos[1] = document.getElementById('NeurologicosPsiquiatricosPadre').checked;
    AntecedentesNeurologicos[2] = document.getElementById('NeurologicosPsiquiatricosHermano').checked;
    AntecedentesNeurologicos[3] = document.getElementById('NeurologicosPsiquiatricosHijo').checked;
    AntecedentesNeurologicos[4] = document.getElementById('NeurologicosPsiquiatricosOtros').value;
    AntecedentesNeurologicos[5] = document.getElementById('NeurologicosPsiquiatricosComentario').value;
    historiaFamiliarAntecedentes[5] = AntecedentesNeurologicos;

    AntecedentesMalformaciones[0] = document.getElementById('MalformacionescongenitasAbuelo').checked;
    AntecedentesMalformaciones[1] = document.getElementById('MalformacionescongenitasPadre').checked;
    AntecedentesMalformaciones[2] = document.getElementById('MalformacionescongenitasHermano').checked;
    AntecedentesMalformaciones[3] = document.getElementById('MalformacionescongenitasHijo').checked;
    AntecedentesMalformaciones[4] = document.getElementById('MalformacionescongenitasOtros').value;
    AntecedentesMalformaciones[5] = document.getElementById('MalformacionescongenitasComentario').value;
    historiaFamiliarAntecedentes[6] = AntecedentesMalformaciones;

    AntecedentesEndocrino[0] = document.getElementById('EndocrinoAbuelo').checked;
    AntecedentesEndocrino[1] = document.getElementById('EndocrinoPadre').checked;
    AntecedentesEndocrino[2] = document.getElementById('EndocrinoHermano').checked;
    AntecedentesEndocrino[3] = document.getElementById('EndocrinoHijo').checked;
    AntecedentesEndocrino[4] = document.getElementById('EndocrinoOtros').value;
    AntecedentesEndocrino[5] = document.getElementById('EndocrinoComentario').value;
    historiaFamiliarAntecedentes[7] = AntecedentesEndocrino;

    AntecedentesOtros[0] = document.getElementById('OtrosAbuelo').checked;
    AntecedentesOtros[1] = document.getElementById('OtrosPadre').checked;
    AntecedentesOtros[2] = document.getElementById('OtrosHermano').checked;
    AntecedentesOtros[3] = document.getElementById('OtrosHijo').checked;
    AntecedentesOtros[4] = document.getElementById('OtrosOtros').value;
    AntecedentesOtros[5] = document.getElementById('OtrosComentario').value;
    historiaFamiliarAntecedentes[8] = AntecedentesOtros;

    //Historia Personal (4)
    //1.-Antecedentes Personales
    var historiaPersonalAntecedentes = [];
    var AntecedentesPersonalesDiabetes = [];
    var AntecedentesPersonalesCardiovasculares = [];
    var AntecedentesPersonalesRenales = [];
    var AntecedentesPersonalesNeurologicos = [];
    var AntecedentesPersonalesOncologicos = [];
    var AntecedentesPersonalesRespiratorios = [];
    var AntecedentesPersonalesHipertensos = [];
    var AntecedentesPersonalesTraumaticos = [];
    var AntecedentesPersonalesQuirurgicos = [];
    var AntecedentesPersonalesEpilepticos = [];
    var AntecedentesPersonalesLumbalgias = [];
    var AntecedentesPersonalesAlergicos = [];
    var AntecedentesPersonalesOtros = [];

    AntecedentesPersonalesDiabetes[0] = $("input[name='NameHpDiabeticos']:checked").val();
    AntecedentesPersonalesDiabetes[1] = document.getElementById('IdDiabeticoComentarios').value;
    historiaPersonalAntecedentes[0] = AntecedentesPersonalesDiabetes;

    AntecedentesPersonalesCardiovasculares[0] = $("input[name='NameHpCardiovascular']:checked").val();
    AntecedentesPersonalesCardiovasculares[1] = document.getElementById('IdCardiovascularesComentarios').value;
    historiaPersonalAntecedentes[1] = AntecedentesPersonalesCardiovasculares;

    AntecedentesPersonalesRenales[0] = $("input[name='NameHpRenales']:checked").val();
    AntecedentesPersonalesRenales[1] = document.getElementById('IdRenalesComentarios').value;
    historiaPersonalAntecedentes[2] = AntecedentesPersonalesRenales;

    AntecedentesPersonalesNeurologicos[0] = $("input[name='NameHpNeurologicos']:checked").val();
    AntecedentesPersonalesNeurologicos[1] = document.getElementById('IdNeurologicosComentarios').value;
    historiaPersonalAntecedentes[3] = AntecedentesPersonalesNeurologicos;

    AntecedentesPersonalesOncologicos[0] = $("input[name='NameHpOncologicos']:checked").val();
    AntecedentesPersonalesOncologicos[1] = document.getElementById('IdOncologicosComentarios').value;
    historiaPersonalAntecedentes[4] = AntecedentesPersonalesOncologicos;

    AntecedentesPersonalesRespiratorios[0] = $("input[name='NameHpRespiratorios']:checked").val();
    AntecedentesPersonalesRespiratorios[1] = document.getElementById('IdRespiratoriosComentarios').value;
    historiaPersonalAntecedentes[5] = AntecedentesPersonalesRespiratorios;

    AntecedentesPersonalesHipertensos[0] = $("input[name='NameHpHipertensos']:checked").val();
    AntecedentesPersonalesHipertensos[1] = document.getElementById('IdHipertensosComentarios').value;
    historiaPersonalAntecedentes[6] = AntecedentesPersonalesHipertensos;

    AntecedentesPersonalesTraumaticos[0] = $("input[name='NameHpTraumaticos']:checked").val();
    AntecedentesPersonalesTraumaticos[1] = document.getElementById('IdTraumaticosComentarios').value;
    historiaPersonalAntecedentes[7] = AntecedentesPersonalesTraumaticos;

    AntecedentesPersonalesQuirurgicos[0] = $("input[name='NameHpQuirurgicos']:checked").val();
    AntecedentesPersonalesQuirurgicos[1] = document.getElementById('IdQuirurgicosComentarios').value;
    historiaPersonalAntecedentes[8] = AntecedentesPersonalesQuirurgicos;

    AntecedentesPersonalesEpilepticos[0] = $("input[name='NameHpEpilepticos']:checked").val();
    AntecedentesPersonalesEpilepticos[1] = document.getElementById('IdEpilepticosComentarios').value;
    historiaPersonalAntecedentes[9] = AntecedentesPersonalesEpilepticos;

    AntecedentesPersonalesLumbalgias[0] = $("input[name='NameHpLumbalgias']:checked").val();
    AntecedentesPersonalesLumbalgias[1] = document.getElementById('IdLumbalgiasComentarios').value;
    historiaPersonalAntecedentes[10] = AntecedentesPersonalesLumbalgias;

    AntecedentesPersonalesAlergicos[0] = $("input[name='NameHpAlergicos']:checked").val();
    AntecedentesPersonalesAlergicos[1] = document.getElementById('IdAlergicosComentarios').value;
    historiaPersonalAntecedentes[11] = AntecedentesPersonalesAlergicos;

    AntecedentesPersonalesOtros[0] = $("input[name='NameHpOtros']:checked").val();
    AntecedentesPersonalesOtros[1] = document.getElementById('IdOtrosComentarios').value;
    historiaPersonalAntecedentes[12] = AntecedentesPersonalesOtros;

    //2.-Datos clinicos
    var historiaPersonalDatosClinicos = [];

    historiaPersonalDatosClinicos[0] = document.getElementById('ddlGrupoSanguineo').value;
    historiaPersonalDatosClinicos[1] = $("input[name='NameTransfusiones']:checked").val();

    historiaPersonalDatosClinicos[2] = $("input[name='NameMedicamento']:checked").val();
    historiaPersonalDatosClinicos[3] = document.getElementById('IdMedicamentoCual').value;

    historiaPersonalDatosClinicos[4] = $("input[name='NameTabaquismo']:checked").val();
    historiaPersonalDatosClinicos[5] = document.getElementById('IdNumeroCigarros').value;
    historiaPersonalDatosClinicos[6] = document.getElementById('IdAniosHabitoCigarros').value;
    historiaPersonalDatosClinicos[7] = document.getElementById('IdIndiceTabaquismo').value;
    historiaPersonalDatosClinicos[8] = document.getElementById('ddlExFumador').value;

    historiaPersonalDatosClinicos[9] = $("input[name='NameAlcoholismo']:checked").val();
    historiaPersonalDatosClinicos[10] = document.getElementById('ddlAlcoholismoCopa').value;

    historiaPersonalDatosClinicos[11] = $("input[name='NameDroga']:checked").val();
    historiaPersonalDatosClinicos[12] = document.getElementById('IdDrogaTipo').value;
    historiaPersonalDatosClinicos[13] = document.getElementById('IdDrogaTiempo').value;

    historiaPersonalDatosClinicos[14] = $("input[name='NameLesiones']:checked").val();
    historiaPersonalDatosClinicos[15] = document.getElementById('IdLesionesDeporte').checked;
    historiaPersonalDatosClinicos[16] = document.getElementById('IdLesionesHogar').checked;
    historiaPersonalDatosClinicos[17] = document.getElementById('IdLesionesTrabajo').checked;
    historiaPersonalDatosClinicos[18] = document.getElementById('IdLesionesViaPublica').checked;
    historiaPersonalDatosClinicos[19] = document.getElementById('IdLesionesSecuelas').value;

    historiaPersonalDatosClinicos[20] = $("input[name='NameEjercicio']:checked").val();
    historiaPersonalDatosClinicos[21] = document.getElementById('IdEjercicioCual').value;
    historiaPersonalDatosClinicos[22] = document.getElementById('IdEjercicioFrecuencia').value;

    historiaPersonalDatosClinicos[23] = document.getElementById('IdEjercicioObservaciones').value;

    //3.-Gineobstetricos
    var historiaPersonalGinecoObstetrico = [];

    historiaPersonalGinecoObstetrico[0] = document.getElementById('IdMenarcaGinecoObsteticros').value;
    historiaPersonalGinecoObstetrico[1] = document.getElementById('IdRitmoEspecifiqueGinecoObsteticros').value;
    historiaPersonalGinecoObstetrico[2] = document.getElementById('IdDismenorreaGinecoObsteticros').value;
    historiaPersonalGinecoObstetrico[3] = document.getElementById('IdIncapacidadesGinecoObsteticros').value;
    historiaPersonalGinecoObstetrico[4] = document.getElementById('IdDiasGinecoObsteticros').value;
    historiaPersonalGinecoObstetrico[5] = document.getElementById('IdFurGinecoObsteticros').value;
    historiaPersonalGinecoObstetrico[6] = document.getElementById('IdGestasGinecoObsteticros').value;
    historiaPersonalGinecoObstetrico[7] = document.getElementById('IdPartosGinecoObsteticros').value;
    historiaPersonalGinecoObstetrico[8] = document.getElementById('IdCesareasGinecoObsteticros').value;
    historiaPersonalGinecoObstetrico[9] = document.getElementById('IdAbortosGinecoObsteticros').value;
    historiaPersonalGinecoObstetrico[10] = document.getElementById('IdPlanificacionFamiliarGinecoObsteticros').value;

    //Incapacidades (5)
    //1.-Riesgo de trabajo

    var countRiesgo = document.getElementById('idCountIncapacidadRiesgo').value;
    var count = 0;
    var incapacidadesRiesgo = [];
    for (var i = 0; i < countRiesgo; i++) {
        count = count + 1;
        if (document.getElementById('diagnosticoRiesgo' + count) != null) {
            var riesgo = [];
            riesgo[0] = $("input[name='tipoRiesgoSino" + count + "']:checked").val();// document.getElementById('tipoRiesgoSino' + count).value;
            riesgo[1] = document.getElementById('diagnosticoRiesgo' + count).value;
            riesgo[2] = document.getElementById('IppRiesgo' + count).value;
            riesgo[3] = document.getElementById('anoRiesgo' + count).value;
            riesgo[4] = document.getElementById('duracionRiesgo' + count).value;
            riesgo[5] = document.getElementById('descripcionRiesgo' + count).value;
            incapacidadesRiesgo[i] = riesgo;
        }
        else {
            i = i - 1;
        }
    }

    //2.-Enfermedad general
    var countEnfermedad = document.getElementById('idCountIncapacidadEnfermedad').value;
    var countE = 0;
    var incapacidadesEnfermedad = [];
    for (var i = 0; i < countEnfermedad; i++) {
        var countE = countE + 1;
        if (document.getElementById('diagnosticoEnfermedad' + countE) != null) {
            var enfermedad = [];
            enfermedad[0] = $("input[name='tipoEnfermedadSino" + countE + "']:checked").val(); //document.getElementById('tipoEnfermedadSino' + count).value;
            enfermedad[1] = document.getElementById('diagnosticoEnfermedad' + countE).value;
            enfermedad[2] = document.getElementById('InvalidezEnfermedad' + countE).value;
            enfermedad[3] = document.getElementById('anoEnfermedad' + countE).value;
            enfermedad[4] = document.getElementById('duracionEnfermedad' + countE).value;
            enfermedad[5] = document.getElementById('descripcionEnfermedad' + countE).value;
            incapacidadesEnfermedad[i] = enfermedad;

        }
        else {
            i = i - 1;
        }
    }

    //signos y sintomas (6)
    var signosSintoma = [];
    var signosSintomasRespiratorio = [];
    var signosSintomasDigestivo = [];
    var signosSintomasCardiovascular = [];
    var signosSintomasGenitourinario = [];
    var signosSintomasEndocrino = [];
    var signosSintomasHematopoyetico = [];
    var signosSintomasPiel = [];
    var signosSintomasMusculoesqueletico = [];
    var signosSintomasNervioso = [];
    var signosSintomasOrganos = [];
    var signosSintomasEsfera = [];
    var signosSintomasGenerales = [];

    signosSintomasRespiratorio[0] = document.getElementById('RespiratorioSignoSintoma').value;
    signosSintomasRespiratorio[1] = document.getElementById('RespiratorioTiempoEvolucion').value;
    signosSintomasRespiratorio[2] = document.getElementById('RespiratorioObservacionesSignoSintoma').value;
    signosSintoma[0] = signosSintomasRespiratorio;

    signosSintomasDigestivo[0] = document.getElementById('DigestivoSignoSintoma').value;
    signosSintomasDigestivo[1] = document.getElementById('DigestivoTiempoEvolucion').value;
    signosSintomasDigestivo[2] = document.getElementById('DigestivoObservacionesSignoSintoma').value;
    signosSintoma[1] = signosSintomasDigestivo;

    signosSintomasCardiovascular[0] = document.getElementById('CardiovascularSignoSintoma').value;
    signosSintomasCardiovascular[1] = document.getElementById('CardiovascularTiempoEvolucion').value;
    signosSintomasCardiovascular[2] = document.getElementById('CardiovascularObservacionesSignoSintoma').value;
    signosSintoma[2] = signosSintomasCardiovascular;

    signosSintomasGenitourinario[0] = document.getElementById('GenitourinarioSignoSintoma').value;
    signosSintomasGenitourinario[1] = document.getElementById('GenitourinarioTiempoEvolucion').value;
    signosSintomasGenitourinario[2] = document.getElementById('GenitourinarioObservacionesSignoSintoma').value;
    signosSintoma[3] = signosSintomasGenitourinario;

    signosSintomasEndocrino[0] = document.getElementById('EndocrinoSignoSintoma').value;
    signosSintomasEndocrino[1] = document.getElementById('EndocrinoTiempoEvolucion').value;
    signosSintomasEndocrino[2] = document.getElementById('EndocrinoObservacionesSignoSintoma').value;
    signosSintoma[4] = signosSintomasEndocrino;

    signosSintomasHematopoyetico[0] = document.getElementById('HematopoyeticoylinfaticoTiempoEvolucion').value;
    signosSintomasHematopoyetico[1] = document.getElementById('HematopoyeticoylinfaticoObservacionesSignoSintoma').value;
    signosSintomasHematopoyetico[2] = document.getElementById('HematopoyeticoylinfaticoSignoSintoma').value;
    signosSintoma[5] = signosSintomasHematopoyetico;

    signosSintomasPiel[0] = document.getElementById('PielyanexosSignoSintoma').value;
    signosSintomasPiel[1] = document.getElementById('PielyanexosTiempoEvolucion').value;
    signosSintomasPiel[2] = document.getElementById('PielyanexosObservacionesSignoSintoma').value;
    signosSintoma[6] = signosSintomasPiel;

    signosSintomasMusculoesqueletico[0] = document.getElementById('MusculoesqueleticoSignoSintoma').value;
    signosSintomasMusculoesqueletico[1] = document.getElementById('MusculoesqueleticoTiempoEvolucion').value;
    signosSintomasMusculoesqueletico[2] = document.getElementById('MusculoesqueleticoObservacionesSignoSintoma').value;
    signosSintoma[7] = signosSintomasMusculoesqueletico;

    signosSintomasNervioso[0] = document.getElementById('NerviosoSignoSintoma').value;
    signosSintomasNervioso[1] = document.getElementById('NerviosoTiempoEvolucion').value;
    signosSintomasNervioso[2] = document.getElementById('NerviosoObservacionesSignoSintoma').value;
    signosSintoma[8] = signosSintomasNervioso;

    signosSintomasOrganos[0] = document.getElementById('OrganosdelossentidosSignoSintoma').value;
    signosSintomasOrganos[1] = document.getElementById('OrganosdelossentidosTiempoEvolucion').value;
    signosSintomasOrganos[2] = document.getElementById('OrganosdelossentidosObservacionesSignoSintoma').value;
    signosSintoma[9] = signosSintomasOrganos;

    signosSintomasEsfera[0] = document.getElementById('EsferapsiquicaSignoSintoma').value;
    signosSintomasEsfera[1] = document.getElementById('EsferapsiquicaTiempoEvolucion').value;
    signosSintomasEsfera[2] = document.getElementById('EsferapsiquicaObservacionesSignoSintoma').value;
    signosSintoma[10] = signosSintomasEsfera;

    signosSintomasGenerales[0] = document.getElementById('SintomasgeneralesSignoSintoma').value;
    signosSintomasGenerales[1] = document.getElementById('SintomasgeneralesTiempoEvolucion').value;
    signosSintomasGenerales[2] = document.getElementById('SintomasgeneralesObservacionesSignoSintoma').value;
    signosSintoma[11] = signosSintomasGenerales;

    //Exploracion física (7)
    var ExploracionFisica = [];
    var ExploracionFisicaCuerpos = [];
    var ExploracionFisicaOjos = [];
    var ExploracionFisicaSomatometria = [];
    var ExploracionFisicaCuerpoCabeza = [];
    var ExploracionFisicaCuerpoTorax = [];
    var ExploracionFisicaCuerpoAbdomen = [];
    var ExploracionFisicaCuerpoExtremidadesSuperiores = [];
    var ExploracionFisicaCuerpoExtremidadesInferiores = [];
    var ExploracionFisicaCuerpoPiel = [];
    var ExploracionFisicaOjoDerecho = [];
    var ExploracionFisicaOjoIzquierdo = [];

    ExploracionFisicaSomatometria[0] = document.getElementById('IdPeso').value;
    ExploracionFisicaSomatometria[1] = document.getElementById('IdTalla').value;
    ExploracionFisicaSomatometria[2] = document.getElementById('IdImc').value;
    ExploracionFisicaSomatometria[3] = document.getElementById('IdTA').value;
    ExploracionFisicaSomatometria[4] = document.getElementById('idFC').value;
    ExploracionFisicaSomatometria[5] = document.getElementById('IdFR').value;
    ExploracionFisicaSomatometria[6] = document.getElementById('IdTemperatura').value;
    ExploracionFisicaSomatometria[7] = document.getElementById('IdSao2').value;
    ExploracionFisicaSomatometria[8] = document.getElementById('IdEvaluacionIshihara').value;
    ExploracionFisica[0] = ExploracionFisicaSomatometria;

    ExploracionFisicaCuerpoCabeza[0] = document.getElementById('CabezaCuelloHallazgos').value;
    ExploracionFisicaCuerpoCabeza[1] = document.getElementById('CabezaCuelloObservacionesFisico').value;
    ExploracionFisicaCuerpos[0] = ExploracionFisicaCuerpoCabeza;

    ExploracionFisicaCuerpoTorax[0] = document.getElementById('ToraxHallazgos').value;
    ExploracionFisicaCuerpoTorax[1] = document.getElementById('ToraxObservacionesFisico').value;
    ExploracionFisicaCuerpos[1] = ExploracionFisicaCuerpoTorax;

    ExploracionFisicaCuerpoAbdomen[0] = document.getElementById('AbdomenHallazgos').value;
    ExploracionFisicaCuerpoAbdomen[1] = document.getElementById('AbdomenObservacionesFisico').value;
    ExploracionFisicaCuerpos[2] = ExploracionFisicaCuerpoAbdomen;

    ExploracionFisicaCuerpoExtremidadesSuperiores[0] = document.getElementById('ExtremidadessuperioresHallazgos').value;
    ExploracionFisicaCuerpoExtremidadesSuperiores[1] = document.getElementById('ExtremidadessuperioresObservacionesFisico').value;
    ExploracionFisicaCuerpos[3] = ExploracionFisicaCuerpoExtremidadesSuperiores;

    ExploracionFisicaCuerpoExtremidadesInferiores[0] = document.getElementById('ExtremidadesinferioresHallazgos').value;
    ExploracionFisicaCuerpoExtremidadesInferiores[1] = document.getElementById('ExtremidadesinferioresObservacionesFisico').value;
    ExploracionFisicaCuerpos[4] = ExploracionFisicaCuerpoExtremidadesInferiores;

    ExploracionFisicaCuerpoPiel[0] = document.getElementById('PielyanexosHallazgos').value;
    ExploracionFisicaCuerpoPiel[1] = document.getElementById('PielyanexosObservacionesFisico').value;
    ExploracionFisicaCuerpos[5] = ExploracionFisicaCuerpoPiel;

    ExploracionFisicaOjoDerecho[0] = document.getElementById('OjoderechoSinLentes').value;
    ExploracionFisicaOjoDerecho[1] = document.getElementById('OjoderechoCampoVisual').value;
    ExploracionFisicaOjoDerecho[2] = document.getElementById('OjoderechoCorreguido').value;
    ExploracionFisicaOjoDerecho[3] = document.getElementById('OjoderechoVCromatica').value;
    ExploracionFisicaOjos[0] = ExploracionFisicaOjoDerecho;

    ExploracionFisicaOjoIzquierdo[0] = document.getElementById('OjoizquierdoSinLentes').value;
    ExploracionFisicaOjoIzquierdo[1] = document.getElementById('OjoizquierdoCampoVisual').value;
    ExploracionFisicaOjoIzquierdo[2] = document.getElementById('OjoizquierdoCorreguido').value;
    ExploracionFisicaOjoIzquierdo[3] = document.getElementById('OjoizquierdoVCromatica').value;
    ExploracionFisicaOjos[1] = ExploracionFisicaOjoIzquierdo;

    //Auxiliares Diganostico (8)
    var Auxiliares = [];
    var AuxiliaresGabinete = [];
    var AuxiliaresLaboratorio = [];

    //1.-Gabinete
    AuxiliaresGabinete[0] = $("input[name='NameGabineteRadiografia']:checked").val();
    AuxiliaresGabinete[1] = document.getElementById('IdGabineteRadiografiaHallazgos').value;

    AuxiliaresGabinete[2] = $("input[name='NameGabineteRxAP']:checked").val();
    AuxiliaresGabinete[3] = document.getElementById('IdGabineteRxAPHallazgos').value;

    AuxiliaresGabinete[4] = $("input[name='NameGabineteAudiometria']:checked").val();
    AuxiliaresGabinete[5] = document.getElementById('IdGabineteAudiometriaHallazgos').value;

    AuxiliaresGabinete[6] = $("input[name='NameGabineteEspirometria']:checked").val();
    AuxiliaresGabinete[7] = document.getElementById('IdGabineteEspirometriaHallazgos').value;

    AuxiliaresGabinete[8] = $("input[name='NameGabineteEkg']:checked").val();
    AuxiliaresGabinete[9] = document.getElementById('IdGabineteEkgHallazgos').value;
    Auxiliares[0] = AuxiliaresGabinete;

    //2.-Laboratorio
    AuxiliaresLaboratorio[0] = $("input[name='NameLaboratorioBiometria']:checked").val();
    AuxiliaresLaboratorio[1] = document.getElementById('IdLaboratorioBiometriaHallazgos').value;

    AuxiliaresLaboratorio[2] = $("input[name='NameLaboratorioQuimica']:checked").val();
    AuxiliaresLaboratorio[3] = document.getElementById('IdLaboratorioQuimicaHallazgos').value;

    AuxiliaresLaboratorio[4] = $("input[name='NameLaboratorioExamen']:checked").val();
    AuxiliaresLaboratorio[5] = document.getElementById('IdLaboratorioExamenHallazgos').value;

    AuxiliaresLaboratorio[6] = $("input[name='NameLaboratorioAntidoping']:checked").val();
    AuxiliaresLaboratorio[7] = document.getElementById('IdLaboratorioAntidopingHallazgos').value;
    Auxiliares[1] = AuxiliaresLaboratorio;

    //3.-Archivos que no se dene eliminar
    //Se obitnen los id de archivos de los que el usuario no haya eliminado en la interfaz y que no sean agregados recientemente.
    var ArchivosNoEliminar = "";
    var IdAuxiliaresDiagnosticosArchivo = "";
    var elemento = $("#idFormGabinete .upload");
    $("#idFormGabinete .upload").each(function (indice) {
        IdAuxiliaresDiagnosticosArchivo = $(this).attr("name");
        if (IdAuxiliaresDiagnosticosArchivo != "" && IdAuxiliaresDiagnosticosArchivo != undefined)
            ArchivosNoEliminar += IdAuxiliaresDiagnosticosArchivo + ",";
    });
    $("#idFormLab .upload").each(function () {
        IdAuxiliaresDiagnosticosArchivo = $(this).attr("name");
        if (IdAuxiliaresDiagnosticosArchivo != "" && IdAuxiliaresDiagnosticosArchivo != undefined)
            ArchivosNoEliminar += IdAuxiliaresDiagnosticosArchivo + ",";
    });
    if ($("#itemFileHistorial1").attr("name") != "" && $("#itemFileHistorial1").attr("name") != undefined)
        ArchivosNoEliminar += $("#itemFileHistorial1").attr("name");
    if (ArchivosNoEliminar.charAt(ArchivosNoEliminar.length - 1) == ",")
        ArchivosNoEliminar = ArchivosNoEliminar.substr(0, ArchivosNoEliminar.length - 1)
    Auxiliares[2] = ArchivosNoEliminar;

    //Diagnostico (9)
    var Conclusiones = [];
    Conclusiones[0] = document.getElementById('IdEtiologico').value;
    Conclusiones[1] = document.getElementById('ddlResultadoClinico').value;
    Conclusiones[2] = document.getElementById('IdNosologico').value;
    Conclusiones[3] = document.getElementById('IdOtros').value;

    //Resultados  (10)
    Conclusiones[4] = $("input[name='NameTipoResultado']:checked").val();
    Conclusiones[5] = document.getElementById('ddlCriterioNoCompatibilidad').value;
    Conclusiones[6] = document.getElementById('ddlGradoSalud').value;
    Conclusiones[7] = document.getElementById('ddlSubGradoSalud').value;
    Conclusiones[8] = document.getElementById('IdPronosticoVida').value;
    Conclusiones[9] = document.getElementById('IdPronosticoFuncion').value;
    Conclusiones[10] = document.getElementById('IdPronosticoTrabajo').value;
    Conclusiones[11] = document.getElementById('IdPronosticoComentarios').value;

    //Recomendaciones  (11)
    Conclusiones[12] = document.getElementById('IdRecomendacionesUno').value;
    Conclusiones[13] = document.getElementById('IdRecomendacionesDos').value;
    Conclusiones[14] = document.getElementById('IdRecomendacionesTres').value;
    Conclusiones[15] = document.getElementById('IdRecomendacionesCuatro').value;
    Conclusiones[16] = document.getElementById('IdRecomendacionesCinco').value;

    //Inserta       
    opcionGuardarHistoriaClinica(fichaIdentificacion, historialLaboralPreguntas, historialLaboralActividad, historialLaboralExposicion, historiaFamiliarAntecedentes, historiaPersonalAntecedentes, historiaPersonalDatosClinicos, historiaPersonalGinecoObstetrico, incapacidadesRiesgo, incapacidadesEnfermedad, signosSintoma, ExploracionFisica, ExploracionFisicaCuerpos, ExploracionFisicaOjos, Auxiliares, Conclusiones, IdHC, idTipoHistoria, idTerminaHistoria);
}

function opcionGuardarHistoriaClinica(fichaIdentificacion, historialLaboralPreguntas, historialLaboralActividad, historialLaboralExposicion, historiaFamiliarAntecedentes, historiaPersonalAntecedentes, historiaPersonalDatosClinicos, historiaPersonalGinecoObstetrico, incapacidadesRiesgo, incapacidadesEnfermedad, signosSintoma, ExploracionFisica, ExploracionFisicaCuerpos, ExploracionFisicaOjos, Auxiliares, Conclusiones, idHistoria, idTipoHistoria, idTerminaHistoria) {

    validaSesionColaboradorHistoria();
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServiceHistoriaClinica.asmx/ingresaHistoriaClinica',
        dataType: 'json',
        data: JSON.stringify({
            fichaIdentificacion: fichaIdentificacion, historialLaboralPreguntas, historialLaboralActividad, historialLaboralExposicion, historiaFamiliarAntecedentes, historiaPersonalAntecedentes, historiaPersonalDatosClinicos, historiaPersonalGinecoObstetrico, incapacidadesRiesgo, incapacidadesEnfermedad, signosSintoma, ExploracionFisica, ExploracionFisicaCuerpos, ExploracionFisicaOjos, Auxiliares, Conclusiones, idHistoria, idTerminaHistoria
            }),
                success: function (data) {
            if (data.d >= 1) {
                var idHistoriaClinica = data.d;
                document.getElementById('idHistoriaClinica').value = idHistoriaClinica;
                splitsArchivo(idHistoriaClinica);
                if (idTipoHistoria == 2) {
                    //Es actualización
                    mensajeGuardaHistoriaModificacion();
                }
            }
            else {

                muestraTipoHistoriaMensaje(1);
            }
                },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled = true);
        }
    });
}

function splitsArchivo(idHistoriaClinica) {
    var archivoGabinete = [];
    var archivoLab = [];
    var archivohc = [];
    archivoGabinete = document.getElementById("archivosGabineteHidden").value.split(',');
    archivoLab = document.getElementById("archivosLaboratorioHidden").value.split(',');
    archivohc = document.getElementById("archivoHistoriaPdfHidden").value.split(',');
    //En lugar de invocar la funcion agregaArchivo se utiliza la nueva funcion fn_enviarArchivosHC
    if (!$.isEmptyObject(archivosGabinete)) {
        fn_enviarArchivosHC(idHistoriaClinica, 1, archivosGabinete);
    }
    if (!$.isEmptyObject(archivosLaboratorio)) {
        fn_enviarArchivosHC(idHistoriaClinica, 2, archivosLaboratorio);
    }
    if (!$.isEmptyObject(archivoHistoriaPdf)) {
        fn_enviarArchivosHC(idHistoriaClinica, 3, archivoHistoriaPdf);
    }
    //$.each(archivoGabinete, function (key, value) {
    //    if (!validarVacio(value)) {
    //        agregaArchivo(value, idHistoriaClinica, 1);
    //    }
    //});
    //$.each(archivoLab, function (key, value) {
    //    if (!validarVacio(value)) {
    //        agregaArchivo(value, idHistoriaClinica, 2);
    //    }
    //});
    //$.each(archivohc, function (key, value) {
    //    if (!validarVacio(value)) {
    //        agregaArchivo(value, idHistoriaClinica, 3);
    //    }
    //});
}

function validarVacio(valor) {
    if (valor == "") {
        return true;
    } else {
        return false;
    }
}

function agregaArchivo(archivo, idHistoriaClinica, idTipoAuxiliar) {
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
        enviarFramentoArchivoAServidor(fragmento, esUltimoFragmento, idHistoriaClinica, idTipoAuxiliar);
    }
}

function enviarFramentoArchivoAServidor(fragmento, esUltimoFragmento, idHistoriaClinica, idTipoAuxiliar) {
    $.ajax({
        type: 'POST',
        contentType: "application/json;charset=utf-8",
        async: false,
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServiceHistoriaClinica.asmx/ingresaArchivo',
        dataType: 'json',
        data: JSON.stringify({ fragmento: fragmento, esUltimoFragmento: esUltimoFragmento, idHistoriaClinica: idHistoriaClinica, idTipoAuxiliar: idTipoAuxiliar }),

        success: function (data) {

        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled = true);
        }
    });
}

function ValidaHistoriaTerminada() {
    $(document).ready(function () {
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceHistoriaClinica.asmx/validaHistoriaTerminada',
            dataType: 'json',
            data: JSON.stringify({
            }),
            success: function (data) {
                if (data.d.length > 0) {
                    data.d.forEach(function (element) {
                        if (element.IdTerminaHistoria == 1) {
                            //Muestra mensaje que existe al menos una historia inconclusa
                            textoMensaje = "El colaborador seleccionado cuenta con una historia clinica pendiente.";
                            document.getElementById("IdMensajeHistoriaClinicaTerminada").style.display = 'block';
                            document.getElementById("IdMensajeTerminada").innerHTML = textoMensaje;
                            document.getElementById("IdImagenHistoriaClinicaTerminada").src = 'AppTema/images/icon-ok80.png';
                        } else if (element.IdTerminaHistoria == 2) {
                            //Muestra mensaje que existe al menos una historia inconclusa
                            textoMensaje = "El colaborador seleccionado ya cuenta con una historia clinica el día de hoy.";
                            document.getElementById("IdMensajeHistoriaClinicaTerminada").style.display = 'block';
                            document.getElementById("IdMensajeTerminada").innerHTML = textoMensaje;
                        }
                    });
                }
                else {
                    obtenerUltimaHistoriaColaborador();
                }
            },
            error: function (err) {
            }
        });
    });
}

function direccionaModificacion() {
    document.getElementById("IdMensajeHistoriaClinicaTerminada").style.display = 'none';
    location.href = "./WFHistoriaClinica.aspx?accion=4";
}




function obtenerTablaHistoria() {

    var table = document.getElementById("tablaHistoria");
    var tablaTitulo = document.getElementById("ocultaTabla");

    $(document).ready(function () {
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceHistoriaClinica.asmx/llenaTablaHistoriaColaborador',
            dataType: 'json',
            data: JSON.stringify({
            }),
            success: function (data) {
                populateDataTableHistoria(JSON.stringify(data));
            },
            error: function (err) {
            }
        });
    });
}

function populateDataTableHistoria(data) {

    var parametros = validaModuloHistoria();
    cursor = "style=cursor:pointer;";
    var datajson = JSON.parse(data);
    $("#tablaHistoria").DataTable().clear();
    var length = Object.keys(datajson.d).length;
    for (var i = 0; i < length; i++) {
        var historia = datajson.d[i];
        var newRow = "<span " + cursor + " ><img src='" + parametros[0] + "' onclick='" + parametros[1] + "(" + historia.IdHistoriaClinica + ");'" + "/></span>";
        $('#tablaHistoria').dataTable().fnAddData([

          historia.DescTerminaHistoria,
          historia.TipoHistoriaClinica.DescTipoHistoriaClinica,
          historia.DescripcionResultado,
          historia.FechaString,
          historia.Staff.Nombres + ' ' + historia.Staff.apellidoPaterno + ' ' + historia.Staff.apellidoMaterno,
          newRow
        ]);
    }
    document.getElementById("ocultaTabla").style.display = 'block';
}

function validaModuloHistoria() {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    var parametrosModulo = [];
    switch (modulo) {
        case "Alta":
            break;
        case "Consulta":
            parametrosModulo[0] = "AppTema/imagenes/icon-consulta.png";
            parametrosModulo[1] = "ObtenerInfoHistoria";
            break;
        case "Modificaciones":
            parametrosModulo[0] = "AppTema/imagenes/icon-editar.png";
            parametrosModulo[1] = "ObtenerInfoHistoria";
            break;
    }
    return parametrosModulo;
}

function ObtenerInfoHistoria(idHistoria) {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    $(document).ready(function () {
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceHistoriaClinica.asmx/ObtenerHistoriaPorId',
            dataType: 'json',
            data: JSON.stringify({
                idHistoria: idHistoria
            }),
            success: function (data) {

                switch (modulo) {
                    case "Alta":
                        break;
                    case "Consulta":
                        window.open('WfHistoriaClinicaPdf.aspx?IdHistoriaClinica=' + idHistoria, '_blank');
                        break;
                    case "Modificaciones":
                        document.getElementById("IdAltaHistoria").style.display = 'block';
                        document.getElementById("IdGridHistoria").style.display = 'none';
                        document.getElementById('idHistoriaClinica').value = idHistoria;
                        LlenarDatosConsultaHistoria(data);
                        break;
                }
            },
            error: function (err) {
                //document.getElementById("lblTexto").innerHTML = "Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.";
                //document.getElementById("mensajeAccion").style.display = 'block';
                //document.getElementById("imgNotificacion").src = "AppTema/images/icon-ok80.png";
            }
        });
    });
}

function obtenerUltimaHistoriaColaborador() {

    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    $(document).ready(function () {
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceHistoriaClinica.asmx/ObtenerUltimaHistoriaEmpleado',
            dataType: 'json',
            data: JSON.stringify({
            }),
            success: function (data) {

                if (data.d.length > 0) {

                    switch (modulo) {
                        case "Alta":
                            LlenarDatosUltimaConsultaHistoria(data);
                            break;
                        case "Consulta":
                            break;
                        case "Modificaciones":

                    }
                }
                else {

                }

            },
            error: function (err) {
                //document.getElementById("lblTexto").innerHTML = "Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.";
                //document.getElementById("mensajeAccion").style.display = 'block';
                //document.getElementById("imgNotificacion").src = "AppTema/images/icon-ok80.png";
            }
        });
    });
}



function LlenarDatosConsultaHistoria(data) {
    //Asigno valores a los campos de historia
    //LlenarFichaIdentificacionColaborador();    

    // Ficha de identificación (1)  
    var fichaIdentificacion = data.d[0];
    $("input[name='tipoHistoria']")[fichaIdentificacion.TipoHistoriaClinica.idTipoHistoriaClinica - 1].checked = true;
    document.getElementById('IdFechaRealizacion').value = fichaIdentificacion.FechaString;

    //1.-Actividad laboral
    var respuestas = data.d[1];
    document.getElementById('IdEdadInicioTrabajo').value = respuestas[0].DetalleRespuesta;
    document.getElementById('IdActividadesExtralaborales').value = respuestas[1].DetalleRespuesta;

    var historiaLaboral = data.d[2];
    //document.getElementById('idCountExposicionTrabajo').value = historiaLaboral.length;
    var countExpo = 0;
    for (var i = 0; i < historiaLaboral.length; i++) {
        countExpo = countExpo + 1;
        if (i >= 1) {
            actividad_fields();
        }

        var exposicionTrabajo = historiaLaboral[i];
        document.getElementById('empresaActividad' + countExpo).value = exposicionTrabajo.EmpresaAntecedenteLaboral;
        document.getElementById('puestoActividad' + countExpo).value = exposicionTrabajo.PuestoEmpresaAntecedenteLaboral;
        document.getElementById('tiempoActividad' + countExpo).value = exposicionTrabajo.DuracionPustoAntecedenteLaboral;
        document.getElementById('antecedenteActividad' + countExpo).value = exposicionTrabajo.AntecedenteRTEP;
    }

    //2.-Exposicion agentes en el trabajo
    var exposicionAgente = data.d[3];

    //fisicos
    var ExposicionFisicoRuido = exposicionAgente[0];
    var ExposicionFisicoIluminacion = exposicionAgente[1];
    var ExposicionFisicoTemperatura = exposicionAgente[2];
    var ExposicionFisicoVibraciones = exposicionAgente[3];
    var ExposicionFisicoRadiaciones = exposicionAgente[4];

    var splitExposicionFisicoRuido = ExposicionFisicoRuido.TiempoExposicionAgente.split("-");
    var ExposicionFisicoRuidoChecked = (ExposicionFisicoRuido.ExposicionAgente == true) ? 0 : 1;
    $("input[name='Ruido']")[ExposicionFisicoRuidoChecked].checked = true;
    document.getElementById('RuidoAnios').value = splitExposicionFisicoRuido[0];
    document.getElementById('RuidoHora').value = splitExposicionFisicoRuido[1];
    document.getElementById("RuidoEpp").checked = ExposicionFisicoRuido.UsoEpp;
    document.getElementById('RuidoVigMe').checked = ExposicionFisicoRuido.VigilanciaMedica;

    var splitExposicionFisicoIluminacion = ExposicionFisicoIluminacion.TiempoExposicionAgente.split("-");
    var ExposicionFisicoIluminacionChecked = (ExposicionFisicoIluminacion.ExposicionAgente == true) ? 0 : 1;
    $("input[name='Iluminacion']")[ExposicionFisicoIluminacionChecked].checked = true;
    document.getElementById('IluminacionAnios').value = splitExposicionFisicoIluminacion[0];
    document.getElementById('IluminacionHora').value = splitExposicionFisicoIluminacion[1];
    document.getElementById('IluminacionEpp').checked = ExposicionFisicoIluminacion.UsoEpp;
    document.getElementById('IluminacionVigMe').checked = ExposicionFisicoIluminacion.VigilanciaMedica;

    var splitExposicionFisicoTemperatura = ExposicionFisicoTemperatura.TiempoExposicionAgente.split("-");
    var ExposicionFisicoTemperaturaChecked = (ExposicionFisicoTemperatura.ExposicionAgente == true) ? 0 : 1;
    $("input[name='TemperaturasExtremas']")[ExposicionFisicoTemperaturaChecked].checked = true;
    document.getElementById('TemperaturasExtremasAnios').value = splitExposicionFisicoTemperatura[0];
    document.getElementById('TemperaturasExtremasHora').value = splitExposicionFisicoTemperatura[1];
    document.getElementById('TemperaturasExtremasEpp').checked = ExposicionFisicoTemperatura.UsoEpp;
    document.getElementById('TemperaturasExtremasVigMe').checked = ExposicionFisicoTemperatura.VigilanciaMedica;

    var splitExposicionFisicoVibraciones = ExposicionFisicoVibraciones.TiempoExposicionAgente.split("-");
    var ExposicionFisicoVibracionesChecked = (ExposicionFisicoVibraciones.ExposicionAgente == true) ? 0 : 1;
    $("input[name='Vibraciones']")[ExposicionFisicoVibracionesChecked].checked = true;
    document.getElementById('VibracionesAnios').value = splitExposicionFisicoVibraciones[0];
    document.getElementById('VibracionesHora').value = splitExposicionFisicoVibraciones[1];
    document.getElementById('VibracionesEpp').checked = ExposicionFisicoVibraciones.UsoEpp;
    document.getElementById('VibracionesVigMe').checked = ExposicionFisicoVibraciones.VigilanciaMedica;

    var splitExposicionFisicoRadiaciones = ExposicionFisicoRadiaciones.TiempoExposicionAgente.split("-");
    var ExposicionFisicoRadiacionesChecked = (ExposicionFisicoRadiaciones.ExposicionAgente == true) ? 0 : 1;
    $("input[name='Radiaciones']")[ExposicionFisicoRadiacionesChecked].checked = true;
    document.getElementById('RadiacionesAnios').value = splitExposicionFisicoRadiaciones[0];
    document.getElementById('RadiacionesHora').value = splitExposicionFisicoRadiaciones[1];
    document.getElementById('RadiacionesEpp').checked = ExposicionFisicoRadiaciones.UsoEpp;
    document.getElementById('RadiacionesVigMe').checked = ExposicionFisicoRadiaciones.VigilanciaMedica;

    //Quimicos
    var ExposicionQuimicoNeblinas = exposicionAgente[5]
    var ExposicionQuimicoHumos = exposicionAgente[6]
    var ExposicionQuimicoPolvos = exposicionAgente[7]
    var ExposicionQuimicoLiquidos = exposicionAgente[8]
    var ExposicionQuimicoGases = exposicionAgente[9];
    var ExposicionesQuimicoContacto = exposicionAgente[10]
    var splitExposicionQuimicoNeblinas = ExposicionQuimicoNeblinas.TiempoExposicionAgente.split("-");
    var ExposicionQuimicoNeblinasChecked = (ExposicionQuimicoNeblinas.ExposicionAgente == true) ? 0 : 1;

    $("input[name='Neblinas']")[ExposicionQuimicoNeblinasChecked].checked = true;
    document.getElementById('NeblinasAnios').value = splitExposicionQuimicoNeblinas[0];
    document.getElementById('NeblinasHora').value = splitExposicionQuimicoNeblinas[1];
    document.getElementById('NeblinasEpp').checked = ExposicionQuimicoNeblinas.UsoEpp;
    document.getElementById('NeblinasVigMe').checked = ExposicionQuimicoNeblinas.VigilanciaMedica;

    var splitExposicionQuimicoHumos = ExposicionQuimicoHumos.TiempoExposicionAgente.split("-");
    var ExposicionQuimicoHumosChecked = (ExposicionQuimicoHumos.ExposicionAgente == true) ? 0 : 1;
    $("input[name='Humos']")[ExposicionQuimicoHumosChecked].checked = true;
    document.getElementById('HumosAnios').value = splitExposicionQuimicoHumos[0];
    document.getElementById('HumosHora').value = splitExposicionQuimicoHumos[1];
    document.getElementById('HumosEpp').checked = ExposicionQuimicoHumos.UsoEpp;
    document.getElementById('HumosVigMe').checked = ExposicionQuimicoHumos.VigilanciaMedica;

    var splitExposicionQuimicoPolvos = ExposicionQuimicoPolvos.TiempoExposicionAgente.split("-");
    var ExposicionQuimicoPolvosChecked = (ExposicionQuimicoPolvos.ExposicionAgente == true) ? 0 : 1;
    $("input[name='Polvos']")[ExposicionQuimicoPolvosChecked].checked = true;
    document.getElementById('PolvosAnios').value = splitExposicionQuimicoPolvos[0];
    document.getElementById('PolvosHora').value = splitExposicionQuimicoPolvos[1];
    document.getElementById('PolvosEpp').checked = ExposicionQuimicoPolvos.UsoEpp;
    document.getElementById('PolvosVigMe').checked = ExposicionQuimicoPolvos.VigilanciaMedica;

    var splitExposicionQuimicoLiquidos = ExposicionQuimicoLiquidos.TiempoExposicionAgente.split("-");
    var ExposicionQuimicoLiquidosChecked = (ExposicionQuimicoLiquidos.ExposicionAgente == true) ? 0 : 1;
    $("input[name='Liquidos']")[ExposicionQuimicoLiquidosChecked].checked = true;
    document.getElementById('LiquidosAnios').value = splitExposicionQuimicoLiquidos[0];
    document.getElementById('LiquidosHora').value = splitExposicionQuimicoLiquidos[1];
    document.getElementById('LiquidosEpp').checked = ExposicionQuimicoLiquidos.UsoEpp;
    document.getElementById('LiquidosVigMe').checked = ExposicionQuimicoLiquidos.VigilanciaMedica;

    var splitExposicionQuimicoGases = ExposicionQuimicoGases.TiempoExposicionAgente.split("-");
    var ExposicionQuimicoGasesChecked = (ExposicionQuimicoGases.ExposicionAgente == true) ? 0 : 1;
    $("input[name='Gasesyvapores']")[ExposicionQuimicoGasesChecked].checked = true;
    document.getElementById('GasesyvaporesAnios').value = splitExposicionQuimicoGases[0];
    document.getElementById('GasesyvaporesHora').value = splitExposicionQuimicoGases[1];
    document.getElementById('GasesyvaporesEpp').checked = ExposicionQuimicoGases.UsoEpp;
    document.getElementById('GasesyvaporesVigMe').checked = ExposicionQuimicoGases.VigilanciaMedica;

    var splitExposicionesQuimicoContacto = ExposicionesQuimicoContacto.TiempoExposicionAgente.split("-");
    var ExposicionesQuimicoContactoChecked = (ExposicionesQuimicoContacto.ExposicionAgente == true) ? 0 : 1;
    $("input[name='Contactoconproductoquimico']")[ExposicionesQuimicoContactoChecked].checked = true;
    document.getElementById('ContactoconproductoquimicoAnios').value = splitExposicionesQuimicoContacto[0];
    document.getElementById('ContactoconproductoquimicoHora').value = splitExposicionesQuimicoContacto[1];
    document.getElementById('ContactoconproductoquimicoEpp').checked = ExposicionesQuimicoContacto.UsoEpp;
    document.getElementById('ContactoconproductoquimicoVigMe').checked = ExposicionesQuimicoContacto.VigilanciaMedica;

    //Biologicos
    var ExposicionBiologicosMicroorganismos = exposicionAgente[11];
    var ExposicionBiologicosFluidos = exposicionAgente[12];
    var splitExposicionBiologicosMicroorganismos = ExposicionBiologicosMicroorganismos.TiempoExposicionAgente.split("-");
    var ExposicionBiologicosMicroorganismosChecked = (ExposicionBiologicosMicroorganismos.ExposicionAgente == true) ? 0 : 1;

    $("input[name='Microorganismospatogenos']")[ExposicionBiologicosMicroorganismosChecked].checked = true;
    document.getElementById('MicroorganismospatogenosAnios').value = splitExposicionBiologicosMicroorganismos[0];
    document.getElementById('MicroorganismospatogenosHora').value = splitExposicionBiologicosMicroorganismos[1];
    document.getElementById('MicroorganismospatogenosEpp').checked = ExposicionBiologicosMicroorganismos.UsoEpp;
    document.getElementById('MicroorganismospatogenosVigMe').checked = ExposicionBiologicosMicroorganismos.VigilanciaMedica;

    var splitExposicionBiologicosFluidos = ExposicionBiologicosFluidos.TiempoExposicionAgente.split("-");
    var ExposicionBiologicosFluidosChecked = (ExposicionBiologicosFluidos.ExposicionAgente == true) ? 0 : 1;
    $("input[name='Fluidoscorporales']")[ExposicionBiologicosFluidosChecked].checked = true;
    document.getElementById('FluidoscorporalesAnios').value = splitExposicionBiologicosFluidos[0];
    document.getElementById('FluidoscorporalesHora').value = splitExposicionBiologicosFluidos[1];
    document.getElementById('FluidoscorporalesEpp').checked = ExposicionBiologicosFluidos.UsoEpp;
    document.getElementById('FluidoscorporalesVigMe').checked = ExposicionBiologicosFluidos.VigilanciaMedica;

    //Ergonómicos
    var ExposicionErgonomicosSentado = exposicionAgente[13];
    var ExposicionErgonomicosDepie = exposicionAgente[14]
    var ExposicionErgonomicosMovimientos = exposicionAgente[15];
    var ExposicionErgonomicosPosiciones = exposicionAgente[16];
    var ExposicionErgonomicosLevantamiento = exposicionAgente[17];
    var splitExposicionErgonomicosSentado = ExposicionErgonomicosSentado.TiempoExposicionAgente.split("-");
    var ExposicionErgonomicosSentadoChecked = (ExposicionErgonomicosSentado.ExposicionAgente == true) ? 0 : 1;
    $("input[name='Sentadotiempoprolongado']")[ExposicionErgonomicosSentadoChecked].checked = true;
    document.getElementById('SentadotiempoprolongadoAnios').value = splitExposicionErgonomicosSentado[0];
    document.getElementById('SentadotiempoprolongadoHora').value = splitExposicionErgonomicosSentado[1];
    document.getElementById('SentadotiempoprolongadoEpp').checked = ExposicionErgonomicosSentado.UsoEpp;
    document.getElementById('SentadotiempoprolongadoVigMe').checked = ExposicionErgonomicosSentado.VigilanciaMedica;

    var splitExposicionErgonomicosDepie = ExposicionErgonomicosDepie.TiempoExposicionAgente.split("-");
    var ExposicionErgonomicosDepieChecked = (ExposicionErgonomicosDepie.ExposicionAgente == true) ? 0 : 1;
    $("input[name='Depietiempoprolongado']")[ExposicionErgonomicosDepieChecked].checked = true;
    document.getElementById('DepietiempoprolongadoAnios').value = splitExposicionErgonomicosDepie[0];
    document.getElementById('DepietiempoprolongadoHora').value = splitExposicionErgonomicosDepie[1];
    document.getElementById('DepietiempoprolongadoEpp').checked = ExposicionErgonomicosDepie.UsoEpp;
    document.getElementById('DepietiempoprolongadoVigMe').checked = ExposicionErgonomicosDepie.VigilanciaMedica;

    var splitExposicionErgonomicosMovimientos = ExposicionErgonomicosMovimientos.TiempoExposicionAgente.split("-");
    var ExposicionErgonomicosMovimientosChecked = (ExposicionErgonomicosMovimientos.ExposicionAgente == true) ? 0 : 1;
    $("input[name='Movimientosrepetitivos']")[ExposicionErgonomicosMovimientosChecked].checked = true;
    document.getElementById('MovimientosrepetitivosAnios').value = splitExposicionErgonomicosMovimientos[0];
    document.getElementById('MovimientosrepetitivosHora').value = splitExposicionErgonomicosMovimientos[1];
    document.getElementById('MovimientosrepetitivosEpp').checked = ExposicionErgonomicosMovimientos.UsoEpp;
    document.getElementById('MovimientosrepetitivosVigMe').checked = ExposicionErgonomicosMovimientos.VigilanciaMedica;

    var splitExposicionErgonomicosPosiciones = ExposicionErgonomicosPosiciones.TiempoExposicionAgente.split("-");
    var ExposicionErgonomicosPosicionesChecked = (ExposicionErgonomicosPosiciones.ExposicionAgente == true) ? 0 : 1;
    $("input[name='Posicionesforzadas']")[ExposicionErgonomicosPosicionesChecked].checked = true;
    document.getElementById('PosicionesforzadasAnios').value = splitExposicionErgonomicosPosiciones[0];
    document.getElementById('PosicionesforzadasHora').value = splitExposicionErgonomicosPosiciones[1];
    document.getElementById('PosicionesforzadasEpp').checked = ExposicionErgonomicosPosiciones.UsoEpp;
    document.getElementById('PosicionesforzadasVigMe').checked = ExposicionErgonomicosPosiciones.VigilanciaMedica;

    var splitExposicionErgonomicosLevantamiento = ExposicionErgonomicosLevantamiento.TiempoExposicionAgente.split("-");
    var ExposicionErgonomicosLevantamientoChecked = (ExposicionErgonomicosLevantamiento.ExposicionAgente == true) ? 0 : 1;
    $("input[name='Levantamientodecargas']")[ExposicionErgonomicosLevantamientoChecked].checked = true;
    document.getElementById('LevantamientodecargasAnios').value = splitExposicionErgonomicosLevantamiento[0];
    document.getElementById('LevantamientodecargasHora').value = splitExposicionErgonomicosLevantamiento[1]
    document.getElementById('LevantamientodecargasEpp').checked = ExposicionErgonomicosLevantamiento.UsoEpp;
    document.getElementById('LevantamientodecargasVigMe').checked = ExposicionErgonomicosLevantamiento.VigilanciaMedica;

    //Psicosociales
    var ExposicionPsicosocialesSobrecarga = exposicionAgente[18];
    var ExposicionPsicosocialesTurnos = exposicionAgente[19];

    var splitExposicionPsicosocialesSobrecarga = ExposicionPsicosocialesSobrecarga.TiempoExposicionAgente.split("-");
    var ExposicionPsicosocialesSobrecargaChecked = (ExposicionPsicosocialesSobrecarga.ExposicionAgente == true) ? 0 : 1;
    $("input[name='Sobrecargalaboral']")[ExposicionPsicosocialesSobrecargaChecked].checked = true;
    document.getElementById('SobrecargalaboralAnios').value = splitExposicionPsicosocialesSobrecarga[0];
    document.getElementById('SobrecargalaboralHora').value = splitExposicionPsicosocialesSobrecarga[1];
    document.getElementById('SobrecargalaboralEpp').checked = ExposicionPsicosocialesSobrecarga.UsoEpp;
    document.getElementById('SobrecargalaboralVigMe').checked = ExposicionPsicosocialesSobrecarga.VigilanciaMedica;

    var splitExposicionPsicosocialesTurnos = ExposicionPsicosocialesTurnos.TiempoExposicionAgente.split("-");
    var ExposicionPsicosocialesTurnosChecked = (ExposicionPsicosocialesTurnos.ExposicionAgente == true) ? 0 : 1;
    $("input[name='Turnos']")[ExposicionPsicosocialesTurnosChecked].checked = true;
    document.getElementById('TurnosAnios').value = splitExposicionPsicosocialesTurnos[0];
    document.getElementById('TurnosHora').value = splitExposicionPsicosocialesTurnos[1];
    document.getElementById('TurnosEpp').checked = ExposicionPsicosocialesTurnos.UsoEpp;
    document.getElementById('TurnosVigMe').checked = ExposicionPsicosocialesTurnos.VigilanciaMedica;

    //Mecánicos
    var ExposicionMecanicosCaidas = exposicionAgente[20];
    var ExposicionMecanicosHerramienta = exposicionAgente[21];
    var ExposicionMecanicosMaquinas = exposicionAgente[22];
    var ExposicionMecanicosProyecciones = exposicionAgente[23];

    var splitExposicionMecanicosCaidas = ExposicionMecanicosCaidas.TiempoExposicionAgente.split("-");
    var ExposicionMecanicosCaidasChecked = (ExposicionMecanicosCaidas.ExposicionAgente == true) ? 0 : 1;
    $("input[name='Caidas']")[ExposicionMecanicosCaidasChecked].checked = true;
    document.getElementById('CaidasAnios').value = splitExposicionMecanicosCaidas[0];
    document.getElementById('CaidasHora').value = splitExposicionMecanicosCaidas[1];
    document.getElementById('CaidasEpp').checked = ExposicionMecanicosCaidas.UsoEpp;
    document.getElementById('CaidasVigMe').checked = ExposicionMecanicosCaidas.VigilanciaMedica;

    var splitExposicionMecanicosHerramienta = ExposicionMecanicosHerramienta.TiempoExposicionAgente.split("-");
    var ExposicionMecanicosHerramientaChecked = (ExposicionMecanicosHerramienta.ExposicionAgente == true) ? 0 : 1;
    $("input[name='Herramientamanual']")[ExposicionMecanicosHerramientaChecked].checked = true;
    document.getElementById('HerramientamanualAnios').value = splitExposicionMecanicosHerramienta[0];
    document.getElementById('HerramientamanualHora').value = splitExposicionMecanicosHerramienta[1];
    document.getElementById('HerramientamanualEpp').checked = ExposicionMecanicosHerramienta.UsoEpp;
    document.getElementById('HerramientamanualVigMe').checked = ExposicionMecanicosHerramienta.VigilanciaMedica;

    var splitExposicionMecanicosMaquinas = ExposicionMecanicosMaquinas.TiempoExposicionAgente.split("-");
    var ExposicionMecanicosMaquinasChecked = (ExposicionMecanicosMaquinas.ExposicionAgente == true) ? 0 : 1;
    $("input[name='Maquinas']")[ExposicionMecanicosMaquinasChecked].checked = true;
    document.getElementById('MaquinasAnios').value = splitExposicionMecanicosMaquinas[0];
    document.getElementById('MaquinasHora').value = splitExposicionMecanicosMaquinas[1];
    document.getElementById('MaquinasEpp').checked = ExposicionMecanicosMaquinas.UsoEpp;
    document.getElementById('MaquinasVigMe').checked = ExposicionMecanicosMaquinas.VigilanciaMedica;

    var splitExposicionMecanicosProyecciones = ExposicionMecanicosProyecciones.TiempoExposicionAgente.split("-");
    var ExposicionMecanicosProyeccionesChecked = (ExposicionMecanicosProyecciones.ExposicionAgente == true) ? 0 : 1;
    $("input[name='Proyecciones']")[ExposicionMecanicosProyeccionesChecked].checked = true;
    document.getElementById('ProyeccionesAnios').value = splitExposicionMecanicosProyecciones[0];
    document.getElementById('ProyeccionesHora').value = splitExposicionMecanicosProyecciones[1];
    document.getElementById('ProyeccionesEpp').checked = ExposicionMecanicosProyecciones.UsoEpp;
    document.getElementById('ProyeccionesVigMe').checked = ExposicionMecanicosProyecciones.VigilanciaMedica;

    //Historia familiar (3)
    var historiaFamiliar = data.d[4];
    var AntecedentesCardiovasculares = historiaFamiliar[0];
    var AntecedentesDiabetes = historiaFamiliar[1];
    var AntecedentesInmunologicos = historiaFamiliar[2];
    var AntecedentesEpilepticos = historiaFamiliar[3];
    var AntecedentesOncologicos = historiaFamiliar[4];
    var AntecedentesNeurologicos = historiaFamiliar[5];
    var AntecedentesMalformaciones = historiaFamiliar[6];
    var AntecedentesEndocrino = historiaFamiliar[7];
    var AntecedentesOtros = historiaFamiliar[8];

    document.getElementById('CardiovascularesAbuelo').checked = AntecedentesCardiovasculares.Abuelos;
    document.getElementById('CardiovascularesPadre').checked = AntecedentesCardiovasculares.Padres;
    document.getElementById('CardiovascularesHermano').checked = AntecedentesCardiovasculares.Hermanos;
    document.getElementById('CardiovascularesHijo').checked = AntecedentesCardiovasculares.Hijos;
    document.getElementById('CardiovascularesOtros').value = AntecedentesCardiovasculares.Otros;
    document.getElementById('CardiovascularesComentario').value = AntecedentesCardiovasculares.Comentarios;

    document.getElementById('Diabetestipo1o2Abuelo').checked = AntecedentesDiabetes.Abuelos;
    document.getElementById('Diabetestipo1o2Padre').checked = AntecedentesDiabetes.Padres;
    document.getElementById('Diabetestipo1o2Hermano').checked = AntecedentesDiabetes.Hermanos;
    document.getElementById('Diabetestipo1o2Hijo').checked = AntecedentesDiabetes.Hijos;
    document.getElementById('Diabetestipo1o2Otros').value = AntecedentesDiabetes.Otros;
    document.getElementById('Diabetestipo1o2Comentario').value = AntecedentesDiabetes.Comentarios;

    document.getElementById('InmunologicosAbuelo').checked = AntecedentesInmunologicos.Abuelos;
    document.getElementById('InmunologicosPadre').checked = AntecedentesInmunologicos.Padres;
    document.getElementById('InmunologicosHermano').checked = AntecedentesInmunologicos.Hermanos;
    document.getElementById('InmunologicosHijo').checked = AntecedentesInmunologicos.Hijos;
    document.getElementById('InmunologicosOtros').value = AntecedentesInmunologicos.Otros;
    document.getElementById('InmunologicosComentario').value = AntecedentesInmunologicos.Comentarios;

    document.getElementById('EpilepticosAbuelo').checked = AntecedentesEpilepticos.Abuelos;
    document.getElementById('EpilepticosPadre').checked = AntecedentesEpilepticos.Padres;
    document.getElementById('EpilepticosHermano').checked = AntecedentesEpilepticos.Hermanos;
    document.getElementById('EpilepticosHijo').checked = AntecedentesEpilepticos.Hijos;
    document.getElementById('EpilepticosOtros').value = AntecedentesEpilepticos.Otros;
    document.getElementById('EpilepticosComentario').value = AntecedentesEpilepticos.Comentarios;

    document.getElementById('OncologicosAbuelo').checked = AntecedentesOncologicos.Abuelos;
    document.getElementById('OncologicosPadre').checked = AntecedentesOncologicos.Padres;
    document.getElementById('OncologicosHermano').checked = AntecedentesOncologicos.Hermanos;
    document.getElementById('OncologicosHijo').checked = AntecedentesOncologicos.Hijos;
    document.getElementById('OncologicosOtros').value = AntecedentesOncologicos.Otros;
    document.getElementById('OncologicosComentario').value = AntecedentesOncologicos.Comentarios;

    document.getElementById('NeurologicosPsiquiatricosAbuelo').checked = AntecedentesNeurologicos.Abuelos;
    document.getElementById('NeurologicosPsiquiatricosPadre').checked = AntecedentesNeurologicos.Padres;
    document.getElementById('NeurologicosPsiquiatricosHermano').checked = AntecedentesNeurologicos.Hermanos;
    document.getElementById('NeurologicosPsiquiatricosHijo').checked = AntecedentesNeurologicos.Hijos;
    document.getElementById('NeurologicosPsiquiatricosOtros').value = AntecedentesNeurologicos.Otros;
    document.getElementById('NeurologicosPsiquiatricosComentario').value = AntecedentesNeurologicos.Comentarios;

    document.getElementById('MalformacionescongenitasAbuelo').checked = AntecedentesMalformaciones.Abuelos;
    document.getElementById('MalformacionescongenitasPadre').checked = AntecedentesMalformaciones.Padres;
    document.getElementById('MalformacionescongenitasHermano').checked = AntecedentesMalformaciones.Hermanos;
    document.getElementById('MalformacionescongenitasHijo').checked = AntecedentesMalformaciones.Hijos;
    document.getElementById('MalformacionescongenitasOtros').value = AntecedentesMalformaciones.Otros;
    document.getElementById('MalformacionescongenitasComentario').value = AntecedentesMalformaciones.Comentarios;

    document.getElementById('EndocrinoAbuelo').checked = AntecedentesEndocrino.Abuelos;
    document.getElementById('EndocrinoPadre').checked = AntecedentesEndocrino.Padres;
    document.getElementById('EndocrinoHermano').checked = AntecedentesEndocrino.Hermanos;
    document.getElementById('EndocrinoHijo').checked = AntecedentesEndocrino.Hijos;
    document.getElementById('EndocrinoOtros').value = AntecedentesEndocrino.Otros;
    document.getElementById('EndocrinoComentario').value = AntecedentesEndocrino.Comentarios;

    document.getElementById('OtrosAbuelo').checked = AntecedentesOtros.Abuelos;
    document.getElementById('OtrosPadre').checked = AntecedentesOtros.Padres;
    document.getElementById('OtrosHermano').checked = AntecedentesOtros.Hermanos;
    document.getElementById('OtrosHijo').checked = AntecedentesOtros.Hijos;
    document.getElementById('OtrosOtros').value = AntecedentesOtros.Otros;
    document.getElementById('OtrosComentario').value = AntecedentesOtros.Comentarios;

    //Historia Personal (4)
    //1.-Antecedentes Personales
    var historiaPersonalAntecedentes = data.d[5];
    var AntecedentesPersonalesDiabetes = historiaPersonalAntecedentes[0];
    var AntecedentesPersonalesCardiovasculares = historiaPersonalAntecedentes[1];
    var AntecedentesPersonalesRenales = historiaPersonalAntecedentes[2];
    var AntecedentesPersonalesNeurologicos = historiaPersonalAntecedentes[3];
    var AntecedentesPersonalesOncologicos = historiaPersonalAntecedentes[4];
    var AntecedentesPersonalesRespiratorios = historiaPersonalAntecedentes[5];
    var AntecedentesPersonalesTraumaticos = historiaPersonalAntecedentes[6];
    var AntecedentesPersonalesQuirurgicos = historiaPersonalAntecedentes[7];
    var AntecedentesPersonalesEpilepticos = historiaPersonalAntecedentes[8];
    var AntecedentesPersonalesLumbalgias = historiaPersonalAntecedentes[9];
    var AntecedentesPersonalesAlergicos = historiaPersonalAntecedentes[10];
    var AntecedentesPersonalesOtros = historiaPersonalAntecedentes[11];
    var AntecedentesPersonalesHipertensos = historiaPersonalAntecedentes[12];
    
    $("input[name='NameHpDiabeticos']")[AntecedentesPersonalesDiabetes.PadecioAntecedentesPersonalesPatologicos].checked = true;
    document.getElementById('IdDiabeticoComentarios').value = AntecedentesPersonalesDiabetes.Comentarios;

    $("input[name='NameHpCardiovascular']")[AntecedentesPersonalesCardiovasculares.PadecioAntecedentesPersonalesPatologicos].checked = true;
    document.getElementById('IdCardiovascularesComentarios').value = AntecedentesPersonalesCardiovasculares.Comentarios;

    $("input[name='NameHpRenales']")[AntecedentesPersonalesRenales.PadecioAntecedentesPersonalesPatologicos].checked = true;
    document.getElementById('IdRenalesComentarios').value = AntecedentesPersonalesRenales.Comentarios;

    $("input[name='NameHpNeurologicos']")[AntecedentesPersonalesNeurologicos.PadecioAntecedentesPersonalesPatologicos].checked = true;
    document.getElementById('IdNeurologicosComentarios').value = AntecedentesPersonalesNeurologicos.Comentarios;

    $("input[name='NameHpOncologicos']")[AntecedentesPersonalesOncologicos.PadecioAntecedentesPersonalesPatologicos].checked = true;
    document.getElementById('IdOncologicosComentarios').value = AntecedentesPersonalesOncologicos.Comentarios;

    $("input[name='NameHpRespiratorios']")[AntecedentesPersonalesRespiratorios.PadecioAntecedentesPersonalesPatologicos].checked = true;
    document.getElementById('IdRespiratoriosComentarios').value = AntecedentesPersonalesRespiratorios.Comentarios;

    $("input[name='NameHpHipertensos']")[AntecedentesPersonalesHipertensos.PadecioAntecedentesPersonalesPatologicos].checked = true;
    document.getElementById('IdHipertensosComentarios').value = AntecedentesPersonalesHipertensos.Comentarios;

    $("input[name='NameHpTraumaticos']")[AntecedentesPersonalesTraumaticos.PadecioAntecedentesPersonalesPatologicos].checked = true;
    document.getElementById('IdTraumaticosComentarios').value = AntecedentesPersonalesTraumaticos.Comentarios;

    $("input[name='NameHpQuirurgicos']")[AntecedentesPersonalesQuirurgicos.PadecioAntecedentesPersonalesPatologicos].checked = true;
    document.getElementById('IdQuirurgicosComentarios').value = AntecedentesPersonalesQuirurgicos.Comentarios;

    $("input[name='NameHpEpilepticos']")[AntecedentesPersonalesEpilepticos.PadecioAntecedentesPersonalesPatologicos].checked = true;
    document.getElementById('IdEpilepticosComentarios').value = AntecedentesPersonalesEpilepticos.Comentarios;

    $("input[name='NameHpLumbalgias']")[AntecedentesPersonalesLumbalgias.PadecioAntecedentesPersonalesPatologicos].checked = true;
    document.getElementById('IdLumbalgiasComentarios').value = AntecedentesPersonalesLumbalgias.Comentarios;

    $("input[name='NameHpAlergicos']")[AntecedentesPersonalesAlergicos.PadecioAntecedentesPersonalesPatologicos].checked = true;
    document.getElementById('IdAlergicosComentarios').value = AntecedentesPersonalesAlergicos.Comentarios;

    $("input[name='NameHpOtros']")[AntecedentesPersonalesOtros.PadecioAntecedentesPersonalesPatologicos].checked = true;
    document.getElementById('IdOtrosComentarios').value = AntecedentesPersonalesOtros.Comentarios;

    //2.-Datos clinicos
    var historiaPersonalDatosClinicos = data.d[6];
    document.getElementById('ddlGrupoSanguineo').value = historiaPersonalDatosClinicos.GrupoSanguineo;
    $("input[name='NameTransfusiones']")[historiaPersonalDatosClinicos.Transfusiones].checked = true;

    var historiaPersonalDatosClinicos1 = data.d[7];
    $("input[name='NameMedicamento']")[historiaPersonalDatosClinicos1.PadeceLesion].checked = true;
    document.getElementById('IdMedicamentoCual').value = historiaPersonalDatosClinicos1.DescripcionLesion;

    var historiaPersonalDatosClinicos2 = data.d[8];
    $("input[name='NameTabaquismo']")[historiaPersonalDatosClinicos2.Fuma].checked = true;
    document.getElementById('IdNumeroCigarros').value = historiaPersonalDatosClinicos2.NumeroCigarrosDia;
    document.getElementById('IdAniosHabitoCigarros').value = historiaPersonalDatosClinicos2.AniosHabito;
    document.getElementById('IdIndiceTabaquismo').value = historiaPersonalDatosClinicos2.IndiceTabaquico;
    document.getElementById('ddlExFumador').value = historiaPersonalDatosClinicos2.CatTabaquismoExfumador.IdCatTabaquismoExfumador;

    var historiaPersonalDatosClinicos3 = data.d[9];
    $("input[name='NameAlcoholismo']")[historiaPersonalDatosClinicos3.ConsumeBebidasAlcoholicas].checked = true;
    document.getElementById('ddlAlcoholismoCopa').value = historiaPersonalDatosClinicos3.Frecuencia;

    var historiaPersonalDatosClinicos4 = data.d[10];
    $("input[name='NameDroga']")[historiaPersonalDatosClinicos4.ConsumaDrogasFarmacos].checked = true;
    document.getElementById('IdDrogaTipo').value = historiaPersonalDatosClinicos4.TipoDrogasFarmacos;
    document.getElementById('IdDrogaTiempo').value = historiaPersonalDatosClinicos4.TiempoDrogasFarmacos;

    var historiaPersonalDatosClinicos5 = data.d[11];
    $("input[name='NameLesiones']")[historiaPersonalDatosClinicos5.PadeceLesiones].checked = true;

    var historiaPersonalDatosClinicos6 = data.d[12];
    document.getElementById('IdLesionesDeporte').checked = historiaPersonalDatosClinicos6.Deporte;
    document.getElementById('IdLesionesHogar').checked = historiaPersonalDatosClinicos6.Hogar;
    document.getElementById('IdLesionesTrabajo').checked = historiaPersonalDatosClinicos6.Trabajo;
    document.getElementById('IdLesionesViaPublica').checked = historiaPersonalDatosClinicos6.Viapublica;
    document.getElementById('IdLesionesSecuelas').value = historiaPersonalDatosClinicos5.Secuelas;

    var historiaPersonalDatosClinicos7 = data.d[13];
    $("input[name='NameEjercicio']")[historiaPersonalDatosClinicos7.RealizaEjercicio].checked = true;
    document.getElementById('IdEjercicioCual').value = historiaPersonalDatosClinicos7.Cual;
    document.getElementById('IdEjercicioFrecuencia').value = historiaPersonalDatosClinicos7.Frecuencia;

    document.getElementById('IdEjercicioObservaciones').value = historiaPersonalDatosClinicos5.Observaciones;

    //3.-Gineobstetricos
    var historiaPersonalGinecoObstetrico = data.d[14];
    document.getElementById('IdMenarcaGinecoObsteticros').value = historiaPersonalGinecoObstetrico.Menarquia;
    document.getElementById('IdRitmoEspecifiqueGinecoObsteticros').value = historiaPersonalGinecoObstetrico.Ritmo;
    document.getElementById('IdDismenorreaGinecoObsteticros').value = historiaPersonalGinecoObstetrico.Dismenorrea;
    document.getElementById('IdIncapacidadesGinecoObsteticros').value = historiaPersonalGinecoObstetrico.Incapacitante;
    document.getElementById('IdDiasGinecoObsteticros').value = historiaPersonalGinecoObstetrico.Dias;
    document.getElementById('IdFurGinecoObsteticros').value = historiaPersonalGinecoObstetrico.FUR;
    document.getElementById('IdGestasGinecoObsteticros').value = historiaPersonalGinecoObstetrico.Gestas;
    document.getElementById('IdPartosGinecoObsteticros').value = historiaPersonalGinecoObstetrico.Partos;
    document.getElementById('IdCesareasGinecoObsteticros').value = historiaPersonalGinecoObstetrico.Cesareas;
    document.getElementById('IdAbortosGinecoObsteticros').value = historiaPersonalGinecoObstetrico.Abortos;
    document.getElementById('IdPlanificacionFamiliarGinecoObsteticros').value = historiaPersonalGinecoObstetrico.Observaciones;

    //Incapacidades (5)
    //1.-Riesgo de trabajo
    var incapacidadRiesgo = data.d[15];
    var incapacidadRiesgoDetalle = data.d[16];
    var countx = 1;
    var x = 0;
    for (x = 0; x < incapacidadRiesgo.length; x++) {


        if (x > 0) {
            datos_fields_add();

            //var siRiesgo = document.getElementById("siRiesgo" + room);
            //if (siRiesgo.checked) {
            //    disableIncapacidades("rt", false, x + 1, false);
            //} else {
            //    disableIncapacidades("rt", true, x + 1, false);
            //}          
        }
        disableIncapacidades("rt", false, countx, false);
        countx = countx + 1;
    }

    var countIx = 0;
    for (var ix = 0; ix < incapacidadRiesgo.length; ix++) {
        countIx = countIx + 1;
        if (document.getElementById('diagnosticoRiesgo' + countIx) != null) {
            var riesgo = incapacidadRiesgoDetalle[ix];
            var valorCheckRi = incapacidadRiesgo[ix].PadeceIncapacidad;
            $("input[name='tipoRiesgoSino" + countIx + "']")[valorCheckRi].checked = true;
            document.getElementById('diagnosticoRiesgo' + countIx).value = riesgo.Diagnostico;
            document.getElementById('IppRiesgo' + countIx).value = riesgo.IPP_IPT_Invalidez;
            document.getElementById('anoRiesgo' + countIx).value = riesgo.Año;
            document.getElementById('duracionRiesgo' + countIx).value = riesgo.Duracion;
            document.getElementById('descripcionRiesgo' + countIx).value = riesgo.DescEvolucion;
        } else {
            ix = ix - 1;
        }
    }

    var incapacidadEnfermedad = data.d[17];
    var incapacidadEnfermedadDetalle = data.d[18];
    //2.-Enfermedad general
    var y = 0;
    var county = 1;
    for (y = 0; y < incapacidadEnfermedad.length; y++) {

        if (y > 0) {
            enfermedad_fields_add();

            //var siEnfermedad = document.getElementById("siEnfermedad" + y + 1);
            //if (siEnfermedad.checked) {
            //    disableIncapacidades("eg", false, y + 1, false);
            //} else {
            //    disableIncapacidades("eg", true, y + 1, false);
            //}
        }
        disableIncapacidades("eg", false, county, false);
        county = county + 1;
    }

    var countIy = 0;
    for (var iy = 0; iy < incapacidadEnfermedad.length; iy++) {
        countIy = countIy + 1;
        if (document.getElementById('diagnosticoEnfermedad' + countIy) != null) {
            var enfermedad = incapacidadEnfermedadDetalle[iy];
            var valorCheckEn = incapacidadEnfermedad[iy].PadeceIncapacidad;
            $("input[name='tipoEnfermedadSino" + countIy + "']")[valorCheckEn].checked = true;
            document.getElementById('diagnosticoEnfermedad' + countIy).value = enfermedad.Diagnostico;
            document.getElementById('InvalidezEnfermedad' + countIy).value = enfermedad.IPP_IPT_Invalidez;
            document.getElementById('anoEnfermedad' + countIy).value = enfermedad.Año;
            document.getElementById('duracionEnfermedad' + countIy).value = enfermedad.Duracion;
            document.getElementById('descripcionEnfermedad' + countIy).value = enfermedad.DescEvolucion;
        } else {
            iy = iy - 1;
        }
    }


    //Signos y sintomas (6)
    var signosSintoma = data.d[19];

    var signosSintomasRespiratorio = signosSintoma[0];
    var signosSintomasDigestivo = signosSintoma[1];
    var signosSintomasCardiovascular = signosSintoma[2];
    var signosSintomasGenitourinario = signosSintoma[3];
    var signosSintomasEndocrino = signosSintoma[4];
    var signosSintomasHematopoyetico = signosSintoma[5];
    var signosSintomasPiel = signosSintoma[6];
    var signosSintomasMusculoesqueletico = signosSintoma[7];
    var signosSintomasNervioso = signosSintoma[8];
    var signosSintomasOrganos = signosSintoma[9];
    var signosSintomasEsfera = signosSintoma[10];
    var signosSintomasGenerales = signosSintoma[11];

    document.getElementById('RespiratorioSignoSintoma').value = signosSintomasRespiratorio.SignoSintoma;
    document.getElementById('RespiratorioTiempoEvolucion').value = signosSintomasRespiratorio.TiempoEvolucion;
    document.getElementById('RespiratorioObservacionesSignoSintoma').value = signosSintomasRespiratorio.Observaciones;

    document.getElementById('DigestivoSignoSintoma').value = signosSintomasDigestivo.SignoSintoma;
    document.getElementById('DigestivoTiempoEvolucion').value = signosSintomasDigestivo.TiempoEvolucion;
    document.getElementById('DigestivoObservacionesSignoSintoma').value = signosSintomasDigestivo.Observaciones;

    document.getElementById('CardiovascularSignoSintoma').value = signosSintomasCardiovascular.SignoSintoma;
    document.getElementById('CardiovascularTiempoEvolucion').value = signosSintomasCardiovascular.TiempoEvolucion;
    document.getElementById('CardiovascularObservacionesSignoSintoma').value = signosSintomasCardiovascular.Observaciones;

    document.getElementById('GenitourinarioSignoSintoma').value = signosSintomasGenitourinario.SignoSintoma;
    document.getElementById('GenitourinarioTiempoEvolucion').value = signosSintomasGenitourinario.TiempoEvolucion;
    document.getElementById('GenitourinarioObservacionesSignoSintoma').value = signosSintomasGenitourinario.Observaciones;

    document.getElementById('EndocrinoSignoSintoma').value = signosSintomasEndocrino.SignoSintoma;
    document.getElementById('EndocrinoTiempoEvolucion').value = signosSintomasEndocrino.TiempoEvolucion;
    document.getElementById('EndocrinoObservacionesSignoSintoma').value = signosSintomasEndocrino.Observaciones;

    document.getElementById('HematopoyeticoylinfaticoTiempoEvolucion').value = signosSintomasHematopoyetico.SignoSintoma;
    document.getElementById('HematopoyeticoylinfaticoObservacionesSignoSintoma').value = signosSintomasHematopoyetico.TiempoEvolucion;
    document.getElementById('HematopoyeticoylinfaticoSignoSintoma').value = signosSintomasHematopoyetico.Observaciones;

    document.getElementById('PielyanexosSignoSintoma').value = signosSintomasPiel.SignoSintoma;
    document.getElementById('PielyanexosTiempoEvolucion').value = signosSintomasPiel.TiempoEvolucion;
    document.getElementById('PielyanexosObservacionesSignoSintoma').value = signosSintomasPiel.Observaciones;

    document.getElementById('MusculoesqueleticoSignoSintoma').value = signosSintomasMusculoesqueletico.SignoSintoma;
    document.getElementById('MusculoesqueleticoTiempoEvolucion').value = signosSintomasMusculoesqueletico.TiempoEvolucion;
    document.getElementById('MusculoesqueleticoObservacionesSignoSintoma').value = signosSintomasMusculoesqueletico.Observaciones;

    document.getElementById('NerviosoSignoSintoma').value = signosSintomasNervioso.SignoSintoma;
    document.getElementById('NerviosoTiempoEvolucion').value = signosSintomasNervioso.TiempoEvolucion;
    document.getElementById('NerviosoObservacionesSignoSintoma').value = signosSintomasNervioso.Observaciones;

    document.getElementById('OrganosdelossentidosSignoSintoma').value = signosSintomasOrganos.SignoSintoma;
    document.getElementById('OrganosdelossentidosTiempoEvolucion').value = signosSintomasOrganos.TiempoEvolucion;
    document.getElementById('OrganosdelossentidosObservacionesSignoSintoma').value = signosSintomasOrganos.Observaciones;

    document.getElementById('EsferapsiquicaSignoSintoma').value = signosSintomasEsfera.SignoSintoma;
    document.getElementById('EsferapsiquicaTiempoEvolucion').value = signosSintomasEsfera.TiempoEvolucion;
    document.getElementById('EsferapsiquicaObservacionesSignoSintoma').value = signosSintomasEsfera.Observaciones;

    document.getElementById('SintomasgeneralesSignoSintoma').value = signosSintomasGenerales.SignoSintoma;
    document.getElementById('SintomasgeneralesTiempoEvolucion').value = signosSintomasGenerales.TiempoEvolucion;
    document.getElementById('SintomasgeneralesObservacionesSignoSintoma').value = signosSintomasGenerales.Observaciones;


    //Exploracion física (7)

    var ExploracionFisica = data.d[20];
    var ExploracionFisicaCuerpos = data.d[21];
    var ExploracionFisicaOjos = data.d[22];

    var ExploracionFisicaCuerpoCabeza = ExploracionFisicaCuerpos[0];
    var ExploracionFisicaCuerpoTorax = ExploracionFisicaCuerpos[1];
    var ExploracionFisicaCuerpoAbdomen = ExploracionFisicaCuerpos[2];
    var ExploracionFisicaCuerpoExtremidadesSuperiores = ExploracionFisicaCuerpos[3];
    var ExploracionFisicaCuerpoExtremidadesInferiores = ExploracionFisicaCuerpos[4];
    var ExploracionFisicaCuerpoPiel = ExploracionFisicaCuerpos[5];

    var ExploracionFisicaOjoIzquierdo = ExploracionFisicaOjos[1];
    var ExploracionFisicaOjoDerecho = ExploracionFisicaOjos[0];

    document.getElementById('IdPeso').value = ExploracionFisica.Peso;
    document.getElementById('IdTalla').value = ExploracionFisica.Talla;
    document.getElementById('IdImc').value = ExploracionFisica.IMC;
    document.getElementById('IdTA').value = ExploracionFisica.TA;
    document.getElementById('idFC').value = ExploracionFisica.FC;
    document.getElementById('IdFR').value = ExploracionFisica.FR;
    document.getElementById('IdTemperatura').value = ExploracionFisica.Temperatura;
    document.getElementById('IdSao2').value = ExploracionFisica.Sao2;
    document.getElementById('IdEvaluacionIshihara').value = ExploracionFisica.EvaluacionIshihara;


    document.getElementById('CabezaCuelloHallazgos').value = ExploracionFisicaCuerpoCabeza.Hallazgos;
    document.getElementById('CabezaCuelloObservacionesFisico').value = ExploracionFisicaCuerpoCabeza.Observaciones;

    document.getElementById('ToraxHallazgos').value = ExploracionFisicaCuerpoTorax.Hallazgos;
    document.getElementById('ToraxObservacionesFisico').value = ExploracionFisicaCuerpoTorax.Observaciones;

    document.getElementById('AbdomenHallazgos').value = ExploracionFisicaCuerpoAbdomen.Hallazgos;
    document.getElementById('AbdomenObservacionesFisico').value = ExploracionFisicaCuerpoAbdomen.Observaciones;

    document.getElementById('ExtremidadessuperioresHallazgos').value = ExploracionFisicaCuerpoExtremidadesSuperiores.Hallazgos;
    document.getElementById('ExtremidadessuperioresObservacionesFisico').value = ExploracionFisicaCuerpoExtremidadesSuperiores.Observaciones;

    document.getElementById('ExtremidadesinferioresHallazgos').value = ExploracionFisicaCuerpoExtremidadesInferiores.Hallazgos;
    document.getElementById('ExtremidadesinferioresObservacionesFisico').value = ExploracionFisicaCuerpoExtremidadesInferiores.Observaciones;

    document.getElementById('PielyanexosHallazgos').value = ExploracionFisicaCuerpoPiel.Hallazgos;
    document.getElementById('PielyanexosObservacionesFisico').value = ExploracionFisicaCuerpoPiel.Observaciones;



    document.getElementById('OjoderechoSinLentes').value = ExploracionFisicaOjoDerecho.SinLentes;
    document.getElementById('OjoderechoCampoVisual').value = ExploracionFisicaOjoDerecho.CampoVisual;
    document.getElementById('OjoderechoCorreguido').value = ExploracionFisicaOjoDerecho.Corregido;
    document.getElementById('OjoderechoVCromatica').value = ExploracionFisicaOjoDerecho.Vcromatica;

    document.getElementById('OjoizquierdoSinLentes').value = ExploracionFisicaOjoIzquierdo.SinLentes;
    document.getElementById('OjoizquierdoCampoVisual').value = ExploracionFisicaOjoIzquierdo.CampoVisual;
    document.getElementById('OjoizquierdoCorreguido').value = ExploracionFisicaOjoIzquierdo.Corregido;
    document.getElementById('OjoizquierdoVCromatica').value = ExploracionFisicaOjoIzquierdo.Vcromatica;

    //Auxiliares Diganostico (8)
    var Auxiliares = data.d[23];

    var AuxiliaresGabinete1 = Auxiliares[0];
    var AuxiliaresGabinete2 = Auxiliares[1];
    var AuxiliaresGabinete3 = Auxiliares[2];
    var AuxiliaresGabinete4 = Auxiliares[3];
    var AuxiliaresGabinete5 = Auxiliares[4];
    var AuxiliaresLaboratorio1 = Auxiliares[5];
    var AuxiliaresLaboratorio2 = Auxiliares[6];
    var AuxiliaresLaboratorio3 = Auxiliares[7];
    var AuxiliaresLaboratorio4 = Auxiliares[8];

    //1.-Gabinete
    $("input[name='NameGabineteRadiografia']")[AuxiliaresGabinete1.Normal].checked = true;
    document.getElementById('IdGabineteRadiografiaHallazgos').value = AuxiliaresGabinete1.Hallazgos;

    $("input[name='NameGabineteRxAP']")[AuxiliaresGabinete2.Normal].checked = true;
    document.getElementById('IdGabineteRxAPHallazgos').value = AuxiliaresGabinete2.Hallazgos;

    $("input[name='NameGabineteAudiometria']")[AuxiliaresGabinete3.Normal].checked = true;
    document.getElementById('IdGabineteAudiometriaHallazgos').value = AuxiliaresGabinete3.Hallazgos;

    $("input[name='NameGabineteEspirometria']")[AuxiliaresGabinete4.Normal].checked = true;
    document.getElementById('IdGabineteEspirometriaHallazgos').value = AuxiliaresGabinete4.Hallazgos;

    $("input[name='NameGabineteEkg']")[AuxiliaresGabinete5.Normal].checked = true;
    document.getElementById('IdGabineteEkgHallazgos').value = AuxiliaresGabinete5.Hallazgos;

    //2.-Laboratorio
    $("input[name='NameLaboratorioBiometria']")[AuxiliaresLaboratorio1.Normal].checked = true;
    document.getElementById('IdLaboratorioBiometriaHallazgos').value = AuxiliaresLaboratorio1.Hallazgos;

    $("input[name='NameLaboratorioQuimica']")[AuxiliaresLaboratorio2.Normal].checked = true;
    document.getElementById('IdLaboratorioQuimicaHallazgos').value = AuxiliaresLaboratorio2.Hallazgos;

    $("input[name='NameLaboratorioExamen']")[AuxiliaresLaboratorio3.Normal].checked = true;
    document.getElementById('IdLaboratorioExamenHallazgos').value = AuxiliaresLaboratorio3.Hallazgos;

    $("input[name='NameLaboratorioAntidoping']")[AuxiliaresLaboratorio4.Normal].checked = true;
    document.getElementById('IdLaboratorioAntidopingHallazgos').value = AuxiliaresLaboratorio4.Hallazgos;


    //Diagnostico (9)

    var Conclusiones = data.d[24];


    document.getElementById('IdEtiologico').value = Conclusiones.ConclusionEtimologico;
    document.getElementById('ddlResultadoClinico').value = Conclusiones.ConclusionClinico;
    document.getElementById('IdNosologico').value = Conclusiones.ConclusionNosologico;
    document.getElementById('IdOtros').value = Conclusiones.ConclusionOtros;

    //Resultados  (10)

    $("input[name='NameTipoResultado']")[Conclusiones.ResultadosCompatibilidadHistoriaClinica.IdCatResultadosCompatibilidadHistoriaClinica - 1].checked = true;// Conclusiones.CaracteristicasCompatibilidad.IdCatCaracteristicasCompatibilidadHistoriaClinica;
    document.getElementById('ddlCriterioNoCompatibilidad').value = Conclusiones.CaracteristicasCompatibilidad.IdCatCaracteristicasCompatibilidadHistoriaClinica;
    document.getElementById('ddlGradoSalud').value = Conclusiones.GradoSalud.IdCatGradoSalud;
    document.getElementById('ddlSubGradoSalud').value = Conclusiones.GradoSaludPorDiagnostico.IdCatGradoSaludPorDiagnostico;
    document.getElementById('IdPronosticoVida').value = Conclusiones.PronosticoVida;
    document.getElementById('IdPronosticoFuncion').value = Conclusiones.PronosticoFuncion;
    document.getElementById('IdPronosticoTrabajo').value = Conclusiones.PronosticoTrabajo;
    document.getElementById('IdPronosticoComentarios').value = Conclusiones.Comentario;

    //Recomendaciones  (11)

    document.getElementById('IdRecomendacionesUno').value = Conclusiones.EntregaResultados1;
    document.getElementById('IdRecomendacionesDos').value = Conclusiones.EntregaResultados2;
    document.getElementById('IdRecomendacionesTres').value = Conclusiones.EntregaResultados3;
    document.getElementById('IdRecomendacionesCuatro').value = Conclusiones.EntregaResultados4;
    document.getElementById('IdRecomendacionesCinco').value = Conclusiones.EntregaResultados5;

    //Archivos
    var adjuntosGabinete = [];
    var adjuntosLaboratorio = [];
    var adjuntosHC = [];
    var archivos = [];
    var countGabineteArchivos = 1;
    var countLaboratorioArchivos = 1;
    var countHc = 1;

    archivos = data.d[25];

    for (var i = 0; i < archivos.length; i++) {

        if (archivos[i].IdTipoAuxiliares == 1) {
            if (archivos[i].NombreArchivo != "") {

                $("#archivosGabinetePDF").append('<input type="text" id="archivoGabinete' + countGabineteArchivos + '"/>');
                //document.getElementById("archivoGabinete" + countGabineteArchivos).value = archivos[i].Archivo64;
                document.getElementById("archivoGabinete" + countGabineteArchivos).name = archivos[i].NombreArchivo + "." + archivos[i].ExtensionArchivo;
                //adjuntosGabinete[countGabineteArchivos - 1] = archivos[i].Archivo64 + "|" + archivos[i].NombreArchivo + "." + archivos[i].ExtensionArchivo;
                //Ya no se envia en base 64 por lo que se comentan las 2 lineas anteriores
                if ($("#archivoGabinete" + countGabineteArchivos).attr('src') != "") {
                    $("#item" + countGabineteArchivos).addClass("uploadVisible").attr("name", archivos[i].IdAuxiliaresDiagnosticoArchivo);
                    $("#name" + countGabineteArchivos).html(archivos[i].NombreArchivo + "." + archivos[i].ExtensionArchivo);
                    $("#peso" + countGabineteArchivos).html(formatFileSize(parseInt(archivos[i].Tamano)));
                    //se agregan los datos de archivos existentes en arreglo de archivos para controlar el numero de archivos que pueden agregar.
                    archivosGabinete.push($("#name" + countGabineteArchivos).text() + "|" + archivos[i].Tamano + "|" + archivos[i].IdAuxiliaresDiagnosticoArchivo);
                }
                countGabineteArchivos += 1;

            }
            document.getElementById("archivosGabineteHidden").value = '';
            document.getElementById("archivosGabineteHidden").value = adjuntosGabinete.toString();
        } else if (archivos[i].IdTipoAuxiliares == 2) {
            if (archivos[i].NombreArchivo != "") {
                $("#archivosLaboralPDF").append('<input type="text" id="archivoLaboral' + countLaboratorioArchivos + '"/>');
                //document.getElementById("archivoLaboral" + countLaboratorioArchivos).value = archivos[i].Archivo64;
                document.getElementById("archivoLaboral" + countLaboratorioArchivos).name = archivos[i].NombreArchivo + "." + archivos[i].ExtensionArchivo;
                //adjuntosLaboratorio[countLaboratorioArchivos - 1] = archivos[i].Archivo64 + "|" + archivos[i].NombreArchivo + "." + archivos[i].ExtensionArchivo;
                //Ya no se envia en base 64 por lo que se comentan las 2 lineas anteriores
                if ($("#archivoLaboral" + countLaboratorioArchivos).attr('src') != "") {
                    $("#itemLaboral" + countLaboratorioArchivos).addClass("uploadVisible").attr("name", archivos[i].IdAuxiliaresDiagnosticoArchivo);
                    $("#nameLaboral" + countLaboratorioArchivos).html(archivos[i].NombreArchivo + "." + archivos[i].ExtensionArchivo);
                    $("#pesoLaboral" + countLaboratorioArchivos).html(formatFileSize(parseInt(archivos[i].Tamano)));
                    //se agregan los datos de archivos existentes en arreglo de archivos para controlar el numero de archivos que pueden agregar.
                    archivosLaboratorio.push($("#nameLaboral" + countLaboratorioArchivos).text() + "|" + archivos[i].Tamano + "|" + archivos[i].IdAuxiliaresDiagnosticoArchivo);
                }
                countLaboratorioArchivos += 1;
            }
            document.getElementById("archivosLaboratorioHidden").value = '';
            document.getElementById("archivosLaboratorioHidden").value = adjuntosLaboratorio.toString();
        } else if (archivos[i].IdTipoAuxiliares == 3) {
            if (archivos[i].NombreArchivo != "") {
                $("#archivoHistoriaClinicaPDF").append('<input type="text" id="archivoHC' + countHc + '"/>');
                //document.getElementById("archivoHC" + countHc).value = archivos[i].Archivo64;
                document.getElementById("archivoHC" + countHc).name = archivos[i].NombreArchivo + "." + archivos[i].ExtensionArchivo;
                //adjuntosHC[0] = archivos[i].Archivo64 + "|" + archivos[i].NombreArchivo + "." + archivos[i].ExtensionArchivo;
                //Ya no se envia en base 64 por lo que se comentan las 2 lineas anteriores
                if ($("#archivoHC" + countHc).attr('src') != "") {
                    $("#itemFileHistorial" + countHc).addClass("uploadVisible").attr("name", archivos[i].IdAuxiliaresDiagnosticoArchivo);
                    $("#nameFileHistorial" + countHc).html(archivos[i].NombreArchivo + "." + archivos[i].ExtensionArchivo);
                    $("#pesoFileHistorial" + countHc).html(formatFileSize(parseInt(archivos[i].Tamano)));
                }

            }
            document.getElementById("archivoHistoriaPdfHidden").value = '';
            document.getElementById("archivoHistoriaPdfHidden").value = adjuntosHC.toString();
        }

    }

}

function LlenarDatosUltimaConsultaHistoria(data) {

    if (data.d.length == 1) {

        var ExploracionFisica = data.d[0];

        document.getElementById('IdPeso').value = ExploracionFisica.Peso;
        document.getElementById('IdTalla').value = ExploracionFisica.Talla;
        document.getElementById('IdImc').value = ExploracionFisica.IMC;
    }
    else {
        //Asigno valores a los campos de historia
        //LlenarFichaIdentificacionColaborador();    


        // Ficha de identificación (1)  
        var fichaIdentificacion = data.d[0];
        // $("input[name='tipoHistoria']")[fichaIdentificacion.TipoHistoriaClinica.idTipoHistoriaClinica - 1].checked = true;
        //document.getElementById('IdFechaRealizacion').value = fichaIdentificacion.FechaString;


        //1.-Actividad laboral
        var respuestas = data.d[1];
        document.getElementById('IdEdadInicioTrabajo').value = respuestas[0].DetalleRespuesta;
        document.getElementById('IdActividadesExtralaborales').value = respuestas[1].DetalleRespuesta;


        var historiaLaboral = data.d[2];
        //document.getElementById('idCountExposicionTrabajo').value = historiaLaboral.length;
        var countExpo = 0;
        for (var i = 0; i < historiaLaboral.length; i++) {
            countExpo = countExpo + 1;
            if (i >= 1) {
                actividad_fields();
            }
            var exposicionTrabajo = historiaLaboral[i];
            document.getElementById('empresaActividad' + countExpo).value = exposicionTrabajo.EmpresaAntecedenteLaboral;
            document.getElementById('puestoActividad' + countExpo).value = exposicionTrabajo.PuestoEmpresaAntecedenteLaboral;
            document.getElementById('tiempoActividad' + countExpo).value = exposicionTrabajo.DuracionPustoAntecedenteLaboral;
            document.getElementById('antecedenteActividad' + countExpo).value = exposicionTrabajo.AntecedenteRTEP;
        }

        //2.-Exposicion agentes en el trabajo
        var exposicionAgente = data.d[3];


        //fisicos
        var ExposicionFisicoRuido = exposicionAgente[0];
        var ExposicionFisicoIluminacion = exposicionAgente[1];
        var ExposicionFisicoTemperatura = exposicionAgente[2];
        var ExposicionFisicoVibraciones = exposicionAgente[3];
        var ExposicionFisicoRadiaciones = exposicionAgente[4];

        var splitExposicionFisicoRuido = ExposicionFisicoRuido.TiempoExposicionAgente.split("-");
        var ExposicionFisicoRuidoChecked = (ExposicionFisicoRuido.ExposicionAgente == true) ? 0 : 1;
        $("input[name='Ruido']")[ExposicionFisicoRuidoChecked].checked = true;
        document.getElementById('RuidoAnios').value = splitExposicionFisicoRuido[0];
        document.getElementById('RuidoHora').value = splitExposicionFisicoRuido[1];
        document.getElementById("RuidoEpp").checked = ExposicionFisicoRuido.UsoEpp;
        document.getElementById('RuidoVigMe').checked = ExposicionFisicoRuido.VigilanciaMedica;


        var splitExposicionFisicoIluminacion = ExposicionFisicoIluminacion.TiempoExposicionAgente.split("-");
        var ExposicionFisicoIluminacionChecked = (ExposicionFisicoIluminacion.ExposicionAgente == true) ? 0 : 1;
        $("input[name='Iluminacion']")[ExposicionFisicoIluminacionChecked].checked = true;
        document.getElementById('IluminacionAnios').value = splitExposicionFisicoIluminacion[0];
        document.getElementById('IluminacionHora').value = splitExposicionFisicoIluminacion[1];
        document.getElementById('IluminacionEpp').checked = ExposicionFisicoIluminacion.UsoEpp;
        document.getElementById('IluminacionVigMe').checked = ExposicionFisicoIluminacion.VigilanciaMedica;

        var splitExposicionFisicoTemperatura = ExposicionFisicoTemperatura.TiempoExposicionAgente.split("-");
        var ExposicionFisicoTemperaturaChecked = (ExposicionFisicoTemperatura.ExposicionAgente == true) ? 0 : 1;
        $("input[name='TemperaturasExtremas']")[ExposicionFisicoTemperaturaChecked].checked = true;
        document.getElementById('TemperaturasExtremasAnios').value = splitExposicionFisicoTemperatura[0];
        document.getElementById('TemperaturasExtremasHora').value = splitExposicionFisicoTemperatura[1];
        document.getElementById('TemperaturasExtremasEpp').checked = ExposicionFisicoTemperatura.UsoEpp;
        document.getElementById('TemperaturasExtremasVigMe').checked = ExposicionFisicoTemperatura.VigilanciaMedica;

        var splitExposicionFisicoVibraciones = ExposicionFisicoVibraciones.TiempoExposicionAgente.split("-");
        var ExposicionFisicoVibracionesChecked = (ExposicionFisicoVibraciones.ExposicionAgente == true) ? 0 : 1;
        $("input[name='Vibraciones']")[ExposicionFisicoVibracionesChecked].checked = true;
        document.getElementById('VibracionesAnios').value = splitExposicionFisicoVibraciones[0];
        document.getElementById('VibracionesHora').value = splitExposicionFisicoVibraciones[1];
        document.getElementById('VibracionesEpp').checked = ExposicionFisicoVibraciones.UsoEpp;
        document.getElementById('VibracionesVigMe').checked = ExposicionFisicoVibraciones.VigilanciaMedica;

        var splitExposicionFisicoRadiaciones = ExposicionFisicoRadiaciones.TiempoExposicionAgente.split("-");
        var ExposicionFisicoRadiacionesChecked = (ExposicionFisicoRadiaciones.ExposicionAgente == true) ? 0 : 1;
        $("input[name='Radiaciones']")[ExposicionFisicoRadiacionesChecked].checked = true;
        document.getElementById('RadiacionesAnios').value = splitExposicionFisicoRadiaciones[0];
        document.getElementById('RadiacionesHora').value = splitExposicionFisicoRadiaciones[1];
        document.getElementById('RadiacionesEpp').checked = ExposicionFisicoRadiaciones.UsoEpp;
        document.getElementById('RadiacionesVigMe').checked = ExposicionFisicoRadiaciones.VigilanciaMedica;


        //Quimicos
        var ExposicionQuimicoNeblinas = exposicionAgente[5]
        var ExposicionQuimicoHumos = exposicionAgente[6]
        var ExposicionQuimicoPolvos = exposicionAgente[7]
        var ExposicionQuimicoLiquidos = exposicionAgente[8]
        var ExposicionQuimicoGases = exposicionAgente[9];
        var ExposicionesQuimicoContacto = exposicionAgente[10]

        var splitExposicionQuimicoNeblinas = ExposicionQuimicoNeblinas.TiempoExposicionAgente.split("-");
        var ExposicionQuimicoNeblinasChecked = (ExposicionQuimicoNeblinas.ExposicionAgente == true) ? 0 : 1;
        $("input[name='Neblinas']")[ExposicionQuimicoNeblinasChecked].checked = true;
        document.getElementById('NeblinasAnios').value = splitExposicionQuimicoNeblinas[0];
        document.getElementById('NeblinasHora').value = splitExposicionQuimicoNeblinas[1];
        document.getElementById('NeblinasEpp').checked = ExposicionQuimicoNeblinas.UsoEpp;
        document.getElementById('NeblinasVigMe').checked = ExposicionQuimicoNeblinas.VigilanciaMedica;

        var splitExposicionQuimicoHumos = ExposicionQuimicoHumos.TiempoExposicionAgente.split("-");
        var ExposicionQuimicoHumosChecked = (ExposicionQuimicoHumos.ExposicionAgente == true) ? 0 : 1;
        $("input[name='Humos']")[ExposicionQuimicoHumosChecked].checked = true;
        document.getElementById('HumosAnios').value = splitExposicionQuimicoHumos[0];
        document.getElementById('HumosHora').value = splitExposicionQuimicoHumos[1];
        document.getElementById('HumosEpp').checked = ExposicionQuimicoHumos.UsoEpp;
        document.getElementById('HumosVigMe').checked = ExposicionQuimicoHumos.VigilanciaMedica;

        var splitExposicionQuimicoPolvos = ExposicionQuimicoPolvos.TiempoExposicionAgente.split("-");
        var ExposicionQuimicoPolvosChecked = (ExposicionQuimicoPolvos.ExposicionAgente == true) ? 0 : 1;
        $("input[name='Polvos']")[ExposicionQuimicoPolvosChecked].checked = true;
        document.getElementById('PolvosAnios').value = splitExposicionQuimicoPolvos[0];
        document.getElementById('PolvosHora').value = splitExposicionQuimicoPolvos[1];
        document.getElementById('PolvosEpp').checked = ExposicionQuimicoPolvos.UsoEpp;
        document.getElementById('PolvosVigMe').checked = ExposicionQuimicoPolvos.VigilanciaMedica;

        var splitExposicionQuimicoLiquidos = ExposicionQuimicoLiquidos.TiempoExposicionAgente.split("-");
        var ExposicionQuimicoLiquidosChecked = (ExposicionQuimicoLiquidos.ExposicionAgente == true) ? 0 : 1;
        $("input[name='Liquidos']")[ExposicionQuimicoLiquidosChecked].checked = true;
        document.getElementById('LiquidosAnios').value = splitExposicionQuimicoLiquidos[0];
        document.getElementById('LiquidosHora').value = splitExposicionQuimicoLiquidos[1];
        document.getElementById('LiquidosEpp').checked = ExposicionQuimicoLiquidos.UsoEpp;
        document.getElementById('LiquidosVigMe').checked = ExposicionQuimicoLiquidos.VigilanciaMedica;


        var splitExposicionQuimicoGases = ExposicionQuimicoGases.TiempoExposicionAgente.split("-");
        var ExposicionQuimicoGasesChecked = (ExposicionQuimicoGases.ExposicionAgente == true) ? 0 : 1;
        $("input[name='Gasesyvapores']")[ExposicionQuimicoGasesChecked].checked = true;
        document.getElementById('GasesyvaporesAnios').value = splitExposicionQuimicoGases[0];
        document.getElementById('GasesyvaporesHora').value = splitExposicionQuimicoGases[1];
        document.getElementById('GasesyvaporesEpp').checked = ExposicionQuimicoGases.UsoEpp;
        document.getElementById('GasesyvaporesVigMe').checked = ExposicionQuimicoGases.VigilanciaMedica;

        var splitExposicionesQuimicoContacto = ExposicionesQuimicoContacto.TiempoExposicionAgente.split("-");
        var ExposicionesQuimicoContactoChecked = (ExposicionesQuimicoContacto.ExposicionAgente == true) ? 0 : 1;
        $("input[name='Contactoconproductoquimico']")[ExposicionesQuimicoContactoChecked].checked = true;
        document.getElementById('ContactoconproductoquimicoAnios').value = splitExposicionesQuimicoContacto[0];
        document.getElementById('ContactoconproductoquimicoHora').value = splitExposicionesQuimicoContacto[1];
        document.getElementById('ContactoconproductoquimicoEpp').checked = ExposicionesQuimicoContacto.UsoEpp;
        document.getElementById('ContactoconproductoquimicoVigMe').checked = ExposicionesQuimicoContacto.VigilanciaMedica;


        //Biologicos
        var ExposicionBiologicosMicroorganismos = exposicionAgente[11];
        var ExposicionBiologicosFluidos = exposicionAgente[12];

        var splitExposicionBiologicosMicroorganismos = ExposicionBiologicosMicroorganismos.TiempoExposicionAgente.split("-");
        var ExposicionBiologicosMicroorganismosChecked = (ExposicionBiologicosMicroorganismos.ExposicionAgente == true) ? 0 : 1;
        $("input[name='Microorganismospatogenos']")[ExposicionBiologicosMicroorganismosChecked].checked = true;
        document.getElementById('MicroorganismospatogenosAnios').value = splitExposicionBiologicosMicroorganismos[0];
        document.getElementById('MicroorganismospatogenosHora').value = splitExposicionBiologicosMicroorganismos[1];
        document.getElementById('MicroorganismospatogenosEpp').checked = ExposicionBiologicosMicroorganismos.UsoEpp;
        document.getElementById('MicroorganismospatogenosVigMe').checked = ExposicionBiologicosMicroorganismos.VigilanciaMedica;

        var splitExposicionBiologicosFluidos = ExposicionBiologicosFluidos.TiempoExposicionAgente.split("-");
        var ExposicionBiologicosFluidosChecked = (ExposicionBiologicosFluidos.ExposicionAgente == true) ? 0 : 1;
        $("input[name='Fluidoscorporales']")[ExposicionBiologicosFluidosChecked].checked = true;
        document.getElementById('FluidoscorporalesAnios').value = splitExposicionBiologicosFluidos[0];
        document.getElementById('FluidoscorporalesHora').value = splitExposicionBiologicosFluidos[1];
        document.getElementById('FluidoscorporalesEpp').checked = ExposicionBiologicosFluidos.UsoEpp;
        document.getElementById('FluidoscorporalesVigMe').checked = ExposicionBiologicosFluidos.VigilanciaMedica;


        //Ergonómicos
        var ExposicionErgonomicosSentado = exposicionAgente[13];
        var ExposicionErgonomicosDepie = exposicionAgente[14]
        var ExposicionErgonomicosMovimientos = exposicionAgente[15];
        var ExposicionErgonomicosPosiciones = exposicionAgente[16];
        var ExposicionErgonomicosLevantamiento = exposicionAgente[17];

        var splitExposicionErgonomicosSentado = ExposicionErgonomicosSentado.TiempoExposicionAgente.split("-");
        var ExposicionErgonomicosSentadoChecked = (ExposicionErgonomicosSentado.ExposicionAgente == true) ? 0 : 1;
        $("input[name='Sentadotiempoprolongado']")[ExposicionErgonomicosSentadoChecked].checked = true;
        document.getElementById('SentadotiempoprolongadoAnios').value = splitExposicionErgonomicosSentado[0];
        document.getElementById('SentadotiempoprolongadoHora').value = splitExposicionErgonomicosSentado[1];
        document.getElementById('SentadotiempoprolongadoEpp').checked = ExposicionErgonomicosSentado.UsoEpp;
        document.getElementById('SentadotiempoprolongadoVigMe').checked = ExposicionErgonomicosSentado.VigilanciaMedica;

        var splitExposicionErgonomicosDepie = ExposicionErgonomicosDepie.TiempoExposicionAgente.split("-");
        var ExposicionErgonomicosDepieChecked = (ExposicionErgonomicosDepie.ExposicionAgente == true) ? 0 : 1;
        $("input[name='Depietiempoprolongado']")[ExposicionErgonomicosDepieChecked].checked = true;
        document.getElementById('DepietiempoprolongadoAnios').value = splitExposicionErgonomicosDepie[0];
        document.getElementById('DepietiempoprolongadoHora').value = splitExposicionErgonomicosDepie[1];
        document.getElementById('DepietiempoprolongadoEpp').checked = ExposicionErgonomicosDepie.UsoEpp;
        document.getElementById('DepietiempoprolongadoVigMe').checked = ExposicionErgonomicosDepie.VigilanciaMedica;

        var splitExposicionErgonomicosMovimientos = ExposicionErgonomicosMovimientos.TiempoExposicionAgente.split("-");
        var ExposicionErgonomicosMovimientosChecked = (ExposicionErgonomicosMovimientos.ExposicionAgente == true) ? 0 : 1;
        $("input[name='Movimientosrepetitivos']")[ExposicionErgonomicosMovimientosChecked].checked = true;
        document.getElementById('MovimientosrepetitivosAnios').value = splitExposicionErgonomicosMovimientos[0];
        document.getElementById('MovimientosrepetitivosHora').value = splitExposicionErgonomicosMovimientos[1];
        document.getElementById('MovimientosrepetitivosEpp').checked = ExposicionErgonomicosMovimientos.UsoEpp;
        document.getElementById('MovimientosrepetitivosVigMe').checked = ExposicionErgonomicosMovimientos.VigilanciaMedica;

        var splitExposicionErgonomicosPosiciones = ExposicionErgonomicosPosiciones.TiempoExposicionAgente.split("-");
        var ExposicionErgonomicosPosicionesChecked = (ExposicionErgonomicosPosiciones.ExposicionAgente == true) ? 0 : 1;
        $("input[name='Posicionesforzadas']")[ExposicionErgonomicosPosicionesChecked].checked = true;
        document.getElementById('PosicionesforzadasAnios').value = splitExposicionErgonomicosPosiciones[0];
        document.getElementById('PosicionesforzadasHora').value = splitExposicionErgonomicosPosiciones[1];
        document.getElementById('PosicionesforzadasEpp').checked = ExposicionErgonomicosPosiciones.UsoEpp;
        document.getElementById('PosicionesforzadasVigMe').checked = ExposicionErgonomicosPosiciones.VigilanciaMedica;

        var splitExposicionErgonomicosLevantamiento = ExposicionErgonomicosLevantamiento.TiempoExposicionAgente.split("-");
        var ExposicionErgonomicosLevantamientoChecked = (ExposicionErgonomicosLevantamiento.ExposicionAgente == true) ? 0 : 1;
        $("input[name='Levantamientodecargas']")[ExposicionErgonomicosLevantamientoChecked].checked = true;
        document.getElementById('LevantamientodecargasAnios').value = splitExposicionErgonomicosLevantamiento[0];
        document.getElementById('LevantamientodecargasHora').value = splitExposicionErgonomicosLevantamiento[1]
        document.getElementById('LevantamientodecargasEpp').checked = ExposicionErgonomicosLevantamiento.UsoEpp;
        document.getElementById('LevantamientodecargasVigMe').checked = ExposicionErgonomicosLevantamiento.VigilanciaMedica;

        //Psicosociales
        var ExposicionPsicosocialesSobrecarga = exposicionAgente[18];
        var ExposicionPsicosocialesTurnos = exposicionAgente[19];

        var splitExposicionPsicosocialesSobrecarga = ExposicionPsicosocialesSobrecarga.TiempoExposicionAgente.split("-");
        var ExposicionPsicosocialesSobrecargaChecked = (ExposicionPsicosocialesSobrecarga.ExposicionAgente == true) ? 0 : 1;
        $("input[name='Sobrecargalaboral']")[ExposicionPsicosocialesSobrecargaChecked].checked = true;
        document.getElementById('SobrecargalaboralAnios').value = splitExposicionPsicosocialesSobrecarga[0];
        document.getElementById('SobrecargalaboralHora').value = splitExposicionPsicosocialesSobrecarga[1];
        document.getElementById('SobrecargalaboralEpp').checked = ExposicionPsicosocialesSobrecarga.UsoEpp;
        document.getElementById('SobrecargalaboralVigMe').checked = ExposicionPsicosocialesSobrecarga.VigilanciaMedica;

        var splitExposicionPsicosocialesTurnos = ExposicionPsicosocialesTurnos.TiempoExposicionAgente.split("-");
        var ExposicionPsicosocialesTurnosChecked = (ExposicionPsicosocialesTurnos.ExposicionAgente == true) ? 0 : 1;
        $("input[name='Turnos']")[ExposicionPsicosocialesTurnosChecked].checked = true;
        document.getElementById('TurnosAnios').value = splitExposicionPsicosocialesTurnos[0];
        document.getElementById('TurnosHora').value = splitExposicionPsicosocialesTurnos[1];
        document.getElementById('TurnosEpp').checked = ExposicionPsicosocialesTurnos.UsoEpp;
        document.getElementById('TurnosVigMe').checked = ExposicionPsicosocialesTurnos.VigilanciaMedica;

        //Mecánicos
        var ExposicionMecanicosCaidas = exposicionAgente[20];
        var ExposicionMecanicosHerramienta = exposicionAgente[21];
        var ExposicionMecanicosMaquinas = exposicionAgente[22];
        var ExposicionMecanicosProyecciones = exposicionAgente[23];

        var splitExposicionMecanicosCaidas = ExposicionMecanicosCaidas.TiempoExposicionAgente.split("-");
        var ExposicionMecanicosCaidasChecked = (ExposicionMecanicosCaidas.ExposicionAgente == true) ? 0 : 1;
        $("input[name='Caidas']")[ExposicionMecanicosCaidasChecked].checked = true;
        document.getElementById('CaidasAnios').value = splitExposicionMecanicosCaidas[0];
        document.getElementById('CaidasHora').value = splitExposicionMecanicosCaidas[1];
        document.getElementById('CaidasEpp').checked = ExposicionMecanicosCaidas.UsoEpp;
        document.getElementById('CaidasVigMe').checked = ExposicionMecanicosCaidas.VigilanciaMedica;

        var splitExposicionMecanicosHerramienta = ExposicionMecanicosHerramienta.TiempoExposicionAgente.split("-");
        var ExposicionMecanicosHerramientaChecked = (ExposicionMecanicosHerramienta.ExposicionAgente == true) ? 0 : 1;
        $("input[name='Herramientamanual']")[ExposicionMecanicosHerramientaChecked].checked = true;
        document.getElementById('HerramientamanualAnios').value = splitExposicionMecanicosHerramienta[0];
        document.getElementById('HerramientamanualHora').value = splitExposicionMecanicosHerramienta[1];
        document.getElementById('HerramientamanualEpp').checked = ExposicionMecanicosHerramienta.UsoEpp;
        document.getElementById('HerramientamanualVigMe').checked = ExposicionMecanicosHerramienta.VigilanciaMedica;

        var splitExposicionMecanicosMaquinas = ExposicionMecanicosMaquinas.TiempoExposicionAgente.split("-");
        var ExposicionMecanicosMaquinasChecked = (ExposicionMecanicosMaquinas.ExposicionAgente == true) ? 0 : 1;
        $("input[name='Maquinas']")[ExposicionMecanicosMaquinasChecked].checked = true;
        document.getElementById('MaquinasAnios').value = splitExposicionMecanicosMaquinas[0];
        document.getElementById('MaquinasHora').value = splitExposicionMecanicosMaquinas[1];
        document.getElementById('MaquinasEpp').checked = ExposicionMecanicosMaquinas.UsoEpp;
        document.getElementById('MaquinasVigMe').checked = ExposicionMecanicosMaquinas.VigilanciaMedica;

        var splitExposicionMecanicosProyecciones = ExposicionMecanicosProyecciones.TiempoExposicionAgente.split("-");
        var ExposicionMecanicosProyeccionesChecked = (ExposicionMecanicosProyecciones.ExposicionAgente == true) ? 0 : 1;
        $("input[name='Proyecciones']")[ExposicionMecanicosProyeccionesChecked].checked = true;
        document.getElementById('ProyeccionesAnios').value = splitExposicionMecanicosProyecciones[0];
        document.getElementById('ProyeccionesHora').value = splitExposicionMecanicosProyecciones[1];
        document.getElementById('ProyeccionesEpp').checked = ExposicionMecanicosProyecciones.UsoEpp;
        document.getElementById('ProyeccionesVigMe').checked = ExposicionMecanicosProyecciones.VigilanciaMedica;


        //Historia familiar (3)
        var historiaFamiliar = data.d[4];
        var AntecedentesCardiovasculares = historiaFamiliar[0];
        var AntecedentesDiabetes = historiaFamiliar[1];
        var AntecedentesInmunologicos = historiaFamiliar[2];
        var AntecedentesEpilepticos = historiaFamiliar[3];
        var AntecedentesOncologicos = historiaFamiliar[4];
        var AntecedentesNeurologicos = historiaFamiliar[5];
        var AntecedentesMalformaciones = historiaFamiliar[6];
        var AntecedentesEndocrino = historiaFamiliar[7];
        var AntecedentesOtros = historiaFamiliar[8];

        document.getElementById('CardiovascularesAbuelo').checked = AntecedentesCardiovasculares.Abuelos;
        document.getElementById('CardiovascularesPadre').checked = AntecedentesCardiovasculares.Padres;
        document.getElementById('CardiovascularesHermano').checked = AntecedentesCardiovasculares.Hermanos;
        document.getElementById('CardiovascularesHijo').checked = AntecedentesCardiovasculares.Hijos;
        document.getElementById('CardiovascularesOtros').value = AntecedentesCardiovasculares.Otros;
        document.getElementById('CardiovascularesComentario').value = AntecedentesCardiovasculares.Comentarios;

        document.getElementById('Diabetestipo1o2Abuelo').checked = AntecedentesDiabetes.Abuelos;
        document.getElementById('Diabetestipo1o2Padre').checked = AntecedentesDiabetes.Padres;
        document.getElementById('Diabetestipo1o2Hermano').checked = AntecedentesDiabetes.Hermanos;
        document.getElementById('Diabetestipo1o2Hijo').checked = AntecedentesDiabetes.Hijos;
        document.getElementById('Diabetestipo1o2Otros').value = AntecedentesDiabetes.Otros;
        document.getElementById('Diabetestipo1o2Comentario').value = AntecedentesDiabetes.Comentarios;


        document.getElementById('InmunologicosAbuelo').checked = AntecedentesInmunologicos.Abuelos;
        document.getElementById('InmunologicosPadre').checked = AntecedentesInmunologicos.Padres;
        document.getElementById('InmunologicosHermano').checked = AntecedentesInmunologicos.Hermanos;
        document.getElementById('InmunologicosHijo').checked = AntecedentesInmunologicos.Hijos;
        document.getElementById('InmunologicosOtros').value = AntecedentesInmunologicos.Otros;
        document.getElementById('InmunologicosComentario').value = AntecedentesInmunologicos.Comentarios;


        document.getElementById('EpilepticosAbuelo').checked = AntecedentesEpilepticos.Abuelos;
        document.getElementById('EpilepticosPadre').checked = AntecedentesEpilepticos.Padres;
        document.getElementById('EpilepticosHermano').checked = AntecedentesEpilepticos.Hermanos;
        document.getElementById('EpilepticosHijo').checked = AntecedentesEpilepticos.Hijos;
        document.getElementById('EpilepticosOtros').value = AntecedentesEpilepticos.Otros;
        document.getElementById('EpilepticosComentario').value = AntecedentesEpilepticos.Comentarios;


        document.getElementById('OncologicosAbuelo').checked = AntecedentesOncologicos.Abuelos;
        document.getElementById('OncologicosPadre').checked = AntecedentesOncologicos.Padres;
        document.getElementById('OncologicosHermano').checked = AntecedentesOncologicos.Hermanos;
        document.getElementById('OncologicosHijo').checked = AntecedentesOncologicos.Hijos;
        document.getElementById('OncologicosOtros').value = AntecedentesOncologicos.Otros;
        document.getElementById('OncologicosComentario').value = AntecedentesOncologicos.Comentarios;


        document.getElementById('NeurologicosPsiquiatricosAbuelo').checked = AntecedentesNeurologicos.Abuelos;
        document.getElementById('NeurologicosPsiquiatricosPadre').checked = AntecedentesNeurologicos.Padres;
        document.getElementById('NeurologicosPsiquiatricosHermano').checked = AntecedentesNeurologicos.Hermanos;
        document.getElementById('NeurologicosPsiquiatricosHijo').checked = AntecedentesNeurologicos.Hijos;
        document.getElementById('NeurologicosPsiquiatricosOtros').value = AntecedentesNeurologicos.Otros;
        document.getElementById('NeurologicosPsiquiatricosComentario').value = AntecedentesNeurologicos.Comentarios;


        document.getElementById('MalformacionescongenitasAbuelo').checked = AntecedentesMalformaciones.Abuelos;
        document.getElementById('MalformacionescongenitasPadre').checked = AntecedentesMalformaciones.Padres;
        document.getElementById('MalformacionescongenitasHermano').checked = AntecedentesMalformaciones.Hermanos;
        document.getElementById('MalformacionescongenitasHijo').checked = AntecedentesMalformaciones.Hijos;
        document.getElementById('MalformacionescongenitasOtros').value = AntecedentesMalformaciones.Otros;
        document.getElementById('MalformacionescongenitasComentario').value = AntecedentesMalformaciones.Comentarios;


        document.getElementById('EndocrinoAbuelo').checked = AntecedentesEndocrino.Abuelos;
        document.getElementById('EndocrinoPadre').checked = AntecedentesEndocrino.Padres;
        document.getElementById('EndocrinoHermano').checked = AntecedentesEndocrino.Hermanos;
        document.getElementById('EndocrinoHijo').checked = AntecedentesEndocrino.Hijos;
        document.getElementById('EndocrinoOtros').value = AntecedentesEndocrino.Otros;
        document.getElementById('EndocrinoComentario').value = AntecedentesEndocrino.Comentarios;


        document.getElementById('OtrosAbuelo').checked = AntecedentesOtros.Abuelos;
        document.getElementById('OtrosPadre').checked = AntecedentesOtros.Padres;
        document.getElementById('OtrosHermano').checked = AntecedentesOtros.Hermanos;
        document.getElementById('OtrosHijo').checked = AntecedentesOtros.Hijos;
        document.getElementById('OtrosOtros').value = AntecedentesOtros.Otros;
        document.getElementById('OtrosComentario').value = AntecedentesOtros.Comentarios;



        //Historia Personal (4)
        //1.-Antecedentes Personales
        var historiaPersonalAntecedentes = data.d[5];


        var AntecedentesPersonalesDiabetes = historiaPersonalAntecedentes[0];
        var AntecedentesPersonalesCardiovasculares = historiaPersonalAntecedentes[1];
        var AntecedentesPersonalesRenales = historiaPersonalAntecedentes[2];
        var AntecedentesPersonalesNeurologicos = historiaPersonalAntecedentes[3];
        var AntecedentesPersonalesOncologicos = historiaPersonalAntecedentes[4];
        var AntecedentesPersonalesRespiratorios = historiaPersonalAntecedentes[5];
        var AntecedentesPersonalesTraumaticos = historiaPersonalAntecedentes[6];
        var AntecedentesPersonalesQuirurgicos = historiaPersonalAntecedentes[7];
        var AntecedentesPersonalesEpilepticos = historiaPersonalAntecedentes[8];
        var AntecedentesPersonalesLumbalgias = historiaPersonalAntecedentes[9];
        var AntecedentesPersonalesAlergicos = historiaPersonalAntecedentes[10];
        var AntecedentesPersonalesOtros = historiaPersonalAntecedentes[11]
        var AntecedentesPersonalesHipertensos = historiaPersonalAntecedentes[12];


        $("input[name='NameHpDiabeticos']")[AntecedentesPersonalesDiabetes.PadecioAntecedentesPersonalesPatologicos].checked = true;
        document.getElementById('IdDiabeticoComentarios').value = AntecedentesPersonalesDiabetes.Comentarios;

        $("input[name='NameHpCardiovascular']")[AntecedentesPersonalesCardiovasculares.PadecioAntecedentesPersonalesPatologicos].checked = true;
        document.getElementById('IdCardiovascularesComentarios').value = AntecedentesPersonalesCardiovasculares.Comentarios;

        $("input[name='NameHpRenales']")[AntecedentesPersonalesRenales.PadecioAntecedentesPersonalesPatologicos].checked = true;
        document.getElementById('IdRenalesComentarios').value = AntecedentesPersonalesRenales.Comentarios;

        $("input[name='NameHpNeurologicos']")[AntecedentesPersonalesNeurologicos.PadecioAntecedentesPersonalesPatologicos].checked = true;
        document.getElementById('IdNeurologicosComentarios').value = AntecedentesPersonalesNeurologicos.Comentarios;

        $("input[name='NameHpOncologicos']")[AntecedentesPersonalesOncologicos.PadecioAntecedentesPersonalesPatologicos].checked = true;
        document.getElementById('IdOncologicosComentarios').value = AntecedentesPersonalesOncologicos.Comentarios;

        $("input[name='NameHpRespiratorios']")[AntecedentesPersonalesRespiratorios.PadecioAntecedentesPersonalesPatologicos].checked = true;
        document.getElementById('IdRespiratoriosComentarios').value = AntecedentesPersonalesRespiratorios.Comentarios;

        $("input[name='NameHpHipertensos']")[AntecedentesPersonalesHipertensos.PadecioAntecedentesPersonalesPatologicos].checked = true;
        document.getElementById('IdHipertensosComentarios').value = AntecedentesPersonalesHipertensos.Comentarios;

        $("input[name='NameHpTraumaticos']")[AntecedentesPersonalesTraumaticos.PadecioAntecedentesPersonalesPatologicos].checked = true;
        document.getElementById('IdTraumaticosComentarios').value = AntecedentesPersonalesTraumaticos.Comentarios;

        $("input[name='NameHpQuirurgicos']")[AntecedentesPersonalesQuirurgicos.PadecioAntecedentesPersonalesPatologicos].checked = true;
        document.getElementById('IdQuirurgicosComentarios').value = AntecedentesPersonalesQuirurgicos.Comentarios;

        $("input[name='NameHpEpilepticos']")[AntecedentesPersonalesEpilepticos.PadecioAntecedentesPersonalesPatologicos].checked = true;
        document.getElementById('IdEpilepticosComentarios').value = AntecedentesPersonalesEpilepticos.Comentarios;

        $("input[name='NameHpLumbalgias']")[AntecedentesPersonalesLumbalgias.PadecioAntecedentesPersonalesPatologicos].checked = true;
        document.getElementById('IdLumbalgiasComentarios').value = AntecedentesPersonalesLumbalgias.Comentarios;

        $("input[name='NameHpAlergicos']")[AntecedentesPersonalesAlergicos.PadecioAntecedentesPersonalesPatologicos].checked = true;
        document.getElementById('IdAlergicosComentarios').value = AntecedentesPersonalesAlergicos.Comentarios;

        $("input[name='NameHpOtros']")[AntecedentesPersonalesOtros.PadecioAntecedentesPersonalesPatologicos].checked = true;
        document.getElementById('IdOtrosComentarios').value = AntecedentesPersonalesOtros.Comentarios;


        //2.-Datos clinicos
        var historiaPersonalDatosClinicos = data.d[6];
        document.getElementById('ddlGrupoSanguineo').value = historiaPersonalDatosClinicos.GrupoSanguineo;
        $("input[name='NameTransfusiones']")[historiaPersonalDatosClinicos.Transfusiones].checked = true;

        var historiaPersonalDatosClinicos1 = data.d[7];
        $("input[name='NameMedicamento']")[historiaPersonalDatosClinicos1.PadeceLesion].checked = true;
        document.getElementById('IdMedicamentoCual').value = historiaPersonalDatosClinicos1.DescripcionLesion;

        var historiaPersonalDatosClinicos2 = data.d[8];
        $("input[name='NameTabaquismo']")[historiaPersonalDatosClinicos2.Fuma].checked = true;
        document.getElementById('IdNumeroCigarros').value = historiaPersonalDatosClinicos2.NumeroCigarrosDia;
        document.getElementById('IdAniosHabitoCigarros').value = historiaPersonalDatosClinicos2.AniosHabito;
        document.getElementById('IdIndiceTabaquismo').value = historiaPersonalDatosClinicos2.IndiceTabaquico;
        document.getElementById('ddlExFumador').value = historiaPersonalDatosClinicos2.CatTabaquismoExfumador.IdCatTabaquismoExfumador;

        var historiaPersonalDatosClinicos3 = data.d[9];
        $("input[name='NameAlcoholismo']")[historiaPersonalDatosClinicos3.ConsumeBebidasAlcoholicas].checked = true;
        document.getElementById('ddlAlcoholismoCopa').value = historiaPersonalDatosClinicos3.Frecuencia;

        var historiaPersonalDatosClinicos4 = data.d[10];
        $("input[name='NameDroga']")[historiaPersonalDatosClinicos4.ConsumaDrogasFarmacos].checked = true;
        document.getElementById('IdDrogaTipo').value = historiaPersonalDatosClinicos4.TipoDrogasFarmacos;
        document.getElementById('IdDrogaTiempo').value = historiaPersonalDatosClinicos4.TiempoDrogasFarmacos;

        var historiaPersonalDatosClinicos5 = data.d[11];
        $("input[name='NameLesiones']")[historiaPersonalDatosClinicos5.PadeceLesiones].checked = true;

        var historiaPersonalDatosClinicos6 = data.d[12];
        document.getElementById('IdLesionesDeporte').checked = historiaPersonalDatosClinicos6.Deporte;
        document.getElementById('IdLesionesHogar').checked = historiaPersonalDatosClinicos6.Hogar;
        document.getElementById('IdLesionesTrabajo').checked = historiaPersonalDatosClinicos6.Trabajo;
        document.getElementById('IdLesionesViaPublica').checked = historiaPersonalDatosClinicos6.Viapublica;
        document.getElementById('IdLesionesSecuelas').value = historiaPersonalDatosClinicos5.Secuelas;

        var historiaPersonalDatosClinicos7 = data.d[13];
        $("input[name='NameEjercicio']")[historiaPersonalDatosClinicos7.RealizaEjercicio].checked = true;
        document.getElementById('IdEjercicioCual').value = historiaPersonalDatosClinicos7.Cual;
        document.getElementById('IdEjercicioFrecuencia').value = historiaPersonalDatosClinicos7.Frecuencia;

        document.getElementById('IdEjercicioObservaciones').value = historiaPersonalDatosClinicos5.Observaciones;

        //3.-Gineobstetricos
        var historiaPersonalGinecoObstetrico = data.d[14];
        document.getElementById('IdMenarcaGinecoObsteticros').value = historiaPersonalGinecoObstetrico.Menarquia;
        document.getElementById('IdRitmoEspecifiqueGinecoObsteticros').value = historiaPersonalGinecoObstetrico.Ritmo;
        document.getElementById('IdDismenorreaGinecoObsteticros').value = historiaPersonalGinecoObstetrico.Dismenorrea;
        document.getElementById('IdIncapacidadesGinecoObsteticros').value = historiaPersonalGinecoObstetrico.Incapacitante;
        document.getElementById('IdDiasGinecoObsteticros').value = historiaPersonalGinecoObstetrico.Dias;
        document.getElementById('IdFurGinecoObsteticros').value = historiaPersonalGinecoObstetrico.FUR;
        document.getElementById('IdGestasGinecoObsteticros').value = historiaPersonalGinecoObstetrico.Gestas;
        document.getElementById('IdPartosGinecoObsteticros').value = historiaPersonalGinecoObstetrico.Partos;
        document.getElementById('IdCesareasGinecoObsteticros').value = historiaPersonalGinecoObstetrico.Cesareas;
        document.getElementById('IdAbortosGinecoObsteticros').value = historiaPersonalGinecoObstetrico.Abortos;
        document.getElementById('IdPlanificacionFamiliarGinecoObsteticros').value = historiaPersonalGinecoObstetrico.Observaciones;


        //Incapacidades (5)
        //1.-Riesgo de trabajo
        var incapacidadRiesgo = data.d[15];
        var incapacidadRiesgoDetalle = data.d[16];
        var x = 0;
        var countp = 1;
        for (x = 0; x < incapacidadRiesgo.length; x++) {

            //alert(incapacidadRiesgo.length);
            if (x > 0) {
                datos_fields_add();

                //var siRiesgo = document.getElementById("siRiesgo" + room);
                //if (siRiesgo.checked) {
                //    disableIncapacidades("rt", false, x + 1, false);
                //} else {
                //    disableIncapacidades("rt", true, x + 1, false);
                //}
            }
            disableIncapacidades("rt", false, countp, false);
            countp = countp + 1;
        }

        var countIx = 0;
        for (var ix = 0; ix < incapacidadRiesgo.length; ix++) {
            countIx = countIx + 1;
            if (document.getElementById('diagnosticoRiesgo' + countIx) != null) {
                var riesgo = incapacidadRiesgoDetalle[ix];
                var valorCheckRi = incapacidadRiesgo[ix].PadeceIncapacidad;
                $("input[name='tipoRiesgoSino" + countIx + "']")[valorCheckRi].checked = true;
                document.getElementById('diagnosticoRiesgo' + countIx).value = riesgo.Diagnostico;
                document.getElementById('IppRiesgo' + countIx).value = riesgo.IPP_IPT_Invalidez;
                document.getElementById('anoRiesgo' + countIx).value = riesgo.Año;
                document.getElementById('duracionRiesgo' + countIx).value = riesgo.Duracion;
                document.getElementById('descripcionRiesgo' + countIx).value = riesgo.DescEvolucion;
            } else {
                ix = ix - 1;
            }
        }

        var incapacidadEnfermedad = data.d[17];
        var incapacidadEnfermedadDetalle = data.d[18];
        //2.-Enfermedad general
        var y = 0;
        var countr = 1;

        for (y = 0; y < incapacidadEnfermedad.length; y++) {

            if (y > 0) {
                enfermedad_fields_add();

                //var siEnfermedad = document.getElementById("siEnfermedad" + y + 1);
                //if (siEnfermedad.checked) {
                //    disableIncapacidades("eg", false, y + 1, false);
                //} else {
                //    disableIncapacidades("eg", true, y + 1, false);
                //}
            }
            disableIncapacidades("eg", false, countr, false);
            countr = countr + 1;
        }

        var countIy = 0;
        for (var iy = 0; iy < incapacidadEnfermedad.length; iy++) {
            countIy = countIy + 1;
            if (document.getElementById('diagnosticoEnfermedad' + countIy) != null) {
                var enfermedad = incapacidadEnfermedadDetalle[iy];
                var valorCheckEn = incapacidadEnfermedad[iy].PadeceIncapacidad;
                $("input[name='tipoEnfermedadSino" + countIy + "']")[valorCheckEn].checked = true;
                document.getElementById('diagnosticoEnfermedad' + countIy).value = (enfermedad.Diagnostico != undefined) ? enfermedad.Diagnostico : '';
                document.getElementById('InvalidezEnfermedad' + countIy).value = enfermedad.IPP_IPT_Invalidez;
                document.getElementById('anoEnfermedad' + countIy).value = enfermedad.Año;
                document.getElementById('duracionEnfermedad' + countIy).value = enfermedad.Duracion;
                document.getElementById('descripcionEnfermedad' + countIy).value = enfermedad.DescEvolucion;
            } else {
                iy = iy - 1;
            }
        }


        //Signos y sintomas (6)
        var signosSintoma = data.d[19];

        var signosSintomasRespiratorio = signosSintoma[0];
        var signosSintomasDigestivo = signosSintoma[1];
        var signosSintomasCardiovascular = signosSintoma[2];
        var signosSintomasGenitourinario = signosSintoma[3];
        var signosSintomasEndocrino = signosSintoma[4];
        var signosSintomasHematopoyetico = signosSintoma[5];
        var signosSintomasPiel = signosSintoma[6];
        var signosSintomasMusculoesqueletico = signosSintoma[7];
        var signosSintomasNervioso = signosSintoma[8];
        var signosSintomasOrganos = signosSintoma[9];
        var signosSintomasEsfera = signosSintoma[10];
        var signosSintomasGenerales = signosSintoma[11];

        document.getElementById('RespiratorioSignoSintoma').value = signosSintomasRespiratorio.SignoSintoma;
        document.getElementById('RespiratorioTiempoEvolucion').value = signosSintomasRespiratorio.TiempoEvolucion;
        document.getElementById('RespiratorioObservacionesSignoSintoma').value = signosSintomasRespiratorio.Observaciones;

        document.getElementById('DigestivoSignoSintoma').value = signosSintomasDigestivo.SignoSintoma;
        document.getElementById('DigestivoTiempoEvolucion').value = signosSintomasDigestivo.TiempoEvolucion;
        document.getElementById('DigestivoObservacionesSignoSintoma').value = signosSintomasDigestivo.Observaciones;

        document.getElementById('CardiovascularSignoSintoma').value = signosSintomasCardiovascular.SignoSintoma;
        document.getElementById('CardiovascularTiempoEvolucion').value = signosSintomasCardiovascular.TiempoEvolucion;
        document.getElementById('CardiovascularObservacionesSignoSintoma').value = signosSintomasCardiovascular.Observaciones;

        document.getElementById('GenitourinarioSignoSintoma').value = signosSintomasGenitourinario.SignoSintoma;
        document.getElementById('GenitourinarioTiempoEvolucion').value = signosSintomasGenitourinario.TiempoEvolucion;
        document.getElementById('GenitourinarioObservacionesSignoSintoma').value = signosSintomasGenitourinario.Observaciones;

        document.getElementById('EndocrinoSignoSintoma').value = signosSintomasEndocrino.SignoSintoma;
        document.getElementById('EndocrinoTiempoEvolucion').value = signosSintomasEndocrino.TiempoEvolucion;
        document.getElementById('EndocrinoObservacionesSignoSintoma').value = signosSintomasEndocrino.Observaciones;

        document.getElementById('HematopoyeticoylinfaticoTiempoEvolucion').value = signosSintomasHematopoyetico.SignoSintoma;
        document.getElementById('HematopoyeticoylinfaticoObservacionesSignoSintoma').value = signosSintomasHematopoyetico.TiempoEvolucion;
        document.getElementById('HematopoyeticoylinfaticoSignoSintoma').value = signosSintomasHematopoyetico.Observaciones;

        document.getElementById('PielyanexosSignoSintoma').value = signosSintomasPiel.SignoSintoma;
        document.getElementById('PielyanexosTiempoEvolucion').value = signosSintomasPiel.TiempoEvolucion;
        document.getElementById('PielyanexosObservacionesSignoSintoma').value = signosSintomasPiel.Observaciones;

        document.getElementById('MusculoesqueleticoSignoSintoma').value = signosSintomasMusculoesqueletico.SignoSintoma;
        document.getElementById('MusculoesqueleticoTiempoEvolucion').value = signosSintomasMusculoesqueletico.TiempoEvolucion;
        document.getElementById('MusculoesqueleticoObservacionesSignoSintoma').value = signosSintomasMusculoesqueletico.Observaciones;

        document.getElementById('NerviosoSignoSintoma').value = signosSintomasNervioso.SignoSintoma;
        document.getElementById('NerviosoTiempoEvolucion').value = signosSintomasNervioso.TiempoEvolucion;
        document.getElementById('NerviosoObservacionesSignoSintoma').value = signosSintomasNervioso.Observaciones;

        document.getElementById('OrganosdelossentidosSignoSintoma').value = signosSintomasOrganos.SignoSintoma;
        document.getElementById('OrganosdelossentidosTiempoEvolucion').value = signosSintomasOrganos.TiempoEvolucion;
        document.getElementById('OrganosdelossentidosObservacionesSignoSintoma').value = signosSintomasOrganos.Observaciones;

        document.getElementById('EsferapsiquicaSignoSintoma').value = signosSintomasEsfera.SignoSintoma;
        document.getElementById('EsferapsiquicaTiempoEvolucion').value = signosSintomasEsfera.TiempoEvolucion;
        document.getElementById('EsferapsiquicaObservacionesSignoSintoma').value = signosSintomasEsfera.Observaciones;

        document.getElementById('SintomasgeneralesSignoSintoma').value = signosSintomasGenerales.SignoSintoma;
        document.getElementById('SintomasgeneralesTiempoEvolucion').value = signosSintomasGenerales.TiempoEvolucion;
        document.getElementById('SintomasgeneralesObservacionesSignoSintoma').value = signosSintomasGenerales.Observaciones;

        //Exploración física
        var ExploracionFisica = data.d[20];
        var ExploracionFisicaCuerpos = data.d[21];
        var ExploracionFisicaOjos = data.d[22];


        var ExploracionFisicaCuerpoCabeza = ExploracionFisicaCuerpos[0];
        var ExploracionFisicaCuerpoTorax = ExploracionFisicaCuerpos[1];
        var ExploracionFisicaCuerpoAbdomen = ExploracionFisicaCuerpos[2];
        var ExploracionFisicaCuerpoExtremidadesSuperiores = ExploracionFisicaCuerpos[3];
        var ExploracionFisicaCuerpoExtremidadesInferiores = ExploracionFisicaCuerpos[4];
        var ExploracionFisicaCuerpoPiel = ExploracionFisicaCuerpos[5];

        var ExploracionFisicaOjoIzquierdo = ExploracionFisicaOjos[1];
        var ExploracionFisicaOjoDerecho = ExploracionFisicaOjos[0];

        document.getElementById('IdPeso').value = ExploracionFisica.Peso;
        document.getElementById('IdTalla').value = ExploracionFisica.Talla;
        document.getElementById('IdImc').value = ExploracionFisica.IMC;
        document.getElementById('IdTA').value = ExploracionFisica.TA;
        document.getElementById('idFC').value = ExploracionFisica.FC;
        document.getElementById('IdFR').value = ExploracionFisica.FR;
        document.getElementById('IdTemperatura').value = ExploracionFisica.Temperatura;
        document.getElementById('IdSao2').value = ExploracionFisica.Sao2;
        document.getElementById('IdEvaluacionIshihara').value = ExploracionFisica.EvaluacionIshihara;


        document.getElementById('CabezaCuelloHallazgos').value = ExploracionFisicaCuerpoCabeza.Hallazgos;
        document.getElementById('CabezaCuelloObservacionesFisico').value = ExploracionFisicaCuerpoCabeza.Observaciones;

        document.getElementById('ToraxHallazgos').value = ExploracionFisicaCuerpoTorax.Hallazgos;
        document.getElementById('ToraxObservacionesFisico').value = ExploracionFisicaCuerpoTorax.Observaciones;

        document.getElementById('AbdomenHallazgos').value = ExploracionFisicaCuerpoAbdomen.Hallazgos;
        document.getElementById('AbdomenObservacionesFisico').value = ExploracionFisicaCuerpoAbdomen.Observaciones;

        document.getElementById('ExtremidadessuperioresHallazgos').value = ExploracionFisicaCuerpoExtremidadesSuperiores.Hallazgos;
        document.getElementById('ExtremidadessuperioresObservacionesFisico').value = ExploracionFisicaCuerpoExtremidadesSuperiores.Observaciones;

        document.getElementById('ExtremidadesinferioresHallazgos').value = ExploracionFisicaCuerpoExtremidadesInferiores.Hallazgos;
        document.getElementById('ExtremidadesinferioresObservacionesFisico').value = ExploracionFisicaCuerpoExtremidadesInferiores.Observaciones;

        document.getElementById('PielyanexosHallazgos').value = ExploracionFisicaCuerpoPiel.Hallazgos;
        document.getElementById('PielyanexosObservacionesFisico').value = ExploracionFisicaCuerpoPiel.Observaciones;

        document.getElementById('OjoderechoSinLentes').value = ExploracionFisicaOjoDerecho.SinLentes;
        document.getElementById('OjoderechoCampoVisual').value = ExploracionFisicaOjoDerecho.CampoVisual;
        document.getElementById('OjoderechoCorreguido').value = ExploracionFisicaOjoDerecho.Corregido;
        document.getElementById('OjoderechoVCromatica').value = ExploracionFisicaOjoDerecho.Vcromatica;

        document.getElementById('OjoizquierdoSinLentes').value = ExploracionFisicaOjoIzquierdo.SinLentes;
        document.getElementById('OjoizquierdoCampoVisual').value = ExploracionFisicaOjoIzquierdo.CampoVisual;
        document.getElementById('OjoizquierdoCorreguido').value = ExploracionFisicaOjoIzquierdo.Corregido;
        document.getElementById('OjoizquierdoVCromatica').value = ExploracionFisicaOjoIzquierdo.Vcromatica;
    }
}


function limpiaCamposHistoria() {
    // Ficha de identificación (1)  
    $("input[name='tipoHistoria']")[0].checked = true;
    //document.getElementById('IdFechaRealizacion').value = "";

    //1.-Actividad laboral
    document.getElementById('IdEdadInicioTrabajo').value = "";
    document.getElementById('IdActividadesExtralaborales').value = "";

    var countLaborales = document.getElementById('idCountExposicionTrabajo').value;
    var countExpol = 1;

    for (var i = 0; i < countLaborales; i++) {

        if (document.getElementById('empresaActividad' + countExpol) != null) {
            if (i > 0) {
                remove_actividad_fields(countExpol);
            }
            else {
                document.getElementById('empresaActividad' + countExpol).value = "";
                document.getElementById('puestoActividad' + countExpol).value = "";
                document.getElementById('tiempoActividad' + countExpol).value = "";
                document.getElementById('antecedenteActividad' + countExpol).value = "";
            }
        }
        else {
            i = i - 1;
        }
        countExpol = countExpol + 1;
    }
    document.getElementById('idCountExposicionTrabajo').value = 1;//Reinicio

    //2.-Exposicion agentes en el trabajo
    //fisicos  
    $("input[name='Ruido']")[0].checked = true;
    document.getElementById('RuidoAnios').value = "N/A";
    document.getElementById('RuidoHora').value = "N/A";
    document.getElementById("RuidoEpp").checked = false;
    document.getElementById('RuidoVigMe').checked = false;

    $("input[name='Iluminacion']")[0].checked = true;
    document.getElementById('IluminacionAnios').value = "N/A";
    document.getElementById('IluminacionHora').value = "N/A";
    document.getElementById('IluminacionEpp').checked = false;
    document.getElementById('IluminacionVigMe').checked = false;

    $("input[name='TemperaturasExtremas']")[0].checked = true;
    document.getElementById('TemperaturasExtremasAnios').value = "N/A";
    document.getElementById('TemperaturasExtremasHora').value = "N/A";
    document.getElementById('TemperaturasExtremasEpp').checked = false;
    document.getElementById('TemperaturasExtremasVigMe').checked = false;

    $("input[name='Vibraciones']")[0].checked = true;
    document.getElementById('VibracionesAnios').value = "N/A";
    document.getElementById('VibracionesHora').value = "N/A";
    document.getElementById('VibracionesEpp').checked = false;
    document.getElementById('VibracionesVigMe').checked = false;

    $("input[name='Radiaciones']")[0].checked = true;
    document.getElementById('RadiacionesAnios').value = "N/A";
    document.getElementById('RadiacionesHora').value = "N/A";
    document.getElementById('RadiacionesEpp').checked = false;
    document.getElementById('RadiacionesVigMe').checked = false;

    //Quimicos
    $("input[name='Neblinas']")[0].checked = true;
    document.getElementById('NeblinasAnios').value = "N/A";
    document.getElementById('NeblinasHora').value = "N/A";
    document.getElementById('NeblinasEpp').checked = false;
    document.getElementById('NeblinasVigMe').checked = false;

    $("input[name='Humos']")[0].checked = true;
    document.getElementById('HumosAnios').value = "N/A";
    document.getElementById('HumosHora').value = "N/A";
    document.getElementById('HumosEpp').checked = false;
    document.getElementById('HumosVigMe').checked = false;

    $("input[name='Polvos']")[0].checked = true;
    document.getElementById('PolvosAnios').value = "N/A";
    document.getElementById('PolvosHora').value = "N/A";
    document.getElementById('PolvosEpp').checked = false;;
    document.getElementById('PolvosVigMe').checked = false;

    $("input[name='Liquidos']")[0].checked = true;
    document.getElementById('LiquidosAnios').value = "N/A";
    document.getElementById('LiquidosHora').value = "N/A";
    document.getElementById('LiquidosEpp').checked = false;
    document.getElementById('LiquidosVigMe').checked = false;

    $("input[name='Gasesyvapores']")[0].checked = true;
    document.getElementById('GasesyvaporesAnios').value = "N/A";
    document.getElementById('GasesyvaporesHora').value = "N/A";
    document.getElementById('GasesyvaporesEpp').checked = false;
    document.getElementById('GasesyvaporesVigMe').checked = false;

    $("input[name='Contactoconproductoquimico']")[0].checked = true;
    document.getElementById('ContactoconproductoquimicoAnios').value = "N/A";
    document.getElementById('ContactoconproductoquimicoHora').value = "N/A";
    document.getElementById('ContactoconproductoquimicoEpp').checked = false;
    document.getElementById('ContactoconproductoquimicoVigMe').checked = false;

    //Biologicos
    $("input[name='Microorganismospatogenos']")[0].checked = true;
    document.getElementById('MicroorganismospatogenosAnios').value = "N/A";
    document.getElementById('MicroorganismospatogenosHora').value = "N/A";
    document.getElementById('MicroorganismospatogenosEpp').checked = false;
    document.getElementById('MicroorganismospatogenosVigMe').checked = false;

    $("input[name='Fluidoscorporales']")[0].checked = true;
    document.getElementById('FluidoscorporalesAnios').value = "N/A";
    document.getElementById('FluidoscorporalesHora').value = "N/A";
    document.getElementById('FluidoscorporalesEpp').checked = false;
    document.getElementById('FluidoscorporalesVigMe').checked = false;

    //Ergonómicos
    $("input[name='Sentadotiempoprolongado']")[0].checked = true;
    document.getElementById('SentadotiempoprolongadoAnios').value = "N/A";
    document.getElementById('SentadotiempoprolongadoHora').value = "N/A";
    document.getElementById('SentadotiempoprolongadoEpp').checked = false;
    document.getElementById('SentadotiempoprolongadoVigMe').checked = false;

    $("input[name='Depietiempoprolongado']")[0].checked = true;
    document.getElementById('DepietiempoprolongadoAnios').value = "N/A";
    document.getElementById('DepietiempoprolongadoHora').value = "N/A";
    document.getElementById('DepietiempoprolongadoEpp').checked = false;
    document.getElementById('DepietiempoprolongadoVigMe').checked = false;

    $("input[name='Movimientosrepetitivos']")[0].checked = true;
    document.getElementById('MovimientosrepetitivosAnios').value = "N/A";
    document.getElementById('MovimientosrepetitivosHora').value = "N/A";
    document.getElementById('MovimientosrepetitivosEpp').checked = false;
    document.getElementById('MovimientosrepetitivosVigMe').checked = false;

    $("input[name='Posicionesforzadas']")[0].checked = true;
    document.getElementById('PosicionesforzadasAnios').value = "N/A";
    document.getElementById('PosicionesforzadasHora').value = "N/A";
    document.getElementById('PosicionesforzadasEpp').checked = false;
    document.getElementById('PosicionesforzadasVigMe').checked = false;

    $("input[name='Levantamientodecargas']")[0].checked = true;
    document.getElementById('LevantamientodecargasAnios').value = "N/A";
    document.getElementById('LevantamientodecargasHora').value = "N/A";
    document.getElementById('LevantamientodecargasEpp').checked = false;
    document.getElementById('LevantamientodecargasVigMe').checked = false;

    //Psicosociales
    $("input[name='Sobrecargalaboral']")[0].checked = true;
    document.getElementById('SobrecargalaboralAnios').value = "N/A";
    document.getElementById('SobrecargalaboralHora').value = "N/A";
    document.getElementById('SobrecargalaboralEpp').checked = false;
    document.getElementById('SobrecargalaboralVigMe').checked = false;

    $("input[name='Turnos']")[0].checked = true;
    document.getElementById('TurnosAnios').value = "N/A";
    document.getElementById('TurnosHora').value = "N/A";
    document.getElementById('TurnosEpp').checked = false;
    document.getElementById('TurnosVigMe').checked = false;

    //Mecánicos
    $("input[name='Caidas']")[0].checked = true;
    document.getElementById('CaidasAnios').value = "N/A";
    document.getElementById('CaidasHora').value = "N/A";
    document.getElementById('CaidasEpp').checked = false;
    document.getElementById('CaidasVigMe').checked = false;

    $("input[name='Herramientamanual']")[0].checked = true;
    document.getElementById('HerramientamanualAnios').value = "N/A";
    document.getElementById('HerramientamanualHora').value = "N/A";
    document.getElementById('HerramientamanualEpp').checked = false;
    document.getElementById('HerramientamanualVigMe').checked = false;

    $("input[name='Maquinas']")[0].checked = true;
    document.getElementById('MaquinasAnios').value = "N/A";
    document.getElementById('MaquinasHora').value = "N/A";
    document.getElementById('MaquinasEpp').checked = false;
    document.getElementById('MaquinasVigMe').checked = false;

    $("input[name='Proyecciones']")[0].checked = true;
    document.getElementById('ProyeccionesAnios').value = "N/A";
    document.getElementById('ProyeccionesHora').value = "N/A";
    document.getElementById('ProyeccionesEpp').checked = false;
    document.getElementById('ProyeccionesVigMe').checked = false;

    //Historia familiar (3)   
    document.getElementById('CardiovascularesAbuelo').checked = false;
    document.getElementById('CardiovascularesPadre').checked = false;
    document.getElementById('CardiovascularesHermano').checked = false;
    document.getElementById('CardiovascularesHijo').checked = false;
    document.getElementById('CardiovascularesOtros').value = "";
    document.getElementById('CardiovascularesComentario').value = "";

    document.getElementById('Diabetestipo1o2Abuelo').checked = false;
    document.getElementById('Diabetestipo1o2Padre').checked = false;
    document.getElementById('Diabetestipo1o2Hermano').checked = false;
    document.getElementById('Diabetestipo1o2Hijo').checked = false;
    document.getElementById('Diabetestipo1o2Otros').value = "";
    document.getElementById('Diabetestipo1o2Comentario').value = "";

    document.getElementById('InmunologicosAbuelo').checked = false;
    document.getElementById('InmunologicosPadre').checked = false;
    document.getElementById('InmunologicosHermano').checked = false;
    document.getElementById('InmunologicosHijo').checked = false;
    document.getElementById('InmunologicosOtros').value = "";
    document.getElementById('InmunologicosComentario').value = "";

    document.getElementById('EpilepticosAbuelo').checked = false;
    document.getElementById('EpilepticosPadre').checked = false;
    document.getElementById('EpilepticosHermano').checked = false;
    document.getElementById('EpilepticosHijo').checked = false;
    document.getElementById('EpilepticosOtros').value = "";
    document.getElementById('EpilepticosComentario').value = "";

    document.getElementById('OncologicosAbuelo').checked = false;
    document.getElementById('OncologicosPadre').checked = false;
    document.getElementById('OncologicosHermano').checked = false;
    document.getElementById('OncologicosHijo').checked = false;
    document.getElementById('OncologicosOtros').value = "";
    document.getElementById('OncologicosComentario').value = "";

    document.getElementById('NeurologicosPsiquiatricosAbuelo').checked = false;
    document.getElementById('NeurologicosPsiquiatricosPadre').checked = false;
    document.getElementById('NeurologicosPsiquiatricosHermano').checked = false;
    document.getElementById('NeurologicosPsiquiatricosHijo').checked = false;
    document.getElementById('NeurologicosPsiquiatricosOtros').value = "";
    document.getElementById('NeurologicosPsiquiatricosComentario').value = "";

    document.getElementById('MalformacionescongenitasAbuelo').checked = false;
    document.getElementById('MalformacionescongenitasPadre').checked = false;
    document.getElementById('MalformacionescongenitasHermano').checked = false;
    document.getElementById('MalformacionescongenitasHijo').checked = false;
    document.getElementById('MalformacionescongenitasOtros').value = "";
    document.getElementById('MalformacionescongenitasComentario').value = "";

    document.getElementById('EndocrinoAbuelo').checked = false;
    document.getElementById('EndocrinoPadre').checked = false;
    document.getElementById('EndocrinoHermano').checked = false;
    document.getElementById('EndocrinoHijo').checked = false;
    document.getElementById('EndocrinoOtros').value = "";
    document.getElementById('EndocrinoComentario').value = "";

    document.getElementById('OtrosAbuelo').checked = false;
    document.getElementById('OtrosPadre').checked = false;
    document.getElementById('OtrosHermano').checked = false;
    document.getElementById('OtrosHijo').checked = false;
    document.getElementById('OtrosOtros').value = "";
    document.getElementById('OtrosComentario').value = "";

    //Historia Personal (4)
    //1.-Antecedentes Personales
    $("input[name='NameHpDiabeticos']")[0].checked = true;
    document.getElementById('IdDiabeticoComentarios').value = "N/A";

    $("input[name='NameHpCardiovascular']")[0].checked = true;
    document.getElementById('IdCardiovascularesComentarios').value = "N/A";

    $("input[name='NameHpRenales']")[0].checked = true;
    document.getElementById('IdRenalesComentarios').value = "N/A";

    $("input[name='NameHpNeurologicos']")[0].checked = true;
    document.getElementById('IdNeurologicosComentarios').value = "N/A";

    $("input[name='NameHpOncologicos']")[0].checked = true;
    document.getElementById('IdOncologicosComentarios').value = "N/A";

    $("input[name='NameHpRespiratorios']")[0].checked = true;
    document.getElementById('IdRespiratoriosComentarios').value = "N/A";

    $("input[name='NameHpHipertensos']")[0].checked = true;
    document.getElementById('IdHipertensosComentarios').value = "N/A";

    $("input[name='NameHpTraumaticos']")[0].checked = true;
    document.getElementById('IdTraumaticosComentarios').value = "N/A";

    $("input[name='NameHpQuirurgicos']")[0].checked = true;
    document.getElementById('IdQuirurgicosComentarios').value = "N/A";

    $("input[name='NameHpEpilepticos']")[0].checked = true;
    document.getElementById('IdEpilepticosComentarios').value = "N/A";

    $("input[name='NameHpLumbalgias']")[0].checked = true;
    document.getElementById('IdLumbalgiasComentarios').value = "N/A";

    $("input[name='NameHpAlergicos']")[0].checked = true;
    document.getElementById('IdAlergicosComentarios').value = "N/A";

    $("input[name='NameHpOtros']")[0].checked = true;
    document.getElementById('IdOtrosComentarios').value = "N/A";

    //2.-Datos clinicos
    document.getElementById('ddlGrupoSanguineo').value = "0";
    $("input[name='NameTransfusiones']")[0].checked = true;

    $("input[name='NameMedicamento']")[0].checked = true;
    document.getElementById('IdMedicamentoCual').value = "";

    $("input[name='NameTabaquismo']")[0].checked = true;
    document.getElementById('IdNumeroCigarros').value = "";
    document.getElementById('IdAniosHabitoCigarros').value = "";
    document.getElementById('IdIndiceTabaquismo').value = "";
    document.getElementById('ddlExFumador').value = "0";

    $("input[name='NameAlcoholismo']")[0].checked = true;
    document.getElementById('ddlAlcoholismoCopa').value = "0";

    $("input[name='NameDroga']")[0].checked = true;
    document.getElementById('IdDrogaTipo').value = "";
    document.getElementById('IdDrogaTiempo').value = "";

    $("input[name='NameLesiones']")[0].checked = true;

    document.getElementById('IdLesionesDeporte').checked = false;
    document.getElementById('IdLesionesHogar').checked = false;
    document.getElementById('IdLesionesTrabajo').checked = false;
    document.getElementById('IdLesionesViaPublica').checked = false;
    document.getElementById('IdLesionesSecuelas').value = "";

    $("input[name='NameEjercicio']")[0].checked = true;
    document.getElementById('IdEjercicioCual').value = "";
    document.getElementById('IdEjercicioFrecuencia').value = "";

    document.getElementById('IdEjercicioObservaciones').value = "";

    //3.-Gineobstetricos
    document.getElementById('IdMenarcaGinecoObsteticros').value = "";
    document.getElementById('IdRitmoEspecifiqueGinecoObsteticros').value = "";
    document.getElementById('IdDismenorreaGinecoObsteticros').value = "";
    document.getElementById('IdIncapacidadesGinecoObsteticros').value = "";
    document.getElementById('IdDiasGinecoObsteticros').value = "";
    document.getElementById('IdFurGinecoObsteticros').value = "";
    document.getElementById('IdGestasGinecoObsteticros').value = "";
    document.getElementById('IdPartosGinecoObsteticros').value = "";
    document.getElementById('IdCesareasGinecoObsteticros').value = "";
    document.getElementById('IdAbortosGinecoObsteticros').value = "";
    document.getElementById('IdPlanificacionFamiliarGinecoObsteticros').value = "";

    //Incapacidades (5)
    //1.-Riesgo de trabajo 
    var countRiesgo = document.getElementById('idCountIncapacidadRiesgo').value;
    var count = 0;
    for (var i = 0; i < countRiesgo; i++) {
        count = count + 1;
        if (i > 0) {
            if (document.getElementById('diagnosticoRiesgo' + count) != null) {
                remove_riesgo_fields(count);
            }
            else {
                i = i - 1;
            }
        }
        else {
            $("input[name='tipoRiesgoSino" + count + "']")[0].checked = true;
            document.getElementById('diagnosticoRiesgo' + count).value = "";
            document.getElementById('IppRiesgo' + count).value = "";
            document.getElementById('anoRiesgo' + count).value = "";
            document.getElementById('duracionRiesgo' + count).value = "";
            document.getElementById('descripcionRiesgo' + count).value = "";
        }
    }
    document.getElementById('idCountIncapacidadRiesgo').value = 1;//Reinicio

    //2.-Enfermedad general
    var countEnfermedad = document.getElementById('idCountIncapacidadEnfermedad').value;
    var countE = 0;

    for (var i = 0; i < countEnfermedad; i++) {
        var countE = countE + 1;
        if (i >= 1) {

            if (document.getElementById('diagnosticoEnfermedad' + countE) != null) {
                remove_enfermedad_fields(countE);
            }
            else {
                i = i - 1;
            }
        }
        else {
            $("input[name='tipoEnfermedadSino" + countE + "']")[0].checked = true;
            document.getElementById('diagnosticoEnfermedad' + countE).value = "";
            document.getElementById('InvalidezEnfermedad' + countE).value = "";
            document.getElementById('anoEnfermedad' + countE).value = "";
            document.getElementById('duracionEnfermedad' + countE).value = "";
            document.getElementById('descripcionEnfermedad' + countE).value = "";
        }
    }
    document.getElementById('idCountIncapacidadEnfermedad').value = 1;//Reinicio

    //Signos y sintomas (6)
    document.getElementById('RespiratorioSignoSintoma').value = "";
    document.getElementById('RespiratorioTiempoEvolucion').value = "";
    document.getElementById('RespiratorioObservacionesSignoSintoma').value = "";

    document.getElementById('DigestivoSignoSintoma').value = "";
    document.getElementById('DigestivoTiempoEvolucion').value = "";
    document.getElementById('DigestivoObservacionesSignoSintoma').value = "";

    document.getElementById('CardiovascularSignoSintoma').value = "";
    document.getElementById('CardiovascularTiempoEvolucion').value = "";
    document.getElementById('CardiovascularObservacionesSignoSintoma').value = "";

    document.getElementById('GenitourinarioSignoSintoma').value = "";
    document.getElementById('GenitourinarioTiempoEvolucion').value = "";
    document.getElementById('GenitourinarioObservacionesSignoSintoma').value = "";

    document.getElementById('EndocrinoSignoSintoma').value = "";
    document.getElementById('EndocrinoTiempoEvolucion').value = "";
    document.getElementById('EndocrinoObservacionesSignoSintoma').value = "";

    document.getElementById('HematopoyeticoylinfaticoTiempoEvolucion').value = "";
    document.getElementById('HematopoyeticoylinfaticoObservacionesSignoSintoma').value = "";
    document.getElementById('HematopoyeticoylinfaticoSignoSintoma').value = "";

    document.getElementById('PielyanexosSignoSintoma').value = "";
    document.getElementById('PielyanexosTiempoEvolucion').value = "";
    document.getElementById('PielyanexosObservacionesSignoSintoma').value = "";

    document.getElementById('MusculoesqueleticoSignoSintoma').value = "";
    document.getElementById('MusculoesqueleticoTiempoEvolucion').value = "";
    document.getElementById('MusculoesqueleticoObservacionesSignoSintoma').value = "";

    document.getElementById('NerviosoSignoSintoma').value = "";
    document.getElementById('NerviosoTiempoEvolucion').value = "";
    document.getElementById('NerviosoObservacionesSignoSintoma').value = "";

    document.getElementById('OrganosdelossentidosSignoSintoma').value = "";
    document.getElementById('OrganosdelossentidosTiempoEvolucion').value = "";
    document.getElementById('OrganosdelossentidosObservacionesSignoSintoma').value = "";

    document.getElementById('EsferapsiquicaSignoSintoma').value = "";
    document.getElementById('EsferapsiquicaTiempoEvolucion').value = "";
    document.getElementById('EsferapsiquicaObservacionesSignoSintoma').value = "";

    document.getElementById('SintomasgeneralesSignoSintoma').value = "";
    document.getElementById('SintomasgeneralesTiempoEvolucion').value = "";
    document.getElementById('SintomasgeneralesObservacionesSignoSintoma').value = "";

    //Exploracion física (7)
    document.getElementById('IdPeso').value = "";
    document.getElementById('IdTalla').value = "";
    document.getElementById('IdImc').value = "";
    document.getElementById('IdTA').value = "";
    document.getElementById('idFC').value = "";
    document.getElementById('IdFR').value = "";
    document.getElementById('IdTemperatura').value = "";
    document.getElementById('IdSao2').value = "";
    document.getElementById('IdEvaluacionIshihara').value = "";

    document.getElementById('CabezaCuelloHallazgos').value = "";
    document.getElementById('CabezaCuelloObservacionesFisico').value = "";

    document.getElementById('ToraxHallazgos').value = "";
    document.getElementById('ToraxObservacionesFisico').value = "";

    document.getElementById('AbdomenHallazgos').value = "";
    document.getElementById('AbdomenObservacionesFisico').value = "";

    document.getElementById('ExtremidadessuperioresHallazgos').value = "";
    document.getElementById('ExtremidadessuperioresObservacionesFisico').value = "";

    document.getElementById('ExtremidadesinferioresHallazgos').value = "";
    document.getElementById('ExtremidadesinferioresObservacionesFisico').value = "";

    document.getElementById('PielyanexosHallazgos').value = "";
    document.getElementById('PielyanexosObservacionesFisico').value = "";

    document.getElementById('OjoderechoSinLentes').value = "";
    document.getElementById('OjoderechoCampoVisual').value = "";
    document.getElementById('OjoderechoCorreguido').value = "";
    document.getElementById('OjoderechoVCromatica').value = "";

    document.getElementById('OjoizquierdoSinLentes').value = "";
    document.getElementById('OjoizquierdoCampoVisual').value = "";
    document.getElementById('OjoizquierdoCorreguido').value = "";
    document.getElementById('OjoizquierdoVCromatica').value = "";

    //Auxiliares Diganostico (8)


    //1.-Gabinete
    $("input[name='NameGabineteRadiografia']")[0].checked = true;
    document.getElementById('IdGabineteRadiografiaHallazgos').value = "";

    $("input[name='NameGabineteRxAP']")[0].checked = true;
    document.getElementById('IdGabineteRxAPHallazgos').value = "";

    $("input[name='NameGabineteAudiometria']")[0].checked = true;
    document.getElementById('IdGabineteAudiometriaHallazgos').value = "";

    $("input[name='NameGabineteEspirometria']")[0].checked = true;
    document.getElementById('IdGabineteEspirometriaHallazgos').value = "";

    $("input[name='NameGabineteEkg']")[0].checked = true;
    document.getElementById('IdGabineteEkgHallazgos').value = "";

    //2.-Laboratorio
    $("input[name='NameLaboratorioBiometria']")[0].checked = true;
    document.getElementById('IdLaboratorioBiometriaHallazgos').value = "";

    $("input[name='NameLaboratorioQuimica']")[0].checked = true;
    document.getElementById('IdLaboratorioQuimicaHallazgos').value = "";

    $("input[name='NameLaboratorioExamen']")[0].checked = true;
    document.getElementById('IdLaboratorioExamenHallazgos').value = "";

    $("input[name='NameLaboratorioAntidoping']")[0].checked = true;
    document.getElementById('IdLaboratorioAntidopingHallazgos').value = "";

    //Diagnostico (9)
    document.getElementById('IdEtiologico').value = "";
    document.getElementById('ddlResultadoClinico').value = "0";
    document.getElementById('IdNosologico').value = "";
    document.getElementById('IdOtros').value = "";

    //Resultados  (10)
    $("input[name='NameTipoResultado']")[0].checked = true;
    document.getElementById('ddlCriterioNoCompatibilidad').value = "0";
    document.getElementById('ddlGradoSalud').value = "0";
    document.getElementById('ddlSubGradoSalud').value = "0";
    document.getElementById('IdPronosticoVida').value = "";
    document.getElementById('IdPronosticoFuncion').value = "";
    document.getElementById('IdPronosticoTrabajo').value = "";
    document.getElementById('IdPronosticoComentarios').value = "";

    //Recomendaciones  (11)
    document.getElementById('IdRecomendacionesUno').value = "";
    document.getElementById('IdRecomendacionesDos').value = "";
    document.getElementById('IdRecomendacionesTres').value = "";
    document.getElementById('IdRecomendacionesCuatro').value = "";
    document.getElementById('IdRecomendacionesCinco').value = "";
}


function limpiaNoMedicamento() {
    document.getElementById('IdMedicamentoCual').value = "";
}

function limpiaNoTabaquismo() {
    document.getElementById('IdNumeroCigarros').value = "";
    document.getElementById('IdAniosHabitoCigarros').value = "";
    document.getElementById('IdIndiceTabaquismo').value = "";
    document.getElementById('ddlExFumador').value = "0";
}



function limpiaNoAlcoholismo() {
    document.getElementById('ddlAlcoholismoCopa').value = "0";
}

function limpiaNoDrogas() {
    document.getElementById('IdDrogaTipo').value = "";
    document.getElementById('IdDrogaTiempo').value = "";
}


function limpiaNoLesiones() {
    document.getElementById('IdLesionesDeporte').checked = false;
    document.getElementById('IdLesionesHogar').checked = false;
    document.getElementById('IdLesionesTrabajo').checked = false;
    document.getElementById('IdLesionesViaPublica').checked = false;
    document.getElementById('IdLesionesSecuelas').value = "";
}

function limpiaNoEjercicios() {
    document.getElementById('IdEjercicioCual').value = "";
    document.getElementById('IdEjercicioFrecuencia').value = "";

}

function limpiaNoResultados() {
    document.getElementById('ddlCriterioNoCompatibilidad').value = "0";
}

function limpiaAsignaExposicionSi(modulo) {

    switch (modulo) {
        case 0:
            //fisicos

            document.getElementById('RuidoAnios').value = "";
            document.getElementById('RuidoHora').value = "";
            document.getElementById("RuidoEpp").checked = false;
            document.getElementById('RuidoVigMe').checked = false;
            break;
        case 1:
            document.getElementById('IluminacionAnios').value = "";
            document.getElementById('IluminacionHora').value = "";
            document.getElementById('IluminacionEpp').checked = false;
            document.getElementById('IluminacionVigMe').checked = false;

            break;
        case 2:

            document.getElementById('TemperaturasExtremasAnios').value = "";
            document.getElementById('TemperaturasExtremasHora').value = "";
            document.getElementById('TemperaturasExtremasEpp').checked = false;
            document.getElementById('TemperaturasExtremasVigMe').checked = false;

            break;
        case 3:
            document.getElementById('VibracionesAnios').value = "";
            document.getElementById('VibracionesHora').value = "";
            document.getElementById('VibracionesEpp').checked = false;
            document.getElementById('VibracionesVigMe').checked = false;
            break;
        case 4:
            document.getElementById('RadiacionesAnios').value = "";
            document.getElementById('RadiacionesHora').value = "";
            document.getElementById('RadiacionesEpp').checked = false;
            document.getElementById('RadiacionesVigMe').checked = false;

            break;
        case 5:
            //Quimicos

            document.getElementById('NeblinasAnios').value = "";
            document.getElementById('NeblinasHora').value = "";
            document.getElementById('NeblinasEpp').checked = false;
            document.getElementById('NeblinasVigMe').checked = false;
            break;
        case 6:
            document.getElementById('HumosAnios').value = "";
            document.getElementById('HumosHora').value = "";
            document.getElementById('HumosEpp').checked = false;
            document.getElementById('HumosVigMe').checked = false;
            break;
        case 7:
            document.getElementById('PolvosAnios').value = "";
            document.getElementById('PolvosHora').value = "";
            document.getElementById('PolvosEpp').checked = false;
            document.getElementById('PolvosVigMe').checked = false;
            break;
        case 8:
            document.getElementById('LiquidosAnios').value = "";
            document.getElementById('LiquidosHora').value = "";
            document.getElementById('LiquidosEpp').checked = false;
            document.getElementById('LiquidosVigMe').checked = false;

            break;
        case 9:
            document.getElementById('GasesyvaporesAnios').value = "";
            document.getElementById('GasesyvaporesHora').value = "";
            document.getElementById('GasesyvaporesEpp').checked = false;
            document.getElementById('GasesyvaporesVigMe').checked = false;
            break;
        case 10:
            document.getElementById('ContactoconproductoquimicoAnios').value = "";
            document.getElementById('ContactoconproductoquimicoHora').value = "";
            document.getElementById('ContactoconproductoquimicoEpp').checked = false;
            document.getElementById('ContactoconproductoquimicoVigMe').checked = false;
            break;
        case 11:
            //Biologicos

            document.getElementById('MicroorganismospatogenosAnios').value = "";
            document.getElementById('MicroorganismospatogenosHora').value = "";
            document.getElementById('MicroorganismospatogenosEpp').checked = false;
            document.getElementById('MicroorganismospatogenosVigMe').checked = false;
            break;
        case 12:
            document.getElementById('FluidoscorporalesAnios').value = "";
            document.getElementById('FluidoscorporalesHora').value = "";
            document.getElementById('FluidoscorporalesEpp').checked = false;
            document.getElementById('FluidoscorporalesVigMe').checked = false;
            break;
        case 13:
            //Ergonómicos

            document.getElementById('SentadotiempoprolongadoAnios').value = "";
            document.getElementById('SentadotiempoprolongadoHora').value = "";
            document.getElementById('SentadotiempoprolongadoEpp').checked = false;
            document.getElementById('SentadotiempoprolongadoVigMe').checked = false;

            break;
        case 14:
            document.getElementById('DepietiempoprolongadoAnios').value = "";
            document.getElementById('DepietiempoprolongadoHora').value = "";
            document.getElementById('DepietiempoprolongadoEpp').checked = false;
            document.getElementById('DepietiempoprolongadoVigMe').checked = false;
            break;
        case 15:
            document.getElementById('MovimientosrepetitivosAnios').value = "";
            document.getElementById('MovimientosrepetitivosHora').value = "";
            document.getElementById('MovimientosrepetitivosEpp').checked = false;
            document.getElementById('MovimientosrepetitivosVigMe').checked = false;

            break;
        case 16:
            document.getElementById('PosicionesforzadasAnios').value = "";
            document.getElementById('PosicionesforzadasHora').value = "";
            document.getElementById('PosicionesforzadasEpp').checked = false;
            document.getElementById('PosicionesforzadasVigMe').checked = false;

            break;
        case 17:
            document.getElementById('LevantamientodecargasAnios').value = "";
            document.getElementById('LevantamientodecargasHora').value = "";
            document.getElementById('LevantamientodecargasEpp').checked = false;
            document.getElementById('LevantamientodecargasVigMe').checked = false;
            break;
        case 18:
            //Psicosociales
            document.getElementById('SobrecargalaboralAnios').value = "";
            document.getElementById('SobrecargalaboralHora').value = "";
            document.getElementById('SobrecargalaboralEpp').checked = false;
            document.getElementById('SobrecargalaboralVigMe').checked = false;

            break;
        case 19:
            document.getElementById('TurnosAnios').value = "";
            document.getElementById('TurnosHora').value = "";
            document.getElementById('TurnosEpp').checked = false;
            document.getElementById('TurnosVigMe').checked = false;
            break;
        case 20:
            //Mecánicos

            document.getElementById('CaidasAnios').value = "";
            document.getElementById('CaidasHora').value = "";
            document.getElementById('CaidasEpp').checked = false;
            document.getElementById('CaidasVigMe').checked = false;
            break;
        case 21:
            document.getElementById('HerramientamanualAnios').value = "";
            document.getElementById('HerramientamanualHora').value = "";
            document.getElementById('HerramientamanualEpp').checked = false;
            document.getElementById('HerramientamanualVigMe').checked = false;
            break;
        case 22:
            document.getElementById('MaquinasAnios').value = "";
            document.getElementById('MaquinasHora').value = "";
            document.getElementById('MaquinasEpp').checked = false;
            document.getElementById('MaquinasVigMe').checked = false;
            break;
        case 23:
            document.getElementById('ProyeccionesAnios').value = "";
            document.getElementById('ProyeccionesHora').value = "";
            document.getElementById('ProyeccionesEpp').checked = false;
            document.getElementById('ProyeccionesVigMe').checked = false;
            break;

    }
}

function limpiaAsignaExposicionNo(modulo) {

    switch (modulo) {
        case 0:
            //fisicos

            document.getElementById('RuidoAnios').value = "N/A";
            document.getElementById('RuidoHora').value = "N/A";
            document.getElementById("RuidoEpp").checked = false;
            document.getElementById('RuidoVigMe').checked = false;
            break;
        case 1:
            document.getElementById('IluminacionAnios').value = "N/A";
            document.getElementById('IluminacionHora').value = "N/A";
            document.getElementById('IluminacionEpp').checked = false;
            document.getElementById('IluminacionVigMe').checked = false;

            break;
        case 2:

            document.getElementById('TemperaturasExtremasAnios').value = "N/A";
            document.getElementById('TemperaturasExtremasHora').value = "N/A";
            document.getElementById('TemperaturasExtremasEpp').checked = false;
            document.getElementById('TemperaturasExtremasVigMe').checked = false;

            break;
        case 3:
            document.getElementById('VibracionesAnios').value = "N/A";
            document.getElementById('VibracionesHora').value = "N/A";
            document.getElementById('VibracionesEpp').checked = false;
            document.getElementById('VibracionesVigMe').checked = false;
            break;
        case 4:
            document.getElementById('RadiacionesAnios').value = "N/A";
            document.getElementById('RadiacionesHora').value = "N/A";
            document.getElementById('RadiacionesEpp').checked = false;
            document.getElementById('RadiacionesVigMe').checked = false;

            break;
        case 5:
            //Quimicos

            document.getElementById('NeblinasAnios').value = "N/A";
            document.getElementById('NeblinasHora').value = "N/A";
            document.getElementById('NeblinasEpp').checked = false;
            document.getElementById('NeblinasVigMe').checked = false;
            break;
        case 6:
            document.getElementById('HumosAnios').value = "N/A";
            document.getElementById('HumosHora').value = "N/A";
            document.getElementById('HumosEpp').checked = false;
            document.getElementById('HumosVigMe').checked = false;
            break;
        case 7:
            document.getElementById('PolvosAnios').value = "N/A";
            document.getElementById('PolvosHora').value = "N/A";
            document.getElementById('PolvosEpp').checked = false;
            document.getElementById('PolvosVigMe').checked = false;
            break;
        case 8:
            document.getElementById('LiquidosAnios').value = "N/A";
            document.getElementById('LiquidosHora').value = "N/A";
            document.getElementById('LiquidosEpp').checked = false;
            document.getElementById('LiquidosVigMe').checked = false;

            break;
        case 9:
            document.getElementById('GasesyvaporesAnios').value = "N/A";
            document.getElementById('GasesyvaporesHora').value = "N/A";
            document.getElementById('GasesyvaporesEpp').checked = false;
            document.getElementById('GasesyvaporesVigMe').checked = false;
            break;
        case 10:
            document.getElementById('ContactoconproductoquimicoAnios').value = "N/A";
            document.getElementById('ContactoconproductoquimicoHora').value = "N/A";
            document.getElementById('ContactoconproductoquimicoEpp').checked = false;
            document.getElementById('ContactoconproductoquimicoVigMe').checked = false;
            break;
        case 11:
            //Biologicos

            document.getElementById('MicroorganismospatogenosAnios').value = "N/A";
            document.getElementById('MicroorganismospatogenosHora').value = "N/A";
            document.getElementById('MicroorganismospatogenosEpp').checked = false;
            document.getElementById('MicroorganismospatogenosVigMe').checked = false;
            break;
        case 12:
            document.getElementById('FluidoscorporalesAnios').value = "N/A";
            document.getElementById('FluidoscorporalesHora').value = "N/A";
            document.getElementById('FluidoscorporalesEpp').checked = false;
            document.getElementById('FluidoscorporalesVigMe').checked = false;
            break;
        case 13:
            //Ergonómicos

            document.getElementById('SentadotiempoprolongadoAnios').value = "N/A";
            document.getElementById('SentadotiempoprolongadoHora').value = "N/A";
            document.getElementById('SentadotiempoprolongadoEpp').checked = false;
            document.getElementById('SentadotiempoprolongadoVigMe').checked = false;

            break;
        case 14:
            document.getElementById('DepietiempoprolongadoAnios').value = "N/A";
            document.getElementById('DepietiempoprolongadoHora').value = "N/A";
            document.getElementById('DepietiempoprolongadoEpp').checked = false;
            document.getElementById('DepietiempoprolongadoVigMe').checked = false;
            break;
        case 15:
            document.getElementById('MovimientosrepetitivosAnios').value = "N/A";
            document.getElementById('MovimientosrepetitivosHora').value = "N/A";
            document.getElementById('MovimientosrepetitivosEpp').checked = false;
            document.getElementById('MovimientosrepetitivosVigMe').checked = false;

            break;
        case 16:
            document.getElementById('PosicionesforzadasAnios').value = "N/A";
            document.getElementById('PosicionesforzadasHora').value = "N/A";
            document.getElementById('PosicionesforzadasEpp').checked = false;
            document.getElementById('PosicionesforzadasVigMe').checked = false;

            break;
        case 17:
            document.getElementById('LevantamientodecargasAnios').value = "N/A";
            document.getElementById('LevantamientodecargasHora').value = "N/A";
            document.getElementById('LevantamientodecargasEpp').checked = false;
            document.getElementById('LevantamientodecargasVigMe').checked = false;
            break;
        case 18:
            //Psicosociales
            document.getElementById('SobrecargalaboralAnios').value = "N/A";
            document.getElementById('SobrecargalaboralHora').value = "N/A";
            document.getElementById('SobrecargalaboralEpp').checked = false;
            document.getElementById('SobrecargalaboralVigMe').checked = false;

            break;
        case 19:
            document.getElementById('TurnosAnios').value = "N/A";
            document.getElementById('TurnosHora').value = "N/A";
            document.getElementById('TurnosEpp').checked = false;
            document.getElementById('TurnosVigMe').checked = false;
            break;
        case 20:
            //Mecánicos

            document.getElementById('CaidasAnios').value = "N/A";
            document.getElementById('CaidasHora').value = "N/A";
            document.getElementById('CaidasEpp').checked = false;
            document.getElementById('CaidasVigMe').checked = false;
            break;
        case 21:
            document.getElementById('HerramientamanualAnios').value = "N/A";
            document.getElementById('HerramientamanualHora').value = "N/A";
            document.getElementById('HerramientamanualEpp').checked = false;
            document.getElementById('HerramientamanualVigMe').checked = false;
            break;
        case 22:
            document.getElementById('MaquinasAnios').value = "N/A";
            document.getElementById('MaquinasHora').value = "N/A";
            document.getElementById('MaquinasEpp').checked = false;
            document.getElementById('MaquinasVigMe').checked = false;
            break;
        case 23:
            document.getElementById('ProyeccionesAnios').value = "N/A";
            document.getElementById('ProyeccionesHora').value = "N/A";
            document.getElementById('ProyeccionesEpp').checked = false;
            document.getElementById('ProyeccionesVigMe').checked = false;
            break;
    }
}

function limpiaAsignaHistoriaPersonalNo(modulo) {
    switch (modulo) {
        case 1:
            document.getElementById('IdDiabeticoComentarios').value = "N/A";
            break;
        case 2:
            document.getElementById('IdCardiovascularesComentarios').value = "N/A";
            break;
        case 3:
            document.getElementById('IdRenalesComentarios').value = "N/A";
            break;
        case 4:
            document.getElementById('IdNeurologicosComentarios').value = "N/A";
            break;
        case 5:
            document.getElementById('IdOncologicosComentarios').value = "N/A";
            break;
        case 6:
            document.getElementById('IdRespiratoriosComentarios').value = "N/A";
            break;
        case 7:
            document.getElementById('IdHipertensosComentarios').value = "N/A";
            break;
        case 8:
            document.getElementById('IdTraumaticosComentarios').value = "N/A";
            break;
        case 9:
            document.getElementById('IdQuirurgicosComentarios').value = "N/A";
            break;
        case 10:
            document.getElementById('IdEpilepticosComentarios').value = "N/A";
            break;
        case 11:
            document.getElementById('IdLumbalgiasComentarios').value = "N/A";
            break;
        case 12:
            document.getElementById('IdAlergicosComentarios').value = "N/A";
            break;
        case 13:
            document.getElementById('IdOtrosComentarios').value = "N/A";
            break;
    }
}


function limpiaAsignaHistoriaPersonalSi(modulo) {
    switch (modulo) {
        case 1:
            document.getElementById('IdDiabeticoComentarios').value = "";
            break;
        case 2:
            document.getElementById('IdCardiovascularesComentarios').value = "";
            break;
        case 3:
            document.getElementById('IdRenalesComentarios').value = "";
            break;
        case 4:
            document.getElementById('IdNeurologicosComentarios').value = "";
            break;
        case 5:
            document.getElementById('IdOncologicosComentarios').value = "";
            break;
        case 6:
            document.getElementById('IdRespiratoriosComentarios').value = "";
            break;
        case 7:
            document.getElementById('IdHipertensosComentarios').value = "";
            break;
        case 8:
            document.getElementById('IdTraumaticosComentarios').value = "";
            break;
        case 9:
            document.getElementById('IdQuirurgicosComentarios').value = "";
            break;
        case 10:
            document.getElementById('IdEpilepticosComentarios').value = "";
            break;
        case 11:
            document.getElementById('IdLumbalgiasComentarios').value = "";
            break;
        case 12:
            document.getElementById('IdAlergicosComentarios').value = "";
            break;
        case 13:
            document.getElementById('IdOtrosComentarios').value = "";
            break;
    }
}

function hiddenItem(id, archivoGabinete, posicion, archivoHidden) {
    //Se remueve el archivo en el areglo que contiene los archivos.
    $("#" + id).removeClass("uploadVisible").attr("name","");
    if (archivoGabinete.indexOf('archivoGabinete') >= 0) {
        var archivosAuxiliar = [];
        $.each(archivosGabinete, function (indice, valor) {
            if (indice + 1 != posicion) {
                archivosAuxiliar.push(valor);
            }
        });
        archivosGabinete = archivosAuxiliar;
    }
    if (archivoGabinete.indexOf('archivoLaboral') >= 0) {
        var archivosAuxiliar = [];
        $.each(archivosLaboratorio, function (indice, valor) {
            if (indice + 1 != posicion) {
                archivosAuxiliar.push(valor);
            }
        });
        archivosLaboratorio = archivosAuxiliar;
    }
    //else {
    //    document.getElementById(archivoGabinete).value = "";
    //    document.getElementById(archivoGabinete).name = "";
    //    $("#" + archivoGabinete).remove();
    //    var arregloAdjuntos = [];
    //    arregloAdjuntos = document.getElementById(archivoHidden).value.split(",");
    //    if (posicion == 1) {
    //        document.getElementById(archivoHidden).value = asignacionAdjunto(arregloAdjuntos, posicion);
    //    } else if (posicion == 2) {
    //        document.getElementById(archivoHidden).value = asignacionAdjunto(arregloAdjuntos, posicion);
    //    } else if (posicion == 3) {
    //        document.getElementById(archivoHidden).value = asignacionAdjunto(arregloAdjuntos, posicion);
    //    }
    //}
}

function hiddenHcPDf(id, archivoRecomendacion, posicion, archivoHidden) {
    document.getElementById('lblUploadFileHistoria').innerHTML = "Seleccione un archivo";
    $("#" + id).removeClass("uploadVisible");
    document.getElementById(archivoRecomendacion).value = "";
    document.getElementById(archivoRecomendacion).name = "";
    $("#" + archivoRecomendacion).remove();
    var arregloAdjuntos = [];
    archivoHistoriaPdf = [];
    document.getElementById(archivoHidden).value = "";
}

function asignacionAdjunto(arregloAdjuntos, posicionAdjunto) {
    var nuevoArregloAdjuntos = [];

    if (arregloAdjuntos.length == 3 && posicionAdjunto == 1) {
        nuevoArregloAdjuntos.push(arregloAdjuntos[1]);
        nuevoArregloAdjuntos.push(arregloAdjuntos[2]);
    } else if (arregloAdjuntos.length == 2 && posicionAdjunto == 1) {
        nuevoArregloAdjuntos.push(arregloAdjuntos[1]);
    } else if (arregloAdjuntos.length == 3 && posicionAdjunto == 2) {
        nuevoArregloAdjuntos.push(arregloAdjuntos[0]);
        nuevoArregloAdjuntos.push(arregloAdjuntos[2]);
    } else if (arregloAdjuntos.length == 2 && posicionAdjunto == 2) {
        nuevoArregloAdjuntos.push(arregloAdjuntos[0]);
    } else if (arregloAdjuntos.length == 3 && posicionAdjunto == 3) {
        nuevoArregloAdjuntos.push(arregloAdjuntos[0]);
        nuevoArregloAdjuntos.push(arregloAdjuntos[1]);
    }

    return nuevoArregloAdjuntos;
}

function generaPDFFinal() {

} 
/**
     * Get the current page length.
     *
     * @return {integer} Current page length. Note `-1` indicates that all records
     *   are to be shown.
     w
*/

function validaSesionColaboradorHistoria() {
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
                location.href = "./WfLogin.aspx?=2";
            }
        },
        error: function (err) {

        }
    });
}

//Funcion para enviar archivos.
//Se revisa si el contenido del arreglo es un texto o un archivo. si es texto se ignora, de lo contrario se envian los archivos que existan.
function fn_enviarArchivosHC(idHistoriaClinica, idTipoAuxiliar, dataArchivos) {
    var auxiliar = [];
    $.each(dataArchivos, function (indice, valor) {
        if (typeof (valor) != "string") {
            auxiliar.push(valor);
        }
    });
    if (auxiliar.length == 0) return;

    var Data = new FormData();
    $.each(auxiliar, function (indice, valor) {
        Data.append(indice, valor);
    });
    Data.append('idHistoriaClinica', idHistoriaClinica);
    Data.append('idTipoAuxiliar', idTipoAuxiliar);
    $.ajax({
        type: "POST",
        url: 'Servicios/ServiceHistoriaClinica.asmx/ingresaArchivosHC',
        contentType: false,
        dataType: 'xml',//Tipo de respuesta que devuelve el servicio
        processData: false,//no procesa envio ni respuesta (Se envia y recibe tal cual se generan los datos).
        data: Data,
        success: function (resultado) {
            return 'OK';
        },
        error: function (XMLHttpRequest, textStatus, errorThrown) {
            fn_MuestraMensaje("Ocurrió un error en carga de archivos, intente mas tarde. " + errorThrown);
        }
    });
}

function fn_MuestraMensaje(texto) {
    $("#IdMensajeHistoriaClinica").css('display', 'block');
    $("#IdMensaje").html(texto);
    $("#IdImagenHistoriaClinica").attr('src', 'AppTema/images/icon-ok80.png');
    $("#IdBotonAceptar").css('display', 'none');
    $("#IdBotonAceptarModificacion").css('display', 'block');
    $("#IdBotonSeguro").css('display', 'none');
    $("#IdBotonCancelar").css('display', 'none');
}

//Se consultan las configuraciones para historia clinica (extensiones permitidas y limite por archivo)
function fn_consultaConfiguracinGeneral() {
    $.ajax({
        type: 'POST',
        contentType: "application/json;charset=utf-8",
        async: false,
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServiceHistoriaClinica.asmx/ConfiguracionesGenerales',
        dataType: 'json',
        data: '{}',
        success: function (data) {
            var resultado = JSON.parse(data.d);
            $.each(resultado.Respuesta, function (llave, valor) {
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