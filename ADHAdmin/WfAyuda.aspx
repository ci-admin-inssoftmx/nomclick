<%@ Page Language="C#" MasterPageFile="~/MasterADH.Master" AutoEventWireup="true" CodeBehind="WfAyuda.aspx.cs" Inherits="ADHAdmin.WfAyuda" Culture="es-MX" UICulture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            fn_iniciaFuncionesGeneralesAyuda();
        });
    </script>
    <%--nombre del titulo del submodulo--%>
    <div class="d-flex flex-wrap col-12 align-items-center">
        <div class="col-md-12 text-center text-md-center text-lg-left col-lg-4 col-xl-5">
            <h2 id="tituloIdentificacion">Asistencia</h2>
        </div>
    </div>
    <asp:HiddenField ID="modulo" runat="server" Value="0"></asp:HiddenField>

    <%--PANEL PARA LA PESTAÑA DE PREGUNTAS FRECUENTES--%>
    <div id="panelPreguntasFrecuentes" style="display: none">
        <div class="col-md-12 c-ext">
            <%--Tabla--%>
            <div class="row">
                <div class="tabla-01 mt-4">
                    <div id="tablaOcultaPreguntasFrecuentes" style="display: block">
                        <table id="tablaPreguntasFrecuentes" style="width: 100%">
                            <thead>
                                <tr>
                                    <%--<th></th>
                                    <th>idPregunta</th>--%>
                                    <th>Preguntas frecuentes</th>
                                    <%--<th>respuestas</th>--%>
                                </tr>
                            </thead>
                        </table>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <%--PANEL PARA LA PESTAÑA DE NOM-035--%>
    <div id="panelVideosNom035" style="display: none">
        <div class="col-md-12 c-ext">
            <%--Tabla--%>
            <div class="row">
                <div class="tabla-01 mt-4">
                    <div id="tablaOcultaVideosNom035" style="display: block">
                        <table id="tablaVideosNom035" style="width: 80%">
                            <thead>
                                <tr>
                                    <th>Tema</th>
                                    <th>Video tutorial</th>
                                </tr>
                            </thead>
                        </table>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <%--PANEL PARA LA PESTAÑA DE PREGUNTAS FRECUENTES--%>
    <div id="panelHerramientas" style="display: none">
        <div class="col-md-12 c-ext">
            <%--Tabla--%>
            <div class="row">
                <div class="tabla-01 mt-4 ">
                    <div id="tablaOcultaHerramientas" style="display: block">
                        <table id="tablaHerramientas" style="width: 100%">
                            <thead>
                                <tr>
                                    <th>Módulo</th>
                                    <th>Sub-módulo</th>
                                    <th id="td-opcion">Opción</th>
                                    <th>Video tutorial</th>
                                    <th>Manual usuario</th>
                                </tr>
                            </thead>
                        </table>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div id="panelVisualizadorDeVideos" style="display: none">
        <div class="proteccion"></div>
        <div class="modalPrevenir">
            <div class="modalPrevenirContainer">
                <div class="" role="document">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h4 class="modal-title"></h4>
                        </div>
                        <div class="modal-body">
                            <div class="col-md-12 text-center">
                            </div>
                            <div class="col-md-12 c-ext">
                                <div class="d-flex flex-wrap">
                                    <div class="embed-responsive embed-responsive-16by9 z-depth-1-half">
                                        <iframe class="embed-responsive-item" id="video" allow=autoplay></iframe>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer m-0">

                            <div class="col-md-12 text-center">
                                <div class="col-md-12 text-center">
                                    <label id="mensajeVideo"></label>
                                </div>
                                <button type="button" class="btn mb-5 btn-gray" onclick="fn_CerrarModalVideo();">Cerrar</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
