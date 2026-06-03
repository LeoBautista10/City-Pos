'use strict';
$(function () {


    $('.money-mxn').each(function () {
        let input = this;
        if (input.value.trim() !== '') {
            let numericValue = input.value.replace(/\D/g, '');
            if (numericValue !== '') {
                let number = parseInt(numericValue, 10) / 100;
                input.value = number.toLocaleString("es-MX", {
                    style: "currency",
                    currency: "MXN"
                });
            } else {
                input.value = '$0.00';
            }
        }
    });
    $('.integer-signed').each(function () {
        $(this).trigger('input');
    });
    $('form').on('submit', function () {
        $('.money-mxn').each(function () {
            let value = $(this).val();
            value = value.replace(/[$,]/g, '');
            $(this).val(value);
        });
    });

    $("#btnSearch").click(function () {
        showLoading(datavalues.Processing);
        $("#btnSearch").hide();
        $("#FormDynamicClientPoints").submit();
    });
    $("#btnSave")
        .removeClass("btn-outline-success btn-xs")
        .addClass("btn btn-primary");

    $("#btnSave").click(function () {
        showLoading(datavalues.Processing);
        $("#FormDynamicClientPoints").attr("action", urls.btnSave);
        $("#btnSave").hide();
        $("#FormDynamicClientPoints").submit();
    });

    $("#btnBackSpace").click(function () {
        showLoading(datavalues.Processing);
        $("#btnBackSpace").hide();
        $("#FormDynamicClientPoints").submit();
    });
});

