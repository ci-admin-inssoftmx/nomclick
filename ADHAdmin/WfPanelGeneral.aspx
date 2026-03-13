<%@ Page AutoEventWireup="true" CodeBehind="WfPanelGeneral.aspx.cs" Inherits="ADHAdmin.WfPanelGeneral" Language="C#" MasterPageFile="~/MasterADH.Master" Title="" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content3" runat="server" ContentPlaceHolderID="head"></asp:Content>
<asp:Content ID="Content4" runat="server" ContentPlaceHolderID="ContentPlaceHolder1">
    <script src="https://www.gstatic.com/charts/loader.js" type="text/javascript"></script>

    <asp:HiddenField ID="modulo" runat="server" />
    <script type="text/javascript">
        $(document).ready(function () {
           
            cargarFuncionesPanelGeneral();
        });
    </script>

    <div class="col-md-12">
        <div class="d-flex flex-wrap">
            <div class="d-flex align-items-center col-md-11">
                <h2>Panel general</h2>
                &nbsp;<h3 id="txtDescripcion">(fomentar un entorno saludable)</h3>
            </div>
            <div class="spaceForm col-md-1 float-lg-right justify-content-end">
            </div>
        </div>
    </div>
    <div id="pnlFiltros" class="col-md-12 c-ext">
        <div class="d-flex flex-wrap">
            <div class="spaceForm col-md-3">
                *Empresa:
                <br />
                <select id="ddlEmpresa" class="campos_importantes" onchange="panelGeneralOnChange.empresa();">
                    <option value="0">Seleccione</option>
                </select>
            </div>
            <div class="spaceForm col-md-3" id="div-subEmpresa">
                Sub-empresa:
                <br />
                <select id="ddlSubEmpresa" onchange="panelGeneralOnChange.subempresa();">
                    <option value="0">Seleccione</option>
                </select>
            </div>
            <div class="spaceForm col-md-2">
                *Centro de trabajo:
                <br />
                <select id="ddlCentroDeTrabajo" class="campos_importantes" onchange="panelGeneralOnChange.centroDeTrabajo();">
                    <option value="0">Seleccione</option>
                </select>
            </div>
            <div id="pnlCicloEvaluacion" class="spaceForm col-md-2">
                *Ciclo de evaluación:
                <br />
                <select id="ddlCicloEvaluacion" class="campos_importantes" onchange="panelGeneralOnChange.cicloEvaluacion();">
                    <option value="0">Seleccione</option>
                </select>
            </div>
            <div id="pnlAlcance" class="spaceForm col-md-2">
                *Alcance:
                <br />
                <select id="ddlAlcance" class="campos_importantes" onchange="panelGeneralOnChange.alcance();">
                    <option value="0">Seleccione</option>
                </select>
            </div>
        </div>
    </div>


    <div id="pnlGeneral" class="container-fluid p-0 mt-5" style="display: none;">
        <nav class="borderBottomPanel  mb-4">
            <div id="nav-tab-panel-general" class="nav nav-tabs d-flex col-md-12 justify-content-around" role="tablist">
                <a id="nav-tab-proceso" aria-controls="" aria-selected="true" class="indicePanel m-0 p-0 active" data-toggle="tab" href="#nav-proceso" role="tab">
                    <h6 class="m-0 p-0">Proceso</h6>
                </a>
                <a id="nav-tab-acontecimientoTraumatico" aria-controls="" aria-selected="false" class="indicePanel m-0 p-0" data-toggle="tab" href="#nav-acontecimientoTraumatico" role="tab">
                    <h6 id="nav-tab-ats-titulo" class="m-0 p-0">Acontecimiento traumático</h6>
                </a>
                <a id="nav-tab-categoriasRiesgo" aria-controls="" aria-selected="false" class="indicePanel m-0 p-0" data-toggle="tab" href="#nav-categoriasRiesgo" role="tab">
                    <h6 class="m-0 p-0">Categorías de riesgo</h6>
                </a>
                <a id="nav-tab-buzonQuejas" aria-controls="" aria-selected="false" class="indicePanel m-0 p-0" data-toggle="tab" href="#nav-buzonQuejas" role="tab">
                    <h6 class="m-0 p-0">Buzón de quejas</h6>
                </a>
                <a id="nav-tab-planDeAccion" aria-controls="" aria-selected="false" class="indicePanel m-0 p-0" data-toggle="tab" role="tab" style="display:none">
                    <h6 id="tooltipPlan" class="m-0 p-0">Plan de Acción</h6>
                </a>
            </div>
        </nav>
        <div id="nav-tabContentPanelGeneral" class="tab-content">
            <div id="nav-proceso" aria-labelledby="nav-tab-proceso" class="tab-pane fade show active" role="tabpanel">
                <div class="d-flex flex-wrap justify-content-center align-items-end">
                    <div class="col-md-4">
                        <h2 class="d-flex align-items-center titlePanel"><span>1</span>Identificación
                             <i class="tool">?<span class="tooltext"> La fórmula para calcular el % de avance para “Cuestionarios enviados”: X = (Total de envíos realizados) / (Total de trabajadores).<br />
                                 La fórmula para calcular el % de avance para “Seguimiento de Cuestionarios”:
  X = (Total de envíos contestados) / (Total de envíos realizados).
                             </span>
                             </i>
                        </h2>

                        <div class="d-flex ml-5 align-items-center">
                            <div id="idenEnvioCirculo" class="circlePanel cienPanel d-flex align-items-center justify-content-center">
                            </div>
                            <a href="WfIdentificacion.aspx?accion=5">
                                <h4 class="SubPanel">Cuestionarios
                            <br />
                                    enviados</h4>
                            </a>
                        </div>
                    </div>
                    <div class="d-flex flex-column col-md-1 text-center">
                        <div id="idenEnvioDescarga">
                            <h6>REPORTE</h6>
                            <button class="btnDownloadPanel">
                                <img src="AppTema/imagenes/panelGeneral/download.svg" /></button>
                        </div>
                    </div>
                    <div class="col-md-4 p-md-0">
                        <div class="p-4 position-relative col-12 d-flex justify-content-between align-items-baseline p-0">
                            <div class="ceroPorsentaje d-flex flex-column">
                                <span>0</span>
                                <img src="AppTema/imagenes/panelGeneral/poligono.svg" />
                            </div>
                            <div class="cienPorsentaje d-flex flex-column">
                                <span>100<span class="porsentaje">%</span></span>
                                <img src="AppTema/imagenes/panelGeneral/poligono.svg" />
                            </div>
                        </div>
                        <div class="graficaPanel p-0 pt-4 d-flex flex-column col-md-12">
                            <img src="AppTema/imagenes/panelGeneral/boy.svg" />
                            <div id="idenEnvioBarra" class="cienPanel" style="width: 100%;"></div>
                        </div>
                    </div>
                    <div class="col-md-3 mt-2 d-flex justify-content-center align-items-center">
                        <div class="col-8 text-center">
                            <div class="d-flex justify-content-around">
                                <div class="d-flex flex-column text-center">
                                    <img src="AppTema/imagenes/panelGeneral/man.svg" />
                                    <span id="idenEnvioAvanceM" class="mt-2">346 / 346</span>
                                </div>
                                <div class="d-flex flex-column text-center">
                                    <img src="AppTema/imagenes/panelGeneral/woman.svg" />
                                    <span id="idenEnvioAvanceF" class="mt-2">11 / 11</span>
                                </div>
                            </div>
                            <div>
                                <h4 id="idenEnvioAvanceA">357 / 357</h4>
                            </div>
                        </div>
                    </div>
                </div>
                <!-- Cuestionarios enviados -->

                <div class="d-flex flex-wrap justify-content-center align-items-end">
                    <div class="col-md-4">
                        <div class=" mt-4 pt-3 d-flex ml-5 align-items-center">
                            <div id="idenSeguimientoCirculo" class="circlePanel verdeOscuroPanel d-flex align-items-center justify-content-center">
                            </div>
                            <a href="WfIdentificacion.aspx?accion=6">
                                <h4 class="SubPanel">Seguimiento
                            <br />
                                    de cuestionario</h4>
                            </a>
                        </div>
                    </div>
                    <div class="d-flex flex-column col-md-1 text-center">
                        <div id="idenSeguimientoDescarga">
                            <h6>REPORTE</h6>
                            <button class="btnDownloadPanel">
                                <img src="AppTema/imagenes/panelGeneral/download.svg" /></button>
                        </div>
                    </div>
                    <div class="col-md-4 p-md-0">
                        <div class="graficaPanel p-0 pt-5 d-flex flex-column col-md-12">
                            <img class="pt-3" src="AppTema/imagenes/panelGeneral/boy.svg" />
                            <div id="idenSeguimientoBarra" class="mt-3 verdeOscuroPanel" style="width: 85%;"></div>
                        </div>
                    </div>
                    <div class="col-md-3 mt-2 d-flex justify-content-center align-items-center">
                        <div class="col-8 text-center">
                            <div class="d-flex justify-content-around">
                                <div class="d-flex flex-column text-center">
                                    <img src="AppTema/imagenes/panelGeneral/man.svg" />
                                    <span id="idenSeguimientoAvanceM" class="mt-2">346 / 346</span>
                                </div>
                                <div class="d-flex flex-column text-center">
                                    <img src="AppTema/imagenes/panelGeneral/woman.svg" />
                                    <span id="idenSeguimientoAvanceF" class="mt-2">11 / 11</span>
                                </div>
                            </div>
                            <div>
                                <h4 id="idenSeguimientoAvanceA">357 / 357</h4>
                            </div>
                        </div>
                    </div>
                </div>
                <!-- Seguimiento de cuestionario -->

                <div class="d-flex flex-wrap justify-content-center align-items-end">
                    <div class="col-md-4 mt-4 pt-1">
                        <h2 class="d-flex align-items-center titlePanel"><span>2</span>Análisis
                            <i class="tool">?<span class="tooltext">La fórmula para calcular el % de avance para “Diagnóstico de Control”: X = (Total de trabajadores en Control ) / (Total de trabajadores).
                                <br />
                                La fórmula para calcular el % de avance para “Diagnóstico de Prevención”:
  X = (Total de trabajadores en Prevención ) / (Total de trabajadores).

                            </span>
                            </i>
                        </h2>
                        <div class="d-flex ml-5 align-items-center">
                            <div id="anControlCirculo" class="circlePanel sesentaPanel d-flex align-items-center justify-content-center">
                            </div>
                            <a href="WfAnalisis.aspx?accion=7&valor=4&clasificacion=1">
                                <h4 class="SubPanel">Diagnóstico
                            <br />
                                    de control</h4>
                            </a>
                        </div>
                    </div>
                    <div class="d-flex flex-column col-md-1 text-center">
                        <div id="anControlDescarga">
                            <h6>REPORTE</h6>
                            <button class="btnDownloadPanel">
                                <img src="AppTema/imagenes/panelGeneral/download.svg" /></button>
                        </div>
                    </div>
                    <div class="col-md-4 p-md-0">
                        <div class="graficaPanel p-0 pt-6 d-flex flex-column col-md-12">
                            <img class="pt-5" src="AppTema/imagenes/panelGeneral/boy.svg" />
                            <div id="anControlBarra" class="mt-5 sesentaPanel" style="width: 65%;"></div>
                        </div>
                    </div>
                    <div class="col-md-3 mt-2 d-flex justify-content-center align-items-center">
                        <div class="col-8 text-center">
                            <div class="d-flex justify-content-around">
                                <div class="d-flex flex-column text-center">
                                    <img src="AppTema/imagenes/panelGeneral/man.svg" />
                                    <span id="anControlAvanceM" class="mt-2">346 / 346</span>
                                </div>
                                <div class="d-flex flex-column text-center">
                                    <img src="AppTema/imagenes/panelGeneral/woman.svg" />
                                    <span id="anControlAvanceF" class="mt-2">11 / 11</span>
                                </div>
                            </div>
                            <div>
                                <h4 id="anControlAvanceA">357 / 357</h4>
                            </div>
                        </div>
                    </div>
                </div>
                <!-- Diagnóstico de control -->

                <div class="d-flex flex-wrap justify-content-center align-items-end">
                    <div class="col-md-4">
                        <div class=" mt-4 pt-3 d-flex ml-5 align-items-center">
                            <div id="anPrevencionCirculo" class="circlePanel verdeOscuroPanel d-flex align-items-center justify-content-center">
                            </div>
                            <a href="WfAnalisis.aspx?accion=7&valor=4&clasificacion=2">
                                <h4 class="SubPanel">Diagnóstico
                            <br />
                                    Prevención</h4>
                            </a>
                        </div>
                    </div>
                    <div class="d-flex flex-column col-md-1 text-center">
                        <div id="anPrevencionDescarga">
                            <h6>REPORTE</h6>
                            <button class="btnDownloadPanel">
                                <img src="AppTema/imagenes/panelGeneral/download.svg" /></button>
                        </div>
                    </div>
                    <div class="col-md-4 p-md-0">
                        <div class="graficaPanel p-0 pt-5 d-flex flex-column col-md-12">
                            <img class="pt-3" src="AppTema/imagenes/panelGeneral/boy.svg" />
                            <div id="anPrevencionBarra" class="mt-3 verdeOscuroPanel" style="width: 90%;"></div>
                        </div>
                    </div>
                    <div class="col-md-3 mt-2 d-flex justify-content-center align-items-center">
                        <div class="col-8 text-center">
                            <div class="d-flex justify-content-around">
                                <div class="d-flex flex-column text-center">
                                    <img src="AppTema/imagenes/panelGeneral/man.svg" />
                                    <span id="anPrevencionAvanceM" class="mt-2">346 / 346</span>
                                </div>
                                <div class="d-flex flex-column text-center">
                                    <img src="AppTema/imagenes/panelGeneral/woman.svg" />
                                    <span id="anPrevencionAvanceF" class="mt-2">11 / 11</span>
                                </div>
                            </div>
                            <div>
                                <h4 id="anPrevencionAvanceA">357 / 357</h4>
                            </div>
                        </div>
                    </div>
                </div>
                <!-- Diagnóstico Prevención -->

                <div class="d-flex flex-wrap justify-content-center align-items-end">
                    <div class="col-md-4 mt-4 pt-1">
                        <h2 class="d-flex align-items-center titlePanel"><span>3</span>Prevención/Promover
                            <i class="tool">?<span class="tooltext">La fórmula para calcular el % de avance para “Envío de Recomendaciones”:
  X = (Total de trabajadores con Asignación) / (Total de trabajadores).

                                <br />
                                la fórmula para calcular el % de avance para “Seguimiento de Recomendaciones”:
  X = (Total de trabajadores con Asignación Cumplida) / (Total de trabajadores con Asignación).


                            </span>
                            </i>
                        </h2>
                        <div class="d-flex ml-5 align-items-center">
                            <div id="preproEnvioCirculo" class="circlePanel verdeOscuroPanel d-flex align-items-center justify-content-center">
                            </div>
                            <a href="WfPrevencion.aspx?accion=3">
                                <h4 class="SubPanel">Envío
                            <br />
                                    recomendaciones </h4>
                            </a>
                        </div>
                    </div>
                    <div class="d-flex flex-column col-md-1 text-center">
                        <div id="preproEnvioDescarga">
                            <h6>REPORTE</h6>
                            <button class="btnDownloadPanel">
                                <img src="AppTema/imagenes/panelGeneral/download.svg" /></button>
                        </div>
                    </div>
                    <div class="col-md-4 p-md-0">
                        <div class="graficaPanel p-0 pt-6 d-flex flex-column col-md-12">
                            <img class="pt-5" src="AppTema/imagenes/panelGeneral/boy.svg" />
                            <div id="preproEnvioBarra" class="mt-5 verdeOscuroPanel" style="width: 40%;"></div>
                        </div>
                    </div>
                    <div class="col-md-3 mt-2 d-flex justify-content-center align-items-center">
                        <div class="col-8 text-center">
                            <div class="d-flex justify-content-around">
                                <div class="d-flex flex-column text-center">
                                    <img src="AppTema/imagenes/panelGeneral/man.svg" />
                                    <span id="preproEnvioAvanceM" class="mt-2">346 / 346</span>
                                </div>
                                <div class="d-flex flex-column text-center">
                                    <img src="AppTema/imagenes/panelGeneral/woman.svg" />
                                    <span id="preproEnvioAvanceF" class="mt-2">11 / 11</span>
                                </div>
                            </div>
                            <div>
                                <h4 id="preproEnvioAvanceA">357 / 357</h4>
                            </div>
                        </div>
                    </div>
                </div>
                <!-- Envío de recomendaciones -->

                <div class="d-flex flex-wrap justify-content-center align-items-end">
                    <div class="col-md-4">
                        <div class=" mt-4 pt-4 d-flex ml-5 align-items-center">
                            <div id="preproSeguimientoCirculo" class="circlePanel cuerentaPanel d-flex align-items-center justify-content-center">
                            </div>
                            <a href="WfPrevencion.aspx?accion=4">
                                <h4 class="SubPanel">Seguimiento
                            <br />
                                    recomendaciones </h4>
                            </a>
                        </div>
                    </div>
                    <div class="d-flex flex-column col-md-1 text-center">
                        <div id="preproSeguimientoDescarga">
                            <h6>REPORTE</h6>
                            <button class="btnDownloadPanel">
                                <img src="AppTema/imagenes/panelGeneral/download.svg" /></button>
                        </div>
                    </div>
                    <div class="col-md-4 p-md-0">
                        <div class="graficaPanel p-0 pt-5 d-flex flex-column col-md-12">
                            <img class="pt-3" src="AppTema/imagenes/panelGeneral/boy.svg" />
                            <div id="preproSeguimientoBarra" class="mt-3 cuerentaPanel" style="width: 45%;"></div>
                        </div>
                    </div>
                    <div class="col-md-3 mt-2 d-flex justify-content-center align-items-center">
                        <div class="col-8 text-center">
                            <div class="d-flex justify-content-around">
                                <div class="d-flex flex-column text-center">
                                    <img src="AppTema/imagenes/panelGeneral/man.svg" />
                                    <span id="preproSeguimientoAvanceM" class="mt-2">346 / 346</span>
                                </div>
                                <div class="d-flex flex-column text-center">
                                    <img src="AppTema/imagenes/panelGeneral/woman.svg" />
                                    <span id="preproSeguimientoAvanceF" class="mt-2">11 / 11</span>
                                </div>
                            </div>
                            <div>
                                <h4 id="preproSeguimientoAvanceA">357 / 357</h4>
                            </div>
                        </div>
                    </div>
                </div>
                <!-- Seguimiento recomendaciones -->
            </div>
            <div id="nav-acontecimientoTraumatico" aria-labelledby="nav-tab-acontecimientoTraumatico" class="tab-pane fade" role="tabpanel">


                <div class="container-fluid mt-5 p-0 d-flex justify-content-center">
                    <div class="d-flex col-md-11 justify-content-between">
                        <div class="d-flex flex-wrap col-md-0 align-items-center">
                            <div class="circlePanel d-flex align-items-center justify-content-center muyAlto">
                                <span class="porcentajeCirculo"><span id="atsCandidatoCirculo">90</span><span style="font-weight: 100; font-size: 24px">%</span></span>
                            </div>
                            <a href="WfAnalisis.aspx?accion=7&valor=4&clasificacion=1">
                                <h4 class="SubPanel">Candidatos<br />
                                    para Control</h4>
                            </a>
                            <h6 id="atsCandidatoAvanceA" class="col-12 text-center">710 / 750</h6>

                        </div>
                        <div class="col-md-5 mb-4 pb-2 justify-content-around d-flex">
                            <div class="col-md-5 d-flex flex-column text-center">
                                <img src="AppTema/imagenes/panelGeneral/man.svg" />
                                <h6>Hombres</h6>
                                <div class="d-flex justify-content-between">
                                    <h6 id="atsCandidatoAvanceM">40 / 350</h6>
                                    &nbsp;<h6 id="atsNoCandidatoAvanceM">40 / 350</h6>
                                </div>

                            </div>
                            <div class="col-md-5 d-flex flex-column text-center">
                                <img src="AppTema/imagenes/panelGeneral/woman.svg" />
                                <h6>Mujeres</h6>
                                <div class="d-flex justify-content-between">
                                    <h6 id="atsCandidatoAvanceF">40 / 350</h6>
                                    &nbsp;<h6 id="atsNoCandidatoAvanceF">40 / 350</h6>
                                </div>

                            </div>
                        </div>



                        <div class="d-flex flex-wrap col-md-0 align-items-center">
                            <div class="circlePanel d-flex align-items-center justify-content-center noRequerido">
                                <span class="porcentajeCirculo"><span id="atsNoCandidatoCirculo">10</span><span style="font-weight: 100; font-size: 24px">%</span></span>
                            </div>
                            <a href="WfAnalisis.aspx?accion=7&valor=4&clasificacion=2">
                                <h4 class="SubPanel">Candidatos<br />
                                    para Prevención</h4>
                            </a>
                            <h6 id="atsNoCandidatoAvanceA" class="col-12 text-center ">40 / 750</h6>

                        </div>

                    </div>

                </div>
            </div>
            <div id="nav-categoriasRiesgo" aria-labelledby="nav-tab-categoriasRiesgo" class="tab-pane fade" role="tabpanel">
                <div class="container-fluid">
                    <div class="d-flex justify-content-end mt-5 mb-5">
                        <div class="col-md-10 d-flex align-items-center justify-content-around">
                            <h3 class="mr-5">Niveles de riesgo</h3>
                            <div class="justify-content-center d-flex align-items-center categoriasRiesgo muyAlto tooltip-pnl-general">Muy alto<span id="tooltipMuyAlto" class="tooltext-pnl-general tooltext-pnl-riesgo"></span></div>
                            <div class="justify-content-center d-flex align-items-center categoriasRiesgo alto tooltip-pnl-general">Alto<span id="tooltipAlto" class="tooltext-pnl-general tooltext-pnl-riesgo"></span></div>
                            <div class="justify-content-center d-flex align-items-center categoriasRiesgo medio tooltip-pnl-general">Medio<span id="tooltipMedio" class="tooltext-pnl-general tooltext-pnl-riesgo"></span></div>
                            <div class="justify-content-center d-flex align-items-center categoriasRiesgo bajoP tooltip-pnl-general">Bajo<span id="tooltipBajo" class="tooltext-pnl-general tooltext-pnl-riesgo"></span></div>
                            <div class="justify-content-center d-flex align-items-center categoriasRiesgo nulo tooltip-pnl-general">Nulo<span id="tooltipNulo" class="tooltext-pnl-general tooltext-pnl-riesgo"></span></div>
                        </div>
                    </div>
                </div>

                <div class="position-relative">
                    <div class="position-absolute col-md-3 mt-5 d-flex justify-content-center align-items-center">
                        <div class="col-8 text-center">
                            <div class="d-flex justify-content-around">
                                <div class="d-flex flex-column text-center">
                                    <img src="AppTema/imagenes/panelGeneral/man.svg" />
                                    <span id="categoriasRiesgoAvanceM" class="mt-2">346 / 346</span>
                                </div>
                                <div class="d-flex flex-column text-center">
                                    <img src="AppTema/imagenes/panelGeneral/woman.svg" />
                                    <span id="categoriasRiesgoAvanceF" class="mt-2">11 / 11</span>
                                </div>
                            </div>
                            <div>
                                <h4 id="categoriasRiesgoAvanceA">357 / 357</h4>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="container-fluid d-flex">
                    <div id="dominiosDinamicos" class="col-md-8 d-flex align-items-end flex-column pr-4">
                        <div class="mb-5 mt-2">
                            <h6>Dominios</h6>
                        </div>
                    </div>
                    <div class="borderPanel p-0 col-md-4">
                        <div class="mb-5 mt-2 d-flex align-items-center">
                            <img class="mr-3" src="AppTema/imagenes/panelGeneral/poligonoOrange.png" />
                            <h6 class="m-0">Categorías</h6>
                        </div>
                        <div id="categoriasDinamicas"></div>

                        <div class="mb-5 d-flex align-items-center flex-wrap">
                            <div class="col-8 ml-5 mr-5 text-center">
                                <img style="transform: rotate(90deg);" class="" src="AppTema/imagenes/panelGeneral/poligonoOrange.png" />
                            </div>
                            <div class="ml-2 p-0 position-relative col-md-5 cardPanel d-flex align-items-center">
                                <h2 id="categoriaPromedioFinal" class="position-absolute titleCategorias">0</h2>
                                <svg height="97.142" viewBox="0 0 139.206 117.142" width="109.206" xmlns="http://www.w3.org/2000/svg">
                                    <path id="categoriaPromedioFinalColor" d="M1410.608,529.082a25.3,25.3,0,0,1,11.773,18.8,20.408,20.408,0,1,0-11.773-18.8Zm-13.378,41.8a20.412,20.412,0,1,0-20.417-20.409,20.411,20.411,0,0,0,20.417,20.409Zm8.662,1.392h-17.322a26.176,26.176,0,0,0-26.143,26.143v21.19l.059.33,1.459.459a119.079,119.079,0,0,0,35.541,5.726c19.214,0,30.343-5.472,31.039-5.828l1.357-.686h.145v-21.19a26.164,26.164,0,0,0-26.134-26.143Zm33.776-21.071h-17.186a25.154,25.154,0,0,1-7.77,17.525,31.05,31.05,0,0,1,22.191,29.723v6.524c16.972-.621,26.753-5.429,27.4-5.752l1.358-.695h.152v-21.19a26.17,26.17,0,0,0-26.143-26.134Zm-78.26-1.391a20.287,20.287,0,0,0,10.858-3.156,25.3,25.3,0,0,1,9.5-16.117c.017-.38.061-.753.061-1.145a20.418,20.418,0,1,0-20.419,20.417Zm18.341,18.916a25.188,25.188,0,0,1-7.763-17.431c-.636-.044-1.273-.094-1.915-.094h-17.322a26.164,26.164,0,0,0-26.143,26.134v21.19l.05.33,1.459.458a122.5,122.5,0,0,0,29.443,5.531v-6.4a31.051,31.051,0,0,1,22.19-29.723Zm0,0" fill="#9BE5F7" transform="translate(-1326.605 -508.98)">
                                    </path>
                                </svg>
                            </div>
                            <div class="col-md-6 ml-3">
                                <h2>Calificación Final</h2>
                            </div>

                        </div>
                    </div>
                </div>

            </div>


            <div id="nav-buzonQuejas" aria-labelledby="nav-tab-buzonQuejas" class="tab-pane fade" role="tabpanel">
                <div class="container-fluid mt-5 p-0 d-flex justify-content-center">
                    <div class="d-flex col-md-11 justify-content-between">
                        <div class="d-flex flex-wrap col-md-0 align-items-center ">
                            <div id="buzonQuejasPnlCirculo" class="tooltip-pnl-general circlePanel d-flex align-items-center justify-content-center rojoPanel">
                                <span class="porcentajeCirculo"><span id="buzonQuejasCirculo">90</span><span style="font-weight: 100; font-size: 24px">%</span></span>
                                <i class="tool position-absolute p-4 m-0 tooltext-pnl-percentage">? <span class="tooltext">Verde Obscuro = No Resueltas <= 10%<br />
                                    Verde Claro = No Resueltas > 10% y <= 20%<br />
                                    Amarillo = No Resueltas > 20% y <= 30%<br />
                                    Naranja = No Resueltas > 30% y <= 40%<br />
                                    Rojo = No Resueltas > 40%</span>

                                </i>

                            </div>

                            <a href="WfBuzonDeQuejas.aspx?accion=3">
                                <h4 class="SubPanel">Quejas no<br />
                                    resueltas</h4>
                            </a>
                            <h6 id="buzonQuejasAvanceA" class="col-12 text-center">710 / 750</h6>

                        </div>
                        <div class="col-md-5 justify-content-around d-flex">
                            <div class="col-md-5 mb-4 pb-2 d-flex flex-column text-center tooltip-pnl-general">
                                <img class="mb-1" src="AppTema/imagenes/panelGeneral/man.svg" />
                                <h6>Hombres</h6>
                                <div class="d-flex justify-content-between">
                                    <h6 id="buzonQuejasAvanceM">40 / 350</h6>
                                    &nbsp;<h6 id="buzonDenunciasAvanceM">40 / 350</h6>
                                </div>
                                <span class="pl-0 pr-0 tooltext-pnl-people">Quejas no Resueltas / Total Quejas</span>
                            </div>
                            <div class="col-md-5 mb-4 pb-2 d-flex flex-column text-center tooltip-pnl-general">
                                <img class="mb-1" src="AppTema/imagenes/panelGeneral/woman.svg" />
                                <h6>Mujeres</h6>
                                <div class="d-flex justify-content-between">
                                    <h6 id="buzonQuejasAvanceF">40 / 350</h6>
                                    &nbsp;<h6 id="buzonDenunciasAvanceF">40 / 350</h6>
                                </div>
                                <span class="pl-0 pr-0 tooltext-pnl-people">Denuncias no Resueltas / Total Denuncias</span>
                            </div>
                        </div>



                        <div class="d-flex flex-wrap col-md-0 align-items-center tooltip-pnl-general">
                            <div id="buzonDenunciasPnlCirculo" class="circlePanel d-flex align-items-center justify-content-center rojoPanel">
                                <span class="porcentajeCirculo"><span id="buzonDenunciasCirculo">10</span><span style="font-weight: 100; font-size: 24px">%</span></span>
                                <i class="tool position-absolute p-4 m-0 tooltext-pnl-percentage">? <span class="tooltext">Verde Obscuro = No Resueltas <= 10%<br />
                                    Verde Claro = No Resueltas > 10% y <= 20%<br />
                                    Amarillo = No Resueltas > 20% y <= 30%<br />
                                    Naranja = No Resueltas > 30% y <= 40%<br />
                                    Rojo = No Resueltas > 40%</span>

                                </i>
                            </div>
                            <a href="WfBuzonDeQuejas.aspx?accion=3">
                                <h4 class="SubPanel">Denuncias no<br />
                                    resueltas</h4>
                            </a>
                            <h6 id="buzonDenunciasAvanceA" class="col-12 text-center ">40 / 750</h6>

                        </div>

                    </div>

                </div>
            </div>
        </div>

    </div>
    <div class="container-fluid mt-1 p-0 d-flex justify-content-center">
        <div id="barChartATS" class="graphics ml-3 p-0" style="display: none; margin-top: 10px"></div>
        <div id="barChartBuzonQD" class="graphics ml-3 p-0" style="display: none; margin-top: 10px"></div>
    </div>
    <br />
    <div id="camposObligatorios" class="col-md-12 col-xs-12 mb-5" style="display: block">
        <div class="obligatorios">
            <div></div>
            * Campos obligatorios
        </div>
    </div>
</asp:Content>
