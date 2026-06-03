'use strict';
$(start);

function start() {
    $("#btnSearch").click(search);
    $('#btnModalSaveCancel').click(saveCancel);
    $('#btnModalSaveNoReceptions').click(saveNoReceptions);
}

function cancel(Consolidated, Folio) {
    dataValues.Consolidated = Consolidated;
    var text = labels.Cancel + ' ' + labels.Consolidated + ' ' + labels.Folio + ': ' + Folio;

    $('#spanFolio').text(text);
    $('#CancelModal').appendTo('body').modal('show');
}

function saveCancel() {
    var model = {
        Consolidated: dataValues.Consolidated
    };

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.CancelConsolidated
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

        $('#ConsolidatedForm').submit();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function search() {
    showLoading(labels.processing);
    $('#btnSearch').hide();
    $('#ConsolidatedForm').submit();
}