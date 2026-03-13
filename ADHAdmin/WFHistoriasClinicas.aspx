<%@ Page Title="" Language="C#" MasterPageFile="~/MasterADH.Master" AutoEventWireup="true" CodeBehind="WFHistoriasClinicas.aspx.cs" Inherits="ADHAdmin.WFHistoriasClinicas"  Culture="es-MX" UICulture="es-MX"%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:Panel ID="PnlMensaje" runat="server" Visible="false">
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
                                <asp:Label ID="lblTextoMensaje" runat="server" Text=""></asp:Label>
                            </p>
                            <div class="modal-img">
                                <asp:Image ID="ImgNotificacion" runat="server" />
                            </div>
                        </div>
                        <div class="modal-footer btn-fin no-padding">
                            <div class="col-md-12 col-xs-12 text-center">
                                <asp:Button ID="BtnAceptarMensaje" class="btn btn-default" runat="server" Text="Aceptar" OnClick="BtnAceptarMensaje_Click" />
                            </div>
                            <div class="col-md-12 col-xs-12 text-center">
                                <asp:Button ID="BtnCancelarMensaje" runat="server" Text="Cancelar" OnClick="BtnCancelarMensaje_Click" />
                            </div>
                            <div class="col-md-12 col-xs-12 text-center">
                                <asp:Button ID="BtnConfirmarMensaje" runat="server" Text="Sí, acepto" OnClick="BtnConfirmarMensaje_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </asp:Panel>
</asp:Content>
