'use strict';



$(start);
function start() {
    $('#btnSearch').click(search);

    $('#btnSaveANP').click(SaveStaus)
}


function search() {
    showLoading(labels.processing);
    $('#btnSearch').hide();
    $('#ANPForm').submit();
}

function clicBtnAutorizar(value) {
    $("#Id_ANP").val(value);
    var ANPId = value;

    if (ANPId === "" || ANPId === null || ANPId === undefined)
        return;
    var request = $.ajax({
        url: urls.GetANP,
        method: 'POST',
        data: { ANPId: ANPId },
        cache: false
    });
    request.done(function (data) {
        if (data == 0) {
            hideLoading();
            return;
        } else {
          
            $("#modalFolio").val(data.Folio);
           
        }
    });
    $("#modalAuthiorization").appendTo('body').modal("show");
}

function SaveStaus() {
    //LABEL PROCCESS
    $("#btnSaveANP").hide();
    var authorizationStatus = $("#cmbAuthorizationStatus").val();

    var authorizationStatus = $("#cmbAuthorizationStatus").val();
    if (authorizationStatus == null || authorizationStatus == "") {
        alertModal(labels.information, labels.Select + " " + labels.authorizationStatus, "fa fa-info-circle")
        hideLoading();
        $("#btnSaveANP").show();
        return;
    }
    var observation = $("#modalObservation").val();
    if (authorizationStatus != 15) {
        if (observation == null || observation == "") {
            alertModal(labels.information, labels.RequestAuthorizationMessage, "fa fa-info-circle")
            hideLoading();
            $("#btnSaveANP").show();
            return;
        }
    }



    var model = {
         Id: parseInt($("#Id_ANP").val())
        , Status: authorizationStatus
        , Observation: observation
    };

    var request = $.ajax({
        url: urls.AuthorizeRejected
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function () {
        if (1)
            alertModal(labels.information, labels.successfullyProcessed, "fa fa - check - circle")
        else
            alertModal(labels.error, labels.AnUnexpectedError, "fa fa-times-circle")

        hideLoading();

        setTimeout(function () {
            location.reload();
        }, 3000);
    });

    request.fail(function (jqXHR, textStatus) {
        alertModal(labels.error, labels.failConnectServer, "fa fa-times-circle")
        hideLoading();
        $("#btnSaveANP").show();
    });
}