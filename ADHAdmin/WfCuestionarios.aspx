<%@ Page Title="" Language="C#" MasterPageFile="~/MasterADH.Master" AutoEventWireup="true" CodeBehind="WfCuestionarios.aspx.cs" Inherits="ADHAdmin.WfCuestionarios" Culture="es-MX" UICulture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Src="~/WfBusquedaSocio.ascx" TagPrefix="uc1" TagName="WfBusquedaSocio" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            fn_Iniciar();
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="d-flex flex-wrap col-12 align-items-center">
        <div class="col-md-12 text-center text-md-center text-lg-left col-lg-4 col-xl-5">
            <h3>Mediciones</h3>
        </div>
        <div class="col-md-12 col-lg-8 col-xl-7 p-0">
            <uc1:WfBusquedaSocio ID="WfBusquedaSocio1" runat="server" />
        </div>
    </div>
    <asp:HiddenField ID="modulo" runat="server" Value="0"></asp:HiddenField>
    <input type="hidden" id="idEnvio" name="idEnvio" value="" />
    <input type="hidden" id="estatusEnvio" name="estatusEnvio" value="" />
    <%--Modulo de alta de centros de trabajo--%>
    <div id="pnlCuestionario" style="display: none">
        <div id="pnlInfoUsuarios" class="col-md-12 c-ext">
            <div class="d-flex flex-wrap">
                <div class="row">
                    <div class="col-md-1">
                        <div class="row">
                            <div class="col-md-12 circular-associate-img">
                                <img src="AppTema/imagenes/menu/img-no-user.jpg" id="imgTrabajador" />
                            </div>
                        </div>
                    </div>
                    <div class="col-md-5">
                        <div class="row">
                            <div class="col-md-6">
                                No. del trabajador:
                                <br />
                                <label id="lblNoTrabajador"></label>
                            </div>
                            <div class="col-md-6">
                                Nombre del trabajador:
                                <br />
                                <label id="lblNomTrabajador"></label>
                            </div>
                            <div class="col-md-6">
                                Depto./ Sección / Área:
                                <br />
                                <label id="lblDeptSeccArea"></label>
                            </div>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="row">
                            <div class="col-md-3">
                                Empresa:
                                <br />
                                <label id="lblEmpresa"></label>
                            </div>
                            <div class="col-md-3">
                                Sub-empresa:
                                <br />
                                <label id="lblSubEmpresa"></label>
                            </div>
                            <div class="col-md-3">
                                Centro de trabajo:
                                <br />
                                <label id="lblCentroDeTrab"></label>
                            </div>
                            <div class="col-md-3">
                                Folio:
                                <br />
                                <label id="lblFolio"></label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-10">
                                Resolución de cuestionario:
                                <br />
                                <label id="lblRC"></label>
                            </div>
                            <div class="col-md-2">
                               <span><img src="AppTema/images/icon_descargar.png" id="idDescargarCuestionario" onclick=""/></span>
                            </div>

                        </div>
                    </div>
                </div>
            </div>
        </div>
        <br />
        <br />
        <div id="pnlInfoCuestionario" class="col-md-12 c-ext">
            <div class="d-flex flex-wrap">
                <div class="col-md-12">
                    <div class="row" id="tabs">
                        <div class="p-0 col-3 col-lg-12">
                            <!-- Tabs -->
                            <nav>
                                <div class="nav nav-tabs" id="nav-tab" role="tablist">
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
    <div id="consultaImage" class="cargaUsuario" style="display: none">
        <img src="AppTema/images/image-colaborador-acciones.png" width="500" height="375" alt="" />
    </div>
    <div id="mensajeCuestionarioRespondido" style="display: none">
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
    </div>
</asp:Content>
