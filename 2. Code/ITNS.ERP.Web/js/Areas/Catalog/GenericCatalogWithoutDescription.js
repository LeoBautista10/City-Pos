$(start);

function start() {
    load();
    $('#btnNew').click(NewData);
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
        $("#MOdalGenericCatalogWithoutDescription").appendTo("body").modal("show");

        $("#IDCatGeneric").val(row.Id);
        $("#Code").val(row.Code);
        $("#Name").val(row.Name);
        
        if (row.Active == 1) {
            $("#Active").prop('checked', true);
        }
        $("#typeEvent").val('2');
    }
};

function NewData() {
    $(".form-control").removeClass("input-validation-error");
    $(".field-validation-error").text('');
    $("#TituloAddEdit").text(labels.Tnew);

    $('#MOdalGenericCatalogWithoutDescription').appendTo("body").modal("show");
    

    $("#IDCatGeneric").val('0');
    $("#Code").val('');
    $("#Name").val('');
    $("#Active").prop('checked', true);

    $("#typeEvent").val('1');
}



$("#btnSaveModal").click(function () {
    showLoading(labels.processing);


     var codeValue = $("#Code").val();

    if (codeValue.length < 3) {
       
        //Alert("El código debe tener al menos 3 caracteres", "error");
        $("#CodeValid").text(labels.TheCodeMin);
        hideLoading();
        return;
    }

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
                $("#MOdalGenericCatalogWithoutDescription").modal("hide");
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
                $("#MOdalGenericCatalogWithoutDescription").modal("hide");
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