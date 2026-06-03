$(start);

function start() {
    load();
}

function AlertNotify(icon, title, message,type ) {

    $.notify({
        icon: icon,
        title: '<strong>' + title + '</strong>',
        message: message
    }, {
            type: type,
            placement: {
                from: 'top',
                align: 'right'
            },
            animate: {
                enter: 'animated lightSpeedIn',
                exit: 'animated lightSpeedOut'
            }

        });
}

function load() {
    showLoading(labels.processing);
    $("body").css("padding", "0px");
    var request = $.ajax({
        url: urls.GetData
        , method: "POST"
        , cache: false
    });
    request.done(function (data) {
        if (data) {
            $("#" + labels.table).bootstrapTable('load', data);
        }
        hideLoading();
    });
    request.fail(function (jqXHR, textStatus) {
        hideLoading();
    });
}

function CheckFormat(value, row, index) {
    if (row.Active == 1) {

        return '<input class="form-control" type="checkbox" checked disabled />';
    }
    else {
        return '<input class="form-control" type="checkbox" disabled />'
    }
}

function ButtonFormat(value, row, index) {
    if (labels.AVEdit == "True") {
        return '<div class="btn-group" role= "group" >' +
            ' <button id="btnEdit" class="btn btn-sm btn-outline-warning btn-xs EditCat" title="' + labels.Edit + '" role="button"><i class="fa fa-edit"></i> </button>' +
            '</div>';
    }
    return "";
}

window.operateEvents = {
    'click .EditCat': function (e, value, row, index) {
        $(".form-control").removeClass("input-validation-error");
        $(".field-validation-error").text('');
        $("#TituloAddEdit").text(labels.Tedit + ' : ' + row.Name);
        $("#ModalAddEdit").appendTo("body").modal("show");

        $("#IDCatGeneric").val(row.Id);
        $("#Code").val(row.Code);
        $("#Name").val(row.Name);
        
        if (row.Active == 1) {
            $("#Active").prop('checked', true);
        }
        $("#typeEvent").val('2');
    }
};

$("#btnNew").click(function () {
    $(".form-control").removeClass("input-validation-error");
    $(".field-validation-error").text('');
    $("#TituloAddEdit").text(labels.Tnew);
    $("#ModalAddEdit").appendTo("body").modal("show");

    $("#IDCatGeneric").val('0');
    $("#Code").val('');
    $("#Name").val('');
    $("#Active").prop('checked', true);

    $("#typeEvent").val('1');
});

$("#btnSaveModal").click(function () {
    showLoading(labels.processing);

    var model = {
        Id: $("#IDCatGeneric").val()
        , Code: $("#Code").val()
        , Name: $("#Name").val()
        , Active: $("#Active").is(":checked")
    }
    if ($("#typeEvent").val() == '1') {
        var request = $.ajax({
            url: urls.Create
            , method: "POST"
            , cache: false
            , data: model
        });
        request.done(function (data) {
            if (data.success) {
                $("#ModalAddEdit").modal("hide");
                load();
                Alert(labels.successfullyProcessed, "success");
                //AlertNotify('far fa-thumbs-up', labels.successfullyProcessed, '', 'success')
            }
            else {
                $.each(data.errors, function (key, value) {
                    $("#" + key).addClass("input-validation-error");
                    $("#" + key + "Val").text(value);
                });
                Alert(labels.error, "error");
            }

            hideLoading();
        });
        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            //AlertNotify('far fa-thumbs-up', labels.error, labels.failConnectServer, 'danger')
            Alert(labels.failConnectServer, labels.error);
        });
    }
    else {
        var request = $.ajax({
            url: urls.Edit
            , method: "POST"
            , cache: false
            , data: model
        });
        request.done(function (data) {
            if (data.success) {
                $("#ModalAddEdit").modal("hide");
                load();
                Alert(labels.successfullyProcessed, "success");
            }
            else {
                $.each(data.errors, function (key, value) {
                    $("#" + key).addClass("input-validation-error");
                    $("#" + key + "Val").text(value);
                });
                Alert(labels.error, "error");
            }

            hideLoading();
        });
        request.fail(function (jqXHR, textStatus) {
            hideLoading();
            Alert(labels.failConnectServer, "error");
        });
    }
});