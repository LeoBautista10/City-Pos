'use stric';
$(start);
$.fn.editable.defaults.mode = 'inline';
var $Table = $('#ModaltblInvoices');
var $table = $('#dtCreditNoteReturn');
var CustomerForeig = false;

function start() {
     
    $('#CustomerId').change(customerChange);
    $('#WayToPayId').change(WayToPayChange); 
    $('#btnClean').click(reload);
    $('#btnSearch').click(showModalSearch);
    $('#btnReSearch').click(getInvoices)
    AddInvoice();
    configTable(); 
      
    $('#btnSave').click(save);
    var data = $('#CreditNoteReturnItemsJson').val();
    if (data != null && data != "")
        $table.bootstrapTable('load', JSON.parse(data))

    if (labels.Action == "Detail") {
        $('.infoReadOnly :input').prop('disabled', true);
        $('#btnSave').hide();

        $('#tfootSubTotalText').attr('colspan', '3')
        $('#tfootIva1').attr('colspan', '5')
        $('#tfootTotalText').attr('colspan', '5')

        if (labels.FacAction == "Cancel") {
            $('#Observations').val('');
            $('#Observations').prop('disabled', false);
        }
    } else {
        sumTotal();
        $('#tfootIva1').text("IVA " + labels.IVA + "%");

        if (labels.Action == "CreditNoteReturn" && labels.NewId != "") {
            $("#btnSave").hide();
            $('#modalQuestion').modal().appendTo("body").show();
        }
        $('#modalQuestion').on('hidden.bs.modal', function (e) {
            if (labels.Action == "CreditNoteReturn" && labels.NewId != "")
                window.location = Urls.Index;
        });
    }

    
}
  
function customerChange() {  
    $table.bootstrapTable('removeAll');
    getCurrencyForCustomer();
    getWayToPayIdForCustomer(); 
}

function AddInvoice() {
    dtModalInvoices = $("#ModaltblInvoices").bootstrapTable();
    var length = $table.bootstrapTable('getData').length;
    var index = length + 1;

    dtModalInvoices.on('click-row.bs.table', function (e, row, $element) {
        if (length === 1) {
            if (row.InvoiceId != null && row.InvoiceId != "") {
                getInvoiceItems(row.InvoiceId);
            }
        }
        $("#ModalInvoices").modal("hide");


    });
}

function getInvoiceItems(InvoiceId) {

    showLoading(labels.Processing);

    if (InvoiceId != "" && InvoiceId != null) {

        var request = $.ajax({
            url: Urls.GetInvoiceItem
            , method: 'POST'
            , data: {
                InvoiceId: InvoiceId
            }
            , cache: false
            , async: false
        });

        request.done(function (data) {
            if (data === 0) {
                alertModal(labels.Error, labels.AnUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }
            console.log(data);
            $table.bootstrapTable('load', data);

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.Error, labels.FailConnectServer, 'fa fa-times-circle');
        });
    }
}

function configTable() {
    $table.bootstrapTable({
        onEditableSave: function (field, row, oldValue, $el, index) {
            if (field === "Amount")
                if ($.isNumeric(row.Amount)) {
                    if (row.Amount <= 0) {
                        row.Amount = '';
                        alertModal(labels.Error, labels.AmountInvalid, 'fa fa-times-circle');
                    }
                    else
                        if ((row.PossibleToReturn) < row.Amount) {
                            row.Amount = '';
                            alertModal(labels.Error, labels.AmountInvalid2, 'fa fa-times-circle');
                        }

                }
                else
                    row.Amount = '';

            $table.bootstrapTable('updateRow', {
                index: index
                , row: row
            });
            
            $('#CustomerId').prop('disabled', true);
            sumTotal();
        }
        , onEditableShown: function (field, row, $el, editable) {
            if (field != "Comments")
                editable.input.$input.val("");

        }
    });
}

function save() {

    var data = $table.bootstrapTable('getData');
    if (data != null && data != "")
        $('#CreditNoteReturnItemsJson').val(JSON.stringify(data));
    else
        return;

    showLoading(labels.processing);
    $('#CustomerId').prop('disabled', false);
    
    $("#CreditNoteForm").submit();
}

function sumTotal() {
    var obj = $table.bootstrapTable('getData');

    if (obj != null && obj != "") {
        var total = 0;
        var subtotalIVA = 0;
        var Subtotal = 0;
        var taxIva = parseFloat(labels.IVA);
        for (var i = 0; i < obj.length; i++) {

            var UnitPrice = parseFloat(obj[i].UnitPrice);
            var Amount = parseFloat(obj[i].Amount);
            if (isNaN(Amount))
                Amount = 0;
            Subtotal += (UnitPrice * Amount);
        }
        if (obj[i-1].CustomerForeig) {
            subtotalIVA = 0;
            total = Subtotal + subtotalIVA;
        } else {
            subtotalIVA = ((Subtotal * taxIva) / 100);
            total = Subtotal + subtotalIVA;

        }
        $('#tfootSubTotal').text('$' + Subtotal.toFixed(3));
        $('#tfootIva').text('$' + subtotalIVA.toFixed(3));
        $('#tfootTotalIVA').text('$' + total.toFixed(3));



    }
} 

function getCurrencyForCustomer() {

    var customerId = $('#CustomerId').val();
    if (customerId != "" && customerId != null && customerId != "null") {
        {
            showLoading(labels.processing);
            var request = $.ajax({
                url: Urls.GetCustomerCurrency
                , method: 'POST'
                , data: {
                    CustomerId: customerId,
                }
                , cache: false
            });

            request.done(function (data) {
                if (data === 0) {
                    alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                    hideLoading();
                    return;
                }

                $('#CurrencyId').val(data).change();

                hideLoading();
            });

            request.fail(function (jqXHR, textStatus) {
                hideLoading();
                alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
            });
        }
    }
}

function getWayToPayIdForCustomer() {
    if (labels.WayToPayId != "" && labels.WayToPayId != null)
        return;

    var customerId = $('#CustomerId').val();
    if (customerId != "" && customerId != null && customerId != "null") {

        showLoading(labels.processing);
        var request = $.ajax({
            url: Urls.GetWayTopay
            , method: 'POST'
            , data: {
                CustomerId: customerId,
            }
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }

            $('#WayToPayId').val(data).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}

function WayToPayChange() {
    var data = $('#WayToPayId').val();
    if (labels.PaymentMethodId != "" && labels.PaymentMethodId != null)
        return;

    if (data != "" && data != null) {
        if (data == "48")
            $('#PaymentMethodId').val(51).change();

    }
}

function getInvoices() {
     
    var CustomerId = $('#CustomerId').val();
    var CurrencyId = $('#CurrencyId').val();
    var DateStart = $('#DateStart').val();
    var DateEnd = $('#DateEnd').val();
    var Folio = $('#FolioModal').val();

    var tblData = $table.bootstrapTable('getData');

    if (labels.ErrorOperation == "False")
        $table.bootstrapTable('removeAll');

    if ( CustomerId != "" && CustomerId != null
        && CustomerId != "null" && labels.Action != "Detail"
        && labels.ErrorOperation == "False" && CurrencyId != null && CurrencyId != ""
        && DateStart != null && DateStart != ""
        && DateEnd != null && DateEnd != ""
    ) {
        showLoading(labels.Processing);

        var request = $.ajax({
            url: Urls.GetInvoices
            , method: 'POST'
            , data: { 
                CustomerId: CustomerId,
                CurrencyId: CurrencyId,
                DateStart: DateStart,
                DateEnd: DateEnd,
                Folio: Folio
            }
            , cache: false
            , async: false
        });

        request.done(function (data) {
            if (data === 0) {
                alertModal(labels.Error, labels.AnUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }
            else {
                $Table.bootstrapTable('load', data);
            }

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.Error, labels.FailConnectServer, 'fa fa-times-circle');
        });

    }

}

function reload() {
    showLoading(labels.Processing);
    location.reload();
}

function showModalSearch() {
     
    var CustomerId = $('#CustomerId').val();
    var CurrencyId = $('#CurrencyId').val();

    if ( CustomerId != "" && CustomerId != null
        && CustomerId != "null" && labels.Action != "Detail"
        && labels.ErrorOperation == "False" && CurrencyId != null && CurrencyId != "")
        {
     /*   getInvoices();*/
        $('#ModalInvoices').appendTo('body').modal('show');
    } else
        alertModal(labels.Error, labels.Required + " ( " + labels.CompayId + ", " + labels.Customer + ", " + labels.Currency + ")", 'fa fa-times-circle');

}