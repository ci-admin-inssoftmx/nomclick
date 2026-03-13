var globalDdlEmpresa = document.getElementById('ddlEmpresa');
var globalDdlSubEmpresa = document.getElementById('ddlSubEmpresa');
var globalDdlCentroDeTrabajo = document.getElementById('ddlCentroDeTrabajo');
var globalDivSubempresa = document.getElementById('div-subEmpresa');
var globalDivLblSubempresa = document.getElementById('lblDiv-subEmpresa');

/*
* Actualmente Panel general es el unico modulo que tiene el control
* de mostrar o no la mascara, por medio de la bandera de showLoading.
* El objetivo una vez modificado el proceso de solicitudes ajax en cada modulo,
* seria eliminar el bloque de codigo de ajaxSend con el fin de permiter 
* el control de la mascara mediante la bandera de showLoading.
*/
$(document).ready(function () {
    $(this).ajaxSend(function (e, xhr, opt) {
        if (opt.url.indexOf('ServicePanelGeneral.asmx') == -1 &&
            opt.url.indexOf('ServiceNom035.asmx/registrarRespuestaPregunta') == -1 &&
            opt.url.indexOf('LoginService.asmx/validaSesion') == -1) {
            loadmask.show();
        }
    }).ajaxStop(function () {
        setTimeout(function () {
            loadmask.hide();
        }, 1000);
    });
});

var doAjax = {
    call: function (settings, params, success, complete, showLoading) {
        try {
            $.ajax({
                type: 'POST',
                contentType: 'application/json;charset=utf-8',
                beforeSend: function (xhr) {
                    xhr.setRequestHeader("Authorization", "Basic");
                },
                url: 'Servicios/LoginService.asmx/validaSesion',
                dataType: 'json',
                processData: true,
                data: JSON.stringify({}),
                success: function (response) {
                    if (response.d != null && response.d.length > 0) {
                        location.href = response.d;
                    } else {
                        doAjaxRequest.call(settings, params, success, complete, showLoading);
                    } 
                },
                error: function (response) {
                    if (response.status > 0) {
                        muestraMensajeGeneralSinBoton(globalErrorMessage);
                    }
                },
                complete: function (response) {
                    if (response.status != 200) {
                        muestraMensajeGeneralSinBoton(globalErrorMessage);                       
                    }
                }
            });
        } catch (error) {
            console.error(error);
        }
    },
    obtenerIdentificadorEmpresa: function () {
        var idEmpresa = globalDdlSubEmpresa.value;

        if (idEmpresa == 0) {
            idEmpresa = globalDdlEmpresa.value;
        }

        return idEmpresa;
    },
    filtrosPredeterminados: function (afterComplete) {
        if (afterComplete === undefined) {
            afterComplete = function () { }
        }
      
        doAjax.filtroEmpresa(function () {
            //globalDdlEmpresa.selectedIndex = 1;
            
            doAjax.filtroSubempresa({ idEmpresaPadre: globalDdlEmpresa.value }, function () {
                doAjax.filtoCentroDeTrabajo({ idEmpresa: doAjax.obtenerIdentificadorEmpresa() }, function () {
                    doAjax.seleccionarFiltros(function () {
                        afterComplete();
                    });
                });
            });
        });
    },
    filtroEmpresa: function (afterComplete) {
        if (afterComplete === undefined) {
            afterComplete = function () { }
        }
        let urlFiltro = 'Servicios/MasterService.asmx/cargaEmpresaPadre';
        let params = {};
      
        if (globalEsInstanciaSindicato) {
            urlFiltro = 'Servicios/MasterService.asmx/cargaEmpresaPadreSindicato';

            let globaltituloModulo = document.getElementById("ContentPlaceHolder1_modulo") != undefined
            && document.getElementById("ContentPlaceHolder1_modulo") != null ?
            document.getElementById("ContentPlaceHolder1_modulo").value : "";
            params = { modulo: globaltituloModulo }
        } 
        
        doAjax.call(settings = {
            
            url: urlFiltro
        },

        params = params,
        function success(response) {
            limpiarCombos(globalDdlEmpresa.id);

            if (response.d.length > 0) {
                var i = 0;
                var idValue = 0;
                response.d.forEach(function (element) {
                    
                    globalDdlEmpresa.options[(i += 1)] = new Option(element.DescEmpresa, element.IdEmpresa);
                    if (element.esEnSesion) {
                        idValue = element.IdEmpresa;
                    }
                });

                
                if (idValue > 0) {
                    globalDdlEmpresa.value = idValue;
                } else {
                    globalDdlEmpresa.selectedIndex = 1
                }

            }
        },
        function complete(response) {
            afterComplete();
        },
        showLoading = true);
    },
    filtroSubempresa: function (dataSend, afterComplete) {
        if (dataSend === undefined) {
            dataSend = { idEmpresaPadre: globalDdlEmpresa.value };
        }

        if (afterComplete === undefined) {
            afterComplete = function () {
                doAjax.filtoCentroDeTrabajo();
            }
        }

        if (dataSend.idEmpresaPadre > 0) {
            doAjax.call(settings = {
                url: 'Servicios/MasterService.asmx/cargaSubEmpresas'
            },
            params = dataSend,
            function success(response) {
                limpiarCombos(globalDdlSubEmpresa.id);

                if (response.d.length > 0) {
                    var i = 0;
                    response.d.forEach(function (element) {
                        globalDdlSubEmpresa.options[(i += 1)] = new Option(element.DescEmpresa, element.IdEmpresa);
                    });
                }

                if (dataSend.idEmpresaPadre == 0) {
                    globalDdlSubEmpresa.value = 0;
                }
            },
            function complete(response) {
                afterComplete();
            },
            showLoading = true);
        } else {
            limpiarCombos(globalDdlSubEmpresa.id);
        }
    },
    filtoCentroDeTrabajo: function (dataSend, afterComplete, allData) {
        if (dataSend === undefined) {
            dataSend = { idEmpresa: doAjax.obtenerIdentificadorEmpresa() };
        }

        if (afterComplete === undefined) {
            afterComplete = function () { }
        }

        if (dataSend.idEmpresa > 0) {
            doAjax.call(settings = {
                url: 'Servicios/ServiceCentroDeTrabajo.asmx/obtenerCentrosDeTrabajo'
            },
            params = dataSend,
            function success(response) {
                limpiarCombos(globalDdlCentroDeTrabajo.id);

                if (response.d.length > 0) {
                    var i = 0;
                    response.d.forEach(function (element) {
                        globalDdlCentroDeTrabajo.options[(i += 1)] = new Option(element.nombre, element.idCentroDeTrabajo);
                    });
                } else {
                    globalDdlCentroDeTrabajo.value = 0;
                }
            },
            function complete(response) {
                afterComplete();
            },
            showLoading = true);
        } else {
            limpiarCombos(globalDdlCentroDeTrabajo.id);
        }
    },
    seleccionarFiltros: function (afterComplete) {
        if (afterComplete === undefined) {
            afterComplete = function () { }
        }

        doAjax.call(settings = {
            url: 'Servicios/ServiceUsuarios.asmx/obtenerTipoAccesoSesion'
        },
        params = {},
        function success(response) {
            var tipoAcceso = response.d;
            var modulo = location.pathname.toString();

            if (tipoAcceso != null && tipoAcceso != "Master") {

                let globalNombreModulo = document.getElementById("ContentPlaceHolder1_modulo").value;
               
                if ((tipoAcceso == 'Staff' && modulo.indexOf('WfPoliticas.aspx') >= 0 && globalEsInstanciaSindicato)
                    || "Envio".localeCompare(globalNombreModulo) == 0 && globalEsInstanciaSindicato
                    || "Seguimiento".localeCompare(globalNombreModulo) == 0 && globalEsInstanciaSindicato) {

                    globalDivSubempresa.style.display = 'block';
                    globalDdlEmpresa.disabled = false;
                    globalDdlSubEmpresa.disabled = false;
                    globalDdlCentroDeTrabajo.disabled = false;

                }
                else {

                    if (globalDivSubempresa != undefined) {

                        globalDivSubempresa.style.display = 'none';
                    }

                    if (globalDivLblSubempresa != undefined) {
                        globalDivLblSubempresa.style.display = 'none';
                    }

                    hacerCampoNoObligatorio(globalDdlEmpresa.id);
                    hacerCampoNoObligatorio(globalDdlSubEmpresa.id);
                    hacerCampoNoObligatorio(globalDdlCentroDeTrabajo.id);

                }

                doAjax.seleccionarSubempresa(function () {
                    doAjax.seleccionarCentroDeTrabajo(function () {
                        afterComplete();
                    });
                });
            } else {
                doAjax.seleccionarSubempresa(function () {
                    if (globalDdlSubEmpresa.value == '') {
                        globalDdlSubEmpresa.value = 0;
                    }

                    doAjax.seleccionarCentroDeTrabajo(function () {
                        afterComplete();
                    });
                });
            }
        },
        function complete(response) { },
        showLoading = true);
    },
    seleccionarSubempresa: function (afterComplete) {
        if (afterComplete === undefined) {
            afterComplete = function () { }
        }

        doAjax.call(settings = {
            url: 'Servicios/MasterService.asmx/obtenerIdEmpresaSesion'
        },
        params = {},
        function success(response) {
            var idEmpresa = response.d;
            if (idEmpresa != undefined && idEmpresa > 0) {
                globalDdlSubEmpresa.value = idEmpresa;
            }
        },
        function complete(response) {
            afterComplete();
        },
        showLoading = false);
    },

    seleccionarCentroDeTrabajo: function (afterComplete) {
        if (afterComplete === undefined) {
            afterComplete = function () { }
        }

        doAjax.call(settings = {
            url: 'Servicios/MasterService.asmx/obtenerCentrosDeTrabajoSesion'
        },
        params = {},
        function success(response) {

            var centrosDeTrabajo = response.d;

            if (centrosDeTrabajo != undefined && centrosDeTrabajo.length > 0) {

                var idCentroDeTrabajo = 0;

                if (centrosDeTrabajo.length > 0) {
                    limpiarCombos(globalDdlCentroDeTrabajo.id);

                    var i = 0;
                    centrosDeTrabajo.forEach(function (ct) {

                        globalDdlCentroDeTrabajo.options[(i += 1)] = new Option(ct.nombre, ct.idCentroDeTrabajo);
                        if (ct.enSesion) {
                            idCentroDeTrabajo = ct.idCentroDeTrabajo;
                        }
                    });
                }

                globalDdlCentroDeTrabajo.value = idCentroDeTrabajo;
                globalDdlCentroDeTrabajo.onchange();
            }
        },
        function complete(response) {
            afterComplete();
        },
        showLoading = false);
    }
};

var loadmask = {
    show: function () {
        $("#gifCocaCola").show();
    },
    hide: function () {
        $("#gifCocaCola").hide();
    }
}


var doAjaxRequest = {
    call: function (settings, params, success, complete, showLoading) {
        if (settings === undefined) {
            settings = {}
        }

        settings.type = 'POST';

        if (settings.dataType === undefined) {
            settings.dataType = 'json';
        }

        switch (settings.dataType) {
            case 'json':
                settings.contentType = 'application/json;charset=utf-8';
                settings.processData = true;

                if (params === undefined) {
                    params = {};
                }

                params = JSON.stringify(params);
                break;
            case 'xml':
                settings.dataType = 'xml';
                settings.contentType = false;
                settings.processData = false;

                if (params === undefined) {
                    params = new FormData();
                }
                break;
        }

        if (success === undefined) {
            success = function (response) { }
        }

        if (complete === undefined) {
            complete = function (response) { }
        }

        try {
            $.ajax({
                type: settings.type,
                contentType: settings.contentType,
                beforeSend: function (xhr) {
                    if (showLoading) {
                        loadmask.show();
                    }

                    xhr.setRequestHeader("Authorization", "Basic");
                },
                url: settings.url,
                dataType: settings.dataType,
                processData: settings.processData,
                data: params,
                success: function (response) {
                    try {
                        success(response);
                    } catch (error) {
                        console.error(error);

                        if (showLoading) {
                            loadmask.hide();
                        }
                    }
                },
                error: function (response) {
                    if (response.status > 0) {
                        loadmask.hide();
                        complete(response);
                        muestraMensajeGeneralSinBoton(globalErrorMessage);
                    }
                },
                complete: function (response) {
                    if (response.status == 200) {
                        complete(response);
                    } else {
                        muestraMensajeGeneralSinBoton(globalErrorMessage);
                    }
                }
            });
        } catch (error) {
            console.error(error);

            if (showLoading) {
                loadmask.hide();
            }
        }
    }
}