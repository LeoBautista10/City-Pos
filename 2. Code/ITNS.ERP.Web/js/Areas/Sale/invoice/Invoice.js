'use stric';
$(start);
var arrArticle = [];
var saleOrderSelected = false;

function start() {
    $('#btnSave').click(confirmSave);

    $('#CustomerId').change(getDefaulValuesCustomer);
    //if (dataValues.Action !== "Detail" && dataValues.Action !== "Edit")
    getDefaulValuesCustomer();

    $('.plusIcon').click(toggle);


    $('.rdioInvoiced').change(SubtotalInvoice);
    $('#ShipTo').change(ShipToChange);

    $('#ValueTaxesId').change(changeValueTaxes);
    $('#ValueTaxes_RL_Id').change(changeValueTaxesLocal);
    $('input[name="Retention"]').change(changeRetation);
    $('input[name="RetentionLocal"]').change(changeRetentionLocal);
    $('#TypeSale').change(changeTypeSale);
    changeTypeSale();
    $('.ZeroRate').change(zeroRateChange);

    if (dataValues.RewritingPaymentMethods == 'True' || dataValues.RewritingPaymentMethods == 'true' || dataValues.RewritingPaymentMethods == true) {
        $('#Cat_SAT_WayToPayId').prop('disabled', false);
        $('#Cat_SAT_PaymentMethodId').prop('disabled', false);
    } else {

        $('#Cat_SAT_WayToPayId').prop('disabled', true);
        $('#Cat_SAT_PaymentMethodId').prop('disabled', true);
    }

    
    switch (dataValues.Action) {
        case "Create":
            $('.infoReadOnly :input').prop('disabled', false);
            $('#Cat_CurrencyId').change(getPickingList);
            $('#Cat_PaymentTermsId').change(getPickingList);

           
    
            break;
        case "InvoiceWitPickingList":
            $('#Cat_CurrencyId').change(getPickingList);
            $('#Cat_PaymentTermsId').change(getPickingList);

            $('#SaleFolioId').select2({
                minimumInputLength: 3,
                ajax: {
                    url: urls.GetSaleOrders,
                    type: 'POST',
                    dataType: 'json',
                    data: function (params) {
                        var query = {
                            folio: params.term,
                        }
                        return query;
                    },
                    processResults: function (data) {
                        return {
                            results: $.map(data, function (item) {
                                return {
                                    text: item.Text,
                                    id: item.Value
                                }
                            })
                        };
                    }

                }
            });

            $('#SaleFolioId').change(getDefeaultDataBySale);
            break;
        case "Edit":
            $('.infoReadOnly :input').prop('disabled', true);
            $('#PurchaseOrder').prop('disabled', false);
            $('#Reference').prop('disabled', false);
            $('#Observations').prop('disabled', false);
            $('.ObsItemInv').prop('disabled', false);
            $('#StartDateForCreditDays').prop('disabled', false);
            break;
        case "Detail":
            $('.infoReadOnly :input').prop('disabled', true);
            $("#btnSave").hide();

            //$('#tfootIva1').attr('colspan', '6');
            //$('#tfootSubTotalText').attr('colspan', '6');
            break;


    }
    $('.Discount').change(shoHideDiscount);
    shoHideDiscount();
    $('#AcceptModalInvoiceWarning').click(save);
    hideShowTypeSale();
    showHideRetention();
    $('#DiscountRate').change(discountValueChange);
    $('.AddCfDI_Transfer').change(addCfDITransferChange);
    addCfDITransferChange();
    $('.WithCartaPorte').change(withCartaPorteChange)
    withCartaPorteChange();

    $('#InvoiceTransferInformationVM_IdentificacionVehicularId').change(ChangeIdentificacionVehicular);



}

function changeTypeSale() { 
    var TypeSale = $('#TypeSale').val();

    if (TypeSale == undefined || TypeSale == null || TypeSale === '')
        return;



    switch (TypeSale) {
        case '1'://Venta articulos
        case '4'://Nota de salida
        case '5'://Manifiesto de salida
            $('.retention').hide();
            $('.valueTaxes').hide();

            document.getElementById('Retention_Y').checked = false;
            document.getElementById('Retention_N').checked = true;

            $('#ValueTaxesId').val('').change();
            $('#RetentionRate').val('');

            getPickingList();
            $('.ShiptoDatas').show('slow');
            $('.PosDatas').hide('slow');
            $('.AddCfDI_TransferRow').show('slow');
            break;
        case '-5':
            $('.ShiptoDatas').hide('slow');
            $('.PosDatas').show('slow');
            $('.retention').hide('slow');
            $('.valueTaxes').hide('slow');
            $('.AddCfDI_TransferRow').hide('slow');
            
            if (dataValues.Action === "InvoiceWitPickingList") {
                $('.valueTaxesTrasladado').show('slow');
                $('#ImpuestoTrasladadoId').val(1).change();
            }
            break;
        default:
            var Foreign = $('#Foreign').val();
            if (Foreign === 'False' || Foreign === 'false') {
                $('.retention').show();
            }
            getPickingList();
            break;
    }



}


function confirmSave() {
    if (dataValues.Action === "InvoiceWitPickingList")
        $('#modalWarningInvoice').appendTo('body').modal('show');
    else
        save();
}

function save() {

    $('#btnSave').hide();
    showLoading(labels.processing);
    $('#Cat_SAT_WayToPayId').prop('disabled', false);
    $('#Cat_SAT_PaymentMethodId').prop('disabled', false);

    $('.infoReadOnly :input').prop('disabled', false);
    $('.AddCfDI_TransferRow :input').prop('disabled', false);
    $('#FormInvoice').submit();
}

function getDefaulValuesCustomer() {

    if (saleOrderSelected)
        return;

    var CustomerId = $('#CustomerId').val();
    $('#ShipTo').html('');

    if (CustomerId !== '' && CustomerId !== null && dataValues.Action == "InvoiceWitPickingList") {
        showLoading(labels.processing);


        var request = $.ajax({
            url: urls.GetDefaulValuesForCustomer
            , method: 'POST'
            , data: { CustomerId: CustomerId }
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                Alert(labels.anUnexpectedError, "error");
                hideLoading();
                return;
            }

            if (dataValues.Cat_SAT_WayToPayId != null && dataValues.Cat_SAT_WayToPayId !== '' && dataValues.Cat_SAT_WayToPayId !== 'NULL') {
               
                $('#Cat_SAT_WayToPayId').val(dataValues.Cat_SAT_WayToPayId).change();
            }
            else if (data.WayToPay == null || data.WayToPay === '' || data.WayToPay === 'NULL') {
                
                $('#Cat_SAT_WayToPayId').val(dataValues.Cat_SAT_WayToPayIdDefault).change();
            }
            else {
                
                $('#Cat_SAT_WayToPayId').val(data.WayToPay).change();
            }

            if (dataValues.PaymentTermId != null && dataValues.PaymentTermId != '' && dataValues.PaymentTermId != 'NULL')
                $('#Cat_PaymentTermsId').val(dataValues.CreditDays).change();
            else
                $('#Cat_PaymentTermsId').val(data.CreditDays).change();

            if (dataValues.Cat_CurrencyId != null && dataValues.Cat_CurrencyId != '' && dataValues.Cat_CurrencyId != 'NULL')
                $('#Cat_CurrencyId').val(dataValues.Cat_CurrencyId).change();
            else
                $('#Cat_CurrencyId').val(data.Currency).change();

            if (dataValues.Cat_SAT_PaymentMethodId != null && dataValues.Cat_SAT_PaymentMethodId != '' && dataValues.Cat_SAT_PaymentMethodId != 'NULL')
                $('#Cat_SAT_PaymentMethodId').val(dataValues.Cat_SAT_PaymentMethodId).change();
            else if (data.PayMethod == null && data.PayMethod == '' && data.PayMethod == 'NULL')
            {
                $('#Cat_SAT_PaymentMethodId').val(dataValues.Cat_SAT_PaymentMethodIdDefault).change();
            }
            else
                $('#Cat_SAT_PaymentMethodId').val(data.PayMethod).change();

            if (dataValues.SAT_UseCFDIId_FK != null && dataValues.SAT_UseCFDIId_FK != '' && dataValues.SAT_UseCFDIId_FK != 'NULL')
                $('#Cat_SAT_UseCFDIId').val(dataValues.SAT_UseCFDIId_FK).change();
            else
                $('#Cat_SAT_UseCFDIId').val(data.Cat_SAT_UseCFDIId_FK).change();

            if (data.ShipTo != null) {
                $('#ShipTo').append($('<option>', { value: '', text: labels.select + '...' }));
                $.each(data.ShipTo, function (i, item) {
                    $('#ShipTo').append($('<option>', {
                        value: item.Id
                        , text: item.Name
                    }));
                });
                if (dataValues.ShiptoId != "" && dataValues.ShiptoId != null && dataValues.ShiptoId != "0")
                    $('#ShipTo').val(dataValues.ShiptoId).change();
                else
                    $('#ShipTo').val(data.ShipTo[0].Id).change();
            }

            $('.rdioInvoiced').change(SubtotalInvoice);

            if (dataValues.Action !== "Detail" && dataValues.Action !== "Edit")
                SubtotalInvoice();

            $('#Foreign').val(data.Foreign);



            if (dataValues.Retention === 'False' || dataValues.Retention === false) {
                $('#ValueTaxesId').val('').change();
                document.getElementById('Retention_Y').checked = false;
                document.getElementById('Retention_N').checked = true;
            }
            else
                dataValues.Retention = false;

            showHideRetention();

            if (data.Foreign !== true)
                $('.tfootNational').show();
            else
                $('.tfootNational').hide();


            if (data.SuspendedBilling === true || data.Suspended === true) {
                alertModal(labels.warning, labels.MSJ_SuspendedBilling, 'fa fa-exclamation-triangle');
                $('#btnSave').hide('slow');
            } else {
                $('#btnSave').show('slow');
                getPickingList();
            }


            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            Alert(labels.failConnectServer, "error");
        });
    }
}

function getPickingList() {

    if (dataValues.Action === "Detail" || dataValues.Action === 'Edit')
        return;
    var TypeSale = $('#TypeSale').val();

    if (TypeSale == undefined || TypeSale == null || TypeSale === '')
        return;

    //if (TypeSale === "5")
    //    return;


    var ValTaxId = $('#ValueTaxesId').val();
    var zeroRate = $('input[name="ZeroRate"]:checked').val();
    if (zeroRate === true || zeroRate === 'true') {
        ValTaxId = "";
    } else {

        if ($('input[name="Retention"]:checked').val() === 'true' && ValTaxId == "" || ValTaxId == null) {
            $('#span_ValTaxe').show();
            return;
        } else {
            if ($('input[name="Retention"]:checked').val() === "false")
                ValTaxId = "";
            $('#span_ValTaxe').hide();
        }
    }

    let PayTermsId = $('#Cat_PaymentTermsId').val();
    if (PayTermsId === "" || PayTermsId === null)
        return;

    var model = {
        CustomerId: $('#CustomerId').val()
        , CurrencyId: $('#Cat_CurrencyId').val()
        , ShipToId: $('#ShipTo').val()
        , TypeSale: TypeSale
        , RetentionId_OnlyProject: ValTaxId
        , ZeroRate: zeroRate
        , PayTermsId
    };

    $('#IsItCompleteGetTaxesPerItem').val(false);
    $('#dtInvoice tbody').html('');

    if (model.CustomerId !== "" && model.CustomerId !== null
        && model.CurrencyId !== "" && model.CurrencyId !== null
        && model.ShipToId !== "" && model.ShipToId !== null
    ) {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetPickingListForInvoice
            , method: 'POST'
            , data: model
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                Alert(labels.anUnexpectedError, "error");
                hideLoading();
                return;
            }

            if (data.length > 0) {
                $('#VAT_Rate').val(data[0].VAT_Rate);
                
            }
                



            $('#dtInvoice tbody').html('');
            $.each(data, function (ind, value) {

                var tbody = $('#dtInvoice tbody');
                var html1 = htmlToaddParent(
                    ind
                    , value.PickingListId
                    , value.Lst_items.length
                    , ""
                    , value.FolioNomenclature
                    , value.SaleOC
                    , value.Reference
                )

                $(html1).appendTo(tbody);
                $('.plusIcon').click(toggle);
                $('.rdioInvoiced').change(SubtotalInvoice);
                SubtotalInvoice();

                $.each(value.Lst_items, function (i, v) {
                    var tbody1 = $('#dtInvoice tbody');

                    var html = htmlToAddItem(
                        ind
                        , i
                        , value.PickingListId
                        , v.Id
                        , v.Article
                        , v.Code_SAT
                        , v.UnitOfMeasure
                        , v.UnitPrice
                        , v.QuantityToBeSupplied
                        , v.Impuesto
                        , v.Importe
                        , v.Observation
                        , v.SA_SaleItemId_FK
                        , v.AverageCost
                        , v.ArticleId
                        , v.Inventory
                    );
                    //tbody1.append(html);
                    $(html).appendTo(tbody1);
                });

            });
            applyDecimalPrecision();
            $('#dtInvoice tbody').ready(hideLoading());
            applyDecimalPrecision(document.getElementById('dtInvoice'));
            discountValueChange();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            Alert(labels.failConnectServer, "error");
        });
    }
}

function htmlToaddParent(
      index
    , PickingId
    , Rowspan
    , Observacion
    , Folio
    , SaleOC
    , reference
) {
    var html = '<tr class="table-secondary">';
    html += '<td style="text-align:center;"><i class="fas fa-plus-square fa-lg plusIcon"  id="' + PickingId + '" style = "display:none"></i><i class="fas fa-minus-square plusIcon"  id="' + PickingId + '"></i></td><td>';
    html += '<input type="text" hidden readonly id="Lst_items[' + index + '].PickingListId" name="Lst_items[' + index + '].PickingListId" class="form-control" data-pickingId="" value="' + PickingId + '">';
    html += '<input type="text" disabled id="Lst_items[' + index + '].FolioNomenclature" name="Lst_items[' + index + '].FolioNomenclature" class="form-control" value="' + Folio + '">';
    html += '</td>';
    html += '<td colspan="7"></td>';
    html += '<td>';
    //html += '<textarea   type="text" id="Lst_items[' + index + '].Observation" name="Lst_items[' + index + '].Observation" class="form-control">' + Observacion + '</textarea>';
    html += '</td>';
    html += ' <td>';
    html += '<div class="RadioCheckboxStyle">';
    html += '<div class="radio">';
    html += '<input type="radio" name="Lst_items[' + index + '].Invoiced" id="YesInvoiced[' + index + ']" value="True" class="rdioInvoiced" data-rdioInvoiceTrue=""/>';
    html += '<label for="YesInvoiced[' + index + ']">' + labels.Yes + '</label>';
    html += '<input type="radio" name="Lst_items[' + index + '].Invoiced" id="NoInvoiced[' + index + ']" value="False" checked="checked" class="rdioInvoiced" data-rdioInvoiceFalse=""/>';
    html += '<label for="NoInvoiced[' + index + ']">' + labels.No + '</label>';
    html += '</div>';
    html += '</div>';

  
    html += '<input type="hidden" id="SaleOC[' + index + ']" data-SaleOC="' + SaleOC + '" value="' + SaleOC + '">';
    html += '<input type="hidden" id="Reference[' + index + ']" data-Reference="' + reference + '" value="' + reference + '">';
    html += '</td>';
    html += '</tr>';
    return html;
}

function htmlToAddItem(
    index
    , index2
    , PickingListId
    , PickingItemId
    , Article
    , Code_SAT
    , UnitOfMeasure
    , UnitPrice
    , QuantityToBeSupplied
    , Tax
    , Importe
    , Observacion
    , SA_SaleItemId_FK
    , AverageCost
    , ArticleId
    , Inventory
) {
    var html = '<tr class="tooggle_' + PickingListId + '">';
    html += '<td colspan="2"></td>';
    html += '<td>';
    html += '<input type="hidden" id="Lst_items[' + index + '].Id" name="Lst_items[' + index + '].Lst_item_items[' + index2 + '].Id" class="form-control numeric"    value="' + PickingItemId + '">';
    html += '<input type="hidden" id="Lst_items[' + index + '].Inventory" name="Lst_items[' + index + '].Lst_item_items[' + index2 + '].Inventory" class="form-control" data-Inventory=""      value="' + Inventory + '">';
    html += '<input type="hidden" id="Lst_items[' + index + '].SA_SaleItemId_FK" name="Lst_items[' + index + '].Lst_item_items[' + index2 + '].SA_SaleItemId_FK" class="form-control numeric"    value="' + SA_SaleItemId_FK + '">';
    html += '<input type="hidden" id="Lst_items[' + index + '].AverageCost" name="Lst_items[' + index + '].Lst_item_items[' + index2 + '].AverageCost" class="form-control numeric"    value="' + AverageCost + '">';
    html += '<input type="hidden" id="Lst_items[' + index + '].ArticleId" name="Lst_items[' + index + '].Lst_item_items[' + index2 + '].ArticleId" class="form-control numeric"    value="' + ArticleId + '">';
    html += '<input type="text" disabled id="Lst_items[' + index + '].Lst_item_items[' + index2 + '].Article" name="Lst_items[' + index + '].Lst_item_items[' + index2 + '].Article" class="form-control "   value="' + Article + '">';
    html += '</td>';
    html += '<td>';
    html += '<input type="text" disabled  id="Lst_items[' + index + '].Lst_item_items[' + index2 + '].Code_SAT" name="Lst_items[' + index + '].Lst_item_items[' + index2 + '].Code_SAT" class="form-control"   value="' + Code_SAT + '">';
    html += '</td>';
    html += '<td>';
    html += '<input type="text" disabled id="Lst_items[' + index + '].Lst_item_items[' + index2 + '].UnitOfMeasure" name="Lst_items[' + index + '].Lst_item_items[' + index2 + '].UnitOfMeasure" class="form-control "   value="' + UnitOfMeasure + '">';
    html += '</td>';
    html += '<td>';
    html += '<input type="number" disabled  id="Lst_items[' + index + '].Lst_item_items[' + index2 + '].UnitPrice" name="Lst_items[' + index + '].Lst_item_items[' + index2 + '].UnitPrice" class="form-control text-right numeric" data-unitprice=""  value="' + UnitPrice + '">';
    html += '</td>';
    html += '<td>';
    html += '<input type="number" disabled id="Lst_items[' + index + '].Lst_item_items[' + index2 + '].QuantityToBeSupplied" name="Lst_items[' + index + '].Lst_item_items[' + index2 + '].QuantityToBeSupplied" class="form-control text-right numeric" data-quantitytobesupplied=""   value="' + QuantityToBeSupplied + '">';
    html += '</td>';
    html += '<td>';
    html += '<input type="number" disabled id="Lst_items[' + index + '].Lst_item_items[' + index2 + '].Impuesto" name="Lst_items[' + index + '].Lst_item_items[' + index2 + '].Impuesto" class="form-control text-right numeric"  data-Tax=""  value="' + Tax + '">';
    html += '</td>';
  

    if (dataValues.DecimalPrecision != null && dataValues.DecimalPrecision !== "" && !isNaN(dataValues.DecimalPrecision)) {
        html += '<td>';
        html +=
          
            '<input type="hidden" ' +
            'id="Lst_items[' + index + '].Lst_item_items[' + index2 + '].Importe" ' +
            'name="Lst_items[' + index + '].Lst_item_items[' + index2 + '].Importe" ' +
            'data-AmountReal="' + Importe + '" ' +   
            'value="' + Importe + '">' +

          
            '<input type="hidden" ' +
            'data-Amount="' + Number(Importe).toFixed(dataValues.DecimalPrecision) + '" ' +
            'value="' + Number(Importe).toFixed(dataValues.DecimalPrecision) + '">' +

       
            '<input type="text" disabled class="form-control text-right" ' +
            'value="' + (
                dataValues.DecimalPrecision != null
                    ? Number(Importe).toFixed(dataValues.DecimalPrecision)
                    : Importe
            ) + '">' +
            '</td>';
    }
    else {
        html += '<td>';
        html += '<input type="number" disabled id="Lst_items[' + index + '].Lst_item_items[' + index2 + '].Importe" name="Lst_items[' + index + '].Lst_item_items[' + index2 + '].Importe" class="form-control text-right numeric" data-Amount=""  value="' + Importe + '">';
        html += '</td>';
    }





    html += '<td>';
    html += '<textarea   type="text" id="Lst_items[' + index + '].Lst_item_items[' + index2 + '].Observation" name="Lst_items[' + index + '].Lst_item_items[' + index2 + '].Observation" class="form-control ObsItemInv">' + Observacion + '</textarea>';
    html += '</td>';

    html += '</tr>';

    return html;
}

function toggle() {
    var obj = $(this);

    var idTr = obj[0].id;

    if (obj.hasClass("fa-plus-square")) {

        obj.hide();
        obj.next().show();
        var x2 = obj.parent().parent().next();
        var x4 = x2[0].className.split(' ')[0];
        $('.' + x4).removeClass('hideTr');
    } else {

        obj.hide();
        obj.prev().show();
        var x2 = obj.parent().parent().next();
        var x4 = x2[0].className;
        $('.' + x4).addClass('hideTr');
    }
}

function SubtotalInvoice() {
    //$('#PurchaseOrder').val('');
    //$('#Reference').val('');
    GetDataInvoiceToPerPicking();

    if (dataValues.Action !== "Detail") {

        var rows = $('#dtInvoice tbody tr');

        var InvoiceDetail = $('input[name="PDFInvoiceTaxDetail"]:checked').val();

        GetTaxesPerItem();

        if (InvoiceDetail === 'false' || InvoiceDetail === false || InvoiceDetail === 'False') {

            ///Factura con impuestos desglosados

            var taxInclude = $('#TaxInclude').val();
            var subTotal = 0;
            var amountToInvouice = 0;

            var IvaSubtotal = 0;
            var unitPriceWithTax = 0;
            var _total = 0;
            var rowsTfoot = $('#dtInvoice tfoot tr');
            if (TaxInclude === false || taxInclude === 'false' || taxInclude === 'False') {
                $.each(rows, function (index, value) {

                    var amount = $(value).find('input[data-Amount]').val();

                    if (amount === undefined) {
                        var toInvoice = $(value).find('input[data-rdioInvoiceTrue]:checked').val();

                        //  var invoicedF = $(value).find('input[data-rdioInvoiceFalse]:checked').val();

                        if (toInvoice !== "" && toInvoice !== undefined)
                            invoiced = true;
                        else
                            invoiced = false;
                    } else {

                        if (invoiced) {
                            var quantitytobesupplied = $(value).find('input[data-quantitytobesupplied]').val();
                            unitprice = $(value).find('input[data-quantitytobesupplied]').val();
                            if ($.isNumeric(amount))
                                subTotal += parseFloat(amount);

                            if ($.isNumeric(quantitytobesupplied))
                                amountToInvouice += parseFloat(quantitytobesupplied);
                        }
                    }

                });

                _total = subTotal;

                if (rowsTfoot.length > 0) {
                    $.each(rowsTfoot, function (index, value) {
                        var taxValue = $(value).find('input[data-taxvalue]').val();
                        var persentage = $(value).find('input[data-persentage]').val();
                        var iva = $(value).find('input[data-iva]').val();
                        var ivavalue = $(value).find('input[data-ivavalue]').val();
                        var idTax = $(value).find('input[data-idTax]').val();

                        if (taxValue != undefined && persentage != undefined) {

                            if (persentage == 'true' || persentage === 'True' || persentage === true) {
                                //var Result = ((parseFloat(taxValue) * subTotal) / 100) + IvaSubtotal;

                                //$('#' + idTax + '_result').text(Result.toFixed(4));
                            } else {
                                var Result = parseFloat(taxValue) * amountToInvouice;
                                $('#' + idTax + '_result').text(Result.toFixed(4));
                                _total += parseFloat(Result.toFixed(4));

                                if (iva == true || iva === 'true' || iva === 'True') {
                                    IvaSubtotal += (ivavalue * taxValue);
                                }
                            }
                        }
                    });


                    $.each(rowsTfoot, function (index, value) {
                        var taxValue = $(value).find('input[data-taxvalue]').val();
                        var persentage = $(value).find('input[data-persentage]').val();
                        var iva = $(value).find('input[data-iva]').val();
                        var ivavalue = $(value).find('input[data-ivavalue]').val();
                        var idTax = $(value).find('input[data-idTax]').val();

                        if (taxValue != undefined && persentage != undefined) {

                            if (persentage == 'true' || persentage === 'True' || persentage === true) {
                                var Result = ((parseFloat(taxValue) * subTotal) / 100) + ((IvaSubtotal / 100) * amountToInvouice);

                                $('#' + idTax + '_result').text(Result.toFixed(4));
                                _total += parseFloat(Result.toFixed(4));
                            } else {

                            }
                        }
                    });

                }

            } else {

                $.each(rows, function (index, value) {

                    var amount = $(value).find('input[data-Amount]').val();

                    if (amount === undefined) {
                        var toInvoice = $(value).find('input[data-rdioInvoiceTrue]:checked').val();

                        //  var invoicedF = $(value).find('input[data-rdioInvoiceFalse]:checked').val();

                        if (toInvoice !== "" && toInvoice !== undefined)
                            invoiced = true;
                        else
                            invoiced = false;
                    } else {

                        if (invoiced) {
                            var quantitytobesupplied = $(value).find('input[data-quantitytobesupplied]').val();
                            unitPriceWithTax = $(value).find('input[data-unitprice]').val();

                            if ($.isNumeric(amount))
                                _total += parseFloat(amount);

                            if ($.isNumeric(quantitytobesupplied))
                                amountToInvouice += parseFloat(quantitytobesupplied);
                        }
                    }

                });



                var unitPricetax = 0;
                var UnitPriceWithOutTax = 0;
                if (rowsTfoot.length > 0) {
                    $.each(rowsTfoot, function (index, value) {
                        var taxValue = $(value).find('input[data-taxvalue]').val();
                        var persentage = $(value).find('input[data-persentage]').val();
                        var iva = $(value).find('input[data-iva]').val();
                        var ivavalue = $(value).find('input[data-ivavalue]').val();
                        var idTax = $(value).find('input[data-idTax]').val();

                        if (taxValue != undefined && persentage != undefined) {

                            if (persentage == 'true' || persentage === 'True' || persentage === true) {
                                //var Result = ((parseFloat(taxValue) * subTotal) / 100) + IvaSubtotal;

                                //$('#' + idTax + '_result').text(Result.toFixed(4));
                            } else {

                                var Result = parseFloat(taxValue) * amountToInvouice;
                                $('#' + idTax + '_result').text(Result.toFixed(4));



                                if (iva == true || iva === 'true' || iva === 'True') {
                                    IvaSubtotal += (ivavalue * taxValue);
                                    unitPricetax += parseFloat(taxValue);
                                } else {
                                    unitPriceWithTax -= parseFloat(taxValue);
                                }
                            }
                        }
                    });
                    $.each(rowsTfoot, function (index, value) {
                        var taxValue = $(value).find('input[data-taxvalue]').val();
                        var persentage = $(value).find('input[data-persentage]').val();
                        var iva = $(value).find('input[data-iva]').val();
                        var ivavalue = $(value).find('input[data-ivavalue]').val();
                        var idTax = $(value).find('input[data-idTax]').val();

                        if (taxValue != undefined && persentage != undefined) {

                            if (persentage == 'true' || persentage === 'True' || persentage === true) {
                                UnitPriceWithOutTax = unitPriceWithTax / (1 + (taxValue / 100));

                                var Result = ((parseFloat(taxValue) * subTotal) / 100) + ((IvaSubtotal / 100) * amountToInvouice);

                                $('#' + idTax + '_result').text(Result.toFixed(4));
                            }
                        }
                    });





                }
                UnitPriceWithOutTax -= unitPricetax;
                subTotal = UnitPriceWithOutTax * amountToInvouice;

                $.each(rowsTfoot, function (index, value) {
                    var taxValue = $(value).find('input[data-taxvalue]').val();
                    var persentage = $(value).find('input[data-persentage]').val();
                    var iva = $(value).find('input[data-iva]').val();
                    var ivavalue = $(value).find('input[data-ivavalue]').val();
                    var idTax = $(value).find('input[data-idTax]').val();

                    if (taxValue != undefined && persentage != undefined) {

                        if (persentage == 'true' || persentage === 'True' || persentage === true) {
                            var Result = ((parseFloat(taxValue) * subTotal) / 100) + ((IvaSubtotal / 100) * amountToInvouice);
                            $('#' + idTax + '_result').text(Result.toFixed(4));
                        }
                    }
                });
            }





            $('#tdsubtotal').text(subTotal.toFixed(4));
            $('#tdtotal').text(_total.toFixed(4));


        } else {

            ///Factura resumen

            var taxInclude = $('#TaxInclude').val();
            var subTotal = 0;
            var amountToInvouice = 0;

            var IvaSubtotal = 0;
            var unitPriceWithTax = 0;
            var _total = 0;
            var rowsTfoot = $('#dtInvoice tfoot tr');
            if (taxInclude === true || taxInclude === 'true' || taxInclude === 'True') {///Impuestos incluidos
                ////////////////////////////////////////////////////////////////////////////
                $.each(rows, function (index, value) {

                    var amount = $(value).find('input[data-Amount]').val();

                    if (amount === undefined) {
                        var toInvoice = $(value).find('input[data-rdioInvoiceTrue]:checked').val();

                        //  var invoicedF = $(value).find('input[data-rdioInvoiceFalse]:checked').val();

                        if (toInvoice !== "" && toInvoice !== undefined)
                            invoiced = true;
                        else
                            invoiced = false;
                    } else {

                        if (invoiced) {
                            var quantitytobesupplied = $(value).find('input[data-quantitytobesupplied]').val();
                            unitprice = $(value).find('input[data-quantitytobesupplied]').val();
                            if ($.isNumeric(amount))
                                subTotal += parseFloat(amount);

                            if ($.isNumeric(quantitytobesupplied))
                                amountToInvouice += parseFloat(quantitytobesupplied);
                        }
                    }

                });

                _total = subTotal;

                if (rowsTfoot.length > 0) {
                    $.each(rowsTfoot, function (index, value) {
                        var taxValue = $(value).find('input[data-taxvalue]').val();
                        var persentage = $(value).find('input[data-persentage]').val();
                        var iva = $(value).find('input[data-iva]').val();
                        var ivavalue = $(value).find('input[data-ivavalue]').val();
                        var idTax = $(value).find('input[data-idTax]').val();

                        if (taxValue != undefined && persentage != undefined) {

                            if (persentage == 'true' || persentage === 'True' || persentage === true) {
                                //var Result = ((parseFloat(taxValue) * subTotal) / 100) + IvaSubtotal;

                                //$('#' + idTax + '_result').text(Result.toFixed(4));
                            } else {
                                var Result = parseFloat(taxValue) * amountToInvouice;
                                $('#' + idTax + '_result').text(Result.toFixed(4));


                                $(value).hide();
                                if (iva == true || iva === 'true' || iva === 'True') {
                                    IvaSubtotal += (ivavalue * taxValue);
                                    //_total += parseFloat(Result.toFixed(4));
                                } else {
                                    _total -= parseFloat(Result.toFixed(4));
                                }
                            }
                        }
                    });


                    $.each(rowsTfoot, function (index, value) {
                        var taxValue = $(value).find('input[data-taxvalue]').val();
                        var persentage = $(value).find('input[data-persentage]').val();
                        var iva = $(value).find('input[data-iva]').val();
                        var ivavalue = $(value).find('input[data-ivavalue]').val();
                        var idTax = $(value).find('input[data-idTax]').val();

                        if (taxValue != undefined && persentage != undefined) {

                            if (persentage == 'true' || persentage === 'True' || persentage === true) {
                                //var Result = ((parseFloat(taxValue) * subTotal) / 100) + ((IvaSubtotal / 100) * amountToInvouice);
                                var Result = (_total * parseFloat(taxValue)) / 100;

                                $('#' + idTax + '_result').text(Result.toFixed(4));
                                _total = subTotal + parseFloat(Result.toFixed(4));
                            } else {

                            }
                        }
                    });

                }


                $('#tdsubtotal').text(subTotal.toFixed(4));
                $('#tdtotal').text(_total.toFixed(4));

            } else {

                ///Este es camino default

                var hasRetention = false;
                var RetentionRate = 0;

                var Retention = $('input[name="Retention"]:checked').val();
                if (Retention === 'True' || Retention === 'true') {
                    var _RetentionRate = $('#RetentionRate').val();
                    if (_RetentionRate !== '' && _RetentionRate !== null) {
                        RetentionRate = parseFloat(_RetentionRate) / 100;
                        hasRetention = true;
                    }
                }

                var hasRetentionLocal = false;
                var RetentionRateLocal = 0;
                var RetentionLocal = $('input[name="RetentionLocal"]:checked').val();
                if (RetentionLocal === 'True' || RetentionLocal === 'true') {
                    var _RetentionRateLocal = $('#Retention_local_Rate').val();
                    if (_RetentionRateLocal !== '' && _RetentionRateLocal !== null) {
                        RetentionRateLocal = parseFloat(_RetentionRateLocal) / 100;
                        hasRetentionLocal = true;
                    }
                }

                var hasDiscount = false;
                var percentageDiscount = 0;

                var _Discount = $('input[name="Discount"]:checked').val();
                if (_Discount === 'True' || _Discount === 'true') {
                    var _percentageDiscount = $('#DiscountRate').val();
                    if (_percentageDiscount !== '' && _percentageDiscount !== null) {
                        percentageDiscount = parseFloat(_percentageDiscount);
                        hasDiscount = true;
                    }
                }


                var subTotal = 0;
                var subTotalServ = 0;
                var totalTax = 0;
                var subtotalWithTax = 0;
                var retentionTax = 0;
                var retentionTax_Local = 0;
                var invoiced = false;
                var total = 0;

                var discount = 0;
                var subTotalAfterDiscount = 0;
                var salesoc = [];
                var references = [];
                $.each(rows, function (index, value) {
                    var tax = $(value).find('input[data-Tax]').val();
                    var amount = $(value).find('input[data-Amount]').val();
                    var inventory = $(value).find('input[data-Inventory]').val();
                    var saleOC = $(value).find('input[data-SaleOC]').val();
                    var reference = $(value).find('input[data-Reference]').val();

                    if (tax === undefined && amount === undefined) {
                        var invoicedT = $(value).find('input[data-rdioInvoiceTrue]:checked').val();
                        //var invoicedF = $(value).find('input[data-rdioInvoiceFalse]:checked').val();

                        if (invoicedT !== "" && invoicedT !== undefined) {
                            invoiced = true;
                            if (saleOC !== null && saleOC !== "null" && saleOC !== "") {
                              
                                salesoc.push(saleOC);
                            }

                            if (reference !== null && reference !== "null" && reference !== "") {
                                references.push(reference);
                            }
                        }

                        else {
                            invoiced = false;
                           
                        }
                       
                    } else {

                        if (invoiced) {
                            if ($.isNumeric(tax))
                                totalTax += parseFloat(tax);

                            if ($.isNumeric(amount))
                                subTotal += parseFloat(amount);

                            if ($.isNumeric(amount) && inventory =='false')
                                subTotalServ += parseFloat(amount);
                        } 
                    }
                });
                $('#PurchaseOrder').val(salesoc.join(', '));
               

                if (references.length>0) {
                    $('#Reference').val(references.join(', '));
                }
                subTotal = redondearDosDecimales(subTotal);

                $('#tfootSubtotal').text(subTotal);
               
                if (hasDiscount) {
                    discount = (percentageDiscount * subTotal) / 100;
                } else {
                    subTotalAfterDiscount = subTotal;
                }


                subTotalAfterDiscount = subTotal - discount;

                subTotal = subTotalAfterDiscount;

                subtotalWithTax = subTotal + totalTax;
                if (hasRetention)
                    retentionTax = subTotal * RetentionRate;


                if (hasRetentionLocal)
                    retentionTax_Local = subTotalServ * RetentionRateLocal;

                total = subtotalWithTax - retentionTax - retentionTax_Local;

          

                $('#tfootIva').text(redondearDosDecimales(totalTax));
                $('#tfootSubtotalWithIVA').text(redondearDosDecimales(subtotalWithTax));

                $('#tfootRetention').text(redondearDosDecimales(retentionTax));
                $('#tfootRetentionLocal').text(redondearDosDecimales(retentionTax_Local));
                $('#tfootTotal').text(redondearDosDecimales(total));

                $('#tfootDiscountValue').text(redondearDosDecimales(discount));
                $('#tfootSubtotal_discount').text(redondearDosDecimales(subTotalAfterDiscount));
                

            }







        }
    }
}

function ShipToChange() {

    if (saleOrderSelected)
        return;

    getPickingList();

    var shiptoValue = $('#ShipTo').val();

    if (shiptoValue === null || shiptoValue == "" || shiptoValue === undefined)
        return;


    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetImmexInShipTo
        , method: 'POST'
        , data: { ShiptToId: shiptoValue }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            Alert(labels.anUnexpectedError, "error");
            hideLoading();
            return;
        }

        if (data === true) {
            document.getElementById("AddCfDI_TransferYes").checked = true;
            addCfDITransferChange();
            $('.AddCfDI_TransferRow :input').prop('disabled', true);

        } else {
            var no = document.getElementById("AddCfDI_TransferNo");
            if (no) {
                no.checked = true;
                $('.AddCfDI_TransferRow :input').prop('disabled', false);

                if (typeof addCfDITransferChange === "function") {
                    addCfDITransferChange();
                }
            }
        }
        hideLoading();






    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Alert(labels.failConnectServer, "error");
    });


}

function hideShowTypeSale() {

    //if (dataValues.MoreOneTypeOfSale === 'True' || dataValues.MoreOneTypeOfSale === 'true' || dataValues.MoreOneTypeOfSale === true) {
    //    $('.typeSale').show();
    //} else {
    //    $('.typeSale').hide();
    //}

    //if (dataValues.SaleProject === 'True')
    //    $('.typeSale').show();
    //else
    //    $('.typeSale').hide();
}

function showHideRetention() {
    if (dataValues.Action === 'Detail' || dataValues.Action === 'Edit') {
        var Retention = $('input[name="Retention"]:checked').val();
        if (Retention === 'True' || Retention === 'true') {
            $('.valueTaxes').show();
            $('.retention').show();
        }
    }
    else {

        var Foreign = $('#Foreign').val();
        var zeroRate = $('input[name="ZeroRate"]:checked').val()

        if ((Foreign === 'False' || Foreign === 'false') && (zeroRate === 'False' || zeroRate === 'false')) {
            $('.retention').show();
        }
        else {
            $('.retention').hide();
            $('#ValueTaxesId').val('').change();
            $('#RetentionRate').val('');

            document.getElementById('Retention_Y').checked = false;
            document.getElementById('Retention_N').checked = true;
        }

        SubtotalInvoice();
        changeRetation();
    }
}

function changeRetation() {
    var Retention = $('input[name="Retention"]:checked').val();
    $('#dtInvoice tbody').html('');

    if (Retention === 'False') {
        $('.valueTaxes').hide();
        $('.tfootRetencion').hide();

        $('#ValueTaxesId').val('').change();
        $('#RetentionRate').val('');

        $('#spanRetentionVAT').text('');

        if (saleOrderSelected)
            return;

        getPickingList();
    }
    else {
        $('.valueTaxes').show();
        $('.tfootRetencion').show();
    }

    SubtotalInvoice();
}

function changeRetentionLocal() {
    var Retention = $('input[name="RetentionLocal"]:checked').val();
    $('#dtInvoice tbody').html('');

    if (Retention === 'False') {
        $('.valueTaxesLocal').hide();
        $('.tfootRetencionLocal').hide();
        $('#spanRetentionVATLocal').text('');

        if (saleOrderSelected)
            return;
        getPickingList();
    }
    else {
        $('.valueTaxesLocal').show();
        $('.tfootRetencionLocal').show();
    }

    SubtotalInvoice();
}


function changeValueTaxes() {
    $('#RetentionRate').val('');
    $('#dtInvoice tbody').html('');

    var model = {
        ValueTaxes: $('#ValueTaxesId').val()
    };

    if (model.ValueTaxes !== "" && model.ValueTaxes !== null) {
        showLoading(labels.processing);
        if (saleOrderSelected)
            return;
        else
            getPickingList();
        

        var request = $.ajax({
            url: urls.GetValueTaxes
            , method: 'POST'
            , data: model
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                Alert(labels.anUnexpectedError, "error");
                hideLoading();
                return;
            }

            $('#RetentionRate').val(data);
            $('#spanRetentionVAT').text(data);

            SubtotalInvoice();


            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            Alert(labels.failConnectServer, "error");
        });
    }
}


function changeValueTaxesLocal() {
    $('#Retention_local_Rate').val('');
    $('#dtInvoice tbody').html('');

    var model = {
        ValueTaxes: $('#ValueTaxes_RL_Id').val()
    };

    if (model.ValueTaxes !== "" && model.ValueTaxes !== null) {
        showLoading(labels.processing);
        if (saleOrderSelected)
            return;
        else
        getPickingList();

        var request = $.ajax({
            url: urls.GetValueTaxes
            , method: 'POST'
            , data: model
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                Alert(labels.anUnexpectedError, "error");
                hideLoading();
                return;
            }

            $('#Retention_local_Rate').val(data);
            $('#spanRetentionVATLocal').text(data);

            SubtotalInvoice();


            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            Alert(labels.failConnectServer, "error");
        });
    }
}

function zeroRateChange() {

    var zeroRate = $('input[name="ZeroRate"]:checked').val();

    if (zeroRate === 'true' || zeroRate === 'True' || zeroRate === true) {
        $(".retention").hide();
        $(".valueTaxes").hide();
        $('#Retention_N').prop('checked', true);

    }
    else {
        $(".retention").show();
    }

    if (saleOrderSelected)
        return;
    changeRetation();
    getPickingList();
}

function shoHideDiscount() {
    var Discount = $('input[name="Discount"]:checked').val();

    if (Discount === 'true' || Discount === 'True' || Discount === true) {
        $(".DiscountValue_col").show('slow');
        $('.tfootDiscount').show('slow');
    }
    else {
        $(".DiscountValue_col").hide('slow');
        $('.tfootDiscount').hide('slow');
        $('#DiscountRate').val(0);
    }

    discountValueChange();
}

function discountValueChange() {
    var _DiscountValue = $('#DiscountRate').val();

    if (_DiscountValue === null || _DiscountValue === undefined || _DiscountValue === "")
        return;

    if (!$.isNumeric(_DiscountValue)) {
        $('#DiscountRate').val(1);
        return;
    }

    if (parseFloat(_DiscountValue) <= 0) {
        //$('#DiscountRate').val(1);
        return;
    }
    $('#tfootDiscountText').text(labels.Discount + " (" + $('#DiscountRate').val() + " %)")

    $('#tfootDiscountValue').text();
    $('#tfootSubtotal_discount').text(0);

    if (dataValues.Action === "InvoiceWitPickingList") {
        var vatRate = parseFloat($('#VAT_Rate').val());
        var percentageDiscount = $('#DiscountRate').val();
        var rows = $('#dtInvoice tbody tr');
        $.each(rows, function (index, value) {

            var amount = $(value).find('input[data-Amount]').val();
            var tax = $(value).find('input[data-Tax]').val();

            if (tax !== undefined && amount !== undefined) {

                if ($.isNumeric(tax) && parseFloat(tax) > 0) {
                    discount = (percentageDiscount * amount) / 100;
                    var tax1 = ((amount - discount) * vatRate) / 100;
                    $(value).find('input[data-Tax]').val(tax1.toFixed(2));
                }




            }
        });


        SubtotalInvoice();
    }
}

function GetTaxesPerItem() {

    var IsItCompleteGetTaxesPerItem = $('#IsItCompleteGetTaxesPerItem').val();

    if (IsItCompleteGetTaxesPerItem === true || IsItCompleteGetTaxesPerItem === 'true' || IsItCompleteGetTaxesPerItem === 'True')
        return;


    var rows = $('#dtInvoice tbody tr');

    if (rows.length <= 0)
        return;

    var pickingId = 0;
    $.each(rows, function (index, value) {

        var ToInvoice = $(value).find('input[data-rdioInvoiceTrue]:checked').val();

        if (ToInvoice === 'True' || ToInvoice === 'true' || ToInvoice === true) {
            pickingId = $(value).find('input[data-pickingid]').val();

            return;
        }
    });

    if (pickingId === 0)
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetTaxesPerItem
        , method: 'POST'
        , data: { PickingId: pickingId }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            Alert(labels.anUnexpectedError, "error");
            hideLoading();
            return;
        }


        $('#IsItCompleteGetTaxesPerItem').val(true);
        $('#TaxInclude').val(data.TaxInclude)

        if (data.Taxes.length > 0) {
            $('#dtInvoice tfoot').html('');

            var tbody = $('#dtInvoice tfoot');

            var trSubtotal = '<tr>';
            trSubtotal += '<td colspan="8" class="text-right">';
            trSubtotal += labels.SubTotal + " :";
            trSubtotal += '</td>';
            trSubtotal += '<td id="tdsubtotal" class="text-right">00.00</td>'
            $(trSubtotal).appendTo(tbody);



            $.each(data.Taxes, function (index, value) {
                var html = makeTfootWithTaxes(value.Id, value.Value, value.TaxClassName, value.TaxName, value.Label, value.Percentage, value.Iva, value.IvaValue);
                $(html).appendTo(tbody);
            });

            var trTotal = '<tr>';
            trTotal += '<td colspan="8" class="text-right">';
            trTotal += labels.Total + " :";
            trTotal += '</td>';
            trTotal += '<td id="tdtotal" class="text-right" >00.00</td>'
            $(trTotal).appendTo(tbody);

            $('#dtInvoice tfoot').ready(hideLoading());
            SubtotalInvoice();
        } else
            hideLoading();


    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Alert(labels.failConnectServer, "error");
    });



}

function makeTfootWithTaxes(idTax, taxValue, taxClassName, taxName, taxLabel, persentage, iva, ivaValue) {


    html = '<tr>'
    html += '<td Colspan="8" class="text-right">';
    html += ' <span>' + taxName + ' ' + taxLabel + '(' + taxValue + ') </span>';
    html += '<input type="hidden" data-taxValue="" value="' + taxValue + '" >';
    html += '<input type="hidden" data-idTax="" value="' + idTax + '" >';
    html += '<input type="hidden" data-iva="" value="' + iva + '" >';
    html += '<input type="hidden" data-ivavalue="" value="' + ivaValue + '" >';
    html += '<input type="hidden" data-persentage="" value="' + persentage + '" >';

    html += '</td>';
    html += '<td id="' + idTax + '_result" class="text-right" >';
    html += '0.00 </td>';
    html += '</tr>'

    return html;
}

function addCfDITransferChange() {

    var ZeroRate = $('input[name="AddCfDI_Transfer"]:checked').val();

    if (ZeroRate === 'True')
        $('.WithCartaPorterbtn').show('slow');
    else
        $('.WithCartaPorterbtn').hide('slow');

}

function withCartaPorteChange() {
    var cardCPorte = $('input[name="WithCartaPorte"]:checked').val();

    if (cardCPorte === 'True')
        $('.cardCPorte').show('slow');
    else
        $('.cardCPorte').hide('slow');
}

function ChangeIdentificacionVehicular() {
    var Id = $('#InvoiceTransferInformationVM_IdentificacionVehicularId').val();

    if (Id !== "" && Id !== null && Id !== undefined) {

        showLoading(labels.processing);
        if (saleOrderSelected)
            return;
        else
        getPickingList();

        var request = $.ajax({
            url: urls.GetAssuranceByVehicleIndentification
            , method: 'POST'
            , data: { VehicleIndentificationId: Id }
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                hideLoading();
                return;
            }

            $('#InvoiceTransferInformationVM_SeguroId').val(data).change();
            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();

        });
    }
}

function GetDataInvoiceToPerPicking() {

    var rows = $('#dtInvoice tbody tr');


    if (rows === null || rows === "" || rows === undefined)
        return;



    var pickingId = 0;
    $.each(rows, function (index, value) {

        var ToInvoice = $(value).find('input[data-rdioInvoiceTrue]:checked').val();

        if (ToInvoice === 'True' || ToInvoice === 'true' || ToInvoice === true) {
            pickingId = $(value).find('input[data-pickingid]').val();

            return;
        }
    });

    if (pickingId === 0)
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetDataInvoiceTo
        , method: 'POST'
        , data: { PickingListId: pickingId }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            Alert(labels.anUnexpectedError, "error");
            hideLoading();
            return;
        }

        if (data === 1) {
            hideLoading();
            return;
        }
        $('#FromSellerCenter').val(true);
        $('#Cat_SAT_PaymentMethodId').val(data.PayMethod).change();
        $('#Cat_SAT_WayToPayId').val(data.WayToPay).change();
        hideLoading();





    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Alert(labels.failConnectServer, "error");
    });
}

function getDefeaultDataBySale() {
    let saleId = $('#SaleFolioId').val();

    if (!saleId)
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetDefaultDataBySaleId
        , method: 'POST'
        , data: { __RequestVerificationToken: getToken(), id: saleId }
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

        saleOrderSelected = true;
            
        $('#CustomerId').val(data.CustomerId).change();
        
        $('#ShipTo').html('');
        $('#ShipTo').append($('<option>', { value: '', text: labels.select  }));
        $.each(data.ShipTo, function (i, item) {
            $('#ShipTo').append($('<option>', {
                value: item.Value
                , text: item.Text
                , selected:item.Selected
            }));
        });

        $('#Cat_CurrencyId').val(data.Currency).change();
        $('#Cat_SAT_PaymentMethodId').val(data.PayMethod).change();
        $('#Cat_SAT_WayToPayId').val(data.WayToPay).change();
        $('#Cat_PaymentTermsId').val(data.CreditDays).change();
        $('#Cat_SAT_UseCFDIId').val(data.Cat_SAT_UseCFDIId_FK).change();
        hideLoading();

        $('#Foreign').val(data.Foreign);
        showHideRetention();

        if (data.Foreign !== true)
            $('.tfootNational').show();
        else
            $('.tfootNational').hide();


        if (data.SuspendedBilling === true || data.Suspended === true) {
            alertModal(labels.warning, labels.MSJ_SuspendedBilling, 'fa fa-exclamation-triangle');
            $('#btnSave').hide('slow');
        } else {
            $('#btnSave').show('slow');
            
        }

     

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
$(document).on('change', '.rdioInvoiced', function () {


    if (!$(this).is(':checked')) return;

    var isNo = $(this).is('[data-rdioinvoicefalse]');

    if (isNo) {
        $('#PurchaseOrder').val('');
        $('#Reference').val('');
    }

    SubtotalInvoice();
});