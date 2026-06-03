'use strict';

var step = 1;
var maxSteps = 5;
var folio_autorizacion = 0;

var credito_id = 0;

$(start);

function start() {
    $("#btnSave").click(function () {
        showLoading(Resource.Processing);
        $("#btnSave").hide();
        $('.infoReadOnly').prop('disabled', false);
        $("#frmParameter").submit();
    });

    $("#btnRevisarRespuesta").on("click", function () {
        RevisarRespuesta();
    });

    $("#btnGeneric").removeClass("btn-outline-info").addClass("btn-danger mr-3").text("Devolver Crédito");

    $("#btnGeneric").on("click", function () {

        Swal.fire({
            icon: "info",
            title: "Crédito Total",
            showCancelButton: true,
            confirmButtonColor: "green",
            cancelButtonColor: "#d33",
            cancelButtonText: "NO",
            confirmButtonText: "SI",
            html: `¿Iniciar proceso para devolver este crédito?`,
            allowOutsideClick: false,
        }).then((result) => {
            if (result.isConfirmed) {
                document.location = "/Credit/Return/INE/" + credito_id;
                // showScreen('Identificacion');
                // $("#btnGeneric").hide();
            } else {
            }
        });
    });

    $(`input[name="IMEI"]`).on("blur", function () {
        VerificarIMEI();
    });
}


function mensaje_error(mensaje) {
    Swal.fire({
        icon: "error",
        title: "Crédito Total",
        html: mensaje,
        allowOutsideClick: false,
    });

}

function showScreen(id) {

    switch (id) {
        case 'Identificacion':
            $(".step").hide();
            $("#pvCancelacion" + id).show();
            break;
        case 'FotosCelular':
            var ine_front = document.getElementById("ine_front");
            var ine_back = document.getElementById("ine_back");
            var selfie = document.getElementById("selfie");
            var motivo_cancelacion = document.getElementById("motivo_cancelacion");

            if (motivo_cancelacion.value.trim().length < 5) {
                mensaje_error("Capture el motivo.");
                return;
            }

            if (ine_front.files.length == 0) {
                mensaje_error("Capture INE Frontal.");
                return;
            }

            if (ine_back.files.length == 0) {
                mensaje_error("Capture INE Posterior.");
                return;
            }

            if (selfie.files.length == 0) {
                mensaje_error("Capture selfie del cliente.");
                return;
            }
            if (EstatusCredito == 'PreAutorizado') {

                ConfirmarSolicitud();

            } else {
                $(".step").hide();
                $("#pvCancelacion" + id).show();
            }

            break;
    }


}

function showNextScreen() {
    step++;
    for (var i = 1; i <= maxSteps; i++) {
        $("#step-" + i).hide();
    }
    $("#step-" + step).show();
    $("#mensaje-cancelacion").show();

}

function showPreviousScreen() {
    step--;
    console.log(step);
    for (var i = 1; i <= maxSteps; i++) {
        $("#step-" + i).hide();
    }
    $("#step-" + step).show();
}



function ConfirmarSolicitud() {


    Swal.fire({
        icon: "info",
        title: "Crédito Total",
        showCancelButton: true,
        confirmButtonColor: "green",
        cancelButtonColor: "#d33",
        cancelButtonText: "NO",
        confirmButtonText: "SI",
        html: `El proceso de aprobación puede demorar algo de tiempo. ¿Continuar?`,
        allowOutsideClick: false,
    }).then((result) => {
        if (result.isConfirmed) {
            EnviarSolicitud();
        }
    });


}

async function RequestApproval(formData) {
    const response = await fetch(URL.ApprovalRequest, {
        method: "POST",
        body: formData,
    });
    const result = await response.json();
    return result;
}

async function CheckApproval(formData) {
    const response = await fetch(URL.CheckRequest, {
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
                title: "Información",
                html: "La solicitud continúa en revisión.",
                allowOutsideClick: false,
            });
            return;
        } else {
            document.location.reload();
        }
    });
}

function EnviarSolicitud() {


    showLoading(Resource.Processing);
    showScreen('EnviarSolicitud');


    const form = document.querySelector("#ApprovalRequestForm");

    const formData = new FormData(form);
    RequestApproval(formData).then(result => {
        hideLoading();
        if (parseInt(result.folio) == 0) {
            var message = Resource.AnUnexpectedError;
            if (parseInt(result.dispositivo) == 0) {
                message = "El IMEI no corresponde a este crédito.";
            }
            Swal.fire({
                icon: "error",
                title: Resource.Error,
                html: message,
                allowOutsideClick: false,
            });
        } else {
            document.location.reload();
        }

    });
}


async function CheckIMEI(formData) {
    const response = await fetch(URL.CheckIMEI, {
        method: "POST",
        body: formData,
    });
    const result = await response.json();
    return result;
}



function VerificarIMEI() {

    showLoading('Procesando');

    $("#imei_ok").hide();
    $("#imei_error").hide();

    var imei = $(`input[name="IMEI"]`);
    $(imei).removeClass("border border-danger");
    $("btnSolicitarAprobacion").prop("disabled", true);
    $("#mensaje_imei").text("");
    const formData = new FormData();
    formData.append("CreditoId", CreditoId);
    formData.append("IMEI", $(`input[name="IMEI"]`).val());
    CheckIMEI(formData).then(result => {
        hideLoading();
        if (result.dispositivo == 0) {
            $("#imei_error").show();
            $(imei).addClass("border border-danger");
            $("#mensaje_imei").text("El IMEI proporcionado no corresponde a este crédito.");
            return;
        } else {
            $("#imei_ok").show();
            $(imei).addClass("border border-success");
            $("#mensaje_imei").text("El IMEI  proporcionado fue validado exitosamente.");
            $("btnSolicitarAprobacion").prop("disabled", false);
        }
    });



}

