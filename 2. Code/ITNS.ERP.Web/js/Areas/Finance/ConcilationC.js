$(start);

function start() {
    $("#dtInvoiceCXC").bootstrapTable('uncheckAll');
    $("#btSelectAll").hide();
    $('#cmbCustomerId').change(customerChange);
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
    var val = parseFloat(row.AmountER.replace("$", "").replace(/,/g, ""));
    var total = sum + val;
    $("#totalProgram").text("$" + total.toFixed(4).replace(/(\d)(?=(\d{3})+\.)/g, "$1,").toString());
});

$('#dtInvoiceCXC').on('uncheck.bs.table', function (e, row) {
    var sum = parseFloat($("#totalProgram").text().replace("$", "").replace(/,/g, ""));
    var val = parseFloat(row.AmountER.replace("$", "").replace(/,/g, ""));
    var total = sum - val;
    $("#totalProgram").text("$" + total.toFixed(4).replace(/(\d)(?=(\d{3})+\.)/g, "$1,").toString());
});
 
$("#btnSelect").click(function () {
    if ($("#dtInvoiceCXC").bootstrapTable('getSelections').length != 0) {

        $('#CXCForm').attr('action', urls.PayInvoice);
        var Invoice = []; 
        $.each($('#dtInvoiceCXC').bootstrapTable('getSelections'), function (key, value) {
            Invoice.push(parseInt(value.InvoiceId));
        });
        $('#InvoiceList').val(Invoice);

        showLoading(labels.processing);
        $('#btnSelect').hide();
        $('#CXCForm').submit();
         
    }
    else
    {
        alertModal(labels.information, labels.SelectFacture, "fa fa-check-circle");
    } 
});

function Conciliarion(InvoiceId,  Amount) {
    showLoading(labels.processing);
     
    var request = $.ajax({
        url: urls.GetBanks
        , method: "POST" 
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        if (data) {
            $('#MAddTrans').appendTo("body").modal("show");
            $("#TypeTransactionId").val('').trigger('change').removeClass("input-validation-error");
            $("#Concept").val('').removeClass("input-validation-error");
            $("#BankReferent").val('').removeClass("input-validation-error");
            $("#Deposit").val(Amount).removeClass("input-validation-error").prop('disabled', true);
            $("#InvoiceId").val(InvoiceId);
            $(".field-validation-error").text('');
            $('#BankId').find('option').remove();
            $.each(data, function (i, value) {
                if (i == 0) {
                    $('#BankId').append($('<option>').text(value.Text).attr({ 'value': value.Value, selected: 'selected' }));
                }
                else
                { $('#BankId').append($('<option>').text(value.Text).attr('value', value.Value)); }
            });
            $('#BankId').trigger("change");

        } else {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        }
    });
    request.fail(function (jqXHR, textStatus) {
    });
} 
 
$("#btnSaveConcilation").click(function () {
    showLoading(labels.processing); 
    var model = {
        InvoiceId: $("#InvoiceId").val().split(',')
        , BankId: $("#BankId").val()
        , TypeTransactionId: $("#TypeTransactionId").val()
        , Concept: $("#Concept").val()
        , BankReferent: $("#BankReferent").val()
        , Deposit: $("#Total").val()
    }; 
    var request = $.ajax({
        url: urls.ConcilationInvoiceClient
        , method: "POST"
        , data: model
        , cache: false
    }); 
    request.done(function (data) {
        $("input").removeClass("input-validation-error");
        $(".field-validation-error").text('');
        if (data.success) {
            $('#btnSearch').click();
        }
        else {
            $.each(data.errors, function (key, value) {
                $("#" + key).addClass("input-validation-error");
                $("#" + key + "Val").text(value);
            });
        }
        hideLoading();
    });
    request.fail(function (jqXHR, textStatus) {
        alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
    });
});
 
$('#BankId').change(function () {
    showLoading(labels.processing);

    var model = {
        BankId: $('#BankId').val(),
        CurrencyId: $("#cmbCurrencyId").val()
    };

    var request = $.ajax({
        url: urls.GetExchangeRateClient
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function (data) {
        if (data) {
            var total = data * parseFloat($("#Deposit").val());
            $("#ExchangeRate").val(data);
            $("#Total").val(total.toFixed(4));
        } else {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        }
        hideLoading();
    });
    request.fail(function (jqXHR, textStatus) {
        alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
    });
});

function customerChange() {
    let customerId = $('#cmbCustomerId').val();

    if (customerId === null || customerId === "" || customerId === undefined)
        return;

    showLoading(labels.processing);



    var request = $.ajax({
        url: urls.GetCustomerDefaults
        , method: "POS"
        , data: { CustomerId: customerId }
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        if (data !== 0) {
            $('#cmbCurrencyId').val(data.CurrencyId);
        }
        
    });
    request.fail(function (jqXHR, textStatus) {
        hideLoading();
    });
}