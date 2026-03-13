<%@ Page Title="" Language="C#" MasterPageFile="~/MasterADH.Master" AutoEventWireup="true" CodeBehind="WfReporteIndicadores.aspx.cs" Inherits="ADHAdmin.WfReporteIndicadores" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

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

    <script type="text/javascript">
        google.charts.load('current', { 'packages': ['corechart'] });
        google.charts.load('current', { 'packages': ['bar'] });
        google.charts.setOnLoadCallback(drawResultadosGrafica);

        function drawResultadosGrafica() {
        }
        $(document).ready(function () {
            obtenerInfoVisualizacionUsuario();
            obtenerFiltroAntiguedad();
            obtenerFiltroEdad();
            obtenerFiltroEscolaridad();
            obtenerFiltroEstadoCivil();
        });

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="col-md-12 d-flex">
        <div class="col-md-10">
            <h2>Reporte de evaluación médica y estilo de vida</h2>
            <br />
        </div>
        <div class="col-md-2 float-right  justify-content-end">
            <iframe id="iframe" style="display:none;"></iframe>
            <a id="btnGuardarPdfIndicadores" onclick="btnGuardarPdfIndicadores();"><i class="fa fa-file-pdf-o iconboton mr-2" aria-hidden="true"></i></a>
            <a id="btnGuardarExel" onclick="btnGuardarExcelIndicadores('tablaReporteIndicadores');"><i class="fa fa-file-excel-o iconboton ml-2" aria-hidden="true"></i></a>
            <!--Guarda las imagenes de las gráficas-->
            <img id='imagenesGraficasTipoExamen' src="#" style='display: none' />
            <img id='imagenesGraficasResultadosExamenes' src="#" style='display: none' />
            <img id='imagenesGraficasResultadosExamenesEMC' src="#" style='display: none' />
            <img id='imagenesGraficasGradosSaludEMC' src="#" style='display: none' />
            <img id='imagenesGraficasGradosSaludEMP' src="#" style='display: none' />
            <img id='imagenesGraficasDiagnosticoClinico' src="#" style='display: none' />
            <img id='imagenesGraficasColesterol' src="#" style='display: none' />
            <img id='imagenesGraficasGlucosa' src="#" style='display: none' />
            <img id='imagenesGraficasTensionArterial' src="#" style='display: none' />
            <img id='imagenesGraficasGrupoSanguineo' src="#" style='display: none' />
            <img id='imagenesGraficasTabaquismo' src="#" style='display: none' />
            <img id='imagenesGraficasAlcoholismo' src="#" style='display: none' />
            <img id='imagenesGraficasEjercicio' src="#" style='display: none' />
            <img id='imagenesGraficasReferenciaPesos' src="#" style='display: none' />
            <img id='imagenesGraficasEstiloVida' src="#" style='display: none' />
            <img id='imagenesGraficasEstres' src="#" style='display: none' />
            <img id='imagenesGraficasCondicionFisica' src="#" style='display: none' />
            <!--Guarda los valores para hacer el excel-->
            <asp:HiddenField ID="hfArbol" runat="server" Value="" />
            <asp:HiddenField ID="hfAreasSalud" runat="server" Value="" />
        </div>
    </div>
    <!---->
    <div class="container-fluid">
        <div class="row">

            <div class="col-md-4">
                <div class="col-md-12 c-ext">
                    <div class="row">
                        <div class="col-12">
                            Rango de Fechas:
                            <input type="text" class="datetimerange" id="dateTimePickerRangeIndicadores" value="" />
                        </div>
                        <br />
                        <!--Desplegableen genero y tipo-->

                        <div class="col-md-6">
                            <br />
                            *Género:
                        <select id="ddlGeneroIndicadores" name="ddlCategoria" class="form-control campos_importantes">
                            <option value="">Seleccione:</option>
                            <option value="1">Masculino</option>
                            <option value="0">Femenino</option>
                            <option value="1,0">Ambos</option>
                        </select>

                        </div>
                        <div class="col-md-6 ">
                            <br />
                            <span class="text-center">Categoría</span><br />
                            <label>
                                <input class="align-middle" type="checkbox" id="chkAntiguedad" name="chkAntiguedad" onchange="getSubCategoriaIndicadores(this);" />
                                Antigüedad</label><br />
                            <label>
                                <input class="align-middle" type="checkbox" id="chkEdad" onchange="getSubCategoriaIndicadores(this);" />
                                Edad</label><br />
                            <label>
                                <input class="align-middle" type="checkbox" id="chkEscolaridad" onchange="getSubCategoriaIndicadores(this);" />
                                Escolaridad</label><br />
                            <label>
                                <input class="align-middle" type="checkbox" id="chkEstadoCivil" onchange="getSubCategoriaIndicadores(this);" />
                                Estado civil</label><br />
                            <label>
                                <input class="align-middle" type="checkbox" id="chkTodos" onchange="getSubCategoriaIndicadores(this);" />
                                Todos</label>

                        </div>
                        <br />

                        <div class="col-md-12" style="display: none;" id="divAntiguedad">
                            <br />
                            *Antigüedad:
                        <select id="ddlAntiguedad" name="" class="form-control campos_importantes" onchange="getGraficasIndicadores()">
                            <option value="">Seleccione:</option>

                        </select>

                        </div>
                        <div class="col-md-12" style="display: none;" id="divEdad">
                            <br />
                            *Edad:
                        <select id="ddlEdad" name="" class="form-control campos_importantes" onchange="getGraficasIndicadores()">
                            <option value="">Seleccione:</option>

                        </select>

                        </div>
                        <div class="col-md-12" style="display: none;" id="divEscolaridad">
                            <br />
                            *Escolaridad:
                        <select id="ddlEscolaridad" name="" class="form-control campos_importantes" onchange="getGraficasIndicadores()">
                            <option value="">Seleccione:</option>

                        </select>

                        </div>
                        <div class="col-md-12" style="display: none;" id="divEstadoCivil">
                            <br />
                            *Estado civil:
                        <select id="ddlEstadoCivil" name="" class="form-control campos_importantes" onchange="getGraficasIndicadores()">
                            <option value="">Seleccione:</option>
                        </select>
                        </div>
                        <hr />
                        <div class="col-md-12 ">
                            <br />
                            <div class="contenscroll" id="tree"></div>
                            <br />
                            <br />
                        </div>
<%--                        comentar al final de pasar los estilos de los sexos--%>
                        <div class="col-md-12" id="infoGeneros" style="display: none">
                  <%--          <div class="col-md-12">Tipo de examen</div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="feme">
                                        <div class="guidates">
                                            <label id="lblFemeninoTipoExamen">0</label>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="mascu">
                                        <div class="guidates">
                                            <label id="lblMasculinoTipoExamen">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <br />
                            <div class="col-md-12">Resultado de exámenes EMP</div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="feme">
                                        <div class="guidates">
                                            <label id="lblFemeninoResultadoExamen">0</label>
                                        </div>
                                    </div>

                                </div>
                                <div class="col-md-6">
                                    <div class="mascu">
                                        <div class="guidates">
                                            <label id="lblMasculinoResultadoExamen">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <br />
                            <div class="col-md-12">Resultado de exámenes EMC</div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="feme">
                                        <div class="guidates">
                                            <label id="lblFemeninoResultadoExamenEMC">0</label>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="mascu">
                                        <div class="guidates">
                                            <label id="lblMasculinoResultadoExamenEMC">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <br />
                            <div class="col-md-12">Grados de salud EMC</div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="feme">
                                        <div class="guidates">
                                            <label id="lblFemeninoResultadoEMC">0</label>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="mascu">
                                        <div class="guidates">
                                            <label id="lblMasculinoResultadoEMC">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <br />
                            <div class="col-md-12">Grados de salud EMP</div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="feme">
                                        <div class="guidates">
                                            <label id="lblFemeninoResultadoEMP">0</label>
                                        </div>
                                    </div>

                                </div>
                                <div class="col-md-6">
                                    <div class="mascu">
                                        <div class="guidates">
                                            <label id="lblMasculinoResultadoEMP">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <br />
                            <div class="col-md-12">Diagnostico clínico</div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="feme">
                                        <div class="guidates">
                                            <label id="lblFemeninoDiagnosticoClinico">0</label>
                                        </div>
                                    </div>

                                </div>
                                <div class="col-md-6">
                                    <div class="mascu">
                                        <div class="guidates">
                                            <label id="lblMasculinoDiagnosticoClinico">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <br />
                            <div class="col-md-12">Colesterol</div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="feme">
                                        <div class="guidates">
                                            <label id="lblFemeninoColesterol">0</label>
                                        </div>
                                    </div>

                                </div>
                                <div class="col-md-6">
                                    <div class="mascu">
                                        <div class="guidates">
                                            <label id="lblMasculinoColesterol">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <br />
                            <div class="col-md-12">Glucosa</div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="feme">
                                        <div class="guidates">
                                            <label id="lblFemeninoGlucosa">0</label>
                                        </div>
                                    </div>

                                </div>
                                <div class="col-md-6">
                                    <div class="mascu">
                                        <div class="guidates">
                                            <label id="lblMasculinoGlucosa">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <br />
                            <div class="col-md-12">Tensión Arterial</div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="feme">
                                        <div class="guidates">
                                            <label id="lblFemeninoTensionArterial">0</label>
                                        </div>
                                    </div>

                                </div>
                                <div class="col-md-6">
                                    <div class="mascu">
                                        <div class="guidates">
                                            <label id="lblMasculinoTensionArterial">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <br />
                            <div class="col-md-12">Grupo sanguíneo</div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="feme">
                                        <div class="guidates">
                                            <label id="lblFemeninoGrupoSanguineo">0</label>
                                        </div>
                                    </div>

                                </div>
                                <div class="col-md-6">
                                    <div class="mascu">
                                        <div class="guidates">
                                            <label id="lblMasculinoGrupoSanguineo">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <br />
                            <div class="col-md-12">Tabaquismo</div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="feme">
                                        <div class="guidates">
                                            <label id="lblFemeninoTabaquismo">0</label>
                                        </div>
                                    </div>

                                </div>
                                <div class="col-md-6">
                                    <div class="mascu">
                                        <div class="guidates">
                                            <label id="lblMasculinoTabaquismo">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <br />
                            <div class="col-md-12">Alcoholismo</div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="feme">
                                        <div class="guidates">
                                            <label id="lblFemeninoAlcoholismo">0</label>
                                        </div>
                                    </div>

                                </div>
                                <div class="col-md-6">
                                    <div class="mascu">
                                        <div class="guidates">
                                            <label id="lblMasculinoAlcoholismo">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <br />
                            <div class="col-md-12">Ejercicio</div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="feme">
                                        <div class="guidates">
                                            <label id="lblFemeninoEjercicio">0</label>
                                        </div>
                                    </div>

                                </div>
                                <div class="col-md-6">
                                    <div class="mascu">
                                        <div class="guidates">
                                            <label id="lblMasculinoEjercicio">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <br />
                            <div class="col-md-12">Referencia de pesos</div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="feme">
                                        <div class="guidates">
                                            <label id="lblFemeninoReferenciaPasos">0</label>
                                        </div>
                                    </div>

                                </div>
                                <div class="col-md-6">
                                    <div class="mascu">
                                        <div class="guidates">
                                            <label id="lblMasculinoReferenciaPasos">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <br />
                            <div class="col-md-12">Estilo de vida</div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="feme">
                                        <div class="guidates">
                                            <label id="lblFemeninoEstiloVida">0</label>
                                        </div>
                                    </div>

                                </div>
                                <div class="col-md-6">
                                    <div class="mascu">
                                        <div class="guidates">
                                            <label id="lblMasculinoEstiloVida">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <br />
                            <div class="col-md-12">Grado y sobrecarga de estrés</div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="feme">
                                        <div class="guidates">
                                            <label id="lblFemeninoEstres">0</label>
                                        </div>
                                    </div>

                                </div>
                                <div class="col-md-6">
                                    <div class="mascu">
                                        <div class="guidates">
                                            <label id="lblMasculinoEstres">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <br />
                            <div class="col-md-12">Indice de condición física</div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="feme">
                                        <div class="guidates">
                                            <label id="lblFemeninoCondicionFisica">0</label>
                                        </div>
                                    </div>

                                </div>
                                <div class="col-md-6">
                                    <div class="mascu">
                                        <div class="guidates">
                                            <label id="lblMasculinoCondicionFisica">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <br />--%>
                        </div>
                    </div>
                </div>
            </div>

            <!--contenedor 2-->
            <div class="col-md-8 no-padding">
                <!--primera grafica-->
                <div class="col-md-12 no-padding m-0 c-ext">
                    <div class="col-md-12 ored  text-light">Indicadores</div>
                    <br />
                    <br />
                   
                    <div class="col-md-12 p-0 mr-4 border">
                        <div class="row p-0">
                            <div class="col-md-5 mr-4 p-0 border-botton">
                                <div id="txtTipoExamen" class="graphics">Tipo de examen</div>
                                <div id="piechartTiposExamen" style="display: none; margin-top:12%;" class="graphics ml-3 p-0"></div>
                                <img id="ImgGraficaResultadosTiposExamen" src="AppTema/images/seleccionarDatos.jpg" class="graphics ml-3 p-0" />
                                <div class="row ">
                                    <div class="col-md-3"></div>
                                    <div class="col-md-4">
                                        <div class="feme">
                                            <div class="guidates1">
                                                <label id="lblFemeninoTipoExamen">0</label>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="mascu">
                                            <div class="guidates1">
                                                <label id="lblMasculinoTipoExamen">0</label>
                                            </div> 
                                        </div>
                                    </div>
                                   
                                </div>
                            </div>
                            <div class="col-md-5 p-0 ">
                                <div id="txtResultadoExamen" class="graphics">Resultado de exámenes EMP</div>
                                <div id="piechartResultadosExamenes" style="display: none; margin-top:12%;" class="graphics graphics ml-4 p-0"></div>
                                <img id="ImgGraficaResultadosExamenes" src="AppTema/images/seleccionarDatos.jpg" class="graphics ml-4 p-0" />
                                                            <div class="row">
                                                                <div class="col-md-3"></div>
                                <div class="col-md-4">
                                    <div class="feme">
                                        <div class="guidates1">
                                            <label id="lblFemeninoResultadoExamen">0</label>
                                        </div>
                                    </div>

                                </div>
                                <div class="col-md-4">
                                    <div class="mascu">
                                        <div class="guidates1">
                                            <label id="lblMasculinoResultadoExamen">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            </div>
                        </div>
                    </div>
                    <br />
                    <br />
                    <div class="col-md-12 p-0 mr-4 border">
                        <div class="row p-0">
                            <div class="col-md-5 mr-4 p-0">
                                <div id="txtResultadoExamenEMC" class="graphics">Resultado de exámenes EMC</div>
                                <div id="piechartResultadosExamenesEMC" style="display: none; margin-top:12%;" class="graphics ml-3 p-0"></div>
                                <img id="ImgGraficaResultadosExamenesEMC" src="AppTema/images/seleccionarDatos.jpg" class="graphics ml-3 p-0" />
                                                            <div class="row">
                                                                 <div class="col-md-3"></div>
                                <div class="col-md-4">
                                    <div class="feme">
                                        <div class="guidates1">
                                            <label id="lblFemeninoResultadoExamenEMC">0</label>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="mascu">
                                        <div class="guidates1">
                                            <label id="lblMasculinoResultadoExamenEMC">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            </div>
                            <div class="col-md-5  p-0">
                                <div id="txtEMC" class="graphics">Grados de salud EMC</div>
                                <div id="piechartGradosSaludEMC" style="display: none; margin-top:12%;" class="graphics graphics ml-4 p-0"></div>
                                <img id="ImgGraficaResultadosGradosSaludEMC" src="AppTema/images/seleccionarDatos.jpg" class="graphics ml-4 p-0" />
                                                            <div class="row">
                                                                 <div class="col-md-3"></div>
                                <div class="col-md-4">
                                    <div class="feme">
                                        <div class="guidates1">
                                            <label id="lblFemeninoResultadoEMC">0</label>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="mascu">
                                        <div class="guidates1">
                                            <label id="lblMasculinoResultadoEMC">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            </div>
                        </div>
                    </div>
                    <br />
                    <br />
                    <div class="col-md-12 p-0 mr-4 border">
                        <div class="row p-0">
                            <div class="col-md-5 mr-4 p-0">
                                <div id="txtEMP" class="graphics">Grados de salud EMP</div>
                                <div id="piechartGradosSaludEMP" style="display: none; margin-top:12%;" class="graphics ml-3 p-0"></div>
                                <img id="ImgGraficaResultadosGradosSaludEMP" src="AppTema/images/seleccionarDatos.jpg" class="graphics ml-3 p-0" />
                                                            <div class="row">
                                                                 <div class="col-md-3"></div>
                                <div class="col-md-4">
                                    <div class="feme">
                                        <div class="guidates1">
                                            <label id="lblFemeninoResultadoEMP">0</label>
                                        </div>
                                    </div>

                                </div>
                                <div class="col-md-4">
                                    <div class="mascu">
                                        <div class="guidates1">
                                            <label id="lblMasculinoResultadoEMP">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            </div>
                            <div class="col-md-5  p-0">
                                <div id="txtDiagnosticoClinico" class="graphics">Diagnostico clínico</div>
                                <div id="piechartDiagnosticoClinico" style="display: none; margin-top:12%;" class="graphics ml-4 p-0"></div>
                                <img id="ImgGraficaResultadosDiagnosticoClinico" src="AppTema/images/seleccionarDatos.jpg" class="graphics  ml-4 p-0" />
                                                            <div class="row"> <div class="col-md-3"></div>
                                <div class="col-md-4">
                                    <div class="feme">
                                        <div class="guidates1">
                                            <label id="lblFemeninoDiagnosticoClinico">0</label>
                                        </div>
                                    </div>

                                </div>
                                                                
                                <div class="col-md-4">
                                    <div class="mascu">
                                        <div class="guidates1">
                                            <label id="lblMasculinoDiagnosticoClinico">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            </div>
                        </div>
                    </div>
                    <br />
                    <br />
                  <div class="col-md-12 p-0 mr-4 border">
                        <div class="row p-0">
                            <div class="col-md-5 mr-4 p-0">
                                <div id="txtColesterol" class="graphics">Colesterol</div>
                                <div id="piechartColesterol" style="display: none; margin-top:12%;" class="graphics ml-3 p-0"></div>
                                <img id="ImgGraficaResultadosColesterol" src="AppTema/images/seleccionarDatos.jpg" class="graphics ml-3 p-0" />
                                                            <div class="row">
                                                                 <div class="col-md-3"></div>
                                <div class="col-md-4">
                                    <div class="feme">
                                        <div class="guidates1">
                                            <label id="lblFemeninoColesterol">0</label>
                                        </div>
                                    </div>

                                </div>
                                <div class="col-md-4">
                                    <div class="mascu">
                                        <div class="guidates1">
                                            <label id="lblMasculinoColesterol">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            </div>
                            <div class="col-md-5 p-0">
                                <div id="txtGlucosa" class="graphics">Glucosa</div>
                                <div id="piechartGlucosa" style="display: none ; margin-top:12%;" class="graphics  ml-4 p-0"></div>
                                <img id="ImgGraficaResultadosGlucosa" src="AppTema/images/seleccionarDatos.jpg" class="graphics  ml-4 p-0" />
                                                            <div class="row">
                                                                 <div class="col-md-3"></div>
                                <div class="col-md-4">
                                    <div class="feme">
                                        <div class="guidates1">
                                            <label id="lblFemeninoGlucosa">0</label>
                                        </div>
                                    </div>

                                </div>
                                <div class="col-md-4">
                                    <div class="mascu">
                                        <div class="guidates1">
                                            <label id="lblMasculinoGlucosa">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            </div>
                        </div>
                    </div>
                    <br />
                    <br />
                    <div class="col-md-12 p-0 mr-4 border">
                        <div class="row p-0">
                            <div class="col-md-5 mr-4 p-0">
                                <div id="txtTensionArterial" class="graphics">Tensión Arterial</div>
                                <div id="GrTensionArterial" style="display: none; margin-top:12%;" class="graphics ml-3 p-0"></div>
                                <img id="ImgGraficaTensionArterial" src="AppTema/images/seleccionarDatos.jpg" class="graphics ml-3 p-0" />
                                                            <div class="row">
                                                                 <div class="col-md-3"></div>
                                <div class="col-md-4">
                                    <div class="feme">
                                        <div class="guidates1">
                                            <label id="lblFemeninoTensionArterial">0</label>
                                        </div>
                                    </div>

                                </div>
                                <div class="col-md-4">
                                    <div class="mascu">
                                        <div class="guidates1">
                                            <label id="lblMasculinoTensionArterial">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            </div>
                            <div class="col-md-5 p-0">
                                <div id="txtGrupoSanguineo" class="graphics">Grupo sanguíneo</div>
                                <div id="GrGrupoSanguineo" style="display: none; margin-top:12%;" class="graphics  ml-4 p-0"></div>
                                <img id="ImgGraficaGrupoSanguineo" src="AppTema/images/seleccionarDatos.jpg" class="graphics  ml-4 p-0" />
                                                            <div class="row">
                                                                 <div class="col-md-3"></div>
                                <div class="col-md-4">
                                    <div class="feme">
                                        <div class="guidates1">
                                            <label id="lblFemeninoGrupoSanguineo">0</label>
                                        </div>
                                    </div>

                                </div>
                                <div class="col-md-4">
                                    <div class="mascu">
                                        <div class="guidates1">
                                            <label id="lblMasculinoGrupoSanguineo">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            </div>
                        </div>
                    </div>
                    <br />
                    <br />
                     <div class="col-md-12 p-0 mr-4 border">
                        <div class="row p-0">
                            <div class="col-md-5 mr-4 p-0">
                                <div id="txtTabaquismo" class="graphics">Tabaquismo</div>
                                <div id="GrTabaquismo" style="display: none; margin-top:12%;" class="graphics ml-3 p-0"></div>
                                <img id="ImgGraficaTabaquismo" src="AppTema/images/seleccionarDatos.jpg" class="graphics ml-3 p-0" />
                                                            <div class="row">
                                                                 <div class="col-md-3"></div>
                                <div class="col-md-4">
                                    <div class="feme">
                                        <div class="guidates1">
                                            <label id="lblFemeninoTabaquismo">0</label>
                                        </div>
                                    </div>

                                </div>
                                <div class="col-md-4">
                                    <div class="mascu">
                                        <div class="guidates1">
                                            <label id="lblMasculinoTabaquismo">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            </div>
                            <div class="col-md-5 p-0">
                                <div id="txtAlcoholismo" class="graphics">Alcoholismo</div>
                                <div id="GrAlcoholismo" style="display: none; margin-top:12%;" class="graphics  ml-4 p-0"></div>
                                <img id="ImgGraficaAlcoholismo" src="AppTema/images/seleccionarDatos.jpg" class="graphics  ml-4 p-0" //>
                                                            <div class="row">
                                                                  <div class="col-md-3"></div>
                                <div class="col-md-4">
                                    <div class="feme">
                                        <div class="guidates1">
                                            <label id="lblFemeninoAlcoholismo">0</label>
                                        </div>
                                    </div>

                                </div>
                                <div class="col-md-4">
                                    <div class="mascu">
                                        <div class="guidates1">
                                            <label id="lblMasculinoAlcoholismo">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            </div>
                        </div>
                    </div>
                    <br />
                    <br />
                    <div class="col-md-12 p-0 mr-4 border">
                        <div class="row p-0">
                            <div class="col-md-5 mr-4 p-0">
                                <div id="txtEjercicio" class="graphics">Ejercicio</div>
                                <div id="GrEjercicio" style="display: none; margin-top:12%;" class="graphics ml-3 p-0"></div>
                                <img id="ImgGraficaEjercicio" src="AppTema/images/seleccionarDatos.jpg" class="graphics ml-3 p-0" />
                                                            <div class="row">
                                                                  <div class="col-md-3"></div>
                                <div class="col-md-4">
                                    <div class="feme">
                                        <div class="guidates1">
                                            <label id="lblFemeninoEjercicio">0</label>
                                        </div>
                                    </div>

                                </div>
                                <div class="col-md-4">
                                    <div class="mascu">
                                        <div class="guidates1">
                                            <label id="lblMasculinoEjercicio">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            </div>
                            <div class="col-md-5 p-0">
                                <div id="txtReferenciaPasos" class="graphics">Referencia de pesos</div>
                                <div id="GrReferenciaPesos" style="display: none; margin-top:12%;" class="graphics  ml-4 p-0"></div>
                                <img id="ImgReferenciaPesos" src="AppTema/images/seleccionarDatos.jpg" class="graphics  ml-4 p-0" />
                                  <div class="row">
                                        <div class="col-md-3"></div>
                                <div class="col-md-4">
                                    <div class="feme">
                                        <div class="guidates1">
                                            <label id="lblFemeninoReferenciaPasos">0</label>
                                        </div>
                                    </div>

                                </div>
                                <div class="col-md-4">
                                    <div class="mascu">
                                        <div class="guidates1">
                                            <label id="lblMasculinoReferenciaPasos">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            </div>
                        </div>
                    </div>
                    <br />
                    <br />
                   <div class="col-md-12 p-0 mr-4 border">
                        <div class="row p-0">
                            <div class="col-md-5 mr-4 p-0">
                                <div id="txtEstiloVida" class="graphics">Estilo de vida</div>
                                <div id="GrEstiloVida" style="display: none; margin-top:12%;" class="graphics ml-3 p-0"></div>
                                <img id="ImgEstiloVida" src="AppTema/images/seleccionarDatos.jpg" style="width: 380px; height: 250px" class="graphics ml-3 p-0" />
                                                            <div class="row">
                                                                  <div class="col-md-3"></div>
                                <div class="col-md-4">
                                    <div class="feme">
                                        <div class="guidates1">
                                            <label id="lblFemeninoEstiloVida">0</label>
                                        </div>
                                    </div>

                                </div>
                                <div class="col-md-4">
                                    <div class="mascu">
                                        <div class="guidates1">
                                            <label id="lblMasculinoEstiloVida">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            </div>
                            <div class="col-md-5 p-0">
                                <div id="txtEstres" class="graphics">Grado y sobrecarga de estrés</div>
                                <div id="GrEstres" style="display: none; margin-top:12%;" class="graphics  ml-4 p-0"></div>
                                <img id="ImgEstres" src="AppTema/images/seleccionarDatos.jpg" class="graphics  ml-4 p-0" />
                                                            <div class="row">
                                                                  <div class="col-md-3"></div>
                                <div class="col-md-4">
                                    <div class="feme">
                                        <div class="guidates1">
                                            <label id="lblFemeninoEstres">0</label>
                                        </div>
                                    </div>

                                </div>
                                <div class="col-md-4">
                                    <div class="mascu">
                                        <div class="guidates1">
                                            <label id="lblMasculinoEstres">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            </div>
                        </div>
                    </div>
                    <br />
                    <br />
                  <div class="col-md-12 p-0 mr-4 border mb-4">
                        <div class="row p-0">
                            <div class="col-md-5 mr-4 p-0">
                                <div id="txtCondicionFisica" class="graphics">Indice de condición física</div>
                                <div id="GrCondicionFisica" style="display: none; margin-top:12%; " class="graphics ml-3  p-0"></div>
                                <img id="ImgGraficaCondicionFisica" src="AppTema/images/seleccionarDatos.jpg" class="graphics ml-3 p-0" />
                                                            <div class="row">
                                                                  <div class="col-md-3"></div>
                                <div class="col-md-4">
                                    <div class="feme">
                                        <div class="guidates1">
                                            <label id="lblFemeninoCondicionFisica">0</label>
                                        </div>
                                    </div>

                                </div>
                                <div class="col-md-4">
                                    <div class="mascu">
                                        <div class="guidates1">
                                            <label id="lblMasculinoCondicionFisica">0</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            </div>
                        </div>
                    </div>
                    <!--fin primera grafica-->

                </div>
                <script src="bootstrap-treeview.min.js">        
                </script>

            </div>
        </div>

        <div id="tablaReportesCandidatos" style="display: none"></div>
        <div style="display: none">
            <img id="imgVidaSaludable" src="AppTema/images/reporteIndicadoresEvaluacion.jpg" style="width: 700px; height: 200px;" />
            <img src="AppTema/imagenes/menu/AllDoHealthy.png" />
            <img id="imgSinInformacion" src="AppTema/images/sinInformacion.jpg" />
        </div>
    </div>

    <div id="tablaReporteIndicadores" style="display: none"></div>
</asp:Content>
