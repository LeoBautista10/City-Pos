$('#MaximumAmountPerPayment').val(0);

var __DownPaymentAmount = 0;
var __WeeklyAmount = 0;
var __TotalAmount = 0;
var __WeeksToSettlePayment = 0;
var __IMEI = '';
var __MaximoCantidadPagosPorDia = 0;



function HabilitarPago(e) {
    var value = 0;
    var id = $(e).val();
    var isChecked = $(e).is(':checked');
    $("#pago_" + id).removeClass("disabled");
    $("#pago_" + id).prop("disabled", !isChecked);
    if (isChecked) {
        value = $("#pago_" + id).attr("data-value");
    } else {
        $("#pago_" + id).addClass("disabled");
    }
    $("#pago_" + id).val(value);
    credito_id = $("#pago_" + id).attr("credito-id");
    TotalPago();
}

function TotalPago() {
    var result = 0;
    EliminarCamposPago();
    var pagos = document.querySelectorAll(".pago-amortizacion");
    for (var i = 0; i < pagos.length; i++) {
        var pago = pagos[i];
        
        __DownPaymentAmount = pago.getAttribute("downpaymentamount");
        __WeeklyAmount = pago.getAttribute("weeklyamount");
        __TotalAmount = pago.getAttribute("totalamount");
        __WeeksToSettlePayment = pago.getAttribute("weekstosettlepayment");
        __IMEI = pago.getAttribute("imei");

        $('#MaximumAmountPerPayment').val(parseFloat(pago.value.trim()) * pagos.length);
        if (!pago.classList.contains("disabled")) {
            result += parseFloat(pago.value.trim());
            AgregarCamposPago(i, pago.getAttribute("amortizacion-id"), parseFloat(pago.value.trim()));
        }
    }


    $(`input[name="PosItems[0].Price"`).val(result);
    $(`input[name="POS_CreditoTotalVM.DownPaymentAmount"]`).val(result);
    $("#TotalPagoCreditoTotal").html(formato_moneda(result));

    $('#ModalPendingPayment').text("$ " + result.toFixed(2));
    $('#ModalTotalToPay').text("$ " + result.toFixed(2));



    if (result==0) {
        $("#btnBuscarDatosCredito").hide();
    } else {
        $("#btnBuscarDatosCredito").show();
        $('.Price').trigger("change");
    }
    return result;

}

function EliminarCamposPago() {
    var campos = document.querySelectorAll(".campo-pago-credito-total");
    for (var i = 0; i < campos.length; i++) {
        var campo = campos[i];
        $(campo).remove();
    }


}

function AgregarCamposPago(i, amortizacion, value) {
    $("#POSForm").prepend(`<input class="campo-pago-credito-total" type="hidden" name="` + viewModel + `.Amortizaciones[`+ i + `]" id="` + viewModel + `_Amortizaciones[`+ i + `]" value="` + amortizacion + `"/>`);
    $("#POSForm").prepend(`<input class="campo-pago-credito-total" type="hidden" name="` + viewModel + `.PagoAmortizacion[`+ i + `]" id="` + viewModel + `_PagoAmortizacion[`+ i + `]" value="` + value + `"/>`);
}

