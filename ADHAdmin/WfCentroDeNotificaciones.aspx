<%@ Page Language="C#" MasterPageFile="~/MasterADH.Master" AutoEventWireup="true" CodeBehind="WfCentroDeNotificaciones.aspx.cs" Inherits="ADHAdmin.WfCentroDeNotificaciones" Culture="es-MX" UICulture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script type="text/javascript">
        $(document).ready(function () {
            validacionesInicialesNotificacion();
        });
    </script>
    <div class="col-md-12">
        <h2 class="tituloPrincipal">Notificaciones</h2>
    </div>
    <asp:HiddenField ID="modulo" runat="server" Value="0"></asp:HiddenField>
    <asp:HiddenField ID="rolAcceso" runat="server" Value="0"></asp:HiddenField>


    <div class="col-md-12 c-ext mb-5">
        <div class="row">
            <div class="tabla-01 mb-1">
                <div id="ocultaTablaNotificacionPatron" style="display: none">
                    <table id="tablaNotificacionesPatron" style="width: 100%">
                        <thead>
                            <tr>
                                <th>Fecha</th>
                                <th>Tipo notificación</th>
                                <th>Notificación</th>
                                <th>Empresa</th>
                                <th>Sub-empresa</th>
                                <th>Centro de trabajo</th>
                                <th>Estatus</th>
                                <th>Aprobación</th>
                                <th></th>
                            </tr>
                        </thead>
                    </table>
                </div>
                <div id="ocultaTablaNotificacionTrabajador" style="display: none">
                    <table id="tablaNotificacionesTrabajador" style="width: 100%">
                        <thead>
                            <tr>
                                <th>Fecha</th>
                                <th>Tipo notificación</th>
                                <th>Notificación</th>
                                <th>Estatus</th>
                                <th>Aprobación</th>
                                <th></th>
                            </tr>
                        </thead>
                    </table>
                </div>
            </div>
        </div>
    </div>

    <%-- Muestra tipo de comunicado--%>
    <div id="pdfConsultaComunicadoNotificacion" style="display: none">
        <div class="proteccion"></div>
        <div class="modalPrevenir">
            <div class="modalPrevenirContainer">
                <div class="modalPoliticas">
                    <h2><span id="lblNombreDocumentoNotificacion"></span></h2>
                    <div id="divEmbedContent" style="width: 100%; height: 80%;"></div>
                    <div style="padding: 10px 20%" class="d-flex justify-content-center justify-content-around">
                        <button type="button" class="btn btn-red" onclick="ocultaComunicadoNotificacionPolitica();">Aceptar</button>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
