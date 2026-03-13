<%@ Page Title="" Language="C#" MasterPageFile="~/MasterADH.Master" AutoEventWireup="true" CodeBehind="WfEscalaEstres.aspx.cs" Inherits="ADHAdmin.WfEscalaEstres" %>

<%@ Register Src="WfBusquedaSocio.ascx" TagName="WfBusquedaSocio" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">

        function CalcularResultado(id) {
            var idPregunta = id.value.split("-")[0];
            var idRespuesta = id.value.split("-")[1];
            var valorRespuesta = id.value.split("-")[2];

            if (parseInt(idPregunta) == 1) {
                document.getElementById('ContentPlaceHolder1_hfPregunta1').value = valorRespuesta;
            }
            if (parseInt(idPregunta) == 2) {
                document.getElementById('ContentPlaceHolder1_hfPregunta2').value = valorRespuesta;
            }
            if (parseInt(idPregunta) == 3) {
                document.getElementById('ContentPlaceHolder1_hfPregunta3').value = valorRespuesta;
            }
            if (parseInt(idPregunta) == 4) {
                document.getElementById('ContentPlaceHolder1_hfPregunta4').value = valorRespuesta;
            }
            if (parseInt(idPregunta) == 5) {
                document.getElementById('ContentPlaceHolder1_hfPregunta5').value = valorRespuesta;
            }
            if (parseInt(idPregunta) == 6) {
                document.getElementById('ContentPlaceHolder1_hfPregunta6').value = valorRespuesta;
            }
            if (parseInt(idPregunta) == 7) {
                document.getElementById('ContentPlaceHolder1_hfPregunta7').value = valorRespuesta;
            }
            if (parseInt(idPregunta) == 8) {
                document.getElementById('ContentPlaceHolder1_hfPregunta8').value = valorRespuesta;
            }
            if (parseInt(idPregunta) == 9) {
                document.getElementById('ContentPlaceHolder1_hfPregunta9').value = valorRespuesta;
            }
            if (parseInt(idPregunta) == 10) {
                document.getElementById('ContentPlaceHolder1_hfPregunta10').value = valorRespuesta;
            }

            var pregunta1 = document.getElementById('ContentPlaceHolder1_hfPregunta1').value;
            var pregunta2 = document.getElementById('ContentPlaceHolder1_hfPregunta2').value;
            var pregunta3 = document.getElementById('ContentPlaceHolder1_hfPregunta3').value;
            var pregunta4 = document.getElementById('ContentPlaceHolder1_hfPregunta4').value;
            var pregunta5 = document.getElementById('ContentPlaceHolder1_hfPregunta5').value;
            var pregunta6 = document.getElementById('ContentPlaceHolder1_hfPregunta6').value;
            var pregunta7 = document.getElementById('ContentPlaceHolder1_hfPregunta7').value;
            var pregunta8 = document.getElementById('ContentPlaceHolder1_hfPregunta8').value;
            var pregunta9 = document.getElementById('ContentPlaceHolder1_hfPregunta9').value;
            var pregunta10 = document.getElementById('ContentPlaceHolder1_hfPregunta10').value;

            var total = parseInt(pregunta1) + parseInt(pregunta2) + parseInt(pregunta3) + parseInt(pregunta4) + parseInt(pregunta5) + parseInt(pregunta6) + parseInt(pregunta7) + parseInt(pregunta8) + parseInt(pregunta9) + parseInt(pregunta10);
            document.getElementById('ContentPlaceHolder1_hfTotal').value = total;
            document.getElementById('ContentPlaceHolder1_lblResultado').innerHTML = total;
            if (parseInt(total) >= 0 && parseInt(total) <= 13) {
                document.getElementById('DivResultado').className = 'bajo';
                document.getElementById('DivResultado').innerHTML = 'Bajo estrés';
            }
            if (parseInt(total) >= 14 && parseInt(total) <= 26) {
                document.getElementById('DivResultado').className = 'intermedio';
                document.getElementById('DivResultado').innerHTML = 'Moderado estrés';
            }
            if (parseInt(total) >= 27 && parseInt(total) <= 40) {
                document.getElementById('DivResultado').className = 'alta';
                document.getElementById('DivResultado').innerHTML = 'Alto estrés';
            }
        }


    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:HiddenField ID="hfPregunta1" runat="server" Value="0" />
            <asp:HiddenField ID="hfPregunta2" runat="server" Value="0" />
            <asp:HiddenField ID="hfPregunta3" runat="server" Value="0" />
            <asp:HiddenField ID="hfPregunta4" runat="server" Value="0" />
            <asp:HiddenField ID="hfPregunta5" runat="server" Value="0" />
            <asp:HiddenField ID="hfPregunta6" runat="server" Value="0" />
            <asp:HiddenField ID="hfPregunta7" runat="server" Value="0" />
            <asp:HiddenField ID="hfPregunta8" runat="server" Value="0" />
            <asp:HiddenField ID="hfPregunta9" runat="server" Value="0" />
            <asp:HiddenField ID="hfPregunta10" runat="server" Value="0" />
            <asp:HiddenField ID="hfTotal" runat="server" Value="0" />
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

                                    <div class="col-md-12 text-center">
                                        <asp:Button ID="BtnCancelarMensaje" runat="server" Text="Cancelar" OnClick="BtnCancelarMensaje_Click" CssClass="btn btn-gray m-r-20" />
                                        <asp:Button ID="BtnConfirmarMensaje" runat="server" Text="Si, seguro" OnClick="BtnConfirmarMensaje_Click" CssClass="m-l btn btn-red" />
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
                <h3 class="titulo-encuestaes">Encuesta para Determinar Grado y Sobrecarga de Estrés</h3>
            </div>
            <div class="col-md-8">
                <uc1:WfBusquedaSocio ID="WfBusquedaSocio1" runat="server" />
            </div>
            <div class="col-md-2"></div>
        </div>
    </div>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:Panel ID="PnlAlta" runat="server">
                <asp:PlaceHolder ID="PhPreguntas" runat="server"></asp:PlaceHolder>
            </asp:Panel>
            <asp:Panel ID="PnlBusqueda" runat="server">
                <div class="row">
                    <div class="tabla-01">
                        <asp:GridView ID="GvEncuesta" runat="server" AutoGenerateColumns="False" AllowPaging="True" PageSize="5" OnPageIndexChanging="GvEncuesta_PageIndexChanging" OnSelectedIndexChanging="GvEncuesta_SelectedIndexChanging">
                            <Columns>
                                <asp:TemplateField HeaderText="Fecha de aplicación">
                                    <ItemTemplate>
                                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("FechaAplicacion") %>'></asp:Label>
                                        <asp:HiddenField ID="hfIdEscalaEstres" runat="server" Value='<%# Bind("IdEscalaEstres") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Nivel de estrés">
                                    <ItemTemplate>
                                        <asp:Label ID="Label4" runat="server" Text='<%# Bind("DescripcionPuntuacion") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Médico">
                                    <ItemTemplate>
                                        <asp:Label ID="Label5" runat="server" Text='<%# Bind("Medico.NombreCompleto") %>'></asp:Label>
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
                <asp:Panel ID="PnlBotones" runat="server" CssClass="">
                <div class="centrado btn-fin">
                    <asp:Button ID="BtnCancelar" runat="server" OnClick="BtnCancelar_Click" Text="Cancelar" />
                    <asp:Button ID="BtnGuardar" runat="server" OnClick="BtnGuardar_Click" OnClientClick="this.disabled='true'" Text="Guardar" UseSubmitBehavior="false" />
                </div>
                </asp:Panel>
            </div>
            <div id="ConsultaImage" class="cargaUsuario" runat="server" visible="true">
                <img src="AppTema/images/image-colaborador-acciones.png" width="500" height="375" alt="" />
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>


