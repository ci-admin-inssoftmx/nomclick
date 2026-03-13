<%@ Page Title="" Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterADH.Master" CodeBehind="WfAnalisis.aspx.cs" Inherits="ADHAdmin.WfAnalisis" Culture="es-MX" UICulture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <script type="text/javascript">
         $(document).ready(function () {
             cargarFuncionesAnalisis();
         });
    </script>
    <div class="col-md-12">
        <div class="d-flex flex-wrap">
            <div class=" col-md-11">
                <h2>Diagnóstico</h2>
            </div>
            <div class="col-md-1 float-lg-right justify-content-end">
                <span class="">
                     <a href="#" id="imgExcelDiagnostico" onclick="exportarReporteDiagnostico(1);">
         <i class="fa fa-file-excel-o iconboton ml-2" style="color:#287233;" aria-hidden="true"></i></a>
<%--                    <img id="imgExcelDiagnostico" alt="reporteExcel" src="AppTema/imagenes/icon-excel.png" onclick="exportarReporteDiagnostico(1);">--%>
                </span>
            </div>
        </div>
        
    </div>
    <asp:HiddenField ID="modulo" runat="server" ></asp:HiddenField>
    <div class="col-md-12 c-ext mb-2">
        <div class="d-flex flex-wrap">
            <div class="spaceForm col-md-3">
                <label id="lblEmpresaFiltro">*Empresa:</label>
                <br />
                <select id="ddlEmpresa" class="campos_importantes" onchange="analisisOnChange.empresa();">
                    <option value="0">Seleccione</option>
                </select>
            </div>
            <div class="spaceForm col-md-3" id="div-subEmpresa">
                <label id="lblSubEmpresaFiltro">Sub-empresa:</label>
                <br />
                <select id="ddlSubEmpresa" onchange="analisisOnChange.subempresa();">
                    <option value="0">Seleccione</option>
                </select>
            </div>
            <div class="spaceForm col-md-3">
                *Centro de trabajo:
                <br />
                <select id="ddlCentroDeTrabajo" class="campos_importantes" onchange="analisisOnChange.centroDeTrabajo();">
                    <option value="0">Seleccione</option>
                </select>
            </div>
            <div class="spaceForm col-md-3">
                *Valores:
                <br />
                <select id="ddlValores" class="campos_importantes" onchange="analisisOnChange.valores();">
                    <option value="0">Seleccione</option>
                </select>
            </div>
        </div>
        <div class="d-flex flex-wrap">
            <div class="spaceForm col-md-3">
                Clasificacón:
                <br />
                <select id="ddlClasificacion" onchange="analisisOnChange.clasificacion();">
                    <option value="0">Seleccione</option>
                </select>
            </div>
        </div>
        <div id="panelDiagnostico" style="display: none;">
            <div class="row">
                <div class="tabla-01 mt-4">
                    <div id="tablaOculta" style="display: block;">
                        <table id="tablaDiagnostico" style="width: 100%;">
                            <thead>
                                <tr>
                                    <th>IdEmpleado</th>
                                    <th>No. del trabajador</th>
                                    <th>Nombre del trabajador</th>
                                    <th>Diagnóstico</th>
                                    <th>Estatus</th>
                                    <th>Actividad</th>
                                </tr>
                            </thead>
                        </table>
                    </div>
                </div>
            </div>

            <div class="d-flex flex-wrap">
                <div class="col-md-12">
                    <div class="text-center" style="display: none;">
                        <button id="btnAceptarAnalisis" type="button" class="btn btn-orange" onclick="">Aceptar</button>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div class="col-md-12 col-xs-12 mb-5" id="camposObligatorios" style="display: block">
        <div class="obligatorios">
            <div></div>
            * Campos obligatorios
        </div>
    </div>
</asp:Content>