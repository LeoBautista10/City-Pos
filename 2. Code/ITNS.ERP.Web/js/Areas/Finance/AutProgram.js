$(start);

function start() {
    $("#dtInvoiceP").bootstrapTable('uncheckAll');
    $("#btSelectAll").hide();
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
    return "<b>$" + total_sum.toFixed(2).replace(/(\d)(?=(\d{3})+\.)/g, "$1,").toString() + "</b>";
}

function stateFormatter(value, row, index) {
    if (row.StatusID === "11") {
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

function CancelInvoce(Id) {
    showLoading(labels.processing);
    $('#MAuthorize').appendTo("body").modal("show");
    $('#InvID').val(Id);
    $('#MAuthorizeTitle').text(labels.RejInvoice);
    $('#MAuthorizeMessage').text(labels.RejQuestion);
    hideLoading();
}


$("#btnAuthorize").click(function () {
    showLoading(labels.processing);

    var model = {
        Id: $("#InvID").val()
    };
    var request = $.ajax({
        url: urls.CancelAut
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        if (data == "1") {
            $("#btnSearch").click();

        } else if (data == "0") {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        }
    });
    request.fail(function (jqXHR, textStatus) {
    });
});

$('#btnSearch').click(function () {
    showLoading(labels.processing);
    $('#btnSearch').hide();
    $('#CXPForm').submit();
});

$('#dtInvoiceP').on('check.bs.table', function (e, row) {
    var sum = parseFloat($("#totalProgram").text().replace("$", "").replace(/,/g, ""));
    var val = parseFloat(row.AmountER.replace("$", "").replace(/,/g, ""));
    var total = sum + val;
    $("#totalProgram").text("$" + total.toFixed(2).replace(/(\d)(?=(\d{3})+\.)/g, "$1,").toString());
});

$('#dtInvoiceP').on('uncheck.bs.table', function (e, row) {
    var sum = parseFloat($("#totalProgram").text().replace("$", "").replace(/,/g, ""));
    var val = parseFloat(row.AmountER.replace("$", "").replace(/,/g, ""));
    var total = sum - val;
    $("#totalProgram").text("$" + total.toFixed(2).replace(/(\d)(?=(\d{3})+\.)/g, "$1,").toString());
});

//Funccion de programación. 
$("#btnSelect").click(function () {
    showLoading(labels.processing);
    var list = [];
    $.each($("#dtInvoiceP").bootstrapTable('getSelections'), function (i, item) {
        console.log(item.InvoiceId);
        list.push(item.InvoiceId);
    });
    var listRe = [];
    $.each($("#dtInvoiceP").bootstrapTable('getData'), function (i, item) {
        console.log(item.InvoiceId);
        if (list.includes(item.InvoiceId) == false) {
            listRe.push(item.InvoiceId);
        }
    });
    var model = {
        InvoicesAut: list,
        InvoicesRe: listRe
    };

    var request = $.ajax({
        url: urls.UpdateProgram
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        if (data) {
            $("#btnSearch").click();

        } else {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        }
    });
    request.fail(function (jqXHR, textStatus) {
    });
});

$("#btndowload").click(function () {
    var listRe = [];
    $.each($("#dtInvoiceP").bootstrapTable('getData'), function (i, item) {
        listRe.push(item.InvoiceId);
    });
    $("#InvoicesAut").val(listRe);
    $("#PDFForm").attr('action', urls.DowLoadPDF);
    $("#PDFForm").attr('target', "_blank");
    $("#PDFForm").submit();
});