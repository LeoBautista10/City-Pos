$(start)

function start() {  
    $('#btnSave').hide();
    $('#IsItCompleteGetTaxesPerItem').val(false);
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

//-------------Archivo
$('#xml').change(function () {
    var fileExtension = ['xml'];
    if ($.inArray($(this).val().split('.').pop().toLowerCase(), fileExtension) == -1) {

        return false;
    } else {
        var file = $('#xml')[0].files[0]
        if (file) {
            $("#FileNameXML").val(file.name);
        }
    }
});

$('#pdf').change(function () {
    var fileExtension = ['pdf'];
    if ($.inArray($(this).val().split('.').pop().toLowerCase(), fileExtension) == -1) {

        return false;
    } else {
        var file = $('#pdf')[0].files[0]
        if (file) {
            $("#FileNamePDF").val(file.name);
        }
    }
});

$('#Other').change(function () {
    var file = $('#Other')[0].files[0]
    if (file) {
        $("#FileNameOTHER").val(file.name);
    }
});


//ValidarFactura

$('#xml').change(function () {
    var file = $('#xml')[0].files[0];

    if (file) {
        showLoading(labels.processing);
        var formdata = new FormData();
        formdata.append(file.name, file); 
        formdata.append("Product", $('#Product_true').is(':checked'));
        //formdata.append("SaleId", $('#SaleId').val()); 

        var xhr = new XMLHttpRequest();
        xhr.open('POST', urls.ValidCFDI);
        xhr.send(formdata);
        xhr.responseType = "json";
        xhr.onreadystatechange = function () {
            if (xhr.readyState == 4 && xhr.status == 200) {
                var error = "";
                if (xhr.response) {
                    $.each(xhr.response.Error, function (index, value) {
                        error = error + "<li>" + value + "</li>";
                    });
                    $("#Customer").val(xhr.response.ClientName);
                    $("#Total").val(xhr.response.Total);

                    if ($('#Product_true').is(':checked')) {
                        $('#dtInvoice tbody').html('');
                        $.each(xhr.response.lst, function (ind, value) {

                            var tbody = $('#dtInvoice tbody');
                            var html1 = htmlToaddParent(
                                ind
                                , value.PickingListId
                                , value.Lst_items.length
                                , ""
                                , value.FolioNomenclature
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
                                );
                                $(html).appendTo(tbody1);
                            });

                        });
                        $('#dtInvoice tbody').ready(hideLoading());
                    }

                    if (error != "") {
                        alertModalMD(labels.error, error, "fa fa-check-circle");
                        $("#FileNameXML").val("");
                        $("#Customer").val("");
                        $("#Total").val("");
                    }
                    else { 
                        alertModal(labels.information, labels.InvoiceValid, "fa fa-check-circle");
                        $('#btnSave').show();
                    }
                    hideLoading();
                }
                else { 
                    alertModal(labels.information, labels.InvoiceValid, "fa fa-check-circle");
                    hideLoading();
                }

            }
        }
    }
});


$("#btnSave").click(function () {
    showLoading(labels.processing);
    $('#btnSave').hide();
    $('#NewComplementInvForm').submit();
});
 

function htmlToaddParent(
    index
    , PickingId
    , Rowspan
    , Observacion
    , Folio
) {

    var html = '<tr class="table-secondary">';
    html += '<td style="text-align:center;"><i class="fas fa-plus-square fa-lg plusIcon"  id="' + PickingId + '" style = "display:none"></i><i class="fas fa-minus-square plusIcon"  id="' + PickingId + '"></i></td><td>';
    html += '<input type="text"hidden  readonly id="Lst_items[' + index + '].PickingListId" name="Lst_items[' + index + '].PickingListId" class="form-control" data_pickingId=""   value="' + PickingId + '">';
    html += '<input type="text" disabled id="Lst_items[' + index + '].FolioNomenclature" name="Lst_items[' + index + '].FolioNomenclature" class="form-control"   value="' + Folio + '">';
    html += '</td>';
    html += '<td colspan="7"></td>';
    html += '<td  >';
    //html += '<textarea   type="text" id="Lst_items[' + index + '].Observation" name="Lst_items[' + index + '].Observation" class="form-control">' + Observacion + '</textarea>';
    html += '</td>';
    html += ' <td >';
    html += '<div class="RadioCheckboxStyle">';
    html += '<div class="radio">';
    html += '<input type="radio" name="Lst_items[' + index + '].Invoiced" id = "YesInvoiced[' + index + ']" value="True"  class="rdioInvoiced" data-rdioInvoiceTrue=""/>';
    html += '<label for="YesInvoiced[' + index + ']">' + labels.Yes + '</label>';
    html += '<input type="radio" name="Lst_items[' + index + '].Invoiced" id = "NoInvoiced[' + index + ']" value="False" checked="checked" class="rdioInvoiced" data-rdioInvoiceFalse=""/>';
    html += '<label for="NoInvoiced[' + index + ']">' + labels.No + '</label>';
    html += '</div>';
    html += '</div>';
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
) {
    var html = '<tr class="tooggle_' + PickingListId + '">';
    html += '<td colspan="2"></td>';
    html += '<td>';
    html += '<input type="hidden" id="Lst_items[' + index + '].Id" name="Lst_items[' + index + '].Lst_item_items[' + index2 + '].Id" class="form-control numeric"    value="' + PickingItemId + '">';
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
    html += '<td>';
    html += '<input type="number" disabled id="Lst_items[' + index + '].Lst_item_items[' + index2 + '].Importe" name="Lst_items[' + index + '].Lst_item_items[' + index2 + '].Importe" class="form-control text-right numeric" data-Amount=""  value="' + Importe + '">';
    html += '</td>';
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
    if (dataValues.Action !== "Detail") {

        var rows = $('#dtInvoice tbody tr');

        var InvoiceDetail = false;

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
                var totalTax = 0;
                var subtotalWithTax = 0;
                var retentionTax = 0;
                var invoiced = false;
                var total = 0;

                var discount = 0;
                var subTotalAfterDiscount = 0;

                $.each(rows, function (index, value) {
                    var tax = $(value).find('input[data-Tax]').val();
                    var amount = $(value).find('input[data-Amount]').val();

                    if (tax === undefined && amount === undefined) {
                        var invoicedT = $(value).find('input[data-rdioInvoiceTrue]:checked').val();
                        //  var invoicedF = $(value).find('input[data-rdioInvoiceFalse]:checked').val();

                        if (invoicedT !== "" && invoicedT !== undefined)
                            invoiced = true;
                        else
                            invoiced = false;
                    } else {

                        if (invoiced) {
                            if ($.isNumeric(tax))
                                totalTax += parseFloat(tax);

                            if ($.isNumeric(amount))
                                subTotal += parseFloat(amount);
                        }
                    }
                });

                $('#tfootSubtotal').text(subTotal.toFixed(2));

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

                total = subtotalWithTax - retentionTax;



                $('#tfootIva').text(totalTax.toFixed(2));
                $('#tfootSubtotalWithIVA').text(subtotalWithTax.toFixed(2));

                $('#tfootRetention').text(retentionTax.toFixed(2));
                $('#tfootTotal').text(total.toFixed(2));

                $('#tfootDiscountValue').text(discount.toFixed(2));
                $('#tfootSubtotal_discount').text(subTotalAfterDiscount.toFixed(2));


            }  
        }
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
            pickingId = $(value).find('input[data_pickingid]').val();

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


$('#Product_true,#Product_false').change(function () {
    if ($('#Product_true').is(':checked')) {
        $('#Picking').show(); 
    }
    else {
        $('#Picking').hide(); 
    }
});