<%@ Page Title="" Language="C#" MasterPageFile="~/MasterADH.Master" AutoEventWireup="true" CodeBehind="WfPersonalEmpresa.aspx.cs" Inherits="ADHAdmin.WfPersonalEmpresa" Culture="es-MX" UICulture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            cargarFuncionesPersonalEmpresa();
        });
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="hfPersonalEmpresas" runat="server" Value="0" />
    <input type="hidden" id="idEmpresaAnterior" value="0" />
    <input type="hidden" id="idCentroDeTrabajoAnterior" value="0" />
    <input type="hidden" id="estatusAnterior" value="0" />
    <input type="hidden" id="idEmpleado" value="0" />

    <input type="hidden" id="HidEmpresa" value=" " />
    <input type="hidden" id="HidSubEmpresa" value=" " />
    <input type="hidden" id="HtipoEmpleado" value=" " />
    <input type="hidden" id="HidSubEmpresaBorrado" value=" " />

    <div class="col-md-12">
        <h2 class="tituloPrincipal" id="tituloModulo">Carga individual</h2>
    </div>

    <div class="col-md-12 c-ext mb-5">
        <!-- panelBuasqueda -->
        <div id="pnlBusqueda" class="panel-width" style="display: block">
            <div class="col-12 p-0 d-flex flex-wrap">
                <div class="spaceForm minHeight71 col-md-4 col-xs-12" id="empresa">
                   <label id="lblEmpresaAlta">*Empresa:</label>
                    <br />
                    <select id="ddlEmpresa" class="campos_importantes" onchange="cargaIndividualOnChange.empresa();">
                        <option value="0">Seleccione</option>
                    </select>
                </div>
                <div class="spaceForm minHeight71 col-md-4 col-xs-12" id="div-subEmpresa">
                    <label id="lblSubEmpresaAlta">Sub-empresa::</label>
                    <br />
                    <select id="ddlSubEmpresa" onchange="cargaIndividualOnChange.subempresa();">
                        <option value="0">Seleccione</option>
                    </select>
                </div>
                <div class="spaceForm minHeight71 col-md-4 col-xs-12" id="CentroDeTrabajo">
                    *Centro de trabajo:
                    <br />
                    <select id="ddlCentroDeTrabajo" class="campos_importantes" onchange="cargaIndividualOnChange.centroDeTrabajo();">
                        <option value="0">Seleccione</option>
                    </select>
                </div>
            </div>

            <div id="pnlFiltrosAdicionales" style="display: none">
                <div class="d-flex flex-wrap">
                    <div class="spaceForm minHeight71 col-md-4 col-xs-12" id="BusquedaColaborador" style="display: none">
                        No. del trabajador o nombre:
                        <input type="text" id="txtBuscarColaborador" class="" maxlength="50" />
                    </div>
                    <div class="spaceForm minHeight71 col-md-4 col-xs-12" id="filtroSegmento" style="display: none">
                        Segmento:
                        <br />
                        <select id="ddlFiltroSegmento">
                            <option value="0">Seleccione</option>
                        </select>
                    </div>
                    <div class="spaceForm minHeight71 col-md-4 col-xs-12" id="filtroArea" style="display: none">
                        Área:
                        <br />
                        <select id="ddlFiltroArea">
                            <option value="0">Seleccione</option>
                        </select>
                    </div>
                    <div class="spaceForm minHeight71 col-md-4 col-xs-12" id="filtroPuesto" style="display: none">
                        Puesto:
                        <br />
                        <select id="ddlFiltroPuesto">
                            <option value="0">Seleccione</option>
                        </select>
                    </div>
                    <div class="spaceForm  col-md-1 col-xs-12" id="botonBusqueda" style="display: none">
                        <input class="btn btn-red backgroundMain m-t-14 border-radius-1" type="button" onclick="validaModuloOperacionPersonalUsuario();" value="Buscar" />
                    </div>
                </div>
            </div>
        </div>

        <!-- panelAlta -->
        <div id="pnlAlta" class="panel-width" style="display: none">
            <hr />
            <asp:HiddenField ID="modulo" runat="server" Value="0" />
            <div class="d-flex flex-wrap">
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12" id="NoEmpleado">
                    *Número del trabajador:
                    <br />
                    <input type="text" id="txtNumeroTrabajador" class="campos_importantes" maxlength="10" onblur="validarNoColaborador();" onkeyup="this.value =soloLetrasNumerosEspacioacentos(this.value);" onkeypress="if (event.keyCode == 13) event.returnValue = false;" />
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12" id="ApellidoPaterno">
                    *Apellido paterno:
                     <br />
                    <input type="text" id="txtApellidoPaterno" class="campos_importantes" maxlength="50" onkeyup="this.value = soloLetrasAcetosEspacios(this.value);" onkeypress="if (event.keyCode == 13) event.returnValue = false;" />
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12" id="ApellidoMaterno">
                    *Apellido materno:
                    <br />
                    <input type="text" id="txtApellidoMaterno" class="campos_importantes" maxlength="50" onkeyup="this.value = soloLetrasAcetosEspacios(this.value);" onkeypress="if (event.keyCode == 13) event.returnValue = false;" />
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-lg-3 col-12" id="Nombres">
                    *Nombre(s):
                    <br />
                    <input type="text" id="txtNombres" class="campos_importantes" maxlength="70" onkeyup="this.value = soloLetrasAcetosEspacios(this.value);" onkeypress="if (event.keyCode == 13) event.returnValue = false;" />
                </div>
            </div>
            <div class="spaceForm div-tit" id="tituloSeccionInformacion">Información del trabajador</div>
            <div class="col-12 p-0 d-flex flex-wrap">
                <div class="spaceForm minHeight71 col-md-3 col-xs-12" id="TipoGenero">
                    *Género:
                    <br />
                    <select id="ddlTipoGenero" class="campos_importantes">
                        <option value="0">Seleccione</option>
                        <option value="1">Masculino</option>
                        <option value="2">Femenino</option>
                    </select>
                </div>
                <div class="spaceForm minHeight71 col-md-4 col-lg-2 col-xs-12" id="FechaNacimiento">
                    *Fecha de nacimiento:
                    <br />
                    <div class="input-append" id='dateTimePickerFechaNacimiento'>
                        <input id="txtFechaNacimiento" maxlength="10" class="form-control campos_importantes" placeholder="dd/mm/aaaa" onkeyup="formatoFecha(this.id)" onblur="validaFechaNacimiento();" />
                        <span class='add-on'>
                            <i data-date-icon='fa fa-calendar'></i>
                        </span>
                    </div>
                </div>
                <div class="spaceForm minHeight71 col-md-1 col-xs-12" id="Edad">
                    Edad: 
                    <br />
                    <input type="text" id="txtEdad" class="" maxlength="3" disabled="disabled" onkeypress="if (event.keyCode == 13) event.returnValue = false;" />
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-xs-12" id="EstadoCivil">
                    Estado civil:
                        <br />
                    <select id="ddlCatEstadoCivil" class="">
                        <option value="0">Seleccione</option>
                    </select>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-xs-12" id="Escolaridad">
                    Nivel de estudios:
                    <br />
                    <select id="ddlEscolaridad" class="">
                        <option value="0">Seleccione</option>
                    </select>
                </div>
            </div>
            <div class="spaceForm div-tit">Datos laborales</div>
            <div class="col-12 p-0 d-flex flex-wrap">
                <div class="spaceForm minHeight71 col-md-3 col-xs-12" id="Segmento">
                    *Segmento:
                    <br />
                    <input type="hidden" id="ddlIdenSegmento" value="0" />
                    <select id="ddlSegmento" class="campos_importantes">
                        <option value="0">Seleccione</option>
                    </select>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-xs-12" id="Puesto">
                    *Puesto:
                    <br />
                    <input type="hidden" id="ddlIdenPuesto" value="0" />
                    <select id="ddlPuesto" class="campos_importantes">
                        <option value="0">Seleccione</option>
                    </select>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-xs-12" id="Area">
                    Área:
                    <br />
                    <input type="hidden" id="ddlIdenArea" value="0" />
                    <select id="ddlArea" class="campos_importantes">
                        <option value="0">Seleccione</option>
                    </select>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-xs-12" id="TipoNivelPuesto">
                    *Tipo de puesto:
                    <br />
                    <select id="ddlNom035TipoPuesto" class="campos_importantes">
                        <option value="0">Seleccione</option>
                    </select>
                </div>
            </div>
            <div class="d-flex flex-wrap">
                <div class="spaceForm minHeight71 col-md-3 col-xs-12" id="TipoContratacion">
                    *Tipo de contratación:
                    <br />
                    <select id="ddlNom035TipoContratacion" class="campos_importantes">
                        <option value="0">Seleccione</option>
                    </select>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-xs-12" id="TipoPersonal">
                    *Tipo de personal:
                    <br />
                    <select id="ddlNom035TipoPersonal" class="campos_importantes">
                        <option value="0">Seleccione</option>
                    </select>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-xs-12" id="TiempoPuestoActual">
                    *Tiempo en el puesto actual:
                    <br />
                    <select id="ddlNom035TiempoPuestoActual" class="campos_importantes">
                        <option value="0">Seleccione</option>
                    </select>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-xs-12" id="TiempoExperienciaLaboral">
                    *Tiempo de experiencia laboral:
                    <br />
                    <select id="ddlNom035ExperienciaLaboral" class="campos_importantes">
                        <option value="0">Seleccione</option>
                    </select>
                </div>
            </div>
            <div class="d-flex flex-wrap">
                <div class="spaceForm minHeight71 col-md-3 col-xs-12" id="TipoJornada">
                    *Tipo de jornada de trabajo:
                    <br />
                    <select id="ddlNom035TipoJornadaTrabajo" class="campos_importantes">
                        <option value="0">Seleccione</option>
                    </select>
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-xs-12" id="RotacionTurnos">
                    *Realiza rotación de turnos:
                    <br />
                    <input type="radio" id="radioNom035RotacionTurnos1" value="1" />SI
                    <input type="radio" id="radioNom035RotacionTurnos2" value="2" />NO
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-xs-12" id="EMail">
                    Correo:  
                    <br />
                    <input type="text" id="txtEMail" class="" maxlength="100" onblur="validaEstructuraCorreo('txtEMail');" onkeyup="this.value=soloLetrasNumerosArrobaGuines(this.value);" />
                </div>
                <div class="spaceForm minHeight71 col-md-3 col-xs-12" id="pnlEstatus" style="display: block;">
                    Estatus:
                    <br />
                    <select id="DdlEstatus" class="">
                        <option value="" disabled="disabled">Seleccione</option>
                        <option value="1">Activo</option>
                        <option value="0">Inactivo</option>
                    </select>
                </div>
            </div>
            <div class="d-flex flex-wrap">
                <div class="spaceForm minHeight71 col-md-3 col-xs-12 text-center">
                    <h6 class="m-0  mainColor btn-link">
                        <label class="p-3" id="lblMasInformacion" onclick="muestraMasInformacion('lblMasInformacion', 'divMasInformacion');">+ Ampliar información</label></h6>
                </div>
            </div>
            <!-- panelComplementar -->
            <div id="divMasInformacion" style="display: none">
                <div class="spaceForm  div-tit">Datos complementarios</div>
                <div class="col-12 p-0 d-flex flex-wrap">
                    <div class="spaceForm minHeight71  col-md-3 col-xs-12" id="f">
                        Fecha alta empresa:
                    <br />
                        <div class="input-append" id='dateTimePickerAltaEmpresa'>
                            <input id="txtFechaAltaEmpresa" maxlength="10" class="form-control" onkeyup="this.value = soloNumerosDiagonales(this.value);" placeholder="dd/mm/aaaa" disabled="disabled" readonly="true" />
                            <span class='add-on'>
                                <i data-date-icon='fa fa-calendar' data-time-icon='fa fa-clock-o in-clock'></i>
                            </span>
                        </div>
                        <br />
                    </div>
                </div>
                <div class="d-flex flex-wrap">
                    <div class="spaceForm minHeight71 col-md-3 col-xs-12" id="TipoEmpleado">
                        Tipo de trabajador:
                    <br />
                        <select id="ddlTipoEmpleado" class="">
                            <option value="">Seleccione</option>
                            <option value="0">Externo</option>
                            <option value="1">Interno</option>
                            <option value="2">Candidato</option>
                        </select>
                    </div>
                    <div class="spaceForm minHeight71 col-md-3 col-xs-12" id="LugarNacimiento">
                        Lugar de nacimiento:
                    <br />
                        <input type="text" id="txtLugarNacimiento" class="" onkeyup="this.value = soloLetrasNumerosEspaciosGionesComasAcentos(this.value);" onkeypress="if (event.keyCode == 13) event.returnValue = false;" />
                    </div>
                    <div class="spaceForm minHeight71 col-md-3 col-xs-12" id="Nacionalidad">
                        Nacionalidad:
                    <br />
                        <select id="ddlNacionalidad" class="">
                            <option value="0">Seleccione</option>
                        </select>
                    </div>
                    <div class="spaceForm minHeight71 col-md-3 col-xs-12" id="Curp">
                        CURP:
                    <br />
                        <input type="text" id="txtCurp" class="" maxlength="18" onblur="validaCURP('txtCurp')" onkeyup="this.value = soloLetrasNumeros(this.value); this.value = cambiaMayusculas(this.value);" onkeypress="if (event.keyCode == 13) event.returnValue = false;" />
                    </div>
                </div>
                <div class="d-flex flex-wrap">
                    <div class="spaceForm minHeight71 col-md-3 col-xs-12" id="Rfc">
                        RFC:
                    <br />
                        <input type="text" id="txtRfc" class="" maxlength="13" onblur="validaRFCFisica('txtRfc');" onkeyup="this.value = cambiaMayusculas(this.value);" onkeypress="if (event.keyCode == 13) event.returnValue = false;" />
                    </div>
                    <div class="spaceForm minHeight71 col-md-3 col-xs-12" id="TelefonoParticular">
                        Teléfono particular:
                     <br />
                        <input type="text" id="txtTelefonoParticular" class="" maxlength="10" onkeyup="this.value = soloNumerosGuionMedio(this.value);" />
                    </div>
                    <div class="spaceForm minHeight71 col-md-3 col-xs-12" id="TelefonoOficina">
                        Teléfono oficina: 
                     <br />
                        <input type="text" id="txtTelefonoOficina" class="" maxlength="10" onkeyup="this.value = soloNumerosGuionMedio(this.value);" />
                    </div>
                    <div class="spaceForm minHeight71  col-md-3  col-xs-12" id="ExtensionOficina">
                        Extensión oficina:
                    <br />
                        <input type="text" id="txtExtensionOficina" class="" maxlength="8" onkeyup="this.value = soloNumeros(this.value);" />
                    </div>
                </div>
                <div class="d-flex flex-wrap">
                    <div class="spaceForm minHeight71 col-md-3 col-xs-12" id="Religion">
                        Religión:
                   <br />
                        <select id="ddlReligion" class="">
                            <option value="0">Seleccione</option>
                        </select>
                    </div>
                    <div class="spaceForm minHeight71 col-md-3 col-xs-12" id="CedulaProfesional">
                        Cédula profesional:
                    <br />
                        <input type="text" id="txtCedulaProfesional" class="" maxlength="20" />
                    </div>
                    <div class="spaceForm minHeight71  col-md-3 col-xs-12" id="Celular">
                        Celular: 
                    <br />
                        <input type="text" id="txtCelular" class="" maxlength="10" onkeyup="this.value =soloNumeros(this.value);" />
                    </div>
                </div>
                <hr />
                <div class="d-flex flex-wrap">
                    <div class="spaceForm minHeight71 col-md-3 col-xs-12" id="Calle">
                        Calle:
                    <br />
                        <input type="text" id="txtCalle" class="" maxlength="50" onkeyup="this.value =  soloLetrasNumerosPuntoAcentos(this.value);" onkeypress="if (event.keyCode == 13) event.returnValue = false;" />
                    </div>
                    <div class="spaceForm minHeight71 col-md-3 col-xs-12" id="Numero">
                        Número:
                    <br />
                        <input type="text" id="txtNumero" class="" maxlength="50" onkeyup="this.value = soloLetrasNumerosPuntoAcentos(this.value);" onkeypress="if (event.keyCode == 13) event.returnValue = false;" />
                    </div>
                    <div class="spaceForm minHeight71 col-md-3 col-xs-12" id="CodigoPostal">
                        C.P:
                    <br />
                        <input type="text" id="txtCodigoPostal" name="txtCodigoPostal" class="" maxlength="5" onkeyup="this.value = soloNumeros(this.value);" onblur="llenaColonias(this.value,'colonia',this.id);" onkeypress="if (event.keyCode == 13) event.returnValue = false; fn_limpiaCamposCP(this);" onchange="fn_limpiaCamposCP(this);" />
                    </div>
                    <div class="spaceForm minHeight71 col-md-3  col-xs-12" id="ddlColonia">
                        Colonia:
                    <br />
                        <select id="colonia" class="" onchange="obtenerDireccionPersonalEmpresa();">
                            <option value="0">Seleccione</option>
                        </select>
                    </div>
                </div>
                <div class="d-flex flex-wrap">
                    <div class=" spaceForm minHeight71 col-md-3 col-xs-12" id="delegacion">
                        Alcaldía o municipio:
                    <br />
                        <label id="lblDelegacion"></label>
                    </div>
                    <div class=" spaceForm minHeight71 col-md-3 col-xs-12" id="Ciudad">
                        Ciudad:
                     <br />
                        <label id="lblCiudad"></label>
                    </div>
                    <div class=" spaceForm minHeight71 col-md-3 col-xs-12" id="Estado">
                        Estado:
                     <br />
                        <label id="lblEstado"></label>
                    </div>
                    <div class=" spaceForm minHeight71 col-md-3 col-xs-12" id="Pais">
                        País:
                     <br />
                        <label id="lblPais"></label>
                        <br />
                    </div>
                </div>

                <div class="d-flex flex-wrap">
                    <div class="spaceForm col-md-3 mt-2 divAdjuntarDescargarDoc">
                        <div class="text-center mb-2">
                            <div class="adjuntarDescargarDoc">
                                <img src="AppTema/images/clip.svg" />
                                <button type="button" class="btn btn-red m-2" onclick="controlarCargaDeArchivos(1);">Fotografía</button>
                                <input id="btnImagen" type="file" class=" btn btn-secondary" style="display: none;" />
                                <label id="lblImagen" />
                            </div>
                        </div>
                    </div>
                    <div class="spaceForm col-md-3 col-xs-12 text-center">
                        <img id="ImgEmpleado" />
                    </div>
                </div>
                <%--                <div class="spaceForm col-md-3" id="#divImagenEmpresa">
                    <div class="text-center mb-2">
                        <div id="subeImgContenedor">
                            <img src="AppTema/images/clip.svg" />
                            <img id="imgEmpresaModificacion" />
                            <input id="fluImagenModificacion" type="file" class=" btn btn-secondary" onchange="mostrarImagen(this,'ImgEmpleado')" />
                            <span>Fotografía</span>
                        </div>
                    </div>
                </div>
                <div class="col-md-3 col-xs-12 text-center">
                    <img id="ImgEmpleado" />
                </div>--%>


                <%--<div class="col-12 p-0 d-flex flex-wrap">
               
              </div>
             <div class="col-12 p-0 d-flex flex-wrap">
                  <div class="spaceForm col-md-3  col-xs-12" id="TipoSaludmedica">
                        Área de salud cubierta:
                        <br />
                        <select id="ddlTipoSaludmedica" class="campos_importantes" onchange="obtenerCatDivision(this.value, 'ddlTipodivision');">
                            <option value="0">Seleccione</option>
                        </select>
                  </div>
                  <div class="spaceForm col-md-3  col-xs-12" id="Tipodivision">
                        División:
                        <br />
                        <select id="ddlTipodivision" class="campos_importantes" onchange="obtenerCatTerritorio(this.value, 'ddlTipoterritorio');">
                            <option value="0">Seleccione</option>
                        </select>
                    </div>
                    <div class="spaceForm col-md-3  col-xs-12" id="Tipoterritorio">
                        Territorio:
                        <br />
                        <select id="ddlTipoterritorio" class="campos_importantes" onchange="obtenerCatEstatalBinomio(this.value, 'ddlTipoestatal');">
                            <option value="0">Seleccione</option>
                        </select>
                </div>
                <div class="spaceForm col-md-3 col-xs-12" id="Tipoestatal">
                    Estatal:
                    <br />
                    <select id="ddlTipoestatal" class="campos_importantes" onchange="obtenerCatRegionPlanta(this.value, 'ddlTiporegion');">
                        <option value="0">Seleccione</option>
                    </select>
                </div>
             </div>
             <div class="col-12 p-0 d-flex flex-wrap">
               
             <div class="spaceForm col-md-3 col-xs-12" id="Tiporegion">
                Región / Planta:
                    <br />
                <select id="ddlTiporegion" class="campos_importantes" onchange="funcionGetLugardeTrabajo(this.value, 'ddlLugarTrabajo');">
                    <option value="0">Seleccione</option>
                </select>
                </div>
                <div class="spaceForm col-md-3  col-xs-12" id="TipoUdenegocio">
                    Unidad de negocio:
                    <br />
                    <select id="ddlTipoUdenegocio" class="campos_importantes">
                        <option value="0">Seleccione</option>
                    </select>
                </div>

                 <div class="spaceForm col-md-3 col-xs-12" id="Fotografia">
                    <div id="subeImg">
                        <i class="fa fa-upload" aria-hidden="true"></i>
                        Fotografía:
                         <br />
                        <input id="fluImagen" type="file" onchange="mostrarImagen(this,'ImgEmpleado')" />
                    </div>

                </div>
                <br />
                <div class="col-md-2 col-xs-12 text-center">
                    <img id="ImgEmpleado" />
                    <br />
                </div>
            </div>--%>
            </div>
            <!-- panelComplementar -->


        </div>

        <!-- pnltableConsulta -->
        <div id="pnltableConsulta" style="display: none;">
            <div class="d-flex flex-wrap">
            </div>

            <div class="row">
                <div class="tabla-01">
                    <div id="ocultaTabla" style="display: none">

                        <table id="tablaPersonalEmpleados" style="width: 100%">
                            <thead>
                                <tr>
                                    <th>No. del trabajador</th>
                                    <th>Empresa</th>
                                    <th>Nombre del trabajador</th>
                                    <th>Segmento</th>
                                    <th>Área</th>
                                    <th>Puesto</th>
                                    <th></th>
                                </tr>
                            </thead>
                        </table>

                    </div>
                </div>
            </div>
            <!-- consulta-txt-col -->
            <div id="consulta-txt-col">
                <!-- panelConsulta -->
                <div id="pnlConsulta" class="panel-width" style="display: none">
                    <div class="col-12 p-0 d-flex flex-wrap">
                        <div class="spaceForm col-md-4 col-xs-12">
                            <samp>Empresa:</samp>

                            <label id="lblEmpresa"></label>
                        </div>
                        <div class="spaceForm col-md-4 col-xs-12" id="lblDiv-subEmpresa">
                            <samp>Sub-empresa:</samp>

                            <label id="lblSubEmpresa"></label>
                        </div>
                        <div class="spaceForm col-md-4 col-xs-12">
                            <samp>Centro de trabajo:</samp>

                            <label id="lblCentroDeTrabajo"></label>
                        </div>
                    </div>
                    <hr />
                    <div class="d-flex flex-wrap">
                        <div class="spaceForm col-md-3 col-xs-12">
                            <samp>Número del trabajador:</samp>

                            <label id="lblNumeroTrabajador"></label>
                        </div>
                        <div class="spaceForm col-md-3 col-xs-12">
                            <samp>Apellido paterno:</samp>

                            <label id="lblApellidoPaterno"></label>
                        </div>
                        <div class="spaceForm col-md-3 col-xs-12">
                            <samp>Apellido materno:</samp>

                            <label id="lblApellidoMaterno"></label>
                        </div>
                        <div class="spaceForm col-md-3 col-xs-12">
                            <samp>Nombre(s):</samp>

                            <label id="lblNombres"></label>
                        </div>
                    </div>
                    <div class="spaceForm div-tit" id="tituloSeccionInformacionConsulta">Información del trabajador</div>
                    <div class="col-12 p-0 d-flex flex-wrap">
                        <div class="spaceForm col-md-3 col-xs-12">
                            <samp>Género:</samp>

                            <label id="lblTipoGenero"></label>
                        </div>
                        <div class="spaceForm col-md-4 col-lg-2 col-xs-12">
                            <samp>Fecha de nacimiento:</samp>

                            <label id="lblFechaNacimiento"></label>
                        </div>
                        <div class="spaceForm col-md-1 col-xs-12">
                            <samp>Edad:</samp>

                            <label id="lblEdad"></label>
                        </div>
                        <div class="spaceForm col-md-3 col-xs-12">
                            <samp>Estado civil:</samp>

                            <label id="lblCatEstadoCivil"></label>
                        </div>
                        <div class="spaceForm col-md-3 col-xs-12">
                            <samp>Nivel de estudios:</samp>

                            <label id="lblEscolaridad"></label>
                        </div>
                    </div>
                    <div class="spaceForm  div-tit">Datos laborales</div>
                    <div class="col-12 p-0 d-flex flex-wrap">
                        <div class="spaceForm col-md-3 col-xs-12">
                            <samp>Segmento:</samp>

                            <label id="lblSegmento"></label>
                        </div>
                        <div class="spaceForm col-md-3 col-xs-12">
                            <samp>Puesto:</samp>

                            <label id="lblPuesto"></label>
                        </div>
                        <div class="spaceForm  col-md-3 col-xs-12">
                            <samp>Área:</samp>

                            <label id="lblArea"></label>
                        </div>
                        <div class="spaceForm col-md-3 col-xs-12">
                            <samp>Tipo de puesto:</samp>

                            <label id="lblNom035TipoPuesto"></label>
                        </div>
                    </div>
                    <div class="d-flex flex-wrap">
                        <div class="spaceForm col-md-3 col-xs-12">
                            <samp>Tipo de contratación:</samp>

                            <label id="lblNom035TipoContratacion"></label>
                        </div>
                        <div class="spaceForm col-md-3 col-xs-12">
                            <samp>Tipo de personal:</samp>

                            <label id="lblNom035TipoPersonal"></label>
                        </div>
                        <div class="spaceForm col-md-3 col-xs-12">
                            <samp>Tiempo en el puesto actual:</samp>

                            <label id="lblNom035TiempoPuestoActual"></label>
                        </div>
                        <div class="spaceForm col-md-3 col-xs-12">
                            <samp>Tiempo de experiencia laboral:</samp>

                            <label id="lblNom035ExperienciaLaboral"></label>
                        </div>
                    </div>
                    <div class="d-flex flex-wrap">
                        <div class="spaceForm col-md-3 col-xs-12">
                            <samp>Tipo de jornada de trabajo:</samp>

                            <label id="lblNom035TipoJornadaTrabajo"></label>
                        </div>
                        <div class="spaceForm col-md-3 col-xs-12">
                            <samp>Realiza rotación de turnos:</samp>

                            <label id="lblNom035RotacionTurnos"></label>
                        </div>
                        <div class="spaceForm  col-md-3 col-xs-12">
                            <samp>Correo:</samp>

                            <label id="lblEMail"></label>
                        </div>
                        <div class="spaceForm col-md-3 col-xs-12">
                            <samp>Estatus:</samp>

                            <label id="lblEstatus"></label>
                        </div>
                    </div>
                    <div class="d-flex flex-wrap">
                        <div class="spaceForm col-md-3 col-xs-12 text-center">
                            <h6 class="m-0  mainColor btn-link">
                                <label id="lblMasInformacionConsulta" onclick="muestraMasInformacion('lblMasInformacionConsulta', 'divMasInformacionConsulta');">+ Ampliar información</label></h6>
                        </div>
                    </div>
                    <!-- panelComplementarConsulta -->
                    <div id="divMasInformacionConsulta" style="display: none">
                        <div class="spaceForm  div-tit">Datos complementarios</div>
                        <div class="col-12 p-0 d-flex flex-wrap">
                            <div class="spaceForm  col-md-3 col-xs-12">
                                <samp>Fecha alta empresa:</samp>

                                <label id="lblFechaAltaEmpresa"></label>
                            </div>
                        </div>
                        <div class="d-flex flex-wrap">
                            <div class="spaceForm col-md-3 col-xs-12">
                                <samp>Tipo de trabajador:</samp>

                                <label id="lblTipoEmpleado"></label>
                            </div>
                            <div class="spaceForm col-md-3 col-xs-12">
                                <samp>Lugar de nacimiento:</samp>

                                <label id="lblLugarNacimiento"></label>
                            </div>
                            <div class="spaceForm col-md-3 col-xs-12">
                                <samp>Nacionalidad:</samp>

                                <label id="lblNacionalidad"></label>
                            </div>
                            <div class="spaceForm col-md-3 col-xs-12">
                                <samp>CURP:</samp>

                                <label id="lblCurp"></label>
                            </div>
                        </div>
                        <div class="d-flex flex-wrap">
                            <div class="spaceForm col-md-3 col-xs-12">
                                <samp>RFC:</samp>

                                <label id="lblRfc"></label>
                            </div>
                            <div class="spaceForm col-md-3 col-xs-12">
                                <samp>Teléfono particular:</samp>

                                <label id="lblTelefonoParticular"></label>
                            </div>
                            <div class="spaceForm col-md-3 col-xs-12">
                                <samp>Teléfono oficina:</samp>

                                <label id="lblTelefonoOficina"></label>
                            </div>
                            <div class="spaceForm  col-md-3  col-xs-12">
                                <samp>Extensión oficina:</samp>

                                <label id="lblExtensionOficina"></label>
                            </div>
                        </div>
                        <div class="d-flex flex-wrap">
                            <div class="spaceForm col-md-3 col-xs-12">
                                <samp>Religión:</samp>

                                <label id="lblReligion"></label>
                            </div>
                            <div class="spaceForm col-md-3 col-xs-12">
                                <samp>Cédula profesional:</samp>

                                <label id="lblCedulaProfesional"></label>
                            </div>
                            <div class="spaceForm  col-md-3 col-xs-12">
                                <samp>Celular:</samp>

                                <label id="lblCelular"></label>
                            </div>
                        </div>
                        <hr />
                        <div class="d-flex flex-wrap">
                            <div class="spaceForm col-md-3 col-xs-12">
                                <samp>Calle:</samp>

                                <label id="lblCalle"></label>
                            </div>
                            <div class="spaceForm col-md-3 col-xs-12">
                                <samp>Número:</samp>

                                <label id="lblNumero"></label>
                            </div>
                            <div class="spaceForm col-md-3 col-xs-12">
                                <samp>C.P:</samp>

                                <label id="lblCodigoPostal"></label>
                            </div>
                            <div class="spaceForm col-md-3  col-xs-12">
                                <samp>Colonia:</samp>

                                <label id="lblColonia"></label>
                            </div>
                        </div>
                        <div class="d-flex flex-wrap">
                            <div class=" spaceForm col-md-3 col-xs-12">
                                <samp>Alcaldía o municipio:</samp>

                                <label id="lblDelegacionConsulta"></label>
                            </div>
                            <div class=" spaceForm col-md-3 col-xs-12">
                                <samp>Ciudad:</samp>

                                <label id="lblCiudadConsulta"></label>
                            </div>
                            <div class=" spaceForm col-md-3 col-xs-12">
                                <samp>Estado:</samp>

                                <label id="lblEstadoConsulta"></label>
                            </div>
                            <div class=" spaceForm col-md-3 col-xs-12">
                                <samp>País:</samp>

                                <label id="lblPaisConsulta"></label>
                            </div>
                        </div>
                        <div class="d-flex flex-wrap">
                            <div class="col-md-12 text-center spaceForm">
                                <div class=" d-flex justify-content-center flex-wrap img-con">
                                    <img id="ImgEmpleadoConsulta" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <!-- panelConsulta -->
            </div>
            <!-- consulta-txt-col -->
        </div>


    </div>

    <%--Muestra texto de campos obligatorios--%>
    <div id="camposObligatorios" class="spaceForm col-md-12 col-xs-12" style="display: none">
        <div class="campos-obligatorios">
            <div></div>
            * Campos obligatorios 
        </div>
    </div>
    <div id="botonOtraConsulta" style="display: none">
        <div class="d-flex">
            <div class="col-md-12 text-center">
                <div class="col-md-12 text-center btn-th pb-4 mb-4">
                    <button type="button" id="btnOtraConsulta" onclick="otraConsultaEmpleados();" class="btn btn-orange">
                        Realizar otra consulta</button>
                </div>
            </div>
        </div>
    </div>
    <div id="botonesGuardar" style="display: none">


        <div class="row btn-fin">
            <div class="col-md-12 col-xs-12">
            </div>
            <div class="col-md-12 text-center mb-5">
                <div class="centrado">
                    <button type="button" id="btnCancelar" onclick="limpiarFiltrosBusqueda();limpiarFormularioPersonalEmpresa();" class="btn-fin mb-3">
                        Cancelar</button>
                    <button type="button" id="btnGuardar" onclick="agregarPersonalEmpresa();" class="btn-fin mb-3">
                        Guardar</button>
                </div>
            </div>
        </div>
    </div>
    <div id="botonesModificacion" style="display: none">
        <div class="row btn-fin">
            <div class="col-md-12 text-center">
                <div class="centrado mb-5">
                    <button type="button" id="btnCancelarModificacion" onclick="revertirFiltrosCancelaModif();cancelarModificacionEmpleado();" class="btn-fin">
                        Cancelar</button>
                    <button type="button" id="btnGuardarModificacion" onclick="modificacionPersonal();" class="btn-fin">
                        Guardar</button>
                </div>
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
                                <button type="button" id="accept" class="btn btn-red backgroundMain" onclick="ocultaMensaje();">Aceptar</button>
                            </div>
                            <div class="col-md-12 col-xs-12">
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <!--CONFIRMAR MENSAJE ELIMINAR REGISTRO-->
    <div id="mensajeBorrarEmpleado" style="display: none">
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
                                <span>¿Estás seguro que deseas eliminar este trabajador?</span>
                            </p>
                            <div class="modal-img">
                                <img id="imgNotificacionSeguro" src="AppTema/images/icon-cargando80.png" />
                            </div>
                        </div>

                        <div class="modal-footer no-padding">
                            <div class="col-md-12 text-center centrado">
                                <button type="button" class="btn btn-default" onclick="cancelarBorrarEmpleado();">Cancelar</button>
                                <button type="button" class="btn btn-red  w-106 ml-5" onclick="borrarEmplepadoLogica();">Sí, seguro</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <!--REGISTRO ELEIMINADO SATISFACTORIAMENTE-->
    <div id="mensajeAccion" style="display: none">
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
                                <span id="lblTexto">El registro ha sido eliminado satisfactoriamente.</span>
                            </p>
                            <div class="modal-img">
                                <img id="imgNotificacion" src="AppTema/images/icon-ok80.png" />
                            </div>
                        </div>
                        <div class="modal-footer no-padding">
                            <div class="col-md-12 text-center btn-th">
                                <button type="button" class="btn btn-red backgroundMain" onclick="consultarPersonaBajas(); aceptarBorrarEmpleado(); ">Aceptar</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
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
                            <div class="col-md-12 text-center centro">
                                <button type="button" class="btn btn-gray m-r-20" onclick="cancelarModificacionUsuarioPersonal();">Cancelar</button>
                                <button type="button" class="btn btn-red w-106 ml-5" onclick="modificarPersonalEmpresa();">Sí, seguro</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

</asp:Content>
