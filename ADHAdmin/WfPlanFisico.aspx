<%@ Page Title="" Language="C#" MasterPageFile="~/MasterADH.Master" AutoEventWireup="true" CodeBehind="WfPlanFisico.aspx.cs" Inherits="ADHAdmin.WfPlanFisico" Culture="es-MX" UICulture="es-Mx" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    <script type="text/javascript">

        $(document).ready(function () {
            $("#txtEmployeeName").val("");
            var i = 0;
            $("#txtEmployeeName").keyup(function () {
                $("#suggesstion-box").html('');
                $.ajax({
                    type: 'POST',
                    contentType: 'application/json;charset=utf-8',
                    beforeSend: function (xhr) {
                        xhr.setRequestHeader("Authorization", "Basic");
                    },
                    url: 'Servicios/ServiceAutoComplete.asmx/GetCustomerList',
                    dataType: 'json',
                    data: JSON.stringify({ term: document.getElementById("txtEmployeeName").value }),
                    success: function (data) {
                        if (data.d.length > 0 && $("#txtEmployeeName").val() != "") {
                            data.d.forEach(function (element) {
                                $("#suggesstion-box").show();
                                $("#txtEmployeeName").css("background", "#FFF");
                                $("#suggesstion-box").append('<input class="autocomplete" id="nombre' + i + '" value="' + element.NoColaborador + "-" + element.Nombres + " " + element.ApellidoPaterno + " " + element.ApellidoMaterno + ' "onclick="asignaValor(this.value);"/>');
                                $("#suggesstion-box").addClass("suggesstion-box-style-scroll");
                                i++;
                            });
                        } else {
                            $("#suggesstion-box").removeClass("suggesstion-box-style-scroll")
                            $("#suggesstion-box").addClass("suggesstion-box-style");
                            $("#suggesstion-box").html('');
                        }

                    },
                });

            });
        });

        function asignaValor(valor) {
            $("#txtEmployeeName").val(valor);
            $("#suggesstion-box").removeClass("suggesstion-box-style-scroll")
            $("#suggesstion-box").addClass("suggesstion-box-style");
            $("#suggesstion-box").html('');
        }


    </script>

    <script type="text/javascript">
        $(document).ready(function () {
            iniciaTablaPlanFisico();
            GetDdlTipoDeFiltro();
            //muestraModulosPF();         
            

        });


    </script>

    <!--ACCIONES DEL SISTEMA -->
    <asp:HiddenField ID="modulo" runat="server" Value="0" />
    <input type="hidden" id="IdTipoActividadDeportiva" value="0" />
    <input type="hidden" id="IdPlanFisico" value="0" />

    <!--TABLA DE CONSULTA MODIFICACION Y ELIMINACION -->

    <div class="col-md-12 no-padding" id="table_acciones" style="display: none">
         <div class="col-md-12">
                <h2>Planes Físicos</h2>
            </div>
        <div class="fisico c-ext">
            <div class="tabla-01">
                <div>
                    <table style="width: 100%" id="tablePlanFisico">
                        <thead>
                            <tr>
                                <th>Nombre</th>
                                <th>Fecha inicio</th>
                                <th>Fecha fín</th>
                                <th>Tipo de plan</th>
                                <th></th>
                            </tr>
                        </thead>
                    </table>
                </div>
            </div>
        </div>
        <div class="centrado">
            <button type="button" onclick="otraConsultaTabla()">Realizar otra consulta</button>
        </div>
    </div>




    <!--PANTALLA DE ALTA DE ACTIVIDADES  -->
    <div class="col-md-12" id="pnlInsertActivity" style="display: none">
        <div class="col-md-12">
            <h2>Planes Físicos</h2>
        </div>
        <div class="c-ext">
            <div class="row">
                <div class="col-md-6">
                    <div class="form-group">
                        *Nombre para el plan físico:
                        <input type="text" id="txtNombrePlanFisico" class="form-control campos_importantes" maxlength="50" />
                    </div>
                </div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <div class="form-group">
                            *Tipo de filtro:
                            <select id="ddlTipoDeFiltro" class="form-control campos_importantes" onchange="ChangeFilterType(this.value);">
                                <option value="0" selected="selected">Seleccione:</option>
                            </select>
                        </div>

                    </div>
                    <div class="col-md-6" id="pnlDdlTipoDeRiesgo" style="display: none">
                        <div class="form-group">
                            <span id="nombre_campo"></span>
                            <select id="ddlTipoDeRiesgo" class="form-control campos_importantes">
                                <option selected="selected">Seleccione:</option>
                            </select>
                        </div>
                    </div>
                    <!--SECCION CARGAR UN COLABORADOR  -->
                    <div class="" id="pnlCargarColaborador" style="display: none">
                        <div class="col-md-5 no-padding">
                            <div class="form-group">
                                <div id="Div1" runat="server" class="form-group">
                                    <span id="lblEmployeeName">Carga a un colaborador</span>
                                    <input type="text" id="txtEmployeeName" placeholder="Busca por: No. de colaborador o nombre" class="form-control-autocomplete-socio" />
                                    <div id="suggesstion-box"></div>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-2 modal-footer btn-fin no-padding boton-buscar">
                            <button id="btnEmployeeSearch" type="button" class="btn btn-sm btn-buscar" onclick="SearchEmployeeByName(document.getElementById('txtEmployeeName').value)">Buscar</button>
                        </div>
                        <div class="col-md-12 colaborador">
                            <div class="col-md-10 col-md-offset-3">
                                <div id="pnlImageColaborador" class="form-group" style="display: none">
                                    <div class="img-table">
                                        <div id="Div3" class="circular-associate-img">
                                            <img src="" id="ImgColaborador" />
                                        </div>
                                        <div class="nombre-riesgo">
                                            <label id="lblNameColaborador"></label>
                                            <input type="hidden" id="txtIdColaborador" value="0" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <!--SECCION IMAGEN DEL COLABORADOR -->
                </div>
                <div class="col-md-6 no-padding">
                    <div class="form-group col-md-6">
                        *Fecha inicio:
                        <div class="input-append" id='dateTimePickerPlanInicio'>
                            <input id="txtFechaInicio" maxlength="10" class="form-control campos_importantes" onkeyup="this.value = soloNumerosDiagonales(this.value);" placeholder="dd/mm/aaaa" />
                            <span class='add-on'>
                                <i data-date-icon='fa fa-calendar' id="fa fa-calendar" data-time-icon='fa fa-clock-o in-clock'></i>
                            </span>
                            <br />
                        </div>
                    </div>

                    <div class="form-group col-md-6">
                        <div class="form-group">
                            *Fecha de fin:
                            <div class="input-append" id='dateTimePickerPlanFin'>
                                <input id="txtFechaFin" maxlength="10" class="form-control campos_importantes" onkeyup="this.value = soloNumerosDiagonales(this.value);" placeholder="dd/mm/aaaa" />
                                <span class='add-on'>
                                    <i data-date-icon='fa fa-calendar' data-time-icon='fa fa-clock-o in-clock'></i>
                                </span>
                                <br />
                            </div>


                        </div>
                        <br />
                    </div>
                </div>
            </div>
            <div class="row">
                <div id="phActividadesDeportivas">
                </div>
            </div>
        </div>
        <div id="botonesAlta" style="display: none">
            <div class="centrado">
                <button class="btn-fin" id="btnCancelar" type="button" onclick="CleanForm()">Cancelar</button>
                <button class="btn-fin guardar" id="btnGuardar" onclick="btnGuardar_Click();" type="button">Guardar</button>
            </div>
        </div>
        <div id="botonesMod" style="display: none">
            <div class="centrado">
                <button class="btn-fin" id="btnCancelarMod" type="button" onclick="btnCancelar_Mod()">Cancelar</button>
                <button class="btn-fin guardar" id="btnGuardarMod" onclick="btnGuardar_Click_Mod();" type="button">Guardar</button>
            </div>
        </div>
    </div>

    <!--CONSULTA DE LAS ACTIVIDADES -->
    
    <div class="fisico c-ext" style="display: none" id="consultaPlanFisico">
        <div class="row" id="rowActivities">
            <div class="col-md-3" id="divCatividadesPorPlan">
            </div>
        </div>
    </div>


    <!--PANTALLA INICIAL ACTIVIDAD INDIVIDUAL O GRUPAL-->

    <div id="pnlPaginaInicial" style="display: block">
        <div class="col-md-12">
            <h2>Planes Físicos</h2>
        </div>
        <div class="fisico c-ext">
            <div class="fisico-container row">
                <div class="fisico-container-item col-md-4">
                    <a href="#" onclick="btnShowTypeActivity('2')">
                        <div class="persona"></div>
                 </a>
                    <p>Actividad personal</p>
                </div>
                <div class="fisico-container-item grupal col-md-4">
                    <a href="#"  onclick="btnShowTypeActivity('1')">
                    <div class="grupales"></div></a>
                    <p>Actividades grupales</p>
                </div>
            </div>
        </div>
    </div>


    <!--ALERTAS DEL SISTEMA-->
    <!--REGISTRO ELEIMINADO SATISFACTORIAMENTE-->
    <div id="mensajeAccion" style="display: none">
        <div class="proteccion"></div>
        <div class="alert_general">
            <div class="contenido-ventana">
                <div class="" role="document">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h4 class="modal-title"></h4>
                        </div>
                        <div class="modal-body">
                            <p>
                                <span id="lblTexto">El registro ha sido eliminado satisfactoriamente.</span>
                            </p>
                            <div class="modal-img">
                                <img id="imgNotificacion" src="AppTema/images/icon-ok80.png" />
                            </div>
                        </div>
                        <div class="modal-footer btn-fin no-padding">
                            <div class="col-md-12 text-center btn-th">
                                <button type="button" id="aceptar" class="btn btn-default" onclick="aceptarBorrarActividad(); ">Aceptar</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!--CONFIRMAR MENSAJE ELIMINAR REGISTRO-->
    <div id="mensajeBorrarPlanFisico" style="display: none">
        <div class="proteccion"></div>
        <div class="alert_general">
            <div class="contenido-ventana">
                <div class="" role="document">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h4 class="modal-title"></h4>
                        </div>
                        <div class="modal-body">
                            <p>
                                <span>¿Estás seguro que deseas eliminar este registro?</span>
                            </p>
                            <div class="modal-img">
                                <img id="imgNotificacionSeguro" src="AppTema/images/icon-cargando80.png" />
                            </div>
                        </div>

                        <div class="modal-footer btn-fin no-padding">
                            <div class="col-md-12 text-center centrado">
                                <button type="button" class="btn btn-default" onclick="cancelarBorrarPlanFisico();">Cancelar</button>
                                <button type="button" class="btn btn-red w-106 ml-5" onclick="borrarPlanFisicoAceptar();">Sí, seguro</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>



    <div id="mensajeRegistradoMod" style="display: none">
        <div class="proteccion"></div>
        <div class="alert_general">
            <div class="contenido-ventana">
                <div class="" role="document">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h4 class="modal-title"></h4>
                        </div>
                        <div class="modal-body">
                            <p>
                                <span id="lblTextoMod">Registro modificado satisfactoriamente</span>
                            </p>
                            <div class="modal-img">
                                <img id="imgNotificacionMod" src="AppTema/images/icon-ok80.png" />
                            </div>
                        </div>
                        <div class="modal-footer btn-fin no-padding">
                            <div class="col-md-12 text-center btn-th">
                                <button type="button" id="aceptarMod" class="btn btn-default" onclick="aceptarResgistradoMod(); ">Aceptar</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

</asp:Content>
