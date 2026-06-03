'use strict';
$(start);

function start() {
    $('#CountryId').change(changeCountry);
    $('#btnSave').click(save);
    $('#StateId').change(changeState);
    changeCountry();

}

function save() {
    showLoading(labels.processing);
    $("#btnSave").hide();
    $("#catalogForm").submit();
}

function changeCountry() {
    $('#StateId').html('');

    var country = $('#CountryId').val();
    if (country !== null && country !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.getStatesForCountry
            ,method: 'POST'
            ,data: { country: country }
            ,cache: false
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
                    ,text: item.Text
                }));
            });

            if (ids.stateId != 0)
                $("#StateId").val(ids.stateId).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}

function changeState() {

    $("#dtCity tbody").html('');
    var state = $('#StateId').val();
    if (state !== null && state !== '') {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.getCityForState
            ,method: 'POST'
            ,data: { state: state }
            ,cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }
            $('#dtCity').bootstrapTable('load', data);
            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });

    }
}

function activeFormater(value) {
    if (value) {
        return '<input type="checkbox" checked="checked" class="check-box" disabled="disabled" >';
    } else {
        return '<input type="checkbox" class="check-box" disabled="disabled" >';
    }
}

function editFormater(value) {
  

    return '<div class="widget-toolbar" role="menu"><a href='
        + urls.UpdateURL + '/' + value + ' class="btn btn-sm btn-outline-warning btn-xs" role = "button" title = "' +
        labels.Edit
        + '"><i class="fa fa-edit"></i></a></div>';

}