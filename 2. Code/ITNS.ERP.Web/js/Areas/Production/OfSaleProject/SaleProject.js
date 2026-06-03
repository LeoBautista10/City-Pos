"use strict";

$(start);

function start() {
    $("#btnSearch").click(search);
    $('#btnStartModal').click(startProject);
}

function openModalStart(Sale) {
    $('#Sale').val(Sale);
    $("#StartProjectModal").appendTo("body").modal("show");
}

function startProject() {
    var Sale = $('#Sale').val();

    showLoading(labels.processing);

    var model = {
        Sale: Sale
    };

    var request = $.ajax({
        url: urls.StartProject
        ,method: "POST"
        ,cache: false
        ,data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $("#SaleProjectForm").submit();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function search() {
    showLoading(labels.processing);
    $("#btnSearch").hide();
    $("#SaleProjectForm").submit();
}

function close() {

}