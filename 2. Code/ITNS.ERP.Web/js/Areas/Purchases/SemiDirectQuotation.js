'use strict';
$(start);

function start() {
    $('#btnSave').click(save);
    $('#GroupId').change(changeGroup);
    $('#ProviderId').change(changeProvider);
    $('#CurrencyId').change(getArticles);
    $('.UnitCost').change(calSubtotal);
    $('.Quantity').change(calSubtotal);
    $('#checkSelect').change(changeCheckSelect);

    if (dataValues.Action === 'SemiDirectDetail')
        $('.infoReadOnly :input').prop('disabled', true);
    else
        changeGroup();
}

function changeGroup() {
     $('#dtSemiDirectQuotation tbody').html('');
    getProviders();
}

function getProviders() {
    $('#ProviderId').html('');

    var model = {
        Group: $('#GroupId').val()
    };

    if (model.Group === null || model.Group === '')
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetProviders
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

        $('#ProviderId').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#ProviderId').append($('<option>', {
                value: item.Value
                ,text: item.Text
            }));
        });

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function changeProvider() {
    var model = {
        Provider: $('#ProviderId').val()
    };

    if (model.Provider === null || model.Provider === '')
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetDefaultProviderCurrency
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

        $('#CurrencyId').val(data).change();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function getArticles() {
    var tbody = $('#dtSemiDirectQuotation tbody').html('');

    var model = {
        Group: $('#GroupId').val()
        ,Currency: $('#CurrencyId').val()
    };

    if (model.Group === null || model.Group === '')
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetSemiDirectRequsitionItems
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

        $('.UnitCost').change(calSubtotal);
        $('.Quantity').change(calSubtotal);

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function calSubtotal() {
    var $tr = $(this).parent().parent().parent();

    var ArticleId = $tr.find('input[data-ArticleId]').val();
    var NewUnitCost = $tr.find('input[data-UnitCost]').val();
    

    var tr = $('#dtSemiDirectQuotation tbody tr');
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

function changeCheckSelect() {
    var checked = document.getElementById('checkSelect').checked;
    if (checked)
        $('.selectArticle').attr('checked', true);
    else
        $('.selectArticle').attr('checked', false);
}

function save() {
    showLoading(labels.processing);

    if (validation()) {
        $('#btnSave').hide();
        $('#SemiDirectQuotationForm').submit();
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