'use strict';
$(start);

function start() {
    $('#LotItemFolio').change(searchFolio);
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
                alertModal(labels.error, labels.LabelFinishedProductError1, 'fa fa-times-circle');
                hideLoading();
                $('#LotItemFolio').val('');

                setTimeout(function () {
                    $('#LotItemFolio').focus();
                }, 300);
                return;
            }

            $('#Id').val(data.Id);
            $('#Lot').val(data.Lot);
            $('#ArticleCode').val(data.ArticleCode);
            $('#ArticleName').val(data.ArticleName);
            $('#Quantity').val(data.Quantity);
            $('#StandardPack').val(data.StandardPack);

            $('#StandardPack').prop('readonly', false);

            hideLoading();

            $('#StandardPack').focus();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
    else {
        $('#Id').val('');
        $('#Lot').val('');
        $('#ArticleCode').val('');
        $('#ArticleName').val('');
        $('#Quantity').val('');
        $('#StandardPack').val('');
        $('#StandardPack').prop('readonly', true);

        $('#LotItemFolio').val('').focus();
    }
}

function validation() {
    var isValid = true;

    var Id = $('#Id').val();
    var LotItemFolio = $('#LotItemFolio').val();
    var Lot = $('#Lot').val();
    var ArticleCode = $('#ArticleCode').val();
    var ArticleName = $('#ArticleName').val();
    var Quantity = $('#Quantity').val();
    var StandardPack = $('#StandardPack').val();

    var nQuantity = parseFloat(Quantity);
    var nStandardPack = parseFloat(StandardPack);


    if (Id === null || Id === ''
        || LotItemFolio === null || LotItemFolio === ''
        || Lot === null || Lot === ''
        || ArticleCode === null || ArticleCode === ''
        || ArticleName === null || ArticleName === ''
        || Quantity === null || Quantity === ''
        || StandardPack === null || StandardPack === ''
        || nQuantity <= 0
        || nStandardPack <= 0
    ) {
        $('#validationError').show();
        isValid = false;
    }
    else
        $('#validationError').hide();

    return isValid;
}

function print() {
    if (!validation())
        return;

    $('#FinishedProductForm').submit();
}