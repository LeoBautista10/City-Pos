var CandadoId_FK = 0;
var VinculacionCandado = '';
var EnrollId = 0;
var EnrollStatus = false;
var pv = 0;

var _DeviceStatus =
{
    RegistrationProcess: 0,
    Enroll: 1,
    Registered: 2,
    Enrolled: 3,
    Error: 4
}

let nIntervId;
var _modalMensaje = false;
var _mostrarMensaje = false;
var _IntervaloConsultaEnroll = 5000;

var _DeviceStstusError = 'Equipo no disponible para venta.';
var _Fallo_Registro_IMEI = "No se pudo registrar el equipo en plataforma. Seleccione otro e intente nuevamente.";
var _Fallo_Comunicacion = "Hay un problema en la comunicación con el servidor.";
var _Titulo_IMEI_No_Registrado = "Enciende y configura el equipo."
var _IMEI_No_Registrado = `
<ol>
<li>
No ingreses la SIM en este proceso.
</li>
<li>
Conecta el equipo solo a WIFI.
</li>
<li>
Omite cuenta de google y apps.
</li>
</ol>
<br/>
<strong>Al completar estos pasos, dale clic a continuar.</strong>
`;
var _IMEI_ya_existe = `
<ol><li>Procede a terminar de configurar el equipo, conecta el equipo solo a WiFi, omite cuenta Google, omite copiar apps,<br/>
<strong>Importante: la SIM no la ingreses durante el proceso de configuracion.</strong></li></ol>`;

var _Solicitar_Convenio = `<ol><li>Solicite a gerencia/operaciones que le asigne el convenio correspondiente a la sucursal</li></ol>`;

var _UPLOAD_ID_EMPTY = `Error obteniendo Id para verificación de status.`;


function Vinculacion() {

    var _IMEI = GetIMEI();
    var Warehouse_LotItem = ItemId();
    ocultar_modales_credito();

    const formData = new FormData();
    formData.append("imei", _IMEI);
    formData.append("CurrentUserWarehouseId", $("#BranchOfficeId").val());
    CRE_POS_RequestData(formData, '/Credit/CreditPOS/Vinculacion', function (response) {
        if (response == null) {

        } else {
            VinculacionCandado = response.Vinculacion;
        }
    });

}

function EnrollDevice() {

    switch (VinculacionCandado) {
        case 'QR':
            RegistrarDispositivoV2();
            break;
        case 'API':
            RegistrarDispositivoAPI();
            break;
        default:
            Swal.fire({
                icon: "error",
                title: "Error.",
                html: "No pudo determinarse el tipo de vinculación para este dispositivo.",
                allowOutsideClick: false,
            })
            break;
    }
}


function SearchDeviceV2() {

    var _IMEI = '';

    if (SwapCreditoTotal) {
        pv = 4;
        _IMEI = GetIMEI_Swap();
    } else {
        _IMEI = GetIMEI();
    }


    if (_IMEI == '') {
        Swal.fire({
            icon: "error",
            title: "Error",
            html: _IMEI_NOT_FOUND_IN_POS,
            allowOutsideClick: false,
        });

    }

    if (_IMEI == '') {
        return;
    }


    var formData = new FormData();
    formData.append("IMEI", _IMEI)
    CRE_POS_RequestData(formData, "/NC/Sales/IMEIActivo", function (result) {
        if (result) {
            Swal.fire({
                icon: "error",
                title: "Error",
                html: "El IMEI " + _IMEI + " ya está asociado a un crédito activo.",
                allowOutsideClick: false,
            });
            return;

        } else {



            formData = new FormData();
            formData.append("imei", _IMEI);
            formData.append("CurrentUserWarehouseId", $("#BranchOfficeId").val());
            formData.append("creditoId", credito_id);
            CRE_POS_RequestData(formData, urls.SearchDevice, function (response) {
                hideLoading();
                if (response.Error != undefined) {
                    Swal.fire({
                        icon: "error",
                        title: "Error",
                        html: "Se presentó un problema en la comunicación con el servidor.",
                        allowOutsideClick: false,
                    });
                }
                else {
                    CandadoId_FK = response.CandadoId;
                    VinculacionCandado = response.Vinculacion;
                    if (response.Found == true) {
                        if (response.DeviceType != null) {
                            if (response.DeviceType.toLowerCase().indexOf("ios") > -1) {
                                if (response.PeriodoIncubacionCompleto) {
                                    if (response.PeriodoIncubacionCompleto) {
                                        InitEnroll();
                                    }
                                } else {
                                    Swal.fire({
                                        icon: "error",
                                        title: "Perído de incubacion.",
                                        html: "No se ha completado el perído de incubacion para este teléfono.",
                                        allowOutsideClick: false,
                                    });
                                }
                            } else {
                                InitEnroll();
                            }

                        } else {
                            Swal.fire({
                                icon: "error",
                                title: "Error.",
                                html: "No pudo determinarse el tipo de dispositivo.",
                                allowOutsideClick: false,
                            })
                        }
                    } else {
                        if (response.Message.trim().length > 0) {
                            Swal.fire({
                                icon: "error",
                                title: "Error.",
                                html: filter_message(response.Message),
                                allowOutsideClick: false,
                            })
                        }
                        else {
                            InitEnroll();
                            // Swal.fire({
                            //     icon: "info",
                            //     title: _Titulo_IMEI_No_Registrado,
                            //     html: _IMEI_No_Registrado,
                            //     allowOutsideClick: false,
                            // }).then((result) => {
                            //     if (response.DeviceType != null) {
                            //         if (response.DeviceType.toLowerCase().trim().length > 0) {
                            //             if (response.DeviceType.toLowerCase().indexOf("android") != -1) {
                            //                 InitEnroll();
                            //             } else {
                            //                 Swal.fire({
                            //                     icon: "error",
                            //                     title: "Error.",
                            //                     html: "El dispositivo es de tipo iOS y no pudo determinarse su período de incubación.",
                            //                     allowOutsideClick: false,
                            //                 })
                            //             }
                            //         }
                            //     } else {
                            //         Swal.fire({
                            //             icon: "error",
                            //             title: "Error.",
                            //             html: "No pudo determinarse el tipo de dispositivo.",
                            //             allowOutsideClick: false,
                            //         })
                            //     }
                            // });
                        }
                    }
                }
            });
        }
    });



}


function InitEnroll() {
    $("#pvModalMensaje").appendTo('body').modal('show');
    DoEnroll();
    if (!nIntervId) {
        nIntervId = setInterval(DoEnroll, _IntervaloConsultaEnroll);
    }
}

// function PantallaSearchForEnroll() {

//     // Swal.fire({
//     //     icon: "info",
//     //     title: "Espere un momento, el equipo está en proceso de registro",
//     //     html: `Favor de no encender el equipo, el proceso avanzará en automático.`,
//     //     allowOutsideClick: false,
//     // })


//     // setTimeout(function () {
//     //     Swal.close();
//     //     DoEnroll();
//     // }, 30000)




//     var _wait = 10000;
//     let _timerInterval;

//     Swal.fire({
//         icon: "info",
//         title: "Espere un momento, el equipo está en proceso de registro",
//         html: `Favor de no encender el equipo, el proceso avanzará en automático.`,
//         timer: _wait,
//         allowOutsideClick: false,
//         allowEscapeKey: false,
//         timerProgressBar: true,
//         animation: false,
//         didOpen: () => {
//             Swal.showLoading();
//             timerInterval = setInterval(() => {
//                 var tiempo = Math.ceil((Swal.getTimerLeft() / 1000));
//             }, 1000);
//         },
//         willClose: () => {
//             clearInterval(_timerInterval);
//         }
//     }).then((result) => {
//         DoEnroll();
//     });
// }

// function PantallaConfiguracionEquipo() {

//     var _wait = 10000;
//     let _timerInterval;

//     var _Titulo_Pantalla_Configuracion_Equipo = "Enciende y configura el equipo."
//     var _Texto_Pantalla_Configuracion_Equipo = `
//     <ol>
//     <li>
//     No ingreses la SIM en este proceso.
//     </li>
//     <li>
//     Conecta el equipo solo a WIFI.
//     </li>
//     <li>
//     Omite cuenta de google y apps.
//     </li>
//     </ol>
//     <br/>
//     <strong>Espera a que se termine la configuración.</strong>
//     `;


//     // Swal.fire({
//     //     icon: "info",
//     //     title: _Titulo_Pantalla_Configuracion_Equipo,
//     //     html: _Texto_Pantalla_Configuracion_Equipo,
//     //     allowOutsideClick: false,
//     // })


//     // setTimeout(function () {
//     //     Swal.close();
//     //     DoEnroll();
//     // }, 30000)



//     Swal.fire({
//         icon: "info",
//         title: _Titulo_Pantalla_Configuracion_Equipo,
//         html: _Texto_Pantalla_Configuracion_Equipo,
//         timer: _wait,
//         allowOutsideClick: false,
//         allowEscapeKey: false,
//         timerProgressBar: true,
//         animation: false,
//         didOpen: () => {
//             Swal.showLoading();
//             timerInterval = setInterval(() => {
//                 var tiempo = Math.ceil((Swal.getTimerLeft() / 1000));
//             }, 1000);
//         },
//         willClose: () => {
//             clearInterval(_timerInterval);
//         }
//     }).then((result) => {
//         DoEnroll();
//     });
// }

function TestPantalla() {

    let _Titulo_Pantalla = "Espere un momento, el equipo está en proceso de registro";
    let _Contenido_Pantalla = `Verificando registro de celular...`;

    $("#TituloPantalla").html(_Titulo_Pantalla);
    $("#MensajePantalla").html(_Contenido_Pantalla);
    $("#pvModalMensaje").appendTo('body').modal('show');
}

function PantallaIMEIActivo(_IMEI) {
    let _Titulo_Pantalla = "Error";
    let _Contenido_Pantalla = "El IMEI " + _IMEI + " ya está asociado a un crédito activo.";
    $("#TituloPantalla").html(_Titulo_Pantalla);
    $("#MensajePantalla").html(_Contenido_Pantalla);

}

function PantallaEnroll() {

    let _Titulo_Pantalla = "Espere un momento, el equipo está en proceso de registro";
    let _Contenido_Pantalla = `Verificando registro de celular...`;
    $("#TituloPantalla").html(_Titulo_Pantalla);
    $("#MensajePantalla").html(_Contenido_Pantalla);
}


function PantallaSearchForEnroll() {

    let _Titulo_Pantalla = "Espere un momento, el equipo está en proceso de registro";
    let _Contenido_Pantalla = `Favor de no encender el equipo, el proceso avanzará en automático.`;
    $("#TituloPantalla").html(_Titulo_Pantalla);
    $("#MensajePantalla").html(_Contenido_Pantalla);
}

function PantallaConfiguracionEquipo() {

    let _Titulo_Pantalla = "Enciende y configura el equipo."
    let _Contenido_Pantalla = `
    <ol>
    <li>
    No ingreses la SIM en este proceso.
    </li>
    <li>
    Conecta el equipo solo a WIFI.
    </li>
    <li>
    Omite cuenta de google y apps.
    </li>
    </ol>
    <br/>
    <strong>Espera a que se termine la configuración.</strong>
    `;
    $("#TituloPantalla").html(_Titulo_Pantalla);
    $("#MensajePantalla").html(_Contenido_Pantalla);
}

function ResetMensaje() {
    _modalMensaje = false;
    clearInterval(nIntervId);
    nIntervId = null;
    $("#pvModalMensaje").modal('hide');
}

function DoEnroll() {

    if (pv == 4) {
        DoEnrollV4();
        return;
    }

    var Warehouse_LotItem = ItemId();
    ocultar_modales_credito();

    var _IMEI = '';

    if (SwapCreditoTotal) {
        _IMEI = GetIMEI_Swap();
    } else {
        _IMEI = GetIMEI();
    }

    if (_IMEI.trim().length == 0) {
        _modalMensaje = false;
        $("#pvModalMensaje").modal('hide');
        Swal.fire({
            icon: "error",
            title: "Error",
            html: "IMEI no detectado en la pantalla de venta.",
            allowOutsideClick: false,
        });
        return;
    }

    var formData = new FormData();
    formData.append("IMEI", _IMEI)
    CRE_POS_RequestData(formData, "/NC/Sales/IMEIActivo", function (result) {
        if (result) {
            _modalMensaje = false;
            $("#pvModalMensaje").modal('hide');
            Swal.fire({
                icon: "error",
                title: "Error",
                html: "El IMEI " + _IMEI + " ya está asociado a un crédito activo.",
                allowOutsideClick: false,
            });
            return;

        } else {


            if (!_modalMensaje) {
                _modalMensaje = true;
                PantallaEnroll();
                $("#pvModalMensaje").appendTo('body').modal('show');
            }

            formData = new FormData();
            formData.append("imei", _IMEI);
            formData.append("CurrentUserWarehouseId", $("#BranchOfficeId").val());
            formData.append("creditoId", credito_id);
            // showLoading("Verificando registro de celular...");
            CRE_POS_RequestData(formData, urls.SearchForEnroll, function (response) {
                // hideLoading();
                if (response != null) {
                    CandadoId_FK = response.CandadoId;
                    VinculacionCandado = response.Vinculacion;

                    switch (response.DeviceStatus) {

                        case _DeviceStatus.RegistrationProcess:
                            PantallaEnroll();
                            break;

                        case _DeviceStatus.Enroll:
                            PantallaSearchForEnroll();
                            EnrollDevice();
                            break;

                        case _DeviceStatus.Registered:
                            PantallaConfiguracionEquipo();
                            break;

                        case _DeviceStatus.Enrolled:
                            ResetMensaje();
                            if (datos_credito.CreditoId == 0 || credito_id == 0) {
                                Paso_1();
                            } else {
                                if (_IsSwap) {
                                    Cobro();
                                } else {
                                    if (datos_credito.CreditoId == 0 || credito_id == 0) {
                                        Paso_1();
                                    } else {
                                        PlazosCredito();
                                    }
                                }
                            }
                            break;
                        case _DeviceStatus.Error:
                            if (response.Message.trim().length > 0) {
                                ResetMensaje();
                                Swal.fire({
                                    icon: "error",
                                    title: "Error",
                                    html: filter_message(response.Message),
                                    allowOutsideClick: false,
                                });
                            }
                            break;
                        default:
                            //PantallaEnroll();
                            break;
                    }

                }
            });


        }
    });







}


function DoEnrollV4() {
    ocultar_modales_credito();

    var _IMEI = '';
    _IMEI_Swap = ''

    if (SwapCreditoTotal) {
        _IMEI = GetIMEI_Swap();
    } else {
        _IMEI = GetIMEI();
    }


    var formData = new FormData();
    formData.append("IMEI", _IMEI)
    CRE_POS_RequestData(formData, "/NC/Sales/IMEIActivo", function (result) {
        if (result) {
            Swal.fire({
                icon: "error",
                title: "Error",
                html: "El IMEI " + _IMEI + " ya está asociado a un crédito activo.",
                allowOutsideClick: false,
            });
            return;

        } else {

            formData = new FormData();
            formData.append("imei", _IMEI);
            formData.append("CurrentUserWarehouseId", $("#BranchOfficeId").val());
            formData.append("creditoId", credito_id);
            showLoading("Verificando registro de celular...");
            CRE_POS_RequestData(formData, urls.SearchForEnroll, function (response) {
                hideLoading();
                if (response != null) {
                    CandadoId_FK = response.CandadoId;
                    VinculacionCandado = response.Vinculacion;
                    switch (response.DeviceStatus) {
                        case _DeviceStatus.Enroll:
                            EnrollDevice();
                            break;
                        case _DeviceStatus.Registered:
                            PantallaConfiguracionEquipo();
                            break;
                        case _DeviceStatus.Enrolled:
                            if (datos_credito.CreditoId == 0 || credito_id == 0) {
                                Paso_1();
                            } else {
                                if (_IsSwap) {
                                    Cobro();
                                } else {
                                    if (datos_credito.CreditoId == 0 || credito_id == 0) {
                                        Paso_1();
                                    } else {
                                        PlazosCredito();
                                    }
                                }
                            }
                            break;
                        case _DeviceStatus.Error:
                            Swal.fire({
                                icon: "error",
                                title: "Error",
                                html: filter_message(response.Message),
                                allowOutsideClick: false,
                            });
                            break;
                        default:
                            Swal.fire({
                                icon: "error",
                                title: "Error",
                                html: _DeviceStstusError,
                                allowOutsideClick: false,
                            });
                            break;
                    }
                }
            });

        }
    });




}

function SearchDeviceV3() {


    var _IMEI = GetIMEI();


    var Warehouse_LotItem = ItemId();
    ocultar_modales_credito();



    var formData = new FormData();
    formData.append("IMEI", _IMEI)
    CRE_POS_RequestData(formData, "/NC/Sales/IMEIActivo", function (result) {
        if (result) {
            Swal.fire({
                icon: "error",
                title: "Error",
                html: "El IMEI " + _IMEI + " ya está asociado a un crédito activo.",
                allowOutsideClick: false,
            });
            return;

        } else {

            formData = new FormData();
            formData.append("imei", _IMEI);
            formData.append("CurrentUserWarehouseId", $("#BranchOfficeId").val());
            formData.append("creditoId", credito_id);
            showLoading("Verificando registro de celular...");
            CRE_POS_RequestData(formData, urls.SearchDevice, function (response) {
                hideLoading();
                if (response.Error != undefined) {
                    Swal.fire({
                        icon: "error",
                        title: "Error",
                        html: "Se presentó un problema en la comunicación con el servidor.",
                        allowOutsideClick: false,
                    });
                }
                else {
                    CandadoId_FK = response.CandadoId;
                    if (response.Found == true) {
                        if (response.DeviceType != null) {
                            if (response.DeviceType.toLowerCase().indexOf("ios") > -1) {
                                if (response.PeriodoIncubacionCompleto) {
                                    if (response.PeriodoIncubacionCompleto) {
                                        if (datos_credito.CreditoId == 0 || credito_id == 0) {
                                            Paso_1();
                                        } else {
                                            PlazosCredito();
                                        }
                                    }
                                } else {
                                    Swal.fire({
                                        icon: "error",
                                        title: "Perído de incubacion.",
                                        html: "No se ha completado el perído de incubacion para este teléfono.",
                                        allowOutsideClick: false,
                                    });
                                }
                            } else {
                                if (datos_credito.CreditoId == 0 || credito_id == 0) {
                                    Paso_1();
                                } else {
                                    PlazosCredito();
                                }
                            }

                        } else {
                            Swal.fire({
                                icon: "error",
                                title: "Error.",
                                html: "No pudo determinarse el tipo de dispositivo.",
                                allowOutsideClick: false,
                            })
                        }
                    } else {
                        if (response.Message.trim().length > 0) {
                            Swal.fire({
                                icon: "error",
                                title: "Error.",
                                html: filter_message(response.Message),
                                allowOutsideClick: false,
                            })
                        }
                        else {
                            Swal.fire({
                                icon: "info",
                                title: _Titulo_IMEI_No_Registrado,
                                html: _IMEI_No_Registrado,
                                allowOutsideClick: false,
                            }).then((result) => {
                                if (response.DeviceType != null) {
                                    if (response.DeviceType.toLowerCase().trim().length > 0) {
                                        if (response.DeviceType.toLowerCase().indexOf("android") != -1) {

                                            switch (response.Vinculacion) {
                                                case 'QR':
                                                    RegistrarDispositivoV2();
                                                    break;
                                                case 'API':
                                                    RegistrarDispositivoAPI();
                                                    break;
                                                default:
                                                    Swal.fire({
                                                        icon: "error",
                                                        title: "Error.",
                                                        html: "No pudo determinarse el tipo de vinculación para este dispositivo.",
                                                        allowOutsideClick: false,
                                                    })
                                                    break;
                                            }
                                        } else {
                                            Swal.fire({
                                                icon: "error",
                                                title: "Error.",
                                                html: "El dispositivo es de tipo iOS y no pudo determinarse su período de incubación.",
                                                allowOutsideClick: false,
                                            })
                                        }
                                    }
                                } else {
                                    Swal.fire({
                                        icon: "error",
                                        title: "Error.",
                                        html: "No pudo determinarse el tipo de dispositivo.",
                                        allowOutsideClick: false,
                                    })
                                }
                            });
                        }

                    }

                }

            });


        }
    });




}

function RegistrarDispositivoV2() {

    showLoading("Obteniendo QR para registro...");
    const formData = new FormData();
    formData.append("CandadoId_FK", CandadoId_FK);
    CRE_POS_RequestData(formData, urls.QRCode, function (result) {
        hideLoading();
        var _qr = result.QR;
        if (_qr != '') {
            $("#codigo-qr").attr("src", _qr);
            ocultar_modales_credito();
            $(modalCreditoQR).appendTo('body').modal('show');
        } else {
            Swal.fire({
                icon: "error",
                title: "Error",
                html: "Error obteniendo código QR.",
                allowOutsideClick: false,
            }).then((result) => {
                document.location.reload();
            });
        }
    });


}


function RegistrarDispositivoAPI() {

    var _imei = "";

    if (SwapCreditoTotal) {
        _imei = GetIMEI_Swap();
    } else {
        _imei = GetIMEI();
    }


    var formData = new FormData();
    formData.append("IMEI", _imei)
    CRE_POS_RequestData(formData, "/NC/Sales/IMEIActivo", function (result) {
        if (result) {
            Swal.fire({
                icon: "error",
                title: "Error",
                html: "El IMEI " + _imei + " ya está asociado a un crédito activo.",
                allowOutsideClick: false,
            });
            return;

        } else {

            formData = new FormData();
            formData.append("imei", _imei);
            formData.append("CandadoId", CandadoId_FK);
            CRE_POS_RequestData(formData, urls.EnrolamientoDispositivo, function (result) {

                Swal.close();

                if (result == null) {
                    Swal.fire({
                        icon: "error",
                        title: "Registro automático.",
                        html: _Fallo_Comunicacion,
                        animation: false,
                        allowOutsideClick: false
                    });
                    return;
                }

                if (result.Error != '') {
                    Swal.fire({
                        icon: "error",
                        title: "Registro automático.",
                        html: result.Error,
                        animation: false,
                        allowOutsideClick: false
                    });
                    return;
                }

                if (result._UploadId === '') {
                    Swal.fire({
                        icon: "error",
                        title: "Registro automático.",
                        html: _UPLOAD_ID_EMPTY,
                        animation: false,
                        allowOutsideClick: false
                    });
                    return;
                }

                EnrollId = result._UploadId;
                EstatusRegistro();

            });

        }
    });

}


function EstatusRegistro() {
    const formData = new FormData();
    formData.append("uploadID", EnrollId);
    formData.append("CandadoId", CandadoId_FK);
    CRE_POS_RequestData(formData, urls.EnrolamientoDispositivoStatus, function (result) {
        if (result == null) {
            Swal.fire({
                icon: "error",
                title: "Error",
                html: _Fallo_Comunicacion,
                animation: false,
                allowOutsideClick: false,
            });
            return;
        }

        if (result.Message != '') {
            Swal.fire({
                icon: "error",
                title: "Error",
                html: filter_message(result.Message),
                animation: false,
                allowOutsideClick: false,
            });
            return;
        }

        if (result.Registrado) {
            ConfigurarDispositivoAPI();
        } else {
            Swal.fire({
                icon: "error",
                title: "Error",
                html: _Fallo_Registro_IMEI,
                animation: false,
                allowOutsideClick: false,
            });
        }

    });
}

function ConfigurarDispositivoAPI() {

    DoEnroll();

}

