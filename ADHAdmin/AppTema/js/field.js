var rouma = 1;
function actividad_fields() {

    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    if (modulo == 1) {
        var empresaActividad1 = document.getElementById("empresaActividad" + rouma).value;
        var puestoActividad1 = document.getElementById("puestoActividad" + rouma).value;
        var tiempoActividad1 = document.getElementById("tiempoActividad" + rouma).value;
        var antecedenteActividad1 = document.getElementById("antecedenteActividad" + rouma).value;

        if (empresaActividad1 == "") {
            muestraMensajeGeneral("La empresa de la ficha " + rouma + " es obligatorio.", btnGuardar);
            return false;
        } else if (puestoActividad1 == "") {
            muestraMensajeGeneral("El puesto de la ficha " + rouma + " es obligatorio.", btnGuardar);
            return false;
        } else if (tiempoActividad1 == "") {
            muestraMensajeGeneral("El tiempo que trabajó de la ficha " + rouma + " es obligatorio.", btnGuardar);
            return false;
        } else if (antecedenteActividad1 == "") {
            muestraMensajeGeneral("El Antecedente R.T o E.P. de la ficha " + rouma + "  es obligatorio.", btnGuardar);
            return false;
        } else {
            rouma++;
            var objTo = document.getElementById('actividad_fields')

            var divtest = document.createElement("div");
            divtest.setAttribute("class", "removeclass" + rouma);
            var rdiv = 'removeclass' + rouma;
            divtest.innerHTML = '<div class="actividad-laboral tableMore row col-12 col-lg-10 p-0 m-auto"><div class="col-12 col-md-3 p-0"> <div class="d-flex align-items-center justify-content-center text-center col-12 table-title colorWhite"> Empresa </div><div class="col-12 table-text"> <input id="empresaActividad' + rouma + '" maxlength="50" name="empresaActividad[]" value="" placeholder="Ingresa dato" class="form-control campos_importantes"> </div></div><div class="col-12 col-md-3 p-0"> <div class="d-flex align-items-center justify-content-center text-center col-12 table-title colorWhite"> Puesto </div><div class="col-12 table-text"> <input id="puestoActividad' + rouma + '" maxlength="50" name="puestoActividad[]" value="" placeholder="Ingresa dato" class="form-control campos_importantes"> </div></div><div class="col-12 col-md-3 p-0"> <div class="d-flex align-items-center justify-content-center text-center col-12 table-title colorWhite"> Tiempo que trabajó </div><div class="col-12 table-text"> <input id="tiempoActividad' + rouma + '" maxlength="50" name="tiempoActividad[]" value="" placeholder="Ingresa dato" class="form-control campos_importantes"> </div></div><div class="col-12 col-md-3 p-0"> <div class="d-flex align-items-center justify-content-center text-center col-12 table-title colorWhite"> Antecedente R.T o E.P. </div><div class="col-12 table-text"> <input id="antecedenteActividad' + rouma + '" maxlength="50" name="antecedenteActividad[]" value="" placeholder="Ingresa dato" class="form-control campos_importantes"> </div></div><button type="button" onclick="remove_actividad_fields(' + rouma + ');  countMenos();" class="btn deleteTabla ">X</button></div>';
            countMas();
            objTo.appendChild(divtest)
            return true;
        }
    } else {
        rouma++;
        var objTo = document.getElementById('actividad_fields')

        var divtest = document.createElement("div");
        divtest.setAttribute("class", "removeclass" + rouma);
        var rdiv = 'removeclass' + rouma;
        divtest.innerHTML = '<div class="actividad-laboral tableMore row col-12 col-lg-10 p-0 m-auto"><div class="col-12 col-md-3 p-0"> <div class="d-flex align-items-center justify-content-center text-center col-12 table-title colorWhite"> Empresa </div><div class="col-12 table-text"> <input id="empresaActividad' + rouma + '" maxlength="50" name="empresaActividad[]" value="" placeholder="Ingresa dato" class="form-control campos_importantes"> </div></div><div class="col-12 col-md-3 p-0"> <div class="d-flex align-items-center justify-content-center text-center col-12 table-title colorWhite"> Puesto </div><div class="col-12 table-text"> <input id="puestoActividad' + rouma + '" maxlength="50" name="puestoActividad[]" value="" placeholder="Ingresa dato" class="form-control campos_importantes"> </div></div><div class="col-12 col-md-3 p-0"> <div class="d-flex align-items-center justify-content-center text-center col-12 table-title colorWhite"> Tiempo que trabajó </div><div class="col-12 table-text"> <input id="tiempoActividad' + rouma + '" maxlength="50" name="tiempoActividad[]" value="" placeholder="Ingresa dato" class="form-control campos_importantes"> </div></div><div class="col-12 col-md-3 p-0"> <div class="d-flex align-items-center justify-content-center text-center col-12 table-title colorWhite"> Antecedente R.T o E.P. </div><div class="col-12 table-text"> <input id="antecedenteActividad' + rouma + '" maxlength="50" name="antecedenteActividad[]" value="" placeholder="Ingresa dato" class="form-control campos_importantes"> </div></div><button type="button" onclick="remove_actividad_fields(' + rouma + ');  countMenos();" class="btn deleteTabla ">X</button></div>';
        countMas();
        objTo.appendChild(divtest)
        return true;
    }
}
function remove_actividad_fields(rid) {

    $('.removeclass' + rid).remove();
}


function countMas() {
    var existeRegistroCount = document.getElementById("idCountExposicionTrabajo").value;
    var suma = 0;
    if (existeRegistroCount == 4) {
        document.getElementById("IdAgregarRegistroExposicion").style.display = 'none';

    }
    suma = parseInt(existeRegistroCount) + 1;
    document.getElementById("idCountExposicionTrabajo").value = suma;
}

function countMenos() {
    var menos = 0;
    var countRegistro = document.getElementById("idCountExposicionTrabajo").value;
    menos = parseInt(countRegistro) - 1;

    if (countRegistro == 5) {
        document.getElementById("IdAgregarRegistroExposicion").style.display = 'block';
    }

    document.getElementById("idCountExposicionTrabajo").value = menos;
}

 