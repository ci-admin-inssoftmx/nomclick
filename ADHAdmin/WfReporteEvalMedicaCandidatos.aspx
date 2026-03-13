<%@ Page Title="" Language="C#" MasterPageFile="~/MasterADH.Master" AutoEventWireup="true" CodeBehind="WfReporteEvalMedicaCandidatos.aspx.cs" Inherits="ADHAdmin.WfReporteEvalMedicaCandidatos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="col-md-12 d-flex">
        <div class="col-md-10">
            <h2>Reporte de evaluación médica a candidatos</h2>
            <br />
        </div>
        <div class="col-md-2 float-right  justify-content-end">
            <a id="btnGuardarPdf" onclick="btnGuardarPdf();"><i class="fa fa-file-pdf-o iconboton mr-2" aria-hidden="true"></i></a>
            <a id="btnGuardarExel" onclick="btnGuardarExcel('tablaReportesCandidatos');"><i class="fa fa-file-excel-o iconboton ml-2" aria-hidden="true"></i></a>
            <!--Guarda las imagenes de las gráficas-->
            <div id='imagenesGraficas' style='display: none'></div>
            <div id='imagenesGraficasDif' style='display: none'></div>
            <!--Guarda los valores para hacer el excel-->
            <input type="hidden" id="valoresParaExelAreaSalud" name="name" value="" />
            <input type="hidden" id="valoresParaExelDivision" name="name" value="" />
            <input type="hidden" id="valoresParaExelTerritorio" name="name" value="" />
            <input type="hidden" id="valoresParaExelEstatal" name="name" value="" />
            <input type="hidden" id="valoresParaExelRegion" name="name" value="" />
            <input type="hidden" id="valoresParaExelLugarTrabajo" name="name" value="" />
            <input type="hidden" id="hfvaloresParaExelUnidadNegocio" name="name" value="" />
            <input type="hidden" id="hfvaloresArbol" name="name" value="" />
            <input type="hidden" id="arrayResultados" name="name" value="" />
            <input type="hidden" id="criteriosCompa" name="name" value="" />
            <input type="hidden" id="arrayResultadosTitle" name="name" value="" />
            <input type="hidden" id="criteriosCompaTitle" name="name" value="" />
            <input type="hidden" id="areasSalud" name="name" value="" />

        </div>
    </div>
    <script src="AppTema/js/base64.js"></script>
    <script type="text/javascript" src="https://www.gstatic.com/charts/loader.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jspdf/1.3.5/jspdf.min.js"></script>
    <!--Para los tree-->

    <script src="https://unpkg.com/gijgo@1.9.11/js/gijgo.min.js" type="text/javascript"></script>
    <link href="https://unpkg.com/gijgo@1.9.11/css/gijgo.min.css" rel="stylesheet" type="text/css" />
    <link href="bootstrap-treeview.min.css" rel="stylesheet" type="text/css" />


    <!--prueba 2-->
    <link rel="stylesheet" type="text/css" href="//cdn.jsdelivr.net/bootstrap.daterangepicker/2/daterangepicker.css" />

    <!-- JS -->
    <script type="text/javascript" src="//cdn.jsdelivr.net/jquery/1/jquery.min.js"></script>
    <script type="text/javascript" src="//cdn.jsdelivr.net/momentjs/latest/moment.min.js"></script>
    <script src="AppTema/js/daterangerpicker.js"></script>



    <!---->
    <script type="text/javascript">
        google.charts.load('current', { 'packages': ['corechart'] });
        google.charts.load('current', { 'packages': ['bar'] });
        google.charts.setOnLoadCallback(drawResultadosGrafica);
        google.charts.setOnLoadCallback(drawCriteriosNoCompativilidadGrafica);

        function drawResultadosGrafica() {

            $(document).ready(function () {
                //obtenerInfoGraficaResultadosVacia();
                obtenerInfoArbol();
                //obtenerInfoGraficaCriteriosNoCompatibilidadVacia();
            });
        }
        function drawCriteriosNoCompativilidadGrafica() {
            //obtenerInfoGraficaCriteriosNoCompatibilidadVacia();
        }
    </script>
    <div class="container-fluid">
        <div class="row">

            <div class="col-md-4">
                <div class="col-md-12 c-ext">
                    <div class="row">
                        <div class="col-12">
                            Rango de Fechas:
                            <input type="text" class="datetimerange" id="dateTimePickerRangeEvaluacionMC" value="" />
                        </div>
                        <br />
                        <!--Desplegableen genero y tipo-->

                        <div class="col-md-10">
                            <br />
                            *Género:
                        <select id="ddlGenero" name="ddlCategoria" class="form-control campos_importantes">
                            <option value="">Seleccione:</option>
                            <option value="1">Masculino</option>
                            <option value="0">Femenino</option>
                            <option value="1,0">Ambos</option>
                        </select>

                        </div>
                        <br />

                        <!-- Aqui iba el buscador-->
                        <!-- 
                   <div class="col-md-9">
                        <br />
                                    <input class="form-control campos_importantes" type="text" placeholder="Buscar"   /></div>  

                       <div class="col-md-1">
                           <br />
                         <button type="button" class="btn btn-danger"><i class="fa fa-search"></i></button>  
                      
                       <br /></div> -->

                        <div class="col-md-12 ">
                            <br />


                            <div class="contenscroll" id="tree"></div>



                        </div>
                    </div>

                </div>

            </div>


            <!--contenedor 2-->
            <div class="col-md-8">
                <!--primera grafica-->
                <div class="col-md-12 no-padding c-ext">
                    <div class="col-md-12 ored  text-light">Resultados</div>
                    <div class="col-md-12 no-padding ">
                        <div class="espbread">
                            <ul class=" breadcrumb ">
                                <%--<li><a href="#">Resultado para ></a><label id="ResultadoArbolResultados"></label></li>--%>
                            </ul>
                        </div>
                    </div>
                    <div class="col-md-12">
                        <div class="row">
                            <div class="col-md-5"></div>
                            <div class="col-md-3">
                                <div class="texgra">*Vista de gráficas:</div>
                                <select id="ddlGraficaResultados" name="ddlGraficaResultados" class="form-control campos_importantes">
                                 
                                    <option value="1">Barras</option>
                                    <option value="2">Pastel</option>
                                </select>
                            </div>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-9">

                            <div id="GrResultados" style="display:none;"></div>
                               <img id="ImgGraficaResultados"src="AppTema/images/seleccionarDatos.jpg" class="graphics"  />
                        </div>

                        <div class="col-md-3">
                            <div class="col-md-12">Género: </div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="feme">
                                        <div class="guidates">
                                            <label id="lblFemeninoCandidatosResultados">0</label></div>
                                    </div>

                                </div>
                                <div class="col-md-6">
                                    <div class="mascu">
                                        <div class="guidates">
                                            <label id="lblMasculinoCandidatosResultados">0</label></div>
                                    </div>

                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <!--fin primera grafica-->
                <!--segunda grafica-->
                <div class="col-md-12 mt-4 mb-4  no-padding c-ext">
                    <div class="col-md-12 ored  text-light">Criterios de no compatibilidad</div>
                    <div class="col-md-12 no-padding">
                        <div class="espbread">
                            <ul class="breadcrumb">
                                <%--<li><a href="#">Resultado para ></a><label id="ResultadoArbolNoCompatibilidad"></label></li>--%>
                            </ul>
                        </div>
                    </div>
                    <div class="col-md-12">
                        <div class="row">
                            <div class="col-md-5"></div>
                            <div class="col-md-3">
                                <div class="texgra">*Vista de gráficas:</div>
                                <select id="ddlGraficaCriteriosNoCompatibilidad" name="ddlGraficas" class="form-control campos_importantes">

                                    <option value="1">Barras</option>
                                    <option value="2">Pastel</option>
                                </select>
                            </div>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-9">
                            <div id="GrCriteriosNoComatibiladad" style="height: 400px; width: 600px; display:none;"></div>
                            <img id="imgGraficaCriteriosCandidatos" src="AppTema/images/seleccionarDatos.jpg" class="graphics" />
                        </div>

                        <div class="col-md-3">
                            <div class="col-md-12">Género: </div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="feme">
                                        <div class="guidates">
                                            <label id="lblFemeninoCandidatosNoCompatibilidad">0</label></div>
                                    </div>

                                </div>
                                <div class="col-md-6">
                                    <div class="mascu">
                                        <div class="guidates">
                                            <label id="lblMasculinoCandidatosNoCompatibilidad">0</label></div>
                                    </div>

                                </div>
                            </div>
                        </div>
                    </div>
                        
                </div><div class="obligatorios">
                                                    <div></div>
                                                    * Campos obligatorios
                                                </div>
                <!--fin segunda grafica-->
                  
            </div>  
            <script src="bootstrap-treeview.min.js">        
            </script>

        </div>
    </div>

    <div id="tablaReportesCandidatos" style="display: none"></div>
    <div style="display: none">
        <img id="imgVidaSaludable" src="AppTema/images/ReporteMedicoHeader.jpg" style="width:700px; height:200px;"/>
        <img  src="AppTema/imagenes/menu/AllDoHealthy.png" /></div>





</asp:Content>
