'use strict';

$(start);
var arrLots = [];

function start() { 
    $('#btnSave').click(save);
    $('.QuantityLot').click(Supplied);
    $('#btnAddModal').click(addModal);

    $('#ProviderId').change(getPurchaseOrder);
    $('#InvoiceFolio').change(getPurchaseOrder);

    var Total = $('#Total').val();
    var CreditNoteTotal = $('#CreditNoteTotal').val();
    if (Total !== null && Total !== ''
        && CreditNoteTotal !== null && CreditNoteTotal !== ''
    ) {
     
            $('#btnSave').show();
    }

    if (dataValues.Action !== 'Create') {
        $('.infoReadOnly :input').prop('disabled', true);
    }
}

function getPurchaseOrder() {
    clean();

    var model = {
        Provider: $('#ProviderId').val()
        ,InvoiceFolio: $('#InvoiceFolio').val()
    };

    if (model.Provider !== '' && model.Provider !== null
        && model.InvoiceFolio !== '' && model.InvoiceFolio !== null
    ) {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetPurchaseOrder
            ,method: 'POST'
            ,cache: false
            ,data: model
        });

        request.done(function (data) {
            if (data === 0) {
                alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                hideLoading();
                return;
            }

            if (data === 2) {
                alertModal(labels.error, labels.ReturnError2, 'fa fa-times-circle');
                hideLoading();
                return;
            }

            if (data === 3) {
                alertModal(labels.error, labels.ReturnError3, 'fa fa-times-circle');
                hideLoading();
                return;
            }

            if (data === 4) {
                alertModal(labels.error, labels.ReturnError4, 'fa fa-times-circle');
                hideLoading();
                return;
            }

            if (data === 5) {
                alertModal(labels.error, labels.ReturnError5, 'fa fa-times-circle');
                hideLoading();
                return;
            }

            if (data === 6) {
                alertModal(labels.error, labels.ReturnError6, 'fa fa-times-circle');
                hideLoading();
                return;
            }

            if (data === 7) {
                alertModal(labels.error, labels.ReturnError7, 'fa fa-times-circle');
                hideLoading();
                return;
            }

            if (data === 8) {
                alertModal(labels.error, labels.ReturnError8, 'fa fa-times-circle');
                hideLoading();
                return;
            }

            $('#CreditNoteTotal').val(data.Data.CreditNoteTotal);
            $('#SCreditNoteTotal').val(data.Data.SCreditNoteTotal);
            $('#PurchaseOrder').val(data.Data.PurchaseOrder);
            $('#Date').val(data.Data.Date);
            $('#RequiredDate').val(data.Data.RequiredDate);
            $('#Provider').val(data.Data.Provider);
            $('#Currency').val(data.Data.Currency);
            $('#Warehouse').val(data.Data.Warehouse);
            $('#IVA').val(data.Data.IVA);

            dataValues.IVA = data.Data.IVA;

            var tbody = $('#dtArticle tbody');
            $(data.html).appendTo(tbody);

            $('.toReturn').change(changeToReturn);

            $(".numeric").forceNumeric();

            hideLoading();
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}

function clean() {
    $('#Date').val('');
    $('#RequiredDate').val('');
    $('#Provider').val('');
    $('#Currency').val('');
    $('#Warehouse').val('');

    $('#dtArticle tbody').html('');
}

function changeToReturn() {
    var ToReturn = $(this).val();

    var $tr = $(this).parent().parent();
    var Received = $tr.find('input[data-Received]').val();
    var $subtotal = $tr.find('input[data-Subtotal]');
    $subtotal.val('');

    if (ToReturn !== '' && ToReturn !== null
        && Received !== '' && Received !== null
    ) {
        var _Received = parseFloat(Received);
        var _ToReturn = parseFloat(ToReturn);

        if (_ToReturn > _Received) {
            $(this).val('');
        }   
        else {
            var UnitCost = parseFloat($tr.find('input[data-UnitCost]').val()).toFixed(6);
            var subtotal = (_ToReturn * UnitCost).toFixed(6);
            $subtotal.val(subtotal);
        }
    }

    calTotal();
}

function calTotal() {
    var subtotals = $('#dtArticle input[data-Subtotal]');
    var total = 0;
    var subtotal = 0;
    var totalIVA = 0;
    var IVA = parseFloat(dataValues.IVA) / 100;
    $.each(subtotals, function (key, value) {
        var item = $(value).val();

        if (item !== null && item !== '') {
            subtotal += parseFloat(item);
            totalIVA = (subtotal * IVA).toFixed(6);
            total = subtotal + parseFloat(totalIVA);

            $('#TotalIVA').val(totalIVA);
            $('#Subtotal').val(subtotal.toFixed(6));
            $('#Total').val(total.toFixed(6));

            var NCTotal = parseFloat($('#CreditNoteTotal').val());


            var Residuo = NCTotal - total+2;
            //SI RESIDUO MENOR A UN PESO

         
        }
    });
}

//************ Modal ************
function Supplied() {
    $('#divTable').html('');

    var row = $(this).parent().parent().parent().parent();

    var ArticleId = $(row).find('input[data-ArticleId]').val();
    var ArticleCode = $(row).find('input[data-ArticleCode]').val();
    var ArticleName = $(row).find('input[data-ArticleName]').val();
    var Article = ArticleCode + ' ' + ArticleName;
    var ToReturn = $(row).find('input[data-ToReturn]').val();
    
    var ArrayString = $(row).find('input[data-JsonLot]').val();
    var WarehouseId = $('#WarehouseId').val();

    var Id = $(row).find('input[data-Id]').val();

    if (ArticleId === null || ArticleId === ""
        || ArticleCode === null || ArticleCode === ""
        || ArticleName === null || ArticleName === ""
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

                var rowsDetail = $('#dtArticleDetail tbody tr');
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
        $('#modalQuantity').text(ToReturn);
        $('#btnAddModal').val(Id);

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

    calTotalModal();
}

function calTotalModal() {
    var rows = $('#dtArticleDetail .modalQuantity');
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

    var modalTotal = $('#modalTotal').val();
    var modalQuantity = $('#modalQuantity').text();

    if (modalTotal !== modalQuantity) {
        alertModal(labels.error, labels.ReturnError9, 'fa fa-times-circle');
        return;
    }

    var ArrLot = [];
    var Total = 0;
    var rowsDetail = $('#dtArticleDetail tbody tr');
    $.each(rowsDetail, function (key, row) {
        var Quantity = $(row).find('input[data-Quantity]').val();
        if (Quantity !== null && Quantity !== '') {
            var LotItemId = $(row).find('input[data-LotItemId]').val();
            Total += parseFloat(Quantity);
            ArrLot.push(addToJson(LotItemId, Quantity));
        }
    });

    var rows = $('#dtArticle tbody tr');
    $.each(rows, function (key, row) {
        var _ItemId = $(row).find('input[data-Id]').val();
        if (ItemId === _ItemId) {
            $(row).find('input[data-JsonLot]').val(JSON.stringify(ArrLot));
            $(row).find('input[data-QuantityLot]').val(Total);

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
    $('.infoReadOnly :input').prop('disabled', false);
    $('#btnSave').hide();
    $('#ReturnForm').submit();
}