'use stric';
$(start);
var arrLots = [];
function start() {
    switch (ids.action) {
        case "NewPinckingListV2":
            $('.infoReadOnly :input').prop('disabled', true);
            //$('.QuantityPinkingListTbl').prop('disabled', false);
            $('#CustomerShipToId').prop('disabled', true);
            $('#PiL_Observations').prop('disabled', false);
            $('.ObservationPickingListItem').prop('disabled', false);
            $('.btnOpen').prop('disabled', false);
            $('.btndatePick').prop('disabled', false);
            $('.Dpickingdate').prop('disabled', false);
            $('.cPorte :input').prop('disabled', false);
            erroForInventory();
            break;
        case "NewPinckingListAuto":
            $('.infoReadOnly :input').prop('disabled', true);
            //$('.QuantityPinkingListTbl').prop('disabled', false);
            $('#CustomerShipToId').prop('disabled', true);
            $('#PiL_Observations').prop('disabled', false);
            $('.ObservationPickingListItem').prop('disabled', false);
            $('.btnOpen').prop('disabled', false);
            $('.btndatePick').prop('disabled', false);
            $('.Dpickingdate').prop('disabled', false);
            $('.cPorte :input').prop('disabled', false);
            erroForInventory();
            break;
        case "SupplyPickingListV2":
            $('.infoReadOnly :input').prop('disabled', true);
            $('.ObservationAarehouse').prop('disabled', false);
            $('#ObservationWarehouse').prop('disabled', false);
            $('.QuantityToBeSupplied').prop('disabled', false);
            $('.rStatus').prop('disabled', false);
            erroForInventory();

            break;
        case "Detail":
            $('.infoReadOnly :input').prop('disabled', true);
            $('#btnSave').prop('disabled', true);
            $('#btnSave').hide();
            $('.QuantityToBeSupplied').prop('disabled', false);
            //$('#tfootTotalText').attr('colspan', '4');
            $('.QuantitySupplied').prop('disabled', true);
            $('#ObservationsModal').prop('disabled', true)
            $('#OKLot').prop('disabled', true)
            $('#OKLot').hide();
            break;
        case "CancelPickingReject":
        case "CancelPickingList":
            $('.infoReadOnly :input').prop('disabled', true);
            $('.QuantityToBeSupplied').prop('disabled', false);
            //$('#tfootTotalText').attr('colspan', '4');
            $('.QuantitySupplied').prop('disabled', true);
            $('#ObservationsModal').prop('disabled', true)
            $('#OKLot').prop('disabled', true)
            $('#OKLot').hide();
            $('#DVCancelPickingList :input').prop('disabled', false);
            erroForInventory();
            break;
        case "EditPickingList":
            $('.infoReadOnly :input').prop('disabled', true);
            //$('.QuantityPinkingListTbl').prop('disabled', false);
            $('#CustomerShipToId').prop('disabled', true);
            $('#PiL_Observations').prop('disabled', false);
            $('.ObservationPickingListItem').prop('disabled', false);
            $('.btnOpen').prop('disabled', false);
            $('.btndatePick').prop('disabled', false);
            $('.Dpickingdate').prop('disabled', false);
            $('.ObservationWarehouse').prop('disabled', true);
            erroForInventory();
            break;
    }



    getIncotermSHipto();
    getDefaulValuesForCustomer();
    $('#btnSave').click(save);
    $('.QuantityPinkingListTbl').change(ChangeQuantityPickingList);
    ChangeQuantityPickingList();
    $('.Supplied').click(Supplied);
    $('.QuantitySupplied').change(QuantitySuppliedLot);

    $('#OKLot').click(SaveLotsTbArticles);
    $('#Close').click(closeModalSuppied);
    //$('.WithCartaPorte').change(changeWitcartaPorte);
    //changeWitcartaPorte();
}

function erroForInventory() {
    if (DataValues.WarehoueDoingInventory == "True") {
        $('.infoReadOnly :input').prop('disabled', true);
        $('#btnSave').prop('disabled', true);
        $('#btnSave').hide();
        $('.QuantityToBeSupplied').prop('disabled', false);
        // $('#tfootTotalText').attr('colspan', '1');
        $('.QuantitySupplied').prop('disabled', true);
        $('#ObservationsModal').prop('disabled', true)
        $('#OKLot').prop('disabled', true)
        $('#OKLot').hide();
        $('.Supplied ').prop('disabled', true);
        alertModal(labels.error, labels.WarehouseInventory, 'fa fa-times-circle');
    }
}

function getIncotermSHipto() {

    var Incoterm = $('#IncotermId').val();
    if (Incoterm != null && Incoterm != '') {
        showLoading(labels.processing);
        var request = $.ajax({
            url: urls.GetIncotermSHipto
            , method: 'POST'
            , data: { IdIncoterm: Incoterm }
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                // alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }
            if (!data) {
                $("#DivCustomerShipToId").css("display", "none");
                $("#CustomerShipToId").prop('disabled', true);
                $("#DivCustomerShip").css("display", "block");
            } else {
                $("#DivCustomerShipToId").css("display", "block");
                if (ids.action === "Create")
                    $("#CustomerShipToId").prop('disabled', false);
                $("#DivCustomerShip").css("display", "none");
            }
            hideLoading();

        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            //alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}

function getDefaulValuesForCustomer() {

    var CustomerId = $('#CustomerId').val();
    var WarehouseId = $('#WHS_WarehouseId').val();


    if (CustomerId !== '' && CustomerId !== null && WarehouseId !== "" && WarehouseId !== null) {
        showLoading(labels.processing);
        $('#CustomerShipToId').html('');

        var request = $.ajax({
            url: urls.GetDefaulValuesForCustomer
            , method: 'POST'
            , data:
            {
                CustomerId: CustomerId,
                WarehouseId: WarehouseId
            }
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                Alert(labels.anUnexpectedError, "error");
                hideLoading();
                return;
            }


            $('#PaymentTermId').val(data.CreditDays).change();
            $('#CurrencyId').val(data.Currency).change();
            $('#IncotermId').val(data.Incoterm).change();

            $('#CustomerShipToId').append($('<option>', { value: '', text: labels.select + '...' }));
            $.each(data.ShipTo, function (i, item) {
                $('#CustomerShipToId').append($('<option>', {
                    value: item.Id
                    , text: item.Name
                }));
            });
            if (ids.customerShipTo != "" && ids.customerShipTo != null)
                $('#CustomerShipToId').val(ids.customerShipTo).change();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            Alert(labels.failConnectServer, "error");
        });

    }
}

function save() {
    if (ids.action === "CancelPickingList" || ids.action == "CancelPickingReject") {

        var status = $('input[name="CancelPickingList"]:checked').val();
        var CommentsAuthorization = $('#ObservationsCancel').val();
        if (status === "") {
            alertModal(labels.error, labels.Required, 'fa fa-times-circle');
            return;
        }

        if (status === "True") {
            if (CommentsAuthorization === "") {
                alertModal(labels.error, labels.ErrorCancel, 'fa fa-times-circle');
                return;
            }
        }
    }

    showLoading(labels.processing);
    $('.infoReadOnly :input').prop('disabled', false);
    $("#btnSave").hide();
    $('#FormPickingList').submit();
}

function ChangeQuantityPickingList() {

    var row = $(this).parent().parent();

    $.each(row, function (i, val) {
        var Amount = $(val).find('input[data-QuantityPinkingList]').val();
        var Todeliver = $(val).find('input[data-ToDeliver]').val();
        var AvailableInStore = $(val).find('input[data_ArticleAvailableInStore]').val();

        if (parseFloat(Amount) < 0)
            Alert(labels.TheAmountMustBeGreaterThan + " 0", "error");

        if (parseFloat(Todeliver) < parseFloat(Amount)) {
            Alert(labels.ExceedTheAmountToBeDelivered, "error");
            $(val).find('input[data-QuantityPinkingList]').val(Todeliver)
        }
        if (parseFloat(Amount) < parseFloat(AvailableInStore)) {
            Alert(labels.ExceedTheAmountToBeDelivered, "error");
            $(val).find('input[data-QuantityPinkingList]').val(AvailableInStore)
        }

    });
}

function Supplied() {

    var row = $(this).parent().parent().parent().parent();

    var ArticleId = $(row).find('input[data-ArticleId]').val();
    var WHS_WarehouseId = $('#WHS_WarehouseId').val();
    var PickingListItemId = $(row).find('input[data-PickingListId]').val();
    var data_QuantityPinkingList = $(row).find('input[data-ToDeliver]').val();
    var Article = $(row).find('input[data-Article]').val();
    var UM = $(row).find('input[data-UM]').val();
    var Lot = $(row).find('input[data-JsonLots]').val();
    var ObservationAarehouse = $(row).find('textarea[data-observationspickinglstnew]').val();
    var date = $(row).find('input[data-pickingdate]').val();

    $('#ObservationsModal').val(ObservationAarehouse);
    $('#PickingListItemId').val(PickingListItemId);
    $('#PickingDate').val(date);

    if (ids.action === "Detail")
        $('#ModalTittle').text(Article + " (" + UM + ")");
    else
        $('#ModalTittle').text(Article);

    $('#AmountDeliverTxt').text(labels.AmountRequested + ": " + parseFloat(data_QuantityPinkingList).toFixed(2) + " " + UM);
    $('#AmountDeliver').val(parseFloat(data_QuantityPinkingList));


    if (ArticleId == null || ArticleId == "" || WHS_WarehouseId == null || WHS_WarehouseId == "" && PickingListItemId == "" || PickingListItemId == null) {
        Alert(labels.anUnexpectedError, "error");
        return;
    }


    if (Lot == "" || Lot == null || ids.action == 'NewPinckingListAuto' || ids.action == 'EditPickingList') {

        showLoading(labels.processing);
        var request = $.ajax({
            url: urls.GetLotSForArticle
            , method: 'POST'
            , data: {
                WarehouseId: WHS_WarehouseId,
                ArticleId: ArticleId
            }
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {
                Alert(labels.anUnexpectedError, "error");
                hideLoading();
                return;
            }

            var Tbody = $('#ModalTblLots tbody');
            Tbody.html('');
            var lotj = [];

            $.each(data, function (index, value) { 
                $.each(JSON.parse(Lot), function (index2, value2) {
                    if (value.LotId == value2.LotId) {
                        Tbody.append(htmlAddSupplyTable(value.LotId, value.Lot, value.Quantity, value2.QuantitySupplied, value.LotItemFolio, value.OrderSale, value.PurchaseOrder, value.ThisProductHasSeries, value.Serie, '', value.Ubication, value.ExpirationDate, value.Warehouse));
                    }
                    lotj.push(parseInt(value2.LotId));
                }); 
                if ($.inArray(value.LotId, lotj) < 0) {
                    Tbody.append(htmlAddSupplyTable(value.LotId, value.Lot, value.Quantity, 0, value.LotItemFolio, value.OrderSale, value.PurchaseOrder, value.ThisProductHasSeries, value.Serie, '', value.Ubication, value.ExpirationDate, value.Warehouse));
                }
            });

            $('.QuantitySupplied').change(QuantitySuppliedLot);
            $('.QuantitySupplied').change();
            $("#modalArticleLot").appendTo("body").modal("show");
            hideLoading();

        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            Alert(labels.failConnectServer, "error");
        });
    } else {

        var Tbody = $('#ModalTblLots tbody');
        Tbody.html('');



        $.each(JSON.parse(Lot), function (index, value) {
            Tbody.append(htmlAddSupplyTable(value.LotId, value.Lot, value.Existence, value.QuantitySupplied, value.LotItemFolio, value.OrderSale, value.PurchaseOrder, value.ThisProductHasSeries, value.Serie, (value.IsItChecked == null || value.IsItChecked == undefined || value.IsItChecked == "" ? false : value.IsItChecked), value.Ubication, value.ExpirationDate, value.Warehouse));
        });

        $('.QuantitySupplied').change(QuantitySuppliedLot);

        TotalTableLots();


        $("#modalArticleLot").appendTo("body").modal("show");
    }
}

function htmlAddSupplyTable(Id, Lote, Existence, QuantitySupplied, LotItemFolio, OrderSale, PurchaseOrder, ThisProductHasSeries, Serie, isitchecked, Ubication, ExpirationDate, Warehouse) {
    if (OrderSale == null || OrderSale == undefined)
        OrderSale = "";
    PurchaseOrder = PurchaseOrder == null || PurchaseOrder == undefined ? "" : PurchaseOrder;

    var html = '<tr>';

    html += '<td hidden>';
    html += '<input disabled   type="number" id="Id" name="Id" class="form-control numeric text-right " data-IdLot=""   value="' + Id + '">';
    html += '<input disabled   type="text" id="ThisProductHasSeries" name="ThisProductHasSeries" class="form-control   " data-ThisProductHasSeries=""   value="' + ThisProductHasSeries + '">';
    html += '</td> ';
    html += '<td>';
    html += '<input disabled  type="hidden" id="Warehouse" name="Warehouse" class="form-control input-sm text-right " data-Warehouse=""  value="' + Warehouse + '">';
    html += '<span>' + Warehouse + '</span>'
    html += '</td> ';
    html += '<td>';
    html += '<input disabled  type="hidden" id="Ubication" name="Ubication" class="form-control input-sm text-right " data-Ubication=""  value="' + Ubication + '">';
    html += '<span>' + Ubication + '</span>'
    html += '</td> ';
    html += '<td>';
    html += '<input disabled  type="hidden" id="Lote" name="Lote" class="form-control input-sm text-right " data-Lot=""  value="' + Lote + '">';
    html += '<span>' + Lote + '</span>'
    html += '</td> ';
    html += '<td>';
    html += '<input disabled  type="hidden" id="LotItemFolio" name="LotItemFolio" class="form-control input-sm text-right" data-LotItemFolio=""  value="' + LotItemFolio + '">';
    html += '<span>' + LotItemFolio + '</span>'
    html += '</td> ';
    html += '<td>';
    html += '<input disabled  type="hidden" id="Serie" name="Serie" class="form-control input-sm text-right" data-Serie=""  value="' + Serie + '">';
    html += '<span>' + Serie + '</span>'
    html += '</td> ';
    html += '<td>';
    html += '<input disabled  type="hidden" id="OrderSale" name="OrderSale" class="form-control " data-OrderSale=""  value="' + OrderSale + '">';
    html += '<span>' + OrderSale + '</span>'
    html += '</td> ';
    html += '<td>';
    html += '<input disabled  type="hidden" id="PurchaseOrder" name="PurchaseOrder" class="form-control " data-PurchaseOrder=""  value="' + PurchaseOrder + '">';
    html += '<span>' + PurchaseOrder + '</span>'
    html += '</td> ';
    html += '<td>';
    html += '<input disabled  type="hidden" id="ExpirationDate" name="ExpirationDate" class="form-control " data-ExpirationDate=""  value="' + ExpirationDate + '">';
    html += '<span>' + ExpirationDate + '</span>'
    html += '</td> ';

    if (ids.action === "NewPinckingListV2" || ids.action === "NewPinckingListAuto" || ids.action === "EditPickingList") {
        html += '<td>';
        html += '<input  disabled type="hidden" id="Existence" name="Existence" class="form-control numeric text-right"  data-Existence=""  value="' + Existence + '">';
        html += '<span>' + Existence + '</span>'
        html += '</td> ';
        html += '<td>';
        if (ThisProductHasSeries === 'true' || ThisProductHasSeries === 'True' || ThisProductHasSeries === true) {
            if (isitchecked === true || isitchecked === 'true' || isitchecked === 'True') {
                html += '<input   type="checkbox" id="QuantitySupplied" name="QuantitySupplied" class="form-check-input QuantitySupplied"  data-QuantitySupplied="" checked  value="1">';
            } else {
                html += '<input   type="checkbox" id="QuantitySupplied" name="QuantitySupplied" class="form-check-input QuantitySupplied"  data-QuantitySupplied=""   value="1">';
            }

        } else {


            html += '<input   type="number" id="QuantitySupplied" name="QuantitySupplied" class="form-control numeric text-right QuantitySupplied"  data-QuantitySupplied=""  value="' + QuantitySupplied + '">';

        }
        html += '</td> ';
    } else {
        html += '<td>';
        html += '<input disabled  type="number" id="QuantitySupplied" name="QuantitySupplied" class="form-control numeric text-right QuantitySupplied"  data-QuantitySupplied=""  value="' + QuantitySupplied + '">';
        html += '</td> ';
    }

    html += '</tr> ';

    return html;
}

function QuantitySuppliedLot() {
    var row = $(this).parent().parent();

    var Ex = $(row).find('input[data-Existence]').val();
    var QS = $(row).find('input[data-QuantitySupplied]').val();



    var Existence = parseFloat(Ex);
    var QuantitySupplied = parseFloat(QS);

    if (QuantitySupplied < 0) {
        Alert("valor no admintido", "error");
        $(row).find('input[data-QuantitySupplied]').val(0);
    }

    if (Existence < QuantitySupplied) {
        Alert(labels.ExceedTheExistenceInTheLot, "error");
        $(row).find('input[data-QuantitySupplied]').val(Existence);
    }

    TotalTableLots();
}

function TotalTableLots() {
    var tr = $('#ModalTblLots tbody tr');
    var total = 0;
    var AmountDeliver = $('#AmountDeliver').val();
    $.each(tr, function (i, val) {

        if ($(val).find('input[data-QuantitySupplied]').is('input[type="checkbox"]')) {
            if ($(val).find('input[data-QuantitySupplied]').is(':checked')) {
                if ($.isNumeric($(val).find('input[data-QuantitySupplied]').val()))
                    total += parseFloat($(val).find('input[data-QuantitySupplied]').val());
            }

        } else {
            if ($.isNumeric($(val).find('input[data-QuantitySupplied]').val()))
                total += parseFloat($(val).find('input[data-QuantitySupplied]').val());
        }



    });

    if (total > parseFloat(AmountDeliver))
        Alert(labels.ExceedsTheAmountRequested, "error");

    $("#tfootTotalLotes").text(total.toFixed(4));


}

function SaveLotsTbArticles() {

    var total = $('#tfootTotalLotes').text();
    var AmountDeliver = $('#AmountDeliver').val();

    if (parseFloat(total) < 0) {
        Alert(labels.YouMustAddAtLeastOneBatch, "error");
        return;
    }

    if (parseFloat(total) > parseFloat(AmountDeliver)) {
        Alert(labels.ExceedsTheAmountRequested, "error");
        return;
    }


    $("#modalArticleLot").appendTo("body").modal("hide");
    var tr = $('#ModalTblLots tbody tr').sort(function (a, b) {
        return Date.parse($(a).find('input[data-ExpirationDate]').text()) > Date.parse($(b).find('input[data-ExpirationDate]').text()) ? 1 : -1;
    });

    $.each(tr, function (index, value) { 
        item = {} 
        item["LotId"] = $(value).find('input[data-IdLot]').val();
        item["Lot"] = $(value).find('input[data-Lot]').val();
        item["Existence"] = $(value).find('input[data-Existence]').val();
        item["QuantitySupplied"] = $(value).find('input[data-QuantitySupplied]').val();
        item["LotItemFolio"] = $(value).find('input[data-LotItemFolio]').val();
        item["OrderSale"] = $(value).find('input[data-OrderSale]').val();
        item["PurchaseOrder"] = $(value).find('input[data-PurchaseOrder]').val();

        item["Serie"] = $(value).find('input[data-serie]').val();
        item["ThisProductHasSeries"] = $(value).find('input[data-thisproducthasseries]').val();

        var isitserie = $(value).find('input[data-thisproducthasseries]').val();
        if (isitserie === 'true' || isitserie === 'True' || isitserie === true) {
            if ($(value).find('input[data-QuantitySupplied]').is(':checked'))
                item["IsItChecked"] = true;
            else
                item["IsItChecked"] = false;
        } else {
            item["IsItChecked"] = false;
            item["ThisProductHasSeries"] = false;
        }


        arrLots.push(item);
    });

    var id = $('#PickingListItemId').val();
    var rows = $('#dtCustomerRequest tbody tr');


    $.each(rows, function (i, val) {
        var id2 = $(val).find('input[data-PickingListId]').val()
        if (id == id2) {
            $('.LotePick' + id2).remove();
            $.each(tr, function (index, value) {
              var html =  htmlAddLoteTable($(value).find('input[data-IdLot]').val(),
                    $(value).find('input[data-Lot]').val(),
                    $(value).find('input[data-QuantitySupplied]').val(),
                    $(value).find('input[data-OrderSale]').val(),
                    $(value).find('input[data-PurchaseOrder]').val(),
                    $(value).find('input[data-Ubication]').val(),
                    $(value).find('input[data-ExpirationDate]').val(),
                    $(value).find('input[data-serie]').val(),
                    id,
                    $(value).find('input[data-Warehouse]').val()
                );
                if (parseFloat( $(value).find('input[data-QuantitySupplied]').val()) !== 0) {
                    $(html).insertAfter('.HLotePick' + id2);
                }
            });

            $(val).find('input[data-JsonLots]').val(JSON.stringify(arrLots));
            $(val).find('input[data-quantitypinkinglist]').val($('#tfootTotalLotes').text());
            $(val).find('textarea[data-ObservationsPickingLstNew]').val($('#ObservationsModal').val());
            $(val).find('input[data-PickingDate]').val($('#PickingDate').val());  
            arrLots = [];
            return;
        }
    });

    closeModalSuppied();
}

function closeModalSuppied() {
    $('#tfootTotalLotes').text(0);
    $('#ObservationsModal').text('');

} 


function htmlAddLoteTable(Id, Lote, QuantitySupplied, OrderSale, PurchaseOrder, Ubication, ExpirationDate, Serie, idLote, Warehouse) {
    if (OrderSale == null || OrderSale == undefined)
        OrderSale = "";
    PurchaseOrder = PurchaseOrder == null || PurchaseOrder == undefined ? "" : PurchaseOrder;

    var html = '<tr class="LotePick' + idLote +'">';
    html += '<td> ' + Warehouse + '</td>';
    html += '<td> ' + Ubication + ' </td>';
    html += '<td> ' + Lote + ' </td>';
    html += '<td> ' + Id + '  </td>';
    html += '<td> ' + Serie + '   </td>';
    html += '<td>' + OrderSale + '  </td>';
    html += '<td> ' + PurchaseOrder + ' </td>';
    html += '<td>' + QuantitySupplied +'  </td>';
    html += '<td>' + ExpirationDate +'  </td>';
    html += '<td> </td>';
    html += '</tr> ';

    return html;
}
