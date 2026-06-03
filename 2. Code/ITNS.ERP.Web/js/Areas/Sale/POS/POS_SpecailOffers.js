'use stric';
$(start);

function start() {
    $('.specialoffer_quantity').change(specialofferQuantityChange);
    $('#modalBtnSaveoffers').click(saveOffers);
}

function SearchSpecialOffers(e, fromPayJoyModal = false) {


    $('#fromPayjoyOffers').val(fromPayJoyModal);

    if (fromPayJoyModal === false) {
        let _FinancialCompanyId = FinancialCompanyId.value;
        if (_FinancialCompanyId === 1 || _FinancialCompanyId === "1") {//Payjoy
            savePOS();
            return
        }

    }


    showLoading(labels.processing);

    let tbody = $('#dtSpecialOfferItems>tbody');
    tbody.html('');

    let BranchOfficeId = $('#BranchOfficeId').find(":selected").val();
    let Cat_CustomerId = $('#Cat_CustomerId').find(":selected").val();
    let trs = $('#dtPOSItems>tbody>tr');
    let items = [];


    $.each(trs, function (i, tr) {
        let WHS_WarehouseLotItemId = $(tr).find('input[data-whswarehouselotitemid]').val();
        let ItemId = $(tr).find('input[data-ItemId]').val();
        let ItemSerie = $(tr).find('input[data-ItemSerie]').val();
        let quantity = $(tr).find('input[data-quantity]').val();

        let Item = {
            WHS_WarehouseLotItemId, ItemId, quantity, ItemSerie
        };

        items.push(Item);

    });


    var request = $.ajax({
        url: urls.GetSpecialOffers
        , method: 'POST'
        , data: { BranchOfficeId: BranchOfficeId, CustomerId: Cat_CustomerId, ItemsTOSale: items }
        , cache: true
    });

    request.done(function (data) {

        if (data === 0) {
            hideLoading();
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.anUnexpectedError,
                timer: 2000,
            });

            return;
        }


        ////if (data === 1) {


        ////    savePOS();
        ////    return;

        ////}

        if (data == 2)
            //Swal.fire({
            //    icon: "info",
            //    title: "No hay regalos",
            //    html: "Los regalos se han agotado o no hay promociones activas",
            //    allowOutsideClick: false,
            //    timer: 1500
            //}).then((result) => {
            //savePOS();
            _ToPayModal();
        /*  });*/
        else {

            if (_IsSwap) {
                // En SWAP de Crédito Total no se muestran promociones
                hideLoading();
                _ToPayModal();
            }
            else {
                $(data).appendTo(tbody);
                $('.specialoffer_quantity').change(specialofferQuantityChange);
                $('#pvModalSpecialOffers').appendTo('body').modal('show');
                console.warn("termino ofertas")
            }

        }
        hideLoading();

    }).catch((error) => {
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.anUnexpectedError,
            timer: 2000,
        });
        //hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.failConnectServer,
            timer: 2000,
        });
    });
}
function specialofferQuantityChange(e) {

    let tr = $(this).parent().parent();

    let quantity = $(tr).find('input[data-quantity]').val();
    let avalaible = $(tr).find('input[data-avalaible]').val();

    quantity = parseInt(quantity);

    if (quantity < 0) {
        $(this).val(0);
        return;
    }


    if (quantity > parseInt(avalaible)) {
        $(this).val(0);
        Swal.fire({
            icon: "error",
            title: "Oops...",
            text: "Rebasa la existencia"
        });
    } else {
        let ParentOfferId = $(tr)[0].dataset.parent;
        let ParentOffer = $('.parenttr_' + ParentOfferId);
        let MaxRegalos = $(ParentOffer).find('input[data-qtyregalos]').val();

        let trChildOffers = $('.trchildparent_' + ParentOfferId);

        let SumQty = 0;
        $.each(trChildOffers, function (i, tr) {
            let _quantity = $(tr).find('input[data-quantity]').val();
            if (_quantity !== undefined && _quantity !== null && _quantity !== "") {
                SumQty += parseInt(_quantity);

            }
        });

        if (SumQty > MaxRegalos) {
            //let ParentOfferId = $(tr)[0].dataset.parent;
            $(this).val(0);
            SumQty -= quantity;
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: "Rebasa la cantidad maxima de regalos"
            });
        }

        $('#totalRegalos_' + ParentOfferId).html('Total: ' + SumQty);

    }

}

function GetSUmGifts() {
    //totalRegalos
    $('#dtSpecialOfferItems>tbody>tr :input.specialoffer_quantity');
}

function saveOffers() {

    let fromPayJoyModal = $('#fromPayjoyOffers').val();
    var tbodyTrs = $('#dtPOSItems>tbody>tr');


    var trsCHildOffers = $('#dtSpecialOfferItems>tbody>tr.child');

    var index = tbodyTrs.length;

    let htmlTrs = "";
    $.each(trsCHildOffers, function (i, tr) {
        let quantity = $(tr).find('input[data-quantity]').val();

        if (quantity !== null && quantity !== "" && quantity !== undefined) {
            quantity = parseInt(quantity);

            if (quantity > 0) {
                let warehouseitemid = $(tr).find('input[data-warehouseitemid]').val();
                let warehouselotitemid = $(tr).find('input[data-warehouselotitemid]').val();
                let itemserie = $(tr).find('input[data-itemserie]').val();
                let itemdescription = $(tr).find('input[data-itemdescription]').val();

                let itemid = $(tr).find('input[data-itemid]').val();
                let avalaible = parseFloat($(tr).find('input[data-avalaible]').val());

                let isItSerie = false;

                if (itemserie === 'true' || itemserie === 'True') {
                    isItSerie = true;
                }
                htmlTrs += itemRowHtml(
                    index,
                    (isItSerie ? warehouselotitemid : warehouseitemid),
                    itemid,
                    itemdescription,
                    isItSerie,
                    avalaible,
                    quantity,
                    0.00,
                    0.00,
                    "",
                    true
                );
                index++;
            }

        }
    });

    if (htmlTrs !== "") {
        var tbody = $('#dtPOSItems>tbody');
        $(htmlTrs).appendTo(tbody);
        $('#pvModalSpecialOffers').appendTo('body').modal('hide');

        _ToPayModal();
        ////if (fromPayJoyModal === true || fromPayJoyModal === 'true' || fromPayJoyModal === 'True') {

        ////    ///openModalPayment();
        ////    _ToPayModal();
        ////} else {
        ////    savePOS();
        ////}

    }

}
