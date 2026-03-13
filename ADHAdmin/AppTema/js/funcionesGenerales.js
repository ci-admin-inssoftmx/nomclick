const globalErrorMessage = "Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar más tarde.";
const globalEsInstanciaSindicato = true;
/**
** Función que obteiene una lista de configuraciones en formato JSON
** de acuerdo al nombre de la sección y variable o por sección.
** El nombre de la sección es obligatorio.
*/
function obtenerConfiguracionesGenerales(nombreSeccion, variable) {
    var valoresFormatoJson = "";

    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        async: false,
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServiceNom035.asmx/obtenerConfiguracionesGenerales',
        dataType: 'json',
            data: JSON.stringify({ seccionName: nombreSeccion, variable: variable
    }),
        success: function (data) {
            valoresFormatoJson = JSON.parse(data.d);
        },
        error: function (err) {
            muestraMensajeGeneralSinBoton("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.");
        }
    });

    return valoresFormatoJson;
}


function redirect() {
    location.href = "./WfLogin.aspx";
}

// Fecha Auntomatica del Servidor 
function fechaServidor() {
    fecha = new Date();
    //Año
    y = fecha.getFullYear();
    //Mes
    m = fecha.getMonth() +1;
    //Día
    d = fecha.getDate();
    if (d < 10) { d = '0' +d } if (m < 10) { m = '0' +m
    }
    //Lo ordenas a gusto.

    document.getElementById("txtFechaDeAtencion").value = d + "/" + m + "/" +y;
}

//solo acepta letras, numeros, espacios, amperson,comas,puntos y giones
function soloLetrasNumerosEspaciosGionesAmpersonComas(id) {
    return id.replace(/[^a-zA-ZÁÉÍÓÚáéíóú0-9-_.&, ]/g, "");
}

//solo acepta letras, numeros, espacios, amperson,comas,puntos , giones y Ñ
function soloLetrasNumerosEspaciosGionesAmpersonComasVirgulilla(id) {
    return id.replace(/[^a-zA-ZÁÉÍÓÚáéíóúñÑ0-9-_.&, ]/g, "");
}

//solo acepta letras, numeros, espacios, amperson,comas,puntos y giones
function soloLetrasNumerosEspaciosGionesPesoDiagonalAlmohadillaAmpComas(id) {
    return id.replace(/[^a-zA-ZÁÉÍÓÚáéíóú0-9-#/$.&, ]/g, "");
}

//solo acepta letras, numeros, espacios,comas,puntos y giones, Ñ
function soloLetrasNumerosEspaciosGionesComasAcentos(id) {
    return id.replace(/[^a-zA-ZÁÉÍÓÚáéíóú0ñÑ0-9-._&, ]/g, "");;
}

//solo acepta letras, numeros, espacios, amperson,comas,puntos 
function soloLetrasNumerosEspaciosAmpersonComas(id) {
    return id.replace(/[^a-zA-ZÁÉÍÓÚáéíóú0-9.&, ]/g, "");
}

//solo acepta letras, numeros, espacios, amperson,comas,puntos 
function soloLetrasNumerosEspaciosAmpersonComasDiagonalPuntoyComa(id) {
    return id.replace(/[^a-zA-ZÁÉÍÓÚáéíóú0-9-.&,;/ ]/g, "");
}

//solo acepta letras, Acetos y espacios 
function soloLetrasAcetosEspacios(id) {
    return id.replace(/[^a-zA-ZñÑÁÉÍÓÚáéíóú ]/g, "");
}

//solo acepta letras con acetos y numeros
function soloLetrasAcetosNumeros(id) {
    return id.replace(/[^A-Za-z0-9áéíóúÁÉÍÓÚ]/g, "");
}
//solo acepta letras y numeros, acentos,guion medio, guion bajo y espacio
function soloLetrasNumerosEspacioacentos(id) {
    return id.replace(/[^A-Za-zÁÉÍÓÚáéíóú0-9-_ ]/g, "");;
}

//solo acepta letras, numeros, @ , - ,_
function soloLetrasNumerosArrobaGuines(id) {
    return id.replace(/[^A-Za-z0-9-_@.]/g, "");;
}

//solo acepta letras, numeros, punto y acentos
function soloLetrasNumerosPuntoAcentos(id) {
    return id.replace(/[^A-Za-zÁÉÍÓÚáéíóúñÑ0-9-_. ]/g, "");;
}

//solo acepta letras y numeros
function soloLetrasNumeros(id) {
    return id.replace(/[^A-Za-z0-9]/g, "");
}

//cambia texto a mayusculas
function cambiaMayusculas(id) {
    return id.toUpperCase();
}

//solo numeros y puntos 
function soloNumerosPuntos(id) {
    return id.replace(/[^0-9.]/g, "");
}

//solo numeros y Diagonales 
function soloNumerosDiagonales(id) {
    return id.replace(/[^0-9/]/g, "");
}

//solo numeros y quien medio 
function soloNumerosGuionMedio(id) {
    return id.replace(/[^0-9-]/g, "");;
}

//solo numeros
function soloNumeros(id) {
    return id.replace(/[^0-9]/g, "");
}

//solo acepta letras,letras con acento numeros y espacios y .
function soloLetrasNumerosEspaciosPunto(id) {
    return id.replace(/[^a-zA-ZÁÉÍÓÚáéíóú0-9. ]/g, "");
}

//solo acepta letras, numeros y espacios y gion medio
function soloLetrasNumerosEspaciosgion(id) {
    return id.replace(/[^a-zA-Z0-9- ]/g, "");
}

//solo acepta letras con acetos, numeros y espacios
function soloLetrasAcetosNumerosEspacios(id) {
    return id.replace(/[^a-z0-9áéíóúñ\s]/gi, "");
}

var flagRFC = false;
//valida rfc Persona Moral
function validaRFCMoral(rfc) {
    var rfc = document.getElementById(rfc);
    var regex = new RegExp('^(([A-Z]|[a-z]|\s){1})(([A-Z]|[a-z]){2})([0-9]{6})');
    if (rfc.value.length > 0) {
        if (!regex.test(rfc.value)) {
            //rfc.value = "";
            muestraMensajeGeneral("El formato del RFC es incorrecto.", document.getElementById("btnGuardar").disabled);
            flagRFC = true;
        } else {
            flagRFC = false;
        }
    }
    return flagRFC;
}


//valida rfc Persona Fisica
function validaRFCFisica(rfc) {
    var rfc = document.getElementById(rfc);
    var regex = new RegExp('^(([A-Z]|[a-z]){4})([0-9]{6})');
    if (rfc.value.length > 0) {
        if (!regex.test(rfc.value) || rfc.value.length > 13) {
            //rfc.value = "";
            globalCampoAutoFocus = rfc;
            muestraMensajeGeneral("El formato del RFC es incorrecto.", document.getElementById("btnGuardar").disabled);
            flagRFC = true;
        } else {
            flagRFC = false;
        }
    }
}

//valida CURP Persona 
var flagCURP = false;
function validaCURP(curp) {
    var curp = document.getElementById(curp);
    var regex = new RegExp('^(([A-Z]|[a-z]){4})([0-9]{6})');
    if (curp.value.length > 0) {
        if (!regex.test(curp.value)) {
            globalCampoAutoFocus = curp;
            muestraMensajeGeneral("El formato del CURP es incorrecto.", document.getElementById("btnGuardar").disabled);
            flagCURP = true;
        }
        else {
            flagCURP = false;
        }
    }
}

//funcion que agrega un punto a la estatura
function formatoEstatura(estatura) {
    var estatura = document.getElementById(estatura);
    var metros;
    var centimetros;
    if (!/[.]/g.test(estatura.value) && estatura.value.length == 3) {
        metros = estatura.value.substring(0, 1);
        centimetros = estatura.value.substring(1, 3);
        estatura.value = metros + "." +centimetros;
    } else {
        document.getElementById(estatura).maxlength = 3;
    }
}

//Muestra mensaje de campos obligatorios
function muestraMensajeGeneral(texto, boton) {
    document.getElementById("lblTextoMensajeGeneral").innerHTML = texto;
    document.getElementById("mensajeGeneral").style.display = 'block';
    boton = false;
}

//Muestra mensaje de campos obligatorios refresh
function muestraMensajeGeneralMediciones(texto, boton) {
    document.getElementById("lblTextoMensajeGeneralMediciones").innerHTML = texto;
    document.getElementById("mensajeGeneralRefresh").style.display = 'block';
    boton = false;
}

//Muestra mensaje de campos obligatorios sin botón
function muestraMensajeGeneralSinBoton(texto) {
    document.getElementById("lblTextoMensajeGeneral").innerHTML = texto;
    document.getElementById("mensajeGeneral").style.display = 'block';
}

function fn_muestraAlertaCentrosDeTrabajoPatron(htmlCentroDeTrabajo) {

    $("#divCentrosAsignadosPatron").append(htmlCentroDeTrabajo);
    document.getElementById("divCentroDeTrabajoPatron").style.display = 'block';
}
function fn_asignaSesionCentroDeTrabajo() {
    lblMensajesCentrosPatron = document.getElementById('lblMensajesCentrosPatron');
    lblMensajesCentrosPatron.innerHTML = '';

    var idCentroDeTrabajo = $('input[name=radioCentroSesionPatron]:checked').val();
    if (idCentroDeTrabajo != undefined && idCentroDeTrabajo != null) {

        var intCentroDeTrabajo = parseInt(idCentroDeTrabajo);
        var nombreCentro = $("#idLbl_" +intCentroDeTrabajo).text();
        if (nombreCentro != undefined && nombreCentro != null) {
            var centroDeTrabajo = fn_obtenerObjetoCentroDeTrabajo(intCentroDeTrabajo, nombreCentro);
            fn_registraSesionCentroDeTrabajo(centroDeTrabajo, "login");
        }
        lblMensajesCentrosPatron.style.display = 'none';
        document.getElementById("divCentroDeTrabajoPatron").style.display = 'none';
    } else {
        lblMensajesCentrosPatron.innerHTML = '<p><h5>Por favor elige un centro de trabajo</h5></p>';
        lblMensajesCentrosPatron.style.display = 'block';
    }
}

function fn_registraSesionCentroDeTrabajo(centroDeTrabajo, operacion) {
    doAjax.call(settings = {
        url: 'Servicios/MasterService.asmx/registraSessionCentroDeTrabajo'
    },
   params = { centrodeTrabajoEnSesion: centroDeTrabajo
    },
   function success(response) {

       if ("login".localeCompare(operacion) == 0) {
           location.reload();
       } else {
           location.href = "./WfCentroDeNotificaciones.aspx?accion=3";
       }

   },
   function complete(response) {
    },
   showLoading = true);
}


function fn_borrarSesionBuscarTrabajadores() {
    doAjax.call(settings = {
        url: 'Servicios/MasterService.asmx/borrarSessionListaColaborador'
    },
    params = {},
    function success(response) {
        var a = response;

    },
    function complete(response) { },
    showLoading = true);
}


function fn_obtenerObjetoCentroDeTrabajo(idCentroDeTrabajo, nombre) {
    return {
        idCentroDeTrabajo: idCentroDeTrabajo,
        nombre: nombre
    }
}

function fn_recargarAplicacion(checked, idCentroDeTrabajo, nombreCentro) {

    if (checked == undefined || checked == null || checked.length == 0) {
        //fn_borrarSesionBuscarTrabajadores();
        var idCentroDeTrabajoNuevo = parseInt(idCentroDeTrabajo);
        var centroDeTrabajo = fn_obtenerObjetoCentroDeTrabajo(idCentroDeTrabajoNuevo, nombreCentro);
        fn_registraSesionCentroDeTrabajo(centroDeTrabajo, "menu");
    }
}

//Oculta mensaje de campos obligatorios
function ocultaMensajeGeneral() {
    document.getElementById("lblTextoMensajeGeneral").innerHTML = "";
    document.getElementById("mensajeGeneral").style.display = 'none';

}

function ocultaMensajeGeneralMediciones() {
    document.getElementById("lblTextoMensajeGeneralMediciones").innerHTML = "";
    document.getElementById("mensajeGeneralRefresh").style.display = 'none';
    location.reload();

}

function limpiarIdColonia(select) {
    $('#idColonia').val(0);
    $('#coloniaModificacion').val(0);
}

//llena las colonias mediante el codigo postal
function llenaColonias(cp, idSelectColonia, idCp, txtCodigoPostal) {
    $('#codigoPostalModificacion').val(cp);
    var colonia = document.getElementById(idSelectColonia);
    var i = 0;
    if ((cp == null) || (cp == "")) {
        //muestraMensajeGeneral("El código postal es obligatorio.", document.getElementById("btnGuardar").disabled); se oculta como se comento con bety 
        document.getElementById(idCp).value = "";
        limpiarColonias(idSelectColonia);
    } else {
        if (cp.length == 5) {
            doAjax.call(settings = {
                url: 'Servicios/ServiceEmpresas.asmx/llenaColonias'
            },
            params = { cp: cp
            },
            function success(response) {
                limpiarColonias(idSelectColonia);
                if (response.d.length >= 1) {
                    response.d.forEach(function (element) {
                        colonia.options[(i += 1)]= new Option(element.DescColonia, element.IdColonia);
                    });
                } else {
                    muestraMensajeGeneral("El código postal no es válido.", document.getElementById("btnGuardar").disabled);
                    document.getElementById(idCp).value = "";
                    limpiarColonias(idSelectColonia);
                }
                document.getElementById("btnGuardar").disabled = false;
            },
            function complete(response) {
            },
            showLoading = true);
        }
        else {
            muestraMensajeGeneral("El código postal no es válido.", document.getElementById("btnGuardar").disabled);
            document.getElementById(idCp).value = "";
            limpiarColonias(idSelectColonia);
        }
    }
}

// carga los giros dados de alta en la base de datos
function obtenerGiros(selectElement) {
    var comboGiros = selectElement;
    var i = 0;

    doAjax.call(settings = {
        url: 'Servicios/ServiceCatNom035.asmx/obtenerGiros'
    },
    params = {
    },
    function success(response) {
        if (response.d.length >= 1) {
            var name = "";
            var i = 0;
            response.d.forEach(function (element) {
                comboGiros.options[(i += 1)]= new Option(element.valor, element.clave);
                name = element.idGrupo;
            });
            comboGiros.setAttribute("name", name);
        }
    },
    function complete(response) {
    },
    showLoading = true);
}

//cargar y mostrar imagen desde la vista
function mostrarImagen(element, idImgEmpresa) {
    var archivo = element.files[0];
    var reader = new FileReader();
    if (!/(.jpg|.jpeg|.png|.gif)$/i.test(element.value)) {
        document.getElementById(idImgEmpresa).src = "";
        document.getElementById(element.id).value = "";
        muestraMensajeGeneral("El formato de la imagen debe ser </br> JPG, JPEG, PNG o GIF", document.getElementById("btnGuardar").disabled = true)
    } else {
        reader.onloadend = function () {
            document.getElementById(idImgEmpresa).src = reader.result;
        }
        reader.readAsDataURL(archivo);
    }
}

//mostrar imagen desde la funcion
function imagen(idImgEmpresa) {
    var reader = new FileReader();

    reader.onloadend = function () {
        document.getElementById(idImgEmpresa).src = reader.result;

        reader.readAsDataURL(archivo);
    }
}

//byte de la imagen
function byteImagen(imgEmpresa, idImgEmpresa) {
    if (idImgEmpresa != "") {
        idImgEmpresa = document.getElementById(idImgEmpresa).src.split(",");
        return idImgEmpresa[1];
    } else {
        return "";
    }
}

//limpiar colonias
function limpiarColonias(idColonia) {
    //limpia el valor de los labels con la clase especial-a
    $("div.especial-a label").each(function (e) {
        this.innerHTML = "";
    });
    var colonia = document.getElementById(idColonia);
    for (i = colonia.options.length -1; i >= 0; i--) {
        colonia.remove(i);
    }
    var option = document.createElement("option");
    option.value = "0";
    option.text = "Seleccione";
    colonia.add(option);
}

//limpiar combos
function limpiarCombos(idCombo) {
    var combo = document.getElementById(idCombo);
    for (i = combo.options.length -1; i >= 0; i--) {
        combo.remove(i);
    }
    var option = document.createElement("option");
    option.value = "0";
    option.text = "Seleccione";
    combo.add(option);
}

//limpiar formulario
function limpiarFormularioObligatorio() {
    $("input.campos_importantes:text").each(function (e) {
        this.value = "";
    });
    $("textarea.campos_importantes").each(function (e) {
        this.value = "";
    });
    $('input[type="file"]').each(function (e) {
        this.value = "";
    });
    $("select.campos_importantes").each(function (e) {
        this.selectedIndex = "0";
    });
    $("select.campos_importantes").each(function (e) {
        this.selectedIndex = "0";
    });
    $("label.fichero").each(function (e) {
        this.innerHTML = "";
    });
}


function limpiarFormulario() {
    $("select.campos_importantes.colonias").each(function (e) {
        limpiarColonias(this.id);
    });

    $("div.especial-a label").each(function (e) {
        this.innerHTML = "";
    });
    $('input[type="text"]').each(function (e) {
        this.value = "";
    });
    $("input.campos_importantes:text").each(function (e) {
        this.value = "";
    });
    $("textarea").each(function (e) {
        this.value = "";
    });
    $('input[type="file"]').each(function (e) {
        this.value = "";
    });
    $("div.text-center img").each(function (e) {
        this.src = "";
    });
}

//limpiar entradas de texto por nombre
function limpiaInputTextPorNombre() {
    $('input[name*="Clean"]').each(function (e) {
        this.value = "";
    });
}

function restaurarSelect() {
    $('select[name*="Clean"]').each(function (e) {
        this.selectedIndex = "0";
    });
}


// Calcular eddad
function calculaEdad() {
    var fechaNacimiento = document.getElementById("txtFechaNacimiento").value;
    var fechaNace = new Date();
    var fechaActual = new Date()
    var mes = fechaActual.getMonth();
    var dia = fechaActual.getDate();
    var anio = fechaActual.getFullYear();
    var edad;

    if (fechaNacimiento != "") {
        fechaNace.setDate(fechaNacimiento.substring(0, 2));
        fechaNace.setMonth(parseInt(fechaNacimiento.substring(3, 5) -1));
        fechaNace.setFullYear(fechaNacimiento.substring(6, 10));

        fechaActual.setDate(dia);
        fechaActual.setMonth(mes);
        fechaActual.setFullYear(anio);

        edad = Math.floor(((fechaActual - fechaNace) / (1000 * 60 * 60 * 24) / 365));
        document.getElementById("txtEdad").value = edad;
    } else {
        document.getElementById("txtEdad").value = '';
    }

}

function muestraMensajeColaborador() {
    document.getElementById("mensajeColaborador").style.display = 'none';
}

function ocultaMensajeColaborador() {
    document.getElementById("mensajeColaborador").style.display = 'none';
}

function validaFecha(fechaInicio, fechaFin) {
    var fechauno = fechaInicio.split('/');
    var fechados = fechaFin.split('/');
    var dayUno = parseInt(fechauno[0]);
    var monUno = parseInt(fechauno[1]);
    var yearUno = parseInt(fechauno[2]);
    var dayDos = parseInt(fechados[0])
    var monDos = parseInt(fechados[1])
    var yearDos = parseInt(fechados[2]);
    if (yearUno > yearDos) return true;
    else if (yearUno === yearDos && monUno > monDos) return true;
    else if (yearUno === yearDos && monUno === monDos && dayUno > dayDos) return true;
    else return false;
}



/*Funcion que carga la empresa padre del usuario logueado*/
function cargaEmpresaPadre(idEmpresa) {
    var i = 0;
    var empresa = document.getElementById(idEmpresa);
    $.ajax({
        async: false,
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/MasterService.asmx/cargaEmpresaPadre',
        dataType: 'json',
            data: JSON.stringify({
    }),
        success: function (data) {
            data.d.forEach(function (element) {
                empresa.options[(i += 1)]= new Option(element.DescEmpresa, element.IdEmpresa);
            });
        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled = true);
        }
    });
}

function obtenerCentrosDeTrabajoPorSubEmpresa(idSubEmpresa, idDdlEmpresa, dldCentrodeTrabajo) {
    if (idSubEmpresa == '0') {
        var idEmpresaPadre = document.getElementById(idDdlEmpresa).value;
        obtenerCentrosDeTrabajo(idEmpresaPadre, dldCentrodeTrabajo);
    } else {
        obtenerCentrosDeTrabajo(idSubEmpresa, dldCentrodeTrabajo);
    }
}

function obtenerSubEmpresas(idEmpresaPadre, idSubEmpresa) {
    var idEmpresaPadre = idEmpresaPadre;
    var subEmpresa = document.getElementById(idSubEmpresa);

    var i = 0;
    $.ajax({
        async: false,
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/MasterService.asmx/cargaSubEmpresas',
        dataType: 'json',
            data: JSON.stringify({ idEmpresaPadre: idEmpresaPadre
    }),
        success: function (data) {
            limpiarCombosEmpresa(idSubEmpresa);
            if (data.d.length > 0) {
                data.d.forEach(function (element) {
                    subEmpresa.options[(i += 1)]= new Option(element.DescEmpresa, element.IdEmpresa);
                });
            }
            if (idEmpresaPadre == 0) {
                subEmpresa.value = 0;
            }
        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar") != null ? document.getElementById("btnGuardar").disabled = true: "");
        }
    });
}

function limpiarCombosEmpresa(idSubEmpresa) {
    //limpia el valor de los labels con la clase especial-a
    $("div.especial-a label").each(function (e) {
        this.innerHTML = "";
    });
    var idSubEmpresa = document.getElementById(idSubEmpresa);
    for (i = idSubEmpresa.options.length -1; i >= 0; i--) {
        idSubEmpresa.remove(i);
    }
    var option = document.createElement("option");
    option.value = "0";
    option.text = "Seleccione";
    idSubEmpresa.add(option);
}


function disableInputText(idControlHijo, idTipo) {
    var splitControl = idControlHijo.split(",");
    for (var i = 0; i < splitControl.length; i++) {
        document.getElementById(splitControl[i]).disabled = idTipo;
    }
}

function muestraMensajes(idTipoMensaje) {
    var textoMensaje = '';
    var acepta = 'none';
    var Confirma = 'none';
    var cancela = 'none';
    var imagen = '';

    if (idTipoMensaje == '1') {
        textoMensaje = "Registro agregado satisfactoriamente.";
        acepta = "block";
        imagen = "AppTema/images/icon-ok80.png";
    }
    else if (idTipoMensaje == '2') {
        textoMensaje = '¿Está seguro que desea modificar este registro?';
        Confirma = 'block';
        cancela = 'block';
        imagen = 'AppTema/images/icon-cargando80.png';
    }
    else if (idTipoMensaje == '3') {
        textoMensaje = "Registro actualizado satisfactoriamente.";
        acepta = "block";
        imagen = "AppTema/images/icon-ok80.png";
    }
    else if (idTipoMensaje == '4') {
        textoMensaje = "No olvide cargar un colaborador para comenzar la consulta";
        acepta = "block";
        imagen = "AppTema/images/icon-ok80.png";
    }
    else if (idTipoMensaje == '5') {
        textoMensaje = "No olvide ingresar todos los datos personales del candidato";
        acepta = "block";
        imagen = "AppTema/images/icon-ok80.png";
    }

    document.getElementById("IdMensajeHistoriaClinica").style.display = 'block';
    document.getElementById("IdMensaje").innerHTML = textoMensaje;
    document.getElementById("IdImagenHistoriaClinica").src = imagen;
    document.getElementById("IdBotonAceptar").style.display = acepta;
    document.getElementById("IdBotonSeguro").style.display = Confirma;
    document.getElementById("IdBotonCancelar").style.display = cancela;
}


function ocultaMensaje() {
    document.getElementById("IdMensajeHistoriaClinica").style.display = 'none';
}

/*----------------------------------------------------------------------------
Funcion que cierra alerta no existe colaborador  
-----------------------------------------------------------------------------*/
function alertaNoColaborador() {
    $("#ContentPlaceHolder1_WfBusquedaSocio1_txtBuquedaColaborador").attr("disabled", false);
    document.getElementById("mesajeColavoradorNoExistente").style.display = 'none';
}

/*----------------------------------------------------------------------
  Rutina para convertir imagenes a base 64 para ser utilizadas en el pdf.
-----------------------------------------------------------------------*/
function getBase64ImageReportes(img) {
    var canvas = document.createElement("canvas");   // Lienzo de la imagen. 
    canvas.width = img.width; // Toma el mismo ancho de la imagen recibida por parámetro.
    canvas.height = img.height; // Toma el mismo alto de la imagen recibida por parámetro.
    var ctx = canvas.getContext("2d");// Lo conviete a dos dimensiones.
    ctx.globalAlpha = 1;  //1 transparencia, donde 1 = sin transparencia,  0= total transparencia,  0.5 = semi transparente
    ctx.drawImage(img, 0, 0); // Coordenas dentro del lienzo.
    var dataURL = canvas.toDataURL("image/png");

    //Elimina el prefijo que llevan las imagenes base64.
    //return dataURL.replace(/^data:image\/(png|jpg);base64,/, "");

    return dataURL;
}

/*Agrega formato dd/mm/aaaa*/
function formatoFecha(id) {
    $("#" +id).mask("00/00/0000");
}

/*Agrega formato dd/mm/aaaa*/
function formatoDecimal(id) {
    $("#" +id).mask("999.99");
}

//convert to boolean
function stringToBoolean(str) {
    switch (str.toLowerCase().trim()) {
        case "true": case "yes": case "1": return true;
        case "false": case "no": case "0": case null: return false;
        default: return Boolean(str);
    }
}

//inicializa la tabla
function iniciaTablasEmpresaAlta() {
    $("#tablaEmpresaBaja").DataTable(
                {
                    dom: 'fBlrtip',
                    lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
                    language: {
                        "sProcessing": "Procesando...",
                        "sLengthMenu": "Mostrar _MENU_ ",
                        "sZeroRecords": "No se encontraron empresas",
                        "sEmptyTable": "Ningún dato disponible en esta tabla",
                        "sInfo": "Mostrando empresas del _START_ al _END_ de un total de _TOTAL_ empresas",
                        "sInfoEmpty": "Mostrando empresas del 0 al 0 de un total de 0 empresas",
                        "sInfoFiltered": "(filtrado de un total de _MAX_ empresas)",
                        "sInfoPostFix": "",
                        "sSearch": "Buscar:",
                        "sUrl": "",
                        "sInfoThousands": ",",
                        "sLoadingRecords": "Cargando...",
                        "oPaginate": {
                            "sFirst": "Primero",
                            "sLast": "Último",
                            "sNext": "Siguiente",
                            "sPrevious": "Anterior"
                        },
                        "oAria": {
                            "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                            "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                        }
                    },
                    columns: [{
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    }
                    ],
                    order: [],

                });
}

function iniciaTablaSubEmpresa() {
    $("#tablaEmpresa").DataTable(
                {
                    dom: 'fBlrtip',
                    lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
                    language: {
                        "sProcessing": "Procesando...",
                        "sLengthMenu": "Mostrar _MENU_ ",
                        "sZeroRecords": "No se encontraron sub-empresas",
                        "sEmptyTable": "Ningún dato disponible en esta tabla",
                        "sInfo": "Mostrando sub-empresas del _START_ al _END_ de un total de _TOTAL_ sub-empresas",
                        "sInfoEmpty": "Mostrando sub-empresas del 0 al 0 de un total de 0 sub-empresas",
                        "sInfoFiltered": "(filtrado de un total de _MAX_ sub-empresas)",
                        "sInfoPostFix": "",
                        "sSearch": "Buscar sub-empresa:",
                        "sUrl": "",
                        "sInfoThousands": ",",
                        "sLoadingRecords": "Cargando...",
                        "oPaginate": {
                            "sFirst": "Primero",
                            "sLast": "Último",
                            "sNext": "Siguiente",
                            "sPrevious": "Anterior"
                        },
                        "oAria": {
                            "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                            "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                        }
                    },
                    columns: [{
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    }
                    ],
                    order: [],

                });
}

function iniciaTablaNutricion() {
    $("#tablaNutricional").DataTable(
                {
                    dom: 'fBlrtip',
                    lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
                    language: {
                        "sProcessing": "Procesando...",
                        "sLengthMenu": "Mostrar _MENU_ ",
                        "sZeroRecords": "No se encontraron colaboradores",
                        "sEmptyTable": "Ningún dato disponible en esta tabla",
                        "sInfo": "Mostrando colaboradores del _START_ al _END_ de un total de _TOTAL_ colaboradores",
                        "sInfoEmpty": "Mostrando colaboradores del 0 al 0 de un total de 0 colaboradores",
                        "sInfoFiltered": "(filtrado de un total de _MAX_ colaboradores)",
                        "sInfoPostFix": "",
                        "sSearch": "Buscar:",
                        "sUrl": "",
                        "sInfoThousands": ",",
                        "sLoadingRecords": "Cargando...",
                        "oPaginate": {
                            "sFirst": "Primero",
                            "sLast": "Último",
                            "sNext": "Siguiente",
                            "sPrevious": "Anterior"
                        },
                        "oAria": {
                            "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                            "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                        }
                    },
                    columns: [{
                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false
                    },

                    {
                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {

                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false,
                    },

                    {
                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false
                    }
                    ],
                    order: [],

                });
}


function iniciaTablaRetos() {
    $("#tablaContadorPasos").DataTable(
                {
                    responsive: true,
                    dom: 'fBlrtip',
                    lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
                    language: {
                        "sProcessing": "Procesando...",
                        "sLengthMenu": "Mostrar _MENU_ ",
                        "sZeroRecords": "No se encontraron retos",
                        "sEmptyTable": "Ningún dato disponible en esta tabla",
                        "sInfo": "Mostrando retos del _START_ al _END_ de un total de _TOTAL_ retos",
                        "sInfoEmpty": "Mostrando retos del 0 al 0 de un total de 0 retos",
                        "sInfoFiltered": "(filtrado de un total de _MAX_ retos)",
                        "sInfoPostFix": "",
                        "sSearch": "Buscar:",
                        "sUrl": "",
                        "sInfoThousands": ",",
                        "sLoadingRecords": "Cargando...",
                        "oPaginate": {
                            "sFirst": "Primero",
                            "sLast": "Último",
                            "sNext": "Siguiente",
                            "sPrevious": "Anterior"
                        },
                        "oAria": {
                            "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                            "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                        }
                    },
                    columns: [
                    {
                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false
                    }
                    ,
                    {
                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false
                    }
                    ,
                    {
                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false
                    }
                    ,
                    {
                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false
                    }
                    ,
                    {
                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false
                    }
                    ,

                    {

                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false
                    }
                    ],
                    order: [],

                });
}

function iniciaTablaParticipantesRetos() {
    $("#tablaParticipantesRetos").DataTable(
                {
                    dom: 'fBlrtip',
                    lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
                    language: {
                        "sProcessing": "Procesando...",
                        "sLengthMenu": "Mostrar _MENU_ ",
                        "sZeroRecords": "No se encontraron participantes",
                        "sEmptyTable": "Ningún dato disponible en esta tabla",
                        "sInfo": "Mostrando participantes del _START_ al _END_ de un total de _TOTAL_ participantes",
                        "sInfoEmpty": "Mostrando participantes del 0 al 0 de un total de 0 participantes",
                        "sInfoFiltered": "(filtrado de un total de _MAX_ participantes)",
                        "sInfoPostFix": "",
                        "sSearch": "Buscar participantes:",
                        "sUrl": "",
                        "sInfoThousands": ",",
                        "sLoadingRecords": "Cargando...",
                        "oPaginate": {
                            "sFirst": "Primero",
                            "sLast": "Último",
                            "sNext": "Siguiente",
                            "sPrevious": "Anterior"
                        },
                        "oAria": {
                            "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                            "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                        }
                    },
                    columns: [{
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    }
                    ],
                    order: [],

                });
}

function iniciaTablaPlanFisico() {
    $("#tablePlanFisico").DataTable(
            {
                dom: 'fBlrtip',
                lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
                language: {
                    "sProcessing": "Procesando...",
                    "sLengthMenu": "Mostrar _MENU_ ",
                    "sZeroRecords": "No se encontraron planes físicos",
                    "sEmptyTable": "Ningún dato disponible en esta tabla",
                    "sInfo": "Mostrando planes de _START_ al _END_ de un total de _TOTAL_ planes físicos",
                    "sInfoEmpty": "Mostrando planes físicos de 0 al 0 de un total de 0 plan físicos ",
                    "sInfoFiltered": "(filtrado de un total de _MAX_ planes físico)",
                    "sInfoPostFix": "",
                    "sSearch": "Buscar planes físicos:",
                    "sUrl": "",
                    "sInfoThousands": ",",
                    "sLoadingRecords": "Cargando...",
                    "oPaginate": {
                        "sFirst": "Primero",
                        "sLast": "Último",
                        "sNext": "Siguiente",
                        "sPrevious": "Anterior"
                    },
                    "oAria": {
                        "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                        "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                    }
                },
                columns: [{
                    "targets": 'nosort',
                    "orderable": false
                },
                {
                    "targets": 'nosort',
                    "orderable": false
                },
                {
                    "targets": 'nosort',
                    "orderable": false
                }, {
                    "targets": 'nosort',
                    "orderable": false
                }, {
                    "targets": 'nosort',
                    "orderable": false
                }
                ],
                order: [],

            });

}

function iniciaTablaPersonalEmpleados() {
    $("#tablaPersonalEmpleados").DataTable(
                {
                    destroy: true,
                    dom: 'Blrtip',
                    deferRender: true,
                    lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
                    language: {
                        "sProcessing": "Procesando...",
                        "sLengthMenu": "Mostrar _MENU_ ",
                        "sZeroRecords": "No se encontraron trabajadores",
                        "sEmptyTable": "Ningún dato disponible en esta tabla",
                        "sInfo": "Mostrando trabajadores del _START_ al _END_ de un total de _TOTAL_ trabajadores",
                        "sInfoEmpty": "Mostrando trabajadores del 0 al 0 de un total de 0 trabajadores",
                        "sInfoFiltered": "(filtrado de un total de _MAX_ trabajadores)",
                        "sInfoPostFix": "",
                        "sSearch": "Buscar trabajador:",
                        "sUrl": "",
                        "sInfoThousands": ",",
                        "sLoadingRecords": "Cargando...",
                        "oPaginate": {
                            "sFirst": "Primero",
                            "sLast": "Último",
                            "sNext": "Siguiente",
                            "sPrevious": "Anterior"
                        },
                        "oAria": {
                            "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                            "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                        }
                    },
                    columns: [{
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false,
                        "visible": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    }
                    ],
                    order: [],

                });
}


function inizializaTablaActividades() {
    $("#tablePlanActividadesFisicas").DataTable(
        {
            dom: 'fBlrtip',
            lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
            language: {
                "sProcessing": "Procesando...",
                "sLengthMenu": "Mostrar _MENU_ ",
                "sZeroRecords": "No se encontraron actividades físicas",
                "sEmptyTable": "Ningún dato disponible en esta tabla",
                "sInfo": "Mostrando planes de _START_ al _END_ de un total de _TOTAL_ actividades físicas",
                "sInfoEmpty": "Mostrando actividades fsicas de 0 al 0 de un total de 0 actividades físicas ",
                "sInfoFiltered": "(filtrado de un total de _MAX_ actividades físicas)",
                "sInfoPostFix": "",
                "sSearch": "Buscar actividades físicas:",
                "sUrl": "",
                "sInfoThousands": ",",
                "sLoadingRecords": "Cargando...",
                "oPaginate": {
                    "sFirst": "Primero",
                    "sLast": "Último",
                    "sNext": "Siguiente",
                    "sPrevious": "Anterior"
                },
                "oAria": {
                    "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                    "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                }
            },
            columns: [{
                "targets": 'nosort',
                "orderable": false
            },
            {
                "targets": 'nosort',
                "orderable": false
            },
            {
                "targets": 'nosort',
                "orderable": false
            },
            {
                "targets": 'nosort',
                "orderable": false
            },
            {
                "targets": 'nosort',
                "orderable": false
            }
            ],
            order: [],

        });

}

function iniciaTablaNotaEvolucion() {
    $("#tablaNotaEvolucion").DataTable(
                {
                    responsive: true,
                    dom: 'fBlrtip',
                    lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
                    language: {
                        "sProcessing": "Procesando...",
                        "sLengthMenu": "Mostrar _MENU_ ",
                        "sZeroRecords": "No se encontraron notas de evolución médica",
                        "sEmptyTable": "Ningún dato disponible en esta tabla",
                        "sInfo": "Mostrando notas de evolución médica del _START_ al _END_ de un total de _TOTAL_",
                        "sInfoEmpty": "Mostrando notas de evolución médica del 0 al 0 de un total de 0",
                        "sInfoFiltered": "(filtrado de un total de _MAX_).",
                        "sInfoPostFix": "",
                        "sSearch": "Buscar  notas de evolución médica:",
                        "sUrl": "",
                        "sInfoThousands": ",",
                        "sLoadingRecords": "Cargando...",
                        "oPaginate": {
                            "sFirst": "Primero",
                            "sLast": "Último",
                            "sNext": "Siguiente",
                            "sPrevious": "Anterior"
                        },
                        "oAria": {
                            "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                            "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                        }
                    },
                    columns: [
                    {
                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false
                    }
                    ,
                    {
                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false
                    }
                    ,
                    {
                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false
                    }
                    ,
                    {
                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {//Columna adicional para rescargar adjuntos en apartado de consulta
                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false
                    }
                    ],
                    order: [],

                });
}

function iniciaTablaNotaEvolucionModificacion() {
    $("#tablaNotaEvolucionModificacion").DataTable(
                {
                    responsive: true,
                    dom: 'fBlrtip',
                    lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
                    language: {
                        "sProcessing": "Procesando...",
                        "sLengthMenu": "Mostrar _MENU_ ",
                        "sZeroRecords": "No se encontraron notas de evolución médica",
                        "sEmptyTable": "Ningún dato disponible en esta tabla",
                        "sInfo": "Mostrando notas de evolución médica del _START_ al _END_ de un total de _TOTAL_",
                        "sInfoEmpty": "Mostrando notas de evolución médica del 0 al 0 de un total de 0",
                        "sInfoFiltered": "(filtrado de un total de _MAX_).",
                        "sInfoPostFix": "",
                        "sSearch": "Buscar  notas de evolución médica:",
                        "sUrl": "",
                        "sInfoThousands": ",",
                        "sLoadingRecords": "Cargando...",
                        "oPaginate": {
                            "sFirst": "Primero",
                            "sLast": "Último",
                            "sNext": "Siguiente",
                            "sPrevious": "Anterior"
                        },
                        "oAria": {
                            "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                            "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                        }
                    },
                    columns: [
                    {
                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false
                    }
                    ,
                    {
                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false
                    }
                    ,
                    {
                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false
                    }
                    ,
                    {
                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false
                    }
                    ],
                    order: [],

                });
}

function iniciaTablaUsuarios() {
    var accionUsuario = getUrlVars()['accion'];

    $("#dtEmpleados").DataTable(
                {
                    responsive: true,
                    dom: 'Blrtip',
                    lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
                    language: {
                        "sProcessing": "Procesando...",
                        "sLengthMenu": "Mostrar _MENU_ ",
                        "sZeroRecords": "No se encontraron usuarios",
                        "sEmptyTable": "Ningún dato disponible en esta tabla",
                        "sInfo": "Mostrando usuarios del _START_ al _END_ de un total de _TOTAL_ usuarios",
                        "sInfoEmpty": "Mostrando usuarios del 0 al 0 de un total de 0 usuarios",
                        "sInfoFiltered": "(filtrado de un total de _MAX_).",
                        "sInfoPostFix": "",
                        "sSearch": "Buscar usuario:",
                        "sUrl": "",
                        "sInfoThousands": ",",
                        "sLoadingRecords": "Cargando...",
                        "oPaginate": {
                            "sFirst": "Primero",
                            "sLast": "Último",
                            "sNext": "Siguiente",
                            "sPrevious": "Anterior"
                        },
                        "oAria": {
                            "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                            "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                        }
                    },
                    columns: [
                    {
                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false,
                        "visible": false
                    }
                    ,
                    {
                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false
                    }
                    ,
                    {
                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false
                    }
                    ,
                    {
                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false,
                        "visible": false
                    },
                    {
                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false,
                        "visible": false
                    }
                    ,
                     {
                         "defaultContent": '',
                         "targets": 'nosort',
                         "orderable": false,
                         "visible": (accionUsuario != 1)
                     }
                    ,
                     {
                         "defaultContent": '',
                         "targets": 'nosort',
                         "orderable": false
                     }
                     ,
                     {
                         "defaultContent": '',
                         "targets": 'nosort',
                         "orderable": false
                     }
                    ],
                    order: [],

                });
}
function iniciaTablaNotificacionesPatron() {
    $("#tablaNotificacionesPatron").DataTable(
                {
                    destroy: true,
                    dom: 'fBlrtip',
                    deferRender: true,
                    lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
                    language: {
                        "sProcessing": "Procesando...",
                        "sLengthMenu": "Mostrar _MENU_ ",
                        "sZeroRecords": "No se encontraron notificaciones",
                        "sEmptyTable": "Ningún dato disponible en esta tabla",
                        "sInfo": "Mostrando notificaciones del _START_ al _END_ de un total de _TOTAL_ notificaciones",
                        "sInfoEmpty": "Mostrando notificaciones del 0 al 0 de un total de 0 notificaciones",
                        "sInfoFiltered": "(filtrado de un total de _MAX_ notificaciones)",
                        "sInfoPostFix": "",
                        "sSearch": "Buscar notificación:",
                        "sUrl": "",
                        "sInfoThousands": ",",
                        "sLoadingRecords": "Cargando...",
                        "oPaginate": {
                            "sFirst": "Primero",
                            "sLast": "Último",
                            "sNext": "Siguiente",
                            "sPrevious": "Anterior"
                        },
                        "oAria": {
                            "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                            "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                        }
                    },
                    columns: [{
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    }
                    ],
                    order: [],

                });
}

function iniciaTablaNotificacionesTrabajador() {
    $("#tablaNotificacionesTrabajador").DataTable(
                {
                    destroy: true,
                    dom: 'fBlrtip',
                    deferRender: true,
                    lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
                    language: {
                        "sProcessing": "Procesando...",
                        "sLengthMenu": "Mostrar _MENU_ ",
                        "sZeroRecords": "No se encontraron notificaciones",
                        "sEmptyTable": "Ningún dato disponible en esta tabla",
                        "sInfo": "Mostrando notificaciones del _START_ al _END_ de un total de _TOTAL_ notificaciones",
                        "sInfoEmpty": "Mostrando notificaciones del 0 al 0 de un total de 0 notificaciones",
                        "sInfoFiltered": "(filtrado de un total de _MAX_ notificaciones)",
                        "sInfoPostFix": "",
                        "sSearch": "Buscar notificación:",
                        "sUrl": "",
                        "sInfoThousands": ",",
                        "sLoadingRecords": "Cargando...",
                        "oPaginate": {
                            "sFirst": "Primero",
                            "sLast": "Último",
                            "sNext": "Siguiente",
                            "sPrevious": "Anterior"
                        },
                        "oAria": {
                            "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                            "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                        }
                    },
                    columns: [{
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    }
                    ],
                    order: [],

                });
}

function iniciaTablaBajaPoliticas() {
    $("#tablaBajaPoliticas").DataTable(
                {
                    destroy: true,
                    dom: 'fBlrtip',
                    deferRender: true,
                    lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
                    language: {
                        "sProcessing": "Procesando...",
                        "sLengthMenu": "Mostrar _MENU_ ",
                        "sZeroRecords": "No se encontraron documentos",
                        "sEmptyTable": "Ningún dato disponible en esta tabla",
                        "sInfo": "Mostrando documentos del _START_ al _END_ de un total de _TOTAL_ documentos",
                        "sInfoEmpty": "Mostrando documentos del 0 al 0 de un total de 0 documentos",
                        "sInfoFiltered": "(filtrado de un total de _MAX_ documentos)",
                        "sInfoPostFix": "",
                        "sSearch": "Buscar documento:",
                        "sUrl": "",
                        "sInfoThousands": ",",
                        "sLoadingRecords": "Cargando...",
                        "oPaginate": {
                            "sFirst": "Primero",
                            "sLast": "Último",
                            "sNext": "Siguiente",
                            "sPrevious": "Anterior"
                        },
                        "oAria": {
                            "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                            "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                        }
                    },
                    columns: [{
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    }
                    ],
                    order: [],

                });
}

function iniciaTablaConsultaPoliticas() {
    $("#tablaConsultaPoliticas").DataTable(
                {
                    destroy: true,
                    dom: 'fBlrtip',
                    deferRender: true,
                    lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
                    language: {
                        "sProcessing": "Procesando...",
                        "sLengthMenu": "Mostrar _MENU_ ",
                        "sZeroRecords": "No se encontraron documentos",
                        "sEmptyTable": "Ningún dato disponible en esta tabla",
                        "sInfo": "Mostrando documentos del _START_ al _END_ de un total de _TOTAL_ documentos",
                        "sInfoEmpty": "Mostrando documentos del 0 al 0 de un total de 0 documentos",
                        "sInfoFiltered": "(filtrado de un total de _MAX_ documentos)",
                        "sInfoPostFix": "",
                        "sSearch": "Buscar documento:",
                        "sUrl": "",
                        "sInfoThousands": ",",
                        "sLoadingRecords": "Cargando...",
                        "oPaginate": {
                            "sFirst": "Primero",
                            "sLast": "Último",
                            "sNext": "Siguiente",
                            "sPrevious": "Anterior"
                        },
                        "oAria": {
                            "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                            "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                        }
                    },
                    columns: [{
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    }
                    ],
                    order: [],

                });
}

function iniciaTablaModificacionPoliticas() {
    $("#tablaModificacionPoliticas").DataTable(
                {
                    destroy: true,
                    dom: 'fBlrtip',
                    deferRender: true,
                    lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
                    language: {
                        "sProcessing": "Procesando...",
                        "sLengthMenu": "Mostrar _MENU_ ",
                        "sZeroRecords": "No se encontraron documentos",
                        "sEmptyTable": "Ningún dato disponible en esta tabla",
                        "sInfo": "Mostrando documentos del _START_ al _END_ de un total de _TOTAL_ documentos",
                        "sInfoEmpty": "Mostrando documentos del 0 al 0 de un total de 0 documentos",
                        "sInfoFiltered": "(filtrado de un total de _MAX_ documentos)",
                        "sInfoPostFix": "",
                        "sSearch": "Buscar documento:",
                        "sUrl": "",
                        "sInfoThousands": ",",
                        "sLoadingRecords": "Cargando...",
                        "oPaginate": {
                            "sFirst": "Primero",
                            "sLast": "Último",
                            "sNext": "Siguiente",
                            "sPrevious": "Anterior"
                        },
                        "oAria": {
                            "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                            "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                        }
                    },
                    columns: [{
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    }
                    ],
                    order: [],

                });
}

function iniciaTablaBuzonDeQuejas(tipoAcceso) {

    var oculta = true;

    if (tipoAcceso == "Colaborador") {
        oculta = false;
    }
    $("#tablaConsultaBuzon").DataTable(
                {
                    destroy: true,
                    dom: 'fBlrtip',
                    lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
                    language: {
                        "sProcessing": "Procesando...",
                        "sLengthMenu": "Mostrar _MENU_ ",
                        "sZeroRecords": "No se encontraron quejas",
                        "sEmptyTable": "Ningún dato disponible en esta tabla",
                        "sInfo": "Mostrando quejas del _START_ al _END_ de un total de _TOTAL_ quejas",
                        "sInfoEmpty": "Mostrando quejas del 0 al 0 de un total de 0 quejas",
                        "sInfoFiltered": "(filtrado de un total de _MAX_ quejas)",
                        "sInfoPostFix": "",
                        "sSearch": "Buscar queja:",
                        "sUrl": "",
                        "sInfoThousands": ",",
                        "sLoadingRecords": "Cargando...",
                        "oPaginate": {
                            "sFirst": "Primero",
                            "sLast": "Último",
                            "sNext": "Siguiente",
                            "sPrevious": "Anterior"
                        },
                        "oAria": {
                            "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                            "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                        }
                    },
                    columns: [{
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false,
                        "visible": oculta
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    }
                    ],
                    order: [],

                });

    $("#tablaConsultaBuzonSeguimientos").DataTable(
                {
                    destroy: true,
                    dom: 'fBlrtip',
                    lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
                    language: {
                        "sProcessing": "Procesando...",
                        "sLengthMenu": "Mostrar _MENU_ ",
                        "sZeroRecords": "No se encontraron seguimientos",
                        "sEmptyTable": "Ningún dato disponible en esta tabla",
                        "sInfo": "Mostrando seguimientos del _START_ al _END_ de un total de _TOTAL_ seguimientos",
                        "sInfoEmpty": "Mostrando seguimientos del 0 al 0 de un total de 0 seguimientos",
                        "sInfoFiltered": "(filtrado de un total de _MAX_ seguimientos)",
                        "sInfoPostFix": "",
                        "sSearch": "Buscar seguimiento:",
                        "sUrl": "",
                        "sInfoThousands": ",",
                        "sLoadingRecords": "Cargando...",
                        "oPaginate": {
                            "sFirst": "Primero",
                            "sLast": "Último",
                            "sNext": "Siguiente",
                            "sPrevious": "Anterior"
                        },
                        "oAria": {
                            "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                            "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                        }
                    },
                    columns: [{
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false,

                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    }
                    ],
                    order: [],

                });
}



function iniciaTablaBajaPrevencion() {
    $("#tablaBajaPrevencion").DataTable(
                {
                    destroy: true,
                    dom: 'fBlrtip',
                    lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
                    language: {
                        "sProcessing": "Procesando...",
                        "sLengthMenu": "Mostrar _MENU_ ",
                        "sZeroRecords": "No se encontraron eventos",
                        "sEmptyTable": "Ningún dato disponible en esta tabla",
                        "sInfo": "Mostrando eventos del _START_ al _END_ de un total de _TOTAL_ eventos",
                        "sInfoEmpty": "Mostrando eventos del 0 al 0 de un total de 0 eventos",
                        "sInfoFiltered": "(filtrado de un total de _MAX_ eventos)",
                        "sInfoPostFix": "",
                        "sSearch": "Buscar evento:",
                        "sUrl": "",
                        "sInfoThousands": ",",
                        "sLoadingRecords": "Cargando...",
                        "oPaginate": {
                            "sFirst": "Primero",
                            "sLast": "Último",
                            "sNext": "Siguiente",
                            "sPrevious": "Anterior"
                        },
                        "oAria": {
                            "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                            "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                        }
                    },
                    columns: [{
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    }
                    ],
                    order: [],

                });
}

function iniciaTablaConsultaPrevencion() {
    $("#tablaConsultaPrevencion").DataTable(
                {
                    destroy: true,
                    dom: 'fBlrtip',
                    lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
                    language: {
                        "sProcessing": "Procesando...",
                        "sLengthMenu": "Mostrar _MENU_ ",
                        "sZeroRecords": "No se encontraron eventos",
                        "sEmptyTable": "Ningún dato disponible en esta tabla",
                        "sInfo": "Mostrando eventos del _START_ al _END_ de un total de _TOTAL_ eventos",
                        "sInfoEmpty": "Mostrando eventos del 0 al 0 de un total de 0 eventos",
                        "sInfoFiltered": "(filtrado de un total de _MAX_ eventos)",
                        "sInfoPostFix": "",
                        "sSearch": "Buscar evento:",
                        "sUrl": "",
                        "sInfoThousands": ",",
                        "sLoadingRecords": "Cargando...",
                        "oPaginate": {
                            "sFirst": "Primero",
                            "sLast": "Último",
                            "sNext": "Siguiente",
                            "sPrevious": "Anterior"
                        },
                        "oAria": {
                            "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                            "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                        }
                    },
                    columns: [{
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "targets": 'nosort',
                        "orderable": false
                    }
                    ],
                    order: [],

                });
}

function iniciaTablaModificacionPrevencion() {
    $("#tablaModificacionPrevencion").DataTable(
            {
                destroy: true,
                dom: 'fBlrtip',
                lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
                language: {
                    "sProcessing": "Procesando...",
                    "sLengthMenu": "Mostrar _MENU_ ",
                    "sZeroRecords": "No se encontraron eventos",
                    "sEmptyTable": "Ningún dato disponible en esta tabla",
                    "sInfo": "Mostrando eventos del _START_ al _END_ de un total de _TOTAL_ eventos",
                    "sInfoEmpty": "Mostrando eventos del 0 al 0 de un total de 0 eventos",
                    "sInfoFiltered": "(filtrado de un total de _MAX_ eventos)",
                    "sInfoPostFix": "",
                    "sSearch": "Buscar evento:",
                    "sUrl": "",
                    "sInfoThousands": ",",
                    "sLoadingRecords": "Cargando...",
                    "oPaginate": {
                        "sFirst": "Primero",
                        "sLast": "Último",
                        "sNext": "Siguiente",
                        "sPrevious": "Anterior"
                    },
                    "oAria": {
                        "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                        "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                    }
                },
                columns: [{
                    "targets": 'nosort',
                    "orderable": false
                },
                {
                    "targets": 'nosort',
                    "orderable": false
                },
                {
                    "targets": 'nosort',
                    "orderable": false
                },
                {
                    "targets": 'nosort',
                    "orderable": false
                },
                {
                    "targets": 'nosort',
                    "orderable": false
                },
                {
                    "targets": 'nosort',
                    "orderable": false
                }
                //{
                //    "targets": 'nosort',
                //    "orderable": false
                //},
                //{
                //    "targets": 'nosort',
                //    "orderable": false
                //}
                ],
                order: [],

            });
}


/**
* Permite obtener los parametros de la URL actual.
*/
function getUrlVars() {
    var vars = {
    };
    var parts = window.location.href.replace(/[?&]+([^=&]+)=([^&]*)/gi, function (m, key, value) {
        vars[key]= value;
    });

    return vars;
}


function iniciaTablaMediciones() {
    $("#tablaMediciones").DataTable(
                {
                    responsive: true,
                    dom: 'fBlrtip',
                    lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
                    language: {
                        "sProcessing": "Procesando...",
                        "sLengthMenu": "Mostrar _MENU_ ",
                        "sZeroRecords": "No se encontraron mediciones",
                        "sEmptyTable": "Ningún dato disponible en esta tabla",
                        "sInfo": "Mostrando mediciones del _START_ al _END_ de un total de _TOTAL_",
                        "sInfoEmpty": "Mostrando mediciones del 0 al 0 de un total de 0",
                        "sInfoFiltered": "(filtrado de un total de _MAX_).",
                        "sInfoPostFix": "",
                        "sSearch": "Buscar mediciones:",
                        "sUrl": "",
                        "sInfoThousands": ",",
                        "sLoadingRecords": "Cargando...",
                        "oPaginate": {
                            "sFirst": "Primero",
                            "sLast": "Último",
                            "sNext": "Siguiente",
                            "sPrevious": "Anterior"
                        },
                        "oAria": {
                            "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                            "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                        }
                    },
                    columns: [
                    {
                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false,
                        "visible": false
                    }
                    ,
                    {
                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false
                    }
                    ,
                    {
                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false
                    }
                    ,
                    {
                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false
                    }
                    ,
                     {
                         "defaultContent": '',
                         "targets": 'nosort',
                         "orderable": false
                     },
                    {
                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false
                    },
                    {
                        "defaultContent": '',
                        "targets": 'nosort',
                        "orderable": false
                    }
                    ],
                    order: [],

                });
}
function iniciaTablaHistoria() {
    $("#tablaHistoria").DataTable(
        {
            dom: 'fBlrtip',
            lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
            language: {
                "sProcessing": "Procesando...",
                "sLengthMenu": "Mostrar _MENU_ ",
                "sZeroRecords": "No se encontraron historias clínicas",
                "sEmptyTable": "Ningún dato disponible en esta tabla",
                "sInfo": "Mostrando historias del _START_ al _END_ de un total de _TOTAL_ historias",
                "sInfoEmpty": "Mostrando historias del 0 al 0 de un total de 0 historias",
                "sInfoFiltered": "(filtrado de un total de _MAX_ historias)",
                "sInfoPostFix": "",
                "sSearch": "Buscar:",
                "sUrl": "",
                "sInfoThousands": ",",
                "sLoadingRecords": "Cargando...",
                "oPaginate": {
                    "sFirst": "Primero",
                    "sLast": "Último",
                    "sNext": "Siguiente",
                    "sPrevious": "Anterior"
                },
                "oAria": {
                    "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                    "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                }
            },
            columns: [
        {
            "targets": 'nosort',
            "orderable": false
        },
    {
        "targets": 'nosort',
        "orderable": false
    },
        {
            "targets": 'nosort',
            "orderable": false
        },
            {
                "targets": 'nosort',
                "orderable": false
            },
        {
            "targets": 'nosort',
            "orderable": false
        },
            {
                "targets": 'nosort',
                "orderable": false
            }
            ],
            order: [],

        });
}
function fn_IniciaTablaCentroTrabajo() {
    $("#tablaCentroDeTrabajo").DataTable(
    {
        dom: 'fBlrtip',
        lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
        language: {
            "sProcessing": "Procesando...",
            "sLengthMenu": "Mostrar _MENU_ ",
            "sZeroRecords": "No se encontraron centros de trabajo",
            "sEmptyTable": "Ningún dato disponible en esta tabla",
            "sInfo": "Mostrando centros de trabajo del _START_ al _END_ de un total de _TOTAL_ centros de trabajo",
            "sInfoEmpty": "Mostrando centros de trabajo del 0 al 0 de un total de 0 centros de trabajo",
            "sInfoFiltered": "(filtrado de un total de _MAX_ centros de trabajo)",
            "sInfoPostFix": "",
            "sSearch": "Buscar centro de trabajo:",
            "sUrl": "",
            "sInfoThousands": ",",
            "sLoadingRecords": "Cargando...",
            "oPaginate": {
                "sFirst": "Primero",
                "sLast": "Último",
                "sNext": "Siguiente",
                "sPrevious": "Anterior"
            },
            "oAria": {
                "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                "sSortDescending": ": Activar para ordenar la columna de manera descendente"
            }
        },
        columns: [{
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        }
        ],
        order: [],

    });
}
//datatable para politicas
function fn_IniciaTablasPoliticas() {
    $("#tablaPoliticasBaja").DataTable(
    {
        dom: 'fBlrtip',
        lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
        language: {
            "sProcessing": "Procesando...",
            "sLengthMenu": "Mostrar _MENU_ ",
            "sZeroRecords": "No se encontraron políticas",
            "sEmptyTable": "Ningún dato disponible en esta tabla",
            "sInfo": "Mostrando políticas del _START_ al _END_ de un total de _TOTAL_ políticas",
            "sInfoEmpty": "Mostrando políticas del 0 al 0 de un total de 0 políticas",
            "sInfoFiltered": "(filtrado de un total de _MAX_ políticas)",
            "sInfoPostFix": "",
            "sSearch": "Buscar políticas:",
            "sUrl": "",
            "sInfoThousands": ",",
            "sLoadingRecords": "Cargando...",
            "oPaginate": {
                "sFirst": "Primero",
                "sLast": "Último",
                "sNext": "Siguiente",
                "sPrevious": "Anterior"
            },
            "oAria": {
                "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                "sSortDescending": ": Activar para ordenar la columna de manera descendente"
            }
        },
        columns: [{
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        }
        ],
        order: [],

    });
    $("#tablaPoliticasConsulta").DataTable(
    {
        dom: 'fBlrtip',
        lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
        language: {
            "sProcessing": "Procesando...",
            "sLengthMenu": "Mostrar _MENU_ ",
            "sZeroRecords": "No se encontraron políticas",
            "sEmptyTable": "Ningún dato disponible en esta tabla",
            "sInfo": "Mostrando políticas del _START_ al _END_ de un total de _TOTAL_ políticas",
            "sInfoEmpty": "Mostrando políticas del 0 al 0 de un total de 0 políticas",
            "sInfoFiltered": "(filtrado de un total de _MAX_ políticas)",
            "sInfoPostFix": "",
            "sSearch": "Buscar políticas:",
            "sUrl": "",
            "sInfoThousands": ",",
            "sLoadingRecords": "Cargando...",
            "oPaginate": {
                "sFirst": "Primero",
                "sLast": "Último",
                "sNext": "Siguiente",
                "sPrevious": "Anterior"
            },
            "oAria": {
                "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                "sSortDescending": ": Activar para ordenar la columna de manera descendente"
            }
        },
        columns: [{
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        }
        ],
        order: [],

    });
    $("#tablaPoliticasModificacion").DataTable(
    {
        dom: 'fBlrtip',
        lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
        language: {
            "sProcessing": "Procesando...",
            "sLengthMenu": "Mostrar _MENU_ ",
            "sZeroRecords": "No se encontraron políticas",
            "sEmptyTable": "Ningún dato disponible en esta tabla",
            "sInfo": "Mostrando políticas del _START_ al _END_ de un total de _TOTAL_ políticas",
            "sInfoEmpty": "Mostrando políticas del 0 al 0 de un total de 0 políticas",
            "sInfoFiltered": "(filtrado de un total de _MAX_ políticas)",
            "sInfoPostFix": "",
            "sSearch": "Buscar políticas:",
            "sUrl": "",
            "sInfoThousands": ",",
            "sLoadingRecords": "Cargando...",
            "oPaginate": {
                "sFirst": "Primero",
                "sLast": "Último",
                "sNext": "Siguiente",
                "sPrevious": "Anterior"
            },
            "oAria": {
                "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                "sSortDescending": ": Activar para ordenar la columna de manera descendente"
            }
        },
        columns: [{
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        }
        ],
        order: [],

    });
    $("#tablaPoliticasTrabajador").DataTable(
    {
        dom: 'fBlrtip',
        lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
        language: {
            "sProcessing": "Procesando...",
            "sLengthMenu": "Mostrar _MENU_ ",
            "sZeroRecords": "No se encontraron políticas",
            "sEmptyTable": "Ningún dato disponible en esta tabla",
            "sInfo": "Mostrando políticas del _START_ al _END_ de un total de _TOTAL_ políticas",
            "sInfoEmpty": "Mostrando políticas del 0 al 0 de un total de 0 políticas",
            "sInfoFiltered": "(filtrado de un total de _MAX_ políticas)",
            "sInfoPostFix": "",
            "sSearch": "Buscar políticas:",
            "sUrl": "",
            "sInfoThousands": ",",
            "sLoadingRecords": "Cargando...",
            "oPaginate": {
                "sFirst": "Primero",
                "sLast": "Último",
                "sNext": "Siguiente",
                "sPrevious": "Anterior"
            },
            "oAria": {
                "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                "sSortDescending": ": Activar para ordenar la columna de manera descendente"
            }
        },
        columns: [{
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        }
        ],
        order: [],

    });
}
//datatable para envio y seguimiento de cuestionarios
function fn_IniciaTablasEnvioCuestionarios() {
    $("#tablaEnvioCuestionario").DataTable(
    {
        dom: 'fBlrtip',
        lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
        language: {
            "sProcessing": "Procesando...",
            "sLengthMenu": "Mostrar _MENU_ ",
            "sZeroRecords": "No se encontraron trabajadores",
            "sEmptyTable": "Ningún dato disponible en esta tabla",
            "sInfo": "Mostrando trabajadores del _START_ al _END_ de un total de _TOTAL_ trabajadores",
            "sInfoEmpty": "Mostrando trabajadores del 0 al 0 de un total de 0 trabajadores",
            "sInfoFiltered": "(filtrado de un total de _MAX_ trabajadores)",
            "sInfoPostFix": "",
            "sSearch": "Buscar trabajador:",
            "sUrl": "",
            "sInfoThousands": ",",
            "sLoadingRecords": "Cargando...",
            "oPaginate": {
                "sFirst": "Primero",
                "sLast": "Último",
                "sNext": "Siguiente",
                "sPrevious": "Anterior"
            },
            "oAria": {
                "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                "sSortDescending": ": Activar para ordenar la columna de manera descendente"
            }
        },
        columns: [{
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "className": 'select-checkbox',
            "orderable": false
        }
        ],
        order: [],

    });
    $("#tablaSeguimientoCuestionario").DataTable(
   {
       dom: 'fBlrtip',
       lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
       language: {
           "sProcessing": "Procesando...",
           "sLengthMenu": "Mostrar _MENU_ ",
           "sZeroRecords": "No se encontraron trabajadores",
           "sEmptyTable": "Ningún dato disponible en esta tabla",
           "sInfo": "Mostrando trabajadores del _START_ al _END_ de un total de _TOTAL_ trabajadores",
           "sInfoEmpty": "Mostrando trabajadores del 0 al 0 de un total de 0 trabajadores",
           "sInfoFiltered": "(filtrado de un total de _MAX_ trabajadores)",
           "sInfoPostFix": "",
           "sSearch": "Buscar trabajador:",
           "sUrl": "",
           "sInfoThousands": ",",
           "sLoadingRecords": "Cargando...",
           "oPaginate": {
               "sFirst": "Primero",
               "sLast": "Último",
               "sNext": "Siguiente",
               "sPrevious": "Anterior"
           },
           "oAria": {
               "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
               "sSortDescending": ": Activar para ordenar la columna de manera descendente"
           }
       },
       columns: [{
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       }
       ],
       order: [],

   });
    $("#tablaSeguimientoGuiasEmpleado").DataTable(
    {
        destroy: true,
        dom: 'fBlrtip',
        lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
        language: {
            "sProcessing": "Procesando...",
            "sLengthMenu": "Mostrar _MENU_ ",
            "sZeroRecords": "No se encontraron cuestionarios",
            "sEmptyTable": "Ningún dato disponible en esta tabla",
            "sInfo": "Mostrando cuestionarios del _START_ al _END_ de un total de _TOTAL_ cuestionarios",
            "sInfoEmpty": "Mostrando cuestionarios del 0 al 0 de un total de 0 cuestionarios",
            "sInfoFiltered": "(filtrado de un total de _MAX_ cuestionarios)",
            "sInfoPostFix": "",
            "sSearch": "Buscar cuestionario:",
            "sUrl": "",
            "sInfoThousands": ",",
            "sLoadingRecords": "Cargando...",
            "oPaginate": {
                "sFirst": "Primero",
                "sLast": "Último",
                "sNext": "Siguiente",
                "sPrevious": "Anterior"
            },
            "oAria": {
                "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                "sSortDescending": ": Activar para ordenar la columna de manera descendente"
            }
        },
        columns: [{
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        }
        ],
        order: [],

    });
}
//datatable de  diagnostico
function fn_IniciaTablaDiagnostico() {
    $("#tablaDiagnostico").DataTable(
   {
       dom: 'fBlrtip',
       deferRender: true,
       lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
       language: {
           "sProcessing": "Procesando...",
           "sLengthMenu": "Mostrar _MENU_ ",
           "sZeroRecords": "No se encontraron trabajadores",
           "sEmptyTable": "Ningún dato disponible en esta tabla",
           "sInfo": "Mostrando trabajadores del _START_ al _END_ de un total de _TOTAL_ trabajadores",
           "sInfoEmpty": "Mostrando trabajadores del 0 al 0 de un total de 0 trabajadores",
           "sInfoFiltered": "(filtrado de un total de _MAX_ trabajadores)",
           "sInfoPostFix": "",
           "sSearch": "Buscar trabajador:",
           "sUrl": "",
           "sInfoThousands": ",",
           "sLoadingRecords": "Cargando...",
           "oPaginate": {
               "sFirst": "Primero",
               "sLast": "Último",
               "sNext": "Siguiente",
               "sPrevious": "Anterior"
           },
           "oAria": {
               "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
               "sSortDescending": ": Activar para ordenar la columna de manera descendente"
           }
       },
       columns: [{
           "targets": 'nosort',
           "orderable": false,
           "visible": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false,
           "visible": false
       },
       {
           "targets": 'nosort',
           "orderable": false,
           "visible": false
       }
       ],
       order: [],

   });
}
//iniciar tablas para el modulo de promover
function fn_IniciaTablasEventos() {
    //datatable para enventos individuales
    $("#tablaEventoIndividual").DataTable(
   {
       dom: 'fBlrtip',
       lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
       language: {
           "sProcessing": "Procesando...",
           "sLengthMenu": "Mostrar _MENU_ ",
           "sZeroRecords": "No se encontraron eventos",
           "sEmptyTable": "Ningún dato disponible en esta tabla",
           "sInfo": "Mostrando eventos del _START_ al _END_ de un total de _TOTAL_ eventos",
           "sInfoEmpty": "Mostrando eventos del 0 al 0 de un total de 0 eventos",
           "sInfoFiltered": "(filtrado de un total de _MAX_ eventos)",
           "sInfoPostFix": "",
           "sSearch": "Buscar eventos:",
           "sUrl": "",
           "sInfoThousands": ",",
           "sLoadingRecords": "Cargando...",
           "oPaginate": {
               "sFirst": "Primero",
               "sLast": "Último",
               "sNext": "Siguiente",
               "sPrevious": "Anterior"
           },
           "oAria": {
               "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
               "sSortDescending": ": Activar para ordenar la columna de manera descendente"
           }
       },
       columns: [{
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       }
       ],
       order: [],

   });
    //datatable para la asignacion individual
    $("#tablaAsignacionIndividual").DataTable(
  {
      dom: 'fBlrtip',
      lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
      language: {
          "sProcessing": "Procesando...",
          "sLengthMenu": "Mostrar _MENU_ ",
          "sZeroRecords": "No se encontraron actividades",
          "sEmptyTable": "Ningún dato disponible en esta tabla",
          "sInfo": "Mostrando actividades del _START_ al _END_ de un total de _TOTAL_ actividades",
          "sInfoEmpty": "Mostrando actividades del 0 al 0 de un total de 0 actividades",
          "sInfoFiltered": "(filtrado de un total de _MAX_ actividades)",
          "sInfoPostFix": "",
          "sSearch": "Buscar trabajador:",
          "sUrl": "",
          "sInfoThousands": ",",
          "sLoadingRecords": "Cargando...",
          "oPaginate": {
              "sFirst": "Primero",
              "sLast": "Último",
              "sNext": "Siguiente",
              "sPrevious": "Anterior"
          },
          "oAria": {
              "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
              "sSortDescending": ": Activar para ordenar la columna de manera descendente"
          }
      },
      columns: [{
          "targets": 'nosort',
          "orderable": false
      },
      {
          "targets": 'nosort',
          "orderable": false
      },
      {
          "targets": 'nosort',
          "orderable": false
      },
      {
          "targets": 'nosort',
          "orderable": false
      },
      {
          "targets": 'nosort',
          "orderable": false
      }
      ],
      order: [],

  });
    //datatable para la asignacion grupal
    $("#tablaAsignacionGrupalSuscripcion").DataTable(
  {
      dom: 'fBlrtip',
      lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
      language: {
          "sProcessing": "Procesando...",
          "sLengthMenu": "Mostrar _MENU_ ",
          "sZeroRecords": "No se encontraron actividades",
          "sEmptyTable": "Ningún dato disponible en esta tabla",
          "sInfo": "Mostrando actividades del _START_ al _END_ de un total de _TOTAL_ actividades",
          "sInfoEmpty": "Mostrando actividades del 0 al 0 de un total de 0 actividades",
          "sInfoFiltered": "(filtrado de un total de _MAX_ actividades)",
          "sInfoPostFix": "",
          "sSearch": "Buscar:",
          "sUrl": "",
          "sInfoThousands": ",",
          "sLoadingRecords": "Cargando...",
          "oPaginate": {
              "sFirst": "Primero",
              "sLast": "Último",
              "sNext": "Siguiente",
              "sPrevious": "Anterior"
          },
          "oAria": {
              "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
              "sSortDescending": ": Activar para ordenar la columna de manera descendente"
          }
      },
      columns: [{
          "targets": 'nosort',
          "orderable": false
      },
      {
          "targets": 'nosort',
          "orderable": false
      },
      {
          "targets": 'nosort',
          "orderable": false
      },
      {
          "targets": 'nosort',
          "orderable": false
      },
      {
          "targets": 'nosort',
          "orderable": false
      },
      {
          "targets": 'nosort',
          "orderable": false
      }
      ],
      order: [],

  });
    //datatable para alta asignacion grupal
    $("#tablaAsignacionGrupalAlta").DataTable(
  {
      dom: 'fBlrtip',
      lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
      language: {
          "sProcessing": "Procesando...",
          "sLengthMenu": "Mostrar _MENU_ ",
          "sZeroRecords": "No se encontraron trabajadores",
          "sEmptyTable": "Ningún dato disponible en esta tabla",
          "sInfo": "Mostrando trabajadores del _START_ al _END_ de un total de _TOTAL_ trabajadores",
          "sInfoEmpty": "Mostrando trabajadores del 0 al 0 de un total de 0 trabajadores",
          "sInfoFiltered": "(filtrado de un total de _MAX_ trabajadores)",
          "sInfoPostFix": "",
          "sSearch": "Buscar trabajador:",
          "sUrl": "",
          "sInfoThousands": ",",
          "sLoadingRecords": "Cargando...",
          "oPaginate": {
              "sFirst": "Primero",
              "sLast": "Último",
              "sNext": "Siguiente",
              "sPrevious": "Anterior"
          },
          "oAria": {
              "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
              "sSortDescending": ": Activar para ordenar la columna de manera descendente"
          }
      },
      columns: [{
          "targets": 'nosort',
          "orderable": false
      },
      {
          "targets": 'nosort',
          "orderable": false
      },
      {
          "targets": 'nosort',
          "orderable": false
      },
      {
          "targets": 'nosort',
          "orderable": false
      }
      ],
      order: [],

  });
    //datatable para alta de asignacion suscripcion
    $("#tablaAsignacionSuscripcionAlta").DataTable(
  {
      dom: 'fBlrtip',
      lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
      language: {
          "sProcessing": "Procesando...",
          "sLengthMenu": "Mostrar _MENU_ ",
          "sZeroRecords": "No se encontraron trabajadores",
          "sEmptyTable": "Ningún dato disponible en esta tabla",
          "sInfo": "Mostrando trabajadores del _START_ al _END_ de un total de _TOTAL_ trabajadores",
          "sInfoEmpty": "Mostrando trabajadores del 0 al 0 de un total de 0 trabajadores",
          "sInfoFiltered": "(filtrado de un total de _MAX_ trabajadores)",
          "sInfoPostFix": "",
          "sSearch": "Buscar trabajador:",
          "sUrl": "",
          "sInfoThousands": ",",
          "sLoadingRecords": "Cargando...",
          "oPaginate": {
              "sFirst": "Primero",
              "sLast": "Último",
              "sNext": "Siguiente",
              "sPrevious": "Anterior"
          },
          "oAria": {
              "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
              "sSortDescending": ": Activar para ordenar la columna de manera descendente"
          }
      },
      columns: [{
          "targets": 'nosort',
          "orderable": false
      },
      {
          "targets": 'nosort',
          "orderable": false
      },
      {
          "targets": 'nosort',
          "orderable": false
      },
      {
          "targets": 'nosort',
          "orderable": false
      }
      ],
      order: [],

  });
    //datatable para el alta de asignacion grupal y suscripcion duracion de actividad
    $("#tablaAsignacionGrupalSuscripcionAltaDuracion").DataTable(
  {
      dom: 'fBlrtip',
      lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
      language: {
          "sProcessing": "Procesando...",
          "sLengthMenu": "Mostrar _MENU_ ",
          "sZeroRecords": "No se encontraron trabajadores",
          "sEmptyTable": "Ningún dato disponible en esta tabla",
          "sInfo": "Mostrando trabajadores del _START_ al _END_ de un total de _TOTAL_ trabajadores",
          "sInfoEmpty": "Mostrando trabajadores del 0 al 0 de un total de 0 trabajadores",
          "sInfoFiltered": "(filtrado de un total de _MAX_ trabajadores)",
          "sInfoPostFix": "",
          "sSearch": "Buscar trabajador:",
          "sUrl": "",
          "sInfoThousands": ",",
          "sLoadingRecords": "Cargando...",
          "oPaginate": {
              "sFirst": "Primero",
              "sLast": "Último",
              "sNext": "Siguiente",
              "sPrevious": "Anterior"
          },
          "oAria": {
              "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
              "sSortDescending": ": Activar para ordenar la columna de manera descendente"
          }
      },
      columns: [{
          "targets": 'nosort',
          "orderable": false
      },
      {
          "targets": 'nosort',
          "orderable": false
      },
      {
          "targets": 'nosort',
          "orderable": false
      },
      {
          "targets": 'nosort',
          "orderable": false
      },
      {
          "targets": 'nosort',
          "orderable": false
      }
      ],
      order: [],

  });
    //datatable para asignacionGrupal y suscripcion asistencia en consulta y modificacion
    $("#tablaAsignacionGrupalSuscripcionAsistencia").DataTable(
  {
      dom: 'fBlrtip',
      lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
      language: {
          "sProcessing": "Procesando...",
          "sLengthMenu": "Mostrar _MENU_ ",
          "sZeroRecords": "No se encontraron trabajadores",
          "sEmptyTable": "Ningún dato disponible en esta tabla",
          "sInfo": "Mostrando trabajadores del _START_ al _END_ de un total de _TOTAL_ trabajadores",
          "sInfoEmpty": "Mostrando trabajadores del 0 al 0 de un total de 0 trabajadores",
          "sInfoFiltered": "(filtrado de un total de _MAX_ trabajadores)",
          "sInfoPostFix": "",
          "sSearch": "Buscar trabajador:",
          "sUrl": "",
          "sInfoThousands": ",",
          "sLoadingRecords": "Cargando...",
          "oPaginate": {
              "sFirst": "Primero",
              "sLast": "Último",
              "sNext": "Siguiente",
              "sPrevious": "Anterior"
          },
          "oAria": {
              "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
              "sSortDescending": ": Activar para ordenar la columna de manera descendente"
          }
      },
      columns: [{
          "targets": 'nosort',
          "orderable": false
      },
      {
          "targets": 'nosort',
          "orderable": false
      },
      {
          "targets": 'nosort',
          "orderable": false
      },
      {
          "targets": 'nosort',
          "orderable": false
      }
      ],
      order: [],

  });
}
//iniciar tablas para el modulo de carpeta digital
function fn_IniciaTablasCapetaDigital() {
    //datatable para politicas de carpeta digital
    $("#tablaCDPoliticas").DataTable(
   {
       dom: 'fBlrtip',
       lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
       language: {
           "sProcessing": "Procesando...",
           "sLengthMenu": "Mostrar _MENU_ ",
           "sZeroRecords": "No se encontraron trabajadores",
           "sEmptyTable": "Ningún dato disponible en esta tabla",
           "sInfo": "Mostrando trabajadores del _START_ al _END_ de un total de _TOTAL_ trabajadores",
           "sInfoEmpty": "Mostrando trabajadores del 0 al 0 de un total de 0 trabajadores",
           "sInfoFiltered": "(filtrado de un total de _MAX_ trabajadores)",
           "sInfoPostFix": "",
           "sSearch": "Buscar trabajador:",
           "sUrl": "",
           "sInfoThousands": ",",
           "sLoadingRecords": "Cargando...",
           "oPaginate": {
               "sFirst": "Primero",
               "sLast": "Último",
               "sNext": "Siguiente",
               "sPrevious": "Anterior"
           },
           "oAria": {
               "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
               "sSortDescending": ": Activar para ordenar la columna de manera descendente"
           }
       },
       columns: [{
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       }
       ],
       order: [],

   });
    //datatable para identificacion de carpeta digital
    $("#tablaCDIdentificacion").DataTable(
   {
       dom: 'fBlrtip',
       lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
       language: {
           "sProcessing": "Procesando...",
           "sLengthMenu": "Mostrar _MENU_ ",
           "sZeroRecords": "No se encontraron trabajadores",
           "sEmptyTable": "Ningún dato disponible en esta tabla",
           "sInfo": "Mostrando trabajadores del _START_ al _END_ de un total de _TOTAL_ trabajadores",
           "sInfoEmpty": "Mostrando trabajadores del 0 al 0 de un total de 0 trabajadores",
           "sInfoFiltered": "(filtrado de un total de _MAX_ trabajadores)",
           "sInfoPostFix": "",
           "sSearch": "Buscar trabajador:",
           "sUrl": "",
           "sInfoThousands": ",",
           "sLoadingRecords": "Cargando...",
           "oPaginate": {
               "sFirst": "Primero",
               "sLast": "Último",
               "sNext": "Siguiente",
               "sPrevious": "Anterior"
           },
           "oAria": {
               "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
               "sSortDescending": ": Activar para ordenar la columna de manera descendente"
           }
       },
       columns: [{
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       }
       ],
       order: [],

   });
    //datatable para analisis en carpeta digital
    $("#tablaCDAnalisis").DataTable(
   {
       dom: 'fBlrtip',
       lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
       language: {
           "sProcessing": "Procesando...",
           "sLengthMenu": "Mostrar _MENU_ ",
           "sZeroRecords": "No se encontraron trabajadores",
           "sEmptyTable": "Ningún dato disponible en esta tabla",
           "sInfo": "Mostrando trabajadores del _START_ al _END_ de un total de _TOTAL_ trabajadores",
           "sInfoEmpty": "Mostrando trabajadores del 0 al 0 de un total de 0 trabajadores",
           "sInfoFiltered": "(filtrado de un total de _MAX_ trabajadores)",
           "sInfoPostFix": "",
           "sSearch": "Buscar trabajador:",
           "sUrl": "",
           "sInfoThousands": ",",
           "sLoadingRecords": "Cargando...",
           "oPaginate": {
               "sFirst": "Primero",
               "sLast": "Último",
               "sNext": "Siguiente",
               "sPrevious": "Anterior"
           },
           "oAria": {
               "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
               "sSortDescending": ": Activar para ordenar la columna de manera descendente"
           }
       },
       columns: [{
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       }
       ],
       order: [],

   });
    //datatable para prevencion en carpeta digital
    $("#tablaCDPrevencion").DataTable(
   {
       dom: 'fBlrtip',
       lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
       language: {
           "sProcessing": "Procesando...",
           "sLengthMenu": "Mostrar _MENU_ ",
           "sZeroRecords": "No se encontraron trabajadores",
           "sEmptyTable": "Ningún dato disponible en esta tabla",
           "sInfo": "Mostrando trabajadores del _START_ al _END_ de un total de _TOTAL_ trabajadores",
           "sInfoEmpty": "Mostrando trabajadores del 0 al 0 de un total de 0 trabajadores",
           "sInfoFiltered": "(filtrado de un total de _MAX_ trabajadores)",
           "sInfoPostFix": "",
           "sSearch": "Buscar trabajador:",
           "sUrl": "",
           "sInfoThousands": ",",
           "sLoadingRecords": "Cargando...",
           "oPaginate": {
               "sFirst": "Primero",
               "sLast": "Último",
               "sNext": "Siguiente",
               "sPrevious": "Anterior"
           },
           "oAria": {
               "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
               "sSortDescending": ": Activar para ordenar la columna de manera descendente"
           }
       },
       columns: [{
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       }
       ],
       order: [],

   });
    //datatable para quejas en carpeta digital
    $("#tablaCDQuejas").DataTable(
   {
       dom: 'fBlrtip',
       lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
       language: {
           "sProcessing": "Procesando...",
           "sLengthMenu": "Mostrar _MENU_ ",
           "sZeroRecords": "No se encontraron trabajadores",
           "sEmptyTable": "Ningún dato disponible en esta tabla",
           "sInfo": "Mostrando trabajadores del _START_ al _END_ de un total de _TOTAL_ trabajadores",
           "sInfoEmpty": "Mostrando trabajadores del 0 al 0 de un total de 0 trabajadores",
           "sInfoFiltered": "(filtrado de un total de _MAX_ trabajadores)",
           "sInfoPostFix": "",
           "sSearch": "Buscar trabajador:",
           "sUrl": "",
           "sInfoThousands": ",",
           "sLoadingRecords": "Cargando...",
           "oPaginate": {
               "sFirst": "Primero",
               "sLast": "Último",
               "sNext": "Siguiente",
               "sPrevious": "Anterior"
           },
           "oAria": {
               "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
               "sSortDescending": ": Activar para ordenar la columna de manera descendente"
           }
       },
       columns: [{
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       }
       ],
       order: [],

   });
    //datatable para reporte general en carpeta digital
    $("#tablaCDReporte").DataTable(
   {
       dom: 'fBlrtip',
       lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
       language: {
           "sProcessing": "Procesando...",
           "sLengthMenu": "Mostrar _MENU_ ",
           "sZeroRecords": "No se encontraron trabajadores",
           "sEmptyTable": "Ningún dato disponible en esta tabla",
           "sInfo": "Mostrando trabajadores del _START_ al _END_ de un total de _TOTAL_ trabajadores",
           "sInfoEmpty": "Mostrando trabajadores del 0 al 0 de un total de 0 trabajadores",
           "sInfoFiltered": "(filtrado de un total de _MAX_ trabajadores)",
           "sInfoPostFix": "",
           "sSearch": "Buscar trabajador:",
           "sUrl": "",
           "sInfoThousands": ",",
           "sLoadingRecords": "Cargando...",
           "oPaginate": {
               "sFirst": "Primero",
               "sLast": "Último",
               "sNext": "Siguiente",
               "sPrevious": "Anterior"
           },
           "oAria": {
               "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
               "sSortDescending": ": Activar para ordenar la columna de manera descendente"
           }
       },
       columns: [{
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       }
       ],
       order: [],

   });
    //datatable para dictamen en carpeta digital
    $("#tablaCDDictamen").DataTable(
   {
       dom: 'fBlrtip',
       lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
       language: {
           "sProcessing": "Procesando...",
           "sLengthMenu": "Mostrar _MENU_ ",
           "sZeroRecords": "No se encontraron trabajadores",
           "sEmptyTable": "Ningún dato disponible en esta tabla",
           "sInfo": "Mostrando trabajadores del _START_ al _END_ de un total de _TOTAL_ trabajadores",
           "sInfoEmpty": "Mostrando trabajadores del 0 al 0 de un total de 0 trabajadores",
           "sInfoFiltered": "(filtrado de un total de _MAX_ trabajadores)",
           "sInfoPostFix": "",
           "sSearch": "Buscar trabajador:",
           "sUrl": "",
           "sInfoThousands": ",",
           "sLoadingRecords": "Cargando...",
           "oPaginate": {
               "sFirst": "Primero",
               "sLast": "Último",
               "sNext": "Siguiente",
               "sPrevious": "Anterior"
           },
           "oAria": {
               "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
               "sSortDescending": ": Activar para ordenar la columna de manera descendente"
           }
       },
       columns: [{
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       }
       ],
       order: [],

   });
}
//datatable de centro de notificaciones
function fn_IniciaTablaCentroNotificaciones() {
    $("#tablaCentroNotificaciones").DataTable(
   {
       destroy: true,
       dom: 'fBlrtip',
       lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
       language: {
           "sProcessing": "Procesando...",
           "sLengthMenu": "Mostrar _MENU_ ",
           "sZeroRecords": "No se encontraron notificaciones",
           "sEmptyTable": "Ningún dato disponible en esta tabla",
           "sInfo": "Mostrando notificaciones del _START_ al _END_ de un total de _TOTAL_ notificaciones",
           "sInfoEmpty": "Mostrando notificaciones del 0 al 0 de un total de 0 notificaciones",
           "sInfoFiltered": "(filtrado de un total de _MAX_ notificaciones)",
           "sInfoPostFix": "",
           "sSearch": "Buscar notificación:",
           "sUrl": "",
           "sInfoThousands": ",",
           "sLoadingRecords": "Cargando...",
           "oPaginate": {
               "sFirst": "Primero",
               "sLast": "Último",
               "sNext": "Siguiente",
               "sPrevious": "Anterior"
           },
           "oAria": {
               "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
               "sSortDescending": ": Activar para ordenar la columna de manera descendente"
           }
       },
       columns: [{
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       }
       ],
       order: [],

   });
    $("#tablaCentroNotificacionesTrabajador").DataTable(
   {
       destroy: true,
       dom: 'fBlrtip',
       lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
       language: {
           "sProcessing": "Procesando...",
           "sLengthMenu": "Mostrar _MENU_ ",
           "sZeroRecords": "No se encontraron notificaciones",
           "sEmptyTable": "Ningún dato disponible en esta tabla",
           "sInfo": "Mostrando notificaciones del _START_ al _END_ de un total de _TOTAL_ notificaciones",
           "sInfoEmpty": "Mostrando notificaciones del 0 al 0 de un total de 0 notificaciones",
           "sInfoFiltered": "(filtrado de un total de _MAX_ notificaciones)",
           "sInfoPostFix": "",
           "sSearch": "Buscar notificación:",
           "sUrl": "",
           "sInfoThousands": ",",
           "sLoadingRecords": "Cargando...",
           "oPaginate": {
               "sFirst": "Primero",
               "sLast": "Último",
               "sNext": "Siguiente",
               "sPrevious": "Anterior"
           },
           "oAria": {
               "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
               "sSortDescending": ": Activar para ordenar la columna de manera descendente"
           }
       },
       columns: [{
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       }
       ],
       order: [],

   });
}
//datatable de centro de quejas
function fn_IniciaTablaCentroQuejas() {
    $("#tablaCentroQuejas").DataTable(
   {
       dom: 'fBlrtip',
       lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
       language: {
           "sProcessing": "Procesando...",
           "sLengthMenu": "Mostrar _MENU_ ",
           "sZeroRecords": "No se encontraron tickets",
           "sEmptyTable": "Ningún dato disponible en esta tabla",
           "sInfo": "Mostrando tickets del _START_ al _END_ de un total de _TOTAL_ tickets",
           "sInfoEmpty": "Mostrando tickets del 0 al 0 de un total de 0 tickets",
           "sInfoFiltered": "(filtrado de un total de _MAX_ tickets)",
           "sInfoPostFix": "",
           "sSearch": "Buscar ticket:",
           "sUrl": "",
           "sInfoThousands": ",",
           "sLoadingRecords": "Cargando...",
           "oPaginate": {
               "sFirst": "Primero",
               "sLast": "Último",
               "sNext": "Siguiente",
               "sPrevious": "Anterior"
           },
           "oAria": {
               "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
               "sSortDescending": ": Activar para ordenar la columna de manera descendente"
           }
       },
       columns: [{
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       }
       ],
       order: [],

   });
}

//datatable para envio y seguimiento de cuestionarios
function fn_iniciaTablasPrevencion() {
    $("#tablaAsignacionIndividual").DataTable(
    {
        dom: 'fBlrtip',
        lengthMenu: [[5], [5]],
        language: {
            "sProcessing": "Procesando...",
            "sLengthMenu": "Mostrar _MENU_ ",
            "sZeroRecords": "No se encontraron trabajadores",
            "sEmptyTable": "Ningún dato disponible en esta tabla",
            "sInfo": "Mostrando trabajadores del _START_ al _END_ de un total de _TOTAL_ trabajadores",
            "sInfoEmpty": "Mostrando trabajadores del 0 al 0 de un total de 0 trabajadores",
            "sInfoFiltered": "(filtrado de un total de _MAX_ trabajadores)",
            "sInfoPostFix": "",
            "sSearch": "Buscar trabajador:",
            "sUrl": "",
            "sInfoThousands": ",",
            "sLoadingRecords": "Cargando...",
            "oPaginate": {
                "sFirst": "Primero",
                "sLast": "Último",
                "sNext": "Siguiente",
                "sPrevious": "Anterior"
            },
            "oAria": {
                "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                "sSortDescending": ": Activar para ordenar la columna de manera descendente"
            }
        },
        columns: [{
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "className": 'select-checkbox',
            "orderable": false
        }
        ],
        order: [],

    });


    $("#tablaAsignarGrupos").DataTable(
    {
        dom: 'fBlrtip',
        "scrollY": "400px",
        "scrollCollapse": true,
        "paging": false,
        language: {
            "sProcessing": "Procesando...",
            "sLengthMenu": "Mostrar _MENU_ ",
            "sZeroRecords": "No se encontraron grupos",
            "sEmptyTable": "Ningún dato disponible en esta tabla",
            "sInfo": "Mostrando grupos del _START_ al _END_ de un total de _TOTAL_ grupos",
            "sInfoEmpty": "Mostrando grupos del 0 al 0 de un total de 0 grupos",
            "sInfoFiltered": "(filtrado de un total de _MAX_ grupos)",
            "sInfoPostFix": "",
            "sSearch": "Buscar:",
            "sUrl": "",
            "sInfoThousands": ",",
            "sLoadingRecords": "Cargando...",
            "oPaginate": {
                "sFirst": "Primero",
                "sLast": "Último",
                "sNext": "Siguiente",
                "sPrevious": "Anterior"
            },
            "oAria": {
                "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                "sSortDescending": ": Activar para ordenar la columna de manera descendente"
            }
        },
        columns: [{
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
         {
             "targets": 'nosort',
             "orderable": false
         }
         ,
         {
             "targets": 'nosort',
             "orderable": false
         }
        ],
        order: [],
        'fnCreatedRow': function (nRow, aData, iDataIndex) {
            var a = iDataIndex +1;
            $(nRow).attr('id', 'rowGrupo_' +a); // or whatever you choose to set as the id
        }
    });

    //$("#tablaAsignarGrupos").DataTable(
    //{
    //    dom: 'fBlrtip',
    //    "scrollY": "400px",
    //    "scrollCollapse": true,
    //    "paging": false,    
    //    language: {
    //        "sProcessing": "Procesando...",
    //        "sLengthMenu": "Mostrar _MENU_ ",
    //        "sZeroRecords": "No se encontraron trabajadores",
    //        "sEmptyTable": "Ningún dato disponible en esta tabla",
    //        "sInfo": "Mostrando trabajadores del _START_ al _END_ de un total de _TOTAL_ trabajadores",
    //        "sInfoEmpty": "Mostrando trabajadores del 0 al 0 de un total de 0 trabajadores",
    //        "sInfoFiltered": "(filtrado de un total de _MAX_ trabajadores)",
    //        "sInfoPostFix": "",
    //        "sSearch": "Buscar:",
    //        "sUrl": "",
    //        "sInfoThousands": ",",
    //        "sLoadingRecords": "Cargando...",
    //        "oPaginate": {
    //            "sFirst": "Primero",
    //            "sLast": "Último",
    //            "sNext": "Siguiente",
    //            "sPrevious": "Anterior"
    //        },
    //        "oAria": {
    //            "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
    //            "sSortDescending": ": Activar para ordenar la columna de manera descendente"
    //        }
    //    },
    //    columns: [{
    //        "targets": 'nosort',
    //        "orderable": false
    //    },
    //    {
    //        "targets": 'nosort',
    //        "orderable": false
    //    },
    //    {
    //        "targets": 'nosort',
    //        "orderable": false
    //    },
    //    {
    //        "targets": 'nosort',
    //        "orderable": false
    //    },
    //    {
    //        "targets": 'nosort',
    //        "orderable": false
    //    },
    //    {
    //        "targets": 'nosort',
    //        "orderable": false
    //    },
    //     {
    //         "targets": 'nosort',
    //         "orderable": false
    //     }
    //    ],
    //    order: [],
    //    'fnCreatedRow': function (nRow, aData, iDataIndex) {
    //        var a = iDataIndex + 1;
    //        $(nRow).attr('id', 'rowGrupo_' + a); // or whatever you choose to set as the id
    //    }

    //});


    $("#tablaAsignacionTrabajadorGrupal").DataTable(
    {
        dom: 'fBlrtip',
        "scrollY": "200px",
        "scrollCollapse": true,
        lengthMenu: [[10, 25, 50, 100, -1], [10, 25, 50, 100, "Todos"]],
        language: {
            "sProcessing": "Procesando...",
            "sLengthMenu": "Mostrar _MENU_ ",
            "sZeroRecords": "No se encontraron trabajadores",
            "sEmptyTable": "Ningún dato disponible en esta tabla",
            "sInfo": "Mostrando trabajadores del _START_ al _END_ de un total de _TOTAL_ trabajadores",
            "sInfoEmpty": "Mostrando trabajadores del 0 al 0 de un total de 0 trabajadores",
            "sInfoFiltered": "(filtrado de un total de _MAX_ trabajadores)",
            "sInfoPostFix": "",
            "sSearch": "Buscar trabajador:",
            "sUrl": "",
            "sInfoThousands": ",",
            "sLoadingRecords": "Cargando...",
            "oPaginate": {
                "sFirst": "Primero",
                "sLast": "Último",
                "sNext": "Siguiente",
                "sPrevious": "Anterior"
            },
            "oAria": {
                "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                "sSortDescending": ": Activar para ordenar la columna de manera descendente"
            }
        },
        columns: [{
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        }
        ],
        order: [],

    });




    $("#tablaAsignarGruposConsulta").DataTable(
    {
        destroy: true,
        dom: 'fBlrtip',
        lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
        language: {
            "sProcessing": "Procesando...",
            "sLengthMenu": "Mostrar _MENU_ ",
            "sZeroRecords": "No se encontraron grupos",
            "sEmptyTable": "Ningún dato disponible en esta tabla",
            "sInfo": "Mostrando grupos del _START_ al _END_ de un total de _TOTAL_ grupos",
            "sInfoEmpty": "Mostrando grupos del 0 al 0 de un total de 0 grupos",
            "sInfoFiltered": "(filtrado de un total de _MAX_ grupos)",
            "sInfoPostFix": "",
            "sSearch": "Buscar grupo:",
            "sUrl": "",
            "sInfoThousands": ",",
            "sLoadingRecords": "Cargando...",
            "oPaginate": {
                "sFirst": "Primero",
                "sLast": "Último",
                "sNext": "Siguiente",
                "sPrevious": "Anterior"
            },
            "oAria": {
                "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                "sSortDescending": ": Activar para ordenar la columna de manera descendente"
            }
        },
        columns: [{
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        }
        ],
        order: [],
        'fnCreatedRow': function (nRow, aData, iDataIndex) {
            var a = iDataIndex +1;
            $(nRow).attr('id', 'rowGrupoConsulta_' +a); // or whatever you choose to set as the id
        }

    });





    $("#tablaConsultaTrabajadoresPorGrupo").DataTable(
    {
        dom: 'fBlrtip',
        lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
        language: {
            "sProcessing": "Procesando...",
            "sLengthMenu": "Mostrar _MENU_ ",
            "sZeroRecords": "No se encontraron trabajadores",
            "sEmptyTable": "Ningún dato disponible en esta tabla",
            "sInfo": "Mostrando trabajadores del _START_ al _END_ de un total de _TOTAL_ trabajadores",
            "sInfoEmpty": "Mostrando trabajadores del 0 al 0 de un total de 0 trabajadores",
            "sInfoFiltered": "(filtrado de un total de _MAX_ trabajadores)",
            "sInfoPostFix": "",
            "sSearch": "Buscar trabajador:",
            "sUrl": "",
            "sInfoThousands": ",",
            "sLoadingRecords": "Cargando...",
            "oPaginate": {
                "sFirst": "Primero",
                "sLast": "Último",
                "sNext": "Siguiente",
                "sPrevious": "Anterior"
            },
            "oAria": {
                "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                "sSortDescending": ": Activar para ordenar la columna de manera descendente"
            }
        },
        columns: [{
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        },
        {
            "targets": 'nosort',
            "orderable": false
        }
        ],
        order: [],
        'fnCreatedRow': function (nRow, aData, iDataIndex) {
            var a = iDataIndex +1;
            $(nRow).attr('id', 'rowGrupoConsulta_' +a); // or whatever you choose to set as the id
        }

    });


}






//datatables para el modulo de ayuda
function fn_iniciaTablasAyuda() {
    $("#tablaPreguntasFrecuentes").DataTable(
   {
       dom: 'fBlrtip',
       lengthMenu: [[10, 20, 30, -1], [10, 20, 30, "Todos"]],
       language: {
           "sProcessing": "Procesando...",
           "sLengthMenu": "Mostrar _MENU_ ",
           "sZeroRecords": "No se encontraron preguntas frecuentes",
           "sEmptyTable": "Ningún dato disponible en esta tabla",
           "sInfo": "Mostrando preguntas del _START_ al _END_ de un total de _TOTAL_ preguntas",
           "sInfoEmpty": "Mostrando preguntas del 0 al 0 de un total de 0 preguntas",
           "sInfoFiltered": "(filtrado de un total de _MAX_ preguntas)",
           "sInfoPostFix": "",
           "sSearch": "Buscar preguntas frecuentes:",
           "sUrl": "",
           "sInfoThousands": ",",
           "sLoadingRecords": "Cargando...",
           "oPaginate": {
               "sFirst": "Primero",
               "sLast": "Último",
               "sNext": "Siguiente",
               "sPrevious": "Anterior"
           },
           "oAria": {
               "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
               "sSortDescending": ": Activar para ordenar la columna de manera descendente"
           }
       },
       columns: [
           {
               "targets": 'nosort',
               "orderable": false
           }
       ],
       order: [],

   });
    $("#tablaVideosNom035").DataTable(
   {
       dom: 'fBlrtip',
       lengthMenu: [[15, 30, 45, -1], [15, 30, 45, "Todos"]],
       language: {
           "sProcessing": "Procesando...",
           "sLengthMenu": "Mostrar _MENU_ ",
           "sZeroRecords": "No se encontraron tema",
           "sEmptyTable": "Ningún dato disponible en esta tabla",
           "sInfo": "Mostrando tema del _START_ al _END_ de un total de _TOTAL_ temas",
           "sInfoEmpty": "Mostrando temas del 0 al 0 de un total de 0 temas",
           "sInfoFiltered": "(filtrado de un total de _MAX_ temas)",
           "sInfoPostFix": "",
           "sSearch": "Buscar temas:",
           "sUrl": "",
           "sInfoThousands": ",",
           "sLoadingRecords": "Cargando...",
           "oPaginate": {
               "sFirst": "Primero",
               "sLast": "Último",
               "sNext": "Siguiente",
               "sPrevious": "Anterior"
           },
           "oAria": {
               "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
               "sSortDescending": ": Activar para ordenar la columna de manera descendente"
           }
       },
       columns: [
           {
               "targets": 'nosort',
               "orderable": false
           },
           {
               "targets": 'nosort',
               "orderable": false,
           }
       ],
       order: [],

   });
    $("#tablaHerramientas").DataTable(
   {
       dom: 'fBlrtip',
       lengthMenu: [[10, 20, 30, -1], [10, 20, 30, "Todos"]],
       language: {
           "sProcessing": "Procesando...",
           "sLengthMenu": "Mostrar _MENU_ ",
           "sZeroRecords": "No se encontraron sub-módulos",
           "sEmptyTable": "Ningún dato disponible en esta tabla",
           "sInfo": "Mostrando sub-módulos del _START_ al _END_ de un total de _TOTAL_ sub-módulos",
           "sInfoEmpty": "Mostrando Sub-módulos del 0 al 0 de un total de 0 sub-módulos",
           "sInfoFiltered": "(filtrado de un total de _MAX_ sub-módulos)",
           "sInfoPostFix": "",
           "sSearch": "Buscar sub-módulo:",
           "sUrl": "",
           "sInfoThousands": ",",
           "sLoadingRecords": "Cargando...",
           "oPaginate": {
               "sFirst": "Primero",
               "sLast": "Último",
               "sNext": "Siguiente",
               "sPrevious": "Anterior"
           },
           "oAria": {
               "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
               "sSortDescending": ": Activar para ordenar la columna de manera descendente"
           }
       },
       columns: [
           {
               "targets": 'nosort',
               "orderable": false,
           },
           {
               "targets": 'nosort',
               "orderable": false,
           },
           {
               "targets": 'nosort',
               "orderable": false
           },
           {
               "targets": 'nosort',
               "orderable": false,
           },
           {
               "targets": 'nosort',
               "orderable": false,
           }
       ],
       order: [],

   });

}

//datatable de registros duplicados
function fn_IniciaTablaDuplicados() {
    $("#tablaDuplicados").DataTable(
   {
       dom: 'fBlrtip',
       deferRender: true,
       lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
       language: {
           "sProcessing": "Procesando...",
           "sLengthMenu": "Mostrar _MENU_ ",
           "sZeroRecords": "No se encontraron trabajadores",
           "sEmptyTable": "Ningún dato disponible en esta tabla",
           "sInfo": "Mostrando trabajadores del _START_ al _END_ de un total de _TOTAL_ trabajadores",
           "sInfoEmpty": "Mostrando trabajadores del 0 al 0 de un total de 0 trabajadores",
           "sInfoFiltered": "(filtrado de un total de _MAX_ trabajadores)",
           "sInfoPostFix": "",
           "sSearch": "Buscar trabajador:",
           "sUrl": "",
           "sInfoThousands": ",",
           "sLoadingRecords": "Cargando...",
           "oPaginate": {
               "sFirst": "Primero",
               "sLast": "Último",
               "sNext": "Siguiente",
               "sPrevious": "Anterior"
           },
           "oAria": {
               "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
               "sSortDescending": ": Activar para ordenar la columna de manera descendente"
           }
       },
       columns: [{
           "targets": 'nosort',
           "orderable": false,
           "visible": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       }
       ],
       order: [],

   });
}

//datatable de registros duplicados - Cargas masivas
function fn_IniciaTablaDuplicadosCargasMasivas(tipoCarga) {
    let mostrarColumna = tipoCarga !== undefined && tipoCarga == 2;

    $("#tablaDuplicadosCargasMasivas").DataTable(
   {
       destroy: true,
       dom: 'fBlrtip',
       deferRender: true,
       lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
       language: {
           "sProcessing": "Procesando...",
           "sLengthMenu": "Mostrar _MENU_ ",
           "sZeroRecords": "No se encontraron trabajadores",
           "sEmptyTable": "Ningún dato disponible en esta tabla",
           "sInfo": "Mostrando trabajadores del _START_ al _END_ de un total de _TOTAL_ trabajadores",
           "sInfoEmpty": "Mostrando trabajadores del 0 al 0 de un total de 0 trabajadores",
           "sInfoFiltered": "(filtrado de un total de _MAX_ trabajadores)",
           "sInfoPostFix": "",
           "sSearch": "Buscar trabajador:",
           "sUrl": "",
           "sInfoThousands": ",",
           "sLoadingRecords": "Cargando...",
           "oPaginate": {
               "sFirst": "Primero",
               "sLast": "Último",
               "sNext": "Siguiente",
               "sPrevious": "Anterior"
           },
           "oAria": {
               "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
               "sSortDescending": ": Activar para ordenar la columna de manera descendente"
           }
       },
       columns: [{
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false,
           "visible": mostrarColumna
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       {
           "targets": 'nosort',
           "orderable": false
       },
       ],
       order: [],

   });
}

/**
* Recupera los centros de trabajos asociados al identificador de la empresa.
* @param idEmpresa Itentificador de la empresa.
*/
function obtenerCentrosDeTrabajo(idEmpresa, idCampo) {
    var centroDeTrabajo = document.getElementById(idCampo);
    var i = 0;

    if (idEmpresa > 0) {
        $.ajax({
            async: false,
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceCentroDeTrabajo.asmx/obtenerCentrosDeTrabajo',
            dataType: 'json',
                data: JSON.stringify({ idEmpresa: idEmpresa
        }),
            success: function (data) {
                limpiarCombos(idCampo);

                if (data.d.length > 0) {
                    data.d.forEach(function (element) {
                        centroDeTrabajo.options[(i += 1)]= new Option(element.nombre, element.idCentroDeTrabajo);
                    });
                } else {
                    centroDeTrabajo.value = 0;
                }
            },
            error: function (err) {
                muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled = true);
            }
        });
    } else {
        limpiarCombos(idCampo);
    }
}

/**
* Autoseleccion de la empresa y carga los compampos de Sub-empresa y Centro de trabajo.
*/
function autoSeleccionDeEmpresa() {
    var empresa = document.getElementById('ddlEmpresa');
    var subempresa = document.getElementById('ddlSubEmpresa');

    empresa.selectedIndex = 1;

    obtenerSubEmpresas(empresa.value, 'ddlSubEmpresa');

    var idEmpresa = subempresa.value;

    if (idEmpresa == 0) {
        idEmpresa = empresa.value;
    }

    obtenerCentrosDeTrabajo(idEmpresa, 'ddlCentroDeTrabajo');
    manipularCamposFiltros();
}

/**
* Manipula los campos de filtro de Empresa, Sub-empresa y Centro de trabajo
*/
function manipularCamposFiltros() {
    $.ajax({
        async: false,
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServiceUsuarios.asmx/obtenerTipoAccesoSesion',
        dataType: 'json',
            data: JSON.stringify({
    }),
        success: function (data) {
            if (data.d != "Master") {
                hacerCampoNoObligatorio("ddlEmpresa");
                hacerCampoNoObligatorio("ddlSubEmpresa");
                hacerCampoNoObligatorio("ddlCentroDeTrabajo");

                autoSeleccionarSubEmpresa();
                autoSeleccionarCentroDeTrabajo();
                ocultarSubEmpresaPatron(data.d, "div-subEmpresa");
                ocultarSubEmpresaLabelPatron(data.d, "lblDiv-subEmpresa");
            }
        }
    });
}

/**
* Remueve las propiedades de campo obligario y deshabilita el mismo.
*/
function ocultarSubEmpresaPatron(acceso, idCampo) {
    if (document.getElementById(idCampo) != null && document.getElementById(idCampo) != undefined
        && "Staff".localeCompare(acceso) == 0) {

        document.getElementById(idCampo).style.display = 'none';
    }
}

/**
* Remueve las propiedades de campo obligario y deshabilita el mismo.
*/
function ocultarSubEmpresaLabelPatron(acceso, idCampo) {
    if (document.getElementById(idCampo) != null && document.getElementById(idCampo) != undefined
        && "Staff".localeCompare(acceso) == 0) {

        document.getElementById(idCampo).style.display = 'none';
    }
}

/**
* Remueve las propiedades de campo obligario y deshabilita el mismo.
*/
function hacerCampoNoObligatorio(idCampo) {
    var campo = document.getElementById(idCampo);
    campo.classList.remove("campos_importantes");
    campo.parentElement.childNodes[0].textContent = campo.parentElement.childNodes[0].textContent.replace("*", "");
    campo.disabled = true;
}

/**
* Autoseleccion de la sub-empresa
*/
function autoSeleccionarSubEmpresa() {
    $.ajax({
        async: false,
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/MasterService.asmx/obtenerIdEmpresaSesion',
        dataType: 'json',
            data: JSON.stringify({
    }),
        success: function (data) {
            var idEmpresa = data.d;

            if (idEmpresa != undefined && idEmpresa > 0) {
                document.getElementById("ddlSubEmpresa").value = idEmpresa;
            }
        }
    });
}

/**
* Autoseleccion del centro de trabajo
*/
function autoSeleccionarCentroDeTrabajo() {
    $.ajax({
        async: false,
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/MasterService.asmx/obtenerCentrosDeTrabajoSesion',
        dataType: 'json',
            data: JSON.stringify({
    }),
        success: function (data) {
            var ddlCentroDeTrabajo = document.getElementById("ddlCentroDeTrabajo");
            var centrosDeTrabajo = data.d;
            var i = 0;

            if (centrosDeTrabajo != undefined && centrosDeTrabajo.length > 0) {
                var idCentroDeTrabajo = centrosDeTrabajo[0].idCentroDeTrabajo;

                if (centrosDeTrabajo.length > 0) {
                    limpiarCombos(ddlCentroDeTrabajo.id);

                    centrosDeTrabajo.forEach(function (ct) {
                        ddlCentroDeTrabajo.options[(i += 1)]= new Option(ct.nombre, ct.idCentroDeTrabajo);
                    });
                }

                ddlCentroDeTrabajo.value = idCentroDeTrabajo;
                ddlCentroDeTrabajo.onchange();
            }
        }
    });
}

/*
** Función que obtiene el id de la empresa o subempresa según el campo que este seleccionado.
*/
function obtenerIdEmpresaOSubempresaInt(ddlEmpresa, ddlSubEmpresa) {
    return ddlSubEmpresa.value.trim() != "0" && ddlSubEmpresa.value.trim() != "" ?
                    parseInt(ddlSubEmpresa.value.trim()) :
                    parseInt(ddlEmpresa.value.trim());
}

/**
* Reemplaza acentos, eñes y espacios para generar un identificador valido.
*/
function generarIdentificadorValido(cadena) {
    var identificador = '';
    var reemplazar = {
        'Á': 'A', 'É': 'E', 'Í': 'I', 'Ó': 'O', 'Ú': 'U',
        'á': 'a', 'é': 'e', 'í': 'i', 'ó': 'o', 'ú': 'u',
        'Ñ': 'NI', 'ñ': 'ni'
    }

    if (cadena != null) {
        identificador = cadena.replace(/\s/gi, '_');

        $.each(reemplazar, function (clave, valor) {
            var re = new RegExp(clave, 'g');

            identificador = identificador.replace(re, valor);
        });
    }

    return identificador;
}

/**
* Valida la estructural del correo electronico.
* [caractres de la a-z, digitos 0-9 y punto]@[caractres de la a-z y punto].[minimo 2 y maximo 3 caractres de la a-z]
*/
function validaEstructuraCorreo(idCorreo) {
    var respuesta = false;
    var correo = document.getElementById(idCorreo);
    var regex = new RegExp('^[a-zA-Z0-9]+([\._]?[a-zA-Z0-9]+)*@[a-zA-Z0-9]+(([\.\-])?[a-zA-Z]+)?\.[a-zA-Z]{2,4}$');

    if (correo.value.length > 0) {
        respuesta = regex.test(correo.value);

        if (!respuesta) {
            globalCampoAutoFocus = correo;
            muestraMensajeGeneralSinBoton("El formato del correo es incorrecto.");
        }
    }

    return respuesta;
}

/**
* Variable global que hace referencia a 
* un campo para invoca la funcion focus 
*/
var globalCampoAutoFocus;

/**
* Invoca la funcion de foco si la variable que hace referencia al campo
* es diferende de indefinido y de nulo.
*/
function autoFocus() {
    if (globalCampoAutoFocus != undefined && globalCampoAutoFocus != null) {
        globalCampoAutoFocus.focus();

        globalCampoAutoFocus = undefined;
    }
}

/**
* Permite obtener la descripcion del tipo de nivel que se requiere,
* del conjunto de niveles asignados.
*/
function obtenerDescNivel(idEmpleado, idCentroDeTrabajo, tipoNivel) {
    var descNivel = '';

    $.ajax({
        async: false,
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServicePersonalEmpresa.asmx/obtenerNivelesAsignados',
        dataType: 'json',
            data: JSON.stringify({ idEmpleado: idEmpleado, idCentroDeTrabajo: idCentroDeTrabajo
    }),
        success: function (data) {
            if (data.d != null && data.d.length > 0) {
                var nivelesAsignados = data.d;

                if (nivelesAsignados != null && nivelesAsignados.length > 0) {
                    var nivel = nivelesAsignados.find(item => generarIdentificadorValido(item.descripcion).toUpperCase() ==
                        generarIdentificadorValido(tipoNivel).toUpperCase());

                    if (nivel != null && nivel.subNiveles != null
                        && nivel.subNiveles.length > 0) {
                        var subNivel = nivel.subNiveles[0];

                        descNivel = subNivel.descripcion;
                    }
                }
            }
        },
        error: function (err) {
        }
    });

    return descNivel;
}

/**
* Indicador de cantidad de caracteres del textarea.
*/
function fn_conteocaracteres(obj, idIndicador) {
    var indicador = document.getElementById(idIndicador);
    var longitudMax = indicador.innerText.substring(indicador.innerText.indexOf('/') +1, indicador.innerText.length);

    indicador.innerHTML = obj.value.length + '/' +longitudMax;
}

/**
* Permite ocultar una parte del texto y mostrarla al dar click en un icon/text.
*/
function truncarTexto() {
    $('.showText').on('click', function () {
        $(this).parent().find('.truncate').addClass('truncated');
    });

    $('.hiddenText').on('click', function () {
        $(this).parent().find('.truncate').removeClass('truncated');
    });

    $(".truncate").each(function (index) {
        var iHeight = Math.round($(this).height());
        var iScrollHeight = Math.round($(this).prop("scrollHeight"));

        if (iScrollHeight <= iHeight) {
            $(this).parent().find('.truncate + .showText').hide();
        } else {
            $(this).parent().find('.truncate + .showText').show();
        }
    });
}

/* Codigo para generar modal de documentos cargados o para cargar. */
var htmlPanelArchivoModal = `
<div id="panelSeleccionarArchivoModal_{identificador}" style="display: none;">
    <input type="hidden" id="hiddenArchivoAnteriorNombreCargadoModal_{identificador}" value="" />
    <input type="hidden" id="hiddenArchivoAnteriorEliminadoModal_{identificador}" value="0" />
    <div class ="d-flex flex-wrap">
        <div class ="proteccion"></div>
        <div class ="col-md-8 alert_general">
            <div class ="card border mb-3">
                <div class ="card-body text-primary">
                    <div class ="text-center">
                        <h3 id="tituloSeleccionarArchivoModal_{identificador}" class ="text-dark"></h3>
                        <div class ="c-ext">
                            <div class ="d-flex mt-4 flex-wrap">
                                <div class ="col-md-3"></div>
                                <div class ="col-md-6">
                                    <div class ="text-center mb-2">
                                        <div id="subeImgPoli">
                                            <img src="./AppTema/images/clip.svg" alt="..." />
                                            <span>Seleccionar archivo</span>
                                            <input id="btnSeleccionarArchivoModal_{identificador}" type="file" class =" btn btn-secondary" />
                                            <label id="lblSeleccionarArchivoModal_{identificador}" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div id="divSeleccionarArchivoModal_{identificador}">
                            <table id="tableSeleccionarArchivoModal_{identificador}" class="tableSeleccionarArchivoModal"></table>
                        </div>
                    </div>
                    <div class ="col-md-12">
                        <div class ="modal-footer centrado">
                            <div class ="col-md-12 text-center mt-4">
                                <button id="btnCancelarSeleccionarArchivoModal_{identificador}" type="button" class ="btn btn-default" style="display: none !important;"></button>
                                <button id="btnGuardarSeleccionarArchivoModal_{identificador}" type="button" class ="btn btn-red ml-4"  style="display: none !important;">Guardar</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>`;

var htmlMensajeArchivoModal = `
<div id="panelMensajesArchivoModal_{identificador}" style="display: none">
    <div class ="d-flex flex-wrap ">
        <div class ="proteccionGif"></div>
        <div class ="col-md-8 alert_general_gif">
            <div class ="card border mb-3">

                <div class ="card-body text-primary">
                    <div class ="modal-img">
                        <img src="AppTema/images/icon-cargando80.png" alt="..." />
                    </div>
                    <div class ="col-md-12 mt-4">
                        <div class ="text-center">
                            <label/>
                            <h4>¿Estas seguro de eliminar este archivo?</h4>
                        </div>
                        <div class ="modal-footer">
                            <div class ="col-md-12 text-center centrado">
                                <button id="btnEliminarCancelarArchivoModal_{identificador}" type="button" class ="btn btn-default">Cancelar</button>
                                <button id="btnEliminarAceptarArchivoModal_{identificador}" type="button" class ="btn btn-red w-106 ml-5">Sí, seguro</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>`;

var controlarModalArchivos = {
    globalContenedorModales: $('#contenedorModales'),
    configurarModal: function (parametros) {
        if (parametros !== undefined && Object.keys(parametros).length > 0) {
            var identificador = parametros.identificador;

            if (identificador !== undefined && identificador != null && identificador.toString().trim().length > 0) {
                var existeModal = controlarModalArchivos.globalContenedorModales.find('div[id$="_{identificador}"]'.replace('{identificador}', identificador)).length > 0;

                if (!existeModal) {
                    var modal = htmlPanelArchivoModal.replace(/\{identificador\}/gi, identificador);
                    var mensaje = htmlMensajeArchivoModal.replace(/\{identificador\}/gi, identificador);

                    controlarModalArchivos.globalContenedorModales.append(modal);
                    controlarModalArchivos.globalContenedorModales.append(mensaje);
                    controlarModalArchivos.cargarEventosComponentes(parametros);
                }
            } else {
                console.error('Se requiere un identificador unico para el modal.');
            }
        } else {
            console.error('Se requieren parametros.');
        }
    },
    configurarEventoSeleccionar: function (parametros) {
        if (parametros !== undefined && Object.keys(parametros).length > 0) {
            var identificador = parametros.identificador;

            if (identificador !== undefined) {
                var hiddenArchivoAnteriorNombreCargadoModal = document.getElementById('hiddenArchivoAnteriorNombreCargadoModal_{identificador}'.replace('{identificador}', identificador));
                var hiddenArchivoAnteriorEliminadoModal = document.getElementById('hiddenArchivoAnteriorEliminadoModal_{identificador}'.replace('{identificador}', identificador));
                var btnSeleccionarArchivoModal = document.getElementById('btnSeleccionarArchivoModal_{identificador}'.replace('{identificador}', identificador));
                var lblSeleccionarArchivoModal = document.getElementById('lblSeleccionarArchivoModal_{identificador}'.replace('{identificador}', identificador));
                var tableSeleccionarArchivoModal = document.getElementById('tableSeleccionarArchivoModal_{identificador}'.replace('{identificador}', identificador));
                var btnCancelarSeleccionarArchivoModal = document.getElementById('btnCancelarSeleccionarArchivoModal_{identificador}'.replace('{identificador}', identificador));
                var btnGuardarSeleccionarArchivoModal = document.getElementById('btnGuardarSeleccionarArchivoModal_{identificador}'.replace('{identificador}', identificador));

                if (parametros.seleccionar === undefined) {
                    parametros.seleccionar = {
                        extensionesPermitidas: '',
                        tamanioMaximo: 0,
                            archivosPrecargados: function (archivos) {}
                    }
                }

                if (parametros.seleccionar.extensionesPermitidas === undefined) {
                    parametros.seleccionar.extensionesPermitidas = '';
                }

                if (parametros.seleccionar.tamanioMaximo === undefined) {
                    parametros.seleccionar.tamanioMaximo = 0;
                }

                if (parametros.seleccionar.archivosPrecargados === undefined) {
                    parametros.seleccionar.archivosPrecargados = function (archivos) {
                }
                }

                btnSeleccionarArchivoModal.onchange = function () {
                    var extensionesPermitidas = parametros.seleccionar.extensionesPermitidas;
                    var tamanioMaximo = parametros.seleccionar.tamanioMaximo;

                    if (extensionesPermitidas.trim().length > 0 && tamanioMaximo > 0 && btnSeleccionarArchivoModal.files.length > 0) {
                        var archivo = btnSeleccionarArchivoModal.files[0];

                        hiddenArchivoAnteriorEliminadoModal.value = -1;

                        if (!(new RegExp("(" + extensionesPermitidas + ")$", "i").test(btnSeleccionarArchivoModal.value))) {
                            controlarModalArchivos.limpiarSelector(identificador);

                            lblSeleccionarArchivoModal.innerText = 'El formato del archivo debe ser: ' +extensionesPermitidas.replace(/\|/g, ', ').replace(/\./g, '');
                        } else if (archivo.size > tamanioMaximo) {
                            controlarModalArchivos.limpiarSelector(identificador);

                            lblSeleccionarArchivoModal.innerText = 'El archivo no debe ser mayor a ' +formatFileSize(tamanioMaximo);
                        } else {
                            lblSeleccionarArchivoModal.innerText = '';
                            tableSeleccionarArchivoModal.innerHTML = '';

                            var lector = new FileReader();
                            lector.onloadend = function () {
                                var base64 = lector.result.split(',')[1];

                                controlarModalArchivos.agregarRegistroTablaDocs(identificador, base64, archivo.name);
                            }
                            lector.readAsDataURL(archivo);
                        }
                    } else {
                        hiddenArchivoAnteriorEliminadoModal.value = 1;
                    }
                }
            }
        }
    },
    agregarRegistroTablaDocs(identificador, base64, nombreArchivo) {
        var tableSeleccionarArchivoModal = document.getElementById('tableSeleccionarArchivoModal_{identificador}'.replace('{identificador}', identificador));

        var fila = tableSeleccionarArchivoModal.insertRow(0);
        var nombre = fila.insertCell(0);
        var vistaPrevia = fila.insertCell(1);
        var borrar = fila.insertCell(2);

        nombre.innerHTML = nombreArchivo;
        if (nombreArchivo === undefined || nombreArchivo.toString().trim().length == 0) {
            nombre.setAttribute('style', 'display: none;');
        } else {
            nombre.setAttribute('style', '');
        }
        vistaPrevia.innerHTML = `
            <span style="cursor: pointer;">
                <img src="AppTema/images/icon-consulta.png" onclick="controlarModalArchivos.vistaPreviaDoc('{base64}', '{nombreArchivo}');">
            </span>`.
            replace('{base64}', base64).replace('{nombreArchivo}', nombreArchivo);
        borrar.innerHTML = `
            <span style="cursor: pointer;">
                <img src="AppTema/images/icon-borrar.png" onclick="controlarModalArchivos.eliminarDoc('{identificador}');">
            </span>`.
            replace('{identificador}', identificador);
    },
    configurarEventoCancelar: function (parametros) {
        if (parametros !== undefined && Object.keys(parametros).length > 0) {
            var identificador = parametros.identificador;

            if (identificador !== undefined) {
                var titulo = '';
                var evento = undefined;
                var hiddenArchivoAnteriorNombreCargadoModal = document.getElementById('hiddenArchivoAnteriorNombreCargadoModal_{identificador}'.replace('{identificador}', identificador));
                var hiddenArchivoAnteriorEliminadoModal = document.getElementById('hiddenArchivoAnteriorEliminadoModal_{identificador}'.replace('{identificador}', identificador));
                var btnSeleccionarArchivoModal = document.getElementById('btnSeleccionarArchivoModal_{identificador}'.replace('{identificador}', identificador));
                var lblSeleccionarArchivoModal = document.getElementById('lblSeleccionarArchivoModal_{identificador}'.replace('{identificador}', identificador));
                var btnCancelarSeleccionarArchivoModal = document.getElementById('btnCancelarSeleccionarArchivoModal_{identificador}'.replace('{identificador}', identificador));

                if (parametros.cerrar !== undefined) {
                    titulo = 'Cerrar';
                    evento = parametros.cerrar;
                } else if (parametros.cancelar !== undefined) {
                    titulo = 'Cancelar';
                    evento = parametros.cancelar;
                }

                if (titulo != '' && evento !== undefined) {
                    btnCancelarSeleccionarArchivoModal.setAttribute('style', '');
                    btnCancelarSeleccionarArchivoModal.innerText = titulo;
                    btnCancelarSeleccionarArchivoModal.onclick = function () {
                        evento();

                        if (hiddenArchivoAnteriorEliminadoModal.value == -1) {
                            if (titulo == 'Cancelar') {
                                controlarModalArchivos.limpiarSelector(identificador);
                            } else if (titulo == 'Cerrar') {
                                hiddenArchivoAnteriorNombreCargadoModal.value = '';
                            }
                        }

                        if (parametros.seleccionar.archivosPrecargados !== undefined) {
                            parametros.seleccionar.archivosPrecargados(hiddenArchivoAnteriorNombreCargadoModal, hiddenArchivoAnteriorEliminadoModal, btnSeleccionarArchivoModal);
                        }

                        lblSeleccionarArchivoModal.innerText = '';

                        controlarModalArchivos.ocultarModal(identificador);
                    }
                }
            }
        }
    },
    configurarEventoGuardar: function (parametros) {
        if (parametros !== undefined && Object.keys(parametros).length > 0) {
            var identificador = parametros.identificador;

            if (identificador !== undefined) {
                var hiddenArchivoAnteriorNombreCargadoModal = document.getElementById('hiddenArchivoAnteriorNombreCargadoModal_{identificador}'.replace('{identificador}', identificador));
                var hiddenArchivoAnteriorEliminadoModal = document.getElementById('hiddenArchivoAnteriorEliminadoModal_{identificador}'.replace('{identificador}', identificador));
                var btnSeleccionarArchivoModal = document.getElementById('btnSeleccionarArchivoModal_{identificador}'.replace('{identificador}', identificador));
                var lblSeleccionarArchivoModal = document.getElementById('lblSeleccionarArchivoModal_{identificador}'.replace('{identificador}', identificador));
                var btnCancelarSeleccionarArchivoModal = document.getElementById('btnCancelarSeleccionarArchivoModal_{identificador}'.replace('{identificador}', identificador));
                var btnGuardarSeleccionarArchivoModal = document.getElementById('btnGuardarSeleccionarArchivoModal_{identificador}'.replace('{identificador}', identificador));

                if (parametros.guardar !== undefined) {
                    btnGuardarSeleccionarArchivoModal.setAttribute('style', '');
                    btnGuardarSeleccionarArchivoModal.onclick = function () {
                        parametros.guardar(hiddenArchivoAnteriorNombreCargadoModal, hiddenArchivoAnteriorEliminadoModal, btnSeleccionarArchivoModal);

                        if (hiddenArchivoAnteriorEliminadoModal.value == -1) {
                            hiddenArchivoAnteriorNombreCargadoModal.value = '';

                            if (btnCancelarSeleccionarArchivoModal.innerText == 'Cancelar') {
                                btnCancelarSeleccionarArchivoModal.setAttribute('style', '');
                            }
                        }

                        if (hiddenArchivoAnteriorEliminadoModal.value < 0 && parametros.seleccionar.archivosPrecargados !== undefined) {
                            parametros.seleccionar.archivosPrecargados(hiddenArchivoAnteriorNombreCargadoModal, hiddenArchivoAnteriorEliminadoModal, btnSeleccionarArchivoModal);

                            hiddenArchivoAnteriorEliminadoModal.value = 1;
                        }

                        lblSeleccionarArchivoModal.innerText = '';
                        controlarModalArchivos.ocultarModal(identificador);
                    }
                }
            }
        }
    },
    cargarEventosComponentes: function (parametros) {
        if (parametros !== undefined && Object.keys(parametros).length > 0) {
            var identificador = parametros.identificador;

            if (identificador !== undefined) {
                controlarModalArchivos.configurarEventoSeleccionar(parametros);

                if (parametros.cerrar !== undefined || parametros.cancelar !== undefined) {
                    controlarModalArchivos.configurarEventoCancelar(parametros);
                }

                if (parametros.guardar !== undefined) {
                    controlarModalArchivos.configurarEventoGuardar(parametros);
                }
            }
        }
    },
    configurarTitulo: function (parametros) {
        if (parametros !== undefined && Object.keys(parametros).length > 0) {
            var identificador = parametros.identificador;

            if (identificador !== undefined) {
                var tituloSeleccionarArchivoModal = document.getElementById('tituloSeleccionarArchivoModal_{identificador}'.replace('{identificador}', identificador));

                if (parametros.titulo === undefined) {
                    parametros.titulo = '';
                }

                tituloSeleccionarArchivoModal.innerHTML = parametros.titulo;
            }
        }
    },
    limpiarSelector: function (identificador) {
        if (identificador !== undefined) {
            var btnSeleccionarArchivoModal = document.getElementById('btnSeleccionarArchivoModal_{identificador}'.replace('{identificador}', identificador));
            var lblSeleccionarArchivoModal = document.getElementById('lblSeleccionarArchivoModal_{identificador}'.replace('{identificador}', identificador));
            var tableSeleccionarArchivoModal = document.getElementById('tableSeleccionarArchivoModal_{identificador}'.replace('{identificador}', identificador));

            btnSeleccionarArchivoModal.value = '';
            btnSeleccionarArchivoModal.src = '';
            lblSeleccionarArchivoModal.innerText = '';
            tableSeleccionarArchivoModal.innerHTML = '';
        }
    },
    mostrarModal: function (identificador) {
        if (identificador !== undefined) {
            var panelSeleccionarArchivoModal = document.getElementById('panelSeleccionarArchivoModal_{identificador}'.replace('{identificador}', identificador));

            panelSeleccionarArchivoModal.style.display = 'block';
        }
    },
    ocultarModal: function (identificador) {
        if (identificador !== undefined) {
            var panelSeleccionarArchivoModal = document.getElementById('panelSeleccionarArchivoModal_{identificador}'.replace('{identificador}', identificador));

            panelSeleccionarArchivoModal.style.display = 'none';
        }
    },
    reiniciarContenedorModales: function () {
        controlarModalArchivos.globalContenedorModales.html('');
    },
    cargarModal: function (parametros) {
        controlarModalArchivos.configurarModal(parametros);

        if (parametros !== undefined && Object.keys(parametros).length > 0) {
            var identificador = parametros.identificador;

            if (identificador !== undefined) {
                controlarModalArchivos.configurarTitulo(parametros);

                if (parametros.seleccionar.archivosCargados !== undefined) {
                    var hiddenArchivoAnteriorNombreCargadoModal = document.getElementById('hiddenArchivoAnteriorNombreCargadoModal_{identificador}'.replace('{identificador}', identificador));
                    var hiddenArchivoAnteriorEliminadoModal = document.getElementById('hiddenArchivoAnteriorEliminadoModal_{identificador}'.replace('{identificador}', identificador));
                    var btnSeleccionarArchivoModal = document.getElementById('btnSeleccionarArchivoModal_{identificador}'.replace('{identificador}', identificador));

                    parametros.seleccionar.archivosCargados(hiddenArchivoAnteriorNombreCargadoModal, hiddenArchivoAnteriorEliminadoModal, btnSeleccionarArchivoModal);
                }

                controlarModalArchivos.mostrarModal(identificador);
            }
        }
    },
    vistaPreviaDoc: function (base64, nombreArchivo) {
        if (base64 !== undefined && base64.toString().trim().length > 0) {
            var extensiones = {
        }
            var tipoDoc = 'application/octet-stream';

            if (nombreArchivo !== undefined && nombreArchivo.toString().trim().length > 0) {
                var extensiones = {
                    '.zip': 'application/zip',
                    '.pdf': 'application/pdf',
                    '.gif': 'image/gif',
                    '.jpg': 'image/jpg',
                    '.png': 'image/png',
                    '.xls': 'application/vnd.ms-excel',
                    '.xlsx': 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
                    '.ppt': 'application/vnd.ms-powerpoint',
                    '.pptx': 'application/vnd.openxmlformats-officedocument.presentationml.presentation',
                    '.doc': 'application/msword',
                    '.docx': 'application/vnd.openxmlformats-officedocument.wordprocessingml.document'
                };

                for (var ext in extensiones) {
                    if (nombreArchivo.indexOf(ext) > 0) {
                        tipoDoc = extensiones[ext];

                        break;
                    }
                }
            } else {
                extensiones = {
                    'R': 'image/gif',
                    '/': 'image/jpg',
                    'i': 'image/png',
                };

                for (var ext in extensiones) {
                    if (base64.indexOf(ext) === 0) {
                        tipoDoc = extensiones[ext];

                        break;
                    }
                }
            }

            var byteCharacters = atob(base64);
            var byteNumbers = new Array(byteCharacters.length);
            for (var i = 0; i < byteCharacters.length; i++) {
                byteNumbers[i]= byteCharacters.charCodeAt(i);
            }
            var byteArray = new Uint8Array(byteNumbers);
            var file = new Blob([byteArray], { type: tipoDoc
        });
            var fileURL = URL.createObjectURL(file);

            var element = document.createElement('a');
            element.setAttribute('href', fileURL);
            element.setAttribute('target', '_blank');
            element.style.display = 'none';
            document.body.appendChild(element);

            element.click();

            document.body.removeChild(element);
        }
    },
    eliminarDoc: function (identificador) {
        if (identificador !== undefined) {
            var hiddenArchivoAnteriorEliminadoModal = document.getElementById('hiddenArchivoAnteriorEliminadoModal_{identificador}'.replace('{identificador}', identificador));
            var panelMensajesArchivoModal = document.getElementById('panelMensajesArchivoModal_{identificador}'.replace('{identificador}', identificador));
            var btnEliminarCancelarArchivoModal = document.getElementById('btnEliminarCancelarArchivoModal_{identificador}'.replace('{identificador}', identificador));
            var btnEliminarAceptarArchivoModal = document.getElementById('btnEliminarAceptarArchivoModal_{identificador}'.replace('{identificador}', identificador));

            panelMensajesArchivoModal.style.display = 'block';

            btnEliminarCancelarArchivoModal.onclick = function () {
                panelMensajesArchivoModal.style.display = 'none';
            }

            btnEliminarAceptarArchivoModal.onclick = function () {
                if (hiddenArchivoAnteriorEliminadoModal.value >= 0) {
                    hiddenArchivoAnteriorEliminadoModal.value = -1;
                }

                panelMensajesArchivoModal.style.display = 'none';

                controlarModalArchivos.limpiarSelector(identificador);
            }
        }
    }
}
/* Codigo para generar modal de documentos cargados o para cargar. */

/*
Permire transformar un base64 a un blob que a su 
vez permite generar una URL para facil acceso al archivo codificado.
*/
function generarObjectURL(base64, mimeType) {
    var fileURL = '';

    if (base64 != undefined && base64 != null && base64.toString().length > 0 &&
        mimeType != undefined && mimeType != null && mimeType.toString().length > 0) {
        var byteCharacters = atob(base64);
        var byteNumbers = new Array(byteCharacters.length);
        for (var i = 0; i < byteCharacters.length; i++) {
            byteNumbers[i]= byteCharacters.charCodeAt(i);
        }
        var byteArray = new Uint8Array(byteNumbers);
        var file = new Blob([byteArray], {
            type: mimeType
        });
        fileURL = URL.createObjectURL(file);
    }

    return fileURL;
}

//Devuelve el equivalente de bytes en GB, MB o KB
function formatFileSize(bytes) {
    if (typeof bytes !== 'number') {
        return '';
    }

    if (bytes >= 1073741824) {
        return (bytes / 1073741824).toFixed(2) + ' GB';
    }

    if (bytes >= 1048576) {
        return (bytes / 1048576).toFixed(2) + ' MB';
    }

    return (bytes / 1024).toFixed(2) + ' KB';
}

/* funcion que extrae el plan contratado de la empresa Padre*/
    function fn_obtenerPlanContratado(ddlTipoPlan) {

    doAjax.call(settings = {
        url: 'Servicios/ServiceNom035.asmx/obtenerPlanContratado'
    },
   params = {
    },
   function success(response) {
       ddlTipoPlan.options[(0)]= new Option(response.d, 1);
   },
   function complete(response) {
    },
   showLoading = false);
}