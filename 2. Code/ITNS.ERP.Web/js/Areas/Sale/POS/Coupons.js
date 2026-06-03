'use stric';
$(start);


function start() {
    $('.validateCoupon').change(CouponChange);
}

function SetCodeCoupon(Code) {
    let PaymentsList = $('#lisGrpPayments>li');
    try {
        $.each(PaymentsList, function (index, liData) {
            let itscounpon = $(liData).find('input[data-itscounpon]').val();
            if (itscounpon === true || itscounpon === 'True' || itscounpon === 'true') {
                $(liData).find('input[data-modalpay]').prop('checked', true);//.trigger('change');
                $(liData).find('input[data-modalpay]').prop('disabled', true);
                $(liData).find('input[data-modalreference]').val(Code).trigger('change');

                //$(liData).find('input[data-modalpaymentamount]').val(amountToDiscount).trigger('change');

                //$(liData).find('input[data-modalpaymentamount]').prop('disabled', true);

                //$(liData).find('input[data-voucherfile]').prop('disabled', true);
                $(liData).find('select[data-returnposid]').prop('disabled', true);
                //$(liData).find('input[data-generatecoupon]').val(true);



                //$(liData).find('input[data-modalpay]').prop('checked', false).trigger('change');

                return true;
            }
        });
    } catch (e) {
        console.warn(e);
    }
}
function GenerateCoupon(DiscountOrCoupon, DownPaymentAmount) {//Discount=true

    return new Promise((resolve, reject) => {
        let _token = getToken();
        var request = $.ajax({
            url: urls.GenerateCoupon
            , method: 'POST'
            , data: {
                __RequestVerificationToken: _token,
                DiscountOrCoupon,
                DownPaymentAmount
            }
            , cache: false
        });


        request.done(function (data) {
            resolve(data);
        });
        request.fail(function (jqXHR, textStatus) {
            reject(textStatus);
        });
    })

  
}

function CouponChange(e) {
    let Coupon = $('.validateCoupon').val();
    $('.couponid').val("");
    let BranchOfficeId = $('#BranchOfficeId').val();
    let totalToPay = getSubtotalRows();
    let RetailTypeSaleId = $('#RetailTypeSaleId').val();

    if (Coupon != undefined && Coupon != null && Coupon != "" && Coupon.length>=10) {
        
            showLoading(labels.processing);
        ValidateCoupon(Coupon, BranchOfficeId, totalToPay, RetailTypeSaleId).then((data) => {
            let liData = $(this).parent().parent().parent();
            if (data === 0 || data === -1 || data === 1) {
                

           
                //$(liData).find('input[data-modalpay]').prop('checked', false);//.trigger('change');
                $(liData).find('input[data-couponid]').val("");
                $(liData).find('input.validateCoupon').addClass("input-validation-error");


                $(liData).find('input.validateCoupon')
                    .parent()
                    .find('span.field-validation-valid')
                     .text("Cupon invalido")
                    .addClass('field-validation-error')
                    .removeClass("field-validation-valid");

                

                $(liData).find('input.modalPaymentAmount').val("").trigger('change');
                $(liData).find('input.modalPaymentAmount').prop('disabled', true);
                    return;
            }
            $(liData).find('input.validateCoupon').removeClass("input-validation-error");

                let liDatas = $('#lisGrpPayments>li');
                $.each(liDatas, function (index, liData) {
                    let itscounpon = $(liData).find('input[data-itscounpon]').val();
                    if (itscounpon === true || itscounpon === 'True' || itscounpon === 'true') {
                        
                   /*     $(liData).find('input[data-modalpay]').prop('disabled', true);*/
                        var amountToDiscount = data.Amount.toFixed(2);
                        if (amountToDiscount > 0) {
                            $(liData).find('input[data-modalpay]').prop('checked', true);//.trigger('change');
                            $(liData).find('input[data-couponid]').val(data.Id);
                            $(liData).find('input[data-modalpaymentamount]').val(amountToDiscount).trigger('change');

                            $(liData).find('input[data-modalpaymentamount]').prop('disabled', true);
                            //$(liData).find('input[data-modalreference]').prop('disabled', true);
                            //$(liData).find('input[data-voucherfile]').prop('disabled', true);
                            $(liData).find('select[data-returnposid]').prop('disabled', true);
                            $(liData).find('input[data-generatecoupon]').val(false);
                        }
                    }
                });



            }).finally(() => {
                hideLoading();
            });
    }

    

}

function ValidateCoupon(Coupon, BranchOfficeId, TotalSale, Retail_TypeSaleId) {

    return new Promise((resolve, reject) => {
        let _token = getToken();
        var request = $.ajax({
            url: urls.ValidateCoupon
            , method: 'POST'
            , data: {
                __RequestVerificationToken: _token,
                Coupon,
                BranchOfficeId,
                TotalSale,
                Retail_TypeSaleId
            }
            , cache: false
        });


        request.done(function (data) {
            resolve(data);
        });
        request.fail(function (jqXHR, textStatus) {
            reject(textStatus);
        });
    })


}

function GenerateCouponByFinmancialSale(_downPaymentAmount, PhoneNumber_Customer, channelToSendNontifications="") {//Discount=true

    showLoading(labels.processing);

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

    

 

    return new Promise((resolve, reject) => {
        let _token = getToken();
        var request = $.ajax({
            url: urls.GenerateCouponByFinancial_Sale
            , method: 'POST'
            , data: {
                __RequestVerificationToken: _token,
                Financial: FinancialCompanyId.value,
                DownPaymentAmount: _downPaymentAmount,
                BranchOfficeId: BranchOfficeId,
                CustomerId: Cat_CustomerId,
                ItemsTOSale: items,
                PhoneNumber_Customer: PhoneNumber_Customer,
                channelToSendNontifications
            }
            , cache: false
        });


        request.done(function (data) {
            resolve(data);
        });
        request.fail(function (jqXHR, textStatus) {
            reject(textStatus);
        });
    })


}
