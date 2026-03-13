<%@ Page Title="" Language="C#" MasterPageFile="~/MasterADH.Master" AutoEventWireup="true" CodeBehind="WfHistoriaClinica.aspx.cs" Inherits="ADHAdmin.WfHistoriaClinica" Culture="es-MX" UICulture="es-Mx" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Src="WfBusquedaSocio.ascx" TagName="WfBusquedaSocio" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            //validaSesionColaboradorHistoria();
            iniciaTablaHistoria();
            llenaCamposDinamicos();
            llenaListas();
            LlenarFichaIdentificacionColaborador();
        });

        function asignaValor(valor) {
            $("#ContentPlaceHolder1_WfBusquedaSocio1_txtBuquedaColaborador").val(valor);
            $("#suggesstion-box").removeClass("suggesstion-box-style-scroll")
            $("#suggesstion-box").addClass("suggesstion-box-style");
            $("#suggesstion-box").html('');
        }



    </script>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Hitoria Clinica</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <input type="hidden" id="idCountIncapacidadRiesgo" value="1" />
    <input type="hidden" id="idCountIncapacidadEnfermedad" value="1" />
    <input type="hidden" id="idHistoriaClinica" value="0" />
    <input type="hidden" id="idCountExposicionTrabajo" value="1" />
    <input type="hidden" id="idCountDiagnosticoGaninete" value="1" />
    <input type="hidden" id="idCountDiagnosticoLaboratorio" value="1" />
    <input type="hidden" id="archivosGabineteHidden" value="" />
    <input type="hidden" id="archivosLaboratorioHidden" value="" />
    <input type="hidden" id="archivoHistoriaPdfHidden" value="" />
    <asp:HiddenField ID="hfHistoriaClinica" runat="server" Value="0" />
    <asp:HiddenField ID="modulo" runat="server" Value="0"></asp:HiddenField>


    <div id="IdMensajeHistoriaClinica" style="display: none">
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
                                <label id="IdMensaje"></label>
                            </p>
                            <div class="modal-img">
                                <img id="IdImagenHistoriaClinica" src="AppTema/images/icon-cargando80.png" />
                            </div>
                        </div>
                        <div class="modal-footer">
                            <div class="col-md-12 d-flex justify-content-center text-center">
                                <button id="IdBotonCancelar" style="display: none" type="button" class="btn btn-gray m-r-20" onclick="ocultaMensajeHistoria();">Cancelar</button>
                                <button id="IdBotonSeguro" style="display: none" type="button" class="btn btn-red" onclick="ocultamensajeGuardaHistoria();validaExisteHistoria(2,2,1);">Sí, seguro</button>
                                <button id="IdBotonAceptar" style="display: none" type="button" class="btn btn-red" onclick="ocultaMensajeHistoria();">Aceptar</button>
                                <button id="IdBotonAceptarModificacion" style="display: none" type="button" class="btn btn-red" onclick="ocultaMensajeHistoriaModificacion();">Aceptar</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div id="IdMensajeHistoriaClinicaTerminada" style="display: none">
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
                                <label id="IdMensajeTerminada"></label>
                            </p>
                            <div class="modal-img">
                                <img id="IdImagenHistoriaClinicaterminada" src="AppTema/images/icon-cargando80.png" />
                            </div>
                        </div>
                        <div class="modal-footer">
                            <div class="col-md-12 d-flex justify-content-center text-center">
                                <button id="IdBotonAceptarTermina" type="button" class="btn btn-red" onclick="direccionaModificacion();">Aceptar</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="historia">
        <div class="d-flex flex-wrap col-12 align-items-center">
            <div class="col-md-12 text-center text-md-center text-lg-left col-lg-4 col-xl-5">
                <h2>Historia Clínica</h2>
            </div>
            <div class="col-md-12 col-lg-8 col-xl-7 p-0">
                <uc1:WfBusquedaSocio ID="WfBusquedaSocio1" runat="server" />
            </div>

        </div>

        <div class="container-fluid p-1" style="display: none" id="IdAltaHistoria">
            <div class="d-flex">
                <div class="col-md-12">
                    <div class="row">
                        <div class="p-0 navContainerClinica col-3 col-lg-12 navClinicaTabs-overflow">
                            <!-- Tabs -->
                            <nav>
                                <div class="nav nav-tabs hitoriaClinicaTabs" id="nav-tab" role="tablist">
                                    <a class="col-12 p-0 col-lg-1 nav-item nav-link active" id="identificacion-tab" data-toggle="tab" href="#identificacion" role="tab" aria-controls="nav-home" aria-selected="true">
                                        <div class="navClinica d-flex flex-wrap align-items-center justify-content-center">
                                            <i class="icon-icon_id icono_tab" aria-hidden="true"></i>
                                            <p class="navClinica-text m-0">Ficha de Identificación</p>
                                        </div>
                                    </a>
                                    <a class="col-12 p-0 col-lg-1 nav-item nav-link" id="laboral-tab" data-toggle="tab" href="#laboral" role="tab" aria-controls="nav-profile" aria-selected="false">
                                        <div class="navClinica d-flex flex-wrap align-items-center justify-content-center">
                                            <i class="fa fa-th-list icono_tab" aria-hidden="true"></i>
                                            <p class="navClinica-text m-0">Historia Laboral</p>
                                        </div>
                                    </a>
                                    <a class="col-12 p-0 col-lg-1 nav-item nav-link" id="familiar-tab" data-toggle="tab" href="#familiar" role="tab" aria-controls="nav-contact" aria-selected="false">
                                        <div class="navClinica d-flex flex-wrap align-items-center justify-content-center">
                                            <i class="icon-icon_fam icono_tab" aria-hidden="true"></i>
                                            <p class="navClinica-text m-0">Historia Familiar</p>
                                        </div>
                                    </a>
                                    <a class="col-12 p-0 col-lg-1 nav-item nav-link" id="personal-tab" data-toggle="tab" href="#personal" role="tab" aria-controls="nav-contact" aria-selected="false">
                                        <div class="navClinica d-flex flex-wrap align-items-center justify-content-center">
                                            <i class="icon-icon_per icono_tab" aria-hidden="true"></i>
                                            <p class="navClinica-text m-0">Historia Personal</p>
                                        </div>
                                    </a>
                                    <a class="col-12 p-0 col-lg-1 nav-item nav-link" id="incapacidades-tab" data-toggle="tab" href="#incapacidades" role="tab" aria-controls="nav-contact" aria-selected="false">
                                        <div class="navClinica d-flex flex-wrap align-items-center justify-content-center">
                                            <i class="icon-icon_inca icono_tab" aria-hidden="true"></i>
                                            <p class="navClinica-text m-0">Incapacidades</p>
                                        </div>
                                    </a>
                                    <a class="col-12 p-0 col-lg-1 nav-item nav-link" id="sintomas-tab" data-toggle="tab" href="#sintomas" role="tab" aria-controls="nav-contact" aria-selected="false">
                                        <div class="navClinica d-flex flex-wrap align-items-center justify-content-center">
                                            <i class="icon-icon_sig icono_tab" aria-hidden="true"></i>
                                            <p class="navClinica-text m-0">Signos y Síntomas</p>
                                        </div>
                                    </a>
                                    <a class="col-12 p-0 col-lg-1 nav-item nav-link" id="fisica-tab" data-toggle="tab" href="#fisica" role="tab" aria-controls="nav-contact" aria-selected="false">
                                        <div class="navClinica d-flex flex-wrap align-items-center justify-content-center">
                                            <i class="icon-icon_fis icono_tab" aria-hidden="true"></i>
                                            <p class="navClinica-text m-0">Exploración Física</p>
                                        </div>
                                    </a>
                                    <a class="col-12 p-0 col-lg-1 nav-item nav-link" id="diagnosticos-tab" data-toggle="tab" href="#diagnosticos" role="tab" aria-controls="nav-contact" aria-selected="false">
                                        <div class="navClinica d-flex flex-wrap align-items-center justify-content-center">
                                            <i class="icon-icon_explo icono_tab" aria-hidden="true"></i>
                                            <p class="navClinica-text m-0">Auxiliares Diagnósticos</p>
                                        </div>
                                    </a>
                                    <a class="col-12 p-0 col-lg-1 nav-item nav-link" id="conclusiones-tab" data-toggle="tab" href="#conclusiones" role="tab" aria-controls="nav-contact" aria-selected="false">
                                        <div class="navClinica d-flex flex-wrap align-items-center justify-content-center">
                                            <i class="icon-icon_con icono_tab" aria-hidden="true"></i>
                                            <p class="navClinica-text m-0">Diagnóstico</p>
                                        </div>
                                    </a>
                                    <a class="col-12 p-0 col-lg-1 nav-item nav-link" id="resultados-tab" data-toggle="tab" href="#resultados" role="tab" aria-controls="nav-contact" aria-selected="false">
                                        <div class="navClinica d-flex flex-wrap align-items-center justify-content-center">
                                            <i class="icon-icon_res icono_tab" aria-hidden="true"></i>
                                            <p class="navClinica-text m-0">Resultados</p>
                                        </div>
                                    </a>
                                    <a class="col-12 p-0 col-lg-1 nav-item nav-link" id="entrega-tab" data-toggle="tab" href="#entrega" role="tab" aria-controls="nav-contact" aria-selected="false">
                                        <div class="navClinica d-flex flex-wrap align-items-center justify-content-center">
                                            <i class="icon-icon_entre_res icono_tab" aria-hidden="true"></i>
                                            <p class="navClinica-text m-0">Recomendaciones</p>
                                        </div>
                                    </a>
                                    <a class="col-12 p-0 col-lg-1 nav-item nav-link" id="guias-tab" data-toggle="tab" href="#guias" role="tab" aria-controls="nav-contact" aria-selected="false">
                                        <div class="navClinica d-flex flex-wrap align-items-center justify-content-center">
                                            <i class="icon-icon_medicas icono_tab" aria-hidden="true"></i>
                                            <p class="navClinica-text m-0">Guías Médicas</p>
                                        </div>
                                    </a>
                                </div>
                            </nav>
                            <!-- Tabs -->
                        </div>

                        <!-- Subtabs -->
                        <div class="hitoriaClinicaSubTabs col-9 col-lg-12 p-0">
                            <div class="tab-content" id="nav-tabContent">
                                <!-- Identificacion -->
                                <div class="d-flex flex-wrap tab-pane show active" id="identificacion" role="tabpanel" aria-labelledby="identificacion-tab">
                                    <nav class="N-hitoriaClinicaSubTabs p-0 col-12 col-lg-2 ">
                                        <div class="nav nav-tabs" id="nav-tab" role="tablist">
                                            <a class="col-6 col-lg-12 nav-item nav-link active" id="sub-personal-tab" data-toggle="tab" href="#sub-personal" role="tab" aria-controls="nav-home" aria-selected="true">Datos personales</a>
                                            <a class="col-6 col-lg-12 nav-item nav-link" id="sub-laboral-tab" data-toggle="tab" href="#sub-laboral" role="tab" aria-controls="nav-profile" aria-selected="false">Datos laborales</a>
                                        </div>
                                    </nav>
                                    <div class="C-hitoriaClinicaSubTabs tab-content col-12 col-lg-10 navClinica-overflow" id="nav-tabContent">
                                        <div class="tab-pane show active" id="sub-personal" role="tabpanel" aria-labelledby="sub-personal-tab">
                                            <div class="card p-0 col-12 col-lg-10">
                                                <div class="card-header titulo-tab">
                                                    Datos personales
                                                </div>
                                                <div class="card-body">
                                                    <div class="form-group row">
                                                        <div class="col-auto form-group radioBtnHistoria">
                                                            <input id="IdTipoHistoriaEMC" type="radio" name="tipoHistoria" value="1" />
                                                            <label id="IdLabelEMC">EMC</label>
                                                        </div>
                                                        <div class="col-auto form-group radioBtnHistoria">
                                                            <input id="IdTipoHistoriaEMP" type="radio" name="tipoHistoria" value="2" />
                                                            <label id="IdLabelEMP">EMP</label>
                                                        </div>
                                                        <div class="col-auto form-group radioBtnHistoria">
                                                            <input id="IdTipoHistoriaRetorno" type="radio" name="tipoHistoria" value="3" />
                                                            <label id="IdLabelRetorno">Retorno al trabajo</label>
                                                        </div>
                                                        <div class="col-auto form-group radioBtnHistoria">
                                                            <input id="IdTipoHistoriaRetiro" type="radio" name="tipoHistoria" value="4" />
                                                            <label id="IdLabelRetiro">Retiro</label>
                                                        </div>
                                                    </div>
                                                    <div class="form-group row">
                                                        <div class="col-lg-6 form-group">
                                                            <label>Fecha de realización:</label>
                                                            <input id="IdFechaRealizacion" disabled="disabled" class="form-control " type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" placeholder="dd/mm/aaaa" />
                                                        </div>
                                                        <div class="col-lg-6 form-group">
                                                            <label>Nombre:</label>
                                                            <input id="IdNombre" disabled="disabled" class="form-control " type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" placeholder="Nombre" />
                                                        </div>
                                                        <div class="col-lg-6 form-group">
                                                            <label>Apellido paterno:</label>
                                                            <input id="IdApellidoPaterno" disabled="disabled" class="form-control " type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" placeholder="Apellido paterno" />
                                                        </div>
                                                        <div class="col-lg-6 form-group">
                                                            <label>Apellido materno:</label>
                                                            <input id="IdApellidoMaterno" disabled="disabled" class="form-control " type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" placeholder="Apellido materno" />
                                                        </div>
                                                        <div class="col-lg-6 form-group">
                                                            <label>Estado civil:</label>
                                                            <select class="form-control  " id="ddlEstadoCivil" disabled="disabled">
                                                            </select>
                                                        </div>
                                                        <div class="col-lg-6 form-group">
                                                            <label>Escolaridad:</label>
                                                            <select class="form-control " id="ddlEscolaridad" disabled="disabled">
                                                            </select>
                                                        </div>
                                                        <div class="col-lg-4 form-group">
                                                            <label>Fecha nacimiento:</label>
                                                            <input id="txtFechaNacimiento" disabled="disabled" class="form-control " type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" placeholder="dd/mm/yyyy" onchange="calculaEdad();" />
                                                        </div>
                                                        <div class="col-lg-4 form-group">
                                                            <label>Edad:</label>
                                                            <input id="txtEdad" disabled="disabled" class="form-control " type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" placeholder="Edad" />
                                                        </div>
                                                        <div class="col-lg-4 form-group">
                                                            <label>Género:</label>
                                                            <select class="form-control " id="ddlGenero" disabled="disabled">
                                                                <option selected="selected" value="-1">Seleccione</option>
                                                                <option value="1">Masculino</option>
                                                                <option value="0">Femenino</option>
                                                            </select>
                                                        </div>

                                                    </div>
                                                </div>
                                                <div class="col-12 d-flex justify-content-around">
                                                    <button type="button" class="btn-red btn" onclick="next(1); validaExisteHistoria(1,1,1);">Siguiente</button>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="tab-pane" id="sub-laboral" role="tabpanel" aria-labelledby="sub-laboral-tab">
                                            <div class="card p-0 col-12 col-lg-10">
                                                <div class="card-header titulo-tab">
                                                    Datos Laborales
                                                </div>
                                                <div class="card-body">
                                                    <div class="form-group row">
                                                        <div class="col-lg-6 form-group">
                                                            <label>Posición propuesta o Posición actual (otros):</label>
                                                            <input id="IdPosicionActual" disabled="disabled" type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" class="form-control " placeholder="Posición propuesta o Posición actual (otros)" />
                                                        </div>
                                                        <div class="col-lg-6 form-group">
                                                            <label>Razón social:</label>
                                                            <input id="IdRazonSocial" disabled="disabled" type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" class="form-control " placeholder="Razón social" />
                                                        </div>
                                                        <div class="col-lg-6 form-group">
                                                            <label>Unidad operativa:</label>
                                                            <input id="IdUnidadOperativa" disabled="disabled" type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" class="form-control " placeholder="Unidad operativa" />
                                                        </div>
                                                        <div class="col-lg-6 form-group">
                                                            <label>Nombre del médico:</label>
                                                            <input id="IdNombreMedico" disabled="disabled" type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" class="form-control " placeholder="Nombre del médico" />
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="m-auto col-8 d-flex justify-content-around">
                                                    <button type="button" class="next-btn btn btn-gray" onclick="next(2)">Anterior</button>
                                                    <button type="button" class="next-btn btn btn-red" onclick="next(3); validaExisteHistoria(1,1,1);">Siguiente</button>
                                                </div>

                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <!-- Laboral -->
                                <div class="d-flex flex-wrap tab-pane" id="laboral" role="tabpanel" aria-labelledby="laboral-tab">
                                    <nav class="N-hitoriaClinicaSubTabs p-0 col-12 col-lg-2 ">
                                        <div class="nav nav-tabs" id="nav-tabLaboral" role="tablist">
                                            <a class="col-6 col-lg-12 nav-item nav-link active" id="sub-historia-laboral-tab" data-toggle="tab" href="#sub-historia-laboral" role="tab" aria-controls="sub-historia-laboral" aria-selected="true">Actividad Laboral</a>
                                            <a class="col-6 col-lg-12 nav-item nav-link" id="sub-agentes-tab" data-toggle="tab" href="#sub-agentes" role="tab" aria-controls="sub-agentes" aria-selected="false">Exposición a Agentes en el Trabajo</a>

                                        </div>
                                    </nav>
                                    <div class="C-hitoriaClinicaSubTabs tab-content col-12 col-lg-10 navClinica-overflow" id="nav-tabContent">
                                        <div class="tab-pane show active" id="sub-historia-laboral" role="tabpanel" aria-labelledby="sub-historia-laboral-tab">
                                            <div class="card p-0 col-12 col-lg-10">
                                                <div class="card-header titulo-tab">
                                                    Actividad Laboral
                                                </div>
                                                <div class="card-body">
                                                    <div class="form-group row">
                                                        <div class="d-flex align-items-center col-lg-4 text-lg-right form-group">
                                                            <label class="m-0">Edad de inicio de actividad laboral (formal o informalmente):</label>

                                                        </div>
                                                        <div class="col-lg-5 form-group">
                                                            <input type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" class="form-control campos_importantes" id="IdEdadInicioTrabajo" maxlength="7" placeholder="Edad de inicio de actividad laboral" onkeyup="this.value = soloNumeros(this.value);" />
                                                        </div>

                                                        <div class="contorno_formulario col-12">
                                                            <div class="col-12 d-flex justify-content-center ">
                                                                <button id="IdAgregarRegistroExposicion" class="form-group btn btn-white  align-items-center add-more" type="button" onclick="actividad_fields();"><i class="fa fa-plus-circle" aria-hidden="true"></i>Agregar</button>
                                                            </div>
                                                            <div class="actividad-laboral row col-12 col-lg-10 p-0 m-auto">

                                                                <div class="col-12 col-md-3 p-0">
                                                                    <div class="d-flex align-items-center justify-content-center text-center col-12 table-title colorWhite">
                                                                        Empresa	
                                                                    </div>
                                                                    <div class="col-12 table-text">
                                                                        <input id="empresaActividad1" maxlength="50" name="empresaActividad[]" value="" placeholder="Ingresa dato" class="form-control campos_importantes" />
                                                                    </div>
                                                                </div>
                                                                <div class="col-12 col-md-3 p-0">
                                                                    <div class="d-flex align-items-center justify-content-center text-center col-12 table-title colorWhite">
                                                                        Puesto	
                                                                    </div>
                                                                    <div class="col-12 table-text">
                                                                        <input id="puestoActividad1" maxlength="50" name="puestoActividad[]" value="" placeholder="Ingresa dato" class="form-control campos_importantes" />
                                                                    </div>
                                                                </div>
                                                                <div class="col-12 col-md-3 p-0">
                                                                    <div class="d-flex align-items-center justify-content-center text-center col-12 table-title colorWhite">
                                                                        Tiempo que trabajó	
                                                                    </div>
                                                                    <div class="col-12 table-text">
                                                                        <input id="tiempoActividad1" maxlength="50" name="tiempoActividad[]" value="" placeholder="Ingresa dato" class="form-control campos_importantes" />
                                                                    </div>
                                                                </div>
                                                                <div class="col-12 col-md-3 p-0">
                                                                    <div class="d-flex align-items-center justify-content-center text-center col-12 table-title colorWhite">
                                                                        Antecedente R.T o E.P.
                                                                    </div>
                                                                    <div class="col-12 table-text">
                                                                        <input id="antecedenteActividad1" maxlength="50" name="AntecedenteActividad[]" value="" placeholder="Ingresa dato" class="form-control campos_importantes" />
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div id="actividad_fields"></div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="obligatorios">
                                                    <div></div>
                                                    * Campos obligatorios
                                                </div>
                                                <div class="m-auto col-8 d-flex justify-content-around">
                                                    <button type="button" class="spaceForm next-btn btn btn-gray" onclick="next(4)">Anterior</button>
                                                    <button type="button" class="spaceForm next-btn btn btn-red" onclick="next(5); validaExisteHistoria(1,1,5);">Siguiente</button>
                                                </div>

                                            </div>
                                        </div>
                                        <div class="tab-pane" id="sub-agentes" role="tabpanel" aria-labelledby="sub-agentes-tab">
                                            <div class="card p-0 col-12 col-lg-10">
                                                <div class="card-header titulo-tab">
                                                    Exposición a Agentes en el Trabajo
                                                </div>
                                                <div class="card-body">
                                                    <div class="row">
                                                        <div class="contorno_formulario p-0 col-12" id="DivHistoriaLaboralExposicionAgentes">
                                                        </div>
                                                        <div class="obligatorios">
                                                            <div></div>
                                                            * Campos obligatorios
                                                        </div>
                                                        <div class="m-auto col-8 d-flex justify-content-around">
                                                            <button type="button" class="spaceForm next-btn btn btn-gray" onclick="next(6)">Anterior</button>
                                                            <button type="button" class="spaceForm next-btn btn btn-red" onclick="next(7); validaExisteHistoria(1,1,7);">Siguiente</button>
                                                        </div>

                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <!-- Familiar -->
                                <div class="d-flex flex-wrap tab-pane" id="familiar" role="tabpanel" aria-labelledby="familiar-tab">
                                    <nav class="N-hitoriaClinicaSubTabs p-0 col-12 col-lg-2 ">
                                        <div class="nav nav-tabs" id="nav-tab" role="tablist">
                                            <a class="col-6 col-lg-12 nav-item nav-link active" id="sub-familiar-tab" data-toggle="tab" href="#sub-familiar" role="tab" aria-controls="sub-historia-laboral" aria-selected="true">Antecedentes Familiares</a>
                                        </div>
                                    </nav>
                                    <div class="C-hitoriaClinicaSubTabs tab-content col-12 col-lg-10 navClinica-overflow" id="nav-tabContent">
                                        <div class="tab-pane show active" id="sub-familiar" role="tabpanel" aria-labelledby="sub-historia-laboral-tab">
                                            <div class="card p-0 col-12 col-lg-10">
                                                <div class="card-header titulo-tab">
                                                    Antecedentes Familiares
                                                </div>
                                                <div class="card-body">
                                                    <div class="row" id="DivHistoriaFamiliarAntecedentes">
                                                    </div>
                                                </div>

                                                <div class="m-auto col-8 d-flex justify-content-around">
                                                    <button type="button" class="spaceForm next-btn btn btn-gray" onclick="next(8)">Anterior</button>
                                                    <button type="button" class="spaceForm next-btn btn btn-red" onclick="next(9); validaExisteHistoria(1,1,1);">Siguiente</button>

                                                </div>

                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <!-- Personal -->
                                <div class="d-flex flex-wrap tab-pane" id="personal" role="tabpanel" aria-labelledby="personal-tab">
                                    <nav class="N-hitoriaClinicaSubTabs p-0 col-12 col-lg-2 ">
                                        <div class="nav nav-tabs" id="nav-tab" role="tablist">
                                            <a class="col-6 col-lg-12 nav-item nav-link active" id="sub-persona-tab" data-toggle="tab" href="#sub-persona" role="tab" aria-controls="sub-persona" aria-selected="true">Antecedentes Personales</a>
                                            <a class="col-6 col-lg-12 nav-item nav-link" id="sub-datos-tab" data-toggle="tab" href="#sub-datos" role="tab" aria-controls="sub-datos" aria-selected="false">Datos Clínicos</a>
                                        </div>
                                    </nav>
                                    <div class="C-hitoriaClinicaSubTabs tab-content col-12 col-lg-10 navClinica-overflow" id="nav-tabContent">
                                        <div class="tab-pane show active" id="sub-persona" role="tabpanel" aria-labelledby="sub-persona-tab">
                                            <div class="card p-0 col-12 col-lg-10">
                                                <div class="card-header titulo-tab">
                                                    Antecedentes Personales
                                                </div>
                                                <div class="card-body">
                                                    <div class="row justify-content-around">
                                                        <div class="col-12 col-lg-5 contorno_formulario">
                                                            <div class="d-flex">
                                                                <div class="col-5 timeline d-flex align-items-center justify-content-center">
                                                                    <div>Diabéticos</div>
                                                                    <aside></aside>
                                                                </div>
                                                                <div class="timeline-box col-6 d-flex flex-wrap align-items-center justify-content-center">
                                                                    <div class="d-flex flex-wrap col-12">
                                                                        <div class="col-auto form-group radioBtnHistoria">
                                                                            <input id="IdDiabeticoNo" type="radio" name="NameHpDiabeticos" value="0" onclick="limpiaAsignaHistoriaPersonalNo(1)" />
                                                                            <label>No</label>
                                                                        </div>
                                                                        <div class="col-auto form-group radioBtnHistoria">
                                                                            <input id="IdDiabeticoSi" type="radio" name="NameHpDiabeticos" value="1" onclick="limpiaAsignaHistoriaPersonalSi(1)" />
                                                                            <label>Sí</label>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-12">
                                                                        <label>Comentarios:</label>
                                                                        <textarea id="IdDiabeticoComentarios" maxlength="500" class="col-12 form-control"></textarea>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="d-flex spaceForm">
                                                                <div class="col-5 timeline d-flex align-items-center justify-content-center">
                                                                    <div>Cardiovasculares</div>
                                                                    <aside></aside>
                                                                </div>
                                                                <div class="timeline-box col-6 d-flex flex-wrap align-items-center justify-content-center">

                                                                    <div class="d-flex col-12 flex-wrap">
                                                                        <div class="col-auto form-group radioBtnHistoria">
                                                                            <input id="IdCardiovascularesNo" type="radio" name="NameHpCardiovascular" value="0" onclick="limpiaAsignaHistoriaPersonalNo(2)" />
                                                                            <label>No</label>
                                                                        </div>
                                                                        <div class="col-auto form-group radioBtnHistoria">
                                                                            <input id="IdCardiovascularesSi" type="radio" name="NameHpCardiovascular" value="1" onclick="limpiaAsignaHistoriaPersonalSi(2)" />
                                                                            <label>Si</label>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-12">
                                                                        <label>Comentarios:</label>
                                                                        <textarea id="IdCardiovascularesComentarios" maxlength="500" class="col-12 form-control"></textarea>
                                                                    </div>

                                                                </div>
                                                            </div>
                                                            <div class="d-flex spaceForm">
                                                                <div class="col-5 timeline d-flex align-items-center justify-content-center">
                                                                    <div>Renales</div>
                                                                    <aside></aside>
                                                                </div>
                                                                <div class="timeline-box col-6 d-flex flex-wrap align-items-center justify-content-center">

                                                                    <div class="d-flex col-12 flex-wrap">
                                                                        <div class="col-auto form-group radioBtnHistoria">
                                                                            <input id="IdRenalesNo" type="radio" name="NameHpRenales" value="0" onclick="limpiaAsignaHistoriaPersonalNo(3)" />
                                                                            <label>No</label>
                                                                        </div>
                                                                        <div class="col-auto form-group radioBtnHistoria">
                                                                            <input id="IdRenalesSi" type="radio" name="NameHpRenales" value="1" onclick="limpiaAsignaHistoriaPersonalSi(3)" />
                                                                            <label>Si</label>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-12">
                                                                        <label>Comentarios:</label>
                                                                        <textarea id="IdRenalesComentarios" maxlength="500" class="col-12 form-control"></textarea>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="d-flex spaceForm">
                                                                <div class="col-5 timeline d-flex align-items-center justify-content-center">
                                                                    <div>Neurológicos / Psiquiátricos</div>
                                                                    <aside></aside>
                                                                </div>
                                                                <div class="timeline-box col-6 d-flex flex-wrap align-items-center justify-content-center">
                                                                    <div class="d-flex col-12 flex-wrap">
                                                                        <div class="col-auto form-group radioBtnHistoria">
                                                                            <input id="IdNeurologicosNo" type="radio" name="NameHpNeurologicos" value="0" onclick="limpiaAsignaHistoriaPersonalNo(4)" />
                                                                            <label>No</label>
                                                                        </div>
                                                                        <div class="col-auto form-group radioBtnHistoria">
                                                                            <input id="IdNeurologicosSi" type="radio" name="NameHpNeurologicos" value="1" onclick="limpiaAsignaHistoriaPersonalSi(4)" />
                                                                            <label>Si</label>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-12">
                                                                        <label>Comentarios:</label>
                                                                        <textarea id="IdNeurologicosComentarios" maxlength="500" class="col-12 form-control"></textarea>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="d-flex spaceForm">
                                                                <div class="col-5 timeline d-flex align-items-center justify-content-center">
                                                                    <div>Oncológicos</div>
                                                                    <aside></aside>
                                                                </div>
                                                                <div class="timeline-box col-6 d-flex flex-wrap align-items-center justify-content-center">
                                                                    <div class="d-flex col-12 flex-wrap">
                                                                        <div class="col-auto form-group radioBtnHistoria">
                                                                            <input id="IdOncologicosNo" type="radio" name="NameHpOncologicos" value="0" onclick="limpiaAsignaHistoriaPersonalNo(5)" />
                                                                            <label>No</label>
                                                                        </div>
                                                                        <div class="col-auto form-group radioBtnHistoria">
                                                                            <input id="IdOncologicosSi" type="radio" name="NameHpOncologicos" value="1" onclick="limpiaAsignaHistoriaPersonalSi(5)" />
                                                                            <label>Si</label>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-12">
                                                                        <label>Comentarios:</label>
                                                                        <textarea id="IdOncologicosComentarios" maxlength="500" class="col-12 form-control"></textarea>
                                                                    </div>

                                                                </div>
                                                            </div>
                                                            <div class="d-flex spaceForm">
                                                                <div class="col-5 timeline d-flex align-items-center justify-content-center">
                                                                    <div>Respiratorios</div>
                                                                    <aside></aside>
                                                                </div>
                                                                <div class="timeline-box col-6 d-flex flex-wrap align-items-center justify-content-center">
                                                                    <div class="d-flex col-12 flex-wrap">
                                                                        <div class="col-auto form-group radioBtnHistoria">
                                                                            <input id="IdRespiratoriosNo" type="radio" name="NameHpRespiratorios" value="0" onclick="limpiaAsignaHistoriaPersonalNo(6)" />
                                                                            <label>No</label>
                                                                        </div>
                                                                        <div class="col-auto form-group radioBtnHistoria">
                                                                            <input id="IdRespiratoriosSi" type="radio" name="NameHpRespiratorios" value="1" onclick="limpiaAsignaHistoriaPersonalSi(6)" />
                                                                            <label>Si</label>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-12">
                                                                        <label>Comentarios:</label>
                                                                        <textarea id="IdRespiratoriosComentarios" maxlength="500" class="col-12 form-control"></textarea>
                                                                    </div>

                                                                </div>
                                                            </div>
                                                            <div class="d-flex spaceForm">
                                                                <div class="col-5 timeline d-flex align-items-center justify-content-center">
                                                                    <span>Hipertensos</span>
                                                                </div>
                                                                <div class="timeline-box col-6 d-flex flex-wrap align-items-center justify-content-center">
                                                                    <div class="d-flex col-12 flex-wrap">
                                                                        <div class="col-auto form-group radioBtnHistoria">
                                                                            <input id="IdHipertensosNo" type="radio" name="NameHpHipertensos" value="0" onclick="limpiaAsignaHistoriaPersonalNo(7)" />
                                                                            <label>No</label>
                                                                        </div>
                                                                        <div class="col-auto form-group radioBtnHistoria">
                                                                            <input id="IdHipertensosSi" type="radio" name="NameHpHipertensos" value="1" onclick="limpiaAsignaHistoriaPersonalSi(7)" />
                                                                            <label>Si</label>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-12">
                                                                        <label>Comentarios:</label>
                                                                        <textarea id="IdHipertensosComentarios" maxlength="500" class="col-12 form-control"></textarea>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="col-12 col-lg-5 contorno_formulario">
                                                            <div class="d-flex">
                                                                <div class="col-5 timeline d-flex align-items-center justify-content-center">
                                                                    <div>Traumáticos</div>
                                                                    <aside></aside>
                                                                </div>
                                                                <div class="timeline-box col-6 d-flex flex-wrap align-items-center justify-content-center">

                                                                    <div class="d-flex col-12 flex-wrap">
                                                                        <div class="col-auto form-group radioBtnHistoria">
                                                                            <input id="IdTraumaticosNo" type="radio" name="NameHpTraumaticos" value="0" onclick="limpiaAsignaHistoriaPersonalNo(8)" />
                                                                            <label>No</label>
                                                                        </div>
                                                                        <div class="col-auto form-group radioBtnHistoria">
                                                                            <input id="IdTraumaticosSi" type="radio" name="NameHpTraumaticos" value="1" onclick="limpiaAsignaHistoriaPersonalSi(8)" />
                                                                            <label>Si</label>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-12">
                                                                        <label>Comentarios:</label>
                                                                        <textarea id="IdTraumaticosComentarios" maxlength="500" class="col-12 form-control"></textarea>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="d-flex spaceForm">
                                                                <div class="col-5 timeline d-flex align-items-center justify-content-center">
                                                                    <div>Quirúrgicos</div>
                                                                    <aside></aside>
                                                                </div>
                                                                <div class="timeline-box col-6 d-flex flex-wrap align-items-center justify-content-center">
                                                                    <div class="d-flex col-12 flex-wrap">
                                                                        <div class="col-auto form-group radioBtnHistoria">
                                                                            <input id="IdQuirurgicosNo" type="radio" name="NameHpQuirurgicos" value="0" onclick="limpiaAsignaHistoriaPersonalNo(9)" />
                                                                            <label>No</label>
                                                                        </div>
                                                                        <div class="col-auto form-group radioBtnHistoria">
                                                                            <input id="IdQuirurgicosSi" type="radio" name="NameHpQuirurgicos" value="1" onclick="limpiaAsignaHistoriaPersonalSi(9)" />
                                                                            <label>Si</label>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-12">
                                                                        <label>Comentarios:</label>
                                                                        <textarea id="IdQuirurgicosComentarios" maxlength="500" class="col-12 form-control"></textarea>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="d-flex spaceForm">
                                                                <div class="col-5 timeline d-flex align-items-center justify-content-center">
                                                                    <div>Epilépticos</div>
                                                                    <aside></aside>
                                                                </div>
                                                                <div class="timeline-box col-6 d-flex flex-wrap align-items-center justify-content-center">

                                                                    <div class="d-flex col-12 flex-wrap">
                                                                        <div class="col-auto form-group radioBtnHistoria">
                                                                            <input id="IdEpilepticosNo" type="radio" name="NameHpEpilepticos" value="0" onclick="limpiaAsignaHistoriaPersonalNo(10)" />
                                                                            <label>No</label>
                                                                        </div>
                                                                        <div class="col-auto form-group radioBtnHistoria">
                                                                            <input id="IdEpilepticosSi" type="radio" name="NameHpEpilepticos" value="1" onclick="limpiaAsignaHistoriaPersonalSi(10)" />
                                                                            <label>Si</label>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-12">
                                                                        <label>Comentarios:</label>
                                                                        <textarea id="IdEpilepticosComentarios" maxlength="500" class="col-12 form-control"></textarea>
                                                                    </div>

                                                                </div>
                                                            </div>
                                                            <div class="d-flex spaceForm">
                                                                <div class="col-5 timeline d-flex align-items-center justify-content-center">
                                                                    <div>Lumbalgias</div>
                                                                    <aside></aside>
                                                                </div>
                                                                <div class="timeline-box col-6 d-flex flex-wrap align-items-center justify-content-center">

                                                                    <div class="d-flex col-12 flex-wrap">
                                                                        <div class="col-auto form-group radioBtnHistoria">
                                                                            <input id="IdLumbalgiasNo" type="radio" name="NameHpLumbalgias" value="0" onclick="limpiaAsignaHistoriaPersonalNo(11)" />
                                                                            <label>No</label>
                                                                        </div>
                                                                        <div class="col-auto form-group radioBtnHistoria">
                                                                            <input id="IdLumbalgiasSi" type="radio" name="NameHpLumbalgias" value="1" onclick="limpiaAsignaHistoriaPersonalSi(11)" />
                                                                            <label>Si</label>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-12">
                                                                        <label>Comentarios:</label>
                                                                        <textarea id="IdLumbalgiasComentarios" maxlength="500" class="col-12 form-control"></textarea>
                                                                    </div>

                                                                </div>
                                                            </div>
                                                            <div class="d-flex spaceForm">
                                                                <div class="col-5 timeline d-flex align-items-center justify-content-center">
                                                                    <div>Alérgicos</div>
                                                                    <aside></aside>
                                                                </div>
                                                                <div class="timeline-box col-6 d-flex flex-wrap align-items-center justify-content-center">
                                                                    <div class="d-flex col-12 flex-wrap">
                                                                        <div class="col-auto form-group radioBtnHistoria">
                                                                            <input id="IdAlergicosNo" type="radio" name="NameHpAlergicos" value="0" onclick="limpiaAsignaHistoriaPersonalNo(12)" />
                                                                            <label>No</label>
                                                                        </div>
                                                                        <div class="col-auto form-group radioBtnHistoria">
                                                                            <input id="IdAlergicosSi" type="radio" name="NameHpAlergicos" value="1" onclick="limpiaAsignaHistoriaPersonalSi(12)" />
                                                                            <label>Si</label>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-12">
                                                                        <label>Comentarios:</label>
                                                                        <textarea id="IdAlergicosComentarios" maxlength="500" class="col-12 form-control"></textarea>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="d-flex spaceForm">
                                                                <div class="col-5 timeline d-flex align-items-center justify-content-center">
                                                                    <div>Otros</div>
                                                                </div>
                                                                <div class="timeline-box col-6 d-flex flex-wrap align-items-center justify-content-center">
                                                                    <div class="d-flex col-12 flex-wrap">
                                                                        <div class="col-auto form-group radioBtnHistoria">
                                                                            <input id="IdOtrosNo" type="radio" name="NameHpOtros" value="0" onclick="limpiaAsignaHistoriaPersonalNo(13)" />
                                                                            <label>No</label>
                                                                        </div>
                                                                        <div class="col-auto form-group radioBtnHistoria">
                                                                            <input id="IdOtrosSi" type="radio" name="NameHpOtros" value="1" onclick="limpiaAsignaHistoriaPersonalSi(13)" />
                                                                            <label>Si</label>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-12">
                                                                        <label>Comentarios:</label>
                                                                        <textarea id="IdOtrosComentarios" maxlength="500" class="col-12 form-control"></textarea>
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
                                                <div class="m-auto col-8 d-flex justify-content-around">
                                                    <button type="button" class="spaceForm next-btn btn btn-gray" onclick="next(10)">Anterior</button>
                                                    <button type="button" class="spaceForm next-btn btn btn-red" onclick="next(11); validaExisteHistoria(1,1,1);">Siguiente</button>
                                                </div>


                                            </div>
                                        </div>
                                        <div class="tab-pane" id="sub-datos" role="tabpanel" aria-labelledby="sub-datos-tab">
                                            <div class="card p-0 col-12 col-lg-10">
                                                <div class="card-header titulo-tab">
                                                    Datos clínicos
                                                </div>
                                                <div class="card-body">
                                                    <div class="d-flex flex-wrap contorno_formulario ">
                                                        <div class="box col-md-12 d-flex flex-wrap">
                                                            <div class="col-12 col-md-5 form-group">
                                                                <label>Grupo sanguíneo:</label>
                                                                <select class="col-12 col-md-8 campos_importantes form-control" id="ddlGrupoSanguineo">
                                                                    <option selected="selected" value="0">Seleccione</option>
                                                                    <option value="1">O negativo</option>
                                                                    <option value="2">O positivo</option>
                                                                    <option value="3">A negativo</option>
                                                                    <option value="4">A positivo</option>
                                                                    <option value="5">B negativo</option>
                                                                    <option value="6">B positivo</option>
                                                                    <option value="7">AB negativo</option>
                                                                    <option value="8">AB positivo</option>
                                                                    <option value="9">No referido</option>
                                                                </select>
                                                            </div>
                                                            <div class="col-12 col-md-7 d-flex flex-wrap">
                                                                <div class="p-0 col-12 col-sm-12">
                                                                    <label>Transfusiones:</label>
                                                                </div>
                                                                <div class="col-auto form-group radioBtnHistoria">
                                                                    <input id="IdTransfusionesNo" type="radio" name="NameTransfusiones" value="0" />
                                                                    <label>No</label>
                                                                </div>
                                                                <div class="col-auto form-group radioBtnHistoria">
                                                                    <input id="IdTransfusionesSi" type="radio" name="NameTransfusiones" value="1" />
                                                                    <label>Si</label>
                                                                </div>

                                                            </div>
                                                            <div class="col-12 col-md-5 d-flex flex-wrap">
                                                                <div class="p-0 col-12 col-sm-12">
                                                                    <label>¿Tomas algún medicamento bajo prescripción médica?</label>
                                                                </div>
                                                                <div class="col-auto form-group radioBtnHistoria">
                                                                    <input id="IdMedicamentoNo" type="radio" name="NameMedicamento" onclick="disableInputText('IdMedicamentoCual', true); limpiaNoMedicamento();" value="0" />
                                                                    <label>No</label>
                                                                </div>
                                                                <div class="col-auto form-group radioBtnHistoria">
                                                                    <input id="IdMedicamentoSi" type="radio" name="NameMedicamento" onclick="disableInputText('IdMedicamentoCual', false);" value="1" />
                                                                    <label>Si</label>
                                                                </div>
                                                            </div>
                                                            <div class="col-12 col-md-5 form-group">
                                                                <label>¿Cuál?</label>
                                                                <input id="IdMedicamentoCual" maxlength="330" class="col-12 col-md-8 form-control" disabled="disabled" />
                                                            </div>
                                                        </div>

                                                        <div class="spaceForm box col-md-12 d-flex flex-wrap">
                                                            <div class="col-12 col-md-5 d-flex flex-wrap">
                                                                <div class="col-12 p-0 col-sm-12">
                                                                    <label>Tabaquismo:</label>
                                                                </div>
                                                                <div class="col-auto form-group radioBtnHistoria">
                                                                    <input id="IdTabaquismoNo" type="radio" name="NameTabaquismo" onclick="disableInputText('IdNumeroCigarros,IdAniosHabitoCigarros,ddlExFumador', true); limpiaNoTabaquismo();" value="0" />
                                                                    <label>No</label>
                                                                </div>
                                                                <div class="col-auto form-group radioBtnHistoria">
                                                                    <input id="IdTabaquismoSi" type="radio" name="NameTabaquismo" onclick="disableInputText('IdAniosHabitoCigarros,IdNumeroCigarros', false); disableInputText('ddlExFumador', true); limpiaNoTabaquismo();" value="1" />
                                                                    <label>Si</label>
                                                                </div>
                                                                <div class="col-auto form-group radioBtnHistoria">
                                                                    <input id="IdTabaquismoExFumador" type="radio" name="NameTabaquismo" onclick="disableInputText('ddlExFumador', false); disableInputText('IdAniosHabitoCigarros,IdNumeroCigarros', true); limpiaNoTabaquismo();" value="2" />
                                                                    <label>Ex-fumador</label>
                                                                </div>
                                                            </div>
                                                            <div class="col-12 col-md-3 form-group">
                                                                <label>Índice tábaquico:</label>
                                                                <input id="IdIndiceTabaquismo" maxlength="5" disabled="disabled" type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" class="col-12 form-control" />
                                                                <%--   <select class="col-12 form-control" id="ddlAniosTabaquismo">
                                                                    </select>--%>
                                                            </div>
                                                            <div class="col-md-4"></div>
                                                            <div class="col-12 col-md-4 form-group">
                                                                <label>Número de cigarrillos al día:</label>
                                                                <input id="IdNumeroCigarros" maxlength="5" type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" disabled="disabled" class="col-12 form-control" onchange="calcularIndiceTabaquismo();" />
                                                                <%-- <select class="col-12 form-control" id="ddlAniosTabaquismo">
                                                                </select>--%>
                                                            </div>
                                                            <div class="col-12 col-md-4 form-group">
                                                                <label>Años de hábito:</label>
                                                                <input id="IdAniosHabitoCigarros" maxlength="5" disabled="disabled" type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" class="col-12 form-control" onchange="calcularIndiceTabaquismo();" />
                                                                <%--  <select class="col-12 form-control" id="ddlAniosTabaquismo">
                                                                </select>--%>
                                                            </div>
                                                            <div class="col-12 col-md-4 form-group">
                                                                <label>Ex-fumador</label>
                                                                <select class="col-12 form-control" id="ddlExFumador" disabled="disabled">
                                                                </select>
                                                            </div>

                                                        </div>

                                                        <div class="spaceForm box col-12 d-flex flex-wrap">
                                                            <div class="col-12 col-md-5 d-flex flex-wrap">
                                                                <div class="p-0 col-12 col-sm-12">
                                                                    <label>Alcoholismo:</label>
                                                                </div>
                                                                <div class="col-auto form-group radioBtnHistoria">
                                                                    <input id="IdAlcoholismoNo" type="radio" name="NameAlcoholismo" onclick="disableInputText('ddlAlcoholismoCopa', true); limpiaNoAlcoholismo();" value="0" />
                                                                    <label>No</label>
                                                                </div>
                                                                <div class="col-auto form-group radioBtnHistoria">
                                                                    <input id="IdAlcoholismoSi" type="radio" name="NameAlcoholismo" onclick="disableInputText('ddlAlcoholismoCopa', false);" value="1" />
                                                                    <label>Si</label>
                                                                </div>
                                                                <div class="col-auto form-group radioBtnHistoria">
                                                                    <input id="IdAlcoholismoOcasional" type="radio" name="NameAlcoholismo" onclick="disableInputText('ddlAlcoholismoCopa', false);" value="2" />
                                                                    <label>Ocasional</label>
                                                                </div>
                                                            </div>
                                                            <div class="col-12 col-md-3 form-group">
                                                                <label>Copas a la semana:</label>
                                                                <select class="col-12 form-control" id="ddlAlcoholismoCopa" disabled="disabled">
                                                                    <option selected="selected" value="0">Seleccione</option>
                                                                    <option value="1">1-2</option>
                                                                    <option value="2">3-6</option>
                                                                    <option value="3">7-10</option>
                                                                    <option value="4">&gt;11</option>
                                                                </select>
                                                            </div>
                                                            <div class="col-md-4"></div>
                                                            <div class="col-12 col-md-5 d-flex flex-wrap">
                                                                <div class="p-0 col-12 col-sm-12">
                                                                    <label>¿Has ingerido alguna droga?</label>
                                                                </div>
                                                                <div class="col-auto form-group radioBtnHistoria">
                                                                    <input id="IdDrogaNo" type="radio" name="NameDroga" onclick="disableInputText('IdDrogaTipo,IdDrogaTiempo', true); limpiaNoDrogas();" value="0" />
                                                                    <label>No</label>
                                                                </div>
                                                                <div class="col-auto form-group radioBtnHistoria">
                                                                    <input id="IdDrogaSi" type="radio" name="NameDroga" onclick="disableInputText('IdDrogaTipo,IdDrogaTiempo', false);" value="1" />
                                                                    <label>Si</label>
                                                                </div>

                                                            </div>
                                                            <div class="col-12 col-md-3 form-group">
                                                                <label>Tipo:</label>
                                                                <input id="IdDrogaTipo" maxlength="330" class="col-12 form-control" disabled="disabled" />
                                                            </div>
                                                            <div class="col-12 col-md-3 form-group">
                                                                <label>Tiempo:</label>
                                                                <input id="IdDrogaTiempo" maxlength="330" class="col-12 col-md-6 form-control" disabled="disabled" />
                                                            </div>


                                                        </div>

                                                        <div class="spaceForm box col-12 d-flex flex-wrap">
                                                            <div class="p-0 col-12 col-md-5">
                                                                <div class="col-12">
                                                                    <label>Lesiones músculo-esqueléticas:</label>
                                                                </div>
                                                                <div class="d-flex">
                                                                    <div class="col-4 form-group radioBtnHistoria">
                                                                        <input id="IdLesionesNo" type="radio" name="NameLesiones" onclick="disableInputText('IdLesionesDeporte,IdLesionesHogar,IdLesionesTrabajo,IdLesionesViaPublica,IdLesionesSecuelas', true); limpiaNoLesiones();" value="0" />
                                                                        <label>No</label>
                                                                    </div>
                                                                    <div class="col-4 form-group radioBtnHistoria">
                                                                        <input id="IdLesionesSi" type="radio" name="NameLesiones" onclick="disableInputText('IdLesionesDeporte,IdLesionesHogar,IdLesionesTrabajo,IdLesionesViaPublica,IdLesionesSecuelas', false);" value="1" />
                                                                        <label>Si</label>
                                                                    </div>
                                                                </div>
                                                                <div class="col-12 p-0 d-flex flex-wrap">
                                                                    <div class="col-12 col-sm-12">
                                                                        <label>Tipo:</label>
                                                                    </div>
                                                                    <div class="col-12 col-md-6 form-group radioBtnHistoria">
                                                                        <input id="IdLesionesDeporte" type="checkbox" disabled="disabled" />
                                                                        <label>Deporte</label>

                                                                    </div>
                                                                    <div class="col-12 col-md-6 form-group radioBtnHistoria">
                                                                        <input id="IdLesionesHogar" type="checkbox" disabled="disabled" />
                                                                        <label>Hogar</label>

                                                                    </div>
                                                                    <div class="col-12 col-md-6 form-group radioBtnHistoria">
                                                                        <input id="IdLesionesTrabajo" type="checkbox" disabled="disabled" />
                                                                        <label>Trabajo</label>

                                                                    </div>
                                                                    <div class="col-12 col-md-6 form-group radioBtnHistoria">
                                                                        <input id="IdLesionesViaPublica" type="checkbox" disabled="disabled" />
                                                                        <label>Via Pública</label>

                                                                    </div>
                                                                    <div class="col-12">
                                                                        <label>Hábitos de ejercicio:</label>
                                                                    </div>
                                                                    <div class="col-4 form-group radioBtnHistoria">
                                                                        <input id="IdEjercicioNo" type="radio" name="NameEjercicio" onclick="disableInputText('IdEjercicioCual,IdEjercicioFrecuencia', true); limpiaNoEjercicios();" value="0" />
                                                                        <label>No</label>
                                                                    </div>
                                                                    <div class="col-4 form-group radioBtnHistoria">
                                                                        <input id="IdEjercicioSi" type="radio" name="NameEjercicio" onclick="disableInputText('IdEjercicioCual,IdEjercicioFrecuencia', false);" value="1" />
                                                                        <label>Si</label>
                                                                    </div>
                                                                </div>


                                                            </div>

                                                            <div class="col-12 col-md-5 d-flex flex-wrap">
                                                                <div class="col-12 col-md-8 p-0 form-group ">
                                                                    <label>Secuelas:</label>
                                                                    <input id="IdLesionesSecuelas" maxlength="330" class="col-12 form-control" disabled="disabled" />
                                                                </div>


                                                                <div class="col-12 p-0 form-group">
                                                                    <label>¿Cuál?</label>
                                                                    <input id="IdEjercicioCual" maxlength="330" placeholder="Tipo de ejercicio" class="col-12 form-control" disabled="disabled" />
                                                                </div>
                                                                <div class="col-12 p-0 form-group">
                                                                    <label>Frecuencia:</label>
                                                                    <input id="IdEjercicioFrecuencia" maxlength="330" class="col-12 form-control" disabled="disabled" />
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="spaceForm col-12 form-group">
                                                            <label>Observaciones:</label>
                                                            <textarea id="IdEjercicioObservaciones" class="col-12 form-control "></textarea>
                                                        </div>
                                                    </div>
                                                    <div id="IdGinecoObstetrico" style="display: none">
                                                        <div class="spaceForm row contorno_formulario">
                                                            <div class="col-12 subTitle">
                                                                <p>Gineco-obstétricos</p>
                                                            </div>
                                                            <div class="col-12 col-md-3 form-group">
                                                                <label>Menarca:</label>
                                                                <input id="IdMenarcaGinecoObsteticros" class="form-control campos_importantes" type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" />
                                                            </div>
                                                            <div class="col-12 col-md-3 form-group">
                                                                <label>Ritmo:</label>
                                                                <input id="IdRitmoEspecifiqueGinecoObsteticros" placeholder="Tipo de Ritmo" class="form-control campos_importantes" type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" />
                                                            </div>
                                                            <div class="col-12 col-md-3 form-group">
                                                                <label>Dismenorrea:</label>
                                                                <input id="IdDismenorreaGinecoObsteticros" placeholder="Especificar" class="form-control campos_importantes" type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" />
                                                            </div>
                                                            <div class="col-12 col-md-3 form-group">
                                                                <label>Incapacitante:</label>
                                                                <input id="IdIncapacidadesGinecoObsteticros" placeholder="Especificar" class="form-control campos_importantes" type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" />
                                                            </div>
                                                            <div class="col-12 col-md-3 form-group">
                                                                <label>Días:</label>
                                                                <input id="IdDiasGinecoObsteticros" class="form-control campos_importantes" type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" />
                                                            </div>
                                                            <div class="col-12 col-md-3 form-group">
                                                                <label>FUR:</label>
                                                                <input id="IdFurGinecoObsteticros" placeholder="Especificar" class="form-control campos_importantes" type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" />
                                                            </div>
                                                            <div class="col-12 col-md-3 form-group">
                                                                <label>Gestas:</label>
                                                                <input id="IdGestasGinecoObsteticros" placeholder="Especificar" class="form-control campos_importantes" type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" />
                                                            </div>
                                                            <div class="col-12 col-md-3 form-group">
                                                                <label>Partos:</label>
                                                                <input id="IdPartosGinecoObsteticros" placeholder="Especificar" class="form-control campos_importantes" type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" />
                                                            </div>
                                                            <div class="col-12 col-md-3 form-group">
                                                                <label>Cesáreas:</label>
                                                                <input id="IdCesareasGinecoObsteticros" placeholder="Especificar" class="form-control campos_importantes" type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" />
                                                            </div>
                                                            <div class="col-12 col-md-3 form-group">
                                                                <label>Abortos:</label>
                                                                <input id="IdAbortosGinecoObsteticros" placeholder="Especificar" class="form-control campos_importantes" type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" />
                                                            </div>
                                                            <div class="col-12 col-md-6 form-group">
                                                                <label>Método de planificación familiar:</label>
                                                                <textarea id="IdPlanificacionFamiliarGinecoObsteticros" class="form-control campos_importantes"></textarea>

                                                            </div>
                                                            <div class="col-12 text-center form-group">
                                                                <p>Como parte de la evaluación médica a candidatos se encuentra la toma de radiografías por medio de rayos x, tanto en columna como en tórax, los cuales pueden ser dañinos a la salud del producto en caso de que una persona se encuentre en estado de gravidez.</p>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="obligatorios">
                                                    <div></div>
                                                    * Campos obligatorios
                                                </div>
                                                <div class="m-auto col-8 d-flex justify-content-around">
                                                    <button type="button" class="spaceForm next-btn btn btn-gray" onclick="next(12)">Anterior</button>
                                                    <button type="button" class="spaceForm next-btn btn btn-red" onclick="next(13); validaExisteHistoria(1,1,13);">Siguiente</button>
                                                </div>

                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <!-- Incapacidad -->
                                <div class="d-flex flex-wrap tab-pane" id="incapacidades" role="tabpanel" aria-labelledby="incapacidades-tab">
                                    <nav class="N-hitoriaClinicaSubTabs p-0 col-12 col-lg-2 ">
                                        <div class="nav nav-tabs" id="nav-tabIncapcidad" role="tablist">
                                            <a class="col-6 col-lg-12 nav-item nav-link active" id="sub-incapacidad-tab" data-toggle="tab" href="#sub-incapacidad" role="tab" aria-controls="sub-incapacidad" aria-selected="true">Riesgo de trabajo</a>
                                            <a class="col-6 col-lg-12 nav-item nav-link" id="sub-enfermedad-tab" data-toggle="tab" href="#sub-enfermedad" role="tab" aria-controls="sub-agentes" aria-selected="false">Enfermedad General</a>

                                        </div>
                                    </nav>
                                    <div class="C-hitoriaClinicaSubTabs tab-content col-12 col-lg-10 navClinica-overflow" id="nav-tabContent">
                                        <div class="tab-pane show active" id="sub-incapacidad" role="tabpanel" aria-labelledby="sub-incapacidad-tab">
                                            <div class="card p-0 col-12 col-lg-10">
                                                <div class="card-header titulo-tab">
                                                    Riesgo de trabajo
                                                </div>
                                                <div class="card-body">
                                                    <div class="form-group row justify-content-center">
                                                        <div class="col-12 d-flex justify-content-center">
                                                            <button id="IdAgregarRegistroRiesgo" class="btn btn-white align-items-center add-more" type="button" onclick="datos_fields();"><i class="fa fa-plus-circle"></i>Agregar</button>
                                                        </div>
                                                        <div class="contorno_formulario spaceForm col-11">
                                                            <div class="d-flex flex-wrap">
                                                                <div class="col-auto form-group radioBtnHistoria">
                                                                    <input type="radio" id="noRiesgo1" name="tipoRiesgoSino1" value="0" onclick="disableIncapacidades('rt', true, 1, true);" />
                                                                    <label>No</label>
                                                                </div>
                                                                <div class="col-auto form-group radioBtnHistoria">
                                                                    <input type="radio" id="siRiesgo1" name="tipoRiesgoSino1" value="1" onclick="disableIncapacidades('rt', false, 1, false);" />
                                                                    <label>Si</label>
                                                                </div>
                                                            </div>
                                                            <div class="d-flex flex-wrap">
                                                                <div class="col-12 col-md-4 form-group">
                                                                    <label>Diagnóstico:</label>
                                                                    <input id="diagnosticoRiesgo1" maxlength="300" placeholder="Describe diagnóstico" class="col-12 form-control" name="diagnosticoRiesgo[]" value="" onkeyup="this.value = soloLetrasNumerosEspaciosGionesComasAcentos(this.value);" />
                                                                </div>
                                                                <div class="col-12 col-md-3 form-group">
                                                                    <label>IPP/IPT (%):</label>
                                                                    <input id="IppRiesgo1" maxlength="40" placeholder="Describe IPP/IPT (%)" class="col-12 form-control" name="diagnosticoRiesgo[]" value="" onkeyup="this.value = soloNumeros(this.value);" />
                                                                </div>
                                                                <div class="col-12 col-md-4 form-group">
                                                                    <label>Fecha:</label>
                                                                    <div id='dateTimePickerIncapacidad'>
                                                                        <input id="anoRiesgo1" maxlength="10" name="anoRiesgo[]" value="" onkeyup="this.value = soloNumerosDiagonales(this.value);" placeholder="dd/mm/aaaa" class="col-12 form-control"/>
                                                                        <span class='add-on'>
                                                                            <i data-date-icon='fa fa-calendar'></i>
                                                                        </span>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="d-flex flex-wrap">
                                                                <div class="col-12 col-md-4 form-group">
                                                                    <label>Duración:</label>
                                                                    <input id="duracionRiesgo1" maxlength="10" name="duracionRiesgo[]" value="" placeholder="Duración" class="col-12 form-control" />
                                                                </div>
                                                                <div class="col-12 col-md-6 form-group">
                                                                    <label>Descripción de la evolución:</label>
                                                                    <textarea id="descripcionRiesgo1" maxlength="300" name="descripcionRiesgo[]" placeholder="Descripción de la evolución" class="col-12 form-control">       </textarea>
                                                                </div>

                                                            </div>
                                                        </div>
                                                        <div class="col-12 p-0" id="datos_fieldsRiesgo"></div>
                                                    </div>
                                                </div>

                                                <div class="m-auto col-8 d-flex justify-content-around">
                                                    <button type="button" class="spaceForm next-btn btn btn-gray" onclick="next(14)">Anterior</button>
                                                    <button type="button" class="spaceForm next-btn btn btn-red" onclick="next(15); validaExisteHistoria(1,1,15);">Siguiente</button>

                                                </div>


                                            </div>
                                        </div>
                                        <div class="tab-pane" id="sub-enfermedad" role="tabpanel" aria-labelledby="sub-enfermedad-tab">
                                            <div class="card p-0 col-12 col-lg-10">
                                                <div class="card-header titulo-tab">
                                                    Enfermedad General
                                                </div>
                                                <div class="card-body">
                                                    <div class="form-group row justify-content-center">
                                                        <div class="col-12 d-flex justify-content-center ">
                                                            <button id="IdAgregarRegistroEnfermedad" class="btn btn-white align-items-center add-more" type="button" onclick="enfermedad_fields();"><i class="fa fa-plus-circle"></i>Agregar</button>
                                                        </div>
                                                        <div class="contorno_formulario spaceForm col-11">
                                                            <div class="d-flex flex-wrap">
                                                                <div class="col-auto form-group radioBtnHistoria">
                                                                    <input type="radio" id="noEnfermedad1" name="tipoEnfermedadSino1" value="0" onclick="disableIncapacidades('eg', true, 1, true);" />
                                                                    <label>No</label>
                                                                </div>
                                                                <div class="col-auto form-group radioBtnHistoria">
                                                                    <input type="radio" id="siEnfermedad1" name="tipoEnfermedadSino1" value="1" onclick="disableIncapacidades('eg', false, 1, false);" />
                                                                    <label>Si</label>
                                                                </div>
                                                            </div>
                                                            <div class="d-flex flex-wrap">
                                                                <div class="col-12 col-md-4 form-group">
                                                                    <label>Diagnóstico:</label>
                                                                    <input id="diagnosticoEnfermedad1" maxlength="300" placeholder="Describe diagnóstico" class="col-12 form-control" name="diagnosticoEnfermedad[]" value="" onkeyup="this.value = soloLetrasNumerosEspaciosGionesComasAcentos(this.value);" />
                                                                </div>
                                                                <div class="col-12 col-md-3 form-group">
                                                                    <label>Invalidez:</label>
                                                                    <input id="InvalidezEnfermedad1" maxlength="40" placeholder="Describe Invalidez" class="col-12 form-control" name="InvalidezEnfermedad[]" value="" onkeyup="this.value = soloLetrasNumerosEspaciosGionesComasAcentos(this.value);"/>
                                                                </div>
                                                                <div class="col-12 col-md-4 form-group">
                                                                    <label>Fecha:</label>
                                                                    <div id='dateTimePickerIncapacidadMas'>
                                                                        <input id="anoEnfermedad1" maxlength="10" name="anoEnfermedad[]" value="" placeholder="dd/mm/yyyy" class="col-12 form-control"/>
                                                                        <span class='add-on'>
                                                                            <i data-date-icon='fa fa-calendar'></i>
                                                                        </span>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="d-flex flex-wrap">
                                                                <div class="col-12 col-md-4 form-group">
                                                                    <label>Duración:</label>
                                                                    <input id="duracionEnfermedad1" maxlength="10" name="duracionEnfermedad[]" value="" placeholder="Duración" class="col-12 form-control" />
                                                                </div>
                                                                <div class="col-12 col-md-6 form-group">
                                                                    <label>Descripción de la evolución:</label>
                                                                    <textarea id="descripcionEnfermedad1" maxlength="300" name="descripcionEnfermedad[]" placeholder="Descripción de la evolución" class="col-12 form-control"></textarea>
                                                                </div>

                                                            </div>
                                                        </div>
                                                        <div class="col-12 p-0" id="enfermedad_fields"></div>
                                                    </div>
                                                </div>

                                                <div class="m-auto col-8 d-flex justify-content-around">
                                                    <button type="button" class="spaceForm next-btn btn btn-gray" onclick="next(16)">Anterior</button>
                                                    <button type="button" class="spaceForm next-btn btn btn-red" onclick="next(17); validaExisteHistoria(1,1,17);">Siguiente</button>
                                                </div>

                                            </div>

                                        </div>

                                    </div>
                                </div>
                                <!-- Sintomas -->
                                <div class="d-flex flex-wrap tab-pane" id="sintomas" role="tabpanel" aria-labelledby="sintomas-tab">
                                    <nav class="N-hitoriaClinicaSubTabs p-0 col-12 col-lg-2 ">
                                        <div class="nav nav-tabs" id="nav-tab" role="tablist">
                                            <a class="col-6 col-lg-12 nav-item nav-link active" id="sub-sintomas-tab" data-toggle="tab" role="tab" aria-selected="true">Signos y Sintomas</a>
                                        </div>
                                    </nav>
                                    <div class="C-hitoriaClinicaSubTabs tab-content col-12 col-lg-10 navClinica-overflow" id="nav-tabContent">
                                        <div class="tab-pane show active" role="tabpanel" aria-labelledby="sub-historia-laboral-tab">
                                            <div class="card p-0 col-12 col-lg-10">
                                                <div class="card-header titulo-tab">
                                                    Signos y Sintomas
                                                </div>
                                                <div class="card-body">
                                                    <div class="contorno_formulario">
                                                        <div class="form-group d-flex flex-wrap justify-content-around" id="DivSignosSintomasEnfermedad">
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="obligatorios">
                                                    <div></div>
                                                    * Campos obligatorios
                                                </div>
                                                <div class="m-auto col-8 d-flex justify-content-around">
                                                    <button type="button" class="spaceForm next-btn btn btn-gray" onclick="next(18)">Anterior</button>
                                                    <button type="button" class="spaceForm next-btn btn btn-red" onclick="next(19); validaExisteHistoria(1,1,19);">Siguiente</button>
                                                </div>

                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <!-- Fisico -->
                                <div class="d-flex flex-wrap tab-pane" id="fisica" role="tabpanel" aria-labelledby="fisica-tab">
                                    <nav class="N-hitoriaClinicaSubTabs p-0 col-12 col-lg-2 ">
                                        <div class="nav nav-tabs" id="nav-tab" role="tablist">
                                            <a class="col-6 col-lg-12 nav-item nav-link active" id="sub-fisico-tab" data-toggle="tab" role="tab" aria-selected="true">Exploración física</a>


                                        </div>
                                    </nav>
                                    <div class="C-hitoriaClinicaSubTabs tab-content col-12 col-lg-10 navClinica-overflow" id="nav-tabContent">
                                        <div class="tab-pane show active" role="tabpanel" aria-labelledby="sub-historia-laboral-tab">
                                            <div class="card p-0 col-12 col-lg-10">
                                                <div class="card-header titulo-tab">
                                                    Exploración física
                                                </div>
                                                <div class="card-body">
                                                    <div class="contorno_formulario">
                                                        <div class="form-group d-flex flex-wrap justify-content-around">
                                                            <div class="spaceForm col-12 col-md-11 box">
                                                                <div class="col-12 subTitle">
                                                                    <p>Somatometría</p>
                                                                </div>
                                                                <div class="d-flex flex-wrap">
                                                                    <div class="col-12 col-md-3 form-group">
                                                                        <label>Peso:</label>
                                                                        <input id="IdPeso" placeholder="Kgs" maxlength="4" data-mask="000.00" class="form-control campos_importantes" type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" onkeyup="this.value = soloNumerosPuntos(this.value);" onchange="CalcularIMC();" />
                                                                    </div>
                                                                    <div class="col-12 col-md-3 form-group">
                                                                        <label>Talla:</label>
                                                                        <input id="IdTalla" placeholder="Mts" maxlength="4" data-mask="0.00" class="form-control campos_importantes" type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" onkeyup="this.value = soloNumerosPuntos(this.value);" onchange="CalcularIMC();" />
                                                                    </div>
                                                                    <div class="col-12 col-md-3 form-group">
                                                                        <label>IMC:</label>
                                                                        <input id="IdImc" disabled="disabled" maxlength="10" placeholder="IMC" class="form-control campos_importantes" type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" />
                                                                    </div>
                                                                    <div class="col-12 col-md-3 form-group">
                                                                        <label>T.A.:</label>
                                                                        <input id="IdTA" placeholder="/" maxlength="10" class="form-control campos_importantes" type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" />
                                                                    </div>
                                                                    <div class="col-12 col-md-3 form-group">
                                                                        <label>F.C.:</label>
                                                                        <input id="idFC" placeholder="/" maxlength="10" class="form-control campos_importantes" type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" />
                                                                    </div>
                                                                    <div class="col-12 col-md-3 form-group">
                                                                        <label>F.R.:</label>
                                                                        <input id="IdFR" placeholder="F.R." maxlength="10" class="form-control campos_importantes" type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" />
                                                                    </div>
                                                                    <div class="col-12 col-md-3 form-group">
                                                                        <label>Temperatura:</label>
                                                                        <input id="IdTemperatura" placeholder="°C" maxlength="10" class="form-control campos_importantes" type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" />
                                                                    </div>
                                                                    <div class="col-12 col-md-3 form-group">
                                                                        <label>SAO2:</label>
                                                                        <input id="IdSao2" placeholder="%" maxlength="10" class="form-control campos_importantes" type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" />
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="spaceForm col-12 col-md-11 box p-b-form d-flex flex-wrap justify-content-around" id="DivExploracionFisica">
                                                            </div>
                                                            <div class="spaceForm col-12 p-0 col-md-11">
                                                                <div>
                                                                    <div class="p-0 col-12 col-md-6 form-group">
                                                                        <label>Evaluación ishihara:</label>
                                                                        <textarea id="IdEvaluacionIshihara" maxlength="500" class="form-control campos_importantes"></textarea>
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
                                                <div class="m-auto col-8 d-flex justify-content-around">
                                                    <button type="button" class="spaceForm next-btn btn btn-gray" onclick="next(20)">Anterior</button>
                                                    <button type="button" class="spaceForm next-btn btn btn-red" onclick="next(21); validaExisteHistoria(1,1,21);">Siguiente</button>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <!-- Auxiliares Diagnosticos -->
                                <div class="d-flex flex-wrap tab-pane" id="diagnosticos" role="tabpanel" aria-labelledby="diagnosticos-tab">
                                    <nav class="N-hitoriaClinicaSubTabs p-0 col-12 col-lg-2 ">
                                        <div class="nav nav-tabs" id="nav-tab" role="tablist">
                                            <a class="col-6 col-lg-12 nav-item nav-link active" id="sub-diagnosticos-tab" data-toggle="tab" href="#sub-diagnosticos" role="tab" aria-controls="sub-diagnosticos" aria-selected="true">Gabinete</a>
                                            <a class="col-6 col-lg-12 nav-item nav-link" id="sub-laboratorio-tab" data-toggle="tab" href="#sub-laboratorio" role="tab" aria-controls="sub-datos" aria-selected="false">Laboratorio</a>

                                        </div>
                                    </nav>
                                    <div class="C-hitoriaClinicaSubTabs tab-content col-12 col-lg-10 navClinica-overflow" id="nav-tabContent">
                                        <div class="tab-pane show active" id="sub-diagnosticos" role="tabpanel" aria-labelledby="sub-diagnosticos-tab">
                                            <div class="card p-0 col-12 col-lg-10">
                                                <div class="card-header titulo-tab">
                                                    Gabinete
                                                </div>
                                                <div class="card-body">
                                                    <div class="row justify-content-around">
                                                        <div class="col-12 col-lg-5 contorno_formulario">
                                                            <div class="d-flex">
                                                                <div class="col-5 timeline d-flex align-items-center justify-content-center">
                                                                    <div>Radiografía AP de tórax</div>
                                                                    <aside></aside>
                                                                </div>
                                                                <div class="timeline-box col-6 d-flex flex-wrap align-items-center justify-content-center">

                                                                    <div class="d-flex flex-wrap justify-content-around col-12">
                                                                        <div class="p-0 col-auto col-lg-12 col-xl-auto form-group radioBtnHistoria">
                                                                            <input id="IdGabineteRadiografiaNormal" type="radio" name="NameGabineteRadiografia" value="0" />
                                                                            <label>Normal</label>
                                                                        </div>
                                                                        <div class="p-0 col-auto col-lg-12 col-xl-auto form-group radioBtnHistoria">
                                                                            <input id="IdGabineteRadiografiaAnormal" type="radio" name="NameGabineteRadiografia" value="1" />
                                                                            <label>Anormal</label>
                                                                        </div>

                                                                    </div>
                                                                    <div class="col-auto form-group radioBtnHistoria">
                                                                        <input id="IdGabineteRadiografiaNoRealiza" type="radio" name="NameGabineteRadiografia" value="2" />
                                                                        <label>Sin datos</label>
                                                                    </div>
                                                                    <div class="col-12">
                                                                        <label>Hallazgos:</label>
                                                                        <textarea id="IdGabineteRadiografiaHallazgos" maxlength="500" class="col-12 form-control"></textarea>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="d-flex spaceForm">
                                                                <div class="col-5 timeline d-flex align-items-center justify-content-center">
                                                                    <div>Rx AP lateral de Columna Lumbar</div>
                                                                    <aside></aside>
                                                                </div>
                                                                <div class="timeline-box col-6 d-flex flex-wrap align-items-center justify-content-center">
                                                                    <div class="d-flex flex-wrap justify-content-around col-12">
                                                                        <div class="p-0 col-auto col-lg-12 col-xl-auto form-group radioBtnHistoria">
                                                                            <input id="IdGabineteRxAPNormal" type="radio" name="NameGabineteRxAP" value="0" />
                                                                            <label>Normal</label>
                                                                        </div>
                                                                        <div class="p-0 col-auto col-lg-12 col-xl-auto form-group radioBtnHistoria">
                                                                            <input id="IdGabineteRxAPAnormal" type="radio" name="NameGabineteRxAP" value="1" />
                                                                            <label>Anormal</label>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-auto form-group radioBtnHistoria">
                                                                        <input id="IdGabineteRxAPNoRealiza" type="radio" name="NameGabineteRxAP" value="2" />
                                                                        <label>Sin datos</label>
                                                                    </div>
                                                                    <div class="col-12">
                                                                        <label>Hallazgos:</label>
                                                                        <textarea id="IdGabineteRxAPHallazgos" maxlength="500" class="col-12 form-control"></textarea>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="d-flex spaceForm">
                                                                <div class="col-5 timeline d-flex align-items-center justify-content-center">
                                                                    <div>Audiometría</div>

                                                                </div>
                                                                <div class="timeline-box col-6 d-flex flex-wrap align-items-center justify-content-center">

                                                                    <div class="d-flex flex-wrap justify-content-around col-12">
                                                                        <div class="p-0 col-auto col-lg-12 col-xl-auto form-group radioBtnHistoria">
                                                                            <input id="IdGabineteAudiometriaNormal" type="radio" name="NameGabineteAudiometria" value="0" />
                                                                            <label>Normal</label>
                                                                        </div>
                                                                        <div class="p-0 col-auto form-group radioBtnHistoria">
                                                                            <input id="IdGabineteAudiometriaAnormal" type="radio" name="NameGabineteAudiometria" value="1" />
                                                                            <label>Anormal</label>
                                                                        </div>
                                                                    </div>
                                                                    <div class="p-0 col-auto col-lg-12 col-xl-auto form-group radioBtnHistoria">
                                                                        <input id="IdGabineteAudiometriaNoRealiza" type="radio" name="NameGabineteAudiometria" value="2" />
                                                                        <label>Sin datos</label>
                                                                    </div>
                                                                    <div class="col-12">
                                                                        <label>Hallazgos:</label>
                                                                        <textarea id="IdGabineteAudiometriaHallazgos" maxlength="500" class="col-12 form-control"></textarea>
                                                                    </div>

                                                                </div>
                                                            </div>


                                                        </div>
                                                        <div class="col-12 col-lg-5 contorno_formulario">
                                                            <div class="d-flex">
                                                                <div class="col-5 timeline d-flex align-items-center justify-content-center">
                                                                    <div>Espirometría</div>
                                                                    <aside></aside>
                                                                </div>
                                                                <div class="timeline-box col-6 d-flex flex-wrap align-items-center justify-content-center">

                                                                    <div class="d-flex flex-wrap justify-content-around col-12">
                                                                        <div class="p-0 col-auto col-lg-12 col-xl-auto form-group radioBtnHistoria">
                                                                            <input id="IdGabineteEspirometriaNormal" type="radio" name="NameGabineteEspirometria" value="0" />
                                                                            <label>Normal</label>
                                                                        </div>
                                                                        <div class="p-0 col-auto col-lg-12 col-xl-auto form-group radioBtnHistoria">
                                                                            <input id="IdGabineteEspirometriaAnormal" type="radio" name="NameGabineteEspirometria" value="1" />
                                                                            <label>Anormal</label>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-auto form-group radioBtnHistoria">
                                                                        <input id="IdGabineteEspirometriaNoRealiza" type="radio" name="NameGabineteEspirometria" value="2" />
                                                                        <label>Sin datos</label>
                                                                    </div>
                                                                    <div class="col-12">
                                                                        <label>Hallazgos:</label>
                                                                        <textarea id="IdGabineteEspirometriaHallazgos" maxlength="500" class="col-12 form-control"></textarea>
                                                                    </div>

                                                                </div>
                                                            </div>
                                                            <div class="d-flex spaceForm">
                                                                <div class="col-5 timeline d-flex align-items-center justify-content-center">
                                                                    <div>EKG en reposo</div>


                                                                </div>
                                                                <div class="timeline-box col-6 d-flex flex-wrap align-items-center justify-content-center">

                                                                    <div class="d-flex flex-wrap justify-content-around col-12">
                                                                        <div class="p-0 col-auto col-lg-12 col-xl-auto form-group radioBtnHistoria">
                                                                            <input id="IdGabineteEkgNormal" type="radio" name="NameGabineteEkg" value="0" />
                                                                            <label>Normal</label>
                                                                        </div>
                                                                        <div class="p-0 col-auto col-lg-12 col-xl-auto form-group radioBtnHistoria">
                                                                            <input id="IdGabineteEkgAnormal" type="radio" name="NameGabineteEkg" value="1" />
                                                                            <label>Anormal</label>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-auto form-group radioBtnHistoria">
                                                                        <input id="IdGabineteEkgNoRealiza" type="radio" name="NameGabineteEkg" value="2" />
                                                                        <label>Sin datos</label>
                                                                    </div>
                                                                    <div class="col-12">
                                                                        <label>Hallazgos:</label>
                                                                        <textarea id="IdGabineteEkgHallazgos" maxlength="500" class="col-12 form-control"></textarea>
                                                                    </div>

                                                                </div>
                                                            </div>
                                                            <div class="col-md-12 spaceForm" id="idFormGabinete" style="display:block;">
                                                                <form class="p-0 col-11 col-md-10" id="upload" method="post" action="" enctype="multipart/form-data" style="display:block">

                                                                    <div id="drop" class="p-0 d-flex flex-column  align-items-center">
                                                                        <div>
                                                                            <svg width="100" height="100" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 154.9 145.22">
                                                                                <defs>
                                                                                    <style>
                                                                                        .cls {
                                                                                            fill: #9e9b9c;
                                                                                        }
                                                                                    </style>
                                                                                </defs><title>Recurso 1</title><g id="Capa_2" data-name="Capa 2"><g id="Layer_1" data-name="Layer 1"><path class="cls" d="M116.18,38.73H87.13V0H67.78V38.73H38.72L77.45,77.45ZM0,77.45v38.73l77.45,29,77.45-29V77.45L112.66,61.61,101.8,72.46l39.35,14.67-63.7,23.75L13.75,87.13,53.1,72.46,42.25,61.61Z" /></g>
                                                                                </g></svg>
                                                                        </div>
                                                                        <br />
                                                                        <h5>Otros estudios de gabinete complementarios </h5>
                                                                        <a class="d-flex justify-content-center align-items-center col-10 col-md-10">
                                                                            <svg width="35" height="35" xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" viewBox="0 0 52.96 60.43">
                                                                                <defs>
                                                                                    <style>
                                                                                        .cls-1 {
                                                                                            fill: #d99833;
                                                                                        }

                                                                                        .cls-2 {
                                                                                            fill: #e6e6e6;
                                                                                        }

                                                                                        .cls-3 {
                                                                                            fill: #f2f2f2;
                                                                                        }

                                                                                        .cls-4 {
                                                                                            fill: #fff;
                                                                                        }

                                                                                        .cls-5 {
                                                                                            fill: #ffb33c;
                                                                                        }

                                                                                        .cls-6 {
                                                                                            fill: #f2aa39;
                                                                                        }

                                                                                        .cls-7 {
                                                                                            fill-rule: evenodd;
                                                                                            fill: url(#GradientFill_1);
                                                                                        }
                                                                                    </style>
                                                                                    <linearGradient id="GradientFill_1" x1="25.96" y1="18.54" x2="25.96" gradientUnits="userSpaceOnUse">
                                                                                        <stop offset="0" stop-color="#519032" />
                                                                                        <stop offset="1" stop-color="#7fb439" />
                                                                                    </linearGradient>
                                                                                </defs>
                                                                                <title>Recurso 2</title>
                                                                                <g id="Capa_2" data-name="Capa 2">
                                                                                    <g id="Layer_1" data-name="Layer 1">
                                                                                        <path class="cls-1" d="M45.82,27a.72.72,0,0,0-.72-.68H23.28l-6.36-5.93a.71.71,0,0,0-.49-.2h-10a.72.72,0,0,0-.52.23L.19,26.49A.72.72,0,0,0,0,27L1.43,59.74a.72.72,0,0,0,.71.69H46.53a.7.7,0,0,0,.71-.75Z" />
                                                                                        <path class="cls-2" d="M43.86,32,2.26,33.39a.7.7,0,0,0-.69.74L2.38,58.7a.72.72,0,0,0,.74.7L44.72,58a.72.72,0,0,0,.69-.74L44.6,32.69A.73.73,0,0,0,43.86,32Z" />
                                                                                        <path class="cls-3" d="M12.52,20.54h24.6a.71.71,0,0,1,.71.71V62.87a.72.72,0,0,1-.72.72H12.53a.72.72,0,0,1-.72-.72V21.25a.71.71,0,0,1,.71-.71Z" transform="translate(-17.62 66.24) rotate(-89.13)" />
                                                                                        <path class="cls-4" d="M48,30.79l-41.33-5a.71.71,0,0,0-.79.62L2.93,50.81a.71.71,0,0,0,.63.8l41.32,5a.72.72,0,0,0,.8-.63l2.93-24.41A.72.72,0,0,0,48,30.79Z" />
                                                                                        <path class="cls-5" d="M52.79,23.94a.71.71,0,0,0-.54-.25H30.15a.73.73,0,0,0-.49.19l-6.37,5.93H7.86a.72.72,0,0,0-.7.58L1.44,59.57a.76.76,0,0,0,.15.6.74.74,0,0,0,.55.26H46.53a.73.73,0,0,0,.71-.6L53,24.52A.71.71,0,0,0,52.79,23.94Z" />
                                                                                        <path class="cls-6" d="M1.59,60.17a.74.74,0,0,0,.55.26H46.53a.73.73,0,0,0,.71-.6L48.9,49.57l-47.46,10A.76.76,0,0,0,1.59,60.17Z" />
                                                                                        <path class="cls-7" d="M33,12.59l-4.59,4.53c-1.87,1.84-3,1.92-4.89.06l-4.67-4.62c-1.22-1.19-.4-2.22,1-2.22h1.92V1.22A1.24,1.24,0,0,1,23.08,0h5.75a1.23,1.23,0,0,1,1.24,1.22v9.12h2.12C33.82,10.34,34,11.62,33,12.59Z" />
                                                                                    </g>
                                                                                </g></svg>
                                                                            Seleccionar archivo</a>
                                                                        <input type="file" id="upl" name="upl" onchange="cargaPDFGabineteHistoriaClinica(this);" />
                                                                        <div id="archivosGabinetePDF"></div>

                                                                    </div>
                                                                    <%--Campo de primer archivo--%>
                                                                    <div class="upload" id="item1">
                                                                        <div class="uploadItem iconCircle">
                                                                            <span></span>
                                                                        </div>
                                                                        <div class="uploadItem textupload">
                                                                            <h6 class="m-0" id="name1">Nombre del archivo</h6>
                                                                            <p class="m-0" id="peso1">879.30 KB</p>
                                                                        </div>
                                                                        <div class="uploadItem">
                                                                            <button type="button" class="btn" onclick="hiddenItem('item1', 'archivoGabinete1', 1, 'archivosGabineteHidden');">X</button>
                                                                        </div>
                                                                    </div>
                                                                    <%--Campo de segundo archivo--%>
                                                                    <div class="upload" id="item2">
                                                                        <div class="uploadItem iconCircle">
                                                                            <span></span>
                                                                        </div>
                                                                        <div class="uploadItem textupload">
                                                                            <h6 class="m-0" id="name2">Nombre del archivo</h6>
                                                                            <p class="m-0" id="peso2">879.30 KB</p>
                                                                        </div>
                                                                        <div class="uploadItem">
                                                                            <button type="button" class="btn" onclick="hiddenItem('item2', 'archivoGabinete2', 2, 'archivosGabineteHidden');">X</button>
                                                                        </div>
                                                                    </div>
                                                                    <%--Campo de tercer archivo--%>
                                                                    <div class="upload" id="item3">
                                                                        <div class="uploadItem iconCircle">
                                                                            <span></span>
                                                                        </div>
                                                                        <div class="uploadItem textupload">
                                                                            <h6 class="m-0" id="name3">Nombre del archivo</h6>
                                                                            <p class="m-0" id="peso3">879.30 KB</p>
                                                                        </div>
                                                                        <div class="uploadItem">
                                                                            <button type="button" class="btn" onclick="hiddenItem('item3', 'archivoGabinete3', 3, 'archivosGabineteHidden');">X</button>
                                                                        </div>
                                                                    </div>

                                                                    <ul>
                                                                        <!-- The file uploads will be shown here -->
                                                                    </ul>

                                                                </form>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="m-auto col-8 d-flex justify-content-around">
                                                    <button type="button" class="spaceForm next-btn btn btn-gray" onclick="next(22)">Anterior</button>
                                                    <button type="button" class="spaceForm next-btn btn btn-red" onclick="next(23); validaExisteHistoria(1,1,1);">Siguiente</button>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="tab-pane" id="sub-laboratorio" role="tabpanel" aria-labelledby="sub-laboratorio-tab">
                                            <div class="card p-0 col-12 col-lg-10">
                                                <div class="card-header titulo-tab">
                                                    Laboratorio
                                                </div>
                                                <div class="card-body">
                                                    <div class="row justify-content-around">
                                                        <div class="col-12 col-lg-5 contorno_formulario">
                                                            <div class="d-flex">
                                                                <div class="col-5 timeline d-flex align-items-center justify-content-center">
                                                                    <div>Biometría hemática</div>
                                                                    <aside></aside>
                                                                </div>
                                                                <div class="timeline-box col-6 d-flex flex-wrap align-items-center justify-content-center">

                                                                    <div class="d-flex flex-wrap justify-content-around col-12">
                                                                        <div class="p-0 col-auto col-lg-12 col-xl-auto form-group radioBtnHistoria">
                                                                            <input id="IdLaboratorioBiometriaNormal" type="radio" name="NameLaboratorioBiometria" value="0" />
                                                                            <label>Normal</label>
                                                                        </div>
                                                                        <div class="p-0 col-auto col-lg-12 col-xl-auto form-group radioBtnHistoria">
                                                                            <input id="IdLaboratorioBiometriaAnormal" type="radio" name="NameLaboratorioBiometria" value="1" />
                                                                            <label>Anormal</label>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-auto form-group radioBtnHistoria">
                                                                        <input id="IdLaboratorioBiometriaNoRealiza" type="radio" name="NameLaboratorioBiometria" value="2" />
                                                                        <label>Sin datos</label>
                                                                    </div>
                                                                    <div class="col-12">
                                                                        <label>Hallazgos:</label>
                                                                        <textarea id="IdLaboratorioBiometriaHallazgos" maxlength="500" class="col-12 form-control"></textarea>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="d-flex spaceForm">
                                                                <div class="col-5 timeline d-flex align-items-center justify-content-center">
                                                                    <div>Química sanguínea</div>
                                                                    <aside></aside>
                                                                </div>
                                                                <div class="timeline-box col-6 d-flex flex-wrap align-items-center justify-content-center">
                                                                    <div class="d-flex flex-wrap justify-content-around col-12">
                                                                        <div class="p-0 col-auto col-lg-12 col-xl-auto form-group radioBtnHistoria">
                                                                            <input id="IdLaboratorioQuimicaNormal" type="radio" name="NameLaboratorioQuimica" value="0" />
                                                                            <label>Normal</label>
                                                                        </div>
                                                                        <div class="p-0 col-auto col-lg-12 col-xl-auto form-group radioBtnHistoria">
                                                                            <input id="IdLaboratorioQuimicaAnormal" type="radio" name="NameLaboratorioQuimica" value="1" />
                                                                            <label>Anormal</label>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-auto form-group radioBtnHistoria">
                                                                        <input id="IdLaboratorioQuimicaNoRealiza" type="radio" name="NameLaboratorioQuimica" value="2" />
                                                                        <label>Sin datos</label>
                                                                    </div>
                                                                    <div class="col-12">
                                                                        <label>Hallazgos:</label>
                                                                        <textarea id="IdLaboratorioQuimicaHallazgos" maxlength="500" class="col-12 form-control"></textarea>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="d-flex spaceForm">
                                                                <div class="col-5 timeline d-flex align-items-center justify-content-center">
                                                                    <div>
                                                                        Examen general
                                                                            <br />
                                                                        de orina
                                                                    </div>
                                                                </div>
                                                                <div class="timeline-box col-6 d-flex flex-wrap align-items-center justify-content-center">
                                                                    <div class="d-flex flex-wrap justify-content-around col-12">
                                                                        <div class="p-0 col-auto col-lg-12 col-xl-auto form-group radioBtnHistoria">
                                                                            <input id="IdLaboratorioExamenNormal" type="radio" name="NameLaboratorioExamen" value="0" />
                                                                            <label>Normal</label>
                                                                        </div>
                                                                        <div class="p-0 col-auto col-lg-12 col-xl-auto form-group radioBtnHistoria">
                                                                            <input id="IdLaboratorioExamenAnormal" type="radio" name="NameLaboratorioExamen" value="1" />
                                                                            <label>Anormal</label>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-auto form-group radioBtnHistoria">
                                                                        <input id="IdLaboratorioExamenNoRealiza" type="radio" name="NameLaboratorioExamen" value="2" />
                                                                        <label>Sin datos</label>
                                                                    </div>
                                                                    <div class="col-12">
                                                                        <label>Hallazgos:</label>
                                                                        <textarea id="IdLaboratorioExamenHallazgos" maxlength="500" class="col-12 form-control"></textarea>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="col-12 col-lg-5 contorno_formulario">
                                                            <div class="d-flex">
                                                                <div class="col-5 timeline d-flex align-items-center justify-content-center">
                                                                    <div>Antidoping</div>
                                                                </div>
                                                                <div class="timeline-box col-6 d-flex flex-wrap align-items-center justify-content-center">

                                                                    <div class="d-flex flex-wrap justify-content-around col-12">
                                                                        <div class="p-0 col-auto col-lg-12 col-xl-auto form-group radioBtnHistoria">
                                                                            <input id="IdLaboratorioAntidopingNormal" type="radio" name="NameLaboratorioAntidoping" value="0" />
                                                                            <label>Normal</label>
                                                                        </div>
                                                                        <div class="p-0 col-auto col-lg-12 col-xl-auto form-group radioBtnHistoria">
                                                                            <input id="IdLaboratorioAntidopingAnormal" type="radio" name="NameLaboratorioAntidoping" value="1" />
                                                                            <label>Anormal</label>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-auto form-group radioBtnHistoria">
                                                                        <input id="IdLaboratorioAntidopingNoRealiza" type="radio" name="NameLaboratorioAntidoping" value="2" />
                                                                        <label>Sin datos</label>
                                                                    </div>
                                                                    <div class="col-12">
                                                                        <label>Hallazgos:</label>
                                                                        <textarea id="IdLaboratorioAntidopingHallazgos" maxlength="500" class="col-12 form-control"></textarea>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="col-md-12 spaceForm" id="idFormLab" style="display:block;">
                                                                <form class="p-0 col-11 col-md-10" id="upload2" method="post" action="" enctype="multipart/form-data" style="display:block">

                                                                    <div id="drop2" class="p-0 d-flex flex-column  align-items-center">
                                                                        <div>
                                                                            <svg width="100" height="100" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 154.9 145.22">
                                                                                <defs>
                                                                                    <style>
                                                                                        .cls {
                                                                                            fill: #9e9b9c;
                                                                                        }
                                                                                    </style>
                                                                                </defs><title>Recurso 1</title><g id="Capa_2" data-name="Capa 2"><g id="Layer_1" data-name="Layer 1"><path class="cls" d="M116.18,38.73H87.13V0H67.78V38.73H38.72L77.45,77.45ZM0,77.45v38.73l77.45,29,77.45-29V77.45L112.66,61.61,101.8,72.46l39.35,14.67-63.7,23.75L13.75,87.13,53.1,72.46,42.25,61.61Z" /></g>
                                                                                </g></svg>
                                                                        </div>
                                                                        <br />
                                                                        <h5>Otros estudios de laboratorio complementarios </h5>

                                                                        <a class="d-flex justify-content-center align-items-center col-10 col-md-10">
                                                                            <svg width="35" height="35" xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" viewBox="0 0 52.96 60.43">
                                                                                <defs>
                                                                                    <style>
                                                                                        .cls-1 {
                                                                                            fill: #d99833;
                                                                                        }

                                                                                        .cls-2 {
                                                                                            fill: #e6e6e6;
                                                                                        }

                                                                                        .cls-3 {
                                                                                            fill: #f2f2f2;
                                                                                        }

                                                                                        .cls-4 {
                                                                                            fill: #fff;
                                                                                        }

                                                                                        .cls-5 {
                                                                                            fill: #ffb33c;
                                                                                        }

                                                                                        .cls-6 {
                                                                                            fill: #f2aa39;
                                                                                        }

                                                                                        .cls-7 {
                                                                                            fill-rule: evenodd;
                                                                                            fill: url(#GradientFill_1);
                                                                                        }
                                                                                    </style>
                                                                                    <linearGradient id="GradientFill_1" x1="25.96" y1="18.54" x2="25.96" gradientUnits="userSpaceOnUse">
                                                                                        <stop offset="0" stop-color="#519032" />
                                                                                        <stop offset="1" stop-color="#7fb439" />
                                                                                    </linearGradient>
                                                                                </defs><title>Recurso 2</title><g id="Capa_2" data-name="Capa 2"><g id="Layer_1" data-name="Layer 1"><path class="cls-1" d="M45.82,27a.72.72,0,0,0-.72-.68H23.28l-6.36-5.93a.71.71,0,0,0-.49-.2h-10a.72.72,0,0,0-.52.23L.19,26.49A.72.72,0,0,0,0,27L1.43,59.74a.72.72,0,0,0,.71.69H46.53a.7.7,0,0,0,.71-.75Z" /><path class="cls-2" d="M43.86,32,2.26,33.39a.7.7,0,0,0-.69.74L2.38,58.7a.72.72,0,0,0,.74.7L44.72,58a.72.72,0,0,0,.69-.74L44.6,32.69A.73.73,0,0,0,43.86,32Z" /><path class="cls-3" d="M12.52,20.54h24.6a.71.71,0,0,1,.71.71V62.87a.72.72,0,0,1-.72.72H12.53a.72.72,0,0,1-.72-.72V21.25a.71.71,0,0,1,.71-.71Z" transform="translate(-17.62 66.24) rotate(-89.13)" /><path class="cls-4" d="M48,30.79l-41.33-5a.71.71,0,0,0-.79.62L2.93,50.81a.71.71,0,0,0,.63.8l41.32,5a.72.72,0,0,0,.8-.63l2.93-24.41A.72.72,0,0,0,48,30.79Z" /><path class="cls-5" d="M52.79,23.94a.71.71,0,0,0-.54-.25H30.15a.73.73,0,0,0-.49.19l-6.37,5.93H7.86a.72.72,0,0,0-.7.58L1.44,59.57a.76.76,0,0,0,.15.6.74.74,0,0,0,.55.26H46.53a.73.73,0,0,0,.71-.6L53,24.52A.71.71,0,0,0,52.79,23.94Z" /><path class="cls-6" d="M1.59,60.17a.74.74,0,0,0,.55.26H46.53a.73.73,0,0,0,.71-.6L48.9,49.57l-47.46,10A.76.76,0,0,0,1.59,60.17Z" /><path class="cls-7" d="M33,12.59l-4.59,4.53c-1.87,1.84-3,1.92-4.89.06l-4.67-4.62c-1.22-1.19-.4-2.22,1-2.22h1.92V1.22A1.24,1.24,0,0,1,23.08,0h5.75a1.23,1.23,0,0,1,1.24,1.22v9.12h2.12C33.82,10.34,34,11.62,33,12.59Z" /></g>
                                                                                </g></svg>
                                                                            Seleccionar archivo</a>
                                                                        <input type="file" id="uplLaboral" name="uplLaboral" onchange="cargaPDFLaboralClinica(this);" />
                                                                        <div id="archivosLaboralPDF"></div>
                                                                        <%--Campo de primer archivo--%>
                                                                        <div class="upload" id="itemLaboral1">
                                                                            <div class="uploadItem iconCircle">
                                                                                <span></span>
                                                                            </div>
                                                                            <div class="uploadItem textupload">
                                                                                <h6 class="m-0" id="nameLaboral1">Nombre del archivo</h6>
                                                                                <p class="m-0" id="pesoLaboral1">879.30 KB</p>
                                                                            </div>
                                                                            <div class="uploadItem">
                                                                                <button type="button" class="btn" onclick="hiddenItem('itemLaboral1', 'archivoLaboral1', 1, 'archivosLaboratorioHidden');">X</button>
                                                                            </div>
                                                                        </div>
                                                                        <%--Campo de segundo archivo--%>
                                                                        <div class="upload" id="itemLaboral2">
                                                                            <div class="uploadItem iconCircle">
                                                                                <span></span>
                                                                            </div>
                                                                            <div class="uploadItem textupload">
                                                                                <h6 class="m-0" id="nameLaboral2">Nombre del archivo</h6>
                                                                                <p class="m-0" id="peso2Labora2">879.30 KB</p>
                                                                            </div>
                                                                            <div class="uploadItem">
                                                                                <button type="button" class="btn" onclick="hiddenItem('itemLaboral2', 'archivoLaboral2', 2, 'archivosLaboratorioHidden');">X</button>
                                                                            </div>
                                                                        </div>
                                                                        <%--Campo de tercer archivo--%>
                                                                        <div class="upload" id="itemLaboral3">
                                                                            <div class="uploadItem iconCircle">
                                                                                <span></span>
                                                                            </div>
                                                                            <div class="uploadItem textupload">
                                                                                <h6 class="m-0" id="nameLaboral3">Nombre del archivo</h6>
                                                                                <p class="m-0" id="pesoLaboral3">879.30 KB</p>
                                                                            </div>
                                                                            <div class="uploadItem">
                                                                                <button type="button" class="btn" onclick="hiddenItem('itemLaboral3', 'archivoLaboral3', 3, 'archivosLaboratorioHidden');">X</button>
                                                                            </div>
                                                                        </div>
                                                                    </div>

                                                                    <ul>
                                                                        <!-- The file uploads will be shown here -->
                                                                    </ul>

                                                                </form>
                                                            </div>

                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="obligatorios">
                                                    <div></div>
                                                    * Campos obligatorios
                                                </div>
                                                <div class="m-auto col-8 d-flex justify-content-around">
                                                    <button type="button" class="spaceForm next-btn btn btn-gray" onclick="next(24)">Anterior</button>
                                                    <button type="button" class="spaceForm next-btn btn btn-red" onclick="next(25); validaExisteHistoria(1,1,1);">Siguiente</button>
                                                </div>

                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <!-- Diagnóstico -->
                                <div class="d-flex flex-wrap tab-pane" id="conclusiones" role="tabpanel" aria-labelledby="conclusiones-tab">

                                    <nav class="N-hitoriaClinicaSubTabs p-0 col-12 col-lg-2 ">
                                        <div class="nav nav-tabs" id="nav-tab" role="tablist">
                                            <a class="col-6 col-lg-12 nav-item nav-link active" id="sub-resultados-tab" data-toggle="tab" role="tab" aria-selected="true">Diagnóstico</a>
                                        </div>
                                    </nav>
                                    <div class="C-hitoriaClinicaSubTabs tab-content col-12 col-lg-10 navClinica-overflow" id="nav-tabContent">
                                        <div class="tab-pane show active" role="tabpanel" aria-labelledby="sub-historia-laboral-tab">
                                            <div class="card p-0 col-12 col-lg-10">
                                                <div class="card-header titulo-tab">
                                                    Diagnóstico
                                                </div>
                                                <div class="card-body">
                                                    <div class="contorno_formulario">
                                                        <div class="form-group row">

                                                            <div class="col-12 col-md-6 ">
                                                                <div class="col-12 col-sm-12 form-group ">
                                                                    <label>Etiológico:</label>
                                                                    <input id="IdEtiologico" placeholder="Ingresa Etiológico" class="form-control" />
                                                                </div>
                                                            </div>
                                                            <div class="col-12 col-md-6 form-group ">
                                                                <div class="col-12 col-sm-12">
                                                                    <label>Clínico:</label>
                                                                    <select class="form-control campos_importantes" id="ddlResultadoClinico">
                                                                    </select>
                                                                </div>
                                                            </div>
                                                            <div class="col-12 col-md-6 form-group">
                                                                <div class="col-12 col-sm-12">
                                                                    <label>Nosológico:</label>
                                                                    <textarea id="IdNosologico" maxlength="500" placeholder="Ingresa Nosológico" class="form-control "></textarea>
                                                                </div>
                                                            </div>
                                                            <div class="col-12 col-md-6 form-group">
                                                                <div class="col-12 col-sm-12">
                                                                    <label>Otros:</label>
                                                                    <textarea id="IdOtros" maxlength="500" placeholder="Ingresa Otros" class="form-control "></textarea>

                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="obligatorios">
                                                    <div></div>
                                                    * Campos obligatorios
                                                </div>
                                                <div class="m-auto col-8 d-flex justify-content-around">
                                                    <button type="button" class="spaceForm next-btn btn btn-gray" onclick="next(26)">Anterior</button>
                                                    <button type="button" class="spaceForm next-btn btn btn-red" onclick="next(27); validaExisteHistoria(1,1,27);">Siguiente</button>
                                                </div>

                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <!-- Resultados -->
                                <div class="d-flex flex-wrap tab-pane" id="resultados" role="tabpanel" aria-labelledby="resultados-tab">
                                    <nav class="N-hitoriaClinicaSubTabs p-0 col-12 col-lg-2 ">
                                        <div class="nav nav-tabs" id="nav-tab" role="tablist">
                                            <a class="col-6 col-lg-12 nav-item nav-link active" id="sub-resultados-tab" data-toggle="tab" role="tab" aria-selected="true">Resultados</a>
                                        </div>
                                    </nav>
                                    <div class="C-hitoriaClinicaSubTabs tab-content col-12 col-lg-10 navClinica-overflow" id="nav-tabContent">
                                        <div class="tab-pane show active" role="tabpanel" aria-labelledby="sub-historia-laboral-tab">
                                            <div class="card p-0 col-12 col-lg-10">
                                                <div class="card-header titulo-tab">
                                                    Resultados
                                                </div>
                                                <div class="card-body">
                                                    <div class="contorno_formulario">
                                                        <div class="form-group row">
                                                            <div class="col-12 col-md-7 col-lg-6 d-flex flex-wrap">
                                                                <div class="col-12 col-sm-12">
                                                                    <label>Resultados:</label>
                                                                </div>
                                                                <div class="col-auto form-group radioBtnHistoria">
                                                                    <input id="IdTipoResultadoCompatible" type="radio" name="NameTipoResultado" onclick="disableInputText('ddlCriterioNoCompatibilidad', true); limpiaNoResultados();" value="1" />
                                                                    <label class="">Compatible</label>
                                                                </div>
                                                                <div class="col-auto form-group radioBtnHistoria">
                                                                    <input id="IdTipoResultadoNoCompatible" type="radio" name="NameTipoResultado" onclick="disableInputText('ddlCriterioNoCompatibilidad', false);" value="2" />
                                                                    <label>No Compatible</label>
                                                                </div>
                                                                <div class="col-auto form-group radioBtnHistoria">
                                                                    <input id="IdTipoResultadoIncompleto" type="radio" name="NameTipoResultado" onclick="disableInputText('ddlCriterioNoCompatibilidad', true); limpiaNoResultados();" value="3" />
                                                                    <label>Incompleto</label>
                                                                </div>
                                                            </div>
                                                            <div class="col-12 col-md-5 col-lg-6">
                                                                <div class="col-12 col-sm-12">
                                                                    <label>Criterio de no compatibilidad:</label>
                                                                    <select class="form-control campos_importantes" id="ddlCriterioNoCompatibilidad" disabled="disabled">
                                                                    </select>
                                                                </div>
                                                            </div>
                                                            <div class="col-12 col-md-6 spaceForm">
                                                                <div class="col-12 col-sm-12">
                                                                    <label>Grado de salud:</label>
                                                                    <select class="form-control campos_importantes" id="ddlGradoSalud">
                                                                    </select>
                                                                </div>
                                                            </div>
                                                            <div class="col-12 col-md-6 spaceForm">
                                                                <div class="col-12 col-sm-12">
                                                                    <label>Sub-grado de salud:</label>
                                                                    <select class="form-control campos_importantes" id="ddlSubGradoSalud">
                                                                    </select>
                                                                </div>
                                                            </div>
                                                            <div class="col-12 d-flex flex-wrap spaceForm">
                                                                <div class="col-12 col-sm-12 ">
                                                                    <label>Pronóstico para:</label>
                                                                </div>
                                                                <div class="col-12 col-sm-6 form-group">
                                                                    <label>Vida:</label>
                                                                    <input id="IdPronosticoVida" maxlength="100" class="col-12 form-control" type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" placeholder="Ingresa" />
                                                                </div>
                                                                <div class="col-12 col-sm-6 form-group">
                                                                    <div class="col-12">
                                                                        <label>Función:</label>
                                                                        <input id="IdPronosticoFuncion" maxlength="100" class="col-12 form-control" type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" placeholder="Ingresa" />
                                                                    </div>
                                                                </div>
                                                                <div class="col-12 col-sm-6 form-group">
                                                                    <label>Trabajo:</label>
                                                                    <input id="IdPronosticoTrabajo" maxlength="100" class="col-12 form-control" type="text" onkeypress="if (event.keyCode == 13) event.returnValue = false;" placeholder="Ingresa" />
                                                                </div>
                                                            </div>
                                                            <div class="col-md-12">
                                                                <div class="col-12 col-sm-12 col-md-7 ">
                                                                    <label>Comentarios:</label>
                                                                    <textarea id="IdPronosticoComentarios" maxlength="100" class="col-12 col-md-10 form-control"></textarea>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="obligatorios">
                                                    <div></div>
                                                    * Campos obligatorios
                                                </div>
                                                <div class="m-auto col-8 d-flex justify-content-around">
                                                    <button type="button" class="spaceForm next-btn btn btn-gray" onclick="next(28)">Anterior</button>
                                                    <button type="button" class="spaceForm next-btn btn btn-red" onclick="next(29); validaExisteHistoria(1,1,29);">Siguiente</button>
                                                </div>

                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <!-- Entrega -->
                                <div class="d-flex flex-wrap tab-pane" id="entrega" role="tabpanel" aria-labelledby="entrega-tab">
                                    <nav class="N-hitoriaClinicaSubTabs p-0 col-12 col-lg-2 ">
                                        <div class="nav nav-tabs" id="nav-tab" role="tablist">
                                            <a class="col-6 col-lg-12 nav-item nav-link active" role="tab" aria-controls="sub-historia-laboral" aria-selected="true">Recomendaciones</a>
                                        </div>
                                    </nav>
                                    <div class="C-hitoriaClinicaSubTabs tab-content col-12 col-lg-10 navClinica-overflow" id="nav-tabContent">
                                        <div class="tab-pane show active">
                                            <div class="card p-0 col-12 col-lg-10">
                                                <div class="card-header titulo-tab">
                                                    Recomendaciones
                                                </div>
                                                <div class="card-body">
                                                    <div class="row">
                                                        <div class="p-0 col-12">
                                                            <div class="d-flex spaceForm">
                                                                <div class="col-3 p-0 d-flex justify-content-center">
                                                                    <div class="formulario_numero">1</div>
                                                                </div>
                                                                <div class="col-8">
                                                                    <textarea id="IdRecomendacionesUno" maxlength="500" class="form-control col-12"></textarea>
                                                                </div>
                                                            </div>
                                                            <div class="d-flex spaceForm">
                                                                <div class="col-3 p-0 d-flex justify-content-center">
                                                                    <div class="formulario_numero">2</div>
                                                                </div>
                                                                <div class="col-8">
                                                                    <textarea id="IdRecomendacionesDos" maxlength="500" class="form-control col-12"></textarea>
                                                                </div>
                                                            </div>
                                                            <div class="d-flex spaceForm">
                                                                <div class="col-3 p-0 d-flex justify-content-center">
                                                                    <div class="formulario_numero">3</div>
                                                                </div>
                                                                <div class="col-8">
                                                                    <textarea id="IdRecomendacionesTres" maxlength="500" class="form-control col-12"></textarea>
                                                                </div>
                                                            </div>
                                                            <div class="d-flex spaceForm">
                                                                <div class="col-3 p-0 d-flex justify-content-center">
                                                                    <div class="formulario_numero">4</div>
                                                                </div>
                                                                <div class="col-8">
                                                                    <textarea id="IdRecomendacionesCuatro" maxlength="500" class="form-control col-12"></textarea>
                                                                </div>
                                                            </div>
                                                            <div class="d-flex spaceForm">
                                                                <div class="col-3 p-0 d-flex justify-content-center">
                                                                    <div class="formulario_numero">5</div>
                                                                </div>
                                                                <div class="col-8">
                                                                    <textarea id="IdRecomendacionesCinco" maxlength="500" class="form-control col-12"></textarea>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="form-group spaceForm col-12 ">
                                                    <div id="pnlUploadFileHistoria" style="display: block">
                                                        <div class="row justify-content-center">
                                                            <div class="col-md-6">
                                                                <label id="lblUploadFileHistoria">Selecciona un archivo</label>
                                                                <div id="subeImg">
                                                                    <i class="fa fa-upload" aria-hidden="true"></i>
                                                                    <%--Selecciona un archivo--%>
                                                                <input id="fluUploadFileHistoria" type="file" class="form-control campos_importantes" onchange="cargaPdfHistoria(this, 'lblUploadFileHistoria');" />
                                                                    <div id="archivoHistoriaClinicaPDF"></div>
                                                                    <%--Campo de primer archivo--%>
                                                                    <div class="upload" id="itemFileHistorial1">
                                                                        <div class="uploadItem iconCircle">
                                                                            <span></span>
                                                                        </div>
                                                                        <div class="uploadItem textupload">
                                                                            <h6 class="m-0" id="nameFileHistorial1">Nombre del archivo</h6>
                                                                            <p class="m-0" id="pesoFileHistorial1">879.30 KB</p>
                                                                        </div>
                                                                        <div class="uploadItem">
                                                                            <button type="button" class="btn" onclick="hiddenHcPDf('itemFileHistorial1', 'archivoHC1', 1, 'archivoHistoriaPdfHidden');">X</button>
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
                                                <div class="m-auto col-8 d-flex justify-content-around">
                                                    <button type="button" class="spaceForm next-btn btn btn-gray" onclick="next(30)">Anterior</button>
                                                    <button type="button" id="btnGuardar" class="spaceForm next-btn btn btn-red" onclick="validaExisteHistoria(1,2,'G');">Guardar</button>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <!-- Guias -->
                                <div class="d-flex flex-wrap tab-pane" id="guias" role="tabpanel" aria-labelledby="guias-tab">
                                    <nav class="N-hitoriaClinicaSubTabs p-0 col-12 col-lg-2 ">
                                        <div class="nav nav-tabs" id="nav-tab" role="tablist">
                                            <a class="col-6 col-lg-12 nav-item nav-link active" id="sub-guias-tab" data-toggle="tab" role="tab" aria-selected="true">Guías Médicas</a>
                                        </div>
                                    </nav>
                                    <div class="C-hitoriaClinicaSubTabs tab-content col-12 col-lg-10 navClinica-overflow" id="nav-tabContent">
                                        <div class="tab-pane show active" role="tabpanel" aria-controls="sub-historia-laboral">
                                            <div class="card p-0 col-12 col-lg-10">
                                                <div class="card-header titulo-tab">
                                                    Guías Médicas
                                                </div>
                                                <div class="card-body">
                                                    <div class="row">
                                                        <div class="p-0 col-12">
                                                            <div class="spaceForm contorno row justify-content-md-around">
                                                                <a target="_blank" href="ConsultaMedica/guiaExploracionSistemaMusculoEsqueletico.pdf" class="d-flex align-items-center justify-content-center col-12 col-md-2">Guía de Exploración de Sistema Músculo -     Esquelético     </a>
                                                                <a target="_blank" href="ConsultaMedica/ExamenClinicoRiesgoLumbar.pdf" class="d-flex align-items-center justify-content-center col-12 col-md-2">Guía Exploración Física Columna</a>
                                                                <a target="_blank" href="ConsultaMedica/guiaAnamnesisAparatosSistemas.pdf" class="d-flex align-items-center justify-content-center col-12 col-md-2">Guía Anamnesis y Exploración</a>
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
                    </div>
                    <!-- Subtabs -->
                </div>
            </div>
        </div>
    </div>
    <div class="container-fluid" style="display: none" id="IdGridHistoria">
        <div class="col-md-12 no-padding">
            <div class="tabla-01">
                <div id="ocultaTabla" style="display: block">
                    <table id="tablaHistoria" style="width: 100%">
                        <thead>
                            <tr>
                                <th>Estatus</th>
                                <th>Tipo</th>
                                <th>Resultado</th>
                                <th>Fecha</th>
                                <th>Médico</th>
                                <th></th>
                            </tr>
                        </thead>
                    </table>
                </div>
            </div>
        </div>
    </div>
    <div id="IdImageHistoria" class="cargaUsuario" style="display: none">
        <img src="AppTema/images/image-colaborador-acciones.png" width="500" height="375" alt="" />
    </div>

</asp:Content>

