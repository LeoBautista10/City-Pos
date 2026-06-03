'use strict';
$(start);

function start() {
    $("#btnSearch").click(search);
    $('#btnModalSaveCancel').click(saveCancel);
}

function deleteFinishedProduct(Head) {
    dataValues.Head = Head;

    $('#DeleteModal').appendTo('body').modal('show');
}

function saveCancel() {
    var model = {
        HeadId: dataValues.Head
    };

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.DeleteFinishedProduct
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

        $("#FinishedProductForm").submit();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function search() {
    showLoading(labels.processing);
    $("#btnSearch").hide();
    $("#FinishedProductForm").submit();
}