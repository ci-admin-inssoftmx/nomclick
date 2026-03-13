var globalbtnImagen = document.getElementById("btnImagen");
var globalLblImagen = document.getElementById("lblImagen");
var globalImgEmpresa = document.getElementById("imgEmpresaAlta");

var globalTxtDescEmpresa = document.getElementById("txtDescEmpresa");
var globalDdlGiros = document.getElementById("ddlGiros");
var globalTxtRFC = document.getElementById("txtRFC");
var globalTxtRazonSocial = document.getElementById("txtRazonSocial");
var globalTxtRepresentanteLegal = document.getElementById("txtRepresentanteLegal");
var globalTxtCalle = document.getElementById("txtCalle");
var globalTxtNumeroExterior = document.getElementById("txtNumeroExterior");
var globalTxtNumeroInterior = document.getElementById("txtNumeroInterior");
var globalTxtCodigoPostal = document.getElementById("txtCodigoPostal");
var globalColonia = document.getElementById("colonia");
var globalLblDelegacion = document.getElementById("lblDelegacion");
var globalLblCiudad = document.getElementById("lblCiudad");
var globalLblEstado = document.getElementById("lblEstado");
var globalLblPais = document.getElementById("lblPais");
var globalTxtTelefonoAltaEmpresa = document.getElementById("txtTelefonoAltaEmpresa");
var globalTxtAvisoPrivacidad = document.getElementById("txtAvisoPrivacidad");
var globalTxtNumeroLicenciasEmpresas = document.getElementById("txtNumeroLicenciaEmpresas");
var globalCheckBoxBajoDemanda = document.getElementById("checkBoxBajoDemanda");
var globalImgEmpresaAlta = document.getElementById("imgEmpresaAlta");
var globalSpanMsnBajaEmpresa = document.getElementById("spanMsnBajaEmpresa");
var globalIdEmpresa = 0;
var globalNombreModulo = document.getElementById("ContentPlaceHolder1_modulo").value;
var globalDdlTipoPlan = document.getElementById('ddlTipoPlan');
var globalTxtRFModificacionCopia = document.getElementById("txtRFModificacionCopia");
var globalDivMensajeModificarEmpresa = document.getElementById('divMensajeModificarEmpresa');
var globalDdlEstatus = document.getElementById('ddlEstatus');
var globalValorIdEmpresa = 0;
var globalLblEmpresa = document.getElementById('lblEmpresa');
var globalLblTableEmpresa = document.getElementById('lblTableEmpresa');





function cargarFuncionesEmpresa() {
    //Obtner giros metodo en funciones generales
    obtenerGiros(document.getElementById("ddlGiros"));
    muestraModuloEmpresa(document.getElementById("ContentPlaceHolder1_modulo").value, 'pnlAlta', 'pnlBusqueda', 'otraConsulta', 1);
    iniciaTablasEmpresaAlta();
    obtenerTipoAccesoSesion();
}

function obtenerTipoAccesoSesion() {
    doAjax.call(settings = {
        url: 'Servicios/ServiceUsuarios.asmx/obtenerTipoAccesoSesion'
    },
    params = {},
    function success(response) {
        var tipoAcceso = response.d;
        if (tipoAcceso == "Master") {
            globalLblEmpresa.innerHTML = 'Empresas corporativo';
            globalLblTableEmpresa.innerHTML = 'Empresas corporativas'
           
        } else {
            globalLblEmpresa.innerHTML = 'Empresa';
        }
    
    },
    function complete(response) { },
    showLoading = false);
}

function consultarEmpresa(id) {
    var idEmpressa = parseInt(id);

    doAjax.call(settings = {
        url: 'Servicios/ServiceEmpresas.asmx/consultaEmpresa'
    },
    params = { idEmpressa: idEmpressa },
    function success(response) {
        llenaDatosConsulta(response);
    },
    function complete(response) { },
    showLoading = true);
}

function modificarEmpresa(id) {
    var idEmpressa = parseInt(id);

    doAjax.call(settings = {
        url: 'Servicios/ServiceEmpresas.asmx/consultaEmpresa'
    },
    params = { idEmpressa: idEmpressa },
    function success(response) {
        llenaDatosModificacion(response);
    },
    function complete(response) { },
    showLoading = true);
}

function obtenerDireccion() {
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


function fn_agregarEmpresaCorporativo() {
   
    if (fn_validaCamposEmpresa()) {

        if ("Modificaciones" == globalNombreModulo) {

            fn_actualizarEmpresaModificacion();

        } else {
            fn_agregaEmpresaAlta();
        }
    }

}

function fn_actualizarEmpresaModificacion() {

    if ("1".localeCompare(globalDdlEstatus.value) == 0) {

        if (globalTxtRFModificacionCopia.value == globalTxtRFC.value) {

            globalDivMensajeModificarEmpresa.style.display = 'block';

        } else {
            doAjax.call(settings = {
                url: 'Servicios/ServiceEmpresas.asmx/existeRFC'
            },
           params = { rfc: globalTxtRFC.value },
           function success(response) {
               if (Boolean(response.d)) {
                   muestraMensajeGeneral("El rfc ingresado ya pertenece a una empresa.");
               } else {
                   globalDivMensajeModificarEmpresa.style.display = 'block';
               }
           },
           function complete(response) { },
           showLoading = true);
        }

    } else {
        muestraMensajeGeneral("Es necesario cambiar el estatus de la empresa, para poder actualizar la configuración de licencias.");
    }
   
}

function fn_ModificarEmpresa() {

    let objetoEmpresa = obtenerObjetoEmpresa();
    doAjax.call(settings = {
        url: 'Servicios/ServiceEmpresas.asmx/modificarEmpresa'
    },
   params = { datosEmpresa: objetoEmpresa },
   function success(response) {
       if (response.d == 0) {
           muestraMensajeGeneral("Problemas para registrar las licencias de la empresa");
       }
       else if (response.d == 3) {
           muestraMensajeGeneral("No hay licencias disponibles para asignar.");

       } else if (response.d == 5) {
           muestraMensajeGeneral("Las licencias asignadas superan las licencias disponibles.");

       } else if (response.d == 6) {
           muestraMensajeGeneral("Problemas para actualizar la información de la empresa, intente más tarde.");

       } else if (response.d == 7) {
           muestraMensajeGeneral("Problemas para actualizar la información del plan contratado.");

       } else {
           muestraMensajeGeneral("La empresa se registró correctamente.");
           fn_limpiarCamposEmpresa();
           fn_cargaModuloModificacion();
       }

       globalDivMensajeModificarEmpresa.style.display = 'none';

   },
   function complete(response) { },
   showLoading = true);

}



function fn_agregaEmpresaAlta() {

    doAjax.call(settings = {
        url: 'Servicios/ServiceEmpresas.asmx/existeRFC'
    },
   params = { rfc: globalTxtRFC.value },
   function success(response) {
       if (Boolean(response.d)) {
           muestraMensajeGeneral("El rfc ingresado ya pertenece a una empresa.");
       } else {
           guardaEmpresaCorporativo();
       }
   },
   function complete(response) { },
   showLoading = true);

}

function guardaEmpresaCorporativo() {

    let objetoEmpresa = obtenerObjetoEmpresa();
    doAjax.call(settings = {
        url: 'Servicios/ServiceEmpresas.asmx/guardaDatosEmpresa'
    },
   params = { datosEmpresa: objetoEmpresa },
   function success(response) {

       if (response.d == 0) {
           muestraMensajeGeneral("Problemas para registrar las licencias de la empresa");
       }
       else if (response.d == 3) {
            muestraMensajeGeneral("No hay licencias disponibles para asignar.");

        }else if (response.d == 5) {
            muestraMensajeGeneral("Las licencias asignadas superan las licencias disponibles.");

        } else {
            muestraMensajeGeneral("La empresa se registró correctamente.");
            fn_limpiarCamposEmpresa();
        }
       document.getElementById("mensajeModificarEmpresa").style.display = 'none';
   },
   function complete(response) { },
   showLoading = true);
}

function fn_cargaModuloModificacion() {
    
    if (globalEsInstanciaSindicato) { // globalEsInstanciaSindicato from funcionesGenerales
        buscaEmpresaPadre(4);
        document.getElementById('pnlBusqueda').style.display = 'block';
        document.getElementById("pnlAlta").style.display = 'none';

    } else {
        modificarEmpresa(2);
    }
}

function fn_limpiarCamposEmpresa() {
    globalDdlGiros.value = "0 ";
    globalLblCiudad.value = "";
    globalLblDelegacion.value = "";
    globalLblEstado.value = "";
    globalLblPais.value = "";
    limpiarColonias("colonia");
    globalTxtNumeroLicenciasEmpresas.value = "";
    globalTxtNumeroLicenciasEmpresas.disabled = false;
    globalCheckBoxBajoDemanda.checked = false;
    limpiarFormulario();
    limpiarFomularioAdjuntar();
    if ("Modificaciones".localeCompare(globalNombreModulo) == 0) {
        fn_cargaModuloModificacion();
    }
}

function obtenerObjetoEmpresa() {
    return {
        ClaveGiro : globalDdlGiros.value,
        Telefono: globalTxtTelefonoAltaEmpresa.value,
        licenciasAsignadas: "".localeCompare(globalTxtNumeroLicenciasEmpresas.value) == 0 ? 0 : globalTxtNumeroLicenciasEmpresas.value,
        eslicenciBajoDemanda: isCheckedBajoDemanda() ? 1 :0 ,
        DescEmpresa: globalTxtDescEmpresa.value,
        Calle : globalTxtCalle.value,
        NumeroExterior: globalTxtNumeroExterior.value,
        NumeroInterior: globalTxtNumeroInterior.value ,
        RFC: globalTxtRFC.value,
        CodigoPostal: { CodigoPostal: globalTxtCodigoPostal.value, IdColonia: globalColonia.value },
        RazonSocial: globalTxtRazonSocial.value,
        RepresentanteLegal: globalTxtRepresentanteLegal.value,
        Estatus:1,
        logoStr: byteImagen(globalImgEmpresaAlta.src, "imgEmpresaAlta"),
        AvisoPrivacidad: globalTxtAvisoPrivacidad.value,
        IdEmpresa: globalValorIdEmpresa,
    }
}


function fn_validaCamposEmpresa() {

     if (!isCheckedBajoDemanda() && globalTxtNumeroLicenciasEmpresas.value == 0) {
        muestraMensajeGeneral("Ingresa el número de licencias asignadas.", btnGuardar);
    }  else if (globalTxtDescEmpresa.value.trim() == "" ) {
        muestraMensajeGeneral("El nombre de la empresa es obligatorio.");

    } else if (globalDdlGiros.value == "0" || ddlGiros.value.trim() == "") {
        muestraMensajeGeneral("Favor de seleccionar el giro empresarial.");

    } else if (globalTxtRFC.value.trim() == "") {
        muestraMensajeGeneral("El RFC de la empresa es obligatorio.");

    } else if (globalTxtRazonSocial.value.trim() == "") {
        muestraMensajeGeneral("La razón social de la empresa es obligatorio.");

    } else if (globalTxtRepresentanteLegal.value.trim() == "") {
        muestraMensajeGeneral("El representante legal de la sempresa es obligatorio.");

    } else if (globalTxtCodigoPostal.value.trim() == "") {
        muestraMensajeGeneral("El código postal de la empresa es obligatorio.");

    } else if (flagRFC) {
        muestraMensajeGeneral("El formato del RFC es incorrecto.");

    } else if (globalColonia.value == "0") {
        muestraMensajeGeneral("La colonia de la empresa es obligatoria.");

    } else if (globalTxtTelefonoAltaEmpresa.value.trim() == "" || globalTxtTelefonoAltaEmpresa.value.length < 10) {
        muestraMensajeGeneral("Ingresa un número de teléfono válido.");

    } else {
        return true;
    }
    return false;
}



function fn_obtenerValorLicencias() {
    if (isCheckedBajoDemanda()) {
        return "SI";

    }
    return globalTxtNumeroLicenciasEmpresas.value;
}



function isCheckedBajoDemanda() {
    return globalCheckBoxBajoDemanda.checked;
}


/**
ya no se usa
*/
function guardarEmpresa() {
    var txtDescEmpresa = document.getElementById("txtDescEmpresa").value;
    var txtRFC = document.getElementById("txtRFC").value;
    var txtRazonSocial = document.getElementById("txtRazonSocial").value;
    var txtRepresentanteLegal = document.getElementById("txtRepresentanteLegal").value;
    var txtCodigoPostal = document.getElementById("txtCodigoPostal").value;
    var colonia = document.getElementById("colonia").value;
    var txtCalle = document.getElementById("txtCalle").value;
    var txtNumeroExterior = document.getElementById("txtNumeroExterior").value;
    var txtNumeroInterior = document.getElementById("txtNumeroInterior").value;
    var lblDelegacion = document.getElementById("lblDelegacion").value;
    var lblCiudad = document.getElementById("lblCiudad").value;
    var lblEstado = document.getElementById("lblEstado").value;
    var lblPais = document.getElementById("lblPais").value;
    var txtAvisoPrivacidad = document.getElementById("txtAvisoPrivacidad").value;
    var imgEmpresaAlta = document.getElementById("imgEmpresaAlta").src;
    var idEmpresa = document.getElementById("ContentPlaceHolder1_hfEmpresa").value;
    var parametros = [];
    var btnGuardar = document.getElementById("btnGuardar").disabled;
    btnGuardar = true;

    if (txtDescEmpresa == "") {
        muestraMensajeGeneral("El nombre de la empresa es obligatorio.", btnGuardar);
    } else if (txtRFC == "") {
        muestraMensajeGeneral("El RFC de la empresa es obligatorio.", btnGuardar);
    } else if (txtRazonSocial == "") {
        muestraMensajeGeneral("La razón social empresa es obligatorio.", btnGuardar);
    } else if (txtRepresentanteLegal == "") {
        muestraMensajeGeneral("El representante legal de la empresa es obligatorio.", btnGuardar);
    } else if (txtCodigoPostal == "") {
        muestraMensajeGeneral("El código postal de la empresa es obligatorio.", btnGuardar);
    } else if (flagRFC) {
        muestraMensajeGeneral("El formato del RFC es incorrecto.", btnGuardar);
    } else if (colonia == "" || colonia == "0") {
        muestraMensajeGeneral("Favor de seleccionar la colonia.", btnGuardar);
    } else {
        parametros[0] = txtDescEmpresa.trim();
        parametros[1] = txtRFC.trim();
        parametros[2] = txtRazonSocial.trim();
        parametros[3] = txtRepresentanteLegal.trim();
        parametros[4] = txtCodigoPostal.trim();
        parametros[5] = colonia.trim();
        parametros[6] = txtCalle.trim();
        parametros[7] = txtNumeroExterior.trim();
        parametros[8] = txtNumeroInterior.trim();
        parametros[9] = lblDelegacion;
        parametros[10] = lblCiudad;
        parametros[11] = lblEstado;
        parametros[12] = lblPais;
        parametros[13] = txtAvisoPrivacidad;
        parametros[14] = byteImagen(imgEmpresaAlta, "imgEmpresaAlta");
        parametros[15] = idEmpresa;

        doAjax.call(settings = {
            url: 'Servicios/ServiceEmpresas.asmx/existeRFC'
        },
        params = { rfc: txtRFC },
        function success(response) {
            if (Boolean(response.d)) {
                muestraMensajeGeneral("El rfc ingresado ya pertenece a una empresa.", btnGuardarModificacion);
            } else {
                opcionGuardarEmpresa(parametros);
            }
        },
        function complete(response) { },
        showLoading = true);
    }
}

function opcionGuardarEmpresa(parametros) {
    document.getElementById("btnGuardar").disabled = true;

    doAjax.call(settings = {
        url: 'Servicios/ServiceEmpresas.asmx/agregaEmpresa'
    },
    params = { parametros: parametros },
    function success(response) {
        if (response.d >= 1) {
            muestraMensajeGeneral("La empresa se registró correctamente.", document.getElementById("btnGuardar").disabled = true);
            limpiarFormulario();
        }
    },
    function complete(response) { },
    showLoading = true);
}

function cancelarEmpresa() {
    limpiarFormulario();
}

function ocultaMensaje() {
    document.getElementById('mensajeError').style.display = 'none';
}

function obtenerDireccionModificaciones() {
    var cp = document.getElementById("txtCodigoPostalModificacion").value;
    var idColonia = document.getElementById("coloniaModificacion").value;

    doAjax.call(settings = {
        url: 'Servicios/ServiceEmpresas.asmx/obtenerDireccion'
    },
    params = { cp: cp, idColonia: idColonia },
    function success(response) {
        document.getElementById("lblDelegacionModificacion").innerHTML = response.d.DescDelegacionMunicipio;
        document.getElementById("lblCiudadModificacion").innerHTML = response.d.DescCiudad;
        document.getElementById("lblEstadoModificacion").innerHTML = response.d.DescEstado;
        document.getElementById("lblPaisModificacion").innerHTML = response.d.DescPais;
    },
    function complete(response) { },
    showLoading = true);
}

function llenaColoniasModif(descColonia, idColonia) {
    var cp = document.getElementById("txtCodigoPostalModificacion").value;
    var colonia = document.getElementById("coloniaModificacion");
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

function limpiarColoniasModificacion() {
    document.getElementById("lblDelegacionModificacion").innerHTML = "";
    document.getElementById("lblCiudadModificacion").innerHTML = "";
    document.getElementById("lblEstadoModificacion").innerHTML = "";
    document.getElementById("lblPaisModificacion").innerHTML = "";
    var colonia = document.getElementById("coloniaModificacion");
    for (i = colonia.options.length - 1 ; i >= 0 ; i--) {
        colonia.remove(i);
    }

    var option = document.createElement("option");
    option.text = "Seleccione";
    colonia.add(option);
}

var existe = "";
function btModificarEmpresa(idEmpresa) {
    var txtDescEmpresaMod = document.getElementById("txtDescEmpresaModificacion").value;
    var txtRFCMod = document.getElementById("txtRFCModificacion").value;
    var txtRFCModCopia = document.getElementById("txtRFModificacionCopia").value;
    var txtRazonSocialMod = document.getElementById("txtRazonSocialModificacion").value;
    var txtRepresentanteLegalMod = document.getElementById("txtRepresentanteLegalModificacion").value;
    var txtCodigoPostalMod = document.getElementById("txtCodigoPostalModificacion").value;
    var coloniaMod = document.getElementById("coloniaModificacion").value;
    var txtCalleMod = document.getElementById("txtCalleModificacion").value;
    var txtNumeroExteriorMod = document.getElementById("txtNumeroExteriorModificacion").value;
    var txtNumeroInteriorMod = document.getElementById("txtNumeroInteriorModificacion").value;
    var lblDelegacionMod = document.getElementById("lblDelegacionModificacion").value;
    var lblCiudadMod = document.getElementById("lblCiudadModificacion").value;
    var lblEstadoMod = document.getElementById("lblEstadoModificacion").value;
    var lblPaisMod = document.getElementById("lblPaisModificacion").value;
    var txtAvisoPrivacidadMod = document.getElementById("txtAvisoPrivacidadModificacion").value;
    var imgEmpresaMod = document.getElementById("imgEmpresaModificacion").src;
    var ddlGiro = document.getElementById("ddlGiroModificacion").value;
    var telefono = document.getElementById("txtTelefonoModificacion").value;
    var estatusEmpresa = document.getElementById("estatusEmpresa").value;
    var parametros = [];
    var btnGuardarModificacion = document.getElementById("btnGuardarModificacion").disabled;
    btnGuardarModificacion = true;

    if (txtDescEmpresaMod == "") {
        muestraMensajeGeneral("El nombre de la empresa es obligatorio.", btnGuardarModificacion);
    } else if (txtRFCMod == "") {
        muestraMensajeGeneral("El RFC de la empresa es obligatorio.", btnGuardarModificacion);
    } else if (txtRazonSocialMod == "") {
        muestraMensajeGeneral("La razón social empresa es obligatorio.", btnGuardarModificacion);
    } else if (txtRepresentanteLegalMod == "") {
        muestraMensajeGeneral("El representante legal de la empresa es obligatorio.", btnGuardarModificacion);
    } else if (txtCodigoPostalMod == "") {
        muestraMensajeGeneral("El código postal de la empresa es obligatorio.", btnGuardarModificacion);
    } else if (flagRFC) {
        muestraMensajeGeneral("El formato del RFC es incorrecto.", btnGuardarModificacion);
    } else if (coloniaMod == "" || coloniaMod == "0") {
        muestraMensajeGeneral("Favor de seleccionar la colonia.", btnGuardarModificacion);
    } else if (ddlGiro == "" || ddlGiro == "0") {
        muestraMensajeGeneral("Favor de seleccionar el giro empresarial.", btnGuardarModificacion);
    } else if (telefono == "" || telefono.length < 10) {
        muestraMensajeGeneral("Ingresa un número de teléfono válido.", btnGuardarModificacion);
    } else {
        parametros[0] = txtDescEmpresaMod.trim();
        parametros[1] = txtRFCMod.trim();
        parametros[2] = txtRazonSocialMod.trim();
        parametros[3] = txtRepresentanteLegalMod.trim();
        parametros[4] = txtCodigoPostalMod.trim();
        parametros[5] = coloniaMod.trim();
        parametros[6] = txtCalleMod.trim();
        parametros[7] = txtNumeroExteriorMod.trim();
        parametros[8] = txtNumeroInteriorMod.trim();
        parametros[9] = lblDelegacionMod;
        parametros[10] = lblCiudadMod;
        parametros[11] = lblEstadoMod;
        parametros[12] = lblPaisMod;
        parametros[13] = txtAvisoPrivacidadMod;
        parametros[14] = byteImagen(imgEmpresaMod, "imgEmpresaModificacion");
        parametros[15] = idEmpresa;
        parametros[16] = estatusEmpresa;
        if (txtRFCMod == txtRFCModCopia) {
            //opcionGuardarModificacion(parametros);
            muestraMensajeModificacionEmpresa();
            document.getElementById("txtRFModificacionCopia").value = document.getElementById("txtRFCModificacion").value;
        } else {
            doAjax.call(settings = {
                url: 'Servicios/ServiceEmpresas.asmx/existeRFC'
            },
            params = { rfc: txtRFCMod },
            function success(response) {
                if (Boolean(response.d)) {
                    muestraMensajeGeneral("El rfc ingresado ya pertenece a una empresa.", btnGuardarModificacion);
                } else {
                    //opcionGuardarModificacion(parametros);
                    muestraMensajeModificacionEmpresa();
                    document.getElementById("txtRFModificacionCopia").value = document.getElementById("txtRFCModificacion").value;
                }
            },
            function complete(response) { },
            showLoading = true);
        }
    }
}

function opcionGuardarModificacion(parametros) {
    document.getElementById("btnGuardarModificacion").disabled = true;

    doAjax.call(settings = {
        url: 'Servicios/ServiceEmpresas.asmx/modificarEmpresa'
    },
    params = { parametros: parametros },
    function success(response) {
        if (response.d == "01") {
            muestraMensajeGeneral("La empresa se modificó correctamente.", btnGuardarModificacion);
        } else {
            muestraMensajeGeneral("La empresa no se pudo modificar, favor de intentar mas tarde.", btnGuardarModificacion);
            limpiarFormulario();
        }
    },
    function complete(response) { },
    showLoading = true);
}

function otraModificacion() {
    document.getElementById("pnlBusqueda").style.display = 'block';
    document.getElementById("PnlModificacion").style.display = 'none';
    modificarEmpresa("1");
    
    document.getElementById("btnGuardarModificacion").disabled = false;
    limpiarFomularioAdjuntar();
}
function validaModulo() {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    var parametrosModulo = [];

    switch (modulo) {
        case "Alta":
            break;
        case "Baja":
            parametrosModulo[0] = "AppTema/images/icon-borrar.png";
            parametrosModulo[1] = "fn_borrarEmpresa";
            break;
        case "Consulta":
            parametrosModulo[0] = "AppTema/imagenes/icon-consulta.png";
            parametrosModulo[1] = "consultarEmpresa";
            break;
        case "Modificaciones":
            parametrosModulo[0] = "AppTema/imagenes/icon-editar.png";
            parametrosModulo[1] = "modificarEmpresa";
            break;
    }
    return parametrosModulo;
}

function buscaEmpresaPadre(modulo) {
    doAjax.call(settings = {
        url: 'Servicios/ServiceEmpresas.asmx/obtenerListaEmpresasActivas'
    },
    params = {modulo: modulo},
    function success(response) {
        populateDataTable(response);
    },
    function complete(response) { },
    showLoading = true);
}

function populateDataTable(data) {
    
    var parametros = validaModulo();
    $("#tablaEmpresaBaja").DataTable().clear();
    cursor = "style=cursor:pointer;";
    let newRow = '';


    data.d.forEach(function (element) {
        newRow = globalNombreModulo == "Baja"
            ? parseInt(element.IdEmpresa) == 2
                ? ""
                : "<span " + cursor + " ><img src=" + parametros[0] + " onclick=" + parametros[1] + "(" + element.IdEmpresa + ","
                        + element.LicenciasEnUso + ");" + "></span>"

            : "<span " + cursor + " ><img src=" + parametros[0] + " onclick=" + parametros[1] + "(" + element.IdEmpresa + ","
                        + element.LicenciasEnUso + ");" + "></span>";


        $('#tablaEmpresaBaja').dataTable().fnAddData([
          element.DescEmpresa,
          element.Licencias,
          element.DescEstatus,
          newRow
        ]);
    });
    document.getElementById("ocultaTabla").style.display = 'block';
}

function fn_bajaEmpresa() {
    if (globalIdEmpresa > 0) {

        doAjax.call(settings = {
            url: 'Servicios/ServiceEmpresas.asmx/borrarEmpresa'
        },
        params = { idEmpresa: globalIdEmpresa },
        function success(response) {
            document.getElementById("mensajeBorrarEmpresaReglaNegocio").style.display = 'none';
            //document.getElementById("mensajeAccion").style.display = 'block';
        },
        function complete(response) { },
        showLoading = true);

    } else {
        document.getElementById("mensajeBorrarEmpresaReglaNegocio").style.display = 'none';
    }
    buscaEmpresaPadre(2);
}



function llenaDatosConsulta(data) {
    document.getElementById("pnlBusqueda").style.display = 'none';
    document.getElementById("ocultaTabla").style.display = 'none';
    document.getElementById("lblDescEmpresaConsulta").innerHTML = data.d.DescEmpresa;
    document.getElementById("lblRFConsulta").innerHTML = data.d.RFC;
    document.getElementById("lblRazonSocialConsulta").innerHTML = data.d.RazonSocial;
    document.getElementById("lblRepresentanteLegalConsulta").innerHTML = data.d.RepresentanteLegal;
    document.getElementById("lblCalleConsulta").innerHTML = data.d.Calle;
    document.getElementById("lblNumeroExteriorConsulta").innerHTML = data.d.NumeroExterior;
    document.getElementById("lblNumeroInteriorConsulta").innerHTML = data.d.NumeroInterior;
    document.getElementById("lblCPConsulta").innerHTML = data.d.CodigoPostal.CodigoPostal;
    document.getElementById("lblColoniaConsulta").innerHTML = data.d.CodigoPostal.DescColonia;
    document.getElementById("lblDelegacionConsulta").innerHTML = data.d.CodigoPostal.DescDelegacionMunicipio;
    document.getElementById("lblCiudadConsulta").innerHTML = data.d.CodigoPostal.DescCiudad;
    document.getElementById("lblEstadoConsulta").innerHTML = data.d.CodigoPostal.DescEstado;
    document.getElementById("lblPaisConsulta").innerHTML = data.d.CodigoPostal.DescPais;
    document.getElementById("txtAvisoPrivacidadConsulta").value = data.d.AvisoPrivacidad;
    document.getElementById("txtAvisoPrivacidadConsulta").disabled = true;
    if (data.d.Estatus == "1") document.getElementById("lblEstatusConsulta").innerHTML = "Activo";
    else document.getElementById("lblEstatusConsulta").innerHTML = "Inactivo";
    imagen("imgEmpresaConsulta");
    if (data.d.logoStr != "") document.getElementById("imgEmpresaConsulta").src = "data:image/;base64," + data.d.logoStr;
    else document.getElementById("imgEmpresaConsulta").src = "";
    document.getElementById("pnlConsulta").style.display = 'block';
    document.getElementById("otraConsulta").style.display = 'block';
    document.getElementById("lblGiroConsulta").innerHTML = data.d.Valor;
    document.getElementById("lblTipoPlanEmpConsulta").innerHTML = data.d.TipoPlan; 
    document.getElementById("lblLicenciasEmpConsulta").innerHTML = data.d.Licencias;
    document.getElementById("lblPlanUsoEmpConsulta").innerHTML = data.d.LicenciasEnUso;
    document.getElementById("lblTelefonoEmpConsulta").innerHTML = data.d.Telefono;
}

function llenaDatosModificacion(data) { 
    globalValorIdEmpresa = data.d.IdEmpresa;
    document.getElementById("pnlBusqueda").style.display = 'none';
    document.getElementById("ocultaTabla").style.display = 'none';
    globalTxtDescEmpresa.value = data.d.DescEmpresa;
    globalTxtRFC.value = data.d.RFC;
    globalTxtRFModificacionCopia.value = data.d.RFC;
    globalTxtRazonSocial.value = data.d.RazonSocial;
    globalTxtRepresentanteLegal.value = data.d.RepresentanteLegal;
    globalTxtCalle.value = data.d.Calle;
    globalTxtNumeroExterior.value = data.d.NumeroExterior;
    globalTxtNumeroInterior.value = data.d.NumeroInterior;
    globalTxtCodigoPostal.value = data.d.CodigoPostal.CodigoPostal;
    globalLblDelegacion.innerHTML = data.d.CodigoPostal.DescDelegacionMunicipio;
    globalLblCiudad.innerHTML = data.d.CodigoPostal.DescCiudad;
    globalLblEstado.innerHTML = data.d.CodigoPostal.DescEstado;
    globalLblPais.innerHTML = data.d.CodigoPostal.DescPais;
    globalTxtAvisoPrivacidad.value = data.d.AvisoPrivacidad;
    globalDdlGiros.value = data.d.ClaveGiro;
    globalTxtTelefonoAltaEmpresa.value = data.d.Telefono;
    globalColonia.options[(0)] = new Option(data.d.CodigoPostal.DescColonia, data.d.CodigoPostal.IdColonia);
    globalImgEmpresa.src = data.d.logoStr != "" ? "data:image/;base64," + data.d.logoStr : "";
    globalDdlEstatus.value = data.d.Estatus;

    if (data.d.eslicenciBajoDemanda == 1) {
        globalTxtNumeroLicenciasEmpresas.disabled = true;
        globalCheckBoxBajoDemanda.checked = true;
        globalTxtNumeroLicenciasEmpresas.value = "";
        globalTxtNumeroLicenciasEmpresas.classList.remove("campos_importantes");


    } else {
        globalTxtNumeroLicenciasEmpresas.disabled = false;
        globalCheckBoxBajoDemanda.checked = false;
        globalTxtNumeroLicenciasEmpresas.value = data.d.Licencias;
        globalTxtNumeroLicenciasEmpresas.classList.add("campos_importantes");
    }
    fn_validaEmpresaMaster(data.d.IdEmpresa);


    
    document.getElementById("DivEstatus").style.display = 'block';
    document.getElementById("pnlAlta").style.display = 'block';
}

function fn_validaEmpresaMaster(idEmpresa) {
    if (2 == idEmpresa) {
        globalTxtNumeroLicenciasEmpresas.disabled = true;
        globalCheckBoxBajoDemanda.disabled = true;
        globalDdlEstatus.disabled = true;
    } else {
        globalTxtNumeroLicenciasEmpresas.disabled = false;
        globalCheckBoxBajoDemanda.disabled = false;
        globalDdlEstatus.disabled = false;
    }
}



function fn_borrarEmpresa(id, licenciasEnUso) {
    globalIdEmpresa = licenciasEnUso == 0 ? id : 0;
    
    if (licenciasEnUso > 0) {
        muestraMensajeGeneral('La empresa tiene licencias en uso activas, asegurese de dar de baja todas las licencias correspondientes para poder dar de baja la empresa. ');

      } else {
         globalSpanMsnBajaEmpresa.innerHTML = '¿Está seguro de borrar esta empresa?';
        document.getElementById("mensajeBorrarEmpresaReglaNegocio").style.display = 'block';

    }
}


function fn_cancelarBaja() {
    document.getElementById("mensajeBorrarEmpresaReglaNegocio").style.display = 'none';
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

function cancelarMensajeModificacionEmpresa() {
    document.getElementById("mensajeModificaEmpresa").style.display = 'none';
}

function muestraMensajeModificacionEmpresa() {
    document.getElementById("mensajeModificaEmpresa").style.display = 'block';
}

function confirmarMensajeModificacionMensaje(idEmpresa) {
    cancelarMensajeModificacionEmpresa();
    var txtDescEmpresaMod = document.getElementById("txtDescEmpresaModificacion").value;
    var txtRFCMod = document.getElementById("txtRFCModificacion").value;
    var txtRFCModCopia = document.getElementById("txtRFModificacionCopia").value;
    var txtRazonSocialMod = document.getElementById("txtRazonSocialModificacion").value;
    var txtRepresentanteLegalMod = document.getElementById("txtRepresentanteLegalModificacion").value;
    var txtCodigoPostalMod = document.getElementById("txtCodigoPostalModificacion").value;
    var coloniaMod = document.getElementById("coloniaModificacion").value;
    var txtCalleMod = document.getElementById("txtCalleModificacion").value;
    var txtNumeroExteriorMod = document.getElementById("txtNumeroExteriorModificacion").value;
    var txtNumeroInteriorMod = document.getElementById("txtNumeroInteriorModificacion").value;
    var lblDelegacionMod = document.getElementById("lblDelegacionModificacion").value;
    var lblCiudadMod = document.getElementById("lblCiudadModificacion").value;
    var lblEstadoMod = document.getElementById("lblEstadoModificacion").value;
    var lblPaisMod = document.getElementById("lblPaisModificacion").value;
    var txtAvisoPrivacidadMod = document.getElementById("txtAvisoPrivacidadModificacion").value;
    var imgEmpresaMod = document.getElementById("imgEmpresaModificacion").src;
    var idEmpresa = idEmpresa;
    var estatusEmpresa = document.getElementById("estatusEmpresa").value;
    var ddlGiroModificacion = document.getElementById("ddlGiroModificacion").value;
    var txtTelefonoMod = document.getElementById("txtTelefonoModificacion").value;

    var parametros = [];
    var btnGuardarModificacion = document.getElementById("btnGuardarModificacion").disabled;
    btnGuardarModificacion = true;

    if (txtDescEmpresaMod == "") {
        muestraMensajeGeneral("El nombre de la empresa es obligatorio.", btnGuardarModificacion);
    } else if (txtRFCMod == "") {
        muestraMensajeGeneral("El RFC de la empresa es obligatorio.", btnGuardarModificacion);
    } else if (txtRazonSocialMod == "") {
        muestraMensajeGeneral("La razón social empresa es obligatorio.", btnGuardarModificacion);
    } else if (txtRepresentanteLegalMod == "") {
        muestraMensajeGeneral("El representante legal de la empresa es obligatorio.", btnGuardarModificacion);
    } else if (txtCodigoPostalMod == "") {
        muestraMensajeGeneral("El código postal de la empresa es obligatorio.", btnGuardarModificacion);
    } else if (flagRFC) {
        muestraMensajeGeneral("El formato del RFC es incorrecto.", btnGuardarModificacion);
    } else if (coloniaMod == "" || coloniaMod == "0") {
        muestraMensajeGeneral("Favor de seleccionar la colonia.", btnGuardarModificacion);
    } else if (ddlGiroModificacion == "" || ddlGiroModificacion == "0") {
        muestraMensajeGeneral("Favor de seleccionar el giro empresarial.", btnGuardarModificacion);
    } else if (txtTelefonoMod == "" || txtTelefonoMod.length < 10) {
        muestraMensajeGeneral("Ingresa un número de teléfono válido.", btnGuardarModificacion);
    } else {
        parametros[0] = txtDescEmpresaMod.trim();
        parametros[1] = txtRFCMod.trim();
        parametros[2] = txtRazonSocialMod.trim();
        parametros[3] = txtRepresentanteLegalMod.trim();
        parametros[4] = txtCodigoPostalMod.trim();
        parametros[5] = coloniaMod.trim();
        parametros[6] = txtCalleMod.trim();
        parametros[7] = txtNumeroExteriorMod.trim();
        parametros[8] = txtNumeroInteriorMod.trim();
        parametros[9] = lblDelegacionMod;
        parametros[10] = lblCiudadMod;
        parametros[11] = lblEstadoMod;
        parametros[12] = lblPaisMod;
        parametros[13] = txtAvisoPrivacidadMod;
        parametros[14] = byteImagen(imgEmpresaMod, "imgEmpresaModificacion");
        parametros[15] = idEmpresa;
        parametros[16] = estatusEmpresa;
        parametros[17] = ddlGiroModificacion;
        parametros[18] = txtTelefonoMod;

        if (txtRFCMod == txtRFCModCopia) {
            opcionGuardarModificacion(parametros);
            //muestraMensajeModificacionEmpresa();
            document.getElementById("txtRFModificacionCopia").value = document.getElementById("txtRFCModificacion").value;
        } else {
            doAjax.call(settings = {
                url: 'Servicios/ServiceEmpresas.asmx/existeRFC'
            },
            params = { rfc: txtRFCMod },
            function success(response) {
                if (Boolean(response.d)) {
                    muestraMensajeGeneral("El rfc ingresado ya pertenece a una empresa.", btnGuardarModificacion);
                } else {
                    opcionGuardarModificacion(parametros);
                    //muestraMensajeModificacionEmpresa();
                    document.getElementById("txtRFModificacionCopia").value = document.getElementById("txtRFCModificacion").value;
                }
            },
            function complete(response) { },
            showLoading = true);
        }
    }
}



//carga modulos
function muestraModuloEmpresa(modulo, pnlAlta, pnlBusqueda, otraConsulta, esEmpresa) {
    var modulo;
    switch (modulo) {
        case "Alta":
            globalValorIdEmpresa = 0;
            fn_obtenerPlanContratado(globalDdlTipoPlan);
            document.getElementById(pnlAlta).style.display = 'block';
            document.getElementById(pnlBusqueda).style.display = 'none';
            document.getElementById(otraConsulta).style.display = 'none';
            document.getElementById("DivEstatus").style.display = 'none';
            fn_checkLicenciasBajoDemanda();
            break;
        case "Baja":
            document.getElementById(pnlAlta).style.display = 'none';
            document.getElementById(pnlBusqueda).style.display = 'block';
            document.getElementById(otraConsulta).style.display = 'none';
            if (1 == esEmpresa) {
                buscaEmpresaPadre(2);
            }
            break;
        case "Consulta":
            if (globalEsInstanciaSindicato) { // globalEsInstanciaSindicato from funcionesGenerales
                buscaEmpresaPadre(3);
                document.getElementById(pnlBusqueda).style.display = 'block';
            } else {
                consultarEmpresa(2);
            }
            document.getElementById(otraConsulta).style.display = 'none';
            document.getElementById(pnlAlta).style.display = 'none';
            break;
        case "Modificaciones":    
            fn_obtenerPlanContratado(globalDdlTipoPlan);
            fn_checkLicenciasBajoDemanda();
            fn_cargaModuloModificacion();
            document.getElementById(pnlAlta).style.display = 'none';
            document.getElementById(otraConsulta).style.display = 'none';
            break;
    }
}

function fn_checkLicenciasBajoDemanda() {
    $("#checkBoxBajoDemanda").click(function (event) {
        if (this.checked) {
             globalTxtNumeroLicenciasEmpresas.disabled = true;
             globalTxtNumeroLicenciasEmpresas.value = "";
             globalTxtNumeroLicenciasEmpresas.classList.remove("campos_importantes");
        } else {
            globalTxtNumeroLicenciasEmpresas.disabled = false;
            globalTxtNumeroLicenciasEmpresas.classList.add("campos_importantes");
        }
    });
}

function fn_cancelaModificacionEmpresa() {
    document.getElementById('divMensajeModificarEmpresa').style.display = 'none';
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

function fn_realizarOtraConsulta() {
    buscaEmpresaPadre(3);
    document.getElementById("pnlConsulta").style.display = 'none';
    document.getElementById("pnlBusqueda").style.display = 'block';
}

function limpiarFomularioAdjuntar() {
    globalbtnImagen.value = '';
    globalbtnImagen.src = '';
    globalLblImagen.innerHTML = '';
    globalImgEmpresa.src = '';
    controlarModalArchivos.reiniciarContenedorModales();
}