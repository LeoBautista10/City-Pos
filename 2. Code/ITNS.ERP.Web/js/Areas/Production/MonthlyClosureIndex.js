"use strict";

$(start);

function start() {
    $('#btnModalCloseMonthlyClosing').click(closeMonthlyClosing);
    $('#btnModalClose').click(closeModal);
}

function openModal(MonthlyClosing, id, date) {
    dataValues.Id = id;
    var title = labels.Close + ' ' + labels.MonthlyClosing + ': ' + MonthlyClosing;
    $('#divTitle').text(title);
    $('#PolicyDate').val(date);
    $('.input-group.date').datepicker('update');
    $('#MonthlyClosingModal').appendTo('body').modal('show');
}

function closeModal() {
    dataValues.Id = 0;
}

function closeMonthlyClosing() {
    var model = {
        Id: dataValues.Id
        ,PolicyDate: $('#PolicyDate').val()
    };

    if (model.Id === 0
        || model.PolicyDate === null || model.PolicyDate === ''
    )
        return;

    $('#btnModalCloseMonthlyClosing').hide();
    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.CloseMonthlyClosure
        ,method: 'POST'
        ,cache: false
        ,data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            $('#btnModalCloseMonthlyClosing').show();
            hideLoading();
            return;
        }

        location.reload();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        $('#btnModalCloseMonthlyClosing').show();
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}