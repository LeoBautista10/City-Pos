'use strict';

$(start);
var arrLots = [];

function start() {
    $('#btnSave').click(save);
    $('.ToDeliver').click(Supplied);
    $('#btnAddModal').click(addModal);

    /*
    if (dataValues.WarehouseInInventory == 'True') {
        $('#btnSave').hide();
        $('.infoReadOnly :input').prop('disabled', true);
        alertModal(labels.error, labels.WarehouseInventory, 'fa fa-times-circle');
    }*/

    
}

function Supplied() {
    $('#divTable').html('');

    var row = $(this).parent().parent().parent().parent();

    var ArticleId = $(row).find('input[data-ArticleId]').val();
    var Article = $(row).find('input[data-Article]').val();
    var Quantity = $(row).find('input[data-Quantity]').val();
    var Id = $(row).find('input[data-Id]').val();
    var ArrayString = $(row).find('input[data-JsonLot]').val();
    var WarehouseId = $('#WarehouseId').val();

    if (ArticleId === null || ArticleId === ""
        || Article === null || Article === ""
        || WarehouseId === null || WarehouseId === ""
    ) {
        alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
        return;
    }

    showLoading(labels.processing);

    var model = {
        Warehouse: WarehouseId
        ,Article: ArticleId
    };

    var request = $.ajax({
        url: urls.GetArticleDetail
        ,method: 'POST'
        ,data: model
        ,cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }

        if (data !== -1) {
            var divTable = $('#divTable');

            $(data).appendTo(divTable);

            $(".numeric").forceNumeric();

            var ArrayLot = [];
            if (ArrayString !== null && ArrayString !== '') {
                ArrayLot = JSON.parse(ArrayString);

                var rowsDetail = $('#dtArticle tbody tr');
                $.each(rowsDetail, function (key, row) {
                    var LotItemId = $(row).find('input[data-LotItemId]').val();
                    var obj = $.grep(ArrayLot, function (obj) { return obj.LotItemId === LotItemId; })[0];

                    if (obj !== undefined)
                        $(row).find('input[data-Quantity]').val(obj.Quantity);

                });

                calTotal();
            }
        }   

        $('.modalQuantity').change(changeModalQuantity);
        $('#modalTitle').text(Article);
        $('#modalQuantity').text(Quantity);
        $('#btnAddModal').val(Id);
        
        if (dataValues.MaximumAssorted === 'True')
            $('#modalMaximum').val(Quantity);
        else
            $('#modalMaximum').val(0);

        $('#articleDetailModal').appendTo("body").modal("show");

        hideLoading();

    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function changeModalQuantity() {
    var Max = parseFloat($(this).attr('max'));
    var Value = parseFloat($(this).val());

    if (Value > Max)
        $(this).val(Max.toFixed(6));
    else
        $(this).val(Value.toFixed(6));

    calTotal();
}

function calTotal() {
    var rows = $('#dtArticle .modalQuantity');
    var total = 0;

    $.each(rows, function (key, value) {
        var item = $(value).val();
        if (item !== null && item !== '')
            total += parseFloat(item);

        $('#modalTotal').val(total.toFixed(6));
    });
}

function addModal() {
    var ItemId = $(this).val();

    var ArrLot = [];
    var Total = 0;
    var rowsDetail = $('#dtArticle tbody tr');
    $.each(rowsDetail, function (key, row) {
        var Quantity = $(row).find('input[data-Quantity]').val();
        if (Quantity !== null && Quantity !== '') {
            var LotItemId = $(row).find('input[data-LotItemId]').val();
            Total += parseFloat(Quantity);
            ArrLot.push(addToJson(LotItemId, Quantity));
        }
    });

    var Maximum = parseFloat($('#modalMaximum').val());
    if (Maximum > 0) {
        if (Total > Maximum) {
            alertModal(labels.error, labels.SupplyDocumentWarehouseError2, 'fa fa-times-circle');
            return;
        }
    }

    var rows = $('#dtSupplyArticle tbody tr');
    $.each(rows, function (key, row) {
        var _ItemId = $(row).find('input[data-Id]').val();
        if (ItemId === _ItemId) {
            $(row).find('input[data-JsonLot]').val(JSON.stringify(ArrLot));
            $(row).find('input[data-ToDeliver]').val(Total);

            return false;
        }
    });

    $('#articleDetailModal').appendTo("body").modal("hide");
}

function addToJson(LotItemId, Quantity) {
    var item = {};

    item["LotItemId"] = LotItemId;
    item["Quantity"] = Quantity;

    return item;
}

function save() {
    showLoading(labels.processing);
    $('#btnSave').hide();
    $('#DocumentWarehouseForm').submit();
}