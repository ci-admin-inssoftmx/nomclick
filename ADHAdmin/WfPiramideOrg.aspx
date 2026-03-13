<%@ Page Title="" Language="C#" MasterPageFile="~/MasterADH.Master" AutoEventWireup="true" CodeBehind="WfPiramideOrg.aspx.cs" Inherits="ADHAdmin.WfPiramideOrg" Culture="es-MX" UICulture="es-Mx" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="hfIdNodo" runat="server" />
    <asp:HiddenField ID="hfDescNodo" runat="server" />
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
                        <div class="modal-footer no-padding">
                            <div class="col-md-12 d-flex justify-content-center text-center ">
                          
                                <asp:Button CssClass="btn btn btn-red" ID="BtnAceptarMensaje" class="btn btn-default" runat="server" Text="Aceptar" OnClick="BtnAceptarMensaje_Click" />
                                <asp:Button  CssClass="btn btn-gray m-r-20"  ID="BtnCancelarMensaje" runat="server" Text="Cancelar" OnClick="BtnCancelarMensaje_Click" />
                                 <asp:Button CssClass="btn btn btn-red" ID="BtnConfirmarMensaje" runat="server" Text="Sí, acepto" OnClick="BtnConfirmarMensaje_Click" />
                               
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </asp:Panel>
    <div class="col-md-12">
        <h2>Pirámide Organizacional</h2>
    </div>
    <div class="col-md-12 c-ext">

        <asp:Panel ID="PnlAlta" runat="server" Visible="false">
            
            <div class="row">
            <div class="col-md-2 col-xs-12">
                Nombre empresa:
            <br />
                <asp:DropDownList ID="DdlEmpresa" runat="server" AppendDataBoundItems="true">
                    <asp:ListItem Text="Seleccione" Value=""></asp:ListItem>
                </asp:DropDownList>
                <br />
            </div>

            <div class="col-md-3 col-xs-12">
                <asp:Panel ID="PnlSubEmpresa" runat="server">
                    Nombre Sub-Empresa:
            <br />
                    <asp:DropDownList ID="DdlSubEmpresa" runat="server" AppendDataBoundItems="true" OnSelectedIndexChanged="DdlSubEmpresa_SelectedIndexChanged" AutoPostBack="true">
                        <asp:ListItem Text="Seleccione" Value=""></asp:ListItem>
                    </asp:DropDownList>
                    <br />
                </asp:Panel>
            </div>
            </div>

            <div class="row">
                <div class="tabla-piramide">
                    <div runat="server" id="CatalogoInicio" visible="false">
                        <asp:Label ID="lblCatalogoPadre" runat="server" Text="Nivel:"></asp:Label>

                        <asp:TextBox ID="txtCatalogoPadre" runat="server" MaxLength="50"></asp:TextBox>
                        <ajaxToolkit:FilteredTextBoxExtender ID="FtxtCatalogoPadre" runat="server" TargetControlID="txtCatalogoPadre" FilterType="Numbers, UppercaseLetters, LowercaseLetters,Custom" ValidChars=" áéíóúÁÉÍÓÚüÜñÑ" />

                        <div id="bt-agregar">
                            <asp:Button ID="btnAgregarPadreNivel" runat="server" Text="Agregar" OnClick="btnAgregarPadreNivel_Click" />
                        </div>
                    </div>

                    <asp:TreeView ID="trvCatalogo" runat="server" ImageSet="Simple" ShowLines="True" OnSelectedNodeChanged="trvCatalogo_SelectedNodeChanged">
                        <HoverNodeStyle Font-Underline="True" ForeColor="#5555DD" />
                        <NodeStyle Font-Names="Tahoma" Font-Size="10pt" ForeColor="Black" HorizontalPadding="0px" NodeSpacing="0px" VerticalPadding="0px" />
                        <ParentNodeStyle Font-Bold="False" />
                        <SelectedNodeStyle Font-Underline="True" ForeColor="#5555DD" HorizontalPadding="0px" VerticalPadding="0px" />
                    </asp:TreeView>
                </div>
            </div>

            <div class="row btn-btinter btn-fin">
                <asp:Button CssClass="opacity-1" ID="btnAgregarInformacionCatalogo" runat="server" Text="Agregar puesto" OnClick="btnAgregarInformacionCatalogo_Click" />
                <asp:Button ID="btnAgregarSubmodulos" runat="server" Text="Agregar nivel" OnClick="btnAgregarSubmodulos_Click" />
            </div>


        </asp:Panel>

        <asp:Panel ID="PanelSumodulo" runat="server" Visible="false">
            <div class="proteccion"></div>
            <div class="alert_general">
                <div class="contenido-ventana">
                    <div class="" role="document">
                        <div class="modal-content">
                            <div class="modal-header">
                                <h4 class="modal-title"></h4>
                            </div>
                            <div class="col-md-12">


                                <div class="form-group">
                                    <asp:Label ID="lblNodoSeleccionado" runat="server" Text="Catálogo Seleccionado:"></asp:Label><asp:TextBox ID="txtNodoSeleccionado" runat="server" Enabled="false"></asp:TextBox>

                                    <asp:TextBox ID="txtNodoSelectValue" Visible="false" runat="server"></asp:TextBox>
                                </div>

                                <div class="form-group">
                                    <asp:Label CssClass="spaceForm" ID="lblsubmodulo" runat="server" Text="Sub Catálogo:"> </asp:Label>
                                    <asp:TextBox ID="txtContenido" runat="server" MaxLength="50" onkeydown="return (event.keyCode!=13);" ></asp:TextBox>
                                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtContenido" FilterType="Numbers, UppercaseLetters, LowercaseLetters,Custom" ValidChars=" áéíóúÁÉÍÓÚüÜñÑ" />
                                </div>
                                
                            </div>
                            <div class="row justify-content-center">
                                
                                    <asp:Button CssClass="btn btn-gray m-r-20 m-b" ID="btnCancelarContenido" runat="server" Text="Cancelar" OnClick="btnCancelarContenido_Click" />
                                    <asp:Button CssClass="btn btn-red m-b" ID="btnAgregarContenido" runat="server" Text="Agregar" OnClick="btnAgregarContenido_Click" />
                                
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <%--</div>--%>
        </asp:Panel>

        <!-- -->

        <asp:Panel ID="PnlAgregaDetalleCatalogo" runat="server" Visible="false">
            <div class="proteccion"></div>
            <div class="alert_general">
                <div class="contenido-ventana">
                    <div class="" role="document">
                        <div class="modal-content">
                            <div class="modal-header">
                                <h4 class="modal-title"></h4>
                            </div>
                            <div class="col-md-12">

                                <div class="form-group">
                                    <asp:Label ID="lblDescripcion" runat="server" Text="Descripción"> </asp:Label>
                                    <asp:TextBox ID="txtDescripcion" runat="server" MaxLength="50"></asp:TextBox>
                                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtDescripcion" FilterType="Numbers, UppercaseLetters, LowercaseLetters,Custom" ValidChars=" áéíóúÁÉÍÓÚüÜñÑ" />
                                </div>

                                <div class="form-group">
                                    <asp:Label ID="lblRelacion" runat="server" Text="Relación con: "> </asp:Label>
                                    <asp:DropDownList ID="ddlPadre" runat="server" AppendDataBoundItems="True" AutoPostBack="true"></asp:DropDownList>
                                </div>


                               
                            </div>
                            <div class="modal-footer m-0">
                                
                                <div class="d-flex col-12 justify-content-center">
                                 
                                        <asp:Button CssClass="btn btn-gray m-b m-r-20" ID="btnTerminaListado" runat="server" Text="Cancelar" OnClick="btnTerminaListado_Click" />
                                        <asp:Button CssClass="btn btn-red m-b" ID="btnAgregarCatNivel" runat="server" Text="Agregar" OnClick="btnAgregarCatNivel_Click" />
                                    
                                </div>
                            </div>
                        </div>
                    </div>
                    </div>
                </div>
        </asp:Panel>

        <!-- -->

        <asp:Panel ID="PnlConsulta" runat="server" Visible="false" BorderColor="Red">
            <div class="row">
            <div class="col-md-2 col-xs-12">
                Nombre empresa:
            <br />
                <asp:DropDownList ID="DdlEmpresaConsulta" runat="server" AppendDataBoundItems="true">
                    <asp:ListItem Text="Seleccione" Value=""></asp:ListItem>
                </asp:DropDownList>
                <br />
            </div>

            <div class="col-md-3 col-xs-12">
                <asp:Panel ID="Panel1" runat="server">
                    Nombre sub-empresa:
            <br />
                    <asp:DropDownList ID="DdlSubEmpresaConsulta" runat="server" AppendDataBoundItems="true" OnSelectedIndexChanged="DdlSubEmpresaConsulta_SelectedIndexChanged" AutoPostBack="true">
                        <asp:ListItem Text="Seleccione" Value=""></asp:ListItem>
                    </asp:DropDownList>
                    <br />
                </asp:Panel>
            </div>
            </div>
            <div class="row">
                <div class="tabla-piramide">
                    <asp:TreeView ID="trvConsultaCatalogo" runat="server" ImageSet="Simple" ShowLines="True" OnSelectedNodeChanged="trvConsultaCatalogo_SelectedNodeChanged">
                        <HoverNodeStyle Font-Underline="True" ForeColor="#5555DD" />
                        <NodeStyle Font-Names="Tahoma" Font-Size="10pt" ForeColor="Black" HorizontalPadding="0px" NodeSpacing="0px" VerticalPadding="0px" />
                        <ParentNodeStyle Font-Bold="False" />
                        <%--<SelectedNodeStyle Font-Underline="True" ForeColor="#5555DD" HorizontalPadding="0px" VerticalPadding="0px" />--%>
                    </asp:TreeView>
                </div>
            </div>

        </asp:Panel>

        <!-- -->
        <div class="row">
            <div class="tabla-01">
                <asp:Panel ID="PnlBusqueda" runat="server" Visible="false" BorderColor="Red">
                    <asp:GridView ID="gvNivelCatalogo" runat="server"></asp:GridView>
                    <asp:GridView ID="gvModificacion" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" DataKeyNames="Id" OnRowEditing="gvModificacion_RowEditing"
                        OnRowDeleting="gvModificacion_RowDeleting" OnRowUpdating="gvModificacion_RowUpdating" OnRowCancelingEdit="gvModificacion_RowCancelingEdit">
                        <RowStyle BackColor="#EFF3FB" />
                        <Columns>
                            <asp:TemplateField HeaderText="DESCRIPCIÓN">
                                <EditItemTemplate>
                                    <asp:TextBox ID="txtDescripcionGrid" runat="server" Text='<% # Bind("Nivel") %>'></asp:TextBox>
                                    <ajaxToolkit:FilteredTextBoxExtender ID="ftxtContenidoGRid" runat="server" TargetControlID="txtDescripcionGrid" FilterType="Numbers, UppercaseLetters, LowercaseLetters, Custom" ValidChars=" áéíóúÁÉÍÓÚüÜñÑ" />

                                    </ItemTemplate>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblDescripcionGrid" runat="server" Text='<%# Bind("Nivel") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="RELACIÓN">
                                <EditItemTemplate>
                                    <asp:DropDownList ID="ddlRelacionGrid" runat="server">
                                    </asp:DropDownList>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblRelacionPadreGrid" runat="server" Text='<%# Bind("Relación") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField ShowHeader="False">
                                <ItemTemplate>
                                    <asp:ImageButton ID="lbEliminar" runat="server" CausesValidation="false" CommandName="Delete" ImageUrl="~/AppTema/imagenes/icon-borrar.png" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField ShowHeader="False">
                                <EditItemTemplate>
                                    <asp:ImageButton ID="lbActualizar" runat="server" CausesValidation="True" CommandName="Update" ImageUrl="~/AppTema/images/icon-aceptar.png" />
                                    &nbsp;
                        <asp:ImageButton ID="lbCancelar" runat="server" CausesValidation="False" CommandName="Cancel" ImageUrl="~/AppTema/images/icon-cancelar.png" />
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:ImageButton ID="lbEditar" runat="server" CausesValidation="false" CommandName="Edit" ImageUrl="~/AppTema/imagenes/icon-editar.png" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="paginadorniu" />
                    </asp:GridView>

                </asp:Panel>
            </div>
        </div>
    </div>
</asp:Content>
