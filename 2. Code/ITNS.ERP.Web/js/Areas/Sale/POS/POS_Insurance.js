'use stric';



$(start);


function start() {
 


}

function addInsurance() {


    let Insurance = $('#Cat_ArticleId_Insurance').val();
    let ArticleName = $('#ArticleName_Insurance').val();
    let Price = $('#TypeSeguro').val();


    var tbody = $('#dtPOSItems > tbody');
    var html = "";

    html += itemRowHtml(
        tbody.children().length,
        Insurance,
        Insurance,
        ArticleName,
        false,
        1,
        1,
        parseFloat(Price),
        parseFloat(Price), "", false, [], true
    );


    $(html).appendTo(tbody);


    $('.PosItemDeleteRow').click(removeRowTbPoItems);
    numeric();
    integer();
    $('.Quantity').change(quantityChange);
    $('.Price').change(priceChange);
    subtotalRows();
    enabledDisabledBtnSave();


    $('#pvModalInsurance').appendTo('body').modal('hide');
    openModalPayment();

}


function insurance(price, TimeFinaciamiento) {
    console.log("aa este avalor le hare la cionsulta del seguro" + price)


    $('#TypeSeguro').html('');
    if (price === null || price === '')
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetSeguro
        , method: 'POST'
        , cache: false
        , data: { Price: price, TimeFinaciamiento: TimeFinaciamiento }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#TypeSeguro').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#TypeSeguro').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });



        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });



}