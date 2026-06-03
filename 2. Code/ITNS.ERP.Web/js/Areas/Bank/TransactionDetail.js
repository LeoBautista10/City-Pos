
function ConcilationFormatter(value, row, index) {
    if (row.Concilation === "True" || row.Ch_Cancel === "True") {
        return { 
            checked: true
        };
    }
    return { 
        checked: false
    };
}


$('#dtTransacDetail').on('check.bs.table', function (e, row) {
    showLoading(labels.processing);
    var model = {
        TransactionId: row.Id 
    };

    var request = $.ajax({
        url: urls.UpdateConcilation
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        if (data) {
            $("#btnSearch").click(); 
        }  
    });
    request.fail(function (jqXHR, textStatus) {
    });
});
$('#dtTransacDetail').on('uncheck.bs.table', function (e, row) {
    showLoading(labels.processing);
    var model = {
        TransactionId: row.Id
    };

    var request = $.ajax({
        url: urls.UpdateConcilation
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        if (data) {
            $("#btnSearch").click();
        }
    });
    request.fail(function (jqXHR, textStatus) {
    });
});


function SendEmail(Id) {
    showLoading(labels.processing);
    var model = {
        Id: Id
    };

    var request = $.ajax({
        url: urls.SendEmail
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        if (data) {
            alertModal(labels.information, labels.successfullyProcessed, 'fa fa-times-circle');
        }
        hideLoading();
    });
    request.fail(function (jqXHR, textStatus) {
    });
}