'use stric';
$(start);
var $Table = $('#ModaltblInvoices');
var $table = $('#dtCreditNoteReturn');
var CustomerForeig = false;
$.fn.editable.defaults.mode = 'inline';
var LocalIVA = 0;
function start() {
    $('#IdHidden').hide();
    $('#btnAddItem').click(showModalSearch);
    $('#btnReSearch').click(getInvoices); 
    AddInvoice();
    configTable();
    $('#btnSave').click(save);

    var json = $('#JsonItems').val();
    if (json != "" && json != null)
        $table.bootstrapTable('load', JSON.parse(json));

    $('#WayToPayId').change(WayToPayChange);
    $('#CustomerId').change(customerChange);

    $('input[name="Percentage"]').change(typeAmount);
    $('input[name="Invoice"]').change(changetypeNC); 
    changetypeNC();

    updateTotal();
    if (labels.Action == "Detail") {
        $('.infoReadOnly :input').prop('disabled', true); 
        $('#tfootSubTotal').attr('colspan', '1');
        $('#btnSave').hide();
        $('#dtCreditNoteReturnItem').bootstrapTable();
    }

    if (labels.Action == "FinancialCreditNote" && labels.NewId != "") {
        $("#btnSave").hide();
        $('#modalQuestion').modal().appendTo("body").show();
    }

    $('#modalQuestion').on('hidden.bs.modal', function (e) {
        if (labels.Action == "FinancialCreditNote" && labels.NewId != "")
            window.location = Urls.Index;
    });

    $('.ApplyTo, .ZeroRate').change(changeApplyTo)
    $('.colTaxes').hide();
    changeApplyTo();
    $('#TaxId').change(taxesChange);
    taxesChange();
} 

$("#DiscountAmount, #ZeroRateYes, #ZeroRateNO").change(calculoTotales);

function calculoTotales() {
    if ($("#DiscountAmount").val() != "0") {
        if ($('input[name="Invoice"]:checked').val() === "0") {
            var Subtotal = 0;
            var IVA = 0;
            var total = 0;

            var zeroRate = $('input[name="ZeroRate"]:checked').val();

            Subtotal = parseFloat($("#DiscountAmount").val());
            if (!CustomerForeig) {
                //var Piva = parseFloat($("#PIVA").val()) / 100;
                let Piva = 0;
                if (LocalIVA > 0)
                    Piva = parseFloat(LocalIVA) / 100;
                IVA = parseFloat($("#DiscountAmount").val()) * Piva;
            }
            if (zeroRate === true || zeroRate === 'true' || zeroRate === 'True') {
                total = Subtotal;
            }
            else {
                total = Subtotal + IVA;
            }

            var ResultTotal = total.toFixed(2);
            var ResultIVA = IVA.toFixed(2);
            var ResultSubtotal = Subtotal.toFixed(2);

            $("#C_Subtotal").text(ResultSubtotal);
            if (zeroRate === true || zeroRate === 'true' || zeroRate === 'True') {
                $("#C_Iva").text(0);
            }
            else {
                $("#C_Iva").text(ResultIVA);
            }
            $("#C_Total").text(ResultTotal);
        }
    }
}
function changetypeNC() {

    if ($('input[name="Invoice"]:checked').val() === "0") {
        $("#addInvoice").hide();
        $("#addInvoiceClient").show();
        $('#Percentage_false').prop("checked", true).change();
        $('input[name="Percentage"]').prop("disabled", true);
    }
    if ($('input[name="Invoice"]:checked').val() === "1") {
        $("#addInvoice").show();
        $("#addInvoiceClient").hide();
        $('input[name="Percentage"]').prop("disabled", false);
        LocalIVA = parseFloat(labels.IVA)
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

function customerChange() { 
    getCurrencyForCustomer();
    getWayToPayIdForCustomer();
    getCustomerForeig();
} 

function getInvoices() {

    showLoading(labels.Processing);

    $('#h5error').text("");
    var companyId = $('#CompanyId').val();
    var customerId = $('#CustomerId').val();
    var currencyId = $('#CurrencyId').val();
    var Percentage = $('#DiscountAmount').val();
    var bolPercentage = $('input[name="Percentage"]:checked').val();
    var DateStart = $('#DateStart').val();
    var DateEnd = $('#DateEnd').val();
    var Folio = $('#FolioModal').val();

    if (bolPercentage == "" || bolPercentage == null || bolPercentage == 'null') {
        alertModal(labels.Error, labels.select + " (" + labels.Percentage + " || " + labels.Amount + ")", 'fa fa-times-circle');
        hideLoading();
        return;
    }
  
    if (customerId == "" || customerId == null || customerId == "null") {
        alertModal(labels.Error, labels.SelectAClient, 'fa fa-times-circle');
        hideLoading();
        return;
    }
   
    if (Percentage == "" || Percentage == null || Percentage == "null") {
        if (bolPercentage == "True")
            alertModal(labels.Error, labels.RequiredPercentage, 'fa fa-times-circle');
        else
            alertModal(labels.Error, labels.RequiredAmount, 'fa fa-times-circle');

        hideLoading();
        return;
    }
    if (DateStart == null && DateStart == ""
        && DateEnd == null && DateEnd == "") {
        return;
        hideLoading();
    }



    var request = $.ajax({
        url: Urls.GetInvoices
        , method: 'POST'
        , data: { 
            CustomerId: customerId,
            CurrencyId: currencyId,
            Percentage: bolPercentage,
            DiscountAmount: Percentage,
            DateStart: DateStart,
            DateEnd: DateEnd,
            Folio
        }
        , cache: false
        , async: false
    });
    request.done(function (data) {
        hideLoading();
        if (data === 0) {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: `${labels.AnUnexpectedError}`

            });

            
            return;
        }


        if (data === -1) {
            Swal.fire({
                icon: "info",
                title: "Oops...",
                text: `${labels.NoDataFound}`

            });

            
            return;
        }


        CustomerForeig = data.CustomerForeig;

        $Table.bootstrapTable('load', JSON.parse(JSON.stringify(data.vm)));

        if (data.band)
            $('#h5error').text(labels.ErrorFinancialCreditNote);

        //$('#ModalInvoices').appendTo('body').modal('show');

        setTimeout(function () {
            hideLoading();
        }, 1000);


        
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.Error, labels.FailConnectServer, 'fa fa-times-circle');
    });

}


function showModalSearch() { 
    var customerId = $('#CustomerId').val(); 
    var Percentage = $('#DiscountAmount').val();
    var bolPercentage = $('input[name="Percentage"]:checked').val();
    var DateStart = $('#DateStart').val();
    var DateEnd = $('#DateEnd').val(); 

    if (bolPercentage == "" || bolPercentage == null || bolPercentage == 'null') {
        alertModal(labels.Error, labels.select + " (" + labels.Percentage + " || " + labels.Amount + ")", 'fa fa-times-circle');
        hideLoading();
        return;
    }

    if (customerId == "" || customerId == null || customerId == "null") {
        alertModal(labels.Error, labels.SelectAClient, 'fa fa-times-circle');
        hideLoading();
        return;
    }

    if (Percentage == "" || Percentage == null || Percentage == "null") {
        if (bolPercentage == "True")
            alertModal(labels.Error, labels.RequiredPercentage, 'fa fa-times-circle');
        else
            alertModal(labels.Error, labels.RequiredAmount, 'fa fa-times-circle');

        hideLoading();
        return;
    }
    if (DateStart == null && DateStart == ""
        && DateEnd == null && DateEnd == "") {
        return;
        hideLoading();
    }
    $('#ModalInvoices').appendTo('body').modal('show');

}

function AddInvoice() {

    dtModalInvoices = $("#ModaltblInvoices").bootstrapTable();
    var length = $table.bootstrapTable('getData').length;
    var index = length + 1;
     
    dtModalInvoices.on('click-row.bs.table', function (e, row, $element) {
        toBlockInputs();
        $("#ModalInvoices").modal("hide");
        var data = $('#dtCreditNoteReturn').bootstrapTable('getData');
        LocalIVA = row.IVA;

        $("#ModaltblInvoices").bootstrapTable('filterBy', { IVA: [row.IVA]})
        
        if (!exitsJSON(data, 'InvoiceId', row.InvoiceId)) {
            $table.bootstrapTable('insertRow', {
                index: index,
                row: row
            });
            updateTotal();
        }

        $Table.bootstrapTable('removeByUniqueId', row.InvoiceId);

        setTimeout(function () {
            $("#ModalInvoices").appendTo("body").modal("show");
        }, 500);



    });
}

function getInvoiceItems(InvoiceId) {

    showLoading(labels.Processing);

    if (InvoiceId != "" && InvoiceId != null) {

        var request = $.ajax({
            url: Urls.GetInvoiceItems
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

            $table.bootstrapTable('load', JSON.parse(data[0].JsonInvoiceItems));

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
                        if ((row.AmountInvoice - row.AmountReturn) < row.Amount) {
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

            $('#CompanyId').prop('disabled', true);
            $('#CustomerId').prop('disabled', true);
            updateTotal();
        }
        , onEditableShown: function (field, row, $el, editable) {
            editable.input.$input.val("");
        }
    });
}

function priceFormatter(value) {
    return '<div >' +
        '<b>$</b> ' + value +
        '</div>';
}

function discountRateFormatter(value) {
    var bolPercentage = $('input[name="Percentage"]:checked').val();
    if (bolPercentage == "True")
        return '<div >' + value + ' <b>%</b></div>';
    else
        return '<div>  <b>$ </b>' + value + '</div>';
}

function removeFormatter() {
    return '<button class="remove btn btn-danger btn-xs " type="button"><i class="fas fa-trash-alt"></i></button>';
}

window.OperateEvents =
    {
        'click .remove': function (e, value, row, index) {
            $table.bootstrapTable('remove', {
                field: 'InvoiceId',
                values: [row.InvoiceId]
            });
            if ($table.bootstrapTable('getData').length < 1)
                toUnlockInputs();
            updateTotal();
        }

    };

function exitsJSON(obj, key, value) {
    for (var i = 0; i < obj.length; i++) {
        var row = obj[i];
        if (row[key] === value)
            return true;
    }
    return false;
}

function toBlockInputs() {
    $('#CompanyId').prop('disabled', true);
    $('#CustomerId').prop('disabled', true);
    $('#CurrencyId').prop('disabled', true);
    $('#Percentage').prop('disabled', true);
}

function toUnlockInputs() {
    $('#CompanyId').prop('disabled', false);
    $('#CustomerId').prop('disabled', false);
    $('#CurrencyId').prop('disabled', false);
    $('#Percentage').prop('disabled', false);
}

function updateTotal() {
    var Subtotal = 0;
    var IVA = 0;
    var total = 0;
    var obj = $table.bootstrapTable('getData');
    for (var i = 0; i < obj.length; i++) {
        var subtotal = parseFloat(obj[i].Equivalent);
        if ($.isNumeric(subtotal))
            Subtotal += subtotal;

        var Imp = parseFloat(obj[i].Imp);
        if ($.isNumeric(Imp))
            IVA += Imp;

        var AmountTotal = parseFloat(obj[i].AmountTotal);
        if ($.isNumeric(AmountTotal))
            total += AmountTotal;
    }
    var ResultTotal = total.toFixed(2);
    var ResultIVA = IVA.toFixed(2);
    var ResultSubtotal = Subtotal.toFixed(2);

    $('#tfootSubTotal').text(ResultSubtotal);
    $('#tfootIVA').text(ResultIVA);
    $('#tfootTotal').text(ResultTotal);
}

function save() { 
    var data = $table.bootstrapTable('getData');
    if (data != null && data != "")
        $('#JsonItems').val(JSON.stringify(data));
   

    $('input[name="Percentage"]').prop("disabled", false);
    showLoading(labels.processing);
    toUnlockInputs();

    $("#CreditNoteForm").submit();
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

function typeAmount() {
    var xx = $(this);
    var val = xx[0].value;
    if (val == "True") {
        $('#iconAmount').html('%');
        $('#txtAmount').html(labels.Percentage);

    } else {
        $('#iconAmount').html('Cant.');
        $('#txtAmount').html(labels.Amount);

    }
    $('#IdHidden').show('slow');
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

function getCustomerForeig() {

    var customerId = $('#CustomerId').val();
    if (customerId != "" && customerId != null && customerId != "null") {
        {
            showLoading(labels.processing);
            var request = $.ajax({
                url: Urls.GetCustomerForeig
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

                CustomerForeig = data; 
                $("#DiscountAmount").change();
                hideLoading();
            });

            request.fail(function (jqXHR, textStatus) {
                hideLoading();
                alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
            });
        }
    }
}
 
function changeApplyTo() {
    let ApplyTo = $('input[name="Invoice"]:checked').val();
    let zeroRate = $('input[name="ZeroRate"]:checked').val();

    if ((ApplyTo === "0" || ApplyTo === 0) && (zeroRate === "false" || zeroRate === "False" || zeroRate === false))
        $('.colTaxes').show('slow');
    else {
        $('.colTaxes').hide('slow');
        LocalIVA = 0;
    }
    calculoTotales();

}

function taxesChange() {
    let TaxId = $('#TaxId').val();

    if (!TaxId)
        return;


    showLoading(labels.processing);

    var request = $.ajax({
        url: Urls.GetvalueTaxById
        , method: 'POST'
        , data: {
            __RequestVerificationToken: getToken(),
            TaxId
        }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            hideLoading();
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.AnUnexpectedError,
                timer: 2000,
            });

            return;
        }

        LocalIVA = data.TaxValue;
        calculoTotales();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.FailConnectServer,
            timer: 2000,
        });
    });




}