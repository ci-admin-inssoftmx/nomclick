var globalDdlEmpresa = document.getElementById('ddlEmpresa');
var globalDdlSubEmpresa = document.getElementById('ddlSubEmpresa');
var globalLblEmpresaAlta = document.getElementById('lblEmpresaAlta');
var globalLblSubEmpresaAlta = document.getElementById('lblSubEmpresaAlta');

//funcion para llenar los filtros de empresa y subempresa
function cargarFuncionesCentroDeTrabajo() {
    obtenerTipoAccesoSesionUsuarios();
    doAjax.filtroEmpresa(function () {
        globalDdlEmpresa.selectedIndex = 1;
        globalDdlEmpresa.onchange();
    });
    fn_IniciaTablaCentroTrabajo();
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
                globalLblSubEmpresaAlta.innerHTML = 'Empresa:';
            }

        }
    },
    function complete(response) { },
    showLoading = true);
}

function fn_obtenerDatosCentroTrabajoPorAccion() {
    //Accion del modulo 
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    //De acuerdo a la accion del modulo se mostrara ya sea el modulo de alta o el modulo de busqueda
    switch (modulo) {
        case "Alta":
            document.getElementById("divInputCT").style.display = 'block';
            document.getElementById("pnlAlta").style.display = 'block';
            document.getElementById("divBotonesAltaCT").style.display = 'block';
            document.getElementById("pnlBusqueda").style.display = 'none';
            break;
        case "Baja":
            fn_obtenerDatosCentroTrabajo(true);//centros de trabajo activos
            document.getElementById("pnlAlta").style.display = 'none';
            document.getElementById("pnlBusqueda").style.display = 'block';
            break;
        case "Consulta":
            fn_obtenerDatosCentroTrabajo(true);//centros de trabajo activos
            document.getElementById("pnlAlta").style.display = 'none';
            document.getElementById("pnlBusqueda").style.display = 'block';
            break;
        case "Modificaciones":
            fn_obtenerDatosCentroTrabajo(false);//centros de trabajo activos
            document.getElementById("pnlAlta").style.display = 'none';
            document.getElementById("pnlBusqueda").style.display = 'block';
            document.getElementById("divBotonesModificacionCT").style.display = 'none';
            break;
    }
}
//funcion para obtener informacion para llenar las tablas de baja consulta y modificacion de centros de trabajo 
function fn_obtenerDatosCentroTrabajo(soloCentrosActivos) {
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    var url = '';

    if (soloCentrosActivos) {
        url = 'Servicios/ServiceCentroDeTrabajo.asmx/obtenerCentrosDeTrabajoActivos';
    } else {
        url = 'Servicios/ServiceCentroDeTrabajo.asmx/obtenerCentrosDeTrabajoActivosYnoActivos';
    }

    doAjax.call(settings = {
        url: url
    },
    params = { idEmpresa: idEmpresa },
    function success(response) {
        llenarTabla(JSON.stringify(response));
    },
    function complete(response) { },
    showLoading = true);
}

function llenarTabla(data) {
    var parametros = fn_ObtenerIconoyAccion();
    cursor = "style=cursor:pointer;";
    var datajson = JSON.parse(data);
    $("#tablaCentroDeTrabajo").DataTable().clear();

    var length = Object.keys(datajson.d).length;
    for (var i = 0; i < length; i++) {
        var centroTrabajo = datajson.d[i];
        if (centroTrabajo.estatus == 1) centroTrabajo.estatus = "Activo"
        else centroTrabajo.estatus = "Inactivo"
        var newRow = "<span " + cursor + " ><img src=" + parametros[0] + " onclick=" + parametros[1] + "(" + centroTrabajo.idCentroDeTrabajo + ");" + "></span>";
        $('#tablaCentroDeTrabajo').dataTable().fnAddData([
          centroTrabajo.nombre,
          centroTrabajo.estatus,
          newRow
        ]);
    }
    $("#tablaCentroDeTrabajo").DataTable().draw();
    document.getElementById("tablaOcultaCentroTrabajo").style.display = 'block';
}
//funcion para que por accion mande llamar su funcion correspondiente en el datatable
function fn_ObtenerIconoyAccion() {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    var parametrosIconoyAccion = [];
    switch (modulo) {
        case "Alta":
            break;
        case "Baja":
            parametrosIconoyAccion[0] = "AppTema/images/icon-borrar.png";
            parametrosIconoyAccion[1] = "fn_DtAccionBorrarCentroDeTrabajo";
            break;
        case "Consulta":
            parametrosIconoyAccion[0] = "AppTema/imagenes/icon-consulta.png";
            parametrosIconoyAccion[1] = "fn_ObtenerInfoCentroTrabajo";
            break;
        case "Modificaciones":
            parametrosIconoyAccion[0] = "AppTema/imagenes/icon-editar.png";
            parametrosIconoyAccion[1] = "fn_ObtenerInfoCentroTrabajo";
            break;
    }
    return parametrosIconoyAccion;
}

//obtener direccion mediante el nombre de la colonia
function obtenerDireccionCT() {
    var cp = document.getElementById("txtCP").value;
    var idColonia = document.getElementById("colonia").value;

    doAjax.call(settings = {
        url: 'Servicios/ServiceEmpresas.asmx/obtenerDireccion'
    },
    params = { cp: cp, idColonia: idColonia },
    function success(response) {
        document.getElementById("lblAlcaldia").innerHTML = response.d.DescDelegacionMunicipio;
        document.getElementById("lblCiudad").innerHTML = response.d.DescCiudad;
        document.getElementById("lblEstado").innerHTML = response.d.DescEstado;
        document.getElementById("lblPais").innerHTML = response.d.DescPais;
    },
    function complete(response) { },
    showLoading = true);
}

/*----------------------------------------------------------------------------------------
------------------------------------ALTA--------------------------------------------------
------------------------------------------------------------------------------------------*/

//funcion para cancelar el alta de un centro de trabajo
function fn_CancelarCentroDeTrabajo() {
    if (globalDdlEmpresa.value == 0) {
        globalDdlEmpresa.selectedIndex = 1;
        globalDdlEmpresa.onchange();
    }

    globalDdlSubEmpresa.value = 0;
    limpiarColonias("colonia");
    limpiarFormulario();
}
//funcion para la validacion de centro de trabajo
function fn_ExiteCentroDeTrabajo() {
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    var nombreCentro = document.getElementById("txtCentroTrabajo").value;

    if (nombreCentro.trim().length > 0) {
        doAjax.call(settings = {
            url: 'Servicios/ServiceCentroDeTrabajo.asmx/existeNombreCentroDeTrabajo'
        },
        params = { idEmpresa: idEmpresa, nombreCentro: nombreCentro },
        function success(response) {
            if (response.d) {
                document.getElementById("txtCentroTrabajo").value = '';
                muestraMensajeGeneral("El nombre del centro de trabajo ya existe, favor de cambiar el nombre.", document.getElementById("btnGuardar").disabled);
            }
        },
        function complete(response) { },
        showLoading = true);
    }
}
//funcion para mostrar mensajes de campos obligatorios y mandar a llamar la funcion de guardar
function fn_ValidarAltaCentroDeTrabajo() {
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    var txtCentroTrabajo = document.getElementById("txtCentroTrabajo").value;
    var txtResponsable = document.getElementById("txtResponsable").value;
    var txtCalle = document.getElementById("txtCalle").value;
    var txtNoExterior = document.getElementById("txtNoExterior").value;
    var txtNoInterior = document.getElementById("txtNoInterior").value;
    var txtCP = document.getElementById("txtCP").value;
    var colonia = document.getElementById("colonia").value;
    var lblAlcaldia = document.getElementById("lblAlcaldia").value;
    var lblCiudad = document.getElementById("lblCiudad").value;
    var lblEstado = document.getElementById("lblEstado").value;
    var lblPais = document.getElementById("lblPais").value;
    var txtTelefono = document.getElementById("txtTelefono").value;
    var btnGuardar = document.getElementById("btnGuardar").disabled;
    var parametros = {};
    btnGuardar = true;

    if (globalDdlEmpresa.value == 0) {
        muestraMensajeGeneral("Favor de seleccionar la empresa.", btnGuardar);
    } else if (txtCentroTrabajo == "") {
        muestraMensajeGeneral("Es necesario completar el nombre del centro de trabajo.", btnGuardar);
    } else if (txtResponsable == "") {
        muestraMensajeGeneral("Es necesario completar responsable del centro de trabajo.", btnGuardar);
    } else if (txtCalle == "") {
        muestraMensajeGeneral("Es necesario completar nombre de calle del centro de trabajo.", btnGuardar);
    } else if (txtNoExterior == "") {
        muestraMensajeGeneral("Es necesario completar numero exterior del centro de trabajo.", btnGuardar);
    } else if (txtCP == "") {
        muestraMensajeGeneral("Es necesario completar codigo postal del centro de trabajo.", btnGuardar);
    } else if (colonia == "" || colonia == "0") {
        muestraMensajeGeneral("Favor de seleccionar la colonia.", btnGuardar);
    } else if (txtTelefono == "") {
        muestraMensajeGeneral("Es necesario completar telefono del centro de trabajo.", btnGuardar);
    } else {
        parametros = {
            infoEmpresa: { IdEmpresa: idEmpresa },
            nombre: txtCentroTrabajo,
            estatus: 1,
            responsable: txtResponsable,
            calle: txtCalle,
            numeroExterior: txtNoExterior,
            numeroInterior: txtNoInterior,
            infoCP: {
                CodigoPostal: txtCP,
                IdColonia: colonia
            },
            telefono: txtTelefono,
            niveles: generarObjetoNiveles()
        }

        fn_GuardarCentroDeTrabajo(parametros)
    }
}
//funcion para mandar parametros a guardar de Centro de trabajo
function fn_GuardarCentroDeTrabajo(parametros) {
    doAjax.call(settings = {
        url: 'Servicios/ServiceCentroDeTrabajo.asmx/agregarCentroDeTrabajo'
    },
    params = { parametroCentroTrabajo: parametros },
    function success(response) {
        if (response.d) {
            muestraMensajeGeneral("El Centro de trabajo se añadio satisfactoriamente.", document.getElementById("btnGuardar").disabled);
            fn_CancelarCentroDeTrabajo();//se manda llamar esta funcion para limpiar campos del formulario
            reiniciarSeccionNiveles();
        } else {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled = true);
        }
    },
    function complete(response) { },
    showLoading = true);
}

/*----------------------------------------------------------------------------------------
------------------------------------BAJA--------------------------------------------------
------------------------------------------------------------------------------------------*/
//Accion DT borrar centro de trabajo
function fn_DtAccionBorrarCentroDeTrabajo(id) {
    document.getElementById("hiddenIdCentroTrabajo").value = id
    document.getElementById("mensajeBorrarCentroTrabajo").style.display = 'block';
}

function fn_BorrarCentroTrabajo() {
    var idCentroDeTrabajo = document.getElementById("hiddenIdCentroTrabajo").value;

    if (idCentroDeTrabajo > 0) {
        doAjax.call(settings = {
            url: 'Servicios/ServiceCentroDeTrabajo.asmx/bajaLogicaCentroDeTrabajo'
        },
        params = { idCentroDeTrabajo: idCentroDeTrabajo },
        function success(response) {
            if (response.d) {
                fn_obtenerDatosCentroTrabajoPorAccion();
                document.getElementById("mensajeBorrarCentroTrabajo").style.display = 'none';
                muestraMensajeGeneral("El Centro de trabajo fue eliminado satisfactoriamente.", document.getElementById("btnGuardar").disabled);
            } else {
                muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled = true);
            }
        },
        function complete(response) { },
        showLoading = true);
    }
}

function fn_CancelarBorrarCentroTrabajo() {
    document.getElementById("mensajeBorrarCentroTrabajo").style.display = 'none';
}

//obtener informacion para consulta y modificacion
function fn_ObtenerInfoCentroTrabajo(id) {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    document.getElementById("hiddenIdCentroTrabajo").value = id;

    doAjax.call(settings = {
        url: 'Servicios/ServiceCentroDeTrabajo.asmx/obtenerInformacionCentroDeTrabajoPorId'
    },
    params = { idCentroDeTrabajo: id },
    function success(response) {
        fn_OcultarBusquedaMostrarPanel(response);

        obtenerNivelesOrganizacionales(id);
    },
    function complete(response) { },
    showLoading = true);
}
//Ocultar  modulo de busquedad
function fn_OcultarBusquedaMostrarPanel(data) {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    switch (modulo) {
        case "Consulta":
            fn_LlenarDatosConsultaCentroDeTrabajo(data);
            document.getElementById("pnlConsulta").style.display = 'block';
            document.getElementById("divOtraConsulta").style.display = 'block';
            document.getElementById("pnlBusqueda").style.display = 'none';
            document.getElementById("pnlFiltros").style.display = 'none';
            break;
        case "Modificaciones":
            fn_LlenarDatosModificacionCentroDeTrabajo(data);
            document.getElementById("pnlAlta").style.display = 'block';
            document.getElementById("divInputCT").style.display = 'block';
            document.getElementById("ddlEmpresa").disabled = true;
            document.getElementById("ddlSubEmpresa").disabled = true;
            document.getElementById("pnlBusqueda").style.display = 'none';
            break;
    }
}
/*----------------------------------------------------------------------------------------
------------------------------------CONSULTA----------------------------------------------
-----------------------------------------------------------------------------------------*/
//funcion para llenar los campos del centro de trabajo en la consulta
function fn_LlenarDatosConsultaCentroDeTrabajo(data) {
    if (data.d.infoEmpresa.Empresa.DescEmpresa == null) {
        document.getElementById('lblEmpresa').innerHTML = data.d.infoEmpresa.DescEmpresa;
        document.getElementById('lblSubEmpresa').innerHTML = "";
    } else {
        document.getElementById('lblEmpresa').innerHTML = data.d.infoEmpresa.Empresa.DescEmpresa;
        document.getElementById('lblSubEmpresa').innerHTML = data.d.infoEmpresa.DescEmpresa;
    }
    document.getElementById('lblCentroTrabajo').innerHTML = data.d.nombre;
    document.getElementById('lblResponsable').innerHTML = data.d.responsable;
    document.getElementById('lblCalle').innerHTML = data.d.calle;
    document.getElementById('lblNumeroExterior').innerHTML = data.d.numeroExterior;
    document.getElementById('lblNumeroInterior').innerHTML = data.d.numeroInterior;
    document.getElementById('lblCP').innerHTML = data.d.infoCP.CodigoPostal;
    document.getElementById('lblColonia').innerHTML = data.d.infoCP.DescColonia;
    document.getElementById('lblAlcaldiaCT').innerHTML = data.d.infoCP.DescDelegacionMunicipio;
    document.getElementById('lblCiudadCT').innerHTML = data.d.infoCP.DescCiudad;
    document.getElementById('lblEstadoCT').innerHTML = data.d.infoCP.DescEstado;
    document.getElementById('lblPaisCT').innerHTML = data.d.infoCP.DescPais;
    document.getElementById('lblEstatus').innerHTML = data.d.estatus == 1 ? "Activo" : "Inactivo";
    document.getElementById('lblTelefonoCT').innerHTML = data.d.telefono;
}
//funcion para realizar otra consulta
function fn_RealizarOtraConsultaCentroTrabajo() {
    document.getElementById("pnlConsulta").style.display = 'none';
    document.getElementById("pnlBusqueda").style.display = 'block';
    document.getElementById("pnlFiltros").style.display = 'block';
    document.getElementById("divOtraConsulta").style.display = 'none';
}
/*----------------------------------------------------------------------------------------
------------------------------------MODIFICACION------------------------------------------
-----------------------------------------------------------------------------------------*/
//funcion para llenar los campos de centro de trabajo para datos de modificacion
function fn_LlenarDatosModificacionCentroDeTrabajo(data) {
    var ddlColonia = document.getElementById("colonia")

    fn_removeOpcionesDdlAndAdd(ddlColonia, data.d.infoCP.DescColonia, data.d.infoCP.IdColonia);

    globalDdlSubEmpresa.value = data.d.infoEmpresa.IdEmpresa;
    document.getElementById("txtCentroTrabajo").value = data.d.nombre;
    document.getElementById("txtResponsable").value = data.d.responsable;
    document.getElementById("txtCalle").value = data.d.calle;
    document.getElementById("txtNoExterior").value = data.d.numeroExterior;
    document.getElementById("txtNoInterior").value = data.d.numeroInterior;
    document.getElementById("txtCP").value = data.d.infoCP.CodigoPostal;
    document.getElementById("lblAlcaldia").innerHTML = data.d.infoCP.DescDelegacionMunicipio;
    document.getElementById("lblCiudad").innerHTML = data.d.infoCP.DescCiudad;
    document.getElementById("lblEstado").innerHTML = data.d.infoCP.DescEstado;
    document.getElementById("lblPais").innerHTML = data.d.infoCP.DescPais;
    document.getElementById("txtTelefono").value = data.d.telefono;
    document.getElementById("ddlEstatus").value = data.d.estatus;
    document.getElementById("idEstatusDiv").style.display = 'block';
    document.getElementById("divBotonesModificacionCT").style.display = 'block';
}
//llenar campos seleccionables
function fn_removeOpcionesDdlAndAdd(objetoHtml, text, value) {
    for (i = objetoHtml.options.length - 1 ; i >= 0 ; i--) {
        objetoHtml.remove(i);
    }
    var option = document.createElement("option");
    option.text = text;
    option.value = value;
    option.selected = value;
    objetoHtml.options.add(option);
}
//funcion para cancelar la modificacion
function fn_CancelarModificacionCentroTrabajo() {
    document.getElementById("pnlAlta").style.display = 'none';
    document.getElementById("divInputCT").style.display = 'none';
    document.getElementById("pnlBusqueda").style.display = 'block';
    document.getElementById("ddlEmpresa").disabled = false;
    document.getElementById("ddlSubEmpresa").disabled = false;
    document.getElementById("divBotonesModificacionCT").style.display = 'none';
}

function fn_MostrarMensajeModificarCentroDeTrabajo() {
    var txtCentroTrabajo = document.getElementById("txtCentroTrabajo").value;
    var txtResponsable = document.getElementById("txtResponsable").value;
    var txtCalle = document.getElementById("txtCalle").value;
    var txtNoExterior = document.getElementById("txtNoExterior").value;
    var txtNoInterior = document.getElementById("txtNoInterior").value;
    var txtCP = document.getElementById("txtCP").value;
    var colonia = document.getElementById("colonia").value;
    var txtTelefono = document.getElementById("txtTelefono").value;
    if (txtCentroTrabajo == "") {
        muestraMensajeGeneral("Es necesario completar nombre centro de trabajo.", btnGuardar);
    } else if (txtResponsable == "") {
        muestraMensajeGeneral("Es necesario completar responsable del centro de trabajo.", btnGuardar);
    } else if (txtCalle == "") {
        muestraMensajeGeneral("Es necesario completar nombre de calle del centro de trabajo.", btnGuardar);
    } else if (txtNoExterior == "") {
        muestraMensajeGeneral("Es necesario completar numero exterior del centro de trabajo.", btnGuardar);
    } else if (txtCP == "") {
        muestraMensajeGeneral("Es necesario completar codigo postal del centro de trabajo.", btnGuardar);
    } else if (colonia == "" || colonia == "0") {
        muestraMensajeGeneral("Favor de seleccionar la colonia.", btnGuardar);
    } else if (txtTelefono == "") {
        muestraMensajeGeneral("Es necesario completar telefono del centro de trabajo.", btnGuardar);
    } else {
        document.getElementById("mensajeModificarCentroTrabajo").style.display = 'block';
    }
}

function fn_cancelarMensajeModificacion() {
    document.getElementById("mensajeModificarCentroTrabajo").style.display = 'none';
}

function fn_GuardarModificacionDeCentroDeTrabajo() {
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    var txtCentroTrabajo = document.getElementById("txtCentroTrabajo").value;
    var txtResponsable = document.getElementById("txtResponsable").value;
    var txtCalle = document.getElementById("txtCalle").value;
    var txtNoExterior = document.getElementById("txtNoExterior").value;
    var txtNoInterior = document.getElementById("txtNoInterior").value;
    var txtCP = document.getElementById("txtCP").value;
    var colonia = document.getElementById("colonia").value;
    var txtTelefono = document.getElementById("txtTelefono").value;
    var parametros = {
        infoEmpresa: { IdEmpresa: idEmpresa },
        nombre: txtCentroTrabajo,
        estatus: 1,
        responsable: txtResponsable,
        calle: txtCalle,
        numeroExterior: txtNoExterior,
        numeroInterior: txtNoInterior,
        infoCP: {
            CodigoPostal: txtCP,
            IdColonia: colonia
        },
        telefono: txtTelefono,
        niveles: generarObjetoNiveles()
    }

    document.getElementById("mensajeModificarCentroTrabajo").style.display = 'none';
    document.getElementById("divInputCT").style.display = 'none';
    document.getElementById("ddlEmpresa").disabled = false;
    document.getElementById("ddlSubEmpresa").disabled = false;

    var idCentroDeTrabajo = document.getElementById("hiddenIdCentroTrabajo").value;

    doAjax.call(settings = {
        url: 'Servicios/ServiceCentroDeTrabajo.asmx/modificarCentroDeTrabajo'
    },
    params = { parametroCentroTrabajo: parametros, idCentroDeTrabajo: idCentroDeTrabajo },
    function success(response) {
        if (response.d) {
            fn_obtenerDatosCentroTrabajoPorAccion();
            muestraMensajeGeneral("El Centro de trabajo se modifico satisfactoriamente.", document.getElementById("btnGuardar").disabled);
        } else {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled = true);
        }
    },
    function complete(response) { },
    showLoading = true);
}



/********************************* NIVELES ********************************/
/* Identificador de la accion donde se en cuentra el usuario. */
var idAccion = parseInt(getUrlVars()['accion']);

/** Conjunto de niveles predeterminados. */
var nivelesPredeterminados = ['Segmento', 'Área', 'Puesto'];

/**  Conjunto de niveles a guardar. */
var conGuardarNiveles = [];

/**  Conjunto de identificadores de niveles a eliminar. */
var conEliminarNiveles = [];

/** Constante de item para un sub-nivel */
const divSubNivel = '<div id="{idSubNivel}"><span>{descSubNivel}</span>{buttonRemover}</div>';

/** Constante de boton de remover del item para un sub-nivel */
const buttonRemover = '&nbsp<button type="button" class="d-flex align-items-center justify-content-center" onclick="{funcionRemover}"><span>X</span></button>'

/**
* Permite cargar los niveles inferiores de un CT.
*/
function obtenerNivelesOrganizacionales(idCentroDeTrabajo) {
    reiniciarSeccionNiveles();

    doAjax.call(settings = {
        url: 'Servicios/ServiceCentroDeTrabajo.asmx/obtenerNivelesOrganizacionales'
    },
    params = { idAccion: idAccion, idCentroDeTrabajo: idCentroDeTrabajo },
    function success(response) {
        if (response != null && response.d != null && response.d.length > 0) {
            response.d.forEach(function (nivel) {
                generarEstructuraSubNiveles(nivel.subNiveles, nivel);
            });
        }
    },
    function complete(response) { },
    showLoading = true);
}

/**
* Maneja la adecion de niveles existentes.
*/
function generarEstructuraSubNiveles(conjunto, nivelPadre) {
    if (nivelPadre != null) {
        agregarIdenNivelPadre(nivelPadre);
    }

    if (conjunto != null && conjunto.length > 0) {
        conjunto.forEach(function (nivel) {
            if (nivelPadre != null) {
                agregarSubNivelExistente(nivel, nivelPadre);
            }

            if (nivel.subNiveles != null && nivel.subNiveles.length > 0) {
                generarEstructuraSubNiveles(nivel.subNiveles, nivel);
            }
        });
    }
}

/**
* Adiciona el identificador del nivel padre.
*/
function agregarIdenNivelPadre(nivelPadre) {
    if (nivelPadre != null) {
        var descNivelPadre = generarIdentificadorValido(nivelPadre.descripcion);

        $('#ddlIden' + descNivelPadre).val(nivelPadre.idNivel);
    }
}

/**
* Agrega un sub-nivel existente al panel de sub-niveles.
*/
function agregarSubNivelExistente(nivel, nivelPadre) {
    var identificador = nivel.idNivel;
    var descripcion = nivel.descripcion;
    var descNivelPadre = generarIdentificadorValido(nivelPadre.descripcion);
    var idSubNivel = descNivelPadre + '_' + generarIdentificadorValido(descripcion);
    var fragmento = '';
    $contenedorSubNiveles = undefined;

    switch (idAccion) {
        case 1:
            $contenedorSubNiveles = $('#sn' + descNivelPadre);

            var funcionRemover = 'removerSubNivelNuevo(\'' + idSubNivel + '\');';
            fragmento = divSubNivel.replace('{idSubNivel}', idSubNivel)
                .replace('{descSubNivel}', descripcion)
                .replace('{buttonRemover}', buttonRemover.replace('{funcionRemover}', funcionRemover));
            break;
        case 3:
            $contenedorSubNiveles = $('#csn' + descNivelPadre);

            fragmento = divSubNivel.replace('{idSubNivel}', idSubNivel)
                .replace('{descSubNivel}', descripcion)
                .replace('{buttonRemover}', '');
            break;
        case 4:
            $contenedorSubNiveles = $('#sn' + descNivelPadre);

            var funcionRemover = 'removerSubNivelExistente(\'' + idSubNivel + '\', ' + identificador + ');';
            fragmento = divSubNivel.replace('{idSubNivel}', idSubNivel)
                .replace('{descSubNivel}', descripcion)
                .replace('{buttonRemover}', buttonRemover.replace('{funcionRemover}', funcionRemover));
            break;
    }

    if ($contenedorSubNiveles != undefined && $contenedorSubNiveles.length > 0) {
        $contenedorSubNiveles.append(fragmento);
    }
}

/**
* Remueve un sub-nivel existente del panel de sub-niveles.
*/
function removerSubNivelExistente(idSubNivel, identificador) {
    conEliminarNiveles.push(identificador);

    $('#' + idSubNivel).remove();
}

/**
* Agrega un sub-nivel nuevo al panel de sub-niveles.
*/
function agregarSubNivelNuevo(descNivelPadre) {
    var descripcionPadre = descNivelPadre;
    descNivelPadre = generarIdentificadorValido(descNivelPadre);

    $campoDescNivelPadre = $('#ddlDesc' + descNivelPadre);
    $contenedorSubNiveles = $('#sn' + descNivelPadre);

    var descripcion = $campoDescNivelPadre.val();
    var idSubNivel = descNivelPadre + '_' + generarIdentificadorValido(descripcion);

    $contenedorSubNivelesAgregados = $('#sn' + descNivelPadre + ' div > span');
    var nivelesAgregados = [];

    for (var i = 0; i < $contenedorSubNivelesAgregados.length; i++) {
        nivelesAgregados.push($contenedorSubNivelesAgregados[i].innerText.toUpperCase());
    }

    if (descripcion.trim().length <= 0) {
        muestraMensajeGeneralSinBoton('Es necesario completar ' + descripcionPadre + '.');
    } else if (nivelesAgregados.indexOf(descripcion.toUpperCase()) >= 0) {
        muestraMensajeGeneralSinBoton('El valor "' + descripcion + '" ya existe.');
    } else if ($contenedorSubNiveles.length > 0) {
        $campoDescNivelPadre.val('');

        var funcionRemover = 'removerSubNivelNuevo(\'' + idSubNivel + '\');';
        var fragmento = divSubNivel.replace('{idSubNivel}', idSubNivel)
            .replace('{descSubNivel}', descripcion)
            .replace('{buttonRemover}', buttonRemover.replace('{funcionRemover}', funcionRemover));

        $contenedorSubNiveles.append(fragmento);
    }
}

/**
* Remueve un sub-nivel nuevo del panel de sub-niveles.
*/
function removerSubNivelNuevo(idSubNivel) {
    $('#' + idSubNivel).remove();
}

/**
* Reinicia las variables globales y los paneles de sub-niveles.
*/
function reiniciarSeccionNiveles() {
    conGuardarNiveles = [];
    conEliminarNiveles = [];

    nivelesPredeterminados.forEach(function (descNivelPadre) {
        descNivelPadre = generarIdentificadorValido(descNivelPadre);

        $('#ddlIden' + descNivelPadre).val('0');
        $('#ddlDesc' + descNivelPadre).val('');

        if ($('#csn' + descNivelPadre + ' *').length > 0) {
            $('#csn' + descNivelPadre + ' *').remove();
        }
    });

    $('[class$="SubNiveles"][id^="sn"] *').remove();
}

/**
* Genera con base a la informacion en los contenedores de 
* los niveles el conjunto de objetos con los datos de los niveles agregados.
*/
function generarObjetoNiveles() {
    eliminarNiveles();

    nivelesPredeterminados.forEach(function (descNivelPadre) {
        var descripcionPadre = descNivelPadre;
        descNivelPadre = generarIdentificadorValido(descNivelPadre);

        $campoIdenNivelPadre = $('#ddlIden' + descNivelPadre);
        $contenedorSubNiveles = $('#sn' + descNivelPadre + ' div > span');

        var nivelPadre = {
            'idNivel': $campoIdenNivelPadre.val(),
            'descripcion': descripcionPadre,
            'idPadre': 0,
            'subNiveles': []
        }

        if ($contenedorSubNiveles.length > 0) {
            $contenedorSubNiveles.each(function (index, value) {
                var nivel = {
                    'idNivel': 0,
                    'descripcion': value.innerText,
                    'idPadre': nivelPadre.idNivel,
                    'subNiveles': []
                }

                nivelPadre.subNiveles.push(nivel);
            });
        }

        conGuardarNiveles.push(nivelPadre);
    });

    return conGuardarNiveles;
}

/**
* Realiza la eliminacion fisica de los niveles
* con base al identificador del nivel.
*/
function eliminarNiveles() {
    if (conEliminarNiveles.length > 0) {
        doAjax.call(settings = {
            url: 'Servicios/ServiceCentroDeTrabajo.asmx/eliminarNiveles'
        },
        params = { niveles: conEliminarNiveles },
        function success(response) {
            if (response != null && !response.d) {
                muestraMensajeGeneralSinBoton(globalErrorMessage);
            }
        },
        function complete(response) { },
        showLoading = true);
    }
}

/**
* Objeto con funciones onchage por campo.
*/
var centroDeTrabajoOnChange = {
    empresa: function () {
        doAjax.filtroSubempresa({ idEmpresaPadre: globalDdlEmpresa.value }, function () {
            if (globalDdlEmpresa.value == 0) {
                document.getElementById("pnlBusqueda").style.display = 'none';
            } else {
                fn_obtenerDatosCentroTrabajoPorAccion();
            }
        });
    },
    subempresa: function () {
        fn_obtenerDatosCentroTrabajoPorAccion();
    }
}