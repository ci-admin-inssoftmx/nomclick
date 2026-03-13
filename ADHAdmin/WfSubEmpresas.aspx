<%@ Page Title="" Language="C#" MasterPageFile="~/MasterADH.Master" AutoEventWireup="true" CodeBehind="WfSubEmpresas.aspx.cs" Inherits="ADHAdmin.WfSubEmpresas" Culture="es-MX" UICulture="es-Mx" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            cargarFuncionesSubempresa();
        });
    </script>
    <asp:HiddenField ID="hfEmpresa" runat="server" Value="0" />
    <asp:HiddenField ID="modulo" runat="server" Value="0" />
    <div class="col-md-12 ">
        <h2><label id="lblTitleEmpresa">Sub-Empresa</label></h2>
    </div>

    <div id="PnlAlta" style="display: none">
        <div class="col-md-12 c-ext">
            <div class="d-flex flex-wrap">
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    <label id="lblEmpresaAlta">*Nombre empresa:</label>   
                <br />
                    <select id="DdlEmpresa" class="campos_importantes">
                    </select>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                     <label id="lblSubEmpresaAlta">*Nombre sub-empresa:</label>
                <br />
                    <input type="text" id="txtDescEmpresa" maxlength="50" class="campos_importantes" onkeyup="this.value = soloLetrasNumerosPuntoAcentos(this.value);" />

                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    *RFC:
                <br />
                    <input type="text" id="txtRFC" class="campos_importantes" onkeyup="this.value = soloLetrasNumeros(this.value);" onkeyup="this.value = cambiaMayusculas(this.value);" onblur="validaRFCMoral('txtRFC');" maxlength="12" />
                    <input type="hidden" id="txtRFCModificacionCopia" value="" />
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    *Razón social:
                <br />
                    <input type="text" id="txtRazonSocial" class="campos_importantes " onkeyup="this.value = soloLetrasNumerosPuntoAcentos(this.value);" maxlength="100" />
                    <br />
                </div>

            </div>
            <div class="d-flex flex-wrap">
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    *Representante legal:
                <br />
                    <input type="text" id="txtRepresentanteLegal" class="campos_importantes" onkeyup="this.value = soloLetrasAcetosEspacios(this.value);" maxlength="50" />

                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    *Giro:
                <br />
                    <select id="ddlGiros" class="campos_importantes">
                        <option value="0">Seleccione</option>
                    </select>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    Calle:
            <br />
                    <input type="text" id="txtCalle" onkeyup="this.value = soloLetrasNumerosPuntoAcentos(this.value);" maxlength="50" />
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    Número exterior:
            <br />
                    <input type="text" id="txtNumeroExterior" onkeyup="this.value = soloLetrasNumerosEspaciosgion(this.value);" maxlength="15" />

                </div>
            </div>
            <div class="d-flex flex-wrap">
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    Número interior:
            <br />
                    <input type="text" id="txtNumeroInterior" onkeyup="this.value = soloLetrasNumerosEspaciosgion(this.value);" maxlength="15" />

                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    *C.P:
            <br />
                    <input type="text" id="txtCodigoPostal" name="txtCodigoPostal" class="campos_importantes" maxlength="5" onkeyup="this.value = soloNumeros(this.value);" onblur="llenaColonias(this.value, 'colonia', this.id);" />
                    <br />
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    *Colonia:
            <br />
                    <select id="colonia" name="colonia" class="campos_importantes" onchange="obtenerDireccionSubEmpresa();">
                        <option value="0">Seleccione</option>
                    </select>

                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    *Teléfono:
                            <br />
                    <input type="text" id="txtTelefonoAltaSub" class="campos_importantes" maxlength="10" onkeyup="this.value = soloNumeros(this.value);" />
                    <br />
                </div>
            </div>

            <div class="d-flex flex-wrap">
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    <div class="especial-a">
                        Delegación:
            <br />
                        <label id="lblDelegacion"></label>

                    </div>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    <div class="especial-a">
                        Ciudad:
            <br />

                        <label id="lblCiudad"></label>

                    </div>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    <div class="especial-a">
                        Estado:
            <br />
                        <label id="lblEstado"></label>

                    </div>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    <div class="especial-a">
                        País:
            <br />
                        <label id="lblPais"></label>

                    </div>
                </div>
            </div>
            <div class="d-flex flex-wrap">
                <div class="spaceForm minHeight71 col-md-3 col-lg-2 col-12 p-0">
                    Número de licencias asignadas:
                        <br />
                    <input type="number" id="txtNumeroLicenciasSubEmpresas" class="campos_importantes col-md-6" min="0" />
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    <div class="d-flex flex-column">
                        <div>
                            <input type="checkbox" name="licenciasBajoDemenada" id="checkBoxBajoDemanda" />
                            Licencias bajo demanda:
                        </div>

                        <span class="ml-4 mainColor">Al activar esta opción la sub-empresa hará uso de las licencias disponibles dentro del plan contratado.
                        </span>
                    </div>
                </div>
            </div>
            <div class="d-flex flex-wrap">
                <div class="spaceForm minHeight71 col-md-5">
                    Aviso de privacidad:
                        <br />
                    <textarea id="txtAvisoPrivacidad" rows="4"></textarea>

                </div>

                <div class="spaceForm col-md-3 mt-2 divAdjuntarDescargarDoc">
                    <div class="mb-2">
                        <div class="adjuntarDescargarDoc">
                            <img src="AppTema/images/clip.svg" />
                            <button type="button" class="btn btn-red m-2" onclick="controlarCargaDeArchivos(1);">Logotipo</button>
                            <input id="btnImagen" type="file" class=" btn btn-secondary" style="display: none;" />
                            <label id="lblImagen" />
                        </div>
                    </div>
                </div>
                <div class="spaceForm col-md-3 col-xs-12 text-center">
                    <img id="imgEmpresaAlta" />
                </div>
                <%--                <div class="spaceForm col-md-4" id="#divImagenEmpresa">
                    <div class="text-center mb-2">
                        <div id="subeImgContenedor">
                            <img src="AppTema/images/clip.svg" />
                            <input id="fluImagenModificacion" type="file" class=" btn btn-secondary" onchange="mostrarImagen(this,'imgEmpresaAlta')" />
                            <span>Imagen de la sub-empresa</span>
                        </div>
                    </div>
                </div>
                <div class=" spaceForm minHeight71 col-md-2 text-center">
                    <img id="imgEmpresaAlta" />
                </div>--%>
                <div id="DivEstatus" style="display: none" class="spaceForm minHeight71 col-md-3 col-lg-2 col-12">
                    Estatus:
                    <br />
                    <select id="ddlEstatus">
                        <option value="1" selected="selected">Activo</option>
                        <option value="0">Inactivo</option>
                    </select>

                </div>
            </div>

        </div>
        <div class="obligatorios">
            <div></div>
            * Campos obligatorios
        </div>
    </div>

    <div class="row btn-fin" id="divBotonesAlta" style="display: none">
        <div class="row btn-fin">
            <div class="col-md-12 text-center btn-th">
                <div class="centrado mb-5">
                    <button type="button" id="btnCancelar" class="btn-fin" onclick="cancelarSubEmpresa();">Cancelar</button>
                    <button type="button" id="btnGuardar" onclick="agregarSubEmpresa();">Guardar</button>
                </div>
            </div>
        </div>

    </div>
    <div class="row btn-fin" id="divBotonesModificacion" style="display: none">
        <div>

            <div class="row btn-fin">
                <div class="col-md-12 text-center btn-th">
                    <div class="centrado mb-5">
                        <button type="button" id="btnCancelarModificacion" class="btn-fin" onclick="cancelarModificacion();">Cancelar</button>
                        <button type="button" id="btnGuardarModificacion" onclick="guardarModificacion();">Guardar</button>
                    </div>
                </div>
            </div>

        </div>
    </div>


    <div id="PnlBusqueda" style="display: none">
        <div class="col-md-12 c-ext">
            <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                *Empresa:
                        <select id="DdlEmpresaBusqueda" class="campos_importantes" onchange="obtenerEmpresasHijo();">
                        </select>
                <br />
                <br />
            </div>
            <div class="spaceForm minHeight71 col-md-3 col-lg-2 col-12" style="display: none">
                *Buscar sub-empresa:
                        <br />

                <input type="text" id="txtSubEmpresaBusqueda" name="txtCodigoPostal" class="campos_importantes" maxlength="5" onkeyup="this.value = soloLetrasNumerosEspaciosGionesAmpersonComas(this.value);" />
                <br />
            </div>

            <div class="row" style="display: none">
                <div class="col-md-3 col-lg-2 col-12 btn-fin">
                    <button type="button" id="BtnBuscarSubEmpresa" onclick="obtenerEmpresasHijoPorNombre();">Buscar empresa</button>
                    <br />
                </div>
            </div>

            <div class="col-md-12 no-padding">
                <div class="tabla-01">

                    <div id="ocultaTabla" style="display: none">
                        <table id="tablaEmpresa" style="width: 100%">
                            <thead>
                                <tr>
                                    <th>Sub-empresas</th>
                                    <th>Cantidad de licencias</th>
                                    <th>Estatus</th>
                                    <th></th>
                                </tr>
                            </thead>
                        </table>
                    </div>
                </div>

            </div>
        </div>
        <div id="camposObligatorios" class="obligatorios">
            <div></div>
            * Campos obligatorios
        </div>

    </div>
    <!-- consulta -->
    <div id="consulta-txt">
        <div id="PnlConsulta" style="display: none">
            <div class="col-md-12 c-ext d-flex flex-wrap">
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12 spaceForm">
                    Empresa:
            <br />
                    <b>
                        <label id="lblDescEmpresa" class="longTextWrap"></label>
                    </b>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12 spaceForm">
                    Sub-empresa:
            <br />
                    <b>
                        <label id="lblDescSubEmpresa" class="longTextWrap"></label>
                    </b>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12 spaceForm">
                    RFC:
            <br />
                    <b>
                        <label id="lblRFC"></label>
                    </b>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12 spaceForm">
                    Razón social:
            <br />
                    <b>
                        <label id="lblRazonSocial" class="longTextWrap"></label>
                    </b>
                </div>

                <div class="col-12 p-0">
                    <div class="d-flex flex-wrap">
                        <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12 spaceForm">
                            Representante legal:
                    <br />
                            <b>
                                <label id="lblRepresentanteLegal" class="longTextWrap"></label>
                            </b>
                        </div>
                        <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12 spaceForm">
                            Calle:
                <br />
                            <b>
                                <label id="lblCalle"></label>
                            </b>
                        </div>
                        <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12 spaceForm">
                            Número exterior:
                <br />
                            <b>
                                <label id="lblNumeroExterior"></label>
                            </b>
                        </div>
                        <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12 spaceForm">
                            Número interior:
                <br />
                            <b>
                                <label id="lblNumeroInterior"></label>
                            </b>
                        </div>
                    </div>
                    <div class="d-flex flex-wrap">
                        <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12 spaceForm">
                            C.P:
                <br />
                            <b>
                                <label id="lblCP"></label>
                            </b>
                        </div>
                        <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12 spaceForm">
                            Colonia:
                <br />
                            <b>
                                <label id="lblColonia"></label>
                            </b>
                        </div>
                        <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12 spaceForm">
                            Delegación:
                <br />
                            <b>
                                <label id="lblDelegacionBusqueda"></label>
                            </b>
                        </div>
                        <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12 spaceForm">
                            Ciudad:
                <br />
                            <b>
                                <label id="lblCiudadBusqueda"></label>
                            </b>
                        </div>
                    </div>
                    <div class="d-flex flex-wrap">
                        <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12 spaceForm">
                            Estado:
                <br />
                            <b>
                                <label id="lblEstadoBusqueda"></label>
                            </b>
                        </div>
                        <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12 spaceForm">
                            País:
                <br />
                            <b>
                                <label id="lblPaisBusqueda"></label>
                            </b>
                        </div>
                        <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12 spaceForm">
                            Estatus:
                <br />
                            <b>
                                <label id="lblEstatus"></label>
                            </b>
                        </div>
                        <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12 spaceForm form-group">
                            Aviso de privacidad:
                <br />
                            <textarea id="txtAvisoPrivacidadBox" rows="4"></textarea>
                        </div>
                    </div>
                    <div class="d-flex flex-wrap">
                        <div class="img-con col-md-3 col-lg-3 col-12 spaceForm row flex-column align-items-center">
                            <p>Imagen de la sub-empresa:</p>
                            <img id="ImgEmpresaConsulta" />

                        </div>
                        <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12 spaceForm">
                            Giro:
                <br />
                            <b>
                                <label id="lblGiro"></label>
                            </b>
                        </div>
                        <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12 spaceForm">
                            Teléfono:
                             <br />
                            <b>
                                <label id="lblTelefonoModSub"></label>
                            </b>
                        </div>

                    </div>

                    <div class="d-flex flex-wrap">
                        <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12 spaceForm">
                            Licencias asignadas:
                        <br />
                            <b>
                                <label id="lblLicecnciasAsignadas"></label>
                            </b>
                        </div>
                        <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12 spaceForm d-flex flex-column">

                            <div>
                                <input type="checkbox" name="licenciasBajoDemenada" id="checkBoxBajoDemandaConsulta" />
                                Licencias bajo demanda:
                            </div>

                            <span class="ml-4 mainColor">Al activar esta opción la sub-empresa hará uso de las licencias disponibles dentro del plan contratado.
                            </span>

                        </div>

                    </div>
                </div>
            </div>



            <div class="mb-4">
                <div>
                    <div class="col-md-12 text-center btn-th pb-4 mt-4">
                        <button class="btn btn-orange" type="button" id="btnOtraConsulta" onclick="realizarOtraConsulta();">Realizar otra consulta</button>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div id="mensajeBorrarEmpresa" style="display: none">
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
                                <label id="lblMensajeBorrarEmpresa"></label>
                            </p>
                            <div class="modal-img">
                                <img id="imgNotificacionSeguro" src="AppTema/images/icon-cargando80.png" />
                            </div>
                        </div>

                        <div class="modal-footer mb-4">
                            <div class="col-md-12 text-center centrado">
                                <button type="button" class="btn w-106 btn-gray m-r-20" onclick="cancelarBorrado();">Cancelar</button>
                                <button type="button" class="btn btn-red w-106 ml-5" onclick="borrarEmp();">Sí, seguro</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div id="mensajeAccion" style="display: none">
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
                                <img id="imgNotificacion" src="AppTema/images/icon-ok80.png" />
                            </div>
                        </div>
                        <div class="modal-footer">
                            <div class="col-12 text-center">
                                <button type="button" class="btn btn-red" onclick="obtenerEmpresasHijo(); aceptarBorrado();">Aceptar</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div id="mensajeModificarEmpresa" style="display: none">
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
                                <span>¿Estás seguro que deseas modificar este registro?</span>
                            </p>
                            <div class="modal-img">
                                <img id="imgNotificacionSeguroModificacion" src="AppTema/images/icon-cargando80.png" />
                            </div>
                        </div>
                        <div class="modal-footer">
                            <div class="col-md-12 text-center centrado">
                                <button type="button" class="btn btn-gray m-r-20" onclick="cancelarMensajeModificacionSubEmpresa();">Cancelar</button>
                                <button type="button" class="btn btn-red w-106 ml-5" onclick="confirmarMensajeModificacionSubEmpresa();">Sí, seguro</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
