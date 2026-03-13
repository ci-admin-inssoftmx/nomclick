<%@ Page Title="" Language="C#" MasterPageFile="~/MasterADH.Master" AutoEventWireup="true" CodeBehind="WfConsultaNutricional.aspx.cs" Inherits="ADHAdmin.WfConsultaNutricional" Culture="es-MX" UICulture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<%@ Register Src="WfBusquedaSocio.ascx" TagName="WfBusquedaSocio" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <script type="text/javascript">
        $(document).ready(function () {
            muestraModuloConsultaNutricional();
			validaSesionColaboradorConsultaNutricional();
			iniciaTablaNutricion();
         
            fecha();
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
      <input type="hidden" id="hfFecha" value=" " />
    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12 d-flex flex-wrap">
                <div class="col-md-4">
                    <h2>Consulta Nutricional</h2>
                </div>
                <asp:HiddenField ID="modulo" runat="server" Value="0" />
                <div class="col-md-8">
                    <uc1:WfBusquedaSocio ID="WfBusquedaSocio1" runat="server" />
                </div>
            </div>
        </div>
    </div>
    <div id="pnlAlta" style="display: none; position: sticky;">
        <div class="col-md-12">
            <fieldset class=" c-ext">
                <div class="col-12">
                    <div class="d-flex flex-wrap">
                        <div class="spaceForm col-md-2">
                            Fecha:
                            <div class="input-append" id='dateTimePickerFechaConsulta'>
                                <input type="text" id="txtFechaRealizacion" class="aspNetDisabled form-control" maxlength="10" disabled="disabled" />
                                <span class='add-on'>
                                    <i data-date-icon='fa fa-calendar' data-time-icon='fa fa-clock-o in-clock'></i>
                                </span>
                            </div>
                        </div>
                        <div class="spaceForm col-md-2">
                            Edad:
                            <input type="text" id="txtEdad" class="aspNetDisabled form-control" maxlength="10" disabled="disabled" placeholder="Años" />
                        </div>
                        <div class="spaceForm col-md-2">
                            *Estatura:
                            <input type="text" id="txtEstatura" class="campos_importantes" placeholder="Metros" maxlength="4" data-mask="0.00" onkeypress="calcularIMC(); calcularPesos();" autocomplete="off" onkeyup="this.value = soloNumerosPuntos(this.value);" />
                        </div>
                        <div class="spaceForm col-md-2">
                            Peso anterior:</>
                            <input type="text" id="txtPesoAnterior" placeholder="Kg" maxlength="6" autocomplete="off" onkeyup="this.value = soloNumerosPuntos(this.value);" />
                        </div>
                        <div class="spaceForm col-md-2">
                            *Peso actual:
                            <input type="text" id="txtPesoActual" placeholder="Kg" class="campos_importantes" maxlength="6" autocomplete="off" onkeypress="calcularIMC(); this.value = soloNumerosPuntos(this.value);" />
                        </div>
                        <div class="spaceForm col-md-2">
                            IMC:
                            <input type="text" id="txtIMC" placeholder="Kg" class="aspNetDisabled form-control" maxlength="10" onkeypress="calcularIMC();" disabled="disabled" onkeyup="this.value = soloNumerosPuntos(this.value);" />
                        </div>
                    </div>
                    <div class="d-flex flex-wrap">
                        <div class="spaceForm col-md-2">
                            *Peso meta:
                            <input type="text" id="txtPesoMeta" placeholder="Kg" class="campos_importantes" maxlength="6" autocomplete="off" onkeyup="this.value = soloNumerosPuntos(this.value);" />
                        </div>
                        <div class="spaceForm col-md-2">
                            Peso máximo:
                            <input type="text" id="txtPesoMaximo" placeholder="Kg" class="aspNetDisabled form-control" maxlength="10" disabled="disabled" onkeyup="this.value = soloNumerosPuntos(this.value);" />
                        </div>
                        <div class="spaceForm col-md-2">
                            Peso mínimo:
                            <input type="text" id="txtPesoMinimo" placeholder="Kg" class="aspNetDisabled form-control" maxlength="10" disabled="disabled" onkeyup="this.value = soloNumerosPuntos(this.value);" />
                        </div>
                        <div class="spaceForm col-md-2">
                            Peso ideal:
                            <input type="text" id="txtPesoIdeal" placeholder="Kg" class="aspNetDisabled form-control" maxlength="10" disabled="disabled" onkeyup="this.value = soloNumerosPuntos(this.value);" />
                        </div>
                        <div class="spaceForm col-md-2">
                            Grasa:
                            <input type="text" id="txtGrasaPor" placeholder="%" maxlength="10" autocomplete="off" onkeyup="this.value = soloNumerosPuntos(this.value);" />
                        </div>
                        <div class="spaceForm col-md-2">
                            Grasa:
                            <input type="text" id="txtGrasakg" placeholder="Kg" maxlength="6" autocomplete="off" onkeyup="this.value = soloNumerosPuntos(this.value);" />
                        </div>
                    </div>

                    <div class="d-flex flex-wrap">
                        <div class="col-md-6 d-flex flex-wrap no-padding">
                            <div class="spaceForm col-md-4">
                                Grasa viceral:
                                <input type="text" id="txtGrasaViceral" placeholder="%" maxlength="10" autocomplete="off" onkeyup="this.value = soloNumerosPuntos(this.value);" />
                            </div>
                            <div class="spaceForm col-md-4">
                                Músculo:
                                <input type="text" id="txtMusculoPor" placeholder="%" maxlength="10" autocomplete="off" onkeyup="this.value = soloNumerosPuntos(this.value);" />
                            </div>
                            <div class="spaceForm col-md-4">
                                Músculo:
                                <input type="text" id="txtMusculokg" placeholder="Kg" maxlength="6" autocomplete="off" onkeyup="this.value = soloNumerosPuntos(this.value);" />
                            </div>
                        </div>

                        <div class="col-md-6 d-flex flex-wrap no-padding">
                            <div class="spaceForm col-md-4 ">
                                Circunferencia cintura:
                                <input type="text" id="txtCintura" placeholder="Cm" maxlength="10" autocomplete="off" onkeyup="calcularCadera(); this.value = soloNumerosPuntos(this.value);calcularCadera();" />
                            </div>
                            <div class="spaceForm col-md-4 ">
                                Circunferencia cadera:
                                <input type="text" id="txtCadera" placeholder="Cm" maxlength="10" autocomplete="off" onkeyup="calcularCadera(); this.value = soloNumerosPuntos(this.value);" />
                            </div>
                            <div class="spaceForm col-md-4 ">
                                Índice de cintura/cadera:
                                <input type="text" id="txtIndice" placeholder="Cm" class="aspNetDisabled form-control" maxlength="10" disabled="disabled" onkeyup="this.value = soloNumerosPuntos(this.value);" />
                            </div>
                        </div>
                        <div class="spaceForm col-md-6">
                            Metas y objetivos:
                            <textarea id="txtMetasObs" class="form-control" maxlength="500" onkeyup="this.value=soloLetrasNumerosEspaciosAmpersonComasDiagonalPuntoyComa(this.value);"></textarea>
                        </div>
                    </div>
                </div>
            
            </fieldset>
               

        </div>

        <div class="col-md-12">
            <br />
            <fieldset class="c-ext nutricional-cont">
                <div class="col-12">
                    <h4>Plicometría</h4>
                </div>

                <div class="d-flex flex-wrap">
                    <div class="spaceForm col-md-4">
                        Pliegue subescapular:
                        <input type="text" id="txtPliegueSub"placeholder="Mm" maxlength="10" onkeyup="this.value = soloNumerosPuntos(this.value);" />
                    </div>
                    <div class="spaceForm col-md-4">
                        Pliegue triceps:
                        <input type="text" id="txtPliegueTri" placeholder="Cm" maxlength="10" onkeyup="this.value = soloNumerosPuntos(this.value);" />
                    </div>
                    <div class="spaceForm col-md-4">
                        Pliegue biceps:
                        <input type="text" id="txtPliegueBi" placeholder="Cm" maxlength="10" onkeyup="this.value = soloNumerosPuntos(this.value);" />
                    </div>
                    <div class="spaceForm col-md-4">
                        Pliegue suprailiaco:
                        <input type="text" id="txtPliegueSup" placeholder="Cm" maxlength="10" onkeyup="this.value = soloNumerosPuntos(this.value);" />
                    </div>
                    <div class="spaceForm col-md-4">
                        Metabolismo basal:
                        <input type="text" id="txtMetabolismo" placeholder="Cm" maxlength="10" onkeyup="this.value = soloNumerosPuntos(this.value);" />
                    </div>
                    <div class="spaceForm col-md-6">
                        Observaciones:
                        <textarea id="txtObservacionesPlicometria" class="form-control" maxlength="500" onkeyup="this.value=soloLetrasNumerosEspaciosAmpersonComasDiagonalPuntoyComa(this.value);"></textarea>
                    </div>
                </div>

            </fieldset>
            <br />
             <div class="col-md-12 col-xs-12">
                    <div class="campos-obligatorios">
                        <div></div>
                        * Campos obligatorios
                    </div>
                </div>
        </div>

    </div>

    <div class="row btn-fin" id="botonesAlta" style="display: none">
        <div class="centrado">
            <button type="button" id="btnCancelar" class="btn-fin" onclick="limpiarFormularioConsultaNutricional();">Cancelar</button>
            <button type="button" id="btnGuardar" class="btn-fin" onclick=" validarFecha();">Guardar</button>
        </div>
    </div>

    <div class="row btn-fin" id="botonesModificacion" style="display: none">
        <div class="centrado">
            <button type="button" id="btnCancelarModificacio" class="btn-fin" onclick="otraModificacionConsultaNutricional();">Cancelar</button>
            <button type="button" id="btnGuardarModificacion" class="btn-fin" onclick="AlertaModificacion();">Guardar</button>
        </div>
    </div>

    <div class="col-md-12 c-ext" id="pnlBusqueda" style="display: none">
        <br />
        <br />
        <div class="row">
            <div class="tabla-01">
                <div id="ocultaTabla" style="display: none">

                    <table id="tablaNutricional" style="width: 100%">
                        <thead>
                            <tr>
                                <th>Número de Consulta Nutricional</th>
                                <th>Edad Colaborador</th>
                                <th>Peso Colaborador</th>
                                <th>Talla Colaborador</th>
                                <th>IMC Colaborador</th>
                                <th>Fecha de Consulta</th>
                                <th></th>
                            </tr>
                        </thead>
                    </table>

                </div>
            </div>
        </div>
        <%--Mensaje que muestra alertas de campos vacios--%>
        <div id="mensajeError" class="col-md-12 c-ext" style="display: none">
            <div class="proteccion"></div>
            <div class="alert_general">
                <div class="contenido-ventana">
                    <div class="" role="document">
                        <div class="modal-content">
                            <div class="modal-header">
                                <h4 class="modal-title"></h4>
                            </div>
                            <div class="modal-body">
                                <div id="textoValidacion" style="display: none">
                                    <p>
                                        <span id="textoCampoVacio"></span>
                                    </p>
                                </div>
                                <div class="modal-img">
                                    <img src="AppTema/images/icon-alerta80.png" alt="" />
                                </div>
                            </div>
                            <div class="modal-footer no-padding">
                                <div class="col-md-12 text-center">
                                    <button type="button" id="accept" class="btn btn-red" onclick="ocultaMensaje();">Aceptar</button>
                                </div>
                                <div class="col-md-12 col-xs-12">
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div id="pnlDatosConsulta" style="display: none">
        <fieldset class="c-ext">
            <div class="d-flex flex-wrap">
                <div class="col-md-4 nutricional-cont">
                    <div class="spaceForm ">
                        <label>Fecha:</label>
                        <b><label id="lblFecha"></label></b>
                        
                    </div>
                    <div class="spaceForm ">
                        <label>Edad (años):</label>
                        <b><label id="lblEdad"></label></b>
                        
                    </div>
                    <div class="spaceForm ">
                        <label>Estatura (mts):</label>
                        <b><label id="lblEstaruta"></label></b>
                        
                    </div>
                    <div class="spaceForm ">
                        <label>Peso anterior (kg):</label>
                        <b><label id="lblPesoanterior"></label></b>
                        
                    </div>
                    <div class="spaceForm ">
                        <label>Peso actual (kg):</label>
                        <b><label id="lblPesoactual"></label></b>
                        
                    </div>
                    <div class="spaceForm ">
                        <label>IMC:</label>
                        <b><label id="lblIMC"></label></b>
                    </div>
                    <div class="spaceForm ">
                        <label>Peso meta (kg):</label>
                        <b><label id="lblPesometa"></label></b>
                        
                    </div>
                    <div class="spaceForm ">
                        <label>Peso máximo (kg):</label>
                        <b><label id="lblPesomaximo"></label></b>
                        
                    </div>
                    <div class="spaceForm ">
                        <label>Peso mínimo (kg):</label>
                        <b><label id="lblPesominimo"></label></b>
                        
                    </div>
                    <div class="spaceForm ">
                        <label>Peso ideal (kg):</label>
                        <b><label id="lblPesoideal"></label></b>
                        
                    </div>

                </div>
                <div class="col-md-4 nutricional-cont">
                    <div class="spaceForm ">
                        <label>% Grasa:</label>
                       <b> <label id="lblGrasa"></label></b>
                       
                    </div>
                    <div class="spaceForm ">
                        <label>Grasa (kg):</label>
                        <b><label id="lblGrasakg"></label></b>
                        
                    </div>
                    <div class="spaceForm ">
                        <label>Grasa viceral:</label>
                        <b><label id="lblGrasaviceral"></label></b>
                        
                    </div>
                    <div class="spaceForm ">
                        <label>% Músculo:</label>
                        <b><label id="lblMusculo"></label></b>
                        
                    </div>
                    <div class="spaceForm ">
                        <label>Músculo (kg):</label>
                        <b><label id="lblMusculokg"></label></b>
                        
                    </div>
                    <div class="spaceForm ">
                        <label>Circunferencia cintura (cm):</label>
                        <b><label id="lblCintura"></label></b>
                       
                    </div>
                    <div class="spaceForm ">
                        <label>Circunferencia cadera (cm):</label>
                        <b><label id="lblCadera"></label></b>
                        
                    </div>
                    <div class="spaceForm ">
                        <label>Índice cintura/cadera (cm):</label>
                        <b><label id="lblIndice"></label></b>
                        
                    </div>
                    <div class="spaceForm ">
                        <label>Metas y objetivos:</label>
                        <b><label id="lblMetasObj"></label></b>
                    </div>
                </div>

                <div class="col-md-4 nutricional-cont">
                    <h4>Plicometría</h4>
                    <div class="spaceForm ">
                        <label>Pliegue subescapular:</label>
                        <b><label id="lblPlieguesubescapular"></label></b>
                        
                    </div>
                    <div class="spaceForm ">
                        <label>Pliegue triceps:</label>
                        <b> <label id="lblPlieguetriceps"></label></b>
                       
                    </div>
                    <div class="spaceForm ">
                        <label>Pliegue biceps:</label>
                        <b><label id="lblPlieguebiceps"></label></b>
                        
                    </div>
                    <div class="spaceForm ">
                        <label>Pliegue suprailiaco:</label>
                        <b><label id="lblPlieguesupraileaco"></label></b>
                       
                    </div>
                    <div class="spaceForm ">
                        <label>Metabolismo basal:</label>
                        <b><label id="lblMetabolismo"></label></b>
                        
                    </div>
                    <div class="spaceForm ">
                        <label>Observaciones:</label>
                        <b><label id="lblObservaciones"></label></b>
                    </div>

                </div>
            </div>

        </fieldset>
        <div class="row btn-fin">
            <div class="centrado">
                <button type="button" id="btnRegresar" class="btn-fin" onclick="otraConsultaNutricional();">Otra consulta</button>
            </div>
        </div>
    </div>
    <div id="consultaImage" class="cargaUsuario" style="display: none">
        <img src="AppTema/images/image-colaborador-acciones.png" width="500" height="375" alt="" />
        <input type="hidden" id="esNulo" />
    </div>
    <div id="InformacionImage" class="cargaUsuario" style="display: none">
        <img src="AppTema/images/sinRegistrosAlmacenados.png" width="500" height="375" alt="" />
    </div>

        <div id="mesajeModificaUsuario" style="display: none">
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
                                <span>¿Está seguro que desea modificar este registro?</span>
                            </p>
                            <div class="modal-img">
                                <img src="AppTema/images/icon-cargando80.png" />
                            </div>
                        </div>

                        <div class="modal-footer">
                            <div class="col-md-12 text-center centrado">
                                <button type="button" class="btn btn-gray m-r-20" onclick="cancelarMidificacionUsuario();">Cancelar</button>
                                <button type="button" class="btn btn-red ml-5 w-106" onclick="ModificacionConsultaNutricional();">Sí, seguro</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>


