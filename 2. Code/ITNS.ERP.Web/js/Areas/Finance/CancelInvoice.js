'use stric';
$(start);

var arrArticle = [];
var $Table = $('#ModaltblInvoices');
var $table = $('#dtCreditNoteReturn');
function start() {

    

    
  

    $('#btnSave').click(save);
    $('#CustomerId').change(getDefaulValuesCustomer);
    $('#Cat_CurrencyId').change(getPickingList);
    $('.rdioInvoiced').change(SubtotalInvoice);
    $('#ShipTo').change(getPickingList);
    SubtotalInvoice();
    AddInvoice();


    switch (dataValues.Action) {
        case "Create":
            $('.infoReadOnly :input').prop('disabled', false);
            break;
        case "Edit":

            $('.infoReadOnly :input').prop('disabled', false);
            break;
        case "Detail":
            $('.infoReadOnly :input').prop('disabled', true);
            $("#btnSave").hide();

            //$('#tfootIva1').attr('colspan', '6');
            //$('#tfootSubTotalText').attr('colspan', '6');
            break;
    }

    $('#Cat_SAT_WayToPayId').prop('disabled', true);
    $('#Cat_SAT_PaymentMethodId').prop('disabled', true);

    $('#btnSearch').click(searchInvoices);
        }

function save() {
    $('#btnSave').hide();
    showLoading(labels.processing);
 
    $('.infoReadOnly :input').prop('disabled', false);
    $('#CreditNoteForm').submit();
}

function getDefaulValuesCustomer() {
    var CustomerId = $('#CustomerId').val();
    $('#ShipTo').html('');

    if (CustomerId !== '' && CustomerId !== null) {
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


            if (dataValues.Cat_SAT_WayToPayId != null && dataValues.Cat_SAT_WayToPayId != '' && dataValues.Cat_SAT_WayToPayId != 'NULL')
                $('#Cat_SAT_WayToPayId').val(dataValues.Cat_SAT_WayToPayId).change();
            else
                $('#Cat_SAT_WayToPayId').val(data.WayToPay).change();

            if (dataValues.PaymentTermId != null && dataValues.PaymentTermId != '' && dataValues.PaymentTermId != 'NULL')
                $('#PaymentTermId').val(dataValues.CreditDays).change();
            else
                $('#PaymentTermId').val(data.CreditDays).change();

            if (dataValues.Cat_CurrencyId != null && dataValues.Cat_CurrencyId != '' && dataValues.Cat_CurrencyId != 'NULL')
                $('#Cat_CurrencyId').val(dataValues.Currency).change();
            else
                $('#Cat_CurrencyId').val(data.Currency).change();

            if (dataValues.Cat_SAT_PaymentMethodId != null && dataValues.Cat_SAT_PaymentMethodId != '' && dataValues.Cat_SAT_PaymentMethodId != 'NULL')
                $('#Cat_SAT_PaymentMethodId').val(dataValues.PayMethod).change();
            else
                $('#Cat_SAT_PaymentMethodId').val(data.PayMethod).change();
          
            //if (data.ShipTo != null) {
            //    $('#ShipTo').append($('<option>', { value: '', text: labels.select + '...' }));
            //    $.each(data.ShipTo, function (i, item) {
            //        $('#ShipTo').append($('<option>', {
            //            value: item.Id
            //            , text: item.Name
            //        }));
            //    });
            //    if (data.ShipToId != "" && data.ShipToId != null && data.ShipToId != "0")
            //        $('#ShipTo').val(data.ShipToId).change();
            //    else
            //        $('#ShipTo').val(data.ShipTo[0].Id).change();
            //}


            $('.rdioInvoiced').change(SubtotalInvoice);
            SubtotalInvoice();



            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            Alert(labels.failConnectServer, "error");
        });

    }
}

function getPickingList() {

    

    var CustomerId = $('#CustomerId').val();
    var Cat_CurrencyId = $('#Cat_CurrencyId').val();
    var shipTo = $('#ShipTo').val();

    $('#dtInvoice tbody').html('');

    if (CustomerId != "" && CustomerId != null && Cat_CurrencyId != "" && Cat_CurrencyId != null && shipTo != "" && shipTo != null) {

        showLoading(labels.processing);


        var request = $.ajax({
            url: urls.GetPickingListForInvoice
            , method: 'POST'
            , data: {
                CustomerId: CustomerId
                , CurrencyId: Cat_CurrencyId
                , ShipToId: shipTo
            }
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                Alert(labels.anUnexpectedError, "error");
                hideLoading();
                return;
            }


            $.each(data, function (ind, value) {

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
                    );
                    //tbody1.append(html);
                    $(html).appendTo(tbody1);
                });

            });

            hideLoading();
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
) {

    var html = '<tr class="table-secondary">';
    html += '<td><span class="far fa-plus-square plusIcon"></span><span class="far fa-minus-square plusIcon" style = "display:none"></span></td><td>';
    html += '<input type="text"hidden  readonly id="Lst_items[' + index + '].PickingListId" name="Lst_items[' + index + '].PickingListId" class="form-control"   value="' + PickingId + '">';
    html += '<input type="text" disabled id="Lst_items[' + index + '].FolioNomenclature" name="Lst_items[' + index + '].FolioNomenclature" class="form-control"   value="' + Folio + '">';
    html += '</td>';
    html += '<td colspan="7"></td>';
    html += '<td  >';
    html += '<textarea   type="text" id="Lst_items[' + index + '].Observation" name="Lst_items[' + index + '].Observation" class="form-control">' + Observacion + '</textarea>';
    html += '</td>';
    html += ' <td >';
    html += '<div class="RadioCheckboxStyle">';
    html += '<div class="radio">';
    html += '<input type="radio" name="Lst_items[' + index + '].Invoiced" id = "YesInvoiced[' + index + ']" value="True"  class="rdioInvoiced" data-rdioInvoiceTrue=""/>';
    html += '<label for="YesInvoiced[' + index + ']">' + labels.Yes+'</label>';
    html += '<input type="radio" name="Lst_items[' + index + '].Invoiced" id = "NoInvoiced[' + index + ']" value="False" checked="checked" class="rdioInvoiced" data-rdioInvoiceFalse=""/>';
    html += '<label for="NoInvoiced[' + index + ']">' + labels.No +'</label>';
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
) {
    var html = '<tr class="tooggle[' + PickingListId + ']">';
    html += '<td colspan="2"></td>';
    html += '<td>';
    html += '<input type="hidden" id="Lst_items[' + index + '].Id" name="Lst_items[' + index + '].Lst_item_items[' + index2 + '].Id" class="form-control numeric"    value="' + PickingItemId + '">';
    html += '<input type="text" disabled id="Lst_items[' + index + '].Lst_item_items[' + index2 + '].Article" name="Lst_items[' + index + '].Lst_item_items[' + index2 + '].Article" class="form-control "   value="' + Article + '">';
    html += '</td>';
    html += '<td>';
    html += '<input type="text" disabled  id="Lst_items[' + index + '].Lst_item_items[' + index2 + '].Code_SAT" name="Lst_items[' + index + '].Lst_item_items[' + index2 + '].Code_SAT" class="form-control"   value="' + Code_SAT + '">';
    html += '</td>';
    html += '<td>';
    html += '<input type="text" disabled id="Lst_items[' + index + '].Lst_item_items[' + index2 + '].UnitOfMeasure" name="Lst_items[' + index + '].Lst_item_items[' + index2 + '].UnitOfMeasure" class="form-control "   value="' + UnitOfMeasure + '">';
    html += '</td>';
    html += '<td>';
    html += '<input type="number" disabled  id="Lst_items[' + index + '].Lst_item_items[' + index2 + '].UnitPrice" name="Lst_items[' + index + '].Lst_item_items[' + index2 + '].UnitPrice" class="form-control text-right numeric"   value="' + UnitPrice + '">';
    html += '</td>';
    html += '<td>';
    html += '<input type="number" disabled id="Lst_items[' + index + '].Lst_item_items[' + index2 + '].QuantityToBeSupplied" name="Lst_items[' + index + '].Lst_item_items[' + index2 + '].QuantityToBeSupplied" class="form-control text-right numeric"   value="' + QuantityToBeSupplied + '">';
    html += '</td>';
    html += '<td>';
    html += '<input type="number" disabled id="Lst_items[' + index + '].Lst_item_items[' + index2 + '].Impuesto" name="Lst_items[' + index + '].Lst_item_items[' + index2 + '].Impuesto" class="form-control text-right numeric"  data-Tax=""  value="' + Tax + '">';
    html += '</td>';
    html += '<td>';
    html += '<input type="number" disabled id="Lst_items[' + index + '].Lst_item_items[' + index2 + '].Importe" name="Lst_items[' + index + '].Lst_item_items[' + index2 + '].Importe" class="form-control text-right numeric" data-Amount=""  value="' + Importe + '">';
    html += '</td>';
    html += '</tr>';

    return html;
}


function toggle() {
    var obj = $(this);
    if (obj.hasClass("fa-plus-square")) {
        obj.hide();
        obj.next().show();
        obj.parent().parent().next().show();
    } else {
        obj.hide();
        obj.prev().show();
        var x1 = obj.parent().parent();
        var x2 = obj.parent().parent().next();
        var x4 = x2[0].className;
        $('.' + x4).hide();

        //obj.parent().parent().next('tr.' + x4).toggle(); 
        //$('.' + x4).hide();
        //$('.tooggle[1003]').hide();
        //$(x4).next("tr." + x4).
        //obj.parent().parent().next().hide();
    }
}


function SubtotalInvoice() {
    if (dataValues.Action != "Detail") {
        var rows = $('#dtInvoice tbody tr');
        var subTotal = 0, subTotalTax = 0, Total = 0;
        var invoiced = false;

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
                        subTotalTax += parseFloat(tax);

                    if ($.isNumeric(amount))
                        subTotal += parseFloat(amount);
                }
            }







        });

        $('#tfootSubTotal').text(subTotal.toFixed(2));
        $('#tfootSubTotalTax').text(subTotalTax.toFixed(2));
        $('#tfootTotal').text((subTotal + subTotalTax).toFixed(2));
    }
}


function searchInvoices() {
    var CustomerId = $('#CustomerId').val();
    var CurrencyId = $('#Cat_CurrencyId').val();

    if (CustomerId != "" && CustomerId != null
        && CustomerId != "null" && labels.Action != "Detail"
        &&  CurrencyId != null && CurrencyId != "") {
        getInvoices();
        $('#ModalInvoices').appendTo('body').modal('show');
    } else
        alertModal(labels.Error, labels.Required + " ( " + labels.CompayId + ", " + labels.Customer + ", " + labels.Currency + ")", 'fa fa-times-circle');

}

function getInvoices() {

    var CustomerId = $('#CustomerId').val();
    var CurrencyId = $('#Cat_CurrencyId').val();
    var DateStart = $('#DateStart').val();
    var DateEnd = $('#DateEnd').val();


    
        showLoading(labels.Processing);

        var request = $.ajax({
            url: urls.GetInvoices
            , method: 'POST'
            , data: {
                CustomerId: CustomerId,
                CurrencyId: CurrencyId,
                DateStart: DateStart,
                DateEnd: DateEnd
            }
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                alertModal(labels.Error, labels.AnUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }


            $('#ModaltblInvoices').bootstrapTable('load', JSON.parse(JSON.stringify(data)));

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.Error, labels.FailConnectServer, 'fa fa-times-circle');
        });

    

}

function AddInvoice() {
    dtModalInvoices = $("#ModaltblInvoices").bootstrapTable();
    var length = $table.bootstrapTable('getData').length;
    var index = length + 1;

    dtModalInvoices.on('click-row.bs.table', function (e, row, $element) {
        if (length === 0) {
            if (row.InvoiceId != null && row.InvoiceId != "") {
                getInvoiceItems(row.InvoiceId);
            }
        }
        $("#ModalInvoices").modal("hide");


    });
}

function getInvoiceItems(invoiceId) {
    var tbody = $('#dtInvoice tbody');
    tbody.html('');

    if (invoiceId != "") {
        $('#InvoiceId').val(invoiceId);

        showLoading(labels.Processing);

        var request = $.ajax({
            url: urls.GetInvoiceItems
            , method: 'POST'
            , data: {
                InvoiceId: invoiceId
            }
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                alertModal(labels.Error, labels.AnUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }

            
            console.log(data);
            tbody.html(data);

            Total();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.Error, labels.FailConnectServer, 'fa fa-times-circle');
        });

    }
}

function Total() {

    var rows = $('#dtInvoice tbody tr');
    var subTotal = 0, subTotalTax = 0, Total = 0;
   
    $.each(rows, function (index, value) {

        var tax = $(value).find('input[data-Tax]').val();
        var amount = $(value).find('input[data-Importe]').val();

        if ($.isNumeric(tax))
            subTotalTax += parseFloat(tax);

        if ($.isNumeric(amount))
            subTotal += parseFloat(amount);
    });

    $('#tfootSubTotal').text(subTotal.toFixed(2));
    $('#tfootSubTotalTax').text(subTotalTax.toFixed(2));
    $('#tfootTotal').text((subTotal + subTotalTax).toFixed(2));

}