function muestraAccionesEscalaEstres() {
    var modulo = document.getElementById("ContentPlaceHolder1_modulo").value;
    switch (modulo) {
        case "Alta":
            document.getElementById("PnlAlta").style.display = 'block';
            document.getElementById("PnlBusqueda").style.display = 'none';
            ddlEmpresa = document.getElementById('DdlEmpresa');
            break;
        case "Consulta":
            document.getElementById("PnlAlta").style.display = 'none';
            document.getElementById("PnlBusqueda").style.display = 'block';
            ddlEmpresa = document.getElementById('DdlEmpresaBusqueda');
            break;
        case "Modificaciones":
            document.getElementById("PnlAlta").style.display = 'none';
            document.getElementById("PnlBusqueda").style.display = 'block';
            ddlEmpresa = document.getElementById('DdlEmpresaBusqueda');
            break;
    }
}

function obtenerPreguntasEncuesta() {
    var i = 1;

    $(document).ready(function () {
        $.ajax({
            type: 'POST',
            contentType: 'application/json;charset=utf-8',
            beforeSend: function (xhr) {
                xhr.setRequestHeader("Authorization", "Basic");
            },
            url: 'Servicios/ServiceEscalaEstres.asmx/ObtenerPreguntasEncuesta',
            dataType: 'json',
            data: JSON.stringify({}),
            success: function (data) {
                if (data.d.length > 0) {
                    empresa.options[0] = new Option("Seleccione", "0");
                    data.d.forEach(function (element) {
                        empresa.options[i] = new Option(element.DescEmpresa, element.IdEmpresa);
                        i += 1;
                    });
                }
            },
            error: function (err) {
                muestraMensajeGeneral("Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar mas tarde.", document.getElementById("btnGuardar").disabled);
            }
        });
    });
}