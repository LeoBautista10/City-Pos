'use strict';
$(start);

function start() {
    $('input[name="ShowDetail"]').change(search);

    search();
}

function search() {
    $('#divTable').html('');

    var ShowDetail = $('input[name="ShowDetail"]:checked').val();

    var model = {
        Inventory: dataValues.Inventory
        ,ShowDetail: ShowDetail// === 'True' ? 1 : 0
    };

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetControlDesk
        ,method: 'POST'
        ,cache: false
        ,data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#divTable').html(data);
        $(".bootstrapTable").bootstrapTable();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}