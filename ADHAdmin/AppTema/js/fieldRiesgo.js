var room = 1;
var roomadd = 1;
function datos_fields() {

    var exitevalidoRiesgoT = false;      
    var countFicha = document.getElementById("idCountIncapacidadRiesgo").value; //Valor de las fichas agregadas

    for (var i = room; i >= 1; i--) { //recorro todas las posiciones que se han agregado     

        if (document.getElementById('siRiesgo' + i) != null) {    //Valida si existe el control     

            var siRiesgo = document.getElementById("siRiesgo" + i);    
            if (siRiesgo.checked) {    //Valido que este seleccionado en "SI"    
             
                var diagnosticoRiesgo = document.getElementById("diagnosticoRiesgo" + i).value;
                var IppRiesgo = document.getElementById("IppRiesgo" + i).value;
                var anoRiesgo = document.getElementById("anoRiesgo" + i).value;
                var duracionRiesgo = document.getElementById("duracionRiesgo" + i).value;
                var descripcionRiesgo = document.getElementById("descripcionRiesgo" + i).value;              

                if (diagnosticoRiesgo == "") {
                    muestraMensajeGeneral("El Diagnóstico de la ficha " + countFicha + " es obligatorio.", btnGuardar);
                    return false;
                    break;
                } else if (IppRiesgo == "") {
                    muestraMensajeGeneral("El IPP/IPT (%) de la ficha " + countFicha + " es obligatorio.", btnGuardar);
                    return false;
                    break;
                } else if (anoRiesgo == "") {
                    muestraMensajeGeneral("La fecha de la ficha " + countFicha + " es obligatorio.", btnGuardar);
                    return false;
                    break;
                } else if (duracionRiesgo == "") {
                    muestraMensajeGeneral("La Duración de la ficha " + countFicha + " es obligatorio.", btnGuardar);
                    return false;
                    break;
                } else if (descripcionRiesgo == "") {
                    muestraMensajeGeneral("La Descripción de la evolución de la ficha " + countFicha + " es obligatorio.", btnGuardar);
                    return false;
                    break;
                }
                else {
                    countFicha = countFicha - 1;
                    exitevalidoRiesgoT = true;
                }    
            }
            else {
                muestraMensajeGeneral("Seleccionar Si de la ficha " + countFicha + "  es obligatorio.", btnGuardar);
                exitevalidoRiesgoT = false;
                break;
            }           
        }
    }

 
    if (exitevalidoRiesgoT) {
        room++;
        var objTo = document.getElementById('datos_fieldsRiesgo')
        var divtest = document.createElement("div");
        divtest.setAttribute("class", "d-flex justify-content-center removeclassR" + room);
        var rdiv = 'removeclassR' + room;
        divtest.innerHTML = '<div class="tableMore contorno_formulario col-11 spaceForm"><div class="d-flex flex-wrap"><div class="col-auto form-group radioBtnHistoria"><input type="radio"  class="col-12 form-control" id="noRiesgo' + room + '" name="tipoRiesgoSino' + room + '" value="0" checked="checked"  onclick="disableIncapacidades(\'rt\', true , ' + room + ', true)"> <label>No</label></div><div class="col-auto form-group radioBtnHistoria"> <input type="radio" id="siRiesgo' + room + '" name="tipoRiesgoSino' + room + '" value="1" onclick="disableIncapacidades(\'rt\', false, ' + room + ', false)"> <label>Si</label> </div></div><div class="d-flex"> <div class="col-12 col-md-4 form-group"> <label>Diagnóstico:</label> <input id="diagnosticoRiesgo' + room + '" maxlength="300" placeholder="Describe diagnóstico" class="col-12 form-control"  name="diagnosticoRiesgo[]" value="" onkeyup="this.value = soloLetrasNumerosEspaciosGionesComasAcentos(this.value);"/> </div><div class="col-12 col-md-3 form-group"> <label>IPP/IPT (%):</label> <input id="IppRiesgo' + room + '" maxlength="40" placeholder="Describe IPP/IPT (%)" class="col-12 form-control"  name="diagnosticoRiesgo[]" value="" onkeyup="this.value = soloNumeros(this.value);" /> </div><div class="col-12 col-md-4 form-group"> <label>Fecha:</label>  <div id="dateTimePickerIncapacidad' + room + '"><input id="anoRiesgo' + room + '" maxlength="10" name="anoRiesgo[]" value="" onkeyup="this.value = soloNumerosDiagonales(this.value);" placeholder="dd/MM/yyyy" class="col-12 form-control"/><span class="add-on"><i class="fa fa-calendar" data-date-icon="fa fa-calendar"></i></span></div> </div></div><div class="d-flex"> <div class="col-12 col-md-4 form-group"> <label>Duración:</label> <input id="duracionRiesgo' + room + '" maxlength="10" name="duracionRiesgo[]" value="" placeholder="Duración" class="col-12 form-control"/> </div><div class="col-12 col-md-6 form-group"> <label>Descripción de la evolución:</label> <textarea id="descripcionRiesgo' + room + '" maxlength="300" name="descripcionRiesgo[]" value="" placeholder="Descripción de la evolución" class="col-12 form-control"></textarea> </div></div>   <button type="button" onclick="remove_riesgo_fields(' + room + '); countMenosRiesgo();" class="btn deleteTabla ">X</button></div>';
        countMasRiesgo();
        objTo.appendChild(divtest);
        disableIncapacidades("rt", true, room, false);
        return true;

    }
    return true;
}

function datos_fields_add() {
    roomadd++;
    var objTo = document.getElementById('datos_fieldsRiesgo')
    var divtest = document.createElement("div");
    divtest.setAttribute("class", "d-flex justify-content-center removeclassR" + roomadd);
    var rdiv = 'removeclassR' + roomadd;
    divtest.innerHTML = '<div class="tableMore contorno_formulario col-11 spaceForm"><div class="d-flex flex-wrap"><div class="col-auto form-group radioBtnHistoria"><input type="radio" id="noRiesgo' + roomadd + '" name="tipoRiesgoSino' + roomadd + '" value="0" checked="checked"  onclick="disableIncapacidades(\'rt\', true , ' + roomadd + ', true)"> <label>No</label></div><div class="col-auto form-group radioBtnHistoria"> <input type="radio" id="siRiesgo' + roomadd + '" name="tipoRiesgoSino' + roomadd + '" value="1" onclick="disableIncapacidades(\'rt\', false, ' + roomadd + ', false)"> <label>Si</label> </div></div><div class="d-flex"> <div class="col-12 col-md-4 form-group"> <label>Diagnóstico:</label> <input id="diagnosticoRiesgo' + roomadd + '" maxlength="300" placeholder="Describe diagnóstico" class="col-12 form-control"  name="diagnosticoRiesgo[]" value="" onkeyup="this.value = soloLetrasNumerosEspaciosGionesComasAcentos(this.value);"/> </div><div class="col-12 col-md-3 form-group"> <label>IPP/IPT (%):</label> <input id="IppRiesgo' + roomadd + '" maxlength="40" placeholder="Describe IPP/IPT (%)" class="col-12 form-control"  name="diagnosticoRiesgo[]" value="" onkeyup="this.value = soloNumeros(this.value);"/> </div><div class="col-12 col-md-4 form-group"> <label>Fecha:</label><div id="dateTimePickerIncapacidad' + roomadd + '"> <input id="anoRiesgo' + roomadd + '" maxlength="10" name="anoRiesgo[]" value="" onkeyup="this.value = soloNumerosDiagonales(this.value);" placeholder="dd/MM/yyyy" class="col-12 form-control"/> <span class="add-on"><i class="fa fa-calendar" data-date-icon="fa fa-calendar"></i></span></div></div></div><div class="d-flex"> <div class="col-12 col-md-4 form-group"> <label>Duración:</label> <input id="duracionRiesgo' + roomadd + '" maxlength="10" name="duracionRiesgo[]" value="" placeholder="Duración" class="col-12 form-control"/> </div><div class="col-12 col-md-6 form-group"> <label>Descripción de la evolución:</label> <textarea id="descripcionRiesgo' + roomadd + '" maxlength="300" name="descripcionRiesgo[]" value="" placeholder="Descripción de la evolución" class="col-12 form-control"></textarea> </div></div>   <button type="button" onclick="remove_riesgo_fields(' + roomadd + '); countMenosRiesgo();" class="btn deleteTabla ">X</button></div>';
    countMasRiesgo();
    objTo.appendChild(divtest);
    disableIncapacidades("rt", true, roomadd, false);
    room = roomadd;
    return true;
}

function remove_riesgo_fields(rid) {
    $('.removeclassR' + rid).remove();
}

function countMasRiesgo() {
    var existeRegistroCount = document.getElementById("idCountIncapacidadRiesgo").value;
    var suma = 0;
    if (existeRegistroCount == 4) {
        document.getElementById("IdAgregarRegistroRiesgo").style.display = 'none';

    }
    suma = parseInt(existeRegistroCount) + 1;
    document.getElementById("idCountIncapacidadRiesgo").value = suma;
}

function countMenosRiesgo() {
    var menos = 0;
    var countRegistro = document.getElementById("idCountIncapacidadRiesgo").value;
    menos = parseInt(countRegistro) - 1;

    if (countRegistro == 5) {
        document.getElementById("IdAgregarRegistroRiesgo").style.display = 'block';
    }

    document.getElementById("idCountIncapacidadRiesgo").value = menos;
}

function datos_fields_siguiente() {  
    var exitevalidoRiesgoTSiguiente = false;
    var countFicha = document.getElementById("idCountIncapacidadRiesgo").value; //Valor de las fichas agregadas
  
    for (var i = room; i >= 1; i--) { //recorro todas las posiciones que se han agregado     

        if (document.getElementById('siRiesgo' + i) != null) {    //Valida si existe el control     
                            
                var siRiesgo = document.getElementById("siRiesgo" + i);
                if (siRiesgo.checked) {    //Valido que este seleccionado en "SI"    

                    var diagnosticoRiesgo = document.getElementById("diagnosticoRiesgo" + i).value;
                    var IppRiesgo = document.getElementById("IppRiesgo" + i).value;
                    var anoRiesgo = document.getElementById("anoRiesgo" + i).value;
                    var duracionRiesgo = document.getElementById("duracionRiesgo" + i).value;
                    var descripcionRiesgo = document.getElementById("descripcionRiesgo" + i).value;

                    if (diagnosticoRiesgo == "") {
                        muestraMensajeGeneral("El Diagnóstico de la ficha " + countFicha + " es obligatorio.", btnGuardar);
                        return false;
                        break;
                    } else if (IppRiesgo == "") {
                        muestraMensajeGeneral("El IPP/IPT (%) de la ficha " + countFicha + " es obligatorio.", btnGuardar);
                        return false;
                        break;
                    } else if (anoRiesgo == "") {
                        muestraMensajeGeneral("La fecha de la ficha " + countFicha + " es obligatorio.", btnGuardar);
                        return false;
                        break;
                    } else if (duracionRiesgo == "") {
                        muestraMensajeGeneral("La Duración de la ficha " + countFicha + " es obligatorio.", btnGuardar);
                        return false;
                        break;
                    } else if (descripcionRiesgo == "") {
                        muestraMensajeGeneral("La Descripción de la evolución de la ficha " + countFicha + " es obligatorio.", btnGuardar);
                        return false;
                        break;
                    }
                    else {
                        countFicha = countFicha - 1;
                        exitevalidoRiesgoTSiguiente = true;
                    }
                }
                else {
                    var noRiesgo = document.getElementById("noRiesgo" + i);

                    if (noRiesgo.checked) {
                        //Pasa y regresa true
                        exitevalidoRiesgoTSiguiente = true;
                        break;
                    }
                    else {

                        muestraMensajeGeneral("Seleccionar Si de la ficha " + countFicha + "  es obligatorio.", btnGuardar);
                        exitevalidoRiesgoTSiguiente = false;
                        break;
                    }
                }
            
        }
    } 
    return exitevalidoRiesgoTSiguiente
}