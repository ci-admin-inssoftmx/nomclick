var globalTituloModulo = document.getElementById("tituloModulo");
var globalDdlTipoUsuario = document.getElementById('ddlTipoUsuario');
var banderaObtenerUsuarios = false;
var globalTreeViewCentrosDeTrabajo = document.getElementById('treeViewCentrosDeTrabajo');
var globalTreeViewCentrosDeTrabajoConsulta = document.getElementById('treeViewCentrosDeTrabajoConsulta');
var globalLblEmpresaAlta = document.getElementById('lblEmpresaAlta');
var globalLblSubEmpresaAlta = document.getElementById('lblSubEmpresaAlta');



function cargarFuncionesUsuarios() {
    obtenerTipoAccesoSesionUsuarios();
    doAjax.filtrosPredeterminados(function () {
        muestraModuloUsuarios();
    });
    obtenerTiposUsuario();

    iniciaTablaUsuarios();

    if ($('#aceptarMsjGeneral').length > 0) {
        $('#aceptarMsjGeneral').click(function () {
            if (banderaObtenerUsuarios) {
                banderaObtenerUsuarios = false;
                obtieneTipoUsuarios();
            }
        });
    }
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
            globalTituloModulo.innerText = "Usuarios y Contraseñas";
            if (globalEsInstanciaSindicato) {
                globalLblEmpresaAlta.innerHTML = '*Empresa corporativo:';
                globalLblSubEmpresaAlta.innerHTML = 'Empresa:';
            }
           
        }
    },
    function complete(response) { },
    showLoading = true);
}

var moduloActual;
function obtieneTipoUsuarios() {
    var tipoempleado = document.getElementById("ddlTipoUsuario").value;
    var noColaborador = document.getElementById("txtIdBusqueda").value;
    var nombre = document.getElementById("txtNombreBusqueda").value;
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    var idCentroDeTrabajo = document.getElementById("ddlCentroDeTrabajo").value;
    moduloActual = modulo;
    document.getElementById("hfidEmpresa").value = globalDdlEmpresa.value;
    document.getElementById("hfidSubEmpresa").value = globalDdlSubEmpresa.value;



    if (modulo == "Modificaciones") {
        document.getElementById("pnlAlta").style.display = 'none';
    }

    if (idEmpresa == 0) {
        muestraMensajeGeneral("Es necesario seleccionar un empresa. ", document.getElementById("btnGuardar").disabled);
        document.getElementById("ocultaTabla").style.display = 'none';
        document.getElementById("pnlConsulta").style.display = 'none';
        document.getElementById("pnlAlta").style.display = 'none';
        document.getElementById("botonesGuardar").style.display = 'none';
        document.getElementById("ocultaTabla").style.display = 'none';
    } else if (idCentroDeTrabajo == 0) {
        muestraMensajeGeneral("Es necesario seleccionar un centro de trabajo. ", document.getElementById("btnGuardar").disabled);
        document.getElementById("ocultaTabla").style.display = 'none';
        document.getElementById("pnlConsulta").style.display = 'none';
        document.getElementById("pnlAlta").style.display = 'none';
        document.getElementById("botonesGuardar").style.display = 'none';
    } else if (tipoempleado == 0) {
        muestraMensajeGeneral("Es necesario seleccionar un tipo de usuario. ", document.getElementById("btnGuardar").disabled);
        document.getElementById("ocultaTabla").style.display = 'none';
        document.getElementById("pnlConsulta").style.display = 'none';
        document.getElementById("pnlAlta").style.display = 'none';
        document.getElementById("botonesGuardar").style.display = 'none';
        document.getElementById("ocultaTabla").style.display = 'none';
    } else {
        doAjax.call(settings = {
            url: 'Servicios/ServiceUsuarios.asmx/obtieneUsuarios'
        },
        params = {
            tipoempleado: tipoempleado, noColaborador: noColaborador, nombre: nombre,
            idEmpresa: idEmpresa, Accion: modulo, idCentroDeTrabajo: idCentroDeTrabajo
        },
        function success(response) {
            if (response.d.length > 0) {
                populateDataTableUsuario(JSON.stringify(response));
            } else {
                document.getElementById("ocultaTabla").style.display = 'none';
                document.getElementById("pnlConsulta").style.display = 'none';
                document.getElementById("pnlAlta").style.display = 'none';
                document.getElementById("botonesGuardar").style.display = 'none';
                muestraMensajeGeneral("No existe información.", document.getElementById("btnGuardar").disabled);
            }
        },
        function complete(response) { },
        showLoading = true);
    }
}

function muestraCamposObligatorios(modulo, isHiden) {
    switch (modulo) {
        case "Alta":
            document.getElementById("camposObligatorios").style.display = 'block';
            break;
        case "Baja":
            if (isHiden) {
                document.getElementById("camposObligatorios").style.display = 'none';
            } else {
                document.getElementById("camposObligatorios").style.display = 'block';
            }
            break;
        case "Consulta":
            if (isHiden) {
                document.getElementById("camposObligatorios").style.display = 'none';
            } else {
                document.getElementById("camposObligatorios").style.display = 'block';
            }
            break;
        case "Modificaciones":
            document.getElementById("camposObligatorios").style.display = 'block';
            break;
    }
}

function guardaUsuario() {
    var tipoempleado = document.getElementById("ddlTipoUsuario").value;
    var noColaborador = document.getElementById("txtIdBusqueda").value;
    var nombre = document.getElementById("txtEmpleado").value;
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    var usuario = document.getElementById("txtUsuario").value;
    var contrasena = document.getElementById("txtContrasenia").value;
    var rol = document.getElementById("ddlRol").value;
    var estatusUsuario = document.getElementById("estatusUsuario").style.display;
    var estatus = (estatusUsuario === "block" ? document.getElementById("ddlEstatus").value : 1);
    var idEstatusEmpleadoDB = document.getElementById("hfEstatusEmpleado").value;
    var btnGuardar = document.getElementById("btnGuardar").disabled;
    var idEmpleado = document.getElementById("hfIdEmpleado").value;
    var idCentroDeTrabajo = globalDdlCentroDeTrabajo.value;
    var parametros = [];
    btnGuardar = true;

    if (tipoempleado == 0) {
        muestraMensajeGeneral("Es necesario agregar el tipo de usuario.", btnGuardar);
    } else if (usuario == "") {
        muestraMensajeGeneral("Es necesario agregar un usuario.", btnGuardar);

    } else if (rol == "0") {
        muestraMensajeGeneral("Es necesario seleccionar un rol.", btnGuardar);

    } else if (estatus == "-1") {
        muestraMensajeGeneral("Es necesario seleccionar un estatus.", btnGuardar);
    } else {
        parametros[0] = idEmpresa;
        parametros[1] = tipoempleado;
        parametros[2] = usuario;
        parametros[3] = contrasena;
        parametros[4] = estatus;
        parametros[5] = document.getElementById("txtIdEmpleado").value;
        parametros[6] = nombre;
        parametros[7] = document.getElementById("lblEmail").innerHTML;
        parametros[8] = rol;
        parametros[9] = "0";
        parametros[10] = idCentroDeTrabajo;

        var idEmpresa = parseInt(parametros[0]);
        var idEstatusEmpleadoDBIn = parseInt(idEstatusEmpleadoDB);
        var listaCentrosDeTrabajo = [];

        if (tipoempleado == 1) {
            listaCentrosDeTrabajo = fn_otenerCentrosDeTrabajoSeleccionados();
        }

        guardaUsuarioo(parametros, listaCentrosDeTrabajo)


    }
}
function guardaUsuarioo(parametros, listaCentrosDeTrabajo) {
    doAjax.call(settings = {
        url: 'Servicios/ServiceUsuarios.asmx/altaUsuario'
    },
    params = { parametros: parametros, listaCentrosDeTrabajo: listaCentrosDeTrabajo },
    function success(response) {
        if (response.d > 0) {
            agregarPrivilegiosStaff();
            muestraMensajeGeneral("El usuario se registro satisfactoriamente.", btnGuardar);
            document.getElementById("ContentPlaceHolder1_hfArbolUsuarios").value = "";
            banderaObtenerUsuarios = true;
        } else {
            muestraMensajeGeneral("El usuario ya existe, favor de intentar con uno diferente.", btnGuardar);
        }
    },
    function complete(response) { },
    showLoading = true);
}

function cancelarGuardar() {
    document.getElementById("pnlAlta").style.display = 'none';
    document.getElementById("botonesGuardar").style.display = 'none';
}

function obtieneUsuarios() {
    var tipoempleado = document.getElementById("ddlTipoUsuario").value;
    var noColaborador = document.getElementById("txtIdBusqueda").value;
    var nombre = document.getElementById("txtNombreBusqueda").value;
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    var idCentroDeTrabajo = document.getElementById("ddlCentroDeTrabajo").value;

    doAjax.call(settings = {
        url: 'Servicios/ServiceUsuarios.asmx/obtieneUsuarios'
    },
    params = {
        tipoempleado: tipoempleado, noColaborador: noColaborador, nombre: nombre,
        idEmpresa: idEmpresa, Accion: modulo, idCentroDeTrabajo: idCentroDeTrabajo
    },
    function success(response) {
        if (response.d.length > 0) {
            populateDataTableUsuario(JSON.stringify(response));
        } else {
            document.getElementById("ocultaTabla").style.display = 'none';
            document.getElementById("pnlConsulta").style.display = 'none';
            document.getElementById("pnlAlta").style.display = 'none';
            document.getElementById("botonesGuardar").style.display = 'none';
            muestraMensajeGeneral("No existe información.", document.getElementById("btnGuardar").disabled);
        }
    },
    function complete(response) { },
    showLoading = true);
}

var tipoEmpleado;
var idEmpresa;
var idEmpleadoBorrar;
function borrarUsuario(parametroUsuario) {
    var datosUsuario = parametroUsuario.split(",");
    idEmpleadoBorrar = datosUsuario[4];
    tipoEmpleado = document.getElementById("ddlTipoUsuario").value;
    var noColaborador = document.getElementById("txtIdBusqueda").value;
    var nombre = document.getElementById("txtNombreBusqueda").value;
    idEmpresa = doAjax.obtenerIdentificadorEmpresa();

    document.getElementById("mesajeEliminarUsuario").style.display = "block";

}

function cancelarEliminarUsuario() {
    document.getElementById("mesajeEliminarUsuario").style.display = "none";
}

function aceptarBorradoSatisfactorio() {
    document.getElementById("mensajeBorradoUsuario").style.display = "none";
    obtieneTipoUsuarios();
}

function aceptarElminarUsuario() {
    doAjax.call(settings = {
        url: 'Servicios/ServiceUsuarios.asmx/eliminaUsuarios'
    },
    params = { idEmpresa: idEmpresa, tipoEmpleado: tipoEmpleado, idEmpleado: idEmpleadoBorrar },
    function success(response) {
        if (response.d > 0) {
            document.getElementById("mesajeEliminarUsuario").style.display = "none";
            document.getElementById("mensajeBorradoUsuario").style.display = "block";
        }
    },
    function complete(response) { },
    showLoading = true);
}

function cancelarMidificacionUsuario() {
    document.getElementById("mesajeModificaUsuario").style.display = "none";
}

function modificacionUsuario() {
    var usuario = document.getElementById("txtUsuario").value;
    var rol = document.getElementById("ddlRol").value;
    var estatus = document.getElementById("ddlEstatus").value;
    document.getElementById("botonesGuardar").style.display = 'none';
    document.getElementById("btnModificacion").style.display = "block";
    var parametros = [];
    btnGuardar = true;
    if (usuario == "") {
        muestraMensajeGeneral("Es necesario agregar un usuario.", btnGuardar);
    } else if (rol == "0" || rol == "") {
        muestraMensajeGeneral("Es necesario seleccionar un rol.", btnGuardar);
    } else if (estatus == "-1") {
        muestraMensajeGeneral("Es necesario seleccionar un estatus.", btnGuardar);
    } else {
        document.getElementById("mesajeModificaUsuario").style.display = "block";
    }
}

function cancelModificacionPersonalUsuario() {
    document.getElementById("pnlAlta").style.display = "none";
    document.getElementById("botonesModificacion").style.display = "none";
    document.getElementById("ocultaTabla").style.display = "block";
    document.getElementById("ContentPlaceHolder1_hfArbolUsuarios").value = "";
}

function aceptarModificacionUsuario() {
    var tipoempleado = document.getElementById("ddlTipoUsuario").value;
    var noColaborador = document.getElementById("txtIdBusqueda").value;
    var nombre = document.getElementById("txtEmpleado").value;
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    var usuario = document.getElementById("txtUsuario").value;
    var contrasena = document.getElementById("txtContrasenia").value;
    var rol = document.getElementById("ddlRol").value;
    var estatus = document.getElementById("ddlEstatus").value;

    var restablecerContrasenia = document.getElementById("ddlRestablecerContrasenia").value;
    var btnGuardar = document.getElementById("btnModificacion").disabled;
    var parametros = [];
    btnGuardar = true;

    parametros[0] = idEmpresa;
    parametros[1] = tipoempleado;
    parametros[2] = usuario;
    parametros[3] = contrasena;
    parametros[4] = estatus;
    parametros[5] = document.getElementById("txtIdEmpleado").value;
    parametros[6] = nombre;
    parametros[7] = document.getElementById("lblEmail").innerHTML;;
    parametros[8] = rol;
    parametros[9] = "0";
    parametros[10] = restablecerContrasenia;
    var privilegios = document.getElementById("ContentPlaceHolder1_hfArbolUsuarios").value;
    var listaCentrosDeTrabajo = [];
    if (tipoempleado == 1) {
        listaCentrosDeTrabajo = fn_otenerCentrosDeTrabajoSeleccionados();
    }

    aceptModificacionUsuario(parametros, listaCentrosDeTrabajo)
}

function aceptModificacionUsuario(parametros, listaCentrosDeTrabajo) {
    doAjax.call(settings = {
        url: 'Servicios/ServiceUsuarios.asmx/modificaUsuario'
    },
    params = { parametros: parametros, listaCentrosDeTrabajo: listaCentrosDeTrabajo },
    function success(response) {
        if (response.d > 0) {
            modificarPrivilegiosStaff();
            document.getElementById("mesajeModificaUsuario").style.display = "none";
            muestraMensajeGeneral("El usuario se modifico satisfactoriamente.", btnGuardar);
            document.getElementById("ocultaTabla").style.display = "block";
            document.getElementById("pnlAlta").style.display = 'none';
            document.getElementById("botonesModificacion").style.display = 'none';
            document.getElementById("ContentPlaceHolder1_hfArbolUsuarios").value = "";
            banderaObtenerUsuarios = true;
        }
    },
    function complete(response) { },
    showLoading = true);
}

function populateDataTableUsuario(data) {
    $("#dtEmpleados").dataTable().fnClearTable();

    var idCentroDeTrabajo = globalDdlCentroDeTrabajo.value;
    var parametroUsuario = []
    var parametros = validaModuloPersonalUsuarios();
    cursor = "style=cursor:pointer;";
    var datajson = JSON.parse(data);

    var length = Object.keys(datajson.d).length;
    for (var i = 0; i < length; i++) {
        var usuarios = datajson.d[i];
        parametroUsuario[0] = usuarios.noColaborador;
        parametroUsuario[1] = usuarios.nombreCompletoEmpleado;
        parametroUsuario[2] = usuarios.Empresa.DescEmpresa;
        parametroUsuario[3] = usuarios.email
        parametroUsuario[4] = usuarios.IdEmpleado;
        parametroUsuario[5] = usuarios.Estatus;
        var newRow = "<span style=cursor:pointer;><img src=" + parametros[0] + "  " + "onclick=\"" + parametros[1] + "\(" + "\'" + parametroUsuario + "\'" + ");\" class ='cursorBtnDelete' ></span>";

        let area = '';

        try {
            area = usuarios.nivelesAsignados.find(item => item.descripcion == 'Área').subNiveles[0].descripcion;
        } catch (error) { }

        $('#dtEmpleados').dataTable().fnAddData([
            usuarios.IdEmpleado,
            usuarios.noColaborador,
            usuarios.nombreCompletoEmpleado,
            usuarios.Empresa.DescEmpresa,
            usuarios.email,
            usuarios.usuario,
            area,
            newRow
        ]);
    }
    document.getElementById("pnlConsulta").style.display = 'none';
    document.getElementById("ocultaTabla").style.display = 'block';
}

function consultarUsuario(parametroUsuario) {
    document.getElementById("camposObligatorios").style.display = 'none';
    var tipoEmpleado = document.getElementById("ddlTipoUsuario").value;
    var datosUsuario = parametroUsuario.split(",");
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    
    doAjax.call(settings = {
        url: 'Servicios/ServiceUsuarios.asmx/consultaUsuario'
    },
    params = { tipoEmpleado: tipoEmpleado, idUsuario: datosUsuario[4], idEmpresa: idEmpresa },
    function success(response) {
        asignarValoresConsulta(response, datosUsuario);
    },
    function complete(response) { },
    showLoading = true);
}

function asignarValoresConsulta(data, datosUsuario) {
    document.getElementById("ocultaTabla").style.display = 'none';
    document.getElementById("pnlConsulta").style.display = 'block';
    document.getElementById("consultaPermisos").style.display = 'none';

    document.getElementById("lblEmpresa").innerHTML = (globalDdlEmpresa.value > 0 ? $("#" + globalDdlEmpresa.id + " option:selected").text() : '');
    document.getElementById("lblSubEmpresa").innerHTML = (globalDdlSubEmpresa.value > 0 ? $("#" + globalDdlSubEmpresa.id + " option:selected").text() : '');
    document.getElementById("lblCentroDeTrabajo").innerHTML = (globalDdlCentroDeTrabajo.value > 0 ? $("#" + globalDdlCentroDeTrabajo.id + " option:selected").text() : '');
    document.getElementById("lblTipoUsuarioDesc").innerHTML = (globalDdlTipoUsuario.value > 0 ? $("#" + globalDdlTipoUsuario.id + " option:selected").text() : '');;
    //document.getElementById("lblTipoAccesoDesc").innerHTML = data.d.TipoAccesoDesc;
    document.getElementById("lblIdEmpleadoDesc").innerHTML = data.d.Empleado.NoColaborador;
    document.getElementById("lblNombreEmpleadoDesc").innerHTML = data.d.Empleado.Nombres;
    document.getElementById("lblUsuarioDesc").innerHTML = data.d.Usuario;
    document.getElementById("lblContraseniaDesc").innerHTML = data.d.Contrasenia;
    document.getElementById("lblFechaCreacionDesc").innerHTML = data.d.FechaCreacionStr;
    document.getElementById("lblUltimoAccesoDesc").innerHTML = data.d.FechaUltimoAccesoStr;
    document.getElementById("lblAvisoPrivacidadDesc").innerHTML = data.d.AvisoPrivacidad == 1 ? "SI" : "NO";
    document.getElementById("lblFechaAvisoDesc").innerHTML = data.d.FechaAvisoPrivacidadStr;
    document.getElementById("hfIdEmpleado").value = datosUsuario[4];
    if (data.d.Rol != null) {
        document.getElementById("lblRolDesc").innerHTML = data.d.Rol.DescRol;
    }
    document.getElementById("lblEstatusDesc").innerHTML = data.d.Estatus.DescripcionEstatus;
    fn_llenaCentrosDeTrabajoConsulta(data.d.centrosDetrabajoAsignados);
}

function fn_llenaCentrosDeTrabajoConsulta(listaCentrosDeTrabajo) {
    if (listaCentrosDeTrabajo != null && listaCentrosDeTrabajo.length > 0) {
        globalTreeViewCentrosDeTrabajoConsulta.style.display = 'block';
        let table = document.getElementById("tableCentrosSeleccionados");

        if (table.rows.length > 0) {
            while (table.rows.length > 0) {
                table.deleteRow(0);
            }

        }
        var row;
        var celda;
        var countNumber = 1;
        var countRow = 0;
        listaCentrosDeTrabajo.forEach(function (element) {
            row = table.insertRow(countRow);
            row.id = 'cent_row_' + countRow;
            celda = row.insertCell(0);
            celda.innerHTML = countNumber + '.- ' + (globalEsInstanciaSindicato ? element.jerarquiaCT : element.nombre);
            countRow++;
            countNumber++;
        });

    } else {
        globalTreeViewCentrosDeTrabajoConsulta.style.display = 'none';

    }



}

function otraConsultausuarios() {
    document.getElementById("pnlConsulta").style.display = "none";
    document.getElementById("ocultaTabla").style.display = "block";
}

function modificarUsuario(usuarios) {
    datosAltaUsuario(usuarios);
    document.getElementById("ddlRestablecerContrasenia").value = 1
    alternarDivContraseña();
    document.getElementById("ocultaTabla").style.display = "none";
    document.getElementById("pnlAlta").style.display = 'block';
    document.getElementById("resetPassword").style.display = 'block';
    document.getElementById("botonesModificacion").style.display = 'block';
    document.getElementById("botonesGuardar").style.display = 'none';
    document.getElementById("divPrivilegiosModificacion").style.display = 'none';
    document.getElementById("divPrivilegios").style.display = 'none';

}

function alternarDivContraseña() {
    if (document.getElementById("ddlRestablecerContrasenia").value == "1") {
        document.getElementById("contrase").style.display = "none";
    } else {
        document.getElementById("contrase").style.display = "block";
    }
}

/*-----------------------------------------------------------------------------------
Función que se encarga de agregar imagenes y funcion de agregar, borrar, consultar y modificar.
-------------------------------------------------------------------------------------*/
function validaModuloPersonalUsuarios() {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    var parametrosModulo = [];

    switch (modulo) {
        case "Alta":
            parametrosModulo[0] = "AppTema/imagenes/icon-consulta.png";
            parametrosModulo[1] = "datosAltaUsuario";
            LlenaInformacionDdlUsuarios(1);
            break;
        case "Baja":
            parametrosModulo[0] = "AppTema/images/icon-borrar.png";
            parametrosModulo[1] = "borrarUsuario";
            break;
        case "Consulta":
            parametrosModulo[0] = "AppTema/imagenes/icon-consulta.png";
            parametrosModulo[1] = "consultarUsuario";
            break;
        case "Modificaciones":
            parametrosModulo[0] = "AppTema/imagenes/icon-editar.png";
            parametrosModulo[1] = "modificarUsuario";
            LlenaInformacionDdlUsuarios(4);
            break;
    }

    return parametrosModulo;
}

/*----------------------------------------------------------------------------------------
Función que se encarga de ocultar y mostrar div's de Alta, Baja, Consulta y Modificación
-----------------------------------------------------------------------------------------*/
function muestraModuloUsuarios() {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    switch (modulo) {
        case "Alta":
            document.getElementById("pnlBusqueda").style.display = 'block';
            document.getElementById("pnlAlta").style.display = 'none';
            document.getElementById("pnlConsulta").style.display = 'none';
            document.getElementById("botonesAgregarPrivilegios").style.display = 'block';
            document.getElementById("botonesModificacionPrivilegios").style.display = 'none';
            document.getElementById("privilegiosConsulta").style.display = 'none';
            document.getElementById('estatusUsuario').style.display = 'none';
            break;
        case "Baja":
            document.getElementById("pnlBusqueda").style.display = 'block';
            document.getElementById("pnlAlta").style.display = 'none';
            document.getElementById("pnlConsulta").style.display = 'none';
            document.getElementById("botonesAgregarPrivilegios").style.display = 'none';
            document.getElementById("botonesModificacionPrivilegios").style.display = 'none';
            document.getElementById("privilegiosConsulta").style.display = 'none';
            break;
        case "Consulta":
            document.getElementById("pnlBusqueda").style.display = 'block';
            document.getElementById("pnlAlta").style.display = 'none';
            document.getElementById("pnlConsulta").style.display = 'none';
            document.getElementById("botonesAgregarPrivilegios").style.display = 'none';
            document.getElementById("botonesModificacionPrivilegios").style.display = 'none';
            document.getElementById("privilegiosConsulta").style.display = 'block';
            document.getElementById('estatusUsuario').style.display = 'block';
            break;
        case "Modificaciones":
            document.getElementById("pnlBusqueda").style.display = 'block';
            document.getElementById("pnlAlta").style.display = 'none';
            document.getElementById("pnlConsulta").style.display = 'none';
            document.getElementById("botonesAgregarPrivilegios").style.display = 'none';
            document.getElementById("botonesModificacionPrivilegios").style.display = 'block';
            document.getElementById("privilegiosConsulta").style.display = 'none';
            document.getElementById('estatusUsuario').style.display = 'block';
            break;
    }
}

function datosAltaUsuario(usuarios) {
    var datosUsuario = usuarios.split(",");
    document.getElementById("txtId").value = datosUsuario[0];
    document.getElementById("txtEmpleado").value = datosUsuario[1];
    document.getElementById("txtIdEmpleado").value = datosUsuario[4];
    document.getElementById("lblEmail").innerHTML = datosUsuario[3];
    document.getElementById("hfEstatusEmpleado").value = datosUsuario[5];

    var tipoUsuario = globalDdlTipoUsuario.value;
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();

    doAjax.call(settings = {
        url: 'Servicios/ServiceUsuarios.asmx/consultaUsuario'
    },
    params = { tipoEmpleado: tipoUsuario, idUsuario: datosUsuario[4], idEmpresa: idEmpresa },
    function success(response) {
        var jQueryTreeView = $('#treeViewCentrosDeTrabajo');
        if (moduloActual == "Alta" && tipoUsuario == "1") {
            fn_obtenerArbolCentrosDeTrabajo();
        } else {
            fn_llenaArbolCentrosDeTrabajo(response.d.centrosDeTrabajoTreeView, jQueryTreeView, tipoUsuario);
        }

        document.getElementById("txtUsuario").value = response.d.Usuario;
        if (response.d.Rol != null) {
            document.getElementById("ddlRol").value = response.d.Rol.IdRol;
        }
        if (response.d.Estatus != null) {
            document.getElementById("ddlEstatus").value = response.d.Estatus.IdEstatus;
        }

        if (response.d.Contrasenia != null) {
            document.getElementById("txtContrasenia").value = response.d.Contrasenia;
        } else {
            generarContrasenia();
        }
    },
    function complete(response) { },
    showLoading = true);

    //document.getElementById("rolEmp").style.display = (document.getElementById("ddlTipoUsuario").value == "1") ? "block" : "none";
    document.getElementById("botonesGuardar").style.display = 'block';
    document.getElementById("botonesModificacion").style.display = 'none';
    document.getElementById("pnlAlta").style.display = 'block';
    document.getElementById("pnlBusqueda").style.display = 'block';
    document.getElementById("resetPassword").style.display = 'none';
    document.getElementById("hfIdEmpleado").value = datosUsuario[4];
    document.getElementById("divPrivilegios").style.display = 'none';
}

function generarContrasenia() {
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    var tipoUsuario = globalDdlTipoUsuario.value;

    doAjax.call(settings = {
        url: 'Servicios/ServiceUsuarios.asmx/generaPassword'
    },
    params = { idEmpresa: idEmpresa, tipoEmpleado: tipoUsuario },
    function success(response) {
        document.getElementById("txtContrasenia").value = response.d;
    },
    function complete(response) { },
    showLoading = true);
}

function cambiarContraseña() {
    alternarDivContraseña()
    generarContrasenia();
}

function LlenaInformacionDdlUsuarios(accion) {
    var rol = document.getElementById("ddlRol");
    var status = document.getElementById("ddlEstatus");
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    var tipoUsuario = globalDdlTipoUsuario.value;

    /* Se envia el idEmpresa en 2, debido a la definicion de la tabla de roles 
       que se asocia el rol al idEmpresa y el idRol es incrementable */
    idEmpresa = 2;

    doAjax.call(settings = {
        url: 'Servicios/ServiceUsuarios.asmx/ObtenerRolesActivosPorEmpresa'
    },
    params = { idEmpresa: idEmpresa, tipoUsuario: tipoUsuario },
    function success(response) {
        limpiarCombos('ddlRol')
        if (response.d.length >= 1) {
            var i = 0;
            response.d.forEach(function (element) {
                rol.options[(i += 1)] = new Option(element.DescRol, element.IdRol);
            });
        }
    },
    function complete(response) { },
    showLoading = true);

    doAjax.call(settings = {
        url: 'Servicios/ServiceUsuarios.asmx/ObtenerListaEstatusPorEmpresa'
    },
    params = { idEmpresa: idEmpresa },
    function success(response) {
        limpiarCombosEstatus();

        if (response.d.length >= 1) {
            var i = 0;
            response.d.forEach(function (element) {
                status.options[(i += 1)] = new Option(element.DescripcionEstatus, element.IdEstatus);
            });

            if (1 == accion) {
                $('#ddlEstatus').val("1");
                $('#ddlEstatus').find('option:not(:selected)').remove();
            } else {
                $('#ddlEstatus').val("1");
            }
        }
    },
    function complete(response) { },
    showLoading = true);
}

function limpiarCombosEstatus() {
    var combo = document.getElementById('ddlEstatus');
    for (i = combo.options.length - 1; i >= 0; i--) {
        combo.remove(i);
    }
    var option = document.createElement("option");
    option.value = "-1";
    option.text = "Seleccione";
    combo.add(option);
}

/*------------------------------------------------------------
   Función que agrega los privilegios asignados al un staff
------------------------------------------------------------*/
function agregarPrivilegiosStaff() {
    var IdEmpleado = document.getElementById("hfIdEmpleado").value;
    var privilegios = document.getElementById("ContentPlaceHolder1_hfArbolUsuarios").value;

    var parametros = [];
    btnGuardar = true;

    parametros[0] = IdEmpleado;
    parametros[1] = privilegios;

    doAjax.call(settings = {
        url: 'Servicios/ServiceUsuarios.asmx/agregarPrivilegiosSttaff'
    },
    params = { parametros: parametros },
    function success(response) {
        if (response.d != 0) {
            muestraMensajeGeneral("El usuario se registro satisfactoriamente.", document.getElementById("btnGuardar").disabled);
            document.getElementById("pnlAlta").style.display = 'none';
            document.getElementById("botonesGuardar").style.display = 'none';
        }
    },
    function complete(response) { },
    showLoading = true);
}

/*------------------------------------------------------------
   Función que agrega los privilegios asignados al un staff
------------------------------------------------------------*/
function modificarPrivilegiosStaff() {
    var IdEmpleado = document.getElementById("hfIdEmpleado").value;
    var privilegios = document.getElementById("ContentPlaceHolder1_hfArbolUsuarios").value;

    var parametros = [];
    btnGuardar = true;

    parametros[0] = IdEmpleado;
    parametros[1] = privilegios;

    doAjax.call(settings = {
        url: 'Servicios/ServiceUsuarios.asmx/modificarPrivilegiosSttaff'
    },
    params = { parametros: parametros },
    function success(response) {
        if (response.d != 0) {
            muestraMensajeGeneral("Los privilegios se modificaron correctamente.", document.getElementById("btnGuardar").disabled);
        }
    },
    function complete(response) { },
    showLoading = true);
}

/*---------------------------------
    Obtiene los datos para el ábol.
    ---------------------------------*/
function obtenerInfoPiramideUsuario() {

    var idEmpresaPadre = document.getElementById("hfidEmpresa").value;
    var idSubEmpresa = document.getElementById("hfidSubEmpresa").value;
    var idEmpresa = idSubEmpresa == 0 || idEmpresaPadre == 0 ? idEmpresaPadre : idSubEmpresa;
    var idEmpleado = document.getElementById("hfIdEmpleado").value;
    var Privilegios = document.getElementById("ContentPlaceHolder1_hfArbolUsuarios").value;

    if (Privilegios.length == '' || Privilegios == '' || Privilegios == '0,') {
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");

            },
            url: 'Servicios/ServiceUsuarios.asmx/TablaPiramide',
            dataType: 'json',
            data: JSON.stringify({ idEmpleado: idEmpleado, idEmpresa: idEmpresa }),
            success: function (datos) {
                var jString = JSON.stringify(datos.d);
                // Se elimina la primera y última doble comilla con la función 'substr'.
                jString = jString.substr(1);
                jString = jString.substr(0, jString.length - 1);
                //'eval' convierte el jString en arreglo 'arr' para poder ser interpretado por el treeview.
                var arr = eval('(' + jString + ')');

                //$('#tree').treeview({ data: arr, });
                var $checkableTree = $('#tree').treeview({ data: arr, showIcon: false, showCheckbox: true, });


                $('#tree').on('nodeChecked', function (event, node) {
                    var children = getChildren(node);
                    var hijos = document.getElementById("ContentPlaceHolder1_hfArbolUsuarios").value;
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
                    document.getElementById("ContentPlaceHolder1_hfArbolUsuarios").value = hijos;

                    var parentId = $('#tree').treeview('getParent', node.nodeId).nodeId;
                    while (parentId != undefined) {
                        $('#tree').treeview('checkNode', [parentId, { silent: true }]);
                        parentId = getParents(parentId);
                    }
                });

                $('#tree').on('nodeUnchecked', function (event, node) {
                    var hijosSeleccionados = document.getElementById("ContentPlaceHolder1_hfArbolUsuarios").value;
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
                    //Se genera foreach para quitar hijos

                    //var str = hijosSeleccionados;
                    //var SinComa = str.substring(0, str.length - 1);                  
                    var strHijos = hijos;
                    var hijosSincoma = strHijos.substring(0, strHijos.length - 1);
                    var cadena = hijosSincoma.split(',');
                    var cadenaHijosSeleccionados = hijosSeleccionados.split(',');

                    cadena.forEach(function (element) {
                        cadenaHijosSeleccionados.forEach(function (elementB) {
                            if (element == elementB) {
                                hijosSeleccionados = hijosSeleccionados.replace(element + ',', '');
                            }
                        });
                    });
                    var hijosNuevos = hijosSeleccionados;
                    document.getElementById("ContentPlaceHolder1_hfArbolUsuarios").value = hijosNuevos;
                    //Aqui se deselecciona el padre cuando no tiene hijos seleccionados
                    var hijosDeseleccionados = 0;
                    var parentId = $('#tree').treeview('getParent', node.nodeId).nodeId;
                    var nodoPadre = $('#tree').treeview('getNode', parentId);
                    var children = getChildren(nodoPadre);

                    $(children).each(function () {
                        //alert(this.nodeId);
                        //hijosDeseleccionados = $('#tree').treeview('getUnchecked', this.nodeId);
                        //alert(hijosDeseleccionados);
                    })

                });
            },
            error: function (err) {
                muestraMensajeGeneral(globalErrorMessage, document.getElementById("btnGuardar").disabled);
            }
        });
    }
    else {
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");

            },
            url: 'Servicios/ServiceUsuarios.asmx/TablaPiramideConsultaAlta',
            dataType: 'json',
            data: JSON.stringify({ Privilegios: Privilegios, idEmpresa: idEmpresa }),
            success: function (datos) {
                var jString = JSON.stringify(datos.d);
                // Se elimina la primera y última doble comilla con la función 'substr'.
                jString = jString.substr(1);
                jString = jString.substr(0, jString.length - 1);
                //'eval' convierte el jString en arreglo 'arr' para poder ser interpretado por el treeview.
                var arr = eval('(' + jString + ')');

                //$('#tree').treeview({ data: arr, });
                var $checkableTree = $('#tree').treeview({ data: arr, showIcon: false, showCheckbox: true, });


                $('#tree').on('nodeChecked', function (event, node) {
                    var children = getChildren(node);
                    var hijos = document.getElementById("ContentPlaceHolder1_hfArbolUsuarios").value;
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
                    document.getElementById("ContentPlaceHolder1_hfArbolUsuarios").value = hijos;


                    var parentId = $('#tree').treeview('getParent', node.nodeId).nodeId;
                    while (parentId != undefined) {
                        $('#tree').treeview('checkNode', [parentId, { silent: true }]);
                        parentId = getParents(parentId);
                    }
                });

                $('#tree').on('nodeUnchecked', function (event, node) {
                    var hijosSeleccionados = document.getElementById("ContentPlaceHolder1_hfArbolUsuarios").value;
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
                    //Se genera foreach para quitar hijos

                    //var str = hijosSeleccionados;
                    //  var SinComa = str.substring(0, str.length - 1);                  
                    var strHijos = hijos;
                    var hijosSincoma = strHijos.substring(0, strHijos.length - 1);
                    var cadena = hijosSincoma.split(',');
                    var cadenaHijosSeleccionados = hijosSeleccionados.split(',');

                    cadena.forEach(function (element) {
                        cadenaHijosSeleccionados.forEach(function (elementB) {
                            if (element == elementB) {
                                hijosSeleccionados = hijosSeleccionados.replace(element + ',', '');
                            }
                        });
                    });
                    var hijosNuevos = hijosSeleccionados;
                    document.getElementById("ContentPlaceHolder1_hfArbolUsuarios").value = hijosNuevos;
                    //Aqui se deselecciona el padre cuando no tiene hijos seleccionados
                    var hijosDeseleccionados = 0;
                    var parentId = $('#tree').treeview('getParent', node.nodeId).nodeId;
                    var nodoPadre = $('#tree').treeview('getNode', parentId);
                    var children = getChildren(nodoPadre);

                    $(children).each(function () {
                        //alert(this.nodeId);
                        //hijosDeseleccionados = $('#tree').treeview('getUnchecked', this.nodeId);
                        //alert(hijosDeseleccionados);
                    })

                });
            },
            error: function (err) {
                muestraMensajeGeneral(globalErrorMessage, document.getElementById("btnGuardar").disabled);
            }
        });

    }
}
/*------------------------------------
  Obtiene todos los hijos del arbol.
    ----------------------------------*/
function getChildren(node) {
    if (typeof node.nodes === "undefined") return [];
    var children = node.nodes;
    node.nodes.forEach(function (n) {
        children = children.concat(getChildren(n));
    });
    return children;
}
/*-----------------------------------------------------
    Obtiene todos los padres del arbol.
    --------------------------------------------------*/
function getParents(node) {
    var parentId = $('#tree').treeview('getParent', node).nodeId;
    if (parentId != undefined) {
        return parentId;
    }
    else {
        return undefined;
    }
}
/*-----------------------------------------------------
    Quita todos los Check de los checbox.
    --------------------------------------------------*/
function unCheck() {
    $('#tree').treeview('uncheckAll', { silent: true });
}

/*-----------------------------------------------------
    Cierra el Modal de los privilegios de los usuarios.
    --------------------------------------------------*/
function cerrarPrivilegios() {
    document.getElementById("ModalPermisos").style.display = 'none';
}
/*-----------------------------------------------------
    Funcion que muestra el arbol en consulta 
    --------------------------------------------------*/
function obtenerPiramideUsuarioConsulta() {
    var idEmpleado = document.getElementById("hfIdEmpleado").value;
    var idEmpresaPadre = document.getElementById("hfidEmpresa").value;
    var idSubEmpresa = document.getElementById("hfidSubEmpresa").value;
    var idEmpresa = idSubEmpresa == 0 || idEmpresaPadre == 0 ? idEmpresaPadre : idSubEmpresa;

    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");

        },
        url: 'Servicios/ServiceUsuarios.asmx/TablaPiramideConsulta',
        dataType: 'json',
        data: JSON.stringify({ idEmpleado: idEmpleado, idEmpresa: idEmpresa }),
        success: function (datos) {

            if (datos.d.length == 0) {
                document.getElementById("sinPrivilegios").innerHTML = "Este usuario no cuenta con privilegios.";
                document.getElementById("privilegiosConsulta").style.display = 'block';
            } else {
                var jString = JSON.stringify(datos.d);
                // Se elimina la primera y última doble comilla con la función 'substr'.
                jString = jString.substr(1);
                jString = jString.substr(0, jString.length - 1);
                //'eval' convierte el jString en arreglo 'arr' para poder ser interpretado por el treeview.
                var arr = eval('(' + jString + ')');

                $('#tree').treeview({ data: arr, });
                //var $checkableTree = $('#tree').treeview({ data: arr, showIcon: false, showCheckbox: true ,disabled: true});

            }
        },
        error: function (err) {
            muestraMensajeGeneral(globalErrorMessage, document.getElementById("btnGuardar").disabled);
        }
    });
}
/*---------------------------------------------------
    Obtiene los datos para el árbol en modificacion.
    -------------------------------------------------*/
function obtenerInfoPiramideUsuariModificaciono() {
    var idEmpleado = document.getElementById("hfIdEmpleado").value;
    var idEmpresaPadre = document.getElementById("hfidEmpresa").value;
    var idSubEmpresa = document.getElementById("hfidSubEmpresa").value;
    var idEmpresa = idSubEmpresa == 0 || idEmpresaPadre == 0 ? idEmpresaPadre : idSubEmpresa;
    var Privilegios = document.getElementById("ContentPlaceHolder1_hfArbolUsuarios").value;

    if (Privilegios.length == '') {
        ObtenerUnidadNegocioEmpleado(idEmpleado);
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");

            },
            url: 'Servicios/ServiceUsuarios.asmx/TablaPiramideModificacion',
            dataType: 'json',
            data: JSON.stringify({ idEmpleado: idEmpleado, idEmpresa: idEmpresa }),
            success: function (datos) {
                if (datos.d.length == 0 || datos.d == '' || datos.d == null || datos.d == 0) {
                    obtenerInfoPiramideUsuario();
                } else {
                    var jString = JSON.stringify(datos.d);
                    // Se elimina la primera y última doble comilla con la función 'substr'.
                    jString = jString.substr(1);
                    jString = jString.substr(0, jString.length - 1);
                    //'eval' convierte el jString en arreglo 'arr' para poder ser interpretado por el treeview.
                    var arr = eval('(' + jString + ')');

                    //$('#tree').treeview({ data: arr, });
                    var $checkableTree = $('#tree').treeview({ data: arr, showIcon: false, showCheckbox: true, });


                    $('#tree').on('nodeChecked', function (event, node) {
                        var children = getChildren(node);
                        var hijos = document.getElementById("ContentPlaceHolder1_hfArbolUsuarios").value;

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
                        document.getElementById("ContentPlaceHolder1_hfArbolUsuarios").value = hijos;

                        var parentId = $('#tree').treeview('getParent', node.nodeId).nodeId;
                        while (parentId != undefined) {
                            $('#tree').treeview('checkNode', [parentId, { silent: true }]);
                            parentId = getParents(parentId);
                        }
                    });

                    $('#tree').on('nodeUnchecked', function (event, node) {
                        var hijosSeleccionados = document.getElementById("ContentPlaceHolder1_hfArbolUsuarios").value;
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
                        //Se genera foreach para quitar hijo

                        //var str = hijosSeleccionados;
                        //  var SinComa = str.substring(0, str.length - 1);                  
                        var strHijos = hijos;
                        var hijosSincoma = strHijos.substring(0, strHijos.length - 1);
                        var cadena = hijosSincoma.split(',');
                        var cadenaHijosSeleccionados = hijosSeleccionados.split(',');

                        cadena.forEach(function (element) {
                            cadenaHijosSeleccionados.forEach(function (elementB) {
                                if (element == elementB) {
                                    hijosSeleccionados = hijosSeleccionados.replace(element + ',', '');
                                }
                            });
                        });
                        var hijosNuevos = hijosSeleccionados;
                        document.getElementById("ContentPlaceHolder1_hfArbolUsuarios").value = hijosNuevos;

                        //Aqui se deselecciona el padre cuando no tiene hijos seleccionados
                        var hijosDeseleccionados = 0;
                        var parentId = $('#tree').treeview('getParent', node.nodeId).nodeId;
                        var nodoPadre = $('#tree').treeview('getNode', parentId);
                        var children = getChildren(nodoPadre);

                        $(children).each(function () {
                            //alert(this.nodeId);
                            //hijosDeseleccionados = $('#tree').treeview('getUnchecked', this.nodeId);
                            //alert(hijosDeseleccionados);
                        })

                    });
                }
            },

            error: function (err) {
                muestraMensajeGeneral(globalErrorMessage, document.getElementById("btnGuardar").disabled);
            }
        });
    } else {
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");

            },
            url: 'Servicios/ServiceUsuarios.asmx/TablaPiramideConsultaAlta',
            dataType: 'json',
            data: JSON.stringify({ Privilegios: Privilegios, idEmpresa: idEmpresa }),
            success: function (datos) {
                var jString = JSON.stringify(datos.d);
                // Se elimina la primera y última doble comilla con la función 'substr'.
                jString = jString.substr(1);
                jString = jString.substr(0, jString.length - 1);
                //'eval' convierte el jString en arreglo 'arr' para poder ser interpretado por el treeview.
                var arr = eval('(' + jString + ')');

                // $('#tree').treeview({ data: arr, });
                var $checkableTree = $('#tree').treeview({ data: arr, showIcon: false, showCheckbox: true, });


                $('#tree').on('nodeChecked', function (event, node) {
                    var children = getChildren(node);
                    var hijos = document.getElementById("ContentPlaceHolder1_hfArbolUsuarios").value;
                    if (children.length > 0) {
                        $(children).each(function () {
                            // Aqui se chequean los hijos del nodo seleccionado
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
                    document.getElementById("ContentPlaceHolder1_hfArbolUsuarios").value = hijos;


                    var parentId = $('#tree').treeview('getParent', node.nodeId).nodeId;
                    while (parentId != undefined) {
                        $('#tree').treeview('checkNode', [parentId, { silent: true }]);
                        parentId = getParents(parentId);
                    }
                });

                $('#tree').on('nodeUnchecked', function (event, node) {
                    var hijosSeleccionados = document.getElementById("ContentPlaceHolder1_hfArbolUsuarios").value;
                    var hijos = "";
                    var children = getChildren(node);
                    $(children).each(function () {
                        $('#tree').treeview('uncheckNode', [this.nodeId, { silent: true }]);

                        //  Aqui se obtienen los valores del arbol
                        var nodohijo = $('#tree').treeview('getNode', this.nodeId);
                        var children2 = getChildren(nodohijo);
                        if (children2.length == 0) {
                            hijos += nodohijo.tags + ",";
                        }
                    })
                    //Se genera foreach para quitar hijos

                    //var str = hijosSeleccionados;
                    //  var SinComa = str.substring(0, str.length - 1);                  
                    var strHijos = hijos;
                    var hijosSincoma = strHijos.substring(0, strHijos.length - 1);
                    var cadena = hijosSincoma.split(',');
                    var cadenaHijosSeleccionados = hijosSeleccionados.split(',');

                    cadena.forEach(function (element) {
                        cadenaHijosSeleccionados.forEach(function (elementB) {
                            if (element == elementB) {
                                hijosSeleccionados = hijosSeleccionados.replace(element + ',', '');
                            }
                        });
                    });
                    var hijosNuevos = hijosSeleccionados;
                    document.getElementById("ContentPlaceHolder1_hfArbolUsuarios").value = hijosNuevos;
                    //  Aqui se deselecciona el padre cuando no tiene hijos seleccionados
                    var hijosDeseleccionados = 0;
                    var parentId = $('#tree').treeview('getParent', node.nodeId).nodeId;
                    var nodoPadre = $('#tree').treeview('getNode', parentId);
                    var children = getChildren(nodoPadre);

                    $(children).each(function () {
                        //alert(this.nodeId);
                        //hijosDeseleccionados = $('#tree').treeview('getUnchecked', this.nodeId);
                        //alert(hijosDeseleccionados);
                    })
                });
            },
            error: function (err) {
                muestraMensajeGeneral(globalErrorMessage, document.getElementById("btnGuardar").disabled);
            }
        });
    }
}
/*---------------------------------------------------
    Obtiene los datos para llenar el hidden del arbol 
    -------------------------------------------------*/
function ObtenerUnidadNegocioEmpleado(idEmpleado) {
    document.getElementById("ContentPlaceHolder1_hfArbolUsuarios").value = "";

    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServiceUsuarios.asmx/obtenerDatosUnidadNegocioEmpleadoArbol',
        dataType: 'json',
        data: JSON.stringify({ idEmpleado: idEmpleado }),
        success: function (data) {
            if (data.d.IdUnidadNegocio == null) {
                document.getElementById("ContentPlaceHolder1_hfArbolUsuarios").value = '';
            } else {
                var unidaNegocio = data.d.IdUnidadNegocio + ',';
                document.getElementById("ContentPlaceHolder1_hfArbolUsuarios").value = unidaNegocio;
                //alert(document.getElementById("ContentPlaceHolder1_hfArbolUsuarios").value);
            }
        },
        error: function (err) {
            muestraMensajeGeneral(globalErrorMessage, document.getElementById("btnGuardar").disabled);
        }
    });
}

/**
* Recupera los tipos de usuario de la plataforma.
*/
function obtenerTiposUsuario() {
    doAjax.call(settings = {
        url: 'Servicios/ServiceUsuarios.asmx/obtenerTiposDeUsuario'
    },
    params = {},
    function success(response) {
        limpiarCombos(globalDdlTipoUsuario.id);

        if (response.d.length > 0) {
            var i = 0;
            response.d.forEach(function (element) {
                globalDdlTipoUsuario.options[(i += 1)] = new Option(element.valor, element.clave);
            });
        } else {
            globalDdlTipoUsuario.value = 0;
        }
    },
    function complete(response) { },
    showLoading = true);
}

/**
* Manipula los paneles para ocultar o mostrar dependiento del evento.
*/
function ocultarTablaResultados() {
    document.getElementById("ocultaTabla").style.display = 'none';
    document.getElementById("pnlConsulta").style.display = 'none';
    document.getElementById("pnlAlta").style.display = 'none';
    document.getElementById("botonesGuardar").style.display = 'none';
    document.getElementById("botonesModificacion").style.display = "none";
}

/** Obtiene todos los centros de trabajo por empresa **/
function fn_obtenerArbolCentrosDeTrabajo() {
    var jQueryTreeView = $('#treeViewCentrosDeTrabajo');
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    var centroDeTrabajo = globalDdlCentroDeTrabajo.value;
    var tipoUsuario = globalDdlTipoUsuario.value;
    var idEmpleado = document.getElementById("txtIdEmpleado").value;

    doAjax.call(settings = {
        url: 'Servicios/ServiceUsuarios.asmx/obtenerCentrosDeTrabajoPorEmpresa'
    },
    params = { idEmpresa: idEmpresa, idEmpleado: idEmpleado },
    function success(response) {
        if (response.d != "") {
            fn_llenaArbolCentrosDeTrabajo(response.d, jQueryTreeView, tipoUsuario);
        }
    },
    function complete(response) { },
    showLoading = true);
}


/** Pinta en el treeView los datos de los centros de trabajo **/
function fn_llenaArbolCentrosDeTrabajo(datos, jQueryTreeView, rol) {
    if (datos != undefined && datos != null && rol == "1") {
        globalTreeViewCentrosDeTrabajo.style.display = 'block';

        cargarDatosArbol(datos, jQueryTreeView);
    } else {
        globalTreeViewCentrosDeTrabajo.style.display = 'none';
    }
}

/**
Funcion que obtiene los centros de trabajo seleccionados para extrear la información.
**/
function fn_otenerCentrosDeTrabajoSeleccionados() {
    var listaCentrosDeTrabajo = [];
    var idCentroDeTrabajo = 0;
    var checked = $('#treeViewCentrosDeTrabajo').treeview('getChecked');
    for (var i = 0; i < checked.length; i++) {
        if (checked[i].tags != undefined) {
            idCentroDeTrabajo = checked[i].tags;
            listaCentrosDeTrabajo.push(fn_generarObjetoCentroDeTrabajo(idCentroDeTrabajo));
        }
    }
    return listaCentrosDeTrabajo;
}

/**
Funcion que crea genera una estructura de tipo entCentrodeTrabajo.
**/
function fn_generarObjetoCentroDeTrabajo(idCentro) {
    return {
        idCentroDeTrabajo: parseInt(idCentro)
    }
}

function cargarDatosArbol(data, ctTree) {
    let handlerMethodParent = (event, node) => {
        if (node.parentId !== undefined) {
            let parent = undefined;
            let canContinue = true;

            if (event === 'uncheckNode') {
                parent = ctTree.treeview('getNode', node.parentId);

                if (parent.nodes !== undefined && parent.nodes.length > 1) {
                    parent.nodes.forEach((node) => {
                        if (node.state.checked) {
                            canContinue = false;
                        }
                    });
                }
            }

            if (canContinue) {
                ctTree.treeview(event, [node.parentId, { silent: true }]);

                parent = ctTree.treeview('getParent', node);

                if (parent !== undefined) {
                    handlerMethodParent(event, parent);
                }
            } else {
                event = 'checkNode';

                ctTree.treeview(event, [node.parentId, { silent: true }]);

                parent = ctTree.treeview('getParent', node);

                if (parent !== undefined) {
                    handlerMethodParent(event, parent);
                }
            }
        }
    }

    let handlerMethodNode = (event, node) => {
        if (event !== undefined && node !== undefined) {
            let containtOrigin = false;

            handlerMethodParent(event, node);

            if (event === 'uncheckNode' && node.nodes !== undefined && node.nodes.length > 0) {
                node.nodes.forEach((node) => {
                    if (node.state !== undefined && node.state.disabled) {
                        containtOrigin = true;
                    }
                });
            }

            if (!containtOrigin) {
                ctTree.treeview(event, [node.nodeId, { silent: true }]);

                if (node.nodes !== undefined && node.nodes.length > 0) {
                    node.nodes.forEach((node) => {
                        handlerMethodNode(event, node);
                    });
                }
            } else {
                event = 'checkNode';

                ctTree.treeview(event, [node.nodeId, { silent: true }]);

                if (node.nodes !== undefined && node.nodes.length > 0) {
                    node.nodes.forEach((node) => {
                        handlerMethodNode(event, node);
                    });
                }
            }
        }
    }

    let handleOriginNode = (event, node) => {
        if (event !== undefined && node !== undefined) {
            if (node.state !== undefined && (node.state.disabled || node.state.checked)) {
                handlerMethodNode(event, node);
            }
        }
    }

    ctTree.treeview({
        data: data,
        levels: 4,
        showIcon: true,
        showCheckbox: true,
    });

    ctTree.on('nodeChecked', function (event, node) {
        handlerMethodNode('checkNode', node);
    });

    ctTree.on('nodeUnchecked ', function (event, node) {
        handlerMethodNode('uncheckNode', node);
    });

    ctTree.treeview('getUnselected').forEach((node) => {
        handleOriginNode('checkNode', node);
    });
}

/**
* Objeto con funciones onchage por campo.
*/
var usuariosOnChange = {
    empresa: function () {
        doAjax.filtroSubempresa();

        ocultarTablaResultados();
        globalDdlTipoUsuario.value = 0;
    },
    subempresa: function () {
        doAjax.filtoCentroDeTrabajo();

        ocultarTablaResultados();
        globalDdlTipoUsuario.value = 0;
    },
    centroDeTrabajo: function () {
        ocultarTablaResultados();
        globalDdlTipoUsuario.value = 0;
    },
    tipoUsuario: function () {
        ocultarTablaResultados();
    }
}