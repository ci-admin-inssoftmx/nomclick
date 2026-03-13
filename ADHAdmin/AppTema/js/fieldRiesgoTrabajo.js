var rooom = 1;
var rooomadd = 1;
function enfermedad_fields() {
   
    var exitevalidoEnfermedadG = false;
    var countFichaEnfermedad = document.getElementById("idCountIncapacidadEnfermedad").value; //Valor de las fichas agregadas

    for (var i = rooom; i >= 1; i--) { //recorro todas las posiciones que se han agregado

        if (document.getElementById('siEnfermedad' + i) != null) {    //Valida si existe el control
            var siEnfermedadG = document.getElementById("siEnfermedad" + i);

            if (siEnfermedadG.checked) {    //Valido que este seleccionado en "SI"

                var diagnosticoEnfermedad1 = document.getElementById("diagnosticoEnfermedad" + i).value;
                var InvalidezEnfermedad1 = document.getElementById("InvalidezEnfermedad" + i).value;
                var anoEnfermedad1 = document.getElementById("anoEnfermedad" + i).value;
                var duracionEnfermedad1 = document.getElementById("duracionEnfermedad" + i).value;
                var descripcionEnfermedad1 = document.getElementById("descripcionEnfermedad" + i).value;

                if (diagnosticoEnfermedad1 == "") {
                    muestraMensajeGeneral("El diagnóstico de la ficha " + countFichaEnfermedad + " es obligatorio.", btnGuardar);
                    return false;
                    break;
                } else if (InvalidezEnfermedad1 == "") {
                    muestraMensajeGeneral("La invalidez de la ficha " + countFichaEnfermedad + " es obligatorio.", btnGuardar);
                    return false;
                    break;
                } else if (anoEnfermedad1 == "") {
                    muestraMensajeGeneral("La fecha de la ficha " + countFichaEnfermedad + " es obligatorio.", btnGuardar);
                    return false;
                    break;
                } else if (duracionEnfermedad1 == "") {
                    muestraMensajeGeneral("La duración de la ficha " + countFichaEnfermedad + " es obligatorio.", btnGuardar);
                    return false;
                    break;
                } else if (descripcionEnfermedad1 == "") {
                    muestraMensajeGeneral("La descripción de la evolución de la ficha " + countFichaEnfermedad + " es obligatorio.", btnGuardar);
                    return false;
                    break;
                }
                else {
                    countFichaEnfermedad = countFichaEnfermedad - 1;
                    exitevalidoEnfermedadG = true;
                }

            }
            else {
                muestraMensajeGeneral("Seleccionar Si de la ficha " + countFichaEnfermedad + " es obligatorio.", btnGuardar);
                exitevalidoEnfermedadG = false;
                break;
            }
        }
    }

    if (exitevalidoEnfermedadG) {
        rooom++;
        var objTo = document.getElementById('enfermedad_fields')
        var divtest = document.createElement("div");
        divtest.setAttribute("class", "d-flex justify-content-center removeclass" + rooom);
        var rdiv = 'removeclass' + rooom;
        divtest.innerHTML = '<div class="tableMore contorno_formulario col-11 spaceForm"> <div class="d-flex flex-wrap"> <div class="col-auto form-group radioBtnHistoria"> <input type="radio" id="noEnfermedad' + rooom + '" name="tipoEnfermedadSino' + rooom + '" value="0" checked="checked" onclick="disableIncapacidades(\'eg\', true , ' + rooom + ', true)"> <label>No</label> </div><div class="col-auto form-group radioBtnHistoria"> <input type="radio" id="siEnfermedad' + rooom + '" name="tipoEnfermedadSino' + rooom + '" value="1" onclick="disableIncapacidades(\'eg\', false , ' + rooom + ', false)"> <label>Si</label> </div></div><div class="d-flex"> <div class="col-12 col-md-4 form-group"> <label>Diagnóstico:</label> <input id="diagnosticoEnfermedad' + rooom + '" maxlength="300" placeholder="Describe diagnóstico" class="col-12 form-control"  name="diagnosticoEnfermedad[]" value="" onkeyup="this.value = soloLetrasNumerosEspaciosGionesComasAcentos(this.value);"/> </div><div class="col-12 col-md-3 form-group"> <label>Invalidez:</label> <input id="InvalidezEnfermedad' + rooom + '" maxlength="40" placeholder="Describe invalidez" class="col-12 form-control"  name="InvalidezEnfermedad[]" value="" onkeyup="this.value = soloLetrasNumerosEspaciosGionesComasAcentos(this.value);"/> </div><div class="col-12 col-md-4 form-group"> <label>Fecha:</label>  <div id="dateTimePickerIncapacidadMas' + rooom + '"> <input id="anoEnfermedad' + rooom + '" name="anoEnfermedad[]" maxlength="10" value="" placeholder="dd/MM/yyyy" class="col-12 form-control"/>  <span class="add-on"><i class="fa fa-calendar" data-date-icon="fa fa-calendar"></i> </span> </div> </div></div><div class="d-flex"> <div class="col-12 col-md-4 form-group"> <label>Duración:</label> <input id="duracionEnfermedad' + rooom + '" maxlength="10" name="duracionEnfermedad[]" value="" placeholder="Duración" class="col-12 form-control"/> </div><div class="col-12 col-md-6 form-group"> <label>Descripción de la evolución:</label> <textarea id="descripcionEnfermedad' + rooom + '" maxlength="300" name="descripcionEnfermedad[]" value="" placeholder="Descripción de la evolución" class="col-12 form-control"></textarea> </div></div>   <button type="button" onclick="remove_enfermedad_fields(' + rooom + '); countMenosEnfermedad();" class="btn deleteTabla ">X</button></div>';
        countMasEnfermedad();
        objTo.appendChild(divtest)
        disableIncapacidades("eg", true, rooom, false);

        return true;
    }      
    return true;
}

function enfermedad_fields_add() {
    rooomadd++;
    var objTo = document.getElementById('enfermedad_fields')
    var divtest = document.createElement("div");
    divtest.setAttribute("class", "d-flex justify-content-center removeclass" + rooomadd);
    var rdiv = 'removeclass' + rooomadd;                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                 
    divtest.innerHTML = '<div class="tableMore contorno_formulario col-11 spaceForm"> <div class="d-flex flex-wrap"> <div class="col-auto form-group radioBtnHistoria"> <input type="radio" id="noEnfermedad' + rooomadd + '" name="tipoEnfermedadSino' + rooomadd + '" value="0" checked="checked" onclick="disableIncapacidades(\'eg\', true , ' + rooomadd + ', true)"> <label>No</label> </div><div class="col-auto form-group radioBtnHistoria"> <input type="radio" id="siEnfermedad' + rooomadd + '" name="tipoEnfermedadSino' + rooomadd + '" value="1" onclick="disableIncapacidades(\'eg\', false , ' + rooomadd + ', false)"> <label>Si</label> </div></div><div class="d-flex"> <div class="col-12 col-md-4 form-group"> <label>Diagnóstico:</label> <input id="diagnosticoEnfermedad' + rooomadd + '" maxlength="300" placeholder="Describe diagnóstico" class="col-12 form-control"  name="diagnosticoEnfermedad[]" value="" onkeyup="this.value = soloLetrasNumerosEspaciosGionesComasAcentos(this.value);"/> </div><div class="col-12 col-md-3 form-group"> <label>Invalidez:</label> <input id="InvalidezEnfermedad' + rooomadd + '" maxlength="40" placeholder="Describe invalidez" class="col-12 form-control"  name="InvalidezEnfermedad[]" value="" onkeyup="this.value = soloLetrasNumerosEspaciosGionesComasAcentos(this.value);"/> </div><div class="col-12 col-md-4 form-group"> <label>Fecha:</label>  <div id="dateTimePickerIncapacidadMas' + rooomadd + '"> <input id="anoEnfermedad' + rooomadd + '" name="anoEnfermedad[]" maxlength="10" value="" placeholder="dd/MM/yyyy" class="col-12 form-control"/>  <span class="add-on"> <i class="fa fa-calendar" data-date-icon="fa fa-calendar"></i> </span></div> </div></div><div class="d-flex"> <div class="col-12 col-md-4 form-group"> <label>Duración:</label> <input id="duracionEnfermedad' + rooomadd + '" maxlength="10" name="duracionEnfermedad[]" value="" placeholder="Duración" class="col-12 form-control"/> </div><div class="col-12 col-md-6 form-group"> <label>Descripción de la evolución:</label> <textarea id="descripcionEnfermedad' + rooomadd + '" maxlength="300" name="descripcionEnfermedad[]" value="" placeholder="Descripción de la evolución" class="col-12 form-control"></textarea> </div></div>   <button type="button" onclick="remove_enfermedad_fields(' + rooomadd + '); countMenosEnfermedad();" class="btn deleteTabla ">X</button></div>';
    countMasEnfermedad();
    objTo.appendChild(divtest);
    disableIncapacidades("eg", true, rooomadd, false);
    rooom = rooomadd;
    return true;
}

function remove_enfermedad_fields(rid) {
 
    $('.removeclass' + rid).remove();
}


function countMasEnfermedad() {
    var existeRegistroCount = document.getElementById("idCountIncapacidadEnfermedad").value;

    var suma = 0;
    if (existeRegistroCount == 4) {
        document.getElementById("IdAgregarRegistroEnfermedad").style.display = 'none';

    }
    suma = parseInt(existeRegistroCount) + 1;
    document.getElementById("idCountIncapacidadEnfermedad").value = suma;
}

function countMenosEnfermedad() {
    var menos = 0;
    var countRegistro = document.getElementById("idCountIncapacidadEnfermedad").value;
    menos = parseInt(countRegistro) - 1;

    if (countRegistro == 5) {
        document.getElementById("IdAgregarRegistroEnfermedad").style.display = 'block';
    }

    document.getElementById("idCountIncapacidadEnfermedad").value = menos;
}

function enfermedad_fields_siguiente() {   
    var exitevalidoEnfermedadGSiguiente = false;
    var countFichaEnfermedad = document.getElementById("idCountIncapacidadEnfermedad").value; //Valor de las fichas agregadas
   for (var i = rooom; i >= 1; i--) { //recorro todas las posiciones que se han agregado

        if (document.getElementById('siEnfermedad' + i) != null) {    //Valida si existe el control
            var siEnfermedadG = document.getElementById("siEnfermedad" + i);

            if (siEnfermedadG.checked) {    //Valido que este seleccionado en "SI"

                var diagnosticoEnfermedad1 = document.getElementById("diagnosticoEnfermedad" + i).value;
                var InvalidezEnfermedad1 = document.getElementById("InvalidezEnfermedad" + i).value;
                var anoEnfermedad1 = document.getElementById("anoEnfermedad" + i).value;
                var duracionEnfermedad1 = document.getElementById("duracionEnfermedad" + i).value;
                var descripcionEnfermedad1 = document.getElementById("descripcionEnfermedad" + i).value;

                if (diagnosticoEnfermedad1 == "") {
                    muestraMensajeGeneral("El diagnóstico de la ficha " + countFichaEnfermedad + " es obligatorio.", btnGuardar);
                    return false;
                    break;
                } else if (InvalidezEnfermedad1 == "") {
                    muestraMensajeGeneral("La invalidez de la ficha " + countFichaEnfermedad + " es obligatorio.", btnGuardar);
                    return false;
                    break;
                } else if (anoEnfermedad1 == "") {
                    muestraMensajeGeneral("La fecha de la ficha " + countFichaEnfermedad + " es obligatorio.", btnGuardar);
                    return false;
                    break;
                } else if (duracionEnfermedad1 == "") {
                    muestraMensajeGeneral("La duración de la ficha " + countFichaEnfermedad + " es obligatorio.", btnGuardar);
                    return false;
                    break;
                } else if (descripcionEnfermedad1 == "") {
                    muestraMensajeGeneral("La descripción de la evolución de la ficha " + countFichaEnfermedad + " es obligatorio.", btnGuardar);
                    return false;
                    break;
                }
                else {
                    countFichaEnfermedad = countFichaEnfermedad - 1;
                    exitevalidoEnfermedadGSiguiente = true;
                }

            }
            else {
                var noEnfermedadG = document.getElementById("noEnfermedad" + i);

                if (noEnfermedadG.checked) {
                    //Pasa y regresa true
                    exitevalidoEnfermedadGSiguiente = true;
                    break;
                }
                else {
                    muestraMensajeGeneral("Seleccionar Si de la ficha " + countFichaEnfermedad + " es obligatorio.", btnGuardar);
                    exitevalidoEnfermedadGSiguiente = false;
                    break;
                }
            }
        }
    }      
    return exitevalidoEnfermedadGSiguiente;
}
