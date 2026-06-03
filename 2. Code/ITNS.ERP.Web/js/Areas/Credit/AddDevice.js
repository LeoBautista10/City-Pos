'use strict';
$(start);

function start() {
    $("#btnAddDeviceForm").on("click", function () {
        $("frmAddDevice").submit();
    });
    $("#btnSave").click(function () {
        $("#btnAddDeviceForm").click();
    });

    $("#btnSearch").click(function () {
        showLoading("@Html.Raw(Resource.Processing)");
    });
}


function BuscarCelular(val, tipo) {

    $("#numero-registrado").hide();
    $("#mensaje-imei").html('').hide();

    var request = $.ajax({
        url: "/Credit/CellPhoneBlocking/FindDevice"
        , method: 'POST'
        , cache: false
        , data: { Id: val, Tipo: tipo }
    });

    request.done(function (data) {
        if (data === null) {
            return;
        }

        if (data.status == "error") {

            switch (tipo) {
                case "numero":
                    $("#numero-registrado").show();
                    break;
                case "imei":
                    $(".mensaje-imei").html("Este IMEI ya está registrado.").show();
                    break;
            }
        }


    });
    request.fail(function (jqXHR, textStatus) {
    });

}

function validarIMEI() {
    $("#imei1").removeClass("border border-danger");
    $("#imei2").removeClass("border border-danger");
    if (validar_campo("imei1") && validar_campo("imei2")) {
        if (!validar_dos_campos("imei1", "imei2")) {
            $(".mensaje-imei").html("Los valores deben coincidir.").show();
            return;
        }
        BuscarCelular($("#imei1").val(), "imei");
    }
}


