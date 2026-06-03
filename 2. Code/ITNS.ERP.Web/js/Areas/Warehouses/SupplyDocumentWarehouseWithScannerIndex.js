'use strict';
$(start);

function start() {
    $("#btnSearch").click(search);
    $('#btnModalSaveCancel').click(saveCancel);

    if (dataValues.Action === 'SupplyIndex')
        if (dataValues.First === '1')
            $('#Status').val(1).change();
}

function cancel(DocumentWarehouse, Folio) {
    dataValues.DocumentWarehouse = DocumentWarehouse;
    var text = labels.Cancel + ' ' + labels.DocumentWarehouse + ' ' + labels.Folio + ': ' + Folio;

    $('#spanFolio').text(text);
    $('#CancelModal').appendTo('body').modal('show');
}

function saveCancel() {
    var model = {
        DocumentWarehouse: dataValues.DocumentWarehouse
    };

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.CancelDocumentWarehouse
        , method: 'POST'
        , cache: false
        , data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $("#DocumentWarehouseForm").submit();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function search() {
    showLoading(labels.processing);
    $("#btnSearch").hide();
    $("#DocumentWarehouseForm").submit();
}