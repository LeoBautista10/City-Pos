'use strict';
$(start);

function start() {
    $('#btnSearch').click(search);
    $('#btnPendingRequisition').click(pendingReq);
}

function search() {
    showLoading(labels.processing);
    $('#btnSearch').hide();
    $('#QuotationForm').submit();
}

function pendingReq() {
    showLoading(labels.processing);
    
    $('#dtPendingReq').bootstrapTable('destroy');

    $('#pvPendingReqModal').appendTo('body').modal('show');

    var request = $.ajax({
        url: urls.GetPendingReq
        ,method: 'POST'
        ,cache: false
        //,data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        var tbody = $('#dtPendingReq tbody');
        tbody.html('');
        $(data).appendTo(tbody);

        $('#dtPendingReq').bootstrapTable();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}