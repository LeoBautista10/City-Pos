'use strict';
$(start);

function start() {
    $('#LotItemFolio').change(searchFolio);
    $('#Width').change(calQuantity);
    $('#Long').change(calQuantity);
    $('#btnToPrint').click(print);
}

function searchFolio() {
    var model = {
        Folio: $('#LotItemFolio').val()
    };  

    if (model.Folio !== '' || model.Folio !== null) {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.SearchFolio
            ,method: 'POST'
            ,cache: false
            ,data: model
        });

        request.done(function (data) {
            if (data === 0) {
                alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                $('#LotItemFolio').val('').focus();
                return;
            }

            if (data === 2) {
                alertModal(labels.error, labels.LabelRawMaterialError2, 'fa fa-times-circle');
                hideLoading();
                $('#LotItemFolio').val('');

                setTimeout(function () {
                    $('#LotItemFolio').focus();
                }, 300);
                return;
            }

            if (data === 3) {
                alertModal(labels.error, labels.LabelRawMaterialError3, 'fa fa-times-circle');
                hideLoading();
                $('#LotItemFolio').val('');

                setTimeout(function () {
                    $('#LotItemFolio').focus();
                }, 300);
                return;
            }

            $('#ArticleCode').val(data.ArticleCode);
            $('#Articledescription').val(data.Articledescription);
            $('#ShortArticledescription').val(data.ShortArticledescription);
            $('#Lot').val(data.Lot);
            $('#Reception').val(data.SReception);
            $('#ArticleCode').val(data.ArticleCode);

            hideLoading();

            $('#Width').focus();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
    else {
        $('#ArticleCode').val('');
        $('#Articledescription').val('');
        $('#Lot').val('');
        $('#ArticleCode').val('');
        $('#Reception').val('');
        $('#LotItemFolio').val('').focus();
    }
}

function validation() {
    var isValid = true;
    var ArticleCode = $('#ArticleCode').val();
    var Articledescription = $('#Articledescription').val();
    var Lot = $('#Lot').val();
    var Folio = $('#FolioFolio').val();
    var Quantity = $('#Quantity').val();
    var Width = $('#Width').val();
    var Long = $('#Long').val();
    var M2 = $('#M2').val();
    var Weight = $('#Weight').val();
    var Thickness = $('#Thickness').val();
    var DZA = $('#DZA').val();

    if (ArticleCode === null || ArticleCode === ''
        && Articledescription === null || Articledescription === ''
        && Lot === null || Lot === ''
        && Folio === null || Folio === ''
        && MQuantity2 === null || Quantity === ''
        && Width === null || Width === ''
        && Long === null || Long === ''
        && M2 === null || M2 === ''
        //&& Weight === null || Weight === ''
        //&& Thickness === null || Thickness === ''
        //&& DZA === null || DZA === ''
    ) {

        $('#validationError').show();
        isValid = false;
    }
    else
        $('#validationError').hide();

    return isValid;
}

function calQuantity() {
    var Width = $('#Width').val();
    var Long = $('#Long').val();

    if (Width !== null && Width !== ''
        && Long !== null && Long !== ''
    ) {
        var Quantity = parseFloat(Width) * parseFloat(Long);
        $('#Quantity').val(Quantity.toFixed(6));
        $('#M2').val(Quantity.toFixed(6));
    }
}

function print() {
    if (!validation())
        return;

    $('#RawMaterialForm').submit();
}