<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="WfBusquedaSocio.ascx.cs" Inherits="ADHAdmin.WfBusquedaSocio" %>

<meta http-equiv="Content-Type" content="text/html; charset=utf-8" />

<script type="text/javascript">
    var timer;
    $(document).ready(function () {
        $("#ContentPlaceHolder1_WfBusquedaSocio1_txtBuquedaColaborador").val("");
        document.getElementById('ContentPlaceHolder1_WfBusquedaSocio1_btnFindAssociate').disabled = true;
        // $("ContentPlaceHolder1_WfBusquedaSocio1_btnFindAssociate").attr("disabled",true);
        var i = 0;
        $("#ContentPlaceHolder1_WfBusquedaSocio1_txtBuquedaColaborador").keyup(function () {
            var valorBuscar = document.getElementById("ContentPlaceHolder1_WfBusquedaSocio1_txtBuquedaColaborador").value;

            if (timer) {
                clearTimeout(timer);
            }
            timer = setTimeout(function () {
                if (valorBuscar.length >= 1) {
                    $("#ContentPlaceHolder1_WfBusquedaSocio1_txtBuquedaColaborador").attr("disabled", true);
                    $("#suggesstion-box").html('');
                    $.ajax({
                        type: 'POST',
                        contentType: 'application/json;charset=utf-8',
                        beforeSend: function (xhr) {
                            xhr.setRequestHeader("Authorization", "Basic");
                        },
                        url: 'Servicios/ServiceAutoComplete.asmx/GetCustomerList',
                        dataType: 'json',
                        data: JSON.stringify({ term: document.getElementById("ContentPlaceHolder1_WfBusquedaSocio1_txtBuquedaColaborador").value }),
                        success: function (data) {
                            if (data.d != null) {
                                if (data.d.length == 0) {
                                    document.getElementById("nuevabusqueda").style.display = 'block';
                                } else {

                                    $("#suggesstion-box").html('');
                                    if (data.d.length > 0 && $("#ContentPlaceHolder1_WfBusquedaSocio1_txtBuquedaColaborador").val() != "") {
                                        data.d.forEach(function (element) {

                                            $("#suggesstion-box").show();
                                            $("#ContentPlaceHolder1_WfBusquedaSocio1_txtBuquedaColaborador").css("background", "#FFF");
                                            $("#suggesstion-box").append('<input class="autocomplete" id="nombre' + i + '" value="' + element.NoColaborador + "-" + element.Nombres + " " + element.ApellidoPaterno + " " + element.ApellidoMaterno + ' "onclick="asignaValor(this.value);"/>');
                                            document.getElementById('ContentPlaceHolder1_WfBusquedaSocio1_btnFindAssociate').disabled = false;

                                            if (data.d.length > 5) {
                                                $("#suggesstion-box").addClass("suggesstion-box-style-scroll");
                                            } else {
                                                $("#suggesstion-box").removeClass("suggesstion-box-style-scroll")
                                                $("#suggesstion-box").addClass("suggesstion-box-style");
                                            }
                                            i++;
                                        });
                                    } else {
                                        $("#suggesstion-box").removeClass("suggesstion-box-style-scroll")
                                        $("#suggesstion-box").addClass("suggesstion-box-style");
                                        $("#suggesstion-box").html('');
                                    }
                                }
                            }
                            else {
                                muestraMensajeGeneral("Lo sentimos tu solicitud no puede ser procesada.",
                                    document.getElementById("btnGuardar") != null ? document.getElementById("btnGuardar").disabled : false);
                            }
                        },
                        complete: function (data) {
                            $("#ContentPlaceHolder1_WfBusquedaSocio1_txtBuquedaColaborador").attr("disabled", false);

                        }
                    });
                }
            }, 2000);


        });
    });

    function asignaValor(valor) {
        $("#ContentPlaceHolder1_WfBusquedaSocio1_txtBuquedaColaborador").val(valor);
        $("#suggesstion-box").removeClass("suggesstion-box-style-scroll")
        $("#suggesstion-box").addClass("suggesstion-box-style");
        $("#suggesstion-box").html('');
    }

    function ampliarBusqueda() {
        var i = 0;
        document.getElementById("ContentPlaceHolder1_WfBusquedaSocio1_txtBuquedaColaborador").value;
        $("#ContentPlaceHolder1_WfBusquedaSocio1_txtBuquedaColaborador").attr("disabled", true);
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceAutoComplete.asmx/getAmpliarBusqueda',
            dataType: 'json',
            data: JSON.stringify({ term: document.getElementById("ContentPlaceHolder1_WfBusquedaSocio1_txtBuquedaColaborador").value }),
            success: function (data) {

                if (data.d.length == 0) {
                    document.getElementById("mesajeColavoradorNoExistente").style.display = 'block';
                    $("#ContentPlaceHolder1_WfBusquedaSocio1_txtBuquedaColaborador").attr("disabled", true);
                } else {
                    $("#suggesstion-box").html('');
                    if (data.d.length > 0 && $("#ContentPlaceHolder1_WfBusquedaSocio1_txtBuquedaColaborador").val() != "") {
                        data.d.forEach(function (element) {
                            $("#suggesstion-box").show();
                            $("#ContentPlaceHolder1_WfBusquedaSocio1_txtBuquedaColaborador").css("background", "#FFF");
                            $("#suggesstion-box").append('<input class="autocomplete" id="nombreb' + i + '" value="' + element.NoColaborador + "-" + element.Nombres + " " + element.ApellidoPaterno + " " + element.ApellidoMaterno + ' "onclick="asignaValor(this.value);"/>');
                            document.getElementById('ContentPlaceHolder1_WfBusquedaSocio1_btnFindAssociate').disabled = false;

                            if (data.d.length > 5) {
                                $("#suggesstion-box").addClass("suggesstion-box-style-scroll");
                            } else {
                                $("#suggesstion-box").removeClass("suggesstion-box-style-scroll")
                                $("#suggesstion-box").addClass("suggesstion-box-style");
                            }
                            i++;

                        });

                    } else {
                        $("#suggesstion-box").removeClass("suggesstion-box-style-scroll")
                        $("#suggesstion-box").addClass("suggesstion-box-style");
                        $("#suggesstion-box").html('');

                    }
                }
            },

            complete: function (data) {
                $("#ContentPlaceHolder1_WfBusquedaSocio1_txtBuquedaColaborador").attr("disabled", false);
            }

        });
    }


</script>

<div class="d-flex flex-wrap">
    <div class="col-sm-12 col-md-4 p-0 d-flex justify-content-center">
        <div id="associateContainer" class="form-group" runat="server" visible="false">
            <div class="col-12 p-0 d-flex justify-content-center align-items-center">
                <div id="circularAssociateImg" runat="server">
                    <a href="#info1" class="inf">
                        <asp:Image ID="imagenColaborador" runat="server" /></a>
                </div>

                <div class="col-6 p-0">
                    <asp:Label ID="lblnombreCompleto" runat="server" /><br />
                    <!--<label>Riesgo</label>-->
                </div>


            </div>
        </div>
    </div>


   
    <div class="col-md-12">
        <form role="search" class="navbar-form-custom">
            <div class="form-group">
                <div id="BusquedaSocio" runat="server" class="form-group justify-content-around d-flex flex-wrap align-items-end">
                    <div class="col-md-7"></div>
                    <div class="col-md-3 p-0">
                        <div class="frmSearch">
                            <label id="Cargacolaborador">Carga a un trabajador:</label>
                            <asp:TextBox ID="txtBuquedaColaborador" runat="server" AutoComplete="Off" placeholder="No. de trabajador o nombre" CssClass="form-control-autocomplete-socio" onkeydown="return (event.keyCode!=13);" />

                            <div id="suggesstion-box"></div>
                        </div>

                    </div>
                    <div class="col-auto col-md-2">
                        <asp:Button ID="btnFindAssociate" Text="Buscar" runat="server" OnClick="txtBuquedaColaborador_TextChanged" CssClass="btn btn-red" />

                        <%-- <a href="#" class="boton-otrab btn" onclick="busquedaotras();">Ampliar busqueda</a>
                                <br /><br />--%>




                        <!-- Panel Aviso Inssoft-->
                        <div id="nuevabusqueda" style="display: none; text-align: center">
                            <div class="proteccion"></div>
                            <div class="alert_general">
                                <!-- Aqui ventana modal -->
                                <div id="exampleModalCenter2" tabindex="-1" role="dialog" aria-labelledby="exampleModalCenterTitle" aria-hidden="true">
                                    <div class="" role="document">
                                        <div class="modal-content">
                                            <div class="modal-header">
                                                <div class="col-md-12 text-center">
                                                    <h5 class="modal-title" id="exampleModalLongTitle2"><span class="titulo-ventanabuscador">Busqueda no encontrada</span></h5>
                                                </div>
                                            </div>
                                            <div class="modal-body">
                                                <div class="">
                                                    <div id="lblAvisoPrivacidadInssoft">
                                                        <p class="texto-ventanabuscador">
                                                            El trabajador que estas buscando no
                                                            <br />
                                                            pertenece a tu lugar de trabajo 
                                                        </p>

                                                        <img src="AppTema/imagenes/iconoNoPaciente.png" />

                                                        <p class="texto-ventanabuscador">
                                                            ¿Deseas ampliar la búsqueda? 
                                                        </p>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="modal-footer">
                                                <div class="col-md-12 text-center">
                                                    <button type="button" class="boton-ventanacancelar" onclick="botoncancelarbusqueda();">Cancelar</button>
                                                    <button type="button" class="btn btn-red" onclick="ampliarBusqueda(); botonaceptarbusqueda();">Aceptar</button>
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
        </form>

    </div>

    <!--Inicio Perfil colaborador-->
    <div id="info1" class="well oculto" style="display: none">
        <div id="content">
            <main>
                <h4 class="text-center">Mi información</h4>
                <input id="tab1" type="radio" name="tabs" checked="checked">
                <label for="tab1" class="titulo_tab">
                    <i class="son-generales"></i>
                    <br>
                    Generales</label>

                <input id="tab2" type="radio" name="tabs">
                <label for="tab2" class="titulo_tab ">
                    <i class="son-medicos"></i>
                    <br>
                    Médicos</label>

                <input id="tab3" type="radio" name="tabs">
                <label for="tab3" class="titulo_tab">
                    <i class="son-nutricionales"></i>
                    <br>
                    Nutricionales</label>

                <input id="tab4" type="radio" name="tabs">
                <label for="tab4" class="titulo_tab">
                    <i class="son-fisicos"></i>
                    <br>
                    Fisicos</label>

                <input id="tab5" type="radio" name="tabs">
                <label for="tab5" class="titulo_tab">
                    <i class="son-otros"></i>
                    <br>
                    Otros</label>
                <section id="pnlGenerales">
                    <div class="text-center">
                        <ul class="lista-colaborador">
                            <li>
                                <div class="row">
                                    <div class="col-md-6 text-right no-padding">
                                        <label>No. trabajador: </label>

                                    </div>
                                    <div class="col-md-6 text-left no-padding">
                                        <label id="numeroColaborador"></label>
                                    </div>
                                </div>
                            </li>
                            <li>
                                <div class="row">
                                    <div class="col-md-6 text-right no-padding">
                                        <label>Nombre: </label>

                                    </div>
                                    <div class="col-md-6 text-left no-padding">
                                        <label id="nombreColaborador"></label>
                                    </div>
                                </div>
                            </li>
                            <li>
                                <div class="row">
                                    <div class="col-md-6 text-right no-padding">
                                        <label>Género: </label>

                                    </div>
                                    <div class="col-md-6 text-left no-padding">
                                        <label id="sexoColaborador"></label>
                                    </div>
                                </div>
                            </li>
                            <li>
                                <div class="row">
                                    <div class="col-md-6 text-right no-padding">
                                        <label>Edad: </label>

                                    </div>
                                    <div class="col-md-6 text-left no-padding">
                                        <label id="edadColaborador"></label>
                                    </div>
                                </div>
                            </li>
                            <li>
                                <div class="row">
                                    <div class="col-md-6 text-right no-padding">
                                        <label>Estatus: </label>

                                    </div>
                                    <div class="col-md-6 text-left no-padding">
                                        <label id="status"></label>
                                    </div>
                                </div>
                            </li>
                            <li>
                                <div class="row">
                                    <div class="col-md-6 text-right no-padding">
                                        <label>Fecha de alta: </label>

                                    </div>
                                    <div class="col-md-6 text-left no-padding">
                                        <label id="fechaAlta"></label>
                                    </div>
                                </div>
                            </li>
                            <li>
                                <div class="row">
                                    <div class="col-md-6 text-right no-padding">
                                        <label>Antigüedad: </label>

                                    </div>
                                    <div class="col-md-6 text-left no-padding">
                                        <label id="antiguedad"></label>
                                    </div>
                                </div>
                            </li>
                            <li>
                                <div class="row">
                                    <div class="col-md-6 text-right no-padding">
                                        <label>Unidad negocio: </label>

                                    </div>
                                    <div class="col-md-6 text-left no-padding">
                                        <label id="uOperativa"></label>
                                    </div>
                                </div>
                            </li>
                            <li>
                                <div class="row">
                                    <div class="col-md-6 text-right no-padding">
                                        <label>Área de salud: </label>

                                    </div>
                                    <div class="col-md-6 text-left no-padding">
                                        <label id="areaEmpleado"></label>
                                    </div>
                                </div>
                            </li>
                            <li>
                                <div class="row">
                                    <div class="col-md-6 text-right no-padding">
                                        <label>Tipo riesgo: </label>

                                    </div>
                                    <div class="col-md-6 text-left no-padding">
                                        <label id="tipoRiesgoEmpleado"></label>
                                    </div>
                                </div>
                            </li>
                        </ul>
                    </div>
                </section>
                <section id="pnlMedicos">
                    <div class="text-center">
                        <ul class="lista-colaborador">
                            <li>Próximamente</li>
                        </ul>
                    </div>
                </section>
                <section id="pnlNuticionales">
                    <div class="text-center">
                        <ul class="lista-colaborador">
                            <li>Próximamente</li>
                        </ul>
                    </div>
                </section>
                <section id="pnlFisicos">
                    <div class="text-center">
                        <ul class="lista-colaborador">
                            <li>Próximamente</li>
                        </ul>
                    </div>
                </section>
                <section id="pnlOtros">
                    <div class="text-center">
                        <ul class="lista-colaborador">
                            <li>Próximamente</li>
                        </ul>
                    </div>
                </section>
            </main>
        </div>
    </div>
    <!--Fin panel colaborador-->
    <div id="mesajeColavoradorNoExistente" style="display: none">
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
                                <span>El trabajador que estás buscando no existe. Favor de intentar nuevamente.</span>
                            </p>
                            <div class="modal-img">
                                <img src="AppTema/imagenes/iconoNoPaciente.png" />
                                <%--<img src="AppTema/images/icon-cargando80.png" />--%>
                            </div>
                        </div>

                        <div class="modal-footer">
                            <div class="col-md-12 text-center">
                                <%-- <button type="button" class="btn btn-gray m-r-20" onclick="cancelarMidificacionUsuario();">Cancelar</button>--%>
                                <button type="button" class="btn btn-red" onclick="alertaNoColaborador();">Aceptar</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>
