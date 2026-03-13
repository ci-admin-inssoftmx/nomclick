<%@ Page Title="" Language="C#" MasterPageFile="~/MasterADH.Master" AutoEventWireup="true" CodeBehind="WfContadorPasos.aspx.cs" Inherits="ADHAdmin.WfContadorPasos" Culture="es-MX" UICulture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Src="WfBusquedaSocio.ascx" TagName="WfBusquedaSocio" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="modulo" runat="server" Value="0"></asp:HiddenField>
    <div class="col-md-12">
        <h2>Retos</h2>
        <br />
    </div>

    <script type="text/javascript">
        $(document).ready(function () {
            iniciaTablaRetos();
            muestraModuloContador();
            cargarDdlTipoReto();
            iniciaTablaParticipantesRetos();
        });

    </script>

    <%-- Alta--%>
    <div id="pnlAlta" style="display: none">
        <div class="c-ext" id="margen">
            <div class="row">
                <div class="col-md-6 col-sm-12">
                    <div class="col-md-12 ">
                        <div class="form-group  row ">
                            <div class="col-md-5 col-sm-10 ">
                                *Fecha inicio:
                        <div class="input-append" id='dateTimePickerPasosInicio'>
                            <input id="txtFechaInicio" maxlength="10" class="form-control campos_importantes" onkeyup="this.value = soloNumerosDiagonales(this.value);" placeholder="dd/mm/aaaa" />
                            <span class='add-on'>
                                <i data-date-icon='fa fa-calendar' id="fa fa-calendar" data-time-icon='fa fa-clock-o in-clock'></i>
                            </span>
                            <br />
                        </div>
                            </div>
                            <div class="col-md-5 col-sm-10 ">
                                *Fecha fin:
                        <div class="input-append" id='dateTimePickerPasosFin'>
                            <input id="txtFechaFin" maxlength="10" class="form-control campos_importantes" onkeyup="this.value = soloNumerosDiagonales(this.value);" placeholder="dd/mm/aaaa" />
                            <span class='add-on'>
                                <i data-date-icon='fa fa-calendar' data-time-icon='fa fa-clock-o in-clock'></i>
                            </span>
                            <br />
                        </div>
                            </div>
                        </div>
                        <div class="form-group row ">
                            <div class="col-10">
                                *Premio:
                <input id="txtPremio" class="form-control campos_importantes" onkeyup="this.value = soloLetrasNumerosEspaciosGionesPesoDiagonalAlmohadillaAmpComas(this.value);" maxlength="50" placeholder="Ingresa el premio" />
                                <br />

                            </div>
                        </div>
                        <div class="form-group row ">
                            <div class="col-10">
                                *Detalle del prermio:
                <input id="txtDetallePrermio" class="form-control campos_importantes" onkeyup="this.value = soloLetrasNumerosEspaciosGionesPesoDiagonalAlmohadillaAmpComas(this.value);" maxlength="50" placeholder=" Ingresa el detalle del premio" />
                                <br />
                            </div>
                        </div>

                    </div>
                </div>

                <div class="col-md-6 col-sm-12 ">
                    <div class="col-12">
                        <div class="form-group row">
                            <div class="col-10">
                                *Título del reto:
                <input id="txtTituloReto" class="form-control campos_importantes" onkeyup="this.value = soloLetrasNumerosEspaciosGionesPesoDiagonalAlmohadillaAmpComas(this.value);" maxlength="50" placeholder="Ingresa un título" />
                                <br />

                            </div>
                        </div>
                        <div class="form-group row">
                            <div class="col-md-5 col-sm-10">
                                *Categoría:
                
                <select id="ddlCategoria" name="ddlCategoria" class="form-control campos_importantes">
                    <option value="0">Seleccione</option>
                    <option value="6">Toda la organización</option>
                </select>
                                <br />
                            </div>
                            <div class="col-md-5 col-sm-10">
                                *Tipo del reto
                <select id="ddlTipoReto" name="ddlTipoReto" class="form-control campos_importantes">
                    <option value="0">Seleccione</option>
                </select>
                                <br />
                            </div>
                        </div>
                        <div class="form-group row">
                            <div class="col-10">
                                *Meta:
                <input class="form-control campos_importantes" id="txtMeta" onkeyup="this.value = soloLetrasNumerosEspaciosGionesPesoDiagonalAlmohadillaAmpComas(this.value);" maxlength="30" placeholder="Ingresa la meta" />
                            </div>
                        </div>

                    </div>
                </div>
            </div>



            <!--Fin de prueba 32-->
            <input type="hidden" id="idRetoM" name="name" value=" " />
            <input type="hidden" id="status" name="name" value=" " />
        </div>
        <br />
        <br />
        <div class="container">
            <div class="row">
                <div class="col-md-12 col-xs-12">
                    <div class="campos-obligatorios">
                        <div></div>
                        * Campos obligatorios
                    </div>
                </div>
                <div class="col-md-12">
                    <div id="botonesGuardar" style="display: block">
                        <div class="row btn-fin">
                            <div class="col-md-12 col-sm-12 text-center">
                                <div class="centrado">
                                    <button type="button" id="btnCancelar" onclick="limpiarFormularioPasos();" class="btn-fin">
                                        Cancelar</button>
                                    <button type="button" id="btnGuardar" onclick="guardaReto();" class="btn-fin">
                                        Guardar</button>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div id="botonesModificacion" style="display: none">
                    <div class="row btn-fin">
                        <div class="col-md-12 text-center">
                            <div class="centrado">
                                <button type="button" id="btnCancelarModificacion" onclick="cancelarModificacionPrincipal();" class="btn-fin">
                                    Cancelar</button>
                                <button type="button" id="btnModificacion" onclick="modificarReto();" class="btn-fin">
                                    Guardar</button>

                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="row">
            <br />
        </div>
        <div id="botonesModificacionEstatus" style="display: none">
            <div class="row btn-fin">
                <div class="col-md-12 text-center">
                    <div class="centrado">
                        <button type="button" id="btnCancelarModificacionEstatus" onclick="cancelarModificacionPrincipal();" class="btn-fin">
                            Cancelar</button>
                        <button type="button" id="btnModificacionEstatus" onclick=" validacionesCampos();" class="btn-fin">
                            Guardar</button>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div id="mesajeModificarRetoEStatus" style="display: none">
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
                                <img id="imgNotificacionSeguroModificarEstatus" src="AppTema/images/icon-cargando80.png" />
                            </div>
                        </div>

                        <div class="modal-footer">
                            <div class="col-md-12 text-center centrado">
                                <button type="button" class="btn btn-gray m-r-20" onclick="cancelarModificacionReto();">Cancelar</button>
                                <button type="button" class="btn btn-red w-106 ml-5" onclick="modificarRetoEstatus();">Sí, seguro</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div id="mensajeModificarReto" style="display: none">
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
                                <img id="imgNotificacionSeguroModif" src="AppTema/images/icon-cargando80.png" />
                            </div>
                        </div>

                        <div class="modal-footer">
                            <div class="col-md-12 text-center centrado">
                                <button type="button" class="btn btn-gray m-r-20" onclick="cancelarModificacionReto();">Cancelar</button>
                                <button type="button" class="btn btn-red w-106 ml-5" onclick="aceptaModificarReto();">Sí, seguro</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div id="pnlBusqueda" style="display: none">

        <div class="c-ext">
            <div class="row">
                <div class="tabla-01">

                    <div id="ocultaTabla" style="display: none">

                        <table id="tablaContadorPasos" class="tablaPasos" style="width: 100%">

                            <thead>
                                <tr>
                                    <th>Título del reto</th>
                                    <th>Fecha inicio</th>
                                    <th>Fecha fin</th>
                                    <th>Premio</th>
                                    <th>Estatus</th>
                                    <th></th>
                                </tr>
                            </thead>

                        </table>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div id="mensajeBorrarReto" style="display: none">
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
                                <span>¿Estas seguro de cambiar de estatus este registro?</span>
                            </p>
                            <div class="modal-img">
                                <img id="imgNotificacionSeguro" src="AppTema/images/icon-cargando80.png" />
                            </div>
                        </div>

                        <div class="modal-footer">
                            <div class="col-md-12 text-center centrado">
                                <button type="button" class="btn btn-gray m-r-20" onclick="cancelarBorrarReto();">Cancelar</button>
                                <button type="button" class="btn btn-red w-106 ml-5" onclick="borrarRetos();">Sí, seguro</button>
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
                                <span id="lblTextoExito">Modificación a estatus inactivo satisfactoriamente.</span>
                            </p>
                            <div class="modal-img">
                                <img id="imgNotificacion" src="AppTema/images/icon-ok80.png" />
                            </div>
                        </div>
                        <div class="modal-footer">
                            <div class="col-md-12 text-center">
                                <button type="button" id="aceptarBorrado" class="btn btn-red" onclick="aceptarBorradoCP();llenarTablaBaja();">Aceptar</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div id="mensajeAccionOkModificacion" style="display: none">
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
                                <span id="lblTexto">El registro ha sido actualizado satisfactoriamente.</span>
                            </p>
                            <div class="modal-img">
                                <img src="AppTema/images/icon-ok80.png" />
                            </div>
                        </div>
                        <div class="modal-footer">
                            <div class="col-md-12 text-center">
                                <button type="button" id="aceptar" class="btn btn-red" onclick="aceptarBorradoCPModificacion();llenarTablaModificacion();">Aceptar</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>


    <div id="otraConsulta" style="display: none">
        <div class="c-ext">
            <div class="retos-cont">
                <div class="col-md-4">
                    <samp>Título del reto:</samp>
                    <label id="lblTituloReto"></label>
                    <br />
                    <br />
                    <samp>Fecha inicio:</samp>
                    <label id="lblFechaInicio"></label>
                    <br />
                    <br />
                    <samp>Fecha fin:</samp>
                    <label id="lblFechaFin"></label>
                    <br />
                    <br />
                    <samp>Categoría:</samp>
                    <label id="lblCategoria"></label>
                    <br />
                    <br />
                    <samp>Premio:</samp>
                    <label id="lblPremio"></label>
                    <br />
                    <br />
                    <samp>Detalle del premio:</samp>
                    <label id="lblDetallePremio"></label>
                    <br />
                    <br />
                </div>
                <div class="col-md-5">
                    <samp>Meta:</samp>
                    <label id="lblMeta"></label>
                    <br />
                    <br />
                    <samp>Tipo del reto:</samp>
                    <label id="lblTipoReto"></label>
                    <br />
                    <br />
                    <samp>Retador:</samp>
                    <label id="lblRetador"></label>
                    <br />
                    <br />
                    <samp>Tipo de usuario:</samp>
                    <label id="lblTipoUsuario"></label>
                    <br />
                    <br />
                    <samp>Estatus:  </samp>
                    <label id="lblEstatus"></label>

                </div>
                <div class="col-md-3">
                    <input type="hidden" id="idReto" name="name" />
                </div>
            </div>

            <div class="row">
                <button type="button" id="mostrar" class="button-login" style="display: block" onclick="llenarTablaParticipantes($('#idReto').val());">Mostrar participantes</button>
                <button type="button" id="ocultar" class="button-login" style="display: none" onclick="ocultarParticipantes();">Ocultar participantes</button>
                <br />
                <br />
                <div class="tabla-01">

                    <div id="ocultaTablaPart" style="display: none">

                        <table id="tablaParticipantesRetos" style="width: 100%">
                            <thead>
                                <tr>
                                    <th>No. colaborador</th>
                                    <th>Nombre</th>
                                </tr>
                            </thead>
                        </table>
                    </div>
                </div>
            </div>
        </div>
        <div class="row btn-fin">
            <div>
                <div class="col-md-12 text-center btn-th">
                    <button type="button" id="btnOtraConsulta" onclick="otraConsultaHide();llenarTablaConsulta();">Realizar otra consulta</button>
                </div>
            </div>
        </div>
    </div>

    <div id="InformacionImage" class="cargaUsuario" style="display: none">
        <img src="AppTema/images/retosNoCreados.png" width="500" height="375" alt="" />
    </div>
</asp:Content>
