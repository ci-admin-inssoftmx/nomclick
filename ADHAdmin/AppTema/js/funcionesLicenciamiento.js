const LICENCIAMIENTO_TYPE_REQUEST = 'POST';
const LICENCIAMIENTO_CONTENT_TYPE = 'application/json;charset=utf-8';
const LICENCIAMIENTO_AUTHORIZATION = 'Authorization';
const LICENCIAMIENTO_BASIC = 'Basic';
const LICENCIAMIENTO_DATA_TYPE = 'json';
const LICENCIAMIENTO_CURSOR_STYLE = "style=cursor:pointer;";
const LICENCIAMIENTO_RUTA_ICONO_CONSULTA = 'AppTema/images/icon-consulta.png';
const LICENCIAMIENTO_URL_OBTENER_SUBEMPRESAS = 'Servicios/ServiceLicenciamiento.asmx/obtenerLicenciasPorSubEmpresas';
const LICENCIAMIENTO_URL_OBTENER_CORPORATIVOS = 'Servicios/ServiceLicenciamiento.asmx/obtenerLicenciasPorEmpresaCorporativo';


const LICENCIAMIENTO_URL_OBTENER_CENTROS_DE_TRABAJO = 'Servicios/ServiceLicenciamiento.asmx/obtenerLicenciasPorCentrosDeTrabajo';
const LICENCIAMIENTO_DISPLAY_BLOCK = "block";
const LICENCIAMIENTO_DISPLAY_NONE = "none";

var globalPanelLicenciamietoTablaCentroTrabajo = document.getElementById("panelLicenciamietoTablaCentroTrabajo");
var globalPanelLicenciamietoTablaSubempresas = document.getElementById("panelLicenciamietoTablaSubempresas");
var jqueryTablaLicenciamientoSubEmpresas = $("#tablaLicenciamientoSubEmpresas");
var jqueryTablaLicenciamientoEmpresasSindicato = $("#tablaLicenciamientoEmpresasSindicato");
var jqueryTablaLicenciamientoCentroTrabajo = $("#tablaLicenciamientoCentroTrabajo");
var globalPanelLicenciamietoTablaSindicato = document.getElementById("panelLicenciamietoTablaSindicato");
var globalLblEmpresaFiltro = document.getElementById('lblEmpresaFiltro');


/* Funcion que se llama desde el WfLicenciamiento e inicia 
las configuraciones necesarias para el modulo.*/
function fn_iniciaFuncionesModuloLicenciamiento() {
    doAjax.filtroEmpresa(function () {
        if (globalEsInstanciaSindicato) {
            obtenerTipoAccesoSesion();
            
        } else {
            globalDdlEmpresa.selectedIndex = 1;
            globalDdlEmpresa.disabled = true;
            fn_obtenerLicenciamientoSubEmpresa();    
        }

       
    });
    fn_iniciaTablasLicenciamiento();
    fn_configuracionesTablaLiencias();
}


function fn_configuracionesTablaLiencias() {
    let tableSindicato = jqueryTablaLicenciamientoEmpresasSindicato.DataTable();
    $('#tablaLicenciamientoEmpresasSindicato tbody').on('click', 'tr', function () {
        if (!$(this).hasClass('selected')) {
            tableSindicato.$('tr.selected').removeClass('selected');
            $(this).addClass('selected');
        }
    });

    let tableEmpresa = jqueryTablaLicenciamientoSubEmpresas.DataTable();
    $('#tablaLicenciamientoSubEmpresas tbody').on('click', 'tr', function () {
        if (!$(this).hasClass('selected')) {
            tableEmpresa.$('tr.selected').removeClass('selected');
            $(this).addClass('selected');
        }
    });

}

/* Funcion que se encarga de procesar la respuesta de una petición ajax para 
poblar  la tabla "tablaLicenciamientoSubEmpresas" */
function fn_obtenerLicenciamientoSubEmpresa() {
    var idEmpresa = globalDdlEmpresa.value;
    if (idEmpresa > 0) {
        jqueryTablaLicenciamientoSubEmpresas.DataTable().clear().draw();

        doAjax.call(settings = {
            url: LICENCIAMIENTO_URL_OBTENER_SUBEMPRESAS
        },
        params = { idEmpresa: idEmpresa },
        function success(response) {
            if (response != null && response.d != null && response.d.length > 0) {
                response.d.forEach(function (subempresa) {
                    jqueryTablaLicenciamientoSubEmpresas.dataTable().fnAddData([
                        subempresa.descEmpresa,
                        fn_vaidaLicenciasAsignadas(subempresa),
                        fn_licenciamientoValidaBajoDemanda(subempresa),
                        subempresa.descEstatus,
                        fn_generaImagenConsultaLicenciamiento(subempresa)]);
                });
            }

            fn_mostrarTablaLicenciamientoSubEmpresas();
        },
        function complete(response) { },
        showLoading = true);
    } else {
        globalPanelLicenciamietoTablaSubempresas.style.display = LICENCIAMIENTO_DISPLAY_NONE;
        globalPanelLicenciamietoTablaCentroTrabajo.style.display = LICENCIAMIENTO_DISPLAY_NONE;

    }
}

/**
* Recupera de sesion el tipo de acceso.
*/
function obtenerTipoAccesoSesion() {
    doAjax.call(settings = {
        url: 'Servicios/ServiceUsuarios.asmx/obtenerTipoAccesoSesion'
    },
    params = {},
    function success(response) {
        var tipoAcceso = response.d;
        if (tipoAcceso != "Master") {
          
            globalDdlEmpresa.disabled = true;
            globalLblEmpresaFiltro.innerHTML = 'Empresa';
           
        } else {
            globalLblEmpresaFiltro.innerHTML = 'Empresas corporativas:';
            
            globalDdlEmpresa.selectedIndex = 0;
            globalDdlEmpresa.disabled = false;
        }
        fn_obtenerLicenciamientoEmpresaSindicato();
    },
    function complete(response) { },
    showLoading = false);
}


/* Funcion que se encarga de procesar la respuesta de una petición ajax para 
poblar  la tabla "tablaLicenciamientoSubEmpresas" */
function fn_obtenerLicenciamientoEmpresaSindicato() {
    var idEmpresa = globalDdlEmpresa.value;

        jqueryTablaLicenciamientoEmpresasSindicato.DataTable().clear().draw();

        doAjax.call(settings = {
            url: LICENCIAMIENTO_URL_OBTENER_CORPORATIVOS
        },
        params = { idEmpresa: idEmpresa },
        function success(response) {
            if (response != null && response.d != null) {
                response.d.forEach(function (subempresa) {
                    
                    jqueryTablaLicenciamientoEmpresasSindicato.dataTable().fnAddData([
                        subempresa.descEmpresa,
                        subempresa.descSubEmpresa,
                        fn_vaidaLicenciasAsignadas(subempresa),
                        fn_licenciamientoValidaBajoDemanda(subempresa),
                        subempresa.descEstatus,
                        fn_generaImagenConsultaLicenciamiento(subempresa)]);
                });
            }

            fn_mostrarTablaLicenciamientoEmpresaSindicato();
        },
        function complete(response) { },
        showLoading = true);
}

/* Funcion que muestra la primera tabla de licencias por empresa.*/
function fn_mostrarTablaLicenciamientoSubEmpresas() {
    globalPanelLicenciamietoTablaSubempresas.style.display = LICENCIAMIENTO_DISPLAY_BLOCK;
}

/* Funcion que muestra la primera tabla de licencias por empresa.*/
function fn_mostrarTablaLicenciamientoEmpresaSindicato() {
    globalPanelLicenciamietoTablaSindicato.style.display = LICENCIAMIENTO_DISPLAY_BLOCK;
}

/* Funcion que genera codigo html para mostar una imagen.*/
function fn_generaImagenConsultaLicenciamiento(subempresa) {
    return "<span " + LICENCIAMIENTO_CURSOR_STYLE + "><img src='" + LICENCIAMIENTO_RUTA_ICONO_CONSULTA +
        "' id='" + subempresa.idEmpresa + "' onclick='fn_licenciamientoConsultaSubempresa("
        + subempresa.idEmpresa + ");'> </span>"
}

/* Funcion que valida si la empresa tiene un plan de licencias de tipo 'Bajo Demanda'*/
function fn_licenciamientoValidaBajoDemanda(subempresas) {
    return subempresas.esBajoDemanda ? 'SI' : 'NO';
}
function fn_vaidaLicenciasAsignadas(subempresas) {
    let licenciamiento = '';
    if (subempresas.esBajoDemanda) {
        licenciamiento = subempresas.licenciasEnUso;
    } else {
        licenciamiento = subempresas.licenciasEnUso + '/' + subempresas.licenciasAsignadas;
    }
    return licenciamiento;
}

/* Funcion que se encarga de procesar la respuesta de una petición ajax para 
poblar  la tabla "tablaLicenciamientoCentroTrabajo" */
function fn_licenciamientoConsultaSubempresa(idEmpresa) {
    jqueryTablaLicenciamientoCentroTrabajo.DataTable().clear().draw();

    doAjax.call(settings = {
        url: LICENCIAMIENTO_URL_OBTENER_CENTROS_DE_TRABAJO
    },
    params = { idEmpresa: idEmpresa },
    function success(response) {
        if (response != null && response.d != null) {
            response.d.forEach(function (centroTrabajo) {
                jqueryTablaLicenciamientoCentroTrabajo.dataTable().fnAddData([
                   centroTrabajo.nombreCentroDeTrabajo,
                   centroTrabajo.licenciasEnUso,
                   centroTrabajo.descEstatus
                ]);
            });
            globalPanelLicenciamietoTablaCentroTrabajo.style.display = LICENCIAMIENTO_DISPLAY_BLOCK;
        }
    },
    function complete(response) { },
    showLoading = true);
}

/***************************************************************************/
/*                             SECCION TABLAS                              */
/***************************************************************************/
function fn_iniciaTablasLicenciamiento() {
    $("#tablaLicenciamientoSubEmpresas").DataTable(
  {
      dom: 'fBlrtip',
      deferRender: true,
      lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
      language: {
          "sProcessing": "Procesando...",
          "sLengthMenu": "Mostrar _MENU_ ",
          "sZeroRecords": "No se encontraron sub-empresas",
          "sEmptyTable": "Ningún dato disponible en esta tabla",
          "sInfo": "Mostrando sub-empresas del _START_ al _END_ de un total de _TOTAL_ sub-empresas",
          "sInfoEmpty": "Mostrando sub-empresas del 0 al 0 de un total de 0 sub-empresas",
          "sInfoFiltered": "(filtrado de un total de _MAX_ sub-empresas)",
          "sInfoPostFix": "",
          "sSearch": "Buscar sub-empresa:",
          "sUrl": "",
          "sInfoThousands": ",",
          "sLoadingRecords": "Cargando...",
          "oPaginate": {
              "sFirst": "Primero",
              "sLast": "Último",
              "sNext": "Siguiente",
              "sPrevious": "Anterior"
          },
          "oAria": {
              "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
              "sSortDescending": ": Activar para ordenar la columna de manera descendente"
          }
      },
      columns: [{
          "targets": 'nosort',
          "orderable": false
      },
      {
          "targets": 'nosort',
          "orderable": false
      },
      {
          "targets": 'nosort',
          "orderable": false
      },
      {
          "targets": 'nosort',
          "orderable": false
      },
      {
          "targets": 'nosort',
          "orderable": false
      }],
      order: [],
      'fnCreatedRow': function (nRow, aData, iDataIndex) {
          var a = iDataIndex + 1;
          $(nRow).attr('id', 'rowLicenciaId_' + a);
      }
  });



    $("#tablaLicenciamientoCentroTrabajo").DataTable(
     {
         dom: 'fBlrtip',
         deferRender: true,
         lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
         language: {
             "sProcessing": "Procesando...",
             "sLengthMenu": "Mostrar _MENU_ ",
             "sZeroRecords": "No se encontraron centros de trabajo",
             "sEmptyTable": "Ningún dato disponible en esta tabla",
             "sInfo": "Mostrando centros de trabajo del _START_ al _END_ de un total de _TOTAL_ centros de trabajo",
             "sInfoEmpty": "Mostrando centros de trabajo del 0 al 0 de un total de 0 centros de trabajo",
             "sInfoFiltered": "(filtrado de un total de _MAX_  centros de trabajo)",
             "sInfoPostFix": "",
             "sSearch": "Buscar  centro de trabajo:",
             "sUrl": "",
             "sInfoThousands": ",",
             "sLoadingRecords": "Cargando...",
             "oPaginate": {
                 "sFirst": "Primero",
                 "sLast": "Último",
                 "sNext": "Siguiente",
                 "sPrevious": "Anterior"
             },
             "oAria": {
                 "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                 "sSortDescending": ": Activar para ordenar la columna de manera descendente"
             }
         },
         columns: [{
             "targets": 'nosort',
             "orderable": false
         },
         {
             "targets": 'nosort',
             "orderable": false
         },
         {
             "targets": 'nosort',
             "orderable": false
         }],
         order: [],
         'fnCreatedRow': function (nRow, aData, iDataIndex) {
             var a = iDataIndex + 1;
             $(nRow).attr('id', 'rowLicenciaCentroId_' + a);
         }
     });


    $("#tablaLicenciamientoEmpresasSindicato").DataTable(
     {
         dom: 'fBlrtip',
         deferRender: true,
         lengthMenu: [[5, 10, 15, -1], [5, 10, 15, "Todos"]],
         language: {
             "sProcessing": "Procesando...",
             "sLengthMenu": "Mostrar _MENU_ ",
             "sZeroRecords": "No se encontraron empresas",
             "sEmptyTable": "Ningún dato disponible en esta tabla",
             "sInfo": "Mostrando empresas del _START_ al _END_ de un total de _TOTAL_ empresas",
             "sInfoEmpty": "Mostrando empresas del 0 al 0 de un total de 0 empresas",
             "sInfoFiltered": "(filtrado de un total de _MAX_  empresa)",
             "sInfoPostFix": "",
             "sSearch": "Buscar empresa:",
             "sUrl": "",
             "sInfoThousands": ",",
             "sLoadingRecords": "Cargando...",
             "oPaginate": {
                 "sFirst": "Primero",
                 "sLast": "Último",
                 "sNext": "Siguiente",
                 "sPrevious": "Anterior"
             },
             "oAria": {
                 "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                 "sSortDescending": ": Activar para ordenar la columna de manera descendente"
             }
         },
         columns: [{
             "targets": 'nosort',
             "orderable": false
         },
         {
             "targets": 'nosort',
             "orderable": false
         },
         {
             "targets": 'nosort',
             "orderable": false
         },
         {
             "targets": 'nosort',
             "orderable": false
         },
         {
             "targets": 'nosort',
             "orderable": false
         },
         {
             "targets": 'nosort',
             "orderable": false
         }],
         order: [],
         'fnCreatedRow': function (nRow, aData, iDataIndex) {
             var a = iDataIndex + 1;
             $(nRow).attr('id', 'rowLicenciasindicato_' + a);
         }
     });
}


/*Objeto con funciones onchage por campo.*/
var licenciamientoOnChange = {
    empresa: function () {
        fn_obtenerLicenciamientoEmpresaSindicato();
        jqueryTablaLicenciamientoCentroTrabajo.DataTable().clear().draw();
        globalPanelLicenciamietoTablaCentroTrabajo.style.display = LICENCIAMIENTO_DISPLAY_NONE;

    },
}
