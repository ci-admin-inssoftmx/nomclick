//DECLARACION DE VARIABLES 
var SportActivities = [];
var idPlanFisico;
var idTipoPlanFisico;
var flagActivitiesPersonal = 0;
var flagActivitiesGrupal = 0;
var modulo;
var flagHasPhysicalPlanPerson = 0;
var flagHasPhysicalPlanGroup = 0;


//----------------------------------------------------------------------------------------------
// Actividad personal y actividad individual (Valida que tenga actividades y planes fisicos)
//----------------------------------------------------------------------------------------------
function btnShowTypeActivity(idCatTypeActivity) {
    modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    document.getElementById("IdTipoActividadDeportiva").value = idCatTypeActivity;

    if (modulo == "Alta") {
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServicePlanFisico.asmx/HasActivities',
            dataType: 'json',
            data: JSON.stringify({ IdTipoPlanFisico: idCatTypeActivity }),
            success: function (data) {
                //console.log("PRUEBA DEL SISTEMA");
                if (data.d.length > 0) {
                    //console.log("AQUI ENTRO LA PRIMERA VEZ ");
                    //console.log(data);
                    muestraModulosPlanFisico(idCatTypeActivity);
                } else {
                    muestraMensajeGeneral("No existen actividades. Ingresé una primero", document.getElementById("btnGuardar").disabled);
                }
            },
            error: function (err) {
                muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
            }
        });
    } else {        
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServicePlanFisico.asmx/HasPhysicalPlan',
            dataType: 'json',
            data: JSON.stringify({ IdTipoPlanFisico: idCatTypeActivity }),
            success: function (data) {
                if (data.d.length > 0) {
                    document.getElementById("pnlPaginaInicial").style.display = "none";
                    muestraModulosPlanFisico(idCatTypeActivity);
                } else {
                    muestraMensajeGeneral("No existen planes físicos. Ingresé uno primero", document.getElementById("btnGuardar").disabled);
                }
            },
            error: function (err) {
                muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
            }
        });

    }
    
}


//----------------------------------------------------------------------------------------------
//Función que se encarga de ocultar y mostrar divs paneles de Alta, Baja, Consulta y Modificación
//----------------------------------------------------------------------------------------------
function muestraModulosPlanFisico(idTipoPlanFisico) {
    modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
       
    switch (modulo) {
        case "Alta":
            //console.log("Alta");
            GetSportActivitiesFromDB(idTipoPlanFisico);
            document.getElementById("botonesAlta").style.display = "block";
            document.getElementById("botonesMod").style.display = "none";
            break;
        case "Baja":
            getDataPlanesFisico(idTipoPlanFisico);
            break;
        case "Consulta":
            getDataPlanesFisico(idTipoPlanFisico);
            break;
        case "Modificaciones":
            getDataPlanesFisico(idTipoPlanFisico);
            GetSportActivitiesFromDB(idTipoPlanFisico);
            break;

    }

}

//----------------------------------------------------------------------------------------------
//Llena el dropdownlist tipo de filtro
//----------------------------------------------------------------------------------------------
function GetDdlTipoDeFiltro() {
    var selectOptions = document.getElementById("ddlTipoDeFiltro");

    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServicePlanFisico.asmx/GetDdlTipoDeFiltro',
        dataType: 'json',
        data: JSON.stringify({}),
        success: function (data) {
            for (var i = 0; i < data.d.length; i++) {
                var option = document.createElement("option");
                //console.log(data.d[i].DescTipoFiltroPlanFisico);
                option.text = data.d[i].DescTipoFiltroPlanFisico;
                option.value = data.d[i].IdCatTipoFiltroPlanFisico;
                selectOptions.options.add(option);
            }
        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
        }
    });

}

//----------------------------------------------------------------------------------------------
//llena el dropdownlist tipo de riesgo (Genero, Segmentación)
//----------------------------------------------------------------------------------------------
function GetDdlTipoDeRiesgoOrGenero(id) {
    var selectOptions = document.getElementById("ddlTipoDeRiesgo");

    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServicePlanFisico.asmx/GetDdlTipoDeRiesgoOrGenero',
        dataType: 'json',
        data: JSON.stringify({ data: id }),
        success: function (data) {
            CleanSelectOptions();
            for (var i = 0; i < data.d.length; i++) {
                var option = document.createElement("option");
                //console.log(data.d[i].DescCatTipoRiesgo);
                option.text = data.d[i].DescCatTipoRiesgo;
                option.value = data.d[i].IdCatTipoRiesgo;
                selectOptions.options.add(option);
            }
        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
        }
    });

}

//----------------------------------------------------------------------------------------------
//Carga las actividades deportivas de base de datos
//----------------------------------------------------------------------------------------------
function GetSportActivitiesFromDB(idCatTypeActivity) {
    var divSportActivities = document.getElementById("phActividadesDeportivas");
    var ElemtsFromActivities;

    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServicePlanFisico.asmx/GetSportActivitiesFromDB',
        dataType: 'json',
        data: JSON.stringify({ idCatTypeActivity: idCatTypeActivity }),
        success: function (data) {

            ElemtsFromActivities = "<div class='col-md-12 modal-fisico'>";

            for (var i = 0; i < data.d.length; i++) {
                ElemtsFromActivities += "<div class='planes-fisico-item' id='item-Img'>";
                ElemtsFromActivities += "<input type='checkbox' id='checkbox" + data.d[i].IdActividadDeportiva + "' value='" + data.d[i].IdActividadDeportiva + "'>"
                ElemtsFromActivities += "<img src='data:image/;base64," + data.d[i].FotografiaString + "' alt='Smiley face' height='50' width=50'>";
                ElemtsFromActivities += "<label>" + data.d[i].NombreActividadDeportiva + "</label>";
                ElemtsFromActivities += "</div>";

            }
            ElemtsFromActivities += "</div>";
            divSportActivities.innerHTML = ElemtsFromActivities;

            document.getElementById("pnlPaginaInicial").style.display = "none";
            if (modulo == "Alta") {
                document.getElementById("pnlInsertActivity").style.display = "block";
            }

        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
        }
    });

}

//----------------------------------------------------------------------------------------------
//Da de alta el plan físico dependiendo el caso que sea 
//----------------------------------------------------------------------------------------------
function btnGuardar_Click() {
    var txtPlanName = document.getElementById("txtNombrePlanFisico").value;
    var txtStartDate = document.getElementById("txtFechaInicio").value;
    var txtEndDate = document.getElementById("txtFechaFin").value;
    var dateNow = new Date().getDate() + "/" + (new Date().getMonth() + 1) + "/" + new Date().getFullYear();
    var filterType = document.getElementById("ddlTipoDeFiltro").value;
    var sessionColaborador = document.getElementById("txtIdColaborador").value;
    var filterRisk;
    var parameters = [];

    if (validateData(txtPlanName, filterType, txtStartDate, txtEndDate, sessionColaborador, dateNow)) {
        //console.log("Funciona correctamente");
        parameters[0] = txtPlanName;
        parameters[1] = txtStartDate;
        parameters[2] = txtEndDate;
        parameters[3] = filterType;

        switch (parameters[3]) {
            case "1":
                //----------------------------------------------------------------------------------------------
                //Tipo de riesgo no hay segmentación
                //----------------------------------------------------------------------------------------------
                break;

            case "2":
                //console.log("Alta por tipo de género");
                parameters[4] = document.getElementById("ddlTipoDeRiesgo").value;
                parameters[5] = document.getElementById("IdTipoActividadDeportiva").value;//TIPO DE ACTIVIDAD 
                //console.log(parameters);
                InsertPhysicalPlanByGender(parameters, SportActivities);
                break;
            case "3":
                //console.log("Alta por empleado");
                parameters[4] = document.getElementById("ddlTipoDeRiesgo").value;
                parameters[5] = document.getElementById("IdTipoActividadDeportiva").value;//TIPO DE ACTIVIDAD 
                parameters[6] = sessionColaborador;
                InsertPhysicalPlanByGender(parameters, SportActivities);
                break;

        }
    }
}

//----------------------------------------------------------------------------------------------
//Validación del formulario
//----------------------------------------------------------------------------------------------
function validateData(txtPlanName, filterType, txtStartDate, txtEndDate, sessionColaborador, dateNow) {
    var flag = true;

    if (filterType != "" && filterRisk != "3") {
        var filterRisk = document.getElementById("ddlTipoDeRiesgo").value;
    }

    if (txtPlanName.trim() == "") {
        flag = false;
        muestraMensajeGeneral("El nombre del plan fisico es obligatorio.", document.getElementById("btnGuardar").disabled);
        return flag;
    }

    if (txtStartDate.trim() == "") {
        flag = false;
        muestraMensajeGeneral("Debe de seleccionar la fecha de inicio.", document.getElementById("btnGuardar").disabled);

        return flag;
    }

    if (txtEndDate.trim() == "") {
        flag = false;
        muestraMensajeGeneral("Debe seleccionar una fecha fin.", document.getElementById("btnGuardar").disabled);
        return flag;
    }


    if (filterType == 0) {
        flag = false;
        muestraMensajeGeneral("Debe seleccionar el tipo de filtro.", document.getElementById("btnGuardar").disabled);
        return flag;
    }

    if (filterType == "3" && sessionColaborador == "0") {
        flag = false;
        muestraMensajeGeneral("Debes cargar un colaborador.", document.getElementById("btnGuardar").disabled);
        return flag;

    } else if (filterRisk == "" && filterType != "3") {
        flag = false;
        muestraMensajeGeneral("Debes seleccionar el tipo de riesgo.", document.getElementById("btnGuardar").disabled);
        return flag;

    }
    if (!validateCheckBox()) {
        flag = false;
        muestraMensajeGeneral("Seleccione una actividad.", document.getElementById("btnGuardar").disabled);
        return flag;
    }

    return flag;
}

//----------------------------------------------------------------------------------------------
//Inserta los datos en base de datos y muestra el mensage de registro agregado satisfactoriamente
//----------------------------------------------------------------------------------------------
function InsertPhysicalPlanByGender(parameters, ListActivities) {
    document.getElementById('btnGuardar').disabled = true;

    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServicePlanFisico.asmx/InsertPhysicalPlan',
        dataType: 'json',
        data: JSON.stringify({ parameters: parameters, ListActivities: ListActivities }),
        success: function (data) {
            muestraMensajeGeneral("Registro agregado satisfactoriamente.", document.getElementById("btnGuardar").disabled);
            document.getElementById('btnGuardar').disabled = false;
            CleanForm();
        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
        }
    }).done(function (data) {
        document.getElementById("pnlImageColaborador").style.display = "none";
        clearSession();
    })
        //.done(() => {
        //document.getElementById("pnlImageColaborador").style.display = "none";
        //clearSession();
        //});
}


function clearSession() {
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServicePlanFisico.asmx/ClearSession',
        dataType: 'json',
        data: JSON.stringify({}),
        success: function (data) {
        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
        }
    });

}



//Se encarga de validar que la fecha fin sea posterior a la fecha inicio
function compareDatesEnd(startDate, dateEnd) {

    var startDate = startDate.split("/");
    var endDate = dateEnd.split("/");
    // Verificamos que la fecha no sea posterior a la actual
    var dateStart = new Date(startDate[2], (startDate[1] - 1), startDate[0]);
    var dateEnd = new Date(endDate[2], (endDate[1] - 1), endDate[0]);

    if (dateStart < dateEnd) {
        return false;
    } else {
        return true;
    }
}

//----------------------------------------------------------------------------------------------
//Inserta los datoes en base de datos y muestra el mensage de registro satisfactorio
//----------------------------------------------------------------------------------------------
function CleanSelectOptions() {
    var selectOptions = document.getElementById("ddlTipoDeRiesgo");

    for (var i = selectOptions.options.length - 1; i >= 0; i--) {
        selectOptions.remove(i);

    }

    var option = document.createElement("option");
    option.text = "Seleccione:"
    option.value = "";
    selectOptions.options.add(option);

}

// SE ENCARGA DE CAMBIAR LOS TIPOS DE FILTROS 
function ChangeFilterType(id) {
    var TipoRiesgo = document.getElementById("pnlDdlTipoDeRiesgo");
    var pnlCargarColaborador = document.getElementById("pnlCargarColaborador");

    switch (id) {
        case "1":
            TipoRiesgo.style.display = "block";
            pnlCargarColaborador.style.display = "none";
            GetDdlTipoDeRiesgoOrGenero(id);
            document.getElementById("nombre_campo").innerHTML = "*Tipo de riesgo:";
            break;
        case "2":
            document.getElementById("nombre_campo").innerHTML = "*Género:";
            TipoRiesgo.style.display = "block";
            pnlCargarColaborador.style.display = "none";
            GetDdlTipoDeRiesgoOrGenero(id);
            break;
        case "3":
            TipoRiesgo.style.display = "none";
            pnlCargarColaborador.style.display = "block";
            break;

    }

}


function compareDates(startDate, dateNow) {

    var startDate = startDate.split("/");
    var endDate = dateNow.split("/");
    // Verificamos que la fecha no sea posterior a la actual
    var dateStart = new Date(startDate[2], (startDate[1] - 1), startDate[0]);
    var dateEnd = new Date(endDate[2], (endDate[1] - 1), endDate[0]);

    if (dateStart >= dateEnd) {
        return false;
    } else {
        return true;
    }
}



function validateCheckBox() {
    var flag = false;
    var count = 0;
    $("input:checked").each(function () {
        var id = $(this).attr("id");
        //console.log(id);
        //console.log("--------------------");
        SportActivities[count] = id.replace("checkbox", "");
        count++;
        flag = true;
    });
    return flag;
}

function hiddenWindow() {
    document.getElementById("pnlMenssageValidate").style.display = 'none';
}
//----------------------------------------------------------------------------------------------
// Limpia el formulario 
//----------------------------------------------------------------------------------------------
function CleanForm() {
    $('input[type=checkbox]').each(function () {
        this.checked = false;
        console.log(this.checked);
    });

    document.getElementById("txtNombrePlanFisico").value = "";
    document.getElementById("txtFechaInicio").value = "";
    document.getElementById("txtFechaFin").value = "";
    document.getElementById("ddlTipoDeFiltro").selectedIndex = 0;
    document.getElementById("ddlTipoDeRiesgo").selectedIndex = "";

    document.getElementById("pnlDdlTipoDeRiesgo").style.display = "none";
    document.getElementById("pnlCargarColaborador").style.display = "none"


}

//----------------------------------------------------------------------------------------------
// Realiza la busqueda del empleado pasando como parametro el nombre del empleado
//----------------------------------------------------------------------------------------------
function SearchEmployeeByName(EmployeeName) {
    console.log(EmployeeName);
    clearSession();

    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServicePlanFisico.asmx/GenerateImage',
        dataType: 'json',
        data: JSON.stringify({ EmployeeName: EmployeeName }),
        success: function (data) {
            console.log(data);
            ShowAssociatedInformation(JSON.stringify(data));
        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
        }
    });

}

function ShowAssociatedInformation(data) {
    console.log("METODO QUE MUESTRA EL VALOR DE LA VALIDACION ");
    console.log(data);

    var pnlCargarColaborador = document.getElementById("pnlImageColaborador");
    var imgColaborador = document.getElementById("ImgColaborador");
    var txtEmployeeName = document.getElementById("txtEmployeeName");
    var dataJSON = JSON.parse(data);

    console.log(dataJSON.d.IdEmpleado);
    console.log(document.getElementById("txtIdColaborador"));
    console.log(dataJSON.d.IdEmpleado);
    document.getElementById("txtIdColaborador").value = dataJSON.d.IdEmpleado;

    console.log(dataJSON.d.FotografiaString);
    document.getElementById("lblNameColaborador").innerHTML = dataJSON.d.NombreCompleto;

    if ((dataJSON.d.FotografiaString != null) || !(dataJSON.d.FotografiaString != "")) {
        imgColaborador.src = "data:image/;base64," + dataJSON.d.FotografiaString;
        txtEmployeeName.value = "";
        pnlCargarColaborador.style.display = 'block';
    } else {
        imgColaborador.src = "AppTema/imagenes/imgSocios/img-no-user.jpg";
        txtEmployeeName.value = "";
        pnlCargarColaborador.style.display = 'block';
    }

}




//----------------------------------------------------------------------------------------------
// Llena la tabla del plan físico
//----------------------------------------------------------------------------------------------
function fillTablePlanFisico(data) {   
    var parametros = validaModuloPlanFisico();
    var tablePlanFisico = document.getElementById("tablePlanFisico");
    estilo = "style=cursor:pointer;";
    var datajson = JSON.parse(data);
    $("#tablePlanFisico").DataTable().clear();

    console.log(datajson[0]);

    for (var i = 0; i < datajson.length; i++) {

        var planFisico = datajson[i];

        var newRow = "<span " + estilo + " ><img src=" + parametros[0] + " onclick=" + parametros[1] + "(" + planFisico.IdPlanFisico + ");" + "></span>";

        console.log(newRow);

        $('#tablePlanFisico').dataTable().fnAddData([
             planFisico.DescPlanFisico,
             planFisico.FechaInicio,
             planFisico.FechaFin,
             planFisico.FiltroPlanFisico.DescTipoFiltroPlanFisico,
             newRow
        ]);

        document.getElementById("table_acciones").style.display = "block";
        document.getElementById("pnlInsertActivity").style.display = "none";
    }
}
//----------------------------------------------------------------------------------------------
// Optiene los datos del plan físico
//----------------------------------------------------------------------------------------------
function getDataPlanesFisico(IdTipoPlanFisico) {
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServicePlanFisico.asmx/getDataPlanesFisico',
        dataType: 'json',
        data: JSON.stringify({ IdTipoPlanFisico: IdTipoPlanFisico }),
        success: function (data) {
            fillTablePlanFisico(JSON.stringify(data.d));
        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
        }
    });

}

function validaModuloPlanFisico(id) {
    modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    var parametrosModulo = [];

    switch (modulo) {
        case "Alta":
            parametrosModulo[0] = "AppTema/images/icon-borrar.png";
            parametrosModulo[1] = "borrarPlanFisico";
            break;
        case "Baja":
            parametrosModulo[0] = "AppTema/images/icon-borrar.png";
            parametrosModulo[1] = "borrarPlanFisico";
            break;
        case "Consulta":
            parametrosModulo[0] = "AppTema/imagenes/icon-consulta.png";
            parametrosModulo[1] = "ObtenerInfoPlanFisico";
            break;
        case "Modificaciones":
            parametrosModulo[0] = "AppTema/imagenes/icon-editar.png";
            parametrosModulo[1] = "ObtenerModificacion";
            break;
    }
    return parametrosModulo;
}


function borrarPlanFisico(IdPlanFisico) {
    idPlanFisico = IdPlanFisico;
    document.getElementById("mensajeBorrarPlanFisico").style.display = "block";
}

function cancelarBorrarPlanFisico() {
    document.getElementById("mensajeBorrarPlanFisico").style.display = "none";
}


function borrarPlanFisicoAceptar() {
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServicePlanFisico.asmx/BorrarPlanFisico',
        dataType: 'json',
        data: JSON.stringify({ idPlanFisico: idPlanFisico }),
        success: function (data) {
            console.log(data);
            document.getElementById("mensajeBorrarPlanFisico").style.display = "none";
            document.getElementById("mensajeAccion").style.display = 'block';

        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
        }
    });
}

function aceptarBorrar() {
    document.getElementById("mensajeAccion").style.display = "none";
    getDataPlanesFisico(idTipoPlanFisico);
}



function ObtenerInfoPlanFisico(idPlanFisico) {
    GenerarImagenesPorPlanFisico(idPlanFisico);
    obtenerInformacionPlan(idPlanFisico);
    document.getElementById("table_acciones").style.display = "none";

}


function GenerarImagenesPorPlanFisico(idPlanFisico) {
    var IdTipoPlanFisico = document.getElementById("IdTipoActividadDeportiva").value;
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServicePlanFisico.asmx/ObtenerActividadesPorPlan',
        dataType: 'json',
        data: JSON.stringify({ idPlanFisico: idPlanFisico }),
        success: function (data) {
            console.log(data.d);
            var component = ""
            var divActividades = document.getElementById("divCatividadesPorPlan");
            for (var i = 0; i < data.d.length; i++) {
                component += "<div class='planes-consulta'>"
                component += "<img src='data:image/;base64," + data.d[i].FotografiaString + "' alt='Smiley face' height='80' width=80'>";
                component += "<label>" + data.d[i].NombreActividadDeportiva + "</label>"
                component += "</div>"
                divActividades.innerHTML = component;
            }

            document.getElementById("consultaPlanFisico").style.display = "block";
        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
        }
    });
}

//----------------------------------------------------------------------------------------------
// Muestra el detalle del plan fisico
//----------------------------------------------------------------------------------------------
function obtenerInformacionPlan(idPlanFisico) {
    console.log("Ejecutando funcion ");
    var divActividades = document.getElementById("divCatividadesPorPlan");
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServicePlanFisico.asmx/ObtenerInformacionPlan',
        dataType: 'json',
        data: JSON.stringify({ idPlanFisico: idPlanFisico }),
        success: function (data) {
            console.log(data.d);
            var component = ""
            var divActividades = document.getElementById("rowActivities");
            console.log(divActividades);
            component += "<div class='col-md-4' id='generateInfo'>";
            component += "<div class='planes-consulta-item'>";
            component += "<label>Nombre del plan físico:</label>";
            component += "  " + data.d.DescPlanFisico;
            component += "</div>";

            component += "<div class='planes-consulta-item'>";
            component += "<label>Fecha de inicio:</label>";
            component += "  " + data.d.FechaInicio;
            component += "</div>";

            component += "<div class='planes-consulta-item'>";
            component += "<label>Fecha fín:</label>";
            component += "  " + data.d.FechaFin;
            component += "</div>";

            component += "<div class='planes-consulta-item'>";
            component += "<label>Tipo de actividad:</label>";
            if (data.d.FiltroPlanFisico.IdCatTipoFiltroPlanFisico == "2") {
                component += "  Personal";
            } else {
                component += "Individual";
            }
            component += "</div>";

            switch (data.d.FiltroPlanFisico.DescTipoFiltroPlanFisico) {
                case "Genero":
                    component += "<div class='planes-consulta-item'>";
                    component += "<label>Genero:</label>";
                    if (data.d.IdTipoRiesgoGenero == 0) {
                        component += "Femenino";
                    } else {

                        component += "Masculino";
                    }
                    component += "</div>";

                    break;

                case "Empleado":
                    component += "<div class='planes-consulta-item'>";
                    component += "<label>Nombre del empleado:</label>";

                    component += "/<div>";
                    break;

            }

            component += "</div>";

            var cadena = "";
            cadena += "<div class='centrado' id='btnOtraConsulta'>";
            cadena += "<button class='btn-fin' type='button' onclick='otraConsulta()'>Realizar otra consulta</button>"
            cadena += "</div>";
            $("#consultaPlanFisico").after(cadena);
            divActividades.innerHTML += component;
        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
        }
    });

}


function otraConsulta() {
    $('#generateInfo').remove()
    document.getElementById("consultaPlanFisico").style.display = 'none';
    document.getElementById("btnOtraConsulta").style.display = "none";
    document.getElementById("table_acciones").style.display = "block";
}

function otraConsultaTabla() {
    document.getElementById("table_acciones").style.display = 'none';
    document.getElementById("pnlPaginaInicial").style.display = "block";
}

function ObtenerModificacion(idPlanFisico) {
    cargarColaboradorMod(idPlanFisico);
    llenarDatosModificacion(idPlanFisico);
    seleccionarImagenesMod(idPlanFisico);
    document.getElementById("table_acciones").style.display = "none";

}

function llenarDatosModificacion(idPlanFisico) {
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServicePlanFisico.asmx/ObtenerInformacionPlan',
        dataType: 'json',
        data: JSON.stringify({ idPlanFisico: idPlanFisico }),
        success: function (data) {
            console.log("Modificacion");
            console.log(data.d);

            document.getElementById("txtNombrePlanFisico").value = data.d.DescPlanFisico;
            document.getElementById("ddlTipoDeFiltro").value = data.d.FiltroPlanFisico.IdCatTipoFiltroPlanFisico;
            document.getElementById("ddlTipoDeFiltro").disabled = true;
            //$("#ddlTipoDeFiltro").trigger("change");
            document.getElementById("ddlTipoDeRiesgo").options.length = 0;

            var optionFemenino = document.createElement("option");
            optionFemenino.text = "Femenino";
            optionFemenino.value = 0;
            document.getElementById("ddlTipoDeRiesgo").options.add(optionFemenino);

            var optionMasculino = document.createElement("option");
            optionMasculino.text = "Masculino";
            optionMasculino.value = 1;
            document.getElementById("ddlTipoDeRiesgo").options.add(optionMasculino);

            

            console.log(data.d.FiltroPlanFisico.IdCatTipoFiltroPlanFisico);
            idTipoPlanFisico = data.d.FiltroPlanFisico.IdCatTipoFiltroPlanFisico;

            if (data.d.FiltroPlanFisico.IdCatTipoFiltroPlanFisico == "3") {
                document.getElementById("pnlCargarColaborador").style.display = "block";
                document.getElementById("pnlImageColaborador").style.display = "block";
            } else {
                if (data.d.FiltroPlanFisico.IdCatTipoFiltroPlanFisico = "2") {
                    document.getElementById("nombre_campo").innerHTML = "*Tipo de riesgo:";
                    switch (data.d.EntCatTipoRiesgo.IdCatTipoRiesgo) {
                        case 0:
                            document.getElementById("ddlTipoDeRiesgo").value = data.d.EntCatTipoRiesgo.IdCatTipoRiesgo;
                            document.getElementById("ddlTipoDeRiesgo").value = optionFemenino.value;
                            document.getElementById("pnlDdlTipoDeRiesgo").style.display = "block";
                            break;
                        case 1:
                            document.getElementById("ddlTipoDeRiesgo").value = data.d.EntCatTipoRiesgo.IdCatTipoRiesgo;
                            document.getElementById("ddlTipoDeRiesgo").value = optionMasculino.value;
                            document.getElementById("pnlDdlTipoDeRiesgo").style.display = "block";
                            break;
                    }

                    document.getElementById("pnlCargarColaborador").style.display = "none";
                }
            }

            document.getElementById("txtFechaInicio").value = data.d.FechaInicio;
            document.getElementById("txtFechaFin").value = data.d.FechaFin;


        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
        }
    });
}


function cargarColaboradorMod(idPlanFisico) {
    var x = "Prueba";
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServicePlanFisico.asmx/ObtenerEntEmpelado',
        dataType: 'json',
        data: JSON.stringify({ idPlanFisico: idPlanFisico }),
        success: function (data) {
            console.log(data.d);
            console.log("DATOS EMPLEADO");
            
            document.getElementById("txtEmployeeName").value = data.d.NombreCompletoEmpleado;
            document.getElementById("txtEmployeeName").disabled = true;
            document.getElementById("btnEmployeeSearch").disabled = true;
            document.getElementById("lblNameColaborador").innerHTML = data.d.NombreCompletoEmpleado;
            document.getElementById("txtIdColaborador").value = data.d.IdEmpleado;
            document.getElementById("IdPlanFisico").value = idPlanFisico;
           

            //if (data.d.IdCatTipoFiltroPlanFisico == 3) { }
                if (data.d.FotografiaString != "") {
                    document.getElementById("ImgColaborador").src = "data:image/;base64," + data.d.FotografiaString;
                } else {
                    document.getElementById("ImgColaborador").src = "AppTema/imagenes/imgSocios/img-no-user.jpg"
                }
            //}
        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
        }
    });

}


function seleccionarImagenesMod(idPlanFisico) {
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServicePlanFisico.asmx/ActividadesPorIdPlan',
        dataType: 'json',
        data: JSON.stringify({ idPlanFisico: idPlanFisico }),
        success: function (data) {
            console.log(data.d);

            $('input[type=checkbox]').each(function () {
                for (var i = 0; i < data.d.length; i++) {
                    if (this.value == data.d[i].IdActividadDeportiva) {
                        this.checked = true;
                    }
                }
            });

            document.getElementById("botonesAlta").style.display = "none";
            document.getElementById("botonesMod").style.display = "block";
            document.getElementById("pnlPaginaInicial").style.display = "none";
            document.getElementById("pnlInsertActivity").style.display = "block";
        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
        }
    });

}

//----------------------------------------------------------------------------------------------
//Modificación del plan fisico
//----------------------------------------------------------------------------------------------
function btnGuardar_Click_Mod() {
    var txtPlanName = document.getElementById("txtNombrePlanFisico").value;
    var txtStartDate = document.getElementById("txtFechaInicio").value;
    var txtEndDate = document.getElementById("txtFechaFin").value;
    var dateNow = new Date().getDate() + "/" + (new Date().getMonth() + 1) + "/" + new Date().getFullYear();
    var filterType = document.getElementById("ddlTipoDeFiltro").value;
    var sessionColaborador = document.getElementById("txtIdColaborador").value;

    var filterRisk;
    var parameters = [];

    if (validateData(txtPlanName, filterType, txtStartDate, txtEndDate, sessionColaborador, dateNow)) {
        //console.log("Funciona correctamente");
        parameters[0] = txtPlanName;
        parameters[1] = txtStartDate;
        parameters[2] = txtEndDate;
        parameters[3] = filterType;
        parameters[4] = document.getElementById("IdPlanFisico").value;

        switch (parameters[3]) {
            case "1":
                //----------------------------------------------------------------------------------------------
                //Tipo de riesgo no hay segmentación
                //----------------------------------------------------------------------------------------------
                break;

            case "2":
                //console.log("Modificacion por tipo de genero");
                parameters[5] = document.getElementById("ddlTipoDeRiesgo").value;
                parameters[6] = document.getElementById("IdTipoActividadDeportiva").value;//TIPO DE ACTIVIDAD 
                console.log(parameters);
                updatePhysicalPlanByGender(parameters, SportActivities);
                break;
            case "3":
                console.log("Modificación por empleado");
                parameters[5] = document.getElementById("ddlTipoDeRiesgo").value;
                parameters[6] = document.getElementById("IdTipoActividadDeportiva").value;//TIPO DE ACTIVIDAD 
                parameters[7] = sessionColaborador;
                updatePhysicalPlanByGender(parameters, SportActivities);
                break;

        }
    }

}


function btnCancelar_Mod() {
    document.getElementById("pnlInsertActivity").style.display = "none";
    document.getElementById("table_acciones").style.display = "block";
}



function updatePhysicalPlanByGender(parameters, SportActivities) {
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/ServicePlanFisico.asmx/updatePhysicalPlan',
        dataType: 'json',
        data: JSON.stringify({ parameters: parameters, ListActivities: SportActivities }),
        success: function (data) {
            document.getElementById("mensajeRegistradoMod").style.display = "block";

        },
        error: function (err) {
            muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
        }
    });

}


function aceptarResgistradoMod() {
    getDataPlanesFisico(idTipoPlanFisico);
    document.getElementById("pnlInsertActivity").style.display = "none";
    document.getElementById("table_acciones").style.display = "block";
    document.getElementById("mensajeRegistradoMod").style.display = "none";
}
