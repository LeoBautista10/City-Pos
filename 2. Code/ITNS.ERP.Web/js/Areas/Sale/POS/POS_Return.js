'use stric';
$(start);


function start() {
    
    $('.QuantityReturn ').change(quantityReturnChange);
    $('.ReturnPOSId').change(returnPOSIdChnage);
}

function quantityReturnChange(e) {

    let value = $(this).val();
    if (value === '' || value === null || value === undefined)
        return;

    let tr = $(this).parent().parent();

    let quantitySold = $(tr).find('input[data-quantity]').val();

    if (quantitySold === null || quantitySold === '' || quantitySold === undefined) {
        $(this).val(0);
        return;
    }

    if (parseInt(quantitySold) < parseInt(value)) {
        $(this).val('');

        Swal.fire({
            icon: "error",
            title: "Oops...",
            text: labels.ErrorQuantityexceedsReturn

        });

        return;
    }


   

}

function returnPOSIdChnage(e) {
    let posIdReturn = $(this).val();

    let liData= $(this).parent().parent().parent();
    let branchOfficeId = $('#BranchOfficeId').val();
    if (posIdReturn == null || posIdReturn == undefined || posIdReturn === "" || branchOfficeId == null || branchOfficeId === undefined || branchOfficeId==="")
        return;

    showLoading(labels.processing);
    let _token = getToken();
    var request = $.ajax({
        url: urls.GetAmounFolioReturn
        , method: 'POST'
        , data: {
            __RequestVerificationToken: _token,
            ReturnedPosId: posIdReturn,
            BranchOfficeId: branchOfficeId
        }
        , cache: false
    });


    request.done(function (data) {


        if (data === 0) {
            hideLoading();
            return;
        }
        liData.find('input.modalPaymentAmount').val(data);
        enableDisableBtnSavePaymentModal();
        modalPaymentAmountChange();
        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();

    });

}