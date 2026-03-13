<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WfLoginRedirect.aspx.cs" Inherits="ADHAdmin.WfLoginRedirect" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
    <link rel="shortcut icon" href="AppTema/imagenes/menu/faviconADH.ico" />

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
    <link href="AppTema/css/estilos-y.css" rel="stylesheet" />
    <link href="AppTema/css/estilos-yrx.css" rel="stylesheet" />
</head>

<body class="bg-inicio">
        <div class="col-md-12 ">
            <h1 class="centrado text-center mt-4">Selecciona  tu perfil</h1>
        </div>
       <ul class="ch-grid">
        <li><a id="Admin" href="./WfLogin.aspx">
            <div class="ch-item ch-img-18">
           
                <div class="ch-info">
                    <div class="ch-border">
                        <img src="AppTema/images/ico-administrador.svg" />
                        <h3>ADMINISTRADOR</h3>
                    </div>
                </div>
            </div>
            </a></li>
        <li><a id="Trabajador" href="./WfLoginSocios.aspx">
            <div class="ch-item ch-img-19">
           
                <div class="ch-info">
                    <div class="ch-border">
                        <img src="AppTema/images/ico-trabajador.svg" />
                        <h3>TRABAJADOR</h3>
                    </div>
                </div>
            </div>
            </a></li>

    </ul>
</body>
</html>
