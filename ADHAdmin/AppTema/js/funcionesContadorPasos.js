
/*----------------------------------------------------------------------------------------
Función que se encarga de ocultar y mostrar div's de Alta, Baja, Consulta y Modificación
-----------------------------------------------------------------------------------------*/
function muestraModuloContador() {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    switch (modulo) {
        case "Alta":
            document.getElementById("pnlAlta").style.display = 'block';
            document.getElementById("pnlBusqueda").style.display = 'none';
            document.getElementById("otraConsulta").style.display = 'none';
            break;
        case "Baja":
            document.getElementById("pnlAlta").style.display = 'none';
            document.getElementById("pnlBusqueda").style.display = 'block';
            document.getElementById("otraConsulta").style.display = 'none';
            llenarTablaBaja();
            break;
        case "Consulta":
            document.getElementById("pnlAlta").style.display = 'none';
            document.getElementById("pnlBusqueda").style.display = 'block';
            document.getElementById("otraConsulta").style.display = 'none';
            llenarTablaConsulta();
            break;
        case "Modificaciones":
            document.getElementById("pnlAlta").style.display = 'none';
            document.getElementById("pnlBusqueda").style.display = 'block';
            document.getElementById("otraConsulta").style.display = 'none';
            llenarTablaModificacion();
            break;
    }
}
/*-----------------------------------------------------------------------------------
Función que se encarga de agregar imagenes y función de borrar, consultar y madificar.
-------------------------------------------------------------------------------------*/
function validaModulo() {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    var parametrosModulo = [];

    switch (modulo) {
        case "Baja":
            parametrosModulo[0] = "AppTema/images/icon-borrar.png";
            parametrosModulo[1] = "borrarReto";
            break;
        case "Consulta":
            parametrosModulo[0] = "AppTema/imagenes/icon-consulta.png";
            parametrosModulo[1] = "obtenerRetoConsulta";
            break;
        case "Modificaciones":
            parametrosModulo[0] = "AppTema/imagenes/icon-editar.png";
            parametrosModulo[1] = "obtenerRetoModificar";
            break;
    }

    return parametrosModulo;
}
/*-------------------------------------------
Obtiene los datos para la acción de Consulta.
-------------------------------------------*/

function obtenerRetoConsulta(idReto) {
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServiceContadorPasos.asmx/ObtenerRetoPorId',
        dataType: 'json',
        data: JSON.stringify({ idReto: idReto }),
        success: function (data) {
            document.getElementById("lblTituloReto").textContent = data.d.NombreReto;
            $("#lblTituloReto").prop('readonly', true);
            document.getElementById("lblFechaInicio").textContent = data.d.FechaInicio;
            $("#lblFechaInicio").prop('readonly', true);
            document.getElementById("lblFechaFin").textContent = data.d.FechaFin;
            $("#lblFechaFin").prop('readonly', true);
            document.getElementById("lblCategoria").textContent = data.d.Categoria.DescCategoria;
            $("#lblCategoria").prop('readonly', true);
            document.getElementById("lblPremio").textContent = data.d.Premio;
            $("#lblPremio").prop('readonly', true);
            document.getElementById("lblDetallePremio").textContent = data.d.DescPremio;
            $("#lblDetallePremio").prop('readonly', true);
            document.getElementById("lblTipoReto").textContent = data.d.TipoReto.Descripcion;
            $("#lblTipoReto").prop('readonly', true);
            document.getElementById("lblMeta").textContent = data.d.ValorReto;
            $("#lblMeta").prop('readonly', true);
            $("#lblRetador").prop('readonly', true);
            document.getElementById("lblRetador").textContent = data.d.Retador;
            $("#lblTipoUsuario").prop('readonly', true);
            document.getElementById("lblTipoUsuario").textContent = data.d.DescTipoUsuario;
            $("#lblEstatus").prop('readonly', true);
            document.getElementById("lblEstatus").textContent = data.d.DescEstatus;
            document.getElementById("idReto").value = data.d.IdReto;
            document.getElementById("otraConsulta").style.display = 'block';
            document.getElementById("pnlBusqueda").style.display = 'none';
        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
        }
    });
}
/*--------------------------------------------
Obtiene los datos para la acción de Modificar.
--------------------------------------------*/

function obtenerRetoModificar(idReto) {
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServiceContadorPasos.asmx/ObtenerRetoPorId',
        dataType: 'json',
        data: JSON.stringify({ idReto: idReto }),
        success: function (data) {
            document.getElementById("txtTituloReto").value = data.d.NombreReto;
            document.getElementById("idRetoM").value = data.d.IdReto;
            if (data.d.DescEstatus === "Inactivo") {
                document.getElementById("txtFechaInicio").value = data.d.FechaInicio;
                document.getElementById("txtFechaFin").value = data.d.FechaFin;
                document.getElementById("botonesGuardar").style.display = 'none';
                document.getElementById("botonesModificacion").style.display = 'none';
                document.getElementById("botonesModificacionEstatus").style.display = 'block';
                document.getElementById("pnlAlta").style.display = 'block';
                document.getElementById("pnlBusqueda").style.display = 'none';
            } else {

                document.getElementById("txtFechaInicio").value = data.d.FechaInicio;
                $("#txtFechaInicio").prop('readonly', true);
                var datepickers = document.getElementsByClassName("add-on");
                datepickers[0].style.display = 'none';
                document.getElementById("txtFechaFin").value = data.d.FechaFin;
                datepickers[1].style.display = 'none';
                $("#txtFechaFin").prop('readonly', true);
                document.getElementById("botonesGuardar").style.display = 'none';
                document.getElementById("botonesModificacionEstatus").style.display = 'none';
                document.getElementById("botonesModificacion").style.display = 'block';

                document.getElementById("pnlAlta").style.display = 'block';
                document.getElementById("pnlBusqueda").style.display = 'none';
            }

            document.getElementById("ddlCategoria").value = data.d.Categoria.IdCategoria;
            document.getElementById("ddlCategoria").disabled = true;
            document.getElementById("txtPremio").value = data.d.Premio;
            document.getElementById("txtDetallePrermio").value = data.d.DescPremio;
            document.getElementById("ddlTipoReto").value = data.d.IdTipoReto;
            document.getElementById("ddlTipoReto").disabled = true;
            document.getElementById("txtMeta").value = data.d.ValorReto;
            $("#txtMeta").prop('readonly', true);

        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
        }
    });
}
/*----------------------------------------------
Llena seleccionable de catálogo de Tipo de reto.
----------------------------------------------*/

function cargarDdlTipoReto() {
    var tipoReto = document.getElementById("ddlTipoReto");
    var i = 0;
    var btnGuardar = document.getElementById("btnGuardar").disabled;
    btnGuardar = false;

    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServiceContadorPasos.asmx/ObtenerEntTipoReto',
        dataType: 'json',
        data: JSON.stringify({}),
        success: function (data) {
            data.d.forEach(function (element) {
                tipoReto.options[(i += 1)] = new Option(element.Descripcion, element.IdTipoReto);
            });

        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", btnGuardar);
        }
    });
}
/*-----------------------------------------------
Función para limpiar campos con el botón cancelar.
-------------------------------------------------*/
function limpiarFormularioPasos() {
    //regresa los calendarios al dia actual
    $('#dateTimePickerPasosInicio').datetimepicker('setDate', new Date());
    $('#dateTimePickerPasosFin').datetimepicker('setDate', new Date());
    limpiarFormulario();
    document.getElementById("ddlCategoria").value = "0";
    document.getElementById("ddlTipoReto").value = "0";

}
/*----------------------------------------------------
Función para agrear un nuevo reto en la acción de Alta.
------------------------------------------------------*/
function guardaReto() {
    var txtTituloReto = document.getElementById("txtTituloReto").value;
    var ddlTipoReto = document.getElementById("ddlTipoReto").value;
    var txtFechaInicio = document.getElementById("txtFechaInicio").value;
    var txtFechaFin = document.getElementById("txtFechaFin").value;
    var ddlCategoria = document.getElementById("ddlCategoria").value;
    var txtMeta = document.getElementById("txtMeta").value;
    var txtDetallePrermio = document.getElementById("txtDetallePrermio").value;
    var txtPremio = document.getElementById("txtPremio").value;
    var parametros = [];
    var btnGuardar = document.getElementById("btnGuardar").disabled;
    btnGuardar = false;
    if (txtFechaInicio == "") {
        muestraMensajeGeneral("La fecha de inicio del reto es obligatoria.", btnGuardar);
    } else if (txtFechaFin == "") {
        muestraMensajeGeneral("La fecha de fin del reto es obligatoria.", btnGuardar);
    } else if (validaFecha(txtFechaInicio, txtFechaFin)) {
        muestraMensajeGeneral("No se puede seleccionar una fecha posterior a la fecha fin.", btnGuardar);
    } else if (txtTituloReto == "") {
        muestraMensajeGeneral("El título del reto es obligatorio.", btnGuardar);
    } else if (ddlCategoria == "0") {
        muestraMensajeGeneral("La categoría del reto es obligatoria.", btnGuardar);
    } else if (ddlTipoReto == "0") {
        muestraMensajeGeneral("El tipo de reto es obligatorio.", btnGuardar);
    } else if (txtMeta == "") {
        muestraMensajeGeneral("La meta del reto es obligatoria.", btnGuardar);
    } else if (txtPremio == "") {
        muestraMensajeGeneral("El premio del reto es obligatorio.", btnGuardar);
    } else if (txtDetallePrermio == "") {
        muestraMensajeGeneral("El detalle del premio es obligatorio.", btnGuardar);
    } else {

        parametros[0] = txtTituloReto.trim();
        parametros[1] = txtFechaInicio.trim();
        parametros[2] = txtFechaFin.trim();
        parametros[3] = ddlCategoria.trim();
        parametros[4] = txtPremio.trim();
        parametros[5] = txtDetallePrermio.trim();
        parametros[6] = ddlTipoReto.trim();
        parametros[7] = txtMeta.trim();
        parametros[8] = "0";

        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceContadorPasos.asmx/AgregarRetos',
            dataType: 'json',
            data: JSON.stringify({ parametros: parametros }),
            success: function (data) {
                if (data.d >= 1) {
                    limpiarFormularioPasos();
                    muestraMensajeGeneral("Registro agregado satisfactoriamente.", document.getElementById("btnGuardar").disabled);
                } else if (data.d == 0) {
                    muestraMensajeGeneral("Es posible que ya exista un reto con las mismas características en el periodo especificado, favor de verificar.", document.getElementById("btnGuardar").disabled);
                }

            },
            error: function (err) {
                muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
            }
        });

    }
}
/*------------------------------
Función para Modificación  reto. 
------------------------------*/
var parametros = [];
function modificarReto() {

    var txtTituloReto = document.getElementById("txtTituloReto").value;
    var txtDetallePrermio = document.getElementById("txtDetallePrermio").value;
    var txtPremio = document.getElementById("txtPremio").value;
    var inhIdReto = document.getElementById("idRetoM").value;
    var btnModificacion = document.getElementById("btnModificacion").disabled;
    btnModificacion = true;
    if (txtTituloReto == "") {
        muestraMensajeGeneral("El título del reto es obligatorio.", btnModificacion);
    } else if (txtPremio == "") {
        muestraMensajeGeneral("El premio del reto es obligatorio.", btnModificacion);
    } else if (txtDetallePrermio == "") {
        muestraMensajeGeneral("El detalle del premio es obligatorio.", btnModificacion);
    } else {
        parametros[8] = inhIdReto.trim();
        parametros[0] = txtTituloReto.trim();
        parametros[4] = txtPremio.trim();
        parametros[5] = txtDetallePrermio.trim();
        document.getElementById("mensajeModificarReto").style.display = 'block';

    }
}

function aceptaModificarReto() {

    //solo modifica textos
    $(document).ready(function () {
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceContadorPasos.asmx/ModificarRetos',
            dataType: 'json',
            data: JSON.stringify({ parametros: parametros }),
            success: function (data) {
                if (data.d >= 1) {
                    limpiarFormularioPasos();
                    document.getElementById("mensajeModificarReto").style.display = 'none';
                    document.getElementById("mensajeAccionOkModificacion").style.display = 'block';
                }
            },
            error: function (err) {
                muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled = true);
            }
        });
    });
}

function validacionesCampos() {
    var txtFechaInicio = document.getElementById("txtFechaInicio").value;
    var txtFechaFin = document.getElementById("txtFechaFin").value;
    var txtTituloReto = document.getElementById("txtTituloReto").value;
    var txtDetallePrermio = document.getElementById("txtDetallePrermio").value;
    var txtPremio = document.getElementById("txtPremio").value;
    var inhIdReto = document.getElementById("idRetoM").value;
    var btnModificacionEstatus = document.getElementById("btnModificacionEstatus").disabled;
    btnModificacionEstatus = true;
    if (validaFecha(txtFechaInicio, txtFechaFin)) {
        muestraMensajeGeneral("No se puede seleccionar una fecha posterior a la fecha fin.", btnModificacionEstatus);
    } else if (txtFechaInicio == "") {
        muestraMensajeGeneral("La fecha de inicio del reto es obligatoria.", btnModificacionEstatus);
    } else if (txtFechaFin == "") {
        muestraMensajeGeneral("La fecha de fin del reto es obligatoria.", btnModificacionEstatus);
    } else if (txtTituloReto == "") {
        muestraMensajeGeneral("El título del reto es obligatorio.", btnModificacionEstatus);
    } else if (txtPremio == "") {
        muestraMensajeGeneral("El premio del reto es obligatorio.", btnModificacionEstatus);
    } else if (txtDetallePrermio == "") {
        muestraMensajeGeneral("El detalle del premio es obligatorio.", btnModificacionEstatus);
    } else {
        parametros[8] = inhIdReto.trim();
        parametros[0] = txtTituloReto.trim();
        parametros[4] = txtPremio.trim();
        parametros[5] = txtDetallePrermio.trim();
        document.getElementById("mesajeModificarRetoEStatus").style.display = 'block';
    }

}
/*-------------------------------------------------------
Función para Modificación de reto por estatus de inactivo
------------------------------------------------------*/
function modificarRetoEstatus() {
    document.getElementById("mesajeModificarRetoEStatus").style.display = 'none';

    var txtFechaInicio = document.getElementById("txtFechaInicio").value;
    var txtFechaFin = document.getElementById("txtFechaFin").value;
    var txtTituloReto = document.getElementById("txtTituloReto").value;
    var txtDetallePrermio = document.getElementById("txtDetallePrermio").value;
    var txtPremio = document.getElementById("txtPremio").value;
    var inhIdReto = document.getElementById("idRetoM").value;
    var ddlTipoReto = document.getElementById("ddlTipoReto").value;
    var ddlCategoria = document.getElementById("ddlCategoria").value;
    var parametros = [];
    var btnModificacionEstatus = document.getElementById("btnModificacionEstatus").disabled;
    btnModificacionEstatus = false;
    parametros[0] = txtTituloReto.trim();
    parametros[1] = txtFechaInicio.trim();
    parametros[2] = txtFechaFin.trim();
    parametros[3] = ddlCategoria.trim();
    parametros[4] = txtPremio.trim();
    parametros[5] = txtDetallePrermio.trim();
    parametros[6] = ddlTipoReto.trim();
    parametros[8] = inhIdReto.trim();
    $(document).ready(function () {
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceContadorPasos.asmx/ModificarRetosEstatus',
            dataType: 'json',
            data: JSON.stringify({ parametros: parametros }),
            success: function (data) {
                if (data.d >= 1) {
                    limpiarFormularioPasos();

                    document.getElementById("mensajeAccionOkModificacion").style.display = 'block';
                } else if (data.d == 0) {
                    document.getElementById("mensajeModificarReto").style.display = 'none';
                    document.getElementById("mensajeAccionOkModificacion").style.display = 'none';
                    muestraMensajeGeneral("Es posible que ya exista un reto con las mismas características en el periodo especificado, favor de verificar.", document.getElementById("btnGuardar").disabled);
                }

            },
            error: function (err) {
                muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled = true);
            }
        });
    });

}
/*---------------------------
Función para Baja se un reto.
---------------------------*/
var idReto;
function borrarReto(id) {

    idReto = id;
    document.getElementById("mensajeBorrarReto").style.display = 'block';
}
function borrarRetos() {

    var idEmpresa = valorEmpresa();
    $(document).ready(function () {
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceContadorPasos.asmx/BajaRetos',
            dataType: 'json',
            data: JSON.stringify({ idReto: idReto }),
            success: function (data) {
                document.getElementById("mensajeBorrarReto").style.display = 'none';
                document.getElementById("mensajeAccion").style.display = 'block';
            },
            error: function (err) {
                muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
            }
        });
    });
}
function aceptarBorradoCP() {
    document.getElementById("mensajeAccion").style.display = 'none';
}

function cancelarBorrarReto(id) {
    document.getElementById("mensajeBorrarReto").style.display = 'none';
}
/*----------------------------------------------------
Función para llenar tabla con Retos para Modificación
----------------------------------------------------*/
function llenarTablaModificacion() {
    $(document).ready(function () {
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },

            url: 'Servicios/ServiceContadorPasos.asmx/ListaLlenarTablaModificacion',
            dataType: 'json',
            data: JSON.stringify({}),
            success: function (data) {
                if (data.d != "") {
                    document.getElementById("pnlBusqueda").style.display = 'block';
                    populateDataTableB(JSON.stringify(data));

                }
                else {
                    document.getElementById("pnlBusqueda").style.display = 'none';
                    document.getElementById("InformacionImage").style.display = 'block';
                }
            },
            error: function (err) {
                muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
            }
        });
    });
}
/*-----------------------------------------------
Función para llenar tabla con Retos para Consulta
---------------------------------------------*/
function llenarTablaConsulta() {
    $(document).ready(function () {
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },

            url: 'Servicios/ServiceContadorPasos.asmx/ListaLlenarTablaConsulta',
            dataType: 'json',
            data: JSON.stringify({}),
            success: function (data) {
                if (data.d != "") {
                    document.getElementById("pnlBusqueda").style.display = 'block';
                    populateDataTableB(JSON.stringify(data));

                }
                else {
                    document.getElementById("pnlBusqueda").style.display = 'none';
                    document.getElementById("InformacionImage").style.display = 'block';

                }
            },
            error: function (err) {
                muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
            }
        });
    });

}
/*-------------------------------------------
Función para llenar tabla con Retos para baja
------------------------------------------*/
function llenarTablaBaja() {
    $(document).ready(function () {
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },

            url: 'Servicios/ServiceContadorPasos.asmx/ListaLlenarTablaBaja',
            data: JSON.stringify({}),
            dataType: 'json',
            success: function (data) {
                if (data.d != "") {
                    document.getElementById("pnlBusqueda").style.display = 'block';
                    populateDataTableB(JSON.stringify(data));

                }
                else {
                    document.getElementById("pnlBusqueda").style.display = 'none';
                    document.getElementById("InformacionImage").style.display = 'block';

                }
            },
            error: function (err) {
                muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
            }
        });
    });
}
function populateDataTableB(data) {
    var parametros = validaModulo();
    cursor = "style=cursor:pointer;";
    var datajson = JSON.parse(data);
    $("#tablaContadorPasos").DataTable().clear();
    var length = Object.keys(datajson.d).length;
    for (var i = 0; i < length; i++) {
        var retos = datajson.d[i];
        var newRow = "<span " + cursor + " ><img src=" + parametros[0] + " onclick=" + parametros[1] + "(" + retos.IdReto + ");" + "></span>";
        $('#tablaContadorPasos').dataTable().fnAddData([
        retos.NombreReto,
        retos.FechaInicio,
        retos.FechaFin,
        retos.Premio,
        retos.DescEstatus,
        newRow
        ]);
    }
    document.getElementById("ocultaTabla").style.display = 'block';
}

/*---------------------------------------------------
Función para Llenar tabla de participantes de un Reto
//--------------------------------------------------*/
function llenarTablaParticipantes(idReto) {
    $(document).ready(function () {
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceContadorPasos.asmx/ObtenerParticipantesRetos',
            dataType: 'json',
            data: JSON.stringify({ idReto: idReto }),
            success: function (data) {
                populateDataTablePaticipantes(JSON.stringify(data));
            },
            error: function (err) {
                muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
            }
        });
    });
}
/*------------------------------------------------
Función ocultrar tabla de participantes de un Reto
//-----------------------------------------------*/
function ocultarParticipantes() {
    document.getElementById("ocultaTablaPart").style.display = 'none';
    document.getElementById("ocultar").style.display = 'none';
    document.getElementById("mostrar").style.display = 'block';
}

function populateDataTablePaticipantes(data) {
    cursor = "style=cursor:pointer;";
    var datajson = JSON.parse(data);
    $("#tablaParticipantesRetos").DataTable().clear();
    var length = Object.keys(datajson.d).length;
    for (var i = 0; i < length; i++) {
        var EntEmpRet = datajson.d[i];
        $('#tablaParticipantesRetos').dataTable().fnAddData([
        EntEmpRet.Empleado.NoColaborador,
        EntEmpRet.Nombre
        ]);
    }
    document.getElementById("ocultaTablaPart").style.display = 'block';
    document.getElementById("ocultar").style.display = 'block';
    document.getElementById("mostrar").style.display = 'none';

}
/*-----------------------------------------------------------------
Función resultado de oprimir el botón de cancelar en la modicación. 
-------------------------------------------------------------------*/
function cancelarModificacionPrincipal() {
    document.getElementById("pnlAlta").style.display = 'none';
    document.getElementById("pnlBusqueda").style.display = 'block';
    document.getElementById("otraConsulta").style.display = 'none';
    llenarTablaModificacion();
}
/*--------------------------------------------------------------------------
Función resultado de oprimir el botón de cancelar en el mensaje de modicación. 
---------------------------------------------------------------------------*/
function cancelarModificacionReto() {
    document.getElementById("mensajeModificarReto").style.display = 'none';
    document.getElementById("mesajeModificarRetoEStatus").style.display = 'none';
}

function mostrarMensajeModificacionEstatus() {
    llenarTablaModificacion();
}
/*--------------------------------------------------------------------------
Función resultado de oprimir el botón de aceptar despues de modificar un Reto
--------------------------------------------------------------------------*/
function aceptarBorradoCPModificacion() {
    document.getElementById("pnlAlta").style.display = 'none';
    document.getElementById("pnlBusqueda").style.display = 'block';
    document.getElementById("otraConsulta").style.display = 'none';
    document.getElementById("mensajeAccionOkModificacion").style.display = 'none';
}
/*---------------------------------------------------------
Función resultado de oprimir el botón de otra consulta Reto
---------------------------------------------------------*/
function otraConsultaHide() {
    document.getElementById("pnlAlta").style.display = 'none';
    document.getElementById("pnlBusqueda").style.display = 'block';
    document.getElementById("otraConsulta").style.display = 'none';
    document.getElementById("ocultaTablaPart").style.display = 'none';   
}