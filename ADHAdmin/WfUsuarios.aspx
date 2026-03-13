<%@ Page Title="" Language="C#" MasterPageFile="~/MasterADH.Master" AutoEventWireup="true" CodeBehind="WfUsuarios.aspx.cs" Inherits="ADHAdmin.WfUsuarios" Culture="es-MX" UICulture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            cargarFuncionesUsuarios();
        });
    </script>
    <asp:HiddenField ID="hfIdUsuario" runat="server" Value="0" />
    <asp:HiddenField ID="hfArbolUsuarios" runat="server" Value="" />
    <input type="hidden" id="hfIdEmpleado" value=" " />
    <input type="hidden" id="hfidEmpresa" value=" " />
    <input type="hidden" id="hfidSubEmpresa" value=" " />
    <input type="hidden" id="medicion" value=" " />
    <input type="hidden" id="hfEstatusEmpleado" value=" " />
    <%-- ALTA DE USUARIO --%>
    <div class="col-md-12">
        <h2 class="tituloPrincipal" id="tituloModulo">Usuarios</h2>
    </div>
    <asp:HiddenField ID="modulo" runat="server" Value="0"></asp:HiddenField>

    <div class="col-md-12 c-ext">
        <div id="pnlBusqueda" style="display: block">
            <div class="d-flex flex-wrap">
                <div class="spaceForm col-md-3">
                    <label id="lblEmpresaAlta">*Empresa:</label>
                    <br />
                    <select id="ddlEmpresa" class="campos_importantes" onchange="usuariosOnChange.empresa();">
                        <%--obtieneUsuarios();"--%>
                        <option value="0">Seleccione</option>
                    </select>
                </div>
                <div class="spaceForm col-md-3" id="div-subEmpresa">
                    <label id="lblSubEmpresaAlta">Sub-empresa:</label>
                    <br />
                    <select id="ddlSubEmpresa" onchange="usuariosOnChange.subempresa();">
                        <%--obtieneUsuarios();"--%>
                        <option value="0">Seleccione</option>
                    </select>
                </div>
                <div class="spaceForm col-md-3">
                    *Centro de trabajo:
                    <br />
                    <select id="ddlCentroDeTrabajo" class="campos_importantes" onchange="usuariosOnChange.centroDeTrabajo();">
                        <option value="0">Seleccione</option>
                    </select>
                </div>
                <div class="spaceForm col-md-3">
                    *Tipo usuario:
                    <br />
                    <select id="ddlTipoUsuario" class="campos_importantes" onchange="usuariosOnChange.tipoUsuario();">
                        <%--onchange="obtieneTipoUsuarios();"--%>
                        <option value="0">Seleccione</option>
                    </select>
                </div>
            </div>
            <div class="d-flex flex-wrap">
                <%--<div class="spaceForm col-md-4 col-lg-4 col-xl-2 col-xs-12">
                </div>--%>
                <div class="spaceForm col-md-4 col-lg-4 col-xl-2 col-xs-12">
                    <input type="hidden" id="txtIdEmpleado" disabled="disabled" />
                    Número del trabajador:
                    <input type="text" id="txtIdBusqueda" onkeyup="this.value = soloLetrasNumeros(this.value);" maxlength="10" />
                </div>
                <div class="spaceForm col-md-4 col-lg-4 col-xl-4 col-xs-12">
                    Nombre del trabajador:
                    <input type="text" id="txtNombreBusqueda" onkeyup="this.value = soloLetrasNumerosEspaciosGionesAmpersonComasVirgulilla(this.value);" maxlength="50" />
                </div>
                <div class="spaceForm col-md-4 col-lg-4 col-xl-4 col-xs-12">
                    <button type="button" id="busqueda" onclick="obtieneTipoUsuarios();" class="btn-red backgroundMain btn m-t-14">
                        Buscar
                    </button>
                    <%--<input type="button" id="busqueda" class="btn btn-red m-t-14" onclick="obtieneUsuarios();" value="Buscar" />--%>
                </div>
            </div>
            
            

        </div>

        
    </div>
    <div class="mt-4">
        <div class="">
           
        <div id="consulta-txt2">
            <div id="pnlConsulta" style="display: none">
                <div id="consulta-txt-col" class="d-flex flex-wrap col-md-12 c-ext">
                    <div class="spaceForm col-md-6">
                        <samp>Empresa:</samp>
                        <label id="lblEmpresa" class="longTextWrap"></label>
                    </div>

                    <div class="spaceForm col-md-6" id="lblDiv-subEmpresa">
                        <samp>Sub-empresa:</samp>
                        <label id="lblSubEmpresa" class="longTextWrap"></label>
                    </div>

                    <div class="spaceForm col-md-6">
                        <samp>Centro de trabajo:</samp>
                        <label id="lblCentroDeTrabajo" class="longTextWrap"></label>
                    </div>

                    <div class="spaceForm col-md-6 ">
                        <samp>Tipo Usuario:</samp>
                        <label id="lblTipoUsuarioDesc" class="longTextWrap"></label>
                    </div>

                    <div class="spaceForm col-md-6">
                        <samp>No. del trabajador:</samp>
                        <label id="lblIdEmpleadoDesc" class="longTextWrap"></label>
                    </div>

                    <div class="spaceForm col-md-6">
                        <samp>Nombre del trabajador:</samp>
                        <label id="lblNombreEmpleadoDesc" class="longTextWrap"></label>

                    </div>

                    <div class="spaceForm col-md-6">
                        <samp>Usuario: </samp>
                        <label id="lblUsuarioDesc" class="longTextWrap"></label>
                    </div>

                    <div class="spaceForm col-md-6">
                        <samp>Contraseña: </samp>
                        <label id="lblContraseniaDesc" class="longTextWrap"></label>
                    </div>

                    <div class="spaceForm col-md-6">
                        <samp>Fecha Creación:</samp>
                        <label id="lblFechaCreacionDesc" class="longTextWrap"></label>
                    </div>

                    <div class="spaceForm col-md-6 ">
                        <samp>Último Acceso:</samp>
                        <label id="lblUltimoAccesoDesc" class="longTextWrap"></label>
                    </div>

                    <div class="spaceForm col-md-6">
                        <samp>Acepto Aviso Privacidad:</samp>
                        <label id="lblAvisoPrivacidadDesc" class="longTextWrap"></label>
                    </div>

                    <div class="spaceForm col-md-6">
                        <samp>Fecha Aviso Privacidad:</samp>
                        <label id="lblFechaAvisoDesc" class="longTextWrap"></label>
                    </div>

                    <div class="spaceForm col-md-6 ">
                        <samp>Rol:</samp>
                        <label id="lblRolDesc" class="longTextWrap"></label>                     
                    </div>

                    <div class="spaceForm col-md-6">
                       <samp> Estatus:</samp>
                        <label id="lblEstatusDesc" class="longTextWrap"></label>
                    </div>

                      <div class="col-md-12 ">
                        <br />
                        <div class="contenscroll" id="treeViewCentrosDeTrabajoConsulta">
                            <samp>CENTROS DE TRABAJO ASIGNADOS</samp>
                             <table id="tableCentrosSeleccionados">
                                    </table>
                        </div>
                    </div>
                </div>
                <div id="consultaPermisos" style="display: none">
                    <div class="spaceForm col-md-12 col-xs-12" id="divPrivilegiosConsulta">
                        <button type="button" class="btnPermisos btn-red" data-toggle="modal" data-target="#ModalPermisos" onclick="obtenerPiramideUsuarioConsulta();">
                            PERMISOS 
                        </button>
                    </div>
                </div>
                <div id="botonOtraConsultaUser">
                    <div class="">
                        <div class="col-md-12 text-center">
                            <div class="mt-4 mb-5">
                                <button type="button" onclick="otraConsultausuarios();" class="btn-red backgroundMain btn">Realizar otra consulta</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

        </div>
        </div>
        <div  id="ocultaTabla" style="display: none" class="c-ext col-12">
                <div class="tabla-01 m-bottom-3">
                    <div>
                        <table id="dtEmpleados" style="width: 100%">
                            <thead>
                                <tr>
                                    <th>IdEmpleado</th>
                                    <th>No. del trabajador</th>
                                    <th>Nombre del trabajador</th>
                                    <th>Empresa</th>
                                    <th>Correo</th>
                                    <th>Usuario</th>
                                    <th>Área</th>
                                    <th></th>
                                </tr>
                            </thead>
                        </table>
                    </div>
                </div>
            </div>
         <div class="c-ext mt-4 mb-4" id="pnlAlta" style="display: none">
            <div class="d-flex flex-wrap">
                <div class=" spaceForm col-xs-12" id="DivTipoAcceso" style="display: none">
                    *Tipo acceso:
                    <select id="ddlTipoAcceso" class="campos_importantes">
                        <option value="0" disabled="disabled">Tipo Acceso:</option>
                        <option value="1">Portal Corporativo</option>
                        <option value="2" selected="selected">Portal ADH</option>
                    </select>

                </div>
                <div class="spaceForm col-md-2 col-xs-12">
                    No. del trabajador:
                    <input type="text" id="txtId" disabled="disabled" />

                </div>
            </div>
            <div class="d-flex flex-wrap">
                <div class="spaceForm col-md-4 col-xs-12">
                    Nombre del trabajador:
                    <input type="text" id="txtEmpleado" disabled="disabled" />
                    <label id="lblEmail" style="display: none"></label>

                </div>
                <div class="spaceForm col-md-4 col-xs-12">
                    *Usuario:
                    <input type="text" id="txtUsuario" onkeyup="this.value = soloLetrasNumerosEspaciosGionesAmpersonComasVirgulilla(this.value);" maxlength="20" class="campos_importantes" />

                </div>
                <div class="spaceForm col-md-4 col-xs-12">
                    <div id="contrase">
                        Contraseña:
                        <input type="text" id="txtContrasenia" disabled="disabled" />
                    </div>
                </div>
            </div>
            <div class="d-flex flex-wrap">
                <div class="spaceForm col-md-4 col-xs-12" id="rolEmp">
                    *Rol:
                    <select id="ddlRol" class="campos_importantes">
                        <option value="0">Seleccione</option>
                    </select>
                </div>
                <div class="spaceForm col-md-4 col-xs-12" id="estatusUsuario">
                    *Estatus:
                    <select id="ddlEstatus" class="campos_importantes">
                        <option value="0">Seleccione</option>
                    </select>
                </div>
                <div class="spaceForm col-md-4 col-xs-12" id="resetPassword">
                    Asignar nueva contraseña:
                    <select id="ddlRestablecerContrasenia" onchange="cambiarContraseña();">
                        <option value="0">SI</option>
                        <option value="1" selected="selected">NO</option>
                    </select>
                </div>
            </div>
            <%--Boton para los privilegios del usuario--%>

            <div class="spaceForm col-md-12 col-xs-12" id="divPrivilegios" style="display: none">
                <button type="button" class="btnPermisos btn-red" data-toggle="modal" data-target="#ModalPermisos" onclick="obtenerInfoPiramideUsuario();">
                    PERMISOS DE VISUALIZACIÓN
                </button>
            </div>

            <%--Boton para los privilegios del usuario--%>

            <div class="spaceForm col-md-12 col-xs-12" id="divPrivilegiosModificacion" style="display: none">
                <button type="button" class="btnPermisos btn-red" data-toggle="modal" data-target="#ModalPermisos" onclick="obtenerInfoPiramideUsuariModificaciono();">
                    PERMISOS DE VISUALIZACIÓN
                </button>
            </div>

             <div class="col-md-12 ">
                <br />
                <div class="contenscroll" id="treeViewCentrosDeTrabajo" style="display:none"></div>
            </div>


        </div>
        






    </div>
    
    <div class="col-md-12 col-xs-12" id="camposObligatorios" style="display: block">
        <div class="obligatorios mt-1">
            <div></div>
            * Campos obligatorios
        </div>
    </div>

    <div id="botonesGuardar" style="display: none">
        <div class="row btn-fin mb-5">
            <div class="col-md-12 text-center">
                <div class="centrado">
                    <button type="button" id="btnCancelar" onclick="cancelarGuardar();" class="btn-fin">
                        Cancelar</button>
                    <button type="button" id="btnGuardar" onclick="guardaUsuario();" class="btn-fin">
                        Guardar</button>
                </div>
            </div>
        </div>
    </div>

    <div id="botonesModificacion" style="display: none">
        <div class="row btn-fin mb-5">
            <div class="col-md-12 text-center">
                <div class="centrado">
                    <button type="button" id="btnCancelarModificacions" onclick="cancelModificacionPersonalUsuario();" class="btn-fin">Cancelar</button>
                    <button type="button" id="btnModificacion" onclick="modificacionUsuario();" class="btn-fin">Guardar</button>
                </div>
            </div>
        </div>
    </div>

    <%--Mensajes de validacion--%>
    <div id="mesajeEliminarUsuario" style="display: none">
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
                                <span>¿Está seguro que desea eliminar este registro?</span>
                            </p>
                            <div class="modal-img">
                                <img id="imgNotificacionSeguroModificarEstatus" src="AppTema/images/icon-cargando80.png" />
                            </div>
                        </div>

                        <div class="modal-footer">
                            <div class="col-md-12 centrado text-center">
                                <button type="button" class="btn btn-gray m-r-20" onclick="cancelarEliminarUsuario();">Cancelar</button>
                                <button type="button" class="btn btn-red w-106 ml-5" onclick="aceptarElminarUsuario();">Sí, seguro</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div id="mensajeBorradoUsuario" style="display: none">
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
                                <span id="lblTexto">El registro ha sido eliminado satisfactoriamente.</span>
                            </p>
                            <div class="modal-img">
                                <img src="AppTema/images/icon-ok80.png" />
                            </div>
                        </div>
                        <div class="modal-footer">
                            <div class="col-md-12 text-center">
                                <button type="button" class="btn btn-red backgroundMain" onclick="aceptarBorradoSatisfactorio();">Aceptar</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <%--Mensajes de validacion--%>
    <div id="mesajeModificaUsuario" style="display: none">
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
                                <span>¿Está seguro que desea modificar este registro?</span>
                            </p>
                            <div class="modal-img">
                                <img src="AppTema/images/icon-cargando80.png" />
                            </div>
                        </div>

                        <div class="modal-footer">
                            <div class="col-md-12 centrado text-center">
                                <button type="button" class="btn btn-gray m-r-20" onclick="cancelarMidificacionUsuario();">Cancelar</button>
                                <button type="button" class="btn btn-red ml-5 w-106" onclick="aceptarModificacionUsuario();">Sí, seguro</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- Modal para los privilegios -->
    <div class="modal fade" id="ModalPermisos" tabindex="-1" role="dialog" aria-labelledby="exampleModalLongTitle" aria-hidden="true">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header border-0">
                    <div class="col-11">
                        <h5 class="modal-title" id="exampleModalLongTitle">Permisos</h5>
                    </div>
                    <%--    <div class="col-1">
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>--%>
                </div>
                <div class="modal-body">
                    <div class="overflow-y" id="tree"></div>

                    <p>
                        <label id="sinPrivilegios"></label>
                    </p>
                    <div id="botonesAgregarPrivilegios" style="display: none">
                        <div class="modal-footer border-0 d-flex justify-content-center">
                            <div class="m-auto col-8 col-md-10 d-flex justify-content-around">
                                <button class="spaceForm btn btn-black opacity-6" data-dismiss="modal" id="cancelarPrivilegioAgregar" onclick="unCheck();">Cancelar</button>
                                <button class="spaceForm btn btn-red backgroundMain" id="agregarPrivilegios" data-dismiss="modal">Guardar</button>
                            </div>
                        </div>
                    </div>
                    <div id="botonesModificacionPrivilegios" style="display: none">
                        <div class="modal-footer border-0 d-flex justify-content-center btn-fin">
                            <div class="m-auto col-8 col-md-10 d-flex justify-content-around">
                                <button class="spaceForm btn btn-black opacity-6" data-dismiss="modal" id="cancelarPrivilegiosMod" onclick="unCheck();">Cancelar</button>
                                <button class="spaceForm btn btn-red backgroundMain" id="modificarPrivilegios" data-dismiss="modal">Aceptar</button>
                            </div>
                        </div>
                    </div>
                    <div id="privilegiosConsulta" style="display: none">
                        <div class="modal-footer border-0 d-flex justify-content-center">
                            <div class="m-auto col-8 col-md-10 d-flex justify-content-around">
                                <button class="spaceForm btn btn-red backgroundMain" data-dismiss="modal">Aceptar</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
