<%@ Page Language="C#" MasterPageFile="~/MasterADH.Master" AutoEventWireup="true" CodeBehind="WfPrevencion.aspx.cs" Inherits="ADHAdmin.WfPrevencion" Culture="es-MX" UICulture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script type="text/javascript">
        $(document).ready(function () {
            fn_iniciaTablasPrevencion();
            fn_iniciaFuncionesGeneralesPrevencion();

        });
    </script>

    <asp:HiddenField ID="modulo" runat="server" Value="0" />

    <div class="col-md-12">
        <h2>Prevención/Promover</h2>
    </div>
    <div id="panelEmpresasPrevencion" class="col-md-12 c-ext">
        <div id="panelFiltrosPrevencion">

            <div class="d-flex flex-wrap">
                <div class="spaceForm col-md-2">
                    Empresa:
                        <br />
                    <select id="ddlEmpresa" onchange="prevencionOnChange.empresa();">
                        <option value="0">Seleccione</option>
                    </select>
                </div>
                <div class="spaceForm col-md-2" id="div-subEmpresa">
                    Sub-empresa:
                         <br />
                    <select id="ddlSubEmpresa" onchange="prevencionOnChange.subempresa();">
                        <option value="0">Seleccione</option>
                    </select>
                </div>
                <div class="spaceForm col-md-2">
                    Centro de trabajo:
                        <select id="ddlCentroDeTrabajo" onchange="prevencionOnChange.centroDeTrabajo();">
                            <option value="0">Seleccione</option>
                        </select>
                </div>
                <div id="filtroCodigoPlanAccion" class="spaceForm col-md-2" style="display: none">
                    Código de Plan de Acción:
                        <input type="text" id="txtCodigoPlanAccion" maxlength="30" class="campos_importantes" disabled="disabled" />
                </div>
                <div id="filtroEstatusPlanAccion" class="spaceForm col-md-2" style="display: none">
                    Estatus:
                            <select id="ddlEstatusPlanAccion" onchange="" disabled="disabled">
                                <option value="0">Seleccione</option>
                            </select>
                </div>


                <%--                <div class="spaceForm col-md-3">
                    Depto/Sección/Área:
                       <select id="ddlAreaDeTrabajo">
                           <option value="0">Seleccione</option>
                       </select>
                </div>--%>
            </div>

        </div>
        <div id="panelConsultaPrevencion" style="display: none">
            <div class="d-flex flex-wrap">
                <div class="col-md-12 no-padding">
                    <div class="tabla-01">
                        <br />
                        <br />
                        <table id="tablaConsultaPrevencion" style="width: 100%">
                            <thead>
                                <tr>
                                    <th>Nombre del evento</th>
                                    <th>Tipo de evento</th>
                                    <th>Tipo de asignación</th>
                                    <th>Plan preventivo</th>
                                    <th>Fecha de creación</th>
                                    <th></th>
                                </tr>
                            </thead>
                        </table>
                    </div>
                </div>
            </div>
        </div>

        <div id="panelModificacionPrevencion" style="display: none">
            <div class="d-flex flex-wrap">
                <div class="col-md-12 no-padding">
                    <div class="tabla-01">
                        <br />
                        <br />
                        <table id="tablaModificacionPrevencion" style="width: 100%">
                            <thead>
                                <tr>
                                    <th>Nombre del evento</th>
                                    <th>Tipo de evento</th>
                                    <th>Tipo de asignación</th>
                                    <th>Plan preventivo</th>
                                    <th>Fecha de creación</th>
                                    <th></th>
                                    <%--                              <th></th>
                                <th></th>--%>
                                </tr>
                            </thead>
                        </table>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div id="panelEventosPrevencion" style="display: none">

        <div class="col-md-12 c-ext mt-4">
            <div class="d-flex flex-wrap">
                <div id="panelTipoAccionDescripciones">
                    <div class="d-flex flex-wrap justify-content-between">

                        <div class="spaceForm col-md-8 d-flex flex-column">
                            <h6>*Tipo acción:</h6>

                            <div id="divTipoAccionEvento">
                                <div class="d-flex flex-wrap align-items-baseline">
                                    <div class="d-flex align-items-center col-md-0">
                                        <input type="radio" id="radioBtnEventoPrevencion" name="radioButtonTipoAccion" value="1" /><p class="ml-1">Evento</p>
                                    </div>
                                    <div class="col-md-10">
                                        <p class="actionPrevenir">
                                            Este es una actividad que se realizará pero no estará clasificada por las categorías, dimensiones o dominios 
                                            de la NOM-035, es decir, es una actividad libre, como ejemplos pueden ser: una carrera, un congreso, una semana 
                                            de la salud.
                                        </p>
                                    </div>
                                </div>
                            </div>




                            <div id="divTipoAccionRecomendacion">
                                <div class="mt-4 mb-5 d-flex flex-wrap align-items-baseline">
                                    <div class="d-flex align-items-center  col-md-0">
                                        <input type="radio" id="radioBtnRecomendacionPrevencion" name="radioButtonTipoAccion" value="2" />
                                        <p class="ml-1">Recomendación</p>
                                    </div>
                                    <div class="col-md-10">
                                        <p class="actionPrevenir">
                                            Esta es una actividad que puede surgir como indicación de un especialista o experto de la 
                                            salud y que necesariamente estará clasificada dentro de una categoría, dominio y dimensión de 
                                            la NOM-035, como ejemplo: manejo de las herramientas de trabajo, categoría: “Ambiente de trabajo”, 
                                            dominio: “Condiciones en el ambiente de trabajo”, dimensión: “Condiciones peligrosas e inseguras”.
                                        </p>
                                    </div>
                                </div>

                            </div>
                        </div>

                        <div class="spaceForm col-md-3 p-0 divAdjuntarDescargarDoc" id="divAdjuntarEvidenciaPrevencion" style="display: none">
                            <div class="text-center mb-2">
                                <div class="adjuntarDescargarDoc">
                                    <img src="AppTema/images/clip.svg" />
                                    <button type="button" class="btn btn-red m-2" onclick="controlarCargaDeArchivos(2);">Adjuntar evidencia</button>
                                    <input id="btnAdjuntarEvidenciaPrevencion" type="file" class=" btn btn-secondary" style="display: none;" />
                                    <label id="lblCargaArchivoEvidenciaMensajePrevencion" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div id="panelCamposEvento" style="display: none">
                <div class="d-flex flex-wrap">
                    <div class="spaceForm col-md-3" id="divTipoAcccionPre">
                        Tipo acción:
                     <br />
                        <label id="lblTipoAccionPrevencion" />

                    </div>
                    <div id="divNivelPrioridad" class="spaceForm col-md-3" style="display: none">
                        Nivel:
                        <br />
                        <input type="text" id="txtNivelPrioridadPlan" maxlength="30" disabled="disabled" />
                    </div>
                    <div id="divClasificacionPlan" class="spaceForm col-md-3" style="display: none">
                        Clasificación de plan:
                        <br />
                        <input type="text" id="txtClasificacionPlan" maxlength="30" disabled="disabled" />
                    </div>
                    <div id="divNivelRiesgo" class="spaceForm col-md-3" style="display: none">
                        Nivel de riesgo:
                        <br />
                        <label id="lblNivelRiesgoPlan" />
                    </div>
                </div>
                <div class="d-flex flex-wrap">
                    <div class="spaceForm col-md-3">
                        *Tipo de evento:
                    <br />
                        <select id="ddlEventosPrevencion" class="campos_importantes">
                            <option value="0">Seleccione</option>
                        </select>
                    </div>
                    <div class="spaceForm col-md-3">
                        *Nombre:
                    <input type="text" id="txtNombreEvento" maxlength="30" class="campos_importantes" />
                    </div>
                    <div class="spaceForm col-md-3">
                        *Sede/Ubicación/URL:
                    <input type="text" id="txtSedeUbicacion" maxlength="1000" class="campos_importantes" />
                    </div>
                    <div class="spaceForm col-md-2 d-flex flex-wrap">
                        <p class="col-12 p-0">*Tipo de formato:</p>
                        <div class="d-flex align-items-center">
                            <input type="radio" id="radioBtnTipoFormato_1" name="radioButtonTipoFormato" value="1" />
                            <p class="ml-1">Presencial</p>
                        </div>
                        <div class="d-flex align-items-center ml-2 ">
                            <input type="radio" id="radioBtnTipoFormato_2" name="radioButtonTipoFormato" value="2" />
                            <p class="ml-1">Virtual</p>
                        </div>


                    </div>
                    <div class="spaceForm col-md-3" id="FechaNacimientoPrevencion">
                        *Inicio:
                    <br />
                        <div class="input-append" id='dateTimePickerFechaInicioEventoPrevencion'>
                            <input id="txtFechaInicioEventoPrevencion" maxlength="10" class="form-control campos_importantes" placeholder="dd/mm/aaaa" />
                            <span class='add-on'>
                                <i data-date-icon='fa fa-calendar'></i>
                            </span>
                        </div>
                    </div>

                    <div class="spaceForm col-md-3" id="FechaVigenciaPrevencion">
                        *Vigencia:
                    <br />
                        <div class="input-append" id='dateTimePickerFechaVigenciaPrevencion'>
                            <input id="txtFechaVigenciaPrevencion" maxlength="10" class="form-control campos_importantes" placeholder="dd/mm/aaaa" />
                            <span class='add-on'>
                                <i data-date-icon='fa fa-calendar'></i>
                            </span>
                        </div>
                    </div>
                    <div class="spaceForm minMax71 col-md-3  d-flex flex-wrap">
                        <p class="col-12 p-0">*Asignación a plan preventivo:</p>
                        <div class="d-flex align-items-center">
                            <input type="radio" id="radioBtnPlanPre_1" name="radioButtonPreventivo" value="1" />
                            <p class="ml-1">Si</p>
                        </div>
                        <div class="d-flex align-items-center ml-4">
                            <input type="radio" id="radioBtnPlanPre_2" name="radioButtonPreventivo" value="0" />
                            <p class="ml-1">No</p>
                        </div>


                    </div>

                    <div class="spaceForm minHeight71 col-md-3">
                        *Comentarios:
                        <br />
                        <textarea class="campos_importantes position-relative" id="txtComentariosEventoPrevencion" rows="4" maxlength="5000" onkeyup="fn_conteocaracteres(this, 'charNumComentarios');"></textarea>
                        <p style="bottom: -15px; right: 15px;" class="position-absolute" id="charNumComentarios">0/5000</p>
                    </div>
                    <div class="spaceForm col-md-3 p-0 divAdjuntarDescargarDoc" id="divAdjuntarMaterialPrevencion">
                        <div class="text-center mb-2">
                            <div class="adjuntarDescargarDoc">
                                <img src="AppTema/images/clip.svg" />
                                <button type="button" class="btn btn-red m-2" onclick="controlarCargaDeArchivos(1);">Adjuntar material</button>
                                <input id="btnAdjuntarMaterialPrevencion" type="file" class="btn btn-secondary" style="display: none;" />
                                <label id="lblCargaArchivosMensajePrevencion" />
                            </div>
                        </div>
                    </div>



                    <div class="spaceForm col-md-3 minMax71 d-flex flex-wrap">
                        <p class="col-12 p-0">*Tipo de asignación:</p>
                        <div id="divRadioBtnAsignacion_1">
                            <div class="d-flex align-items-center">
                                <input type="radio" id="radioBtnAsignacion_1" name="radioButtonTipoAsignacion" value="1" onclick="fn_muestraAsignacionIndividual();" />
                                <p class="ml-1">Individual</p>
                            </div>

                        </div>

                        <div id="divRadioBtnAsignacion_2">
                            <div class="d-flex align-items-center ml-4">
                                <input type="radio" id="radioBtnAsignacion_2" name="radioButtonTipoAsignacion" value="2" onclick="fn_muestraAsignacionGrupal();" />
                                <p class="ml-1">Grupal</p>
                            </div>
                        </div>
                    </div>

                    <asp:HiddenField ID="hiddenIdRecomendacionGeneral" runat="server"></asp:HiddenField>
                    <asp:HiddenField ID="hiddenIdPlanAccion" runat="server"></asp:HiddenField>
                    <asp:HiddenField ID="hiddenTipoRecomendacion" runat="server"></asp:HiddenField>
                    <asp:HiddenField ID="hiddenTipoAccion" runat="server"></asp:HiddenField>
                    <asp:HiddenField ID="hiddenIdNivel" runat="server"></asp:HiddenField>
                    <asp:HiddenField ID="hiddenIdRecomendacionCatalogo" runat="server"></asp:HiddenField>
                    <asp:HiddenField ID="hiddenModulo" runat="server"></asp:HiddenField>
                    <asp:HiddenField ID="hiddenIdCicloEvaluacion" runat="server"></asp:HiddenField>
                    <asp:HiddenField ID="hiddenDescEstatus" runat="server"></asp:HiddenField>
                    <asp:HiddenField ID="hiddendDesClasificacion" runat="server"></asp:HiddenField>
                    <asp:HiddenField ID="hiddenDescEstatusEvento" runat="server"></asp:HiddenField>
                     <asp:HiddenField ID="hiddenTieneEvidencia" runat="server"></asp:HiddenField>

                    <%-- Panel para la asignacion individual--%>
                    <div class="col-md-4 p-0" id="panelIndividual" style="display: none">
                        <div class="d-flex flex-wrap">

                            <div class="spaceForm col-md-6">
                                *Nombre del trabajador:
                        <input type="text" id="txtNombreTrabajador" maxlength="30" class="campos_importantes" disabled="disabled" />
                            </div>
                            <div class="spaceForm col-md-6">
                                <br />
                                <button id="btnAsignarIndividual" type="button" class="btn btn-red" onclick="fn_mostrarAsignacionIndividual();">Asignar trabajador</button>
                            </div>
                        </div>
                    </div>


                    <%-- Panel para la asignacion Grupal--%>
                    <div class="col-md-4 p-0" id="panelGrupal" style="display: none">
                        <div class="d-flex flex-wrap">
                            <div class="spaceForm col-md-7 pr-0">
                                *Número de participantes por grupos:
                        <br />
                                <div class="col-6 p-0">
                                    <input type="number" id="txtNumeroDeEmpleadosPorGrupo" class="campos_importantes form-control" min="0" max="999" onchange="fn_validaNumeroDeTrabajadores(this);" />
                                </div>
                            </div>
                            <div class="spaceForm col-md-5 center">
                                <br />
                                <button type="button" class="btn btn-red" onclick="fn_agregarFilasDeGrupos();">Agregar grupo</button>
                            </div>
                        </div>


                    </div>
                    <div id="panelTablaGrupos" style="display: none">
                        <%-- Espacio Para introducir la tabla --%>
                        <div class="d-flex flex-wrap">
                            <div class="row" style="width: 100%">
                                <div class="tabla-01  tabla-grupos mt-4">
                                    <div id="divTablaAsignarGrupos" style="display: block">
                                        <table id="tablaAsignarGrupos" style="width: 100%">
                                            <thead>
                                                <tr>
                                                    <th class="encaGrupos pl-0 text-center">Grupo</th>
                                                    <th class="encaGrupos1 pl-0 text-center">Fecha del evento</th>
                                                    <th class="encaGrupos pl-0 text-center">Hora inicio</th>
                                                    <th class="encaGrupos pl-0 text-center">Hora fin</th>
                                                    <th class="encaGrupos3 pl-0 text-center">Duración</th>
                                                    <th class="encaGrupos4 pl-0 text-center">Cupo</th>
                                                    <th class="encaGrupos2 pl-0 transparentColor"></th>
                                                    <th class="encaGrupos2 pl-0"></th>
                                                </tr>
                                            </thead>

                                        </table>
                                        <br />
                                    </div>
                                </div>
                            </div>

                        </div>
                        <%--Termina Espacio Para introducir la tabla --%>
                        <div class="d-flex flex-wrap">
                            <div class=" col-md-12 text-center">

                                <button type="button" class="btn btn-red" onclick="fn_mostrarAsignacionGrupal();" style="display: none">Asignar / Eliminar</button>
                            </div>
                        </div>

                    </div>

                </div>

                <div id="panelListasRecomendacion" style="display: none">
                    <div class="d-flex flex-wrap">

                        <div class="spaceForm col-md-3">
                            *Categoría:
                        <br />
                            <select id="ddlCategoriaPrevencion" class="campos_importantes">
                                <%--obtieneUsuarios();"--%>
                                <option value="0">Seleccione</option>
                            </select>
                        </div>
                        <div class="spaceForm col-md-3 ">
                            *Dominio:
                         <br />
                            <select id="ddlDominioPrevencion" class="campos_importantes">
                                <%--obtieneUsuarios();"--%>
                                <option value="0">Seleccione</option>
                            </select>
                        </div>
                        <div class="spaceForm col-md-3">
                            *Dimensión:
                        <select id="ddlDimensionPrevencion" class="campos_importantes">
                            <option value="0">Seleccione</option>
                        </select>
                        </div>
                    </div>

                </div>


            </div>




        </div>
        <div class="spaceForm col-md-12 col-xs-12">
            <div class="campos-obligatorios">
                <div></div>
                * Campos obligatorios 
            </div>
        </div>
    </div>


    <div id="panelBajaPrevencion" style="display: none">
        <div class="d-flex flex-wrap mt-4 c-ext">
            <div class="col-md-12 no-padding">
                <div class="tabla-01">
                    <br />
                    <br />
                    <table id="tablaBajaPrevencion" style="width: 100%">
                        <thead>
                            <tr>
                                <th>Nombre del evento</th>
                                <th>Tipo de evento</th>
                                <th>Tipo de asignación</th>
                                <th>Plan preventivo</th>
                                <th>Fecha de creación</th>
                                <th></th>
                            </tr>
                        </thead>
                    </table>
                </div>
            </div>
        </div>
    </div>



    <div id="consultaInfoPrevencion" style="display: none">
        <div id="consulta-txt-col" class="col-md-12 c-ext">
            <div id="divArchivosTrabajadorPrevencion" style="display: none">
            </div>

            <div class="d-flex flex-wrap">

                <div class="spaceForm col-md-3">
                    <samp>Empresa:</samp>
                    <label id="empresaConsultaPrevencion"></label>

                </div>
                <div class="spaceForm col-md-3" id="lblDiv-subEmpresa">
                    <samp>Sub-empresa:</samp>
                    <label id="subEmpresaConsultaPrevencion"></label>

                </div>
                <div class="spaceForm col-md-3">
                    <samp>Centro de trabajo:</samp>
                    <label id="centroTrabajoConsultaPrevencion"></label>

                </div>

                <div class="col-12">
                    <hr>
                </div>
            </div>

            <div class="d-flex flex-wrap">
                <div class="spaceForm col-md-3">
                    <samp>Tipo de Acción:</samp>
                    <label id="tipoAccionConsultaPrevencion"></label>

                </div>
                <div class="spaceForm col-md-3">
                    <samp>Nombre:</samp>
                    <label id="nombreConsultaPrevencion"></label>

                </div>
                <div class="spaceForm col-md-3">
                    <span>Tipo de evento:</span>
                    <label id="tipoEventoConsultaPrevencion"></label>

                </div>
                <div class="spaceForm col-md-3 longTextWrap">
                    <samp>Sede/Ubicación/Url:</samp>
                    <label id="ubicacionConsultaPrevencion"></label>

                </div>
                <div class="spaceForm col-md-3">
                    <samp>Tipo de formato:</samp>
                    <label id="tipoFormatoConsultaPrevencion"></label>

                </div>
                <div class="spaceForm col-md-3">
                    <samp>Inicio:</samp>
                    <label id="fechaInicioConsultaPrevencion"></label>

                </div>
                <div class="spaceForm col-md-3">
                    <samp>Vigencia:</samp>
                    <label id="fechaVigenciaConsultaPrevencion"></label>

                </div>
                <div class="spaceForm col-md-3">
                    <samp>Asignación a plan preventivo:</samp>
                    <label id="asignacionConsultaPrevencion"></label>
                </div>
                <div class="spaceForm col-md-3">
                    <samp>Comentarios:</samp>
                    <label id="comentariosConsultaPrevencion"></label>
                </div>
                <div class="spaceForm col-md-3">
                    <samp>Tipo de Asignación:</samp>
                    <label id="tipoAsignacionConsultaPrevencion"></label>
                </div>
                <div id="divlblTrbajadorIndividual" class="col-md-3">
                    <div class="spaceForm">
                        <samp>Nombre del trabajador:</samp>
                        <label id="nombreTrabajadorConsultaPrevencion"></label>

                    </div>
                </div>
                <div class="spaceForm col-md-3">
                    <samp id="lblTituloCupo">Cupo:</samp>
                    <br />
                    <label id="lblCupoGrupoPrevencion"></label>
                </div>
                <div class="d-flex flex-wrap justify-content-center col-md-12 mt-5">
                    <div class="spaceForm col-md-3 m-2 p-0 divAdjuntarDescargarDoc" id="divAdjuntarEvidenciaConsulta" style="display: none;">
                        <div class="text-center mb-2">
                            <div class="adjuntarDescargarDoc">
                                <img src="AppTema/images/clip.svg" />
                                <button type="button" class="btn btn-red m-2" onclick="controlarCargaDeArchivos(2);">Adjuntar evidencia</button>
                                <input id="btnAdjuntarEvidenciaConsulta" type="file" class=" btn btn-secondary" style="display: none;" />
                                <label id="lblMensajeAdjuntarEvidenciaConsulta" />
                            </div>
                        </div>
                    </div>
                    <div class="spaceForm col-md-3 m-2 p-0 divAdjuntarDescargarDoc" id="divDescargaEvidenciaConsulta" style="display: none;">
                        <div class="text-center mb-2">
                            <div class="adjuntarDescargarDoc">
                                <img src="AppTema/images/icono_descarga.svg" />
                                <button id="btnDescargaEvidenciaConsulta" type="button" class="btn btn-red m-2">Descargar evidencia</button>
                                <label id="lblDescargaEvidenciaConsulta" />
                            </div>
                        </div>
                    </div>
                    <div class="spaceForm col-md-3 m-2 p-0 divAdjuntarDescargarDoc">
                        <div class="text-center mb-2">
                            <div class="adjuntarDescargarDoc">
                                <img src="AppTema/images/icono_descarga.svg" />
                                <button id="btnDescargaMaterialConsulta" type="button" class="btn btn-red m-2">Descargar material</button>
                                <label id="lblDescargaMaterialConsulta" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div id="divConsultaRecomendacion" style="display: none">
                <hr>
                <div class="d-flex flex-wrap">

                    <div class="spaceForm col-md-3">
                        <samp>Categoría:</samp>
                        <label id="lblCategoriaConsulta"></label>

                    </div>
                    <div class="spaceForm col-md-3">
                        <samp>Dominio:</samp>
                        <label id="lblDominioConsulta"></label>

                    </div>
                    <div class="spaceForm col-md-3">
                        <samp>Dimensión:</samp>
                        <label id="lblDimensionConsulta"></label>

                    </div>

                </div>

            </div>

            <div id="panelTablaGruposConsulta" style="display: block">
                <div class="col-12">
                    <hr>
                </div>

                <%-- Espacio Para introducir la tabla --%>
                <div class="d-flex flex-wrap">
                    <div class="row" style="width: 100%">
                        <div class="tabla-01 mt-4">
                            <div id="divTablaAsignarGruposConsulta" style="display: block">
                                <table id="tablaAsignarGruposConsulta" style="width: 100%">
                                    <thead>
                                        <tr>
                                            <th style="width: 100px">Grupo</th>
                                            <th style="width: 100px">Fecha del evento</th>
                                            <th style="width: 80px">Hora inicio</th>
                                            <th style="width: 80px">Hora fin</th>
                                            <th style="width: 50px">Duración</th>
                                            <th style="width: 30px">Cupo</th>
                                            <th style="width: 20px"></th>
                                        </tr>
                                    </thead>
                                </table>
                                <br />
                            </div>
                        </div>
                    </div>
                </div>

            </div>

            <div id="divComentarioEvaluacionTrabajador">
                <div class="d-flex flex-wrap" style="display: none">
                    <div class="spaceForm minHeight71 mb-4 col-md-4 position-relative">
                        <samp>Evaluación</samp>
                        <textarea id="txtComentarioEvaluacion" placeholder="¿Qué te pareció el curso?" rows="4" maxlength="5000" onkeyup="fn_conteocaracteres(this, 'charNumComentEvidencia');"></textarea>
                        <p style="right: 20px;" class="position-absolute" id="charNumComentEvidencia">0/5000</p>
                    </div>
                </div>

            </div>

        </div>

    </div>

    <div class="d-flex flex-wrap mt-4 mb-4">
        <div class="col-md-12">
            <div class="text-center" id="divBtnConbsulta" style="display: none">
                <button type="button" class="btn btn-red backgroundMain" onclick="fn_OtraConsulta();">Realizar otra consulta</button>
            </div>
        </div>
    </div>

    <%--Mensajes de seguro eliminar politica --%>
    <div id="mensajeBorrarPrevencion" style="display: none">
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
                                <span>¿Estás seguro que deseas eliminar esta prevención?</span>
                            </p>
                            <div class="modal-img">
                                <img id="imgNotificacionSeguro" src="AppTema/images/icon-cargando80.png" />
                            </div>
                        </div>

                        <div class="modal-footer">
                            <div class="col-md-12 centrado text-center">
                                <button type="button" class="btn w-106 btn-gray m-r-20" onclick="cancelarBorradoPrevencion();">Cancelar</button>
                                <button type="button" class="btn btn-red ml-5 w-106" onclick="borrarPrevencion();">Sí, seguro</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div id="mensajeModificarPrevencion" style="display: none">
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
                                <span>¿Estás seguro que deseas modificar esta prevención?</span>
                            </p>
                            <div class="modal-img">
                                <img id="" src="AppTema/images/icon-cargando80.png" />
                            </div>
                        </div>

                        <div class="modal-footer">
                            <div class="col-md-12 text-center centrado">
                                <button type="button" class="btn w-106 btn-gray m-r-20" onclick="fn_cancelarModificarPrevencion();">Cancelar</button>
                                <button type="button" class="btn btn-red ml-5 w-106" onclick="fn_modificarPrevencion();">Sí, seguro</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div id="mensajeFinalizarPrevencion" style="display: none">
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
                                <span><label id="lblMensajeFinalizarEvento"></label></span>
                            </p>
                            <div class="modal-img">
                                <img id="" src="AppTema/images/icon-cargando80.png" />
                            </div>
                        </div>

                        <div class="modal-footer">
                            <div class="col-md-12 text-center centrado">
                                <button type="button" class="btn w-106 btn-gray m-r-20" onclick="fn_cancelarModificarPrevencionEstatus();">No</button>
                                <button type="button" class="btn btn-red ml-5 w-106" onclick="fn_actualizarEstatusEvento();">Sí</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>


    <div id="divMensajesGeneralesPrevencion" style="display: none">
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
                                <span><label id="lblMensajeGeneralPrevencion"></label></span>
                            </p>
                            <div class="modal-img">
                                <img id="" src="AppTema/images/icon-cargando80.png" />
                            </div>
                        </div>

                        <div class="modal-footer">
                            <div class="col-md-12 text-center centrado">
                             <button type="button" class="btn btn-red w-106" onclick="fn_redirectCentroNotificaciones();">Aceptar</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>


    <%--PANEL PARA MENSAJES DE ALERTE--%>
    <div id="modalAsignacionIndividual" style="display: none">
        <div class="proteccion"></div>
        <div class="modalPrevenir">
            <div class="modalPrevenirContainer">
                <div class="" role="document">
                    <div class="">
                        <div class="">
                            <h4 class=""></h4>
                        </div>
                        <div class="">
                            <div class="subTitle ">
                                <h6 class="mt-3 pl-3" onclick="fn_ocultarModalAsignacionIndividual();">Asignación Individual</h6>
                            </div>

                            <div class="row">
                                <div class="tabla-01 mt-4">
                                    <div id="divTablaAsignacionIndividual" style="display: block">
                                        <table id="tablaAsignacionIndividual" style="width: 100%">
                                            <thead>
                                                <tr>
                                                    <th>No. del trabajador</th>
                                                    <th>Nombre del trabajador</th>
                                                    <th>Área</th>
                                                    <th>Invitación</th>
                                                </tr>
                                            </thead>
                                        </table>
                                        <br />
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer no-padding">
                            <div class="col-md-12 text-center centrado">
                                <button type="button" class="btn btn-default" onclick="fn_ocultarModalAsignacionIndividual();">Cancelar</button>
                                <button type="button" class="btn btn-red ml-5 w-106" onclick="fn_asignarTrabajador();">Agregar</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <%-- Panel para guardar--%>
    <div class="d-flex flex-wrap justify-content-center">
        <div class="col-md-12 mb-4">
            <div id="divBtnAsignarTipoAccion" style="display: none !important">
                <div class="d-flex centrado">
                    <button type="button" class="btn btn-default" onclick="fn_reiniciaPantallaPrevencion();">Cancelar</button>
                    <button type="button" class="btn btn-red ml-5 w-106" onclick="fn_asignaTipoAccionPrevencion();">Asignar</button>
                </div>

            </div>

            <div class="text-center btn-fin mb-5" id="divBtnGuardarCancelar" style="display: none">
                <div class="d-flex centrado">
                    <button type="button" class="btn btn-fin" onclick="fn_reiniciaPantallaPrevencion();fn_muestrabtnasignar()">Cancelar</button>
                    <button type="button" class="btn btn-fin" onclick="fn_guardarEventoPrevencion()">Guardar</button>
                </div>

            </div>
            <div class="text-center mb-5" id="divBtnModificarCancelar" style="display: none">
                <div class="d-flex centrado">
                    <button type="button" class="btn btn-default" onclick="fn_cancelarModificarPrevencion();">Cancelar</button>
                    <button type="button" class="btn btn-red ml-5 w-106" onclick="fn_msjModificarEventoPrevencion()">Modificar</button>
                </div>

            </div>
            <div class="text-center mb-5" id="divBtnConfirmarEvento" style="display: none">
                <div class="d-flex justify-content-center">
                    <button type="button" class="btn btn-default mr-4" onclick="fn_mensajeCancelarConfirmacionEvento();">Cerrar</button>
                    <button type="button" class="btn btn-red backgroundMain ml-4" onclick="fn_confirmaAsistencia('Confirmar');">Confirmar asistencia</button>
                </div>

            </div>
            <div class="text-center mb-5" id="divBtnCompletarEvento" style="display: none">
                <div class="">
                    <button type="button" class="btn btn-default mr-4" onclick="fn_mensajeCancelarCompletarEvento();">Cerrar</button>
                    <button type="button" class="btn btn-red backgroundMain ml-4" onclick="fn_confirmaAsistencia('Completar');">Completar</button>
                </div>

            </div>
        </div>
    </div>

    <div id="modalAsignacionTrabajadorGrupal" style="display: none">
        <div class="proteccion"></div>
        <div class="modalPrevenir">
            <div class="modalPrevenirContainer">
                <div class="" role="document">
                    <div class="">
                        <div class="">
                            <h4 class="Asignación Grupal"></h4>
                        </div>
                        <div class="">
                            <div class="subTitle">
                                <h6 class="mt-3 pl-3">Asignación Grupal</h6>
                            </div>

                            <div class="row">
                                <div class="tabla-01 tabla-grupos mt-4">
                                    <div id="divTablaAsignacionTrbajadorGrupal" style="display: block">
                                        <table id="tablaAsignacionTrabajadorGrupal" style="width: 100%">
                                            <thead>
                                                <tr>
                                                    <th>No. del trabajador</th>
                                                    <th>Nombre del trabajador</th>
                                                    <th>Área</th>
                                                    <th>Invitación</th>
                                                </tr>
                                            </thead>
                                        </table>
                                        <br />
                                    </div>
                                </div>
                            </div>
                            <label class="col-md-12 text-center" id="lblMensajeTablaGrupal" />
                        </div>
                        <div class="modal-footer center no-padding">

                            <div class="col-md-12 text-center centrado">

                                <button type="button" class="btn btn-default" onclick="fn_ocultarModalAsignacionGrupal();">Cancelar</button>
                                <button type="button" class="btn btn-red  ml-5" onclick="fn_GuadarEmpleadosPorGrupo();">Guardar</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div id="modalConsultaTrabajadoresPorGrupo" style="display: none">
        <div class="proteccion"></div>
        <div class="alert_general">
            <div class="contenido-ventana">
                <div class="" role="document">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h4 class="modal-title"></h4>
                        </div>
                        <div class="modal-body">
                            <h1 class="text-center" onclick="fn_ocultarModalAsignacionIndividual();">Asignación Individual</h1>
                            <div class=" subTitle"></div>
                            <div class="row">
                                <div class="tabla-01 mt-4">
                                    <div id="divTablaConsultaTrabajadoresPorGrupo" style="display: block">
                                        <table id="tablaConsultaTrabajadoresPorGrupo" style="width: 100%">
                                            <thead>
                                                <tr>
                                                    <th>No. del trabajador</th>
                                                    <th>Nombre del trabajador</th>
                                                    <th>Área</th>
                                                    <th>Invitación</th>
                                                </tr>
                                            </thead>
                                        </table>
                                        <br />
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer no-padding">
                            <div class="col-md-12 text-center btn-th">
                                <button type="button" class="btn btn-red" onclick="fn_ocultarModalConsultaTrabajadores();">Aceptar</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div id="mensajeEliminarGrupoPrevencion" style="display: none">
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
                                <span>¿Estás seguro de eliminar la información de este grupo?</span>
                            </p>
                            <div class="modal-img">
                                <img id="" src="AppTema/images/icon-cargando80.png" />
                            </div>
                        </div>

                        <div class="modal-footer">
                            <div class="col-md-12 centrado text-center">
                                <button type="button" class="btn w-106 btn-gray m-r-20" onclick="fn_ocultaMensajeEliminarGrupo();">Cancelar</button>
                                <button type="button" class="btn btn-red w-106 ml-5" onclick="fn_procesoEliminarGrupo();">Sí, seguro</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>


    <div id="mensajeCancelarConfirmacionEvento" style="display: none">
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
                                <span>¿Está seguro de cerrar?<br />
                                    Ninguna información será almacenada o registrada.</span>
                            </p>
                            <div class="modal-img">
                                <img id="" src="AppTema/images/icon-cargando80.png" />
                            </div>
                        </div>

                        <div class="modal-footer">
                            <div class="col-md-12 text-center centrado">
                                <button type="button" class="btn w-106 btn-gray " onclick="fn_OcultaMensajeCancelarConfirmacion();">Cancelar</button>
                                <button type="button" class="btn btn-red ml-4 w-106" onclick="fn_redirectCentroNotificaciones();">Sí, seguro</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div id="mensajeCancelarCompletarEvento" style="display: none">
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
                                <span>¿Está seguro de cerrar?<br />
                                    Ninguna información será almacenada o registrada.</span>
                            </p>
                            <div class="modal-img">
                                <img id="" src="AppTema/images/icon-cargando80.png" />
                            </div>
                        </div>

                        <div class="modal-footer">
                            <div class="col-md-12 text-center centrado">
                                <button type="button" class="btn w-106 btn-gray m-r-20" onclick="fn_OcultaMensajeCancelarCompletar();">Cancelar</button>
                                <button type="button" class="btn btn-red ml-5 w-106" onclick="fn_redirectCentroNotificaciones();">Sí, seguro</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <%--Mensajes de seguro eliminar politica --%>
    <div id="divMensajeGruposPlanAccion" style="display: none">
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
                                <span>Número de participantes por grupo
                                </span>
                            </p>
                            <p>
                                <label id="lblTrabajadoresRecomendacion"></label>
                            </p>
                            <div>
                                <p>
                                    <span>Número de participantes por grupo: 
                                        <input id="inputParticipantesRecomendacion" type="number" min="0" max="999" />
                                        <br />
                                        <label id="lblMsnTrabajadoresRecomendacion" style="display: none"></label>
                                    </span>
                                </p>
                            </div>
                        </div>

                        <div class="modal-footer">
                            <div class="col-md-12 text-center">
                                <button type="button" class="btn w-106 btn-gray m-r-20" onclick="fn_ocultarMensajeGruposPlanAccion();">Cancelar</button>
                                <button type="button" class="btn btn-red" onclick="fn_muestraDatosNivelUnoDos();">Aceptar</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

</asp:Content>
