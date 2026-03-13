<%@ Page Language="C#" MasterPageFile="~/MasterADH.Master" AutoEventWireup="true" CodeBehind="WfBuzonDeQuejas.aspx.cs" Inherits="ADHAdmin.WfBuzonDeQuejas" Culture="es-MX" UICulture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            cargarFuncionesBuzon();
        });
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <input type="hidden" id="esArchivoBuzonObligatorio" value="0" />

    <div class="col-md-12">
        <h2>Buzón</h2>
    </div>
    <asp:HiddenField ID="modulo" runat="server" Value="0"></asp:HiddenField>
    <asp:HiddenField ID="rolAcceso" runat="server" Value="0"></asp:HiddenField>

    <div id="pnlAltaBuzonDeQuejas" style="display: none">

        <div class="col-md-12 c-ext">

            <div class="col-md-12 subTitle">
                <h6>Hechos</h6>

            </div>
            <div class="d-flex flex-wrap">
                <div class="col-md-3">
                    <b>*¿Hace cuánto sucedieron los hechos?</b>

                    <br />
                    <div class="input-append" id='dateTimePickerFechaInicioHechos'>
                        <input id="txtFechaInicioHechos" maxlength="16" class="form-control campos_importantes" onkeyup="this.value = soloNumerosDiagonales(this.value);" placeholder="Desde" />
                        <span class='add-on'>
                            <i id="calendarioFechaInicioHecho" data-date-icon='fa fa-calendar' data-time-icon='fa fa-clock-o fa-clock'></i>
                        </span>
                    </div>

                </div>
                <div class="col-md-3 mt-3">
                    <div class="input-append" id='dateTimePickerFechaFinHechos'>
                        <input id="txtFechaFinHechos" maxlength="16" class="form-control campos_importantes" onkeyup="this.value = soloNumerosDiagonales(this.value);" placeholder="Hasta" />
                        <span class='add-on'>
                            <i id="calendarioFechaFinHecho" data-date-icon='fa fa-calendar' data-time-icon='fa fa-clock-o fa-clock'></i>
                        </span>
                    </div>
                </div>
                <div class="col-md-3">
                    <b>*¿Cómo se dio cuenta?</b>
                    <br />
                    <textarea id="txtCuenta" placeholder="" class="form-control campos_importantes" onkeyup="this.value = soloLetrasNumerosEspaciosGionesAmpersonComasVirgulilla(this.value);"></textarea>
                </div>
                <div class="col-md-3">
                    <b>*Personas involucradas:</b>
                    <br />
                    <textarea id="txtPersonasInvilucradas" placeholder="" class="form-control campos_importantes" onkeyup="this.value = soloLetrasNumerosEspaciosGionesAmpersonComasVirgulilla(this.value);"></textarea>
                </div>
                <div class="col-md-6 mt-3">
                    <b>*¿Dónde sucedieron los hechos?</b>

                    <br />
                    <input type="text" id="txtSucedieronHechos" class="campos_importantes" onkeyup="this.value = soloLetrasNumerosEspaciosGionesAmpersonComasVirgulilla(this.value);" maxlength="50000" />

                </div>
                <div class="col-md-6 mt-3">
                    <b>*Dirección de los hechos:</b>

                    <br />
                    <input type="text" id="txtDireccionHechos" class="campos_importantes" onkeyup="this.value = soloLetrasNumerosEspaciosGionesAmpersonComasVirgulilla(this.value);" />

                </div>
            </div>
            <div class="d-flex flex-wrap mt-3 ">
                <div class="col-md-6 ">
                    <b>*Descripción de lo ocurrido:</b>
                    <div class="tool">
                        <span style="cursor: pointer">?</span>
                        <span class="tooltext">Describa lo mas detallado posible todos los hechos de la denuncia respondiendo las preguntas: ¿Qué?, ¿Cómo?, ¿Cuándo?, ¿Por qué? y ¿Para qué?. 
                        </span>
                    </div>

                    <br />
                    <textarea class="form-control campos_importantes mt-1" rows="5" id="txtDescripcionOcurrido" placeholder="Favor de redactar lo ocurrido" onkeyup="fn_conteocaracteres(this, 'charNumOcurrido');"></textarea>
                    <p style="right: 20px;" class="position-absolute" id="charNumOcurrido">0/5000</p>
                </div>
                <div class="col-md-6 ">
                    <b>*Clasificación de la denuncia:</b>
                    <br />
                    <select id="ddlClasificacionDenuncia" class="campos_importantes">
                        <option value="0">Seleccione</option>
                    </select>
                </div>
            </div>
            <div class="d-flex flex-wrap mt-4">
                <div class="spaceForm col-md-3 c-ext border-interior mt-2 divAdjuntarDescargarDoc campos_importantes">
                    <div class="text-center mb-2">
                        <div class="adjuntarDescargarDoc">
                            <img src="AppTema/images/clip.svg" />
                            <button type="button" class="btn btn-red m-2" onclick="controlarCargaDeArchivos(1);">Adjuntar archivo</button>
                            <input id="btnSeleccionarDenuncia" type="file" class=" btn btn-secondary" style="display: none;" />
                            <label id="fichero" />
                        </div>
                    </div>
                </div>
            </div>
            <%--            <div class="d-flex flex-wrap mt-4">
                <div class="col-md-6 c-ext border-interior campos_importantes">
                    <div class="text-center mt-4">
                        <form method="post" action="#" id="#">
                            <div class="text-center">
                                <img src="AppTema/images/clip.svg" class="subir mb-2" alt="..." />
                            </div>
                            <div class="col-md-12 mt-4">
                                <div class="text-center d-flex flex-column align-items-center">
                                    <label id="lblDenuncia" class="btn btn-red backgroundMain">Seleccionar archivo</label>
                                    <br />
                                    <input id="btnSeleccionarDenuncia" type="file" class="inputPoliticas btn btn-secondary" value="btnSeleccionarDenuncia" multiple onchange="fn_SeleccionarArchivosBuzonDeQuejas(this);" />
                                    <label id="fichero" for="btnSeleccionarDenuncia" class="fichero"></label>
                                </div>
                            </div>
                        </form>
                    </div>
                </div>
            </div>--%>
        </div>
        <%--Muestra texto de campos obligatorios--%>
        <div id="camposObligatorios" class="spaceForm col-md-12 col-xs-12" style="display: none">
            <div class="campos-obligatorios">
                <div></div>
                * Campos obligatorios 
            </div>
        </div>
        <%-- Panel para guardar--%>
        <div class="d-flex flex-wrap btn-fin">
            <div class="col-md-12">
                <div class="centrado mb-5">
                    <button type="button" class="btn-fin" onclick="limpiarFormularioObligatorio();limpiarDenunciaQueja();">Cancelar</button>
                    <button type="button" class="btn-fin" onclick="fn_guardarArchivosBuzon()">Guardar</button>
                </div>
            </div>
        </div>


    </div>

    <div id="pnlConsultaDenuncia" style="display: none">
        <div class="d-flex c-ext flex-wrap">
            <div class="col-md-12 p-0 ">
                <div class="tabla-01">
                    <br />
                    <br />
                    <table id="tablaConsultaBuzon" style="width: 100%">
                        <thead>
                            <tr>
                                <th>Ticket</th>
                                <th>Nombre</th>
                                <th>Fecha</th>
                                <th>Tipo de denuncia</th>
                                <th>Estatus</th>
                                <th>Consultar Ticket</th>
                            </tr>
                        </thead>
                    </table>
                </div>
            </div>
        </div>
    </div>

    <div id="pnlConsultaInfoBuzonDeQuejas" style="display: none">
        <div class="col-md-12 c-ext">

            <div class="col-md-12 subTitle">
                <h6>Hechos</h6>

            </div>
            <div class="d-flex flex-wrap">
                <div class="col-md-3">
                    <b>¿Hace cuánto sucedieron los hechos?</b>

                    <br />
                    <b>Desde:</b>
                    <label id="txtFechaInicioHechosConsulta" class="longTextWrap" />
                </div>
                <div class="col-md-3 mt-3">
                    <b>Hasta:</b>
                    <label id="txtFechaFinHechosConsulta" class="longTextWrap" />
                </div>

                <div class="col-md-3">
                    <b>¿Cómo se dio cuenta?</b>
                    <br />
                    <label id="txtCuentaConsulta" class="longTextWrap" />

                </div>
                <div class="col-md-3">
                    <b>Personas involucradas:</b>
                    <br />
                    <label id="txtPersonasInvilucradasConsulta" class="longTextWrap" />

                </div>
                <div class="col-md-6 mt-3">
                    <b>¿Dónde sucedieron los hechos?</b>

                    <br />
                    <label id="txtSucedieronHechosConsulta" class="longTextWrap" />

                </div>
                <div class="col-md-6 mt-3">
                    <b>Dirección de los hechos:</b>

                    <br />
                    <label type="text" id="txtDireccionHechosConsulta" class="longTextWrap" />

                </div>
            </div>
            <div class="d-flex flex-wrap mt-3">
                <div class="col-md-6 ">
                    <b>Descripción de lo ocurrido:</b>

                    <br />
                    <label class="longTextWrapNoBreak" id="txtDescripcionOcurridoConsulta"></label>
                </div>


                <div class="col-md-6 ">
                    <b>Clasificación de la denuncia:</b>
                    <br />
                    <label id="ddlClasificacionDenunciaConsulta" class="longTextWrap">
                    </label>
                </div>
                <div class="col-md-6 mt-4">
                    <b>Estatus:</b>
                    <br />
                    <label id="txtEstatus" class="longTextWrap"></label>
                </div>

                <div class="col-md-3 c-ext border-interior">
                    <div class="text-center mt-4">
                        <div class="text-center">

                            <img src="AppTema/images/icono_descarga.svg" style="height: 100px;" class="subir mb-2" alt="..." />
                            <br />
                            <button id="btnDescargarArchivoTicketBuzon" type="button" class="btn btn-red" onclick="fn_DescargarArchivosQueja();">Descargar archivos</button>
                            <br />
                            <label id="lblArchivoTicketBuzon" style="display: none"></label>
                        </div>
                    </div>
                </div>
                <div class="col-md-12" id="idAddSeguimiento" style="display: none;">
                    <div class="col-md-12  subTitle">
                        <h6>Nuevo Seguimiento</h6>
                    </div>
                    <div class="d-flex flex-row">
                        <div class="col-md-4">
                            Título de seguimiento:
                        <br />
                            <input type="text" class="form-control campos_importantes" id="seguimientoPatron" placeholder="Ingresar título de seguimiento" maxlength="40" />
                        </div>
                        <div class="col-md-3"></div>
                        <div class="col-md-5 ">
                            <b>Cambio de estatus:</b>
                            <br />
                            <select id="ddlEstatus" onchange="fn_CambioEstatus();">
                                <option value="0">Seleccione</option>
                            </select>
                        </div>
                    </div>
                    <div class="d-flex flex-row mt-3">
                        <div class="col-md-6 ">
                            Detalle de seguimiento:
                            <br />
                            <textarea class="form-control campos_importantes" id="textAreaPatron" placeholder="Favor de redactar seguimiento" rows="5" onkeyup="fn_conteocaracteres(this, 'charNumSeguimiento');"></textarea>
                            <p style="right: 20px;" class="position-absolute" id="charNumSeguimiento">0/5000</p>
                        </div>
                        <div class="spaceForm col-md-3 c-ext border-interior mt-2 divAdjuntarDescargarDoc">
                            <div class="text-center mb-2">
                                <div class="adjuntarDescargarDoc">
                                    <img src="AppTema/images/clip.svg" />
                                    <button type="button" class="btn btn-red m-2" onclick="controlarCargaDeArchivos(2);">Adjuntar archivo</button>
                                    <input id="btnSeleccionarArchivoSeguimiento" type="file" class=" btn btn-secondary" style="display: none;" />
                                    <label id="ficheroSeguimiento" />
                                </div>
                            </div>
                        </div>
                        <%--                        <div class="col-md-3  c-ext border-interior mt-2">
                            <div class="text-center ">
                                <form method="post" action="#" id="#">
                                    <div class="text-center">
                                        <img src="AppTema/images/clip.svg" style="height: 100px;" class="subir mb-2" alt="..." />
                                    </div>
                                    <div class="col-md-12">
                                        <div class="text-center d-flex flex-column align-items-center">
                                            <label id="lblSeguimiento" class="btn  btn-red">Seleccionar archivo</label>
                                            <br />
                                            <input id="btnSeleccionarArchivoSeguimiento" type="file" class="inputPoliticas btn btn-red" value="btnSeleccionarArchivoSeguimiento" multiple onchange="fn_SeleccionarArchivosBuzonDeQuejasSeguimiento(this);" />
                                            <label id="ficheroSeguimiento" for="btnSeleccionarArchivoSeguimiento" class=""></label>
                                        </div>
                                    </div>
                                </form>
                            </div>
                        </div>--%>
                    </div>



                    <div class="col-md-12 mt-3">
                        <div class="text-center" id="patronEnviarSeguimiento" style="display: block">
                            <button type="button" class="btn btn-red backgroundMain" onclick="fn_guardarSeguimientos()">Enviar</button>
                        </div>
                    </div>
                </div>

                <div class="col-md-12 mt-4 subTitle">
                    <h6>Seguimiento</h6>
                </div>
                <div class="col-md-12 no-padding" id="pnlConsultaSeguimiento" style="display: block">
                    <div class="d-flex flex-wrap">
                        <div class="col-md-12 no-padding">
                            <div class="tabla-01">
                                <br />
                                <br />
                                <table id="tablaConsultaBuzonSeguimientos" style="width: 100%">
                                    <thead>
                                        <tr>
                                            <th>Ticket</th>
                                            <th>Título</th>
                                            <th>Seguimiento</th>
                                            <th>Descargar archivo</th>
                                        </tr>
                                    </thead>
                                </table>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="d-flex flex-wrap ">
                    <div class="col-md-6" id="panelSeguimientos">
                    </div>
                </div>
            </div>
        </div>

        <div class="d-flex flex-wrap mt-4">
            <div class="col-md-12 mb-5">
                <div class="text-center" id="BtnOtraConsultas" style="display: block">
                    <button type="button" class="btn btn-red backgroundMain" onclick="fn_RealizarOtraConsulta();">Realizar otra consulta</button>
                </div>
            </div>
        </div>
    </div>



    <!--Patron-->


    <%-- <div id="pnlConsultaInfoBuzonDeQuejasPatron" style="display: none">
        <div class="col-md-12 c-ext">
            <div class="d-flex flex-wrap">
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    *Empresa:
                    <br />
                    <select id="ddlEmpresa" class="campos_importantes" onchange="centroDeTrabajoOnChange.empresa();">
                        <option value="0">Seleccione</option>
                    </select>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    Sub-empresa:
                     <br />
                    <select id="ddlSubEmpresa" onchange="centroDeTrabajoOnChange.subempresa();">
                        <option value="0">Seleccione</option>
                    </select>
                </div>
                <div id="divInputCT" class="spaceForm minHeight71 col-md-3 col-lg-3 col-12">
                    *Centro de trabajo:
                     <br />
                    <input type="text" id="txtCentroTrabajo" maxlength="50" class="campos_importantes" onkeyup="this.value = soloLetrasNumerosEspaciosGionesAmpersonComas(this.value);" onblur="fn_ExiteCentroDeTrabajo();" />
                </div>
            </div>
            <div class="col-md-12 mt-4 subTitle">
                <h6>Hechos</h6>

            </div>
            <div class="d-flex flex-wrap">
                <div class="col-md-3">
                    <b>*¿Hace cuánto sucedieron los hechos?</b>

                    <br />
                    <label id="txtFechaInicioHechosConsultaP" class="longTextWrap" />
                </div>
                <div class="col-md-3 mt-3">
                    <label id="txtFechaFinHechosConsultaP" class="longTextWrap" />
                </div>

                <div class="col-md-3">
                    <b>*¿Cómo se dio cuenta?</b>
                    <br />
                    <label id="txtCuentaConsultaP" class="longTextWrap" />

                </div>
                <div class="col-md-3">
                    <b>*Personas involucradas</b>
                    <br />
                    <label id="txtPersonasInvilucradasConsultaP" class="longTextWrap" />

                </div>
                <div class="col-md-6 mt-3">
                    <b>*¿Dónde sucedieron los hechos?</b>

                    <br />
                    <label id="txtSucedieronHechosConsultaP" class="longTextWrap" />

                </div>
                <div class="col-md-6 mt-3">
                    <b>*Dirección de los hechos</b>

                    <br />
                    <label type="text" id="txtDireccionHechosConsultaP" class="longTextWrap" />

                </div>
            </div>
            <div class="d-flex flex-wrap mt-3">
                <div class="col-md-6 ">
                    <b>*Descripción de lo ocurrido</b>

                    <br />
                    <label class="longTextWrap" id="txtDescripcionOcurridoConsultaP"></label>
                </div>


                <div class="col-md-6 c-ext border-interior">
                    <div class="text-center mt-4">


                        <form method="post" action="#" id="#">


                            <div class="text-center">
                                <img src="AppTema/images/subir.svg" class="subir mb-2" alt="..." />
                            </div>


                            <div class="col-md-12 mt-4">
                                <div class="text-center d-flex flex-column align-items-center">
                                    <label id="lblDenunciaConsultaP" class="btn btn-secondary">Seleccionar Archivo</label>
                                    <input id="btnSeleccionarDenunciaConsultaP" type="file" class="inputPoliticas btn btn-secondary" onchange="" />
                                </div>
                            </div>
                        </form>
                    </div>
                </div>
                <div class="col-md-6 ">
                    *Clasificación de la denuncia
                <br />
                    <label id="ddlClasificacionDenunciaConsultaP" class="longTextWrap">
                    </label>
                </div>
                <div class="col-md-12 mt-4 subTitle">
                    <h6>Nuevo Seguimiento</h6>

                </div>


                <div class="col-md-5">
                    Titulo de seguimiento:
                        <br />
                    <input type="text" class="form-control" id="SeguimientoPatron" placeholder="Ingresar titulo de seguimiento" />

                </div>
                <div class="col-md-8 mt-4">
                    <textarea class="form-control" id="TextAreaPatron" placeholder="Favor de redactar seguimiento" rows="5"></textarea>
                </div>
                <div class="col-md-12 mt-3">
                    <div class="text-center" id="PatronEnviarSeguimiento" style="display: block">
                        <button type="button" class="btn btn-red backgroundMain" onclick="fn_guardarArchivosBuzon()">Enviar</button>
                    </div>
                </div>

                <div class="col-md-12 mt-4 subTitle">
                    <h6>Seguimiento</h6>

                </div>

                <div class="d-flex flex-wrap ">
                    <div class="col-md-6" id="panelSeguimientoss">
                        <p>
                            <a class="btn  text-dark" data-toggle="collapse" href="#seguimiento1" aria-expanded="false" aria-controls="seguimiento1">Seguimiento 1
                            </a>
                        </p>
                        
                        <div class="collapse" id="seguimiento1">
                            <div class="card card-body">
                                hola Seguimiento 1
                            </div>
                        </div>
                        <p>
                            <a class="btn  text-dark" data-toggle="collapse" href="#seguimiento2" aria-expanded="false" aria-controls="seguimiento2">Seguimiento 1
                            </a>
                        </p>
                        
                        <div class="collapse" id="seguimiento2">
                            <div class="card card-body">
                                hola Seguimiento 1
                            </div>
                        </div>
                        
                    </div>

                </div>
            </div>
        </div>

        <div class="d-flex flex-wrap mt-4">
            <div class="col-md-12">
                <div class="text-center" id="BtnOtraConsulta" style="display: block">

                    <button type="button" class="btn btn-red backgroundMain" onclick="otraConsulta()">Otra consulta</button>
                </div>
            </div>
        </div>
    </div>--%>
</asp:Content>
