'use stric';
$(start);

function start() {
    $('#btnCancelInvoice').click(cancelInvoice);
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

function Conciliarion(InvoiceId, Amount) {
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
            $("#Deposit").val(Amount).removeClass("input-validation-error");
            $("#ToPayInvoice").val(Amount);
            $("#InvoiceId").val(InvoiceId);
            $(".field-validation-error").text('');
            $('#BankId').find('option').remove();
            $("#btnSaveConcilation").show();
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
        CurrencyId: CurrencyId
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
    if (row.Amount >= parseFloat($("#ConAmount").val())) {
        return '<button type="button" onclick="ConcilationSelect(' + row.Id + ')" class="btn btn-outline-info btn-xs" >  ' + labels.select +'   </button >';
    }
    return '';

}

$('#btnSearch').click(function () {
    showLoading(labels.processing);
    $('#btnSearch').hide();
    $('#CXCForm').submit();
});
 
$("#btnSaveConcilation").click(function () {
    showLoading(labels.processing); 
        var model = {
            InvoiceId: $("#InvoiceId").val()
            , BankId: $("#BankId").val()
            , TypeTransactionId: $("#TypeTransactionId").val()
            , Concept: $("#Concept").val()
            , BankReferent: $("#BankReferent").val()
            , Deposit: $("#Deposit").val()
        };

        var request = $.ajax({
            url: urls.ConcilationInvoice
            , method: "POST"
            , data: model
            , cache: false
        });

        request.done(function (data) {
            if (data.success) {
                $("input").removeClass("input-validation-error");
                $(".field-validation-error").text('');
                if (data.success) {
                    $("#btnSaveConcilation").hide();
                    $('#btnSearch').click();
                }
                else {
                    $.each(data.errors, function (key, value) {
                        $("#" + key).addClass("input-validation-error");
                        $("#" + key + "Val").text(value);
                    });
                }
            }
            else
            {
                alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle"); 
            }
            hideLoading();
        });
        request.fail(function (jqXHR, textStatus) {
        });
     
});
 
function ConcilationSelect(Id) {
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
        if (data) {
            $('#btnSearch').click();
        }
        hideLoading();
    });
    request.fail(function (jqXHR, textStatus) {
    });
} 

$('#BankId').change(function () {
    showLoading(labels.processing);

    var model = {
        BankId: $('#BankId').val(),
        InvoiceId:$("#InvoiceId").val()
    };

    var request = $.ajax({
        url: urls.GetExchangeRate
        , method: "POST"
        , data: model
        , cache: false
    }); 

    request.done(function (data) {
        if (data) {
            var total = data * parseFloat($("#ToPayInvoice").val());
            $("#ExchangeRate").val(data);
            $("#Total").val(total.toFixed(4));
        } else {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        }
        hideLoading();
    });
    request.fail(function (jqXHR, textStatus) {
    });
});
 
function cancelInvoice() {

    var Id = $('#IDCancelInvoice').val();

    if (Id == null || Id == "")
        return;

    var status = $('input[name="StatusInvoice"]:checked').val();
    if (status == null || status == "") {
        Alert(labels.selectAnOption, "error");
        AddClassValidation(false, 'StatusInvoice', labels.Required);
        return;
    }

    if (status == 'False') {
        $('#modalCancelInvoice').appendTo('body').modal('hide');
        return;
    }


    var Comments = $('#Comments').val();

    if (status == 'True' && (Comments == null || Comments == "")) {
        Alert(labels.Comments + " " + labels.Required2, "error");
        AddClassValidation(false, 'Comments', labels.Required);
        return;
    }


    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.CancelInvoice
        , method: 'POST'
        , data: {
            InvoiceId: Id
            , Comments: Comments
        }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            Alert(labels.anUnexpectedError, "error");
            hideLoading();
            return;
        }

        if (data.Error) {
            Alert(data.Msj, "error");
            hideLoading();
        } else {
            Alert(labels.SuccessfullyProcessed, "success");
            $('#modalCancelInvoice').appendTo('body').modal('hide');
            location.reload();
        }

    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Alert(labels.failConnectServer, "error");
    });
}

function getDataInvoice(Id) {

    if (Id != "" && Id != null) {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetDataInvoice
            , method: 'POST'
            , data: {
                Id: Id
            }
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                Alert(labels.anUnexpectedError, "error");
                hideLoading();
                return;
            }
            $('#FolioInvoice').html(data.Folio);
            if (data.CancelInvoice) {
                $('#OperationModal').html(labels.cancel)
                $('#lblStatusInvoice').text(labels.cancel);
            } else {
                $('#OperationModal').html(labels.creditNote);
                $('#lblStatusInvoice').text(labels.issueCreditNote);
            }
            $('#IDCancelInvoice').val(Id);

            $('#modalCancelInvoice').appendTo('body').modal('show');
            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            Alert(labels.failConnectServer, "error");
        });
    }

}

function AddClassValidation(Valid, Id, text) {
    if (Valid) {
        $('#' + Id).removeClass("input-validation-error");
        $('#' + Id + 'Val').text('');
    } else {
        $("#" + Id).addClass("input-validation-error");
        $("#" + Id + "Val").text(text);
    }
}