<%@ Page Title="" Language="C#" MasterPageFile="~/MasterADH.Master" AutoEventWireup="true" CodeBehind="WfEmpresas.aspx.cs" Inherits="ADHAdmin.WfEmpresas" Culture="es-MX" UICulture="es-Mx" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            cargarFuncionesEmpresa();
        });
    </script>

    <div class="col-md-12">
        <h2><label id="lblEmpresa"/></h2>
    </div>
    <asp:HiddenField ID="modulo" runat="server" Value="0"></asp:HiddenField>

    <%--Alta--%>
    <div id="pnlAlta" style="display: none">
        <div class="col-md-12 c-ext">
            <div class="spaceForm div-tit" id="tituloSeccionInformacion">Datos de plan contratado</div>

             <div class="d-flex flex-wrap">
                   <div class="spaceForm minHeight71 col-md-3 col-lg-4 col-12">
                        *Tipo de plan:
                    <br />
                        <select id="ddlTipoPlan" class="campos_importantes" disabled="disabled">
                            <option value="0">Seleccione</option>
                        </select>
                    </div>

                <div class="spaceForm minHeight71 col-md-3 col-lg-4 col-12">
                    Número de licencias asignadas:
                        <br />
                    <input type="number" id="txtNumeroLicenciaEmpresas" class="campos_importantes col-md-6" min="0" />
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-4 col-12">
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

            <div class="spaceForm div-tit" id="Subempres">Datos de la sub-empresa</div>
            <div class="d-flex flex-wrap">
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                        *Empresa:
                               <br />
                        <input type="text" id="txtDescEmpresa" class="campos_importantes" onkeyup="this.value = soloLetrasNumerosPuntoAcentos(this.value);" maxlength="30" />
                    </div>
                        <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                        *Giro:
                    <br />
                        <select id="ddlGiros" class="campos_importantes">
                            <option value="0">Seleccione</option>
                        </select>
                    </div>
                    <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                        *RFC:
                                <br />
                        <input type="text" id="txtRFC" class="campos_importantes" onkeyup="this.value = soloLetrasNumeros(this.value); this.value = cambiaMayusculas(this.value);" onblur="validaRFCMoral('txtRFC');" maxlength="12" />
                        <input type="hidden" id="existe" value="" />
                        <input type="hidden" id="txtRFModificacionCopia" value="" />
                        <br />
                    </div>
                    <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                        *Denominación o Razón social:
                                <br />
                        <input type="text" id="txtRazonSocial" class="campos_importantes " onkeyup="this.value = soloLetrasNumerosPuntoAcentos(this.value);" maxlength="100" />

                    </div>


            </div>

            
            <div class="d-flex flex-wrap">

                 <div class=" spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    *Representante legal:
                                <br />
                    <input type="text" id="txtRepresentanteLegal" class="campos_importantes" onkeyup="this.value = soloLetrasAcetosEspacios(this.value);" maxlength="50" />
                </div>

                <div class=" spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    Calle:
                        <br />
                    <input type="text" id="txtCalle" onkeyup="this.value = soloLetrasNumerosPuntoAcentos(this.value);" maxlength="50" />

                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    Número exterior:
                        <br />
                    <input type="text" id="txtNumeroExterior" onkeyup="this.value = soloLetrasNumerosEspaciosgion(this.value);" maxlength="15" />

                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    Número interior:
            <br />
                    <input type="text" id="txtNumeroInterior" onkeyup="this.value = soloLetrasNumerosEspaciosgion(this.value);" maxlength="15" />
                </div>
            </div>


            <div class="d-flex flex-wrap col-12">
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    *C.P:
                        <br />
                    <input type="text" id="txtCodigoPostal" name="txtCodigoPostal" class="campos_importantes" maxlength="5" onkeyup="this.value = soloNumeros(this.value);" onblur="llenaColonias(this.value,'colonia',this.id);" />

                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    *Colonia:
                        <br />
                    <select id="colonia" name="colonia" class="campos_importantes colonias" onchange="obtenerDireccion();">
                        <option value="">Seleccione</option>
                    </select>

                </div>
                <div class=" spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    Delegación:
                                <br />
                    <label id="lblDelegacion"></label>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    Ciudad:
                                <br />
                    <label id="lblCiudad"></label>
                </div>

            </div>

            <div class="d-flex flex-wrap col-12">
                <div class="spaceForm minHeight71 col-md-3 col-lg-2 col-12">
                    Estado:
                                <br />
                    <label id="lblEstado"></label>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-2 col-12">
                    País:
                                <br />
                    <label id="lblPais"></label>
                </div>

                 <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    *Teléfono:
                            <br />
                    <input type="text" id="txtTelefonoAltaEmpresa" class="campos_importantes" maxlength="10" onkeyup="this.value = soloNumeros(this.value);" />
                    <br />
                </div>

            </div>
              <div class="d-flex flex-wrap col-12">
                      <div class="spaceForm minHeight71 col-md-3 col-lg-6 col-12">
                        Aviso de privacidad:
                            <br />
                        <textarea id="txtAvisoPrivacidad" rows="4"></textarea>

                    </div>

                    <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12 divAdjuntarDescargarDoc">
                        <div class="mb-2">
                            <div class="adjuntarDescargarDoc">
                                <img src="AppTema/images/clip.svg" />
                                <button type="button" class="btn btn-red m-2" onclick="controlarCargaDeArchivos(1);">Logotipo</button>
                                <input id="btnImagen" type="file" class=" btn btn-secondary" style="display: none;" />
                                <label id="lblImagen" />
                            </div>
                        </div>
                    </div>
                    <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12 text-center">
                        <img id="imgEmpresaAlta" />
                    </div>
              </div>
            <div class="d-flex flex-wrap col-12">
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
         <div class="row btn-fin" id="divBotonesAlta" style="display: block">
            <div class="row btn-fin">
                <div class="col-md-12 text-center btn-th">
                    <div class="centrado mb-5">
                        <button type="button" id="btnCancelar" class="btn-fin" onclick="fn_limpiarCamposEmpresa();">Cancelar</button>
                        <button type="button" id="btnGuardar" onclick="fn_agregarEmpresaCorporativo();">Guardar</button>
                    </div>
                </div>
            </div>
        </div>

    </div>
    <!-- concuslta -->
    <div id="pnlConsulta" style="display: none">

        <div class="fondo-empresas mb-5">
            <div class="col-md-12 m-0 subTitle">
                <h6>Datos del plan contratado</h6>

            </div>




            <div class="d-flex flex-wrap">
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    Tipo de plan:
                            <br />
                    <b>
                        <label id="lblTipoPlanEmpConsulta"></label>
                    </b>
                </div>

                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    Licencias por plan:
                            <br />
                    <b>
                        <label id="lblLicenciasEmpConsulta"></label>
                    </b>
                </div>

                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-xs-12">
                    Licencias por plan (en uso):
                            <br />
                    <b>
                        <label id="lblPlanUsoEmpConsulta"></label>
                    </b>
                </div>
            </div>
            <div class="m-t-40 col-12"></div>
            <div class="col-md-12 m-0 subTitle ">
                <h6>Datos de la Empresa</h6>
            </div>



            <div class="d-flex flex-wrap">

                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-xs-12">
                    Empresa:
                            <br />
                    <b>
                        <label id="lblDescEmpresaConsulta" class="longTextWrap"></label>
                    </b>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-xs-12">
                    Giro empresarial:
                            <br />
                    <b>
                        <label id="lblGiroConsulta"></label>
                    </b>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-xs-12">
                    RFC:
                            <br />
                    <b>
                        <label id="lblRFConsulta"></label>
                    </b>
                </div>

                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-xs-12">
                    Denominación o Razón social:
                            <br />
                    <b>
                        <label id="lblRazonSocialConsulta" class="longTextWrap"></label>
                    </b>
                </div>
            </div>
            <div class="d-flex flex-wrap ">
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-xs-12">
                    Representante legal:
                            <br />
                    <b>
                        <label id="lblRepresentanteLegalConsulta" class="longTextWrap"></label>
                    </b>
                </div>

                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-xs-12">
                    Calle:
                            <br />
                    <b>
                        <label id="lblCalleConsulta"></label>
                    </b>
                </div>

                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-xs-12 ">
                    Número exterior:
                            <br />
                    <b>
                        <label id="lblNumeroExteriorConsulta"></label>
                    </b>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-xs-12">
                    Número interior:
                            <br />
                    <b>
                        <label id="lblNumeroInteriorConsulta"></label>
                    </b>
                </div>
            </div>
            <div class="d-flex flex-wrap">
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-xs-12">
                    C.P:
                            <br />
                    <label id="lblCPConsulta"></label>
                </div>

                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-xs-12">
                    Colonia:
                            <br />
                    <b>
                        <label id="lblColoniaConsulta"></label>
                    </b>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-xs-12">
                    Alcaldía o Municipio:
                            <br />
                    <b>
                        <label id="lblDelegacionConsulta"></label>
                    </b>
                </div>

                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-xs-12">
                    Ciudad:
                            <br />
                    <b>
                        <label id="lblCiudadConsulta"></label>
                    </b>
                </div>
            </div>
            <div class="d-flex flex-wrap">
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-xs-12">
                    Estado:
                            <br />
                    <b>
                        <label id="lblEstadoConsulta"></label>
                    </b>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-xs-12">
                    País:
                            <br />
                    <b>
                        <label id="lblPaisConsulta"></label>
                    </b>
                </div>

                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-xs-12" style="display: none">
                    Estatus:
                            <br />
                    <b>
                        <label id="lblEstatusConsulta"></label>
                    </b>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-xs-12">
                    Teléfono:
                            <br />
                    <b>
                        <label id="lblTelefonoEmpConsulta"></label>
                    </b>
                </div>
            </div>
            <div class="d-flex flex-wrap ">

                <div class="spaceForm col-md-8 col-lg-6 col-xs-12">
                    Aviso de privacidad:
                     <br />
                    <textarea class="col-11" id="txtAvisoPrivacidadConsulta" rows="6"></textarea>
                </div>
                <div class="spaceForm col-md-4 col-lg-2 col-xs-12">
                    Imagen de la empresa:
                            <br />
                    <div class="row img-con">
                        <img id="imgEmpresaConsulta" />
                    </div>
                </div>
            </div>
        </div>

         <div class="row btn-fin" id="otraConsulta" style="display: block">
            <div class="row btn-fin">
                <div class="col-md-12 text-center btn-th">
                    <div class="centrado mb-5">
                        <button type="button" id="consulta" class="btn-fin" onclick="fn_realizarOtraConsulta();">Realizar otra consulta</button>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <%-- modificacion--%>

    <%--Baja--%>
    <div class="col-md-12 c-ext" id="pnlBusqueda" style="display: none">
        <br />
        <div class="row">
            <div class="tabla-01">
                <div id="ocultaTabla" style="display: none">

                    <table id="tablaEmpresaBaja" style="width: 100%">
                        <thead>
                            <tr>
                                <th id="lblTableEmpresa">Empresas</th>
                                <th>Cantidad de licencia</th>
                                <th>Estatus</th>
                                <th></th>
                            </tr>
                        </thead>
                    </table>

                </div>
            </div>
        </div>


        <%--Mensaje que muestra alertas de campos vacios--%>
        <div id="mensajeError" class="col-md-12 c-ext" style="display: none">
            <div class="proteccion"></div>
            <div class="alert_general">
                <div class="contenido-ventana">
                    <div class="" role="document">
                        <div class="modal-content">
                            <div class="modal-header">
                                <h4 class="modal-title"></h4>
                            </div>
                            <div class="modal-body">
                                <div id="textoValidacion" style="display: none">
                                    <p>
                                        <span id="textoCampoVacio"></span>
                                    </p>
                                </div>
                                <div class="modal-img">
                                    <img src="AppTema/images/icon-alerta80.png" alt="" />
                                </div>
                            </div>
                            <div class="modal-footer no-padding">
                                <div class="col-md-12 text-center">
                                    <button type="button" id="accept" class="btn btn-red" onclick="ocultaMensaje();">Aceptar</button>
                                </div>
                                <div class="col-md-12 col-xs-12">
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <asp:HiddenField ID="hfEmpresa" runat="server" Value="0" />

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
                                <span>¿Estás seguro que deseas eliminar este registro?</span>
                            </p>
                            <div class="modal-img">
                                <img id="imgNotificacionSeguro" src="AppTema/images/icon-cargando80.png" />
                            </div>
                        </div>

                        <div class="modal-footer  no-padding">
                            <div class="col-md-12 text-center centrado">
                                <button type="button" class="btn btn-default" onclick="cancelarBorrado();">Cancelar</button>
                                <button type="button" class="btn btn-red ml-5 w-106" onclick="borrarEmp(); buscaEmpresa();">Sí, seguro</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
   


    <div id="mensajeBorrarEmpresaReglaNegocio" style="display: none">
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
                                <span id="spanMsnBajaEmpresa"></span>
                            </p>
                            <div class="modal-img">
                                <img id="imgNotificacionReglaNegocio" src="AppTema/images/icon-cargando80.png" />
                            </div>
                        </div>

                        <div class="modal-footer mb-4">
                            <div class="col-md-12 text-center centrado">
                                <button type="button" class="btn w-106 btn-gray m-r-20" onclick="fn_cancelarBaja();">Cancelar</button>
                                <button type="button" class="btn btn-red w-106 ml-5" onclick="fn_bajaEmpresa();">Sí, seguro</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div id="divMensajeModificarEmpresa" style="display: none">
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
                                <img src="AppTema/images/icon-cargando80.png" />
                            </div>
                        </div>

                        <div class="modal-footer mb-4">
                            <div class="col-md-12 text-center centrado">
                                <button type="button" class="btn w-106 btn-gray m-r-20" onclick="fn_cancelaModificacionEmpresa();">Cancelar</button>
                                <button type="button" class="btn btn-red w-106 ml-5" onclick="fn_ModificarEmpresa();">Sí, seguro</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>


    <div id="mensajeModificaEmpresa" style="display: none">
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
                                <button type="button" class="btn btn-gray m-r-20" onclick="cancelarMensajeModificacionEmpresa();">Cancelar</button>
                                <button type="button" class="btn btn-red ml-5 w-106" onclick="confirmarMensajeModificacionMensaje(1);">Sí, seguro</button>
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
                        <div class="modal-footer btn-fin no-padding">
                            <div class="col-md-12 text-center btn-th">
                                <button type="button" class="btn btn-default" onclick="aceptarBorrado();">Aceptar</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
