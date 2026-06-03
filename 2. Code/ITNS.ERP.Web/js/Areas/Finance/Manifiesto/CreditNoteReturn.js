'use stric';
$(start);


function start() {

   

    switch (dataValues.Action) {
        case "Create":

            $('#CustomerId').change(GetDefaultCustomerData);
            $('#btnSearch').click(showModalSearch);
            $('#btnReSearch').click(getInvoices)

            $('#btnSave').click(save);
            AddInvoice();
            sumTotal();
            $('.AmountToReturn, .TotalKG').change(calculateAverageKGByBox);

            numeric();

            break;
        case "Detail":
            break;
    }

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
        
    }


}

function save() {
    showLoading(labels.Processing);
    $('#btnSave').hide();
    $('#CreditNoteForm').submit();

}

function GetDefaultCustomerData() {
    let CustomerId = $('#CustomerId').val();
    $('#dtCreditNoteReturn>tbody').html('');

    if (!CustomerId)
        return;


    var request = $.ajax({
        url: Urls.GetDefaultCustomerData
        , method: 'POST'
        , data: {
            CustomerId: CustomerId
        }
        , cache: false
        , async: false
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

        $('#CurrencyId').val(data.CurrencyId).change();
        $('#WayToPayId').val(data.WayToPayId).change();
        $('#PaymentMethodId').val(data.PaymentMethodId).change();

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

function showModalSearch() {
    let inputs = $('#CreditNoteForm :input');

    if (!validateInputs(inputs))
        return;
    getInvoices();

    $('#ModalInvoices').appendTo('body').modal('show');
    
    
       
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

 

    //if (labels.ErrorOperation == "False")
    //    $table.bootstrapTable('removeAll');


    if (!CustomerId || !CurrencyId || !DateStart || !DateEnd)
        return;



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
           
            $('#ModaltblInvoices').bootstrapTable('load', data);
           

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.Error, labels.FailConnectServer, 'fa fa-times-circle');
        });

    

}



function AddInvoice() {
    dtModalInvoices = $("#ModaltblInvoices").bootstrapTable();
    var length = 0;// $('#ModaltblInvoices').bootstrapTable('getData').length;
    var index = length + 1;

    dtModalInvoices.on('click-row.bs.table', function (e, row, $element) {
        //if (length === 1) {
            if (row.InvoiceId != null && row.InvoiceId != "") {
                getInvoiceItems(row.InvoiceId);
            }
        //}
        $("#ModalInvoices").modal("hide");


    });
}

function getInvoiceItems(InvoiceId) {
    $('#dtCreditNoteReturn>tbody').html('');
    if (!InvoiceId)
        return;


    showLoading(labels.Processing);

  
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
                hideLoading();
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    html: labels.AnUnexpectedError,
                    timer: 2000,
                });

                return;
            }

            $(data).appendTo($('#dtCreditNoteReturn>tbody'));
            $('.AmountToReturn, .TotalKG').change(calculateAverageKGByBox);
            numeric();
            datepicker();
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

function amountToReturnChange(e) {//cajas

    let amoutToReturn = $(this).val();
    let tr = $(this).parent().parent();

    if (!tr || !amoutToReturn)
        return;


    let PossibleToReturn = $(tr).find('input.PossibleToReturn');

    if (parseFloat(PossibleToReturn) < parseFloat(amoutToReturn)) {
        $(this).val(PossibleToReturn);  
    }

    let averageKGBox = $(tr).find('input.AverageKgPerBox')[0].value;
    sumTotal();

    if (!$.isNumeric(averageKGBox))
        return;
    let TotalBox = parseFloat(averageKGBox) * parseFloat($(this).val());

    $(tr).find('input.TotalKG').val(TotalBox.toFixed(2));

   
}

function totalKGChange(e) {
    let TotalKG = $(this).val();
    let tr = $(this).parent().parent();

    if (!tr || !TotalKG)
        return;



    let averageKGBox = $(tr).find('input.AverageKgPerBox')[0].value;


    if (!$.isNumeric(averageKGBox) || !$.isNumeric(TotalKG))
        return;

    let TotalBox = parseFloat(TotalKG) / parseFloat(averageKGBox);
    TotalBox = Math.round(TotalBox);


    let PossibleToReturn = $(tr).find('input.PossibleToReturn')[0].value;
    if (TotalBox <= PossibleToReturn)
        $(tr).find('input.AmountToReturn').val(TotalBox).change();
    else {

        Swal.fire({
            icon: "warning",
            title: "Oops...",
            html: `No es posible regresar ${TotalKG}`,
            timer: 2000,
        });

        $(this).val(0)
        $(tr).find('input.AmountToReturn').val(0).change();
    }
        

    

    
}


function calculateAverageKGByBox(e) {

    let tr = $(this).parent().parent();

    let amoutToReturn = $(tr).find('input.AmountToReturn').val();
    let PossibleToReturn = $(tr).find('input.PossibleToReturn').val();
    let TotalKg = $(tr).find('input.TotalKG').val();

    if (!$.isNumeric(amoutToReturn) || !$.isNumeric(PossibleToReturn) || !$.isNumeric(TotalKg))
        return;

    PossibleToReturn = parseFloat(PossibleToReturn);
    amoutToReturn = parseFloat(amoutToReturn);
    TotalKg = parseFloat(TotalKg);
    if (dataValues.IsLfi === 'True' || dataValues.IsLfi === 'true') {

        if (PossibleToReturn < (TotalKg)) {
            $(this).val(PossibleToReturn);
            TotalKg = PossibleToReturn;
            Swal.fire({
                icon: "warning",
                title: "Oops...",
                html: `${labels.ErrorQuantityexceedsReturn}  `,
                timer: 2000,
            });
        }
    } else {
        if (PossibleToReturn < (amoutToReturn)) {
            $(this).val(PossibleToReturn);
            Swal.fire({
                icon: "warning",
                title: "Oops...",
                html: `No es posible regresar  ${amoutToReturn} cajas`,
                timer: 2000,
            });
        }
    }
   

    let averageKGBox = TotalKg / amoutToReturn;

    $(tr).find('input.AverageKgPerBox').val(averageKGBox.toFixed(4));
    $(tr).find('span.AverageKgPerBoxView').text(averageKGBox.toFixed(4));
    sumTotal();

    
}

function sumTotal() {

    let trs = $('#dtCreditNoteReturn>tbody>tr');

    if (!trs)
        return;
    let subtotal = 0;
    let totalTaxes = 0;
    let total = 0;
    $.each(trs, function (index, tds) {
        let amoutToReturn = $(tds).find('input.AmountToReturn')[0].value;
        
        if (amoutToReturn) {
            amoutToReturn = parseFloat(amoutToReturn);


            let UnitPrice = $(tds).find('input.UnitPrice')[0].value;
            UnitPrice = parseFloat(UnitPrice)

            let UM_ParentEqualChild = $(tds).find('input.UM_ParentEqualChild')[0].value;

            if (UM_ParentEqualChild == false || UM_ParentEqualChild === 'false' || UM_ParentEqualChild === 'False') {
                let averageKGBox = $(tds).find('input.AverageKgPerBox')[0].value;
                UnitPrice *= parseFloat(averageKGBox);
            }
            subtotal += amoutToReturn * UnitPrice;

            let _IvaPercentage = $(tds).find('input.iva_percentage')[0].value;
            if (!_IvaPercentage) {
                let IvaPercentage = parseFloat(_IvaPercentage);

                if (IvaPercentage > 0) {
                   
                    totalTaxes += subtotal * (IvaPercentage / 100)
                }
                
            }

        }

    });

    total = subtotal + totalTaxes;
    $('#tfootSubTotal').text(formatCurrency(subtotal, '$'));
    $('#tfootIva').text(formatCurrency(totalTaxes, '$'));
    $('#tfootTotalIVA').text(formatCurrency(total, '$'));





    //}
}


