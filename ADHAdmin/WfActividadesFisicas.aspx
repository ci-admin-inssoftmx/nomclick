<%@ Page Title="" Language="C#" MasterPageFile="~/MasterADH.Master" AutoEventWireup="true" CodeBehind="WfActividadesFisicas.aspx.cs" Inherits="ADHAdmin.WfActividadesFisicas" %>

<%@ Register Src="WfBusquedaSocio.ascx" TagName="WfBusquedaSocio" TagPrefix="uc1" %>
<%@ Register Src="~/WfBusquedaSocio.ascx" TagPrefix="uc2" TagName="WfBusquedaSocio" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script type="text/javascript">
        $(document).ready(function () {
            cargarActividadesPrecargadas();
            inizializaTablaActividades();

        });
    </script>

    <!--CAMPOS PARA OPTENER LOS VALORES DE LOS MODULOS  -->
    <asp:HiddenField runat="server" ID="modulo" Value="0" />

    <div id="pnlUplodadImageActividad2" style="display: none">
        <div class="proteccion"></div>
        <div class="alert_general alert_actividades">
            <div class="contenido-ventana">
                <div class="" role="document">
                    <div class="modal-content">
                        <div class="modal-header">
                            <div class="c-ext">
                                <div class="modal-fisico">
                                    <div class="col-md-12">
                                        <p>Seleccione una imagen precargada: </p>
                                    </div>
                                    <span class="d-flex flex-wrap col-12 justify-content-around" id="modal_item"></span>
                                </div>
                            </div>
                        </div>
                        <div class=" c-ext">
                            <div class="img-up row">
                                <div class="col-md-8">
                                    <input type="text" id="bytes_img" class="campos_importantes" readonly="true" placeholder="Imagen seleccionada" />
                                </div>
                                <div class="col-md-4">
                                    <div id="subeImg">
                                        <i class="fa fa-upload" aria-hidden="true"></i>
                                        Imagen 
                                         <br />
                                        <br />
                                        <input id="fluImagen" type="file" onchange="mostrarImagenActiviades(this,idImgActividad)" />
                                        <br />
                                    </div>

                                </div>
                                <div class="col-md-2 col-xs-12 text-center">
                                    <input type="hidden" id="idImgActividad" value="" />
                                </div>
                            </div>
                            <br />
                        </div>

                        <div class="centrado">
                            <button type="button" class="btn btn-success" id="btnCancelarModal" onclick="btnCancelarImg()">Cancelar</button>
                            <button type="button" id="btnAceptarModal" class="btn btn-primary aceptar" onclick="btnAceptarImg()">Aceptar</button>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>


    <!--PANTALLA INICIAL ACTIVIDAD INDIVIDUAL O GRUPAL-->

    <div id="pnlPaginaInicial" style="display: block">
        <div class="col-md-12">
            <h2>Actividades Físicas</h2>
        </div>
        <div class="fisico c-ext">
            <div class="fisico-container row">
                <div class="fisico-container-item col-md-4">
                    <a href="#" onclick="btnMuestraTipoActividad('2')" >
                    <div  class="persona" ></div></a>
                    <p>Actividad personal</p>
                </div>
                <div class="fisico-container-item grupal col-md-4">
                    <a href="#" onclick="btnMuestraTipoActividad('1')" >
                    <div class="grupales"></div></a>
                    <p>Actividades grupales</p>
                </div>
            </div>
        </div>
    </div>



    <div id="pnlActividadesDeportivas2" style="display: none">
        <div class="container-fluid">
            <div class="col-md-12">
                <h2>Actividades Físicas</h2>
            </div>
               <div class="c-ext">
             <div class="col-12">
                        <div class="form-group row">
                            <div class="col-md-5 col-sm-12">
                                *Nombre de la actividad:
                        <input type="text" placeholder="Nombre de la actividad" class="form-control campos_importantes" maxlength="60" id="nombreActividad" />
                        <br />
                        *Descripción:
                        <textarea placeholder="Ingrese la descripción" class="form-control campos_importantes" onkeypress="Count(this,800)"  maxlength="60"  onchange="Count(this,800)" onkeyup="Count(this,800)" id="descActividad"></textarea>
                    <br />
                            </div>
                            <div class="col-md-6 col-sm-12">
                              *Agregar una imagen a la actividad:
                              <div class="col-md-12 d-flex flex-wrap no-padding">
                                  <div class="col-12 col-sm-7 p-0">
                                    <input type="text" id="txtDescImage2" class="form-control campos_importantes" readonly="true" placeholder="Imagen seleccionada" />
                                  </div>
                                  <div class=" m-t-20 m-t-sm-0 col-12 col-sm-4 d-flex justify-content-center justify-content-sm-start">
                                     <button type="button" onclick="btnShowModalActivities()" class="btn btn-primary">Seleccionar imagen</button>
                                 </div>
                              </div>
                              
                                   
                            </div>
                            
                              <div id="radioButtonList" style="display: none">
                            <input type="radio" value="1" class="estatusActividad" onchange="selectEstatus(this.value)" />
                            Activo                        
                        <input type="radio" value="0" class="estatusActividad" onchange="selectEstatus(this.value)" />
                            Inactivo
                        <br />
                       </div></div>
             </div>

                   
                    </div>
                <div class="row">
             <div class="col-md-12 col-xs-12">
                        <br />
                        <div class="campos-obligatorios">
                            <div></div>
                            * Campos obligatorios
                        </div>
                </div>

            <div class="col-md-12 text-center">
    
            <div class="centrado" id="buttonAltaActividad" style="display: none">
                
                <button type="button" id="btnCancelar" class="btn-fin" onclick="btnCancelarAlta()">Cancelar</button>
                <button type="button" id="btnGuardar" class="btn-fin guardar" onclick="btnGuardarAlta()">Guardar</button>
            </div>
            <div class="centrado" id="buttonModificar" style="display: none">
                <button type="button" id="btnCancelar" class="btn-fin" onclick="btnCancelarMod()">Cancelar</button>
                <button type="button" id="btnGuardar" class="btn-fin guardar" onclick="btnGuardarMod()">Guardar</button>
            </div></div></div>
        </div></div>
    </div>



    <!--Tabla de las actividades-->
    <div class="col-md-12 no-padding" id="table_acciones" style="display: none">
        <div class="col-md-12">
            <h2>Actividades Físicas</h2>
        </div>
        <div class="fisico c-ext">
            <div class="tabla-01">
                <div>
                    <table style="width: 100%" id="tablePlanActividadesFisicas">
                        <thead>
                            <tr>
                                <th>Nombre</th>
                                <th>Actividades</th>
                                <th>Tipo de actividad</th>
                                <th>Estatus</th>
                                <th></th>
                            </tr>
                        </thead>
                    </table>
                </div>
            </div>
        </div>
        <div class="centrado">
            <button type="button" onclick="otraConsultaTabla()">Realizar otra consulta</button>
        </div>
    </div>

    <!--CONFIRMAR MENSAJE ELIMINAR REGISTRO-->
    <div id="borrarCancelarActividad" style="display: none">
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
                                <span>¿Está seguro que desea eliminar este registro?</span>
                            </p>
                            <div class="modal-img">
                                <img id="imgNotificacionSeguroEliminar" src="AppTema/images/icon-cargando80.png" />
                            </div>
                        </div>

                        <div class="modal-footer btn-fin no-padding">
                            <div class="col-md-12 text-center btn-th">
                                <button type="button" class="btn btn-default" onclick="cancelarBorrarActividadFisica();">Cancelar</button>
                                <button type="button" class="btn btn-red" onclick="borrarActividadFisicaAceptar();">Sí, seguro</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>


    <div id="modificarCancelarActividad" style="display: none">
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
                                <img id="imgNotificacionSeguro" src="AppTema/images/icon-cargando80.png" />
                            </div>
                        </div>

                        <div class="modal-footer btn-fin no-padding">
                            <div class="col-md-12 text-center btn-th">
                                <button type="button" class="btn btn-default" onclick="cancelarBorrarActividadFisica();">Cancelar</button>
                                <button type="button" class="btn btn-red" onclick="btnAceptarModificacionActividad();">Sí, seguro</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!--Registro agregado satisfactoriamente-->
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
                        <div class="modal-footer btn-fin no-padding">
                            <div class="col-md-12 text-center btn-th">
                                <button type="button" id="aceptar" class="btn btn-default" onclick="aceptarBorrarActividad(); ">Aceptar</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>


    <div id="pnlConsultaActividad" style="display: none">
        <div class="c-ext">
            <div class="row">
                <div class="col-md-8 fisico-consulta">
                    <img src="#" id="imgConsulataActividad" />
                    <div class="col-md-6">
                        <div>
                            <span>Actividad</span>
                            <span id="nombreConsultaActividad"></span>
                        </div>
                        <div>
                            <span>Tipo de actividad</span>
                            <span id="nombreConsultaTipoActvidad"></span>
                        </div>
                        <div>
                            <span>Estatus de la actividad</span>
                            <span id="ConsultaEstatus"></span>
                        </div>
                    </div>
                </div>
                <div class="col-md-4 consulta">
                    <span>Descripción de la actividad</span>
                    <span id="descConsultaActividad"></span>
                </div>
            </div>
        </div>
        <div class="centrado">
            <button type="button" onclick="otraConsultaTablaActividad()">Realizar otra consulta</button>
        </div>
    </div>

    <div id="mensajeRegistradoMod" style="display: none">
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
                                <span id="lblTextoMod">Registro modificado satisfactoriamente</span>
                            </p>
                            <div class="modal-img">
                                <img id="imgNotificacionMod" src="AppTema/images/icon-ok80.png" />
                            </div>
                        </div>
                        <div class="modal-footer btn-fin no-padding">
                            <div class="col-md-12 text-center btn-th">
                                <button type="button" id="aceptarMod" class="btn btn-default" onclick="aceptarResgistradoModActividad(); ">Aceptar</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>




    <script type="text/javascript">
        function Count(text, long) {
            var maxlength = new Number(long);
            if (text.value.length > maxlength) {
                text.value = text.value.substring(0, maxlength);
            }
        }

    </script>

</asp:Content>
