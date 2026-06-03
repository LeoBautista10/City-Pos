
var _globalError = false;
var TipoAdquisicion = -1;
var _IsSwap = false;;
var TemplateCreditoId_FK = 0;
var UsarTemplateCredito = false;
var CRE_POS_ProductoCreditoId = 0;

var pago_inicial = 0;

var datos_credito = {};
var plazos_credito = [];
var clientes_credito = [];
var plazo_seleccionado = {};
var cliente_seleccionado = {};


var modalCreditos = "#pvModalCreditoTotal";
var modalCreditoIMEI = modalCreditos + "IMEI";
var modalCreditoApps = modalCreditos + "Apps";
var modalCreditoPlazos = modalCreditos + "Plazos";
var modalCreditoContrato = modalCreditos + "Contrato";
var modalCreditoClientes = modalCreditos + "Clientes";
var modalCreditoQR = modalCreditos + "QR";

var modalCreditoPlazosCotizador = modalCreditos + "PlazosCotizador";
var ModalCreditoCancelacionVenta = modalCreditos + "RazonCancelacionVenta";

var modales_creditos = [];
modales_creditos.push(modalCreditoIMEI);
modales_creditos.push(modalCreditoApps);
modales_creditos.push(modalCreditoPlazos);
modales_creditos.push(modalCreditoContrato);
modales_creditos.push(modalCreditoClientes);
modales_creditos.push(modalCreditoQR);
modales_creditos.push(modalCreditoPlazosCotizador);
modales_creditos.push(ModalCreditoCancelacionVenta);



async function CRE_POS_RequestData(formData, url, callback) {
    try {
        const response = await fetch(url, {
            method: "POST",
            body: formData,
        });
        const result = await response.json();
        callback(result);
    } catch (error) {
        callback({ Error: error });
    }
}

function merge_options(obj1, obj2) {
    var obj3 = {};
    for (var attrname in obj1) { obj3[attrname] = obj1[attrname]; }
    for (var attrname in obj2) { obj3[attrname] = obj2[attrname]; }
    return obj3;
}

function OperationType() {
    return CT_Operation();
}

function CT_Operation() {

    var _val = -1;
    var result = -1;

    _val = parseInt($("#RetailTypeSaleId option:selected").val());

    switch (_val) {
        case 5: // Venta Equipo Crédito Total
            result = 1;
            break;
        case 6: // Pago Crédito Total
            result = 0;
            break;
        case 17: // Venta Accesorios Crédito Total
            result = 2;
            break;
        case 25: // Venta Crédito Total Soriana
            result = 1;
            break;
    }

    if (result == -1) {
        _val = parseInt($("#RetailTypeSaleId").val());
    }

    switch (_val) {
        case 5: // Venta Equipo Crédito Total
            result = 1;
            break;
        case 6: // Pago Crédito Total
            result = 0;
            break;
        case 17: // Venta Accesorios Crédito Total
            result = 2;
            break;
        case 25: // Venta Crédito Total Soriana
            result = 1;
            break;
    }

    return result;

}




function GetIMEI() {
    var result = "";
    let items = $('#dtPOSItems>tbody>tr :input[data-series]');
    if (items !== "" && items !== null && items !== undefined) {
        if (items[0] != undefined) {
            result = items[0].value;
            if (result.indexOf(',') > -1) {
                var arr = result.split(',');
                result = arr[0];
            }
        }
    }
    return result;
}


function formato_moneda(amount) {
    return new Intl.NumberFormat("es-MX", {
        style: "currency",
        currency: "MXN",
    }).format(amount);
}


function ValidarNaN(valor) {
    return isNaN(valor) ? 0 : valor;
}


function ActualizarPantallaCobro(caller) {

    return ActualizarPantallaCobroCompraEquipo(caller);

}

function ActualizarPantallaCobroCompraEquipo(caller) {

    let remainingPayment = 0;
    if (CT_Operation() == 0) {
        remainingPayment = TotalPago();
    }

    let totalToPay = 0;
    if (CT_Operation() == 1) {
        let downPaymentAmountCreditoTotal = parseFloat($(`input[name="POS_CreditoTotalVM.PagoInicial"]`).val());
        totalToPay = downPaymentAmountCreditoTotal;
        remainingPayment = totalToPay;


        let inputCrediCreditoTotal = $('#lisGrpPayments>li :input[data-modalcreditamount]');

        if (inputCrediCreditoTotal.length > 0) {
            let totalPayments = getTotalPayments();
            inputCrediCreditoTotal[0].value = totalPayments;
            remainingPayment = totalToPay - totalPayments;
            var subtotalRows = getSubtotalRows();
            $('#SubTotalGral').text("$ " + subtotalRows.toFixed(2));
        }

        // 2025-12-04
        // Ref A
        if (inputCrediCreditoTotal.length > 0) {
            let totalPayments = (getSubtotalRows() - parseFloat(downPaymentAmountCreditoTotal))
            inputCrediCreditoTotal[0].value = totalPayments;

            let TotalPagos = getTotalPayments();
            remainingPayment = totalToPay - TotalPagos;//totalPayments;

            $('#ModalPendingPayment').text("$ " + remainingPayment.toFixed(2));

        }

    }

    // A
    // Tomado de POS.js CIRCA línea 2000
    // let downPaymentAmount = parseFloat($('#POSCreditPayJoyVM_DownPaymentAmount').val());
    // let inputCredit = $('#lisGrpPayments>li :input[data-modalcreditamount]');
    // if (inputCredit.length > 0) {
    //     let totalPayments = (getSubtotalRows() - parseFloat(downPaymentAmount));;
    //     inputCredit[0].value = totalPayments;

    //     let TotalPagos = getTotalPayments();
    //     remainingPayment = totalToPay - TotalPagos;//totalPayments;

    //     $('#ModalPendingPayment').text("$ " + remainingPayment.toFixed(2));
    // }




    $('#ModalPendingPayment').text("$ " + remainingPayment.toFixed(2));
    $('#ModalTotalToPay').text("$ " + totalToPay.toFixed(2));



    return remainingPayment;


}


function Set_CT_Operation_Type() {
    $("#etiqueta-pago").html("");
    TipoAdquisicion = CT_Operation();
    switch (TipoAdquisicion) {
        case 0:
            removeCreditViewModelFields();
            addCreditViewModelFields();
            $("#etiqueta-pago").html("Pago a ");
            $("#btnBuscarDatosCredito").off();
            $("#btnBuscarDatosCredito").text("Continuar").hide();
            $("#btnBuscarDatosCredito").on("click", function () {

                // Validar monto máximo de pago diario
                var MontoPago = $(`input[name="POS_CreditoTotalVM.PagoAmortizacion[-1]"]`).val();

                const formPago = new FormData();
                formPago.append("MontoPago", MontoPago);
                formPago.append("CreditoId", credito_id);

                CRE_POS_RequestData(formPago, urls.ValidarPago, function (result) {
                    if (result == null) return;

                    if (!result.Valido) {
                        Swal.fire({
                            icon: "error",
                            title: "Error",
                            html: "La cantidad excede el monto de pago máximo permitido en un día.",
                            allowOutsideClick: false,
                        });
                        return;
                    } else {
                        ocultar_modales_credito();
                        Cobro();
                        $(`input[name="POS_CreditoTotalVM.Folio"]`).val(credito_id);
                        $(`input[name="POSMonthlyPaymentVM.PhoneNumber"]`).val(".");

                        $(`input[name="POS_CreditoTotalVM.WeeklyAmount"]`).val(__WeeklyAmount);
                        $(`input[name="POS_CreditoTotalVM.TotalAmount"]`).val(__TotalAmount);
                        $(`input[name="POS_CreditoTotalVM.WeeksToSettlePayment"]`).val(__WeeksToSettlePayment);
                        $(`input[name="POS_CreditoTotalVM.IMEI"]`).val(__IMEI);


                    }




                });




            })
            openModalCreditoTotal();
            break;
        case 1:
            if (credito_id == 0) {
                Paso_1();
            }
            break;
        case 3:
            if (credito_id == 0) {
                Paso_1();
            }
            break;
        default:
            break;
    }

}


function SwalError(msg) {
    Swal.fire({
        icon: "error",
        title: "Error",
        html: msg,
        animation:false,
        allowOutsideClick: false,
    });
}




function SearchDevice() {

    if (_MultiCandado) {
        SearchDeviceV2();
    } else {
        SearchDeviceV1();
    }

}

function SearchDeviceV1() {

    var _IMEI = '';

    if (SwapCreditoTotal) {
        _IMEI = GetIMEI_Swap();
    } else {
        _IMEI = GetIMEI();
    }

    if (_IMEI == '') {
        Swal.fire({
            icon: "error",
            title: "Error",
            html: _IMEI_NOT_FOUND_IN_POS,
            allowOutsideClick: false,
        });

    }

    if (_IMEI == '') {
        return;
    }


    var Warehouse_LotItem = ItemId();
    ocultar_modales_credito();


    const formData = new FormData();
    formData.append("imei", _IMEI);
    formData.append("CurrentUserWarehouseId", $("#BranchOfficeId").val());
    showLoading("Verificando registro de celular...");
    CRE_POS_RequestData(formData, urls.SearchDevice, function (response) {
        hideLoading();
        if (response.Error != undefined) {
            Swal.fire({
                icon: "error",
                title: "Error",
                html: "Se presentó un problema en la comunicación con el servidor.",
                allowOutsideClick: false,
            });
        }
        else {
            if (response.Found == true) {
                if (response.DeviceType != null) {
                    if (response.DeviceType.toLowerCase().indexOf("ios") > -1) {
                        if (response.PeriodoIncubacionCompleto) {
                            Swal.fire({
                                icon: "success",
                                title: "Validación de registro exitoso.",
                                html: "El número IMEI " + _IMEI + " se encuentra correctamente registrado.",
                                allowOutsideClick: false,
                            }).then((result) => {
                                if (response.PeriodoIncubacionCompleto) {
                                    if (datos_credito.CreditoId == 0 || credito_id == 0) {
                                        Paso_1();
                                    } else {
                                        PlazosCredito();
                                    }
                                }
                            });
                        } else {
                            Swal.fire({
                                icon: "error",
                                title: "Perído de incubacion.",
                                html: "No se ha completado el perído de incubacion para este teléfono.",
                                allowOutsideClick: false,
                            });
                        }
                    } else {
                        Swal.fire({
                            icon: "success",
                            title: "Validación de registro exitoso.",
                            html: "El número IMEI " + _IMEI + " se encuentra correctamente registrado.",
                            allowOutsideClick: false,
                        }).then((result) => {
                            if (datos_credito.CreditoId == 0 || credito_id == 0) {
                                Paso_1();
                            } else {
                                PlazosCredito();
                            }
                        });
                    }

                } else {
                    Swal.fire({
                        icon: "error",
                        title: "Error.",
                        html: "No pudo determinarse el tipo de dispositivo.",
                        allowOutsideClick: false,
                    })
                }
            } else {
                if (response.Message.trim().length > 0) {
                    Swal.fire({
                        icon: "error",
                        title: "Error.",
                        html: filter_message(response.Message), 
                        allowOutsideClick: false,
                    })
                }
                else {
                    Swal.fire({
                        icon: "info",
                        title: "Validación.",
                        html: _IMEI_No_Registrado,
                        allowOutsideClick: false,
                    }).then((result) => {
                        if (response.DeviceType != null) {
                            if (response.DeviceType.toLowerCase().trim().length > 0) {
                                if (response.DeviceType.toLowerCase().indexOf("android") != -1) {
                                    RegistrarDispositivo();
                                } else {
                                    Swal.fire({
                                        icon: "error",
                                        title: "Error.",
                                        html: "El dispositivo es de tipo iOS y no pudo determinarse su período de incubación.",
                                        allowOutsideClick: false,
                                    })
                                }
                            }
                        } else {
                            Swal.fire({
                                icon: "error",
                                title: "Error.",
                                html: "No pudo determinarse el tipo de dispositivo.",
                                allowOutsideClick: false,
                            })
                        }
                    });
                }

            }

        }

    });

}

function ItemId() {
    var Warehouse_LotItem = 0;
    let items = $('#dtPOSItems>tbody>tr>td :input[data-whswarehouselotitemid]');
    if (items != undefined && items.length > 0) {
        Warehouse_LotItem = items[0].value;
    }
    if (Warehouse_LotItem == 0) {
        Warehouse_LotItem = $(`input[name="PosItems[0].WHS_WarehouseItemId"]`).val();
    }
    return Warehouse_LotItem;
}

function ocultar_modales_credito() {
    for (var i = 0; i < modales_creditos.length; i++) {
        $(modales_creditos[i]).modal('hide');
    }
}

function mostrar_modal_credito(modal) {
    $(modal).appendTo('body').modal('show');
}


function ValidarProducto(caller) {
    var PosItems_0_ItemId = document.querySelector(`input[name="PosItems[0].ItemId"]`);
    if (PosItems_0_ItemId != undefined) {
        var formData = new FormData();
        formData.append("ItemId", PosItems_0_ItemId.value);
        formData.append("TipoProductoCredito", CRE_POS_ProductoCreditoId);
        CRE_POS_ProductoCreditoId
        CRE_POS_RequestData(formData, urls.ValidarVentaProducto, function (result) {
            if (result == null) {
                _VentaProductoValida = false;
                Swal.fire({
                    icon: "error",
                    title: "Error",
                    html: _MotivoVentaInvalida,
                    allowOutsideClick: false,
                });
                return;
            }
            if (!result.result) {
                _VentaProductoValida = false;
                _MotivoVentaInvalida = result.reason;
                Swal.fire({
                    icon: "error",
                    title: "Error",
                    html: _MotivoVentaInvalida,
                    allowOutsideClick: false,
                });
                return;
            }
            _VentaProductoValida = true;
            switch (caller) {
                case "Create":
                    savePOS();
                    break;
                case "Cotizador":
                    Cotizador(true);
                    break;

            }
        })
    }

}

function filter_message(message) {
    if (message.indexOf("no establecida como instancia") != -1) {
        message = _Solicitar_Convenio;
    }
    if (message.indexOf("IMEI Ya existe.") != -1) {
        message = _IMEI_ya_existe;
    }
    return message;
}

document.addEventListener('DOMContentLoaded', function () {

        switch (parseInt($("#RetailTypeSaleId").val())) {
            case 6: // Pago Crédito Total
            case 25: // Venta Equipo Crédito Total Soriana
                $("#RecibiDinero").off();
                $('.modalPaymentAmount').off();
                $('.modalpayCheck').off();

                $("#RecibiDinero").change(ActualizarPantallaCobroCompraEquipo);
                $('.modalPaymentAmount').change(ActualizarPantallaCobroCompraEquipo);
                $('.modalpayCheck').change(ActualizarPantallaCobroCompraEquipo);

                break;
            default:
                break;
        }


})
