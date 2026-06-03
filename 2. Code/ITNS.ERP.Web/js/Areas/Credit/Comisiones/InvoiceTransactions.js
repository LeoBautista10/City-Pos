'use stric';
$(function () {
    $("#btnGeneric").removeClass("btn btn-outline-info")
        .addClass("btn btn-outline-success")
        .html('<i class="fas fa-cog"></i> ' + Process);

    $("#btnCancelInvoice")
        .removeClass("btn-outline-success")
        .addClass("btn-outline-danger")
        .html('<i class="fas fa-times"></i> ' + CancelInvoices)
        .removeAttr("title");

    $("#btnBasic")
        .html('<i class="fas fa-sync"></i> ' + Refresh)
        .on('click', function () {
            location.reload();
        });

    $(document).on('change', '#checkAllToProcess', function () {
        checkAllToProcessChange.apply(this);
    });

    $(document).on('keydown', '.bootstrap-table .search input', function (e) {
        if (e.key === 'Enter') {
            e.preventDefault();
            return false;
        }
    });

});

function FRequestBilling() {
    showLoading(Processing);

    var Ids = [];

    $('.toProcess:checked').each(function () {
        Ids.push($(this).val());
    });

    let request = $.ajax({
        url: urls.RequestBilling,
        method: 'POST',
        contentType: 'application/json; charset=utf-8',
        data: JSON.stringify(Ids),
    });

    request.done(function (data) {
        hideLoading();
        if (data.Estatus) {
            Swal.fire({
                icon: "success",
                title: "Solicitud de facturación enviada",
                allowOutsideClick: false,
                allowEscapeKey: false,
                animation: false,
                text: "Las transacciones seleccionadas han sido enviadas para facturación.",
            }).then(() => {
                location.reload();
            });
        } else {
            SwalErrorMsgV(data.Message);
        }
    });

    request.fail(function () {
        hideLoading();
        SwalError();
    });
}
function FCancelBilling() {
    showLoading(Processing);

    var Ids = [];

    $('.toProcess:checked').each(function () {
        Ids.push($(this).val());
    });

    let request = $.ajax({
        url: urls.CancelBilling,
        method: 'POST',
        contentType: 'application/json; charset=utf-8',
        data: JSON.stringify(Ids),
    });

    request.done(function (data) {
        hideLoading();
        if (data.Estatus) {
            Swal.fire({
                icon: "success",
                title: "Cancelacion de facturación enviada",
                allowOutsideClick: false,
                allowEscapeKey: false,
                animation: false,
                text: "Las transacciones seleccionadas fueron excluidas del proceso de facturación.",
            }).then(() => {
                location.reload();
            });
        } else {
            SwalErrorMsgV(data.Message);
        }
    });

    request.fail(function () {
        hideLoading();
        SwalError();
    });
}

function SwalErrorMsgV(msg) {
    Swal.fire({
        icon: "error",
        title: "Error",
        allowOutsideClick: false,
        allowEscapeKey: false,
        animation: false,
        text: msg
    });
}

function checkAllToProcessChange(e) {

    let ToProcessAllChecked = $(this).is(':checked');

    let lista = $('.toProcess');

    if (ToProcessAllChecked) {
        lista.prop('checked', true);
    } else {
        lista.prop('checked', false);
    }

}











