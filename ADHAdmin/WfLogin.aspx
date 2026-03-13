<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WfLogin.aspx.cs" Inherits="ADHAdmin.WfLogin" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">

<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="initial-scale=1" />
    <link rel="shortcut icon" href="AppTema/imagenes/menu/faviconADH.ico" />
    <title>All Do Healthy : Iniciar Sesión</title>

    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link href="AppTema/bootstrap/css/bootstrap.min.css" rel="stylesheet" />        
    <link href="AppTema/font-awesome/css/font-awesome.css" rel="stylesheet" />
    <link href="AppTema/font-awesome/css/iconos.css" rel="stylesheet" />
    <link href="AppTema/css/animate.css" rel="stylesheet" />
    <link href="AppTema/css/style-general.css" rel="stylesheet" />
    <link href="AppTema/css/style.css" rel="stylesheet" />
    <link href="AppTema/css/style-migracion.css" rel="stylesheet" />
    <link href="AppTema/tabs/css/easy-responsive-tabs.css" rel="stylesheet" />
    <link href="AppTema/menu/css/flexnav.css" rel="stylesheet" />
    <script src="https://www.google.com/recaptcha/api.js"></script>
    <script src="AppTema/js/jquery-3.3.1.min.js"></script>
</head>


<body onload="limpiarFormulario();validaSesion();chat();">

    <div class="login-fondo">
        <div class="section-fondo header"></div>

        <div class="container marginLogin p-0">
            <div class="row ">
                <div class="mt-4 col-12 d-flex flex-wrap justify-content-around">
                    <div class="col-md-0"></div>
                    <div class="col-md-4 d-flex justify-content-center">
                        <img class="img-login hidden-xs mb-4" src="#" alt='logotipo' id="imgenLogin" style="display: none" />
                    </div>
                </div>
                <div class="banner-content col-lg-6 col-md-6 col-sm-6 col-xs-12">

                    <h1>NOM<i>click</i></h1>
                    <h2 class="">Plataforma de ayuda para tu cumplimiento de la
                        <br />
                        NOM-035
                    </h2>
                    <center>
                        <img class="d-sm-block d-none center-block" src="AppTema/imagenes/banner/logo_adh.png" alt='logo_adh'/>
                    </center>
                </div>


                <div class="banner-content col-lg-4 col-md-6 col-sm-6 col-xs-12">
                    <div class="header-right">

                        <h4 id="loginh">Accede con tus credenciales</h4>
                        <div class="from-group">
                            <form id="form1" runat="server">
                                <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>
                                        <div id="pnlLogin" style="display: block">

                                            <div class="input-group">
                                                <span class="input-group-addon1"><i class="fa fa-user form-control-feedback1"></i></span>
                                            </div>

                                            <div class="form-group has-feedback">
                                                <asp:TextBox class="form-control" placeholder="Usuario" ID="txtUsuario" MaxLength="30" runat="server"></asp:TextBox>
                                            </div>
                                            <div class="input-group">
                                                <span class="input-group-addon1"><i class="fa fa-key form-control-feedback1"></i></span>
                                            </div>
                                            <div class="form-group has-feedback">
                                                <input type="password" class="form-control" placeholder="Contraseña" maxlength="20" id="txtPassword">
                                            </div>
                                            <a class="d-flex justify-content-end colorComplementary" id="ver" onclick="CambiarTextMode()">
                                                <asp:Label ID="lblVerContrasena" runat="server" Text="Ver contraseña"></asp:Label>
                                            </a>
                                            <div id="captcha" style="display: none">
                                                <div class="g-recaptcha" data-sitekey="6LckZIAUAAAAALIcSpqs80TbeNdAuBsvz7PMBt6l"></div>
                                            </div>

                                            <div class="input-group">
                                                <span class="input-group-addon1"><i class="fa fa-angle-right form-control-feedback2"></i></span>
                                            </div>

                                            <div class="form-group has-feedback">
                                                <button type="button" class="btn btn-lg btn-block text-center text-uppercase backgroundMain" id="btnEntrar" onclick="verifyRecaptcha(); ">Entrar</button>
                                            </div>

                                            <span id="olvidaste" class="login-forgot-pass colorComplementary" onclick="olvidasteContrasena();">¿Olvidaste tu contraseña?</span>
                                        </div>

                                        <!-- Panel Contraseña-->
                                        <div id="PnlCambioContrasena" style="display: none">
                                            <div class="input-group">
                                                <span class="input-group-addon1"><i class="fa fa-user form-control-feedback1"></i></span>
                                            </div>
                                            <div class="form-group has-feedback">
                                                <input type="text" class="form-control" placeholder="Usuario" id="txtUsuarioNewPassword" />
                                            </div>
                                            <div class="input-group">
                                                <span class="input-group-addon1"><i class="fa fa-key form-control-feedback1"></i></span>
                                            </div>
                                            <div class="form-group has-feedback">
                                                <input type="password" class="form-control" placeholder="Nueva Contraseña" id="txtNewPassword" />
                                            </div>
                                            <div class="input-group">
                                                <span class="input-group-addon1"><i class="fa fa-key form-control-feedback1"></i></span>
                                            </div>
                                            <div class="form-group has-feedback">
                                                <i class="fa fa-key1 form-control-feedback1"></i>
                                                <input type="password" class="form-control" placeholder="Confirmar Contraseña" id="txtNewPasswordConfirm" />
                                            </div>
                                            <a class="d-flex justify-content-end" id="verCambio" onclick="cambiaTextModeNewPassword()">
                                                <asp:Label ID="verContrasena" runat="server" Text="Ver contraseña"></asp:Label>
                                            </a>

                                            <div class="form-group has-feedback">
                                                <i class="fa fa-angle-right1 form-control-feedback2"></i>
                                                <button type="button" class="btn btn-lg btn-block text-center text-uppercase backgroundMain" id="cambioContrasena" onclick="cambiaContrasena();">Aceptar</button>
                                            </div>
                                        </div>

                                        <!-- Panel recuperacion de Contraseña-->
                                        <div id="pnlRecuperacionContrasena" style="display: none">
                                            <div class="input-group">
                                                <span class="input-group-addon1"></i></span>
                                            </div>
                                            <div class="form-group has-feedback">

                                                <input type="text" class="form-control" id="txtCodigo" />
                                            </div>
                                            <div class="input-group">
                                                <span class="input-group-addon1"><i class="fa fa-key form-control-feedback1"></i></span>
                                            </div>
                                            <div class="form-group has-feedback">

                                                <input type="password" class="form-control" placeholder="Nueva Contraseña" id="txtNuevaContrasena" />
                                            </div>
                                            <div class="input-group">
                                                <span class="input-group-addon1"><i class="fa fa-key form-control-feedback1"></i></span>
                                            </div>
                                            <div class="form-group has-feedback">

                                                <input type="password" class="form-control" placeholder="Confirmar Contraseña" id="txtConfirmaContrasena" />
                                            </div>
                                            <a class="d-flex justify-content-end" id="verReContrasena" onclick="cambiaTextModeRePassword()">
                                                <label id="verReContrasenas">Ver contraseña</label>
                                            </a>

                                            <div class="form-group has-feedback">
                                                <i class="fa fa-angle-right form-control-feedback2"></i>
                                                <button type="button" class="btn btn-lg btn-block text-center text-uppercase backgroundMain" id="recuperarContrasena" onclick="recuperaContrasena(document.getElementById('txtNuevaContrasena').value,document.getElementById('txtConfirmaContrasena').value,document.getElementById('txtCodigo').value);">Aceptar</button>
                                            </div>
                                        </div>
                                        <!-- Panel Olvidaste tu contraseña-->
                                        <div id="pnlOlvidaste" style="display: none">
                                            <div class="input-group">
                                                <span class="input-group-addon1"><i class="fa fa-user form-control-feedback1"></i></span>
                                            </div>
                                            <div class="form-group has-feedback">
                                                <input id="txtUsuarioRecuperarContrasenia" class="form-control" placeholder="Usuario" maxlength="30" />
                                            </div>

                                            <div class="input-group">
                                                <span class="input-group-addon1"><i class="fa fa-envelope form-control-feedback1"></i></span>
                                            </div>
                                            <div class="form-group has-feedback">
                                                <input id="correoElectronico" class="form-control" placeholder="correo electrónico" />
                                            </div>

                                            <div class="form-group has-feedback">
                                                <i class="form-control-feedback2"></i>
                                                <button type="button" class="btn  btn-lg btn-block text-center text-uppercase backgroundMain" id="btnEntrarRecuperar" onclick="enviarCorrreo();">Enviar</button>
                                            </div>
                                            <a class="login-forgot-pass" onclick="regresarInicioSesion();">Regresar</a>
                                        </div>
                                        <!-- Panel Aviso de Privacidad-->
                                        <div id="PnlAvisoPrivacidad" style="text-align: center; display: none;">
                                            <div class="proteccion"></div>
                                            <div class="alert_general">
                                                <!-- Aqui ventaba modal -->
                                                <div id="exampleModalCenter" tabindex="-1" role="dialog" aria-labelledby="exampleModalCenterTitle" aria-hidden="true">
                                                    <div class="" role="document">
                                                        <div class="modal-content">
                                                            <div class="modal-header">

                                                                <p class="titulo-privacidad-login">
                                                                    <h5 id="exampleModalLongTitle">Aviso de Privacidad</h5>
                                                                </p>

                                                            </div>
                                                            <div class="modal-body">
                                                                <div id="cambioEstilo" class="privacidad_nuevo_colabordor">
                                                                    <span id="lblAvisoPrivacidad">No cuenta con aviso de privacidad.</span>
                                                                </div>
                                                            </div>
                                                            <div class="modal-footer">
                                                                <div class="col-md-12 d-flex justify-content-center text-center botones-privacidad">
                                                                    <button type="button" id="BtnCancelarAviso" class="btn btn-gray" data-dismiss="modal" onclick="hiddenNotice();">Cancelar</button>
                                                                    <button type="button" id="BtnAceptarAviso" class="btn btn-red backgroundMain" onclick="aceptoAvisoPrivacidad();hiddenNotice();">Aceptar</button>
                                                                </div>

                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <!-- Panel Aviso Inssoft-->
                                        <div id="pnlAvisoInssoft" style="display: none; text-align: center">
                                            <div class="proteccion"></div>
                                            <div class="alert_general">
                                                <!-- Aqui ventana modal -->
                                                <div id="exampleModalCenter2" tabindex="-1" role="dialog" aria-labelledby="exampleModalCenterTitle" aria-hidden="true">
                                                    <div class="" role="document">
                                                        <div class="modal-content">

                                                            <div class="modal-header">
                                                                <p class="titulo-privacidad-login">
                                                                    <h5 class="modal-title text-center" id="exampleModalLongTitle2">Aviso de Privacidad</h5>
                                                                </p>
                                                            </div>

                                                            <div class="modal-body">
                                                                <div>
                                                                    <div id="lblAvisoPrivacidadInssoft" class="privacidad"></div>
                                                                </div>
                                                            </div>
                                                            <div class="modal-footer">
                                                                <div class="col-md-12 d-flex justify-content-center text-center">
                                                                    <button type="button" id="btnAcceptNotice" class="btn btn-red backgroundMain" onclick="hiddenNotice();">Aceptar</button>

                                                                </div>

                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </form>
                        </div>

                        <div class="text-white-cprigth">
                            <p>Copyright © 2018. All Do Healthy</p>
                            <span style="cursor: pointer;" onclick="showNotice();">Aviso de privacidad</span>
                        </div>
                    </div>
                </div>
            </div>

            <!-- Creacion de mensaje de validacion de usuario y contraseña-->
            <div id="pnlMensaje" style="display: none">
                <div class="proteccion"></div>
                <div class="alert_general">
                    <div class="modal-dialog">
                        <!-- Modal content-->
                        <div class="modal-content">
                            <div class="modal-header"></div>
                            <div class="modal-body">
                                <p>
                                    <asp:Label ID="lblTextoMensaje" runat="server" Text=""></asp:Label>
                                    <br />
                                    <i class="fa fa-user icono_ventana colorMain colorMain"></i>
                                </p>
                            </div>
                            <div class="modal-footer">
                                <div class="col-md-12 d-flex justify-content-center text-center">
                                    <button class="btn btn-red backgroundMain" onclick="ocultaMensaje(); ">Aceptar</button>
                                </div>

                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div id="pnlMensajeRe" style="display: none">
                <div class="proteccion"></div>
                <div class="alert_general">
                    <div class="modal-dialog">
                        <!-- Modal content-->
                        <div class="modal-content">
                            <div class="modal-header"></div>
                            <div class="modal-body">
                                <p>
                                    <asp:Label ID="lblTextoMensajeRe" runat="server" Text=""></asp:Label>
                                    <input type="hidden" id="valorOcultar" />
                                    <br />
                                    <i class="fa fa-user icono_ventana colorMain"></i>
                                </p>
                            </div>
                            <div class="modal-footer">
                                <div class="col-md-12 d-flex justify-content-center text-center">
                                    <button class="btn btn-red backgroundMain" onclick="ocultaMensajeRE();ocultarReMostrarLogin(); ">Aceptar</button>
                                </div>

                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div id="gifCocaCola" style="display: none">
                <div class="proteccion"></div>
                <div class="alert_general">
                    <div class="contenido-ventana">
                        <div class="" role="document">
                            <div class="centrado">
                                <h4 class="modal-title"></h4>
                                <img src="AppTema/gif/coca-cola.gif" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <%--Mensaje para validaciones sesion--%>
        <div id="mensajeValidaSesion" style="display: none">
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
                                    <span>Su sesión ha expirado, favor de ingresar nuevamente.</span>
                                </p>
                                <div class="modal-img">
                                    <img src="AppTema/images/icon-alerta80.png" />
                                </div>
                            </div>
                            <div class="modal-footer">
                                <div class="col-md-12 text-center">
                                    <button type="button" class="btn btn-red backgroundMain" onclick="ocultarMensajeSesion();">Aceptar</button>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- EnviaCorreosMasivos-->
        <div id="enviaCorreoMasivo" style="display: none">
            <%--agregar none para que no salga mensaje0--%>
            <div class="proteccion"></div>
            <div class="alert_general">
                <div class="modal-dialog">
                    <!-- Modal content-->
                    <div class="modal-content">
                        <div class="modal-header"></div>
                        <div class="modal-body">
                            <p>
                                <asp:Label ID="Label1" runat="server" Text="Se enviara correo masivo de:"></asp:Label>
                                <br />
                                <i class="fa fa-user icono_ventana colorMain"></i>
                            </p>
                        </div>
                        <div class="modal-footer">
                            <div class="col-md-4 d-flex justify-content-center text-center">
                                <button class="btn btn-red backgroundMain" style="width: 120%" type="button" onclick="enviaCorreoMasivo(5); ">Mantenimiento</button>
                            </div>
                            <div class="col-md-4 d-flex justify-content-center text-center">
                                <button class="btn btn-red backgroundMain" style="width: 120%" type="button" onclick="enviaCorreoMasivo(6); ">Happy Path</button>
                            </div>
                            <div class="col-md-4 d-flex justify-content-center text-center">
                                <button class="btn btn-red backgroundMain" type="button" onclick="enviaCorreoMasivo(7); ">Cache</button>
                            </div>

                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script src="AppTema/bootstrap/js/bootstrap.min.js"></script>
    <script src="AppTema/js/plugins/metisMenu/jquery.metisMenu.js"></script>
    <script src="AppTema/js/plugins/slimscroll/jquery.slimscroll.min.js"></script>
    <script src="AppTema/js/navAdmin.js"></script>
    <script src="AppTema/tabs/js/easyResponsiveTabs.js"></script>
    <script src="AppTema/menu/js/jquery.flexnav.js" type="text/javascript"></script>
    <script src="AppTema/js/funcionesLogin.js"></script>
    <script src="AppTema/js/funcionAvisoPrivacidad.js"></script>
</body>
</html>
