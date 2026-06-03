'use strict';
$(start);

function start() {
    $('#btnSave').click(save);
    $('#ProviderId').change(changeProvider);
    $('#GroupId').change(getArticles);
    $('#CurrencyId').change(getArticles);
    $('#checkSelect').change(changeCheckWrite);
    $('.Quantity').change(calSubtotal);

    if (dataValues.Action === 'DirectDetail')
        $('.infoReadOnly :input').prop('disabled', true);
    else
        changeProvider();
}

function changeProvider() {
    $('#GroupId').html('');

    var model = {
        Provider: $('#ProviderId').val()
    };

    if (model.Provider === null || model.Provider === '') {
        $('#dtDirectQuotation tbody').html('');
        return;
    }   

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetGroupForProvider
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
       
        $.each(data.Group, function (i, item) {
            $('#GroupId').append($('<option>', {
                value: item.Value
                ,text: item.Text
            }));
        });

        $('#CurrencyId').val(data.CurrencyId).change();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function getRequsitionItems() {

}

function getArticles() {
    var tbody = $('#dtDirectQuotation tbody');
    tbody.html('');

    var model = {
        Provider: $('#ProviderId').val()
        ,Group: $('#GroupId').val()
        ,Currency: $('#CurrencyId').val()
    };

    if (model.Provider === null || model.Provider === ''
        || model.Group === null || model.ProvGroupider === ''
    )
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetDirectRequsitionItems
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

        tbody.html(data);

        $('.Quantity').change(calSubtotal);

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function changeCheckWrite() {
    var checked = document.getElementById('checkSelect').checked;
    if (checked)
        $('.selectArticle').attr('checked', true);
    else
        $('.selectArticle').attr('checked', false);
}

function calSubtotal() {
    var $tr = $(this).parent().parent().parent();

    var ArticleId = $tr.find('input[data-ArticleId]').val();
    var NewUnitCost = $tr.find('input[data-UnitCost]').val();


    var tr = $('#dtDirectQuotation tbody tr');
    $.each(tr, function (i, e) {
        var $currentTR = $(e);

        var CurrentArticleId = $currentTR.find('input[data-ArticleId]').val();
        if (CurrentArticleId === ArticleId) {

            var RequisitionQuantity = parseFloat($currentTR.find('input[data-RequisitionQuantity]').val());
            var $Quantity = $currentTR.find('input[data-Quantity]');
            var $SubTotal = $currentTR.find('input[data-SubTotal]');

            if (NewUnitCost !== '' && NewUnitCost !== null
                && $Quantity.val() !== '' && $Quantity.val() !== null
            ) {
                var _UnitCost = parseFloat(NewUnitCost);
                var _Quantity = parseFloat($Quantity.val());

                if (_Quantity > RequisitionQuantity) {
                    _Quantity = RequisitionQuantity;
                    $Quantity.val(RequisitionQuantity);
                }

                var Subtotal = _UnitCost * _Quantity;

                $currentTR.find('input[data-UnitCost]').val(_UnitCost.toFixed(6));
                $SubTotal.val(Subtotal.toFixed(6));
            }
            else {
                $SubTotal.val(0);
            }
        }
    });
}

function save() {
    showLoading(labels.processing);

    if (validation()) {
        $('#btnSave').hide();
        $('#directQuotationForm').submit();
    }
    else {
        hideLoading();
        var msj = labels.DirectQuotationError2 + "; " + labels.UnitCost + " " + labels.GreaterThan + ": 0; " + labels.Quantity + " " + labels.GreaterThan + ": 0. ";
        alertModal(labels.error, msj, 'fa fa-times-circle');
    }
}

function validation() {
    var anyCheck = false;
    var uniCostIsValid = true;
    var quantityIsValid = true;

    var checks = $('.selectArticle');
    $.each(checks, function (a, b) {
        var $check = $(b);
        var isCheck = $check.is(':checked');
        if (isCheck) {
            anyCheck = true;
            var $tr = $check.parent().parent();

            var UnitCost = parseFloat($tr.find('.UnitCost').val());
            if (UnitCost <= 0)
                uniCostIsValid = false;

            var Quantity = parseFloat($tr.find('.Quantity').val());
            if (Quantity <= 0)
                quantityIsValid = false;
        }
    });

    if (anyCheck) {
        if (uniCostIsValid && quantityIsValid)
            return true;
        else
            return false;
    }
    else
        return false;
}