<%@ Page Title="" Language="C#" MasterPageFile="~/MasterADH.Master" AutoEventWireup="true" CodeBehind="WfReporteAtencionMedicaPrimaria.aspx.cs" Inherits="ADHAdmin.WfReporteAtencionMedicaPrimaria" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <script src="AppTema/js/base64.js"></script>
    <script type="text/javascript" src="https://www.gstatic.com/charts/loader.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jspdf/1.3.5/jspdf.min.js"></script>
    <!--Para los tree-->
    <script src="https://unpkg.com/gijgo@1.9.11/js/gijgo.min.js" type="text/javascript"></script>
    <link href="https://unpkg.com/gijgo@1.9.11/css/gijgo.min.css" rel="stylesheet" type="text/css" />
    <link href="AppTema/bootstrap/css/bootstrap-treeview.min.css" rel="stylesheet" />
    <!--prueba 2-->
    <link rel="stylesheet" type="text/css" href="//cdn.jsdelivr.net/bootstrap.daterangepicker/2/daterangepicker.css" />
    <!-- JS -->
    <script type="text/javascript" src="//cdn.jsdelivr.net/jquery/1/jquery.min.js"></script>
    <script type="text/javascript" src="//cdn.jsdelivr.net/momentjs/latest/moment.min.js"></script>
    <script src="AppTema/js/daterangerpicker.js"></script>

    <!---->
    <script type="text/javascript">
        google.charts.load('current', { 'packages': ['corechart'] });
        google.charts.setOnLoadCallback(obtenerInfoGraficaTiposAtencion);

        function obtenerInfoGraficaTiposAtencion() {
            graficaTiposAtencionVacia();
            graficaTiposEnfermedadVacia();
        }



    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            obtenerTiposConsultaReporte();
            obtenerInfoVisualizacionUsuarioRMP();
        });
    </script>
    <asp:HiddenField ID="hfArbol" runat="server" Value="" />
    <asp:HiddenField ID="hfAreasSalud" runat="server" Value="" />
    <div class="col-md-12 d-flex">
        <div class="col-md-10">
            <h2>Reporte de atención médica primaria</h2>
            <br />
        </div>
        <!--iconos de pdf y de excel-->
        <div class="col-md-2 float-right  justify-content-end">
            <a href="#" onclick="ReportePdf();"><i class="fa fa-file-pdf-o iconboton mr-2" aria-hidden="true"></i></a>
            <a href="#" onclick="ReporteExcel('EnfermedadesGenerales');"><i class="fa fa-file-excel-o iconboton ml-2" aria-hidden="true"></i></a>
        </div>
        <!--fin de iconos-->
    </div>
    <div class="container-fluid">
        <div class="row ">
            <div class="col-md-4 ">
                <div class="col-md-12 c-ext">
                    <div class="row">
                        <div class="col-12">
                            Rango de Fechas:
                            <input type="text" class="datetimerange" value="" id="dateTimePickerRangeAtencionMP" onblur="getGraficas();" />
                        </div>
                        <br />
                        <!--Desplegableen genero y tipo-->

                        <div class="col-md-6">
                            <br />
                            *Género: 
                        <select id="genero" name="ddlGenero" class="form-control campos_importantes" onchange="getGraficas();">
                            <option value="">Seleccione:</option>
                            <option value="1">Masculino</option>
                            <option value="0">Femenino</option>
                            <option value="0,1">Ambos</option>
                        </select>
                        </div>
                        <div class="col-md-6">
                            <br />
                            *Tipo: 
                        <select id="tipoConsulta" name="ddlTipoConsulta" class="form-control campos_importantes" onchange="getGraficas();">
                            <option value="" selected="selected">Seleccione:</option>
                            <option value="1,2">Ambos</option>
                        </select>
                        </div>
                        <%--<br />
                                <div class="col-md-9">
                                    <br />
                                    <input class="form-control campos_importantes" type="text" placeholder="Buscar" />
                                </div>

                                <div class="col-md-1">
                                    <br />
                                    <button type="button" class="btn btn-danger"><i class="fa fa-search"></i></button>

                                    <br />
                                </div>--%>


                        <!--   Tipo
        <button type="button" id="btnPiramide">Mostrar</button>
                                    <button type="button" id="btnPrueba">Prueba</button>
-->
                        <div class="col-md-12">
                            <br />

                            <div class="contenscroll" id="tree"></div>
                        </div>
                    </div>
                </div>



            </div>
            <!--contenedores de grafica-->
            <div class="col-md-8 ">
                <div class="col-md-12 no-padding c-ext">
                    <div class="col-md-12 backgroundMain  text-light">Tipos de atención</div>
                    <div class="col-md-12 no-padding">
                        <div class="espbread">
                            <ul class="breadcrumb">
                                <%--<li><a href="#">Resultado para ></a><label id="ResultadoArbolTiposAtencion"></label></li>--%>
                            </ul>
                        </div>
                    </div>
                    <div class="col-md-12">
                        <div class="row">
                            <div class="col-md-5"></div>
                            <div class="col-md-3">
                                <div class="texgra">*Vista de gráficas: </div>
                                <select id="ddlGraficaTiposAtencion" name="ddlGrafica" class="form-control campos_importantes" onchange="limpiarGraficasPdf(); getGraficas();">

                                    <option value="0" selected="selected">Barras</option>
                                    <option value="1">Pastel</option>
                                </select>

                            </div>
                        </div>
                    </div>

                    <div class="col-12">
                        <div class="row">
                            <div class="col-md-9">
                                <img id="imgGraficaCriterios" src="AppTema/images/seleccionarDatos.jpg" class="graphics" style="display: none;" />
                                <div id="piechartTiposAtencion" style="display: none;"></div>
                            </div>

                            <div class="col-md-3">
                                <div class="col-md-12">Género: </div>
                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="feme">
                                            <div class="guidates">
                                                <label id="lblFemeninoTiposAtencion">0</label>
                                            </div>
                                        </div>

                                    </div>
                                    <div class="col-md-6">
                                        <div class="mascu">
                                            <div class="guidates">
                                                <label id="lblMasculinoTiposAtencion">0</label>
                                            </div>
                                        </div>

                                    </div>
                                    <div class="col-md-12">Tipo:</div>
                                    <div class="col-md-6">
                                        <div class="inici">
                                            <div class="guidates">
                                                <label id="lblInicialTiposAtencion">0</label>
                                            </div>
                                        </div>

                                    </div>
                                    <div class="col-md-6">
                                        <div class="subse">
                                            <div class="guidates">
                                                <label id="lblSubsecuenteTiposAtencion">0</label>
                                            </div>
                                        </div>

                                    </div>

                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="col-md-12 mt-4 mb-4 no-padding c-ext">
                    <div class="col-md-12 backgroundMain  text-light">Grupo de enfermedad</div>
                    <div class="col-md-12 no-padding">
                        <div class="espbread">
                            <ul class="breadcrumb">
                                <%--<li><a href="#">Resultado para ></a><label id="ResultadoArbolTiposEnfermedad"></label></li>--%>
                            </ul>
                        </div>
                    </div>
                    <div class="col-md-12">
                        <div class="row">
                            <div class="col-md-5"></div>
                            <div class="col-md-3">
                                <div class="texgra">*Vista de gráficas: </div>
                                <select id="ddlGraficaTiposEnfermedad" name="ddlGraficas" class="form-control campos_importantes" onchange="limpiarGraficasPdf(); getGraficas();">
                                    <option value="0" selected="selected">Barras</option>
                                    <option value="1">Pastel</option>
                                </select>
                            </div>
                        </div>
                    </div>
                    <div class="col-12">
                        <div class="row">
                            <div class="col-md-9">
                                <div id="piechartTiposEnfermedad" style="display: none;"></div>
                                <img id="imgGraficaCriteriosTiposEnfermedad" src="AppTema/images/seleccionarDatos.jpg" class="graphics" style="display: none;" />
                            </div>

                            <div class="col-md-3">

                                <div class="col-md-12">Género: </div>
                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="feme">
                                            <div class="guidates">
                                                <label id="lblFemeninoTiposEnfermedad">0</label>
                                            </div>
                                        </div>

                                    </div>
                                    <div class="col-md-6">
                                        <div class="mascu">
                                            <div class="guidates">
                                                <label id="lblMasculinoTiposEnfermedad">0</label>
                                            </div>
                                        </div>

                                    </div>
                                    <div class="col-md-12">Tipo:</div>
                                    <div class="col-md-6">
                                        <div class="inici">
                                            <div class="guidates">
                                                <label id="lblInicialTiposEnfermedad">0</label>
                                            </div>
                                        </div>

                                    </div>
                                    <div class="col-md-6">
                                        <div class="subse">
                                            <div class="guidates">
                                                <label id="lblSubsecuenteTiposEnfermedad">0</label>
                                            </div>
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
                <img id="encabezadopdf" src="AppTema/images/ReporteMedicoPrimariaHeader.jpg" style="display: none;" />
            </div>
            <script src="AppTema/bootstrap/js/bootstrap-treeview.min.js"></script>

        </div>
    </div>

    <div id="tablaEnfermedades" style="display: none"></div>
    <div id='imagenesGraficas' style='display: none'></div>
</asp:Content>

