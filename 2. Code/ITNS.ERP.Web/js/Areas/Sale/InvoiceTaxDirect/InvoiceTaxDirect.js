'use stric';
$(start);

function start() {

    $('.PosDatas').hide();
    getTotales();
    switch (dataValues.Action) {
        case "Create":
            $('#CustomerId').change(customerChange);
            customerChange();
            $('#TypeSaleId').change(typeSaleIdChane);
            typeSaleIdChane();
            $('#Whs_WarehouseId').change(getPosPickingToInvoice);
            $('#POS_DateStart').change(getPosPickingToInvoice);
            $('#POS_DateEnd').change(getPosPickingToInvoice);
            $('#ShiptoId').change(manageGetPickingData);
            $('#CurrencyId').change(manageGetPickingData);
            $('#Cat_PaymentTermsId').change(manageGetPickingData);
            $('#checkbxParent').change(checkbxParentChange);
            $('.checkbxChild').change(getTotales);
            $('#btnSave').click(save);
            $('#ValueTaxesId').change(getPosPickingToInvoice);
            $('#POS_TypeSaleId').change(getPosPickingToInvoice);
            break;
        default:
            break;
    }
    
}

function save() {
    $('#btnSave').hide();
    showLoading(labels.processing);
    $('#InvoiceDirectForm :input').prop('disabled', false);
    $('#InvoiceDirectForm').submit();
}
//
function customerChange() {

    $('#ShiptoId').html('');

    let CustomerId = $('#CustomerId').val();
    if (CustomerId === null || CustomerId === undefined || CustomerId === "")
        return;
    showLoading(labels.processing);

    getCustomerData(CustomerId);
}
function getCustomerData(CustomerId) {

    let _token = getToken();
    let request = $.ajax({
        url: urls.getCustomerDefaultData
        , method: 'POST'
        , data: {
            __RequestVerificationToken: _token,
            CustomerId
        }
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        if (data === 0) {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.anUnexpectedError,
                timer: 2000,
            });

            return;
        }
        if (data === 1) {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.CustomerNotFound,
                timer: 2000,
            });

            return;
        }

        if (data === 2) {
            Swal.fire({
                icon: "warning",
                title: labels.warning,//"Oops...",
                html: "EL cliente esta desabilitado o no tiene habilitado la opcion de recibir facturas",
                timer: 2000,
            });

            return;
        }


        //$('#ShiptoId').val(data.).change();
        if (dataValues.Cat_CurrencyId === "")
            $('#CurrencyId').val(data.Cat_CurrencyId).change();
        if (dataValues.Cat_PaymentTermsId === "")
            $('#Cat_PaymentTermsId').val(data.Cat_PaymentTermsId).change();
        if (dataValues.Cat_SAT_WayToPayId === "")
            $('#Cat_SAT_WayToPayId').val(data.Cat_SAT_WayToPayId).change();
        if (dataValues.Cat_SAT_PaymentMethodId === "")
            $('#Cat_SAT_PaymentMethodId').val(data.Cat_SAT_PaymentMethodId).change();

        $('#CustomerForeign').val(data.Foreign);

        if (data.Foreign === true) {
            $('#ValueTaxesId').val(3).change();
            $('#ValueTaxesId').prop('disabled', true);
        }

        /*   if (data.ShipTo != null) {*/

        $('#ShiptoId').append($('<option>', { value: '', text: labels.select }));
        let SelectedShiptTodefault = false;
        if (data.ShipTo.length == 1)
            SelectedShiptTodefault = true;
        $.each(data.ShipTo, function (i, item) {    
                $('#ShiptoId').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                    , Selected: SelectedShiptTodefault
                }));
        });

        if (dataValues.ShiptoId != "" && dataValues.ShiptoId != null && dataValues.ShiptoId != "0")
                $('#ShipTo').val(dataValues.ShiptoId).change();
            //else
                //$('#ShipTo').val(data.ShipTo[0].Id).change();
        
        let typeSaleId = $('#TypeSaleId').val();
        if (typeSaleId === "1" && (dataValues.Errors === "false" || dataValues.Errors==='False'))
            getPosPickingToInvoice();


    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.failConnectServer,
            timer: 2000,
        });
    });
}

function typeSaleIdChane() {
    let typeSaleId = $('#TypeSaleId').val();
    if (typeSaleId === "-5")//POS
    {
        $('.ShiptoDatas').hide('slow');
        $('.PosDatas').show('slow');
        $('#ValueTaxesId').val(1).change();//1=8%.
        $('#ThToInvoice').hide('slow');
    }
    else {
        $('.PosDatas').hide('slow');
        $('.ShiptoDatas').show('slow');
        if (dataValues.Errors === 'false' || dataValues.Errors==='False')
            $('#ValueTaxesId').val('').change();
        $('#ThToInvoice').show('slow');
    }
    if (dataValues.Errors === "false" || dataValues.Errors === 'False')
        $('#dtInvoiceItemPOS>tbody>tr').remove();
}

function getPosPickingToInvoice() {

    const dtInvoiceItemPos = $('#dtInvoiceItemPOS>tbody');
    $('#dtInvoiceItemPOS>tbody>tr').remove();

    var TypeSale = $('#TypeSaleId').val();
    if (TypeSale == undefined || TypeSale == null || TypeSale === '')
        return;

    let TaxId = $('#ValueTaxesId').val();
    if (TaxId == undefined || TaxId == null || TaxId === '') {
        $('#ValueTaxesId').addClass('input-validation-error');
        $('#ValueTaxesId').parent()
            .find("span[data-valmsg-for]")
            .removeClass("field-validation-valid")
            .addClass("field-validation-error")
            .text(labels.Required);
        return;
    }

    let warehouseId = $('#Whs_WarehouseId').val();
    let DateStart = $('#POS_DateStart').val();
    let DateEnd = $('#POS_DateEnd').val();
    let CustomerId = $('#CustomerId').val();
    let ShiptoId = $('#ShiptoId').val();
    let CurrencyId = $('#CurrencyId').val();
    let PayTermsId = $('#Cat_PaymentTermsId').val();
    let POS_TypeSaleId = $('#POS_TypeSaleId').val();

    if (CustomerId === null || CustomerId === "" || CustomerId === undefined)
        return;

    let UrlGetData = "";
    switch (TypeSale) {
        case "1":
            if (ShiptoId === null || ShiptoId === "" || ShiptoId === undefined)
                return;
            if (CurrencyId === null || CurrencyId === "" || CurrencyId === undefined)
                return;

            if (PayTermsId === null || PayTermsId === "" || PayTermsId === undefined)
                return;
            UrlGetData = urls.GetPickingListToInvoice;
            
            break;
        case "-5":
            //if (warehouseId === null || warehouseId === "" || warehouseId === undefined)
            //    return;
            if (DateStart === null || DateStart === "" || DateStart === undefined)
                return;

            if (DateEnd === null || DateEnd === "" || DateEnd === undefined)
                return;

            if ((POS_TypeSaleId == undefined || POS_TypeSaleId == null || POS_TypeSaleId === '') &&
                (warehouseId === null || warehouseId === "" || warehouseId === undefined)
                )
                return;

            UrlGetData = urls.GetTicketsToInvoice;
            break;
    }






    


     
    showLoading(labels.processing);

    var request = $.ajax({
        url: UrlGetData
        , method: 'POST'
        , data: {
            __RequestVerificationToken: getToken(),
            CustomerId: CustomerId,
            BranchOfficeId: warehouseId,
            DateStart: DateStart,
            DateEnd: DateEnd,
            TaxId,
            ShiptoId,
            CurrencyId,
            PayTermsId,
            POS_TypeSaleId

        }
        , cache: false
    });

    request.done(function (data) {

        if (data === 0) {
            hideLoading();
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.anUnexpectedError,
                timer: 2000,
            });


            return;
        }

        if (data === 1) {
            hideLoading();
            Swal.fire({
                icon: "info",
                title: "Oops...",
                html: "No hay tickets pendientes por facturar",
                timer: 2000,
            });
            return;
        }

        if (data === 2) {
            hideLoading();
            Swal.fire({
                icon: "warning",
                title: "Oops...",
                html: "La sucursal no cuenta con impuesto, favor de revisar los datos de la sucursal.",
                timer: 2000,
            });
            return;
        }
        if (data === 3) {
            hideLoading();
            Swal.fire({
                icon: "warning",
                title: "Oops...",
                html: "La sucursal no tiene configurado este tipo de venta",
                timer: 2000,
            });
            return;
        }

        dtInvoiceItemPos.append(data);
        $('.trchild').hide();
        $('.checkbxChild').change(getTotales);
        hideLoading();

    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.failConnectServer,
            timer: 2000,
        });

    });








}

function toggleChild(parentId) {
    $('.child-parent-' + parentId).toggle();
    $('#parent-IconToggle-' + parentId).toggleClass("fa-caret-right fa-caret-down");
}

function manageGetPickingData() {
    let typeSaleId = $('#TypeSaleId').val();
    if (typeSaleId === "1")//POS
        getPosPickingToInvoice();
    
}

function checkbxParentChange() {
    $('.checkbxChild').prop('checked', $('#checkbxParent').is(':checked'));
    getTotales();
}

function getTotales() {

    let posSubTotal = 0, posTaxTotal = 0, posTotal=0;

    let Trs = $('#dtInvoiceItemPOS>tbody>tr.tr-parent :input.checkbxChild:checkbox:checked');

    if (Trs.length > 0) {
        $.each(Trs, function (index, value) {
            let tr = $(value).parent().parent();
            //  let quantityReturn = $('#dtPOSItems>tbody>tr :input.QuantityReturn');
            let SubTotal = $(tr).find(':input.Parent_SubTotal');
            if (SubTotal.length > 0) {
                posSubTotal += parseFloat(SubTotal[0].value);
            }

            let TotalTaxes = $(tr).find(':input.Parent_TotalTaxes');
            if (TotalTaxes.length > 0) {
                posTaxTotal += parseFloat(TotalTaxes[0].value);
            }

            let Total = $(tr).find(':input.Parent_Total');
            if (Total.length > 0) {
                posTotal += parseFloat(Total[0].value);
            }
        });
  
    } 

    $('.posSubTotal').html('$' + posSubTotal.toFixed(2));
    $('#posTaxTotal').text('$' + posTaxTotal.toFixed(2));
    $('.posTotal').html('$' + posTotal.toFixed(2));

    
    

}