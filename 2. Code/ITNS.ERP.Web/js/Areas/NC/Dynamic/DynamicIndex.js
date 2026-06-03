'use strict';
$(function () {

    $('#ConvenioId').change(changeSocio);
    if ($('#ConvenioId').val()) {
        changeSocio();
    }
    $("#btnSearch").click(function () {
        showLoading(datavalues.Processing);
        $("#btnSearch").hide();
        $("#FormDynamic").submit();
    });
    $("#btnSave")
        .removeClass("btn-outline-success btn-xs")
        .addClass("btn btn-primary");

    $("#btnSave").click(function () {
        showLoading(datavalues.Processing);
        $("#FormDynamic").attr("action", urls.btnSave);
        $("#btnSave").hide();
        $("#FormDynamic").submit();
    });

    $("#btnBackSpace").click(function () {
        showLoading(datavalues.Processing);
        $("#btnBackSpace").hide();
        $("#FormDynamic").submit();
    });

    $('#PonderacionCliente, #PonderacionCredito, #PonderacionRenovacion').on('input', function () {
        updateTotal();
    });
    updateTotal();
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

function updateTotal() {
    var total = 0;

    var cliente = parseFloat($('#PonderacionCliente').val()) || 0;
    var credito = parseFloat($('#PonderacionCredito').val()) || 0;
    var renovacion = parseFloat($('#PonderacionRenovacion').val()) || 0;

    total = cliente + credito + renovacion;

    $('#Total').val(total.toFixed(2));
}
