
var _Cotizador_Idx = -1;
var pago_inicial_cotizador = 0;
var _VentaProductoValida = false;
var _MotivoVentaInvalida = 'El artículo no está activo para la venta en el módulo de crédito.';

function Cotizador_0() {
    pago_inicial_cotizador = 0;
    $(`input[name="pago_inicial_cotizador"]`).val('');
}

function Cotizador(reload) {

    plazo_seleccionado = {};

    var PosItems_Subtotal = $(`input[name="PosItems[` + _Cotizador_Idx + `].Subtotal"]`).val();
    var Warehouse_LotItem = $(`input[name="PosItems[` + _Cotizador_Idx + `].WHS_WarehouseLotItemId"]`).val();

    var __pago_adicional = 0;
    var __pago_inicial = parseInt($(`input[name="pago_inicial_cotizador"]`).val().trim());

    if (__pago_inicial < pago_inicial_cotizador) {
        __pago_inicial = pago_inicial_cotizador;
    }
    if (__pago_inicial == 0) {
        __pago_adicional = 0;
    } else {
        __pago_adicional = Math.abs(pago_inicial_cotizador - __pago_inicial);
    }
    $(`input[name="pago_adicional_cotizador"]`).val(__pago_adicional);

    var PagoAdicional = $(`input[name="pago_adicional_cotizador"]`).val();
    if (PagoAdicional.trim().length == 0) {
        PagoAdicional = 0;
    }

    var payload = { CreditId: credito_id, Warehouse_LotItem: Warehouse_LotItem, Subtotal: PosItems_Subtotal, PagoAdicional: PagoAdicional };
    console.log(payload);
    var request = $.ajax({
        url: urls.PlazosCredito
        , method: 'POST'
        , cache: false
        , data: payload
    });

    request.done(function (data) {
        _globalError = false;
        if (data === 0) {
            return;
        }
        if (data.length === 0) {
            return;
        }
        if (data.Error.length > 0) {
            _globalError = true;

            Swal.fire({
                icon: "info",
                title: "Crédito Total",
                html: data.Error[0],
                allowOutsideClick: false,
            }).then((result) => {
                $("#pago_inicial_cotizador").val(pago_inicial_cotizador);
            });
            return;
        } else {
            plazos_credito = [];
            pago_inicial_cotizador = data.EngancheTotal.toFixed(2) - data.EngancheAdicional.toFixed(2);
            $("#pago_inicial_cotizador").val(data.EngancheTotal);
            $("#pago_inicial_display_cotizador").val(data.EngancheTotal.toFixed(2));
            $("#total_pago_inicial_cotizador").val(data.EngancheTotal.toFixed(2));
            var total_pago_inicial = parseFloat(data.EngancheTotal) + parseFloat(data.EngancheAdicional);
            $("#total_pago_inicial_display_cotizador").html(formato_moneda(total_pago_inicial));

            for (var i = 0; i < data.Plazos.length; i++) {
                var item = {
                    id: (i + 1),
                    monto_a_financiar: data.MontoAFinanciar,
                    semanas: data.Plazos[i].SemanasPlazos,
                    enganche: data.EngancheTotal,
                    pago_adicional: data.EngancheAdicional,
                    pago_semanal: data.Plazos[i].TotalSemanal,
                    total_a_pagar: data.Plazos[i].TotalCredito,
                    intereses: data.Plazos[i].TotalInteresPlazo,
                    capital: parseFloat(data.Plazos[i].TotalSemanal) - parseFloat(data.Plazos[i].TotalInteresPlazo),
                    monto_pago_comisiones: data.MontoPagoComisiones,
                    monto_pago_diferencial: data.MontoPagoDiferencial
                }
                plazos_credito.push(item);
            }
            mostrar_plazos_cotizador();
            $(modalCreditoPlazosCotizador).appendTo('body').modal('show');
        }

    });
    request.fail(function (jqXHR, textStatus) {
    });

}

function Cotizar() {
    ValidarProducto("Cotizador");
}

function _Cotizar() {
    const item =  document.querySelector(`input[name="PosItems[0].Subtotal"]`);
    if (item != undefined) {
        const target = document.getElementById("dtPOSItems");
        if (target.childNodes.length > 0) {
            var row = target.childNodes[5].childNodes[target.childNodes[5].childNodes.length - 1];
            if (row != undefined) {
                if (row.childNodes.length > 0) {
                    var idx = (target.childNodes[5].childNodes.length - 2);
                    _Cotizador_Idx = idx;
                    Cotizador(true);
                }
            }
        }
    }
}

if (_Cotizador && credito_id > 0) {
    const target = document.getElementById("dtPOSItems");
    if (target != undefined) {
        const observer = new MutationObserver((mutations) => {
            mutations.forEach((mutation) => {
                if (mutation.type == 'childList') {
                    $("#btnGeneric").prop("disabled", true);
                    if (target.childNodes.length > 0) {
                        var row = target.childNodes[5].childNodes[target.childNodes[5].childNodes.length - 1];
                        if (row != undefined) {
                            if (row.childNodes.length > 0) {
                                var idx = (target.childNodes[5].childNodes.length - 2);
                                _Cotizador_Idx = idx;
                                $("#btnGeneric").prop("disabled", false);
                            }
                        }
                    }
                }
            });
        });
        observer.observe(target, {
            attributes: true,
            childList: true,
            subtree: true,
        });
    }
}



