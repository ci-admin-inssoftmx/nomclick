<%@ Page Title="" Language="C#" MasterPageFile="~/MasterADH.Master" AutoEventWireup="true" CodeBehind="WfAccesosADH.aspx.cs" Inherits="ADHAdmin.WfAccesosADH" Culture="es-MX" UICulture="es-Mx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script language="javascript" type="text/javascript">

        function postBackByObject() {
            var o = window.event.srcElement;
            if (o.tagName == "INPUT" && o.type == "checkbox") {
                __doPostBack("", "");
            }
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="hfModulo" runat="server" Value="0" />
    <asp:HiddenField ID="hfRol" runat="server" Value="0" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" ChildrenAsTriggers="true">
        <ContentTemplate>

            <%-- 
                ================================================================
                =======================MODAL MESSAGE============================
                ================================================================
            --%>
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
                                <div class="modal-footer  no-padding">

                                    <div class="col-md-12 d-flex justify-content-center text-center">
                                        <asp:Button ID="BtnAceptarMensaje" class="btn btn btn-red" runat="server" Text="Aceptar" OnClick="BtnAceptarMensaje_Click" />
                                        <asp:Button ID="BtnCancelarMensaje" runat="server" Text="Cancelar" OnClick="BtnCancelarMensaje_Click" CssClass="btn btn-gray m-r-20" />
                                        <asp:Button ID="BtnConfirmarMensaje" runat="server" Text="Sí, seguro" OnClick="BtnConfirmarMensaje_Click" CssClass="btn btn btn-red" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <div class="col-md-12">
                <h2>Accesos ADH</h2>
            </div>

            <div class="col-md-12 c-ext">
                <%-- 
                ================================================================
                =======================ALTA=====================================
                ================================================================
                --%>
                <asp:Panel ID="PnlAlta" runat="server">


                    <div class="d-flex align-items-end m-bottom-3">

                        <div class="col-md-3 col-xs-12">
                            Nombre empresa:
                            <br />
                            <asp:DropDownList ID="DdlEmpresa" runat="server" AppendDataBoundItems="true">
                                <asp:ListItem Text="Seleccione" Value=""></asp:ListItem>
                            </asp:DropDownList>
                            <br />
                        </div>

                        <div class="col-md-3 col-xs-12">
                            <asp:Panel ID="PnlSubEmpresa" runat="server">
                                Nombre Sub-empresa:
                                <br />
                                <asp:DropDownList ID="DdlSubEmpresa" runat="server" AppendDataBoundItems="true">
                                    <asp:ListItem Text="Seleccione" Value=""></asp:ListItem>
                                </asp:DropDownList>
                                <br />
                            </asp:Panel>
                        </div>

                        <div class="col-md-3 col-xs-12">
                            *Nombre rol:
                            <br />
                            <asp:TextBox ID="txtRol" class="campos_importantes" runat="server" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            
                        </div>
                        
                        <div id="DivEstatus" class=" col-md-3 col-xs-12" runat="server">
                                Estatus:
                            <br />
                               <asp:DropDownList ID="ddlEstatus" runat="server" AppendDataBoundItems="true">
                                   <asp:ListItem Text="Activo" Value="1" Selected="True"></asp:ListItem>
                                   <asp:ListItem Text="Inactivo" Value="0"></asp:ListItem>
                               </asp:DropDownList>
                               <br />
                        </div>
                        
                        
                        <div class="btn-btinter btn-fin">
                            <asp:Button ID="BtnPermisos" runat="server" Text="Agregar permisos" OnClick="BtnPermisos_Click" />
                            <br />
                        </div>  
                        
                    </div>

                    



                    <div class="d-flex">
                        <asp:Panel ID="PnlPermisos" runat="server" Visible="false">
                            <div class="tabla-piramide  overflow-y">

                                <div class="btn-expandir">
                                    <asp:Button ID="BtnContraer" runat="server" Text="Expandir" OnClick="BtnContraer_Click" />
                                </div>
                                <br />
                                <asp:TreeView ID="TrvPrivilegios" runat="server" ShowCheckBoxes="All" ShowLines="true" EnableClientScript="true" OnTreeNodeCheckChanged="TrvPrivilegios_TreeNodeCheckChanged" onclick="postBackByObject()"></asp:TreeView>
                                <br />
                                <br />

                            </div>
                        </asp:Panel>
                    </div>

                </asp:Panel>

                <%-- 
                ================================================================
                =======================BUSQUEDA=====================================
                ================================================================
                --%>
                <asp:Panel ID="PnlBusqueda" runat="server">


                    <div class="d-flex align-items-end m-bottom-3">
                        <div class="col-md-2 col-xs-12">
                            Nombre empresa:
                        <br />
                            <asp:DropDownList ID="DdlEmpresaBusqueda" runat="server" AppendDataBoundItems="true">
                                <asp:ListItem Text="Seleccione" Value=""></asp:ListItem>
                            </asp:DropDownList>
                            <br />
                        </div>

                        <div class="col-md-3 col-xs-12">
                            <asp:Panel ID="PnlSubEmpresaBusqueda" runat="server">
                                Nombre Sub-empresa:
                             <br />
                                <asp:DropDownList ID="DdlSubEmpresabusqueda" runat="server" AppendDataBoundItems="true" OnSelectedIndexChanged="DdlSubEmpresabusqueda_SelectedIndexChanged" AutoPostBack="true">
                                    <asp:ListItem Text="Seleccione" Value=""></asp:ListItem>
                                </asp:DropDownList>
                                <br />
                            </asp:Panel>
                        </div>

                        <div class="col-md-2 col-xs-12">
                            *Nombre rol:
                        <br />
                            <asp:TextBox ID="txtRolBusqueda" class="campos_importantes" runat="server" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            
                        </div>

                        <div class="btn-btinter btn-fin">
                            <asp:Button ID="BtnBuscarRoles" runat="server" Text="Buscar roles" OnClick="BtnBuscarRoles_Click" />
                            <br />
                        </div>
                    </div>

                    

                    <div class="tabla-01">
                        <asp:GridView ID="GvRoles" runat="server" AutoGenerateColumns="False" AllowPaging="true" PageSize="5" OnPageIndexChanging="GvRoles_PageIndexChanging" OnSelectedIndexChanging="GvRoles_SelectedIndexChanging">
                            <Columns>
                                <asp:TemplateField HeaderText="Roles">
                                    <ItemTemplate>
                                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("DescRol") %>'></asp:Label>
                                        <asp:HiddenField ID="hfIdRol" runat="server" Value='<%# Bind("IdRol") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:ButtonField ButtonType="Image" CommandName="Select" HeaderText="Acción" ShowHeader="True"
                                    Text="Acción" />
                            </Columns>
                            <PagerStyle CssClass="paginadorniu" />
                        </asp:GridView>
                    </div>
                </asp:Panel>

                <div class="d-flex  justify-content-center">
                    <div class="col-md-12 col-xs-12">
                        <asp:Panel ID="PnlConsulta" runat="server">
                            <div id="consulta-txt" class="d-flex flex-wrap">
                                <div class="col-md-3">
                                    Nombre empresa:
                                    <br />
                                    <asp:Label ID="lblEmpresaConsulta" runat="server"></asp:Label>
                                </div>
                                

                                <div class="col-md-3">
                                    Nombre rol:
                                    <br />
                                    <asp:Label ID="lblRolConsulta" runat="server"></asp:Label>
                                    
                                </div>

                                <div class="col-md-3">
                                    Estatus rol:
                                    <br />
                                    <asp:Label ID="lblEstatusRolConsulta" runat="server"></asp:Label>
                                    
                                </div>
                            </div>
                            <asp:TreeView CssClass="overflow-y" ID="TrvPrivilegiosConsulta" runat="server" ShowCheckBoxes="All" ShowLines="true" OnTreeNodeCheckChanged="TrvPrivilegios_TreeNodeCheckChanged" Enabled="false"></asp:TreeView>
                            <br />
                            <br />
                        </asp:Panel>
                    </div>
                </div>
            </div>
            <div id="camposObligatorios" class="spaceForm col-md-12 col-xs-12">
                <%--<div class="campos-obligatorios">
                    <div></div>
                    * Campos obligatorios 

                </div>--%>
            </div>
            <div class="row btn-fin">
                <div class="col-md-12 text-center btn-th">
                    <asp:Panel ID="PnlBotones" runat="server">
                        <asp:Button ID="BtnCancelar" runat="server" Text="Cancelar" OnClick="BtnCancelar_Click" />
                        <asp:Button ID="BtnGuardar" runat="server" Text="Guardar" OnClick="BtnGuardar_Click" />
                    </asp:Panel>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
