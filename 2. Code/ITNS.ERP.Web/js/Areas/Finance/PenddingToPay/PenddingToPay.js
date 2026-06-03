$(start);

function start() {
    $("#dtInvoiceCXC").bootstrapTable('uncheckAll'); 
}

function totalTextFormatter(data) {
    return '<h6><b>Total</b><h6>';
}

function sumFormatter(data) {
    field = this.field;
    var total_sum = data.reduce(function (sum, row) {
        var val = row[field].replace("$", "")
        return (sum) + (parseFloat(val.replace(/,/g, "")) || 0);
    }, 0);
    return "<b>$" + total_sum.toFixed(4).replace(/(\d)(?=(\d{3})+\.)/g, "$1,").toString() + "</b>";
}

function stateFormatter(value, row, index) {
    if (row.StatusID === "4") {
        return {
            disabled: true
        };
    }
    return value;
}

function DowloadFileId(Id) {
    var url = urls.DownloadFile;
    url = url.replace("ID", String(Id));
    window.open(url, '_blank');
}

$('#btnSearch').click(function () {
    showLoading(labels.processing);
    $('#btnSearch').hide();
    $('#CXCForm').submit();
});

$('#dtInvoiceCXC').on('check.bs.table', function (e, row) {
    var sum = parseFloat($("#totalProgram").text().replace("$", "").replace(/,/g, ""));
    var val = parseFloat(row.Amount.replace("$", "").replace(/,/g, ""));
    var total = sum + val;
    $("#totalProgram").text("$" + total.toFixed(4).replace(/(\d)(?=(\d{3})+\.)/g, "$1,").toString());
});

$('#dtInvoiceCXC').on('uncheck.bs.table', function (e, row) {
    var sum = parseFloat($("#totalProgram").text().replace("$", "").replace(/,/g, ""));
    var val = parseFloat(row.Amount.replace("$", "").replace(/,/g, ""));
    var total = sum - val;
    $("#totalProgram").text("$" + total.toFixed(4).replace(/(\d)(?=(\d{3})+\.)/g, "$1,").toString());
});

$("#btnSelect").click(function () {
    if ($("#dtInvoiceCXC").bootstrapTable('getSelections').length != 0) { 
        var Invoice = [];
        $.each($('#dtInvoiceCXC').bootstrapTable('getSelections'), function (key, value) {
            Invoice.push(parseInt(value.InvoiceId));
        });
     
        showLoading(labels.processing);
        let _token = getToken();
        var request = $.ajax({
            url: urls.SavePenddingToPay
            , method: 'POST'
            , data: {
                __RequestVerificationToken: _token,
                InvoiceList: Invoice,
            }
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                alertModal(labels.error, labels.anUnexpectedError, 'fas fa-exclamation-circle');
                hideLoading();
                return;
            }
            hideLoading();
            alertModal("Ok", labels.SuccessfullyProcessed, 'far fa-check-circle');
            setTimeout(function () {
                $('#btnSearch').click();
            }, 500);
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fas fa-exclamation-circle');
        });
    }
    else {
        alertModal(labels.information, labels.SelectFacture, "fa fa-check-circle");
    }
});
 
 