<%@ Page Title="" Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterADH.Master" CodeBehind="WfCargasMasivas.aspx.cs" Inherits="ADHAdmin.WfCargasMasivas" Culture="es-MX" UICulture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            cargarFuncionesCargasMasivas();
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="col-md-12">
        <div class="d-flex flex-wrap">
            <div class=" col-md-11">
                <h2 class="tituloPrincipal">Carga masiva</h2>
            </div>
            <div class="mb-2 col-md-1 float-lg-right justify-content-end">
                <span class="">
                    <a href="#" id="imgExcelPlantilla" onclick="exportarPlantilla();">
                        <i class="fa fa-file-excel-o iconboton ml-2" style="color: #287233;" aria-hidden="true"></i></a>
                </span>
            </div>
        </div>
    </div>
    <asp:HiddenField ID="modulo" runat="server"></asp:HiddenField>
    <div class="col-md-12 c-ext">
        <div class="d-flex flex-wrap">
            <div class="spaceForm col-md-3">
                *Tipo de carga:
                <br />
                <select id="ddlTipoCarga" class="campos_importantes" onchange="cargasMasivasOnChange.tipoCarga();">
                    <option value="0">Seleccione</option>
                </select>
            </div>
        </div>
        <br />
        <div id="pnlProcesarArchivo">
            <div class="d-flex flex-wrap">

                <div class="col-md-12">
                    <div class="card border mb-3">
                        <div class="card-body text-primary" id="pnlSeleccionarArchivo">
                            <div class="spaceForm col-md-3 c-ext mt-2 divAdjuntarDescargarDoc">
                                <div class="text-center mb-2">
                                    <div class="adjuntarDescargarDoc">
                                        <img src="AppTema/images/clip.svg" />
                                        <button type="button" class="btn btn-red m-2" onclick="controlarCargaDeArchivos(1);">Adjuntar archivo</button>
                                        <input id="btnSeleccionarArchivo" type="file" class=" btn btn-secondary" style="display: none;" />
                                        <label id="lblSeleccionarArchivo" />
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-12 mt-4">
                                <div class="text-center d-flex flex-column align-items-center">
                                    <label class="text-center text-dark mt-2">En caso de tener un archivo en formato TXT o CSV o de cualquier otra herramienta, será necesario exportarlo a EXCEL antes de poderlo usar.</label>
                                </div>
                            </div>
                        </div>
                        <%--                        <div class="card-body text-primary" id="pnlSeleccionarArchivo">
                            <div class="text-center">
                                <img src="AppTema/images/clip.svg" class="subir mb-2" alt="..." />
                            </div>
                            <div class="col-md-12 mt-4">
                                <div class="text-center d-flex flex-column align-items-center">
                                    <label id="lblSeleccionarArchivo" class="btn btn-orange ml-4">Seleccionar archivo</label>
                                    <input id="btnSeleccionarArchivo" type="file" accept="application/vnd.ms-excel,application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" class="inputPoliticas btn btn-secondary" onchange="seleccionarArchivoCargaMasiva();" />
                                    <label class="text-center text-dark mt-2">En caso de tener un archivo en formato TXT o CSV o de cualquier otra herramienta, será necesario exportarlo a EXCEL antes de poderlo usar.</label>
                                </div>

                            </div>
                        </div>--%>
                        <div class="mt-4" id="pnlResultadoValidacion" style="display: none">
                            <div class="col-md-12 d-flex flex-wrap">
                                <div class="col-md-4 p-0">
                                    <h6 class="text-center">MOVIMIENTOS DE ALTA</h6>

                                    <div class="col-md-12 mt-2 row">
                                        <div class="col-md-8 text-right">Total de registros leídos:</div>
                                        <div class="col-md-3 p-md-0  listaCargamasiva" id="lblRegistrosLeidosAlta"></div>
                                    </div>
                                    <div class="col-md-12 mt-2 row">
                                        <div class="col-md-8 text-right">Total de registros con error:</div>
                                        <div class="col-md-3 p-md-0  listaCargamasiva" id="lblRegistrosIncorrectosAlta"></div>
                                    </div>
                                    <div class="col-md-12 mt-2 row">
                                        <div class="col-md-8 text-right">Total de registros correctos:</div>
                                        <div class="col-md-3 p-md-0  listaCargamasiva" id="lblRegistrosCorrectosAlta"></div>
                                    </div>
                                    <div class="col-md-12 mt-2 row">
                                        <div class="col-md-8 text-right">Hora inicial de procesamiento:</div>
                                        <div class="col-md-3 p-md-0 listaCargamasiva" id="lblHoraInicioAlta"></div>
                                    </div>
                                    <div class="col-md-12 mt-2 row">
                                        <div class="col-md-8 text-right">Hora final de procesamiento:</div>
                                        <div class="col-md-3 p-md-0 listaCargamasiva" id="lblHoraFinAlta"></div>
                                    </div>
                                    <div class="col-md-12 mt-2 row">
                                        <div class="col-md-8 text-right">Tiempo total de procesamiento:</div>
                                        <div class="col-md-3 p-md-0 listaCargamasiva" id="lblTiempoTotalAlta"></div>
                                    </div>
                                    <div class="col-md-12 mt-2 row">
                                        <div class="col-md-8 text-right">Fecha de procesamiento:</div>
                                        <div class="col-md-3 p-md-0 listaCargamasiva" id="lblFechaAlta"></div>
                                    </div>
                                    <div class="d-flex justify-content-center mt-2" id="pnlDescargarErroresAlta" style="display: none !important;">
                                        <p class="text-muted">Archivo con errores detallados:</p>
                                        &nbsp;<a class="ml-1 mr-4 text-primary font-weight-bold" href="#" onclick="exportarReporteCargaMasiva(1);">Descargar</a>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="mt-4" id="pnlResultadoCarga" style="display: none;">
                            <div class="d-flex flex-wrap justify-content-center">
                                <div class="col-6 text-right p-0">
                                    <p class="mt-3">Total de registros actualizados:</p>
                                    <p class="mt-3">Total de registros creados:</p>
                                    <p class="mt-3">Total de registros no procesados:</p>
                                </div>
                                <div class="col-6 text-left p-0">
                                    <h6 class="mainColor m-3" id="lblRegistrosActualizados"></h6>
                                    <h6 class="mainColor m-3" id="lblRegistrosCreados"></h6>
                                    <h6 class="mainColor m-3" id="lblRegistrosNoProcesados"></h6>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div id="pnlDuplicados" style="display: none;">
            <h4 class="text-center font-weight-normal mb-1 mt-3">Se han encontrado <span class="textoTipoCarga"></span> duplicad<span class="textoUnionGenero"></span>s</h4>

            <div class="row">
                <div class="tabla-01 mt-4">
                    <div id="tablaOculta" style="display: block;">
                        <table id="tablaDuplicadosCargasMasivas" style="width: 100%;">
                            <thead>
                                <tr>
                                    <th>No.</th>
                                    <th>Nombre Empresa</th>
                                    <th>Centro Trabajo</th>
                                    <th>Calle y No. exterior</th>
                                    <th>C.P.</th>
                                    <th></th>
                                </tr>
                            </thead>
                        </table>
                    </div>
                </div>
            </div>

            <div class="d-flex flex-wrap">
                <div class="col-md-4"></div>
                <div class="col-md-8">

                    <div class="spaceForm col-md-12">
                        <input type="radio" id="proceso1" name="radioDuplicados" value="1" checked="checked" />&nbsp;Reemplazar información de l<span class="textoUnionGenero"></span>s <span class="textoTipoCarga"></span> duplicad<span class="textoUnionGenero"></span>s
                        <br />
                        &nbsp;<label class="text-muted">Todos los datos serán reemplazados y la información anterior de l<span class="textoUnionGenero"></span>s <span class="textoTipoCarga"></span> se perderá.</label>
                    </div>
                    <div class="spaceForm col-md-12">
                        <input type="radio" id="proceso2" name="radioDuplicados" value="2" />&nbsp;Conservar la información existente y crear un nuevo registro con los datos duplicados
                        <br />
                        &nbsp;<label class="text-muted">Al crear un nuevo registro, se modificará ligeramente el nombre de l<span class="textoUnionGenero"></span>s <span class="textoTipoCarga"></span> y se agregará al final del nombre, un número consecutivo.</label>
                    </div>
                    <div class="spaceForm col-md-12">
                        <input type="radio" id="proceso3" name="radioDuplicados" value="3" />&nbsp;No procesar lo duplicados
                        <br />
                        &nbsp;<label class="text-muted">NO afectará a la información actual y tampoco se tomará en cuenta est<span class="textoUnionGenero"></span>s <span class="textoTipoCarga"></span> duplicados.</label>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div class="col-md-12 col-xs-12" id="camposObligatorios" style="display: none">
        <div class="obligatorios">
            <div></div>
            * Campos obligatorios
        </div>
    </div>

    <div class="d-flex flex-wrap">
        <div class="col-md-12 text-center">
            <div class="centrado mt-4 mb-5">
                <button id="btnCancelar" type="button" class="btn btn-orange ml-4" onclick="limpiarTipoCarga();limpiarFormularioCargaMasiva();">Cancelar</button>
                <button id="btnValidar" type="button" class="btn btn-orange ml-4" onclick="validarArchivoCargaMasiva();">Comprobar carga</button>
                <button id="btnConfirmar" type="button" class="btn btn-orange ml-4" onclick="confirmarCargaMasiva();" style="display: none;">Confirmar Carga</button>
                <button id="btnProcesar" type="button" class="btn btn-orange ml-4" onclick="guardarRegistrosDuplicadosCargaMasiva();" style="display: none;">Procesar</button>
                <button id="btnOtraCarga" type="button" class="btn btn-orange ml-4" onclick="limpiarTipoCarga();otraCargaMasiva();" style="display: none;">Realizar otra Carga</button>
            </div>
        </div>
    </div>



    <div id="pnlMensajeConfirmarCarga" style="display: none">
        <div class="proteccion"></div>
        <div class="alert_general">
            <div class="contenido-ventana">
                <div class="" role="document">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h4 class="modal-title"></h4>
                        </div>
                        <div class="modal-body">
                            <p class="text-dark">
                                <span id="textoConfirmarCarga"></span>
                            </p>
                            <h6 class="text-muted text-center mt-2 mx-4">
                                <span id="notaConfirmarCarga"></span>
                            </h6>
                            <div class="modal-img">
                                <img src="AppTema/images/icon-cargando80.png" />
                            </div>
                        </div>

                        <div class="modal-footer no-padding">
                            <div class="col-md-12 text-center centrado">
                                <button type="button" class="btn btn-default" onclick="ocultarMensajeConfirmacionCarga();">Cancelar</button>
                                <button type="button" class="btn btn-red ml-5 w-106" onclick="ocultarMensajeConfirmacionCarga();guardarRegistrosCargaMasiva();">Sí, seguro</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
