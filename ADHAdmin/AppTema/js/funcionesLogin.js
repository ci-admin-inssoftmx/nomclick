var patrones = ["1234", "2345", "3456", "4567", "5678", "6789", "7890", "890", "0987", "9876", "8765", "7654", "6543", "5432", "4321", "321",
               "qwer", "wert", "erty", "rtyu", "tyui", "yuio", "uiop", "poiu", "oiuy", "iuyt", "uytr", "ytre", "trew", "rewq",
               "asdf", "sdfg", "dfgh", "fghj", "ghjk", "hjkl", "jklñ", "ñlkj", "lkjh", "kjhg", "jhgf", "hgfd", "gfds", "fdsa",
               "zxcv", "xcvb", "cvbn", "vbnm", "mnbv", "nbvc", "bvcx", "vcxz"];


function validaExplorador() {
    var resultado = false;
    var es_IE = navigator.userAgent.toLowerCase().indexOf('trident') > -1;

    var agente = window.navigator.userAgent;
    var navegadores = ["trident", "MSIE", "Edge", "Trident", "edge"];
    for (var i in navegadores) {
        if (agente.indexOf(navegadores[i]) != -1) {
            resultado = true;
        }
    }

    return resultado;
}
$(document).ready(function () {
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
        },
        url: 'Servicios/LoginService.asmx/obtieneImagenEMpresaPadre',
        dataType: 'json',
        data: JSON.stringify({}),
        success: function (data) {
            if (data.d != "") document.getElementById("imgenLogin").src = "data:image/;base64," + data.d;
            document.getElementById("imgenLogin").style.display = "block";

        }
    });
    if (validaExplorador()) {

        document.getElementById("lblTextoMensaje").innerHTML = "Se recomienda el uso de navegadores tales como: Chrome, Firefox, Microsoft EDGE o Safari.  Por favor copie el enlace de la aplicación y después de abrir cualquiera de los navegadores recomendados, pegue el enlace para continuar.";
        document.getElementById("pnlMensaje").style.display = 'block';
    }


});

function chat() {
    var Tawk_API = Tawk_API || {}, Tawk_LoadStart = new Date();
    (function () {
        var s1 = document.createElement("script"), s0 = document.getElementsByTagName("script")[0];
        s1.async = true;
        s1.src = 'https://embed.tawk.to/5e34b64ba89cda5a188388dc/default';
        s1.charset = 'UTF-8';
        s1.setAttribute('crossorigin', '*');
        s0.parentNode.insertBefore(s1, s0);
    })();
}

function limpiarFormulario() {
    document.getElementById("form1").reset();

    if ("" != getUrlParameter('Code')) {
        document.getElementById("loginh").innerText = 'Recuperación de contraseña';
        document.getElementById("pnlLogin").style.display = 'none';
        document.getElementById("txtCodigo").value = getUrlParameter('Code');
        document.getElementById("pnlRecuperacionContrasena").style.display = 'block';
    } else {
        document.getElementById("pnlLogin").style.display = 'block';
        document.getElementById("pnlRecuperacionContrasena").style.display = 'none';
    }
}

function getUrlParameter(name) {
    name = name.replace(/[\[]/, '\\[').replace(/[\]]/, '\\]');
    var regex = new RegExp('[\\?&]' + name + '=([^&#]*)');
    var results = regex.exec(location.search);
    return results === null ? '' : decodeURIComponent(results[1].replace(/\+/g, ' '));
};

function validaSesion() {
    var url = window.location.href;
    url = url.split("?=")
    if (url.length > 0 && url[1] == "2") {
        document.getElementById("mensajeValidaSesion").style.display = "block";
    } else if (url.length > 0 && url[1] == "3") {
        document.getElementById("mensajeValidaSesion").style.display = "block";
    }
}

function ocultarMensajeSesion() {
    document.getElementById("mensajeValidaSesion").style.display = "none";
}

function cambiaTextModeNewPassword() {
    var newPassword = document.getElementById("txtNewPassword").type;
    var confirmPassword = document.getElementById("txtNewPasswordConfirm").type;

    if (newPassword == "text") {
        document.getElementById("txtNewPassword").type = "password";
        document.getElementById("verContrasena").innerHTML = "Ver contraseña";

    } else {
        document.getElementById("txtNewPassword").type = "text";
        document.getElementById("verContrasena").innerHTML = "Ocultar contraseña";
    }

    if (confirmPassword == "text") {
        document.getElementById("txtNewPasswordConfirm").type = "password";
        document.getElementById("verContrasena").innerHTML = "Ver contraseña";

    } else {
        document.getElementById("txtNewPasswordConfirm").type = "text";
        document.getElementById("verContrasena").innerHTML = "Ocultar contraseña";
    }

}

function cambiaTextModeRePassword() {
    var newPassword = document.getElementById("txtNuevaContrasena").type;
    var confirmPassword = document.getElementById("txtConfirmaContrasena").type;

    if (newPassword == "text") {
        document.getElementById("txtNuevaContrasena").type = "password";
        document.getElementById("verReContrasenas").innerHTML = "Ver contraseña";

    } else {
        document.getElementById("txtNuevaContrasena").type = "text";
        document.getElementById("verReContrasenas").innerHTML = "Ocultar contraseña";
    }

    if (confirmPassword == "text") {
        document.getElementById("txtConfirmaContrasena").type = "password";
        document.getElementById("verReContrasenas").innerHTML = "Ver contraseña";

    } else {
        document.getElementById("txtConfirmaContrasena").type = "text";
        document.getElementById("verReContrasenas").innerHTML = "Ocultar contraseña";
    }

}

function CambiarTextMode() {
    var password = document.getElementById("txtPassword").type;

    if (password == "text") {
        document.getElementById("txtPassword").type = "password";
        document.getElementById("lblVerContrasena").innerHTML = "Ver contraseña";
    }
    else {
        document.getElementById("txtPassword").type = "text";
        document.getElementById("lblVerContrasena").innerHTML = "Ocultar contraseña";
    }
}



$(document).ready(function () {
    //Horizontal Tab
    $('#parentHorizontalTab').easyResponsiveTabs({
        type: 'default', //Types: default, vertical, accordion
        width: 'auto', //auto or any width like 600px
        fit: true, // 100% fit in a container
        tabidentify: 'hor_1', // The tab groups identifier
        activate: function (event) { // Callback function if tab is switched
            var $tab = $(this);
            var $info = $('#nested-tabInfo');
            var $name = $('span', $info);
            $name.text($tab.text());
            $info.show();
        }
    });

    // Child Tab
    $('#ChildVerticalTab_1').easyResponsiveTabs({
        type: 'vertical',
        width: 'auto',
        fit: true,
        tabidentify: 'ver_1', // The tab groups identifier
        activetab_bg: '#ffffff', // background color for active tabs in this group
        inactive_bg: '#777777', // background color for inactive tabs in this group
        active_border_color: '#c1c1c1', // border color for active tabs heads in this group
        active_content_border_color: '#ffffff' // border color for active tabs contect in this group so that it matches the tab head border
    });

    // Child Tab
    $('#ChildVerticalTab_2').easyResponsiveTabs({
        type: 'vertical',
        width: 'auto',
        fit: true,
        tabidentify: 'ver_1', // The tab groups identifier
        activetab_bg: '#ffffff', // background color for active tabs in this group
        inactive_bg: '#777777', // background color for inactive tabs in this group
        active_border_color: '#c1c1c1', // border color for active tabs heads in this group
        active_content_border_color: '#ffffff' // border color for active tabs contect in this group so that it matches the tab head border
    });

    /*Scrip ventana modal*/
    $('#exampleModalCenter').on('shown.bs.modal', function () {
        $('#myInput').trigger('focus')
    })

    $(".flexnav").flexNav();
    //$.noConflict();
});


function inicioSesion() {
    var usuario = document.getElementById("txtUsuario").value;
    var password = document.getElementById("txtPassword").value;
    document.getElementById("btnEntrar").disabled = true;

    if (usuario.trim() == "") {
        document.getElementById("lblTextoMensaje").innerHTML = "Favor de ingresar tu usuario.";
        document.getElementById("pnlMensaje").style.display = 'block';
        document.getElementById("btnEntrar").disabled = false;

    } else if (password.trim() == "") {
        document.getElementById("lblTextoMensaje").innerHTML = "Favor de ingresar tu contraseña.";
        document.getElementById("pnlMensaje").style.display = 'block';
        document.getElementById("btnEntrar").disabled = false;
    } else {

        if (window.btoa) // Internet Explorer 10 and above  
            password = btoa(password);
        else {
            // Cross-Browser Method (compressed)
            // Create Base64 Object  
            var Base64 = { _keyStr: "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/=", encode: function (e) { var t = ""; var n, r, i, s, o, u, a; var f = 0; e = Base64._utf8_encode(e); while (f < e.length) { n = e.charCodeAt(f++); r = e.charCodeAt(f++); i = e.charCodeAt(f++); s = n >> 2; o = (n & 3) << 4 | r >> 4; u = (r & 15) << 2 | i >> 6; a = i & 63; if (isNaN(r)) { u = a = 64 } else if (isNaN(i)) { a = 64 } t = t + this._keyStr.charAt(s) + this._keyStr.charAt(o) + this._keyStr.charAt(u) + this._keyStr.charAt(a) } return t }, decode: function (e) { var t = ""; var n, r, i; var s, o, u, a; var f = 0; e = e.replace(/[^A-Za-z0-9+/=]/g, ""); while (f < e.length) { s = this._keyStr.indexOf(e.charAt(f++)); o = this._keyStr.indexOf(e.charAt(f++)); u = this._keyStr.indexOf(e.charAt(f++)); a = this._keyStr.indexOf(e.charAt(f++)); n = s << 2 | o >> 4; r = (o & 15) << 4 | u >> 2; i = (u & 3) << 6 | a; t = t + String.fromCharCode(n); if (u != 64) { t = t + String.fromCharCode(r) } if (a != 64) { t = t + String.fromCharCode(i) } } t = Base64._utf8_decode(t); return t }, _utf8_encode: function (e) { e = e.replace(/rn/g, "n"); var t = ""; for (var n = 0; n < e.length; n++) { var r = e.charCodeAt(n); if (r < 128) { t += String.fromCharCode(r) } else if (r > 127 && r < 2048) { t += String.fromCharCode(r >> 6 | 192); t += String.fromCharCode(r & 63 | 128) } else { t += String.fromCharCode(r >> 12 | 224); t += String.fromCharCode(r >> 6 & 63 | 128); t += String.fromCharCode(r & 63 | 128) } } return t }, _utf8_decode: function (e) { var t = ""; var n = 0; var r = c1 = c2 = 0; while (n < e.length) { r = e.charCodeAt(n); if (r < 128) { t += String.fromCharCode(r); n++ } else if (r > 191 && r < 224) { c2 = e.charCodeAt(n + 1); t += String.fromCharCode((r & 31) << 6 | c2 & 63); n += 2 } else { c2 = e.charCodeAt(n + 1); c3 = e.charCodeAt(n + 2); t += String.fromCharCode((r & 15) << 12 | (c2 & 63) << 6 | c3 & 63); n += 3 } } return t } }            // Encode the String  
            password = Base64.encode(unescape(encodeURIComponent(password)));
        }
        $(document).ready(function () {
            $.ajax({
                type: 'POST',
                contentType: 'application/json;charset=utf-8',
                beforeSend: function (xhr) {
                    xhr.setRequestHeader("Authorization", "Basic");
                    $("#gifCocaCola").show();
                },
                url: 'Servicios/LoginService.asmx/inicioSesion',
                dataType: 'json',
                data: JSON.stringify({ origen: getOrigen(), user: usuario, password: password }),
                success: function (data) {
                    switch (data.d) {
                        case "01":
                            location.href = "./WfCentroDeNotificaciones.aspx?accion=3";
                            break
                        case "02":
                            location.href = "./WfMenu.aspx";
                            break;
                        case "04":
                            document.getElementById("lblTextoMensaje").innerHTML = "Favor de validar tu usuario y/o contraseña.";
                            document.getElementById("pnlMensaje").style.display = 'block';
                            document.getElementById("btnEntrar").disabled = false;
                            break;
                        case "103":
                            document.getElementById("lblTextoMensaje").innerHTML = "Has excedido el número de intentos, favor de acceder en 24 hrs.";
                            document.getElementById("pnlMensaje").style.display = 'block';
                            document.getElementById("btnEntrar").disabled = false;
                            break;
                        case "110":
                            document.getElementById("lblTextoMensaje").innerHTML = "Usuario inactivo, favor de contactar a tu administrador.";
                            document.getElementById("pnlMensaje").style.display = 'block';
                            document.getElementById("btnEntrar").disabled = false;
                            break;
                        case "111":
                            document.getElementById("lblTextoMensaje").innerHTML = "Usuario bloqueado, favor de contactar a tu administrador.";
                            document.getElementById("pnlMensaje").style.display = 'block';
                            document.getElementById("btnEntrar").disabled = false;
                            break;
                        case "120":
                            document.getElementById("lblTextoMensaje").innerHTML = "Tu contraseña vencerá en 24 horas, favor de restablecerla.";
                            document.getElementById("pnlMensaje").style.display = 'block';
                            document.getElementById("btnEntrar").disabled = false;
                            break;
                        case "121":
                            document.getElementById("lblTextoMensaje").innerHTML = "Hoy es la fecha límite para restablecer tu contraseña.";
                            document.getElementById("pnlMensaje").style.display = 'block';
                            document.getElementById("btnEntrar").disabled = false;
                            break;
                        case "122":
                            document.getElementById("lblTextoMensaje").innerHTML = "Hoy es la fecha límite para restablecer tu contraseña.";
                            document.getElementById("pnlMensaje").style.display = 'block';
                            document.getElementById("btnEntrar").disabled = false;
                            break;
                        case "123":
                            document.getElementById("lblTextoMensaje").innerHTML = "Favor de validar tu usuario y/o contraseña.";
                            document.getElementById("pnlMensaje").style.display = 'block';
                            document.getElementById("captcha").style.display = 'block';
                            document.getElementById("btnEntrar").disabled = false;
                            break;
                        case "124":
                            document.getElementById("pnlLogin").style.display = 'none';
                            document.getElementById("PnlCambioContrasena").style.display = 'block';
                            document.getElementById("pnlMensaje").style.display = 'none';
                            document.getElementById("btnEntrar").disabled = false;
                            document.getElementById("txtUsuarioNewPassword").value = document.getElementById("txtUsuario").value;
                            break;
                        case null:
                            document.getElementById("lblTextoMensaje").innerHTML = "Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.";
                            document.getElementById("pnlMensaje").style.display = 'block';
                            document.getElementById("btnEntrar").disabled = false;
                            break;
                        default:
                            if (data.d.length < 300) {
                                document.getElementById('cambioEstilo').style.height = '60px';
                            } else {
                                document.getElementById('cambioEstilo').style.height = '300px';
                            }
                            document.getElementById("lblAvisoPrivacidad").innerHTML = data.d;
                            document.getElementById("PnlAvisoPrivacidad").style.display = 'block';
                            document.getElementById("btnEntrar").disabled = false;
                            break;
                    }
                },
                error: function (err) {
                    document.getElementById("lblTextoMensaje").innerHTML = "Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.";
                    document.getElementById("pnlMensaje").style.display = 'block';
                    document.getElementById("btnEntrar").disabled = false;
                },
                complete: function (data) {
                    $("#gifCocaCola").hide();
                }
            });
        });

    }
}

function aceptoAvisoPrivacidad() {
    document.getElementById("txtUsuarioNewPassword").value = document.getElementById("txtUsuario").value;
    var usuario = document.getElementById("txtUsuario").value;
    var password = document.getElementById("txtPassword").value;
    $(document).ready(function () {
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
                $("#gifCocaCola").show();
            },
            url: 'Servicios/LoginService.asmx/aceptoAvisoPrivacidad',
            dataType: 'json',
            data: JSON.stringify({ origen: getOrigen(), user: usuario, password: password }),
            success: function (data) {
                if (data.d == "1") {
                    document.getElementById("pnlLogin").style.display = 'none';
                    document.getElementById("PnlCambioContrasena").style.display = 'block';
                    document.getElementById("pnlMensaje").style.display = 'none';
                    document.getElementById("btnEntrar").disabled = false;
                }
            },
            error: function (err) {
                document.getElementById("lblTextoMensaje").innerHTML = "Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.";
                document.getElementById("pnlMensaje").style.display = 'block';
                document.getElementById("btnEntrar").disabled = false;
            },
            complete: function (data) {
                $("#gifCocaCola").hide();
            }
        });
    });

}

function lasContraseñasIguales(contrasena, confirContrasena) {
    if (contrasena != confirContrasena) {
        document.getElementById("lblTextoMensaje").innerHTML = "Las contraseñas no coinciden, favor de verificar la información.";
        document.getElementById("pnlMensaje").style.display = 'block';
        return false;
    } else {
        return true;
    }
}

function recuperaContrasena(contrasena, confirContrasena, codigo) {
    if ("" == contrasena) {
        document.getElementById("lblTextoMensajeRe").innerHTML = "Favor de ingresar tu nueva contraseña.";
        document.getElementById("pnlMensajeRe").style.display = 'block';
        document.getElementById("valorOcultar").value = "false";
    } else if ("" == confirContrasena) {
        document.getElementById("lblTextoMensajeRe").innerHTML = "Favor de confirmar contraseña.";
        document.getElementById("pnlMensajeRe").style.display = 'block';
        document.getElementById("valorOcultar").value = "false";
    } else if (contrasena != confirContrasena) {
        document.getElementById("lblTextoMensajeRe").innerHTML = "Las contraseñas no coinciden, favor de verificar la información.";
        document.getElementById("pnlMensajeRe").style.display = 'block';
        document.getElementById("valorOcultar").value = "false";
    } else {

        if (window.btoa) { // Internet Explorer 10 and above  
            contrasena = btoa(contrasena);
        } else {

            var Base64 = {
                _keyStr: "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/=", encode: function (e) { var t = ""; var n, r, i, s, o, u, a; var f = 0; e = Base64._utf8_encode(e); while (f < e.length) { n = e.charCodeAt(f++); r = e.charCodeAt(f++); i = e.charCodeAt(f++); s = n >> 2; o = (n & 3) << 4 | r >> 4; u = (r & 15) << 2 | i >> 6; a = i & 63; if (isNaN(r)) { u = a = 64 } else if (isNaN(i)) { a = 64 } t = t + this._keyStr.charAt(s) + this._keyStr.charAt(o) + this._keyStr.charAt(u) + this._keyStr.charAt(a) } return t }, decode: function (e) { var t = ""; var n, r, i; var s, o, u, a; var f = 0; e = e.replace(/[^A-Za-z0-9+/=]/g, ""); while (f < e.length) { s = this._keyStr.indexOf(e.charAt(f++)); o = this._keyStr.indexOf(e.charAt(f++)); u = this._keyStr.indexOf(e.charAt(f++)); a = this._keyStr.indexOf(e.charAt(f++)); n = s << 2 | o >> 4; r = (o & 15) << 4 | u >> 2; i = (u & 3) << 6 | a; t = t + String.fromCharCode(n); if (u != 64) { t = t + String.fromCharCode(r) } if (a != 64) { t = t + String.fromCharCode(i) } } t = Base64._utf8_decode(t); return t }, _utf8_encode: function (e) { e = e.replace(/rn/g, "n"); var t = ""; for (var n = 0; n < e.length; n++) { var r = e.charCodeAt(n); if (r < 128) { t += String.fromCharCode(r) } else if (r > 127 && r < 2048) { t += String.fromCharCode(r >> 6 | 192); t += String.fromCharCode(r & 63 | 128) } else { t += String.fromCharCode(r >> 12 | 224); t += String.fromCharCode(r >> 6 & 63 | 128); t += String.fromCharCode(r & 63 | 128) } } return t }, _utf8_decode: function (e) { var t = ""; var n = 0; var r = c1 = c2 = 0; while (n < e.length) { r = e.charCodeAt(n); if (r < 128) { t += String.fromCharCode(r); n++ } else if (r > 191 && r < 224) { c2 = e.charCodeAt(n + 1); t += String.fromCharCode((r & 31) << 6 | c2 & 63); n += 2 } else { c2 = e.charCodeAt(n + 1); c3 = e.charCodeAt(n + 2); t += String.fromCharCode((r & 15) << 12 | (c2 & 63) << 6 | c3 & 63); n += 3 } } return t }
            }
            contrasena = Base64.encode(unescape(encodeURIComponent(contrasena)));
        }
        $(document).ready(function () {
            $.ajax({
                type: 'POST',
                contentType: 'application/json;charset=utf-8',
                beforeSend: function (xhr) {
                    xhr.setRequestHeader("Authorization", "Basic");
                    $("#gifCocaCola").show();
                },
                url: 'Servicios/LoginService.asmx/recuperarContrasenaByCode',
                dataType: 'json',
                data: JSON.stringify({ origen: getOrigen(), contrasena: contrasena, codigo: codigo }),
                success: function (data) {
                    if (data.d == "01") {
                        document.getElementById("lblTextoMensajeRe").innerHTML = "La contraseña ha sido modificada satisfactoriamente.";
                        document.getElementById("pnlMensajeRe").style.display = 'block';
                        document.getElementById("valorOcultar").value = "true";
                    } else if (data.d == "06") {
                        document.getElementById("lblTextoMensajeRe").innerHTML = "El código de recuperación no existe, favor de no insertar códigos maliciosos. ";
                        document.getElementById("pnlMensajeRe").style.display = 'block';
                        document.getElementById("valorOcultar").value = "true";
                    } else if (data.d == "201") {
                        document.getElementById("lblTextoMensajeRe").innerHTML = "El código recuperación de contraseña ya expiro, favor de generar el código.";
                        document.getElementById("pnlMensajeRe").style.display = 'block';
                        document.getElementById("valorOcultar").value = "true";
                    } else if (data.d == "202") {
                        document.getElementById("lblTextoMensajeRe").innerHTML = "El código recuperación de contraseña ya ha sido utilizado, favor de generar el código.";
                        document.getElementById("pnlMensajeRe").style.display = 'block';
                        document.getElementById("valorOcultar").value = "true";
                    } else if (data.d == "203") {
                        document.getElementById("lblTextoMensajeRe").innerHTML = "La contraseña contiene valores consecutivos.";
                        document.getElementById("pnlMensajeRe").style.display = 'block';
                        document.getElementById("valorOcultar").value = "false";
                    } else if (data.d == "108") {
                        document.getElementById("lblTextoMensajeRe").innerHTML = "Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.";
                        document.getElementById("pnlMensajeRe").style.display = 'block';
                        document.getElementById("valorOcultar").value = "true";
                    } else if (data.d == "204") {
                        document.getElementById("lblTextoMensajeRe").innerHTML = "Favor de utilizar al menos una mayúscula, una minúscula, un número y alguno de los siguientes signos @_-.#,$ con una longitud entre 12 y 16 caracteres.";
                        document.getElementById("pnlMensajeRe").style.display = 'block';
                        document.getElementById("valorOcultar").value = "false";
                    } else {
                        document.getElementById("lblTextoMensajeRe").innerHTML = "Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.";
                        document.getElementById("pnlMensajeRe").style.display = 'block';
                        document.getElementById("valorOcultar").value = "true";
                    }
                },
                error: function (err) {
                    document.getElementById("lblTextoMensajeRe").innerHTML = "Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.";
                    document.getElementById("pnlMensajeRe").style.display = 'block';
                    document.getElementById("valorOcultar").value = "true";
                    document.getElementById("btnEntrar").disabled = false;
                },
                complete: function (data) {
                    $("#gifCocaCola").hide();
                }
            });
        });
    }
}

function getOrigen() {
    var origen = window.location.href;
    origen = origen.indexOf("Socios") > -1 ? "Colaborador" : "Staff";

    return origen;
}

function ocultaMensaje() {
    document.getElementById("pnlMensaje").style.display = 'none';
}

function ocultaMensajeRE() {
    document.getElementById("pnlMensajeRe").style.display = 'none';
}

function showLoginPanel() {
    document.getElementById("pnlLogin").style.display = 'block';
    document.getElementById("loginh").innerText = 'Accede con tus credenciales';
    document.getElementById("pnlOlvidaste").style.display = 'none';
    document.getElementById("correoElectronico").value = '';

}

function ocultarReMostrarLogin() {
    var string = document.getElementById("valorOcultar").value;
    if (string.indexOf("true") != -1) {
        document.getElementById("pnlLogin").style.display = 'block';
        document.getElementById("pnlRecuperacionContrasena").style.display = 'none';
        document.getElementById("loginh").innerText = 'Accede con tus credenciales';
    }
}

function cambiaContrasena() {
    var usuario = document.getElementById("txtUsuarioNewPassword").value;
    var password = document.getElementById("txtNewPassword").value;
    var confirmPassword = document.getElementById("txtNewPasswordConfirm").value;
    document.getElementById("cambioContrasena").disabled = true;

    if (usuario.trim() == "") {
        document.getElementById("lblTextoMensaje").innerHTML = "Favor de ingresar tu usuario.";
        document.getElementById("pnlMensaje").style.display = 'block';
        document.getElementById("cambioContrasena").disabled = false;
    } else if (password.trim() == "") {
        document.getElementById("lblTextoMensaje").innerHTML = "Favor de ingresar tu nueva contraseña.";
        document.getElementById("pnlMensaje").style.display = 'block';
        document.getElementById("cambioContrasena").disabled = false;
    } else if (confirmPassword.trim() == "") {
        document.getElementById("lblTextoMensaje").innerHTML = "Favor de confirmar contraseña.";
        document.getElementById("pnlMensaje").style.display = 'block';
        document.getElementById("cambioContrasena").disabled = false;
    } else if (password.trim() != confirmPassword.trim()) {
        document.getElementById("lblTextoMensaje").innerHTML = "Las contraseñas no coinciden, favor de verificar la información";
        document.getElementById("pnlMensaje").style.display = 'block';
        document.getElementById("cambioContrasena").disabled = false;
    } else if (usuario.trim() == password.trim()) {
        document.getElementById("lblTextoMensaje").innerHTML = "Favor de utilizar al menos una mayúscula, una minúscula, un número y alguno de los siguientes signos @_-.#,$ con una longitud entre 12 y 16 caracteres.";
        document.getElementById("pnlMensaje").style.display = 'block';
        document.getElementById("cambioContrasena").disabled = false;
    } else {

        for (var i = 0; i < patrones.length; i++) {

            if (password == patrones[i]) {
                document.getElementById("lblTextoMensaje").innerHTML = "Favor de utilizar al menos una mayúscula, una minúscula, un número y alguno de los siguientes signos @_-.#,$ con una longitud entre 12 y 16 caracteres.";
                document.getElementById("pnlMensaje").style.display = 'block';
                document.getElementById("cambioContrasena").disabled = false;
                return;
            }
        }

        if (window.btoa) { // Internet Explorer 10 and above  
            password = btoa(password);
            confirmPassword = btoa(confirmPassword);
        } else {
            // Cross-Browser Method (compressed)
            // Create Base64 Object  
            var Base64 = {
                _keyStr: "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/=", encode: function (e) { var t = ""; var n, r, i, s, o, u, a; var f = 0; e = Base64._utf8_encode(e); while (f < e.length) { n = e.charCodeAt(f++); r = e.charCodeAt(f++); i = e.charCodeAt(f++); s = n >> 2; o = (n & 3) << 4 | r >> 4; u = (r & 15) << 2 | i >> 6; a = i & 63; if (isNaN(r)) { u = a = 64 } else if (isNaN(i)) { a = 64 } t = t + this._keyStr.charAt(s) + this._keyStr.charAt(o) + this._keyStr.charAt(u) + this._keyStr.charAt(a) } return t }, decode: function (e) { var t = ""; var n, r, i; var s, o, u, a; var f = 0; e = e.replace(/[^A-Za-z0-9+/=]/g, ""); while (f < e.length) { s = this._keyStr.indexOf(e.charAt(f++)); o = this._keyStr.indexOf(e.charAt(f++)); u = this._keyStr.indexOf(e.charAt(f++)); a = this._keyStr.indexOf(e.charAt(f++)); n = s << 2 | o >> 4; r = (o & 15) << 4 | u >> 2; i = (u & 3) << 6 | a; t = t + String.fromCharCode(n); if (u != 64) { t = t + String.fromCharCode(r) } if (a != 64) { t = t + String.fromCharCode(i) } } t = Base64._utf8_decode(t); return t }, _utf8_encode: function (e) { e = e.replace(/rn/g, "n"); var t = ""; for (var n = 0; n < e.length; n++) { var r = e.charCodeAt(n); if (r < 128) { t += String.fromCharCode(r) } else if (r > 127 && r < 2048) { t += String.fromCharCode(r >> 6 | 192); t += String.fromCharCode(r & 63 | 128) } else { t += String.fromCharCode(r >> 12 | 224); t += String.fromCharCode(r >> 6 & 63 | 128); t += String.fromCharCode(r & 63 | 128) } } return t }, _utf8_decode: function (e) { var t = ""; var n = 0; var r = c1 = c2 = 0; while (n < e.length) { r = e.charCodeAt(n); if (r < 128) { t += String.fromCharCode(r); n++ } else if (r > 191 && r < 224) { c2 = e.charCodeAt(n + 1); t += String.fromCharCode((r & 31) << 6 | c2 & 63); n += 2 } else { c2 = e.charCodeAt(n + 1); c3 = e.charCodeAt(n + 2); t += String.fromCharCode((r & 15) << 12 | (c2 & 63) << 6 | c3 & 63); n += 3 } } return t }
            }            // Encode the String  
            password = Base64.encode(unescape(encodeURIComponent(password)));
            confirmPassword = Base64.encode(unescape(encodeURIComponent(confirmPassword)));
        }

        $(document).ready(function () {
            $.ajax({
                type: 'POST',
                contentType: 'application/json;charset=utf-8',
                beforeSend: function (xhr) {
                    xhr.setRequestHeader("Authorization", "Basic");
                    $("#gifCocaCola").show();
                },
                url: 'Servicios/LoginService.asmx/cambiarContrasena',
                dataType: 'json',
                data: JSON.stringify({ origen: getOrigen(), user: usuario, password: password, confirmPassword: confirmPassword }),
                success: function (data) {
                    switch (data.d) {
                        case "01":
                            location.href = "./WfCentroDeNotificaciones.aspx?accion=3";
                            break;
                        case "02":
                            location.href = "./WfMenu.aspx";
                            break;
                        case "03":
                            document.getElementById("lblTextoMensaje").innerHTML = "Favor de utilizar al menos una mayúscula, una minúscula, un número y alguno de los siguientes signos @_-.#,$ con una longitud entre 12 y 16 caracteres.";
                            document.getElementById("pnlMensaje").style.display = 'block';
                            document.getElementById("cambioContrasena").disabled = false;
                            break;
                        default:
                            document.getElementById("lblTextoMensaje").innerHTML = "Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.";
                            document.getElementById("pnlMensaje").style.display = 'block';
                            document.getElementById("cambioContrasena").disabled = false;
                            break;
                    }
                },
                error: function (err) {
                    document.getElementById("lblTextoMensaje").innerHTML = "Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.";
                    document.getElementById("pnlMensaje").style.display = 'block';
                    document.getElementById("cambioContrasena").disabled = false;
                },
                complete: function (data) {
                    $("#gifCocaCola").hide();
                }
            });
        });

    }
}

function olvidasteContrasena() {
    document.getElementById("pnlLogin").style.display = 'none';
    document.getElementById("loginh").innerText = 'Recuperación de contraseña';
    document.getElementById("pnlOlvidaste").style.display = 'block';
}

function regresarInicioSesion() {
    document.getElementById("pnlLogin").style.display = 'block';
    document.getElementById("loginh").innerText = 'Accede con tus credenciales';
    document.getElementById("pnlOlvidaste").style.display = 'none';
}

function enviarCorrreo() {
    var usuarioAcceso = document.getElementById("txtUsuarioRecuperarContrasenia").value;
    var correo = document.getElementById("correoElectronico").value;

    if (usuarioAcceso.trim() == "") {
        document.getElementById("lblTextoMensaje").innerHTML = "Favor de ingresar tu usuario.";
        document.getElementById("pnlMensaje").style.display = 'block';
        document.getElementById("correoElectronico").value = '';
        document.getElementById("btnEntrarRecuperar").disabled = false;
    } else if (correo.trim() == "") {
        document.getElementById("lblTextoMensaje").innerHTML = "Favor de ingresar tu correo electrónico.";
        document.getElementById("pnlMensaje").style.display = 'block';
        document.getElementById("correoElectronico").value = '';
        document.getElementById("btnEntrarRecuperar").disabled = false;
    } else {
        emailRegex = /^[-\w.%+]{1,64}@(?:[A-Z0-9-]{1,63}\.){1,125}[A-Z]{2,63}$/i;
        if (emailRegex.test(correo)) {
            $(document).ready(function () {
                $.ajax({
                    type: 'POST',
                    contentType: 'application/json;charset=utf-8',
                    beforeSend: function (xhr) {
                        xhr.setRequestHeader("Authorization", "Basic");
                        $("#gifCocaCola").show();
                    },
                    url: 'Servicios/LoginService.asmx/enviarCorreo',
                    dataType: 'json',
                    data: JSON.stringify({ origen: getOrigen(), correo: correo, usuarioAcceso: usuarioAcceso }),
                    success: function (data) {
                        switch (data.d) {
                            case "01":
                                document.getElementById("lblTextoMensaje").innerHTML = "Se ha enviado un correo con el código de recuperación de contraseña.";
                                showLoginPanel();
                                break;
                            case "02":
                                document.getElementById("lblTextoMensaje").innerHTML = "Ya cuenta con un código válido para la recuperación de contraseña";
                                showLoginPanel();
                                break;
                            case "03":
                                //error al insertar
                                document.getElementById("lblTextoMensaje").innerHTML = "Tu información no pudo ser procesada, favor de contactar a tu administrador.";
                            case "04":
                                //error al actualizar
                                document.getElementById("lblTextoMensaje").innerHTML = "Tu información no pudo ser procesada, favor de contactar a tu administrador.";
                            case "05":
                                document.getElementById("lblTextoMensaje").innerHTML = "Favor de validar tu usuario y/o correo.";
                                break;
                            default:
                                document.getElementById("lblTextoMensaje").innerHTML = "Tu información no pudo ser procesada, favor de contactar a tu administrador.";
                        }

                        document.getElementById("pnlMensaje").style.display = 'block';
                        document.getElementById("txtUsuarioRecuperarContrasenia").value = '';
                        document.getElementById("correoElectronico").value = '';
                        document.getElementById("btnEntrar").disabled = false;
                    },
                    error: function (err) {
                        document.getElementById("lblTextoMensaje").innerHTML = "Tu información no pudo ser procesada, favor de contactar a tu administrador.";
                        document.getElementById("pnlMensaje").style.display = 'block';
                        document.getElementById("txtUsuarioRecuperarContrasenia").value = '';
                        document.getElementById("correoElectronico").value = '';
                        document.getElementById("btnEntrarRecuperar").disabled = false;
                    },
                    complete: function (data) {
                        $("#gifCocaCola").hide();
                    }
                });
            });


        } else {
            document.getElementById("lblTextoMensaje").innerHTML = "La dirección de correo no es válida.";
            document.getElementById("pnlMensaje").style.display = 'block';
            document.getElementById("correoElectronico").value = '';
            document.getElementById("btnEntrarRecuperar").disabled = false;
        }
    }
}



function GeneraPDF() {

    $(document).ready(function () {
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
                $("#gifCocaCola").show();
            },
            url: 'Servicios/LoginService.asmx/generaPDFPrueba',
            dataType: 'json',
            data: JSON.stringify({}),
            success: function (data) {
                switch (data.d) {
                    case "01":
                        document.getElementById("lblTextoMensaje").innerHTML = "Entrando a Metodo que abre PDF.";
                        document.getElementById("pnlMensaje").style.display = 'block';
                        break;
                }
            },
            error: function (err) {
                document.getElementById("lblTextoMensaje").innerHTML = "Tu información no pudo ser procesada, favor de contactar a tu administrador.";
                document.getElementById("pnlMensaje").style.display = 'block';
            },
            complete: function (data) {
                $("#gifCocaCola").hide();
            }
        });
    });
}

function verifyRecaptcha() {

    var response = grecaptcha.getResponse();
    if (document.getElementById("captcha").style.display == "block") {
        if (response.length > 0) {
            inicioSesion();
        } else {
            document.getElementById("lblTextoMensaje").innerHTML = "Es necesario seleccionar el captcha.";
            document.getElementById("pnlMensaje").style.display = 'block';
        }
    } else {
        inicioSesion();
    }
}

function enviaCorreoMasivo(tipoEnvio) {
    document.getElementById("enviaCorreoMasivo").style.display = "none";
    $.ajax({
        type: 'POST',
        contentType: 'application/json;charset=utf-8',
        beforeSend: function (xhr) {
            xhr.setRequestHeader("Authorization", "Basic");
            $("#gifCocaCola").show();
        },
        url: 'Servicios/LoginService.asmx/enviarCorreoMasivo',
        dataType: 'json',
        data: JSON.stringify({ idEmpresa: "2", tipoEnvio: tipoEnvio }),
        success: function (data) {
            $("#gifCocaCola").hide();
        },
        error: function (err) {
            document.getElementById("lblTextoMensaje").innerHTML = "Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.";
            document.getElementById("pnlMensaje").style.display = 'block';
            document.getElementById("btnEntrar").disabled = false;
        }

    });
}

