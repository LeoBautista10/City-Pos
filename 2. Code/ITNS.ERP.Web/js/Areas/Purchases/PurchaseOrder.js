'use strict';
$(start);

function start() {
    $('#btnSave').click(save);
    $('.UnitCost').change(changeUnitCost);

    if (dataValues.Action === 'Detail' || dataValues.Action === 'Authorization' || dataValues.Action === 'EditAfterAuthorization')
        $('.infoReadOnly :input').prop("disabled", true);

    if (dataValues.Action === 'EditAfterAuthorization') {
        $('.UnitCost').prop("disabled", false);
        $('.ArticleQuantity').prop("disabled", false);
        $('.ArticleQuantity').prop("readonly", false);
        $('.OpenPO').prop("disabled", false);
        $('.toReturn').change(changeUnitCost);
        $('.OpenPurchaseOrder').prop('disabled', false);
        $('#CustomAgentId').prop("disabled", false);
        $('#Observation').prop("disabled", false);
        
    }
    

    $('.Retention').change(changeRetention);
    changeRetention();
    getForeingProvider();
    changeUnitCost();

    $('.ArticleQuantity').change(chhangeArticleQuantity);

    $('.ZeroRate').change(changeZeroRate);
    changeZeroRate();

}

function chhangeArticleQuantity() {

   
    if (parseFloat($(this).val()) <= 0)
        $(this).val(1);
        
   
    var $tr = $(this).parent().parent();
    var Quantity = parseFloat($(this).val());//$tr.find('input[data-Quantity]').val();
    var UnitCost = $tr.find('input[data-unitcost]').val();
    var Subtotal = parseFloat(UnitCost) * parseFloat(Quantity);
    
    $tr.find('input[data-subtotal]').val(Subtotal.toFixed(6));

    calTotal();
    
}

function changeUnitCost() {
    var $tr = $(this).parent().parent().parent();
    var Quantity = $tr.find('input[data-Quantity]').val();
    var Subtotal = parseFloat($(this).val()) * parseFloat(Quantity);

     $tr.find('input[data-subtotal]').val(Subtotal.toFixed(6));

    calTotal();
}

function calTotal() {
    var subtotals = $('#dtArticles input[data-subtotal]');
    var total = 0;
    var subtotal = 0;
    var totalIVA = 0;
    var IVA = parseFloat(dataValues.IVA) / 100;

    var Foreign = $('#ProviderForeign').val();
    var ZeroRate = $('input[name="ZeroRate"]:checked').val();

    $.each(subtotals, function (key, value) {
        var item = $(value).val();
        if (dataValues.Foreign === 'True' || dataValues.Foreign=='true' || (ZeroRate === 'true' || ZeroRate === 'True')) {
            if (item !== null && item !== '')
                total += parseFloat(item);

            $('#Total').val(total.toFixed(6));
        }
        else {
            if (item !== null && item !== '') {
                subtotal += parseFloat(item);
                totalIVA = subtotal * IVA;
                total = subtotal + totalIVA;

             
            }
        }
    });

    $('#TotalIVA').val(totalIVA.toFixed(6));
    $('#Subtotal').val(subtotal.toFixed(6));
    $('#Total').val(total.toFixed(6));
}

function save() {
    showLoading(labels.processing);
    $('#btnSave').hide();
    $('.infoReadOnly :input').prop("disabled", false);
    $('#purchaseOrderForm').submit();
}

function changeRetention() {

    var Retention = $('input[name="Retention"]:checked').val();

    if (Retention === "True") {
        //$('.trRetencion').show("slow");
        $('.retention_value').show("slow");
        ///$('#tfootTotalText').html(labels.Subtotal);
    }
    else {
        //$('.trRetencion').hide("slow");
        $('.retention_value').hide("slow");
        // $('#tfootTotalText').html(labels.Total);
    }


}

function getForeingProvider() {
    var Id = $('#ProviderId').val();

    if (Id === null || Id === "")
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetProviderForeing
        , method: 'POST'
        , cache: false
        , data: { ProviderId: Id }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }


        var retention = true;
        if (dataValues.Action == "Edit" || dataValues.Action=="Detail")
            retention = false;
        else
        if ($('input[name="TypePurchase"]:checked').val() === "False")
            retention = false;

        showHideDivRentention(data, retention);

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });

}

function showHideDivRentention(ProviderForeing, PuchaseProduct) {
    if (ProviderForeing === false && PuchaseProduct === false)
        $('.div_retention').show('slow');
    else
        $('.div_retention').hide('slow');

}

function changeZeroRate() {
    var ZeroRate = $('input[name="ZeroRate"]:checked').val();


    if (ZeroRate === 'true' || ZeroRate === 'True') {
        $('.withIVA').hide();
        subtotalItem();
    } else {
        $('.withIVA').show();
        subtotalItem();
    }


}

function subtotalItem() {
    var $tr = $(this).parent().parent();
    var Quantity = $tr.find('input[data-quantity]').val();
    var UnitCost = $tr.find('input[data-unitcost]').val();
    var Subtotal = parseFloat(UnitCost) * parseFloat(Quantity);

    $tr.find('input[data-subtotal]').val(Subtotal.toFixed(6));

    calTotal();
}
