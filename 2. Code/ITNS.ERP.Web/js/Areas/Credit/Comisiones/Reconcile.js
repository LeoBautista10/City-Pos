'use stric';
$(function () {

    $("#btnGeneric").removeClass("btn btn-outline-info")
        .addClass("btn btn-outline-warning")
        .html('<i class="fas fa-tasks"></i> ' + Pending)
        .attr("title", Pending);
    ;

    $("#btnSearch").click(function () {
        showLoading(Processing);
        $("#btnSearch").hide();
        $("#FormComisionesReconcile").submit();
    });

    $("#btnGeneric").click(function () {
        showLoading(Processing);
        $("#btnGeneric").hide();
        $("#FormConvenioeInversionistas").submit();
    });

    $(".btnReconcile").click(function () {
        let date = $(this).data("date");
        let socioid = $(this).data("socioid");
        let convenioid = $(this).data("convenioid");
        let conciliado = ViewBagConciliado;
        FChargeDataEdit(date, socioid, convenioid, conciliado);
    });
    $(".btnInvoice").click(function () {
        showLoading(Processing);
        let date = $(this).data("date");
        let socioid = $(this).data("socioid");
        let convenioid = $(this).data("convenioid");
        let conciliado = ViewBagConciliado;
        FInvoiceTransactions(date, socioid, convenioid, conciliado);
    });

});

function FChargeDataEdit(Date, SocioId, ConvenioId, Conciliado) {
    let request = $.ajax({
        url: urls.ChargeDataEdit,
        method: 'GET',
        cache: false,
        data: { Date: Date, SocioId: SocioId, ConvenioId: ConvenioId, Conciliado: Conciliado }
    });

    request.done(function (data) {
        if (data.Estatus) {
            $("#TotalCobro").text(data.Data.TotalCobro);
            $("#TotalPago").text(data.Data.TotalPago);
            $("#ModalNameAgreement").text(data.Data.Convenio);
            $("#ModalNameInvestor").text(data.Data.Socio);
            $("#ModalDate").text(data.Data.FechaCreacion);

            $("#ModalBalance").text(data.Data.Balance);

            if (data.Data.RecepcionPago) {
                $("#btnModalReconcileText").text(ConfirmReceiptOfPayment);
            } else {
                $("#btnModalReconcileText").text(ConfirmPaymentMade);
            }
            if (Conciliado) {
                $("#btnModalReconcile").hide();
            }

            $("#tablaComisionesBody").empty();

            $.each(data.Data.Comisiones, function (index, item) {
                var row = `
                                <tr data-id="${item.Id}">
                                    <td>${item.Comision}</td>
                                    <td>${item.Pago}</td>
                                    <td>${item.Cobro}</td>
                                </tr>
                            `;
                $("#tablaComisionesBody").append(row);
            });

            $("#pvReconcile").appendTo('body').modal('show');
        } else {
            SwalError();
        }
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        SwalError();
    });
}

function FReconcileTransactions() {

    let ids = [];

    $("#tablaComisionesBody tr").each(function () {
        let id = $(this).data("id");
        if (id !== undefined) {
            ids.push(id);
        }
    });

    let model = {
        ids: ids,
        totalCobro: parseFloat($("#TotalCobro").text().replace(/[$,]/g, '')),
        totalPago: parseFloat($("#TotalPago").text().replace(/[$,]/g, '')),
        balance: parseFloat($("#ModalBalance").text().replace(/[$,]/g, '')),
        date: $("#ModalDate").text()
    };

    let request = $.ajax({
        url: urls.ReconcileTransactions,
        method: 'POST',
        cache: false,
        contentType: 'application/json; charset=utf-8',
        data: JSON.stringify(model),
    });

    request.done(function (data) {
        if (data.Estatus) {
            document.location = '/Credit/Comisiones/ReconcileA?SocioId=' + ViewBagSocioId + '&ConvenioId=' + ViewBagConvenioId;
        } else {
            SwalError();
        }
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        SwalError();
    });
}

function FInvoiceTransactions(Date, SocioId, ConvenioId, Conciliado) {
    let request = $.ajax({
        url: urls.InvoiceTransactions,
        method: 'GET',
        cache: false,
        data: { Date: Date, SocioId: SocioId, ConvenioId: ConvenioId, Conciliado: Conciliado }
    });

    request.done(function (data) {
        if (data.Estatus) {
            hideLoading();

            Swal.fire({
                icon: 'success',
                title: CommissionsReconcile,
                text: InvoiceRequestSuccess,
                confirmButtonText: Accept,
                allowOutsideClick: false,
                allowEscapeKey: false,
                animation: false,
            }).then(() => {
                location.reload();
            });

        } else {
            hideLoading();
            SwalError();
        }
    });

    request.fail(function (jqXHR, textStatus) {
        hideLoading();
        SwalError();
    });
}

