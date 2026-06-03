
var _Cotizador_Idx = -1;
var pago_inicial_cotizador = 0;
var _VentaProductoValida = false;
var _MotivoVentaInvalida = 'El artículo no está activo para la venta en el módulo de crédito.';

var _Plazos = null;
var _PlazoSeleccionado = null;
var _PlazoSeleccionadoIdx = -1;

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

    let MontoAPagarPorCliente = parseInt($(`input[name="pago_inicial_cotizador"]`).val().trim());

    if (__pago_inicial != 0) {

        __pago_adicional = (__pago_inicial - _PlazoSeleccionado.Enganche - _PlazoSeleccionado.MontoPagoDiferencial - _PlazoSeleccionado.MontoPagoComisiones);
    }

    $(`input[name="pago_adicional_cotizador"]`).val(__pago_adicional);

    var PagoAdicional = $(`input[name="pago_adicional_cotizador"]`).val();
    if (PagoAdicional.trim().length == 0) {
        PagoAdicional = 0;
    }

    let Semanas = _PlazoSeleccionado == null ? 0 : _PlazoSeleccionado.SemanasPlazos;

    var payload = {
        CreditId: credito_id,
        Warehouse_LotItem: Warehouse_LotItem,
        Subtotal: PosItems_Subtotal,
        PagoAdicional: PagoAdicional,
        Semanas: Semanas,
        MontoAPagarPorCliente: MontoAPagarPorCliente,
    };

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
            _Plazos = data.Plazos;
            for (var i = 0; i < _Plazos.length; i++) {
                if (_Plazos[i].Selected) {
                    _PlazoSeleccionadoIdx = i;
                }
                var item = {
                    id: (i + 1),
                    monto_a_financiar: _Plazos[i].MontoAFinanciar,
                    semanas: _Plazos[i].SemanasPlazos,
                    enganche: _Plazos[i].PagoInicial,
                    pago_adicional: _Plazos[i].EngancheAdicional,
                    pago_semanal: _Plazos[i].TotalSemanal,
                    total_a_pagar: _Plazos[i].TotalCredito,
                    intereses: _Plazos[i].TotalInteresPlazo,
                    capital: parseFloat(_Plazos[i].TotalSemanal) - parseFloat(_Plazos[i].TotalInteresPlazo),
                    monto_pago_comisiones: _Plazos[i].MontoPagoComisiones,
                    monto_pago_diferencial: _Plazos[i].MontoPagoDiferencial,
                    interes_ordinario_anual: parseFloat(_Plazos[i].InteresOrdinarioAnual),
                }
                plazos_credito.push(item);
            }
            if (_PlazoSeleccionadoIdx == -1) {
                _PlazoSeleccionadoIdx = 0;
            }

            let PlazoSeleccionado = _Plazos[_PlazoSeleccionadoIdx];
            $("#pago_inicial_cotizador").val(PlazoSeleccionado.PagoInicial);
            $("#pago_inicial_display_cotizador").val(PlazoSeleccionado.PagoInicial.toFixed(2));
            $("#total_pago_inicial_cotizador").val(PlazoSeleccionado.PagoInicial.toFixed(2));
            var total_pago_inicial = parseFloat(PlazoSeleccionado.PagoInicial);
            $("#total_pago_inicial_display_cotizador").html(formato_moneda(total_pago_inicial));

            _PlazoSeleccionado = PlazoSeleccionado;

            mostrar_plazos_cotizadorV2();

            $(modalCreditoPlazosCotizador).appendTo('body').modal('show');
        }

    });
    request.fail(function (jqXHR, textStatus) {
        parse_error(jqXHR.responseText);
    });

}

function Cotizar() {
    ValidarProducto("Cotizador");
}

function _Cotizar() {
    const item = document.querySelector(`input[name="PosItems[0].Subtotal"]`);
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


function mostrar_plazos_cotizadorV2() {
    plazo_seleccionado = {};
    $("#detalle-plazos-credito-total-cotizador").html('');
    for (var i = 0; i < plazos_credito.length; i++) {
        var enganche = formato_moneda(plazos_credito[i].enganche);
        var pago_adicional = formato_moneda(plazos_credito[i].pago_adicional);
        var pago_semanal = formato_moneda(plazos_credito[i].pago_semanal);
        var total_a_pagar = formato_moneda(plazos_credito[i].total_a_pagar);
        let checked = '';
        if (i == _PlazoSeleccionadoIdx) {
            checked = 'checked';
        }
        var tr = `<tr>`;
        tr += `<td class="text-center"><input data-ref='${i}' type='radio' ${checked} value=${enganche} name='semana' id='r-${i}' onclick='set_pago_inicial_cotizador(this);'/></td>`;
        tr += `<td class="text-left">` + plazos_credito[i].semanas + ` Semanas</td>`;
        tr += `<td class="text-right" idx='${i}'>` + enganche + `</td>`;
        tr += `<td class="text-right">` + pago_semanal + `</td>`;
        tr += `<td class="text-right">` + total_a_pagar + `</td>`;
        tr += `</tr>`;
        $("#detalle-plazos-credito-total-cotizador").append(tr);
        integer();
    }
}

function set_pago_inicial_cotizador(e) {
    _PlazoSeleccionado = _Plazos[parseInt(e.getAttribute('data-ref'))];
    let eVal = e.value;
    eVal = eVal.replace('$', '');
    eVal = eVal.replace(',', '');
    let val = parseInt(eVal);
    $("#pago_inicial_cotizador").val(val);
}

function PlazosCreditoV2(reload) {

    removeCreditViewModelFields();
    addCreditViewModelFields();


    plazo_seleccionado = {};

    var Id = datos_credito.CreditoId == null ? credito_id : datos_credito.CreditoId;
    var Warehouse_LotItem = ItemId();
    var PosItems_0_Subtotal = $(`input[name="PosItems[0].Subtotal"]`).val();

    var __pago_adicional = 0;
    var __pago_inicial = parseInt($(`input[name="pago_inicial"]`).val().trim());

    let MontoAPagarPorCliente = parseInt($(`input[name="pago_inicial"]`).val().trim());

    if (__pago_inicial != 0) {

        let _PlazoSeleccionadoPagoMinimo = parseInt(_PlazoSeleccionado.Enganche);

        if (__pago_inicial < _PlazoSeleccionadoPagoMinimo) {
            __pago_inicial = _PlazoSeleccionadoPagoMinimo;
        }
        if (__pago_inicial == 0) {
            __pago_adicional = 0;
        } else {
            __pago_adicional = Math.abs(_PlazoSeleccionadoPagoMinimo - __pago_inicial);
        }
    }

    $(`input[name="pago_adicional"]`).val(__pago_adicional);

    var PagoAdicional = $(`input[name="pago_adicional"]`).val();
    if (PagoAdicional.trim().length == 0) {
        PagoAdicional = 0;
    }

    let Semanas = _PlazoSeleccionado == null ? 0 : _PlazoSeleccionado.SemanasPlazos;

    var payload = {
        CreditId: Id,
        Warehouse_LotItem: Warehouse_LotItem,
        Subtotal: PosItems_0_Subtotal,
        PagoAdicional: PagoAdicional,
        Semanas: Semanas,
        MontoAPagarPorCliente: MontoAPagarPorCliente,
    };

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
                $("#pago_inicial").val(pago_inicial);
            });
            return;
        } else {
            plazos_credito = [];
            _Plazos = data.Plazos;

            _PlazoSeleccionadoIdx = -1;
            for (var i = 0; i < _Plazos.length; i++) {
                if (_Plazos[i].Selected) {
                    _PlazoSeleccionadoIdx = i;
                }
                var item = {
                    id: (i + 1),
                    monto_a_financiar: _Plazos[i].MontoAFinanciar,
                    semanas: _Plazos[i].SemanasPlazos,
                    enganche: _Plazos[i].PagoInicial,
                    pago_adicional: _Plazos[i].EngancheAdicional,
                    pago_semanal: _Plazos[i].TotalSemanal,
                    total_a_pagar: _Plazos[i].TotalCredito,
                    intereses: _Plazos[i].TotalInteresPlazo,
                    capital: parseFloat(_Plazos[i].TotalSemanal) - parseFloat(_Plazos[i].TotalInteresPlazo),
                    monto_pago_comisiones: _Plazos[i].MontoPagoComisiones,
                    monto_pago_diferencial: _Plazos[i].MontoPagoDiferencial,
                    monto_enganche: _Plazos[i].Enganche,
                    porcentaje_enganche: parseFloat(_Plazos[i].PorcentajeEnganche),
                    interes_ordinario_anual: parseFloat(_Plazos[i].InteresOrdinarioAnual),
                    monto_total_compra: parseFloat(_Plazos[i].MontoTotalCompra),
                }
                plazos_credito.push(item);
            }

            if (_PlazoSeleccionadoIdx == -1) {
                _PlazoSeleccionadoIdx = 0;
            }

            let PlazoSeleccionado = _Plazos[_PlazoSeleccionadoIdx];

            $("#pago_inicial").val(PlazoSeleccionado.PagoInicial);
            $("#pago_inicial_display").val(PlazoSeleccionado.PagoInicial.toFixed(2));
            $("#total_pago_inicial").val(PlazoSeleccionado.PagoInicial.toFixed(2));
            var total_pago_inicial = parseFloat(PlazoSeleccionado.PagoInicial);
            $("#total_pago_inicial_display").html(formato_moneda(total_pago_inicial));


            _PlazoSeleccionado = PlazoSeleccionado;


            mostrar_plazosV2();
        }

    });
    request.fail(function (jqXHR, textStatus) {
        parse_error(jqXHR.responseText);
    });

}


function mostrar_plazosV2() {
    plazo_seleccionado = {};
    $("#detalle-plazos-credito-total").html('');
    for (var i = 0; i < plazos_credito.length; i++) {
        var monto_enganche = formato_moneda(plazos_credito[i].monto_enganche);

        var enganche = formato_moneda(plazos_credito[i].enganche);
        var pago_adicional = formato_moneda(plazos_credito[i].pago_adicional);
        var pago_semanal = formato_moneda(plazos_credito[i].pago_semanal);
        var total_a_pagar = formato_moneda(plazos_credito[i].total_a_pagar);

        let checked = '';
        if (i == _PlazoSeleccionadoIdx) {
            checked = 'checked';
        }

        var tr = `<tr>`;

        tr += `<td class="text-center"><input class='plazo_seleccionado' data-ref='${i}' type='radio' ${checked} value=${enganche} name='semana' id='r-${i}' onclick='set_pago_inicial(this);'/></td>`;

        tr += `<td class="text-left">` + plazos_credito[i].semanas + ` Semanas</td>`;
        tr += `<td class="text-right">` + enganche + `</td>`;
        tr += `<td class="text-right">` + pago_semanal + `</td>`;
        tr += `<td class="text-right">` + total_a_pagar + `</td>`;
        tr += `</tr>`;
        $("#detalle-plazos-credito-total").append(tr);
        integer();
    }
    $(".plazo_seleccionado").on("click", function () {
        marcar_plazo_como_seleccionado($(this).attr('data-ref'));
    });
    if (_PlazoSeleccionadoIdx != -1) {
        marcar_plazo_como_seleccionado(_PlazoSeleccionadoIdx);
    }
    $(modalCreditoPlazos).appendTo('body').modal('show');

}

function set_pago_inicial(e) {
    _PlazoSeleccionado = _Plazos[parseInt(e.getAttribute('data-ref'))];
    let eVal = e.value;
    eVal = eVal.replace('$', '');
    eVal = eVal.replace(',', '');
    let val = parseInt(eVal);
    $("#pago_inicial").val(val);
}

function marcar_plazo_como_seleccionado(idx) {
    for (var i = 0; i < plazos_credito.length; i++) {
        plazos_credito[i].selected = false;
    }
    plazos_credito[idx].selected = true;
    plazo_seleccionado = plazos_credito[idx];
    $(`input[name="POS_CreditoTotalVM.PagoInicial"]`).val(plazo_seleccionado.enganche);
    $(`input[name="POS_CreditoTotalVM.MontoEnganche"]`).val(plazo_seleccionado.monto_enganche);
}

function parse_error(src) {


    let error = 'Error no especificado.';
    let i = src.indexOf('<title>');
    if (i != -1) {
        let e = src.indexOf('</title>');
        if (e != -1) {
            error = src.substring(i + '<title>'.length, e);
        }
    }

    let line = '';
    if (src.indexOf('ITNS.ERP.') != -1) {
        let arr = src.split('ITNS.ERP.');
        if (arr != undefined) {
            let erp_error = arr[1];
            let br = erp_error.indexOf('<br>');
            if (br != -1) {
                line = erp_error.substring(0, br);
            }
        }
    }

    let msg = error;
    if (line.length > 0) {
        msg += '<br><br><small>' + line + '</small>';
    }

    Swal.fire({
        icon: "error",
        title: "Error en servidor",
        html: msg,
        allowOutsideClick: false,
        animation: false,
    }).then((result) => {
    });


}