
'use strict';

var step = 1;
var clienteId = 0;
var productoId = 0;
var email_cliente = '';
var reduccion = 0;
var imei = "";

$(start);


function start() {

    $("#btnSave").prop("disabled", true);
    $("#btnSave").on("click", function () {
        $("#ApprovalForm").submit();
    });

    $(".btnShowNext").on("click", function () {
        showNextScreen()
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
            $('#btnSave').prop("disabled", false);
        } else {
            $('#btnSave').prop("disabled", true);
        }
    });

    $(".cliente-seleccionado").on("click", function () {

        clienteId = $(this).val();
        $("#ClienteId").val(clienteId);
        $('a[data-ref="1"]').removeClass("disabled");

        var $row = $(this).closest("tr"),
            $nombre = $row.find("td:nth-child(2)"),
            $calle = $row.find("td:nth-child(6)"),
            $numeroExterior = $row.find("td:nth-child(7)"),
            $numeroInterior = $row.find("td:nth-child(8)"),
            $colonia = $row.find("td:nth-child(9)"),
            $ciudad = $row.find("td:nth-child(4)"),
            $estado = $row.find("td:nth-child(3)");
        email_cliente = $row.find("td:nth-child(11)").text().trim();

        var datosCliente = 'Cliente: ';
        datosCliente += $nombre.text().trim() + ', ';
        datosCliente += $calle.text().trim() + ' ';
        datosCliente += $numeroExterior.text().trim() + ' ';
        datosCliente += $numeroInterior.text().trim() + ', ';
        datosCliente += $colonia.text().trim() + ' ';
        datosCliente += $ciudad.text().trim() + ' ';
        datosCliente += $estado.text().trim() + ' ';

        $(".datos-cliente").html('<strong>' + datosCliente + '</strong>');
    });

}

function showNextScreen() {
    step++;
    $(".step").hide();
    switch (step) {
        case 1:
            $("#pvCustomers").show();
            break;
        case 2:
            $("#pvCreditType").show();
            break;
        case 3:
            $("#pvRequestApproval").show();
            $("#pvQuestions").show();
            break;
        case 4:
            Reduccion();
            if (!ValidarCampos()) {
                step--;
                return;
            }
            $("#pvRequestApproval").show();
            $("#pvImages").show();
            break;
        case 5:
            SendData();
            break;
    }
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
        alertModal(Resource.Error, Resource.ServerFailure, 'fa fa-times-circle');
    });
}

function Reduccion() {
    reduccion = '';
    for (var i = 1; i <= preguntas; i++) {
        var campo = 'input[id="Respuesta_' + i + '_SI"]';
        if ($(campo).is(':checked')) {
            reduccion += (parseFloat($(campo).val()) * .01) + '|';
        }
    }
    $("#Reduccion").val(reduccion);

}




function ValidarCampos() {
    var campo = "";
    var result = true;
    var campos = "marca,modelo,imei1,imei2";
    var arr = campos.split(",");
    for (var i = 0; i < arr.length; i++) {
        campo = "#" + arr[i];
        $(campo).removeClass("border border-danger");
    }
    for (var i = 0; i < arr.length; i++) {
        campo = "#" + arr[i];
        if ($(campo).val().trim().length == 0) {
            result = false;
            $(campo).addClass("border border-danger");
        }
    }
    var imei1 = $("#imei1").val().trim();
    var imei2 = $("#imei2").val().trim();
    if (imei1 != imei2) {
        $("#imei1").addClass("border border-danger");
        $("#imei2").addClass("border border-danger");
        result = false;
    }
    $("#IMEI").val($("#imei1").val());
    imei = $("#imei1").val();
    return result;
}


async function RequestApproval(formData) {
    const response = await fetch(URL.RequestApproval, {
        method: "POST",
        body: formData,
    });
    const result = await response.json();
    return result;
}

function SendData() {

    showLoading(Resource.Processing);

    const formData = new FormData();
    formData.append("ClienteId", clienteId);
    formData.append("ProductoId", productoId);
    formData.append("Reduccion", reduccion);
    formData.append("Marca", $("#marca").val());
    formData.append("Modelo", $("#modelo").val());
    formData.append("IMEI", imei);
    formData.append("TipoCelular", $("#Tipo_Celular").val());

    RequestApproval(formData).then(result => {
        hideLoading();
        if (result.Status == "success") {
            $("#cardImages").hide();
            $("#detalle-credito").html(result.Respuesta);

            $("#ClienteId").val(result.ClienteId);
            $("#ProductoId").val(result.ProductoId);
            $("#Reduccion").val(result.Reduccion);
            $("#Marca").val(result.Marca);
            $("#Modelo").val(result.Modelo);
            $("#IMEI").val(result.IMEI);
            $("#TipoCelular").val(result.TipoCelular);
            $("#MontoCreditoPreAutorizado").val(result.MontoCreditoPreAutorizado);
            $("#pvRequestApproval").show();
            $("#cardRequestApproval").show();
        } else {
            ITNS_Modal_Message(Resource.Error, Resource.AnUnexpectedError, "danger");
        }
    });
};



