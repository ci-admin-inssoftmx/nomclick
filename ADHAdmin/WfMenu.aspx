<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WfMenu.aspx.cs" Inherits="ADHAdmin.WfMenu" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <link rel="shortcut icon" href="AppTema/imagenes/menu/faviconADH.ico" />
    <link href="AppTema/bootstrap/css/bootstrap.min.css" rel="stylesheet" />
    <link href="AppTema/css/estilos-y.css" rel="stylesheet" />
    <link href="AppTema/css/responsivo-y.css" rel="stylesheet" />
    <link href="AppTema/css/style.css" rel="stylesheet" />
    <link href="AppTema/css/style-general.css" rel="stylesheet" />
    <script src="AppTema/js/jquery-3.3.1.min.js"></script>

    <meta name="viewport" content="initial-scale=1" />
    <script src="AppTema/js/funcionAvisoPrivacidad.js"></script>

    <script type="text/javascript">
        if (history.forward(1)) {
            location.replace(history.forward(1));
        }
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/MasterService.asmx/obtieneImagenEMpresaPadre',
            dataType: 'json',
            data: JSON.stringify({  }),
            success: function (data) {
                if (data.d != "") document.getElementById("logoMenu").src = "data:image/;base64," + data.d;
                document.getElementById("logoMenu").style.display = "block";
            }
        });

    </script>

    <title>All Do Healthy</title>
</head>

<body class="bg-inicio">


    <form id="form1" runat="server">

        <asp:Panel ID="PnlMensaje" runat="server" Visible="false">
            <div class="proteccion"></div>
            <div class="alert_general">
                <div class="contenido-ventana">
                    <div class="" role="document">
                        <div class="modal-content">
                            <div class="modal-header">
                                <h5 class="modal-title col-12" id="exampleModalLongTitle">Aviso de Privacidad</h5>
                            </div>
                            <div class="modal-body1">
                                <div class="privacidad">
                                    <asp:Label ID="lblTextoMensaje" runat="server" Text=""></asp:Label>
                                </div>
                            </div>
                            <div class="modal-footer no-padding">
                                <div class="col-12 spaceForm">
                                    <asp:Button ID="BtnAceptarMensaje" class="btn btn-red" runat="server" Text="Aceptar" OnClick="BtnAceptarMensaje_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>
        <div class="container-fluid top">
            <div class="row">
                <div class="col-lg-2 col-md-2 col-sm-2 col-xs-3">
                    <img id="logoMenu" src="#" style="max-height: 50px; display:none"/>
                </div>

                <ul class="nav navbar-top-links navbar-right">
                    <li>
                        <div class='circular'>
                            <asp:PlaceHolder ID="PhImgUsuarioMenu" runat="server"></asp:PlaceHolder>
                        </div>
                    </li>
                    <li>
                        <asp:Label ID="lblNombreUsuario" runat="server" Text=""></asp:Label><br />
                        <asp:Label ID="lblRolUsuario" runat="server" Text=""></asp:Label><br />
                        <asp:LinkButton ID="LnkCerrarSesion" runat="server" OnClick="LnkCerrarSesion_Click">Cerrar Sesión</asp:LinkButton>
                    </li>
                </ul>
            </div>



        </div>
        <asp:HiddenField ID="hfModulo" runat="server" />
        <div class='container'>
            <ul class='ch-grid'>
                <asp:PlaceHolder ID="PhMenu" runat="server"></asp:PlaceHolder>
            </ul>
        </div>
        <div id="PnlAvisoInssoft" style="display: none; text-align: center">
            <div class="proteccion"></div>
            <div class="alert_general">
                <!-- Aqui ventana modal -->
                <div id="exampleModalCenter2" tabindex="-1" role="dialog" aria-labelledby="exampleModalCenterTitle" aria-hidden="true">
                    <div class="" role="document">
                        <div class="modal-content">
                            <div class="modal-header">
                                <h5 class="modal-title col-12" id="exampleModalLongTitle2">Aviso de Privacidad</h5>
                            </div>
                            <div class="modal-body">
                                <div class="privacidad">
                                    <div id="lblAvisoPrivacidadInssoft"></div>
                                </div>
                            </div>
                            <div class="modal-footer">
                                <button id="btnAcceptNotice" class="btn btn-red" onclick="hiddenNotice();">Aceptar</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="aviso-privacidad">
            <%--<a id="LnkAvisoPrivacidad" class="container-fluid aviso-privacidad" onclick="showNotice();">Aviso de privacidad</a>--%>
            <asp:LinkButton ID="lnkAvisoPrivacidad" runat="server" OnClick="lnkAvisoPrivacidad_Click" CssClass="aviso_color">Aviso de privacidad</asp:LinkButton>
        </div>
    </form>
</body>
</html>
