

$("#btnSearch").click(function () {
    showLoading(labels.processing);

    var model = {
        PPInvoiceId: $("#ID").val(),
        Start: $("#DateStart").val(),
        End: $("#DateEnd").val()
    };

    var request = $.ajax({
        url: urls.LoadPIcking
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        if (data) { 
            $("#dtPickingLoad").bootstrapTable('load', data);

        } else {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        }
    });
    request.fail(function (jqXHR, textStatus) {
    });
});


$("#btnSave").click(function () {
    showLoading(labels.processing);

    var model = {
        PPInvoiceId: $("#ID").val(),
        PurchaseOrderId: $("#dtPickingLoad").bootstrapTable('getSelections')
    };

    var request = $.ajax({
        url: urls.SelectPIcking
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        if (data) {
            window.location.reload(); 
        } else {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        }
    });
    request.fail(function (jqXHR, textStatus) {
    });
});