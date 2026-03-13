var globalTxtNumeroLicenciasSubEmpresas = document.getElementById('txtNumeroLicenciasSubEmpresas');
var globalCheckBoxBajoDemanda = document.getElementById("checkBoxBajoDemanda");
var globalCheckBoxBajoDemandaConsulta =document.getElementById("checkBoxBajoDemandaConsulta");
var globalLblLicecnciasAsignadas = document.getElementById("lblLicecnciasAsignadas");
var globalLblMensajeBorrarEmpresa = document.getElementById("lblMensajeBorrarEmpresa");
var globalbtnImagen = document.getElementById("btnImagen");
var globalLblImagen = document.getElementById("lblImagen");
var globalImgEmpresa = document.getElementById("imgEmpresaAlta");
var globalCamposObligatorios = document.getElementById('camposObligatorios');
var globalLblEmpresaAlta = document.getElementById('lblEmpresaAlta');
var globalLblSubEmpresaAlta = document.getElementById('lblSubEmpresaAlta');
var globalLblTitleEmpresL = document.getElementById('lblTitleEmpresa');




function cargarFuncionesSubempresa() {
    obtenerTipoAccesoSesionUsuarios();
    obtenerGiros(document.getElementById("ddlGiros"));
    muestraModuloSubEmpresa();
    iniciaTablaSubEmpresa();
}


/**
* Valida el tipo de acceso.
*/
function obtenerTipoAccesoSesionUsuarios() {
    doAjax.call(settings = {
        url: 'Servicios/ServiceUsuarios.asmx/obtenerTipoAccesoSesion'
    },
    params = {},
    function success(response) {
        var tipoAcceso = response.d;
        if (tipoAcceso == 'Master') {
            if (globalEsInstanciaSindicato) {
                globalLblEmpresaAlta.innerHTML = '*Empresa corporativo:';
                globalLblSubEmpresaAlta.innerHTML = '*Empresa:';
                globalLblTitleEmpresL.innerHTML = 'Empresa';
            }

        }
    },
    function complete(response) { },
    showLoading = true);
}

function fn_checkLicenciasBajoDemanda() {
    $("#checkBoxBajoDemanda").click(function (event) {
        if (this.checked) {
            globalTxtNumeroLicenciasSubEmpresas.disabled = true;
            globalTxtNumeroLicenciasSubEmpresas.value = "";
            globalTxtNumeroLicenciasSubEmpresas.classList.remove("campos_importantes");
        } else {
            globalTxtNumeroLicenciasSubEmpresas.disabled = false;
            globalTxtNumeroLicenciasSubEmpresas.classList.add("campos_importantes");
        }
    });
}

function isCheckedBajoDemanda() {
    return globalCheckBoxBajoDemanda.checked;
}

function fn_obtenerValorLicencias(){

    if (isCheckedBajoDemanda()){
        return "SI";

    }
    return globalTxtNumeroLicenciasSubEmpresas.value;
}

function muestraModuloSubEmpresa() {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    var ddlEmpresa;
    switch (modulo) {
        case "Alta":
            document.getElementById("PnlAlta").style.display = 'block';
            document.getElementById("PnlBusqueda").style.display = 'none';
            document.getElementById("PnlConsulta").style.display = 'none';
            document.getElementById("divBotonesAlta").style.display = 'block';
            document.getElementById("divBotonesModificacion").style.display = 'none';
            ddlEmpresa = document.getElementById('DdlEmpresa');
            fn_checkLicenciasBajoDemanda();
            break;
        case "Baja":
            document.getElementById("PnlAlta").style.display = 'none';
            document.getElementById("PnlBusqueda").style.display = 'none';
            document.getElementById("PnlBusqueda").style.display = 'block';
            document.getElementById("PnlConsulta").style.display = 'none';
            document.getElementById("divBotonesAlta").style.display = 'none';
            document.getElementById("divBotonesModificacion").style.display = 'none';
            ddlEmpresa = document.getElementById('DdlEmpresaBusqueda');
            break;
        case "Consulta":
            document.getElementById("PnlAlta").style.display = 'none';
            document.getElementById("PnlBusqueda").style.display = 'none';
            document.getElementById("PnlBusqueda").style.display = 'block';
            document.getElementById("PnlConsulta").style.display = 'none';
            document.getElementById("divBotonesAlta").style.display = 'none';
            document.getElementById("divBotonesModificacion").style.display = 'none';
            ddlEmpresa = document.getElementById('DdlEmpresaBusqueda');
            
            break;
        case "Modificaciones":
            document.getElementById("PnlAlta").style.display = 'none';
            document.getElementById("PnlBusqueda").style.display = 'none';
            document.getElementById("PnlBusqueda").style.display = 'block';
            document.getElementById("PnlConsulta").style.display = 'none';
            document.getElementById("divBotonesAlta").style.display = 'none';
            document.getElementById("divBotonesModificacion").style.display = 'none';
            ddlEmpresa = document.getElementById('DdlEmpresaBusqueda');
            fn_checkLicenciasBajoDemanda();
           
            break;
    }

    obtenerEmpresasPadre(ddlEmpresa, modulo);
}

function obtenerEmpresasPadre(empresa, modulo) {
    let url = globalEsInstanciaSindicato ? 'Servicios/ServiceSubEmpresa.asmx/ObtenerEmpresasPadreCorporativas'
        : 'Servicios/ServiceSubEmpresa.asmx/ObtenerEmpresasPadre';
    doAjax.call(settings = {
        url: url
    },
    params = {},
    function success(response) {
        if (response.d.length > 0) {
            empresa.options[0] = new Option("Seleccione", "0");
            document.getElementById('DdlEmpresa').value = empresa.options[0];
            var i = 1;
            response.d.forEach(function (element) {
                empresa.options[i] = new Option(element.DescEmpresa, element.IdEmpresa);
                i += 1;
                if (modulo == "Modificaciones") document.getElementById('DdlEmpresa').value = "1";
            });
        }
    },
    function complete(response) {
        var ddlEmpresaBusqueda = document.getElementById('DdlEmpresaBusqueda');

        if (ddlEmpresaBusqueda.options != undefined && ddlEmpresaBusqueda.options != null &&
            ddlEmpresaBusqueda.options.length > 1) {
            ddlEmpresaBusqueda.selectedIndex = 1;
            ddlEmpresaBusqueda.onchange();
            ddlEmpresaBusqueda.classList.remove('campos_importantes');
            ddlEmpresaBusqueda.parentElement.childNodes[0].textContent = ddlEmpresaBusqueda.parentElement.childNodes[0].textContent.replace("*", "");
            ddlEmpresaBusqueda.disabled = globalEsInstanciaSindicato ? false : true;
            globalCamposObligatorios.style.display = 'none';
        }
    },
    showLoading = true);
}

function agregarSubEmpresa() {
    var ddlEmpresa = document.getElementById("DdlEmpresa").value;
    var txtDescEmpresa = document.getElementById("txtDescEmpresa").value;
    var txtRFC = document.getElementById("txtRFC").value;
    var txtRazonSocial = document.getElementById("txtRazonSocial").value;
    var txtRepresentanteLegal = document.getElementById("txtRepresentanteLegal").value;
    var txtCalle = document.getElementById("txtCalle").value;
    var txtNumeroExterior = document.getElementById("txtNumeroExterior").value;
    var txtNumeroInterior = document.getElementById("txtNumeroInterior").value;
    var txtCodigoPostal = document.getElementById("txtCodigoPostal").value;
    var colonia = document.getElementById("colonia").value;
    var txtAvisoPrivacidad = document.getElementById("txtAvisoPrivacidad").value;
    var imgEmpresaAlta = document.getElementById("imgEmpresaAlta").src;
    var idEmpresa = document.getElementById("ContentPlaceHolder1_hfEmpresa").value;
    var ddlEstatus = "1";
    var ddlGiros = document.getElementById("ddlGiros").value;
    var txtTelefono = document.getElementById("txtTelefonoAltaSub").value;

    var parametros = [];

    if (ddlEmpresa == "0") {
        muestraMensajeGeneral("Es necesario seleccionar una empresa.");
    } else if (txtDescEmpresa == "") {
        muestraMensajeGeneral("El nombre de la sub-empresa es obligatorio.");
    } else if (txtRFC == "") {
        muestraMensajeGeneral("El RFC de la sub-empresa es obligatorio.");
    } else if (txtRazonSocial == "") {
        muestraMensajeGeneral("La razón social sub-empresa es obligatorio.");
    } else if (txtRepresentanteLegal == "") {
        muestraMensajeGeneral("El representante legal de la sub-empresa es obligatorio.");
    } else if (txtCodigoPostal == "") {
        muestraMensajeGeneral("El código postal de la sub-empresa es obligatorio.");
    } else if (flagRFC) {
        muestraMensajeGeneral("El formato del RFC es incorrecto.");
    } else if (colonia == "0") {
        muestraMensajeGeneral("La colonia de la sub-empresa es obligatoria.");
    } else if (ddlGiros == "0" || ddlGiros =="" ) {
        muestraMensajeGeneral("Favor de seleccionar el giro empresarial.");
    } else if (txtTelefono == "" || txtTelefono.length < 10) {
        muestraMensajeGeneral("Ingresa un número de teléfono válido.");
    } else if (!isCheckedBajoDemanda() && globalTxtNumeroLicenciasSubEmpresas.value == 0) {
        muestraMensajeGeneral("Ingresa el número de licencias asignadas.");
    } else {
        parametros[0] = ddlEmpresa;
        parametros[1] = txtDescEmpresa.trim();
        parametros[2] = txtRFC.trim();
        parametros[3] = txtRazonSocial.trim();
        parametros[4] = txtRepresentanteLegal.trim();
        parametros[5] = txtCodigoPostal.trim();
        parametros[6] = colonia.trim();
        parametros[7] = txtCalle.trim();
        parametros[8] = txtNumeroExterior.trim();
        parametros[9] = txtNumeroInterior.trim();
        parametros[10] = txtAvisoPrivacidad;
        parametros[11] = byteImagen(imgEmpresaAlta, "imgEmpresaAlta");
        parametros[12] = idEmpresa;
        parametros[13] = ddlEstatus;
        parametros[14] = 1;
        parametros[15] = ddlGiros;
        parametros[16] = txtTelefono;
        parametros[17] = fn_obtenerValorLicencias();

        doAjax.call(settings = {
            url: 'Servicios/ServiceSubEmpresa.asmx/existeRFC'
        },
        params = { rfc: txtRFC },
        function success(response) {
            if (Boolean(response.d)) {
                muestraMensajeGeneral("El rfc ingresado ya pertenece a una empresa.");
            } else {
                opcionGuardarModificacionSubEmpresa(parametros);
            }
        },
        function complete(response) { },
        showLoading = true);
    }
}


function opcionGuardarModificacionSubEmpresa(parametros) {

    doAjax.call(settings = {
        url: 'Servicios/ServiceSubEmpresa.asmx/AgregarSubEmpresa'
    },
    params = { parametros: parametros },
    function success(response) {
        if (response.d != 0) {
            if (response.d == 5) {
                muestraMensajeGeneral("Las licencias asignadas superan las licencias disponibles.");
            } else {
                muestraMensajeGeneral("La empresa se registró correctamente.");
                cancelarSubEmpresa();
            }
        }
        document.getElementById("mensajeModificarEmpresa").style.display = 'none';
    },
    function complete(response) { },
    showLoading = true);
}

function cancelarSubEmpresa() {
    document.getElementById('DdlEmpresa').value = "0";
    document.getElementById('ddlGiros').value = "0";
    limpiarColonias("colonia");
    globalTxtNumeroLicenciasSubEmpresas.value = "";
    globalTxtNumeroLicenciasSubEmpresas.disabled = false;
    globalCheckBoxBajoDemanda.checked = false;
    limpiarFormulario();
    limpiarFomularioAdjuntar();
}


function obtenerEmpresasHijo() {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    var idEmpresa = document.getElementById("DdlEmpresaBusqueda").value;
    var table = document.getElementById("tablaEmpresa");
    var tablaTitulo = document.getElementById("ocultaTabla");
    var url;
    if (modulo == "Baja") {
        url = 'Servicios/ServiceSubEmpresa.asmx/ObtenerSubEmpresasActivas'
    }
    else {
        url = 'Servicios/ServiceSubEmpresa.asmx/ObtenerSubEmpresas'
    }

    if (idEmpresa > 0) {
        doAjax.call(settings = {
            url: url
        },
        params = { IdEmpresa: idEmpresa },
        function success(response) {
            populateDataTable(JSON.stringify(response));
        },
        function complete(response) { },
        showLoading = true);
    } else {
        tablaTitulo.style.display = 'none';
    }
}

function obtenerEmpresasHijoPorNombre() {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    var idEmpresa = document.getElementById("DdlEmpresaBusqueda").value;
    var descEmpresa = document.getElementById("txtSubEmpresaBusqueda").value;
    var table = document.getElementById("tablaEmpresa");
    var tablaTitulo = document.getElementById("ocultaTabla");
    var url;
    if (modulo == "Baja") {
        url = 'Servicios/ServiceSubEmpresa.asmx/ObtenerSubEmpresasActivasPorNombre'
    }
    else {
        url = 'Servicios/ServiceSubEmpresa.asmx/ObtenerSubEmpresasPorNombre'
    }

    if (idEmpresa > 0) {
        doAjax.call(settings = {
            url: url
        },
        params = { IdEmpresa: idEmpresa, DescEmpresa: descEmpresa },
        function success(response) {
            populateDataTable(JSON.stringify(response));
        },
        function complete(response) { },
        showLoading = true);
    } else {
        tablaTitulo.style.display = 'none';
    }
}

function validaModuloSubEmpresa() {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    var parametrosModulo = [];

    switch (modulo) {
        case "Alta":
            break;
        case "Baja":
            parametrosModulo[0] = "AppTema/images/icon-borrar.png";
            parametrosModulo[1] = "borrarSubEmpresa";
            break;
        case "Consulta":
            parametrosModulo[0] = "AppTema/imagenes/icon-consulta.png";
            parametrosModulo[1] = "ObtenerInfoSubEmpresa";
            break;
        case "Modificaciones":
            parametrosModulo[0] = "AppTema/imagenes/icon-editar.png";
            parametrosModulo[1] = "ObtenerInfoSubEmpresa";
            break;
    }
    return parametrosModulo;
}
var idSubEmpresa;
function ObtenerInfoSubEmpresa(id) {
    var idEmpresa = id;
    idSubEmpresa = id;
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    $('#DdlEmpresa').empty();
    doAjax.call(settings = {
        url: 'Servicios/ServiceSubEmpresa.asmx/ObtenerSubEmpresaPorId'
    },
    params = { IdEmpresa: idEmpresa },
    function success(response) {
        if (modulo == "Consulta") {
            LlenarDatosConsultaSubEmpresa(response);
        } else {
            LlenarDatosModificacionSubEmpresa(response);
        }
    },
    function complete(response) { },
    showLoading = true);
}
function buscaSubEmpresa() {
    var nombreEmpresa = document.getElementById("txtSubEmpresaBusqueda").value;
    var table = document.getElementById("tablaEmpresa");
    var tablaTitulo = document.getElementById("ocultaTabla");


    if (nombreEmpresa != "") {
        doAjax.call(settings = {
            url: 'Servicios/ServiceEmpresas.asmx/buscaEmpresaNombre'
        },
        params = { nombreEmpresa: nombreEmpresa },
        function success(response) {
            populateDataTable(JSON.stringify(response));
        },
        function complete(response) { },
        showLoading = true);
    } else {
        tablaTitulo.style.display = 'none';
    }

}

function populateDataTable(data) {
    $('#tablaEmpresa').DataTable().clear().draw();
    var parametros = validaModuloSubEmpresa();
    cursor = "style=cursor:pointer;";
    var datajson = JSON.parse(data);
    $("#tablaEmpresa").DataTable().clear();
    var length = Object.keys(datajson.d).length;
    for (var i = 0; i < length; i++) {
        var empresa = datajson.d[i];
        if (empresa.Estatus == 1) empresa.Estatus = "Activo"
        else empresa.Estatus = "Inactivo"
        var tieneLicencia = "0".localeCompare(empresa.Licencias) == 0 ? 1 : 0;
        var newRow = "<span " + cursor + " ><img src=" + parametros[0] + " onclick=" + parametros[1] + "(" + empresa.IdEmpresa + "," + empresa.licenciasAsignadas + ");" + "></span>";
        $('#tablaEmpresa').dataTable().fnAddData([
          empresa.DescEmpresa,
          empresa.Licencias,
          empresa.Estatus,
          newRow
        ]);
    }

    document.getElementById("ocultaTabla").style.display = 'block';
}

function LlenarDatosConsultaSubEmpresa(data) {
    document.getElementById('lblDescEmpresa').innerHTML = data.d.Empresa.DescEmpresa;
    document.getElementById('lblDescSubEmpresa').innerHTML = data.d.DescEmpresa;
    document.getElementById('lblRFC').innerHTML = data.d.RFC;
    document.getElementById('lblRazonSocial').innerHTML = data.d.RazonSocial;
    document.getElementById('lblRepresentanteLegal').innerHTML = data.d.RepresentanteLegal;
    document.getElementById('lblCalle').innerHTML = data.d.Calle;
    document.getElementById('lblNumeroExterior').innerHTML = data.d.NumeroExterior;
    document.getElementById('lblNumeroInterior').innerHTML = data.d.NumeroInterior;
    document.getElementById('lblCP').innerHTML = data.d.CodigoPostal.CodigoPostal;
    document.getElementById('lblColonia').innerHTML = data.d.CodigoPostal.DescColonia;
    document.getElementById('lblDelegacionBusqueda').innerHTML = data.d.CodigoPostal.DescDelegacionMunicipio;
    document.getElementById('lblCiudadBusqueda').innerHTML = data.d.CodigoPostal.DescCiudad;
    document.getElementById('lblEstadoBusqueda').innerHTML = data.d.CodigoPostal.DescEstado;
    document.getElementById('lblPaisBusqueda').innerHTML = data.d.CodigoPostal.DescPais;
    document.getElementById('txtAvisoPrivacidadBox').value = data.d.AvisoPrivacidad;
    document.getElementById('txtAvisoPrivacidadBox').disabled = true;
    document.getElementById('lblEstatus').innerHTML = data.d.DescEstatus;
    document.getElementById('lblGiro').innerHTML = data.d.Valor;
    document.getElementById('lblTelefonoModSub').innerHTML = data.d.Telefono;
    imagen("imgEmpresaConsulta");
    globalCheckBoxBajoDemandaConsulta.disabled = true;

    if (data.d.eslicenciBajoDemanda == 1) {
        globalCheckBoxBajoDemandaConsulta.checked = true;
        globalLblLicecnciasAsignadas.innerHTML = "";
    } else {
        globalCheckBoxBajoDemandaConsulta.checked = false;       
        globalLblLicecnciasAsignadas.innerHTML = data.d.licenciasAsignadas;
    }

    if (data.d.logoStr != "") {
        document.getElementById("ImgEmpresaConsulta").src = "data:image/;base64," + data.d.logoStr;
    }
    else {
        document.getElementById("ImgEmpresaConsulta").src = "";
    }
    document.getElementById("PnlBusqueda").style.display = 'none';
    document.getElementById("PnlConsulta").style.display = 'block';
}

function LlenarDatosModificacionSubEmpresa(data) {

    var option = document.createElement("option");
    option.text = data.d.CodigoPostal.DescColonia;
    option.value = data.d.CodigoPostal.IdColonia;
    document.getElementById("colonia").options.add(option);
    var optionEmpresa = document.createElement("option");
    optionEmpresa.text = data.d.Empresa.DescEmpresa;
    optionEmpresa.value = data.d.IdEmpresa;
    document.getElementById("DdlEmpresa").options.add(optionEmpresa);
    document.getElementById("txtDescEmpresa").value = data.d.DescEmpresa;
    document.getElementById("txtRFC").value = data.d.RFC;
    document.getElementById("txtRFCModificacionCopia").value = data.d.RFC;
    document.getElementById("txtRazonSocial").value = data.d.RazonSocial;
    document.getElementById("txtRepresentanteLegal").value = data.d.RepresentanteLegal;
    document.getElementById("txtCalle").value = data.d.Calle;
    document.getElementById("txtNumeroExterior").value = data.d.NumeroExterior;
    document.getElementById("txtNumeroInterior").value = data.d.NumeroInterior;
    document.getElementById("txtCodigoPostal").value = data.d.CodigoPostal.CodigoPostal;
    document.getElementById("colonia").value = option.value;
    document.getElementById("lblDelegacion").innerHTML = data.d.CodigoPostal.DescDelegacionMunicipio;
    document.getElementById("lblCiudad").innerHTML = data.d.CodigoPostal.DescCiudad;
    document.getElementById("lblEstado").innerHTML = data.d.CodigoPostal.DescEstado;
    document.getElementById("lblPais").value = data.d.CodigoPostal.DescPais;
    document.getElementById("txtAvisoPrivacidad").value = data.d.AvisoPrivacidad;
    document.getElementById("imgEmpresaAlta").src;
    if (data.d.logoStr != "") document.getElementById("imgEmpresaAlta").src = "data:image/;base64," + data.d.logoStr;
    else document.getElementById("imgEmpresaAlta").src = "";
    document.getElementById("ddlEstatus").value = data.d.Estatus;
    if (data.d.Estatus == "1") document.getElementById("ddlEstatus").disabled = true;
    else document.getElementById("ddlEstatus").disabled = false;
    obtenerDireccionSubEmpresa();
    document.getElementById("DivEstatus").style.display = 'block';
    document.getElementById("PnlAlta").style.display = 'block';
    document.getElementById("PnlBusqueda").style.display = 'none';
    document.getElementById("PnlConsulta").style.display = 'none';
    document.getElementById("divBotonesAlta").style.display = 'none';
    document.getElementById("divBotonesModificacion").style.display = 'block';
    document.getElementById("ddlGiros").value = data.d.ClaveGiro;
    document.getElementById("txtTelefonoAltaSub").value = data.d.Telefono;

    if (data.d.eslicenciBajoDemanda == 1) {
        globalTxtNumeroLicenciasSubEmpresas.disabled = true;
        globalCheckBoxBajoDemanda.checked = true;
        globalTxtNumeroLicenciasSubEmpresas.value = "";


    } else {
        globalTxtNumeroLicenciasSubEmpresas.disabled = false;
        globalCheckBoxBajoDemanda.checked = false;
        globalTxtNumeroLicenciasSubEmpresas.value = data.d.licenciasAsignadas;
    }
}

function obtenerDireccionSubEmpresa() {
    var cp = document.getElementById("txtCodigoPostal").value;
    var idColonia = document.getElementById("colonia").value;

    doAjax.call(settings = {
        url: 'Servicios/ServiceEmpresas.asmx/obtenerDireccion'
    },
    params = { cp: cp, idColonia: idColonia },
    function success(response) {
        document.getElementById("lblDelegacion").innerHTML = response.d.DescDelegacionMunicipio;
        document.getElementById("lblCiudad").innerHTML = response.d.DescCiudad;
        document.getElementById("lblEstado").innerHTML = response.d.DescEstado;
        document.getElementById("lblPais").innerHTML = response.d.DescPais;
    },
    function complete(response) { },
    showLoading = true);
}

function borrarSubEmpresa(id,licencias) {
    idEmpresa = id;
    if (licencias == 0) {
        globalLblMensajeBorrarEmpresa.innerHTML = "¿Está seguro de borrar esta sub-empresa?";
    } else {
        globalLblMensajeBorrarEmpresa.innerHTML = "¿Está seguro de borrar esta sub-empresa? AVISO: En caso de responder afirmativo "+
        "las licencias ocupadas se liberarán, pero también los trabajadores serán desactivados y la información de esta sub-empresa ya no podrá volver a ser consultada.";
    }
    document.getElementById("mensajeBorrarEmpresa").style.display = 'block';
}


function valorEmpresa() {
    return idEmpresa;
}

function aceptarBorrado() {
    document.getElementById("mensajeAccion").style.display = 'none';
    //document.getElementById("mensajeError").style.display = 'none';
}

function borrarEmp() {
    var idEmpresa = valorEmpresa();

    doAjax.call(settings = {
        url: 'Servicios/ServiceEmpresas.asmx/borrarEmpresa'
    },
    params = { idEmpresa: idEmpresa },
    function success(response) {
        document.getElementById("mensajeBorrarEmpresa").style.display = 'none';
        document.getElementById("mensajeAccion").style.display = 'block';
    },
    function complete(response) { },
    showLoading = true);
}



function cancelarBorrado() {
    document.getElementById("mensajeBorrarEmpresa").style.display = 'none';
}

function aceptarBorradoSubEmpresa() {
    document.getElementById("mensajeAccion").style.display = 'none';
    document.getElementById("txtSubEmpresaBusqueda").value = "";
}

function llenaColoniasModif(descColonia, idColonia) {
    var cp = document.getElementById("txtCodigoPostal").value;
    var colonia = document.getElementById("colonia");
    var i = 0;
    if (descColonia != "" && idColonia != "") {
        for (i = colonia.options.length - 1 ; i >= 0 ; i--) {
            colonia.remove(i);
        }
        var option = document.createElement("option");
        option.text = descColonia;
        option.value = idColonia;
        option.selected = idColonia;
        colonia.options.add(option);
    }
}

function realizarOtraConsulta() {
    document.getElementById("PnlAlta").style.display = 'none';
    document.getElementById("PnlBusqueda").style.display = 'block';
    document.getElementById("PnlConsulta").style.display = 'none';
}

function cancelarModificacion() {
    document.getElementById("PnlAlta").style.display = 'none';
    document.getElementById("PnlBusqueda").style.display = 'block';
    document.getElementById("PnlConsulta").style.display = 'none';
    document.getElementById("divBotonesAlta").style.display = 'none';
    document.getElementById("divBotonesModificacion").style.display = 'none';
}

function guardarModificacion() {
    var idEmpresa = document.getElementById("DdlEmpresa").value;
    var txtDescEmpresa = document.getElementById("txtDescEmpresa").value;
    var txtRFC = document.getElementById("txtRFC").value;
    var txtRFCopia = document.getElementById("txtRFCModificacionCopia").value;
    var txtRazonSocial = document.getElementById("txtRazonSocial").value;
    var txtRepresentanteLegal = document.getElementById("txtRepresentanteLegal").value;
    var txtCalle = document.getElementById("txtCalle").value;
    var txtNumeroExterior = document.getElementById("txtNumeroExterior").value;
    var txtNumeroInterior = document.getElementById("txtNumeroInterior").value;
    var txtCodigoPostal = document.getElementById("txtCodigoPostal").value;
    var colonia = document.getElementById("colonia").value;
    var txtAvisoPrivacidad = document.getElementById("txtAvisoPrivacidad").value;
    var imgEmpresaAlta = document.getElementById("imgEmpresaAlta").src;
    var ddlEstatus = document.getElementById("ddlEstatus").value;
    var ddlGiro = document.getElementById("ddlGiros").value;
    var telefono = document.getElementById("txtTelefonoAltaSub").value;

    if (idEmpresa == "0") {
        muestraMensajeGeneral("Es necesario seleccionar una empresa.");
    } else if (txtDescEmpresa == "") {
        muestraMensajeGeneral("El nombre de la sub-empresa es obligatorio.");
    } else if (txtRFC == "") {
        muestraMensajeGeneral("El rfc de la sub-empresa es obligatorio.");
    } else if (txtRazonSocial == "") {
        muestraMensajeGeneral("La razón social sub-empresa es obligatorio.");
    } else if (txtRepresentanteLegal == "") {
        muestraMensajeGeneral("El representante legal de la sub-empresa es obligatorio.");
    } else if (txtCodigoPostal == "") {
        muestraMensajeGeneral("El código postal de la sub-empresa es obligatorio.");
    } else if (flagRFC) {
        muestraMensajeGeneral("El formato del RFC es incorrecto.");
    } else if (colonia == "0") {
        muestraMensajeGeneral("La colonia de la sub-empresa es obligatoria.");
    } else if (ddlGiro == "" || ddlGiro == "0") {
        muestraMensajeGeneral("Favor de seleccionar el giro empresarial.", btnGuardarModificacion);
    } else if (telefono == "" || telefono.length < 10) {
        muestraMensajeGeneral("Ingresa un número de teléfono válido.", btnGuardarModificacion);
    } else {
       
        if (txtRFC == txtRFCopia) {
            document.getElementById("mensajeModificarEmpresa").style.display = 'block';
            document.getElementById("txtRFCModificacionCopia").value = document.getElementById("txtRFC").value;
        } else {
            doAjax.call(settings = {
                url: 'Servicios/ServiceSubEmpresa.asmx/existeRFC'
            },
            params = { rfc: txtRFC },
            function success(response) {
                if (Boolean(response.d)) {
                    muestraMensajeGeneral("El rfc ingresado ya pertenece a una empresa.", btnGuardarModificacion);
                } else {
                    document.getElementById("mensajeModificarEmpresa").style.display = 'block';
                    document.getElementById("txtRFCModificacionCopia").value = document.getElementById("txtRFC").value;
                }
            },
            function complete(response) { },
            showLoading = true);
        }
    }

}

function cancelarMensajeModificacionSubEmpresa() {
    document.getElementById("mensajeModificarEmpresa").style.display = 'none';
}

function confirmarMensajeModificacionSubEmpresa() {
    cancelarMensajeModificacionSubEmpresa();
    var idEmpresa = document.getElementById("DdlEmpresa").value;
    var txtDescEmpresa = document.getElementById("txtDescEmpresa").value;
    var txtRFC = document.getElementById("txtRFC").value;
    var txtRazonSocial = document.getElementById("txtRazonSocial").value;
    var txtRepresentanteLegal = document.getElementById("txtRepresentanteLegal").value;
    var txtCalle = document.getElementById("txtCalle").value;
    var txtNumeroExterior = document.getElementById("txtNumeroExterior").value;
    var txtNumeroInterior = document.getElementById("txtNumeroInterior").value;
    var txtCodigoPostal = document.getElementById("txtCodigoPostal").value;
    var colonia = document.getElementById("colonia").value;
    var txtAvisoPrivacidad = document.getElementById("txtAvisoPrivacidad").value;
    var imgEmpresaAlta = document.getElementById("imgEmpresaAlta").src;
    var ddlEstatus = document.getElementById("ddlEstatus").value;
    var parametros = [];
    var ddlGiro = document.getElementById("ddlGiros").value;
    var txtTelefonoAltaSub = document.getElementById("txtTelefonoAltaSub").value;
    parametros[0] = idEmpresa;
    parametros[1] = txtDescEmpresa.trim();
    parametros[2] = txtRFC.trim();
    parametros[3] = txtRazonSocial.trim();
    parametros[4] = txtRepresentanteLegal.trim();
    parametros[5] = txtCodigoPostal.trim();
    parametros[6] = colonia.trim();
    parametros[7] = txtCalle.trim();
    parametros[8] = txtNumeroExterior.trim();
    parametros[9] = txtNumeroInterior.trim();
    parametros[10] = txtAvisoPrivacidad;
    parametros[11] = byteImagen(imgEmpresaAlta, "imgEmpresaAlta");
    parametros[12] = idEmpresa;
    parametros[13] = ddlEstatus;
    parametros[14] = idSubEmpresa;
    parametros[15] = ddlGiro;
    parametros[16] = txtTelefonoAltaSub;
    parametros[17] = fn_obtenerValorLicencias();

    doAjax.call(settings = {
        url: 'Servicios/ServiceSubEmpresa.asmx/ModificarSubEmpresa'
    },
    params = { parametros: parametros },
    function success(response) {
        if (response.d == "01") {
            document.getElementById("mensajeModificarEmpresa").style.display = 'none';
            muestraMensajeGeneral("La sub-empresa se modificó correctamente.");
            cancelarSubEmpresa();
            cancelarModificacion();
            document.getElementById("PnlAlta").style.display = 'none';
            document.getElementById("PnlBusqueda").style.display = 'block';
        } else if (response.d == "05") {
            muestraMensajeGeneral("Las licencias asignadas superan las licencias disponibles.");
        } else {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.");
        }
    },
    function complete(response) { },
    showLoading = true);
}

function controlarCargaDeArchivos(tipoDoc) {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    var extensionesPermitidas = '.jpg|.jpeg|.png|.gif';
    var tamanioMaximo = 2097152;
    var identificador = '';

    switch (tipoDoc) {
        case 1: //Logotipo subempresa
            identificador = 'logotipo';
            controlarModalArchivos.cargarModal({
                identificador: identificador,
                titulo: 'Logotipo',
                seleccionar: {
                    extensionesPermitidas: extensionesPermitidas,
                    tamanioMaximo: tamanioMaximo,
                    archivosPrecargados: function (archivoAnteriorNombre, archivoAnteriorEliminado, archivos) {
                        if (archivos !== undefined && archivos.files.length > 0) {
                            var archivo = archivos.files[0];

                            globalbtnImagen.files = archivos.files;
                            globalLblImagen.innerHTML = archivo.name;

                            var reader = new FileReader();
                            reader.onloadend = function () {
                                globalImgEmpresa.src = reader.result;
                            }
                            reader.readAsDataURL(archivo);
                        } else if (archivoAnteriorEliminado.value == -1) {
                            globalbtnImagen.value = '';
                            globalbtnImagen.src = '';
                            globalLblImagen.innerHTML = '';
                            globalImgEmpresa.src = '';
                        }
                    },
                    archivosCargados: function (archivoAnteriorNombre, archivoAnteriorEliminado, archivos) {
                        if (archivoAnteriorEliminado.value == 0 && archivos.files.length <= 0 &&
                            modulo == 'Modificaciones' && globalImgEmpresa.src.length > 0 &&
                            globalImgEmpresa.src.indexOf('data:image/') > -1) {

                            var base64 = globalImgEmpresa.src.split(",")[1];
                            var nombreArchivo = '';

                            archivoAnteriorNombre.value = nombreArchivo;
                            archivoAnteriorEliminado.value = 1;

                            controlarModalArchivos.agregarRegistroTablaDocs(identificador, base64, nombreArchivo);
                        }
                    }
                },
                cerrar: function () { }
            });
            break;
        default:
            break;
    }
}

function limpiarFomularioAdjuntar() {
    globalbtnImagen.value = '';
    globalbtnImagen.src = '';
    globalLblImagen.innerHTML = '';
    globalImgEmpresa.src = '';
    controlarModalArchivos.reiniciarContenedorModales();
}