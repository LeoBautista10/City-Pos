'use strict';
$(start);

function start() {

    $("#btnSearch").click(search);
    $('#btnGeneric').html('<i class="fas fa-search"></i> ' + labels.search);
    $('#btnGeneric').click(search);
    $('#PriceListId').change(priceListChange);
    $('#DiscountListId').change(discountListChange);
    $('#btnSave').click(save);

}

function search() {

    let BranchClassification = $('#BranchClassificationId').val();
    let BranchType = $('#BranchType').val();
    let Division = $('#DivisionId').val();
    let Zone = $('#ZoneId').val();
    let State = $('#StateId').val();
    let City = $('#CityId').val();
    let Plaza = $('#PlazaId').val();

    let TypeWarehouse = "";

    let IsMayoreo = dataValues.IsMayoreo;

        showLoading(labels.processing);
    let tbody = $('#dtWarehousePriceList>tbody');
    tbody.html("");
    var request = $.ajax({
        url: urls.GetWarehouses
            , method: 'POST'
        , data: {
            TypeWarehouse,
            BranchClassification,
            BranchType,
            Division,
            Zone,
            State,
            City,
            Plaza,
            IsMayoreo
        }
            , cache: false
        });

        request.done(function (data) {
            if (data === 0) {

                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    html: labels.anUnexpectedError,
                    timer: 2000,
                });

            }

            let tbody = $('#dtWarehousePriceList>tbody');
            tbody.append(data);
            console.warn(data);
        });

        request.fail(function (jqXHR, textStatus) {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.failConnectServer,
                timer: 2000,
            });
        });
        request.always(function () {
            hideLoading();
        });
    
}

function priceListChange() {

    let PriceListId = $(this).val();

   

    let inputsPriceLists = $('#dtWarehousePriceList>tbody>tr :input.PriceList');

    $.each(inputsPriceLists, function (i, input) {
        $(input).val(PriceListId).change();
    });

}

function discountListChange() {

    let PriceListId = $(this).val();



    let inputsPriceLists = $('#dtWarehousePriceList>tbody>tr :input.DiscountList');

    $.each(inputsPriceLists, function (i, input) {
        $(input).val(PriceListId).change();
    });

}


function save() {
    let tbody = $('#dtWarehousePriceList>tbody>tr');
    if (tbody.length <= 0)
        return;
    
    let WarehousePricelist = [];
    $.each(tbody, function (i, tr) {
        let WarehouseId = $(tr).find('input[data-warehouseid]').val();
        let priceListId = $(tr).find('select[data-pricelistid]').val();
        let DiscountListId = $(tr).find('select[data-discountlistid]').val();

        
        if (WarehouseId !== "" && WarehouseId !== null && WarehouseId !== undefined )
        {
            let ITemToSave = { PriceListId: priceListId, WarehouseId: WarehouseId, DiscountListId: DiscountListId };
            WarehousePricelist.push(ITemToSave);
        }

    

    
       
    });
    if (WarehousePricelist.length <= 0)
        return;

    showLoading(labels.processing);
    var request = $.ajax({
        url: urls.assignPriceList
        , method: 'POST'
        , data: {
            WarehousePricelist
        }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {

            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.anUnexpectedError,
                timer: 2000,
            });
            return;
        }

        $('#dtWarehousePriceList>tbody').html("");
        $('#PriceListId').val("").change();
        $('#DiscountListId').val("").change();
        Swal.fire({
            icon: "success",
            title: labels.successfullyProcessed,
            html:"",
            timer: 2000,
        });
    });

    request.fail(function (jqXHR, textStatus) {
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.failConnectServer,
            timer: 2000,
        });
    });
    request.always(function () {
        hideLoading();
    });
}