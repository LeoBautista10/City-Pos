
function SearchDevice() {


    var _IMEI = GetIMEI();
    ocultar_modales_credito();


    const formData = new FormData();
    formData.append("imei", _IMEI);
    showLoading("Verificando registro de celular...");
    CRE_POS_RequestData(formData, urls.SearchDevice, function (response) {
        hideLoading();
        if (response.Found == true) {
            if (response.DeviceType.toLowerCase().indexOf("ios") > -1) {
                if (response.PeriodoIncubacionCompleto) {
                    Swal.fire({
                        icon: "success",
                        title: "Validación de registro exitoso.",
                        html: "El número IMEI " + _IMEI + " se encuentra correctamente registrado.",
                        allowOutsideClick: false,
                    }).then((result) => {
                        if (response.PeriodoIncubacionCompleto) {
                            if (datos_credito.CreditoId == 0) {
                                Paso_1();
                            } else {
                                PlazosCredito();
                            }
                        }
                    });
                } else {
                    Swal.fire({
                        icon: "error",
                        title: "Perído de incubacion.",
                        html: "No se ha completado el perído de incubacion para este teléfono.",
                        allowOutsideClick: false,
                    });
                }
            } else {
                Swal.fire({
                    icon: "success",
                    title: "Validación de registro exitoso.",
                    html: "El número IMEI " + _IMEI + " se encuentra correctamente registrado.",
                    allowOutsideClick: false,
                }).then((result) => {
                    if (datos_credito.CreditoId == 0) {
                        Paso_1();
                    } else {
                        PlazosCredito();
                    }
                });
            }

        } else {
            Swal.fire({
                icon: "error",
                title: "Error en validación de registro.",
                html: "IMEI " + _IMEI + " no registrado.",
                allowOutsideClick: false,
            }).then((result) => {
                RegistrarDispositivo();
            });

        }
    });

}

function RegistrarDispositivo() {

    showLoading("Obteniendo QR para registro...");
    const formData = new FormData();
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
