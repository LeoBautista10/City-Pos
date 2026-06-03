function ProcessingItemsDeault() {
    var tbody = $('#dtPOSItems>tbody');
    var html = "";

    $.each(DefaultItemsId, function (ix, itemId) {



        let emptyArray = ItemsInBranch.filter(data => {
            return data.ItemId == itemId;
        })

        if (emptyArray != "" && emptyArray !== null && emptyArray !== undefined) {


            let indexTb = tbody.children().length;

            $.each(emptyArray, function (index, itemData) {

                let price = 0;
                if (dataValues.action == "Create") {
                    let PendingP = $('#AmountPendingPayment').val();

                    if (PendingP !== "" && PendingP !== null && PendingP !== undefined) {
                        price = parseFloat(PendingP);
                    }
                } else {
                    price = parseFloat(itemData.Price);
                }


                let IsSerial = (itemData.Group === "Series");
                let existence = parseFloat(itemData.Existence);
                let itemId = itemData.ItemId;
                let itemName = itemData.Name;
                let lotIdorLotItemId = itemData.Id;

                html += itemRowHtml(
                    indexTb,
                    lotIdorLotItemId,
                    itemId,
                    itemName,
                    IsSerial,
                    existence,
                    1,
                    price,
                    price,
                );


            });




        }

    });


    $(html).appendTo(tbody);
    $('.PosItemDeleteRow').click(removeRowTbPoItems);
    numeric();
    integer();
    $('.Quantity').change(quantityChange);
    $('.Price').change(priceChange);
    subtotalRows();
    enabledDisabledBtnSave();
    hideLoading();
    Set_CT_Operation_Type();
}

function ProcessingItemsFee() {

    var tbody = $('#dtPOSItems>tbody>tr :input.itemid');
    let ExistAnyFee = false;
    $.each(ItemsFeeId, function (ix, ItemFee) {

        let ItemFeeInput = tbody.filter(function () { return parseInt(this.value) === parseInt(ItemFee.ItemFeeId) });

        if (ItemFeeInput !== undefined && ItemFeeInput !== "" && ItemFeeInput !== null && ItemFeeInput.length>0) {
            ExistAnyFee = true;
            return;
        }

    });

    if (ExistAnyFee === true)
        return;

    var tbody = $('#dtPOSItems>tbody');
    var html = "";

    $.each(ItemsFeeId, function (ix, ItemFee) {



        let emptyArray = ItemsInBranch.filter(data => {
            return data.ItemId == ItemFee.ItemFeeId;
        })

        if (emptyArray != "" && emptyArray !== null && emptyArray !== undefined) {


            let indexTb = tbody.children().length;

            $.each(emptyArray, function (index, itemData) {

                let price = parseFloat(ItemFee.AmountTransaccionFee);


                let IsSerial = (itemData.Group === "Series");
                let existence = 1;
                let itemId = itemData.ItemId;
                let itemName = itemData.Name;
                let lotIdorLotItemId = itemData.Id;

                html += itemRowHtml(
                    indexTb,
                    lotIdorLotItemId,
                    itemId,
                    itemName,
                    IsSerial,
                    existence,
                    1,
                    price,
                    price, "",
                    false,
                    [],
                    false,
                    false

                );


            });




        }

    });


    $(html).appendTo(tbody);
    //$('.PosItemDeleteRow').click(removeRowTbPoItems);
    numeric();
    integer();
    $('.Quantity').change(quantityChange);
    $('.Price').change(priceChange);
    subtotalRows();
    enabledDisabledBtnSave();
    hideLoading();
}


function RemoveItemsFee() {
    if (ItemsFeeId.length == 0)
        return;

    var tbody = $('#dtPOSItems>tbody>tr :input.itemid');
    
    $.each(ItemsFeeId, function (ix, ItemFee) {

        let ItemFeeInput = tbody.filter(function () { return parseInt(this.value) === parseInt(ItemFee.ItemFeeId) });

        if (ItemFeeInput !== undefined && ItemFeeInput !== "" && ItemFeeInput !== null && ItemFeeInput.length>0) {
            let tr = $(ItemFeeInput).parent().parent();
            tr.remove();
            recalculeIndexdtPOSItems();
            
        }

    });

}