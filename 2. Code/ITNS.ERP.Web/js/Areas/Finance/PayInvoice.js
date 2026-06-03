$(start); 
function start() { 
    $('input[name="typePay"]').change(changetypePay);
    $('.CapTopPay').change(CapTopPay);
    changetypePay(); 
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

function sumFormatterTotal(data) {
    field = this.field;
    var total_sum = data.reduce(function (sum, row) {
        
        var valTP = $("#Amount_" + row['InvoiceId']).val();
        //var val = row[field].replace("$", "")
        return (sum) + (parseFloat(valTP) || 0);
    }, 0);
    $("#Deposit").val(total_sum.toFixed(2));
    return '<b id="TotalToPay">$' + total_sum.toFixed(4).replace(/(\d)(?=(\d{3})+\.)/g, "$1,").toString() + '</b>';
}

function CapTopPay() {
    var sum = 0;
    var Amount = parseFloat(this.dataset.amount);
    var row = $('#dtInvoiceP').bootstrapTable('getData');

    //if (row.length == 1)
    //{
    Amount = parseFloat(this.dataset.amount) * 1.10;
    //}

    var Capt = parseFloat(this.value);
    if (Capt > Amount || Capt < 0)
    {
        $("#btnSave").hide();
        alertModal(labels.error, "El monto capturado debe ser mayor a $1 pero menor o igual a $" + Amount.toFixed(4).replace(/(\d)(?=(\d{3})+\.)/g, "$1,").toString(), "fa fa-check-circle");
    }
    else
    {
        $("#btnSave").show();
        $('.CapTopPay').each(function (i, obj) {
            var valTP = obj.value;
            sum += (parseFloat(valTP) || 0);
        });
        $("#Deposit").val(sum.toFixed(4));
        $("#TotalToPay").empty();
        $("#TotalToPay").append("$" + sum.toFixed(4).replace(/(\d)(?=(\d{3})+\.)/g, "$1,").toString());
    }

}

function Conciliarion() {
    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetBanks
        , method: "POST"
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        if (data) {  
            $("#Concept").val('').removeClass("input-validation-error");
            $("#BankReferent").val('').removeClass("input-validation-error");
            $('#BankId').find('option').remove();
            $(".field-validation-error").text('');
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
 
function changetypePay() {

    let typePay = $('input[name="typePay"]:checked').val();
    if (typePay === "0") {
        Conciliarion();
        $("#BankTran").show();
        $("#CreditNote").hide();
        $("#Advance").hide();
    } 
    if (typePay === "1") {
        $("#BankTran").hide();
        $("#CreditNote").hide();
        $("#Advance").show();
        loadAdvance();
        
    } 
    if (typePay === "2") {
        $("#BankTran").hide();
        $("#CreditNote").show();
        $("#Advance").hide();
        loadCreditNote();
        
    } 
} 
 
$("#btnSave").click(function () {
    let typePay = $('input[name="typePay"]:checked').val();

    switch (typePay) {
        case "0":
                SaveBankTran();
            break;
        case "1":
             SaveAdvance();
            break;
        case "2":
              SaveNC();
            break;
    }
    //if ($('input[name="typePay"]:checked').val() === "0") {
    //    SaveBankTran();
    //}
    //if ($('input[name="typePay"]:checked').val() === "1") {
    //    SaveAdvance();
    //}
    //if ($('input[name="typePay"]:checked').val() === "2") {
    //    SaveNC();
    //} 
});

function loadAdvance() {
    showLoading(labels.processing);

    var model = {
        CustomerId: $("#CustomerId").val()
    };

    var request = $.ajax({
        url: urls.GetAdvance
        , method: "POST"
        , data: model
        , cache: false
    });
    request.done(function (data) {
        if (data) {
            $("#dtAdvance").bootstrapTable("load", data);
        } 
        hideLoading();
    });
    request.fail(function (jqXHR, textStatus) {
        alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        hideLoading();
    });
}
 
function loadCreditNote() {
    showLoading(labels.processing);

    var model = {
        CustomerId: $("#CustomerId").val()
    };

    var request = $.ajax({
        url: urls.GetCreditNote
        , method: "POST"
        , data: model
        , cache: false
    });
    request.done(function (data) {
        if (data) {
            $("#dtCreditNT").bootstrapTable("load", data);
        }
        hideLoading();
    });
    request.fail(function (jqXHR, textStatus) {
        alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        hideLoading();
    });
}

function SaveBankTran()
{
    var row = $('#dtInvoiceP').bootstrapTable('getData');
    $.each(row, function (index, value) {
        row[index].ToPay = $("#Amount_" + row[index].InvoiceId ).val();
    });

    if ($("#WayToPayId").val() != "") {
        showLoading(labels.processing);

        var model = {
            Invoices: row
            , BankId: $("#BankId").val()
            , TypeTransactionId: 3
            , Concept: $("#Concept").val()
            , BankReferent: $("#BankReferent").val()
            , Deposit: $("#Deposit").val()
            , ExchangeRate: $("#ExchangeRate").val()
            , DateBank: $("#DateBank").val()
            , OperationNumber: $("#OperationNumber").val()
            , WayToPayId: $("#WayToPayId").val()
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

                window.location.href = urls.Conciliation;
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
            hideLoading();
        });
    }
}

function SaveAdvance()
{
    showLoading(labels.processing);
    var AdvanceList = 0;
    var InvoiceList = 0;
    $.each($('#dtAdvance').bootstrapTable('getSelections'), function (key, value) {
        AdvanceList = parseInt(value.Id);
    });
    $.each($('#dtInvoiceP').bootstrapTable('getData'), function (key, value) {
        InvoiceList = parseInt(value.InvoiceId);
    });

    if (AdvanceList != 0 && InvoiceList != 0 && ($("#TotalA").val() != "" || $("#TotalA").val() != "0")) {
        var model = {
            AdvanceList: AdvanceList
            , InvoiceList: InvoiceList
            , TotalA: $("#TotalA").val()
        };

        var request = $.ajax({
            url: urls.SaveAssigned
            , method: "POST"
            , data: model
            , cache: false
        });

        request.done(function (data) {
            $("input").removeClass("input-validation-error");
            $(".field-validation-error").text('');
            if (data.success) {
                window.location.href = urls.Conciliation;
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
            hideLoading();
        });
    }
    else
    {
        alertModal(labels.error, "El monto aplicar es requerido", "fa fa-check-circle"); 
    }
}
 
function SaveNC() {
    showLoading(labels.processing);
    var NCList = 0;
    var InvoiceList = 0;
    $.each($('#dtCreditNT').bootstrapTable('getSelections'), function (key, value) {
        NCList = parseInt(value.Id);
    });
    $.each($('#dtInvoiceP').bootstrapTable('getData'), function (key, value) {
        InvoiceList = parseInt(value.InvoiceId);
    });

    if (NCList != 0 && InvoiceList != 0) {
        var model = {
            NCList: NCList
            , InvoiceList: InvoiceList
        };

        var request = $.ajax({
            url: urls.SaveNC
            , method: "POST"
            , data: model
            , cache: false
        });

        request.done(function (data) {
            $("input").removeClass("input-validation-error");
            $(".field-validation-error").text('');
            if (data.success) {
                window.location.href = urls.Conciliation;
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
            hideLoading();
        });
    }
}

$('#DateBank').change(function () {
    if ($("#CurrencyId").val() != '1') {
        showLoading(labels.processing);
        var model = {
            Date: $("#DateBank").val()
            , CurrencyId: $("#CurrencyId").val()
        };
        var request = $.ajax({
            url: urls.GetTC
            , method: "POST"
            , data: model
            , cache: false
        });
        request.done(function (data) {
            $("#ExchangeRate").val(data);
            hideLoading();
        });
        request.fail(function (jqXHR, textStatus) {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
            hideLoading();
        });
    }
});