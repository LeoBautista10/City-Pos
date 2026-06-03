'use strict';

var _SA_POSId = 0;
_ModalCreditoContrato = true;

var viewModel = "POSCreditPayJoyVM";

var fields = [
    "PhoneNumber",
    "Email",
    "ProspectName"
];

$(start);

function start() {
    var SA_POSId = $(`input[name="Id"]`).val();
    if (SA_POSId.trim().length == 0) return;
    _SA_POSId = SA_POSId;
    var RetailTypeSaleId = $("#RetailTypeSale").val();
    if (RetailTypeSaleId.indexOf("CREDITO TOTAL") > -1) {
        GetCustomerCreditData(SA_POSId);
    }


    $("#btnCerrarCreditoTotalIMEI").on("click", function () {

        var celularValido = true;
        var celCreditoTotal = $("#CelCreditoTotal").val().trim();

        if (celCreditoTotal.length == 0) {
            celularValido = false;
        }

        if (celCreditoTotal.length < 10) {
            celularValido = false;
        }

        if (!celularValido) {
            $("#CelCreditoTotal").focus();
            $("#CelCreditoTotal").addClass('border border-danger');
            Swal.fire({
                icon: "warning",
                title: "Validación",
                html: "El número de celular debe ser de 10 dígitos.",
                allowOutsideClick: false,
            });
            return;

        }

        EnviarContrato();
    });


    $('#btnAceptarContrato').on("click", function () {



        var codigo = $("#codigo-aceptacion").val().trim();
        if (codigo.length == 0) {
            $("#codigo-aceptacion").addClass("border border-danger");
            return;
        }

        var request = $.ajax({
            url: urls.ValidarCodigoAceptacion
            , method: 'POST'
            , cache: false
            , data: { CreditoId: credito_id, Codigo: codigo }
        });

        request.done(function (data) {
            if (data === null) {
                Swal.fire({
                    icon: "error",
                    title: "Error",
                    html: "Error validando el código.",
                    allowOutsideClick: false,
                });
                return;
            }

            if (!data.CodigoAceptacion) {
                Swal.fire({
                    icon: "error",
                    title: "Error",
                    html: "Código inválido.",
                    allowOutsideClick: false,
                });
            } else {
                Swal.fire({
                    icon: "success",
                    title: "Código válido.",
                    html: "Capturar evidencias.",
                    allowOutsideClick: false,
                });
                ocultar_modales_credito();
                CapturarEvidencias();
            }


        });
        request.fail(function (jqXHR, textStatus) {
        });
    });


}

function GetCustomerCreditData(SA_POSId) {
    const formData = new FormData();
    formData.append("SA_POSId", SA_POSId);
    CRE_POS_RequestData(formData, urls.DatosClienteVenta, function (result) {
        if (result == null) return;
        for (var i = 0; i < fields.length; i++) {
            $(`input[name="` + viewModel + `.` + fields[i] + `"]`).val(result[fields[i]]);
        }
        var TipoAdquisicion = CT_Operation();
        switch (TipoAdquisicion) {
            case 0:
                $(`label[for="POSCreditPayJoyVM_DownPaymentAmount"]`).text("Pago");
                break;
            case 1:
                $(`label[for="POSCreditPayJoyVM_DownPaymentAmount"]`).text("Pago inicial");
                break;
            default:
                break;
        }

        if(SalesWithin_Soriana && CreditStep != 0) {
            $(".enviar-codigo-contrato-telefono").text($("#POSCreditPayJoyVM_PhoneNumber").val());
            $("#CelCreditoTotal").val($("#POSCreditPayJoyVM_PhoneNumber").val());
            $("#POS_CreditoTotalVM_WeeklyAmount_Display").val($("#POSCreditPayJoyVM_WeeklyAmount").val());
            $("#POS_CreditoTotalVM_DownPaymentAmount_Display").val($("#POSCreditPayJoyVM_DownPaymentAmount").val());
            $("#POS_CreditoTotalVM_WeeksToSettlePayment_Display").val($("#POSCreditPayJoyVM_WeeksToSettlePayment").val());
            $("#POS_CreditoTotalVM_TotalAmount_Display").val($("#POSCreditPayJoyVM_TotalAmount").val());
            $("#POS_CreditoTotalVM_IMEI_Display").val($("#POSCreditPayJoyVM_IMEI").val());
            ModalCodigoAceptacion();
    
        }
    

    });
}

function ModalCodigoAceptacion() {
    ocultar_modales_credito();
    $(modalCreditoIMEI).appendTo('body').modal('show');

}

function ModalConfirmacionCodigo() {
    ocultar_modales_credito();
    $(modalCreditoContrato).appendTo('body').modal('show');
    setTimeout(function () {
        $("#codigo-aceptacion").focus();
    }, 1000);
}

function EnviarContrato() {
    if (_ModalCreditoContrato) {
        showLoading(labels.Processing);
        const formData = new FormData();
        formData.append("CreditoId", credito_id);
        formData.append("CelCreditoTotal", $("#CelCreditoTotal").val());
        CRE_POS_RequestData(formData, urls.EnviarContratoSoriana, function (result) {
            hideLoading();
            if (result == null) return;
            if (result.CelCreditoTotal.trim().length > 0) {
                if (result.CelCreditoTotal.toLowerCase() == "duplicado") {
                    Swal.fire({
                        icon: "error",
                        title: "Error",
                        html: "El número de teléfono " + $("#CelCreditoTotal").val() + " ya está registrado en la base de datos.",
                        allowOutsideClick: false,
                    });
                } else {
                    ocultar_modales_credito();
                    $(modalCreditoContrato).appendTo('body').modal('show');
                    setTimeout(function () {
                        $("#codigo-aceptacion").focus();
                    }, 1000);
                    $(".enviar-codigo-contrato-telefono").text(result.CelCreditoTotal);
                }
            }
        });
    }
}

function CapturarEvidencias() {
    document.location = urls.CapturarEvidenciasSoriana + "/" + _SA_POSId;
}