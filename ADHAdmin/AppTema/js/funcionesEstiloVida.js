function CalculaEstiloVida() {
    var IMCT = CalcularIMCEV();
    var TABT = CalcularPuntajeFuma();
    var EJET = CalcularPuntajeEjercicio();
    var DITT = CalcularPuntajeDieta();
    var MEDT = calcularMedidas();

    //alert("IMCT " + IMCT);
    //alert("TABT " + TABT);
    //alert("EJET " + EJET);
    //alert("DITT " + DITT);
    //alert("MEDT " + MEDT);

    var NVLT = parseInt(IMCT) + parseInt(TABT) + parseInt(EJET) + parseInt(DITT) + parseInt(MEDT);
    //var calculo = calculo + codificacion;
    var resultado = (NVLT / 14) * 10;
    //var resultado = document.getElementById('ContentPlaceHolder1_txtCalificacion').value;
    resultado = parseFloat(resultado);
    var ResultadoTotal = resultado;
    document.getElementById('ContentPlaceHolder1_txtCalificacion').value = parseFloat(ResultadoTotal).toFixed(1);

    if (parseFloat(ResultadoTotal).toFixed(1) <= 5) {
        document.getElementById('DivResultadoTotal').className = 'col-md-4 alta';
        document.getElementById('DivResultadoTotal').innerHTML = 'Riesgo alto';
    }
    if (parseFloat(ResultadoTotal).toFixed(1) > 5 && parseFloat(ResultadoTotal).toFixed(1) <= 7) {
        document.getElementById('DivResultadoTotal').className = 'col-md-4 intermedio';
        document.getElementById('DivResultadoTotal').innerHTML = 'Riesgo medio';
    }
    if (parseFloat(ResultadoTotal).toFixed(1) > 7) {
        document.getElementById('DivResultadoTotal').className = 'col-md-4 bajo';
        document.getElementById('DivResultadoTotal').innerHTML = 'Riesgo bajo';
    }
}

function CalcularIMCEV() {
    var IMC = 0.0;
    var codificacion = 0;
    var Talla = document.getElementById('ContentPlaceHolder1_1').value;
    var Peso = document.getElementById('ContentPlaceHolder1_2').value;

    if (Peso != "" && Talla != "" && Peso != 0 && Talla != 0) {
        var NuevaTalla = (parseFloat(Talla) * parseFloat(Talla));
        IMC = (parseFloat(Peso) / NuevaTalla).toFixed(2);
        document.getElementById('ContentPlaceHolder1_3').value = IMC;

        if (IMC >= 30) {
            codificacion = 0;
            document.getElementById('DivResultado').className = 'normal';
            document.getElementById('DivResultado').innerHTML = 'Obesidad';
        }
        if (IMC >= 25 && IMC < 30) {
            codificacion = 1;
            document.getElementById('DivResultado').className = 'normal';
            document.getElementById('DivResultado').innerHTML = 'Sobrepeso';
        }
        if (IMC > 15.5 && IMC < 25) {
            codificacion = 2;
            document.getElementById('DivResultado').className = 'normal';
            document.getElementById('DivResultado').innerHTML = 'Peso normal';
        }
        if (IMC <= 15.5) {
            codificacion = 0;
            document.getElementById('DivResultado').className = 'normal';
            document.getElementById('DivResultado').innerHTML = 'Peso bajo';
        }
        //alert("IMC " + codificacion);
        return codificacion;
    } else {
        if (Peso == "" && Talla == "") {
            document.getElementById('ContentPlaceHolder1_1').value = "";
            document.getElementById('ContentPlaceHolder1_2').value = "";
            document.getElementById('ContentPlaceHolder1_3').value = "";
            document.getElementById('DivResultado').className = 'bajo';
            document.getElementById('DivResultado').innerHTML = 'Riesgo bajo';
        }
        return codificacion;
    }
}

function CalcularPuntajeFuma() {
    var elementosFuma = document.getElementsByName('ctl00$ContentPlaceHolder1$4');
    var valorFuma = "";
    var codificacion = 0;
    for (var x = 0; x < elementosFuma.length; x++) {
        if (elementosFuma[x].checked) {
            valorFuma = elementosFuma[x].value;
        }
    }
    if (valorFuma != "") {
        var id = valorFuma.split("-")[0];
        codificacion = valorFuma.split("-")[1];
    }

    return codificacion;
}

function CalcularPuntajeEjercicio() {
    var codificacion = 0;
    var actividadModerada = document.getElementById('ContentPlaceHolder1_5-7').value;
    var actividadVigorosa = document.getElementById('ContentPlaceHolder1_5-8').value;

    if (actividadModerada == "") {
        actividadModerada = 0;
    }
    if (actividadVigorosa == "") {
        actividadVigorosa = 0;
    }

    var actividadTotal = (parseInt(actividadModerada) + parseInt(actividadVigorosa));

    if (parseInt(actividadTotal) == 0) {
        codificacion = 0;
    }
    if ((parseInt(actividadModerada) > 0 && parseInt(actividadModerada) <= 149) ||
        (parseInt(actividadVigorosa) > 0 && parseInt(actividadVigorosa) <= 74) ||
        (parseInt(actividadTotal) > 0 && parseInt(actividadTotal) <= 149)) {
        codificacion = 1;
    }
    if (parseInt(actividadModerada) >= 150 || parseInt(actividadVigorosa) >= 75 || parseInt(actividadTotal) >= 150) {
        codificacion = 2;
    }

    return codificacion;
}

function CalcularPuntajeDieta() {
    var codificacion = 0;
    var FrutasVerduras = calcularPuntosFrutasVerduras();
    var Pescado = calcularPuntosPescado();
    var Cereales = calcularPuntosCerealesIntegrales();
    var Bebidas = calcularPuntosBebidas();
    var Sodio = calcularPuntosSodio();

    var total = (parseInt(FrutasVerduras) + parseInt(Pescado) + parseInt(Cereales) + parseInt(Bebidas) + parseInt(Sodio))

    if (total <= 1) {
        codificacion = 0;
    }
    if (total >= 2 && total <= 3) {
        codificacion = 1;
    }
    if (total >= 4) {
        codificacion = 2;
    }

    return codificacion;
}

function calcularPuntosFrutasVerduras() {
    var codificacion = 0;
    var total = 0;
    var verduras = document.getElementById('ContentPlaceHolder1_6').value;
    var frutas = document.getElementById('ContentPlaceHolder1_7').value;

    if (verduras != "" && frutas != "") {
        total = parseInt(verduras.split("-")[1]) + parseInt(frutas.split("-")[1]);
    } else {
        total = 0;
    }

    if (total > 4) {
        codificacion = 1;
    } else {
        codificacion = 0;
    }

    return codificacion;
}

function calcularPuntosPescado() {
    var codificacion = 0;
    var pescado = document.getElementById('ContentPlaceHolder1_8').value;

    if (pescado != "") {
        if (parseInt(pescado.split("-")[1]) >= 2) {
            codificacion = 1;
        } else {
            codificacion = 0;
        }
    } else {
        codificacion = 0;
    }

    return codificacion;
}

function calcularPuntosCerealesIntegrales() {
    var codificacion = 0;
    var Cereales = document.getElementById('ContentPlaceHolder1_9').value;

    if (Cereales != "") {
        if (parseInt(Cereales.split("-")[1]) >= 3) {
            codificacion = 1;
        } else {
            codificacion = 0;
        }
    } else {
        codificacion = 0;
    }

    return codificacion;
}

function calcularPuntosBebidas() {
    var BebidasCodificacion = 0;
    var Bebidas = document.getElementById('ContentPlaceHolder1_10').value;

    if (Bebidas != "") {
        BebidasCodificacion = Bebidas.split("-")[1];
        if (BebidasCodificacion < 1) {
            BebidasCodificacion = 1;
        } else if (BebidasCodificacion >= 1) {
            BebidasCodificacion = 0;
        }
    } else {
        BebidasCodificacion = 0;
    }
    //alert("calcularPuntosBebidas " + BebidasCodificacion);

    return BebidasCodificacion;
}

function calcularPuntosSodio() {
    var codificacion = 0;
    var Sodio = document.getElementById('ContentPlaceHolder1_11');
    var ListSodio = Sodio.getElementsByTagName('input');
    var respuestas = "";

    for (var x = 0; x < ListSodio.length; x++) {
        if (ListSodio[x].checked) {
            codificacion = 1;
            respuestas += ListSodio[x].value.split("-")[0] + ",";
        }
    }

    //alert("calcularPuntosSodio " + codificacion);
    document.getElementById('ContentPlaceHolder1_hfSodio').value = respuestas;

    return codificacion;
}

function calcularMedidas() {
    var colesterol = calcularColesterol();
    var glucosa = calcularGlucosa();
    var tensiones = calcularTension();
    var codificacion = (parseInt(colesterol) + parseInt(glucosa) + parseInt(tensiones));
    //LimpiarResultadoAnterior(codificacion, 'ContentPlaceHolder1_hfMedidas');
    return codificacion;
    //CalcularResultadoTotal();
}

function calcularColesterol() {
    var codificacion = 0;
    var Colesterol = "";

    Colesterol = document.getElementById('ContentPlaceHolder1_12').value;

    if (parseInt(Colesterol) >= 240 || Colesterol == "") {
        codificacion = 0;
    }
    if (parseInt(Colesterol) >= 200 && parseInt(Colesterol) < 240) {
        codificacion = 1;
    }
    if (parseInt(Colesterol) < 200) {
        codificacion = 2;
    }

    //alert("calcularColesterol " + codificacion);
    return codificacion;
}

function calcularGlucosa() {
    var codificacion = 0;
    var Glucosa = "";
    Glucosa = document.getElementById('ContentPlaceHolder1_13').value;
    if (parseInt(Glucosa) >= 126 || Glucosa == "") {
        codificacion = 0;
    }
    if (parseInt(Glucosa) >= 100 && parseInt(Glucosa) < 126) {
        codificacion = 1;
    }
    if (parseInt(Glucosa) < 100) {
        codificacion = 2;
    }

    //alert("calcularGlucosa " + codificacion);
    return codificacion;
}

function calcularTension() {
    //alert();
    var codificacion = 0;
    var TAD = document.getElementById('ContentPlaceHolder1_15').value;
    var TAS = document.getElementById('ContentPlaceHolder1_14').value;
    //alert(TAD);
    //alert(TAS);

    if (TAD != "" && TAS != "") {
        if (parseInt(TAS) >= 130 || parseInt(TAD) > 80) {
            codificacion = 0;
        }
        if ((parseInt(TAS) < 130 && parseInt(TAS) >= 120) || parseInt(TAD) == 80) {
            codificacion = 1;
        }
        if (parseInt(TAS) < 120 && parseInt(TAD) < 80) {
            codificacion = 2;
        }
    } else {
        codificacion = 0;
    }

    //alert("calcularTension " + codificacion);
    return codificacion;
}

function BloquearColesterolGlucosa() {
    var colesterol = document.getElementById('ContentPlaceHolder1_12-Desconocido');
    if (colesterol.checked) {
        document.getElementById('ContentPlaceHolder1_12').disabled = true;
        document.getElementById('ContentPlaceHolder1_12').value = "";
    } else {
        document.getElementById('ContentPlaceHolder1_12').disabled = false;
    }

    var glucosa = document.getElementById('ContentPlaceHolder1_13-Desconocido');
    if (glucosa.checked) {
        document.getElementById('ContentPlaceHolder1_13').disabled = true;
        document.getElementById('ContentPlaceHolder1_13').value = "";
    } else {
        document.getElementById('ContentPlaceHolder1_13').disabled = false;
    }
    CalculaEstiloVida();
}

function BloquearTensionArterial() {
    var tensionArterial = document.getElementById('ContentPlaceHolder1_TADesconocido');

    if (tensionArterial.checked) {
        document.getElementById('ContentPlaceHolder1_15').disabled = true;
        document.getElementById('ContentPlaceHolder1_14').disabled = true;
        document.getElementById('ContentPlaceHolder1_15').value = "";
        document.getElementById('ContentPlaceHolder1_14').value = "";
    } else {
        document.getElementById('ContentPlaceHolder1_15').disabled = false;
        document.getElementById('ContentPlaceHolder1_14').disabled = false;
    }
    CalculaEstiloVida();
}

function BloquearCamposEjercicio() {
    var check = document.getElementById('ContentPlaceHolder1_NoRealiza');
    if (check.checked) {
        document.getElementById('ContentPlaceHolder1_5-7').value = "";
        document.getElementById('ContentPlaceHolder1_5-8').value = "";
        document.getElementById('ContentPlaceHolder1_5-7').disabled = true;
        document.getElementById('ContentPlaceHolder1_5-8').disabled = true;
        //CalcularPuntajeEjercicio();
        CalculaEstiloVida();
    } else {
        document.getElementById('ContentPlaceHolder1_5-7').disabled = false;
        document.getElementById('ContentPlaceHolder1_5-8').disabled = false;
    }
}

function LimpiarResultadoAnterior(codificacion, hiddenField) {
    document.getElementById('ContentPlaceHolder1_txtCalificacion').value = 0;
    var calculo = (codificacion / 14) * 10;
    var valorAnterior = document.getElementById(hiddenField.toString()).value;

    if (parseFloat(valorAnterior) > 0) {
        var ResultadoAnterior = document.getElementById(hiddenField.toString()).value;
        var ResultadoActual = document.getElementById('ContentPlaceHolder1_txtCalificacion').value;
        var total = parseFloat(ResultadoActual) - parseFloat(ResultadoAnterior);
        if (parseFloat(total) <= 0) {
            total = 0;
        }
        document.getElementById('ContentPlaceHolder1_txtCalificacion').value = parseFloat(total).toFixed(3);
        document.getElementById(hiddenField).value = parseFloat(calculo).toFixed(3);
    }
    else {
        document.getElementById(hiddenField).value = parseFloat(calculo).toFixed(3);
    }
}