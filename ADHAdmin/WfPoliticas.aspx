<%@ Page Title="" Language="C#" MasterPageFile="~/MasterADH.Master" AutoEventWireup="true" CodeBehind="WfPoliticas.aspx.cs" Inherits="ADHAdmin.WfPoliticas" Culture="es-MX" UICulture="es-Mx" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            cargarFuncionesPoliticas();
        });
    </script>

    <asp:HiddenField ID="modulo" runat="server" Value="0" />
    <asp:HiddenField ID="rolAcceso" runat="server" Value="0"></asp:HiddenField>
    <input type="hidden" id="idEmpresaAnterior" value="0" />
    <input type="hidden" id="idCentroDeTrabajoAnterior" value="0" />
    <input type="hidden" id="idDoComp" value="0" />

    <%--Titulo de Modulo--%>
    <div class="col-md-12">
        <h2>Políticas</h2>
    </div>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div class="col-md-12 c-ext">
                <div id="pnlFiltros">
                    <div class="d-flex flex-wrap">
                        <div class="spaceForm col-md-4 col-lg-4 col-xl-4 col-xs-12">
                            *Empresa:
                <br />
                            <select id="ddlEmpresa" class="campos_importantes" onchange="politicasOnChange.empresa();">
                                <option value="0">Seleccione</option>
                            </select>
                        </div>
                        <div class="spaceForm col-md-4 col-lg-4 col-xl-4 col-xs-12" id="div-subEmpresa">
                            Sub-empresa:
                <br />
                            <select id="ddlSubEmpresa" onchange="politicasOnChange.subempresa();">
                                <option value="0">Seleccione</option>
                            </select>
                        </div>
                        <div class="spaceForm col-md-4 col-lg-4 col-xl-4 col-xs-12">
                            Centro de trabajo:
                <br />
                            <select id="ddlCentroDeTrabajo" onchange="politicasOnChange.centroDeTrabajo();">
                                <option value="0">Seleccione</option>
                            </select>
                        </div>
                    </div>
                </div>
                <div id="pnlAltaPolitica" style="display: none">
                    <div class="d-flex flex-wrap ">
                        <div class="spaceForm col-md-3 col-lg-3 col-xl-3 col-xs-12">
                            *Tipo de comunicado:
                <br />
                            <select id="ddlTipoComunicado" class="campos_importantes" onchange="politicasOnChange.tipoComunicado();">
                                <option value="0">Seleccione</option>
                            </select>
                        </div>
                        <div class="spaceForm col-md-3 col-lg-3 col-xl-3 col-xs-12">
                            *Estatus:
                <br />
                            <select id="ddlEstatusProceso" class="campos_importantes" onchange="">
                                <option value="0">Seleccione</option>
                            </select>
                        </div>
                    </div>
                    <div class="d-flex flex-wrap ">
                        <div class="spaceForm col-md-4 col-12">
                            *Nombre del documento:
                       <br />
                            <input type="text" id="txtNombrePolitica" class="campos_importantes" onkeyup="this.value = soloLetrasNumerosEspaciosGionesAmpersonComasVirgulilla(this.value);" maxlength="50" />
                        </div>
                        <div class="spaceForm col-md-3 col-12">
                            *Fecha de vigor:
            <br />
                            <div class="input-append" id='dateTimePickerFechaVigorPoliticas'>
                                <input id="txtFechaVigorPolitica" maxlength="16" class="form-control campos_importantes" onkeyup="this.value = soloNumerosDiagonales(this.value);" placeholder="dd/mm/aaaa" />
                                <span class='add-on'>
                                    <i id="calendarioFechaVigorPoliticas" data-date-icon='fa fa-calendar' data-time-icon='fa fa-clock-o fa-clock'></i>
                                </span>
                            </div>
                        </div>
                        <div class="spaceForm col-md-3 col-12">
                            *Fecha de vigencia:
            <br />
                            <div class="input-append" id='dateTimePickerFechaVigenciaPoliticas'>
                                <input id="txtFechaVigenciaPolitica" maxlength="16" class="form-control campos_importantes" onkeyup="this.value = soloNumerosDiagonales(this.value);" placeholder="dd/mm/aaaa" />
                                <span class='add-on'>
                                    <i id="calendarioFechaVigenciaPoliticas" data-date-icon='fa fa-calendar' data-time-icon='fa fa-clock-o fa-clock'></i>
                                </span>
                            </div>
                        </div>
                        <div class="d-flex align-items-center col-md-2">
                            <div class="form-check">
                                <label class="form-check-label">
                                    <input type="checkbox" id="checkBoxObligatorio" />Obligatorio
                                </label>
                            </div>
                        </div>
                    </div>
                    <div id="pnlInfoAdicionalMod" style="display: none">
                        <div class="d-flex flex-wrap">
                            <div class="col-md-2 col-12">
                                Estatus lógico:
                           <br />
                                <select id="ddlEstatusPolitica">
                                    <option value="1">Activo</option>
                                    <option value="0">Inactivo</option>
                                </select>
                            </div>

                            <div class="col-md-2 col-12">
                                Archivo actual:
                           <br />
                                <img src="AppTema/imagenes/icon-consulta.png" onclick="consultaPDFActual();" style="cursor: pointer" />
                            </div>
                        </div>
                    </div>
                    <div class="d-flex flex-wrap">
                        <div class="spaceForm col-md-3 c-ext mt-2 divAdjuntarDescargarDoc campos_importantes" id="pnlAdjuntarArchivo">
                            <div class="text-center mb-2">
                                <div class="adjuntarDescargarDoc">
                                    <img src="AppTema/images/clip.svg" />
                                    <button type="button" class="btn btn-red m-2" onclick="controlarCargaDeArchivos(1);">Adjuntar archivo</button>
                                    <input id="btnSeleccionaPolitica" type="file" class=" btn btn-secondary" style="display: none;" />
                                    <label id="lblPolitica" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <%--                    <div class="d-flex flex-wrap">
                        <div class="col-md-2"></div>
                        <div class="col-md-8">
                            <div class="card border mb-3">
                                <div class="card-body text-primary">
                                    <div class="text-center">
                                        <img src="AppTema/images/clip.svg" class="subir mb-2" alt="..." />
                                    </div>
                                    <div class="col-md-12 mt-4">
                                        <div class="text-center d-flex flex-column align-items-center">
                                            <label id="lblPolitica" class="btn btn-red">Seleccionar archivo</label>
                                            <input id="btnSeleccionaPolitica" type="file" accept="application/pdf" class="inputPoliticas btn btn-secondary" onchange="cargaPDFPoliticas(this, 'lblPolitica');" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>--%>
                </div>

                <div id="pnlBajaPolitica" style="display: none">
                    <div class="d-flex flex-wrap">
                        <div class="col-md-12 no-padding">
                            <div class="tabla-01">
                                <br />
                                <div class="aaa">
                                    <br />

                                    <table id="tablaBajaPoliticas" style="width: 100%">
                                        <thead>
                                            <tr>
                                                <th>Lectura de documento</th>
                                                <th>Documento</th>
                                                <th>Tipo de comunicado</th>
                                                <th>Fecha de publicación</th>
                                                <th>Vigencia</th>
                                                <th>Estatus</th>
                                                <th></th>
                                            </tr>
                                        </thead>
                                    </table>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <div id="pnlConsultaPoliticaTabla" style="display: none">
                    <div class="d-flex flex-wrap">
                        <div class="col-md-12 no-padding">
                            <div class="tabla-01">
                                <br />
                                <br />
                                <table id="tablaConsultaPoliticas" style="width: 100%">
                                    <thead>
                                        <tr>
                                            <th>Lectura de documento</th>
                                            <th>Documento</th>
                                            <th>Fecha de publicación</th>
                                            <th>Vigencia</th>
                                            <th>Estatus</th>
                                            <th>Aprobación</th>
                                            <th></th>
                                            <th></th>
                                        </tr>
                                    </thead>
                                </table>
                            </div>
                        </div>
                    </div>
                </div>

                <div id="pnlModificacionPoliticaTabla" style="display: none">
                    <div class="d-flex flex-wrap">
                        <div class="col-md-12 no-padding">
                            <div class="tabla-01">
                                <br />
                                <br />
                                <table id="tablaModificacionPoliticas" style="width: 100%">
                                    <thead>
                                        <tr>
                                            <th>Lectura de documento</th>
                                            <th>Documento</th>
                                            <th>Fecha de publicación</th>
                                            <th>Vigencia</th>
                                            <th>Estatus</th>
                                            <th>Aprobación</th>
                                            <th>Estatus lógico</th>
                                            <th></th>
                                        </tr>
                                    </thead>
                                </table>
                            </div>
                        </div>
                    </div>
                </div>

            </div>
            <br />

            <div id="camposObligatoriosPoliticas" class="col-md-12 col-xs-12" style="display: none;">
                <div class="campos-obligatorios">
                    <div></div>
                    * Campos obligatorios 
                </div>
            </div>
            <div id="pnlBtnGuardar" style="display: none">
                <div class="d-flex flex-wrap btn-fin">
                    <div class="col-md-12">
                        <div class="centrado mb-5">
                            <button type="button" class="btn-fin" onclick="limpiarFormularioPoliticas();">Cancelar</button>
                            <button id="btnGuardarPolitica" type="button" class="btn-fin" onclick="guardarPolitica();">Guardar</button>
                        </div>
                    </div>
                </div>
            </div>

            <div class="row col-12 btn-fin" id="pnlBotonesMod" style="display: none">
                <div class="col-md-12 text-center">
                    <div class="centrado mb-5">
                        <button id="btnModificaRegresarPolitica" type="button" class="btn-fin" onclick="regresarModificacion()">Cancelar</button>
                        <button id="btnModificaPolitica" type="button" class="btn-fin" onclick="validaFormularioModificaPolitica()">Guardar</button>
                    </div>
                </div>
            </div>


            <%-- Muestra tipo de comunicado--%>
            <div id="pdfConsultaComunicado" style="display: none">
                <div class="proteccion"></div>
                <div class="modalPrevenir">
                    <div class="modalPrevenirContainer">
                        <div class="modalPoliticas">
                            <h2><span id="lblNombreDocumento"></span></h2>
                            <div id="divEmbedContent" style="width: 100%; height: 80%;"></div>
                            <div style="padding: 10px 20%" class="d-flex justify-content-center justify-content-around">
                                <button type="button" class="btn btn-red" onclick="ocultaComunicado();">Aceptar</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <%--  Mensajes de seguro eliminar politica --%>
            <div id="mensajeBorrarPolitica" style="display: none">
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
                                        <span>¿Estás seguro que deseas eliminar esta política?</span>
                                    </p>
                                    <div class="modal-img">
                                        <img id="imgNotificacionSeguro" src="AppTema/images/icon-cargando80.png" />
                                    </div>
                                </div>

                                <div class="modal-footer">
                                    <div class="col-md-12 text-center centrado">
                                        <button type="button" class="btn w-106 btn-gray m-r-20" onclick="cancelarBorradoPolitica();">Cancelar</button>
                                        <button type="button" class="btn btn-red w-106 ml-5" onclick="borrarPolitica();">Sí, seguro</button>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <%--  Mensajes de seguro modificar politica --%>
            <div id="mensajeModificarPolitica" style="display: none">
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
                                        <span>¿Estás seguro que deseas modificar esta política?</span>
                                    </p>
                                    <div class="modal-img">
                                        <img src="AppTema/images/icon-cargando80.png" />
                                    </div>
                                </div>

                                <div class="modal-footer">
                                    <div class="col-md-12 text-center centrado">
                                        <button type="button" class="btn w-106 btn-gray m-r-20" onclick="cancelarModificarPolitica();">Cancelar</button>
                                        <button type="button" class="btn btn-red w-106 ml-5" onclick="modificarPolitica();">Sí, seguro</button>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <%--Muestra texto de campos obligatorios--%>
        </ContentTemplate>
    </asp:UpdatePanel>


</asp:Content>
