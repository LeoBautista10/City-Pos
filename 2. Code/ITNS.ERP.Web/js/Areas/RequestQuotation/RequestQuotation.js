'use strict';
$(start);

function start() {
    $("#modalFolio").change(changeModalFolio);
    $("#cancelModalFolio").change(changeCancelModalFolio);
    $("#btnSaveModal").click(authorizeRequestQuotation);
    $("#btnCancelModalSave").click(cancelRequestQuotation);
    $("#btnSearch").click(search);

    //if ("@ViewBag.Start" == "True")
    //    configDatepickers();
}

//function configDatepickers() {
//    var d = new Date();

//    var dateSend = d.getFullYear() + "-" + (d.getMonth() + 1) + "-" + d.getDate();

//    $("#DateStart").val('@ViewBag.DateStart');
//    $("#DateEnd").val(dateSend);
//}

function search() {
    showLoading(labels.processing);
    $("#btnSearch").hide();
    $("#frmIndex").submit();
}

function clickbtnAutorizar(value) {
    clearModal();

    $("#modalFolio").val(value);

    $("#myModal").appendTo("body").modal("show");
}

function clearModal() {
    $("#modalFolio").val(null);
    $("#modalObservation").val(null);
    $("#modalSalePrice").val(null);

    $("#cmbAuthorizationStatus").val(null);
    $("#cmbAuthorizationStatus").select2().val(null).trigger("change");

    $("#modalFolio").prop("readonly", true);
    $("#divSalePrice").hide();
}

function changeModalFolio() {
    $("#myModal").modal("toggle");
}

function authorizeRequestQuotation() {
    showLoading(labels.processing);
    $("#btnSaveModal").hide();

    var authorizationStatus = $("#cmbAuthorizationStatus").val();
    if (authorizationStatus == null || authorizationStatus == "") {
        alertModal(labels.information, labels.select+"..." + " " + labels.AuthorizationStatus, "fa fa-info-circle")
        hideLoading();
        $("#btnSaveModal").show();
        return;
    }

    var observation = $("#modalObservation").val();
    if (authorizationStatus != 15) {
        if (observation == null || observation == "") {
            alertModal(labels.information, labels.AuthorizationStatus, "fa fa-info-circle")
            hideLoading();
            $("#btnSaveModal").show();
            return;
        }
    }

    var model = {
        RQ_Id: parseInt($("#modalFolio").val())
        , Status: authorizationStatus
        , Observation: observation
    };

    var request = $.ajax({
        url: urls.AuthorizeRequest
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function () {
        if (1)
            alertModal(labels.information, labels.successfullyProcessed, "fa fa-check-circle")
        else
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-times-circle")

        hideLoading();

        setTimeout(function () {
            location.reload();
        }, 3000);
    });

    request.fail(function (jqXHR, textStatus) {
        alertModal(labels.error, labels.failConnectServer, "fa fa-times-circle")
        hideLoading();
        $("#btnSaveModal").show();
    });
}

//Cancel
function cancelFolio(value) {
    $("#cancelModalFolio").val(value);

    $("#cancelModal").appendTo("body").modal("show");
}

function changeCancelModalFolio() {
    $("#cancelModal").modal("toggle");
}

function cancelRequestQuotation() {
    showLoading(labels.processing);
    $("#btnCancelModalSave").hide();

    var observation = $("#cancelModalObservation").val();
    if (observation == null || observation == "") {
        alertModal(labels.information, labels.RequestCancelMessageError, "fa fa-info-circle")
        hideLoading();
        $("#btnCancelModalSave").show();
        return;
    }

    var model = {
        RQ_Id: parseInt($("#cancelModalFolio").val())
        , Observation: observation
    };

    var request = $.ajax({
        url: urls.CancelRequest
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function () {
        if (1)
            alertModal(labels.information, labels.SuccessfullyProcessed, "fa fa-check-circle")
        else
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-times-circle")

        hideLoading();

        setTimeout(function () {
            location.reload();
        }, 3000);
    });

    request.fail(function (jqXHR, textStatus) {
        alertModal(labels.error, labels.failConnectServer, "fa fa-times-circle")
        hideLoading();
        $("#btnCancelModalSave").show();
    });
}