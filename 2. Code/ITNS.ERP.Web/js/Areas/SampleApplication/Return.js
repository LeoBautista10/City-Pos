'use strict';
$(start_Returns);

function start_Returns() {
    $("#btnReturn").click(openModalReturn);
    $('#btnReturnModal').click(function () { console.log("hi"); });

}


function openModalReturn() {

    console.log($('#Id').val());
    clearModalReturn();

    var folio = $("#modalReturnFolio").val();
    $("#modalReturnFolio").val(folio);
    $("#returnModal").appendTo("body").modal("show");
}

function clearModalReturn() {

    $("#modalReturnFolio").val('');
    $("#modalReturnObservation").val('');

    $("#Return").select2().val(null).change();
    $("#cmbReturnsSampleApplication").val(null).change();
    $("#cmbCauseRejections").select2().val(null).change()
    $("#modalReturnFolio").prop("readonly", true);
}

function changeModalReturnFolio() {
    $("#returnModal").modal("toggle");
}

function returnRequest() {

    showLoading(labelSampleIndex.processing);
    var inputs = ['cmbReturnsSampleApplication', 'cmbCauseRejections', 'modalReturnObservation'];
    if (!validateInputRequired(inputs))
        return;

    var returns = $("#cmbReturns").val();
    var causeRejection = $('#cmbCauseRejections').val();
    var observation = $('#modalReturnObservation').val();
    
    var request = $.ajax({
        url: labelSample.url
        , method: 'POST'
        , data: {
            Id: $("#Id").val()
            , returnStatus: returns
            , current: $("#Current").val()
            , CauseRejectionId: causeRejection
            , Observation: observation
        }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labelSampleIndex.error, labelSampleIndex.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }
        $("#returnModal").appendTo("body").modal("hide");
        hideLoading();

        alertModal(labelSampleIndex.successfullyProcessed, labelSampleIndex.successfullyProcessed, 'fa fa-check-circle');

        setTimeout(function () {
            window.location.href = UrlsR.UrlReturn;
        }, 3000);


    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labelSampleIndex.error, labelSampleIndex.failConnectServer, 'fa fa-times-circle');
    });
}