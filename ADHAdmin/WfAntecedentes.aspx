<%@ Page Title="" Language="C#" MasterPageFile="~/MasterADH.Master" AutoEventWireup="true" CodeBehind="WfAntecedentes.aspx.cs" Inherits="ADHAdmin.WfAntecedentes" Culture="es-MX" UICulture="es-MX" %>

<%@ Register Src="WfBusquedaSocio.ascx" TagName="WfBusquedaSocio" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">       
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:Panel runat="server" ID="pnlMensaje" Visible="false">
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

                            <div class="col-md-12">
                                <asp:Button ID="BtnCancelarMensaje" runat="server" Text="Cancelar" OnClick="BtnCancelarMensaje_Click" />
                                <asp:Button ID="BtnConfirmarMensaje" runat="server" Text="Sí, seguro" OnClick="BtnConfirmarMensaje_Click" />
                                <asp:Button ID="BtnAceptarMensaje" CssClass="btn btn-red " runat="server" Text="Aceptar" OnClick="BtnAceptarMensaje_Click" />

                            </div>
                        </div>
                    </div>
                </div>
            </div>

        </div>
    </asp:Panel>

    <%--  <asp:UpdatePanel runat="server">
        <ContentTemplate>--%>
    <div class="antecedentes">
        <div class="d-flex flex-wrap col-12 align-items-center">
            <div class="col-md-12 text-center text-md-center text-lg-left col-lg-4 col-xl-5">
                <h2>Antecedentes</h2>
            </div>
            <div class="col-md-12 col-lg-8 col-xl-7 p-0">
              <uc1:WfBusquedaSocio ID="WfBusquedaSocio1" runat="server" />
            </div>
        </div>
    </div>

    <div id="ConsultaImage" class="cargaUsuario" runat="server" visible="true">
            <img src="AppTema/images/image-colaborador-acciones.png" width="500" height="375" alt="" />
        </div>

    <asp:Panel runat="server" ID="PnlAlta" Visible="true">
        <div class="col-md-12">

            <fieldset class="contorno_formulario">
                <h4>Antecedentes Familiares</h4>
                <div class="table-responsive">
                    <asp:PlaceHolder ID="PhHistoriaFamiliar" runat="server"></asp:PlaceHolder>
                </div>

            </fieldset>

        </div>
        <div class="col-md-12 ">
            <br />
            <fieldset class="contorno_formulario">
                <h4>Antecedentes Personales</h4>

                <div class="row">
                    <div class="col-md-6">

                        <div class="table-responsive">
                            <table class="table table-striped jambo_table1 bulk_action">

                                <thead>
                                    <tr>
                                        <th></th>
                                        <th class="column-title">Sí</th>
                                        <th scope="col">Comentarios</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblDiabetes" runat="server" />
                                        </td>
                                        <td>
                                            <asp:CheckBox CssClass="fat" runat="server" ID="cbDiabetes" />
                                        </td>
                                        <td>
                                            <asp:TextBox runat="server" class="form-control_text form-control" ID="txtDiabetesCometarios" TextMode="MultiLine" onkeydown="return (event.keyCode!=13);" onkeypress="maxMultiLineLength(this,500);" onChange="maxMultiLineLength(this,500);" onKeyUp="maxMultiLineLength(this,500);" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblCardiovasculares" runat="server" />
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="cbCardiovascular" CssClass="flat" runat="server" />
                                        </td>
                                        <td>
                                            <asp:TextBox runat="server" class="form-control_text form-control" ID="txtCardiovascularComentarios" TextMode="MultiLine" onkeydown="return (event.keyCode!=13);" onkeypress="maxMultiLineLength(this,1000);" onChange="maxMultiLineLength(this,1000);" onKeyUp="maxMultiLineLength(this,1000);" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblRenales" runat="server" />

                                        </td>
                                        <td>
                                            <asp:CheckBox ID="cbRenales" CssClass="flat" runat="server" />
                                        </td>
                                        <td>
                                            <asp:TextBox runat="server" class="form-control_text form-control" ID="txtRenalesComentario" TextMode="MultiLine" onkeydown="return (event.keyCode!=13);" onkeypress="maxMultiLineLength(this,1000);" onChange="maxMultiLineLength(this,1000);" onKeyUp="maxMultiLineLength(this,1000);" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblNeurologicos" runat="server" />

                                        </td>
                                        <td>
                                            <asp:CheckBox ID="cbNeurologicos" runat="server" />
                                        </td>
                                        <td>
                                            <asp:TextBox runat="server" class="form-control_text form-control" ID="txtNeurologicasComentarios" TextMode="MultiLine" onkeydown="return (event.keyCode!=13);" onkeypress="maxMultiLineLength(this,1000);" onChange="maxMultiLineLength(this,1000);" onKeyUp="maxMultiLineLength(this,1000);" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblOncologicos" runat="server" />

                                        </td>
                                        <td>
                                            <asp:CheckBox ID="cbOncologicos" runat="server" />
                                        </td>
                                        <td>
                                            <asp:TextBox runat="server" class="form-control_text form-control" MaxLength="1000" ID="txtOncologicosCometarios" TextMode="MultiLine" onkeydown="return (event.keyCode!=13);" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblRespiratorios" runat="server" />

                                        </td>
                                        <td>
                                            <asp:CheckBox ID="cbRespiratorios" runat="server" />
                                        </td>
                                        <td>
                                            <asp:TextBox runat="server" class="form-control_text form-control" ID="txtRespiratoriosComtearios" TextMode="MultiLine" onkeydown="return (event.keyCode!=13);" onkeypress="maxMultiLineLength(this,1000);" onChange="maxMultiLineLength(this,1000);" onKeyUp="maxMultiLineLength(this,1000);" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblHipertensos" runat="server" />
                                        </td>
                                        <td>
                                            <asp:CheckBox CssClass="fat" runat="server" ID="chbHipertensos" />
                                        </td>
                                        <td>
                                            <asp:TextBox runat="server" class="form-control_text form-control" ID="txtHipertensos" TextMode="MultiLine" onkeydown="return (event.keyCode!=13);" onkeypress="maxMultiLineLength(this,1000);" onChange="maxMultiLineLength(this,1000);" onKeyUp="maxMultiLineLength(this,1000);" />
                                        </td>
                                    </tr>
                                </tbody>



                            </table>
                        </div>

                    </div>

                    <div class="col-md-6">
                        <div class="table-responsive">
                            <table class="table table-striped jambo_table1 bulk_action">

                                <thead>
                                    <tr>
                                        <th></th>
                                        <th class="column-title">Sí</th>
                                        <th scope="col">Comentarios</th>
                                    </tr>
                                </thead>
                                <tbody>

                                    <tr>
                                        <td>
                                            <asp:Label ID="lblTraumaticos" runat="server" />
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="cblTraumaticos" runat="server" />
                                        </td>
                                        <td>
                                            <asp:TextBox runat="server" class="form-control_text form-control" ID="txtTraumaticosComentarios" TextMode="MultiLine" onkeydown="return (event.keyCode!=13);" onkeypress="maxMultiLineLength(this,1000);" onChange="maxMultiLineLength(this,1000);" onKeyUp="maxMultiLineLength(this,1000);" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblQuirurgicos" runat="server" />
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="cbQuirurgicos" runat="server" />
                                        </td>
                                        <td>
                                            <asp:TextBox runat="server" class="form-control_text form-control" ID="txtQuirurgicosComentarios" TextMode="MultiLine" onkeydown="return (event.keyCode!=13);" onkeypress="maxMultiLineLength(this,1000);" onChange="maxMultiLineLength(this,1000);" onKeyUp="maxMultiLineLength(this,1000);" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblEpilepticos" runat="server" />
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="cbEpilepticos" runat="server" />
                                        </td>
                                        <td>
                                            <asp:TextBox runat="server" class="form-control_text form-control" ID="txtEpilepticosComentarios" TextMode="MultiLine" onkeydown="return (event.keyCode!=13);" onkeypress="maxMultiLineLength(this,1000);" onChange="maxMultiLineLength(this,1000);" onKeyUp="maxMultiLineLength(this,1000);" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblLumbalgia" runat="server" />
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="cbLumbalgia" runat="server" />
                                        </td>
                                        <td>
                                            <asp:TextBox runat="server" class="form-control_text form-control" ID="txtLumbalgiaComentaios" TextMode="MultiLine" onkeydown="return (event.keyCode!=13);" onkeypress="maxMultiLineLength(this,1000);" onChange="maxMultiLineLength(this,1000);" onKeyUp="maxMultiLineLength(this,1000);" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblAlergicos" runat="server" />
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="cbAlergicos" runat="server" />
                                        </td>
                                        <td>
                                            <asp:TextBox runat="server" class="form-control_text form-control" ID="txtAlergicosComentarios" MaxLength="1000" TextMode="MultiLine" onkeydown="return (event.keyCode!=13);" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblOtros" runat="server" />
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="cbOtros" runat="server" />
                                        </td>
                                        <td>
                                            <asp:TextBox runat="server" class="form-control_text form-control" ID="txtOtrosComentarios" TextMode="MultiLine" onkeydown="return (event.keyCode!=13);" onkeypress="maxMultiLineLength(this,1000);" onChange="maxMultiLineLength(this,1000);" onKeyUp="maxMultiLineLength(this,1000);" />
                                        </td>
                                    </tr>

                                </tbody>



                            </table>
                        </div>
                    </div>
                </div>

            </fieldset>

        </div>

    </asp:Panel>

    <%--    </ContentTemplate>
    </asp:UpdatePanel>--%>

    <div class="row">
        <div class="tabla-01">
            <asp:Panel runat="server" ID="PnlConsulta" Visible="false">
                <asp:GridView ID="GvAntecedentes" runat="server" DataKeyNames="IdBitacoraAntecedentesFamiliraes" AutoGenerateColumns="False" AllowPaging="true" PageSize="5" OnPageIndexChanging="GvAntecedentes_PageIndexChanging" OnSelectedIndexChanging="GvAntecedentes_SelectedIndexChanging">
                    <Columns>
                        <asp:TemplateField HeaderText="Número de colaborador" runat="server">
                            <ItemTemplate>
                                <asp:Label ID="lblnoCol" runat="server" Text='<%# Bind("Empleado.NoColaborador") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Fecha de Consulta">
                            <ItemTemplate>
                                <asp:Label ID="lblFechaConsulta" runat="server" Text='<%# Bind("Fecha","{0:dd-MM-yyyy}") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Nombre del Colaborador">
                            <ItemTemplate>
                                <asp:Label ID="lblNombresBusqueda" runat="server" Text='<%# Bind("Empleado.Nombres") %>'></asp:Label>
                                <asp:Label ID="lblApellidoPaternoBusqueda" runat="server" Text='<%# Bind("Empleado.ApellidoPaterno") %>'></asp:Label>
                                <asp:Label ID="lblApellidoMaternoBusqueda" runat="server" Text='<%# Bind("Empleado.ApellidoMaterno") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Nombre del Médico">
                            <ItemTemplate>
                                <asp:Label ID="lblNombresBusquedaMedico" runat="server" Text='<%# Bind("staff.Nombres") %>'></asp:Label>
                                <asp:Label ID="lblApellidoPaternoBusquedaMedico" runat="server" Text='<%# Bind("staff.ApellidoPaterno") %>'></asp:Label>
                                <asp:Label ID="lblApellidoMaternoBusquedaMedico" runat="server" Text='<%# Bind("staff.ApellidoMaterno") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:ButtonField ButtonType="Image" CommandName="Select" ShowHeader="True" />
                    </Columns>
                    <PagerStyle CssClass="paginadorniu" />
                </asp:GridView>
            </asp:Panel>
        </div>
    </div>

    <div class="d-flex btn-fin">
        <asp:Panel CssClass="col-12 col-md-10" ID="PnlBotones" runat="server">
            <div class="centrado">
                <asp:Button ID="BtnCancelar" runat="server" Text="Cancelar" OnClick="BtnCancelar_Click" CssClass="btn-fin" />
                <asp:Button ID="BtnGuardar" runat="server" Text="Guardar" OnClick="BtnGuardar_Click" CssClass="btn-fin" />
            </div>
        </asp:Panel>
    </div>


</asp:Content>

