'use strict';
$(start);

function start() {
    $("#btnSearch").click(search);
    $('#btnModalSaveCancel').click(saveCancel);
    $('#btnModalSaveNoReceptions').click(saveNoReceptions);
    $('#btnSync').click(SyncDataNetSuit);

    $('#PurchaseOrderId').select2({
        minimumInputLength: 3,
        ajax: {
            url: urls.GetPOs,
            type: 'POST',
            dataType: 'json',
            data: function (params) {
                var query = {
                    search: params.term,
                    allStatus:true,
                    type: 'public'
                }
                return query;
            },
            processResults: function (data) {
                return {
                    results: $.map(data, function (item) {
                        return {
                            text: item.Text,
                            id: item.Value
                        }
                    })
                };
            }
        }
    });
}

function cancel(PurchaseOrder, Folio) {
    dataValues.PurchaseOrder = PurchaseOrder;
    var text = labels.Cancel + ' ' + labels.PurchaseOrder + ' ' + labels.Folio + ': ' + Folio;

    $('#spanFolio').text(text);
    $('#CancelModal').appendTo('body').modal('show');
}

function saveCancel() {
    var model = {
        PurchaseOrder: dataValues.PurchaseOrder
        , Clone: $("#CancelAndCloneYes").is(':checked')
    };

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.CancelPurchaseOrder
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
        $('#CancelModal').appendTo('body').modal('hide');
        alertModal("", labels.successfullyProcessed, 'fa fa-times-circle'); 
        

        $("#PurchaseOrderForm").submit();

        //hideLoading();
        if ($("#CancelAndCloneYes").is(':checked')) {
            window.location.replace(urls.Clone + '/' + model.PurchaseOrder);
        }
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function noReceptions(PurchaseOrder, Folio) {
    dataValues.PurchaseOrder = PurchaseOrder;
    var text = labels.NoReception + ' ' + labels.PurchaseOrder + ' ' + labels.Folio + ': ' + Folio;

    $('#spanFolio2').text(text);
    $('#NoReceptionModal').appendTo('body').modal('show');
}

function saveNoReceptions() {
    var model = {
        PurchaseOrder: dataValues.PurchaseOrder
    };

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.NoReceptionsPurchaseOrder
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

        $("#PurchaseOrderForm").submit();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function search() {
    showLoading(labels.processing);
    $("#btnSearch").hide();
    $("#PurchaseOrderForm").submit();
}


function SyncDataNetSuit() {

    showLoading(labels.processing);
    $('#btnSync').hide();

    var request = $.ajax({
        url: urls.SyncDataNetSuit
        , method: 'POST'
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            $('#btnSync').show();
            return;
        }
        $('#btnSearch').hide();
        $('#PurchaseOrderForm').submit();
        hideLoading();
    });
    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        $('#btnSync').show();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function LogSee(Id) {
    showLoading(labels.processing);

    var model = {
        Id: Id
    };

    var request = $.ajax({
        url: urls.LogSee
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        if (data) {
            $('#MNCsearchLog').appendTo("body").modal("show");
            $("#dtLoadLog").bootstrapTable('load', data);

        } else {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        }
    });
    request.fail(function (jqXHR, textStatus) {
    });
}
