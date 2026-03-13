<%@ Page Title="" Language="C#" MasterPageFile="~/MasterADH.Master" AutoEventWireup="true" CodeBehind="WfPlanDeAccion.aspx.cs" Inherits="ADHAdmin.WfPlanDeAccion" Culture="es-MX" UICulture="es-Mx" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="modulo" runat="server" Value="0" />
    <script type="text/javascript">
        $(document).ready(function () {
            fn_cargarFuncionesPlanDeAccion();
        });
    </script>

    <%--Titulo de Modulo--%>
    <div class="col-md-12">
        <h2>Plan de acción</h2>
    </div>

    <%-- Panel que contiene los filtros de busqueda: empresa, subempresa,centro de trabajo, ciclo evaluacion--%>
    <div class="col-md-12 c-ext" id="pnlFiltros">
        <div class="d-flex flex-wrap">
            <div class="spaceForm col-md-3">
                *Empresa:
                <br />
                <select id="ddlEmpresa" class="campos_importantes" onchange="filtrosPlanDeAccionOnChange.empresa();">
                    <option value="0">Seleccione</option>
                </select>
            </div>
            <div class="spaceForm col-md-3" id="div-subEmpresa">
                Sub-empresa:
                <br />
                <select id="ddlSubEmpresa" onchange="filtrosPlanDeAccionOnChange.subempresa();">
                    <option value="0">Seleccione</option>
                </select>
            </div>
            <div class="spaceForm col-md-3">
                *Centro de trabajo:
                <br />
                <select id="ddlCentroDeTrabajo" class="campos_importantes" onchange="filtrosPlanDeAccionOnChange.centroDeTrabajo();">
                    <option value="0">Seleccione</option>
                </select>
            </div>
            <div class="spaceForm col-md-3" id="pnlCicloEvaluacion">
                *Ciclo de evaluación:
                <br />
                <select id="ddlCicloEvaluacion" class="campos_importantes" onchange="filtrosPlanDeAccionOnChange.cicloEvaluacion();">
                    <option value="0">Seleccione</option>
                </select>
            </div>
        </div>
    </div>


    <%-- Panel que contiene la información de las secciones alcance y plan de accion--%>
    <div class="col-md-12 c-ext mb-4" id="panelPlanDeAccionGeneral" style="display: none">
        <div id="panelAlcance">
            <div class="col-md-12 m-0 subTitle ">
                <h6>Alcance <i class="tool">?<span class="tooltext"> Si está en color rojo,  
                                 NO se ha logrado alcanzar el mínimo requerido y si está en VERDE, 
                                  ya se ha logrado alcanzar el mínimo requerido con base en la regla de la NOM-035, 
                                 por lo tanto, es posible generar un plan de acción para este alcance 
                                 y porque ya hay suficiente personal que respondió.
                </span>
                </i>
                </h6>
            </div>
            <br />
            <div class="d-flex flex-wrap text-center">
                <div id="divRadioGuiaUno" class="col-md-3 pt-2" style="display: none">
                    <input type="radio" id="radioButtonAts" name="radioButtonAlcance" />
                    <label id="lblPorcentajeAts"></label>
                    <input type="hidden" id="pmradioButtonAts" />
                </div>
                <div id="divRadioGuiaDos" class="col-md-3 pt-2" style="display: none"> 
                    <input type="radio" id="radioButtonFrp" name="radioButtonAlcance" />
                    <label id="lblPorcentajeFrp"></label>
                    <input type="hidden" id="pmradioButtonFrp" />
                </div>
                <div id="divRadioGuiaTres" class="col-md-3 pt-2" style="display: none">
                    <input type="radio" id="radioButtonFrpEo" name="radioButtonAlcance" />
                    <label id="lblPorcentajeFrpEo"></label>
                    <input type="hidden" id="pmradioButtonFrpEo" />
                </div>
                <div id="divRadioIntegral" class="col-md-3 pt-2" style="display: none">
                    <input type="radio" id="radioButtonIntegral" name="radioButtonAlcance" />
                    <label id="lblPorcentajeIntegral"></label>
                    <input type="hidden" id="pmradioButtonIntegral" />
                </div>
            </div>
        </div>
        <br />
        <br />
        <%-- Panel que contiene la informacion de la seccion Plan de Accion--%>
        <div id="panelPlanAccion">
            <div class="col-md-12 m-0 subTitle ">
                <h6>Plan de acción</h6>
            </div>
            <br />
            *Tipo de opción:
            <br />
            <br />
            <%-- Div que contiene la opcion crear nuevo plan de accion--%>
            <div id="divNuevoPlanAcción">
                <div class="d-flex flex-wrap align-items-baseline">
                    <div class="d-flex align-items-center col-md-0">
                        <input type="radio" id="radioButtonNuevoPlan" name="radioButtonTipoPlanDeAccion" value="1" /><p class="ml-1">Crear NUEVO plan de acción</p>
                    </div>
                    <div class="col-md-8">
                        <p class="actionPrevenir">
                            Al seleccionar esta opción, la plataforma generará una lista de acciones (eventos  o recomendaciones) 
                                para el ciclo activo y dado que sólo puede existir un plan de acción activo a la vez, 
                                en caso de que tenga un plan ya creado con acciones, deberán no estar iniciadas o asignadas.
                        </p>
                    </div>
                </div>
            </div>
            <br />
            <br />

            <%-- Div que contiene la opcion crear complemento--%>
            <div id="divPlanAccionComplemento">
                <div class="d-flex flex-wrap align-items-baseline">
                    <div class="d-flex align-items-center col-md-0">
                        <input type="radio" id="radioButtonPlanComplemento" name="radioButtonTipoPlanDeAccion" value="2" /><p class="ml-1">Crear COMPLEMENTO de plan de acción</p>
                    </div>
                    <div class="col-md-8">
                        <p class="actionPrevenir">
                            Al seleccionar esta opción, la plataforma generará una lista complementaria de acciones (eventos o recomendaciones) 
                                para el plan de acción activo, únicamente para el personal que no fue evaluado en el plan de acción generado.
                        </p>
                    </div>
                </div>
            </div>

        </div>
        <br />

        <%-- Panel que contiene toda la informacion del plande accion --%>
        <div id="panelInformacionPlanAccion" style="display: none">

            <%-- Panel que contiene codigo y estatus d eplan de accion --%>
            <div id="panelCodigoDeAccion">
                <div class="d-flex flex-wrap align-items-baseline">
                    <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12" id="codigoPlanAccion">
                        Código de plan de acción:
                        <br />
                        <input type="text" id="txtCodigoPlanAccion" disabled="disabled" />
                    </div>
                    <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12" id="estatusPlanAccion">
                        Estatus:
                        <br />
                        <input type="text" id="txtEstatusPlanAccion" disabled="disabled" />
                    </div>

                    <div class="col-md-12 d-flex flex-row-reverse">
                        <span class="">
                            <a href="#" id="imgExcelPlanDeAccion" onclick="fn_exportarPlanDeAccion();">
                                <i class="fa fa-file-excel-o iconboton ml-2 mb-2" style="color: #287233;" aria-hidden="true"></i>
                            </a>
                        </span>
                    </div>
                </div>
            </div>



            <%-- Panel que contiene la tabla de plan de accion --%>
            <div id="panelTablaPlanDeAccion">
                <div class="d-flex flex-wrap" style="width: 100%">
                    <div class="row" style="width: 100%">
                        <div class="tabla-01  tabla-grupos mt-4">
                            <table id="tablaPlanDeAccion" style="width: 100%">
                                <thead>
                                    <tr>
                                        <th>Nivel</th>
                                        <th>Acción</th>
                                        <th>Estatus</th>
                                        <th>Fecha Realización</th>
                                        <th>Clasificación de Plan</th>
                                        <th>Nivel de Riesgo</th>
                                        <th>Tipo de Acción</th>
                                        <th></th>
                                        <th></th>
                                    </tr>
                                </thead>
                            </table>
                        </div>
                    </div>
                </div>
            </div>

            <%-- Panel botnes plan de accion --%>
            <div id="panelBotonesConfiguraconPanel">
                <div class="d-flex flex-wrap justify-content-center">
                    <div class="col-md-6 mb-4">
                        <div id="divbtnConfigurarAccion">
                            <div class="d-flex justify-content-around">
                                <button type="button" class="btn btn-red backgroundMain" onclick="fn_configurarAccion();">Configurar Acción</button>
                                <button type="button" id="btnAgregarAccion" class="btn btn-red backgroundMain" onclick="fn_agregarAccion();" style="display: none">Agregar Acción</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>


    </div>
    <%-- Panel que incluye los botones : crear y cancelarr--%>
    <div id="panelBotonCrear" style="display: none;">
        <div class="d-flex flex-wrap justify-content-center">
            <div class="col-md-3">
                <div id="divBtnCrearPlanDeAccion">
                    <div class="d-flex justify-content-around">
                        <button type="button" class="btn btn-red backgroundMain" onclick="fn_crearPlanAccion();">Crear</button>
                    </div>
                </div>

            </div>
        </div>
    </div>


    <div class="col-md-12 c-ext" id="panelPlanDeAccionGeneralOpciones" style="display: none">
        <%-- Panel que contiene la tabla de plan de accion --%>
        <div id="panelTablaPlanDeAccionOpciones">
            <div class="d-flex flex-wrap" style="width: 100%">
                <div class="row" style="width: 100%">
                    <div class="tabla-01  tabla-grupos mt-4">
                        <table id="tablaPlanDeAccionOpciones" style="width: 100%">
                            <thead>
                                <tr>
                                    <th>Plan de Acción</th>
                                    <th>Tipo de Plan</th>
                                    <th>Alcance</th>
                                    <th>Acciones recomendadas</th>
                                    <th>Acciones iniciadas</th>
                                    <th>Acciones en proceso</th>
                                    <th>Acciones finalizadas</th>
                                    <th></th>
                                </tr>
                            </thead>
                        </table>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div class="col-md-12 c-ext" id="panelPlanDeAccionDetalleConsulta" style="display: none">
        <div class="col-md-12 d-flex flex-row-reverse">
            <span class="">
                <a href="#" id="imgExcelPlanDeAccionConsulta" onclick="fn_exportarPlanDeAccion();">
                    <i class="fa fa-file-excel-o iconboton ml-2 mb-2" aria-hidden="true"></i>
                </a>
            </span>
        </div>
        <%-- Panel que contiene la tabla de plan de accion --%>
        <div id="panelTablaPlanDeAccionDetalleConsulta">
            <div class="d-flex flex-wrap" style="width: 100%">
                <div class="row" style="width: 100%">
                    <div class="tabla-01  tabla-grupos mt-4">
                        <table id="tablaPlanDeAccionDetalleConsulta" style="width: 100%">
                            <thead>
                                <tr>
                                    <th>Nivel</th>
                                    <th>Acción (Evento o Recomendación)</th>
                                    <th>Estatus</th>
                                    <th>Fecha Realización</th>
                                    <th>Clasificación de Plan</th>
                                    <th>Nivel de Riesgo</th>
                                    <th>Tipo de Acción</th>
                                </tr>
                            </thead>
                        </table>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div class="col-md-12 c-ext" id="panelPlanDeAccionDetalleModificacion" style="display: none">
        <div class="col-md-12 d-flex flex-row-reverse">
            <span class="">
                <a href="#" id="imgExcelPlanDeAccionModificacion" onclick="fn_exportarPlanDeAccion();">
                    <i class="fa fa-file-excel-o iconboton ml-2 mb-2" aria-hidden="true"></i>
                </a>
            </span>
        </div>
        <%-- Panel que contiene la tabla de plan de accion --%>
        <div id="panelTablaPlanDeAccionDetalleModificacion">
            <div class="d-flex flex-wrap" style="width: 100%">
                <div class="row" style="width: 100%">
                    <div class="tabla-01  tabla-grupos mt-4">
                        <table id="tablaPlanDeAccionDetalleModificacion" style="width: 100%">
                            <thead>
                                <tr>
                                    <th>Nivel</th>
                                    <th>Acción</th>
                                    <th>Estatus</th>
                                    <th>Fecha Realización</th>
                                    <th>Clasificación de Plan</th>
                                    <th>Nivel de Riesgo</th>
                                    <th>Tipo de Acción</th>
                                    <th></th>
                                    <th></th>
                                </tr>
                            </thead>
                        </table>
                    </div>
                </div>
            </div>
        </div>
        <div id="panelBotonesConfiguraconPanelModificacion">
            <div class="d-flex flex-wrap justify-content-center">
                <div class="col-md-6 mb-4">
                    <div id="divbtnConfigurarAccionModificacion">
                        <div class="d-flex justify-content-around">
                            <button type="button" class="btn btn-red backgroundMain" onclick="fn_configurarAccion();">Configurar Acción</button>
                            <button type="button" id="btnAgregarAccionModificacion" class="btn btn-red backgroundMain" onclick="fn_agregarAccion();">Agregar Acción</button>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div id="camposObligatorios" class="col-md-12 col-xs-12 mb-5">
        <div class="campos-obligatorios">
            <div></div>
            * Campos obligatorios 
        </div>
    </div>
    <%-- Panel mensaje para plan de accion --%>
    <div id="panelMensajePlanDeAcccion" style="display: none">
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
                                <span>
                                    <label id="lblMensajePlanDeAccion"></label>
                                </span>
                            </p>
                            <div class="modal-img">
                                <img id="" src="AppTema/images/icon-cargando80.png" />
                            </div>
                        </div>

                        <div class="modal-footer">
                            <div class="col-md-12 text-center">
                                <button type="button" class="btn w-106 btn-gray m-r-20" id="btnOpcionNoPlanAccion" onclick="fn_olcultaMensaje();">No</button>
                                <button type="button" class="btn btn-red" id="btnOpcionSiPlanAccion" onclick="fn_ejecutaPlanDeAccion();">Sí</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <%-- Panel mensaje para eliminar plan de accion --%>
    <div id="panelMensajeEliminarRecomendacion" style="display: none">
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
                                <span>
                                    <label id="lblMensajeEliminar"></label>
                                    ¿Estas seguro de eliminar esta recomendación?</span>
                            </p>
                            <div class="modal-img">
                                <img id="" src="AppTema/images/icon-cargando80.png" />
                            </div>
                        </div>

                        <div class="modal-footer">
                            <div class="col-md-12 text-center">
                                <button type="button" class="btn w-106 btn-gray m-r-20" id="btnCancelarEliminar" onclick="fn_cancelarEliminar();">Cancelar</button>
                                <button type="button" class="btn btn-red" id="btnAceptarEliminar" onclick="fn_eliminarRecomendacion();">Aceptar</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <%-- Panel mensaje para eliminar recomendacion  --%>
    <div id="panelMensajeEliminarRecomendacionModificacion" style="display: none">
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
                                <span>
                                    <label id="lblMensajeEliminarModificacion"></label>
                                    ¿Estas seguro de eliminar esta recomendación?</span>
                            </p>
                            <div class="modal-img">
                                <img id="" src="AppTema/images/icon-cargando80.png" />
                            </div>
                        </div>

                        <div class="modal-footer">
                            <div class="col-md-12 text-center">
                                <button type="button" class="btn w-106 btn-gray m-r-20" id="btnCancelarEliminarModificacion" onclick="fn_cancelarEliminarModificacion();">Cancelar</button>
                                <button type="button" class="btn btn-red" id="btnAceptarEliminarModificacion" onclick="fn_eliminarRecomendacionModificacion();">Aceptar</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <%-- Panel mensaje para eliminar plan de accion --%>
    <div id="panelMensajeEliminarPlanDeAcccion" style="display: none">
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
                                <span>
                                    <label id="lblMensajeEliminarPlanDeAccion">
                                        ¿Está seguro de dar de Baja este plan de acción? 
                                        En caso afirmativo,
                                        ya no se podrá volver a consultar este plan de acción</label>
                                </span>
                            </p>
                            <div class="modal-img">
                                <img src="AppTema/images/icon-alerta80.png" />
                            </div>
                        </div>

                        <div class="modal-footer">
                            <div class="col-md-12 text-center">
                                <button type="button" class="btn w-106 btn-gray m-r-20" id="btnOpcionNoEliminarPlanAccion" onclick="fn_olcultaMensajeEliminarPlanAccion();">No</button>
                                <button type="button" class="btn btn-red" id="btnOpcionSiEliminarPlanAccion" onclick="fn_eliminaPlanDeAccion();">Sí</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
