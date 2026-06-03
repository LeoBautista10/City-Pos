'use strict';
$(function () {

    $('#ConvenioId').change(changeSocio);
    if ($('#ConvenioId').val()) {
        changeSocio();
    }
    $('.integer-signed').each(function () {
        $(this).trigger('input');
    });
    $("#btnSearch").click(function () {
        showLoading(datavalues.Processing);
        $("#btnSearch").hide();
        $("#FormDynamicRenewalPoints").submit();
    });
    $("#btnSave")
        .removeClass("btn-outline-success btn-xs")
        .addClass("btn btn-primary");

    $("#btnSave").click(function () {
        showLoading(datavalues.Processing);
        $("#FormDynamicRenewalPoints").attr("action", urls.btnSave);
        $("#btnSave").hide();
        $("#FormDynamicRenewalPoints").submit();
    });

    $("#btnBackSpace").click(function () {
        showLoading(datavalues.Processing);
        $("#btnBackSpace").hide();
        $("#FormDynamicRenewalPoints").submit();
    });

});
function changeSocio() {
    $('#SocioId').html('');

    var convenioId = $('#ConvenioId').val();
    var socioSeleccionado = datavalues.ViewBagSocioId;

    if (convenioId !== null && convenioId !== '') {
        showLoading(datavalues.Processing);

        $.ajax({
            url: urls.GetSociosForConvenio,
            method: 'POST',
            data: { ConvenioId: convenioId },
            cache: false
        })
            .done(function (data) {
                if (!data || data.length === 0) {
                    $('#SocioId').append($('<option>', { value: '', text: datavalues.SelectAnOption + '...' }));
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
    }
}

