<%@ Page Language="C#" AutoEventWireup="true"  MasterPageFile="~/MasterADH.Master" CodeBehind="WfLicenciamiento.aspx.cs" Inherits="ADHAdmin.WfLicenciamiento"  Culture="es-MX" UICulture="es-MX" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
      <script type="text/javascript">
        $(document).ready(function () {
            fn_iniciaFuncionesModuloLicenciamiento();
        });
    </script>

<asp:HiddenField ID="modulo" runat="server"></asp:HiddenField>
    <div class="col-md-12">

        <h2 class="tituloPrincipal" id="tituloModulo">Licenciamiento</h2>
    </div>

        <div class="col-md-12 c-ext">
             <div class="d-flex flex-wrap">

                 <div class="spaceForm minHeight71 col-md-3 col-lg-2 col-12">
                     <label id="lblEmpresaFiltro"> Empresa: </label>
                     <br />
                    <select id="ddlEmpresa"  onchange="licenciamientoOnChange.empresa();">
                        <option value="0">Seleccione</option>
                    </select>
                 </div>
                  <br/><br/>
                

             </div>
               <%-- Inicio tabla licencias Sub-Empresa --%>
                     <div id="panelLicenciamietoTablaSubempresas"  style="display: none">
                            <div class="d-flex flex-wrap" style="width:100%">
                                <div class="row" style="width: 100%">
                                    <div class="tabla-01  tabla-grupos mt-4">                            
                                        <table id="tablaLicenciamientoSubEmpresas" style="width: 100%">
                                            <thead>
                                                <tr>
                                                    <th>Empresa/Sub-empresa</th>
                                                    <th>Cantidad de licencias</th>
                                                    <th>Bajo demanda</th>
                                                    <th>Estatus</th>
                                                    <th></th>
                                                </tr>
                                            </thead>
                                        </table>                             
                                    </div>
                                </div>
                            </div>
                     </div>  
             <%-- Fin tabla licencias Sub-Empresa --%>

             <%-- Inicio tabla licencias Sub-Empresa --%>
                     <div id="panelLicenciamietoTablaSindicato"  style="display: none">
                            <div class="d-flex flex-wrap" style="width:100%">
                                <div class="row" style="width: 100%">
                                    <div class="tabla-01  tabla-grupos mt-4">                            
                                        <table id="tablaLicenciamientoEmpresasSindicato" style="width: 100%">
                                            <thead>
                                                <tr>
                                                    <th>Empresas corporativas</th>
                                                    <th>Sub-empresas</th>
                                                    <th>Cantidad de licencias</th>
                                                    <th>Bajo demanda</th>
                                                    <th>Estatus</th>
                                                    <th></th>
                                                </tr>
                                            </thead>
                                        </table>                             
                                    </div>
                                </div>
                            </div>
                     </div>  
             <%-- Fin tabla licencias Sub-Empresa --%>


             <%-- Inicio tabla licencias Sub-Empresa --%>
                     <div id="panelLicenciamietoTablaCentroTrabajo"  style="display: none">
                        
                            <div class="d-flex flex-wrap" style="width:100%">
                                <div class="row" style="width: 100%">
                                    <div class="tabla-01  tabla-grupos mt-4">                            
                                        <table id="tablaLicenciamientoCentroTrabajo" style="width: 100%">
                                            <thead>
                                                <tr>
                                                    <th>Centro de trabajo</th>
                                                    <th>Licencias usadas</th>
                                                    <th>Estatus de licenciamiento</th>
                                                </tr>
                                            </thead>
                                        </table>                             
                                    </div>
                                </div>
                            </div>
                       
                     </div>  
             <%-- Fin tabla licencias Sub-Empresa --%>
        </div>

</asp:Content>
