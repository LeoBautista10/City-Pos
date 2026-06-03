'use strict';
$(start);


function start() {
   
    $('#btnSearch').click(search);
 
 

}


function search() {
    showLoading(labels.processing);
    $("#btnSearch").hide();
    $("#FoliosForm").submit();
}




$('#State').change(
    function () {
        $('#City').html('');

        var model = {
            StateId: $('#State').val()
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

                $('#City').append($('<option>', { value: '', text: labels.select + '...' }));
                $.each(data, function (i, item) {
                    $('#City').append($('<option>', {
                        value: item.Value
                        , text: item.Text
                    }));
                });
                $("#City").val('@ViewBag.CityId').change();

                hideLoading();
            });

            request.fail(function (jqXHR, textStatus) {
                hideLoading();
                alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
            });
        }
    });


$('#City').change(
    function () {
        $('#Plaza').html('');

        var model = {
            CityId: $('#City').val()
        };

        if (model.CityId !== null && model.CityId !== '') {
            showLoading(labels.processing);

            var request = $.ajax({
                url: urls.GetPlazaForCity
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

                $('#Plaza').append($('<option>', { value: '', text: labels.select + '...' }));
                $.each(data, function (i, item) {
                    $('#Plaza').append($('<option>', {
                        value: item.Value
                        , text: item.Text
                    }));
                });
                $("#Plaza").val('@ViewBag.PlazaId').change();

                hideLoading();
            });

            request.fail(function (jqXHR, textStatus) {
                hideLoading();
                alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
            });
        }
    });






function toggleCheckbox(checkbox) {
    var inventoryId = $(checkbox).data('id');
    var isChecked = $(checkbox).is(':checked');


    console.log(inventoryId, isChecked)


    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.UpdateCheckboxState
        , method: 'POST'
        , cache: false
        , data: { Id: inventoryId, isChecked: isChecked }
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        if (isChecked) {
            $(checkbox).prop('disabled', true);
        }

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });



}













