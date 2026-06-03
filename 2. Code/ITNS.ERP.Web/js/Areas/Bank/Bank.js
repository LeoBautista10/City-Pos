'use strict';
$(start);

function start() {
    $('#btnSave').click(save);  
    $('#CountryId').change(changeCountry);
    $('#StateId').change(changeState);  
    changeCountry();
}

function save() {
    showLoading(labels.processing);
    $('#btnSave').hide();
    $('#BankForm').submit();
}
 
//************  Address ************
function changeCountry() {
    $('#StateId').html('');
    $('#CityId').html('');

    var model = {
        CountryId: $('#CountryId').val()
    };

    if (model.CountryId !== null && model.CountryId !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetStateForCountry
            , method: 'POST'
            , data: model
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }

            $('#StateId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#StateId').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });

            if (dataValues.StateId !== '0')
                $("#StateId").val(dataValues.StateId).change();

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

    var model = {
        StateId: $('#StateId').val()
    };

    if (model.StateId !== null && model.StateId !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetCityForState
            , method: 'POST'
            , data: model
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }

            $('#CityId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data, function (i, item) {
                $('#CityId').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });

            if (dataValues.CityId !== '0')
                $("#CityId").val(dataValues.CityId).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}
 