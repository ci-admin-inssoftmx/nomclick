var parametros = [];

//----------------------------------------------------------------------------------------------
//Función que se encarga de ocultar y mostrar divs paneles de Alta, Baja, Consulta y Modificación
//----------------------------------------------------------------------------------------------
function muestraModulosMediciones() {
    modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    switch (modulo) {
        case "Alta":
            validaSesionColaboradorMediciones(modulo);
            break;
        case "Consulta":
            validaSesionColaboradorMediciones(modulo);
            break;
        case "Modificaciones":
            validaSesionColaboradorMediciones(modulo);
            break;
    }
}

function validaModuloQuema() {
    modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    var parametrosModulo = [];

    switch (modulo) {
        case "Alta":
            parametrosModulo[0] = "AppTema/images/icon-borrar.png";
            parametrosModulo[1] = "borrarPlanFisico";
            break;
        case "Baja":
            parametrosModulo[0] = "AppTema/images/icon-borrar.png";
            parametrosModulo[1] = "borrarQuema";
            break;
        case "Consulta":
            parametrosModulo[0] = "AppTema/imagenes/icon-consulta.png";
            parametrosModulo[1] = "consultarQuema";
            break;
        case "Modificaciones":
            parametrosModulo[0] = "AppTema/imagenes/icon-editar.png";
            parametrosModulo[1] = "modificarQuema";
            break;
    }
    return parametrosModulo;
}

function consultarQuema(idMedicion) {

    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServiceMediciones.asmx/obtenerDatosMedicionesPorIdMediciones',
        dataType: 'json',
        data: JSON.stringify({ idMedicion: idMedicion }),
        success: function (data) {
            /*
            *===================IMC=========================
            */
            document.getElementById("iMC").value = data.d.imc;
            document.getElementById("rIMC").value = referenciaImc(data.d.imc);
            /*
            *===================CINTURA=========================
            */
            document.getElementById("cintura").value = data.d.CinturaCms;
            document.getElementById("rCintura").value = data.d.ReferenciaCintura.DescCatReferenciaCintura;
            /*
            *===================GLUCOSA=========================
            */
            document.getElementById("glucosa").value = data.d.Glucosa;
            document.getElementById("rGlucosa").value = data.d.referenciaGlucosa;
            /*
            *===================COLESTEROL=========================
            */
            document.getElementById("colesterol").value = data.d.Colesterol;
            document.getElementById("rColesterol").value = data.d.referenciaColesterol;
            /*
            *===================TRIGLICERIDOS=========================
            */
            document.getElementById("trigliceridos").value = data.d.Trigliceridos;
            document.getElementById("rTrigliceridos").value = data.d.referenciaTri;
            /*
            *===================TENSION ARTERIAL=========================
            */
            document.getElementById("tas").value = data.d.TensionArterialSistolica;
            document.getElementById("tad").value = data.d.TensionArterialDistolica;
            document.getElementById("rTA").value = referenciaTAConsulta(data.d.IdCatReferenciaTA);
            /*
            *===================ICF GENERAL=========================
            */
            document.getElementById("calICF").value = data.d.ClasificacionIGCF;
            document.getElementById("rICF").value = data.d.referenciaGeneral;
            mostrarPanelConsulta();
        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
        }
    });
}

function modificarQuema(idMedicion) {
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServiceMediciones.asmx/obtenerDatosMedicionesPorIdMediciones',
        dataType: 'json',
        data: JSON.stringify({ idMedicion: idMedicion }),
        success: function (data) {
            /*
            *===================Antropometría=========================
            */
            document.getElementById("txtEstatura").value = data.d.talla;
            document.getElementById("txtPeso").value = data.d.peso;
            document.getElementById("txtIMC").value = data.d.imc;
            document.getElementById("estadoPesoColaborador").value = referenciaImc(data.d.imc);
            document.getElementById("txtCintura").value = data.d.CinturaCms;
            document.getElementById("idCatReferenciCintura").value = data.d.ReferenciaCintura.IdCatReferenciaCintura;
            document.getElementById("riesgoCintura").value = data.d.ReferenciaCintura.DescCatReferenciaCintura;
            /*
            *===================Sentadillas=========================
            */
            document.getElementById("txtFCP0ReposoSentadillas").value = data.d.FCP0;
            document.getElementById("txtIRuffier").value = data.d.IndiceRuffier;
            document.getElementById("txtFCP1TerminarEsfuerzo").value = data.d.FCP1
            document.getElementById("txtValorICF").value = data.d.valorICFR;
            document.getElementById("txtFCP2Minuto").value = data.d.FCP2;
            document.getElementById("txtDxPrueba").value = data.d.referenciaDescRufier;
            document.getElementById("txtIdClasificacionRuffier").value = data.d.IdClasificacionRuffier;
            /*
            *===================Largatijas=========================
            */
            document.getElementById("txtNumeroLagartijas").value = data.d.NoLagartijas;
            document.getElementById("txtClasificacionLagartijas").value = data.d.IdClasificacionLagartijas;
            document.getElementById("txtValorICFLagartijas").value = data.d.Columna4;
            document.getElementById("txtDxLagartijas").value = data.d.referenciaDescLagartijas;
            /*
            *===================Abdominales=========================
            */
            document.getElementById("txtNumeroAbdominales").value = data.d.NoAbdominales;
            document.getElementById("txtIdClasificacionAbdominales").value = data.d.IdClasificacionAbdominales;
            document.getElementById("txtValorICFAbdominales").value = data.d.Columna5;
            document.getElementById("txtDxAbdominales").value = data.d.referenciaDescAbdominales;
            /*
            *===================Flexibilidad=========================
            */
            document.getElementById("txtFlexibilidad").value = data.d.FlexibilidadMediciones.IdCatFlexibilidad;
            document.getElementById("txtValorICFFlexibilidad").value = data.d.FlexibilidadMediciones.ICFFlexibilidad;
            document.getElementById("txtDxFlexibilidad").value = data.d.FlexibilidadMediciones.ReferenciaFlexibilidad;
            /*
            *===================Tension Arterial=========================
            */
            document.getElementById("txtTensionSistolica").value = data.d.TensionArterialSistolica;
            document.getElementById("txtTensionDistolica").value = data.d.TensionArterialDistolica;
            document.getElementById("txtReferenciaArterial").value = referenciaTAConsulta(data.d.IdCatReferenciaTA);
            document.getElementById("txtIdCatReferenciaTA").value = data.d.IdCatReferenciaTA;
            /*
             *===================Evaluación Bioquímica=========================
             */
            document.getElementById("txtGlucosa").value = data.d.Glucosa;
            document.getElementById("txtRefGlucosa").value = data.d.referenciaGlucosa;
            document.getElementById("txtIdRefGlucosa").value = data.d.IdCatReferenciaGlucosa;
            document.getElementById("txtColesterol").value = data.d.Colesterol;
            document.getElementById("txtRefColesterol").value = data.d.referenciaColesterol;
            document.getElementById("txtIdRefColesterol").value = data.d.IdCatReferenicaColesterol;
            document.getElementById("txtTrigliceridos").value = data.d.Trigliceridos;
            document.getElementById("txtRefTrigliceridos").value = data.d.referenciaTri;
            document.getElementById("txtIdRefTrigliceridos").value = data.d.IdCatReferenciaTrigliceridos;
            /*
             *===================ICFGeneral=========================
             */
            document.getElementById("txtCalifICF").value = data.d.ClasificacionIGCF;
            document.getElementById("txtReferencia").value = data.d.referenciaGeneral;
            document.getElementById("txtReferenciaValor").value = data.d.ReferenciaIGCF;
            /*
             *===================IDmedicion=========================
             */
            document.getElementById("idMedicion").value = idMedicion;
            document.getElementById("idExploracionMedica").value = data.d.idExploracionFisica;


            mostrarPanelModificacion();
        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
        }
    });
}

function mostrarPanelModificacion() {
    document.getElementById("pnlBusqueda").style.display = "none";
    document.getElementById("pnlAlta").style.display = "block";
    document.getElementById("botonesModificacionMe").style.display = "block";
}

function mostrarPanelConsulta() {
    document.getElementById("pnlBusqueda").style.display = "none";
    document.getElementById("pnlConsulta").style.display = "block";
}

function otraConsulta() {
    document.getElementById("pnlConsulta").style.display = "none";
    muestraModulosMediciones();
}

function referenciaTAConsulta(IdCatReferenciaTA) {
    var referenciaDescTA = "";
    switch (parseInt(IdCatReferenciaTA)) {
        case 0:
            referenciaDescTA = "Alto";
            break;
        case 1:
            referenciaDescTA = "Intermedio"
            break;
        case 2:
            referenciaDescTA = "Bajo"
            break;
    }
    return referenciaDescTA;
}

function referenciaImc(valorImc) {
    var referenciaDescImc = "";
    if (valorImc >= 30) {
        referenciaDescImc = "Obesidad";
    } else if (valorImc >= 25 && valorImc < 30) {
        referenciaDescImc = "Sobre peso ";
    } else if (valorImc > 15.6 && valorImc < 25) {
        referenciaDescImc = "Peso normal ";
    } else if (valorImc <= 15.5) {
        referenciaDescImc = "Peso bajo ";
    }
    return referenciaDescImc;
}

//CALCULO DEL IMC PODRIA SER GENERICA 
function calculateIMC(txtEstatura, txtPeso) {
    txtEstatura = txtEstatura == "" ? 0 : txtEstatura;
    txtPeso = txtPeso == "" ? 0 : txtPeso;
    var txtIMC = 0;
    var inputIMC = document.getElementById("txtIMC");

    var estatura = parseFloat(txtEstatura);
    var peso = parseFloat(txtPeso);
    txtIMC = peso / Math.pow(estatura, 2);
    if (isNaN(txtIMC) || !isFinite(txtIMC)) {
        txtIMC = 0;
    }
    determinarEstadoPeso(txtIMC.toFixed(2));
    inputIMC.value = txtIMC.toFixed(2);
}

function determinarEstadoPeso(txtIMC) {

    var estadoPesoColaborador = document.getElementById("estadoPesoColaborador");

    if (txtIMC >= 30) {
        estadoPesoColaborador.value = "Obesidad";
    } else if (txtIMC >= 25 && txtIMC < 30) {
        estadoPesoColaborador.value = "Sobre peso ";
    } else if (txtIMC > 15.6 && txtIMC < 25) {
        estadoPesoColaborador.value = "Peso normal ";
    } else if (txtIMC <= 15.5) {
        estadoPesoColaborador.value = "Peso bajo ";
    }

}

function calculateIndiceRuffier(txtFCP0ReposoSentadillas, txtFCP1TerminarEsfuerzo, txtFCP2Minuto) {
    var txtIRuffier = document.getElementById("txtIRuffier");
    const constanteRuffier = 4;

    if (txtFCP0ReposoSentadillas != "" && txtFCP1TerminarEsfuerzo != "" && txtFCP2Minuto != "") {
        var IRuffier = (((parseInt(txtFCP0ReposoSentadillas) * constanteRuffier) + (parseInt(txtFCP1TerminarEsfuerzo) * constanteRuffier)
            + (parseInt(txtFCP2Minuto) * constanteRuffier) - 200) / 10);
        calculateICFRuffier(IRuffier);
        txtIRuffier.value = IRuffier;
    } else {
        txtIRuffier.value = "";
    }
}




function calculateICFRuffier(Ruffier) {
    if (Ruffier <= 0) {
        llenarResultadosICFRuffierByResult(10, "Excelente", 1);
    } else if (Ruffier > 0 && Ruffier <= 5) {
        llenarResultadosICFRuffierByResult(8, "Bueno", 2);
    } else if (Ruffier > 5 && Ruffier <= 10) {
        llenarResultadosICFRuffierByResult(6, "Promedio", 3);
    } else if (Ruffier > 10 && Ruffier <= 15) {
        llenarResultadosICFRuffierByResult(4, "Regular", 4);
    } else if (Ruffier > 15) {
        llenarResultadosICFRuffierByResult(2, "Baja", 5);
    } else {
        llenarResultadosICFRuffierByResult("", "", "");
    }
}

function llenarResultadosICFRuffierByResult(resultadoICF, resultadoDxPrueba, resultadoClasificacion) {
    document.getElementById("txtValorICF").value = resultadoICF;
    document.getElementById("txtDxPrueba").value = resultadoDxPrueba;
    document.getElementById("txtIdClasificacionRuffier").value = resultadoClasificacion;
}

function btnGuardarMediciones() {
    /*
    *===================Antropometría=========================
    */
    var txtEstatura = document.getElementById("txtEstatura").value;
    var txtPeso = document.getElementById("txtPeso").value;
    var txtIMC = document.getElementById("txtIMC").value;
    var txtCintura = document.getElementById("txtCintura").value;
    var idCatReferenciCintura = document.getElementById("idCatReferenciCintura").value;
    /*
    *===================Sentadillas=========================
    */
    var txtFCPOReposo = document.getElementById("txtFCP0ReposoSentadillas").value;
    var txtFCP1TerminarEsfuerzo = document.getElementById("txtFCP1TerminarEsfuerzo").value;
    var txtFCP2Minuto = document.getElementById("txtFCP2Minuto").value;
    var txtIRuffier = document.getElementById("txtIRuffier").value;
    var txtIdClasificacionRuffier = document.getElementById("txtIdClasificacionRuffier").value;
    /*
    *===================Lagartijas=========================
    */
    var txtNumeroLagartijas = document.getElementById("txtNumeroLagartijas").value;
    var txtIdClasificacionLagartijas = document.getElementById("txtClasificacionLagartijas").value;
    var txtValorICFLagartijas = document.getElementById("txtValorICFLagartijas").value;
    /*
    *===================Abdominales=========================
    */
    var txtNumeroAbdominales = document.getElementById("txtNumeroAbdominales").value;
    var txtIdClasificacionAbdominales = document.getElementById("txtIdClasificacionAbdominales").value;
    var txtValorICFAbdominales = document.getElementById("txtValorICFAbdominales").value;
    /*
    *===================Flexibilidad=========================
    */
    var txtFlexibilidad = document.getElementById("txtFlexibilidad").value;
    var txtIdCatFlexibilidad = document.getElementById("txtFlexibilidad").value;
    var txtValorICFFlexibilidad = document.getElementById("txtValorICFFlexibilidad").value;
    /*
    *===================Calificacion=========================
    */
    var txtCalifIGCF = document.getElementById("txtCalifICF").value;
    var txtReferenciaIGFC = document.getElementById("txtReferenciaValor").value;
    /*
    *===================TensionArterial=========================
    */
    var txtTensionSistolica = document.getElementById("txtTensionSistolica").value;
    var txtTensionDistolica = document.getElementById("txtTensionDistolica").value;
    var txtIdCatReferenciaTensionArterial = document.getElementById("txtIdCatReferenciaTA").value;
    /*
    *===================Evaluacion Bioquimica=========================
    */
    var txtGlucosa = document.getElementById("txtGlucosa").value;
    var txtIdCatReferenciaGlucosa = document.getElementById("txtIdRefGlucosa").value;
    var txtColesterol = document.getElementById("txtColesterol").value;
    var txtIdCatReferenciaColesterol = document.getElementById("txtIdRefColesterol").value;
    var txtTrigliceridos = document.getElementById("txtTrigliceridos").value;
    var txtIdCatReferenciaTrigliceridos = document.getElementById("txtIdRefTrigliceridos").value;

    /*
    *===================Validaciones=========================
    */
    if (txtEstatura == "" || txtEstatura == 0) {
        muestraMensajeGeneral("El campo estatura es obligatorio.", document.getElementById("btnGuardar").disabled);
    } else if (txtPeso == "" || txtPeso == 0) {
        muestraMensajeGeneral("El campo peso es obligatorio.", document.getElementById("btnGuardar").disabled);
    } else if (txtIMC == "") {
        muestraMensajeGeneral("El IMC es obligatorio.", document.getElementById("btnGuardar").disabled);
    } else if (txtCintura == "" || txtCintura == 0) {
        muestraMensajeGeneral("El campo cintura es obligatorio.", document.getElementById("btnGuardar").disabled);
    } else if (txtFCPOReposo == "" || txtFCPOReposo == 0 || txtFCPOReposo < 0) {
        muestraMensajeGeneral("Ingrese el número de latidos en reposo.", document.getElementById("btnGuardar").disabled);
    } else if (txtFCP1TerminarEsfuerzo == "" || txtFCP1TerminarEsfuerzo == 0 || txtFCP1TerminarEsfuerzo < 0) {
        muestraMensajeGeneral("Ingrese el número de latidos al terminar el ejercicio.", document.getElementById("btnGuardar").disabled);
    } else if (txtFCP2Minuto == "" || txtFCP2Minuto == 0 || txtFCP2Minuto < 0) {
        muestraMensajeGeneral("Ingrese el número de latidos después de un minuto.", document.getElementById("btnGuardar").disabled);
    } else if (txtNumeroLagartijas == "" || txtNumeroLagartijas == 0 || txtNumeroLagartijas < 0) {
        muestraMensajeGeneral("Ingrese el número de lagartijas.", document.getElementById("btnGuardar").disabled);
    } else if (txtNumeroAbdominales == "" || txtNumeroAbdominales == 0 || txtNumeroAbdominales < 0) {
        muestraMensajeGeneral("Ingrese el número de abdominales.", document.getElementById("btnGuardar").disabled);
    } else if (txtFlexibilidad == 0) {
        muestraMensajeGeneral("Seleccione una opción válida.", document.getElementById("btnGuardar").disabled);
    } else if (txtTensionSistolica == "") {
        muestraMensajeGeneral("El campo tensión arterial sistólica es obligatorio.", document.getElementById("btnGuardar").disabled);
    } else if (txtTensionDistolica == "") {
        muestraMensajeGeneral("El campo tensión arterial diastólica es obligatorio.", document.getElementById("btnGuardar").disabled);
    } else if (txtGlucosa == "") {
        muestraMensajeGeneral("El campo glucosa es obligatorio.", document.getElementById("btnGuardar").disabled);
    } else if (txtColesterol == "") {
        muestraMensajeGeneral("El campo colesterol es obligatorio.", document.getElementById("btnGuardar").disabled);
    } else if (txtTrigliceridos == "") {
        muestraMensajeGeneral("El campo triglicéridos es obligatorio.", document.getElementById("btnGuardar").disabled);
    } else {
        parametros[0] = txtCintura; /*Cintura cms----------------*/
        parametros[1] = idCatReferenciCintura; /*id REFERENCIA Cintura-*/
        parametros[2] = txtFCPOReposo; /*FCPO----------- ----------*/
        parametros[3] = txtFCPOReposo * 4; /*columna 1 --------------*/
        parametros[4] = txtFCP1TerminarEsfuerzo; /*FCP1-------- -----------*/
        parametros[5] = txtFCP1TerminarEsfuerzo * 4; /*Columna 2-------------*/
        parametros[6] = txtFCP2Minuto; /*FCP2 ----------------*/
        parametros[7] = txtFCP2Minuto * 4; /*Columna 3-----------*/
        parametros[8] = txtIRuffier; /*INDICE RUFFIER-----*/
        parametros[9] = txtIdClasificacionRuffier; /*REFERENCIA indice rufier*/
        parametros[10] = txtNumeroLagartijas; /*NoLagartijas------*/
        parametros[11] = txtIdClasificacionLagartijas; /*REFERNCIA lagartijas*/
        parametros[12] = txtValorICFLagartijas; /*Columna 4-------*/
        parametros[13] = txtNumeroAbdominales; /*NoAbdominales*----*/
        parametros[14] = txtIdClasificacionAbdominales; /*REFERENCIA  abdominales*/
        parametros[15] = txtValorICFAbdominales; /*Columna 5 ----------------*/
        parametros[16] = txtIdCatFlexibilidad; /*IdCatFlexibilidad-------*/
        parametros[17] = txtValorICFFlexibilidad; /*IdClasificacionFlexibilidad*/
        parametros[18] = txtCalifIGCF; /*Calificacion IGCF*/
        parametros[19] = txtReferenciaIGFC; /*Referencia ICFG*/
        parametros[20] = txtTensionSistolica; /*Tension Arterial sistolica */
        parametros[21] = txtTensionDistolica; /*Tension Arterial Distolica*/
        parametros[22] = txtIdCatReferenciaTensionArterial; /*Referencia Tension Arterial*/
        parametros[23] = txtGlucosa; /*Glucosa-------------------*/
        parametros[24] = txtIdCatReferenciaGlucosa; /*Referencia Clucosa*/
        parametros[25] = txtColesterol; /*Colesterol------------------*/
        parametros[26] = txtIdCatReferenciaColesterol; /*Referencia Colesterol*/
        parametros[27] = txtTrigliceridos; /*Triglicéridos--------------*/
        parametros[28] = txtIdCatReferenciaTrigliceridos; /*Referencia Trigliceridos*/
        parametros[29] = txtEstatura;  /*talla*/
        parametros[30] = txtPeso; /*peso*/
        parametros[31] = txtIMC; /*IMC*/
        InsertarDatosMedicion(parametros);
    }
}

function InsertarDatosMedicion(parametros) {
    $(document).ready(function () {
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceMediciones.asmx/insertarDatosMedicion',
            dataType: 'json',
            data: JSON.stringify({ parametros: parametros }),
            success: function (data) {
                if (data.d == 1) {
                    document.getElementById("registroMedicionAgregado").style.display = "block";
                } else if (data.d == 3) {
                    muestraMensajeGeneral("Lo sentimos, ya existe un registro del día de hoy.", document.getElementById("btnGuardar").disabled);
                } else {
                    muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
                }
            },
            error: function (err) {
                muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
            }
        });
    });

}

function ocultaMsjAgregado() {
    document.getElementById("registroMedicionAgregado").style.display = "none";
    muestraModulosMediciones();
    limpiaInputTextPorNombre();
    restaurarSelect();
    location.reload();
}

function validacionesModificacionMediciones() {
    /*
    *===================Validaciones=========================
    */
    if (document.getElementById("txtEstatura").value == "" || document.getElementById("txtEstatura").value == 0) {
        muestraMensajeGeneral("El campo estatura es obligatorio.", document.getElementById("btnGuardarModificacionM").disabled);
    } else if (document.getElementById("txtPeso").value == "" || document.getElementById("txtPeso").value == 0) {
        muestraMensajeGeneral("El campo peso es obligatorio.", document.getElementById("btnGuardarModificacionM").disabled);
    } else if (document.getElementById("txtIMC").value == "") {
        muestraMensajeGeneral("El IMC es obligatorio.", document.getElementById("btnGuardarModificacionM").disabled);
    } else if (document.getElementById("txtCintura").value == "" || document.getElementById("txtCintura").value == 0) {
        muestraMensajeGeneral("El campo cintura es obligatorio.", document.getElementById("btnGuardarModificacionM").disabled);
    } else if (document.getElementById("txtFCP0ReposoSentadillas").value == "" || document.getElementById("txtFCP0ReposoSentadillas").value == 0 || document.getElementById("txtFCP0ReposoSentadillas").value < 0) {
        muestraMensajeGeneral("Ingrese el número de latidos en reposo.", document.getElementById("btnGuardarModificacionM").disabled);
    } else if (document.getElementById("txtFCP1TerminarEsfuerzo").value == "" || document.getElementById("txtFCP1TerminarEsfuerzo").value == 0 || document.getElementById("txtFCP1TerminarEsfuerzo").value < 0) {
        muestraMensajeGeneral("Ingrese el número de latidos al terminar el ejercicio.", document.getElementById("btnGuardarModificacionM").disabled);
    } else if (document.getElementById("txtFCP2Minuto").value == "" || document.getElementById("txtFCP2Minuto").value == 0 || document.getElementById("txtFCP2Minuto").value < 0) {
        muestraMensajeGeneral("Ingrese el número de latidos después de un minuto.", document.getElementById("btnGuardarModificacionM").disabled);
    } else if (document.getElementById("txtNumeroLagartijas").value == "" || document.getElementById("txtNumeroLagartijas").value == 0 || document.getElementById("txtNumeroLagartijas").value < 0) {
        muestraMensajeGeneral("Ingrese el número de lagartijas.", document.getElementById("btnGuardarModificacionM").disabled);
    } else if (document.getElementById("txtNumeroAbdominales").value == "" || document.getElementById("txtNumeroAbdominales").value == 0 || document.getElementById("txtNumeroAbdominales").value < 0) {
        muestraMensajeGeneral("Ingrese el número de abdominales.", document.getElementById("btnGuardarModificacionM").disabled);
    } else if (document.getElementById("txtFlexibilidad").value == 0) {
        muestraMensajeGeneral("Seleccione una opción válida.", document.getElementById("btnGuardarModificacionM").disabled);
    } else if (document.getElementById("txtTensionSistolica").value == "") {
        muestraMensajeGeneral("El campo tensión arterial sistólica es obligatorio.", document.getElementById("btnGuardarModificacionM").disabled);
    } else if (document.getElementById("txtTensionDistolica").value == "") {
        muestraMensajeGeneral("El campo tensión arterial diastólica es obligatorio.", document.getElementById("btnGuardarModificacionM").disabled);
    } else if (document.getElementById("txtGlucosa").value == "") {
        muestraMensajeGeneral("El campo glucosa es obligatorio.", document.getElementById("btnGuardarModificacionM").disabled);
    } else if (document.getElementById("txtColesterol").value == "") {
        muestraMensajeGeneral("El campo colesterol es obligatorio.", document.getElementById("btnGuardarModificacionM").disabled);
    } else if (document.getElementById("txtTrigliceridos").value == "") {
        muestraMensajeGeneral("El campo triglicéridos es obligatorio.", document.getElementById("btnGuardarModificacionM").disabled);
    } else {
        document.getElementById("mensajeModificarMedicion").style.display = "block";
    }
}

function modificarRegistroMediciones() {
    /*
    *===================ocultar mensaje de confirmacion=========================
    */

    document.getElementById("mensajeModificarMedicion").style.display = 'none';
    /*
    *===================Antropometría=========================
    */
    var txtEstatura = document.getElementById("txtEstatura").value;
    var txtPeso = document.getElementById("txtPeso").value;
    var txtIMC = document.getElementById("txtIMC").value;
    var txtCintura = document.getElementById("txtCintura").value;
    var idCatReferenciCintura = document.getElementById("idCatReferenciCintura").value;
    /*
    *===================Sentadillas=========================
    */
    var txtFCPOReposo = document.getElementById("txtFCP0ReposoSentadillas").value;
    var txtFCP1TerminarEsfuerzo = document.getElementById("txtFCP1TerminarEsfuerzo").value;
    var txtFCP2Minuto = document.getElementById("txtFCP2Minuto").value;
    var txtIRuffier = document.getElementById("txtIRuffier").value;
    var txtIdClasificacionRuffier = document.getElementById("txtIdClasificacionRuffier").value;
    /*
    *===================Lagartijas=========================
    */
    var txtNumeroLagartijas = document.getElementById("txtNumeroLagartijas").value;
    var txtIdClasificacionLagartijas = document.getElementById("txtClasificacionLagartijas").value;
    var txtValorICFLagartijas = document.getElementById("txtValorICFLagartijas").value;
    /*
    *===================Abdominales=========================
    */
    var txtNumeroAbdominales = document.getElementById("txtNumeroAbdominales").value;
    var txtIdClasificacionAbdominales = document.getElementById("txtIdClasificacionAbdominales").value;
    var txtValorICFAbdominales = document.getElementById("txtValorICFAbdominales").value;
    /*
    *===================Flexibilidad=========================
    */
    var txtFlexibilidad = document.getElementById("txtFlexibilidad").value;
    var txtIdCatFlexibilidad = document.getElementById("txtFlexibilidad").value;
    var txtValorICFFlexibilidad = document.getElementById("txtValorICFFlexibilidad").value;
    /*
    *===================Calificacion=========================
    */
    var txtCalifIGCF = document.getElementById("txtCalifICF").value;
    var txtReferenciaIGFC = document.getElementById("txtReferenciaValor").value;
    /*
    *===================TensionArterial=========================
    */
    var txtTensionSistolica = document.getElementById("txtTensionSistolica").value;
    var txtTensionDistolica = document.getElementById("txtTensionDistolica").value;
    var txtIdCatReferenciaTensionArterial = document.getElementById("txtIdCatReferenciaTA").value;
    /*
    *===================Evaluacion Bioquimica=========================
    */
    var txtGlucosa = document.getElementById("txtGlucosa").value;
    var txtIdCatReferenciaGlucosa = document.getElementById("txtIdRefGlucosa").value;
    var txtColesterol = document.getElementById("txtColesterol").value;
    var txtIdCatReferenciaColesterol = document.getElementById("txtIdRefColesterol").value;
    var txtTrigliceridos = document.getElementById("txtTrigliceridos").value;
    var txtIdCatReferenciaTrigliceridos = document.getElementById("txtIdRefTrigliceridos").value;

    var idMedicion = document.getElementById("idMedicion").value;
    var idExploracionFisica = document.getElementById("idExploracionMedica").value;

    /*
    *===================ARREGLO DE DATOS=========================
    */
    parametros[0] = txtCintura; /*Cintura cms----------------*/
    parametros[1] = idCatReferenciCintura; /*id REFERENCIA Cintura-*/
    parametros[2] = txtFCPOReposo; /*FCPO----------- ----------*/
    parametros[3] = txtFCPOReposo * 4; /*columna 1 --------------*/
    parametros[4] = txtFCP1TerminarEsfuerzo; /*FCP1-------- -----------*/
    parametros[5] = txtFCP1TerminarEsfuerzo * 4; /*Columna 2-------------*/
    parametros[6] = txtFCP2Minuto; /*FCP2 ----------------*/
    parametros[7] = txtFCP2Minuto * 4; /*Columna 3-----------*/
    parametros[8] = txtIRuffier; /*INDICE RUFFIER-----*/
    parametros[9] = txtIdClasificacionRuffier; /*REFERENCIA indice rufier*/
    parametros[10] = txtNumeroLagartijas; /*NoLagartijas------*/
    parametros[11] = txtIdClasificacionLagartijas; /*REFERNCIA lagartijas*/
    parametros[12] = txtValorICFLagartijas; /*Columna 4-------*/
    parametros[13] = txtNumeroAbdominales; /*NoAbdominales*----*/
    parametros[14] = txtIdClasificacionAbdominales; /*REFERENCIA  abdominales*/
    parametros[15] = txtValorICFAbdominales; /*Columna 5 ----------------*/
    parametros[16] = txtIdCatFlexibilidad; /*IdCatFlexibilidad-------*/
    parametros[17] = txtValorICFFlexibilidad; /*IdClasificacionFlexibilidad*/
    parametros[18] = txtCalifIGCF; /*Calificacion IGCF*/
    parametros[19] = txtReferenciaIGFC; /*Referencia ICFG*/
    parametros[20] = txtTensionSistolica; /*Tension Arterial sistolica */
    parametros[21] = txtTensionDistolica; /*Tension Arterial Distolica*/
    parametros[22] = txtIdCatReferenciaTensionArterial; /*Referencia Tension Arterial*/
    parametros[23] = txtGlucosa; /*Glucosa-------------------*/
    parametros[24] = txtIdCatReferenciaGlucosa; /*Referencia Clucosa*/
    parametros[25] = txtColesterol; /*Colesterol------------------*/
    parametros[26] = txtIdCatReferenciaColesterol; /*Referencia Colesterol*/
    parametros[27] = txtTrigliceridos; /*Triglicéridos--------------*/
    parametros[28] = txtIdCatReferenciaTrigliceridos; /*Referencia Trigliceridos*/
    parametros[29] = txtEstatura;  /*talla*/
    parametros[30] = txtPeso; /*peso*/
    parametros[31] = txtIMC; /*IMC*/
    parametros[32] = idMedicion; /*idMedicion*/
    parametros[33] = idExploracionFisica; /*idExploracionFisica*/
    actualizaDatosMedicion(parametros);
}

function actualizaDatosMedicion(parametros) {
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServiceMediciones.asmx/actualizaDatosMedicion',
        dataType: 'json',
        data: JSON.stringify({ parametros: parametros }),
        success: function (data) {
            if (data.d == 1) {
                otraConsulta();
                muestraMensajeGeneralMediciones("El registro se modificó correctamente.", document.getElementById("btnGuardarModificacionM").disabled);
            } else {
                muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
            }
        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
        }
    });
}

function cancelarMensajeModificacion() {
    document.getElementById("mensajeModificarMedicion").style.display = 'none';
}


function calcularReferenciaCintura(cintura, genero) {
    var riesgo = document.getElementById("riesgoCintura");
    var idCatReferenciCintura = document.getElementById("idCatReferenciCintura");
    var cinturaCentimetros = parseFloat(cintura);
    if (genero == "FEMENINO") {
        if (cinturaCentimetros >= 88) {
            llenarReferenciaCinturaByResult("Muy alto riesgo", 3);
        } else if (cinturaCentimetros >= 80 && cinturaCentimetros < 88) {
            llenarReferenciaCinturaByResult("Alto riesgo", 2);
        } else if (cinturaCentimetros < 80) {
            llenarReferenciaCinturaByResult("Bajo riesgo", 1);
        }
    } else {
        if (cinturaCentimetros >= 102) {
            llenarReferenciaCinturaByResult("Muy alto riesgo", 3);
        } else if (cinturaCentimetros >= 94 && cinturaCentimetros < 102) {
            llenarReferenciaCinturaByResult("Alto riesgo", 2);
        } else if (cinturaCentimetros < 94) {
            llenarReferenciaCinturaByResult("Bajo riesgo", 1);
        }
    }
}

function llenarReferenciaCinturaByResult(resultadoCintura, resultadoReferenciCintura) {
    document.getElementById("riesgoCintura").value = resultadoCintura;
    document.getElementById("idCatReferenciCintura").value = resultadoReferenciCintura;
}

function calcularDiagnosticoGenerico(edadUsuario, noRepeticiones, sexo, htmlTextValorIFC, htmlTextDxRepeticiones, htmlTextClasificacion) {
    var edad = parseInt(edadUsuario);
    var repeticiones = parseInt(noRepeticiones);
    if (edad >= 18 && edad <= 24) {
        llenarICFyDX(htmlTextValorIFC, htmlTextDxRepeticiones, htmlTextClasificacion, rangoEdades_18_A_24(repeticiones, sexo));
    } else if (edad >= 25 && edad <= 30) {
        llenarICFyDX(htmlTextValorIFC, htmlTextDxRepeticiones, htmlTextClasificacion, rangoEdades_25_A_30(repeticiones, sexo));
    } else if (edad >= 31 && edad <= 35) {
        llenarICFyDX(htmlTextValorIFC, htmlTextDxRepeticiones, htmlTextClasificacion, rangoEdades_31_A_35(repeticiones, sexo));
    } else if (edad >= 36 && edad <= 40) {
        llenarICFyDX(htmlTextValorIFC, htmlTextDxRepeticiones, htmlTextClasificacion, rangoEdades_36_A_40(repeticiones, sexo));
    } else if (edad >= 41 && edad <= 49) {
        llenarICFyDX(htmlTextValorIFC, htmlTextDxRepeticiones, htmlTextClasificacion, rangoEdades_41_A_49(repeticiones, sexo));
    } else if (edad >= 50 && edad <= 59) {
        llenarICFyDX(htmlTextValorIFC, htmlTextDxRepeticiones, htmlTextClasificacion, rangoEdades_50_A_59(repeticiones, sexo));
    } else if (edad >= 60) {
        llenarICFyDX(htmlTextValorIFC, htmlTextDxRepeticiones, htmlTextClasificacion, rangoEdades_60_O_MAS(repeticiones, sexo));
    }

}

function llenarICFyDX(htmlTextValorIFC, htmlTextDxRepeticiones, htmlTextClasificacion, resultado) {
    switch (resultado) {
        case 1:
            htmlTextValorIFC.value = 10;
            htmlTextDxRepeticiones.value = "Excelente";
            htmlTextClasificacion.value = resultado;
            break;
        case 2:
            htmlTextValorIFC.value = 8;
            htmlTextDxRepeticiones.value = "Bueno";
            htmlTextClasificacion.value = resultado;
            break;
        case 3:
            htmlTextValorIFC.value = 6;
            htmlTextDxRepeticiones.value = "Promedio"
            htmlTextClasificacion.value = resultado;
            break;
        case 4:
            htmlTextValorIFC.value = 4
            htmlTextDxRepeticiones.value = "Regular";
            htmlTextClasificacion.value = resultado;
            break;
        case 5:
            htmlTextValorIFC.value = 2
            htmlTextDxRepeticiones.value = "Bajo";
            htmlTextClasificacion.value = resultado;
            break;
        default:
            htmlTextValorIFC.value = ""
            htmlTextDxRepeticiones.value = ""
            htmlTextClasificacion.value = 0;
    }
}

function rangoEdades_18_A_24(noRepeticiones, sexo) {
    var result = 0;
    if ((noRepeticiones >= 28 && sexo == "MASCULINO") || (noRepeticiones >= 26 && sexo == "FEMENINO")) {
        result = 1;
    } else if (((noRepeticiones >= 23 && noRepeticiones <= 27) && sexo == "MASCULINO") || (noRepeticiones >= 22 && noRepeticiones <= 25 && sexo == "FEMENINO")) {
        result = 2;
    } else if (((noRepeticiones >= 18 && noRepeticiones <= 22) && sexo == "MASCULINO") || (noRepeticiones >= 17 && noRepeticiones <= 21 && sexo == "FEMENINO")) {
        result = 3;
    } else if (((noRepeticiones >= 13 && noRepeticiones <= 17) && sexo == "MASCULINO") || (noRepeticiones >= 12 && noRepeticiones <= 16 && sexo == "FEMENINO")) {
        result = 4;
    } else if (((noRepeticiones >= 0 && noRepeticiones <= 12) && sexo == "MASCULINO") || (noRepeticiones >= 0 && noRepeticiones <= 11 && sexo == "FEMENINO")) {
        result = 5;
    } else {
        result = 0;
    }
    return result;
}

function rangoEdades_25_A_30(noRepeticiones, sexo) {
    var result = 0;
    if ((noRepeticiones >= 26 && sexo == "MASCULINO") || (noRepeticiones >= 24 && sexo == "FEMENINO")) {
        result = 1;
    } else if (((noRepeticiones >= 22 && noRepeticiones <= 25) && sexo == "MASCULINO") || (noRepeticiones >= 21 && noRepeticiones <= 23 && sexo == "FEMENINO")) {
        result = 2;
    } else if (((noRepeticiones >= 17 && noRepeticiones <= 21) && sexo == "MASCULINO") || (noRepeticiones >= 16 && noRepeticiones <= 20 && sexo == "FEMENINO")) {
        result = 3
    } else if (((noRepeticiones >= 12 && noRepeticiones <= 16) && sexo == "MASCULINO") || (noRepeticiones >= 11 && noRepeticiones <= 15 && sexo == "FEMENINO")) {
        result = 4;
    } else if (((noRepeticiones >= 0 && noRepeticiones <= 11) && sexo == "MASCULINO") || (noRepeticiones >= 0 && noRepeticiones <= 10 && sexo == "FEMENINO")) {
        result = 5;
    } else {
        result = 0;
    }
    return result
}


function rangoEdades_31_A_35(noRepeticiones, sexo) {
    var result = 0;
    if ((noRepeticiones >= 24 && sexo == "MASCULINO") || (noRepeticiones >= 22 && sexo == "FEMENINO")) {
        result = 1;
    } else if (((noRepeticiones >= 21 && noRepeticiones <= 23) && sexo == "MASCULINO") || (noRepeticiones >= 18 && noRepeticiones <= 21 && sexo == "FEMENINO")) {
        result = 2;
    } else if (((noRepeticiones >= 16 && noRepeticiones <= 20) && sexo == "MASCULINO") || (noRepeticiones >= 15 && noRepeticiones <= 17 && sexo == "FEMENINO")) {
        result = 3;
    } else if (((noRepeticiones >= 11 && noRepeticiones <= 15) && sexo == "MASCULINO") || (noRepeticiones >= 10 && noRepeticiones <= 14 && sexo == "FEMENINO")) {
        result = 4;
    } else if (((noRepeticiones >= 0 && noRepeticiones <= 10) && sexo == "MASCULINO") || (noRepeticiones >= 0 && noRepeticiones <= 9 && sexo == "FEMENINO")) {
        result = 5;
    } else {
        result = 0;
    }
    return result;
}

function rangoEdades_36_A_40(noRepeticiones, sexo) {
    var result = 0;
    if ((noRepeticiones >= 22 && sexo == "MASCULINO") || (noRepeticiones >= 20 && sexo == "FEMENINO")) {
        result = 1;
    } else if (((noRepeticiones >= 18 && noRepeticiones <= 21) && sexo == "MASCULINO") || (noRepeticiones >= 16 && noRepeticiones <= 19 && sexo == "FEMENINO")) {
        result = 2;
    } else if (((noRepeticiones >= 15 && noRepeticiones <= 17) && sexo == "MASCULINO") || (noRepeticiones >= 12 && noRepeticiones <= 15 && sexo == "FEMENINO")) {
        result = 3;
    } else if (((noRepeticiones >= 10 && noRepeticiones <= 14) && sexo == "MASCULINO") || (noRepeticiones >= 9 && noRepeticiones <= 11 && sexo == "FEMENINO")) {
        result = 4;
    } else if (((noRepeticiones >= 0 && noRepeticiones <= 9) && sexo == "MASCULINO") || (noRepeticiones >= 0 && noRepeticiones <= 8 && sexo == "FEMENINO")) {
        result = 5;
    } else {
        result = 0;
    }
    return result;
}


function rangoEdades_41_A_49(noRepeticiones, sexo) {
    var result = 0;
    if ((noRepeticiones >= 20 && sexo == "MASCULINO") || (noRepeticiones >= 18 && sexo == "FEMENINO")) {
        result = 1;
    } else if (((noRepeticiones >= 16 && noRepeticiones <= 19) && sexo == "MASCULINO") || (noRepeticiones >= 15 && noRepeticiones <= 17 && sexo == "FEMENINO")) {
        result = 2;
    } else if (((noRepeticiones >= 12 && noRepeticiones <= 15) && sexo == "MASCULINO") || (noRepeticiones >= 11 && noRepeticiones <= 14 && sexo == "FEMENINO")) {
        result = 3;
    } else if (((noRepeticiones >= 9 && noRepeticiones <= 11) && sexo == "MASCULINO") || (noRepeticiones >= 8 && noRepeticiones <= 10 && sexo == "FEMENINO")) {
        result = 4;
    } else if (((noRepeticiones >= 0 && noRepeticiones <= 8) && sexo == "MASCULINO") || (noRepeticiones >= 0 && noRepeticiones <= 7 && sexo == "FEMENINO")) {
        result = 5;
    } else {
        result = 0;
    }
    return result;
}

function rangoEdades_50_A_59(noRepeticiones, sexo) {
    var result = 0;
    if ((noRepeticiones >= 18 && sexo == "MASCULINO") || (noRepeticiones >= 17 && sexo == "FEMENINO")) {
        result = 1;
    } else if (((noRepeticiones >= 15 && noRepeticiones <= 17) && sexo == "MASCULINO") || (noRepeticiones >= 14 && noRepeticiones <= 16 && sexo == "FEMENINO")) {
        result = 2;
    } else if (((noRepeticiones >= 11 && noRepeticiones <= 14) && sexo == "MASCULINO") || (noRepeticiones >= 11 && noRepeticiones <= 13 && sexo == "FEMENINO")) {
        result = 3;
    } else if (((noRepeticiones >= 8 && noRepeticiones <= 10) && sexo == "MASCULINO") || (noRepeticiones >= 7 && noRepeticiones <= 10 && sexo == "FEMENINO")) {
        result = 4;
    } else if (((noRepeticiones >= 0 && noRepeticiones <= 7) && sexo == "MASCULINO") || (noRepeticiones >= 0 && noRepeticiones <= 6 && sexo == "FEMENINO")) {
        result = 5;
    } else {
        result = 0;
    }
    return result;
}

function rangoEdades_60_O_MAS(noRepeticiones, sexo) {
    var result = 0;
    if ((noRepeticiones >= 17 && sexo == "MASCULINO") || (noRepeticiones >= 16 && sexo == "FEMENINO")) {
        result = 1;
    } else if (((noRepeticiones >= 14 && noRepeticiones <= 16) && sexo == "MASCULINO") || (noRepeticiones >= 13 && noRepeticiones <= 15 && sexo == "FEMENINO")) {
        result = 2;
    } else if (((noRepeticiones >= 10 && noRepeticiones <= 13) && sexo == "MASCULINO") || (noRepeticiones >= 10 && noRepeticiones <= 12 && sexo == "FEMENINO")) {
        result = 3;
    } else if (((noRepeticiones >= 7 && noRepeticiones <= 9) && sexo == "MASCULINO") || (noRepeticiones >= 6 && noRepeticiones <= 9 && sexo == "FEMENINO")) {
        result = 4;
    } else if (((noRepeticiones >= 0 && noRepeticiones <= 6) && sexo == "MASCULINO") || (noRepeticiones >= 0 && noRepeticiones <= 5 && sexo == "FEMENINO")) {
        result = 5;
    } else {
        result = 0;
    }
    return result;
}

function cargarDdlCatFlexibilidaMediciones() {
    var dropdownlList = document.getElementById("txtFlexibilidad");

    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServiceMediciones.asmx/CargarDdlFelexibilidad',
        dataType: 'json',
        data: JSON.stringify({}),
        success: function (data) {
            for (var i = 0; i < data.d.length; i++) {

                var option = document.createElement("option");
                option.text = data.d[i].DescCatFlexibilidad;
                option.value = data.d[i].IdCatFlexibilidad;

                dropdownlList.options.add(option);
            }
        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
        }
    });
}


function calculateICFDiagnosticoFlexibilidad(idCatFlexibilidad) {
    var txtValorICFFlexibilidad = document.getElementById("txtValorICFFlexibilidad");
    var txtDxFlexibilidad = document.getElementById("txtDxFlexibilidad");
    switch (parseInt(idCatFlexibilidad)) {
        case 1:
            txtValorICFFlexibilidad.value = 2;
            txtDxFlexibilidad.value = "Bajo";
            break;
        case 2:
            txtValorICFFlexibilidad.value = 4;
            txtDxFlexibilidad.value = "Regular";
            break;
        case 3:
            txtValorICFFlexibilidad.value = 6;
            txtDxFlexibilidad.value = "Promedio";
            break;
        case 4:
            txtValorICFFlexibilidad.value = 8;
            txtDxFlexibilidad.value = "Bueno";
            break;
        case 5:
            txtValorICFFlexibilidad.value = 10;
            txtDxFlexibilidad.value = "Excelente";
            break;
        default:
            txtValorICFFlexibilidad.value = "";
            txtDxFlexibilidad.value = "";
            break;
    }
}


function calculateGlucosa(glucosa) {
    var txtRefGlucosa = document.getElementById("txtRefGlucosa");
    var txtIdRefGlucosa = document.getElementById("txtIdRefGlucosa");

    if (parseInt(glucosa) < 100) {
        txtRefGlucosa.value = "Normal";
        txtIdRefGlucosa.value = 1;
    } else if (parseInt(glucosa) >= 100) {
        txtRefGlucosa.value = "Alta";
        txtIdRefGlucosa.value = 2;
    } else {
        txtRefGlucosa.value = "";
        txtIdRefGlucosa.value = "";
    }
}


function calculateColesterol(colesterol) {
    var txtRefColesterol = document.getElementById("txtRefColesterol");
    var txtIdRefColesterol = document.getElementById("txtIdRefColesterol");

    if (parseInt(colesterol) < 200) {
        txtRefColesterol.value = "Normal";
        txtIdRefColesterol.value = 1;
    } else if (parseInt(colesterol) >= 200) {
        txtRefColesterol.value = "Alta";
        txtIdRefColesterol.value = 2;
    } else {
        txtRefColesterol.value = "";
        txtIdRefColesterol.value = "";
    }

}

function calculateTrigliceridos(trigliceridos) {
    var txtRefTrigliceridos = document.getElementById("txtRefTrigliceridos");
    var txtIdRefTrigliceridos = document.getElementById("txtIdRefTrigliceridos");

    if (parseInt(trigliceridos) < 150) {
        txtRefTrigliceridos.value = "Normal";
        txtIdRefTrigliceridos.value = 1;
    } else if (parseInt(trigliceridos) >= 150) {
        txtRefTrigliceridos.value = "Alta";
        txtIdRefTrigliceridos.value = 2;
    } else {
        txtRefTrigliceridos.value = "";
        txtIdRefTrigliceridos.value = "";
    }
}


function calculateTensionesArteriales(tensionSistolicaUsuario, tensionDiastolicaUsuario) {
    var tensionSistolica = parseInt(tensionSistolicaUsuario);
    var tensionDiastolica = parseInt(tensionDiastolicaUsuario);
    var txtReferenciaArterial = document.getElementById("txtReferenciaArterial");
    var txtIdCatReferenciaTA = document.getElementById("txtIdCatReferenciaTA");

    if (tensionSistolica >= 130 || tensionDiastolica > 80) {
        txtReferenciaArterial.value = "Alto";
        txtIdCatReferenciaTA.value = 0;
    } else if ((tensionSistolica >= 120 && tensionSistolica < 130) || tensionDiastolica == 80) {
        txtReferenciaArterial.value = "Intermedio";
        txtIdCatReferenciaTA.value = 1;
    } else if (tensionSistolica < 120 || txtTensionDistolica < 80) {
        txtReferenciaArterial.value = "Bajo";
        txtIdCatReferenciaTA.value = 2;
    } else {
        txtReferenciaArterial.value = "";
        txtIdCatReferenciaTA.value = "";
    }
}


function calculateValorICFGeneral(iCFAbdominales, iCFLagartijas, iCFFlexibilidad, txtIRuffier) {
    var valorICFGeneral = 0;
    if (iCFAbdominales != "" && iCFLagartijas != "" && iCFFlexibilidad != "" && txtIRuffier != "") {
        valorICFGeneral = (((parseInt(iCFAbdominales) + parseInt(iCFLagartijas) + parseInt(iCFFlexibilidad)) / 3) + (parseFloat(txtIRuffier))) / 2;
        evaluarICFGeneral(valorICFGeneral.toFixed(1));
        document.getElementById("txtCalifICF").value = valorICFGeneral.toFixed(1);
    }
}

function evaluarICFGeneral(valorICFGeneral) {
    var txtReferencia = document.getElementById("txtReferencia");
    var txtReferenciaValor = document.getElementById("txtReferenciaValor");
    if (valorICFGeneral >= 9) {
        txtReferencia.value = "Excelente";
        txtReferenciaValor.value = 10;
    } else if (valorICFGeneral >= 7 && valorICFGeneral < 9) {
        txtReferencia.value = "Bueno";
        txtReferenciaValor.value = 8;
    } else if (valorICFGeneral >= 5 && valorICFGeneral < 7) {
        txtReferencia.value = "Promedio";
        txtReferenciaValor.value = 6;
    } else if (valorICFGeneral >= 3 && valorICFGeneral < 5) {
        txtReferencia.value = "Regular";
        txtReferenciaValor.value = 4;
    } else if (valorICFGeneral < 3) {
        txtReferencia.value = "Bajo";
        txtReferenciaValor.value = 2;
    } else {
        txtReferencia.value = "";
        txtReferenciaValor.value = "";
    }
}


function validaSesionColaboradorMediciones(modulo) {
    $(document).ready(function () {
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
                if (data.d == null) {
                    document.getElementById("pnlAlta").style.display = 'none';
                    document.getElementById("botonesAlta").style.display = 'none';
                    document.getElementById("pnlBusqueda").style.display = 'none';
                    document.getElementById("botonesModificacionMe").style.display = 'none!important';
                    document.getElementById("consultaImage").style.display = 'block';
                    //document.getElementById("mensajeColaborador").style.display = 'block';
                } else if (data.d != null && modulo == "Alta") {
                    document.getElementById("pnlAlta").style.display = 'block';
                    document.getElementById("botonesAlta").style.display = 'block';
                    document.getElementById("botonesModificacionMe").style.display = 'none!important';
                    document.getElementById("pnlBusqueda").style.display = 'none';
                    document.getElementById("txtSexoHidden").value = data.d.DescGenero;
                    llenaInstrucciones(data.d.DescGenero);
                    document.getElementById("txtEdadHidden").value = data.d.Edad;
                    cargarPesoTallaSiExiste(data);
                    cargarPreLlenado(data);
                } else if (data.d != null && modulo == "Consulta") {
                    document.getElementById("pnlAlta").style.display = 'none';
                    document.getElementById("botonesAlta").style.display = 'none';
                    document.getElementById("pnlBusqueda").style.display = 'block';
                    document.getElementById("botonesModificacionMe").style.display = 'none!important';
                    obtenerDatosMedicionesTabla(data.d.IdEmpleado);
                } else if (data.d != null && modulo == "Modificaciones") {
                    document.getElementById("txtSexoHidden").value = data.d.DescGenero;
                    llenaInstrucciones(data.d.DescGenero);
                    document.getElementById("txtEdadHidden").value = data.d.Edad;
                    document.getElementById("pnlBusqueda").style.display = 'block';
                    document.getElementById("botonesAlta").style.display = 'none!important';
                    document.getElementById("pnlAlta").style.display = 'none';
                    document.getElementById("botonesModificacionMe").style.display = 'none';
                    obtenerDatosMedicionesTabla(data.d.IdEmpleado)
                }
            },
            error: function (err) {
            }
        });
    });

}

function obtenerDatosMedicionesTabla(idEmpleado) {
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServiceMediciones.asmx/obtenerDatosMedicionesPorIdEmpleado',
        dataType: 'json',
        data: JSON.stringify({ idEmpleado: idEmpleado }),
        success: function (data) {
            if (data != null) {
                llenaTablaMediciones(JSON.stringify(data));
            } else {

            }

        },
        error: function (err) {
        }
    });
}

function llenaTablaMediciones(data) {
    var parametros = validaModuloQuema();
    cursor = "style=cursor:pointer;";
    var datajson = JSON.parse(data);
    $("#tablaMediciones").DataTable().clear();
    var length = Object.keys(datajson.d).length;
    for (var i = 0; i < length; i++) {
        var medicion = datajson.d[i];
        var newRow = "<span " + cursor + " ><img src=" + parametros[0] + " onclick=" + parametros[1] + "(" + medicion.IdMediciones + ");" + "></span>";
        var imcReferencia = referenciaImc(medicion.imc);
        $('#tablaMediciones').dataTable().fnAddData([
          medicion.IdMediciones,
          medicion.FechaMedicion,
          medicion.medico,
          imcReferencia,
          medicion.referenciaGeneral,
          medicion.referenciaColesterol,
          medicion.referenciaGlucosa,
          medicion.referenciaTri,
          newRow
        ]);
    }
    document.getElementById("ocultaTabla").style.display = 'block';
}



function llenaInstrucciones(genero) {
    if (genero == "MASCULINO") {
        document.getElementById("instruccionesLagartijas").innerHTML = "Colocarse apoyados con la punta de los pies y las palmas de las manos en el suelo separadas a la anchura de los hombros. " +
             "Inicia flexionando los brazos hasta un ángulo de 90º, mantén la vista al suelo y el cuerpo rígido en cada ejecución."
    } else {
        document.getElementById("instruccionesLagartijas").innerHTML = "Deben colocarse apoyando las rodillas y las palmas de las manos en el suelo separadas a la anchura de los hombros. " +
            "Se inicia realizando la flexión de brazos hasta un ángulo de 90°, cuidando mantener la vista hacia el suelo. El cuerpo deberá mantenerse rígido durante toda la ejecución."
    }

}

function cargarPesoTallaSiExiste(empleado) {

    parametros[0] = empleado.d.nombres;
    parametros[1] = empleado.d.ApellidoPaterno;
    parametros[2] = empleado.d.ApellidoMaterno;
    parametros[3] = empleado.d.noColaborador;
    parametros[4] = empleado.d.IdEmpleado;
 
    var txtCintura = document.getElementById("txtCintura");


    $(document).ready(function () {
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceMediciones.asmx/cargarPesoTallaSiExiste',
            dataType: 'json',
            data: JSON.stringify({ parametros: parametros }),
            success: function (data) {               
             
                txtCintura.value = data.d.CincunferenciaCintura;
                calcularReferenciaCintura(data.d.CincunferenciaCintura, empleado.d.DescGenero);
             
            },
            error: function (err) {
            }
        });
    });


}

function cargarPreLlenado(empleado) {


    var IdEmpleado = empleado.d.IdEmpleado;
    var txtEstatura = document.getElementById("txtEstatura");
    var txtPeso = document.getElementById("txtPeso");   
    var txtGlucosa = document.getElementById("txtGlucosa");
    var txtColesterol = document.getElementById("txtColesterol");
    var txtTrigliceridos = document.getElementById("txtTrigliceridos");

    $(document).ready(function () {
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceMediciones.asmx/cargarPreLlenado',
            dataType: 'json',
            data: JSON.stringify({ IdEmpleado: IdEmpleado }),
            success: function (data) {
                txtPeso.value = data.d.Peso;
                txtEstatura.value = data.d.Talla;
                txtGlucosa.value = data.d.Glucosa;
                txtColesterol.value = data.d.Colesterol;
                txtTrigliceridos.value = data.d.Trigliceridos;
                calculateGlucosa(data.d.Glucosa);
                calculateColesterol(data.d.Colesterol);
                calculateTrigliceridos(data.d.Trigliceridos);
                calculateIMC(data.d.Talla, data.d.Peso);
            },
            error: function (err) {
            }
        });
    });


}









