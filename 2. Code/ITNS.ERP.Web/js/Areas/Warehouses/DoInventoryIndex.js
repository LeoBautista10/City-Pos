'use strict';
$(start);

function start() {
    $('#btnNew').click(openModal);
    $('#btnSearch').click(loadInventories);
    $('#btnModalAddArticle').click(openInventory);

    loadInventories();
}

function openModal() {
    $('#modalWarehouse').val('').change();
    $('#modalTypeInventory').val('').change();

    $('#openInventoryModal').appendTo("body").modal("show");
}

function loadInventories() {
    showLoading(labels.processing);
    var tbody = $('#dtToInventory tbody');
    tbody.html('');

    var model = {
        DateStart: $('#DateStart').val()
        ,DateEnd: $('#DateEnd').val()
        ,Warehouse: $('#Warehouse').val()
        ,Status: $('#Status').val()
    };

    var request = $.ajax({
        url: urls.GetInventories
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

        if (data !== '' && data !== 1)
            $(data).appendTo(tbody);

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function openInventory() {
    var model = {
        Warehouse: $('#modalWarehouse').val()
        ,TypeInventory: $('#modalTypeInventory').val()
    };

    if (model.Warehouse === null || model.Warehouse === '') {
        alertModal(labels.error, 'Seleccione un almacén', 'fa fa-times-circle');
        return;
    }

    if (model.TypeInventory === null || model.TypeInventory === '') {
        alertModal(labels.error, 'Seleccione un tipo de inventario', 'fa fa-times-circle');
        return;
    }

    showLoading(labels.processing);

    $('#btnModalAddArticle').hide();

    var request = $.ajax({
        url: urls.OpenInventory
        ,method: 'POST'
        ,cache: false
        ,data: model
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            $('#btnModalAddArticle').show();
            hideLoading();
            return;
        }

        if (data === 2) {
            alertModal(labels.error, 'Existe un inventario abierto, no se podrá iniciar otro inventario hasta terminar o cancelar el inventario pendiente en el almacén.', 'fa fa-times-circle');
            $('#btnModalAddArticle').show();
            hideLoading();
            return;
        }

        if (data === 3) {
            alertModal(labels.error, 'No hay artículos en el almacén que inventariar', 'fa fa-times-circle');
            $('#btnModalAddArticle').show();
            hideLoading();
            return;
        }

        loadInventories();
        $('#openInventoryModal').appendTo("body").modal("hide");

        alertModal(labels.information, labels.successfullyProcessed, 'fa fa-check-circle');

        $('#modalWarehouse').val('').change();
        $('#modalTypeInventory').val('').change();

        $('#btnModalAddArticle').show();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        $('#btnModalAddArticle').show();
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}

function CancelInventory(Inventory) {
    var model = {
        Inventory: Inventory
    };

    if (model.Inventory === null || model.Inventory === '') {
        alertModal(labels.error, 'Error', 'fa fa-times-circle');
        return;
    }

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.CancelInventory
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

        loadInventories();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}