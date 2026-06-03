'use strict';
$(function () {

    $("#CreditoId, #CURP, #Telefono").on("input", function () {
        var currentId = $(this).attr("id");
        var value = $(this).val();

        if (value.length > 0) {
            $("#CreditoId, #CURP, #Telefono").not("#" + currentId).val("");
        }
    });


});

function setFiltersDisabled(isDisabled) {
    $("#CreditoId, #CURP, #Telefono").prop("disabled", isDisabled);
}




