<%@ Page Title="" Language="C#" MasterPageFile="~/MasterADH.Master" AutoEventWireup="true" CodeBehind="WfEstiloVida.aspx.cs" Inherits="ADHAdmin.WfEstiloVida" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<%@ Register Src="WfBusquedaSocio.ascx" TagName="WfBusquedaSocio" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
   <script src="AppTema/js/funcionesEstiloVida.js"></script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:HiddenField ID="hfIMC" runat="server" Value="0" />
            <asp:HiddenField ID="hfFuma" runat="server" Value="0" />
            <asp:HiddenField ID="hfEjercicio" runat="server" Value="0" />
            <asp:HiddenField ID="hfDieta" runat="server" Value="0" />
            <asp:HiddenField ID="hfMedidas" runat="server" Value="0" />
            <asp:HiddenField ID="hfSodio" runat="server" Value="0" />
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
                                <div class="modal-footer">                           
                                    <div class="centrado">
                                        <asp:Button ID="BtnCancelarMensaje" runat="server" CssClass="btn btn-gray m-r-20" Text="Cancelar" OnClick="BtnCancelarMensaje_Click"  />
                                        <asp:Button ID="BtnConfirmarMensaje" runat="server" CssClass="btn btn-red" Text="Si, seguro" OnClick="BtnConfirmarMensaje_Click" />
                                        <asp:Button ID="BtnAceptarMensaje" CssClass="btn btn-red" runat="server" Text="Aceptar" OnClick="BtnAceptarMensaje_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
    <div class="container-fluid p-0">
        <div class="d-flex flex-wrap">
            <div class="col-md-4">
                <h3>Encuesta de Hábitos de Salud - Alimentación.</h3>
            </div>
            <div class="col-md-8">
               <uc1:WfBusquedaSocio ID="WfBusquedaSocio1" runat="server" />
            </div>
                
    </div>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:Panel ID="PnlAlta" runat="server">
                <div id="DivAltaCuestionario" runat="server">
                    <asp:PlaceHolder ID="PhPreguntas" runat="server"></asp:PlaceHolder>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="1" FilterType="Custom, Numbers" ValidChars="." />
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" TargetControlID="2" FilterType="Custom, Numbers" ValidChars="." />
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="5-7" FilterType="Numbers" />
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="5-8" FilterType="Numbers" />
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" TargetControlID="12" FilterType="Custom, Numbers" ValidChars="" />
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" TargetControlID="13" FilterType="Custom, Numbers" ValidChars="" />
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" TargetControlID="14" FilterType="Custom, Numbers" ValidChars="" />
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" TargetControlID="15" FilterType="Custom, Numbers" ValidChars="." />
                </div>
                <div id="DivAltaResultados" runat="server">
                    <asp:PlaceHolder ID="PhResultados" runat="server"></asp:PlaceHolder>
                </div>
            </asp:Panel>
            <asp:Panel ID="PnlBusqueda" runat="server">
                <div class="row">
                    <div class="tabla-01">
                        <asp:GridView ID="GvEncuesta" runat="server" AutoGenerateColumns="False" AllowPaging="True" PageSize="5" OnPageIndexChanging="GvEncuesta_PageIndexChanging" OnSelectedIndexChanging="GvEncuesta_SelectedIndexChanging">
                            <Columns>
                                <asp:TemplateField HeaderText="Fecha de aplicación">
                                    <ItemTemplate>
                                        <asp:Label ID="Label3" runat="server" Text='<%# Bind("EstiloVida.FechaAplicacion") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="IMC">
                                    <ItemTemplate>
                                        <asp:Label ID="LabelIMC" runat="server" Text='<%# Bind("IMC") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Referencia de IMC">
                                    <ItemTemplate>
                                        <asp:Label ID="LabelTipoRiesgoImc" runat="server" Text='<%# Bind("TipoRiesgoImc") %>'></asp:Label>
                                        <asp:HiddenField ID="hfIdEstiloVida" runat="server" Value='<%# Bind("EstiloVida.IdEstiloDeVida") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Calificación">
                                    <ItemTemplate>
                                        <asp:Label ID="LabelCalificacion" runat="server" Text='<%# Bind("EstiloVida.Calificacion") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Tipo de riesgo">
                                    <ItemTemplate>
                                        <asp:Label ID="Label2" runat="server" Text='<%# Bind("EstiloVida.TipoRiesgoEstiloDeVidaDesc") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField ButtonType="Image" CommandName="Select" ShowHeader="True" />
                            </Columns>
                            <PagerStyle CssClass="paginadorniu" />
                        </asp:GridView>
                    </div>
                </div>
            </asp:Panel>

             <div class="">
                <asp:Panel ID="PnlBotones" runat="server">
                <div class="centrado btn-fin">
                     <asp:Button ID="BtnCancelar" runat="server" Text="Cancelar" OnClick="BtnCancelar_Click" />
                    <asp:Button ID="BtnGuardar" runat="server" Text="Guardar" OnClick="BtnGuardar_Click" UseSubmitBehavior="false" OnClientClick="this.disabled='true'" />
                  </div>
                </asp:Panel>
            </div>
        <div id="ConsultaImage" class="cargaUsuario" runat="server" visible="true">
            <img src="AppTema/images/image-colaborador-acciones.png" width="500" height="375" alt="" />
        </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    </div>
</asp:Content>
