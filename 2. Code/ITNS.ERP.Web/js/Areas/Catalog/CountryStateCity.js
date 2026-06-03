
'use strict';
$(start);

function start() {
    $('#CountryId').change(changeCountry);
    $('#StateId').change(changeState);

    changeCountry();
}

function changeCountry() {
    $('#StateId').html('');
    $('#CityId').html('');

    var country = $('#CountryId').val();
    if (country !== null && country !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetStatesForCountry
            ,method: 'POST'
            ,data: { country: country }
            ,cache: false
        });

        request.done(function (data) {
            $('#StateId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#StateId').append($('<option>', {
                    value: item.Value
                    ,text: item.Text
                }));
            });
            if (ids != undefined) {
                if (ids.stateId != 0)
                    $("#StateId").val(ids.stateId).change();
            }

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }


}

function changeState() {
    $('#CityId').html('');

    var country = $('#CountryId').val();
    var state = $('#StateId').val();
    if (state !== null && state !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.getCitysForState
            , method: 'POST'
            ,data: { state: state }
            ,cache: false
        });

        request.done(function (data) {
            $('#CityId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#CityId').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });

            if (ids != undefined) {
                if (ids.CityId != 0)
                    $('#CityId').val(ids.CityId).change();
            }

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}




