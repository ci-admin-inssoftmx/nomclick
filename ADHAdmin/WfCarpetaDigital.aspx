<%@ Page Title="" Language="C#" MasterPageFile="~/MasterADH.Master" AutoEventWireup="true" CodeBehind="WfCarpetaDigital.aspx.cs" Inherits="ADHAdmin.WfCarpetaDigital" Culture="es-MX" UICulture="es-Mx" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" src="https://www.gstatic.com/charts/loader.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jspdf/1.3.5/jspdf.min.js"></script>
    <script src="AppTema/js/plugins/html2pdf/html2pdf.bundle.min.js"></script>
    <script type="text/javascript">
        google.charts.load('current', {
            packages: ['bar', 'corechart', 'table'],
        });

        google.charts.setOnLoadCallback(drawResultadosGrafica);

        function drawResultadosGrafica() {
        }
        $(document).ready(function () {
            cargarFuncionesCarpeta();
        });
    </script>
    <asp:HiddenField ID="modulo" runat="server" Value="0" />
    <asp:HiddenField ID="rolAcceso" runat="server" Value="0"></asp:HiddenField>
    <%--Titulo de Modulo--%>
    <div class="col-md-12">
        <input id="idCentrosDeTrabajo" type="hidden" />
        <input id="idTipoReporte" type="hidden" />
        <input id="banderaReporteListo" value="0" type="hidden" />

        <h2>Carpeta digital</h2>

        <div class="col-md-12 c-ext">
            <div class="col-12 p-0 d-flex flex-wrap">

                <div class="col-xl-10 col-lg-11 p-0 d-flex flex-wrap">
                    <div class="spaceForm minHeight71 col-xl-2 col-lg-6 col-md-6 col-xs-12">
                        Empresa:
                        <br />
                        <select id="ddlEmpresa" class="campos_importantes" onchange="carpetaOnChange.empresa();">
                            <option value="0">Seleccione</option>
                        </select>

                    </div>

                    <div class="spaceForm minHeight71 col-xl-2 col-lg-6 col-md-6 col-xs-12" id="div-subEmpresa">
                        Sub-empresa:
                        <br />
                        <select id="ddlSubEmpresa" onchange="carpetaOnChange.subempresa();">
                            <option value="0">Seleccione</option>
                        </select>

                    </div>

                    <div class="spaceForm minHeight71 col-xl-2 col-lg-4 col-md-4 col-xs-12">
                        Centro de trabajo:
                        <br />
                        <select id="ddlCentroDeTrabajo" onchange="carpetaOnChange.centroDeTrabajo();">
                            <option value="0">Seleccione</option>
                        </select>

                    </div>

                    <div class="spaceForm minHeight71 col-xl-3 col-lg-4 col-md-4 col-xs-12">
                        *Ciclo de evaluación:
                        <br />
                        <select id="ddlCicloEvaluacion" class="campos_importantes" onchange="carpetaOnChange.cicloEvaluacion();">
                            <option value="0">Seleccione</option>
                        </select>

                    </div>

                    <div class="spaceForm minHeight71 col-xl-3 col-lg-4 col-md-4 col-xs-12">
                        *Alcance:
                        <br />
                        <select id="ddlAlcance" class="campos_importantes" onchange="">
                            <option value="0">Seleccione</option>
                        </select>

                    </div>


                </div>

                <div class="col-xl-2 col-lg-1 p-0 d-flex justify-content-around flex-wrap align-items-center">
                    <a id="excelResumenEjecutivo" class="spaceForm minHeight71">
                        <svg xmlns="http://www.w3.org/2000/svg" width="40" height="40" viewBox="0 0 63.79 65.173" onclick="fn_generarReporteEjecutivo();">
                            <defs>
                                <style type="text/css">
                                    .a {
                                        fill: #89898a;
                                    }
                                </style>
                            </defs><g transform="translate(-1625.361 -319.844)"><path class="a" d="M1682.331,300.172h-22.478v7.48h7.436v5.091h-7.436v4.975h7.36v5.014h-7.36v5.013h7.36v5.014h-7.36v5.014h7.36v5.012h-7.36v7.52h22.478a2.126,2.126,0,0,0,2.056-2.181V302.353a2.126,2.126,0,0,0-2.056-2.181m-2.851,42.613h-9.814v-5.014h9.814Zm0-10.026h-9.814v-5.014h9.814Zm0-10.026h-9.814v-5.014h9.814Zm0-10.028h-9.814v-5.014h9.814Z" transform="translate(4.764 27.191)" /><path class="a" d="M1631.361,301.957v50.692l36.8,7.239V294.715Zm23.278,38.079-4.281-8.27a7.394,7.394,0,0,1-.5-1.7h-.068a12.942,12.942,0,0,1-.573,1.772l-4.3,8.2h-6.67l7.92-12.694-7.246-12.7h6.811l3.553,7.612a13.5,13.5,0,0,1,.745,2.141h.069q.209-.744.78-2.214l3.95-7.542h6.237l-7.453,12.589,7.661,12.8Z" transform="translate(-6 25.129)" /></g></svg>
                    </a>
                    <a class="spaceForm minHeight71">
                        <svg xmlns="http://www.w3.org/2000/svg" width="40" height="40" viewBox="0 0 55.06 63.521" onclick="fn_exportPDF();">
                            <defs>
                                <style type="text/css">
                                    .a {
                                        fill: #89898a;
                                    }
                                </style>
                            </defs><g transform="translate(-1747.1 -318.445)"><path class="a" d="M1731.624,318.071c0-1.71-1.163-2.731-3.215-2.731a6.869,6.869,0,0,0-1.7.165V321a6.152,6.152,0,0,0,1.375.11c2.189,0,3.54-1.131,3.54-3.037" transform="translate(30.023 32.921)" /><path class="a" d="M1740,315.38a8.4,8.4,0,0,0-1.864.165v12.17a7.317,7.317,0,0,0,1.433.084c3.727.026,6.157-2.069,6.157-6.513.028-3.865-2.188-5.907-5.726-5.907" transform="translate(34.342 32.936)" /><path class="a" d="M1771.294,316.42H1769.8v-7.359a.946.946,0,0,0-.014-.139,1.239,1.239,0,0,0-.289-.806l-11.987-13.99-.01-.01a1.232,1.232,0,0,0-.242-.208c-.026-.018-.052-.032-.08-.048a1.27,1.27,0,0,0-.24-.1c-.024-.007-.044-.017-.066-.023a1.188,1.188,0,0,0-.28-.034h-29.46a2.468,2.468,0,0,0-2.439,2.491V316.42H1723.2a3.523,3.523,0,0,0-3.484,3.56V338.5a3.523,3.523,0,0,0,3.484,3.56h1.492v12.673a2.469,2.469,0,0,0,2.439,2.492h40.229a2.468,2.468,0,0,0,2.439-2.492V342.056h1.492a3.523,3.523,0,0,0,3.485-3.56V319.982a3.523,3.523,0,0,0-3.485-3.562m-44.16-20.229h28.241v12.745a1.233,1.233,0,0,0,1.219,1.246h10.769v6.24h-40.229Zm29.93,33.146c0,3.562-1.269,6.017-3.027,7.535-1.915,1.629-4.833,2.4-8.4,2.4a34.994,34.994,0,0,1-4.674-.276v-18.27a36.221,36.221,0,0,1,5.565-.386c3.456,0,5.7.635,7.455,1.987,1.889,1.436,3.078,3.726,3.078,7.009m-31.793,9.742V320.727a33.2,33.2,0,0,1,5.565-.386c2.538,0,4.348.5,5.563,1.492a5.479,5.479,0,0,1,1.943,4.3,6.009,6.009,0,0,1-1.674,4.416,8.326,8.326,0,0,1-5.915,1.959,10.133,10.133,0,0,1-1.4-.084v6.652h-4.078Zm42.092,14.975h-40.229v-12h40.229Zm3.533-30.126h-7v4.249h6.536V331.6H1763.9v7.479h-4.131v-18.6H1770.9Z" transform="translate(27.382 24.745)" /></g></svg>
                    </a>
                </div>


            </div>
        </div>


        <div class="container-fluid">
            <div class="row">


                <div class="col-md-12">
                    <div class="col-md-12 p-0">
                        <div class="row">
                            <%--contenedor de graficas--%>
                            <div class="col-md-12 mt-4 p-0">
                                <div class="row">

                                    <div class="p-0 navContainerClinica col-3 col-lg-12 navClinicaTabs-overflow">
                                        <!-- Tabs -->
                                        <nav>
                                            <div class="nav nav-tabs hitoriaClinicaTabs" role="tablist">
                                                <a class="col-12 p-0 col-lg-1 nav-item nav-link active borderCd" id="" data-toggle="tab" href="" role="tab" aria-controls="" aria-selected="true" onclick="tabTipoReporte(1)">
                                                    <div class="navClinica d-flex flex-wrap align-items-center justify-content-center">
                                                        <svg xmlns="http://www.w3.org/2000/svg" width="60" height="60" viewBox="0 0 157.523 157.523">
                                                            <defs>
                                                            </defs><g transform="translate(-441.971 -443.741)"><g transform="translate(-1058.475 201.694)"><rect class="b" width="5.081" height="5.081" transform="translate(1515.69 384.326)" /><rect class="b" width="5.081" height="5.081" transform="translate(1525.853 384.326)" /><rect class="b" width="5.081" height="5.081" transform="translate(1536.016 384.326)" /><rect class="b" width="20.326" height="5.081" transform="translate(1622.399 384.326)" /><path class="b" d="M1652.887,374.163V290.32a12.718,12.718,0,0,0-12.7-12.7h-7.622a35.57,35.57,0,1,0-71.14,0h-43.191a12.718,12.718,0,0,0-12.7,12.7v83.843h-5.081v12.7a12.718,12.718,0,0,0,12.7,12.7h132.116a12.718,12.718,0,0,0,12.7-12.7v-12.7Zm-12.7-91.465a7.632,7.632,0,0,1,7.622,7.622v83.843h-5.081v-81.3a5.087,5.087,0,0,0-5.082-5.082h-6.58a35.29,35.29,0,0,0,1.092-5.081Zm-72.2-14.418,26.967,11.237,9.233,27.7a30.441,30.441,0,0,1-36.2-38.933Zm41.027,37.347L1599.9,278.3l20.35-20.352a30.431,30.431,0,0,1-11.242,47.676Zm-12.015-58.5a30.351,30.351,0,0,1,19.668,7.229l-20.26,20.259L1569.949,263.6a30.494,30.494,0,0,1,27.043-16.469Zm-86.383,43.192a7.632,7.632,0,0,1,7.622-7.622h43.6a35.013,35.013,0,0,0,1.092,5.081h-42.15a5.087,5.087,0,0,0-5.081,5.082v81.3h-5.081Zm142.278,96.546a7.632,7.632,0,0,1-7.622,7.622H1513.149a7.632,7.632,0,0,1-7.622-7.622v-7.622h52.344a19.742,19.742,0,0,0,13.28,5.082h16.115a19.74,19.74,0,0,0,13.28-5.082h32.016v-5.081h-34.081l-.744.744a14.709,14.709,0,0,1-10.473,4.337h-16.115a14.713,14.713,0,0,1-10.474-4.337l-.741-.744h-39.163v-81.3H1564.9a35.493,35.493,0,0,0,64.177,0h8.562v86.383h15.244Zm0,0" /><path class="b" d="M1624.94,348.756a7.577,7.577,0,0,0-4.221,1.283l-8.863-6.646a7.526,7.526,0,0,0,.38-2.259,7.623,7.623,0,1,0-14.795,2.485L1583.212,355a7.467,7.467,0,0,0-8.55.373l-10.956-7.3a7.447,7.447,0,0,0,.257-1.858,7.622,7.622,0,1,0-15.244,0,7.447,7.447,0,0,0,.257,1.858l-10.956,7.3a7.541,7.541,0,0,0-4.545-1.54,7.622,7.622,0,1,0,7.622,7.622,7.434,7.434,0,0,0-.257-1.857l10.956-7.3a7.481,7.481,0,0,0,9.09,0l10.956,7.3a7.453,7.453,0,0,0-.257,1.857,7.622,7.622,0,0,0,15.244,0,7.531,7.531,0,0,0-.449-2.484l14.23-11.385a7.523,7.523,0,0,0,8.225-.117l8.863,6.646a7.53,7.53,0,0,0-.38,2.259,7.622,7.622,0,1,0,7.622-7.622ZM1533.475,364a2.54,2.54,0,1,1,2.541-2.541,2.546,2.546,0,0,1-2.541,2.541Zm22.866-15.244a2.541,2.541,0,1,1,2.541-2.541,2.546,2.546,0,0,1-2.541,2.541ZM1579.207,364a2.54,2.54,0,1,1,2.541-2.541,2.545,2.545,0,0,1-2.541,2.541Zm25.407-20.325a2.541,2.541,0,1,1,2.541-2.541,2.546,2.546,0,0,1-2.541,2.541Zm20.326,15.244a2.541,2.541,0,1,1,2.54-2.541,2.546,2.546,0,0,1-2.54,2.541Zm0,0" /><path class="b" d="M1566.5,297.942h-40.651v35.57H1566.5Zm-5.082,30.488h-30.488V303.023h30.488Zm0,0" /><rect class="b" width="20.326" height="5.081" transform="translate(1536.016 308.105)" /><rect class="b" width="20.326" height="5.081" transform="translate(1536.016 318.268)" /><rect class="b" width="5.081" height="5.081" transform="translate(1571.585 323.349)" /><rect class="b" width="50.814" height="5.081" transform="translate(1581.748 323.349)" /></g>
                                                            </g></svg>
                                                        <p class="navClinica-text m-0">Reporte Ejecutivo</p>
                                                    </div>
                                                </a>
                                                <a class="col-12 p-0 ml-1 col-lg-1 nav-item nav-link  borderCd" id="" data-toggle="tab" href="" role="tab" aria-controls="" aria-selected="true" onclick="tabTipoReporte(2)">
                                                    <div class="navClinica d-flex flex-wrap align-items-center justify-content-center">
                                                        <svg xmlns="http://www.w3.org/2000/svg" width="60" height="60" xmlns:xlink="http://www.w3.org/1999/xlink" viewBox="0 0 511 399.71">
                                                            <defs>
                                                                <style type="text/css">
                                                                    .cls-1 {
                                                                        fill: none;
                                                                    }
                                                                </style>
                                                                <clipPath id="clip-path" transform="translate(0 -0.96)">
                                                                    <rect class="b" width="511" height="401" />
                                                                </clipPath>
                                                            </defs><title>Recurso 1</title><g id="Capa_2" data-name="Capa 2"><g id="Capa_1-2" data-name="Capa 1"><g id="Grupo_6922" data-name="Grupo 6922"><g id="Grupo_6921" data-name="Grupo 6921"><g class="b"><g id="Grupo_6920" data-name="Grupo 6920"><path id="Trazado_3362" data-name="Trazado 3362" class="cls-3" d="M504.42,213.94a28.74,28.74,0,0,0-21.91-10h-1.65V93.21c0-22.57-18.91-40.93-42.16-40.93H182.58a9.2,9.2,0,0,1-8.25-5.07l-15.26-31.3A27.09,27.09,0,0,0,134.77,1H58c-14.83,0-26.9,11.72-26.9,26.11V204H28.49a28.73,28.73,0,0,0-22,10,26.93,26.93,0,0,0-6,22.81L29.39,383.34A21.86,21.86,0,0,0,51,400.67H460.88a21.85,21.85,0,0,0,21.64-17.46l28-146.55a27,27,0,0,0-6.1-22.72ZM51,27.07A6.85,6.85,0,0,1,58,20.33h76.8A7,7,0,0,1,141,24.19L156.29,55.5a29.3,29.3,0,0,0,26.3,16.16H438.7c12.24,0,22.21,9.66,22.21,21.55V204H449.79V129.75c0-19.3-16.17-35-36.06-35H98c-19.88,0-36.05,15.7-36.05,35V204H51V27.07ZM398.58,204H112V163.15a6.12,6.12,0,0,1,6.2-6H392.39a6.11,6.11,0,0,1,6.19,6V204Zm31.25,0H418.54V163.15c0-14-11.73-25.39-26.15-25.39H118.14c-14.42,0-26.16,11.4-26.16,25.39V204h-10v-74.2A15.88,15.88,0,0,1,98,114.14h315.7a15.88,15.88,0,0,1,16.1,15.62Zm61.06,29.16h0l-28,146.55a2,2,0,0,1-2,1.62H51a2,2,0,0,1-2-1.6L20.12,233.16a8,8,0,0,1,1.8-6.81,8.45,8.45,0,0,1,6.58-3h454a8.5,8.5,0,0,1,6.56,3A8,8,0,0,1,490.89,233.12Z" transform="translate(0 -0.96)" /></g>
                                                            </g>
                                                            </g>
                                                                <path id="Trazado_3363" data-name="Trazado 3363" class="b" d="M317.79,172.57H139.89a10,10,0,1,0,0,20h177.9a10,10,0,0,0,0-20Z" transform="translate(0 -0.96)" />
                                                                <path id="Trazado_3364" data-name="Trazado 3364" class="b" d="M365.26,172.57a10,10,0,0,0,0,20h0a10,10,0,0,0,0-20Z" transform="translate(0 -0.96)" />
                                                            </g>
                                                            </g>
                                                            </g></svg>
                                                        <p class="navClinica-text m-0">Reporte Evidencias</p>
                                                    </div>
                                                </a>

                                            </div>
                                        </nav>
                                        <!-- Tabs -->
                                    </div>

                                    <!-- Subtabs -->
                                    <div id="contenedorArbol" class="hitoriaClinicaSubTabs col-9 col-lg-12" style="display: block">
                                        <div class="tab-content" id="">
                                            <div class="d-flex flex-wrap">

                                                <div class="col-md-12 col-lg-3 mt-m-0 mt-4">
                                                    <div class="col-md-12 c-ext">
                                                        <div class="d-flex">
                                                            <%-- contenedor de filtros --%>
                                                            <div class="col-md-12 ">
                                                                <br />
                                                                <div class="contenscroll" id="tree"></div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <!-- Identificacion -->
                                                <div class="c-ext mt-4 col-md-12 col-lg-9 mb-5">
                                                    <div class="d-flex flex-wrap">
                                                        <div class="col-md-2"></div>
                                                        <div class="col-md-8">
                                                            <div class="card border mb-3">
                                                                <div class="card-body text-primary">
                                                                    <div class="text-center">

                                                                        <svg xmlns="http://www.w3.org/2000/svg" width="200" height="200" viewBox="0 0 157.523 157.523">
                                                                            <defs>
                                                                                <style type="text/css">
                                                                                    .c {
                                                                                        fill: #000;
                                                                                    }
                                                                                </style>
                                                                            </defs><g transform="translate(-441.971 -443.741)"><g transform="translate(-1058.475 201.694)"><rect class="c" width="5.081" height="5.081" transform="translate(1515.69 384.326)" /><rect class="c" width="5.081" height="5.081" transform="translate(1525.853 384.326)" /><rect class="c" width="5.081" height="5.081" transform="translate(1536.016 384.326)" /><rect class="c" width="20.326" height="5.081" transform="translate(1622.399 384.326)" /><path class="c" d="M1652.887,374.163V290.32a12.718,12.718,0,0,0-12.7-12.7h-7.622a35.57,35.57,0,1,0-71.14,0h-43.191a12.718,12.718,0,0,0-12.7,12.7v83.843h-5.081v12.7a12.718,12.718,0,0,0,12.7,12.7h132.116a12.718,12.718,0,0,0,12.7-12.7v-12.7Zm-12.7-91.465a7.632,7.632,0,0,1,7.622,7.622v83.843h-5.081v-81.3a5.087,5.087,0,0,0-5.082-5.082h-6.58a35.29,35.29,0,0,0,1.092-5.081Zm-72.2-14.418,26.967,11.237,9.233,27.7a30.441,30.441,0,0,1-36.2-38.933Zm41.027,37.347L1599.9,278.3l20.35-20.352a30.431,30.431,0,0,1-11.242,47.676Zm-12.015-58.5a30.351,30.351,0,0,1,19.668,7.229l-20.26,20.259L1569.949,263.6a30.494,30.494,0,0,1,27.043-16.469Zm-86.383,43.192a7.632,7.632,0,0,1,7.622-7.622h43.6a35.013,35.013,0,0,0,1.092,5.081h-42.15a5.087,5.087,0,0,0-5.081,5.082v81.3h-5.081Zm142.278,96.546a7.632,7.632,0,0,1-7.622,7.622H1513.149a7.632,7.632,0,0,1-7.622-7.622v-7.622h52.344a19.742,19.742,0,0,0,13.28,5.082h16.115a19.74,19.74,0,0,0,13.28-5.082h32.016v-5.081h-34.081l-.744.744a14.709,14.709,0,0,1-10.473,4.337h-16.115a14.713,14.713,0,0,1-10.474-4.337l-.741-.744h-39.163v-81.3H1564.9a35.493,35.493,0,0,0,64.177,0h8.562v86.383h15.244Zm0,0" /><path class="c" d="M1624.94,348.756a7.577,7.577,0,0,0-4.221,1.283l-8.863-6.646a7.526,7.526,0,0,0,.38-2.259,7.623,7.623,0,1,0-14.795,2.485L1583.212,355a7.467,7.467,0,0,0-8.55.373l-10.956-7.3a7.447,7.447,0,0,0,.257-1.858,7.622,7.622,0,1,0-15.244,0,7.447,7.447,0,0,0,.257,1.858l-10.956,7.3a7.541,7.541,0,0,0-4.545-1.54,7.622,7.622,0,1,0,7.622,7.622,7.434,7.434,0,0,0-.257-1.857l10.956-7.3a7.481,7.481,0,0,0,9.09,0l10.956,7.3a7.453,7.453,0,0,0-.257,1.857,7.622,7.622,0,0,0,15.244,0,7.531,7.531,0,0,0-.449-2.484l14.23-11.385a7.523,7.523,0,0,0,8.225-.117l8.863,6.646a7.53,7.53,0,0,0-.38,2.259,7.622,7.622,0,1,0,7.622-7.622ZM1533.475,364a2.54,2.54,0,1,1,2.541-2.541,2.546,2.546,0,0,1-2.541,2.541Zm22.866-15.244a2.541,2.541,0,1,1,2.541-2.541,2.546,2.546,0,0,1-2.541,2.541ZM1579.207,364a2.54,2.54,0,1,1,2.541-2.541,2.545,2.545,0,0,1-2.541,2.541Zm25.407-20.325a2.541,2.541,0,1,1,2.541-2.541,2.546,2.546,0,0,1-2.541,2.541Zm20.326,15.244a2.541,2.541,0,1,1,2.54-2.541,2.546,2.546,0,0,1-2.54,2.541Zm0,0" /><path class="c" d="M1566.5,297.942h-40.651v35.57H1566.5Zm-5.082,30.488h-30.488V303.023h30.488Zm0,0" /><rect class="c" width="20.326" height="5.081" transform="translate(1536.016 308.105)" /><rect class="c" width="20.326" height="5.081" transform="translate(1536.016 318.268)" /><rect class="c" width="5.081" height="5.081" transform="translate(1571.585 323.349)" /><rect class="c" width="50.814" height="5.081" transform="translate(1581.748 323.349)" /></g>
                                                                            </g></svg>
                                                                    </div>
                                                                    <div class="col-md-12 mt-4">
                                                                        <div class="text-center d-flex flex-column align-items-center">
                                                                            <button type="button" id="btnReporteEjecutivo" class="btn btn-red" onclick="creaReporteCarpetaDigital(1)" style="display: none">Generar Reporte Ejecutivo</button>
                                                                            <button type="button" id="btnReporteEvidencias" class="btn btn-red" onclick="creaReporteCarpetaDigital(2)" style="display: none">Generar Reporte Evidencias</button>

                                                                        </div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                    </div>
                                    <!-- Subtabs -->
                                </div>
                            </div>
                        </div>
                    </div>

                </div>
            </div>
        </div>
    </div>
    <%--  Mensajes de tipo de reporte --%>
    <div id="mensajeTipoReporte" style="display: none">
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
                                <span>¿Que tipo de reporte deseas generar?</span>
                            </p>
                            <div class="modal-img">
                                <img id="imgNotificacionSeguro" src="AppTema/images/icon-cargando80.png" />
                            </div>
                        </div>

                        <div class="modal-footer">
                            <div class="col-md-12 text-center">
                                <button type="button" class="btn w-106 btn-gray m-r-20" onclick="creaReporteCarpetaDigital(2);">Reporte detallado</button>
                                <button type="button" class="btn btn-red" onclick="creaReporteCarpetaDigital(1);">Reporte ejecutivo</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="col-md-12">
        <div id="contenedorGraficasReporteEjecutivo" class="c-ext mt-4 col-md-12 " style="display: none">

            <%--graficas generales --%>
            <%--Acontecimiento traumatico severo--%>
            <div id="creacionReporteEjecutivo" class="d-flex flex-wrap whitebackground">
            </div>

            <%-- termina graficas generales --%>
            <div id="tablasCarpetaDigital" style="width: 100%; height: 100%;">
            </div>
        </div>

        <div id="contenedorReporteEvidencias" class="c-ext mt-4 col-md-12 pb-5" style="display: none; padding: 0 10px;">
        </div>

        <div class="d-flex flex-wrap mt-4">
            <div class="col-md-12 mb-5" id="btnOtraConsultaReporte" style="display: none;">
                <div class="text-center d-flex flex-column align-items-center">
                    <button type="button" class="btn btn-red" onclick="generaNuevaConsultaReporte()">Realizar otra consulta</button>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

