/* ---------------------------------------
Funcion que valida session tenga datos
-----------------------------------------*/
function validaSesionColaboradorConsultaNutricional() {
    $.ajax({
        async: false,
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/MasterService.asmx/validaSesionActivaColaborador',
        dataType: 'json',
        data: JSON.stringify({}),
        success: function (data) {
            if (data.d == null) {
                document.getElementById("esNulo").value = "nulo";
                document.getElementById("consultaImage").style.display = 'block';
                document.getElementById("pnlAlta").style.display = 'none';
                document.getElementById("botonesAlta").style.display = 'none';
            } else if (data.d != null && document.getElementById("pnlBusqueda").style.display == "none") {
                document.getElementById("pnlAlta").style.display = 'block';
                document.getElementById("botonesAlta").style.display = 'block';
                validaSessionColaborador();
            } else if (data.d != null && document.getElementById("pnlBusqueda").style.display == "block") {
                document.getElementById("pnlAlta").style.display = 'none';
                document.getElementById("botonesAlta").style.display = 'none';
                document.getElementById("pnlBusqueda").style.display == "block"
            }
        },
        error: function (err) {
        }
    });
}
/*-----------------------------------------------------------------
Funcion que valida que se cargue un colaborador en el buscador 
----------------------------------------------------------------------*/
function validaSessionColaborador() {
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/MasterService.asmx/ValidaSession',
        dataType: 'json',
        data: JSON.stringify({}),
        success: function (data) {
            if (data.d == null) {
                document.getElementById("ocultaTabla").style.display = 'none';
                document.getElementById("pnlBusqueda").style.display = 'none';
                document.getElementById("pnlAlta").style.display = 'none';
                document.getElementById("botonesAlta").style.display = 'none';
                document.getElementById("consultaImage").style.display = 'block';
            } else {
                document.getElementById("txtEdad").value = data.d;
                document.getElementById("pnlAlta").style.display = 'block';
                document.getElementById("botonesAlta").style.display = 'block';
            }
        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled = true);
        }
    });
}
/*--------------------------------------------------
Fucion que obtiene l a fehca de servidor  
----------------------------------------------------*/
function fecha() {
    fecha = new Date();
    //Año
    y = fecha.getFullYear();
    //Mes
    m = fecha.getMonth() + 1;
    //Día
    d = fecha.getDate();
    //Lo ordenas a gusto.
    document.getElementById("txtFechaRealizacion").value = d + "/" + m + "/" + y;
}
/*-----------------------------------
Funcion Calcula el imc de un persona 
------------------------------------*/
function calcularIMC() {
    var IMC = 0.00;
    var codificacion
    var talla = document.getElementById('txtEstatura').value;
    var peso = document.getElementById('txtPesoActual').value;
    if (peso != "" && talla != "") {
        var nuevaTalla = (parseFloat(talla) * parseFloat(talla));
        IMC = (parseFloat(peso) / nuevaTalla).toFixed(2);
        document.getElementById('txtIMC').value = IMC;
    } else {
        document.getElementById('txtIMC').value = "";
    }
}
/*------------------------------------------------------------------------------
 Funcion que calcula el peso maximo ,peso minimo y el peso idel de una persona 
--------------------------------------------------------------------------------*/
function calcularPesos() {
    var talla = document.getElementById('txtEstatura').value;
    var pesoMaximo = 0.00;
    var pesoManimo = 0.00;
    var pesoideal = 0.00;
    var estaturaFormula = parseFloat(talla * talla);
    if (talla != "") {
        pesoideal = parseFloat(estaturaFormula * 21.5).toFixed(2);
        pesoManimo = parseFloat(estaturaFormula * 18.5).toFixed(2);
        pesoMaximo = parseFloat(estaturaFormula * 24.9).toFixed(2);
        document.getElementById('txtPesoMaximo').value = pesoMaximo;
        document.getElementById('txtPesoMinimo').value = pesoManimo;
        document.getElementById('txtPesoIdeal').value = pesoideal;
    } else {
        document.getElementById('txtPesoMaximo').value = "";
        document.getElementById('txtPesoMinimo').value = "";
        document.getElementById('txtPesoIdeal').value = "";
    }
}
/*---------------------------------------------------------------
 Funcion vque calcula Indeces de cadera y cintura de una persona 
----------------------------------------------------------------*/
function calcularCadera() {
    var indices = 0.00;
    var cadera = document.getElementById('txtCadera').value;
    var cintura = document.getElementById('txtCintura').value;
    if (cadera != "" && cintura != "") {
        indices = parseFloat(cintura / cadera).toFixed(2);
        document.getElementById('txtIndice').value = indices;
    } else {
        document.getElementById('txtIndice').value = "";
    }
}
/*-----------------------------------------------------------
Funcion que valida la fecha de una sola consulta nutricional 
------------------------------------------------------------*/
function validarFecha() {
    var FechaConsulta = document.getElementById("txtFechaRealizacion").value;
    $(document).ready(function () {
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceConsultaNutricional.asmx/ValidarFecha',
            dataType: 'json',
            data: JSON.stringify({}),
            success: function (data) {
                if (data.d.FechaStr == FechaConsulta) {
                    muestraMensajeGeneral("El colaborador seleccionado ya cuenta con una consulta del día de hoy.", btnGuardar);
                    limpiarFormularioConsultaNutricional();
                } else {
                    guardarConsultaNutricional();
                }
            },
            error: function (err) {
                muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", btnGuardar);
            }
        });
    });
}
/*---------------------------------------------------
Funcion que limpia  los campos en consultanutricional 
--------------------------------------------------------*/
function limpiarFormularioConsultaNutricional() {
    document.getElementById("txtPesoAnterior").value = "";
    document.getElementById("txtEstatura").value = "";
    document.getElementById("txtIMC").value = "";
    document.getElementById("txtPesoActual").value = "";
    document.getElementById("txtPesoMeta").value = "";
    document.getElementById("txtPesoMaximo").value = "";
    document.getElementById("txtPesoMinimo").value = "";
    document.getElementById("txtPesoIdeal").value = "";
    document.getElementById("txtGrasaPor").value = "";
    document.getElementById("txtGrasakg").value = "";
    document.getElementById("txtGrasaViceral").value = "";
    document.getElementById("txtMusculoPor").value = "";
    document.getElementById("txtMusculokg").value = "";
    document.getElementById("txtCintura").value = "";
    document.getElementById("txtCadera").value = "";
    document.getElementById("txtIndice").value = "";
    document.getElementById("txtMetasObs").value = "";
    document.getElementById("txtPliegueSub").value = "";
    document.getElementById("txtPliegueTri").value = "";
    document.getElementById("txtPliegueBi").value = "";
    document.getElementById("txtPliegueSup").value = "";
    document.getElementById("txtMetabolismo").value = "";
    document.getElementById("txtObservacionesPlicometria").value = "";
}
/*---------------------------------------
Funcion que guarda Consulta Nutricional 
-----------------------------------------*/
function guardarConsultaNutricional() {
    var txtFechaRealizacion = document.getElementById("txtFechaRealizacion").value;
    var edad = document.getElementById("txtEdad").value;
    var txtEstatura = document.getElementById("txtEstatura").value;
    var txtPesoAnterior = document.getElementById("txtPesoAnterior").value;
    var txtIMC = document.getElementById("txtIMC").value;
    var txtPesoActual = document.getElementById("txtPesoActual").value;
    var txtPesoMeta = document.getElementById("txtPesoMeta").value;
    var txtPesoMaximo = document.getElementById("txtPesoMaximo").value;
    var txtPesoMinimo = document.getElementById("txtPesoMinimo").value;
    var txtPesoIdeal = document.getElementById("txtPesoIdeal").value;
    var txtGrasaPor = document.getElementById("txtGrasaPor").value;
    var txtGrasakg = document.getElementById("txtGrasakg").value;
    var txtGrasaViceral = document.getElementById("txtGrasaViceral").value;
    var txtMusculoPor = document.getElementById("txtMusculoPor").value;
    var txtMusculokg = document.getElementById("txtMusculokg").value;
    var txtCintura = document.getElementById("txtCintura").value;
    var txtCadera = document.getElementById("txtCadera").value;
    var txtIndice = document.getElementById("txtIndice").value;
    var txtMetasObs = document.getElementById("txtMetasObs").value;
    // EntPlicometria 
    var txtPliegueSub = document.getElementById("txtPliegueSub").value;
    var txtPliegueTri = document.getElementById("txtPliegueTri").value;
    var txtPliegueBi = document.getElementById("txtPliegueBi").value;
    var txtPliegueSup = document.getElementById("txtPliegueSup").value;
    var txtMetabolismo = document.getElementById("txtMetabolismo").value;
    var txtObservacionesPlicometria = document.getElementById("txtObservacionesPlicometria").value;
    var txtFechaRealizacion = document.getElementById("txtFechaRealizacion").value;
    var parametros = [];
    var btGuardar = document.getElementById("btnGuardar").disabled;
    btGuardar = true;
    if (txtFechaRealizacion == "") {
        muestraMensajeGeneral("El campo fecha es obligatorio.", btGuardar);
    } else if (txtEstatura == "") {
        muestraMensajeGeneral("El campo estatura es obligatorio.", btGuardar);
    } else if (txtPesoActual == "") {
        muestraMensajeGeneral("El campo peso actual es obligatorio.", btGuardar);
    } else if (txtPesoMeta == "") {
        muestraMensajeGeneral("El campo peso meta es obligatorio.", btGuardar);
    } else if (edad == "") {
        muestraMensajeColaborador();
    } else {
        if (txtEstatura == "") txtEstatura = 0;
        if (txtPesoAnterior == "") txtPesoAnterior = 0;
        if (txtIMC == "") txtIMC = 0;
        if (txtPesoActual == "") txtPesoActual = 0;
        if (txtPesoMeta == "") txtPesoMeta = 0;
        if (txtPesoMaximo == "") txtPesoMaximo = 0;
        if (txtPesoMinimo == "") txtPesoMinimo = 0;
        if (txtPesoIdeal == "") txtPesoIdeal = 0;
        if (txtGrasaPor == "") txtGrasaPor = 0;
        if (txtGrasakg == "") txtGrasakg = 0;
        if (txtGrasaViceral == "") txtGrasaViceral = 0;
        if (txtMusculoPor == "") txtMusculoPor = 0;
        if (txtMusculokg == "") txtMusculokg = 0;
        if (txtCintura == "") txtCintura = 0;
        if (txtCadera == "") txtCadera = 0;
        if (txtIndice == "") txtIndice = 0;
        if (txtMetasObs == "") txtMetasObs = 0;
        if (txtPliegueSub == "") txtPliegueSub = 0;
        if (txtPliegueTri == "") txtPliegueTri = 0;
        if (txtPliegueBi == "") txtPliegueBi = 0;
        if (txtPliegueSup == "") txtPliegueSup = 0;
        if (txtMetabolismo == "") txtMetabolismo = 0;
        if (txtObservacionesPlicometria == "") txtObservacionesPlicometria = 0;
        //Parametros enviados 
        parametros[0] = txtFechaRealizacion.trim();
        parametros[1] = txtEstatura.trim();
        parametros[2] = txtPesoAnterior;
        parametros[3] = txtIMC.trim();
        parametros[4] = txtPesoActual.trim();
        parametros[5] = txtPesoMeta.trim();
        parametros[6] = txtPesoMaximo;
        parametros[7] = txtPesoMinimo;
        parametros[8] = txtPesoIdeal;
        parametros[9] = txtGrasaPor;
        parametros[10] = txtGrasakg;
        parametros[11] = txtGrasaViceral;
        parametros[12] = txtMusculoPor;
        parametros[13] = txtMusculokg;
        parametros[14] = txtCintura;
        parametros[15] = txtCadera;
        parametros[16] = txtIndice;
        parametros[17] = txtMetasObs;
        parametros[18] = txtPliegueSub;
        parametros[19] = txtPliegueTri;
        parametros[20] = txtPliegueBi;
        parametros[21] = txtPliegueSup;
        parametros[22] = txtMetabolismo;
        parametros[23] = txtObservacionesPlicometria;
        parametros[24] = txtFechaRealizacion;
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceConsultaNutricional.asmx/GuardarConsultaNutricional',
            dataType: 'json',
            data: JSON.stringify({ parametros: parametros }),
            success: function (data) {
                if (data.d == 04) {
                    muestraMensajeGeneral("El colaborador seleccionado ya cuenta con una consulta del día de hoy.", btGuardar);
                } else if (data.d > 0) {
                    muestraMensajeGeneral("Registro agregado satisfactoriamente.", btGuardar);
                    limpiarFormularioConsultaNutricional();
                }
            },
            error: function (err) {
                muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", btGuardar);
            }
        });
    }
}
/*-------------------------------------------------------------------------------
Funcion que obtiene los datos de para llenar la tabla de consulta y modificacion 
--------------------------------------------------------------------------------*/
function consultarConsultaNutricional() {
    $(document).ready(function () {
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceConsultaNutricional.asmx/ConsultarConsultaNutricional',
            dataType: 'json',
            data: JSON.stringify({}),
            success: function (data) {
                if (data.d != "") {
                    populateDataTableN(JSON.stringify(data));
                    document.getElementById("ocultaTabla").style.display = 'block';
                    document.getElementById("pnlBusqueda").style.display = 'block';
                    document.getElementById("pnlAlta").style.display = 'none';
                    document.getElementById("botonesAlta").style.display = 'none';
                    document.getElementById("consultaImage").style.display = 'none';
                    document.getElementById("InformacionImage").style.display = 'none';
                } else {
                    document.getElementById("ocultaTabla").style.display = 'none';
                    document.getElementById("pnlBusqueda").style.display = 'none';
                    document.getElementById("pnlAlta").style.display = 'none';
                    document.getElementById("botonesAlta").style.display = 'none';
                    document.getElementById("consultaImage").style.display = 'none';
                    document.getElementById("InformacionImage").style.display = 'block';
                }
            },
            error: function (err) {
            }
        });
    });
}
var edadEmpleado;
var fechaModificacionconculta;
var idConsulta;
var idEmpleado;
/*---------------------------------------------------
Funcion que llena la tabla de consulta y modificacion 
-----------------------------------------------------*/
function populateDataTableN(data) {
    var parametros = validaModuloConsultaNutricional();
    cursor = "style=cursor:pointer;";
    var datajson = JSON.parse(data);
    $("#tablaNutricional").DataTable().clear();
    var length = Object.keys(datajson.d).length;
    for (var i = 0; i < length; i++) {
        var empresa = datajson.d[i];
        edadEmpleado = empresa.Empleado.Edad;
        fechaModificacion = empresa.FechaStr;    
        idEmpleado = empresa.Empleado.IdEmpleado;
        var newRow = "<span " + cursor + " ><img src=" + parametros[0] + " onclick=" + parametros[1] + "(" + empresa.IdExploracionFisicaA + "," + empresa.FechaStr + "," + empresa.Empleado.IdEmpleado + ");" + "></span>";
        $('#tablaNutricional').dataTable().fnAddData([
            empresa.IdExploracionFisicaA,
            empresa.Empleado.Edad,
            empresa.PesoActual,
            empresa.Talla,
            empresa.IMC,
            empresa.FechaStr,
            newRow
        ]);
    }
}
/*-----------------------------------------------------------------------
Funcion que valida la forma mostrar los datos en consulta y modificacion 
--------------------------------------------------------------------------*/
function validaModuloConsultaNutricional() {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    var parametrosModulo = [];

    switch (modulo) {
        case "Consulta":
            parametrosModulo[0] = "AppTema/imagenes/icon-consulta.png";
            parametrosModulo[1] = "consultaNutricional";
            break;
        case "Modificaciones":
            parametrosModulo[0] = "AppTema/imagenes/icon-editar.png";
            parametrosModulo[1] = "ModificacionNutricional";
            break;
    }
    return parametrosModulo;
}
/*----------------------------------------------------------------
Funcion que obtine todos los datos para hacer una modificacion 
---------------------------------------------------------------------*/
function ModificacionConsultaNutricional() {
    document.getElementById("mesajeModificaUsuario").style.display = 'none';
    var fecha = document.getElementById("hfFecha").value;
    var txtFechaRealizacion = document.getElementById("txtFechaRealizacion").value;
    var txtEstatura = document.getElementById("txtEstatura").value;
    var txtPesoAnterior = document.getElementById("txtPesoAnterior").value;
    var txtIMC = document.getElementById("txtIMC").value;
    var txtPesoActual = document.getElementById("txtPesoActual").value;
    var txtPesoMeta = document.getElementById("txtPesoMeta").value;
    var txtPesoMaximo = document.getElementById("txtPesoMaximo").value;
    var txtPesoMinimo = document.getElementById("txtPesoMinimo").value;
    var txtPesoIdeal = document.getElementById("txtPesoIdeal").value;
    var txtGrasaPor = document.getElementById("txtGrasaPor").value;
    var txtGrasakg = document.getElementById("txtGrasakg").value;
    var txtGrasaViceral = document.getElementById("txtGrasaViceral").value;
    var txtMusculoPor = document.getElementById("txtMusculoPor").value;
    var txtMusculokg = document.getElementById("txtMusculokg").value;
    var txtCintura = document.getElementById("txtCintura").value;
    var txtCadera = document.getElementById("txtCadera").value;
    var txtIndice = document.getElementById("txtIndice").value;
    var txtMetasObs = document.getElementById("txtMetasObs").value;
    // EntPlicometria 
    var txtPliegueSub = document.getElementById("txtPliegueSub").value;
    var txtPliegueTri = document.getElementById("txtPliegueTri").value;
    var txtPliegueBi = document.getElementById("txtPliegueBi").value;
    var txtPliegueSup = document.getElementById("txtPliegueSup").value;
    var txtMetabolismo = document.getElementById("txtMetabolismo").value;
    var txtObservacionesPlicometria = document.getElementById("txtObservacionesPlicometria").value;
    var parametros = [];
    var btGuardar = document.getElementById("btnGuardar").disabled;
    btGuardar = true;
    if (txtFechaRealizacion == "") {
        muestraMensajeGeneral("El campo fecha es obligatorio.", btGuardar);
    } else if (txtEstatura == "") {
        muestraMensajeGeneral("El campo estatura es obligatorio.", btGuardar);
    } else if (txtPesoActual == "") {
        muestraMensajeGeneral("El campo peso actual es obligatorio.", btGuardar);
    } else if (txtPesoMeta == "") {
        muestraMensajeGeneral("El campo peso meta es obligatorio.", btGuardar);
    } else {
        if (txtEstatura == "") txtEstatura = 0;
        if (txtPesoAnterior == "") txtPesoAnterior = 0;
        if (txtIMC == "") txtIMC = 0;
        if (txtPesoActual == "") txtPesoActual = 0;
        if (txtPesoMeta == "") txtPesoMeta = 0;
        if (txtPesoMaximo == "") txtPesoMaximo = 0;
        if (txtPesoMinimo == "") txtPesoMinimo = 0;
        if (txtPesoIdeal == "") txtPesoIdeal = 0;
        if (txtGrasaPor == "") txtGrasaPor = 0;
        if (txtGrasakg == "") txtGrasakg = 0;
        if (txtGrasaViceral == "") txtGrasaViceral = 0;
        if (txtMusculoPor == "") txtMusculoPor = 0;
        if (txtMusculokg == "") txtMusculokg = 0;
        if (txtCintura == "") txtCintura = 0;
        if (txtCadera == "") txtCadera = 0;
        if (txtIndice == "") txtIndice = 0;
        if (txtMetasObs == "") txtMetasObs = 0;
        if (txtPliegueSub == "") txtPliegueSub = 0;
        if (txtPliegueTri == "") txtPliegueTri = 0;
        if (txtPliegueBi == "") txtPliegueBi = 0;
        if (txtPliegueSup == "") txtPliegueSup = 0;
        if (txtMetabolismo == "") txtMetabolismo = 0;
        if (txtObservacionesPlicometria == "") txtObservacionesPlicometria = 0;
        //parametros que se envian
        parametros[0] = txtFechaRealizacion.trim();
        parametros[1] = txtEstatura.trim();
        parametros[2] = txtPesoAnterior;
        parametros[3] = txtIMC.trim();
        parametros[4] = txtPesoActual.trim();
        parametros[5] = txtPesoMeta.trim();
        parametros[6] = txtPesoMaximo;
        parametros[7] = txtPesoMinimo;
        parametros[8] = txtPesoIdeal;
        parametros[9] = txtGrasaPor;
        parametros[10] = txtGrasakg;
        parametros[11] = txtGrasaViceral;
        parametros[12] = txtMusculoPor;
        parametros[13] = txtMusculokg;
        parametros[14] = txtCintura;
        parametros[15] = txtCadera;
        parametros[16] = txtIndice;
        parametros[17] = txtMetasObs;
        parametros[18] = txtPliegueSub;
        parametros[19] = txtPliegueTri;
        parametros[20] = txtPliegueBi;
        parametros[21] = txtPliegueSup;
        parametros[22] = txtMetabolismo;
        parametros[23] = txtObservacionesPlicometria;
        parametros[24] = fecha;
        parametros[25] = idConsulta;
        parametros[26] = idEmpleado;
        parametros[27] = txtFechaRealizacion.trim();;
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceConsultaNutricional.asmx/ModificacionConsultaNutricional',
            dataType: 'json',
            data: JSON.stringify({ parametros: parametros }),
            success: function (data) {
                if (data.d > 0) {
                    muestraMensajeGeneral("Registro actualizado satisfactoriamente.", btGuardar);
                   // otraModificacionConsultaNutricional();
                    document.getElementById("pnlBusqueda").style.display = 'block';
                    document.getElementById("pnlAlta").style.display = 'none';
                    document.getElementById("botonesModificacion").style.display = 'none';
                    consultarConsultaNutricional();
                }
            },
            error: function (err) {
                muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", btGuardar);
            }
        });
    }
}
/*----------------------------------------------------------------------
Funcion que oculta o muestra los paneles en alta,consulta y modificacion 
-------------------------------------------------------------------------*/
function muestraModuloConsultaNutricional() {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    switch (modulo) {
        case "Alta":
            document.getElementById("pnlAlta").style.display = 'none';
            document.getElementById("botonesAlta").style.display = 'none';
            document.getElementById("pnlBusqueda").style.display = 'none';
            document.getElementById("pnlDatosConsulta").style.display = 'none';
            document.getElementById("botonesModificacion").style.display = 'none';
            break;
        case "Consulta":
            document.getElementById("pnlAlta").style.display = 'none';
            document.getElementById("botonesAlta").style.display = 'none';
            document.getElementById("pnlBusqueda").style.display = 'block';
            document.getElementById("pnlDatosConsulta").style.display = 'none';
            document.getElementById("botonesModificacion").style.display = 'none';
            if ("nulo" != document.getElementById("esNulo").value) {
                consultarConsultaNutricional();
            } else {
                document.getElementById("consultaImage").style.display = 'block';
            }
            break;
        case "Modificaciones":
            document.getElementById("pnlAlta").style.display = 'none';
            document.getElementById("botonesAlta").style.display = 'none';
            document.getElementById("pnlBusqueda").style.display = 'block';
            document.getElementById("pnlDatosConsulta").style.display = 'none';
            document.getElementById("botonesModificacion").style.display = 'none';
            if ("nulo" != document.getElementById("esNulo").value) {
                consultarConsultaNutricional();
            } else {
                document.getElementById("consultaImage").style.display = 'block';
            }
            break;
    }
}
/*----------------------------------------------------
Funcion que obtiene los datos en consulta nutricional 
------------------------------------------------------*/
function consultaNutricional(IdConsulta, fechaConsulta, idEmpleado) {
    $(document).ready(function () {
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceConsultaNutricional.asmx/ConsultaNutrucional',
            dataType: 'json',
            data: JSON.stringify({ IdConsulta: IdConsulta }),
            success: function (data) {
                document.getElementById("lblFecha").innerHTML = data.d.FechaStr;
                document.getElementById("lblEdad").innerHTML = edadEmpleado;
                document.getElementById("lblEstaruta").innerHTML = data.d.Talla;
                document.getElementById("lblPesoanterior").innerHTML = data.d.Peso;
                document.getElementById("lblIMC").innerHTML = data.d.IMC;
                document.getElementById("lblPesoactual").innerHTML = data.d.PesoActual;
                document.getElementById("lblPesometa").innerHTML = data.d.PesoMeta;
                document.getElementById("lblPesomaximo").innerHTML = data.d.PesoMaximo;
                document.getElementById("lblPesominimo").innerHTML = data.d.PesoMinimo;
                document.getElementById("lblPesoideal").innerHTML = data.d.PesoIdeal;
                document.getElementById("lblGrasa").innerHTML = data.d.Grasaporcentaje;
                document.getElementById("lblGrasakg").innerHTML = data.d.GrasaKg;
                document.getElementById("lblGrasaviceral").innerHTML = data.d.GrasaViceral;
                document.getElementById("lblMusculo").innerHTML = data.d.Musculoporcentaje;
                document.getElementById("lblMusculokg").innerHTML = data.d.MusculoKg;
                document.getElementById("lblCintura").innerHTML = data.d.CincunferenciaCintura;
                document.getElementById("lblCadera").innerHTML = data.d.CincunferenciaCadera;
                document.getElementById("lblIndice").innerHTML = data.d.IndeciceCinturaCadera;
                document.getElementById("lblMetasObj").innerHTML = data.d.MetasyObjetivos;
                $(document).ready(function () {
                    $.ajax({
                        type: 'POST',
                        contentType: 'application/json;charset=utf-8',
                        beforeSend: function (xhr) {
                            xhr.setRequestHeader("Authorization", "Basic");
                        },
                        url: 'Servicios/ServiceConsultaNutricional.asmx/ConsultaPlicometria',
                        dataType: 'json',
                        data: JSON.stringify({ IdEmpleado: idEmpleado, Fecha: data.d.FechaStr }),
                        success: function (data) {
                            document.getElementById("lblPlieguesubescapular").innerHTML = data.d.PliegueSubescapular;
                            document.getElementById("lblPlieguetriceps").innerHTML = data.d.PliegueTriceps;
                            document.getElementById("lblPlieguebiceps").innerHTML = data.d.PliegueBiceps;
                            document.getElementById("lblPlieguesupraileaco").innerHTML = data.d.Plieguesupraileaco;
                            document.getElementById("lblMetabolismo").innerHTML = data.d.MetabolismoBasal;
                            document.getElementById("lblObservaciones").innerHTML = data.d.ObservacionesPlicometria;
                            document.getElementById('pnlAlta').style.display = 'none';
                            document.getElementById('pnlDatosConsulta').style.display = 'block';
                            document.getElementById("pnlBusqueda").style.display = 'none';
                        },
                        error: function (err) {
                        }
                    });
                });
                document.getElementById('pnlAlta').style.display = 'none';
                document.getElementById('pnlDatosConsulta').style.display = 'block';
                document.getElementById("pnlBusqueda").style.display = 'none';
            },
            error: function (err) {
            }
        });
    });
}

/*---------------------------------------------------
Funcion que obtiene lso datos para la modificacion 
-----------------------------------------------------*/
function ModificacionNutricional(s, f, ax) {
    idConsulta = s;
    $(document).ready(function () {
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceConsultaNutricional.asmx/ConsultaNutrucional',
            dataType: 'json',
            data: JSON.stringify({ IdConsulta: idConsulta }),
            success: function (data) {

                document.getElementById("hfFecha").value = data.d.FechaStr;
                document.getElementById("txtFechaRealizacion").innerHTML = data.d.FechaStr;
                document.getElementById("txtEstatura").value = data.d.Talla;
                document.getElementById("txtPesoAnterior").value = data.d.Peso;
                document.getElementById("txtIMC").value = data.d.IMC;
                document.getElementById("txtPesoActual").value = data.d.PesoActual;
                document.getElementById("txtPesoMeta").value = data.d.PesoMeta;
                document.getElementById("txtPesoMaximo").value = data.d.PesoMaximo;
                document.getElementById("txtPesoMinimo").value = data.d.PesoMinimo;
                document.getElementById("txtPesoIdeal").value = data.d.PesoIdeal;
                document.getElementById("txtGrasaPor").value = data.d.Grasaporcentaje;
                document.getElementById("txtGrasakg").value = data.d.GrasaKg;
                document.getElementById("txtGrasaViceral").value = data.d.GrasaViceral;
                document.getElementById("txtMusculoPor").value = data.d.Musculoporcentaje;
                document.getElementById("txtMusculokg").value = data.d.MusculoKg;
                document.getElementById("txtCintura").value = data.d.CincunferenciaCintura;
                document.getElementById("txtCadera").value = data.d.CincunferenciaCadera;
                document.getElementById("txtIndice").value = data.d.IndeciceCinturaCadera;
                document.getElementById("txtMetasObs").innerHTML = data.d.MetasyObjetivos;
                $(document).ready(function () {
                    $.ajax({
                        type: 'POST',
                        contentType: 'application/json;charset=utf-8',
                        beforeSend: function (xhr) {
                            xhr.setRequestHeader("Authorization", "Basic");
                        },
                        url: 'Servicios/MasterService.asmx/ValidaSession',
                        dataType: 'json',
                        data: JSON.stringify({}),
                        success: function (data) {

                            document.getElementById("txtEdad").value = data.d;

                        },
                        error: function (err) {
                            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled = true);
                        }
                    });
                });


                $(document).ready(function () {
                    $.ajax({
                        type: 'POST',
                        contentType: 'application/json;charset=utf-8',
                        beforeSend: function (xhr) {
                            xhr.setRequestHeader("Authorization", "Basic");
                        },
                        url: 'Servicios/ServiceConsultaNutricional.asmx/ConsultaPlicometria',
                        dataType: 'json',
                        data: JSON.stringify({ IdEmpleado: idEmpleado, Fecha: data.d.FechaStr }),
                        success: function (data) {
                            document.getElementById("txtPliegueSub").value = data.d.PliegueSubescapular;
                            document.getElementById("txtPliegueTri").value = data.d.PliegueTriceps;
                            document.getElementById("txtPliegueBi").value = data.d.PliegueBiceps;
                            document.getElementById("txtPliegueSup").value = data.d.Plieguesupraileaco;
                            document.getElementById("txtMetabolismo").value = data.d.MetabolismoBasal;
                            document.getElementById("txtObservacionesPlicometria").innerHTML = data.d.ObservacionesPlicometria;

                        },
                        error: function (err) {
                        }
                    });
                });
                document.getElementById('pnlAlta').style.display = 'block';
                document.getElementById("botonesModificacion").style.display = 'block';
                document.getElementById('pnlDatosConsulta').style.display = 'none';
                document.getElementById("pnlBusqueda").style.display = 'none';

            },
            error: function (err) {
            }
        });
    });

}
/*---------------------------------------------------
Funcion que muestra el tabla de consulta y oculta los datos mostrados 
-----------------------------------------------------*/
function otraConsultaNutricional() {
    document.getElementById("pnlBusqueda").style.display = 'block';
    document.getElementById("pnlDatosConsulta").style.display = 'none';
}
/*---------------------------------------------------
Funcion que muestra el tabla de consulta y oculta los datos mostrados 
-----------------------------------------------------*/
function otraModificacionConsultaNutricional() {
    document.getElementById("pnlBusqueda").style.display = 'block';
    document.getElementById("pnlAlta").style.display = 'none';
    document.getElementById("botonesModificacion").style.display = 'none';

}

function AlertaModificacion()
{
    document.getElementById("mesajeModificaUsuario").style.display = 'block';
    
}
function aceptarModificacion() {
    document.getElementById("mesajeModificaUsuario").style.display = 'none';

}

