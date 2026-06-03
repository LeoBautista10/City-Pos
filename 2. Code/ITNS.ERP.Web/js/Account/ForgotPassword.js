'use strict';
$(start);

function start() {
    $("#btnResetPass").click(reset);
}

function validarEmail(email) {
    var re = /^(([^<>()[\]\\.,;:\s@\"]+(\.[^<>()[\]\\.,;:\s@\"]+)*)|(\".+\"))@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\])|(([a-zA-Z\-0-9]+\.)+[a-zA-Z]{2,}))$/;
    return re.test(email);
}

function resetFields() {
    $("#btnResetPass").prop("disabled", false);
    $("#email").prop("disabled", false);
}

function reset() {
    $("#processResultError").hide();
    $("#processResult").hide();
    $('#spanEmail').hide();

    var model = {
        Email: $('#email').val()
        ,UserName: dataValues.UserName
    };

    if (model.Email === null || model.Email === '')
        return $('#spanEmail').text(labels.Required).show();
    else {
        var valid = validarEmail(model.Email);
        if (!valid)
            return $('#spanEmail').text(labels.EmailInvalid).show();
    }

    $('#spanEmail').text('').hide();

    var request = $.ajax({
        url: urls.resetPassword
        ,method: "POST"
        ,data: model
        ,cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            $("#processResultError").text(labels.anUnexpectedError).show();
            return;
        }

        $("#processResult").text(labels.ForgotPasswordMessage).show();
    });

    request.fail(function (jqXHR, textStatus) {
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
}