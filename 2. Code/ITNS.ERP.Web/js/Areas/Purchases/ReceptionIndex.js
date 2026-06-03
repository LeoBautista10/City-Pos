'use strict';
$(start);

function start() {
    $("#btnSearch").click(search);
    $('#btnModalSaveClose').click(saveClose);
}

function closeModal(Reception, Folio) {
    dataValues.Reception = Reception;
    var text = labels.Close + ' ' + labels.Reception + ': ' + Folio;

    $('#spanFolio').text(text);
    $('#CloseModal').appendTo('body').modal('show');
}

function saveClose() {
    var model = {
        Reception: dataValues.Reception
    };

    showLoading(labels.processing);

    $('#btnModalSaveClose').hide();

    var request = $.ajax({
        url: urls.SaveCloseReception
        ,method: 'POST'
        ,cache: false
        ,data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            $('#btnModalSaveClose').show();
            hideLoading();
            return;
        }

        $("#ReceptionForm").submit();

        //hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        $('#btnModalSaveClose').show();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function search() {
    showLoading(labels.processing);
    $("#btnSearch").hide();
    $("#ReceptionForm").submit();
}