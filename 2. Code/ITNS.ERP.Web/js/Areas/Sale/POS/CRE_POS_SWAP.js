'use strict';

_IsSwap = true;

var SA_POS_Id = 0;
var folio_autorizacion = 0;
var SwapCreditoTotal = false;
var modalCreditosSwap = "pvModalCreditoTotalSwap";
var modalCreditoSwapINE = modalCreditosSwap + "INE";
var modalCreditoSwapImagenesCelular = modalCreditosSwap + "ImagenesCelularOriginal";
var modalCreditoSwapSolicitudEnviada = modalCreditosSwap + "SolicitudEnviada";
var modalCreditoSwapSolicitudResultado = modalCreditosSwap + "Solicitudresultado";
var modalCreditoQR = modalCreditos + "QR";
var _IMEI_Swap = '';

var modales_credito_swap = [];
modales_credito_swap.push(modalCreditoSwapINE);
modales_credito_swap.push(modalCreditoSwapImagenesCelular);
modales_credito_swap.push(modalCreditoSwapSolicitudEnviada);
modales_credito_swap.push(modalCreditoSwapSolicitudResultado);
modales_credito_swap.push(modalCreditoQR);


const target = document.getElementById("dtPOSItems");
if (target != undefined) {
    const observer = new MutationObserver((mutations) => {
        mutations.forEach((mutation) => {
            if (mutation.type == 'childList') {
                if (target.childNodes.length > 0) {
                    var second_row = target.childNodes[5].childNodes[2];
                    if (second_row != undefined) {
                        var obj = document.querySelector("#dtPOSItems > tbody > tr.tr_swapNew > td:nth-child(1) > input:nth-child(2)");
                        if (obj != undefined) {
                            _IMEI_Swap = obj.value;
                        }
                    }
                }
            }
        });
    });
    observer.observe(target, {
        attributes: true,
        childList: true,
        subtree: true,
    });
}




$(start);

function Swap_Paso_1() {
    ocultar_modales_credito_swap();
    if (_SearchDevice) {
        SearchDevice();
    } else {
        Cobro();
    }
}

function Swap_Paso_2() {
    ocultar_modales_credito_swap();
    showModal(modalCreditoSwapINE);
}

function Swap_Paso_3() {
    ocultar_modales_credito_swap();
    showModal(modalCreditoSwapImagenesCelular);
}

function Swap_Paso_4() {
    EnviarSolicitud();
    ocultar_modales_credito_swap();
    showModal(modalCreditoSwapSolicitudEnviada);
}

function Cobro() {
    $("#Lst_PaymentMethods_3__Pay").prop("checked", false);
    openModalPayment();
}

function start() {

    var _href = document.location.href.split('/');
    if (!Number.isNaN(_href[_href.length - 1])) {
        SA_POS_Id = parseInt(_href[_href.length - 1]);
    }

    let FinancialCompany = $('#FinancialCompany').val();
    if (FinancialCompany.toUpperCase() == "CREDITOTOTAL") {
        var $POSSwapVM_TAG = $(`input[name="POSSwapVM.TAG"]`);
        $POSSwapVM_TAG.val(credito_id);
        SwapCreditoTotal = true;
        $('#btnSave').off();
        $('#btnSave').on("click", function () {
            Swap_Paso_1();
        });
        $('#POSForm').attr("action", urls.CTSwap.replace(SA_POS_Id, ''));
    }

    $("#chkConfirmarClienteEquipo").on("click", function () {
        validarINECardData();
    });

    $("#btnConfirmarClienteEquipo").on("click", function () {
        Swap_Paso_3();
    });

    $("#btnSolicitarAprobacionSwap").on("click", function () {
        Swap_Paso_4();
    });

    $("#btnRevisarRespuesta").on("click", function () {
        RevisarRespuesta();
    });

    $("#btnDispositivoRegistrado").off();
    $("#btnDispositivoRegistrado").on("click", function () {
        SearchDeviceSwap();
    });

    let tr_gift = document.querySelectorAll(".tr_gift");
    if (tr_gift != undefined) {
        tr_gift.forEach(element => {
            let parentNode = element.parentNode;
            parentNode.removeChild(element);
        });
    }


}


function EnviarSolicitud() {
    showLoading('Procesando...');
    showModal('SolicitudEnviada');

    var _IMEI = GetIMEI_Swap();


    const formData = new FormData();
    formData.append('SwapDeviceIMEI', _IMEI);
    formData.append('SA_POS_Id', SA_POS_Id);
    formData.append('SwapINEFront', document.getElementById("swap_ine_front").files[0]);
    formData.append('SwapINEBack', document.getElementById("swap_ine_back").files[0]);
    formData.append('FotoCelularSwap', document.getElementById("fSwap1").files[0]);
    formData.append('FotoCelularSwap', document.getElementById("fSwap2").files[0]);
    formData.append('FotoCelularSwap', document.getElementById("fSwap3").files[0]);
    formData.append('FotoCelularSwap', document.getElementById("fSwap4").files[0]);
    formData.append('FotoCelularSwap', document.getElementById("fSwap5").files[0]);
    formData.append('FotoCelularSwap', document.getElementById("fSwap6").files[0]);

    CRE_POS_RequestData(formData, urls.SwapDeviceRequest, function (result) {
        hideLoading();
        if (result == null) return;

        folio_autorizacion = result.folio;
        $("#folio_autorizacion").text(result.folio);
        $("#fecha_folio_autorizacion").text(result.fecha);

    });


}

async function CheckApproval(formData) {
    const response = await fetch(urls.CheckRequest, {
        method: "POST",
        body: formData,
    });
    const result = await response.json();
    return result;
}


function RevisarRespuesta() {
    showLoading('Procesando');
    const formData = new FormData();
    formData.append("FolioAutorizacion", folio_autorizacion);
    CheckApproval(formData).then(result => {
        hideLoading();
        if (result.fecha == "") {
            Swal.fire({
                icon: "info",
                title: "En revisión",
                html: "La solicitud continúa en revisión",
                allowOutsideClick: false,
            });
            return;
        } else {
            $("#resultado_solicitud").text(result.estatus);
            $("#resultado_aprobador").text(result.aprobador);
            $("#resultado_comentarios").text(result.comentarios);
            if (result.estatus == "Aprobado") {
                $("#resultado_status").addClass("text-success");
                $("#mensaje_capturar_recibo").show();
            } else {
                $("#resultado_status").addClass("text-danger");
            }
            if (result.estatus == 'Aprobado') {
                Cobro();
            } else {
                Swal.fire({
                    icon: "info",
                    title: "Swap de equipo fué rechazado.",
                    html: result.comentarios,
                    allowOutsideClick: false,
                }).then((result) => {
                    document.location = '/Sales/POS/';
                });;

            }
        }
    });
}



function ConfirmarSolicitudSwap() {
    Swap_Paso_4();
}

function validarINECardData() {

    $("#btnConfirmarClienteEquipo").prop("disabled", true);

    var SwapINEFront = $("#swap_ine_front").val();
    var SwapINEBack = $("#swap_ine_back").val();
    var chkChecked = $("#chkConfirmarClienteEquipo").is(":checked");

    if (SwapINEFront == "") return;
    if (SwapINEBack == "") return;
    if (!chkChecked) return;

    $("#btnConfirmarClienteEquipo").prop("disabled", false);

}

function GetINEFiles() {
    var _inputFiles = "swap_ine_front.swap_ine_back";
    return _inputFiles.split(".");
}

window.addEventListener('load', function () {
    var arr = GetINEFiles();
    for (var i = 0; i < arr.length; i++) {
        var obj = document.getElementById(arr[i]);
        if (obj != undefined) {
            obj.addEventListener("change", function () {
                if (SwapINEFileExists(this)) {
                    ITNS_Modal_Message("Error", "El archivo " + this.value + " ya está seleccionado.", "warning", null);
                    this.value = null;
                }
            });
        }
    }
})

function ValidarNuevoIMEISwapCreditoTotal() {

    Swal.fire({
        title: 'Ingresar nuevo IMEI',
        input: "text",
        inputLabel: '',
        showCancelButton: true,
        allowOutsideClick: false,
        allowEscapeKey: false,
        inputValidator: (value) => {
            if (!value) {
                return labels.Required + "!!";
            }
        }
    }).then(function (e) {


        if (e.isDismissed) {
            return;
        }
        let imei = e.value;
        Swap_Paso_2();
        if (imei) {

            let ImeiFound = validateImei(imei);

            if (ImeiFound === false) {
                Swal.fire({
                    icon: "warning",
                    title: "Oops...",
                    html: `IMEI ${labels.NotFound} `,
                    timer: 2000,
                }).then(function (e) { SwapValidateNewIme() });
            } else {
                Swap_Paso_2();
            }

        }

    });
    $('#swal2-input').addClass('integer');
    integer();
}


function ocultar_modales_credito_swap() {
    for (var i = 0; i < modales_credito_swap.length; i++) {
        $(modales_credito_swap[i]).modal('hide');
    }
}



function SearchDeviceSwap() {


    var _IMEI = GetIMEI_Swap();

    if (_IMEI == '') {
        Swal.fire({
            icon: "error",
            title: "Error.",
            html: "No pudo identificarse el IMEI del nuevo equipo.",
            allowOutsideClick: false,
        });
    }

    if (_IMEI == '') {
        return;
    }

    const formData = new FormData();
    formData.append("imei", _IMEI);
    formData.append("CurrentUserWarehouseId", $("#BranchOfficeId").val());
    formData.append("creditoId", credito_id);
    showLoading("Verificando registro de celular...");
    CRE_POS_RequestData(formData, urls.SearchDevice, function (response) {
        hideLoading();
        if (response.Found == true) {
            if (response.DeviceType != null) {
                if (response.DeviceType.toLowerCase().indexOf("ios") > -1) {
                    if (response.PeriodoIncubacionCompleto) {
                        Swal.fire({
                            icon: "success",
                            title: "Validación de registro exitoso.",
                            html: "El número IMEI " + _IMEI + " se encuentra correctamente registrado.",
                            allowOutsideClick: false,
                        }).then((result) => {
                            if (response.PeriodoIncubacionCompleto) {
                                Cobro();
                            }
                        });
                    } else {
                        Swal.fire({
                            icon: "error",
                            title: "Perído de incubacion.",
                            html: "No se ha completado el período de incubacion para este teléfono.",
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
                        Cobro();
                    });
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
            Swal.fire({
                icon: "error",
                title: "Error en validación de registro.",
                html: "IMEI " + _IMEI + " no registrado.",
                allowOutsideClick: false,
            }).then((result) => {
                if (response.DeviceType != null) {
                    if (response.DeviceType.toLowerCase().trim().length > 0) {
                        if (response.DeviceType.toLowerCase().indexOf("android") != -1) {
                            RegistrarDispositivoSwap();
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
    });

}

function RegistrarDispositivoSwap() {

    showLoading("Obteniendo QR para registro...");
    const formData = new FormData();
    CRE_POS_RequestData(formData, urls.QRCode, function (result) {
        hideLoading();
        var _qr = result.QR;
        if (_qr != '') {
            $("#codigo-qr").attr("src", _qr);
            showModal(modalCreditoQR);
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


function GetIMEI_Swap() {
    var obj = document.querySelector(`input[name="PosItems[1].Series[0]"]`);
    if (obj != undefined) {
        return obj.value;
    }

    return "";
}


