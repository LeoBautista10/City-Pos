
function ValidaDiscountByFInancial() {

    let Apply = true;
 
    let Cat_CustomerId = $('#Cat_CustomerId').val();
    let trs = $('#dtPOSItems>tbody>tr');

    if ( !Cat_CustomerId || trs.length == 0)
        Apply = false;

    return Apply;

}

function GetDiscountByFinancial(_downPaymentAmount) {
    showLoading(labels.processing);
    return new Promise((resolve, reject) => {

        if (ValidaDiscountByFInancial() === false) {
            resolve(false);
            return;
        }

        let SalesWithin_Soriana = $('#SalesWithin_Soriana').val();
        if (SalesWithin_Soriana === 'true' || SalesWithin_Soriana === 'True' || SalesWithin_Soriana == true)
            resolve(false);

       



        let BranchOfficeId = $('#BranchOfficeId').val();
        let Cat_CustomerId = $('#Cat_CustomerId').val();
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


       

        let _token = getToken();
        var request = $.ajax({
            url: urls.GetDiscountsAndPromotions
            , method: 'POST'
            , data: {
                __RequestVerificationToken: _token,
                Financial: FinancialCompanyId.value,
                DownPaymentAmount: _downPaymentAmount,
                BranchOfficeId: BranchOfficeId,
                CustomerId: Cat_CustomerId,
                ItemsTOSale: items,
                
            }
            , cache: false
        });
        request.done(function (data) {
            resolve(data);
        });
        request.fail(function (jqXHR, textStatus) {
            reject(textStatus);
        });
    });

}

function selectADiscountByFinancial(inputOptions) {

    Swal.fire({
        title: "Seleccione una opción",
        allowOutsideClick: false,
        allowEscapeKey: false,
        input: "radio",
        inputOptions,
        inputValidator: (value) => {
            if (!value) {
                return "Favor de seleccionar una opción!";
            }
        }
    }).then(function (SelectOption) {



        switch (SelectOption.value) {
            case "Offers":
                SearchSpecialOffers(null, true);
                break;
            case "Coupon":
                $('#GenerateCoupon').val(true);
                PercentageDiscountByCoupon = false;



                let liDatas1 = $('#lisGrpPayments>li');
                $.each(liDatas1, function (index, liData) {
                    let itscounpon = $(liData).find('input[data-itscounpon]').val();
                    if (itscounpon === true || itscounpon === 'True' || itscounpon === 'true') {
                        $(liData).find('input[data-modalpay]').prop('checked', false);//.trigger('change');
                        $(liData).find('input[data-modalpay]').prop('disabled', false);


                        $(liData).find('input[data-modalpaymentamount]').val(0).trigger('change');
                        $(liData).find('input[data-generatecoupon]').val(false);



                    }
                })
                //openModalPayment();

                break;
            case "PercentageDiscount":
                PercentageDiscountByCoupon = true;
                $('#GenerateCoupon').val(false);
                let liDatas = $('#lisGrpPayments>li');
                $.each(liDatas, function (index, liData) {
                    let itscounpon = $(liData).find('input[data-itscounpon]').val();
                    if (itscounpon === true || itscounpon === 'True' || itscounpon === 'true') {
                        $(liData).find('input[data-modalpay]').prop('checked', true);//.trigger('change');
                        $(liData).find('input[data-modalpay]').prop('disabled', true);
                        var amountToDiscount = ((data.PercentageDiscount / 100) * montoEnganche).toFixed(2);
                        if (amountToDiscount > 0) {
                            $(liData).find('input[data-modalpaymentamount]').val(amountToDiscount).trigger('change');

                            $(liData).find('input[data-modalpaymentamount]').prop('disabled', true);
                            $(liData).find('input[data-modalreference]').prop('disabled', true);
                            $(liData).find('input[data-voucherfile]').prop('disabled', true);
                            $(liData).find('select[data-returnposid]').prop('disabled', true);
                            $(liData).find('input[data-generatecoupon]').val(true);

                        }

                        //$(liData).find('input[data-modalpay]').prop('checked', false).trigger('change');

                        return true;
                    }
                });
                //openModalPayment();
                

                break;

        }
    });
}