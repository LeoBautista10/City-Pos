
'use strict';

var step = 1;
var maxSteps = 4;

var productoId = 0;
var email_cliente = '';

$(start);


function start() {

    $(".btnShowNext").on("click", function () {
        showNextScreen()
    });

    $(".btnShowPrevious").on("click", function () {
        showPreviousScreen()
    });

    $("#TipoCredito").on("change", function () {
        ConsultarProductosCredito($(this).val());
    });

    $("#IdProducto").on("change", function () {
        $('a[data-ref="2"]').addClass("disabled");
        productoId = parseInt($(this).find(":selected").val());
        if (productoId == 0) return;
        $("#ProductoId").val(productoId);
        $('a[data-ref="2"]').removeClass("disabled");

    });

    $("#chkCredito").on("click", function () {
        if ($(this).is(':checked')) {
            $('button[data-ref="3"]').removeClass("disabled");
        } else {
            $('button[data-ref="3"]').addClass("disabled");
        }
    });

    $("#btnTipoProductoSeleccionado").on("click", function () {
        showLoading(Resource.Processing);
        $("#RequestForm").submit();
    });

    $(".cliente-seleccionado").on("click", function () {

        var cont = true;
        var mensaje = "";

        var activo = $(this).attr("data-activo");
        var tiene_creditos = $(this).attr("data-tiene-creditos");
        var en_buro = $(this).attr("data-en-buro");
        var credito_sucursal = $(this).attr("data-credito-sucursal");
        var credito_sqid = $(this).attr("data-credito-sqid");
        var data_credito_preautorizado_id = parseInt($(this).attr("data-credito-preautorizado-id"));

        if (mensaje == "") {
            if (activo == "False") {
                cont = false;
                mensaje = "Este cliente no está activo.";
            }
        }

        if (mensaje == "") {
            if (data_credito_preautorizado_id != 0 && credito_sqid == "") {
                cont = false;
                mensaje = "Este cliente tiene un crédito preautorizado en otra sucursal: " + credito_sucursal + ".";
            }
        }

        if (mensaje == "") {
            if (tiene_creditos == "True") {
                cont = false;
                mensaje = "Este cliente ya tiene un crédito activo.";
            }
        }

        if (mensaje == "") {
            if (en_buro == "True") {
                cont = false;
                mensaje = "Este cliente está en el buró interno.";
            }
        }


        if (!cont) {

            cont = false;
            productoId = 0;
            Swal.fire({
                icon: "info",
                title: "Información",
                html: mensaje,
                allowOutsideClick: false,
            });

            return;

        }



        if (cont) {
            document.location = "/Credit/ForDevice/CreditType/" + $(this).attr("data-curp");
        }


    });


}

function hideScreens() {
    for (var i = 1; i <= maxSteps; i++) {
        $("#modal_" + step).modal('hide');
    }
}

function showNextScreen() {
    step++;
    for (var i = 1; i <= maxSteps; i++) {
        //$("#step-" + i).hide();
        $("#modal_" + step).modal('hide');
    }
    if (step == 3) {
        showLoading(Resource.Processing);
        $("#RequestForm").submit();
        return;
    }
    //$("#step-" + step).show();
    $("#modal_" + step).appendTo('body').modal('show');
}

function showPreviousScreen() {
    step--;
    for (var i = 1; i <= maxSteps; i++) {
        //$("#step-" + i).hide();
        $("#modal_" + step).modal('hide');
    }
    //$("#step-" + step).show();
    $("#modal_" + step).appendTo('body').modal('show');

}


function EstatusCliente() {

    $(".datos-cliente").removeClass("alert-warning").addClass("alert-info");
    showLoading(Resource.Processing);
    var request = $.ajax({
        url: URL.CustomerStatus
        , method: 'POST'
        , data: { ClienteId: clienteId, ProductoId: productoId }
        , cache: false
    });

    request.done(function (data) {
        $(".EstatusClienteBuroInterno").text(data.BuroInterno);
        $(".EstatusClienteBuroCredito").text(data.BuroCredito);
        $(".EstatusClienteCreditoPreAutorizado").text(data.CreditoPreAutorizado);
        $(".EstatusClienteComprobanteDomicilio").text(data.ComprobanteDomicilio);
        $(".EstatusClienteINE").text(data.INE);
        $(".datos-cliente").removeClass("alert-info").addClass("alert-" + data.Estatus);
        if (data.Estatus == "success") {
        }
        $('#mensaje_credito_pre_autorizado').show();
        $("#CreClienteId").val(clienteId);
        $("#CreProductoId").val(productoId);
        $("#CreMontoCreditoPreAutorizado").val(data.CreditoPreAutorizado);
        showNextScreen();

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(Resource.Error, Resource.FailConnectServer, 'fa fa-times-circle');
    });
}

function ConsultarProductosCredito(TipoProductoCredito) {
    $('#IdProducto').html('');
    showLoading(Resource.Processing);
    var request = $.ajax({
        url: URL.CreditProducts
        , method: 'POST'
        , data: { TipoProductoCredito: TipoProductoCredito }
        , cache: false
    });

    request.done(function (data) {
        $('#IdProducto').append($('<option>', { value: '', text: Resource.SelectAnOption + '...' }));
        $.each(data, function (i, item) {
            $('#IdProducto').append($('<option>', {
                value: item.Value
                , text: item.Text
            }));
        });

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        alertModal(Resource.Error, Resource.FailConnectServer, 'fa fa-times-circle');
    });
}
