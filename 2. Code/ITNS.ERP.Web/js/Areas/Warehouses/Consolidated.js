'use strict';
$(start);

function start() {
    $('#btnSave').click(save);
    $('#btnLotItemFolio').click(cleanLotItemFolio);
    $('.btnDeleteArticle').click(deleteArticle);
    //$('#LotItemFolio').change(addArticle);
    $('#WarehouseId').change(changeWarehouse);
    $('#ArticleId').change(changeArticle);

    $('#LotItemFolio').keydown(keydownLotItem);

    if (dataValues.Action === 'Create')
        changeWarehouse();
}

function changeWarehouse() {
    var model = {
        WarehouseId: $('#WarehouseId').val()
    };

    if (model.WarehouseId === '' || model.WarehouseId === null) {
        return;
    }

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetArticlesForWarehouse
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

        $('#ArticleId').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#ArticleId').append($('<option>', {
                value: item.Value
                ,text: item.Text
            }));
        });

        if (dataValues.ArticleId !== '0')
            $("#ArticleId").val(dataValues.ArticleId).change();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    }); 
}

function changeArticle() {
    var ArticleId = $('#ArticleId').val();

    if (ArticleId === '' || ArticleId === null)
        $('#LotItemFolio').prop("readonly", true);
    else {
        $('#LotItemFolio').prop("readonly", false);
        setTimeout(function () {
            document.getElementById("LotItemFolio").focus();
        }, 300);
    }
}

function cleanLotItemFolio() {
    $('#LotItemFolio').val('');

    setTimeout(function () {
        $('#LotItemFolio').focus();
    }, 250);
}

function keydownLotItem(e) {
    var code = e.which || e.keyCode;

    // Backspace and Tab and Enter
    if (code === 8 || code === 9 || code === 13) {
        e.preventDefault();

        addArticle();

        return;
    }
}

function addArticle() {
    var model = {
        LotItemFolio: $('#LotItemFolio').val()
        ,Warehouse: $('#WarehouseId').val()
        ,Article: $('#ArticleId').val()
    };

    if (model.LotItemFolio === '' || model.LotItemFolio === null
        || model.Warehouse === '' || model.Warehouse === null
        || model.Article === '' || model.Article === null
    ) {
        return;
    }

    if (!ExistLotItemFolio(model.LotItemFolio)) {
        $('#LotItemFolio').val('');

        setTimeout(function () {
            document.getElementById("LotItemFolio").focus();
        }, 300);

        return;
    } 

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetLotItem
        ,method: 'POST'
        ,cache: false
        ,data: model
    });

    request.done(function (data) {
        switch (data) {
            case 0:
                alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
                break;
            case 2:
                alertModal(labels.error, labels.ConsolidatedError2, 'fa fa-times-circle');
                break;
            case 3:
                alertModal(labels.error, labels.ConsolidatedError3, 'fa fa-times-circle');
                break;
            case 4:
                alertModal(labels.error, labels.ConsolidatedError4, 'fa fa-times-circle');
                break;
            case 5:
                alertModal(labels.error, labels.ConsolidatedError5, 'fa fa-times-circle');
                break;
            case 7:
                alertModal(labels.error, labels.ConsolidatedError7, 'fa fa-times-circle');
                break;
        }

        switch (data) {
            case 0:
            case 2:
            case 3:
            case 4:
            case 5:
            case 7:
                hideLoading();
                return;
        }


        //if (data === 0) {
        //    alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
        //    $('#btnSave').show();
        //    hideLoading();
        //    return;
        //}

        //if (data === 2) {
        //    alertModal(labels.error, labels.ConsolidatedError2, 'fa fa-times-circle');
        //    $('#btnSave').show();
        //    hideLoading();
        //    return;
        //}

        //if (data === 3) {
        //    alertModal(labels.error, labels.ConsolidatedError3, 'fa fa-times-circle');
        //    $('#btnSave').show();
        //    hideLoading();
        //    return;
        //}

        //if (data === 4) {
        //    alertModal(labels.error, labels.ConsolidatedError4, 'fa fa-times-circle');
        //    $('#btnSave').show();
        //    hideLoading();
        //    return;
        //}

        var tbody = $('#dtArticle tbody');
        var index = tbody.children().length;
        var html = htmlToAdd(index, data.ArticleCode, data.ArticleName, data.LotItemId, data.LotItemFolio, data.Lot, data.Quantity);
        $(html).appendTo(tbody);

        $('.btnDeleteArticle').click(deleteArticle);

        $('#WarehouseId').prop("disabled", true);
        $('#ArticleId').prop("disabled", true);

        $('#LotItemFolio').val('');

        hideLoading();

        setTimeout(function () {
            document.getElementById("LotItemFolio").focus();
        }, 300);
    });

    request.fail(function (jqXHR, textStatus) {
        $('#btnSave').show();
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function htmlToAdd(index, ArticleCode, ArticleName, LotItemId, LotItemFolio, Lot, Quantity) {
    var html = '';
    html += '<tr>';
    html += '<td>';
    html += '<input type="hidden" name="Item[' + index + '].ArticleCode" value="' + ArticleCode + '" />';
    html += ArticleCode + '</td>';
    html += '<td>';
    html += '<input type="hidden" name="Item[' + index + '].ArticleName" value="' + ArticleName + '" />';
    html += ArticleName + '</td>';
    html += '<td class="text-right">';
    html += '<input type="hidden" name="Item[' + index + '].LotItemId" value="' + LotItemId + '" data-LotItemId="" />';
    html += '<input type="hidden" name="Item[' + index + '].LotItemFolio" value="' + LotItemFolio + '" data-LotItemFolio="" />';
    html += LotItemFolio + '</td>';
    html += '<td class="text-right">';
    html += '<input type="hidden" name="Item[' + index + '].Lot" value="' + Lot + '" />';
    html += Lot + '</td>';
    html += '<td class="text-right">';
    html += '<input type="hidden" name="Item[' + index + '].Lot" value="' + Quantity + '" />';
    html += Quantity + '</td>';
    html += '<td class="text-center">';
    html += '<button type="button" class="btn btn-outline-danger btn-xs btnDeleteArticle">';
    html += '<i class="far fa-trash-alt"></i></button>';
    html += '</td>';
    html += '</tr>';

    return html;
}

function ExistLotItemFolio(LotItemFolio) {
    var valid = true;
    var tr = $('#dtArticle tbody tr');

    $.each(tr, function (i, e) {
        var _LotItemFolio = $(e).find('input[data-LotItemFolio]').val();
        if (LotItemFolio === _LotItemFolio) {
            valid = false;
            return false;
        }
    });

    return valid;
}

function deleteArticle(e) {
    e.preventDefault();
    var parent = $(this).parent().parent();

    parent.remove();

    updateIndexTableArticle();
}

function updateIndexTableArticle() {
    var index = 0;
    var tbody = $("#dtArticle tbody tr");

    $.each(tbody, function (a, b) {
        var tr = $(b);
        tr.find('input').each(function (i, element) {
            var input = $(element);

            var id = input.attr('id');
            var name = input.attr('name');

            if (id !== undefined) {
                id = id.replace(/\d+/g, index);
            }

            if (name !== undefined) {
                name = name.replace(/\d+/g, index);
            }

            input.attr('id', id).attr('name', name);
        });
        
        index++;
    });
}

function save() {
    showLoading(labels.processing);
    $('#btnSave').hide();
    $('#WarehouseId').prop("disabled", false);
    $('#ArticleId').prop("disabled", false);
    $('#ConsolidatedForm').submit();
}