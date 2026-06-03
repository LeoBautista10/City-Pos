'use strict';
$(start);

function start() {
    $('#btnSave').click(save);
    $('#btnLotItemFolio').click(cleanLotItemFolio);
    //$('#btnQuantity').click(clearQuantity);

    $('#btnCloseInventory').click(openCloseModal);
    $('#btnCloseInventoryModal').click(close);

    $('#LotItemFolio').keydown(keydownLotItem);
    //$('#Quantity').keydown(saveEnter);
    
    setTimeout(function () {
        document.getElementById("LotItemFolio").focus();
    }, 300);
}

function keydownLotItem(e) {
    var code = e.which || e.keyCode;

    // Backspace and Tab and Enter
    if (code === 8 || code === 9 || code === 13) {
        getLotItemFolio();

        return;
    }
}

function getLotItemFolio() {
    var model = {
        Inventory: dataValues.Inventory
        ,LotItemFolio: $('#LotItemFolio').val()
    };

    if (model.Inventory !== '' && model.Inventory !== null
        && model.LotItemFolio !== '' && model.LotItemFolio !== null
    ) {
        showLoading(labels.processing);

        var request = $.ajax({
            url: urls.GetArticle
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
                    alertModal(labels.error, labels.CountError2, 'fa fa-times-circle');
                    break;
                case 3:
                    alertModal(labels.error, labels.CountError3, 'fa fa-times-circle');
                    break;
                case 4:
                    alertModal(labels.error, labels.CountError4, 'fa fa-times-circle');
                    break;
                case 5:
                    alertModal(labels.error, labels.CountError5, 'fa fa-times-circle');
                    break;
                case 6:
                    alertModal(labels.error, labels.CountError6, 'fa fa-times-circle');
                    break;
                case 7:
                    alertModal(labels.error, labels.CountError7, 'fa fa-times-circle');
                    break;
            }

            switch (data) {
                case 0:
                case 2:
                case 3:
                case 4:
                case 5:
                case 6:
                case 7:
                    hideLoading();
                    setTimeout(function () {
                        $('#LotItemFolio').focus();
                    }, 300);
                    return;
            }

            $('#Lot').val(data.Lot);
            $("#Article").val(data.Article);

            if (data.Consolidated === true) {
                $('#Quantity').val(data.CurrentQuantity);
                $('#btnQuantity').off('click');
            }
            else {
                $('#Quantity').prop("readonly", false);
                $('#btnQuantity').click(cleanQuantity);
            }

            hideLoading();

            setTimeout(function () {
                $('#Quantity').focus();
            }, 300);
        });

        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
        });
    }
}

function cleanLotItemFolio() {
    $('#LotItemFolio').val('');

    $('#Lot').val('');
    $("#Article").val('');

    $('#Quantity').val('');
    $('#Quantity').prop("readonly", true);
}

function cleanQuantity() {
    $('#Quantity').val('');
}

//Close Modal
function openCloseModal() {
    $('#closeCountModal').appendTo("body").modal("show");
}

function close() {
    $('#btnCloseInventoryModal').hide();
    $('#btnSave').hide();

    showLoading(labels.processing);

    var model = {
        Inventory: dataValues.Inventory
        ,Count: dataValues.Count
    };

    var request = $.ajax({
        url: urls.CloseCount
        ,method: 'POST'
        ,cache: false
        ,data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            $('#btnCloseInventoryModal').show();
            $('#btnSave').show();
            hideLoading();
            return;
        }

        if (data === 2) {
            alertModal(labels.error, 'El conteo: ' + dataValues.Count + ' ya fue cerrado', 'fa fa-times-circle');
            hideLoading();
        }

        window.location = urls.Index;

        //setTimeout(function () {
        //    window.location = urls.Index;
        //}, 2000);
    });

    request.fail(function (jqXHR, textStatus) {
        $('#btnCloseInventoryModal').show();
        $('#btnSave').show();
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

//Save
function saveEnter(e) {
    if (e.which === 13)
        save();
}

function save() {
    var model = {
        Inventory: dataValues.Inventory
        ,Count: dataValues.Count
        ,Shelf: $('#Shelf').val()
        ,LotItemFolio: $('#LotItemFolio').val()
        ,Quantity: $('#Quantity').val()
    };

    if (!AddCountValidation(model))
        return;

    $('#btnSave').hide();
    
    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.AddCount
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
                alertModal(labels.error, labels.CountError2, 'fa fa-times-circle');
                break;
            case 3:
                alertModal(labels.error, labels.CountError3, 'fa fa-times-circle');
                break;
            case 4:
                alertModal(labels.error, labels.CountError4, 'fa fa-times-circle');
                break;
            case 5:
                alertModal(labels.error, labels.CountError5, 'fa fa-times-circle');
                break;
            case 6:
                alertModal(labels.error, labels.CountError6, 'fa fa-times-circle');
                break;
            case 7:
                alertModal(labels.error, labels.CountError7, 'fa fa-times-circle');
                break;
        }

        switch (data) {
            case 0:
            case 2:
            case 3:
            case 4:
            case 5:
            case 6:
            case 7:
                hideLoading();
                $('#btnSave').show();
                return;
        }

        cleanLotItemFolio();

        $('#btnSave').show();

        hideLoading();

        setTimeout(function () {
            $('#LotItemFolio').focus();
        }, 300);
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        $('#btnSave').show();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function AddCountValidation(model) {
    var isValid = true;

    //Shelf
    if (dataValues.InventoryWithShelf === 'True') {
        if (model.Shelf === null || model.Shelf === '') {
            $('#spanShelf').show();
            isValid = false;
        }
        else
            $('#spanShelf').hide();
    }
    else
        $('#spanShelf').hide();

    //LotItemFolio
    if (model.LotItemFolio === null || model.LotItemFolio === '') {
        $('#spanLotItemFolio').show();
        isValid = false;
    }
    else
        $('#spanLotItemFolio').hide();

    //Quantity
    if (model.Quantity === null || model.Quantity === '' ) {
        $('#spanLotItemFolio').show();
        isValid = false;
    }
    //else if (model.Quantity === '0') {
    //    $('#spanQuantityGreaterThan').show();
    //    isValid = false;
    //}
    else {
        $('#spanLotItemFolio').hide();
        $('#spanQuantityGreaterThan').hide();
    }

    return isValid;
}