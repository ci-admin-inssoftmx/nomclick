<%@ Page Title="" Language="C#" MasterPageFile="~/MasterADH.Master" AutoEventWireup="true" CodeBehind="WfReporteMediciones.aspx.cs" Inherits="ADHAdmin.WfReporteMediciones" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="AppTema/js/RangoFecha/css/daterangepicker.css" rel="stylesheet" />

    <script src="AppTema/js/base64.js"></script>
    <script type="text/javascript" src="https://www.gstatic.com/charts/loader.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jspdf/1.3.5/jspdf.min.js"></script>

    <!--Para los tree-->
    <script src="https://unpkg.com/gijgo@1.9.11/js/gijgo.min.js" type="text/javascript"></script>
    <link href="https://unpkg.com/gijgo@1.9.11/css/gijgo.min.css" rel="stylesheet" type="text/css" />
    <link href="bootstrap-treeview.min.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript">
        google.charts.load('current', { 'packages': ['corechart'] });
        google.charts.load('current', { 'packages': ['bar'] });
        google.charts.setOnLoadCallback(drawResultadosGrafica);

        function drawResultadosGrafica() { }
        $(document).ready(function () {
            obtenerInfoArbolMediciones();
        });

    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="col-md-12 d-flex">
        <div class="col-md-10">
            <h2>Reporte de mediciones</h2>
            <br />
        </div>
        <div class="col-md-2 float-right  justify-content-end">
            <a id="btnGuardarPdf" onclick="btnGuardarPdfMediciones();"><i class="fa fa-file-pdf-o iconboton mr-2" aria-hidden="true"></i></a>
            <a id="btnGuardarExel" onclick="btnGuardarExcelMediciones('tablaReportesMediciones');"><i class="fa fa-file-excel-o iconboton ml-2" aria-hidden="true"></i></a>
        </div>
    </div>

    <div class="container-fluid">
        <div class="row">
            <div class="col-md-4">
                <div class="col-md-12 c-ext">
                    <div class="row">
                        <%-- Rango de fechas --%>
                        <div class="col-12">
                            Rango de Fechas:
                             <input type="text" class="datetimerange" id="dateTimePickerRangeMediciones" value="" />
                        </div>
                        <br />
                        <!--Desplegableen genero y tipo-->
                        <div class="col-md-10">
                            <br />
                            *Género:
                            <select id="ddlGeneroMediciones" name="ddlCategoria" class="form-control campos_importantes">
                                <option value="">Seleccione:</option>
                                <option value="1">Masculino</option>
                                <option value="0">Femenino</option>
                                <option value="1,0">Ambos</option>
                            </select>

                        </div>
                        <br />
                        <div class="col-md-12 ">
                            <br />
                            <div class="contenscroll" id="tree"></div>
                        </div>
                    </div>
                </div>
            </div>

            <!--CONTENEDOR GRAFICAS-->
            <div class="col-md-8">
                <!--GRAFICA REFERENCIA ICF -->
                <div class="col-md-12 no-padding c-ext">
                    <div class="col-md-12 ored  text-light">Referencia ICF</div>
                    <div class="row">
                        <div class="col-md-9">
                            <div id="GrICF" style="display: none;"></div>
                            <img id="ImgGraficaICF" src="AppTema/images/seleccionarDatos.jpg" class="graphics" />
                        </div>
                        <div class="col-md-3">
                            <div class="col-md-12 mt-5">Género: </div>
                            <div class="row">
                                <div class="col-md-6 mt-3">
                                    <div class="feme">
                                        <div class="guidates">
                                            <label id="lblFemeninoICF">0</label>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-6 mt-3">
                                    <div class="mascu">
                                        <div class="guidates">
                                            <label id="lblMasculinoICF">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <!--GRAFICA REFERENCIA CINTURA -->
                <div class="col-md-12 mt-4 mb-4  no-padding c-ext">
                    <div class="col-md-12 ored  text-light">Referencia ICC</div>
                    <div class="row">
                        <div class="col-md-9">
                            <div id="GrCintura" style="display: none;"></div>
                            <img id="imgGraficaCintura" src="AppTema/images/seleccionarDatos.jpg" class="graphics" />
                        </div>
                        <div class="col-md-3 mt-5">
                            <div class="col-md-12 ">Género: </div>
                            <div class="row">
                                <div class="col-md-6 mt-3">
                                    <div class="feme">
                                        <div class="guidates">
                                            <label id="lblFemeninoCintura">0</label>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-6 mt-3">
                                    <div class="mascu">
                                        <div class="guidates">
                                            <label id="lblMasculinoCintura">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="obligatorios">
                    <div></div>
                    * Campos obligatorios
                </div>

            </div>

            <script src="AppTema/js/RangoFecha/js/jquery.min.js"></script>
            <script src="AppTema/js/RangoFecha/js/moment.min.js"></script>
            <script src="AppTema/js/RangoFecha/js/daterangerpicker.js"></script>
            <script src="bootstrap-treeview.min.js">        
            </script>

        </div>
    </div>

    <div style="display: none">
        <img id="imgVidaSaludable" src="AppTema/images/ReporteMediciones.jpg" style="width: 100%; height: 200px; max-width: 100%" />
        <img src="AppTema/imagenes/menu/AllDoHealthy.png" />
    </div>
    <div id="tablaReportesMediciones" style="display: none"></div>
    <input type="hidden" id="medicionesValoresArbol" name="name" value="" />
    <div id='imagenesGraficasICF' style='display: none'></div>
    <div id='imagenesGraficasCintura' style='display: none'></div>

</asp:Content>

