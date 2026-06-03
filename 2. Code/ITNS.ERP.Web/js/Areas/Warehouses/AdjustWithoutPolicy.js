'use strict';
$(start);

function start() {
    $('#LotItemFolio').change(changeLotItemFolio);
    $("#btnSave").click(saveAdjust);
}

function changeLotItemFolio() {
    var model = {
        LotItemFolio: $('#LotItemFolio').val()
    };

    if (model.LotItemFolio === null || model.LotItemFolio === '')
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetInfoLotItem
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

        $('#LotItem').val(data.Id);
        $('#Lot').val(data.Lot);
        $('#ArticleCode').val(data.Code);
        $('#ArticleName').val(data.Name);
        $('#Shelf').val(data.Shelf);
        $('#Warehouse').val(data.Warehouse);
        $('#CurrentQuantity').val(data.CurrentQuantity);

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function clean() {
    $('#LotItem').val(null);
    $('#Lot').val(null);
    $('#ArticleCode').val(null);
    $('#ArticleName').val(null);
    $('#Shelf').val(null);
    $('#Warehouse').val(null);
    $('#CurrentQuantity').val(null);
}

function saveAdjust() {
    var CurrentQuantity = $('#CurrentQuantity').val();

    var model = {
        LotItem: $('#LotItem').val()
        ,New: $('#NewQuantity').val()
    };

    if (model.LotItem === '' || model.New === null
        || model.New === '' || model.New === null)
        return alertModal(labels.warning, labels.AdjustError1, 'fa fa-times-circle');

    if (CurrentQuantity === model.New)
        return alertModal(labels.warning, labels.AdjustError2, 'fa fa-times-circle');

    showLoading(labels.processing);
    $("#btnSave").hide();

    var request = $.ajax({
        url: urls.NewAdjustWithoutPolicy
        ,method: 'POST'
        ,cache: false
        ,data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            $("#btnSave").show();
            hideLoading();
            return;
        }

        if (data === 3) {
            alertModal(labels.warning, labels.AdjustError3, 'fa fa-times-circle');
            $("#btnSave").show();
            hideLoading();
            return;
        }

        if (data === 4) {
            alertModal(labels.warning, labels.AdjustError4, 'fa fa-times-circle');
            $("#btnSave").show();
            hideLoading();
            return;
        }

        window.location.href = window.location;

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        $("#btnSave").show();
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}