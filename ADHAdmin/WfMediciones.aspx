<%@ Page Title="" Language="C#" MasterPageFile="~/MasterADH.Master" AutoEventWireup="true" CodeBehind="WfMediciones.aspx.cs" Inherits="ADHAdmin.AppTema.js.WfMediciones" %>

<%@ Register Src="~/WfBusquedaSocio.ascx" TagPrefix="uc1" TagName="WfBusquedaSocio" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
    <script type="text/javascript">
        
        $(document).ready(function () {
            iniciaTablaMediciones();
            muestraModulosMediciones();
            cargarDdlCatFlexibilidaMediciones();
        });
    </script>
    <input type="hidden" id="txtSexoHidden" />
    <input type="hidden" id="txtEdadHidden" />
    <div class="d-flex flex-wrap col-12 align-items-center">
        <div class="col-md-12 text-center text-md-center text-lg-left col-lg-4 col-xl-5">
            <h3>Mediciones</h3>
            <asp:HiddenField runat="server" ID="modulo" Value="0" />
        </div>
        <div class="col-md-12 col-lg-8 col-xl-7 p-0">
            <uc1:WfBusquedaSocio ID="WfBusquedaSocio1" runat="server" />
        </div>
    </div>
    <div class="container-fluid" id="pnlAlta" style="display: none">
        <div class="card">
            <div class="card-header titulo-tab">
                Antropometría
            </div>
            <div class="card-body">
                <div class="row">
                    <div class="d-flex flex-wrap col-12 col-lg-8 form-group">
                        <div class="col-12 col-md-3 form-group">
                            <label>*Estatura:</label>
                            <input class="form-control campos_importantes" type="text" placeholder="Metros" id="txtEstatura" maxlength="4" onkeyup="this.value = soloNumerosPuntos(this.value);"
                                onkeyup="calculateIMC(this.value,document.getElementById('txtPeso').value)" data-mask="0.00" autocomplete="off" />
                        </div>
                        <div class="col-12 col-md-3 form-group">
                            <label>*Peso:</label>
                            <input class="form-control campos_importantes decimal" type="text" placeholder="Kilogramos" id="txtPeso" maxlength="5"
                                onkeyup="calculateIMC(document.getElementById('txtEstatura').value,this.value);formatoDecimal(this.id) this.value = soloNumerosPuntos(this.value);" autocomplete="off" />
                        </div>
                        <div class="col-12 col-md-3">
                            <label>*IMC:</label>
                            <input class="form-control campos_importantes" type="text" placeholder="Peso / Estatura²" id="txtIMC" autocomplete="off" readonly="readonly" />
                        </div>
                        <div class="col-12 col-md-3">
                            <label class="tool2 m-t-14">
                            </label>
                            <input type="text" id="estadoPesoColaborador" class="form-control text-center" readonly="" disabled="disabled" />
                        </div>
                    </div>
                    <div class="d-flex flex-wrap col-12 justify-content-around col-md-10 m-md-auto m-lg-0 col-lg-4">
                        <div class="col-12 col-md-3 col-lg-6">
                            <label class="tool2">
                                *Cintura:
                            <samp class="tool2text text-justify">
                                Se mide a la altura equidistante entre el borde inferior de la última costilla y
                                el punto más alto de la pelvis, a nivel de la cresta ilíaca anterior.</samp>
                            </label>
                            <input class="form-control campos_importantes" type="text" placeholder="Centímetros" id="txtCintura"
                                onkeyup="this.value = soloNumerosPuntos(this.value); calcularReferenciaCintura(this.value, document.getElementById('txtSexoHidden').value);" autocomplete="off" maxlength="4" data-mask="000.0" />
                        </div>
                        <div class="col-12 col-md-3 col-lg-6">
                            <label class="tool2 m-t-14">
                            </label>
                            <input type="text" id="riesgoCintura" class="form-control text-center" readonly="" disabled="disabled" />
                            <input type="hidden" id="idCatReferenciCintura" />
                        </div>
                    </div>
                </div>
                <div class="d-flex flex-wrap justify-content-around">
                    <div class="spaceForm box d-flex flex-wrap col-12 col-md-6 align-items-end">
                        <div class="col-12 subTitle tool2">
                            Sentadillas
                            <samp class="tool2text text-justify">
                                De pie con las piernas separadas a la anchura
                                de los hombros, espalda recta, cabeza erguida
                                y con los brazos extendidos al frente, realiza
                                sentadillas a 90º sin que tus rodillas
                                sobrepasen las puntas de tus pies.
                            </samp>
                        </div>
                        <div class="col-6 col-lg-4 text-center">
                            <label class="tool2">
                                *FC en reposo <br /> P0:
                            
                            <samp class="tool2text text-justify">Sentado, antes de iniciar con las sentadillas, coloca tus dedos índice y medio en la parte lateral del cuello. Cuenta los latidos en 15 s y regístralos.</samp>
                            </label>
                            <input class="form-control campos_importantes" name="canBeClean" type="text" placeholder="Latidos/15 s"
                                
                                onkeyup="calculateIndiceRuffier(this.value,txtFCP1TerminarEsfuerzo.value,txtFCP2Minuto.value); this.value = soloNumeros(this.value); calculateValorICFGeneral(txtValorICFAbdominales.value,txtValorICFLagartijas.value,txtValorICFFlexibilidad.value,txtValorICF.value);"
                                id="txtFCP0ReposoSentadillas" maxlength="2" />
                            <div class="spaceForm col-md-12 p-0 text-center form-group">
                                <label>I.Ruffier</label>
                                <input class="form-control " name="canBeClean" type="text" id="txtIRuffier" readonly="readonly" />
                            </div>
                        </div>
                        <div class="col-6 col-lg-4 text-center">
                            <label class="tool2">
                                *FC al terminar esfuerzo <br /> P1:
                            <samp class="tool2text text-justify">Inmediatamente al terminar el esfuerzo, coloca tus dedos índice y medio en la parte lateral del cuello. Cuenta los latidos en 15 s y regístralos.</samp>
                            </label>
                            <input class="form-control campos_importantes" name="canBeClean" type="text" placeholder="Latidos/15 s"
                                
                                onkeyup="calculateIndiceRuffier(txtFCP0ReposoSentadillas.value,this.value,txtFCP2Minuto.value) this.value = soloNumeros(this.value); calculateValorICFGeneral(txtValorICFAbdominales.value,txtValorICFLagartijas.value,txtValorICFFlexibilidad.value,txtValorICF.value);"
                                id="txtFCP1TerminarEsfuerzo" maxlength="2" />
                            <div class="spaceForm col-md-12 p-0 text-center form-group">
                                <label>Valor ICF</label>
                                <input class="form-control " name="canBeClean" type="text" id="txtValorICF" readonly="readonly" />
                            </div>
                        </div>
                        <div class="col-6 col-lg-4 text-center">
                            <label class="tool2">
                                *FC al minuto de esfuerzo  P2:
                                    <samp class="tool2text text-justify">Sentado, después de 1 minuto de reposo, coloca tus dedos índice y medio en la parte lateral del cuello. Cuenta los latidos en 15 s y regístralos.</samp>
                            </label>
                            <input class="form-control  campos_importantes" name="canBeClean" type="text" placeholder="mg/dL"
                                
                                onkeyup="calculateIndiceRuffier(txtFCP0ReposoSentadillas.value,txtFCP1TerminarEsfuerzo.value,this.value) this.value = soloNumeros(this.value); calculateValorICFGeneral(txtValorICFAbdominales.value,txtValorICFLagartijas.value,txtValorICFFlexibilidad.value,txtValorICF.value);"
                                id="txtFCP2Minuto" maxlength="2" />
                            <div class="spaceForm col-md-12 p-0 text-center form-group">
                                <label>DX Prueba</label>
                                <input class="form-control " name="canBeClean" type="text" id="txtDxPrueba" readonly="readonly" />
                                <input type="hidden" name="canBeClean" id="txtIdClasificacionRuffier" />
                            </div>
                        </div>
                    </div>
                    <div class="spaceForm box col-12 col-md-5">
                        <div class="col-12 subTitle tool2">
                                Lagartijas
                            <samp class="tool2text text-justify" id="instruccionesLagartijas">
                            </samp>
                          
                        </div>
                        <input type="hidden" id="txtClasificacionLagartijas" value="0" />
                        <div class="d-flex justify-content-center col-12 ">
                            <div class="col-md-12 col-lg-5  text-center form-group">
                                <label>*Número de lagartijas <small>(en 30s):</small> </label>
                                <input class="form-control campos_importantes" name="canBeClean" type="text" placeholder="Repeticiones" maxlength="2"
                                    onkeyup="this.value = soloNumeros(this.value); calcularDiagnosticoGenerico(txtEdadHidden.value,this.value,txtSexoHidden.value, txtValorICFLagartijas,txtDxLagartijas,txtClasificacionLagartijas); 
                                    calculateValorICFGeneral(txtValorICFAbdominales.value,txtValorICFLagartijas.value,txtValorICFFlexibilidad.value,txtValorICF.value);"
                                    id="txtNumeroLagartijas" />
                            </div>
                        </div>
                        <div class="d-flex flex-wrap justify-content-center col-12 ">
                            <div class="col-md-12 col-lg-6 text-center form-group">
                                <label>Valor ICF</label>
                                <input class="form-control " name="canBeClean" type="text" id="txtValorICFLagartijas" readonly="readonly" />
                            </div>
                            <div class="col-md-12 col-lg-6 text-center form-group">
                                <label>DX. Largatijas</label>
                                <input class="form-control" name="canBeClean" type="text" id="txtDxLagartijas" readonly="readonly" />
                            </div>
                        </div>
                    </div>
                    <div class="spaceForm box col-12 col-md-6">
                        <div class="col-12 subTitle tool2">
                            Abdominales
                          <samp class="tool2text text-justify">
                              Acostado boca arriba, piernas reflexionadas, ligeramente separadas y
                                puntas de los pies apoyadas en el piso y sujetadas por un compañero.
                                Colocar las palmas de las manos en los muslos, con los brazos estirados y
                                elevar el tronco con la barbilla alejada del pecho, mirada alta. Deslizando
                                las manos sobre los muslos hasta tocar las rodillas con las palmas y
                                regresar a la posición inicial.
                          </samp>
                        </div>
                        <input type="hidden" id="txtIdClasificacionAbdominales" value="0" />
                        <div class="d-flex justify-content-center col-12 ">
                            <div class="col-md-12 col-lg-5  text-center form-group">
                                <label>*Número de abdominales <small>(en 30s):</small> </label>
                                <input class="form-control campos_importantes" name="canBeClean" type="text" placeholder="Repeticiones" maxlength="2"
                                    onkeyup="this.value = soloNumeros(this.value);
                                calcularDiagnosticoGenerico(txtEdadHidden.value,this.value,txtSexoHidden.value,txtValorICFAbdominales, txtDxAbdominales ,txtIdClasificacionAbdominales); 
                                    calculateValorICFGeneral(txtValorICFAbdominales.value,txtValorICFLagartijas.value,txtValorICFFlexibilidad.value,txtValorICF.value);"
                                    id="txtNumeroAbdominales" />
                            </div>
                        </div>
                        <div class="d-flex flex-wrap justify-content-center col-12 ">
                            <div class="col-md-12 col-lg-6 text-center form-group">
                                <label>Valor ICF</label>
                                <input class="form-control " name="canBeClean" type="text" id="txtValorICFAbdominales" readonly="readonly" />
                            </div>
                            <div class="col-md-12 col-lg-6 text-center form-group">
                                <label>DX. Abdominales</label>
                                <input class="form-control" name="canBeClean" type="text" id="txtDxAbdominales" readonly="readonly" />

                            </div>
                        </div>
                    </div>
                    <div class="spaceForm box col-12 col-md-5">
                        <div class="col-12 subTitle tool2">
                            Flexibilidad
                          <samp class="tool2text text-justify">
                              De pie con los pies a la anchura de los hombros, flexionar el tronco para llevar
                                los brazos extendidos hacía abajo, las manos juntas (una encima de la otra), sin
                                flexionar las rodillas y mantener la flexión máxima durante 3 segundos.
                          </samp>
                        </div>
                        <div class="d-flex justify-content-center col-12 ">
                            <div class="col-md-12 col-lg-5  text-center">
                                <label>*Flexibilidad: </label>
                                <br />
                                <select class="form-control campos_importantes" name="canBeClean" id="txtFlexibilidad" onchange="calculateICFDiagnosticoFlexibilidad(this.value); 
                                calculateValorICFGeneral(txtValorICFAbdominales.value,txtValorICFLagartijas.value,txtValorICFFlexibilidad.value,txtValorICF.value);">
                                    <option value="0" selected="selected">Seleccionar</option>

                                </select>
                            </div>
                        </div>
                        <br />
                        <div class="d-flex flex-wrap justify-content-center col-12 ">
                            <div class="col-md-12 col-lg-6 text-center form-group">
                                <label>Valor ICF</label>
                                <input class="form-control " name="canBeClean" type="text" id="txtValorICFFlexibilidad" readonly="readonly" />
                            </div>
                            <div class="col-md-12 col-lg-6 text-center form-group">
                                <label>DX. Flexibilidad</label>
                                <input class="form-control" name="canBeClean" type="text" id="txtDxFlexibilidad" readonly="readonly" />
                            </div>
                        </div>
                    </div>
                    <div class="spaceForm box col-12 col-md-6 form-group">
                        <div class="col-12 subTitle">
                            Tensión Arterial
                        </div>
                        <div class="d-flex flex-wrap justify-content-center col-12 ">
                            <div class="col-md-12 col-lg-5  text-center form-group">
                                <label>*Tensión Arterial Sistólica: </label>
                                <input class="form-control  campos_importantes" name="canBeClean" type="text" placeholder="mmHg"
                                    onkeyup="this.value = soloNumeros(this.value); calculateTensionesArteriales(this.value,txtTensionDistolica.value);"
                                    id="txtTensionSistolica" maxlength="3" />
                            </div>
                            <div class="col-md-12 col-lg-5  text-center form-group">
                                <label>*Tensión Arterial Diastólica: </label>
                                <input class="form-control  campos_importantes" name="canBeClean" type="text" placeholder="mmHg"
                                    onkeyup="this.value = soloNumeros(this.value); calculateTensionesArteriales(txtTensionSistolica.value,this.value);"
                                    id="txtTensionDistolica" maxlength="3" />
                            </div>
                        </div>
                        <div class="d-flex flex-wrap justify-content-center col-12 ">
                            <div class="col-md-12 col-lg-6 text-center form-group">
                                <label>Referencia</label>
                                <input class="form-control " name="canBeClean" type="text" id="txtReferenciaArterial" readonly="readonly" />
                                <input type="hidden" value="" name="canBeClean" id="txtIdCatReferenciaTA" />
                            </div>
                        </div>
                    </div>
                    <div class="spaceForm box col-12 col-md-5 form-group">
                        <div class="col-12 subTitle">
                            Evaluación Bioquímica
                        </div>
                        <div class="d-flex flex-wrap justify-content-center col-12 ">
                            <div class="col-6 col-lg-4  text-center">
                                <label>*Glucosa: </label>
                                <input class="form-control  campos_importantes" name="canBeClean" type="text" placeholder="mg/dL "
                                    onkeyup=" this.value = soloNumeros(this.value); calculateGlucosa(this.value);" id="txtGlucosa" maxlength="4" />
                                <div class="spaceForm col-md-12 p-0 text-center form-group">
                                    <label>Referencia</label>
                                    <input class="form-control " name="canBeClean" type="text" id="txtRefGlucosa" readonly="readonly" />
                                    <input type="hidden" value="0" name="canBeClean" id="txtIdRefGlucosa" />
                                </div>
                            </div>
                            <div class="col-6 col-lg-4  text-center ">
                                <label>*Colesterol: </label>
                                <input class="form-control  campos_importantes" name="canBeClean" type="text" placeholder="mg/dL "
                                    onkeyup=" this.value = soloNumeros(this.value);" id="txtColesterol" maxlength="4" onkeyup="calculateColesterol(this.value);" />
                                <div class="spaceForm col-md-12 p-0 text-center form-group">
                                    <label>Referencia</label>
                                    <input class="form-control " name="canBeClean" type="text" id="txtRefColesterol" readonly="readonly" />
                                    <input type="hidden" value="0" name="canBeClean" id="txtIdRefColesterol" />
                                </div>
                            </div>
                            <div class="col-12 col-lg-4 d-flex justify-content-between flex-wrap text-center form-group">
                                <div class="col-6 lg-p-0 s-p-left-0 col-lg-12 ">
                                    <label>*Triglicéridos: </label>
                                    <input class="form-control  campos_importantes" name="canBeClean" type="text" placeholder="mg/dL "
                                        onkeyup=" this.value = soloNumeros(this.value);" id="txtTrigliceridos" maxlength="4" onkeyup="calculateTrigliceridos(this.value);" />
                                </div>
                                <div class="lg-spaceForm col-6 lg-p-0 s-p-right-0 col-lg-12 text-center form-group">
                                    <label>Referencia</label>
                                    <input class="form-control " type="text" name="canBeClean" id="txtRefTrigliceridos" readonly="readonly" />
                                    <input type="hidden" value="0" name="canBeClean" id="txtIdRefTrigliceridos" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="col-12 d-flex flex-wrap justify-content-md-end spaceForm">
                        <div class="col-6 col-md-3 col-lg-2 text-center form-group">
                            <label>CALIF. ICF</label>
                            <input class="form-control" type="text" name="canBeClean" id="txtCalifICF" readonly="readonly" />
                        </div>
                        <div class="col-6 col-md-4 col-lg-2 text-center form-group">
                            <label>Referencia</label>
                            <input class="form-control" type="text" name="canBeClean" id="txtReferencia" readonly="readonly" />
                            <input type="hidden" value="0" id="txtReferenciaValor" />
                            <input type="hidden" id="idMedicion" />
                            <input type="hidden" id="idExploracionMedica" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <br />
        <div class="col-md-12 col-12" id="camposObligatorios">
            <div class="obligatorios">
                <div></div>
                * Campos obligatorios
            </div>
        </div>
        <div class="m-auto col-8 col-md-6 d-flex justify-content-around centrado btn-fin" id="botonesAlta" style="display: none!important;">
            <div class="centrado">
                <button type="button" class="spaceForm btn btn-black opacity-6" onclick="limpiaInputTextPorNombre();restaurarSelect();">Cancelar</button>
                <button type="button" class="spaceForm btn btn-black" onclick="btnGuardarMediciones();" id="btnGuardar">Guardar</button>
            </div>
        </div>
        <div class="m-auto col-8 col-md-6 d-flex justify-content-around btn-fin" id="botonesModificacionMe" style="display: none!important;">
            <div class="centrado">
                <button type="button" id="btnCancelarModificacionM" class="spaceForm btn btn-black opacity-6" onclick="otraConsulta();">Cancelar</button>
                <button type="button" id="btnGuardarModificacionM" class="spaceForm btn btn-black" onclick="validacionesModificacionMediciones();">Guardar</button>
            </div>
        </div>
    </div>
    <div id="registroMedicionAgregado" style="display: none">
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
                                <span>Registro agregado satisfactoriamente.</span>
                            </p>
                            <div class="modal-img">
                                <img src="AppTema/images/icon-ok80.png" />
                            </div>
                        </div>
                        <div class="modal-footer">
                            <div class="col-md-12 text-center">
                                <button type="button" id="ocultaMensajeRegAgregado" class="btn btn-red" onclick="ocultaMsjAgregado();">Aceptar</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div id="mensajeModificarMedicion" style="display: none">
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
                                <span>¿Estás seguro que deseas modificar este registro?</span>
                            </p>
                            <div class="modal-img">
                                <img id="imgNotificacionSeguroModificacion" src="AppTema/images/icon-cargando80.png" />
                            </div>
                        </div>
                        <div class="modal-footer">
                            <div class="col-md-12 text-center centrado">
                                <button type="button" class="btn btn-gray m-r-20" onclick="cancelarMensajeModificacion();">Cancelar</button>
                                <button type="button" class="btn btn-red w-106 ml-5" onclick="modificarRegistroMediciones();">Sí, seguro</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <%-- ======================================================CONSULTA==================================================================== --%>
    <div class="container-fluid" id="pnlConsulta" style="display: none">

            <div class="contorno_formulario d-flex flex-wrap justify-content-around col-12">
                <div class="box spaceForm d-flex flex-wrap col-12 col-md-4 align-items-end  form-group">
                    <div class="col-12 subTitle">
                        Antropometría
                    </div>
                    <div class="col-6 text-center">
                        <label>IMC</label>
                        <input class="form-control" type="text" id="iMC" disabled="disabled" />
                        <div class="spaceForm col-md-12 p-0 text-center form-group">
                            <label>Referencia</label>
                            <input class="form-control campos_importantes" id="rIMC" type="text" disabled="disabled" />
                        </div>
                    </div>
                    <div class="col-6 text-center">
                        <label>Cintura</label>
                        <input class="form-control" type="text" id="cintura" disabled="disabled" />
                        <div class="spaceForm col-md-12 p-0 text-center form-group">
                            <label>Referencia</label>
                            <input class="form-control campos_importantes" type="text" id="rCintura" disabled="disabled" />
                        </div>
                    </div>
                </div>
                <div class=" box spaceForm col-12 d-flex flex-wrap align-items-end col-md-6 form-group">
                    <div class="col-12 subTitle">
                        Evaluación Bioquímica
                    </div>
                    <div class="d-flex flex-wrap justify-content-center col-12 ">
                        <div class="col-6 col-lg-4  text-center">
                            <label>Glucosa </label>
                            <input class="form-control" type="text" id="glucosa" disabled="disabled" />
                            <div class="spaceForm col-md-12 p-0 text-center form-group">
                                <label>Referencia</label>
                                <input class="form-control campos_importantes" type="text" id="rGlucosa" disabled="disabled" />
                            </div>
                        </div>
                        <div class="col-6 col-lg-4  text-center ">
                            <label>Colesterol </label>
                            <input class="form-control" type="text" placeholder="mg/dL " id="colesterol" disabled="disabled" />
                            <div class="spaceForm col-md-12 p-0 text-center form-group">
                                <label>Referencia</label>
                                <input class="form-control campos_importantes" type="text" id="rColesterol" disabled="disabled" />
                            </div>
                        </div>
                        <div class="col-12 col-lg-4 d-flex justify-content-between flex-wrap text-center ">
                            <div class="col-6 lg-p-0 s-p-left-0 col-lg-12 ">
                                <label>Triglicéridos </label>
                                <input class="form-control" type="text" placeholder="mg/dL " id="trigliceridos" disabled="disabled" />
                            </div>
                            <div class="lg-spaceForm col-6 lg-p-0 s-p-right-0 col-lg-12 text-center form-group">
                                <label>Referencia</label>
                                <input class="form-control campos_importantes" type="text" id="rTrigliceridos" disabled="disabled" />
                            </div>
                        </div>
                    </div>
                </div>
                <div class="box col-12 col-md-4 form-group">
                    <div class="col-12 subTitle">
                        Tensión Arterial
                    </div>
                    <div class="d-flex flex-wrap justify-content-center col-12 ">
                        <div class="col-md-12 col-lg-5  text-center form-group">
                            <label>Tensión Arterial Sistólica </label>
                            <input class="form-control  campos_importantes" type="text" placeholder="mmHg" id="tas" disabled="disabled" />
                        </div>
                        <div class="col-md-12 col-lg-5  text-center form-group">
                            <label>Tensión Arterial Diastólica </label>
                            <input class="form-control  campos_importantes" type="text" placeholder="mmHg" id="tad" disabled="disabled" />
                        </div>
                    </div>
                    <div class="d-flex flex-wrap justify-content-center col-12 ">
                        <div class="col-md-12 col-lg-6 text-center form-group">
                            <label>Referencia</label>
                            <input class="form-control " type="text" id="rTA" disabled="disabled" />
                        </div>
                    </div>
                </div>
                <div class="col-12 col-md-6 d-flex flex-wrap justify-content-md-end spaceForm">
                    <div class="col-12 col-md-6 col-lg-4 text-center form-group">
                        <label>CALIF. ICF</label>
                        <input class="form-control" type="text" id="calICF" disabled="disabled" />
                    </div>
                    <div class="col-12 col-md-6 col-lg-4 text-center form-group">
                        <label>Referencia</label>
                        <input class="form-control" type="text" id="rICF" disabled="disabled" />
                    </div>
                    <div class="col-12 col-md-12 text-center form-group btn-fin">
                        <button type="button" class="btn btn-gray  " onclick="otraConsulta();">Otra consulta</button>
                    </div>
                </div>
            </div>
       
    </div>

    <div id="consultaImage" class="cargaUsuario" style="display: none">
        <img src="AppTema/images/image-colaborador-acciones.png" width="500" height="375" alt="" />
    </div>
    <!--TABLA DE MEDICIONES-->
    <div class="col-md-12 c-ext" id="pnlBusqueda" style="display: none">
        <div class="row">
            <div class="tabla-mediciones">
                <div id="ocultaTabla" style="display: none">
                    <table id="tablaMediciones" style="width: 100%">
                        <thead>
                            <tr>
                                <th>idEmpleado</th>
                                <th>Fecha</th>
                                <th>Médico</th>
                                <th>IMC</th>
                                <th>ICF General</th>
                                <th>Colesterol</th>
                                <th>Glucosa</th>
                                <th>Triglicéridos</th>
                                <th></th>
                            </tr>
                        </thead>
                    </table>

                </div>
            </div>
        </div>
    </div>
</asp:Content>
