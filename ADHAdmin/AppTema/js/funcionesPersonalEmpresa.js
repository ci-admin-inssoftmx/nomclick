/*
----------------------------------------------------------------------------
Variables globales
-----------------------------------------------------------------------------
*/
var globalTituloModulo = document.getElementById("tituloModulo");
/*-------------------------------------------------------------------------------------*/
/**/
var globalTxtBuscarColaborador = document.getElementById("txtBuscarColaborador");
var globalDdlFiltroSegmento = document.getElementById('ddlFiltroSegmento');
var globalDdlFiltroArea = document.getElementById('ddlFiltroArea');
var globalDdlFiltroPuesto = document.getElementById('ddlFiltroPuesto');
/*-------------------------------------------------------------------------------------*/
var globalTxtNumeroTrabajador = document.getElementById("txtNumeroTrabajador");
var globalTxtApellidoPaterno = document.getElementById("txtApellidoPaterno");
var globalTxtApellidoMaterno = document.getElementById("txtApellidoMaterno");
var globalTxtNombres = document.getElementById("txtNombres");
/*Información del trabajador*/
var globalTituloSeccionInformacion = document.getElementById("tituloSeccionInformacion");
var globalTituloSeccionInformacionConsulta = document.getElementById("tituloSeccionInformacionConsulta");
var globalDdlTipoGenero = document.getElementById("ddlTipoGenero");
var globalTxtFechaNacimiento = document.getElementById("txtFechaNacimiento");
var globalTxtEdad = document.getElementById("txtEdad");
var globalDdlCatEstadoCivil = document.getElementById("ddlCatEstadoCivil");
var globalDdlEscolaridad = document.getElementById("ddlEscolaridad");
/*Datos laborales*/
var globalDdlSegmento = document.getElementById('ddlSegmento');
var globalDdlArea = document.getElementById('ddlArea');
var globalDdlPuesto = document.getElementById('ddlPuesto');
var globalTipoPuesto = document.getElementById("ddlNom035TipoPuesto");
/**/
var globalTipoContratacion = document.getElementById("ddlNom035TipoContratacion");
var globalTipoPersonal = document.getElementById("ddlNom035TipoPersonal");
var globalTiempoPuestoActual = document.getElementById("ddlNom035TiempoPuestoActual");
var globalTiempoExperienciaLaboral = document.getElementById("ddlNom035ExperienciaLaboral");
/**/
var globalTipoJornadaTrabajo = document.getElementById("ddlNom035TipoJornadaTrabajo");
var globalDdlEstatus = document.getElementById("DdlEstatus");
/*Datos complementarios*/
var globalTxtFechaAltaEmpresa = document.getElementById("txtFechaAltaEmpresa");
/*-*/
var globalDdlTipoEmpleado = document.getElementById("ddlTipoEmpleado");
var globalTxtLugarNacimiento = document.getElementById("txtLugarNacimiento");
var globalDdlNacionalidad = document.getElementById("ddlNacionalidad");
var globalTxtCurp = document.getElementById("txtCurp");
/*-*/
var globalTxtRfc = document.getElementById("txtRfc");
var globalTxtTelefonoParticular = document.getElementById("txtTelefonoParticular");
var globalTxtTelefonoOficina = document.getElementById("txtTelefonoOficina");
var globalTxtExtensionOficina = document.getElementById("txtExtensionOficina");
/*-*/
var globalDdlReligion = document.getElementById("ddlReligion");
var globalTxtCedulaProfesional = document.getElementById("txtCedulaProfesional");
var globalTxtCelular = document.getElementById("txtCelular");
var globalTxtEMail = document.getElementById("txtEMail");
/*-------------------------------------------------------------------------------------*/
var globalTxtCalle = document.getElementById("txtCalle");
var globalTxtNumero = document.getElementById("txtNumero");
var globalTxtCodigoPostal = document.getElementById("txtCodigoPostal");
var globalColonia = document.getElementById("colonia");

var globalbtnImagen = document.getElementById("btnImagen");
var globalLblImagen = document.getElementById("lblImagen");
var globalImgEmpleado = document.getElementById("ImgEmpleado");

var globalBtnGeneralGuardar = document.getElementById("btnGuardar");

/*Ocultos*/
var globalIdEmpresaAnterior = document.getElementById("idEmpresaAnterior");
var globalIdCentroDeTrabajoAnterior = document.getElementById("idCentroDeTrabajoAnterior");
var globalEstatusAnterior = document.getElementById("estatusAnterior");
var globalIdEmpleado = document.getElementById("idEmpleado");
var banderaObtenerTrabajadores = false;
var globalSeleccionarCentroDeTrabajoAnterior = false;
var globalLblEmpresaAlta = document.getElementById('lblEmpresaAlta');
var globalLblSubEmpresaAlta = document.getElementById('lblSubEmpresaAlta');
/*
----------------------------------------------------------------------------
-----------------------------------------------------------------------------
*/

function cargarFuncionesPersonalEmpresa() {
    doAjax.filtrosPredeterminados(function () {
        var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;

        if (modulo == 'Alta' || modulo == 'Modificaciones') {
            obtenerDatosCatalogos();
        }

        muestraModuloPersonalEmpresa();
    });

    controlarTipoAcceso();

    iniciaTablaPersonalEmpleados();

    if ($('#aceptarMsjGeneral').length > 0) {
        $('#aceptarMsjGeneral').click(function () {
            if (banderaObtenerTrabajadores) {
                banderaObtenerTrabajadores = false;
                consultarPersonaCosultaModf();
            }
        });
    }
}

/**
* Valida el tipo de acceso.
*/
function controlarTipoAcceso() {
    doAjax.call(settings = {
        url: 'Servicios/ServiceUsuarios.asmx/obtenerTipoAccesoSesion'
    },
    params = {},
    function success(response) {
        var tipoAcceso = response.d;

        if (tipoAcceso == 'Master') {
            globalTituloModulo.innerText = "Administrador de la Plataforma";
            globalTituloSeccionInformacion.innerHTML = "Información del administrador";
            globalTituloSeccionInformacionConsulta.innerHTML = "Información del administrador";
            if (globalEsInstanciaSindicato) {
                globalLblEmpresaAlta.innerHTML = '*Empresa corporativo:';
                globalLblSubEmpresaAlta.innerHTML = 'Empresa:';
            }
            
        }
    },
    function complete(response) { },
    showLoading = false);
}

/*-------------------------------------------------------
Fucion que obtiene la fehca de servidor  
----------------------------------------------------*/
function fechaPersonalEmpresa() {
    fecha = new Date();
    //Año
    y = fecha.getFullYear();
    //Mes
    m = fecha.getMonth() + 1;
    //Día
    d = fecha.getDate();
    //Lo ordenas a gusto.
    document.getElementById("txtFechaAltaEmpresa").value = d + "/" + m + "/" + y;
}
/*-------------------------------------------------------
   Funcion que llena los catalogos llenados por defaul 
---------------------------------------------------------*/
function obtenerDatosCatalogos() {
    var estadoCivil = document.getElementById("ddlCatEstadoCivil");
    var e = 0;
    var nacionalidad = document.getElementById("ddlNacionalidad");
    var i = 0;
    var escolaridad = document.getElementById("ddlEscolaridad");
    var es = 0;
    var religion = document.getElementById("ddlReligion");
    var re = 0;
    /*var nivelOrganizacional = document.getElementById("DdlNivel");
    var ni = 0;*/
    var lugar = document.getElementById("ddlLugarTrabajo");
    var lu = 0;
    var saludmedica = document.getElementById("ddlTipoSaludmedica");
    var sa = 0;
    var nivel = document.getElementById("ddlTipoNivelPuesto");
    var niv = 0;
    //NOM035
    // tipo de contratacion
    var ddlTipoContratacion = document.getElementById("ddlNom035TipoContratacion");
    var countTipoContratacion = 0;
    // tipo de personal
    var ddlTipoPersonal = document.getElementById("ddlNom035TipoPersonal");
    var countTipoPersonal = 0;
    //  Tipo de jornada de trabajo
    var ddlTipoJornada = document.getElementById("ddlNom035TipoJornadaTrabajo");
    var countTipoJornada = 0;
    // Realiza rotación de turnos
    var ddlRotacionTurnos1 = document.getElementById("radioNom035RotacionTurnos1");
    var ddlRotacionTurnos2 = document.getElementById("radioNom035RotacionTurnos2");
    var countRotacionTurnos = 0;
    // Tiempo de de experiencia laboral
    var ddlExperienciaLaboral = document.getElementById("ddlNom035ExperienciaLaboral");
    var countExperienciaLaboral = 0;
    // Tiempo en el puesto actual
    var ddlTiempoPuestoActual = document.getElementById("ddlNom035TiempoPuestoActual");
    var countTiempoPuesto = 0;
    // Tipo de puesto
    var ddlTipoPuesto = document.getElementById("ddlNom035TipoPuesto");
    var countTipoPuesto = 0;

    //Catalogo de Estado Civil
    doAjax.call(settings = {
        url: 'Servicios/MasterService.asmx/estadoCivil'
    },
    params = {},
    function success(response) {
        response.d.forEach(function (element) {
            estadoCivil.options[(e += 1)] = new Option(element.DescCatEstadoCivil, element.IdCatEstadoCivil);
        });
    },
    function complete(response) { },
    showLoading = false);

    //Catalogo de nacionalidades 
    doAjax.call(settings = {
        url: 'Servicios/MasterService.asmx/nacionalidades'
    },
    params = {},
    function success(response) {
        response.d.forEach(function (element) {
            nacionalidad.options[(i += 1)] = new Option(element.DescCatNacionalidad, element.IdCatNacionalidad);
        });
    },
    function complete(response) { },
    showLoading = false);

    //Catalogo de Escolaridades
    doAjax.call(settings = {
        url: 'Servicios/MasterService.asmx/escolaridades'
    },
    params = {},
    function success(response) {
        response.d.forEach(function (element) {
            escolaridad.options[(es += 1)] = new Option(element.DescCatEscolaridad, element.IdCatEscolaridad);
        });
    },
    function complete(response) { },
    showLoading = false);

    //Catalogo de Religion
    doAjax.call(settings = {
        url: 'Servicios/MasterService.asmx/religion'
    },
    params = {},
    function success(response) {
        response.d.forEach(function (element) {
            religion.options[(re += 1)] = new Option(element.DescCatReligion, element.IdCatReligion);
        });
    },
    function complete(response) { },
    showLoading = false);

    //Catalogo de  nivel organizacional
    /*$.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/MasterService.asmx/nivelOrganizacional',
        dataType: 'json',
        data: JSON.stringify({}),
        success: function (data) {
            data.d.forEach(function (niveles) {
                nivelOrganizacional.options[(ni += 1)] = new Option(niveles.DescNivel, niveles.IdNivel);
            });
        },
        error: function (err) {
            muestraMensajeGeneral(globalErrorMessage, document.getElementById("btnGuardar").disabled);
        }
    });*/

    //Catalogo de area de salud
    /*$.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/MasterService.asmx/lstAreadeSalud',
        dataType: 'json',
        data: JSON.stringify({}),
        success: function (data) {
            data.d.forEach(function (element) {
                saludmedica.options[(sa += 1)] = new Option(element.DescCatAreaSalud, element.IdCatAreaSalud);
            });
        },
        error: function (err) {
            muestraMensajeGeneral(globalErrorMessage, document.getElementById("btnGuardar").disabled);
        }
    });
    */

    //Tipo de contratacion Nom035
    doAjax.call(settings = {
        url: 'Servicios/ServiceCatNom035.asmx/obtenerTiposContratacion'
    },
    params = {},
    function success(response) {
        var name = "";
        response.d.forEach(function (element) {
            ddlTipoContratacion.options[(countTipoContratacion += 1)] = new Option(element.valor, element.clave);
            name = element.idGrupo;
        });
        ddlTipoContratacion.setAttribute("name", name);
    },
    function complete(response) { },
    showLoading = false);

    //Tipo de personal Nom035
    doAjax.call(settings = {
        url: 'Servicios/ServiceCatNom035.asmx/obtenerTiposPersonal'
    },
    params = {},
    function success(response) {
        var name = "";
        response.d.forEach(function (element) {
            ddlTipoPersonal.options[(countTipoPersonal += 1)] = new Option(element.valor, element.clave);
            name = element.idGrupo;
        });
        ddlTipoPersonal.setAttribute("name", name);
    },
    function complete(response) { },
    showLoading = false);

    //Tipo jornada de trabajo Nom035
    doAjax.call(settings = {
        url: 'Servicios/ServiceCatNom035.asmx/obtenerTiposJornadaTrabajo'
    },
    params = {},
    function success(response) {
        var name = "";
        response.d.forEach(function (element) {
            ddlTipoJornada.options[(countTipoJornada += 1)] = new Option(element.valor, element.clave);
            name = element.idGrupo;
        });
        ddlTipoJornada.setAttribute("name", name);
    },
    function complete(response) { },
    showLoading = false);

    //Rotacion de turnos Nom035
    doAjax.call(settings = {
        url: 'Servicios/ServiceCatNom035.asmx/obtenerRotacionTurno'
    },
    params = {},
    function success(response) {
        var name = "";
        response.d.forEach(function (element) {
            name = element.idGrupo;
        });
        ddlRotacionTurnos1.setAttribute("name", name);
        ddlRotacionTurnos2.setAttribute("name", name);
        ddlRotacionTurnos1.setAttribute("checked", "checked");
    },
    function complete(response) { },
    showLoading = false);

    //Tiempo en el puesto actual Nom035
    doAjax.call(settings = {
        url: 'Servicios/ServiceCatNom035.asmx/obtenerTiemposPuestoActual'
    },
    params = {},
    function success(response) {
        var name = "";
        response.d.forEach(function (element) {

            ddlTiempoPuestoActual.options[(countTiempoPuesto += 1)] = new Option(element.valor, element.clave);
            name = element.idGrupo;
        });
        ddlTiempoPuestoActual.setAttribute("name", name);
    },
    function complete(response) { },
    showLoading = false);

    //Tiempo de experiencial laboral Nom035
    doAjax.call(settings = {
        url: 'Servicios/ServiceCatNom035.asmx/obtenerTiemposExperienciaLaboral'
    },
    params = {},
    function success(response) {
        var name = "";
        response.d.forEach(function (element) {
            ddlExperienciaLaboral.options[(countExperienciaLaboral += 1)] = new Option(element.valor, element.clave);
            name = element.idGrupo;
        });
        ddlExperienciaLaboral.setAttribute("name", name);
    },
    function complete(response) { },
    showLoading = false);

    //Tipo de puesto Nom035
    doAjax.call(settings = {
        url: 'Servicios/ServiceCatNom035.asmx/obtenerTipoDePuesto'
    },
    params = {},
    function success(response) {
        var name = "";
        response.d.forEach(function (element) {
            ddlTipoPuesto.options[(countTipoPuesto += 1)] = new Option(element.valor, element.clave);
            name = element.idGrupo;
        });
        ddlTipoPuesto.setAttribute("name", name);
    },
    function complete(response) { },
    showLoading = false);
}
/*-------------------------------------------------------
   Funcion que llena el catalogo de división
---------------------------------------------------------*/
//function obtenerCatDivision(idAreaSalud, ddlDivision) {
//    var division = document.getElementById(ddlDivision);
//    $('#ddlTipodivision').empty();
//    var di = 1;
//    $.ajax({
//        async: false,
//        type: 'POST',
//        contentType: 'application/json;charset=utf-8',
//        beforeSend: function (xhr) {
//            xhr.setRequestHeader("Authorization", "Basic");
//        },
//        url: 'Servicios/MasterService.asmx/lstDivision',
//        dataType: 'json',
//        data: JSON.stringify({ idAreaSalud: idAreaSalud }),
//        success: function (data) {
//            division.options[0] = new Option("Seleccione:", "0");
//            data.d.forEach(function (element) {
//                division.options[di] = new Option(element.DescCatDivision, element.IdCatDivision);
//                di = di + 1;
//            });
//        },
//        error: function (err) {
//            muestraMensajeGeneral(globalErrorMessage, document.getElementById("btnGuardar").disabled);
//        }
//    });
//}
/*--------------------------------------------------------
  Funcion que llena el catalogo de Territorio
----------------------------------------------------------*/
//function obtenerCatTerritorio(idDivision, ddTerritorio) {
//    var territorio = document.getElementById(ddTerritorio);
//    $('#ddlTipoterritorio').empty();
//    var tu = 1;
//    $.ajax({
//        async: false,
//        type: 'POST',
//        contentType: 'application/json;charset=utf-8',
//        beforeSend: function (xhr) {
//            xhr.setRequestHeader("Authorization", "Basic");
//        },
//        url: 'Servicios/MasterService.asmx/lstTerritorio',
//        dataType: 'json',
//        data: JSON.stringify({ idDivision: idDivision }),
//        success: function (data) {
//            territorio.options[0] = new Option("Seleccione:", "0");
//            data.d.forEach(function (element) {
//                territorio.options[tu] = new Option(element.DescCatTerritorio, element.IdCatTerritorio);
//                tu = tu + 1;
//            });
//        },
//        error: function (err) {
//            muestraMensajeGeneral(globalErrorMessage, document.getElementById("btnGuardar").disabled);
//        }
//    });
//}
/*----------------------------------------------------
  Funcion que llena el catalogo de Estatal Binomio
------------------------------------------------------*/
//function obtenerCatEstatalBinomio(idTerritorio, ddlEstatal) {
//    var estatal = document.getElementById(ddlEstatal);
//    $('#ddlTipoestatal').empty();
//    var ta = 1;
//    $.ajax({
//        async: false,
//        type: 'POST',
//        contentType: 'application/json;charset=utf-8',
//        beforeSend: function (xhr) {
//            xhr.setRequestHeader("Authorization", "Basic");
//        },
//        url: 'Servicios/MasterService.asmx/lstEstatalBinomio',
//        dataType: 'json',
//        data: JSON.stringify({ idTerritorio: idTerritorio }),
//        success: function (data) {
//            estatal.options[0] = new Option("Seleccione:", "0");
//            data.d.forEach(function (element) {
//                estatal.options[ta] = new Option(element.DescCatEstatalBinomio, element.IdCatEstatalBinomio);
//                ta = ta + 1;
//            });
//        },
//        error: function (err) {
//            muestraMensajeGeneral(globalErrorMessage, document.getElementById("btnGuardar").disabled);
//        }
//    });
//}
/*----------------------------------------------------
  Funcion que llena el catalogo de Region Planta
------------------------------------------------------*/
//function obtenerCatRegionPlanta(idEstatal, ddlRegion) {
//    var region = document.getElementById(ddlRegion);
//    $('#ddlTiporegion').empty();
//    var gi = 1;
//    $.ajax({
//        async: false,
//        type: 'POST',
//        contentType: 'application/json;charset=utf-8',
//        beforeSend: function (xhr) {
//            xhr.setRequestHeader("Authorization", "Basic");
//        },
//        url: 'Servicios/MasterService.asmx/lstRegionPlanta',
//        dataType: 'json',
//        data: JSON.stringify({ idEstatal: idEstatal }),
//        success: function (data) {
//            region.options[0] = new Option("Seleccione:", "0");
//            data.d.forEach(function (element) {
//                region.options[gi] = new Option(element.DescCatRegionPlanta, element.IdCatRegionPlanta);
//                gi = gi + 1;
//            });
//        },
//        error: function (err) {
//            muestraMensajeGeneral(globalErrorMessage, document.getElementById("btnGuardar").disabled);
//        }
//    });
//}
/*---------------------------------------------------
  Funcion que llena el catalogo de Lugar de trabajo
-----------------------------------------------------*/
//function funcionGetLugardeTrabajo(idRegion, ddlLugar) {
//    var lugar = document.getElementById(ddlLugar);
//    $('#ddlLugarTrabajo').empty();
//    var lu = 1;
//    $.ajax({
//        async: false,
//        type: 'POST',
//        contentType: 'application/json;charset=utf-8',
//        beforeSend: function (xhr) {
//            xhr.setRequestHeader("Authorization", "Basic");
//        },
//        url: 'Servicios/MasterService.asmx/lugaresDeTrabajo',
//        dataType: 'json',
//        data: JSON.stringify({ idRegion: idRegion }),
//        success: function (data) {
//            lugar.options[0] = new Option("Seleccione:", "0");
//            data.d.forEach(function (element) {
//                lugar.options[lu] = new Option(element.DescCatLugarTrabajo, element.IdCatLugarTrabajo);
//                lu = lu + 1;
//            });
//        },
//        error: function (err) {
//            muestraMensajeGeneral(globalErrorMessage, document.getElementById("btnGuardar").disabled);
//        }
//    });
//}
/*---------------------------------------------------
  Funcion que llena el catalogo de Unidad de Negocio
-----------------------------------------------------*/
//function obtenerCatUnidadNegocio(idLugar, ddlUnidad) {
//    var unidad = document.getElementById(ddlUnidad);
//    $('#ddlTipoUdenegocio').empty();
//    var uni = 1;
//    $.ajax({
//        async: false,
//        type: 'POST',
//        contentType: 'application/json;charset=utf-8',
//        beforeSend: function (xhr) {
//            xhr.setRequestHeader("Authorization", "Basic");
//        },
//        url: 'Servicios/MasterService.asmx/lstUnidadNegocio',
//        dataType: 'json',
//        data: JSON.stringify({ idLugar: idLugar }),
//        success: function (data) {
//            data.d.forEach(function (element) {
//                unidad.options[0] = new Option("Seleccione:", "0");
//                unidad.options[uni] = new Option(element.DescCatUnidadNegocio, element.IdCatUnidadNegocio);
//                uni = uni + 1;
//            });
//        },
//        error: function (err) {
//            muestraMensajeGeneral(globalErrorMessage, document.getElementById("btnGuardar").disabled);
//        }
//    });
//}

/*----------------------------------------------------
 Funcion que obtiene el catalo de puesto de la empresa 
------------------------------------------------------*/
//function obtenerPuestoNivel(idNivel, DdlCatNivel) {
//    var subNivel = document.getElementById(DdlCatNivel);
//    var i = 0;
//    $.ajax({
//        type: 'POST',
//        contentType: 'application/json;charset=utf-8',
//        beforeSend: function (xhr) {
//            xhr.setRequestHeader("Authorization", "Basic");
//        },
//        url: 'Servicios/MasterService.asmx/obtienePuestos',
//        dataType: 'json',
//        data: JSON.stringify({ idNivel: idNivel }),
//        success: function (data) {
//            if (data.d.length > 0) {
//                data.d.forEach(function (element) {
//                    subNivel.options[(i += 1)] = new Option(element.DescCatNivel, element.IdCatNivel);
//                });
//            }
//        },
//        error: function (err) {
//            muestraMensajeGeneral(globalErrorMessage, document.getElementById("btnGuardar").disabled);
//        }
//    });
//}

function validaCamposObligatoriosAltaCargaIndividual() {
    if (globalDdlEmpresa.value == "0") {
        muestraMensajeGeneral("Es necesario seleccionar una empresa.", globalBtnGeneralGuardar.disabled);

    } else if (globalDdlCentroDeTrabajo.value == "0") {
        muestraMensajeGeneral("Es necesario seleccionar un centro de trabajo.", globalBtnGeneralGuardar.disabled);

    } else if (globalTxtNumeroTrabajador.value.trim() == "") {
        muestraMensajeGeneral("Es necesario ingresar el número del trabajador.", globalBtnGeneralGuardar.disabled);

    } else if (globalTxtApellidoPaterno.value.trim() == "") {
        muestraMensajeGeneral("Es necesario ingresar el apellido paterno.", globalBtnGeneralGuardar.disabled);

    } else if (globalTxtApellidoMaterno.value.trim() == "") {
        muestraMensajeGeneral("Es necesario ingresar el apellido materno.", globalBtnGeneralGuardar.disabled);

    } else if (globalTxtNombres.value.trim() == "") {
        muestraMensajeGeneral("Es necesario ingresar el nombre.", globalBtnGeneralGuardar.disabled);

    } else if (globalDdlTipoGenero.value.trim() == "0") {
        muestraMensajeGeneral("Es necesario seleccionar el genero.", globalBtnGeneralGuardar.disabled);

    } else if (globalTxtFechaNacimiento.value.trim() == "") {
        muestraMensajeGeneral("Es necesario ingresar la fecha de nacimiento.", globalBtnGeneralGuardar.disabled);

    } /*else if (globalDdlCatEstadoCivil.value.trim() == "0") {
        muestraMensajeGeneral("Es necesario seleccionar el estado civil.", globalBtnGeneralGuardar.disabled);

    } else if (globalDdlEscolaridad.value.trim() == "0") {
        muestraMensajeGeneral("Es necesario seleccionar el nivel de estudios", globalBtnGeneralGuardar.disabled);

    }*/ else if (globalDdlSegmento.value.trim() == "0") {
        muestraMensajeGeneral("Es necesario seleccionar el segmento.", globalBtnGeneralGuardar.disabled);

    } else if (globalDdlArea.value.trim() == "0") {
        muestraMensajeGeneral("Es necesario seleccionar el área.", globalBtnGeneralGuardar.disabled);

    } else if (globalDdlPuesto.value.trim() == "0") {
        muestraMensajeGeneral("Es necesario seleccionar el puesto.", globalBtnGeneralGuardar.disabled);

    } else if (globalTipoContratacion.value.trim() == "0") {
        muestraMensajeGeneral("Es necesario seleccionar el tipo de contratación.", globalBtnGeneralGuardar.disabled);

    }
    else if (globalTipoPersonal.value.trim() == "0") {
        muestraMensajeGeneral("Es necesario seleccionar el tipo de personal.", globalBtnGeneralGuardar.disabled);

    }
    else if (globalTiempoPuestoActual.value.trim() == "0") {
        muestraMensajeGeneral("Es necesario seleccionar el tiempo en el puesto actual.", globalBtnGeneralGuardar.disabled);

    }
    else if (globalTiempoExperienciaLaboral.value.trim() == "0") {
        muestraMensajeGeneral("Es necesario seleccionar el tiempo de experiencia laboral.", globalBtnGeneralGuardar.disabled);

    }
    else if (globalTipoJornadaTrabajo.value.trim() == "0") {
        muestraMensajeGeneral("Es necesario seleccionar el tipo de jornada de trabajo.", globalBtnGeneralGuardar.disabled);

    }
    else {
        return true
    }

    return false;
}

function validaMensajesNoTrabajador() {
    if (globalTxtNumeroTrabajador.value.length > 0) {
        var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
        var idCentroDeTrabajo = globalDdlCentroDeTrabajo.value;

        if (globalTxtNumeroTrabajador.value.trim() == "") {
            muestraMensajeGeneral("Ingrese un número del trabajador válido.", globalBtnGeneralGuardar.disabled);

        } else if (idEmpresa == 0) {
            muestraMensajeGeneral("Es necesario seleccionar una empresa para validar el Número de trabajador.", globalBtnGeneralGuardar.disabled);

            globalTxtNumeroTrabajador.value = "";
        } else if (idCentroDeTrabajo == 0) {
            muestraMensajeGeneral("Es necesario seleccionar un centro de trabajo para validar el Número de trabajador.", globalBtnGeneralGuardar.disabled);

            globalTxtNumeroTrabajador.value = "";
        } else {
            return true;
        }
    }
    return false;
}
/*----------------------------------------------------------------------------
Funcion que valida que no se repita el no de trabajador
-----------------------------------------------------------------------------*/
function validarNoColaborador() {
    if (validaMensajesNoTrabajador()) {
        var IdEmpresa = doAjax.obtenerIdentificadorEmpresa();
        var idCentroDeTrabajo = globalDdlCentroDeTrabajo.value;
        var NoColaborador = globalTxtNumeroTrabajador.value;

        if (NoColaborador.length > 0) {
            doAjax.call(settings = {
                url: 'Servicios/ServicePersonalEmpresa.asmx/ValidarNoColaborador'
            },
            params = { IdEmpresa: IdEmpresa, idCentroDeTrabajo: idCentroDeTrabajo, NoColaborador: NoColaborador },
            function success(response) {
                if (response.d == 1) {
                    muestraMensajeGeneral("Este número de trabajador ya existe, favor de validarlo.", globalBtnGeneralGuardar.disabled);
                }
            },
            function complete(response) { },
            showLoading = true);
        }
    }
}


function informacionDeCamposCorrecta() {
    return validaCamposObligatoriosAltaCargaIndividual()
        && validaFechaNacimiento();
}

function agregarPersonalEmpresa() {
    if (validaMensajesNoTrabajador()) {
        var IdEmpresa = doAjax.obtenerIdentificadorEmpresa();
        var idCentroDeTrabajo = globalDdlCentroDeTrabajo.value;
        var NoColaborador = globalTxtNumeroTrabajador.value;

        if (NoColaborador.length > 0) {
            doAjax.call(settings = {
                url: 'Servicios/ServicePersonalEmpresa.asmx/ValidarNoColaborador'
            },
            params = { IdEmpresa: IdEmpresa, idCentroDeTrabajo: idCentroDeTrabajo, NoColaborador: NoColaborador },
            function success(response) {
                if (response.d == 1) {
                    muestraMensajeGeneral("Este número de trabajador ya existe, favor de validarlo.", globalBtnGeneralGuardar.disabled);
                } else if (informacionDeCamposCorrecta()) {
                    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();

                    doAjax.call(settings = {
                        url: 'Servicios/ServicePersonalEmpresa.asmx/validarLicencias'
                    },
                    params = { idEmpresa: idEmpresa },
                    function success(response) {
                        var respuesta = response.d;

                        if (respuesta.existenLicencias) {
                            agregarEmpleado();
                        } else {
                            muestraMensajeGeneral(respuesta.mensaje, globalBtnGeneralGuardar.disabled);
                        }
                    },
                    function complete(response) { },
                    showLoading = true);
                }
            },
            function complete(response) { },
            showLoading = true);
        }
    }
}

/*----------------------------------
 Funcion que agrega un empleado 
------------------------------------*/
function agregarEmpleado() {
    var datosEmpleado = generarObjetoEmpleadoCargaIndividual();

    if (datosEmpleado != null) {
        doAjax.call(settings = {
            url: 'Servicios/ServicePersonalEmpresa.asmx/AgregarEmpleado'
        },
        params = { datosEmpleado: datosEmpleado },
        function success(response) {
            if (response.d != 0) {
                muestraMensajeGeneral("El usuario se ha guardado correctamente.", document.getElementById("btnGuardar").disabled);
                limpiarFiltrosBusqueda();
                limpiarFormularioPersonalEmpresa();
            }
        },
        function complete(response) { },
        showLoading = true);
    }
}

function getDdlFieldsValues() {
    var selects = document.querySelectorAll('select[id*="ddlNom035"]');
    var i;
    var nom035ListFields = [];
    for (i = 0; i < selects.length; i++) {
        var idGrupoJ = selects[i].name;
        var claveJ = selects[i].value;
        nom035ListFields.push({ idGrupo: idGrupoJ, clave: claveJ });
    }

    var ddlRotacionTurnos = document.getElementById("radioNom035RotacionTurnos1");
    var radioRotacion = ddlRotacionTurnos.getAttribute("name");
    var turnos = document.getElementsByName(radioRotacion);
    for (var i = 0; i < turnos.length; i++) {
        if (turnos[i].checked) {
            var idGrupoR = turnos[i].name;
            var claveR = turnos[i].value;
            nom035ListFields.push({ idGrupo: idGrupoR, clave: claveR });
            break;
        }
    }
    return nom035ListFields;
}

function modificacionPersonal() {
    if (validaCamposObligatoriosAltaCargaIndividual() && validaFechaNacimiento()) {
        document.getElementById("mesajeModificaUsuario").style.display = "block";
    }
}

function cancelarModificacionUsuarioPersonal() {
    document.getElementById("mesajeModificaUsuario").style.display = "none";
}
/*--------------------------------
 Funcion que modifica un empleado 
-----------------------------------*/
function modificarPersonalEmpresa() {
    document.getElementById("mesajeModificaUsuario").style.display = "none";
    var idEmpresaAnterior = globalIdEmpresaAnterior.value;
    var estatusAnterior = globalEstatusAnterior.value;
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    var estatus = globalDdlEstatus.value;

    //si el estatus del empleado de la base esta inactivo y el nuevo estatus activo debera de validar licencias
    if (estatusAnterior == 0 || idEmpresaAnterior != idEmpresa) {
        globalDdlEstatus.value = 1;

        doAjax.call(settings = {
            url: 'Servicios/ServicePersonalEmpresa.asmx/validarLicencias'
        },
        params = { idEmpresa: idEmpresa },
        function success(response) {
            var respuesta = response.d;

            if (respuesta.existenLicencias) {
                modificaPersonalEmpleado();

                limpiarFormularioPersonalEmpresa();
            } else {
                muestraMensajeGeneral(respuesta.mensaje, globalBtnGeneralGuardar.disabled);
            }
        },
        function complete(response) { },
        showLoading = true);
    } else {
        modificaPersonalEmpleado();
    }
}

function modificaPersonalEmpleado() {
    document.getElementById("mesajeModificaUsuario").style.display = "none";

    var datosEmpleado = generarObjetoEmpleadoCargaIndividual();

    if (datosEmpleado != null) {
        doAjax.call(settings = {
            url: 'Servicios/ServicePersonalEmpresa.asmx/UpdatePersonalEmpleado'
        },
        params = { datosEmpleado: datosEmpleado },
        function success(response) {
            if (response.d > 0) {
                muestraMensajeGeneral("El usuario se ha guardado correctamente.", globalBtnGeneralGuardar.disabled);

                limpiarFormularioPersonalEmpresa();
                revertirFiltrosCancelaModif();
                banderaObtenerTrabajadores = true;
            } else {
                muestraMensajeGeneral(globalErrorMessage, globalBtnGeneralGuardar.disabled);
            }
        },
        function complete(response) { },
        showLoading = true);
    }
}
/*----------------------------------
 Funcion que limpia los campos 
------------------------------------*/
function limpiarFormularioPersonalEmpresa() {
    document.getElementById("txtNumeroTrabajador").value = "";
    document.getElementById("txtApellidoPaterno").value = "";
    document.getElementById("txtApellidoMaterno").value = "";
    document.getElementById("txtNombres").value = "";
    document.getElementById("txtFechaNacimiento").value = "";
    document.getElementById("txtEdad").value = "";
    document.getElementById("txtCurp").value = "";
    document.getElementById("txtRfc").value = "";
    document.getElementById("txtLugarNacimiento").value = "";
    document.getElementById("txtCalle").value = "";
    document.getElementById("txtNumero").value = "";
    document.getElementById("txtCodigoPostal").value = "";
    document.getElementById("txtTelefonoParticular").value = "";
    document.getElementById("txtTelefonoOficina").value = "";
    document.getElementById("txtExtensionOficina").value = "";
    document.getElementById("txtCelular").value = "";
    document.getElementById("txtEMail").value = "";
    document.getElementById("txtCedulaProfesional").value = "";
    //document.getElementById("txtDescServiciomedico").value = "";

    document.getElementById("ddlTipoGenero").value = "0";
    document.getElementById("ddlCatEstadoCivil").value = "0";
    document.getElementById("ddlNacionalidad").value = "0";
    document.getElementById("ddlEscolaridad").value = "0";
    document.getElementById("ddlReligion").value = "0";
    document.getElementById("colonia").value = "0";

    document.getElementById("ddlTipoEmpleado").value = "";
    //document.getElementById("DdlNivel").value = "0";
    //document.getElementById("DdlCatNivel").value = "0";
    //document.getElementById("ddlLugarTrabajo").value = "0";
    //document.getElementById("ddlServicioMedico").value = "2";
    //document.getElementById("ddlTipoSaludmedica").value = "0";
    //document.getElementById("ddlTipodivision").value = "0";
    //document.getElementById("ddlTipoterritorio").value = "0";
    //document.getElementById("ddlTipoestatal").value = "0";
    //document.getElementById("ddlTiporegion").value = "0";
    //document.getElementById("ddlTipoUdenegocio").value = "0";
    //document.getElementById("ddlTipoNivelPuesto").value = "0";
    document.getElementById("ImgEmpleado").src = "";


    //Nom035
    document.getElementById("ddlNom035TipoContratacion").value = "0";
    document.getElementById("ddlNom035TipoPersonal").value = "0";
    document.getElementById("ddlNom035TipoJornadaTrabajo").value = "0";
    document.getElementById("ddlNom035TiempoPuestoActual").value = "0";
    document.getElementById("ddlNom035ExperienciaLaboral").value = "0";

    globalDdlSegmento.value = 0;
    globalDdlArea.value = 0;
    globalDdlPuesto.value = 0;
    muestraModuloPersonalEmpresa();

    $('div > label[id^="lbl"]').each(function (index, value) {
        value.innerHTML = '';
    });

    limpiarFomularioAdjuntar();
}

/*-----------------------------------------------------------------
Funcion que valida en que modulo se encuentra el usuario 
----------------------------------------------------------------------*/
function muestraModuloPersonalEmpresa() {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    var ddlEmpresa;
    switch (modulo) {
        case "Alta":
            fechaPersonalEmpresa();

            document.getElementById("pnlAlta").style.display = 'block';
            document.getElementById("botonBusqueda").style.display = 'none';
            document.getElementById("pnlConsulta").style.display = 'none';
            document.getElementById("botonesGuardar").style.display = 'block';
            document.getElementById("botonesModificacion").style.display = 'none';
            ddlEmpresa = document.getElementById('ddlEmpresa');
            document.getElementById("pnlEstatus").style.display = 'none';
            document.getElementById('botonOtraConsulta').style.display = 'none';
            document.getElementById('BusquedaColaborador').style.display = 'none';
            document.getElementById('pnltableConsulta').style.display = 'none';
            document.getElementById("camposObligatorios").style.display = 'block';

            break;
        case "Baja":
            document.getElementById("pnlAlta").style.display = 'none';
            document.getElementById("botonBusqueda").style.display = 'block';
            document.getElementById("pnlConsulta").style.display = 'none';
            document.getElementById("botonesGuardar").style.display = 'none';
            document.getElementById("botonesModificacion").style.display = 'none';
            ddlEmpresa = document.getElementById('DdlEmpresaBusqueda');
            document.getElementById("pnlEstatus").style.display = 'none';
            document.getElementById('botonOtraConsulta').style.display = 'none';
            document.getElementById('BusquedaColaborador').style.display = 'block';
            document.getElementById('pnltableConsulta').style.display = 'block';
            document.getElementById('pnlFiltrosAdicionales').style.display = 'block';
            document.getElementById('filtroSegmento').style.display = 'block';
            document.getElementById('filtroArea').style.display = 'block';
            document.getElementById('filtroPuesto').style.display = 'block';
            document.getElementById("camposObligatorios").style.display = 'none';
            break;
        case "Consulta":
            document.getElementById("pnlAlta").style.display = 'none';
            document.getElementById("botonBusqueda").style.display = 'block';
            document.getElementById("pnlConsulta").style.display = 'none';
            document.getElementById("botonesGuardar").style.display = 'none';
            document.getElementById("botonesModificacion").style.display = 'none';
            ddlEmpresa = document.getElementById('DdlEmpresaBusqueda');
            document.getElementById("pnlEstatus").style.display = 'none';
            document.getElementById('botonOtraConsulta').style.display = 'none';
            document.getElementById('BusquedaColaborador').style.display = 'block';
            document.getElementById('pnltableConsulta').style.display = 'block';
            document.getElementById('pnlFiltrosAdicionales').style.display = 'block';
            document.getElementById('filtroSegmento').style.display = 'block';
            document.getElementById('filtroArea').style.display = 'block';
            document.getElementById('filtroPuesto').style.display = 'block';
            document.getElementById("camposObligatorios").style.display = 'none';
            break;
        case "Modificaciones":
            fechaPersonalEmpresa();

            document.getElementById("pnlAlta").style.display = 'none';
            document.getElementById("botonBusqueda").style.display = 'block';
            document.getElementById("pnlConsulta").style.display = 'none';
            document.getElementById("botonesGuardar").style.display = 'none';
            document.getElementById("botonesModificacion").style.display = 'none';
            document.getElementById("pnlEstatus").style.display = 'none';
            ddlEmpresa = document.getElementById('DdlEmpresaBusqueda');
            document.getElementById('botonOtraConsulta').style.display = 'none';
            document.getElementById('BusquedaColaborador').style.display = 'block';
            document.getElementById('pnltableConsulta').style.display = 'block';
            document.getElementById('pnlFiltrosAdicionales').style.display = 'block';
            document.getElementById('filtroSegmento').style.display = 'block';
            document.getElementById('filtroArea').style.display = 'block';
            document.getElementById('filtroPuesto').style.display = 'block';
            document.getElementById("camposObligatorios").style.display = 'none';

            break;
    }

}
/*-----------------------------------------------------------------
Funcion que valida que se cargue un colaborador en el buscador 
----------------------------------------------------------------------*/
//function validaSessionColaborador() {
//    $.ajax({
//        type: 'POST',
//        contentType: 'application/json;charset=utf-8',
//        beforeSend: function (xhr) {
//            xhr.setRequestHeader("Authorization", "Basic");
//        },
//        url: 'Servicios/MasterService.asmx/ValidaSession',
//        dataType: 'json',
//        data: JSON.stringify({}),
//        success: function (data) {
//            if (data.d == null) {
//                muestraMensajeColaborador();
//                document.getElementById("ocultaTabla").style.display = 'none';
//                document.getElementById("pnlBusqueda").style.display = 'none';
//                document.getElementById("pnlAlta").style.display = 'none';
//                document.getElementById("botonesAlta").style.display = 'none';
//                document.getElementById("consultaImage").style.display = 'block';
//            } else {
//                document.getElementById("txtEdad").value = data.d;
//            }
//        },
//        error: function (err) {
//            muestraMensajeGeneral(globalErrorMessage, document.getElementById("btnGuardar").disabled = true);
//        }
//    });
//}
/*-------------------------------------------------------------------------------
Funcion que valida la forma mostrar los datos en  baja, consulta y modificacion 
---------------------------------------------------------------------------------*/
function validaModuloPersonalEmpresas() {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    var parametrosModulo = [];

    switch (modulo) {
        case "Baja":
            parametrosModulo[0] = "AppTema/imagenes/icon-borrar.png";
            parametrosModulo[1] = "borrarEmpleado";
            break;
        case "Consulta":
            parametrosModulo[0] = "AppTema/imagenes/icon-consulta.png";
            parametrosModulo[1] = "consultaPersonalEmpresa";
            break;
        case "Modificaciones":

            parametrosModulo[0] = "AppTema/imagenes/icon-editar.png";
            parametrosModulo[1] = "ModificacionPersonalEmpresa";
            break;
    }
    return parametrosModulo;
}
/*---------------------------------------------------------------------------------------------
Funcion que valida la forma mostrar los datos en  baja, consulta y modificacion en las tablas 
-----------------------------------------------------------------------------------------------*/
function validaModuloOperacionPersonalUsuario() {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    switch (modulo) {
        case "Baja":
            consultarPersonaBajas();
            break;
        case "Consulta":
            consultarPersonaCosultaModf();
            break;
        case "Modificaciones":
            consultarPersonaCosultaModf();
            break;
    }
}
/*---------------------------------------------------
Funcion que llena la tabla de baj ,consulta y modificacion 
-----------------------------------------------------*/
function populateDataTableNpersonalusuario(data) {
    var idCentroDeTrabajo = globalDdlCentroDeTrabajo.value;
    var parametros = validaModuloPersonalEmpresas();
    cursor = "style=cursor:pointer;";
    var datajson = JSON.parse(data);
    $("#tablaPersonalEmpleados").DataTable().clear().draw();
    var length = Object.keys(datajson.d).length;
    for (var i = 0; i < length; i++) {
        var empleado = datajson.d[i];
        var newRow = "<span " + cursor + " ><img src=" + parametros[0] + " onclick=" + parametros[1] + "(" + empleado.IdEmpleado + ");" + "></span>";

        let segmento = '';
        let area = '';
        let puesto = '';

        try {
            segmento = empleado.nivelesAsignados.find(item => item.descripcion == 'Segmento').subNiveles[0].descripcion;
            area = empleado.nivelesAsignados.find(item => item.descripcion == 'Área').subNiveles[0].descripcion;
            puesto = empleado.nivelesAsignados.find(item => item.descripcion == 'Puesto').subNiveles[0].descripcion;
        } catch (error) { }

        $('#tablaPersonalEmpleados').dataTable().fnAddData([
            empleado.NoColaborador,
            empleado.Empresa.DescEmpresa,
            empleado.NombreCompleto,
            segmento,
            area,
            puesto,
            newRow
        ]);
    }
    document.getElementById("ocultaTabla").style.display = 'block';
}

/*-------------------------------------------------------------
Funcion que obtiene los datos de para llenar la tabla de baja
-------------------------------------------------------------*/
function consultarPersonaBajas() {
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    var idCentroDeTrabajo = globalDdlCentroDeTrabajo.value;
    var Colaborador = globalTxtBuscarColaborador.value;
    var idNivelSegmento = globalDdlFiltroSegmento.value;
    var idNivelArea = globalDdlFiltroArea.value;
    var idNivelPuesto = globalDdlFiltroPuesto.value;

    if (validacionFiltrosBusqueda()) {
        doAjax.call(settings = {
            url: 'Servicios/ServicePersonalEmpresa.asmx/obtenerListaPersonalEmpleadoActivo'
        },
        params = {
            idEmpresa: idEmpresa, centroDeTrabajo: idCentroDeTrabajo, colaborador: Colaborador, idNivelSegmento: idNivelSegmento,
            idNivelArea: idNivelArea, idNivelPuesto: idNivelPuesto
        },
        function success(response) {
            if (response.d != null) {
                if (response.d != "") {
                    populateDataTableNpersonalusuario(JSON.stringify(response));
                } else {
                    $('#tablaPersonalEmpleados').DataTable().clear().draw();
                    document.getElementById("ocultaTabla").style.display = 'none';
                    muestraMensajeGeneralSinBoton("No se encontró información.");
                }
            } else {
                muestraMensajeGeneral("Tu usuario aún no cuenta con privilegios asignados, favor de contactar a tu administrador.", document.getElementById("btnGuardar").disabled);
            }
        },
        function complete(response) { },
        showLoading = true);
    }
}
/*-------------------------------------------------------------------------------
Funcion que obtiene los datos de para llenar la tabla de consulta y modificacion 
---------------------------------------------------------------------------------*/
function consultarPersonaCosultaModf() {
    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    var idCentroDeTrabajo = globalDdlCentroDeTrabajo.value;
    var Colaborador = globalTxtBuscarColaborador.value;
    var idNivelSegmento = globalDdlFiltroSegmento.value;
    var idNivelArea = globalDdlFiltroArea.value;
    var idNivelPuesto = globalDdlFiltroPuesto.value;

    if (validacionFiltrosBusqueda()) {
        doAjax.call(settings = {
            url: 'Servicios/ServicePersonalEmpresa.asmx/ObtenerListaPersonalEmpleado'
        },
        params = {
            IdEmpresa: idEmpresa, centroDeTrabajo: idCentroDeTrabajo, colaborador: Colaborador, idNivelSegmento: idNivelSegmento,
            idNivelArea: idNivelArea, idNivelPuesto: idNivelPuesto
        },
        function success(response) {
            if (response.d != null) {
                if (response.d != "") {
                    populateDataTableNpersonalusuario(JSON.stringify(response));
                } else {
                    $('#tablaPersonalEmpleados').DataTable().clear().draw();
                    document.getElementById("ocultaTabla").style.display = 'none';
                    muestraMensajeGeneralSinBoton("No se encontró información.");
                }
            }
            else {
                muestraMensajeGeneral("Tu usuario aún no cuenta con privilegios asignados, favor de contactar a tu administrador.", document.getElementById("btnGuardar").disabled);
            }
        },
        function complete(response) { },
        showLoading = true);
    }
}
/*-----------------------------------------------------------------
Funcion que obtiene los datos para la modificacion Personal Empresa 
-----------------------------------------------------*/
function ModificacionPersonalEmpresa(idEmpleado) {
    document.getElementById('filtroSegmento').style.display = 'none';
    document.getElementById('filtroArea').style.display = 'none';
    document.getElementById('filtroPuesto').style.display = 'none';
    globalIdEmpleado.value = idEmpleado;
    globalIdEmpresaAnterior.value = doAjax.obtenerIdentificadorEmpresa();
    globalIdCentroDeTrabajoAnterior.value = globalDdlCentroDeTrabajo.value;

    doAjax.call(settings = {
        url: 'Servicios/ServicePersonalEmpresa.asmx/ObtenerPersonalEmpleadoPorId'
    },
    params = { IdEmpleado: idEmpleado },
    function success(response) {
        asignarValoresModificacion(response);
    },
    function complete(response) { },
    showLoading = true);

    document.getElementById('pnlAlta').style.display = 'block';
    document.getElementById("botonesModificacion").style.display = 'block';
    document.getElementById("pnlEstatus").style.display = 'block';
    document.getElementById('pnlConsulta').style.display = 'none';
    document.getElementById("pnlBusqueda").style.display = 'block';
    document.getElementById('pnltableConsulta').style.display = 'none';
    document.getElementById('BusquedaColaborador').style.display = 'none';
    document.getElementById('botonBusqueda').style.display = 'none';
}

function asignarValoresModificacion(data) {
    /*-------------------------------------------------------------------------------------*/
    globalTxtNumeroTrabajador.value = data.d.NoColaborador;
    globalTxtApellidoPaterno.value = data.d.ApellidoPaterno;
    globalTxtApellidoMaterno.value = data.d.ApellidoMaterno;
    globalTxtNombres.value = data.d.Nombres;
    /*Información del trabajador*/
    globalDdlTipoGenero.value = data.d.IdGenero;
    var fechaNacimineto = data.d.FechaNacimiento.replace(/^(\d{4})-(\d{2})-(\d{2})$/g, '$3/$2/$1');
    globalTxtFechaNacimiento.value = fechaNacimineto;
    globalTxtEdad.value = data.d.Edad;
    globalDdlCatEstadoCivil.value = data.d.EstadoCivil.IdCatEstadoCivil;
    globalDdlEscolaridad.value = data.d.Escolaridad.IdCatEscolaridad;
    /*Datos laborales*/
    if (data.d.nivelesAsignados != null && data.d.nivelesAsignados.length > 0) {
        nivelesPredeterminados.forEach(function (descNivelPadre) {
            var nivel = data.d.nivelesAsignados.find(item => item.descripcion.toUpperCase() == descNivelPadre.toUpperCase());

            if (nivel != null && nivel.subNiveles != null
                && nivel.subNiveles.length > 0) {
                var subNivel = nivel.subNiveles[0];
                var descIdenPadre = generarIdentificadorValido(descNivelPadre);
                var elementosDom = document.getElementsByName(descIdenPadre + subNivel.idPadre);

                if (elementosDom != null && elementosDom.length > 0) {
                    elementosDom[0].value = subNivel.idNivel;
                }
            }
        });
    }

    if (data.d.CatNom035List != null && data.d.CatNom035List.length > 0) {
        data.d.CatNom035List.forEach(function (infoValor) {
            var elementosDom = document.getElementsByName(infoValor.idGrupo);

            if (elementosDom.length > 1) {
                $('input[type="radio"][name="' + infoValor.idGrupo + '"]').filter('[value="' + infoValor.clave + '"]').attr('checked', true);
            } else if (elementosDom.length > 0) {
                elementosDom[0].value = infoValor.clave;
            }
        });
    }

    globalDdlEstatus.value = data.d.Estatus;
    globalEstatusAnterior.value = data.d.Estatus;//validar si se validan licencias o no
    /*Datos complementarios*/
    globalTxtFechaAltaEmpresa.value = data.d.FechaAltaEmpresa;
    /**/
    globalDdlTipoEmpleado.value = data.d.TipoColaborador;
    globalTxtLugarNacimiento.value = data.d.LugarNacimiento;
    globalDdlNacionalidad.value = data.d.Nacionalidades.IdCatNacionalidad;
    globalTxtCurp.value = data.d.CURP;
    /*-*/
    globalTxtRfc.value = data.d.RFC;
    globalTxtTelefonoParticular.value = data.d.TelefonoParticular;
    globalTxtTelefonoOficina.value = data.d.TelefonoOficina;
    globalTxtExtensionOficina.value = data.d.ExtOficina;
    /*-*/
    globalDdlReligion.value = data.d.Religion.IdCatReligion;
    globalTxtCedulaProfesional.value = data.d.CedulaProfesional;
    globalTxtCelular.value = data.d.Celular;
    globalTxtEMail.value = data.d.Email;
    /*-------------------------------------------------------------------------------------*/
    globalTxtCalle.value = data.d.Calle;
    globalTxtNumero.value = data.d.Numero;
    globalTxtCodigoPostal.value = data.d.CodigoPostal.CodigoPostal;
    llenaColonias(data.d.CodigoPostal.CodigoPostal, globalColonia.id, globalTxtCodigoPostal.id);
    globalColonia.value = data.d.CodigoPostal.IdColonia;
    /**/
    document.getElementById("lblDelegacion").innerHTML = data.d.CodigoPostal.DescDelegacionMunicipio;
    document.getElementById("lblCiudad").innerHTML = data.d.CodigoPostal.DescCiudad;
    document.getElementById("lblEstado").innerHTML = data.d.CodigoPostal.DescEstado;
    document.getElementById("lblPais").innerHTML = data.d.CodigoPostal.DescPais;
    /**/
    imagen("ImgEmpleado");
    if (data.d.FotografiaStr != "") {
        document.getElementById("ImgEmpleado").src = "data:image/;base64," + data.d.FotografiaStr;
    } else {
        document.getElementById("ImgEmpleado").src = "";
    }
}

function otraConsultaEmpleados() {
    document.getElementById("pnlConsulta").style.display = 'none';
    document.getElementById('botonOtraConsulta').style.display = 'none';

    document.getElementById("pnlBusqueda").style.display = 'block';
    document.getElementById("ocultaTabla").style.display = 'block';
    document.getElementById('BusquedaColaborador').style.display = 'block';
    document.getElementById('filtroSegmento').style.display = 'block';
    document.getElementById('filtroArea').style.display = 'block';
    document.getElementById('filtroPuesto').style.display = 'block';
    document.getElementById('botonBusqueda').style.display = 'block';
    document.getElementById('pnltableConsulta').style.display = 'block';
}

/*-----------------------------------------------------------------
Funcion que cancela la modificacion y regresa ala busqueda 
-----------------------------------------------------*/
function cancelarModificacionEmpleado() {
    document.getElementById("pnlAlta").style.display = 'none';
    document.getElementById("pnlConsulta").style.display = 'none';
    document.getElementById("botonesGuardar").style.display = 'none';
    document.getElementById("botonesModificacion").style.display = 'none';
    document.getElementById('botonOtraConsulta').style.display = 'none';
    document.getElementById("pnlEstatus").style.display = 'none';
    document.getElementById("camposObligatorios").style.display = 'flex';
    
    limpiarFormularioPersonalEmpresa();

    document.getElementById("pnlBusqueda").style.display = 'block';
    document.getElementById("ocultaTabla").style.display = 'block';
    document.getElementById('BusquedaColaborador').style.display = 'block';
    document.getElementById('filtroSegmento').style.display = 'block';
    document.getElementById('filtroArea').style.display = 'block';
    document.getElementById('filtroPuesto').style.display = 'block';
    document.getElementById('botonBusqueda').style.display = 'block';
    document.getElementById('pnltableConsulta').style.display = 'block';

    limpiarFomularioAdjuntar();
}
/**
* Realiza la recuperacion de los valores respaldados antes de aplicar modificaciones
* y si se cancela la modificacion son auto seleccionados.
*/
function revertirFiltrosCancelaModif() {
    var idEmpresaAnterior = globalIdEmpresaAnterior.value;

    if ($('select#' + globalDdlEmpresa.id + ' > option[value="' + idEmpresaAnterior + '"]').length > 0 && globalDdlEmpresa.value != idEmpresaAnterior) {
        globalDdlEmpresa.value = idEmpresaAnterior;
        globalDdlSubEmpresa.value = 0;
        globalDdlSubEmpresa.onchange();

        globalSeleccionarCentroDeTrabajoAnterior = true;
    } else if ($('select#' + globalDdlSubEmpresa.id + ' > option[value="' + idEmpresaAnterior + '"]').length > 0 && globalDdlSubEmpresa.value != idEmpresaAnterior) {
        globalDdlSubEmpresa.value = idEmpresaAnterior;
        globalDdlSubEmpresa.onchange();

        globalSeleccionarCentroDeTrabajoAnterior = true;
    } else {
        globalDdlCentroDeTrabajo.value = globalIdCentroDeTrabajoAnterior.value;
    }
}
/*-----------------------------------------------------------------
Funcion que carga los catalogs de segmentacion en la modificacion 
-------------------------------------------------------------------*/
//function cargaDDL(data) {
//    obtenerCatDivision(data.d.AreadeSalud.IdCatAreaSalud, 'ddlTipodivision');
//    obtenerCatTerritorio(data.d.Division.IdCatDivision, 'ddlTipoterritorio');
//    obtenerCatEstatalBinomio(data.d.Territorio.IdCatTerritorio, 'ddlTipoestatal');
//    obtenerCatRegionPlanta(data.d.EstatalBinomio.IdCatEstatalBinomio, 'ddlTiporegion');
//    funcionGetLugardeTrabajo(data.d.RegionPlanta.IdCatRegionPlanta, 'ddlLugarTrabajo');
//    obtenerCatUnidadNegocio(data.d.LugarDeTrabajo.IdCatLugarTrabajo, 'ddlTipoUdenegocio');

//    document.getElementById("ddlTipoSaludmedica").value = data.d.AreadeSalud.IdCatAreaSalud;
//    document.getElementById("ddlTipodivision").value = data.d.Division.IdCatDivision;
//    document.getElementById("ddlTipoterritorio").value = data.d.Territorio.IdCatTerritorio;
//    document.getElementById("ddlTipoestatal").value = data.d.EstatalBinomio.IdCatEstatalBinomio;
//    document.getElementById("ddlTiporegion").value = data.d.RegionPlanta.IdCatRegionPlanta;
//    document.getElementById("ddlLugarTrabajo").value = data.d.LugarDeTrabajo.IdCatLugarTrabajo;
//    document.getElementById("ddlTipoUdenegocio").value = data.d.UnidadNegocio.IdCatUnidadNegocio;
//    document.getElementById("ddlTipoNivelPuesto").value = data.d.NivelPuesto.IdCatNivelPuesto;
//}
/*----------------------------------------------------
Funcion que obtiene los datos en consulta Personal Empresa 
------------------------------------------------------*/
function consultaPersonalEmpresa(idEmpleado) {
    doAjax.call(settings = {
        url: 'Servicios/ServicePersonalEmpresa.asmx/ObtenerPersonalEmpleadoPorId'
    },
    params = { IdEmpleado: idEmpleado },
    function success(response) {
        asignarValoresConsulta(response);
    },
    function complete(response) { },
    showLoading = true);

    document.getElementById("ocultaTabla").style.display = 'none';
    document.getElementById('pnlAlta').style.display = 'none';
    document.getElementById('pnlConsulta').style.display = 'block';
    document.getElementById("pnlBusqueda").style.display = 'none';
    document.getElementById('botonOtraConsulta').style.display = 'block';
    document.getElementById("camposObligatorios").style.display = 'none';
}

function asignarValoresConsulta(data) {
    document.getElementById("lblEmpresa").innerHTML = (globalDdlEmpresa.value > 0 ? $("#" + globalDdlEmpresa.id + " option:selected").text() : '');
    document.getElementById("lblSubEmpresa").innerHTML = (globalDdlSubEmpresa.value > 0 ? $("#" + globalDdlSubEmpresa.id + " option:selected").text() : '');
    document.getElementById("lblCentroDeTrabajo").innerHTML = (globalDdlCentroDeTrabajo.value > 0 ? $("#" + globalDdlCentroDeTrabajo.id + " option:selected").text() : '');
    /*-------------------------------------------------------------------------------------*/
    document.getElementById("lblNumeroTrabajador").innerHTML = data.d.NoColaborador;
    document.getElementById("lblApellidoPaterno").innerHTML = data.d.ApellidoPaterno;
    document.getElementById("lblApellidoMaterno").innerHTML = data.d.ApellidoMaterno;
    document.getElementById("lblNombres").innerHTML = data.d.Nombres;
    /*Información del trabajador*/
    document.getElementById("lblTipoGenero").innerHTML = (data.d.IdGenero > 0 ? data.d.DescGenero : '');
    var fechaNacimineto = data.d.FechaNacimiento.replace(/^(\d{4})-(\d{2})-(\d{2})$/g, '$3/$2/$1');
    document.getElementById("lblFechaNacimiento").innerHTML = fechaNacimineto;
    document.getElementById("lblEdad").innerHTML = data.d.Edad;
    document.getElementById("lblCatEstadoCivil").innerHTML = (data.d.EstadoCivil.IdCatEstadoCivil > 0 ? data.d.EstadoCivil.DescCatEstadoCivil : '');
    document.getElementById("lblEscolaridad").innerHTML = (data.d.Escolaridad.IdCatEscolaridad > 0 ? data.d.Escolaridad.DescCatEscolaridad : '');
    /*Datos laborales*/
    if (data.d.nivelesAsignados != null && data.d.nivelesAsignados.length > 0) {
        nivelesPredeterminados.forEach(function (descNivelPadre) {
            var nivel = data.d.nivelesAsignados.find(item => item.descripcion.toUpperCase() == descNivelPadre.toUpperCase());

            if (nivel != null && nivel.subNiveles != null
                && nivel.subNiveles.length > 0) {
                var subNivel = nivel.subNiveles[0];
                var descIdenPadre = generarIdentificadorValido(descNivelPadre);
                var elementosDom = document.getElementById("lbl" + descIdenPadre);

                if (elementosDom != null) {
                    elementosDom.innerHTML = subNivel.descripcion;
                }
            }
        });
    }

    var i = 0;
    data.d.CatNom035List.forEach(function (infoValor) {
        if (infoValor.idGrupo == 23) {
            document.getElementById("lblNom035TipoPuesto").innerHTML = infoValor.valor;
        } else if (infoValor.idGrupo == 2) {
            document.getElementById("lblNom035TipoContratacion").innerHTML = infoValor.valor;
        } else if (infoValor.idGrupo == 3) {
            document.getElementById("lblNom035TipoPersonal").innerHTML = infoValor.valor;
        } else if (infoValor.idGrupo == 4) {
            document.getElementById("lblNom035TipoJornadaTrabajo").innerHTML = infoValor.valor;
        } else if (infoValor.idGrupo == 5) {
            document.getElementById("lblNom035RotacionTurnos").innerHTML = infoValor.valor;
        } else if (infoValor.idGrupo == 6) {
            document.getElementById("lblNom035TiempoPuestoActual").innerHTML = infoValor.valor;
        } else if (infoValor.idGrupo == 7) {
            document.getElementById("lblNom035ExperienciaLaboral").innerHTML = infoValor.valor;
        }

        i++;
    });

    document.getElementById("lblEstatus").innerHTML = data.d.DescEstatus;
    /*Datos complementarios*/
    document.getElementById("lblFechaAltaEmpresa").innerHTML = data.d.FechaAltaEmpresa;
    /**/
    var tipoEmpleado = $('select[id="' + globalDdlTipoEmpleado.id + '"] > option[value="' + data.d.TipoColaborador + '"]').text();
    document.getElementById("lblTipoEmpleado").innerHTML = tipoEmpleado;
    document.getElementById("lblLugarNacimiento").innerHTML = data.d.LugarNacimiento;
    document.getElementById("lblNacionalidad").innerHTML = (data.d.Nacionalidades.IdCatNacionalidad > 0 ? data.d.Nacionalidades.DescCatNacionalidad : '');
    document.getElementById("lblCurp").innerHTML = data.d.CURP;
    /*-*/
    document.getElementById("lblRfc").innerHTML = data.d.RFC;
    document.getElementById("lblTelefonoParticular").innerHTML = data.d.TelefonoParticular;
    document.getElementById("lblTelefonoOficina").innerHTML = data.d.TelefonoOficina;
    document.getElementById("lblExtensionOficina").innerHTML = data.d.ExtOficina;
    /*-*/
    document.getElementById("lblReligion").innerHTML = (data.d.Religion.IdCatReligion > 0 ? data.d.Religion.DescCatReligion : '');
    document.getElementById("lblCedulaProfesional").innerHTML = data.d.CedulaProfesional;
    document.getElementById("lblCelular").innerHTML = data.d.Celular;
    document.getElementById("lblEMail").innerHTML = data.d.Email;
    /*-------------------------------------------------------------------------------------*/
    document.getElementById("lblCalle").innerHTML = data.d.Calle;
    document.getElementById("lblNumero").innerHTML = data.d.Numero;
    document.getElementById("lblCodigoPostal").innerHTML = data.d.CodigoPostal.CodigoPostal;
    document.getElementById("lblColonia").innerHTML = data.d.CodigoPostal.DescColonia;
    /**/
    document.getElementById("lblDelegacionConsulta").innerHTML = data.d.CodigoPostal.DescDelegacionMunicipio;
    document.getElementById("lblCiudadConsulta").innerHTML = data.d.CodigoPostal.DescCiudad;
    document.getElementById("lblEstadoConsulta").innerHTML = data.d.CodigoPostal.DescEstado;
    document.getElementById("lblPaisConsulta").innerHTML = data.d.CodigoPostal.DescPais;
    /**/
    imagen("ImgEmpleadoConsulta");

    if (data.d.FotografiaStr != "") {
        document.getElementById("ImgEmpleadoConsulta").src = "data:image/;base64," + data.d.FotografiaStr;
    } else {
        document.getElementById("ImgEmpleadoConsulta").src = "AppTema/imagenes/imgSocios/img-no-user.jpg";
    }
}

/*----------------------------------------------------
Funcion que borra a el empleado
------------------------------------------------------*/
function borrarEmplepadoLogica() {
    doAjax.call(settings = {
        url: 'Servicios/ServicePersonalEmpresa.asmx/BajaLogicaPersonalEmpleado'
    },
    params = { IdEmpleado: IdEmpleado },
    function success(response) {
        document.getElementById("mensajeBorrarEmpleado").style.display = 'none';
        document.getElementById("mensajeAccion").style.display = 'block';
    },
    function complete(response) { },
    showLoading = true);
}
var idEmpresa;
var IdEmpleado;
/*----------------------------------------------------------------------------
Funcion que muestra el mensaje de si estoy seguro para borrar un empleado  
-----------------------------------------------------------------------------*/
function borrarEmpleado(idEmpleado) {
    IdEmpleado = idEmpleado;
    document.getElementById("mensajeBorrarEmpleado").style.display = "block";
}
/*----------------------------------------------------------------------------
Funcion que oculta el mensaje de si estoy seguro para borrar un empleado  
-----------------------------------------------------------------------------*/
function cancelarBorrarEmpleado() {
    document.getElementById("mensajeBorrarEmpleado").style.display = "none";
}
/*----------------------------------------------------------------------------
Funcion que muestra el mensaje de borrado exitosamente al empleado 
-----------------------------------------------------------------------------*/
function aceptarBorrarEmpleado() {
    document.getElementById("mensajeAccion").style.display = 'none';
    document.getElementById("mensajeError").style.display = 'none';
}

//function CambiaEmpleado() {
//    var ddlEmpresa = document.getElementById("ddlEmpresa").value;
//    var ddlTipoColaborador = document.getElementById("ddlTipoColaborador").value;
//    if (ddlTipoColaborador != "") {
//        if (ddlTipoColaborador == 2) {
//            $.ajax({
//                type: 'POST',
//                contentType: 'application/json;charset=utf-8',
//                beforeSend: function (xhr) {
//                    xhr.setRequestHeader("Authorization", "Basic");
//                },
//                url: 'Servicios/ServicePersonalEmpresa.asmx/ObtenerConsecutivoPersonalEmpleado',
//                dataType: 'json',
//                data: JSON.stringify({
//                    IdEmpresa: ddlEmpresa, IdTipoEmpleado: ddlTipoColaborador
//                }),
//                success: function (data) {
//                    document.getElementById("txtNumeroTrabajador").value = "CANDIDATO-" + data.d;
//                    document.getElementById("txtEMail").value = "candidato@kof.com.mx";
//                    document.getElementById("mensajeAccion").style.display = 'none';
//                    document.getElementById("txtNumeroTrabajador").Enabled = false;
//                    document.getElementById("txtNumeroTrabajador").Enabled = false;
//                },
//                error: function (err) {
//                    muestraMensajeGeneral(globalErrorMessage, document.getElementById("btnGuardar").disabled = true);
//                }
//            });
//        }
//        else {
//            document.getElementById("txtNumeroTrabajador").value = "";
//            document.getElementById("txtEMail").value = "";
//            document.getElementById("txtNumeroTrabajador").Enabled = true;
//            document.getElementById("txtEMail").Enabled = true;
//        }
//    }
//}
/*-----------------------------------------
Funcion que valida la fecha de nacimiento
-------------------------------------------*/
function validaFechaNacimiento() {
    var respuesta = false;
    var fechaNacimiento = document.getElementById("txtFechaNacimiento").value;
    var splitFecha = fechaNacimiento.split('/');
    fecha = new Date();
    años = fecha.getFullYear();//obtengo el año actual 

    var txtfecha = splitFecha[2];
    result = años - txtfecha;
    if (result < 18) {
        muestraMensajeGeneral("La fecha seleccionada debe ser igual o mayor a 18 años.", document.getElementById("btnGuardar").disabled);
        document.getElementById("txtEdad").value = "";
        document.getElementById("txtFechaNacimiento").value = "";
    } else if (result > 100) {
        muestraMensajeGeneral("La fecha seleccionada debe ser igual o menor a 100 años.", document.getElementById("btnGuardar").disabled);
        document.getElementById("txtEdad").value = "";
        document.getElementById("txtFechaNacimiento").value = "";
    } else {
        respuesta = true;
    }

    return respuesta;
}



/*----------------------------------------------------------------------------
Funcion que muestra u oculta el div de datos complementarios
-----------------------------------------------------------------------------*/
function muestraMasInformacion(idLblAcceso, idDivOculto) {
    var lblMasInformacion = document.getElementById(idLblAcceso);
    if (lblMasInformacion.textContent.includes('Ampliar')) {
        document.getElementById(idDivOculto).style.display = 'block';
        lblMasInformacion.innerHTML = "- Minimizar información";
    } else {
        document.getElementById(idDivOculto).style.display = 'none';
        lblMasInformacion.innerHTML = "+ Ampliar información";
    }
}


/* **************************************************************************************************** */
/* **************************************************************************************************** */

/**
* Genera el objeto con la informacion del empleado basado en
* la estructura de la entidad de empleado.
*/
function generarObjetoEmpleadoCargaIndividual() {
    var DdlCatNivel = 0;
    var ddlLugarTrabajo = 1;
    var ddlServicioMedico = 0;
    var txtDescServiciomedico = '';
    var ddlTipoSaludmedica = 1;
    var ddlTipodivision = 1;
    var ddlTipoterritorio = 1;
    var ddlTipoestatal = 1;
    var ddlTiporegion = 1;
    var ddlTipoUdenegocio = 1;
    var ddlTipoNivelPuesto = 1;

    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();
    var idEmpleado = globalIdEmpleado.value;
    var tipoGenero = globalDdlTipoGenero.value;
    var catEstadoCivil = globalDdlCatEstadoCivil.value;
    var escolaridad = globalDdlEscolaridad.value;
    var catNom035List = getDdlFieldsValues();
    var estatus = globalDdlEstatus.value;
    var tipoEmpleado = globalDdlTipoEmpleado.value;
    var fotografia = byteImagen(ImgEmpleado, "ImgEmpleado");

    if (tipoGenero == null || tipoGenero.trim() == '') {
        tipoGenero = 0;
    }

    if (catEstadoCivil == null || catEstadoCivil.trim() == '') {
        catEstadoCivil = 0;
    }

    if (escolaridad == null || escolaridad.trim() == '') {
        escolaridad = 0;
    }

    if (estatus == null || estatus.trim() == '') {
        estatus = 1;
    }

    if (tipoEmpleado == null || tipoEmpleado.trim() == '') {
        tipoEmpleado = 1;
    }

    if (fotografia == undefined) {
        fotografia = '';
    }

    return {
        Empresa: {
            IdEmpresa: parseInt(idEmpresa)
        },
        NoColaborador: globalTxtNumeroTrabajador.value.trim(),
        ApellidoPaterno: globalTxtApellidoPaterno.value.trim(),
        ApellidoMaterno: globalTxtApellidoMaterno.value.trim(),
        Nombres: globalTxtNombres.value.trim(),
        IdGenero: parseInt(tipoGenero),
        FechaNacimiento: globalTxtFechaNacimiento.value.trim(),
        Edad: parseInt(globalTxtEdad.value),
        CURP: globalTxtCurp.value.trim(),
        RFC: globalTxtRfc.value.trim(),
        EstadoCivil: {
            IdCatEstadoCivil: parseInt(catEstadoCivil)
        },
        LugarNacimiento: globalTxtLugarNacimiento.value.trim(),
        Nacionalidades: {
            IdCatNacionalidad: parseInt(globalDdlNacionalidad.value)
        },
        Escolaridad: {
            IdCatEscolaridad: parseInt(escolaridad)
        },
        Religion: {
            IdCatReligion: parseInt(globalDdlReligion.value)
        },
        Calle: globalTxtCalle.value.trim(),
        Numero: globalTxtNumero.value.trim(),
        CodigoPostal: {
            CodigoPostal: globalTxtCodigoPostal.value.trim(),
            IdColonia: globalColonia.value
        },
        TelefonoParticular: globalTxtTelefonoParticular.value.trim(),
        TelefonoOficina: globalTxtTelefonoOficina.value.trim(),
        ExtOficina: globalTxtExtensionOficina.value.trim(),
        Celular: globalTxtCelular.value.trim(),
        Email: globalTxtEMail.value.trim(),
        FechaAltaEmpresa: globalTxtFechaAltaEmpresa.value.trim(),
        FechaAltaPrograma: globalTxtFechaAltaEmpresa.value.trim(),
        TipoColaborador: parseInt(tipoEmpleado),
        NivelEmpresa: {
            IdCatNivel: parseInt(DdlCatNivel),
        },
        LugarDeTrabajo: {
            IdCatLugarTrabajo: parseInt(ddlLugarTrabajo),
        },
        IdServicioMedico: ddlServicioMedico,
        DescServiciomedico: txtDescServiciomedico.trim(),
        CedulaProfesional: globalTxtCedulaProfesional.value.trim(),
        FotografiaString: fotografia,
        Estatus: parseInt(estatus),
        AreadeSalud: {
            IdCatAreaSalud: parseInt(ddlTipoSaludmedica),
        },
        Division: {
            IdCatDivision: parseInt(ddlTipodivision),
        },
        Territorio: {
            IdCatTerritorio: parseInt(ddlTipoterritorio),
        },
        EstatalBinomio: {
            IdCatEstatalBinomio: parseInt(ddlTipoestatal),
        },
        RegionPlanta: {
            IdCatRegionPlanta: parseInt(ddlTiporegion),
        },
        UnidadNegocio: {
            IdCatUnidadNegocio: parseInt(ddlTipoUdenegocio),
        },
        NivelPuesto: {
            IdCatNivelPuesto: parseInt(ddlTipoNivelPuesto),
        },
        IdEmpleado: idEmpleado,
        CatNom035List: catNom035List,
        EntCentroDeTrabajoList: [
            {
                idCentroDeTrabajo: parseInt(globalDdlCentroDeTrabajo.value)
            },
            {
                idCentroDeTrabajo: parseInt(globalIdCentroDeTrabajoAnterior.value)
            }
        ],
        nivelesAsignados: generarObjetoNivelesAsignados()
    }
}

/**
* Realiza el limpiados de los campos de filtro y auto carga los requeridos.
*/
function limpiarFiltrosBusqueda() {
    globalDdlEmpresa.value = 0;
    globalDdlEmpresa.onchange();
    globalDdlCentroDeTrabajo.onchange();
}

/**
* Valida que lo campos de filtro que son obligatirios cuenten con informacion.
*/
function validacionFiltrosBusqueda() {
    var respuesta = false;

    var idEmpresa = doAjax.obtenerIdentificadorEmpresa();

    if (idEmpresa == 0) {
        muestraMensajeGeneral("Es necesario seleccionar una empresa.", document.getElementById("btnGuardar").disabled = true);
    } else if (globalDdlCentroDeTrabajo.value == 0) {
        muestraMensajeGeneral("Es necesario seleccionar un centro de trabajo.", document.getElementById("btnGuardar").disabled = true);
    } else {
        respuesta = true;
    }

    return respuesta;
}

/** Conjunto de niveles predeterminados. */
var nivelesPredeterminados = ['Segmento', 'Área', 'Puesto'];

/**
* Carga los niveles por centro de trabajo.
*/
function cargarNivelesOrganizacionales(idCentroDeTrabajo) {
    if (idCentroDeTrabajo > 0) {
        doAjax.call(settings = {
            url: 'Servicios/ServiceCentroDeTrabajo.asmx/obtenerNivelesOrganizacionales'
        },
        params = { idAccion: 4, idCentroDeTrabajo: idCentroDeTrabajo },
        function success(response) {
            nivelesPredeterminados.forEach(function (descNivelPadre) {
                var descIdenPadre = generarIdentificadorValido(descNivelPadre);
                var elementoFiltroDom = document.getElementById("ddlFiltro" + descIdenPadre);
                var elementoDom = document.getElementById("ddl" + descIdenPadre);

                if (elementoFiltroDom != null && elementoFiltroDom.length > 0) {
                    limpiarCombos(elementoFiltroDom.id);
                }

                limpiarCombos(elementoDom.id);
                elementoDom.removeAttribute("name");

                if (response != null && response.d != null && response.d.length > 0) {
                    var nivelPadre = response.d.find(item => item.descripcion.toUpperCase() == descNivelPadre.toUpperCase());

                    agregarIdenNivelPadre(nivelPadre);

                    if (nivelPadre != null) {
                        elementoDom.setAttribute("name", descIdenPadre + nivelPadre.idNivel);

                        var i = 0;
                        nivelPadre.subNiveles.forEach(function (subNivel) {
                            i++;

                            if (elementoFiltroDom != null && elementoFiltroDom.length > 0) {
                                elementoFiltroDom.options[i] = new Option(subNivel.descripcion, subNivel.idNivel);
                            }

                            elementoDom.options[i] = new Option(subNivel.descripcion, subNivel.idNivel);
                        });
                    }
                }
            });
        },
        function complete(response) { },
        showLoading = true);
    } else {
        nivelesPredeterminados.forEach(function (descNivelPadre) {
            var descIdenPadre = generarIdentificadorValido(descNivelPadre);
            var elementoFiltroDom = document.getElementById("ddlFiltro" + descIdenPadre);
            var elementoDom = document.getElementById("ddl" + descIdenPadre);

            if (elementoFiltroDom != null && elementoFiltroDom.length > 0) {
                limpiarCombos(elementoFiltroDom.id);
            }

            limpiarCombos(elementoDom.id);
            elementoDom.removeAttribute("name");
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
* Genera con base a la informacion de los niveles predeterminados
* el conjunto de objetos con los datos de los niveles asignados.
*/
function generarObjetoNivelesAsignados() {
    var nivelesAsignados = [];

    nivelesPredeterminados.forEach(function (descNivelPadre) {
        descNivelPadre = generarIdentificadorValido(descNivelPadre);

        $campoIdenNivelPadre = $('#ddlIden' + descNivelPadre);
        $campoNivelPadre = $('#ddl' + descNivelPadre);

        var nivelAsignado = {
            'idNivel': $campoNivelPadre.val(),
            'idPadre': $campoIdenNivelPadre.val(),
        }

        nivelesAsignados.push(nivelAsignado);
    });

    return nivelesAsignados;
}

function obtenerDireccionPersonalEmpresa() {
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

function fn_limpiaCamposCP(txtCp) {
    if (txtCp.value.length == 0) {
        document.getElementById("lblDelegacion").innerHTML = "";
        document.getElementById("lblCiudad").innerHTML = "";
        document.getElementById("lblEstado").innerHTML = "";
        document.getElementById("lblPais").innerHTML = "";
    }
}

function controlarCargaDeArchivos(tipoDoc) {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    var extensionesPermitidas = '.jpg|.jpeg|.png|.gif';
    var tamanioMaximo = 2097152;
    var identificador = '';

    switch (tipoDoc) {
        case 1: //
            identificador = 'fotografia';
            controlarModalArchivos.cargarModal({
                identificador: identificador,
                titulo: 'Fotografía',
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
                                globalImgEmpleado.src = reader.result;
                            }
                            reader.readAsDataURL(archivo);
                        } else if (archivoAnteriorEliminado.value == -1) {
                            globalbtnImagen.value = '';
                            globalbtnImagen.src = '';
                            globalLblImagen.innerHTML = '';
                            globalImgEmpleado.src = '';
                        }
                    },
                    archivosCargados: function (archivoAnteriorNombre, archivoAnteriorEliminado, archivos) {
                        if (archivoAnteriorEliminado.value == 0 && archivos.files.length <= 0 &&
                            modulo == 'Modificaciones' && globalImgEmpleado.src.length > 0 &&
                            globalImgEmpleado.src.indexOf('data:image/') > -1) {

                            var base64 = globalImgEmpleado.src.split(",")[1];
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
    globalImgEmpleado.src = '';
    controlarModalArchivos.reiniciarContenedorModales();
}

/**
* Objeto con funciones onchage por campo.
*/
var cargaIndividualOnChange = {
    empresa: function () {
        doAjax.filtroSubempresa();

        globalTxtBuscarColaborador.value = '';
        limpiarCombos(globalDdlFiltroSegmento.id);
        limpiarCombos(globalDdlFiltroArea.id);
        limpiarCombos(globalDdlFiltroPuesto.id);

        document.getElementById("ocultaTabla").style.display = 'none';
    },
    subempresa: function () {
        doAjax.filtoCentroDeTrabajo({ idEmpresa: doAjax.obtenerIdentificadorEmpresa() }, function () {
            if (globalSeleccionarCentroDeTrabajoAnterior) {
                globalDdlCentroDeTrabajo.value = globalIdCentroDeTrabajoAnterior.value;
                globalDdlCentroDeTrabajo.onchange();
            }
        });

        globalTxtBuscarColaborador.value = '';
        limpiarCombos(globalDdlFiltroSegmento.id);
        limpiarCombos(globalDdlFiltroArea.id);
        limpiarCombos(globalDdlFiltroPuesto.id);

        document.getElementById("ocultaTabla").style.display = 'none';
    },
    centroDeTrabajo: function () {
        cargarNivelesOrganizacionales(globalDdlCentroDeTrabajo.value);

        globalTxtBuscarColaborador.value = '';

        document.getElementById("ocultaTabla").style.display = 'none';
    }
}