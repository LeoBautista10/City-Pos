'use strict';
$(start);

function start() {
    $('#PO_PurchaseOrderId').html('');
    $('#PIC_PickingListId').html('');

    $('.AppliesToPO').hide();
    $('.AppliesToSale').hide();
    $('.AppliesTo').change(AppliesToChange);
    AppliesToChange();

    $('#btnSave').click(save)
    $('#Cat_ProviderId').change(getPosByProvider);
    $('#CustomerId').change(getSalesByCustomer);

    

    switch (dataValues.Action) {
        case "Create":
            $('.disabled-link').removeClass('disabled-link');
            break;
        case "Detail":
            $('#ValeForm :input').prop('disabled', true);
            break;
        case "Authorize":
            $('#ValeForm :input').prop('disabled', true);
            $('.CardAuthorization :input').prop('disabled', false);
            $('.disabled-link').removeClass('disabled-link');
            break;
        case "Assign":
            $('#ValeForm :input').prop('disabled', true);
            $('.AppliesToFKs :input').prop('disabled', false);
            break;

    }

    $('#btn_DeleteCofirm').click(ImageDelete);

}

function save() {
    showLoading(labels.processing);
    $('#ValeForm :input').prop('disabled', false);
    $('#btnSave').hide();
    $('#ValeForm').submit();
}

function AppliesToChange() {
    var data = $('input[name="AppliesTo"]:checked').val();

   

    switch (data) {
        case "SaleOrder":
            $('.AppliesToSale').show('slow');
            $('.AppliesToPO').hide();
            break;
        case "PurchaseOrder":
            $('.AppliesToPO').show('slow');
            $('.AppliesToSale').hide();
            break;
        case "None":
            $('.AppliesToSale').hide();
            $('.AppliesToPO').hide();
            break;
    }
  
        
}

function getPosByProvider() {

    let providerId = $('#Cat_ProviderId').val();

    if (!providerId)
        return;


    showLoading(labels.processing);

    $('#PO_PurchaseOrderId').html('');

    var request = $.ajax({
        url: urls.GetPosByProvider
        , method: "POST"
        , data: { Cat_ProviderId: providerId }
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        if (data) {

        

            $('#PO_PurchaseOrderId').append($('<option>', {
                value: ""
                , text: labels.select
            }));

            $.each(data, function (i, item) {
                $('#PO_PurchaseOrderId').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });

        } else {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.anUnexpectedError,
                timer: 2000,
            });

        }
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

function getSalesByCustomer() {


    $('#PIC_PickingListId').html('');

    let _customerId = $('#CustomerId').val();

    if (!_customerId)
        return;

    var request = $.ajax({
        url: urls.GetPickingLisByCustomer
        , method: "POST"
        , data: { CustomerId: _customerId }
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        if (data) {

            $('#PIC_PickingListId').append($('<option>', {
                value: ""
                , text: labels.select
            }));

            $.each(data, function (i, item) {
                $('#PIC_PickingListId').append($('<option>', {
                    value: item.Value
                    , text: item.Text
                }));
            });

        } 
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

function OpenModalConfirmDelete(Id) {
    $('#IdDeleteImage').val(Id);
    $('#modalQuestionDeleteIMG').appendTo('body').modal('show');

}

function ImageDelete() {

    var Id = $('#IdDeleteImage').val();

    if (Id == null || Id == "")
        return;
    $('#modalQuestionDeleteIMG').appendTo('body').modal('hide');




    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.DeleteImage
        , method: 'POST'
        , cache: false
        , data: { Id: Id }
    });

    request.done(function (data) {
        if (data === 0) {
            alert(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }
        hideLoading();

        alertModal(labels.successfullyProcessed, labels.successfullyProcessed, 'far fa-check-circle');
        location.reload();



    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Alert(labels.failConnectServer, "error");
    });
}


