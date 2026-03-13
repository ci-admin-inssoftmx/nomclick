<%@ Page Title="" Language="C#" MasterPageFile="~/MasterADH.Master" AutoEventWireup="true" CodeBehind="WfNotaEvolucion.aspx.cs" Inherits="ADHAdmin.WfNotaEvolucion" Culture="es-MX" UICulture="es-Mx" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Src="WfBusquedaSocio.ascx" TagName="WfBusquedaSocio" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <script type="text/javascript">
        $(document).ready(function () {
            cargarConfiguracionesGeneralesNotaEvo();
            validaSesionColaboradorNota();
            validaSesionMedicorNota();


            $(this).ajaxComplete(function (event, xhr, options) {
                if (options.url.indexOf('ObtenerTipoAtencionMedica') > -1) {
                    var idTipoAtencion = $('#idTipoAtencion').val();
                    if (idTipoAtencion === "") {
                    } else {
                        if ($('input:radio[name=tipoAtencion]').length >= 1 && document.getElementById("ContentPlaceHolder1_modulo").value == "Modificaciones") {
                            $('input:radio[name=tipoAtencion]')[idTipoAtencion - 1].checked = true;
                        }
                    }
                }
            });
            $('input:radio[name=tipoAtencion]').change(function () {
                $('#idTipoAtencion').val($(this).val());
            });

            $(this).ajaxComplete(function (event, xhr, options) {
                if (options.url.indexOf('cargaTipoConsulta') > -1) {
                    var idTipoConsultaH = $('#idTipoConsultaH').val();
                    if (idTipoConsultaH === "") {
                    } else {
                        if ($('input:radio[name=rTipoConsulta]').length >= 1 && document.getElementById("ContentPlaceHolder1_modulo").value == "Modificaciones") {
                            $('input:radio[name=rTipoConsulta]')[idTipoConsultaH - 1].checked = true;
                        }
                    }
                }
            });
            $('input:radio[name=rTipoConsulta]').change(function () {
                $('#idTipoConsultaH').val($(this).val());
            });

            $(this).ajaxComplete(function (event, xhr, options) {
                if (options.url.indexOf('cargaGrupoEnfermedades') > -1) {
                    var idGrupoEnfermedadesH = $('#idGrupoEnfermedadesH').val();
                    if ($("#catalogoGrupoEnfermedades option").length >= 1) {
                        $('#catalogoGrupoEnfermedades').val(idGrupoEnfermedadesH)
                    }
                }
            });
        });
    </script>

    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Nota de  Evolución</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="modulo" runat="server" Value="0" />
    <input type="hidden" id="idTipoAtencion" name="idTipoAtencion" />
    <input type="hidden" id="idTipoConsultaH" name="idTipoConsultaH" />
    <input type="hidden" id="idGrupoEnfermedadesH" name="idGrupoEnfermedadesH" value="0" />

    <div id="mesajeModificarNotaEvolucion" style="display: none">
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
                                <img id="imgNotificacionSeguroModificarEstatus" src="AppTema/images/icon-cargando80.png" />
                            </div>
                        </div>

                        <div class="modal-footer">
                            <div class="col-12 text-center">
                                <button type="button" class="btn btn-gray m-r-20" onclick="ocultaMensajeSeguro();">Cancelar</button>
                                <button type="button" id="modNotaSeguro" class="btn btn-red" onclick="modificarNota();">Sí, seguro</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div id="registroAgregado" style="display: none">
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
                                <span>Registro agregado satisfactoriamente.</span>
                            </p>
                            <div class="modal-img">
                                <img src="AppTema/images/icon-ok80.png" />
                            </div>
                        </div>
                        <div class="modal-footer">
                            <div class="col-md-12 text-center">
                                <button type="button" id="descargarPDF" class="btn btn-descargar" onclick="ocultaMsjAgregadoNE(); generaPDFNotaEvolucion();">Descargar</button>
                                <button type="button" id="ocultaMensajeRegAgregado" class="btn btn-red" onclick="ocultaMsjAgregadoNE();">Aceptar</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div id="mensajeOkModificacionNotaEvolucion" style="display: none">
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
                                <img id="imgNotificacion" src="AppTema/images/icon-ok80.png" />
                            </div>
                        </div>
                        <div class="modal-footer">
                            <div class="col-md-12 text-center">
                                <button type="button" id="aceptar" class="btn btn-red" onclick="modificaNotaEvolucion();ocultaMensajeOkModificacionNotaEvolucion();">Aceptar</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <asp:HiddenField ID="hfRadios" runat="server" Value="0" />

    <div class="container-fluid">
        <div class="d-flex flex-wrap col-12 align-items-center">
            <div class="col-md-12 text-center text-md-center text-lg-left col-lg-4 col-xl-5">
                <h2>Nota de Evolución Médica</h2>
            </div>
            <div class="col-md-12 col-lg-8 col-xl-7 p-0">
                <uc1:WfBusquedaSocio ID="WfBusquedaSocio1" runat="server" />
            </div>

        </div>
        <div id="pnlAlta" class="panel" style="display: none">
            <!--ALTA Y MODIFICACION -->
            <div class="col-md-12">
                <fieldset class="c-ext">
                    <div class="d-flex flex-wrap">
                        <div class="spaceForm col-md-4">
                            <div class="form-group">
                                *Fecha de atención:
                                        <div class="input-append" id='dateTimePickerAtencionNotaEvolucion'>
                                            <input id="txtFechaDeAtencion" maxlength="10" class="form-control campos_importantes" placeholder="dd/mm/aaaa" disabled="disabled" />
                                            <span class='add-on'>
                                                <i data-date-icon='fa fa-calendar' data-time-icon='fa fa-clock-o in-clock'></i>
                                            </span>
                                        </div>
                            </div>
                        </div>
                        <div class="spaceForm col-md-2 d-md-flex flex-md-column align-items-md-center">
                            *Tipo de consulta:
                                <div class="col-6" id="tipoConsulta"></div>
                        </div>
                        <div class="spaceForm col-md-4">
                            <div class="form-group">
                                Próxima consulta:
                                        <div class="input-append" id='dateTimePickerConsultaNotaEvolucion'>
                                            <input id="txtProximaConsulta" maxlength="16" class="form-control" onkeyup="this.value = soloNumerosDiagonales(this.value);" placeholder="dd/mm/aaaa" />
                                            <span class='add-on'>
                                                <i id="calendarioNotaConsulta" data-date-icon='fa fa-calendar' data-time-icon='fa fa-clock-o fa-clock'></i>
                                            </span>
                                        </div>
                            </div>
                        </div>
                        <div class="d-flex flex-wrap col-md-6">
                            <div class="col-12 p-0 spaceForm">
                                *Impresión diagnóstica:
                                <textarea id="txtImpresionDiagnostico" class="form-control campos_importantes" placeholder="Ingresa la conclusión" maxlength="100"></textarea>
                            </div>
                            <div class=" col-12 p-0 spaceForm">
                                *Grupo de enfermedades:<br />
                                <select id="catalogoGrupoEnfermedades" class="form-control campos_importantes"></select>
                            </div>
                        </div>
                        <div class="col-md-6 spaceForm">
                            *Tipo de atención:
                                <div id="rblTipoDeAtencion" class="rincapacidad"></div>
                        </div>
                        <div class="d-flex flex-wrap align-items-end">
                            <div class="spaceForm col-md-4 ">
                                Nombre del trabajador:
                                <input id="txtNombreEmpleado" class="form-control" disabled="disabled" onkeyup="this.value = soloLetrasNumeros(this.value);" maxlength="50" />
                            </div>
                            <div class="spaceForm col-md-2">
                                Puesto de trabajo:
                                <input id="txtEstacionTrabajo" class="form-control" disabled="disabled" />
                                <input type="hidden" id="hidPuestoTrabajo" class="form-control" />
                            </div>
                            <div class="spaceForm col-md-2 ">
                                Edad:
                            <input id="txtEdadEmpleado" class="form-control" disabled="disabled" onkeyup="this.value = soloNumeros(this.value);" maxlength="2" />
                            </div>
                            <div class="spaceForm col-md-2 ">
                                Antigüedad empresa:
                                <input id="txtAntiguedaEnCompania" class="form-control" disabled="disabled" />
                            </div>
                            <div class="col-md-2 spaceForm">
                                Antigüedad puesto actual:
                                <input id="txtAntiguedadPosicionActual" class="form-control" disabled="disabled" />
                            </div>
                            <div class="spaceForm col-md-3">
                                Área de trabajo/Unidad operativa:
                                <input id="txtUnidadOperativa" class="form-control" disabled="disabled" />
                                <input type="hidden" id="hidIdCatLugarDeTrabajo" />
                                <input type="hidden" id="hidIdEvolucionMedica" />
                            </div>
                            <div class="spaceForm col-md-4 ">
                                Nombre del médico tratante:
                                <input id="txtNombreDoctor" class="form-control" disabled="disabled" />
                                <input id="idMedico" type="hidden" class="form-control" disabled="disabled" />
                            </div>
                            <div class="spaceForm col-md-3">
                                Cédula profesional del médico tratante:
                            <input id="txtCedulaProfesional" class="form-control" disabled="disabled" maxlength="8" />
                            </div>
                        </div>
                    </div>
                    <br />
                    <br />
                    <!---->
                    <div class="spaceForm d-flex flex-wrap col-12">

                        <div class="form-group d-flex flex-wrap col-md-6 col-sm-6">
                            <div class="form-group col-md-2 col-sm-2 col-2 no-padding text-left formulario_letras">
                                <button type="button" class="tools-nota" tooltip="SO: S - Subjetivo Aquí se consignan los datos recogidos en el interrogatorio,
                                     conjuntamente con las impresiones subjetivas del médico y las expresadas por el trabajador. 
                                    Por lo tanto son todas impresiones subjetivas, tanto del médico como del enfermo."
                                    tooltip-position="right">
                                    S
                                </button>
                                <br />
                            </div>
                            <div class="form-group col-md-10  col-sm-10  col-10">
                                <textarea id="txtSubjetivo" rows="4" onkeypress="maxMultiLineLength(this,500);" onchange="maxMultiLineLength(this,500);" onkeyup="maxMultiLineLength(this,500);"></textarea>
                            </div>
                        </div>

                        <div class="form-group d-flex flex-wrap col-md-6 col-sm-6 ">
                            <div class="form-group col-md-2 col-sm-2 col-2 no-padding  text-left formulario_letras">
                                <button type="button" class="tools-nota" tooltip="SO:O – Objetivo En este apartado se anotan los datos positivos del examen 
                                    físico y / o exámenes complementarios, si bien podrían consignarse también datos negativos que se consideren 
                                    importantes"
                                    tooltip-position="right">
                                    O
                                </button>
                            </div>
                            <div class="form-group col-md-10 col-sm-10 col-10">
                                <textarea id="txtObjetivo" rows="4" onkeypress="maxMultiLineLength(this,500);" onchange="maxMultiLineLength(this,500);" onkeyup="maxMultiLineLength(this,500);"></textarea>
                            </div>
                        </div>
                    </div>

                    <div class="d-flex flex-wrap col-md-12 col-sm-12">
                        <div class="form-group d-flex flex-wrap col-md-6 col-sm-6">
                            <div class="form-group col-md-2 col-sm-2 col-2 no-padding text-left formulario_letras">
                                <button type="button" class="tools-nota" tooltip="SO: A – Assessment (Evaluación) Una vez que se han recogido los datos a 
                                    través del interrogatorio, el examen físico y los estudios complementarios, se evalúan y se expresan 
                                    por medio del enunciado de un problema (lo que se busca lograr es un concepto y una denominación del problema).
                                    Assessment (término inglés para el cual no existe una traducción exacta) implica – además de la evaluación – la mensura, 
                                    acordándole un valor, un peso o una medida, a los datos obtenidos sobre cuya base el médico tomará alguna acción 
                                    para resolver o evaluar el problema que todos estos  definen."
                                    tooltip-position="right">
                                    A
                                </button>
                            </div>
                            <div class="form-group col-md-10 col-sm-10 col-10">
                                <textarea id="txtEvaluacion" rows="4" onkeypress="maxMultiLineLength(this,500);" onchange="maxMultiLineLength(this,500);" onkeyup="maxMultiLineLength(this,500);"></textarea>
                            </div>
                        </div>


                        <div class="form-group d-flex flex-wrap col-md-6 col-sm-6">
                            <div class="form-group col-md-2 col-sm-2 col-2 no-padding text-left formulario_letras">

                                <button type="button" class="tools-nota" tooltip="SO: P – Plan
                                    Es la planificación de las conductas que se tomarán. Existen cuatro tipos de planes:
                                        ·  Plan diagnóstico
                                        ·  Plan terapéutico
                                        ·  Plan de seguimiento
                                        ·  Plan de educación"
                                    tooltip-position="right">
                                    P
                                </button>
                                <br />
                            </div>
                            <div class="form-group col-md-10 col-sm-10 col-10">
                                <textarea id="txtPlan" rows="4" onkeypress="maxMultiLineLength(this,500);" onchange="maxMultiLineLength(this,500);" onkeyup="maxMultiLineLength(this,500);"></textarea>
                            </div>
                        </div>
                    </div>

                    <div>
                        <div class="form-group col-md-6 col-12 ">
                            <div id="pnlUploadFile">
                                <div class="row">
                                    <div class="col-md-6">
                                        <label id="lblUploadFile">Selecciona un archivo</label>
                                        <div id="subeImg">
                                            <i class="fa fa-upload" aria-hidden="true"></i>
                                            Adjuntar archivo
                                            <input id="fluUploadFile" type="file" class="form-control campos_importantes" onchange="cargaPDF(this, 'lblUploadFile');" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="form-group col-md-12 estilos_radionota ">
                            *Requiere incapacidad:
                            <div class="radioBtn">
                                <input type="radio" id="" name="rblIncapacidaEmpleado" value="0" />
                                <label>NO</label>
                            </div>
                            <div class="radioBtn">
                                <input type="radio" id="" name="rblIncapacidaEmpleado" value="1" />
                                <label>SI</label>
                            </div>


                        </div>
                        <div class="form-group col-md-6">
                            Observaciones:
                                <textarea id="txtObservaciones" class="form-control" rows="4" onkeypress="maxMultiLineLength(this,500);" onchange="maxMultiLineLength(this,500);" onkeyup="maxMultiLineLength(this,500);"></textarea>
                        </div>
                    </div>
                </fieldset>
            </div>
        </div>
    </div>
    <br />
    <div id="ConsultaImageNota" class="cargaUsuario" style="display: none">
        <img src="AppTema/images/image-colaborador-acciones.png" width="500" height="375" alt="" />
    </div>
    <div class="form-group col-md-12 estilos_radionota ">
        <div class="row btn-fin">
            <div class="col-md-12 col-12" id="camposObligatorios">
                <div class="campos-obligatorios">
                    <div></div>
                    * Campos obligatorios
                </div>
            </div>
            <div id="pnlBotonesAlta" class="col-12" style="display: none">
                <div class="centrado">
                    <button type="button" id="btnCancelar" class="btn-fin" onclick="cancelarNotaEvolucion();">Cancelar</button>
                    <button type="button" id="btnGuardar" class="btn-fin" onclick="agregarNotaEvolucion();">Guardar</button>
                </div>
            </div>
            <div class="row col-12 btn-fin">
                <div class="col-12" id="pnlBotonesModificar" style="display: none">
                    <div class="centrado">
                        <button type="button" id="btnCancelarMod" class="btn-fin" onclick="cancelarModificaNotaEvolucion();">Cancelar</button>
                        <button type="button" id="btnGuardarMod" class="btn-fin" onclick="modificacionNotaEvolucion();">Guardar</button>
                    </div>
                </div>
            </div>
            <div class="col-md-12 c-ext" id="pnlBusqueda" style="display: none">
                <br />
                <br />
                <div class="row">
                    <div class="tabla-01">
                        <table id="tablaNotaEvolucion" style="width: 100%">
                            <thead>
                                <tr>
                                    <th>Fecha de captura</th>
                                    <th>Impresión diagnostica</th>
                                    <th>Nombre del médico</th>
                                    <th>PDF Nota de evolución </th>
                                    <th>Descargar adjunto</th><%--columba para descarga de adjunto--%>
                                </tr>
                            </thead>
                        </table>
                    </div>
                </div>
            </div>
            <div class="col-md-12 c-ext" id="pnlBusquedaModificacion" style="display: none">
                <div class="row">
                    <div class="tabla-01">
                        <table id="tablaNotaEvolucionModificacion" style="width: 100%">
                            <thead>
                                <tr>
                                    <th>Fecha de captura</th>
                                    <th>Impresión diagnostica</th>
                                    <th>Nombre del médico</th>
                                    <th></th>
                                </tr>
                            </thead>
                        </table>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- FINALIZA ALTA Y MODIFICACION -->
    <!--FIN LISTADO DE CONSULTAS -->

</asp:Content>
