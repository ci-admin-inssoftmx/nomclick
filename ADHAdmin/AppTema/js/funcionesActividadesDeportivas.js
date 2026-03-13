var idTipoActividad;
var idActividadDeportiva;
var parameters = [];

//----------------------------------------------------------------------------------------------
// Carga las actiuvidades de tipo personal o individual segun sea el caso
//----------------------------------------------------------------------------------------------
function cargarActividadesPrecargadas() {
    var modal_item = document.getElementById("modal_item");
    var componet = "";
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServiceActividadesDeportivas.asmx/GeneratePhysicalActivitiesDefault',
        dataType: 'json',
        data: JSON.stringify({}),
        success: function (data) {
            //console.log(data.d);
            for (var i = 0; i < data.d.length; i++) {
                componet += "<div class='modal-fisico-item'>";
                componet += "<input type='checkbox' value='" + data.d[i].IdImageDefault + "'  onchange='SelectOneItem(this.value)' id='imgActividadDeportiva'>"
                componet += "<img src='data:image/;base64," + data.d[i].FotografiaString + "' alt='Smiley face' height='80' width=80'>";
                componet += "</div>";
            }

            modal_item.innerHTML = componet;
        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
        }
    });
}

//----------------------------------------------------------------------------------------------
// Verifica que existan actividades para en las secciones baja, consulta y modificación
//----------------------------------------------------------------------------------------------
function btnMuestraTipoActividad(idTipoActividadDeportiva) {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    idTipoActividad = idTipoActividadDeportiva;

    if (modulo == "Alta") {
        muestraModuloActividadFisica(idTipoActividadDeportiva);
    } else {

        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServicePlanFisico.asmx/HasActivities',
            dataType: 'json',
            data: JSON.stringify({ IdTipoPlanFisico: idTipoActividadDeportiva }),
            success: function (data) {
                if (data.d.length > 0) {
                    document.getElementById("pnlPaginaInicial").style.display = "none";
                    muestraModuloActividadFisica(idTipoActividadDeportiva);
                } else {
                    muestraMensajeGeneral("No existen actividades deportivas. Ingresé una primero", document.getElementById("btnGuardar").disabled);
                }
            },
            error: function (err) {
                muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
            }
        });
    }
}
//----------------------------------------------------------------------------------------------
// Muestra los componentes segun el modulo en el que te encuentres
//----------------------------------------------------------------------------------------------

function muestraModuloActividadFisica(idTipoActividadDeportiva) {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;

    switch (modulo) {
        case "Alta":
            document.getElementById("pnlPaginaInicial").style.display = "none";
            document.getElementById("pnlActividadesDeportivas2").style.display = "block";
            document.getElementById("buttonAltaActividad").style.display = "block";
            break;
        case "Baja":
            getDataActividadesFisicas(idTipoActividadDeportiva);
            break;
        case "Consulta":
            getDataActividadesFisicas(idTipoActividadDeportiva);
            break;
        case "Modificaciones":
            document.getElementById("buttonModificar").style.display = "block";
            document.getElementById("radioButtonList").style.display = "block";
            getDataActividadesFisicas(idTipoActividadDeportiva);
            break;

    }

}

function SelectOneItem(selectedItem) {
    var listElements = $("#modal_item #imgActividadDeportiva");

    for (var i = 0; i < listElements.length; i++) {
        if (selectedItem != listElements[i].value) {
            listElements[i].checked = false;
        } else {
            document.getElementById("bytes_img").value = "";
            document.getElementById("idImgActividad").value = "";
            document.getElementById("txtDescImage2").value = "Actividad" + selectedItem;
        }
    }

    document.getElementById("idImgActividad").value = "";
}

function btnCancelarAlta() {
    var listElements = $("#modal_item #imgActividadDeportiva");
    document.getElementById("nombreActividad").value = "";
    document.getElementById("descActividad").value = "";
    document.getElementById("txtDescImage2").value = "";
    document.getElementById("bytes_img").value = "";
    document.getElementById("idImgActividad").value = "";

    for (var i = 0; i < listElements.length; i++) {
        listElements[i].checked = false;
    }

}
//----------------------------------------------------------------------------------------------
//  Validad que los datos no vengan vacios, si todo esta bien carga los parametros del formulario
//----------------------------------------------------------------------------------------------
function btnGuardarAlta() {

    if (document.getElementById("nombreActividad").value == "") {
        muestraMensajeGeneral("Ingrese el nombre de la actividad.", document.getElementById("btnGuardar").disabled);
    } else if (document.getElementById("descActividad").value == "") {
        muestraMensajeGeneral("Ingrese la descripción de la actividad.", document.getElementById("btnGuardar").disabled);
    } else if (document.getElementById("txtDescImage2").value == "") {
        muestraMensajeGeneral("Seleccione una imagen para la actividad.", document.getElementById("btnGuardar").disabled);
    } else {

        parameters[0] = document.getElementById("nombreActividad").value; //Nombre de la actividad
        parameters[1] = idTipoActividad; //Tipo de actividad personal (1) o grupal (2)
        parameters[2] = 1; //Estatus de la actividad Activa

        if (document.getElementById("idImgActividad").value != "") {
            parameters[3] = document.getElementById("idImgActividad").value; //Id de la imagen precargada
        } else {
            parameters[3] = (document.getElementById("txtDescImage2").value.replace("Actividad", "")); //string de la imagen en base 64 
        }
        parameters[4] = document.getElementById("descActividad").value; // Descripcion de la actividad 
        parameters[5] = document.getElementById("txtDescImage2").value;
        parameters[6] = 1; // Estatus del borrado de la actividad 

        //console.log(parameters);
        altaDeActividad(parameters);
    }
}
//----------------------------------------------------------------------------------------------
//  Realiza el alta de la actividad y muestra el mensaje de registro agregado correctamente  
//----------------------------------------------------------------------------------------------
function altaDeActividad(parameters) {
    var listElements = $("#modal_item #imgActividadDeportiva");
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServiceActividadesDeportivas.asmx/InsertActividadDeportiva',
        dataType: 'json',
        data: JSON.stringify({ parameters: parameters }),
        success: function (data) {
            limpiarFormulario();
            for (var i = 0; i < listElements.length; i++) {
                listElements[i].checked = false;
            }
            document.getElementById("bytes_img").value = ""
            muestraMensajeGeneral("Registro agregado satisfactoriamente.", document.getElementById("btnGuardar").disabled);
        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
        }
    });
}


//----------------------------------------------------------------------------------------------
//  obtiene el base 64 de la imagen y lo establece en un input 
//----------------------------------------------------------------------------------------------
function mostrarImagenActiviades(element, idImgActividad) {
    var listElements = $("#modal_item #imgActividadDeportiva");
    var archivo = element.files[0];
    var reader = new FileReader();
    if (!/(.jpg|.jpeg|.png|.gif)$/i.test(element.value)) {
        document.getElementById(idImgActividad).src = "";
        document.getElementById("fluImagen").value = "";
        muestraMensajeGeneral("El formato de la imagen debe ser </br> JPG, JPEG, PNG o GIF", document.getElementById("btnGuardar").disabled = true)
    } else {
        reader.onloadend = function () {
            var base64 = reader.result.split(",");
            document.getElementById("bytes_img").value = archivo.name;
            //console.log("READER RESULT");
            //console.log(reader.result);
            document.getElementById("idImgActividad").value = base64[1];
            document.getElementById("txtDescImage2").value = archivo.name;
        }
        reader.readAsDataURL(archivo);
    }

    for (var i = 0; i < listElements.length; i++) {
        listElements[i].checked = false;
    }

}
//----------------------------------------------------------------------------------------------
//  limpia los datos de las imagenes 
//----------------------------------------------------------------------------------------------
function btnCancelarImg() {
    var listElements = $("#modal_item #imgActividadDeportiva");
    document.getElementById("bytes_img").value = "";
    document.getElementById("idImgActividad").value = ""
    document.getElementById("txtDescImage2").value = "";

    for (var i = 0; i < listElements.length; i++) {
        listElements[i].checked = false;
    }

    document.getElementById("pnlUplodadImageActividad2").style.display = "none";
}


function btnAceptarImg() {
    document.getElementById("pnlUplodadImageActividad2").style.display = "none";
}

function btnShowModalActivities() {
    document.getElementById("pnlUplodadImageActividad2").style.display = "block";
}





//----------------------------------------------------------------------------------------------
//  obtiene las actividades que se han dado de alta y carga la tabla para su visualisacion 
//----------------------------------------------------------------------------------------------
function getDataActividadesFisicas(idTipoActividadDeportiva) {
    //alert("Valor delmodulo:" + idTipoActividadDeportiva);
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServiceActividadesDeportivas.asmx/getActividadesFisicas',
        dataType: 'json',
        data: JSON.stringify({ idTipoActividadDeportiva: idTipoActividadDeportiva }),
        success: function (data) {
            fillTableActividadesFisicas(JSON.stringify(data.d));
            document.getElementById("pnlPaginaInicial").style.display = "none";
        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
        }
    });

}

function fillTableActividadesFisicas(data) {
    var parametros = validaModuloActividadFisica();
    var tableActividadFisica = document.getElementById("tablePlanActividadesFisicas");
    estilo = "style=cursor:pointer;";
    var datajson = JSON.parse(data);
    $("#tablePlanActividadesFisicas").DataTable().clear();

    for (var i = 0; i < datajson.length; i++) {

        var Actividad = datajson[i];

        var newRow = "<span " + estilo + " ><img src=" + parametros[0] + " onclick=" + parametros[1] + "(" + Actividad.IdActividadDeportiva + ");" + "></span>";

        //console.log(newRow);

        $('#tablePlanActividadesFisicas').dataTable().fnAddData([
            Actividad.NombreActividadDeportiva,
            Actividad.DescActividadDeportiva,
            Actividad.ActividadDeportiva.DescActividadDeportiva,
            Actividad.Estatus,
            newRow
        ]);

        document.getElementById("table_acciones").style.display = "block";
        document.getElementById("pnlPaginaInicial").style.display = "none";
    }
}

function validaModuloActividadFisica(id) {
    modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    var parametrosModulo = [];

    switch (modulo) {
        case "Alta":
            parametrosModulo[0] = "AppTema/images/icon-borrar.png";
            parametrosModulo[1] = "borrarActividadPorID";
            break;
        case "Baja":
            parametrosModulo[0] = "AppTema/images/icon-borrar.png";
            parametrosModulo[1] = "borrarActividadPorID";
            break;
        case "Consulta":
            parametrosModulo[0] = "AppTema/imagenes/icon-consulta.png";
            parametrosModulo[1] = "consulataActividadDeportivaPorID";
            break;
        case "Modificaciones":
            parametrosModulo[0] = "AppTema/imagenes/icon-editar.png";
            parametrosModulo[1] = "ObtenerModificacionActividadFisica";
            break;
    }
    return parametrosModulo;
}


function borrarActividadPorID(IdActividad) {
    idActividadDeportiva = IdActividad;
    document.getElementById("borrarCancelarActividad").style.display = "block";
}


function cancelarBorrarActividadFisica() {
    document.getElementById("modificarCancelarActividad").style.display = "none";
}

function borrarActividadFisicaAceptar() {
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServiceActividadesDeportivas.asmx/DeleteActividadDeportiva',
        dataType: 'json',
        data: JSON.stringify({ idActividadDeportiva: idActividadDeportiva }),
        success: function (data) {
            document.getElementById("borrarCancelarActividad").style.display = "none";
            document.getElementById("mensajeAccion").style.display = "block";
        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
        }
    });
}

function aceptarBorrarActividad() {
    document.getElementById("mensajeAccion").style.display = "none";
    getDataActividadesFisicas(idTipoActividad);
}

function consulataActividadDeportivaPorID(idActividadDeportiva) {
    //alert(idActividadDeportiva);
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServiceActividadesDeportivas.asmx/ObtenerDatosConsulta',
        dataType: 'json',
        data: JSON.stringify({ idActividadDeportiva: idActividadDeportiva }),
        success: function (data) {

            //console.log(data.d.FotografiaString);            
            document.getElementById("imgConsulataActividad").src = "data:image/;base64," + data.d.FotografiaString;
            document.getElementById("nombreConsultaActividad").innerHTML = data.d.NombreActividadDeportiva;
            document.getElementById("nombreConsultaTipoActvidad").innerHTML = data.d.ActividadDeportiva.DescActividadDeportiva;
            document.getElementById("ConsultaEstatus").innerHTML = data.d.Estatus;
            document.getElementById("descConsultaActividad").innerHTML = data.d.DescActividadDeportiva;
            document.getElementById("table_acciones").style.display = "none";
            document.getElementById("pnlConsultaActividad").style.display = "block";

        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
        }
    });

}


function ObtenerModificacionActividadFisica(idActividad) {
    idActividadDeportiva = idActividad;
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServiceActividadesDeportivas.asmx/ObtenerDatosConsulta',
        dataType: 'json',
        data: JSON.stringify({ idActividadDeportiva: idActividadDeportiva }),
        success: function (data) {
            //console.log("Modificacion del modulo");
            //console.log(data.d);
            var listElements = $("#modal_item #imgActividadDeportiva");
            document.getElementById("nombreActividad").value = data.d.NombreActividadDeportiva;
            document.getElementById("descActividad").value = data.d.DescActividadDeportiva;
            document.getElementById("txtDescImage2").value = data.d.DescImagen;
            //alert(listElements.length);

            if (data.d.DescImagen.length == 10) {
                for (var i = 0; i < listElements.length; i++) {
                    //console.log(data.d.DescImagen.substring(9, 10));
                    if (parseInt(data.d.DescImagen.substring(9, 10)) == 1 + i) {
                        listElements[i].checked = true;
                        break;
                    } else {
                        if ((listElements.length - 1) == i) {
                            document.getElementById("bytes_img").value = data.d.DescImagen;
                        }
                    }
                }
            } else {
                document.getElementById("bytes_img").value = data.d.DescImagen;
                document.getElementById("idImgActividad").value = data.d.FotografiaString;
            }
            if (data.d.Estatus == "Activo") {
                $("#radioButtonList .estatusActividad")[0].checked = true
            } else {
                $("#radioButtonList .estatusActividad")[1].checked = true;
            }


            document.getElementById("table_acciones").style.display = "none";
            document.getElementById("pnlActividadesDeportivas2").style.display = "block";
        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
        }
    });

}

function fillActividadDeportiva() {
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServiceActividadesDeportivas.asmx/UpdateActividadDeportiva',
        dataType: 'json',
        data: JSON.stringify({ idActividadDeportiva: idActividadDeportiva }),
        success: function (data) {
            document.getElementById("borrarCancelarActividad").style.display = "none";
            document.getElementById("mensajeAccion").style.display = "block";
        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
        }
    });
}


function btnCancelarMod() {
    getDataActividadesFisicas(idTipoActividad);
    document.getElementById("pnlActividadesDeportivas2").style.display = "none";
    document.getElementById("table_acciones").style.display = "block";

}


function selectEstatus(idEstatus) {
    var arrayEstatus = $("#radioButtonList .estatusActividad");
    if (idEstatus == 0) {
        $("#radioButtonList .estatusActividad")[0].checked = false;
    } else {
        $("#radioButtonList .estatusActividad")[1].checked = false;
    }
}

function btnGuardarMod() {
    var arrayEstatus = $("#radioButtonList .estatusActividad");

    if (document.getElementById("nombreActividad").value == "") {
        muestraMensajeGeneral("Ingrese el nombre de la actividad.", document.getElementById("btnGuardar").disabled);
    } else if (document.getElementById("descActividad").value == "") {
        muestraMensajeGeneral("Ingrese la descripción de la actividad.", document.getElementById("btnGuardar").disabled);
    } else if (document.getElementById("txtDescImage2").value == "") {
        muestraMensajeGeneral("Seleccione una imagen para la actividad.", document.getElementById("btnGuardar").disabled);
    } else {

        parameters[0] = document.getElementById("nombreActividad").value; //Nombre de la actividad 
        parameters[1] = idTipoActividad; //Tipo de la actividad deportiva

        for (var i = 0; i < arrayEstatus.length; i++) {
            if (arrayEstatus[i].checked == true) {
                parameters[2] = arrayEstatus[i].value;  // Valor estatus ACtivo = 1, Inactivo = 0
            }
        }

        if (document.getElementById("idImgActividad").value != "") {
            parameters[3] = document.getElementById("idImgActividad").value; //Parametro 1
        } else {
            parameters[3] = (document.getElementById("txtDescImage2").value.replace("Actividad", ""));
        }

        parameters[4] = document.getElementById("descActividad").value;
        parameters[5] = document.getElementById("txtDescImage2").value;
        parameters[6] = idActividadDeportiva; //Id de la actividad deportiva

        document.getElementById("modificarCancelarActividad").style.display = "block";
        //console.log(parameters);
        //altaDeActividad(parameters);
    }

}


function btnAceptarModificacionActividad() {
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServiceActividadesDeportivas.asmx/ActualizarDatosMod',
        dataType: 'json',
        data: JSON.stringify({ parameters: parameters }),
        success: function (data) {
            getDataPlanesFisico(idTipoActividad);
            document.getElementById("modificarCancelarActividad").style.display = "none";
            document.getElementById("pnlActividadesDeportivas2").style.display = "none";
            document.getElementById("mensajeRegistradoMod").style.display = "block";
        },
        ajaxComplete: function () {
            document.getElementById("table_acciones").style.display = "block";
        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
        },

    });

    $(this).ajaxComplete(function (event, xhr, options) {
        if (options.url.indexOf('ActualizarDatosMod') > -1) {

        }
    });
}

function aceptarResgistradoModActividad() {
    document.getElementById("mensajeRegistradoMod").style.display = "none";
}



function otraConsultaTablaActividad() {
    document.getElementById("pnlConsultaActividad").style.display = "none";
    document.getElementById("table_acciones").style.display = "block";
}