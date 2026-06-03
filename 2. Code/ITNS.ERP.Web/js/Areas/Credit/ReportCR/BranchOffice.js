'use stric';
$(function () {
    $('#ConvenioId').change(changeSocio);

    if ($('#ConvenioId').val()) {
        changeSocio();
    }
    $('#StateId').change();

});
$('#StateId').change(
    function () {
        $('#CityId').html('');

        var model = {
            StateId: $('#StateId').val()
        };

        if (model.StateId !== null && model.StateId !== '') {
            showLoading(Processing);

            var request = $.ajax({
                url: urls.GetCityForState
                , method: 'POST'
                , data: model
                , cache: false
            });

            request.done(function (data) {
                if (data === 0) {
                    SwalError();
                    hideLoading();
                    return;
                }

                $('#CityId').append($('<option>', { value: '', text: Select }));
                $.each(data, function (i, item) {
                    $('#CityId').append($('<option>', {
                        value: item.Value
                        , text: item.Text
                    }));
                });
                $("#CityId").val('@ViewBag.CityId').change();

                hideLoading();
            });

            request.fail(function (jqXHR, textStatus) {
                hideLoading();
                SwalError();
            });
        }
    });

function changeSocio() {
    $('#SocioId').html('');

    var convenioId = $('#ConvenioId').val();
    var socioSeleccionado = ViewBagSocioId;

    if (convenioId !== null && convenioId !== '') {
        showLoading(Processing);

        $.ajax({
            url: urls.GetSociosForConvenio,
            method: 'POST',
            data: { ConvenioId: convenioId },
            cache: false
        })
            .done(function (data) {
                if (!data || data.length === 0) {
                    $('#SocioId').append($('<option>', { value: '', text: SelectAnOption + '...' }));
                    $('#SocioId').val('');
                } else {
                    $.each(data, function (i, item) {
                        $('#SocioId').append($('<option>', {
                            value: item.Value,
                            text: item.Text
                        }));
                    });

                    if (socioSeleccionado && data.some(x => x.Value == socioSeleccionado)) {
                        $('#SocioId').val(socioSeleccionado);
                    } else {
                        $('#SocioId').val(data[0].Value);
                    }
                }

                hideLoading();
                $('#SocioId').change();
            })
            .fail(function () {
                hideLoading();
                SwalError();
            });
    } else {
        $('#SocioId').html('');
        $('#SocioId').append($('<option>', { value: '', text: Select + '...' }));
        $('#SocioId').append($('<option>', { value: 0, text: Empty }));

        $('#SocioId').val('');
    }
}


