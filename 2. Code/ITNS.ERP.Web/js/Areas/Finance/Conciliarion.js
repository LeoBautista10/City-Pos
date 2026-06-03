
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

function Conciliarion(InvoiceId, CurrencyId,Amount) {
    showLoading(labels.processing);

    var model = {
        CurrencyId: CurrencyId 
    };

    var request = $.ajax({
        url: urls.GetBanks
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        if (data) {  
            $('#MAddTrans').appendTo("body").modal("show"); 
            $("#Concept").val('').removeClass("input-validation-error");
            $("#BankReferent").val('').removeClass("input-validation-error");
            $("#Deposit").val(Amount).removeClass("input-validation-error");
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
 
function Concilationsearch(InvoiceId, CurrencyId, Amount) {
    showLoading(labels.processing);

    var model = {
        InvoiceId: InvoiceId,
        CurrencyId: CurrencyId,
        Amount: Amount
    };

    var request = $.ajax({
        url: urls.GetBankTansaction
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function (data) {
        if (data) {
            $("#ConAmount").val(Amount);
            $("#ConInvoiceID").val(InvoiceId); 
            $('#MAShearTrans').appendTo("body").modal("show");
            $("#dtBankTransaction").bootstrapTable('load', data);
        } else {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        }
        hideLoading();
    });
    request.fail(function (jqXHR, textStatus) {
    });
} 

function ButtonSelect(value, row) {
    return '<button type="button" onclick="ConcilationSelect(' + row.Id + ')" class="btn btn-outline-info btn-xs" >  ' + labels.select+'  </button >';

}

function DowloadFileId(Id) {
    var url = urls.DownloadFile;
    url = url.replace("ID", String(Id));
    window.open(url, '_blank');
}

$('#btnSearch').click(function () {
    showLoading(labels.processing);
    $('#btnSearch').hide();
    $('#CXPForm').submit();
});
    
$("#btnSaveConcilation").click(function () {
    showLoading(labels.processing);
  
    var model = {
        InvoiceId: $("#InvoiceId").val() 
        , BankId: $("#BankId").val()
        , TypeTransactionId: 2
        , DateBank: $("#DateBank").val()
        ,  Concept: $("#Concept").val()
        ,  BankReferent: $("#BankReferent").val()
        , Deposit: $("#Deposit").val() 
        , Account :"1"
    };

    var request = $.ajax({
        url: urls.ConcilationInvoice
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
                $("#"+ key).addClass("input-validation-error");
                $("#" + key + "Val").text(value);
            });
        }
        hideLoading();
    });
    request.fail(function (jqXHR, textStatus) {
    });
});
 
function ConcilationSelect (Id) {
    showLoading(labels.processing);

    var model = {
        InvoiceId: $("#ConInvoiceID").val()
        , BankTransactionId: Id
    };

    var request = $.ajax({
        url: urls.ConcilationInvoiceSelect
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function (data) {
        if (data)
        {
            $('#btnSearch').click();
        }
        hideLoading();
    });
    request.fail(function (jqXHR, textStatus) {
    });
} 

function stateFormatter(value, row, index) {
    if (row.StatusID != "4" && row.StatusID != "6" && row.StatusID != "11") {
        return {
            disabled: true
        };
    }
    return value;
}

$("#btnSelect").click(function () {
    $('#Warranty').val(false);
    if ($("#dtInvoiceP").bootstrapTable('getSelections').length != 0) {

        showLoading(labels.processing);
        $('#CXPForm').attr('action', urls.PayInvoice);
        var Invoice = [];
        $.each($('#dtInvoiceP').bootstrapTable('getSelections'), function (key, value) {
            Invoice.push(parseInt(value.InvoiceId));
        });
        $('#InvoiceList').val(Invoice);
        var result = ValidationInvoice($('#InvoiceList').val());
        if (result == true) {
             
            $('#btnSelect').hide();
            $('#CXPForm').submit(); 
        }
        else {
            hideLoading();
        }
    }
    else {
        alertModal(labels.information, labels.SelectFacture, "fa fa-check-circle");
    }
});

function Paidwarranty(Id) {

    showLoading(labels.processing);
    $('#CXPForm').attr('action', urls.PayInvoice);
    var Invoice = [];
    Invoice.push(parseInt(Id));
    $('#InvoiceList').val(Invoice);
    $('#Warranty').val(true);
    var result = ValidationInvoice($('#InvoiceList').val());
    if (result == true) { 
        $('#btnSelect').hide();
        $('#CXPForm').submit();
    }
    else {
        hideLoading();
    }
}

function alertModalMD(title, message, titleIcon) {
    $("#alertSpanMD").remove();

    if (title != null && title != "")
        $("#AlertTitleMD").text(title);

    if (message != null && message != "") {
        $("#alertMessageMD li").remove();
        $("#alertMessageMD").append(message);
    }

    if (titleIcon != null && titleIcon != "")
        $("#AlertTitleMD").before("<span id='alertSpanMD' style='width: 35px; height: 30px; float: left;'><i style='margin-top: 4px;' class='" + titleIcon + " fa-2x'></i></span>")

    $("#alertModalMD").appendTo("body").modal("show");
}

function ValidationInvoice(Invoice) {
    var result = false;
    var model = {
        InvoiceList: Invoice 
    };

    var request = $.ajax({
        url: urls.ValidationInvoice
        , method: "POST"
        , data: model
        , cache: false
        , async: false
    });

    request.done(function (data) {
        if (data.success) {
            result= true;
        }
        else
        {
            var error = "";
            $.each(data.Error, function (index, value) {
                error = error + "<li>" + value + "</li>";
            });
            if (error != "") {
                alertModalMD(labels.error, error, "fa fa-check-circle");
                result= false;
            }
        } 
    });
    request.fail(function (jqXHR, textStatus) {
    });

    return result;
} 