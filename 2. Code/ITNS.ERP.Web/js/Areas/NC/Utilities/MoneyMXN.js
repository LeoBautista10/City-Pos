'use strict';

$(document).on("input", ".money-mxn", function (event) {
    let input = event.target;

    if (input.value.trim() === '') {
        input.value = '';
        return;
    }

    let numericValue = input.value.replace(/\D/g, '');

    if (numericValue === '') {
        input.value = '';
        return;
    }

    let number = parseInt(numericValue, 10) / 100;

    if (number === 0) {
        input.value = '';
        return;
    }

    input.value = number.toLocaleString("es-MX", {
        style: "currency",
        currency: "MXN"
    });
});
