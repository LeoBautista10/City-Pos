$(start)
function start() {

}

///------------alta, baja y autorizacion de usuarios

function DeleteD(UserId) {
    $('#UserID').val(UserId)
    $('#MDeleteUser').appendTo("body").modal("show");
}

$("#btnDeleteUserOk").click(function () {

    var model = {
        Id: $('#Id').val(),
        UserID: $('#UserID').val()
    };

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.DeleteUser
        , method: 'POST'
        , data: model
        , cache: false
    });

    request.done(function (data) {
        location.reload();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
});

$("#btnUserAdd").click(function () {
    $('#MAddUser').appendTo("body").modal("show");
});

$("#btnAddUserOk").click(function () {

    var model = {
        Id: $('#Id').val(),
        UserID: $('#UserUser').val()
    };

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.AddUser
        , method: 'POST'
        , data: model
        , cache: false
    });

    request.done(function (data) {
        location.reload();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
});

function AutInvoice(UserId) {
    $('#UserID').val(UserId)
    $('#MAuthorizeUser').appendTo("body").modal("show");
}

$("#btnAuthorizeUser").click(function () {

    var model = {
        Id: $('#Id').val(),
        UserID: $('#UserID').val(),
        Aut: 1
    };

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.AuthorizeUser
        , method: 'POST'
        , data: model
        , cache: false
    });

    request.done(function (data) {
        location.reload();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
});

$("#btnRejectUser").click(function () {

    var model = {
        Id: $('#Id').val(),
        UserID: $('#UserID').val(),
        Aut: 2
    };

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.AuthorizeUser
        , method: 'POST'
        , data: model
        , cache: false
    });

    request.done(function (data) {
        location.reload();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
});

///----------------Agregar Factura

$("#btnInvoicesAdd").click(function () {
    $('#modalAddInvoice').appendTo("body").modal("show");
    $('#National_true').change();
    $('#TravExpenesCk_true').change();
});

//Archivos

$('#xml').change(function () {
    var fileExtension = ['xml'];
    if ($.inArray($(this).val().split('.').pop().toLowerCase(), fileExtension) == -1) {

        return false;
    } else {
        var file = $('#xml')[0].files[0]
        if (file) {
            $("#FileNameXML").val(file.name);
        }
    }
});

$('#pdf').change(function () {
    var fileExtension = ['pdf'];
    if ($.inArray($(this).val().split('.').pop().toLowerCase(), fileExtension) == -1) {

        return false;
    } else {
        var file = $('#pdf')[0].files[0]
        if (file) {
            $("#FileNamePDF").val(file.name);
        }
    }
});

$('#Other').change(function () {
    var file = $('#Other')[0].files[0]
    if (file) {
        $("#FileNameOTHER").val(file.name);
    }
});

$('#National_true,#National_false').change(function () {
    if ($('#National_true').is(':checked')) {
        $('.National').hide();
        $('.PanelFiles').hide();
        $('.CFDI').show();
    }
    else {
        $('.PanelFiles').show();
        $('.National').show();
        $('.CFDI').hide();

    }
});

//ValidarFactura

$('#xml').change(function () {
    var file = $('#xml')[0].files[0];

    if (file) {
        showLoading(labels.processing);
        var formdata = new FormData();
        formdata.append(file.name, file);
        formdata.append("ItemId", $('#Id').val());

        var xhr = new XMLHttpRequest();
        xhr.open('POST', urls.ValidCFDI);
        xhr.send(formdata);
        xhr.responseType = "json";
        xhr.onreadystatechange = function () {
            if (xhr.readyState == 4 && xhr.status == 200) {
                var error = "";
                if (xhr.response) {
                    $.each(xhr.response.Error, function (index, value) {
                        error = error + "<li>" + value + "</li>";
                    });
                    if (error != "") {
                        alertModalMD(labels.error, error, "fa fa-check-circle");
                        $("#FileNameXML").val("");
                    }
                    else {
                        $(".PanelFiles").show();
                        alertModal(labels.information, labels.InvoiceValid, "fa fa-check-circle");
                    }
                    hideLoading();
                }
                else {
                    $(".PanelFiles").hide();
                    alertModal(labels.information, labels.InvoiceValid, "fa fa-check-circle");
                    hideLoading();
                }

            }
        }
    }
});

function alertModalMD(title, message, titleIcon) {
    $("#alertSpanMD").remove();

    if (title != null && title != "")
        $("#AlertTitleMD").text(title);

    if (message != null && message != "") {
        $("#alertMessageMD li").remove();
        $("#alertMessageMD").append(message);
    }

    if (titleIcon != null && titleIcon != "")
        $("#AlertTitleMD").before("<span id='alertSpanMD' style='width: 35px; height: 30px; float: left;'><i style='margin-top: 4px;' class='" + titleIcon + " fa-2x'></i></span>")

    $("#alertModalMD").appendTo("body").modal("show");
}

//Guardar Factura

$('#btnAddInvoiceInTable').click(function () {
    var file = $('#xml')[0].files[0];
    var Other = $('#Other')[0].files[0];
    var pdf = $('#pdf')[0].files[0];

    if (pdf) {
        showLoading(labels.processing);
        var formdata = new FormData();
        if (file) {
            formdata.append(file.name, file);
        }
        if (Other) {
            formdata.append(Other.name, Other);
        }
        formdata.append(pdf.name, pdf);
        formdata.append("ItemId", $('#Id').val());
        formdata.append("National", $('#National_true').is(':checked'));
        formdata.append("TypeRegion", $('#TypeRegion_true').is(':checked'));
        formdata.append("Provider", $('#Provider').val());
        formdata.append("CurrencyId", $('#CurrencyId').val());
        formdata.append("Folio", $('#Folio').val());
        formdata.append("Amount", $('#Amount').val());
        formdata.append("Days", $('#Days').val());
        formdata.append("InvoiceDateTime", $('#InvoiceDateTime').val());
        formdata.append("TypeInvoiceId", $('#TypeInvoiceId').val());
        formdata.append("TravExpenesCk", $('#TravExpenesCk_true').is(':checked'));
        formdata.append("TravExpenesList", JSON.stringify($("#dtTravExpenesLoad").bootstrapTable('getSelections')));
       

        var xhr = new XMLHttpRequest();
        xhr.open('POST', urls.AddInvoice);
        xhr.send(formdata);
        xhr.responseType = "json";
        xhr.onreadystatechange = function () {
            if (xhr.readyState == 4 && xhr.status == 200) {
                var error = "";
                if (xhr.response) {
                    $.each(xhr.response.Error, function (index, value) {
                        error = error + "<li>" + value + "</li>";
                    });
                    if (error != "") {
                        alertModalMD(labels.error, error, "fa fa-check-circle");
                       
                    }
                    else {
                        alertModalMD(labels.information, labels.successfullyProcessed, "fa fa-check-circle");
                       location.reload();
                    }
                    hideLoading();
                }
                else {
                    $(".PanelFiles").hide();
                    alertModal(labels.information, labels.InvoiceValid, "fa fa-check-circle");
                    hideLoading();
                }

            }
        }
    }
});

function RejectInv(UserId) {
    $('#InvId').val(UserId)
    $('#MRejectInv').appendTo("body").modal("show");
}

$("#btnInvRejectOk").click(function () {

    var model = { 
        Id: $('#InvId').val()
    };

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.RejectInv
        , method: 'POST'
        , data: model
        , cache: false
    });

    request.done(function (data) {
        location.reload();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
});

//Gastos extras
$('#TravExpenesCk_true,#TravExpenesCk_false').change(function () {
    if ($('#TravExpenesCk_true').is(':checked')) {
        $('.TravExpenesLoad').show();
        LoadTravExpense();
    }
    else { 
        $('.TravExpenesLoad').hide();
    }
});

function LoadTravExpense() {
    showLoading(labels.processing);

    var model = {
        Id: $("#Id").val()
    };

    var request = $.ajax({
        url: urls.LoadTravExpense
        , method: "POST"
        , data: model
        , cache: false
    });

    request.done(function (data) {
        hideLoading();
        if (data) { 
            $("#dtTravExpenesLoad").bootstrapTable('load', data); 
        } else {
            alertModal(labels.error, labels.anUnexpectedError, "fa fa-check-circle");
        }
    });
    request.fail(function (jqXHR, textStatus) {
    });
}

///----------------Cambio de Estatus

$("#btnSave").click(function () {
    $('#MSaveStatus').appendTo("body").modal("show");   
});

$("#btnStatusSaveOk").click(function () {
    var model = {
        Id: $('#Id').val(),
        statusId: $('#StatusSave').val(),
        Comment: $('#StatusSaveComment').val(),
        AllCC: $('#AllCC_true').is(':checked')
    };

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.SaveStatus
        , method: 'POST'
        , data: model
        , cache: false
    });

    request.done(function (data) {
        location.reload();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(labels.error, labels.failConnectServer, 'fa fa-times-circle');
    });
});