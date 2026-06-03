'use stric';
$(start);


function start() {
    $('#btnSearch').click(search);
    $('#Customer').change(CustomerChange);

    switch (dataValues.Foreig) {
        case "1":
            document.getElementById("Nationality").checked = true;
            break;
        case "2":
            document.getElementById("Foreign").checked = true;
            break;
        case "3":
            document.getElementById("BothOfThem").checked = true;
            break;
    }
    
}



function CustomerChange() {

    $('#ConsignedTo').html('');

    var Id = $(this).val();

    if (Id == "" || Id == null)
        return;

    showLoading(labels.processing);
    var request = $.ajax({
        url: url.GetShipTo
                , method: 'POST'
        , data: { CustomerId: Id }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }


        $('#ConsignedTo').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#ConsignedTo').append($('<option>', {
                value: item.Value
                , text: item.Text
                , Selected: item.Selected
            }));
        });

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function search()  {
    showLoading(labels.processing);
    $("#btnSearch").hide();
    $("#InvoiceRForm").submit();
}