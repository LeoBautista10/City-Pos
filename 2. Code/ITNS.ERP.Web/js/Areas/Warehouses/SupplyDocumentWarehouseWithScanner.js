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
    $('#btnLotItemFolio').click(cleanLotItemFolio);
    $('#btnCleanQuantity').click(cleanQuantity);
    $('#LotItemFolio').change(getLotItemFolio);
    $('#Quantity').change(addArticle);
}


function addArticle() {
    var AddLotItemFolio = $('#LotItemFolio').val();
    var AddQuantity = parseFloat($('#Quantity').val());

    if (AddLotItemFolio !== '' && AddLotItemFolio !== null
        && AddQuantity !== '' && AddQuantity !== null
    ) {
        showLoading(labels.processing);

        var tr = $('#dtArticleWithScanner tbody tr');
        var Requested = parseFloat($('#modalQuantity').text().trim());
        var total = parseFloat($('#modalTotal').val().trim());

        $.each(tr, function (i, e) {
            var input = $(e).find('input[data-LotItemIdFolio]');
            var tr_LotItemFolio = input.attr('data-LotItemIdFolio').trim();

            if (AddLotItemFolio === tr_LotItemFolio) {
                var $tr_QuantityInput = $(e).find('input[data-Quantity]');
                var quantityNum = $tr_QuantityInput.val() === '' ? 0 : parseFloat($tr_QuantityInput.val());
                var NewQuantity = AddQuantity + quantityNum;

                if (total >= Requested) {
                    alertModal(labels.error, 'La cantidad total ya alcanza la cantidad solicitada', 'fa fa-times-circle');
                } else if (NewQuantity <= Requested && (total + AddQuantity <= Requested)) {
                    $tr_QuantityInput.val(NewQuantity.toFixed(6));
                    changeModalQuantity();
                } else {
                    alertModal(labels.error, 'No puede agregar más cantidad de lo solicitado', 'fa fa-times-circle');
                }

                return false;
            }
        });

       
        cleanSearch();
        
        hideLoading();

        setTimeout(function () {
            $('#LotItemFolio').focus();
        }, 300);
    }
}



function getLotItemFolio() {
    var tr = $('#dtArticleWithScanner tbody tr');
    var LotItemFolio = $('#LotItemFolio').val();

    if (LotItemFolio === '' || LotItemFolio === null) {
        cleanSearch();
        return;
    }

    var Exists = false;

    $.each(tr, function (i, e) {
        
        var input = $(e).find('input[data-LotItemIdFolio]');
        var _LotItemFolio = input.attr('data-LotItemIdFolio').trim();

        
        if (LotItemFolio === _LotItemFolio) {
            Exists = true;
            return false; 
        }
    });

    if (Exists) {
        if (dataValues.PICK_automatico === "True") {
            addArticleAut();
        } else {
            $('#Quantity').prop('readonly', false);
            setTimeout(function () {
                $('#Quantity').focus();
            }, 300);
        }
    } else {
        alertModal(labels.error, 'ID ingresado no está en la lista de solicitud', 'fa fa-times-circle');
    }
}



function cleanSearch() {
    $('#LotItemFolio').val('');
    $('#Quantity').val('');

    $('#Quantity').prop('readonly', true);
}

function cleanLotItemFolio() {
    cleanSearch();

    setTimeout(function () {
        $('#LotItemFolio').focus();
    }, 250);
}
function cleanQuantity() {
    $('#Quantity').val('').change();

    setTimeout(function () {
        $('#Quantity').focus();
    }, 250);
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
        , Article: ArticleId
    };

    var request = $.ajax({
        url: urls.GetArticleDetailWithScanner
        , method: 'POST'
        , data: model
        , cache: false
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

                var rowsDetail = $('#dtArticleWithScanner tbody tr');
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

        $('#articleDetailModalWithScanner').appendTo("body").modal("show");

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
    var rows = $('#dtArticleWithScanner .modalQuantity');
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
    var rowsDetail = $('#dtArticleWithScanner tbody tr');
    $.each(rowsDetail, function (key, row) {
        var Quantity = $(row).find('input[data-Quantity]').val();
        if (Quantity !== null && Quantity !== '' && Quantity !== '0') {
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

    $('#articleDetailModalWithScanner').appendTo("body").modal("hide");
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