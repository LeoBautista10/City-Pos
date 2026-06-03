'use strict';
$(start);

var carrierExternal = false;
function start() {
    $("#btnSearch").click(search);
    $('#ProviderTransitId').change(validateInterCarrier);
    $('#modalBtnSend').click(modalBtnSendClick);

    $("#modalBtnNew").click(saveTracking);
    
    
}


function search(){
    showLoading(labels.processing);
    $("#btnSearch").hide();
    $("#WarehousesForm").submit();
};

$("#btnNew").click(function () {
    $("#TypeMassTransfer").val('').trigger('change');
    $('#ModalNew').appendTo('body').modal('show');
});


function SendTrans(id) {
    $("#TransferId").val(id)
    $("#ProviderTransitId").val('').trigger('change');
    $("#TrackingNumber").val('');
    $('.ColTransferInvoice').hide();
    $('#ModalSend').appendTo('body').modal('show');
}

function DeleteTrans(id) {
    $("#TransferId").val(id)
    Swal.fire({
        title: "Cancelar transacción",
        confirmButtonText: "Si",
        showDenyButton: true,
        denyButtonText: "No",
        html: labels.CancelCXPMessage,
        allowOutsideClick: false
    }).then((result) => {
        if (result.isConfirmed) {
            DeleteMov();
        }
    })
}


function DeleteMov() {
    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.DeleteTrans
        , method: 'POST'
        , data: { Id: $("#TransferId").val() }
        , cache: false
        , async: false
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
        search();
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
    request.always(function (jqXHR, textStatus) {
        hideLoading();
    });
}

function modalBtnSendClick() {
    

   

    let TrackingNumber = $("#TrackingNumber").val();
    let ProviderTransitId = $("#ProviderTransitId").val();
    let RequireInvoiceTraslate = $('input[name="TransferInvoice"]:checked').val();
    if (carrierExternal === false)
        RequireInvoiceTraslate = false;

    let TransferId=$("#TransferId").val();
    if (TrackingNumber === '' || ProviderTransitId === '') {
        Swal.fire({
            icon: "error",
            title: labels.FieldsMarkedWithAnAsteriskAreRequired,
            html: labels.FieldsMarkedWithAnAsteriskAreRequired,
            timer: 2000,
        });
        return;
    }

    showLoading(labels.processing);
    saveNewTracking(TransferId, TrackingNumber, ProviderTransitId, RequireInvoiceTraslate).then((response) => {
        hideLoading();

        if (response === 0) {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.anUnexpectedError,
                timer: 2000,
            });
            return;
        }
        if (RequireInvoiceTraslate === true || RequireInvoiceTraslate === 'True' || RequireInvoiceTraslate==='true') {
            showLoading(labels.processing);
            window.location.href = `${urls.InvoiceTraslate}?TransferId=${TransferId}`;
        } else {
            $("#btnSearch").click();
        }

        
        


    }).catch((e) => {
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.anUnexpectedError,
            timer: 2000,
        });
    });
}

function saveNewTracking(TransferId, TrackingNumber, ProviderTransitId, RequireInvoiceTraslate) {

    return new Promise((resolve, reject) => {
        var request = $.ajax({
            url: urls.SetTrackingNumber
            , method: 'POST'
            , data: {
                Id: TransferId,
                TrackingNumber,
                ProviderTransitId,
                RequireInvoiceTraslate
            }
            , cache: false
            , async: false
        });
        
        request.done(function (data) {
            resolve(data);
            //if (data === 0) {
            //    hideLoading();
            //    Swal.fire({
            //        icon: "error",
            //        title: "Oops...",
            //        html: labels.anUnexpectedError,
            //        timer: 2000,
            //    });

            //    return;
            //}
            //$("#btnSearch").click();
        });

        request.fail(function (jqXHR, textStatus) {
            reject(textStatus);
            //hideLoading();
            //Swal.fire({
            //    icon: "error",
            //    title: "Oops...",
            //    html: labels.failConnectServer,
            //    timer: 2000,
            //});
        });

    });
       
     
  
}

function saveTracking() {
    if ($("#TypeMassTransfer").val() != '') {
        window.open(urls.Create + "?type=" + $("#TypeMassTransfer").val(), "_self");
    }
}

function FolioPrefix(a, b) {
    if (getNumbersInString(a) < getNumbersInString(b)) return -1;
    if (getNumbersInString(a) > getNumbersInString(b)) return 1;
    return 0;
}

function getNumbersInString(string) {
    var tmp = string.split("");
    var map = tmp.map(function (current) {
        if (!isNaN(parseInt(current))) {
            return current;
        }
    });
    var numbers = map.filter(function (value) {
        return value != undefined;
    });
    var number = "";
    $.each(numbers, function (index, value) {
        number += value;
    });
    return parseInt(number);
}


function validateInterCarrier() {

    let ProviderTransitId = $('#ProviderTransitId').val();

    if (ProviderTransitId === null || ProviderTransitId === "" || ProviderTransitId === undefined)
        return;

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetValidateInterCarrier
        , method: 'POST'
        , data: { ProviderId: ProviderTransitId }
        , cache: false
        , async: false
    });

    request.done(function (data) {
        if (data === 0) {
          //  hideLoading();
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.anUnexpectedError,
                timer: 2000,
            });

            return;
        }

        //$('#TransferInvoiceN').prop('checked', true);

        if (data === true) {
            carrierExternal = true;
            $('.ColTransferInvoice').show('slow')
        } else {
            carrierExternal = false;
            $('.ColTransferInvoice').hide('slow');
        }
        
    });

    request.fail(function (jqXHR, textStatus) {
        //hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.failConnectServer,
            timer: 2000,
        });
    });
    request.always(function (jqXHR, textStatus) {
        hideLoading();
    });
}

function OpenModalInvoiceTransfer() {

}


function ReleaseReservedMsj(id) {
    $("#TransferId").val(id)
    Swal.fire({
        title: "¿Desea liberar la transferencia?",
        confirmButtonText: "Si",
        showDenyButton: true,
        denyButtonText: "No",
        html: "",
        allowOutsideClick: false
    }).then((result) => {
        if (result.isConfirmed) {
            ReleaseReserved();
        }
    })
}


function ReleaseReserved(Id) {
    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.ReleaseReserved
        , method: 'POST'
        , data: { Id: $("#TransferId").val() }
        , cache: false
        , async: false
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
        $("#btnSearch").click();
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
    request.always(function (jqXHR, textStatus) {
        hideLoading();
    });
}