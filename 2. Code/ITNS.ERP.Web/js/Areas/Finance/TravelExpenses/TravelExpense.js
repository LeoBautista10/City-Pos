'use stric';
$(start);


function start() {
    
    if (dataValues.TicketsId != "") {
        $('#TicketIds').val(JSON.parse(dataValues.TicketsId)).change();

    }

    $("#btnSave").click(btnSaveClick);
    $("#btnGeneric").click(btmSaverSendClick);
    $('#StateOriginId').change(ChangeCitiesOrigin);
    $('#StateDestinationId').change(ChangeCitiesDestination);
    //$('#DestinationId').change(ChangeTickets);
    ChangeCitiesOrigin();
    ChangeCitiesDestination();
    
    $('.TransportId').hide('slow');
    $('.TransportAmount').hide('slow');
    $('.TollboothAmount').hide('slow');
    $('.FoodAmount').hide('slow');
    $('.TaxisAmount').hide('slow');
    $('.ReasonExpensesPurchaseCash').hide('slow');
    $('.CashAmount').hide('slow');
    $('.ReasonExpensesPurchaseCash').hide('slow');
    $('.PerDiemLodging').hide('slow');
    $('.AccommodaAtionmount').change(TransportChange);
    //TransportChange();

    $('.TransportRadio').change(TransportChange);
    TransportChange();

    $('.FoodRadio').change(FoodChange);
    FoodChange();
    $('.TaxisRadio').change(TaxisChange);
    TaxisChange();
    $('.ExpensesPurchaseCashRadio').change(ExpensesPurchaseCashChange);
    ExpensesPurchaseCashChange();
    $('.LodgingRadio').change(LodgingCashChange);
    LodgingCashChange();
    $('#DateDeparture').change(calculateDays);
    $('#DateReturn').change(calculateDays);

    switch (dataValues.Action) {
        case "Create":
            $('#btnGeneric').append('<i class="fas fa-dollar-sign"></i> ' + labels.Request)
            break;
        case "Edit":
            $('.cardAdminTechnicians :input').prop("disabled", true);
            $('.cardAdministration :input').prop("disabled", true);
            $('#btnGeneric').append('<i class="fas fa-dollar-sign"></i> ' + labels.Request)
            break;
        case "Detail":
            $('.infoReadOnly :input').prop("disabled", true);
          
            break;
        case "AdminTechnicians":
            $('.cardGralData :input').prop("disabled", true);
            
            break;
        case "Administration":
            $('.cardGralData :input').prop("disabled", true);
            $('.cardAdminTechnicians :input').prop("disabled", true);
            break;

        case "Reservations":
            $('.cardGralData :input').prop("disabled", true);
            $('.cardAdminTechnicians :input').prop("disabled", true);
            $('.cardAdministration :input').prop("disabled", true);
            break;
        case "TravelAllowance":
            $('.cardGralData :input').prop("disabled", true);
            $('.cardAdminTechnicians :input').prop("disabled", true);
            $('.cardAdministration :input').prop("disabled", true);
            $('.cardReservations :input').prop("disabled", true);
            break;
        case "AddExpenseAccount":
            $('.cardGralData :input').prop("disabled", true);
            $('.cardAdminTechnicians :input').prop("disabled", true);
            $('.cardAdministration :input').prop("disabled", true);
            $('.cardReservations :input').prop("disabled", true);
            $('.cardTravelallowanse :input').prop("disabled", true);
            $('#btnGeneric').html('<i class="fas fa-paper-plane"></i> ' + labels.Send);
            if (dataValues.Status == "TravelExpensesReject") {
                $('.cardTravelExpensesAuthorize :input').prop("disabled", true);
            }
            break;
        case "ExpenseAccountAutorization":
            $('.cardGralData :input').prop("disabled", true);
            $('.cardAdminTechnicians :input').prop("disabled", true);
            $('.cardAdministration :input').prop("disabled", true);
            $('.cardReservations :input').prop("disabled", true);
            $('.cardTravelallowanse :input').prop("disabled", true);
            $('.cardExpenseAccount :input').prop("disabled", true);
            
            break;
        case "AdjustTravelExpense":
            $('.cardGralData :input').prop("disabled", true);
            $('.cardAdminTechnicians :input').prop("disabled", true);
            $('.cardAdministration :input').prop("disabled", true);
            $('.cardReservations :input').prop("disabled", true);
            $('.cardTravelallowanse :input').prop("disabled", true);
            $('.cardExpenseAccount :input').prop("disabled", true);
            break;
  

    }

    $('.cardLogs :input').prop("disabled", false);
    $('#TravelAllowance_File').change(TravelAllowancefileSelected);
    

}

function btnSaveClick() {

    let valid = true
    if (dataValues.Action === "Reservations") {
        let tr_files = $('#dtVoucherFiles>tbody>tr');
        console.warn(tr_files);
        $.each(tr_files, function (index, row) {
            let voucherfile = $(row).find('input[data-voucherfile]').val();
            if (voucherfile === "" || voucherfile === null || voucherfile === undefined) {
                
                let inputToShowInvalid = $(row).find('input[data-voucherfilename]');
                inputToShowInvalid.addClass("input-validation-error");;
                inputToShowInvalid.parent().parent().find("span[data-valmsg-for]").removeClass("field-validation-valid")
                    .addClass("field-validation-error")
                    .text(labels.Required);
                valid = false;
            }

            let typefile = $(row).find('select[data-typefile]');
            let typefileVal = typefile.val();


            if (typefileVal === "" || typefileVal === null || typefileVal === undefined) {
                typefile.addClass("input-validation-error");;
                typefile.parent().find("span[data-valmsg-for]").removeClass("field-validation-valid")
                    .addClass("field-validation-error")
                    .text(labels.Required);
                valid = false;
            }

        });

        if (valid == false)
            return;
    }

    $('#IsRequest').val(false);
    save();
};
function btmSaverSendClick() {
    $('#IsRequest').val(true);
    save();
}
function save() {
    showLoading(labels.processing);
    $('.infoReadOnly :input').prop("disabled", false);
    $("#btnGeneric").hide();
    $("#btnSave").hide();
    $("#FormatForm").submit();
}
function ChangeCitiesOrigin() {

    $('#OriginId').html('');

    var StateId = $('#StateOriginId').val();

    if (StateId === null || StateId === '' || StateId === undefined)
        return;


    var request = $.ajax({
        url: urls.GetCities
        , method: 'POST'
        , data: { StateId: StateId }
        , cache: false
    });


    request.done(function (data) {
        $('#OriginId').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#OriginId').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });

        if (dataValues.Origin !== "") {
            $('#OriginId').val(dataValues.Origin).change();

        }

        //$('#OriginId').val(ids.warehouseLotItem).change();
        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });

}
function ChangeCitiesDestination() {

    $('#DestinationId').html('');

    var StateId = $('#StateDestinationId').val();

    if (StateId === null || StateId === '' || StateId === undefined)
        return;


    var request = $.ajax({
        url: urls.GetCities
        , method: 'POST'
        , data: { StateId: StateId }
        , cache: false
    });


    request.done(function (data) {
        $('#DestinationId').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#DestinationId').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });
        //$('#DestinationId').val(ids.warehouseLotItem).change();

        if (dataValues.Destination !== "") {
            $('#DestinationId').val(dataValues.Destination).change();
     
        }
   

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });

}


function TransportChange() {
    let transportValue = document.querySelector('input[name="Transport"]:checked').value;
    
    if (transportValue === 'True') {
        $('.TransportId').show('slow');
        $('.TransportAmount').show('slow');
        $('.TollboothAmount').show('slow');
    }
    else {
        $('.TransportId').hide('slow');
        $('.TransportAmount').hide('slow');
        $('.TollboothAmount').hide('slow');
    }
}

function FoodChange() {
    let FoodValue = document.querySelector('input[name="Food"]:checked').value;

    if (FoodValue === 'True') {
        $('.FoodAmount').show('slow');
    }
    else {
        $('.FoodAmount').hide('slow');
    }
}

function TaxisChange() {
    let TaxisValue = document.querySelector('input[name="Taxis"]:checked').value;

    if (TaxisValue === 'True') {
        $('.TaxisAmount').show('slow');
    }
    else {
        $('.TaxisAmount').hide('slow');
    }
}

function ExpensesPurchaseCashChange() {
    let ExpensesPurchaseCashValue = document.querySelector('input[name="ExpensesPurchaseCash"]:checked').value;

    if (ExpensesPurchaseCashValue === 'True') {
        $('.ReasonExpensesPurchaseCash').show('slow');
        $('.CashAmount').show('slow');
    }
    else {
        $('.ReasonExpensesPurchaseCash').hide('slow');
        $('.CashAmount').hide('slow');
    }
}

function LodgingCashChange() {
    let LodgingValue = document.querySelector('input[name="Lodging"]:checked').value;

    if (LodgingValue === 'True') {
        $('.PerDiemLodging').show('slow');
        $('.AccommodaAtionmount').show('slow');
    }
    else {
        $('.PerDiemLodging').hide('slow');
        $('.AccommodaAtionmount').hide('slow');
    }
}

function TravelAllowancefileSelected(e) {

    console.warn('si llega');
    let groupInput = $(this).parent().parent().parent().parent();

    showLoading(labels.processing);
    if (!e.target.files) {
        $(groupInput).find('input[data-voucherfilename]').val("");
        hideLoading();
        return;
    }

    if (e.target.files.length === 0) {
        $(groupInput).find('input[data-voucherfilename]').val("");
        hideLoading();
        return;
    }

    var file = e.target.files;
    var fileName = file[0].name;
    var fileExtension = fileName.substring(fileName.lastIndexOf('.') + 1);

    let extensionValid = ['pdf', 'jpg', 'png', 'jpeg'];

    if (!validateImage(fileExtension, extensionValid)) {

        $(groupInput).find('input[data-voucherfilename]').val("");
        $(this).val(null);
        alertModal(labels.error, labels.OnlyFile + ": " + extensionValid.join(','), 'fa fa-times-circle');

    } else {
        $(groupInput).find('input[data-voucherfilename]').val(fileName);
    }
    hideLoading();
}



$(document).ready(function () {
    $('#accommodaAtionmount, #transporAmount,#tollboothAmount , #foodAmount, #taxisAmount ,#cashAmount, #AmountExtra ').on('input', function () {
        var AccommodaAtionmount = parseFloat($('#accommodaAtionmount').val()) || 0;
        var TransporAmount = parseFloat($('#transporAmount').val()) || 0;
        var TollboothAmount = parseFloat($('#tollboothAmount').val()) || 0;
        var FoodAmount = parseFloat($('#foodAmount').val()) || 0;
        var TaxisAmount = parseFloat($('#taxisAmount').val()) || 0;
        var CashAmount = parseFloat($('#cashAmount').val()) || 0;
        var ExtraAmount = parseFloat($('#AmountExtra').val()) || 0;

        var total = AccommodaAtionmount + TransporAmount + TollboothAmount + FoodAmount + TaxisAmount + CashAmount;
        $('#totalDepositAmount').val(total.toFixed(2));
        var totals = total + ExtraAmount;

        $('#TotalProyecto').val(totals.toFixed(2));
    });
});

//function changeUnitPrice(e) {
//    var value = e.currentTarget.value;

//    if (value !== undefined) {
//        if ($.isNumeric(value)) {
//            if (parseFloat(value) < 0) {
//                e.currentTarget.value = 0;
//            }
//        } else {
//            e.currentTarget.value = ''; // Limpiar el campo si no es un número
//        }
//    }
//}



function validateInput(event) {
    var key = event.key;
    var allowedKeys = ['Backspace', 'ArrowLeft', 'ArrowRight', 'Delete']; // Teclas permitidas: retroceso, flecha izquierda, flecha derecha, suprimir

    // Comprobar si la tecla está en el arreglo de teclas permitidas o si es un número
    if (allowedKeys.indexOf(key) === -1 && (isNaN(Number(key)) || key === ' ')) {
        event.preventDefault();
    }
}

//function changeUnitPrice(e) {
//    var value = e.currentTarget.value;

//    if (value !== undefined) {
//        if ($.isNumeric(value)) {
//            if (parseFloat(value) > 0) {
//                // Mantener el valor si es mayor que cero
//                // No es necesario hacer nada en este caso
//            } else {
//                // Establecer en cero si es menor o igual a cero
//                e.currentTarget.value = 0;
//            }
//        } else {
//            e.currentTarget.value = ''; // Limpiar el campo si no es un número
//        }
//    }
//}

//function changeUnitPrice(e) {
//    var value = e.currentTarget.value;

//    if (value !== undefined) {
//        if (!isNaN(value) && parseFloat(value) > 0) {
//            // Mantener el valor si es mayor que cero
//            // No es necesario hacer nada en este caso
//        } else {
//            // Establecer en cero si es menor o igual a cero o no es un número
//            e.currentTarget.value = '0';
//        }
//    }
//}

function calculateDays() {
    let startDate = $('#DateDeparture').val();
    let endDate = $('#DateReturn').val();

    if (startDate != undefined && startDate !== null && startDate !== "" && endDate !== undefined&& endDate !== null && endDate !== "") {
     

        const diffInMs = new Date(endDate) - new Date(startDate)
        const diffInDays = diffInMs / (1000 * 60 * 60 * 24);
        if (diffInDays >= 1)
            $("#TravelDays").val(diffInDays)
        else
            $("#TravelDays").val(1)
        
    }
}