'use strict';
$(start);

function start() {
    $("#btnSearch").click(search);
    $('#btnModalSaveAuthorize').click(saveAuthorize);
}

function Authorize(FinishedProduct) {
    dataValues.FinishedProduct = FinishedProduct;
    clean();

    $('#AuthorizeModal').appendTo('body').modal('show');
}

function saveAuthorize() {
    $('#spanAuthorize').hide();
    $('#spanObservations').hide();

    var model = {
        FinishedProduct: dataValues.FinishedProduct
        ,Authorize: $('#modalAuthorize').val()
        ,Observations: $('#modalObservations').val()
    };

    if (model.Authorize === null || model.Authorize === '') {
        $('#spanAuthorize').show();
        return;
    }   
    else {
        if (model.Authorize === 'False') {
            if (model.Observations === null || model.Observations === '') {
                $('#spanObservations').show();
                return;
            }
        }
    }

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.AuthorizeFP
        ,method: 'POST'
        ,cache: false
        ,data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $("#FinishedProductForm").submit();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function clean() {
    $('#modalAuthorize').val(null).change(); 
    $('#modalObservations').val(null).change();
    $('#spanAuthorize').hide();
    $('#spanObservations').hide();
}

function search() {
    showLoading(labels.processing);
    $("#btnSearch").hide();
    $("#FinishedProductForm").submit();
}