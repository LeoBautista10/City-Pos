'use stric';
$(start);
var arrLots = [];
let SurplusesPercentage = 0;
let ManageCases = false;

function start() {

    ManageCases = (DataValues.ManageCases === 'True' || DataValues.ManageCases === 'true');
    switch (ids.action) {
        case "NewPinckingListV2":
            $('.infoReadOnly :input').prop('disabled', true);
            $('#CustomerShipToId').prop('disabled', true);
            $('#PiL_Observations').prop('disabled', false);
            $('.ObservationPickingListItem').prop('disabled', false);
            $('.btnOpen').prop('disabled', false);
            $('.btndatePick').prop('disabled', false);
            $('.Dpickingdate').prop('disabled', false);
            $('.cPorte :input').prop('disabled', false);

            $('#Cat_TransitId').prop('disabled', false);
            erroForInventory();
            //$('.NoSeries').prop('disabled', false);

            $('.NoSeries').change(noSeriesChange);


            
            if ($.isNumeric(DataValues.SurplusesPercentage))
                SurplusesPercentage = (parseFloat(DataValues.SurplusesPercentage) / 100);
            
                

            break;
        case "NewPinckingListAuto":
            $('.infoReadOnly :input').prop('disabled', true);
            $('#dtCustomerRequest :input').prop('disabled', true);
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
            $('#dtCustomerRequest :input').prop('disabled', true);
            $('.ObservationAarehouse').prop('disabled', false);
            $('#ObservationWarehouse').prop('disabled', false);
            $('.QuantityToBeSupplied').prop('disabled', false);
            $('.rStatus').prop('disabled', false);
            erroForInventory();
            
            break;
        case "Detail":
            $('.infoReadOnly :input').prop('disabled', true);
            $('#dtCustomerRequest :input').prop('disabled', true);
            $('#btnSave').prop('disabled', true);
            $('#btnSave').hide();
            $('.QuantityToBeSupplied').prop('disabled', false);
            //$('#tfootTotalText').attr('colspan', '4');
            $('.QuantitySupplied').prop('disabled', true);
            $('#ObservationsModal').prop('disabled', true)
            $('#OKLot').prop('disabled', true)
            $('#OKLot').hide();
         
            break;
        case  "CancelPickingReject":
        case "CancelPickingList":
            $('.infoReadOnly :input').prop('disabled', true);
            $('#dtCustomerRequest :input').prop('disabled', true);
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
            $('#dtCustomerRequest :input').prop('disabled', true);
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
    $('#btnSearchSerieSelect').click(SearchSerieSelect);
    $('#btnCleanSerieSelect').click(CleanSerieSelect);
    $('#btnSerieSelectAll').click(SerieSelectAll);
    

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
    $('#dtCustomerRequest :input').prop('disabled', false);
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

    $("#Prefix").val("");
    $("#StartNum").val("");
    $("#EndNum").val("");
    $("#TotalCases").val("");

    let row = $(this).parent().parent().parent().parent();

    let ArticleId = $(row).find('input[data-ArticleId]').val();
    let WHS_WarehouseId = $('#WHS_WarehouseId').val();
    let PickingListItemId = $(row).find('input[data-PickingListId]').val();
    let data_QuantityPinkingList = $(row).find('input[data-ToDeliver]').val();
    let Article = $(row).find('input[data-Article]').val();
    let UM = $(row).find('input[data-UM]').val();
    let Lot = $(row).find('input[data-JsonLots]').val();
    let ObservationAarehouse = $(row).find('textarea[data-observationspickinglstnew]').val();
    let date = $(row).find('input[data-pickingdate]').val();
    let UnitOfMeasureId = $(row).find('input.UnitOfMeasureId').val();
    let totalCases = $(row).find('input.Cases').val();
    $("#TotalCases").val(totalCases);
    $('#HiddenUnitOfMeasureId').val(UnitOfMeasureId);

    //var AMountlot = $(this).parent().parent().find('input[data-QuantityPinkingList]').val();
    $('#ObservationsModal').val(ObservationAarehouse);
    $('#PickingListItemId').val(PickingListItemId);
    $('#PickingDate').val(date);

    if (ids.action === "Detail")
        $('#ModalTittle').text(Article + " (" + UM + ")");
    else
        $('#ModalTittle').text(Article);

    $('#AmountDeliverTxt').text(labels.AmountRequested + ": " + parseFloat(data_QuantityPinkingList).toFixed(2) + " " + UM);
    $('#AmountDeliver').val(parseFloat( data_QuantityPinkingList));


    if (ArticleId == null || ArticleId == "" || WHS_WarehouseId == null || WHS_WarehouseId == "" && PickingListItemId == "" || PickingListItemId == null) {
            Alert(labels.anUnexpectedError, "error");
            return;
    }


    if (Lot == "" || Lot == null ) {

        showLoading(labels.processing);
        var request = $.ajax({
            url: urls.GetLotSForArticle
            , method: 'POST'
            , data: {
                WarehouseId: WHS_WarehouseId,
                ArticleId: ArticleId,
                UM_ToShowId: UnitOfMeasureId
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
            $.each(data, function (index, value) {
             

                Tbody.append(htmlAddSupplyTable(value.LotId, value.Lot, value.Quantity, 0, value.LotItemFolio, value.OrderSale, value.PurchaseOrder, value.ThisProductHasSeries, value.Serie, '', value.Ubication, value.ExpirationDate, value.CaseAvgWeight, value.Cases, value.UnitOfMeasureId));
            });

            $('.QuantitySupplied').change(QuantitySuppliedLot);

            $("#modalArticleLot").appendTo("body").modal("show");
            hideLoading();

        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            Alert(labels.failConnectServer, "error");
        });
    } else {

        var Tbody = $('#ModalTblLots>tbody');
        Tbody.html('');

     

        $.each(JSON.parse(Lot), function (index, value) {
            Tbody.append(htmlAddSupplyTable(value.LotId, value.Lot, value.Existence, value.QuantitySupplied, value.LotItemFolio, value.OrderSale, value.PurchaseOrder, value.ThisProductHasSeries, value.Serie, (value.IsItChecked == null || value.IsItChecked == undefined || value.IsItChecked == "" ? false : value.IsItChecked), value.Ubication, value.ExpirationDate, value.CaseAvgWeight, value.Cases));
        });

        $('.QuantitySupplied').change(QuantitySuppliedLot);

        TotalTableLots();
        

        $("#modalArticleLot").appendTo("body").modal("show");
    }
}

function htmlAddSupplyTable(Id, Lote, Existence, QuantitySupplied, LotItemFolio, OrderSale, PurchaseOrder, ThisProductHasSeries, Serie, isitchecked, Ubication, ExpirationDate, CaseAvgWeight = 0, Cases = 0, UOMId = 0) {
    if (OrderSale == null || OrderSale == undefined)
        OrderSale = "";
    PurchaseOrder = PurchaseOrder == null || PurchaseOrder == undefined ? "" : PurchaseOrder;

    var html = '<tr>';

    html += '<td hidden>';
    if (ManageCases) {
        html += '<input   type="hidden" id="CaseAvgWeight" name="CaseAvgWeight" class="form-control input-sm text-right CaseAvgWeight" data-CaseAvgWeight=""  value="' + CaseAvgWeight + '">';
        html += '<input   type="hidden" id="Cases" name="Cases" class="form-control input-sm text-right Cases " data-Cases=""  value="' + Cases + '">';
        html += '<input   type="hidden" id="UOMId" name="UOMId" class="form-control input-sm text-right UOMId " data-UOMId=""  value="' + UOMId + '">';
    }
    
    html += '<input disabled   type="number" id="Id" name="Id" class="form-control numeric text-right " data-IdLot=""   value="' + Id + '">';
    html += '<input disabled   type="text" id="ThisProductHasSeries" name="ThisProductHasSeries" class="form-control   " data-ThisProductHasSeries=""   value="' + ThisProductHasSeries + '">';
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
            if (isitchecked === true || isitchecked === 'true' || isitchecked==='True') {
                html += '<input   type="checkbox" id="QuantitySupplied" name="QuantitySupplied" class="form-check-input QuantitySupplied"  data-QuantitySupplied="" checked  value="1">';
            } else {
                html += '<input   type="checkbox" id="QuantitySupplied" name="QuantitySupplied" class="form-check-input QuantitySupplied"  data-QuantitySupplied=""   value="0">';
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

function QuantitySuppliedLot(e) {

    let inputQs = $(this)[0];
    if (inputQs.type == "checkbox") {

        if ($(inputQs).prop('checked'))
            $(inputQs).val(1);
        else
            $(inputQs).val(0);
    }

    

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
    getCasesFromSupplied();
}

function TotalTableLots() {
    let tr = $('#ModalTblLots>tbody>tr');
    let total = 0;
    let AmountToDeliver = parseFloat( $('#AmountDeliver').val());
 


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
    
    if (total > AmountToDeliver) {
        if (SurplusesPercentage > 0) {
            let SurplusQty = AmountToDeliver * SurplusesPercentage;

            if (total > (AmountToDeliver + SurplusQty)) {
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    html: labels.ExceedsTheAmountRequested,
                    timer: 4000,
                });


            }

        } else {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.ExceedsTheAmountRequested,
                timer: 4000,
            });
        }
    }
    
    $("#tfootTotalLotes").text(total.toFixed(4));

   
}

function SaveLotsTbArticles() {

    let total = $('#tfootTotalLotes').text();
    total = parseFloat(total);

    if (total <= 0) {
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.YouMustAddAtLeastOneBatch,
            timer: 6000,
        });

        
      //Alert(labels.YouMustAddAtLeastOneBatch, "error");
        return;
    }

    let AmountToDeliver = parseFloat($('#AmountDeliver').val());
    if (total > AmountToDeliver) {

        if (SurplusesPercentage > 0) {
            let SurplusQty = AmountToDeliver * SurplusesPercentage;

            if (total > (AmountToDeliver + SurplusQty)) {
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    html: labels.ExceedsTheAmountRequested,
                    timer: 6000,
                });

                return;
            }

        } else {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.ExceedsTheAmountRequested,
                timer: 6000,
            });
            return;
        }

        //alertModal(labels.error, labels.ExceedsTheAmountRequested, "fa fa-check-circle");
        //Alert(labels.ExceedsTheAmountRequested, "error");
   
    }


    $("#modalArticleLot").appendTo("body").modal("hide");
    var tr = $('#ModalTblLots tbody tr');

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
        item["Ubication"] = $(value).find('input[data-ubication]').val();
        item["ExpirationDate"] = $(value).find('input[data-expirationdate]').val();

        if (ManageCases) {
            item["CaseAvgWeight"] = $(value).find('input.CaseAvgWeight').val();
            item["Case"] = $(value).find('input.Cases ').val();

        } else {
            item["CaseAvgWeight"] = 0;
            item["Case"] = 0;
        }


        arrLots.push(item);
    });

    var id = $('#PickingListItemId').val();
    var rows = $('#dtCustomerRequest tbody tr');
    

    $.each(rows, function (i, val) {
        var id2 = $(val).find('input[data-PickingListId]').val()
        if (id == id2) {
            var series = arrLots
                .filter(x => x.IsItChecked === true && x.Serie && x.Serie !== "")
                .map(x => x.Serie)
                .join(", ");

            
            $(val).find('textarea[data-noseries], input[data-noseries]').val(series);

            $(val).find('input[data-JsonLots]').val(JSON.stringify(arrLots));
            $(val).find('input[data-quantitypinkinglist]').val($('#tfootTotalLotes').text());
            $(val).find('textarea[data-ObservationsPickingLstNew]').val($('#ObservationsModal').val());
            $(val).find('input[data-PickingDate]').val($('#PickingDate').val());
            $(val).find('input[data-PickingDate]').val($('#PickingDate').val());
            if (ManageCases) {
                let TotalCases = $('#TotalCases').val();
                $(val).find('span.cases').text(TotalCases);
                $(val).find('input.Cases').val(TotalCases);
            }
            arrLots = [];
            return;
        }
    });
    recalcularTotalesPicking();
    closeModalSuppied();
}


function recalcularTotalesPicking() {

    let totalQty = 0;
    let totalCases = 0;


    $('#dtCustomerRequest tbody')
        .find('input[data-quantitypinkinglist]')
        .each(function () {
            let val = parseFloat($(this).val());
            if (!isNaN(val)) {
                totalQty += val;
            }
        });


    $('#dtCustomerRequest tbody')
        .find('input.Cases')
        .each(function () {
            let val = parseInt($(this).val(), 10);
            if (!isNaN(val)) {
                totalCases += val;
            }
        });

    $('#dtCustomerRequest tbody')
        .find('td.tdCases')
        .each(function () {
            let val = parseInt($(this).text().trim(), 10);
            if (!isNaN(val)) {
                totalCases += val;
            }
        });

    $('#tfootTotalQuantity').text(totalQty.toFixed(4));
    $('#tfootTotalCases').text(totalCases);
}


function closeModalSuppied() {
    $('#tfootTotalLotes').text(0);
    $('#ObservationsModal').text('');
    
}

function SearchSerieSelect()
{
    if ($("#StartNum").val() != "" && $("#EndNum").val() != "") {
        var star = parseInt($("#StartNum").val());
        var End = parseInt($("#EndNum").val());
        var Pref = $("#Prefix").val();
        var Serie = [];
        for (var i = star; i <= End; i++) {
            Serie.push((Pref + i));
        }

        var tr = $('#ModalTblLots tbody tr'); 
        $.each(tr, function (i, val) {  
            if (contiene(Serie, $(val).find('input[data-serie]').val())) {
                $(val).find('input[data-quantitysupplied]').prop("checked", true).change();
            }    
        });
         
        $("#Prefix").val("");
        $("#StartNum").val("");
        $("#EndNum").val("");
    }
    else {
        alertModal(labels.error, 'Todos los campos son requeridos', "fa fa-check-circle");
    }
}


function SerieSelectAll() {
    var AmountDeliver = $('#AmountDeliver').val();
    var index = 1;
    var tr = $('#ModalTblLots tbody tr');
    $.each(tr, function (i, val) {
        if (index > AmountDeliver)
            return;
        $(val).find('input[data-quantitysupplied]').prop("checked", true).change();
        index++
    });

}

function CleanSerieSelect() {

    var tr = $('#ModalTblLots tbody tr');
    $.each(tr, function (i, val) {
        $(val).find('input[data-quantitysupplied]').prop("checked", false);
    });
     
    $('.QuantitySupplied').change();
}

function contiene(arr, x) {
    return arr.indexOf(x) >= 0;
}

////CARGA DE EXCEL DE IMEI
function handleFileSeries(event, index) {

    var textAreaId = 'Lst_PickingListItem_' + index + '__NoSeries';

    var textAreaElement = document.getElementById(textAreaId);
    if (!textAreaElement)
        return;

    const file = event.target.files[0];
    const reader = new FileReader();

    reader.onload = function (e) {
        const data = new Uint8Array(e.target.result);
        const workbook = XLSX.read(data, { type: 'array' });

        const firstSheetName = workbook.SheetNames[0];
        const worksheet = workbook.Sheets[firstSheetName];

        const jsonSheet = XLSX.utils.sheet_to_json(worksheet, { header: 1 });
        let imei1List = [];

        for (let i = 1; i < jsonSheet.length; i++) {
            const row = jsonSheet[i];
            const imei1 = row[1];
            if (imei1) {
                imei1List.push(imei1.trim());
            }
         
        }
        let CurrentSeries = $('#' + textAreaId).val();
        CurrentSeries += ',' + (imei1List.join(','));
        $('#' + textAreaId).val(CurrentSeries).trigger('change');
    };

    reader.readAsArrayBuffer(file);

    //$('#' + textAreaId).trigger('change');
}

function openModalConsecutiveSeries(e, index) {

    var textAreaId = 'Lst_PickingListItem_' + index + '__NoSeries';
    var textAreaElement = document.getElementById(textAreaId);
    if (!textAreaElement)
        return;

    Swal.fire({
        title: "Agregar Serie",
        html: `
                <input id="swal-imputSerieStart"  class="swal2-input" maxlength="30" placeholder="Serie inicial" >
                <input id="swal-inputQuantity" class="swal2-input " placeholder="Cantidad">
               `,
        allowOutsideClick: false,
        focusConfirm: false,
        confirmButtonText: labels.Save,
        showCancelButton: true,
        denyButtonText: labels.Cancel,
        
        preConfirm: () => {

            let SerieStart = document.getElementById("swal-imputSerieStart").value;
            let Quantity = document.getElementById("swal-inputQuantity").value;

            if (SerieStart === "") {
                Swal.showValidationMessage(`Favor de ingresar la serie inicial`);
                return;
            }
            if (Quantity === "") {
                Swal.showValidationMessage(`Favor de ingresar la cantidad de series a trabajar`);
                return;
            }
            return [SerieStart, Quantity]; 
        }
    }).then((formValues) => {

        if (formValues.isConfirmed === true) {

            let SerieStart = BigInt(formValues.value[0]);
            let Quantity = BigInt( formValues.value[1]);
            let Series = "";// formValues.value[0];

            for (var i = 0; i < Quantity; i++) {
                Series += (SerieStart + BigInt(i))+",";
            }
            //textAreaElement.value = Series;
            let CurrentSeries = $('#' + textAreaId).val();
            CurrentSeries += ',' + Series;
            $('#' + textAreaId).val(CurrentSeries).trigger('change');
        }
    });

    $('#swal-inputQuantity').addClass('integer');
    integer();
    $('#swal-imputSerieStart').focus();

}

function noSeriesChange(e) {
    let series = $(this).val();
    series= series.replace(/(\r\n|\n|\r)/gm, ",")
    series = series.replace(/ /g, ",");
    series = series.replace(";", ",");
    series = series.replace(",,", ",");

    let SerieByComma = series.split(",");

    let seriesUniques = SerieByComma.filter(function (item, index, array) {
        return array.indexOf(item) === index;
    });
    $(this).val(seriesUniques.join(','));


    let serieQuantity = 0;
    for (let i = 0; i < seriesUniques.length; i++) {
        if (SerieByComma[i] === "")
            continue;
        serieQuantity++;
    }

    let td = $(this).parent().parent();
    td.find('input.QuantityPickingList').val(serieQuantity);
    td.find('span.QuantityPickingListSpan').text(serieQuantity);

}

//cases 

function getCasesFromSupplied() {
    let trs = $('#ModalTblLots>tbody>tr');

    let TotalCases = 0;
    let cases = 0;
    let UOMItemSuply = $('.UnitOfMeasureId').val();
    $.each(trs, function (i, tr) {
        tr = $(tr);
        let QuantitySupplied = $(tr.find('input.QuantitySupplied')).val()
        let CaseAvgWeight = $(tr.find('input.CaseAvgWeight')).val();
        let UOMLot = $(tr.find('input.UOMId')).val();
        if ($.isNumeric(QuantitySupplied) && $.isNumeric(CaseAvgWeight)) {
            QuantitySupplied = parseFloat(QuantitySupplied);
            CaseAvgWeight = parseFloat(CaseAvgWeight);

            if (CaseAvgWeight > 0 && QuantitySupplied > 0) {
                if (UOMItemSuply != UOMLot) {//cajas
                  cases = QuantitySupplied;
                } else {
                  cases = QuantitySupplied / CaseAvgWeight;
                }
                
                TotalCases += cases;
            }
        }
    });
    TotalCases = Math.round(TotalCases);
    $('#TotalCases').val(TotalCases)
}


$(document).ready(function () {
    recalcularTotalesPicking();
});
