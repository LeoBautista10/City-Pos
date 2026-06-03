'use strict';


var SwapCreditoTotal = false;
var viewModel = "POS_CreditoTotalVM";
var viewModelFields = [
    "Folio",
    "DownPaymentAmount",
    "WeeklyAmount",
    "TotalAmount",
    "WeeksToSettlePayment",
    "TAG",
    "IMEI",
    "OperationType",
    "MontoAFinanciar",
    "Semanas",
    "PagoInicial",
    "PagoAdicional",
    "PagoSemanal",
    "TotalCredito",
    "Intereses",
    "Capital",
    "DiaPago",
    "MontoPagoComisiones",
    "MontoPagoDiferencial",
    "VideoAgreementConfigurationId",
    "MetaMapReferencia",
    "MetaMapReferenciaId",
    "PrecioVentaEquipo",
    "PrecioLista",
    "RetailTypeSaleId",
    "SalesWithin_Soriana",
    "MontoEnganche",
    "PorcentajeEnganche",
    "InteresOrdinarioAnual",

];




$(start);



var _IMEI_NOT_FOUND_IN_POS = 'No se encontró el IMEI del dispositivo en la pantalla actual.';

/*
 * Start
 */


function start() {

    $("#btnGeneric").hide();

    if (_Cotizador && dataValues.action != "Swap") {
        $("#btnGeneric").addClass("mr-2 ml-2").text("? Cotizar").prop("disabled", true).show().on("click", function () {
            Cotizar();
        });
    }

    if (CT_Operation() == 1) {
        $("#btnExit").off();
        $("#btnExit").attr("href", "javascript:cancelando_venta();");
    }


    $(`input[name="chkSearchCustomer"]`).on("click", function () {
        $(".SearchCustomerControl").prop("disabled", true).val('');
        $("#Search" + $(this).val()).prop("disabled", false).focus();
    });

    $("#bntBuscarClientesCredito").on("click", function () {
        ClientesCredito();
    });

    $(modalCreditoClientes).on('shown.bs.modal', function (event) {
        $("#tabla-clientes-credito").addClass("table");
    })


    $(".btnAceptarPlazo").on("click", function () {
        if (_globalError) {
            Swal.fire({
                icon: "error",
                title: "Error",
                html: "Se presentó un error inesperado.",
                allowOutsideClick: false,
            });
        } else {

            if (CT_Operation() == 1) {
                if (plazo_seleccionado.pago_semanal == undefined) {
                    Swal.fire({
                        icon: "error",
                        title: "Error",
                        html: "Seleccione un plazo.",
                        allowOutsideClick: false,
                    });
                } else {
                    ocultar_modales_credito();
                    if (_ModalCreditoIMEI) {
                        Paso_3();
                    } else {
                        Cobro();
                    }
                }
            } else {
                mostrar_datos_cliente_seleccionado();
                ocultar_modales_credito();
                Cobro();
            }
        }
    });

    $(".btnCerrarModalPlazos").on("click", function () {
        pago_inicial = 0;
        _globalError = false;
        $(`input[name="pago_inicial"]`).val('');
        $(`input[name="pago_adicional"]`).val('');
    });


    $("#btnBuscarDatosCredito").on("click", function () {
        if (credito_id == 0) return;
        var op = CT_Operation();
        if (op == 0) { // Pago a crédito
            ocultar_modales_credito();
            $(`input[name="POS_CreditoTotalVM.DownPaymentAmount"]`).val(pago_inicial);
        } else {
            showLoading("Procesando...");
            document.location = "/Sales/POS/Create?cre=" + credito_sqid + "&RetailTypeSaleId=" + parseInt($("#RetailTypeSaleId option:selected").val());
        }
    });

    $("#btnCerrarCreditoTotalIMEI").on("click", function () {

        var celularValido = true;
        var celCreditoTotal = $("#CelCreditoTotal").val().trim();

        if (celCreditoTotal.length == 0) {
            celularValido = false;
        }

        if (celCreditoTotal.length < 10) {
            celularValido = false;
        }

        if (!celularValido) {
            $("#CelCreditoTotal").focus();
            $("#CelCreditoTotal").addClass('border border-danger');
            Swal.fire({
                icon: "warning",
                title: "Validación",
                html: "El número de celular debe ser de 10 dígitos.",
                allowOutsideClick: false,
            });
            return;

        }

        Paso_4();
    });

    $("#btnDispositivoRegistrado").on("click", function () {
        SearchDevice();
    });

    $('#POS_CreditoTotalVM_IMEI').on("change", function () {
        imeCreditoTotalChange();
    });

    $('#btnAceptarContrato').on("click", function () {



        var codigo = $("#codigo-aceptacion").val().trim();
        if (codigo.length == 0) {
            $("#codigo-aceptacion").addClass("border border-danger");
            return;
        }

        var request = $.ajax({
            url: urls.ValidarCodigoAceptacion
            , method: 'POST'
            , cache: false
            , data: { CreditoId: credito_id, Codigo: codigo }
        });

        request.done(function (data) {
            if (data === null) {
                Swal.fire({
                    icon: "error",
                    title: "Error",
                    html: "Error validando el código.",
                    allowOutsideClick: false,
                });
                return;
            }

            if (!data.CodigoAceptacion) {
                Swal.fire({
                    icon: "error",
                    title: "Error",
                    html: "Código inválido.",
                    allowOutsideClick: false,
                });
            } else {
                ocultar_modales_credito();
                Cobro();
            }


        });
        request.fail(function (jqXHR, textStatus) {
        });
    });

    $('input[name="apps-instaladas"]').on("click", function () {
        $("#btnAppsInstaladas").prop("disabled", $(this).val() == 0);
    });

    $("#btnAppsInstaladas").on("click", function () {
        ocultar_modales_credito();
    });

    $(".btnCancelarVenta").on("click", function () {
        cancelando_venta();
    });


    $("#btnGuardarMotivoCancelacion").on("click", function () {

        if ($("#CatCausaCancelacion").val().length == 0) {
            Swal.fire({
                icon: "error",
                title: "Error",
                html: "Se requiere el motivo de cancelación.",
                allowOutsideClick: false,
                animation: false,
            });

            return;
        }

        if ($("#CausaCancelacion").val().length == 0) {
            Swal.fire({
                icon: "error",
                title: "Error",
                html: "Se requiere una descripción explicando el motivo de cancelación.",
                allowOutsideClick: false,
                animation: false,
            });

            return;
        }


        let formData = new FormData();
        formData.append("Id", $("#VentaCanceladaId").val());
        formData.append("CreCatMotivoVentaCanceladaId_FK", $("#CatCausaCancelacion").val());
        formData.append("CausaCancelacion", $("#CausaCancelacion").val());
        CRE_POS_RequestData(formData, urls.GuardarMotivoCancelacion, function (result) {
            document.location = urls.ExitCreate;
        })
    });


    limpiar_modales_credito();

    if (credito_id > 0) {
        DatosCredito(credito_id);
    }
}




/*
 * Llamada inicial desde POS
 */

function openModalCreditoTotal(NameDataTypeSale) {

    TipoAdquisicion = CT_Operation();
    $(`input[name="POS_CreditoTotalVM.TAG"]`).val(TipoAdquisicion);



    limpiar_modales_credito();

    switch (dataValues.action) {
        case "SWAP":
            Swap_Paso_1();
            break;
        default:
            if (TipoAdquisicion == 1) {
                pago_inicial = 0;
                _globalError = false;
                if (_SearchDevice) {
                    SearchDevice();
                } else {
                    Paso_1();
                }
            } else {
                Paso_1();
            }
            break;
    }
}


/*
 * Flujo principal
 */


// Paso 1 - Seleccionar Cliente
function Paso_1() {
    ocultar_modales_credito();
    if (cliente_id > 0) {
        Paso_2()
    } else {
        if (UsarTemplateCredito) {
            if (TemplateCreditoId_FK == 0) {
                Swal.fire({
                    icon: "error",
                    title: "Operación",
                    html: "Esta sucursal no tiene asignado un template de crédito. <br/> Contacte al supervisor.",
                    animation: false,
                    allowOutsideClick: false,
                }).then((result) => {
                    document.location = '/Sales/POS';
                });
                return;
            }
        }
        $(modalCreditoClientes).appendTo('body').modal('show');
    }
}

// Paso 2- Seleccionar Plan de Pago
function Paso_2() {
    pago_inicial = 0;
    _globalError = false;
    ocultar_modales_credito();
    PlazosCredito();
}

// Paso_3 - IMEI Equipo y Número de CHIP Celular
function Paso_3() {
    if (plazo_seleccionado.id != undefined) {
        ocultar_modales_credito();
        mostrar_datos_cliente_seleccionado();
        GetItemsByTypesaleBranchDownCreditoTotal();
        $(modalCreditoIMEI).appendTo('body').modal('show');
    }
}

// Paso 4 - Envío de contrato y código de aceptación de contrato
function Paso_4() {

    const formData = new FormData();
    formData.append("DiaPago", $("#DiaPago").val());
    formData.append("CreditoId", datos_credito.CreditoId);

    formData.append("MontoAFinanciar", plazo_seleccionado.monto_a_financiar.toFixed(2));
    formData.append("Semanas", plazo_seleccionado.semanas);
    formData.append("Enganche", plazo_seleccionado.enganche.toFixed(2));
    formData.append("PagoAdicional", plazo_seleccionado.pago_adicional.toFixed(2));
    formData.append("PagoSemanal", plazo_seleccionado.pago_semanal.toFixed(2));
    formData.append("TotalAPagar", plazo_seleccionado.total_a_pagar.toFixed(2));
    formData.append("Intereses", plazo_seleccionado.intereses.toFixed(2));
    formData.append("Capital", plazo_seleccionado.capital.toFixed(2));

    formData.append("MontoPagoComisiones", plazo_seleccionado.monto_pago_comisiones.toFixed(2));
    formData.append("MontoPagoDiferencial", plazo_seleccionado.monto_pago_diferencial.toFixed(2));

    formData.append("WHS_WarehouseLotItemId", $(`input[name="PosItems[0].WHS_WarehouseLotItemId"]`).val());
    formData.append("IMEI", $(`input[name="PosItems[0].Series[0]"]`).val());
    formData.append("ItemId", $(`input[name="PosItems[0].ItemId`).val());
    formData.append("Subtotal", $(`input[name="PosItems[0].Subtotal`).val());
    formData.append("DescripcionEquipo", $(`input[name="PosItems[0].ItemDescription`).val());


    formData.append("CelCreditoTotal", $("#CelCreditoTotal").val());
    formData.append("RetailTypeSaleId", $("#RetailTypeSaleId").val());
    formData.append("PorcentajeEnganche", plazo_seleccionado.porcentaje_enganche);
    formData.append("InteresOrdinarioAnual", plazo_seleccionado.interes_ordinario_anual);

    if (_ModalCreditoContrato) {
        showLoading(labels.Processing);
        CRE_POS_RequestData(formData, urls.EnviarContrato, function (result) {
            hideLoading();
            if (result == null) return;
            if (result.CelCreditoTotal.trim().length > 0) {
                if (result.CelCreditoTotal.toLowerCase() == "duplicado") {
                    Swal.fire({
                        icon: "error",
                        title: "Error",
                        html: "El número de teléfono " + $("#CelCreditoTotal").val() + " ya está registrado en la base de datos.",
                        allowOutsideClick: false,
                    });
                    
                } else {

                    if (result.CelCreditoTotal.toLowerCase() == "telefonoinvalido") {
                        Swal.fire({
                            icon: "error",
                            title: "Error",
                            html: "El número de teléfono " + $("#CelCreditoTotal").val() + " es inválido.",
                            allowOutsideClick: false,
                        });
                    } else {
                        ocultar_modales_credito();
                        $(modalCreditoContrato).appendTo('body').modal('show');
                        setTimeout(function () {
                            $("#codigo-aceptacion").focus();
                        }, 1000);
                        $(".enviar-codigo-contrato-telefono").text(result.CelCreditoTotal);

                    }


                }
            }
        });
    } else {
        Cobro();
    }

}

// Paso 5 - Instrucciones de instalación de aplicaciones a instalar en el equipo nuevo
function Paso_5() {
    var request = $.ajax({
        url: urls.InstruccionesApps
        , method: 'POST'
        , cache: false
        , data: {}
    });

    request.done(function (data) {
        if (data === null) {
            return;
        }

        $("#instrucciones-apps").html(data.Instrucciones);
        $(modalCreditoApps).appendTo('body').modal('show');

    });
    request.fail(function (jqXHR, textStatus) {
    });
}

function Cobro() {

    $("#Lst_PaymentMethods_3__Pay").prop("checked", false);

    $("#POS_CreditoTotalVM.SalesWithin_Soriana").val("False");
    if (SalesWithin_Soriana) {
        $("#POS_CreditoTotalVM.SalesWithin_Soriana").val("True");
        $(`input[name="Lst_PaymentMethods[0].Amount"`).val($("#POS_CreditoTotalVM_PrecioVentaEquipo").val());
    }


    mostrar_datos_cliente_seleccionado();
    openModalPayment();
}

/*
 * Ajax
 */



function PlazosCredito(reload) {
    PlazosCreditoV2(reload);
}

function PlazosCreditoA(reload) {

    removeCreditViewModelFields();
    addCreditViewModelFields();


    plazo_seleccionado = {};

    var Id = datos_credito.CreditoId == null ? credito_id : datos_credito.CreditoId;
    var Warehouse_LotItem = ItemId();
    var PosItems_0_Subtotal = $(`input[name="PosItems[0].Subtotal"]`).val();

    var __pago_adicional = 0;
    var __pago_inicial = parseInt($(`input[name="pago_inicial"]`).val().trim());

    if (__pago_inicial < pago_inicial) {
        __pago_inicial = pago_inicial;
    }
    if (__pago_inicial == 0) {
        __pago_adicional = 0;
    } else {
        __pago_adicional = Math.abs(pago_inicial - __pago_inicial);
    }
    $(`input[name="pago_adicional"]`).val(__pago_adicional);

    var PagoAdicional = $(`input[name="pago_adicional"]`).val();
    if (PagoAdicional.trim().length == 0) {
        PagoAdicional = 0;
    }

    var payload = { CreditId: Id, Warehouse_LotItem: Warehouse_LotItem, Subtotal: PosItems_0_Subtotal, PagoAdicional: PagoAdicional };

    console.clear();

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
            pago_inicial = data.EngancheTotal.toFixed(2) - data.EngancheAdicional.toFixed(2);

            $("#pago_inicial").val(data.EngancheTotal);
            $("#pago_inicial_display").val(data.EngancheTotal.toFixed(2));
            $("#total_pago_inicial").val(data.EngancheTotal.toFixed(2));

            var total_pago_inicial = parseFloat(data.EngancheTotal) + parseFloat(data.EngancheAdicional);
            $("#total_pago_inicial_display").html(formato_moneda(total_pago_inicial));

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
                    monto_pago_diferencial: data.MontoPagoDiferencial,
                    monto_enganche: data.Enganche,
                    porcentaje_enganche: parseFloat(data.PorcentajeEnganche)
                }
                plazos_credito.push(item);
            }


            mostrar_plazos();
            $(".btnAceptarPlazo").addClass("disabled");
            $(modalCreditoPlazos).appendTo('body').modal('show');
        }

    });
    request.fail(function (jqXHR, textStatus) {
    });

}

function DatosCredito(Id, MostrarPlazos) {

    var request = $.ajax({
        url: urls.DatosCredito
        , method: 'POST'
        , cache: false
        , data: { Id: Id }
    });

    request.done(function (data) {
        if (data === 0) {
            return;
        }
        datos_credito = data.Data;
        credito_id = datos_credito.CreditoId;
        nombre_cliente = nombre_cliente.length == 0 ? datos_credito.NombreCliente : nombre_cliente;

        CRE_POS_ProductoCreditoId = datos_credito.ProductoCreditoId;

        var datos_credito_Cliente = 'Cliente: ' + nombre_cliente + ' <br /> Número de Crédito: ' + credito_id + ' <br /> ' + datos_credito.ProductoCredito + '<br /> Monto Autorizado: ' + formato_moneda(datos_credito.MontoPreAutorizado);

        $(`span[data-valmsg-for="Cat_CustomerId"]`).parent().append('<div class="mt-2 text-muted bg-light p-2"><strong>' + datos_credito_Cliente + '</strong></div>');


        if (MostrarPlazos != undefined) {
            Paso_2();
        }
    });
    request.fail(function (jqXHR, textStatus) {
    });

}
function ClientesCredito() {

    cliente_seleccionado = {};
    showLoading("Procesando...");

    var SearchCreditId = $("#SearchCreditId").val();
    var SearchPhoneNumber = $("#SearchPhoneNumber").val();
    var SearchCURP = $("#SearchCURP").val();
    var params = '/?TipoAdquisicion=' + CT_Operation() + '&CreditId=' + SearchCreditId + '&PhoneNumber=' + SearchPhoneNumber + '&CURP=' + SearchCURP + "&WarehouseId=" + $("#BranchOfficeId").val();


    $("#detalle-clientes-credito-total").load(urls.ClientesCredito + params, function () {
        hideLoading();
        $("#detalle-clientes-credito-total").addClass("table table-bordered");
        numeric();
    });
}


function ClientesCreditoA() {

    TipoAdquisicion = 1;
    var opcion = $("#RetailTypeSaleId option:selected").text();
    if (opcion.indexOf("ACCESORIOS") > -1) {
        TipoAdquisicion = 2;
    }

    cliente_seleccionado = {};
    $("#detalle-clientes-credito-total").load(urls.ClientesCredito + '/?TipoAdquisicion=' + TipoAdquisicion);


    var request = $.ajax({
        url: urls.ClientesCredito
        , method: 'POST'
        , cache: false
        , data: { TipoAdquisicion: TipoAdquisicion }
    });

    request.done(function (data) {
        if (data === 0) {
            return;
        }
        clientes_credito = [];
        for (var i = 0; i < data.length; i++) {
            var item = {
                idx: i,
                id: data[i].Id,
                nombre: data[i].NombreCompleto,
                telefono: data[i].Telefono,
                direccion: data[i].DireccionCompleta,
                correo: data[i].Email,
                credito_id: data[i].CreditoId,
                selected: false
            }
            clientes_credito.push(item);
        }
        mostrar_clientes();
    });
    request.fail(function (jqXHR, textStatus) {
    });

}

function CreditoTotalID(creditoId) {

    var request = $.ajax({
        url: urls.CreditoTotalID
        , method: 'POST'
        , cache: false
        , data: { Id: credito_total_code }
    });

    request.done(function (data) {
        if (data === null) {
            return;
        }

        credito_total_id = data.ID;
        $("#RetailTypeSaleId").val(credito_total_id).change();
        DatosCredito(creditoId);

    });
    request.fail(function (jqXHR, textStatus) {
    });

}


function mostrar_plazos() {
    plazo_seleccionado = {};
    $("#detalle-plazos-credito-total").html('');
    for (var i = 0; i < plazos_credito.length; i++) {
        var monto_enganche = formato_moneda(plazos_credito[i].monto_enganche);

        var enganche = formato_moneda(plazos_credito[i].enganche);
        var pago_adicional = formato_moneda(plazos_credito[i].pago_adicional);
        var pago_semanal = formato_moneda(plazos_credito[i].pago_semanal);
        var total_a_pagar = formato_moneda(plazos_credito[i].total_a_pagar);
        var tr = `<tr>`;
        tr += `<td><input type="radio" id="plazo_` + i + `" name="radio_plazo" class="plazo_seleccionado" value="` + i + `"/></td>`;
        tr += `<td class="text-left"><label style="cursor:pointer;" for="plazo_` + i + `">` + plazos_credito[i].semanas + ` Semanas</label></td>`;
        tr += `<td class="text-right">` + enganche + `</td>`;
        tr += `<td class="text-right">` + pago_semanal + `</td>`;
        tr += `<td class="text-right">` + total_a_pagar + `</td>`;
        tr += `</tr>`;
        $("#detalle-plazos-credito-total").append(tr);
        integer();
    }
    $(".plazo_seleccionado").on("click", function () {
        for (var i = 0; i < plazos_credito.length; i++) {
            plazos_credito[i].selected = false;
        }
        var idx = $(this).val();
        plazos_credito[idx].selected = true;
        plazo_seleccionado = plazos_credito[idx];
        $(`input[name="POS_CreditoTotalVM.PagoInicial"]`).val(plazo_seleccionado.enganche);
        $(`input[name="POS_CreditoTotalVM.MontoEnganche"]`).val(plazo_seleccionado.monto_enganche);
        $(".btnAceptarPlazo").removeClass("disabled").prop("disabled", false);

    });

}

function mostrar_plazos_cotizador() {
    plazo_seleccionado = {};
    $("#detalle-plazos-credito-total-cotizador").html('');
    for (var i = 0; i < plazos_credito.length; i++) {
        var enganche = formato_moneda(plazos_credito[i].enganche);
        var pago_adicional = formato_moneda(plazos_credito[i].pago_adicional);
        var pago_semanal = formato_moneda(plazos_credito[i].pago_semanal);
        var total_a_pagar = formato_moneda(plazos_credito[i].total_a_pagar);
        var tr = `<tr>`;
        tr += `<td class="text-left">` + plazos_credito[i].semanas + ` Semanas</td>`;
        tr += `<td class="text-right">` + enganche + `</td>`;
        tr += `<td class="text-right">` + pago_semanal + `</td>`;
        tr += `<td class="text-right">` + total_a_pagar + `</td>`;
        tr += `</tr>`;
        $("#detalle-plazos-credito-total-cotizador").append(tr);
        integer();
    }
}


function mostrar_clientes() {
    cliente_seleccionado = {};
    $("#detalle-clientes-credito-total").html('');
    for (var i = 0; i < clientes_credito.length; i++) {
        var nombre = clientes_credito[i].nombre;
        var telefono = clientes_credito[i].telefono;
        var direccion = clientes_credito[i].direccion;
        var tr = `<tr><td><input type="radio" name="radio_plazo" class="cliente_seleccionado" value="` + i + `"/></td><td class="text-left">` + nombre + ` </td><td class="text-left">` + telefono + ` </td><td class="text-right">` + direccion + `</td></tr>`;
        $("#detalle-clientes-credito-total").append(tr);
    }
    $(".cliente_seleccionado").on("click", function () {
        for (var i = 0; i < clientes_credito.length; i++) {
            clientes_credito[i].selected = false;
        }
        var idx = $(this).val();
        clientes_credito[idx].selected = true;
        cliente_seleccionado = clientes_credito[idx];
        $(".btnSeleccionarCliente").removeClass("disabled");

    });
}

function mostrar_datos_cliente_seleccionado() {

    //  Venta de equipo
    if (TipoAdquisicion == 1) {

        $(`input[name="POS_CreditoTotalVM.Folio"]`).val(datos_credito.CreditoId);

        if (cliente_seleccionado.telefono == undefined) {
            $(`input[name="POS_CreditoTotalVM.Folio"]`).val(credito_id);
            $(`input[name="POS_CreditoTotalVM.PhoneNumber"]`).val(datos_credito.Telefono);
            $(`input[name="CelCreditoTotal"]`).val(datos_credito.Telefono);
            $(`input[name="POS_CreditoTotalVM.PhoneNumber_Chip"]`).val(datos_credito.Telefono);
            $(`input[name="POS_CreditoTotalVM.Email"]`).val(datos_credito.Correo);
            $(`input[name="POS_CreditoTotalVM.ProspectName"]`).val(datos_credito.NombreCliente);
        } else {
            $(`input[name="POS_CreditoTotalVM.PhoneNumber"]`).val(cliente_seleccionado.telefono);
            $(`input[name="CelCreditoTotal"]`).val(cliente_seleccionado.telefono);
            $(`input[name="POS_CreditoTotalVM.PhoneNumber_Chip"]`).val(cliente_seleccionado.telefono);
            $(`input[name="POS_CreditoTotalVM.Email"]`).val(cliente_seleccionado.correo);
            $(`input[name="POS_CreditoTotalVM.ProspectName"]`).val(cliente_seleccionado.nombre);

        }

        var __pago_inicial__ = parseFloat($(`input[name="pago_inicial"]`).val().trim());


        $(`input[name="POS_CreditoTotalVM.MontoEnganche"]`).val(plazo_seleccionado.monto_enganche);
        $(`input[name="POS_CreditoTotalVM.DownPaymentAmount"]`).val(pago_inicial);
        $(`input[name="POS_CreditoTotalVM.WeeklyAmount"]`).val(plazo_seleccionado.pago_semanal);
        $(`input[name="POS_CreditoTotalVM.TotalAmount"]`).val(plazo_seleccionado.total_a_pagar);
        $(`input[name="POS_CreditoTotalVM.WeeksToSettlePayment"]`).val(plazo_seleccionado.semanas);
        $(`input[name="POS_CreditoTotalVM.IMEI"]`).val(GetIMEI());
        $(`input[name="POS_CreditoTotalVM.TAG"]`).val("");


        $(`input[name="POS_CreditoTotalVM.MontoAFinanciar"]`).val(parseFloat(plazo_seleccionado.monto_a_financiar).toFixed(2));
        $(`input[name="POS_CreditoTotalVM.Semanas"]`).val(plazo_seleccionado.semanas);
        $(`input[name="POS_CreditoTotalVM.PagoInicial"]`).val(parseFloat(plazo_seleccionado.enganche).toFixed(2));
        $(`input[name="POS_CreditoTotalVM.PagoAdicional"]`).val(parseFloat(plazo_seleccionado.pago_adicional).toFixed(2));
        $(`input[name="POS_CreditoTotalVM.PagoSemanal"]`).val(parseFloat(plazo_seleccionado.pago_semanal).toFixed(2));
        $(`input[name="POS_CreditoTotalVM.TotalCredito"]`).val(parseFloat(plazo_seleccionado.total_a_pagar).toFixed(2));
        $(`input[name="POS_CreditoTotalVM.Intereses"]`).val(parseFloat(plazo_seleccionado.intereses).toFixed(2));
        $(`input[name="POS_CreditoTotalVM.Capital"]`).val(parseFloat(plazo_seleccionado.capital).toFixed(2));
        $(`input[name="POS_CreditoTotalVM.DiaPago"]`).val($("#DiaPago").val());

        $(`input[name="POS_CreditoTotalVM.MontoPagoComisiones"]`).val(parseFloat(plazo_seleccionado.monto_pago_comisiones).toFixed(2));
        $(`input[name="POS_CreditoTotalVM.MontoPagoDiferencial"]`).val(parseFloat(plazo_seleccionado.monto_pago_diferencial).toFixed(2));
        $(`input[name="POS_CreditoTotalVM.InteresOrdinarioAnual"]`).val(parseFloat(plazo_seleccionado.interes_ordinario_anual).toFixed(2));

        $(`input[name="POS_CreditoTotalVM.Folio.Display"]`).val(datos_credito.CreditoId);


        if (cliente_seleccionado.telefono == undefined) {
            $(`input[name="POS_CreditoTotalVM.PhoneNumber.Display"]`).val(datos_credito.Telefono);
            $(`input[name="POS_CreditoTotalVM.Email.Display"]`).val(datos_credito.Correo);
            $(`input[name="POS_CreditoTotalVM.ProspectName.Display"]`).val(datos_credito.NombreCliente);

        } else {
            $(`input[name="POS_CreditoTotalVM.PhoneNumber.Display"]`).val(cliente_seleccionado.telefono);
            $(`input[name="POS_CreditoTotalVM.Email.Display"]`).val(cliente_seleccionado.correo);
            $(`input[name="POS_CreditoTotalVM.ProspectName.Display"]`).val(cliente_seleccionado.nombre);
        }

        $(`input[name="POS_CreditoTotalVM.DownPaymentAmount.Display"]`).val(formato_moneda(__pago_inicial__));
        $(`input[name="POS_CreditoTotalVM.WeeklyAmount.Display"]`).val(formato_moneda(plazo_seleccionado.pago_semanal));
        $(`input[name="POS_CreditoTotalVM.TotalAmount.Display"]`).val(formato_moneda(plazo_seleccionado.total_a_pagar));
        $(`input[name="POS_CreditoTotalVM.WeeksToSettlePayment.Display"]`).val(plazo_seleccionado.semanas);
        $(`input[name="POS_CreditoTotalVM.IMEI.Display"]`).val(GetIMEI());

        $(`input[name="POS_CreditoTotalVM.DownPaymentAmount"]`).val(__pago_inicial__);
        $(`input[name="POS_CreditoTotalVM.RetailTypeSaleId"]`).val($("#RetailTypeSaleId").val());

        $(`input[name="POS_CreditoTotalVM.PrecioVentaEquipo"]`).val($(`input[name="PosItems[0].Price"]`).val());

        $(`input[name="POS_CreditoTotalVM.PorcentajeEnganche"]`).val(parseFloat(plazo_seleccionado.porcentaje_enganche).toFixed(2));

        // Modificar el registro de venta
        // 2026-01-07

        $(`input[name="POSCreditPayJoyVM.DownPaymentAmount"]`).val(__pago_inicial__);
        $(`input[name="POSCreditPayJoyVM.TotalAmount"]`).val(parseFloat(plazo_seleccionado.monto_total_compra).toFixed(2));

        // Modificar el registro de venta


        if (cliente_seleccionado.telefono == undefined) {
            $(`.enviar-contrato-correo`).html(datos_credito.Correo);
            $(`.enviar-codigo-contrato-telefono`).html(datos_credito.Telefono);
        } else {
            $(`.enviar-contrato-correo`).html(cliente_seleccionado.correo);
            $(`.enviar-codigo-contrato-telefono`).html(cliente_seleccionado.telefono);
        }


        $("#POS_CreditoTotalVM.SalesWithin_Soriana").val(SalesWithin_Soriana ? "True" : "False");

    }




}



function EnviarCodigoAceptacion() {


    const formData = new FormData();
    formData.append("CreditoId", datos_credito.CreditoId);
    showLoading(labels.Processing);
    CRE_POS_RequestData(formData, urls.EnviarCodigoAceptacion, function (result) {
        hideLoading();
        if (result.CodigoAceptacion) {
            Swal.fire({
                icon: "success",
                title: "Código enviado",
                html: "El código de aceptación fue enviado con éxito.",
                allowOutsideClick: false,
            });
        } else {
            Swal.fire({
                icon: "error",
                title: "Error",
                html: "El código de aceptación no pudo ser enviado.",
                allowOutsideClick: false,
            });

        }
    });

}




/*
 * Validaciones
 */

function imeCreditoTotalChange() {
    let imei = $('#POS_CreditoTotalVM_IMEI').val();
    let valid = validateImeiCreditoTotal(imei);

    if (valid === false) {
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: "Serie no coincide con los productos agregados",
            timer: 2000,
        });
    }
}

function validateImeiCreditoTotal(imei) {

    let series = $('#dtPOSItems>tbody>tr :input[data-series]');


    let SeriesExiste = false;
    if (series !== "" && series !== null && series !== undefined) {
        $.each(series, function (i, serie) {
            if (serie.value === imei) {
                SeriesExiste = true;
                return true;
            }
        });
    } else
        return false;

    return SeriesExiste;
}

function UnSoloItemCreditoTotal() {
    var result = true;
    let ItemsCreditoTotalAdded = $('#dtPOSItems>tbody>tr');
    return ItemsCreditoTotalAdded.length == 0;
}

function GetItemsByTypesaleBranchDownCreditoTotal() {
    $('#ItemId').html('');

    var retailTypeSaleId = $('#RetailTypeSaleId').val();
    var branchOfficeId = $('#BranchOfficeId').val();

    if (
        retailTypeSaleId === null ||
        retailTypeSaleId === '' ||
        retailTypeSaleId === undefined ||
        branchOfficeId === null ||
        branchOfficeId === '' ||
        branchOfficeId === undefined
    ) {
        return;
    }

    showLoading(labels.processing);

    var request = $.ajax({
        url: urls.GetItemsByTypesaleBranchDown,
        method: 'POST',
        data: { BranchId: branchOfficeId, RetailTypeSaleId: retailTypeSaleId },
        cache: false
    });

    request.done(function (data) {
        if (data === 0) {
            hideLoading();
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: labels.anUnexpectedError,
                timer: 2000,
            });
            return;
        }

        if (data === 1) {
            hideLoading();
            Swal.fire({
                icon: "error",
                title: "Oops...",
                html: "Esta sucursal no cuenta con una lista de precios, favor de contactar a administración",
            });

            $('#inputSearch').hide('slow');
            return;
        }

        $('#SIMCARDCreditoTotal').empty();
        $('#SIMCARDCreditoTotal').append($('<option>', { value: '', text: labels.select + '...' }));
        $.each(data, function (i, item) {
            $('#SIMCARDCreditoTotal').append($('<option>', {
                value: item.Id,
                text: item.Name,
                'data-name': item.Name,
                'data-existence': item.Existence,
                'data-price': item.Price,
                'data-serie': item.Series,
                'data-itemid': item.ItemId,
                'data-isserie': item.IsSerie,
                'data-warehouselotitemid': item.warehouselotitemid,
                'data-warehouseitemid': item.warehouseitemid
            }));
        });


        $('#SIMCARDCreditoTotal').on('change', function () {
            var selectedOption = $(this).find(':selected');
            var name = selectedOption.data('name');
            var existence = selectedOption.data('existence');
            var price = selectedOption.data('price');
            var serie = selectedOption.data('serie');
            var ItemId = selectedOption.data('itemid');
            var IsSerie = selectedOption.data('isserie');
            var Warehouselotitemid = selectedOption.data('warehouselotitemid');
            var Warehouseitemid = selectedOption.data('warehouseitemid');

            $('#Name').val(name);
            $('#Existencia').val(existence);
            $('#Precio').val(price);
            $('#Serie').val(serie);
            $('#ItemId').val(ItemId);

            $('#IsSerie').val(IsSerie);
            $('#Warehouselotitemid').val(Warehouselotitemid);
            $('#Warehouseitemid').val(Warehouseitemid);
        });

        hideLoading();
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        Swal.fire({
            icon: "error",
            title: "Oops...",
            html: labels.failConnectServer,
            timer: 2000,
        });
    });

    request.always(function (jqXHR, textStatus) {
    });
}


function SaveIMEISIMCARDCreditoTotal() {
    let SIMCARD = $('#SIMCARDCreditoTotal').val();
    let inputsDta = $('.DataTelcel :input');
    let DataValid = validateInputs(inputsDta);

    if (DataValid === false)
        return;



    let IMEI = $('#IMEI').val();

    let Name = $('#Name').val();
    let Serie = $('#Serie').val();
    let ItemId = $('#ItemId').val();

    let IsSerie = $('#IsSerie').val();
    let Warehouselotitemid = $('#Warehouselotitemid').val();
    let Warehouseitemid = $('#Warehouseitemid').val();


    var tbodyTrs = $('#dtPOSItems>tbody>tr');




    var index = tbodyTrs.length;
    let htmlTrs = "";



    let isItSerie = false;
    if (IsSerie === 'true' || IsSerie === 'True') {
        isItSerie = true;
    }

    htmlTrs += itemRowHtml(
        index,
        (isItSerie ? Warehouseitemid : Warehouselotitemid),
        ItemId,
        Name,
        isItSerie,
        1,
        1,
        0.00,
        0.00,
        Serie,
        true
    );
    index++;

    if (htmlTrs !== "") {
        var tbody = $('#dtPOSItems>tbody');
        $(htmlTrs).appendTo(tbody);
    }




}

/*
 * Funciones generales
 */

function reset_plazos() {
    plazos_credito = [];
    plazo_seleccionado = {};
    pago_inicial = 0;
    $(`input[name="pago_inicial"]`).val('0');
}

function reset_data() {
    credito_id = 0;
    cliente_id = 0;
    credito_total_id = 0;
    datos_credito = {};
    plazos_credito = [];
    clientes_credito = [];
    plazo_seleccionado = {};
    cliente_seleccionado = {};
}

function row_selector(id) {
    $(`.parent-id-` + id).toggle();
}

function credit_selectItem(id, parentId, sqid) {
    credito_id = id;
    cliente_id = parentId;
    credito_sqid = sqid;
    $(`.row-item`).show();
    $(`.row-item-selected`).hide();
    $(`a[data-ref="row-item-` + id + `"]`).hide();
    $(`a[data-ref="row-item-selected-` + id + `"]`).show();

    $(`.detalle-id-` + id).show();
    $("#btnBuscarDatosCredito").show();

}

function credit_unSelectItem(id) {
    credito_id = 0;
    cliente_id = 0;
    $(`.row-item`).show();
    $(`.row-item-selected`).hide();
    $(`a[data-ref="row-item-selected-` + id + `"]`).hide();
    $(`.detalle-id-` + id).hide();
    showItems();
}

function showItems() {
    $("#btnBuscarDatosCredito").hide();
    if (credito_id == 0) return;
    $("#btnBuscarDatosCredito").show();
}


function RegistrarDispositivo() {

    showLoading("Obteniendo QR para registro...");
    const formData = new FormData();
    CRE_POS_RequestData(formData, urls.QRCode, function (result) {
        hideLoading();
        var _qr = result.QR;
        if (_qr != '') {
            $("#codigo-qr").attr("src", _qr);
            ocultar_modales_credito();
            $(modalCreditoQR).appendTo('body').modal('show');
        } else {
            Swal.fire({
                icon: "error",
                title: "Error",
                html: "Error obteniendo código QR.",
                allowOutsideClick: false,
            }).then((result) => {
                document.location.reload();
            });
        }
    });

}

function TelefonoExiste() {

    const formData = new FormData();
    formData.append("CelCreditoTotal", $("#CelCreditoTotal").val());
    CRE_POS_RequestData(formData, urls.TelefonoExiste, function (result) {
        if (result.TelefonoExiste) {
            SwalError("El número de teléfono " + $("#CelCreditoTotal").val() + " ya está registrado en la base de datos.");
        } else {
            ocultar_modales_credito();
            Paso_4();
        }
    });
}


/*
 * Funciones generales para modales
 */

function openModalApps() {
    InstruccionesApps();
}

function ValidarCodigoAceptacion() {

    var codigo = $("#codigo-aceptacion").val().trim();
    if (codigo.length == 0) {
        $("#codigo-aceptacion").addClass("border border-danger");
        return;
    }

    var request = $.ajax({
        url: urls.ValidarCodigoAceptacion
        , method: 'POST'
        , cache: false
        , data: { Codigo: codigo }
    });

    request.done(function (data) {
        if (data === null) {
            return;
        }

        return data.CodigoAceptacion;

    });
    request.fail(function (jqXHR, textStatus) {
    });
    return false;
}

function limpiar_modales_credito() {

    $(`input[name="POS_CreditoTotalVM.Folio"]`).val('');
    $(`input[name="POS_CreditoTotalVM.PhoneNumber"]`).val('');
    $(`input[name="POS_CreditoTotalVM.Email"]`).val('');
    $(`input[name="POS_CreditoTotalVM.ProspectName"]`).val('');
    $(`input[name="POS_CreditoTotalVM.DownPaymentAmount"]`).val('');
    $(`input[name="POS_CreditoTotalVM.WeeklyAmount"]`).val('');
    $(`input[name="POS_CreditoTotalVM.TotalAmount"]`).val('');
    $(`input[name="POS_CreditoTotalVM.WeeksToSettlePayment"]`).val('');
    $(`input[name="POS_CreditoTotalVM.IMEI"]`).val('');
    $(`input[name="POS_CreditoTotalVM.TAG"]`).val('');
    $(`input[name="CelCreditoTotal"]`).val('');
    $(`input[name="POS_CreditoTotalVM.PhoneNumber_Chip"]`).val('');

    $(`input[name="POS_CreditoTotalVM.Folio.Display"]`).val('');
    $(`input[name="POS_CreditoTotalVM.PhoneNumber.Display"]`).val('');
    $(`input[name="POS_CreditoTotalVM.Email.Display"]`).val('');
    $(`input[name="POS_CreditoTotalVM.ProspectName.Display"]`).val('');
    $(`input[name="POS_CreditoTotalVM.DownPaymentAmount.Display"]`).val('');
    $(`input[name="POS_CreditoTotalVM.WeeklyAmount.Display"]`).val('');
    $(`input[name="POS_CreditoTotalVM.TotalAmount.Display"]`).val('');
    $(`input[name="POS_CreditoTotalVM.WeeksToSettlePayment.Display"]`).val('');

    $(`input[name="POS_CreditoTotalVM.IMEI"]`).removeClass('border border-danger');

    $("#CelCreditoTotal").val('');
    $("#CelConfirmCreditoTotal").val('');

    $("#CelCreditoTotal").removeClass('border border-danger');
    $("#CelConfirmCreditoTotal").removeClass('border border-danger');

    $(`input[name="POS_CreditoTotalVM.IMEI.Display"]`).val('');

    $(".SearchCustomerControl").val('');

    $("#detalle-clientes-credito-total").html('');


}


function addCreditViewModelFields() {


    var input_type = "hidden";
    if (_DisplayViewModelFields) { input_type = "text"; }

    for (var i = 0; i < viewModelFields.length; i++) {
        $("#POSForm").prepend(`<input title="` + viewModel + `.` + viewModelFields[i] + `" type="` + input_type + `" name="` + viewModel + `.` + viewModelFields[i] + `" id="` + viewModel + `_` + viewModelFields[i] + `" value="0"/>`);
    }
    $(`input[name="POS_CreditoTotalVM.OperationType"]`).val(TipoAdquisicion);
    if (SalesWithin_Soriana) {
        $(`input[name="POS_CreditoTotalVM.SalesWithin_Soriana"]`).val("True");
    }
    else {
        $(`input[name="POS_CreditoTotalVM.SalesWithin_Soriana"]`).val("False");
    }
}

function removeCreditViewModelFields() {
    for (var i = 0; i < viewModelFields.length; i++) {
        $("#" + viewModel + `_` + viewModelFields[i]).remove();
    }
}


function PagoInicial() {
    pago_inicial = 0;
}

function pago_inicial_focus() {
}

function pago_inicial_keypress(e) {
    if (e.keyCode === 13) {
        e.preventDefault();
        PlazosCredito(true);
    }
}


function pago_inicial_keypress_cotizador(e) {
    if (e.keyCode === 13) {
        e.preventDefault();
        Cotizador(true);
    }
}

function cancelando_venta() {

    let ItemDescription = "";
    let imei = "";
    let marca = "";
    let modelo = "";


    Swal.fire({
        icon: "error",
        title: "Cancelar venta",
        html: "¿Está seguro de cancelar el proceso de venta?",

        showCancelButton: true,
        allowOutsideClick: false,
        allowEscapeKey: false,
        showCancelButton: true,
        confirmButtonColor: 'green',
        cancelButtonColor: '#d33',
        confirmButtonText: 'Cancelar Venta',
        cancelButtonText: 'No Cancelar',
        reverseButtons: false,
        animation: false,


    }).then((result) => {
        if (result.isConfirmed) {

            showLoading("Procesando...");

            let equipo_en_venta = document.querySelector(`input[name="PosItems[0].ItemDescription"]`);
            if (equipo_en_venta != undefined) {

                ItemDescription = equipo_en_venta.value.split('-');
                imei = ItemDescription[ItemDescription.length - 1];
                marca = ItemDescription[ItemDescription.length - 2];
                modelo = ItemDescription[ItemDescription.length - 4];
            }

            let formData = new FormData();
            formData.append("CreditoId", credito_id);
            formData.append("Marca", marca);
            formData.append("Modelo", modelo);
            formData.append("IMEI", imei);
            formData.append("CurrentWarehouseId", $("#BranchOfficeId").val());

            CRE_POS_RequestData(formData, urls.CancelarVenta, function (result) {
                if (result != null) {
                    if (result.VentaCanceladaId > 0) {
                        hideLoading();
                        ocultar_modales_credito();
                        $("#VentaCanceladaId").val(result.VentaCanceladaId);
                        mostrar_modal_credito(ModalCreditoCancelacionVenta);
                    }
                    return;
                };
                Swal.fire({
                    icon: "error",
                    title: "Error",
                    html: `No se pudo cancelar la venta`,
                    allowOutsideClick: false,
                    animation: false,
                });

            });



        }
    });


}