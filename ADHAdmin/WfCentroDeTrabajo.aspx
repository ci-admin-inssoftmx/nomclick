<%@ Page Language="C#" MasterPageFile="~/MasterADH.Master" AutoEventWireup="true" CodeBehind="WfCentroDeTrabajo.aspx.cs" Inherits="ADHAdmin.WfCentroDeTrabajo" Culture="es-MX" UICulture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            cargarFuncionesCentroDeTrabajo();
        });
    </script>
    <%--nombre del titulo del submodulo--%>
    <div class="col-md-12">
        <h2>Centro de trabajo</h2>
    </div>
    <asp:HiddenField ID="modulo" runat="server" Value="0"></asp:HiddenField>
    <div class="col-md-12 p-0">
        
            <div id="pnlFiltros">
                <div class="c-ext">
                    <div class="d-flex flex-wrap">
                    <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                        <label id="lblEmpresaAlta">*Empresa:</label>
                        <br />
                        <select id="ddlEmpresa" class="campos_importantes" onchange="centroDeTrabajoOnChange.empresa();">
                            <option value="0">Seleccione</option>
                        </select>
                    </div>
                    <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                        <label id="lblSubEmpresaAlta">Sub-empresa:</label>
                        
                         <br />
                        <select id="ddlSubEmpresa" onchange="centroDeTrabajoOnChange.subempresa();">
                            <option value="0">Seleccione</option>
                        </select>
                    </div>
                    <div id="divInputCT" class="spaceForm minHeight71 col-md-3 col-lg-3 col-12" style="display:none;">
                        *Centro de trabajo:
                         <br />
                        <input type="text" id="txtCentroTrabajo" maxlength="50" class="campos_importantes" onkeyup="this.value = soloLetrasNumerosPuntoAcentos(this.value);" onblur="fn_ExiteCentroDeTrabajo();" />
                    </div>
                </div>
                </div>
            </div>

    <%--Modulo de alta de centros de trabajo--%>
    <div id="pnlAlta" style="display: none">

        <div class="c-ext mt-4">
            <div class="col-md-12 m-0 subTitle">
                <h6>Datos del centro de trabajo</h6>
            </div>

            <div class="d-flex flex-wrap">
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    *Responsable:
                     <br />
                    <input type="text" id="txtResponsable" class="campos_importantes" onkeyup="this.value = soloLetrasAcetosEspacios(this.value);" maxlength="50" />
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    *Calle:
                     <br />
                    <input type="text" id="txtCalle" maxlength="40" class="campos_importantes" onkeyup="this.value = soloLetrasNumerosPuntoAcentos(this.value);" />
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    *Número exterior:
                     <br />
                    <input type="text" id="txtNoExterior" onkeyup="this.value = soloLetrasNumerosEspaciosgion(this.value);" class="campos_importantes" maxlength="15" />
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    Número interior:
                     <br />
                    <input type="text" id="txtNoInterior" onkeyup="this.value = soloLetrasNumerosEspaciosgion(this.value);" maxlength="15" />
                </div>
            </div>
            <div class="d-flex flex-wrap">
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    *C.P.:
                     <br />
                    <input type="text" id="txtCP" name="txtCP" class="campos_importantes" maxlength="5" onkeyup="this.value = soloNumeros(this.value);" onblur="llenaColonias(this.value, 'colonia', this.id);" />
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    *Colonia:
                     <br />
                    <select id="colonia" name="colonia" class="campos_importantes" onchange="obtenerDireccionCT();">
                        <option value="0">Seleccione</option>
                    </select>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    Alcaldía o Municipio:
                     <br />
                    <div class="especial-a">
                        <label id="lblAlcaldia"></label>
                    </div>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    Ciudad:
                     <br />
                    <div class="especial-a">
                        <label id="lblCiudad"></label>
                    </div>
                </div>
            </div>
            <div class="d-flex flex-wrap">
                <div class="spaceForm col-md-3 col-lg-3 col-12">
                    Estado:
                     <br />
                    <div class="especial-a">
                        <label id="lblEstado"></label>
                    </div>
                </div>
                <div class="spaceForm col-md-3 col-lg-3 col-12">
                    País:
                     <br />
                    <div class="especial-a">
                        <label id="lblPais"></label>
                    </div>
                </div>
                <div class="spaceForm col-md-3 col-lg-3 col-12" id="idEstatusDiv" style="display: none">
                    *Estatus:
                     <br />
                    <select id="ddlEstatus" name="estatus" class="campos_importantes" >
                        <option value="0">Inactivo</option>
                        <option value="1">Activo</option>
                    </select>
                </div>

                <div class="spaceForm col-md-3 col-lg-3 col-12">
                    *Teléfono:
                     <br />
                    <input type="text" id="txtTelefono" class="campos_importantes" maxlength="10" onkeyup="this.value = soloNumeros(this.value);" />
                </div>
            </div>
            
            <div class="m-t-40 col-12"></div>
            <div class="col-md-12 m-0 subTitle ">
                    <h6>Niveles</h6>
                </div>
            <div class="d-flex flex-wrap">
                    <div class="spaceForm col-md-3 col-lg-3 col-12">
                        <div class="itemNivel d-flex flex-column">
                        <h6>Segmento</h6>
                            <div class="d-flex justify-content-around">
                                <input type="hidden" id="ddlIdenSegmento" value="0" maxlength="40"/>
                                <input type="text" id="ddlDescSegmento" maxlength="40" onkeyup="this.value = soloLetrasAcetosNumerosEspacios(this.value);"/>
                                <button  type="button" class="d-flex align-items-center justify-content-center" onclick="agregarSubNivelNuevo('Segmento');"><span>+</span></button>
                            </div>
                        </div>
                        <div class="itemSubNiveles" id="snSegmento"></div>
                    </div>
                    <div class="spaceForm col-md-3 col-lg-3 col-12">
                    <div class="itemNivel d-flex flex-column">
                        <h6>Área</h6>
                        <div class="d-flex justify-content-around">
                            <input type="hidden" id="ddlIdenArea" value="0" />
                            <input type="text" id="ddlDescArea" maxlength="40" onkeyup="this.value = soloLetrasAcetosNumerosEspacios(this.value);"/>
                            <button type="button" class="d-flex align-items-center justify-content-center" onclick="agregarSubNivelNuevo('Área');"><span>+</span></button>
                        </div>
                    </div>
                    <div class="itemSubNiveles" id="snArea"></div>
                </div>
                    <div class="spaceForm col-md-3 col-lg-3 col-12">
                        <div  class="itemNivel d-flex flex-column">
                        <h6>Puesto</h6>
                        <div class="d-flex justify-content-around">
                            <input type="hidden" id="ddlIdenPuesto" value="0" />
                            <input type="text" id="ddlDescPuesto" maxlength="50" onkeyup="this.value = soloLetrasAcetosNumerosEspacios(this.value);"/>
                            <button  type="button" class="d-flex align-items-center justify-content-center" onclick="agregarSubNivelNuevo('Puesto');"><span>+</span></button>
                        </div>
                   </div>
                        <div class="itemSubNiveles" id="snPuesto"></div>
                    </div>
                </div>
        </div>
        <div id="camposObligatorios" class="obligatorios">
            <div></div>
            * Campos obligatorios 
        </div>

   </div>

    <%--Modulo de busqueda de centros de trabajo--%>
    <div id="pnlBusqueda" style="display: none">
        <div class="c-ext mt-4">        
            <%--Tabla--%>
            <div class="row">
                <div class="tabla-01 mt-4">
                    <div id="tablaOcultaCentroTrabajo" style="display: none">
                        <table id="tablaCentroDeTrabajo" style="width: 100%; border-radius:20px">
                            <thead>
                                <tr>
                                    <th>Centro de trabajo</th>
                                    <th>Estatus</th>
                                    <th></th>
                                </tr>
                            </thead>
                        </table>
                    </div>
                </div>
            </div>
        </div>
        <div id="" class="obligatorios mb-5">
            <div></div>
            * Campos obligatorios 
        </div>

    </div>
    <%--Modulo de consulta de centros de trabajo--%>
    <div id="pnlConsulta" style="display: none">
        <div class="c-ext mt-4">   
            <div class="d-flex flex-wrap">
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    Empresa:
                    <br />
                    <label id="lblEmpresa"></label>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    Sub-empresa:
                     <br />
                    <label id="lblSubEmpresa"></label>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    Centro de trabajo:
                     <br />
                    <label id="lblCentroTrabajo"></label>
                </div>
            </div>
                <div class="m-t-40 col-12"></div>
                <div class="col-md-12 m-0 subTitle">
                    <h6>Datos del centro de trabajo</h6>
                </div>

            <div class="d-flex flex-wrap">   
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    Responsable:
                     <br />
                    <label id="lblResponsable"></label>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    Calle:
                     <br />
                    <label id="lblCalle" maxlength="40"></label>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    Número exterior:
                     <br />
                    <label id="lblNumeroExterior"></label>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    Número interior:
                     <br />
                    <label id="lblNumeroInterior"></label>
                </div>
            </div>
            <div class="d-flex flex-wrap">
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    C.P.:
                     <br />
                    <label id="lblCP"></label>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    Colonia:
                     <br />
                    <label id="lblColonia"></label>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    Alcaldía o Municipio:
                     <br />
                    <label id="lblAlcaldiaCT"></label>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    Ciudad:
                     <br />
                    <label id="lblCiudadCT"></label>
                </div>
            </div>
            <div class="d-flex flex-wrap">
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    Estado:
                     <br />
                    <label id="lblEstadoCT"></label>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    País:
                     <br />
                    <label id="lblPaisCT"></label>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    Estatus:
                     <br />
                    <label id="lblEstatus"></label>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    Telefono:
                     <br />
                    <label id="lblTelefonoCT"></label>
                </div>
            </div>
                  <div class="m-t-40 col-12"></div>
                    <div class="col-md-12 m-0 subTitle">
                        <h6>Niveles</h6>
                    </div>  
            <div class="d-flex flex-wrap">
                <div class="spaceForm col-md-3 col-lg-3 col-12 ">
                    <div class="contenedorNivel">
                        <span class="tituloNivel">Segmento</span><span>:</span>
                    </div>
                    <div class="contenedorSubNiveles" id="csnSegmento"></div>
                </div>
                <div class="spaceForm col-md-3 col-lg-3 col-12">
                    <div class="contenedorNivel">
                        <span class="tituloNivel">Área</span><span>:</span>
                    </div>
                    <div class="contenedorSubNiveles" id="csnArea"></div>
                </div>
                <div class="spaceForm col-md-3 col-lg-3 col-12">
                    <div class="contenedorNivel">
                        <span class="tituloNivel">Puesto</span><span>:</span>
                    </div>
                    <div class="contenedorSubNiveles" id="csnPuesto"></div>
                </div>
            </div>
        </div>
    </div>
  </div>
    
    

    <div class="row btn-fin" id="divBotonesAltaCT" style="display: none">
        <div class="row btn-fin mb-5">
            <div class="col-md-12 text-center btn-th centrado">
                <button type="button" id="btnCancelar" class="btn btn-outline-secondary" onclick="fn_CancelarCentroDeTrabajo();">Cancelar</button>
                <button type="button" id="btnGuardar" class="btn btn-orange " onclick="fn_ValidarAltaCentroDeTrabajo();">Guardar</button>
            </div>

        </div>
    </div>
    <div class="row btn-fin" id="divBotonesModificacionCT" style="display: none">
        <div class="row btn-fin mb-5">
            <div class="col-md-12 text-center btn-th centrado">
                <button type="button" id="btnCancelarModificacion" class="btn btn-outline-secondary" onclick="fn_CancelarModificacionCentroTrabajo();">Cancelar</button>
                <button type="button" id="btnGuardarModificacion" class="btn btn-orange " onclick="fn_MostrarMensajeModificarCentroDeTrabajo();">Guardar</button>
                </div>
        </div>
    </div>

    <div id="divOtraConsulta" class="col-md-12 text-center mt-4 mb-5" style="display: none">
        <button type="button" id="btnOtraConsulta" class="btn btn-orange" onclick="fn_RealizarOtraConsultaCentroTrabajo();">Realizar otra consulta</button>
    </div>

    <div id="mensajeBorrarCentroTrabajo" style="display: none">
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

                        <div class="modal-footer">
                            <div class="col-md-12 centrado text-center">
                                <input type="hidden" id="hiddenIdCentroTrabajo" />
                                <button type="button" class="btn w-106 btn-gray m-r-20" onclick="fn_CancelarBorrarCentroTrabajo();">Cancelar</button>
                                <button type="button" class="btn btn-red ml-5 w-106" onclick="fn_BorrarCentroTrabajo();">Sí, seguro</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div id="mensajeModificarCentroTrabajo" style="display: none">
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
                                <button type="button" class="btn btn-gray m-r-20" onclick="fn_cancelarMensajeModificacion();">Cancelar</button>
                                <button type="button" class="btn btn-red ml-5 w-106" onclick="fn_GuardarModificacionDeCentroDeTrabajo();">Sí, seguro</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
