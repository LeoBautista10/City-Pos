"use strict";

$(start);

function start() {
    $('#btnSave').click(save);
    $('#PlanningHeadId').change(changePlanningHead);

    changePlanningHead();

    if (ids.Order !== '0') {
        $('.infoReadOnly :input').prop('disabled', true);
        $('#btnSave').text("Limpiar").removeClass('btn-success').addClass('btn-warning');
        $('#btnSave').click(reload);

        window.open(urls.VoucherFinishedProduct + "/" + ids.Order, '_blank');
        window.open(urls.LabelFinishedProduct + "/" + ids.Order, '_blank');
    }
    else
        $('#btnSave').click(save);
}

function reload() {
    window.location.href(urls.reload);
}

function save() {
    showLoading(labels.processing);
    $('#btnSave').hide();
    $('#FinishedProductForm').submit();
}

function changePlanningHead() {
    $('#totalProduct').val(null);

    var Head = $('#PlanningHeadId').val();
    if (Head !== null && Head !== "") {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.getFinishedProductByOrder
            ,method: "POST"
            ,cache: false
            ,data: { Head: Head }
        });

        request.done(function (data) {
            if (data === 0) {
                alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }

            $('#registered').val(data.Registered);
            $('#toDeliver').val(data.ToDeliver);
            $('#delivered').val(data.Delivered);
            $('#planned').val(data.Planned);
            $('#StandardPack').val(data.StandardPack);

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            clear();
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
    else
        clear();
}

function clear() {
    $('#registered').val('');
    $('#toDeliver').val('');
    $('#delivered').val('');
    $('#planned').val('');
}