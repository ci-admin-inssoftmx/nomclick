<%@ Page Title="" Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterADH.Master" CodeBehind="WfIdentificacion.aspx.cs" Inherits="ADHAdmin.WfIdentificacion" Culture="es-MX" UICulture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Src="~/WfBusquedaSocio.ascx" TagPrefix="uc1" TagName="WfBusquedaSocio" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            fn_iniciaFuncionesGeneralesIdentificacion();
        });
    </script>

    <%--nombre del titulo del submodulo--%>
   <div class="d-flex flex-wrap col-12 align-items-center">
        <div class="col-md-11 text-center text-md-center text-lg-left">
            <h2 id="tituloIdentificacion"></h2>
        </div>
         <div class="col-md-1 d-flex ">
            <span class="">
                <a href="#" id="imgExcelSeguimiento" style="display: none;" onclick="exportarReporteSeguimiento(1);">
                    <i class="fa fa-file-excel-o iconboton ml-2 mb-2" style="color:#287233;" aria-hidden="true"></i>
                </a>
            </span>
            <div id="divCuestionariosPendientes" class="mt-4" style="display: none">
                <label id="lblContadorPendientes">contador</label>
                <label id="lblEnviarPendientes" class="enviarCuestionario" onclick="fn_enviarNotificacionesPendientes();">Enviar</label>
            </div>
        </div>
        <div class="col-md-12 p-0 flex-row-reverse" id="idBuscador" style="display: none;">
            <uc1:WfBusquedaSocio ID="WfBusquedaSocio1" runat="server" />
        </div>
       
    </div>
    <asp:HiddenField ID="modulo" runat="server"></asp:HiddenField>
    <asp:HiddenField ID="idUsuarioRedireccion" runat="server"></asp:HiddenField>
    <input type="hidden" id="idEnvio" name="idEnvio" value="" />
    <input type="hidden" id="estatusEnvio" name="estatusEnvio" value="" />

    <%--Modulo Indetificación--%>



    <div id="panelFiltros" style="display: block">
        <div class="col-md-12 mb-4 c-ext">
            <div class="d-flex flex-wrap">
                <div class="spaceForm col-md-3">
                    <label id="lblEmpresaFiltro"> Empresa: </label>
                    <br />
                    <select id="ddlEmpresa" onchange="identificacionOnChange.empresa();">
                        <option value="0">Seleccione</option>
                    </select>
                </div>
                <div class="spaceForm col-md-3 " id="div-subEmpresa">
                    <label id="lblSubEmpresaFiltro"> Sub-empresa: </label>
                    
                     <br />
                    <select id="ddlSubEmpresa"  onchange="identificacionOnChange.subempresa();">
                        <option value="0">Seleccione</option>
                    </select>
                </div>
                <div class="spaceForm col-md-2">
                    Centro de trabajo:
                    <select id="ddlCentroDeTrabajo" onchange="identificacionOnChange.centroDeTrabajo();">
                        <option value="0">Seleccione</option>
                    </select>
                </div>
                <div class="spaceForm col-md-2">
                    Ciclo de evaluación:
                   <input type="text" id="txtCicloEvaluacion" disabled="disabled" />
                </div>

                <div id="divTipoEnvio" class="spaceForm col-md-2 " style="display: none">
                    *Envio:
                        <br />
                    <select id="ddlTipoEnvio" class="campos_importantes" onchange="identificacionOnChange.tipoEnvio();">
                        <option value="0">Seleccione</option>
                    </select>
                </div>
                <div id="divGuiasNom035" class="spaceForm col-md-2 " style="display: none">
                    Guía:
                    <select id="ddlGuiasNom035" onchange=" fn_obtenerTrabajadoresPorTipoDeSeguimiento();">
                        <option value="0">Seleccione</option>
                    </select>
                </div>
            </div>

        </div>
        
    </div>

    <%--PANEL PARA LA PESTAÑA DE ENVIO--%>
    <div id="panelEnvio" style="display: none">
        <div class="col-md-12 c-ext">
            <%--Tabla--%>
            <div class="row">
                <div class="tabla-01 mt-4">
                    <div id="tablaOcultaEnvioCuestionario">
                        <table id="tablaEnvioCuestionario" style="width: 100%">
                            <thead>
                                <tr>
                                    <th>No. del trabajador</th>
                                    <th>Nombre del trabajador</th>
                                    <th>Área</th>
                                    <th>Todos<input type="checkbox" name="todos" id="checkBoxTodos" /></th>
                                </tr>
                            </thead>
                        </table>
                    </div>
                </div>
            </div>
            <div class="d-flex flex-wrap">
                <div class="col-md-12">
                    <div class="text-center" id="divBtnEnviar">
                        <button id="btnEnviarEvaluacion" type="button" class="btn btn-orange" onclick="fn_validaEnviarCuestionario();">Enviar</button>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <%--PANEL PARA LA PESTAÑA DE SEGUIMIENTO--%>
    <div id="panelSeguimiento" style="display: none">
        <div class="col-md-12 c-ext">
            <%--Tabla--%>
            <div class="row">
                <div class="tabla-01 mt-4">
                    <div id="tablaOcultaSeguimientoCuestionario" style="display: block">
                        <table id="tablaSeguimientoCuestionario" style="width: 100%">
                            <thead>
                                <tr>
                                    <th>No. del trabajador</th>
                                    <th>Nombre del trabajador</th>
                                    <th>Área</th>
                                    <th>Resultado</th>
                                    <th>Estatus</th>
                                    <th></th>
                                    <th></th>
                                </tr>
                            </thead>
                        </table>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <%--PANEL PARA MENSAJES DE ALERTE--%>
    <div id="divMensajeAlertaPrimeraVez" style="display: none">
        <div class="proteccion"></div>
        <div class="alert_general">
            <div class="contenido-ventana">
                <div class="" role="document">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h4 class="modal-title"></h4>
                        </div>
                        <div class="modal-body">
                            <div id="divCentrosAfectados"  style="display:none">

                                <p>Los siguientes centros de trabajo serán afectados al crear una nueva evaluación:</p>
                                <div class="scrollCtA">
                                    <br />
                                </div>
                            </div>
                            
                            <p>
                                <span>¿Estás seguro que deseas agregar una nueva evaluación?</span>
                            </p>
                            <div class="modal-img">
                                <img id="imgNotificacionSeguro" src="AppTema/images/icon-cargando80.png" />
                            </div>
                        </div>

                        <div class="modal-footer no-padding">
                            <div class="col-md-12 text-center centrado">
                                <button type="button" class="btn btn-default" onclick="cancelarEnvioPrimeraVez();">Cancelar</button>
                                <button id="btnAceptarEnvio" type="button" class="w-106 ml-5 btn btn-red" onclick="fn_enviarCuestionarioPrimeraVez();">Sí, seguro</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div id="panelSeleccionarArchivos" style="display: none;">
        <div class="d-flex flex-wrap ">
            <div class="proteccion"></div>
            <div class="col-md-8 alert_general">
                <div class="card border mb-3">

                    <div class="card-body text-primary">
                        <div class="text-center">
                            <h3 class="text-dark">Adjuntar evidencia</h3>
                            <div class="c-ext">
                                <div class="d-flex flex-wrap">
                                <div class="col-md-3"></div>
                                <div class="col-md-6">
                                    <div class="text-center">
                                        <div id="subeImgPoli">
                                            <img src="./AppTema/images/clip.svg" alt="..." />
                                            <span>Seleccionar archivo</span>
                                            <input id="btnSeleccionaArchivoSeguimiento" type="file" class=" btn btn-secondary" onchange="fn_SeleccionarArchivosIdentificacion(this);" />
                                            <label id="lblCargaArchivosMensaje" />
                                        </div>
                                    </div>
                                </div>
                                </div>
                            </div>
                            <div id="divArchivosSeleccionados">
                                    <table id="tableArchivosSeleccionados">
                                    </table>
                                </div>
                        </div>
                        <div class="col-md-12">
                            
                            <div class="modal-footer centrado">
                                <div class="col-md-12 text-center">
                                    <button id="btnCancelarArchivosSeguimiento" type="button" class="btn btn-default" onclick="fn_ocultarPanelSeleccionarArchivos();">Cancelar</button>
                                    <button id="btnGuardarArchivosSeguimiento" type="button" class="btn btn-red ml-4">Guardar</button>
                                </div>
                            </div>

                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>



    <div id="panelMensajesIndentificacion" style="display: none">
        <div class="d-flex flex-wrap ">
            <div class="proteccion"></div>
            <div class="col-md-8 alert_general">
                <div class="card border mb-3">

                    <div class="card-body text-primary">
                        <div class="modal-img">
                            <img src="AppTema/images/icon-cargando80.png" alt="..." />
                        </div>
                        <div class="col-md-12 mt-4">
                            <div class="text-center">
                                <label id="lblMensajeIndentificacion" />
                                <h4>¿Estas seguro de eliminar este archivo?</h4>
                            </div>
                            <div class="modal-footer no-padding">
                                <div class="col-md-12 text-center centrado">
                                    <button type="button" class="btn btn-default" onclick="fn_ocultaPanelMensajesIndentificacion();">Cancelar</button>
                                    <button id="btnEliminarArchivoGuardado" type="button" class="btn btn-red w-106 ml-5">Sí, seguro</button>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>





    <%--PANEL PARA LA PESTAÑA DE CUESTIONARIOS--%>

    <div id="pnlCuestionario" style="display: none">
        <div id="panelSeguimientoGuiasEmpleado" style="display: none">
            <div class="col-md-12 c-ext">
                <%--Tabla--%>
                <div class="row">
                    <div class="tabla-01 mt-4">
                        <div id="ocultaSeguimientoGuiasEmpleado" style="display: block">
                            <table id="tablaSeguimientoGuiasEmpleado" style="width: 100%">
                                <thead>
                                    <tr>
                                        <th>Folio</th>
                                        <th>Tipo de cuestionario</th>
                                        <th>Estatus</th>
                                        <th>Resultado</th>
                                        <th>Fecha de evaluación</th>
                                        <th></th>
                                        <th></th>
                                        <th></th>
                                    </tr>
                                </thead>
                            </table>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div id="pnlInfoUsuarios" class="col-md-12 c-ext" style="display: none">
            <div class="d-flex flex-wrap">
                <div style="border-right: solid rgba(134, 134, 134, 0.65) 1px;" class="col-sm-6 col-md-5 d-flex flex-wrap p-0 align-items-center">
                    <div class="col-md-2 col-12 minHeight71 avatarTrabajador">
                        <div class="circular-associate-img">
                            <img src="AppTema/imagenes/menu/img-no-user.jpg" id="imgTrabajador" />
                        </div>
                    </div>
                    <div class="col-md-10 d-flex flex-wrap">
                        <div class="col-md-6 noneQuestion minHeight71">
                            No. del trabajador:
                            <br />
                            <label id="lblNoTrabajador"></label>
                        </div>
                        <div class="col-md-6 minHeight71">
                            Nombre del trabajador:
                            <br />
                            <label id="lblNomTrabajador"></label>
                        </div>
                        <div class="col-md-12">
                            Depto./ Sección / Área:
                           <label id="lblDeptSeccArea"></label>
                        </div>

                    </div>
                </div>

                <div class="col-md-7 col-sm-6 d-flex flex-wrap p-0 pl-sm-4 align-items-sm-start align-items-center">
                    <div class="col-md-9 col-sm-12 d-flex p-0 flex-wrap">
                        <div class="col-md-4 noneQuestion minHeight71">
                            Empresa:
                            <br />
                            <label id="lblEmpresa"></label>
                        </div>
                        <div class="col-md-4 noneQuestion minHeight71" style="display: none;">
                            Sub-empresa:
                             <br />
                            <label id="lblSubEmpresa"></label>
                        </div>
                        <div class="col-md-4 noneQuestion minHeight71">
                            Centro de trabajo:
                              <br />
                            <label id="lblCentroDeTrab"></label>
                        </div>
                        <div class="col-md-12 noneQuestion minHeight71">
                            Resolución de cuestionario:
 
                            <label id="lblRC"></label>
                        </div>

                    </div>
                    <div class="col-md-3 col-sm-12">
                        <div class="col-md-12 text-center">
                            Folio:
                            <label id="lblFolio"></label>
                        </div>
                        <div class="col-md-12 text-center" id="idDescargarCuestionario" style="display: block">
                            <img src="AppTema/images/icon_descargar.png" onclick="fn_DescargarPlantillasVacias();" /><br />
                            <span>Descargar</span>
                        </div>
                    </div>



                </div>






                <div class="">
                    <div class="row">



                        <%-- <div class="col-md-3">
                                Folio:
                                <br />
                                <label id="lblFolio"></label>
                            </div>--%>
                    </div>
                    <div class="row">

                        <%--<div class="col-md-2" id="idDescargarCuestionario" style="display: block">
                                <span>
                                    <img src="AppTema/images/icon_descargar.png" onclick="fn_DescargarPlantillasVacias();" />Descargar</span>
                            </div>--%>
                    </div>
                </div>
            </div>
        </div>

        <br />
        <br />
        <div id="pnlInfoCuestionario" class="col-md-12 p-0 c-ext" style="display: none">
            <div class="d-flex flex-wrap">
                <div class="p-0 col-md-12">
                    <div class="d-flex" id="tabs">
                        <div class="p-0 col-lg-12">
                            <!-- Tabs -->
                            <nav class="d-flex align-items-end borderBottomPanel justify-content-between">
                                <div class="nav justify-content-around d-flex col-md-9" id="nav-tab" role="tablist">
                                </div>
                                <div id="pnlFolio" class="col-md-2 pt-3" style="display: none">
                                    No. del sub-folio:<label id="NolblSubFolio"></label>
                                </div>
                            </nav>
                            <div class="tab-content" id="nav-tabContent">
                            </div>
                        </div>

                    </div>
                </div>

            </div>
        </div>
    </div>

    <div id="consultaImage" class="cargaUsuario text-center" style="display: none">
        <img class="col-12" src="AppTema/images/image-colaborador-acciones.png" alt="" />
    </div>
    <%-- <div id="mensajeCuestionarioRespondido" style="display: none">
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
                                <span id="lblTextoCR">Gracias por responder el cuestionario #NombreCuestionario</span>
                            </p>
                            <div class="modal-img">
                                <img src="AppTema/images/icon-ok80.png" />
                            </div>
                        </div>
                        <div class="modal-footer">
                            <div class="col-md-12 text-center">
                                <button type="button" id="aceptar" class="btn btn-red backgroundMain" onclick="fn_ReiniciarBuscador();">Aceptar</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>--%>

    <div id="pnlDescargaPlantillasVacias" style="display: none">
        <div class="proteccion"></div>
        <div class="alert_general">
            <div class="contenido-ventana">
                <div class="" role="document">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h4 class="modal-title"></h4>
                        </div>
                        <div class="modal-body">
                            <div class="col-md-12 text-center">
                                <h5>Adjuntar evidencia</h5>
                            </div>
                            <div class="col-md-8 c-ext">
                                <div class="d-flex flex-wrap">
                                    <div class="col-md-12">
                                        <div class="row">
                                            <div class="col-md-12 text-center">
                                                <br />
                                                <h4>Ya terminaste tu cuestionario</h4>
                                                <br />
                                                <h6>¿Deseas adjuntar tú evidencia?</h6>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer">
                            <div class="col-md-12 text-center">
                                <button type="button" class="btn w-106 btn-gray m-r-20" onclick="fn_ReiniciarBuscador();">No</button>
                                <button type="button" class="btn btn-red" onclick="fn_MostrarAccionesBotonesModal();">Sí</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div id="pnlAccionesBotones" style="display: none">
        <div class="proteccion"></div>
        <div class="alert_general">
            <div class="contenido-ventana">
                <div class="" role="document">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h4 class="modal-title"></h4>
                        </div>
                        <div class="modal-body">
                            <div class="col-md-12 text-center">
                                <h5>Adjuntar evidencia</h5>
                            </div>
                            <div class="col-md-12">
                                <div class="d-flex flex-wrap">

                                     <div class="col-sm-3 col-md-5 c-ext">
                                        <div class="d-flex justify-content-center flex-wrap">
                                            <img class="col-8 d-block mb-3 iconModal" src="AppTema/images/icono_descarga.svg" />
                                            <button type="button" class="btn btn-red" onclick="fn_DescargarGuiaContestada();">Descargar archivo</button>


                                        </div>
                                    </div>
                                    <div class="col-sm-3 col-md-5 c-ext">
                                        <div class="d-flex justify-content-center flex-wrap">
                                           <img class="col-8 d-block mb-3 iconModal" src="AppTema/images/clip.svg" />
                                            <button type="button" class="btn btn-red" onclick="fn_AdjuntarGuiaFirmada();">Seleccionar archivo</button>

                                        </div>
                                    </div>

                                </div>
                            </div>
                        </div>
                        <div class="modal-footer">
                            <div class="col-md-12 p-0 text-center mt-4">
                                <button type="button" class="btn w-106 btn-gray m-r-20" onclick="fn_ReiniciarBuscador();">Cancelar</button>
                                <button type="button" class="btn btn-red" onclick="">Guardar</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="col-md-12 col-xs-12 mb-5" id="camposObligatoriosIdentificacion" style="display: none">
            <div class="obligatorios">
                <div></div>
                * Campos obligatorios
            </div>
        </div> <br />
</asp:Content>
