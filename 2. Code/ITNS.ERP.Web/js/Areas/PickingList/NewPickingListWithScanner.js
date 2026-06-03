'use stric';
$(start);
var arrLots = [];
function start() {
    $('#btnSave').click(save);
    $('#SA_SaleId').change(getDataSale);
    $('#LotItemFolio').keydown(keydownLotItem);
    $('#btnLotItemFolio').click(cleanLotItemFolio);

    $('#CustomerId').prop('disabled', true);
    $('#CommitmentDate').prop('disabled', true);
}

function save() {


    showLoading(labels.processing);

    $('#CustomerId').prop('disabled', false);
    $('#CommitmentDate').prop('disabled', false);
    $('#SA_SaleId').prop('disabled', false);

    $('#btnSave').hide();
    $('#FormPickingList').submit();
}

function getDataSale() {

    var saleId = $('#SA_SaleId').val();

    if (saleId == null || saleId === undefined || saleId === "")
        return;

    $('#dtItemsPickingList tbody').html('');
    var tbody = $('#dtItemsPickingList tbody');
    
    showLoading(labels.processing);
    let request = $.ajax({
        url: urls.getDatasale
        , method: 'POST'
        , data: { SaleId: saleId }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0 || data===1) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        $('#CustomerId').val(data.CustomerId).change();
        $('#CommitmentDate').val(data.SCommitmentDate);
        let tbBodyHtml = '';
        $.each(data.Lst_PickingListItem, function (index, value) {
            tbBodyHtml += '<tr>';
            tbBodyHtml += '<td>';
            
            tbBodyHtml += '<input type="hidden" name="Lst_PickingListItem[' + index + '].SA_SaleItemId" value="' + value.SA_SaleItemId + '" data-ArticleId />';
            tbBodyHtml += '<input type="hidden" name="Lst_PickingListItem[' + index + '].ArticleId" value="' + value.ArticleId + '" data-ArticleId />';
            tbBodyHtml += '<input type="hidden" name="Lst_PickingListItem[' + index + '].Id" value="' + value.Id + '"   />';
            tbBodyHtml += '<input type="hidden" name="Lst_PickingListItem[' + index + '].Article" value="' + value.Article + '"   />';
            tbBodyHtml += '<span>' + value.Article + '</span>';
            tbBodyHtml += '</td>';
            tbBodyHtml += '<td>';
            tbBodyHtml += '<input type="hidden"  name="Lst_PickingListItem[' + index + '].Amount"  value="' + value.ToDeliver + '" data-amount/>';
            tbBodyHtml += '<span>' + value.ToDeliver + '</span>';
            tbBodyHtml += '</td>';
            tbBodyHtml += '<td>';
            tbBodyHtml += '<input type="number" name="Lst_PickingListItem[' + index + '].QuantityPickingList" value="0"  class="form-control input-sm text-right numeric QuantityPinkingListTbl" data-QuantityPinkingList=""  readonly/>';
            let jsonLots = JSON.stringify(value.Lst_PickingListItemLotVM);
            tbBodyHtml += '<input type="hidden" name="Lst_PickingListItem[' + index + '].JsonLots" value=' + jsonLots + '  data-jsonlots />';
            tbBodyHtml += '</td>';
            tbBodyHtml += '</tr>';
        });
        $(tbBodyHtml).appendTo(tbody);

        $('#LotItemFolio').focus();        
        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function keydownLotItem(e) {
    var LotItemFolio = $('#LotItemFolio').val();
    if (LotItemFolio === '' || LotItemFolio === null)
        return;

    var code = e.which || e.keyCode;

    // Backspace and Tab and Enter
    if (code === 8 || code === 9 || code === 13) {
        getLotItemData();
    }
   
}

function getLotItemData() {
    let LotItemFolio = $('#LotItemFolio').val();
    let SA_SaleId = $('#SA_SaleId').val();

    if (SA_SaleId === "" || SA_SaleId === null || SA_SaleId === undefined)
        return;

    if (LotItemFolio === "" || LotItemFolio === null || LotItemFolio === undefined)
        return;
    showLoading(labels.processing);
    let request = $.ajax({
        url: urls.getLotDataByLotItemFolio
        , method: 'POST'
        , data: { Folio: LotItemFolio, SaleId: SA_SaleId}
        , cache: false
    });

    request.done(function (data) {
        if (data === 0 ) {
            alertModal(labels.error, "Este ID no se encuentra en nuestra base de datos", 'fa fa-times-circle');
            hideLoading();
            return;
        }

        if (data === 1) {
            alertModal(labels.error, "El articulo scaneado no forma parte de la venta", 'fa fa-times-circle');
            hideLoading();
            return;
        }
        
        findItem(data.ItemId, LotItemFolio);
        

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });


    
}

function findItem(ItemId, LotItemFolio) {

    if (ItemId == null || ItemId === "" || ItemId === undefined)
        return;


    var row = $('#dtItemsPickingList tbody tr');
    let tr = $(row).find('input[data-articleid]').parent().parent();
    let jsonlots = $(tr).find('input[data-jsonlots]').val();

    if (jsonlots === "" || jsonlots === null || jsonlots === undefined)
        return;

    showLoading(labels.processing);

    let jsonToProcess = JSON.parse(jsonlots);
    let _LotItemFolio = parseInt(LotItemFolio)

    let locatedLot = false;
    let amoutItem = $(tr).find('input[data-amount]').val();

    $.each(jsonToProcess, function (index, value) {
        if (value.LotItemFolio === _LotItemFolio) {
            locatedLot = true;
            if (parseFloat(value.QuantitySupplied)+1 <= parseFloat(value.Existence)) {

                let quantitypinkinglist = parseFloat($(tr).find('input[data-quantitypinkinglist]').val());

                if (parseFloat(amoutItem) > quantitypinkinglist) {
                    value.QuantitySupplied = parseFloat(value.QuantitySupplied) + 1;


                    quantitypinkinglist += 1;
                    parseFloat($(tr).find('input[data-quantitypinkinglist]').val(quantitypinkinglist));

                    $(tr).find('input[data-jsonlots]').val(JSON.stringify(jsonToProcess));
                } else {
                    alertModal(labels.error, "No se puede entregar mas de la cantidad vendida!", 'fa fa-times-circle');
                }

              
                return;
            }
            else {
                alertModal(labels.error, "Inventario agotado!", 'fa fa-times-circle');
                return;
            }
        }
    });

    if (locatedLot === false) {
        alertModal(labels.error, "No se encontro el ID", 'fa fa-times-circle');
    }

    
    cleanLotItemFolio();
    hideLoading();

   
}

function cleanLotItemFolio() {
    $('#SA_SaleId').prop('disabled', true);
    $('#LotItemFolio').val('');

    setTimeout(function () {
        $('#LotItemFolio').focus();
    }, 250);
}