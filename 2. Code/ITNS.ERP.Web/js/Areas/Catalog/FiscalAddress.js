'use strict';
$(start);

function start() {
    $('#Cat_CountryId').change(ToCountry);
    $('#Cat_StateId').change(ToState);
 

    ToCountry();
   
  

}

function ToCountry() {
    $('#Cat_StateId').html('');
    $('#Cat_CityId').html('');

    var country = $('#Cat_CountryId').val();
    if (country === null || country === '')
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetStatesForCountry
        , method: 'POST'
        , data: { country: country }
        , cache: false
    });

    request.done(function (data) {
        $('#Cat_StateId').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#Cat_StateId').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });

        if (ids.customerBillToStateId !== "")
            $("#Cat_StateId").val(ids.customerBillToStateId).change();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });

}

function ToState() {
    $('#Cat_CityId').html('');

    var country = $('#Cat_CountryId').val();
    var state = $('#Cat_StateId').val();
    if (state !== null && state !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.getCitysForState
            , method: 'POST'
            , data: { state: state }
            , cache: false
        });

        request.done(function (data) {
            $('#Cat_CityId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#Cat_CityId').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });

            if (ids.customerBillToCityId !== 0)
                $('#Cat_CityId').val(ids.customerBillToCityId).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}
