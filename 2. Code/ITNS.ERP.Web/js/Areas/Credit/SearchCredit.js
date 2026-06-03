'use strict';
$(start);

function start() {
    $("#btnSearch").click(GetCredit)
    $("#btnClean").click(btnClean)

    btnClean()
    if (datavalues.LoginOk === "False" || datavalues.LoginOk === "false" || datavalues.LoginOk === false)
        $('#Password').val("");




}




$('#btnSave').click(function () {
    GetCredit();
    //validatePassword();

});

function btnClean() {
    $("#Id").val("");
    $("#CURP").val("");
    $("#NumberCredit").val("");
    $("#CreditAmount").val(formatCurrency(""));
    $("#PendingAmount").val(formatCurrency(""));
    $("#NextPaymentDate").val("");
    $("#Clabe").val("");
    $("#Payment").val(formatCurrency(""));
    $("#CustomerName").val(formatCurrency(""));
    $("#FinVigencia").val((""));

    $("#referenceLetters").empty();
    $("#referenceCodeImage").attr("src", "").css("display", "none");
    
}

function validatePassword() {
    let password = $('#Password').val();
    if (password === "" || password === null) {
        $('#ModalGetPassword').modal({ backdrop: 'static', keyboard: false })
        $('#ModalGetPassword').appendTo('body').modal('show');
    } else {
        GetCredit();
    }
}

function savePassword() {
    let PasswordModal = $('#PasswordModal').val();
    if (PasswordModal === "" || PasswordModal === null) {

        $('#PasswordModal').addClass('input-validation-error');
        $('#PasswordValidation').removeClass('field-validation-valid');
        $('#PasswordValidation').addClass('field-validation-error');
    } else {
        $('#PasswordModal').removeClass('input-validation-error');
        $('#PasswordValidation').removeClass('field-validation-error');
        $('#PasswordValidation').addClass('field-validation-valid');
        $('#Password').val(PasswordModal);
        validatePassword();
    }

}

function GetCredit() {
    var NumberCredit = $("#Id").val();
    var CURP = $("#CURP").val();
    var Password = $("#PasswordModal").val();

    console.log("este es el credito " + NumberCredit)

    showLoading(labels.processing);
    let _token = getToken();

    var request = $.ajax({
        url: urls.GetCredit
        , method: 'POST'
        , cache: false
        , data: {
            __RequestVerificationToken: _token,
            Id: NumberCredit,
            CURP: CURP
        }
    });






    request.done(function (data) {
        if (data === 0) {
            //alertModal(labels.error, "No existe un crédito activo con ese número de contrato o CURP.", 'fa fa-times-circle'); 
            hideLoading();
            SwalError("No existe registro de un crédito con ese número de contrato o CURP."); 
            return;
        }
        if (data === 10) {
            //alertModal(labels.error, "El crédito tiene un estatus de inactivo.", 'fa fa-times-circle');
            hideLoading();
            SwalError("El crédito tiene un estatus de inactivo.");
            return;
        }
        if (data === 11) {
            //alertModal(labels.error, "El crédito debe estar ActivoEnTiempo o ActivoRetraso para realizar esta operación.", 'fa fa-times-circle'); 
            hideLoading();
            SwalError("El crédito debe estar ActivoEnTiempo o ActivoRetraso para realizar esta operación."); 
            return;
        }
        if (data === 6) {
            //alertModal(labels.error, "Sin datos en la tabla de amortización.", 'fa fa-times-circle');
            hideLoading();
            SwalError("El cliente ya no tiene adedudo.");
            return;
        }
        $("#Id").val("");
        $("#CURP").val("");
        $("#NumberCredit").val(data.NumberCredit);
        $("#CreditAmount").val(formatCurrency(data.CreditAmount));
        $("#PendingAmount").val(formatCurrency(data.PendingAmount));
        $("#NextPaymentDate").val(data.Date);
        $("#Clabe").val(data.Clabe);
        $("#Payment").val(formatCurrency(data.Monto));
        $("#CustomerName").val(formatCurrency(data.CustomerName));
        GetReference(data.NumberCredit, data.Monto, Password)
       
        hideLoading();

    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });


}


function GetReference(Id, monto) {

    if (Id == null || monto == null ) {
        return;
    }

    let _token = getToken();
    var request = $.ajax({
        url: urls.GetReference
        , method: 'POST'
        , cache: false
        , data: {

            __RequestVerificationToken: _token,
            Id: Id, monto: monto
        }
    });


    request.done(function (data) {
        if (data === 0) {
            alertModal(labels.error, labels.anUnexpectedError, 'fa fa-times-circle');
            hideLoading();
            return;
        }
        if (data === 7) {
            alertModal(labels.error, "Contraseña Incorrecta, No se realizo la consulta a la API", 'fa fa-times-circle');
            hideLoading();
            return;
        }
        
        
       
        console.log(data);
        let referenceNumber = data.ReferenceNumber;
        let expirationDate = data.ExpirationDate;

    
            $("#FinVigencia").val(expirationDate);

            $('#ModalGetPassword').appendTo('body').modal('hide');
       
        GetLabel(referenceNumber);
        $('#ModalGetPassword').appendTo('body').modal('hide');
        hideLoading();

    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });

}



function GetLabel(referenceNumber) {
    if (referenceNumber == null || referenceNumber === '') {
        return;
    }

    var request = $.ajax({
        url: urls.GetLabelCode,
        method: 'POST',
        cache: false,
        data: {
            referenceNumber: referenceNumber
        }
    });

    request.done(function (response) {
        if (response.success) {
          

            let referenceSpan = document.getElementById('referenceLetters');

         
            referenceSpan.textContent = referenceNumber;

            $('#referenceCodeImage').attr('src', response.imagePath).show();
        } else {
            console.error('Failed to load image');
        }

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}



function Print() {

    var creditAmount = $("#CreditAmount").val().replace(/[$,]/g, '');
    var pendingAmount = $("#PendingAmount").val().replace(/[$,]/g, '');
    var paymentAmount = $("#Payment").val().replace(/[$,]/g, '');

    var creditAmountNumber = parseFloat(creditAmount);
    var pendingAmountNumber = parseFloat(pendingAmount);
    var paymentAmountNumber = parseFloat(paymentAmount);

  
    var model = {
        NumberCredit: $("#NumberCredit").val(),
        CustomerName: $("#CustomerName").val(),
        CreditAmount: creditAmountNumber,
        PendingAmount: pendingAmountNumber,
        NextPaymentDate: $("#NextPaymentDate").val(),
        Clabe: $("#Clabe").val(),
        Payment: paymentAmountNumber,
        References: $('#referenceLetters').text(),
        dateVigencia: $("#FinVigencia").val()
    };

    console.log(model);

  
    var request = $.ajax({
        url: urls.GeneratePDF,
        method: 'POST',
        cache: false,
        data: JSON.stringify(model), 
        contentType: 'application/json; charset=utf-8', 
        dataType: 'json' 
    });

    request.done(function (response) {
        if (response.url) {
            window.open(response.url, '_blank'); 
        } else {
            console.error('Error:', response.error); 
        }

        hideLoading(); 
    });

    request.fail(function (jqXHR, textStatus, errorThrown) {
        console.error('Request failed:', textStatus, errorThrown); 
        hideLoading(); 
    });
}


function formatCurrency(value) {
    return value.toLocaleString('es-MX', { style: 'currency', currency: 'MXN' });
}

function SwalError(message) {
    Swal.fire({
        icon: 'error',
        title: 'Error',
        html: message,
        allowOutsideClick: false,
        animation:false,
    });

}