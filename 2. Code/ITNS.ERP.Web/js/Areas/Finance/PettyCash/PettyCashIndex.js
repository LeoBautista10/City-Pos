'use stric';

//const { element } = require("angular");

$(start);

function start() {
    $('#btnSearch').click(search);
    $('#DepositReceiptFile').change(selectFile);
    $('.DepositCheck').change(DepositCheckChange);

}

function search() {
    showLoading(labels.processing);
    $('#btnSearch').hide();
    $('#PettyCashFrm').submit();
}

///Deposito a Caja Chica
function openModalDepositToPettyCash(Folio, Manager, PettyCashId, AnyMovement) {
     
    $('#TransacDetail').hide();
    $('#ModalDespositToPettyCashId').val(PettyCashId);
    $('#ModalDespositToPettyCash_FolioBox').val(Folio);
    $('#ModalDespositToPettyCash_ResponsibleUser').val(Manager);
    if (AnyMovement === true || AnyMovement === 'true' || AnyMovement === 'True') {
        $('.InitialDeposit').hide();
        document.getElementById('Replenishment').checked = true;
        $('#Replenishment').change();
    }
    else {
        $('.InitialDeposit').show();
        $("#InitialDeposit").css("display", "");
        document.getElementById("InitialDeposit").checked = true;
    }
    
    $('#modalDespositToPettyCash').appendTo('body').modal('show');
}
 
function saveDespositToPettyCash() {

    if (!validateDesposit())
        return;

    const formData = new FormData();
    let PettyCashId = $('#ModalDespositToPettyCashId').val();
    let OriginBankId = $('#OriginBankId').val();
    let Amount = $('#ModalDespositToPettyCash_Amount').val();
    let Comments = $('#ModalDespositToPettyCash_Comments').val();
    let DepositDestination = $('input[name="DepositDestination"]:checked').val();
    let DepositReceiptFile = $('#DepositReceiptFile')[0].files[0];
    let DateBank = $('#DateBank').val();
    var list = []; 
    $.each($("#dtTransacDetail").bootstrapTable('getSelections'), function (i, item) {
        console.log(item.Id);
        list.push(item.Id); 
    });

    let ListAut = list;
     
    formData.append("__RequestVerificationToken", getToken());
    formData.append("OriginBankId", OriginBankId);
    formData.append("PettyCashId", PettyCashId);
    formData.append("DepositDestination", DepositDestination);
    formData.append("DepositAmount", Amount);
    formData.append("Comments", Comments);
    formData.append("ReceiptFile", DepositReceiptFile);
    formData.append("DateBank", DateBank);
    formData.append("ListAut", ListAut);

    
    showLoading(labels.processing);
    
    var request = $.ajax({
        url: urls.PettyCashDeposit
        , method: 'POST'
        , data: formData
        , cache: false
        , processData: false
        , contentType: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fas fa-exclamation-circle');
            hideLoading();
            return;
        }
        else {
            window.open(urls.CPDetail + data, 'name');
        }
        hideLoading();
        alertModal("Ok", labels.SuccessfullyProcessed, 'far fa-check-circle');
        setTimeout(function () {
           
            search();
        }, 500);
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fas fa-exclamation-circle');
    });

}

function validateDesposit() {
    let valid = true;
     
    let OriginIBankd = $('#OriginBankId').val();
    if (OriginIBankd == null || OriginIBankd === "" || OriginIBankd === undefined) {
        valid = false;
        InputValidError("OriginBankId", true);
    } else {
        InputValidError("OriginBankId", false);
    }

    let Amount = $('#ModalDespositToPettyCash_Amount').val();
    if (Amount === "" || Amount === null || Amount === undefined) {
        valid = false;
        InputValidError("ModalDespositToPettyCash_Amount", true);
    } else {
        InputValidError("ModalDespositToPettyCash_Amount", false);

    }
     
    let DateBank = $('#DateBank').val();
    if (DateBank === "" || DateBank === null || DateBank === undefined) {
        valid = false;
        InputValidError("ModalDespositToPettyCash_DateBank", true);
    } else {
        InputValidError("ModalDespositToPettyCash_DateBank", false);

    }

    let DepositReceiptFile = $('#DepositReceiptFile')[0].files[0];
    if (DepositReceiptFile === null || DepositReceiptFile == "" || DepositReceiptFile === undefined) {
        valid = false;
        InputValidError('DepositReceiptFile', true);
    } else
        InputValidError('DepositReceiptFile', false);

    return valid;
}



$('#Replenishment,#LimitIncrease,#InitialDeposit').change(function () {
     
    if ($('#Replenishment').is(':checked')) {
        $('#TransacDetail').show();
        LoadAutPettyCash();
    }
    else {
        $('#TransacDetail').hide(); }

});


function LoadAutPettyCash() {

    let _token = getToken();
    var request = $.ajax({
        url: urls.LoadAutPettyCash
         , method: 'POST'
        , data: { PettyCashId: $('#ModalDespositToPettyCashId').val() }
        , cache: false
    });

    request.done(function (data) {
        $('#dtTransacDetail').bootstrapTable('load', data);
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fas fa-exclamation-circle');
    });

}

///Reembolso a Caja Chica
function openModalRefoundToPettyCash(Folio, Manager, PettyCashId, AnyMovement) {

    $('#ModalRefoundToPettyCashId').val(PettyCashId);
    $('#ModalRefoundToPettyCash_FolioBox').val(Folio);
    $('#ModalRefoundToPettyCash_ResponsibleUser').val(Manager);
    if (AnyMovement === true || AnyMovement === 'true' || AnyMovement === 'True') {
        $('.InitialDeposit').hide();
        document.getElementById('Replenishment').checked = true;
    }
    else {
        $('.InitialDeposit').show();
        $("#InitialDeposit").css("display", "");
        document.getElementById("InitialDeposit").checked = true;
    }

    $('#ModalRefoundToPettyCash').appendTo('body').modal('show');
}

function saveRefoundToPettyCash() {

    if (!validateRefound())
        return;

    const formData = new FormData();
    let PettyCashId = $('#ModalRefoundToPettyCashId').val();
    let DestinyBankId = $('#DestinyBankId').val();
    let Amount = $('#ModalRefoundToPettyCash_Amount').val();
    let Comments = $('#ModalRefoundToPettyCash_Comments').val();
    let RefoundReceiptFile = $('#RefoundReceiptFile')[0].files[0];
    let DateBank = $('#DateBankRefound').val();

    formData.append("__RequestVerificationToken", getToken());
    formData.append("DestinyBankId", DestinyBankId);
    formData.append("PettyCashId", PettyCashId); 
    formData.append("Amount", Amount);
    formData.append("Comments", Comments);
    formData.append("ReceiptFile", RefoundReceiptFile);
    formData.append("DateBank", DateBank);


    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.PettyCashRefund
        , method: 'POST'
        , data: formData
        , cache: false
        , processData: false
        , contentType: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fas fa-exclamation-circle');
            hideLoading();
            return;
        }
        else {
            window.open(urls.CPDetail + data, 'name');
        }
        hideLoading();
        alertModal("Ok", labels.SuccessfullyProcessed, 'far fa-check-circle');
        setTimeout(function () {

            search();
        }, 500);
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fas fa-exclamation-circle');
    });

}

function validateRefound() {
    let valid = true;


    let OriginIBankd = $('#DestinyBankId').val();
    if (OriginIBankd == null || OriginIBankd === "" || OriginIBankd === undefined) {
        valid = false;
        InputValidError("DestinyBankId", true);
    } else {
        InputValidError("DestinyBankId", false);
    }

    let Amount = $('#ModalRefoundToPettyCash_Amount').val();
    if (Amount === "" || Amount === null || Amount === undefined) {
        valid = false;
        InputValidError("ModalRefoundToPettyCash_Amount", true);
    } else {
        InputValidError("ModalRefoundToPettyCash_Amount", false);

    } 

    let DateBank = $('#DateBankRefound').val();
    if (DateBank === "" || DateBank === null || DateBank === undefined) {
        valid = false;
        InputValidError("ModalRefoundToPettyCash_DateBank", true);
    } else {
        InputValidError("ModalRefoundToPettyCash_DateBank", false);

    }

    let DepositReceiptFile = $('#RefoundReceiptFile')[0].files[0];
    if (DepositReceiptFile === null || DepositReceiptFile == "" || DepositReceiptFile === undefined) {
        valid = false;
        InputValidError('RefoundReceiptFile', true);
    } else
        InputValidError('RefoundReceiptFile', false);

    return valid;
}


function InputValidError(input, error) {
    if (error === true) {
        $('#' + input + '_Error').addClass("field-validation-error")
        $('#' + input + '_Error').removeClass("field-validation-valid")
    } else {
        $('#' + input + '_Error').removeClass("field-validation-error")
        $('#' + input + '_Error').addClass("field-validation-valid")
    }
    
}

function openModalModifiedLimit(PettyCashId) {
    if (PettyCashId === null || PettyCashId === "")
        return;

    showLoading(labels.processing);
    let _token = getToken();

    var request = $.ajax({
        url: urls.GetDataPettyCashById
        , method: 'POST'
        , data: {
            __RequestVerificationToken: _token,
            PettyCashId: PettyCashId
        }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            Alert(labels.anUnexpectedError, "error");
            hideLoading();
            return;
        }
        $('#Modal_Id').val(PettyCashId);
        $('#FolioBox').val(data.Code);
        $('#Limit').val(data.CreditLimit);
        $('#ResponsibleUser').val(data.FullName);
        $('#modalModifyPettyCashLimit').appendTo('body').modal('show');
        
        hideLoading();

    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Alert(labels.failConnectServer, "error");
    });
    
}

function saveModifiedLimitPettyCash() {


    let Id = $('#Modal_Id').val();
    let NewLimit = $('#NewLimit').val();
    let err = false;
    if (NewLimit === "" || NewLimit === null || NewLimit === undefined) {
        $('#NewLimitVal').html(labels.Required);
        err = true;
    }
    else {

        $('#NewLimitVal').html('');

        if (parseFloat(NewLimit) <= 0) {
            $('#NewLimitVal').html(labels.GreaterThan + " 0")
            err = true;
        }
    }

    if (Id === "" || Id === null || Id === undefined)
        err = true;

    if (err)
        return;

    showLoading(labels.processing);
    let _token = getToken();
    var request = $.ajax({
        url: urls.ModifyCreditLimit
        , method: 'POST'
        , data: {
            __RequestVerificationToken: _token,
            PettyCashId: Id,
            Limit: NewLimit
        }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fas fa-exclamation-circle');
            hideLoading();
            return;
        }
        hideLoading();
        alertModal("Ok", labels.SuccessfullyProcessed, 'far fa-check-circle');
        setTimeout(function () {
           
            search();
        }, 500);
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fas fa-exclamation-circle');
    });


}

function OpenModalCancelPettyCash(FolioBox, Manager, PettyCashId) {

    $('#ModalCancel_FolioBox').val(FolioBox);
    $('#ModalCancel_Id').val(PettyCashId);
    $('#ModalCancel_ResponsibleUser').val(Manager);
    $('#modalCancelPettyCash').appendTo('body').modal('show');
}

function saveCancelPettyCash() {
    let PettyCashId= $('#ModalCancel_Id').val();

    showLoading(labels.processing);
    let _token = getToken();
    var request = $.ajax({
        url: urls.CancelPettyCash
        , method: 'POST'
        , data: {
            __RequestVerificationToken: _token,
            PettyCashId: PettyCashId,
        }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fas fa-exclamation-circle');
            hideLoading();
            return;
        }
        hideLoading();
        alertModal("Ok", labels.SuccessfullyProcessed, 'far fa-check-circle');
        setTimeout(function () {

            search();
        }, 500);
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fas fa-exclamation-circle');
    });
}

function getToken() {
    
    let token = $('input[name="__RequestVerificationToken"]').val();

    return token;
}

function selectFile(e) {
    showLoading(labels.processing);
    if (!e.target.files) {
        $("#DepositReceiptFile").val(null);
        hideLoading();
        return;
    }

    if (e.target.files.length === 0) {
        $("#DepositReceiptFile").val(null);
        hideLoading();
        return;
    }

    var file = e.target.files;
    var fileName = file[0].name;
    var fileExtension = fileName.substring(fileName.lastIndexOf('.') + 1);

    let extensionValid = ['pdf', 'jpg', 'png', 'jpeg'];

    if (!validateImage(fileExtension, extensionValid)) {
        $("#DepositReceiptFile").val(null);
        $("#DepositReceipt").val("");
        hideLoading();

        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.OnlyExtension + ": " + extensionValid.join(','),

        });

     
        
    } else {
      
        $("#DepositReceipt").val(fileName);
    }
    hideLoading();
    
}

function DepositCheckChange() {

}


function openModalNeteoCero(PettyCashId, Ammount) {

    if (PettyCashId === null || PettyCashId === "")
        return;
    $("#PettyCashIDNC").val(PettyCashId);
    $("#TextNC").text("La cuenta pasara a 0, se realizar aun registro por $" + Ammount);
    $('#modalNeteoCero').appendTo('body').modal('show');
}

function saveNeteoCero() {
    let PettyCashId = $('#PettyCashIDNC').val();
    var Comments = $('#modalNeteoCero_Comments').val();

    showLoading(labels.processing);
    let _token = getToken();
    var request = $.ajax({
        url: urls.saveNeteoCero
        , method: 'POST'
        , data: {
            __RequestVerificationToken: _token,
            PettyCashId: PettyCashId,
            Comments: Comments,
        }
        , cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fas fa-exclamation-circle');
            hideLoading();
            return;
        }
        hideLoading();
        alertModal("Ok", labels.SuccessfullyProcessed, 'far fa-check-circle');
        setTimeout(function () {

            search();
        }, 500);
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fas fa-exclamation-circle');
    });
}


$('#RefoundReceiptFile').change(function () {
    var fileExtension = ['pdf'];
    var extension = $(this).val().split('.').pop().toLowerCase();
    if ($.inArray($(this).val().split('.').pop().toLowerCase(), fileExtension) == -1) {

        if (!validateImage(extension, fileExtension)) {
            hideLoading();
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.OnlyFile + ": " + fileExtension.join(','),
                timer: 5000,
            });

        }

        return false;
    } else {
        var file = $('#RefoundReceiptFile')[0].files[0]
        if (file) {
            $("#RefoundReceipt").val(file.name);
        }
    }
});